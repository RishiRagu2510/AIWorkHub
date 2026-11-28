#!/usr/bin/env python3
"""Validate EF migrations in disposable Docker databases; optionally apply to local databases."""
import argparse
import json
import os
from pathlib import Path
import subprocess
import uuid

ROOT = Path(__file__).resolve().parents[2]
PROJECT = ROOT / 'db-changes/Database.Migrations/Database.Migrations.csproj'
ASSEMBLY = PROJECT.parent / 'bin/Debug/net10.0/Database.Migrations.dll'
DATABASES = {
    'identity': 'identity_tenant_db',
    'jira': 'jira_db',
    'audit': 'audit_db',
    'knowledge': 'rag_db',
    'notification': 'notification_db',
}


def quote_identifier(value):
    return '"' + value.replace('"', '""') + '"'


def connection_value(value):
    return '"' + str(value).replace('"', '""') + '"'


class LocalDatabases:
    def __init__(self, args):
        self.args = args
        result = subprocess.run(['docker', 'inspect', args.container], check=True, text=True, capture_output=True)
        container = json.loads(result.stdout)[0]
        settings = dict(item.split('=', 1) for item in container['Config']['Env'] if '=' in item)
        self.user = args.user or settings.get('POSTGRES_USER', 'aiworkhub')
        self.password = os.environ.get('PGPASSWORD', settings.get('POSTGRES_PASSWORD', ''))
        ports = container['NetworkSettings']['Ports'].get('5432/tcp') or []
        if not ports:
            raise RuntimeError('The local PostgreSQL container must publish port 5432 to the host.')
        self.port = ports[0]['HostPort']

    def sql(self, database, source):
        result = subprocess.run(['docker', 'exec', '-i', self.args.container, 'psql', '-X',
                                 '-U', self.user, '-d', database, '-v', 'ON_ERROR_STOP=1', '-Atq'],
                                input=source, text=True, capture_output=True)
        if result.returncode:
            raise RuntimeError(f'{database}: {result.stderr.strip()}')
        return result.stdout.strip()

    def ef(self, command, service, database, *options, expect_failure=False):
        environment = os.environ.copy()
        environment['AIWORKHUB_MIGRATION_CONNECTION'] = ';'.join(
            f'{key}={connection_value(value)}' for key, value in
            [('Host', '127.0.0.1'), ('Port', self.port), ('Database', database),
             ('Username', self.user), ('Password', self.password)])
        if command == 'seed-demo':
            environment['DOTNET_ENVIRONMENT'] = 'Development'
        result = subprocess.run(['dotnet', str(ASSEMBLY), command, service, *options],
                                env=environment, text=True, capture_output=True)
        if expect_failure:
            if result.returncode == 0:
                raise RuntimeError(f'{service}: an invalid schema was incorrectly adopted.')
            if 'schema differs from the EF baseline' not in result.stderr:
                raise RuntimeError(f'{service}: unexpected validation error: {result.stderr.strip()}')
            return
        if result.returncode:
            raise RuntimeError(f'{service}: {result.stderr.strip()}')
        print(result.stdout.strip(), flush=True)

    def state(self, database):
        """Compare complete fixture rows and sequence positions across repeat/adoption runs."""
        tables = json.loads(self.sql(database, """SELECT coalesce(json_agg(tablename ORDER BY tablename),'[]')
            FROM pg_tables WHERE schemaname='public'
            AND tablename NOT IN ('__SchemaMigrationsHistory','__EFMigrationsHistory');"""))
        result = {}
        for table in tables:
            result[table] = self.sql(database, f'SELECT coalesce(jsonb_agg(to_jsonb(t) ORDER BY to_jsonb(t)::text),\'[]\') FROM {quote_identifier(table)} t;')
        sequences = json.loads(self.sql(database, "SELECT coalesce(json_agg(sequencename ORDER BY sequencename),'[]') FROM pg_sequences WHERE schemaname='public';"))
        for sequence in sequences:
            result['sequence:' + sequence] = self.sql(database, f'SELECT last_value,is_called FROM {quote_identifier(sequence)};')
        return result

    def validate(self, service):
        database = 'aiw_ef_check_' + uuid.uuid4().hex[:16]
        self.sql('postgres', f'CREATE DATABASE {quote_identifier(database)};')
        try:
            self.ef('migrate', service, database)
            self.ef('verify', service, database)
            before = self.state(database)
            self.ef('migrate', service, database)
            if self.state(database) != before:
                raise RuntimeError(f'{service}: repeat migration/seed changed existing rows or sequences.')
            if service == 'identity':
                self.ef('seed-demo', service, database)
                before = self.state(database)
                self.ef('seed-demo', service, database)
                if self.state(database) != before:
                    raise RuntimeError('Demo seeding is not repeatable.')
            # Simulate a schema created before EF adoption, preserving populated fixture rows.
            self.sql(database, 'DROP TABLE "__SchemaMigrationsHistory";')
            before = self.state(database)
            self.ef('migrate', service, database, '--adopt-existing')
            if self.state(database) != before:
                raise RuntimeError(f'{service}: baseline adoption changed application rows or sequences.')
            # A partial database must be rejected before history or reference data is written.
            self.sql(database, 'DROP TABLE "__SchemaMigrationsHistory";')
            table = next(key for key in before if not key.startswith('sequence:'))
            self.sql(database, f'ALTER TABLE {quote_identifier(table)} RENAME TO "__validation_missing_table";')
            self.ef('migrate', service, database, '--adopt-existing', expect_failure=True)
            if self.sql(database, "SELECT to_regclass('public.\"__SchemaMigrationsHistory\"') IS NOT NULL;") != 'f':
                raise RuntimeError(f'{service}: rejected schema received migration history.')
            print(f'{service}: fresh schema, repeatability, data-preserving adoption, and mismatch rejection passed.', flush=True)
        finally:
            self.sql('postgres', f'DROP DATABASE {quote_identifier(database)} WITH (FORCE);')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--apply', action='store_true', help='Apply validated EF migrations and reference data to local application databases.')
    parser.add_argument('--seed-demo', action='store_true', help='Also seed the development Identity tenant; requires --apply --development.')
    parser.add_argument('--development', action='store_true')
    parser.add_argument('--container', default='aiworkhub-postgres')
    parser.add_argument('--user')
    args = parser.parse_args()
    if args.seed_demo and not (args.apply and args.development):
        parser.error('--seed-demo requires --apply --development')
    subprocess.run(['dotnet', 'build', str(PROJECT), '--nologo'], cwd=ROOT, check=True)
    databases = LocalDatabases(args)
    for service in DATABASES:
        databases.validate(service)
    if not args.apply:
        return
    # Validate every legacy schema before adopting any application database.
    for service, database in DATABASES.items():
        has_history = databases.sql(database, "SELECT to_regclass('public.\"__SchemaMigrationsHistory\"') IS NOT NULL;") == 't'
        has_tables = databases.sql(database, "SELECT EXISTS(SELECT 1 FROM pg_tables WHERE schemaname='public' AND tablename <> '__EFMigrationsHistory');") == 't'
        if has_tables and not has_history:
            databases.ef('verify', service, database)
    for service, database in DATABASES.items():
        databases.ef('migrate', service, database, '--adopt-existing')
    if args.seed_demo:
        databases.ef('seed-demo', 'identity', DATABASES['identity'])


if __name__ == '__main__':
    main()

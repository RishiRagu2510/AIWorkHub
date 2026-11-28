#!/usr/bin/env python3
"""Integration test: adopt historical SQL schemas without losing existing application data."""
import argparse
import json
from pathlib import Path
import subprocess
import uuid
from apply import ROOT, PROJECT, DATABASES, LocalDatabases, quote_identifier

SOURCES = {
    'identity': ROOT / 'db-changes/identity-service',
    'jira': ROOT / 'db-changes/jira-service',
    'audit': ROOT / 'db-changes/audit-service',
    'knowledge': ROOT / 'db-changes/aiagent-service',
    'notification': ROOT / 'Infrastructure/database/postgres/notification',
}
FIXTURES = {
    'identity': """INSERT INTO tenants(name,slug,status) VALUES('Preserve me','preserve-me','ACTIVE');
        INSERT INTO users(tenant_id,email,display_name,status)
        SELECT id,'preserve@example.test','Existing user','ACTIVE' FROM tenants WHERE slug='preserve-me';
        INSERT INTO permissions(code,name) VALUES('CUSTOM_PERMISSION','Keep this name');""",
    'jira': "INSERT INTO accounts(tenant_id,name) VALUES(123,'Existing account');",
    'audit': "INSERT INTO audit_logs(tenant_id,action,entity_type) VALUES(123,'EXISTING','TEST');",
    'knowledge': "INSERT INTO knowledge_sources(tenant_id,name,source_type,status) VALUES(123,'Existing source','FILE','ACTIVE');",
    'notification': "INSERT INTO notification_preferences(tenant_id,user_id,notification_type,channel) VALUES(123,456,'TEST','IN_APP');",
}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--container', default='aiworkhub-postgres')
    parser.add_argument('--user')
    args = parser.parse_args()
    subprocess.run(['dotnet', 'build', str(PROJECT), '--nologo'], cwd=ROOT, check=True)
    databases = LocalDatabases(args)
    for service in DATABASES:
        database = 'aiw_ef_legacy_' + uuid.uuid4().hex[:16]
        databases.sql('postgres', f'CREATE DATABASE {quote_identifier(database)};')
        try:
            if service == 'knowledge':
                databases.sql(database, 'CREATE EXTENSION vector;')
            for path in sorted(SOURCES[service].glob('*.sql')):
                if 'seed' not in path.name:
                    databases.sql(database, path.read_text())
            databases.sql(database, FIXTURES[service])
            before = databases.state(database)
            databases.ef('migrate', service, database, '--adopt-existing')
            databases.ef('verify', service, database)
            after = databases.state(database)
            for table, value in before.items():
                if table.startswith('sequence:'):
                    if int(after[table].split('|')[0]) < int(value.split('|')[0]):
                        raise AssertionError(f'{service}: adoption moved a sequence backwards: {table}')
                else:
                    old_rows = json.loads(value)
                    new_rows = json.loads(after[table])
                    if any(row not in new_rows for row in old_rows):
                        raise AssertionError(f'{service}: adoption changed existing rows in {table}')
            databases.ef('migrate', service, database)
            if databases.state(database) != after:
                raise AssertionError(f'{service}: repeat adoption changed data or sequences')
            print(f'{service}: historical SQL adoption preserved existing records and is repeatable.', flush=True)
        finally:
            databases.sql('postgres', f'DROP DATABASE {quote_identifier(database)} WITH (FORCE);')


if __name__ == '__main__':
    main()

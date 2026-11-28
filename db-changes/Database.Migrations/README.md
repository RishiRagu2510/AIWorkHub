# EF Core database migrations

This executable owns the complete PostgreSQL schema models, initial migrations, snapshots,
and C# seeders for all five databases. Models were reconciled against the previous SQL schema,
including SQL defaults, checks, foreign keys, indexes, generated columns, and the knowledge
store's pgvector column. PostgreSQL expression indexes and the project/account trigger are
explicit `migrationBuilder.Sql` operations because they cannot be represented by EF's model.

## Local setup

Start the local PostgreSQL container, then run from the repository root:

```sh
python3 Scripts/database/apply.py
python3 Scripts/database/apply.py --apply
```

The first command builds this project and validates all five migration chains in disposable
databases. It checks schema compatibility, repeatable reference/demo seeding, adoption without
changing application rows or sequence positions, and rejection of incomplete schemas. Scratch
databases are dropped in `finally` blocks. `--apply` runs validation first, preflights existing
legacy schemas, then applies migrations to the five local databases. No data reset is performed.
The Python wrapper reads local connection settings from the Docker container without logging
credentials. Target databases must already exist; Docker's database initialization handles this.

For CI or deployment, supply a connection using a secret environment variable:

```sh
# Set AIWORKHUB_MIGRATION_CONNECTION through your secret manager or shell environment.
dotnet run --project db-changes/Database.Migrations -- migrate identity --adopt-existing
```

Supported owner names: `identity`, `jira`, `audit`, `knowledge`, `notification`.
Deploy once per database before starting the updated service. APIs do not run migrations on startup.
The runner serializes migration and seeding commands with a PostgreSQL advisory lock.

## Existing databases

The initial migration represents the **complete current schema**, not an incremental upgrade
from an arbitrary old release. Empty databases receive normal EF `CreateTable`, `CreateIndex`,
and related migration operations. Existing databases require `--adopt-existing`: the runner
checks the immutable baseline contract before writing the initial history record. Missing or
changed definitions stop adoption. Extra objects are preserved. An older/incomplete database
must first receive a reviewed upgrade to this baseline; it is never silently treated as current.

`__SchemaMigrationsHistory` is deliberately separate from the historical IdentityTenant
`__EFMigrationsHistory`. Do not apply the old IdentityTenant migration chain after adoption.
Do not use `EnsureCreated` for application setup. The initial migrations reject destructive downgrades.

`verify <owner>` checks the original baseline contract. The JSON contracts under `Schema/`
are adoption evidence, not snapshots to regenerate when the model changes. If a future migration
intentionally removes a baseline object, update the validation harness to verify the baseline
before applying that migration and add assertions for the new schema.

## Making a schema change

1. Edit the relevant owner's C# entities/context (and application mappings where necessary).
2. Restore the pinned EF CLI: `dotnet tool restore`.
3. Generate a migration for **one** context:

```sh
dotnet ef migrations add AddProjectField \
  --project db-changes/Database.Migrations \
  --context JiraSchemaContext \
  --output-dir Jira/Migrations
```

4. Review the generated C# operations and snapshot. Keep the snapshot next to that owner's migrations.
   Preserve PostgreSQL-specific objects explicitly where EF cannot model them.
5. Run `python3 Scripts/database/apply.py` and relevant service integration tests.

Do not generate schema migrations from the partial service runtime contexts. The deployment
contexts intentionally cover more tables than those contexts. IdentityTenant and Persona share
one schema owner; moving their tables to separate databases requires a separate ownership change.

For a reviewed SQL deployment artifact generated from EF:

```sh
dotnet ef migrations script --idempotent \
  --project db-changes/Database.Migrations --context JiraSchemaContext
```

Generated SQL is useful for review/deployment. It does not run the C# seeders or adopt an existing
untracked schema; use the executable for initial adoption and seeding.

## Reference and demo data

Identity migrations are followed by a transactional C# seeder for global permissions and the
career catalog. Seed data contains natural keys, not fixed IDs. Existing records and customized
values are preserved; missing reference records are inserted. The seed catalog is checked-in
JSON under `Seeding/`; it contains no credentials, users, or organization-specific data.

The old `examples/identity_demo.sql` fixture is replaced in the normal workflow by an explicit
C# development seeder:

```sh
python3 Scripts/database/apply.py --apply --seed-demo --development
```

Or, after applying Identity migrations:

```sh
DOTNET_ENVIRONMENT=Development dotnet run --project db-changes/Database.Migrations -- seed-demo identity
```

This creates the development tenant, settings, five roles, and their permission links. It does
not configure Google login or create an administrator. The default migration command creates
no tenants, users, or tenant roles. Actual organization onboarding remains an application/admin
operation. Existing organization-specific operational scripts are not automatically executed.

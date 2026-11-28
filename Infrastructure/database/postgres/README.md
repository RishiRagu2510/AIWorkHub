# PostgreSQL setup and upgrades

Run from the repository root with the local PostgreSQL Docker container running:

```sh
python3 Scripts/database/apply.py          # validate in disposable databases only
python3 Scripts/database/apply.py --apply  # validate, then apply to application databases
```

The runner builds `db-changes/Database.Migrations` and validates EF Core migrations in disposable
PostgreSQL databases before application. It checks schema parity, repeatability, data-preserving
baseline adoption, and rejection of incomplete schemas. Application databases must already exist;
`init/00_create_databases.sql` handles provisioning. Existing schemas are adopted only after matching
the baseline contract. No application data or identity sequences are reset.

C# seeders populate the global permission and career catalogs. They do not create a company,
user, tenant role, or role assignment. See [the migration guide](../../../db-changes/Database.Migrations/README.md)
for ownership, deployment, and commands for adding future migrations.

After a complete data reset, configure a new active tenant, its optional company email domain, enabled Google provider, tenant roles and role permissions, and initial administrator before signing in. New verified Google accounts matching a registered active company domain receive DEVELOPER; that role must already exist for the tenant. Invitations and existing memberships are also supported. An empty organization database cannot accept sign-ins.

## Optional demo fixtures

Use the explicit EF Core demo seeder for the development tenant and roles:

```sh
python3 Scripts/database/apply.py --apply --seed-demo --development
```

It does not configure a real Google provider or domain and is not a production bootstrap.
`examples/identity_demo.sql` is retained as a historical fixture; normal setup does not execute it.

Jira demo scripts require the actual tenant ID instead of assuming ID 1:

```sh
docker exec -i aiworkhub-postgres psql -X -U aiworkhub -d jira_db -v ON_ERROR_STOP=1 -v tenant_id=YOUR_TENANT_ID < db-changes/jira-service/002_seed.sql
docker exec -i aiworkhub-postgres psql -X -U aiworkhub -d jira_db -v ON_ERROR_STOP=1 -v tenant_id=YOUR_TENANT_ID < db-changes/jira-service/010_seed.sql
```

Run these only after verifying the tenant exists in IdentityTenant. Cross-service tenant IDs cannot be checked by a PostgreSQL foreign key.


## Explicit local reset

`python3 Scripts/database/reset_local.py --delete-all-and-bootstrap` permanently resets
all five named data volumes owned by the local `aiworkhub` Docker Compose project.
It stops the four backend writers, clears PostgreSQL/MongoDB/Redis/Kafka/MinIO,
rebuilds all five PostgreSQL schemas, restores reference permissions and the career catalogue,
and applies `setup/grid_dynamics.sql`. Only the Grid Dynamics tenant and initial Google
administrator are bootstrapped; no employee, project, issue, time, or leave records are restored.
Numeric generators are reset to the next valid value: 1 for empty tables, max(ID)+1 for
seeded tables. UUID identifiers are unchanged in format. OAuth configuration is preserved;
JWT keys are rotated and stored sessions are removed before services restart.
Run only after explicit authorization to delete all local application data.

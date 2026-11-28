# Database schema ownership

PostgreSQL setup uses **EF Core 10 migrations** in [`Database.Migrations`](Database.Migrations/README.md).
C# schema models and migration snapshots are the source of truth for new changes.

| Database | Migration context | Consumers |
| --- | --- | --- |
| `identity_tenant_db` | `IdentitySchemaContext` | IdentityTenant and Persona |
| `jira_db` | `JiraSchemaContext` | Jira |
| `audit_db` | `AuditSchemaContext` | Audit |
| `rag_db` | `KnowledgeSchemaContext` | AIAgent |
| `notification_db` | `NotificationSchemaContext` | Standalone notification schema |

The contexts include all database tables, including tables not mapped by the service runtime contexts.
Persona shares the identity database; it must not independently migrate the same employee tables.
Runtime contexts remain focused on application operations. AIAgent's specialized PostgreSQL queries
can coexist with EF-managed schema creation.

```sh
python3 Scripts/database/apply.py          # build and validate in disposable databases
python3 Scripts/database/apply.py --apply  # validate, then migrate local application databases
```

The `identity-service/`, `jira-service/`, `audit-service/`, and `aiagent-service/*.sql` files
are **historical SQL**, retained for older releases, historical IdentityTenant migrations,
and compatibility tests. The normal setup runner no longer executes them. Do not add new
schema changes there. MongoDB scripts in `aiagent-service/mongodb/` remain independently managed.
Database/server provisioning, Redis, Kafka, MongoDB, and MinIO are outside the PostgreSQL migration workflow.

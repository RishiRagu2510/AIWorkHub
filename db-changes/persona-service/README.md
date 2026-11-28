# Persona schema ownership

Persona shares `identity_tenant_db` and employee tables with IdentityTenant. The complete
`IdentitySchemaContext` in `../Database.Migrations/` owns migrations for this database.
Run `python3 Scripts/database/apply.py` to validate, or add `--apply` to migrate local databases.
Do not generate a second migration chain from `PersonaDbContext` for these shared tables.

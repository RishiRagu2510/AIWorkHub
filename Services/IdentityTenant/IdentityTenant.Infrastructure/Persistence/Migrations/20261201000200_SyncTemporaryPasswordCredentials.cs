using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IdentityTenant.Infrastructure.Persistence.Migrations;

[DbContext(typeof(IdentityTenantDbContext))]
[Migration("20261201000200_SyncTemporaryPasswordCredentials")]
public sealed class SyncTemporaryPasswordCredentials : Migration
{
    protected override void Up(MigrationBuilder builder) => builder.Sql("""
        ALTER TABLE local_credentials ADD COLUMN IF NOT EXISTS is_temporary boolean NOT NULL DEFAULT false;
        ALTER TABLE local_credentials ADD COLUMN IF NOT EXISTS must_change_password boolean NOT NULL DEFAULT false;
        ALTER TABLE local_credentials ADD COLUMN IF NOT EXISTS password_expires_at timestamp with time zone NULL;
        ALTER TABLE local_credentials ADD COLUMN IF NOT EXISTS temp_password_issued_at timestamp with time zone NULL;
        """);

    protected override void Down(MigrationBuilder builder) =>
        throw new NotSupportedException("Preserve temporary-password credential state; use a forward migration.");
}

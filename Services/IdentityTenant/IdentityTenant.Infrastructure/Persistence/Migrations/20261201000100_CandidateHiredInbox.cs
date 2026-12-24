using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IdentityTenant.Infrastructure.Persistence.Migrations;

[DbContext(typeof(IdentityTenantDbContext))]
[Migration("20261201000100_CandidateHiredInbox")]
public sealed class CandidateHiredInbox : Migration
{
    protected override void Up(MigrationBuilder builder) => builder.Sql(CareerMigrationSql.Read("029_candidate_hired_inbox.sql"));
    protected override void Down(MigrationBuilder builder) => throw new NotSupportedException("Preserve hiring deduplication records; use a forward migration.");
}

using Microsoft.EntityFrameworkCore;
using Npgsql;
using Recruitment.Domain.Entities;
using Recruitment.Infrastructure.Persistence;
using Testcontainers.PostgreSql;
using Xunit;

namespace Recruitment.Tests;

public sealed class RecruitmentPostgresSecurityTests
{
    [Fact]
    public async Task Migration_quarantines_legacy_rows_and_database_rejects_cross_tenant_links()
    {
        await using var postgres = new PostgreSqlBuilder("pgvector/pgvector:pg17").Build();
        await postgres.StartAsync();
        await using var connection = new NpgsqlConnection(postgres.GetConnectionString());
        await connection.OpenAsync();
        async Task Execute(string sql)
        {
            await using var command = new NpgsqlCommand(sql, connection);
            await command.ExecuteNonQueryAsync();
        }
        await Execute(await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "001_recruitment_schema.sql")));
        await Execute("INSERT INTO candidates(first_name,last_name,email) VALUES ('Legacy','Candidate','legacy@example.com')");
        await Execute(await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "002_tenant_isolation.sql")));
        var tenantA = new TenantContext.TenantContext(); tenantA.Set(42, 11, []);
        var tenantB = new TenantContext.TenantContext(); tenantB.Set(43, 22, []);
        var options = new DbContextOptionsBuilder<RecruitmentDbContext>().UseNpgsql(postgres.GetConnectionString()).Options;
        await using var a = new RecruitmentDbContext(options, tenantA);
        await using var b = new RecruitmentDbContext(options, tenantB);
        Assert.Empty(await a.Candidates.ToListAsync());
        Assert.Empty(await b.Candidates.ToListAsync());
        var candidateA = new Candidate("A", "Candidate", "shared@example.com", null, null, null, null, 1);
        var candidateB = new Candidate("B", "Candidate", "shared@example.com", null, null, null, null, 1);
        a.Add(candidateA); await a.SaveChangesAsync();
        b.Add(candidateB); await b.SaveChangesAsync(); // same email is allowed in different tenants
        Assert.Null(await b.Candidates.SingleOrDefaultAsync(c => c.Id == candidateA.Id));
        Assert.Single(await b.Candidates.ToListAsync());
        var demand = new Demand("B", "Description", null, null, 1, "Mid", "Remote",
            Recruitment.Domain.Enums.EmploymentType.FullTime, Recruitment.Domain.Enums.DemandPriority.Medium, null);
        demand.AddSkill("C#", true, 1, 3);
        b.Add(demand); await b.SaveChangesAsync();
        Assert.Equal(22, (await b.DemandSkills.SingleAsync()).TenantId);
        b.Applications.Add(new Recruitment.Domain.Entities.Application(candidateA.Id, demand.Id, null));
        var error = await Assert.ThrowsAsync<DbUpdateException>(() => b.SaveChangesAsync());
        Assert.Equal(PostgresErrorCodes.ForeignKeyViolation, Assert.IsType<PostgresException>(error.InnerException).SqlState);
        b.ChangeTracker.Clear();
        // B cannot update a detached record belonging to A, even if its tenant is forged as B.
        var forged = new Candidate("Forged", "Candidate", "shared@example.com", null, null, null, null, 1);
        typeof(Recruitment.Domain.Common.Entity).GetProperty("Id")!.SetValue(forged, candidateA.Id);
        typeof(Recruitment.Domain.Common.Entity).GetProperty("TenantId")!.SetValue(forged, 22L);
        b.Attach(forged);
        forged.UpdateProfile("attacker", null, null, 1);
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => b.SaveChangesAsync());
        a.ChangeTracker.Clear();
        Assert.Null((await a.Candidates.SingleAsync(c => c.Id == candidateA.Id)).Phone);
    }
}

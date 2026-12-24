using Microsoft.EntityFrameworkCore;
using Recruitment.Domain.Common;
using TenantContext;
using Recruitment.Application.Abstractions.Persistence;
using Recruitment.Domain.Entities;

namespace Recruitment.Infrastructure.Persistence;

public sealed class RecruitmentDbContext : DbContext, IRecruitmentDbContext
{
    private readonly ITenantContext _tenant;
    public long CurrentTenantId => _tenant.IsAuthenticated ? _tenant.TenantId : 0;

    public RecruitmentDbContext(DbContextOptions<RecruitmentDbContext> options, ITenantContext tenant)
        : base(options)
    {
        _tenant = tenant;
    }

    public DbSet<Recruitment.Domain.Messaging.HiringOutboxMessage> HiringOutbox => Set<Recruitment.Domain.Messaging.HiringOutboxMessage>();
    public DbSet<Demand> Demands => Set<Demand>();
    public DbSet<DemandSkill> DemandSkills => Set<DemandSkill>();
    public DbSet<BenchNomination> BenchNominations => Set<BenchNomination>();
    public DbSet<JobPosting> JobPostings => Set<JobPosting>();
    public DbSet<Candidate> Candidates => Set<Candidate>();
    public DbSet<Recruitment.Domain.Entities.Application> Applications => Set<Recruitment.Domain.Entities.Application>();
    public DbSet<Interview> Interviews => Set<Interview>();
    public DbSet<Offer> Offers => Set<Offer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Enable pgvector extension in PostgreSQL for AI skill embeddings
        modelBuilder.HasPostgresExtension("vector");

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RecruitmentDbContext).Assembly);
        ConfigureTenant<Recruitment.Domain.Messaging.HiringOutboxMessage>(modelBuilder);
        ConfigureTenant<Demand>(modelBuilder);
        ConfigureTenant<DemandSkill>(modelBuilder);
        ConfigureTenant<BenchNomination>(modelBuilder);
        ConfigureTenant<JobPosting>(modelBuilder);
        ConfigureTenant<Candidate>(modelBuilder);
        ConfigureTenant<Recruitment.Domain.Entities.Application>(modelBuilder);
        ConfigureTenant<Interview>(modelBuilder);
        ConfigureTenant<Offer>(modelBuilder);
    }

    private void ConfigureTenant<T>(ModelBuilder modelBuilder) where T : Entity
    {
        var entity = modelBuilder.Entity<T>();
        entity.Property(e => e.TenantId).HasColumnName("tenant_id");
        entity.HasIndex(e => new { e.TenantId, e.Id }).IsUnique();
        entity.HasQueryFilter(e => CurrentTenantId > 0 && e.TenantId == CurrentTenantId);
        // Include tenant in updates/deletes as well as reads, including detached entities.
        entity.Property(e => e.TenantId).IsConcurrencyToken();
    }

    private void GuardWrites()
    {
        if (CurrentTenantId <= 0)
        {
            var entries = ChangeTracker.Entries<Entity>()
                .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
                .ToList();
            if (entries.Count == 0 || entries.Any(e => e.Entity.TenantId <= 0))
                throw new UnauthorizedAccessException("A tenant context is required.");
            return;
        }
        foreach (var entry in ChangeTracker.Entries<Entity>())
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Entity.TenantId != 0 && entry.Entity.TenantId != CurrentTenantId)
                    throw new UnauthorizedAccessException("Cannot write another tenant's data.");
                entry.Property(e => e.TenantId).CurrentValue = CurrentTenantId;
            }
            else if (entry.State is EntityState.Modified or EntityState.Deleted)
            {
                if (entry.Entity.TenantId != CurrentTenantId ||
                    entry.Property(e => e.TenantId).OriginalValue != CurrentTenantId)
                    throw new UnauthorizedAccessException("Cannot write another tenant's data.");
            }
        }
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        GuardWrites();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        GuardWrites();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }
}

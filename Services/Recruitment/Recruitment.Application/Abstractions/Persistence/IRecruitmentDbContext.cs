using Microsoft.EntityFrameworkCore;
using Recruitment.Domain.Entities;

namespace Recruitment.Application.Abstractions.Persistence;

public interface IRecruitmentDbContext
{
    DbSet<Recruitment.Domain.Messaging.HiringOutboxMessage> HiringOutbox { get; }
    DbSet<Demand> Demands { get; }
    DbSet<DemandSkill> DemandSkills { get; }
    DbSet<BenchNomination> BenchNominations { get; }
    DbSet<JobPosting> JobPostings { get; }
    DbSet<Candidate> Candidates { get; }
    DbSet<Recruitment.Domain.Entities.Application> Applications { get; }
    DbSet<Interview> Interviews { get; }
    DbSet<Offer> Offers { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

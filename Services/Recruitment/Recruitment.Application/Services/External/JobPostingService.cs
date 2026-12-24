using Microsoft.EntityFrameworkCore;
using Recruitment.Application.Abstractions.Persistence;
using Recruitment.Contracts;
using Recruitment.Domain.Entities;
using Recruitment.Domain.Enums;

namespace Recruitment.Application.Services;

public class JobPostingService : IJobPostingService
{
    private readonly IRecruitmentDbContext _context;

    public JobPostingService(IRecruitmentDbContext context)
    {
        _context = context;
    }

    public async Task<JobPostingResponse> CreateJobPostingAsync(CreateJobPostingRequest request, CancellationToken ct = default)
    {
        var demand = await _context.Demands.FirstOrDefaultAsync(d => d.Id == request.DemandId, ct);
        if (demand == null)
            throw new KeyNotFoundException($"Demand {request.DemandId} not found.");

        if (demand.Status != DemandStatus.OpenExternal && demand.Status != DemandStatus.Approved)
            throw new InvalidOperationException($"Demand must be in OpenExternal status to create a job posting (Current: {demand.Status}).");

        var posting = new JobPosting(
            request.DemandId,
            request.JobTitle,
            request.Description,
            request.Location,
            request.EmploymentType,
            request.RequiredSkills);

        _context.JobPostings.Add(posting);
        await _context.SaveChangesAsync(ct);

        return MapToResponse(posting);
    }

    public async Task<JobPostingResponse> PublishJobPostingAsync(long jobPostingId, CancellationToken ct = default)
    {
        var posting = await _context.JobPostings.FirstOrDefaultAsync(p => p.Id == jobPostingId, ct);
        if (posting == null)
            throw new KeyNotFoundException($"Job posting {jobPostingId} not found.");

        posting.Publish();
        await _context.SaveChangesAsync(ct);

        return MapToResponse(posting);
    }

    public async Task<IReadOnlyList<JobPostingResponse>> GetPendingJobsAsync(CancellationToken ct = default)
    {
        var postings = await _context.JobPostings
            .Where(p => p.Status == JobPostingStatus.Draft)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(ct);

        return postings.Select(p => MapToResponse(p)).ToList();
    }

    public async Task<IReadOnlyList<JobPostingResponse>> GetPublishedJobsAsync(CancellationToken ct = default)
    {
        var postings = await _context.JobPostings
            .IgnoreQueryFilters()
            .Where(p => p.Status == JobPostingStatus.Published)
            .OrderByDescending(p => p.PublishedAt)
            .ToListAsync(ct);

        var demandIds = postings
            .Select(p => p.DemandId)
            .Distinct()
            .ToList();

        var demandsById = demandIds.Count == 0
            ? new Dictionary<long, (string Skills, string? ExperienceLevel)>()
            : await _context.Demands
                .IgnoreQueryFilters()
                .Include(d => d.Skills)
                .Where(d => demandIds.Contains(d.Id))
                .ToDictionaryAsync(
                    d => d.Id,
                    d => (
                        Skills: string.Join(", ", d.Skills.Select(s => s.SkillName).Where(n => !string.IsNullOrWhiteSpace(n))),
                        ExperienceLevel: d.ExperienceLevel
                    ),
                    ct);

        return postings
            .Select(p =>
            {
                demandsById.TryGetValue(p.DemandId, out var demandInfo);
                return MapToResponse(p, demandInfo.Skills, demandInfo.ExperienceLevel);
            })
            .ToList();
    }

    public async Task<JobPostingResponse?> GetJobPostingByIdAsync(long id, CancellationToken ct = default)
    {
        var posting = await _context.JobPostings
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.Id == id, ct);
        if (posting == null) return null;

        string? fallbackSkills = null;
        string? experienceLevel = null;
        var demand = await _context.Demands
            .IgnoreQueryFilters()
            .Include(d => d.Skills)
            .FirstOrDefaultAsync(d => d.Id == posting.DemandId, ct);
        if (demand != null)
        {
            fallbackSkills = string.Join(", ", demand.Skills.Select(s => s.SkillName).Where(n => !string.IsNullOrWhiteSpace(n)));
            experienceLevel = demand.ExperienceLevel;
        }

        return MapToResponse(posting, fallbackSkills, experienceLevel);
    }

    private static JobPostingResponse MapToResponse(JobPosting p, string? fallbackSkills = null, string? experienceLevel = null) =>
        new(
            p.Id,
            p.DemandId,
            p.JobTitle,
            p.Description,
            p.Location,
            p.EmploymentType,
            string.IsNullOrWhiteSpace(p.RequiredSkills) ? (fallbackSkills ?? string.Empty) : p.RequiredSkills,
            p.Status.ToString(),
            p.PublishedAt,
            p.PublicUrl,
            p.CreatedAt,
            experienceLevel);
}

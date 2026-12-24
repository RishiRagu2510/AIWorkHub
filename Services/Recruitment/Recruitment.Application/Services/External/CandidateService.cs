using Microsoft.EntityFrameworkCore;
using Recruitment.Application.Abstractions.Persistence;
using Recruitment.Contracts;
using Recruitment.Domain.Entities;

namespace Recruitment.Application.Services;

public class CandidateService : ICandidateService
{
    private readonly IRecruitmentDbContext _context;

    public CandidateService(IRecruitmentDbContext context)
    {
        _context = context;
    }

    public async Task<CandidateResponse> CreateCandidateAsync(CreateCandidateRequest request, CancellationToken ct = default)
    {
        var existing = await _context.Candidates.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Email == request.Email, ct);
        if (existing != null)
        {
            existing.UpdateProfile(request.Phone, request.CurrentCompany, request.CurrentDesignation, request.TotalExperienceYears);
            if (!string.IsNullOrWhiteSpace(request.ResumeUrl) || !string.IsNullOrWhiteSpace(request.ExtractedSkills))
            {
                var mergedSkills = string.Join(", ",
                    (existing.ExtractedSkills ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Concat((request.ExtractedSkills ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    .Distinct(StringComparer.OrdinalIgnoreCase));
                existing.SetResume(
                    !string.IsNullOrWhiteSpace(request.ResumeUrl) ? request.ResumeUrl : existing.ResumeUrl,
                    string.IsNullOrWhiteSpace(mergedSkills) ? null : mergedSkills);
            }
            await _context.SaveChangesAsync(ct);
            return MapToResponse(existing);
        }

        var candidate = new Candidate(
            request.FirstName,
            request.LastName,
            request.Email,
            request.Phone,
            request.ResumeUrl,
            request.CurrentCompany,
            request.CurrentDesignation,
            request.TotalExperienceYears,
            request.ExtractedSkills);

        _context.Candidates.Add(candidate);
        if (candidate.TenantId <= 0)
        {
            var defaultTenantId = await _context.JobPostings
                .IgnoreQueryFilters()
                .Where(p => p.Status == Domain.Enums.JobPostingStatus.Published)
                .Select(p => p.TenantId)
                .FirstOrDefaultAsync(ct);
            ((DbContext)_context).Entry(candidate).Property(e => e.TenantId).CurrentValue = defaultTenantId > 0 ? defaultTenantId : 1;
        }
        await _context.SaveChangesAsync(ct);

        return MapToResponse(candidate);
    }

    public async Task<CandidateResponse?> GetCandidateByIdAsync(long id, CancellationToken ct = default)
    {
        var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.Id == id, ct);
        return candidate == null ? null : MapToResponse(candidate);
    }

    public async Task<IReadOnlyList<CandidateResponse>> SearchCandidatesAsync(string? search, int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var query = _context.Candidates.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.ToLower();
            query = query.Where(c => c.FirstName.ToLower().Contains(searchLower) ||
                                     c.LastName.ToLower().Contains(searchLower) ||
                                     c.Email.ToLower().Contains(searchLower) ||
                                     (c.ExtractedSkills != null && c.ExtractedSkills.ToLower().Contains(searchLower)));
        }

        var pageIndex = page > 0 ? page : 1;
        var limit = pageSize > 0 ? pageSize : 20;

        var items = await query
            .OrderByDescending(c => c.CreatedAt)
            .Skip((pageIndex - 1) * limit)
            .Take(limit)
            .ToListAsync(ct);

        return items.Select(MapToResponse).ToList();
    }

    private static CandidateResponse MapToResponse(Candidate c) =>
        new(
            c.Id,
            c.FirstName,
            c.LastName,
            c.Email,
            c.Phone,
            c.ResumeUrl,
            c.CurrentCompany,
            c.CurrentDesignation,
            c.TotalExperienceYears,
            c.ExtractedSkills,
            c.CreatedAt);
}

using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;
using Recruitment.Application.Abstractions.Persistence;
using Recruitment.Contracts;
using Recruitment.Domain.Entities;
using Recruitment.Domain.Enums;

namespace Recruitment.Application.Services;

public class DemandService : IDemandService
{
    private readonly IRecruitmentDbContext _context;
    private static readonly ConcurrentDictionary<(string Title, string Level), IReadOnlyList<string>> SkillSuggestionCache = new();

    public DemandService(IRecruitmentDbContext context)
    {
        _context = context;
    }

    public async Task<DemandResponse> CreateDemandAsync(CreateDemandRequest request, CancellationToken ct = default)
    {
        Enum.TryParse<EmploymentType>(request.EmploymentType, true, out var empType);
        Enum.TryParse<DemandPriority>(request.Priority, true, out var priority);

        var demand = new Demand(
            request.Title,
            request.Description,
            request.DepartmentId,
            request.ProjectId,
            request.Headcount,
            request.ExperienceLevel,
            request.Location,
            empType,
            priority,
            request.HiringManagerId,
            request.StartDate,
            request.TargetDate);

        if (request.BudgetCeiling.HasValue)
            demand.SetBudgetCeiling(request.BudgetCeiling);

        if (request.Skills != null)
        {
            foreach (var skill in request.Skills)
            {
                demand.AddSkill(skill.SkillName, skill.IsRequired, skill.MinYearsExperience, skill.Proficiency);
            }
        }

        _context.Demands.Add(demand);
        await _context.SaveChangesAsync(ct);

        return MapToResponse(demand);
    }

    public async Task<DemandResponse> UpdateDemandAsync(long id, CreateDemandRequest request, CancellationToken ct = default)
    {
        var demand = await _context.Demands
            .Include(d => d.Skills)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

        if (demand == null)
            throw new KeyNotFoundException($"Demand with ID {id} was not found.");

        Enum.TryParse<EmploymentType>(request.EmploymentType, true, out var empType);
        Enum.TryParse<DemandPriority>(request.Priority, true, out var priority);

        demand.UpdateDraft(
            request.Title,
            request.Description,
            request.DepartmentId,
            request.ProjectId,
            request.Headcount,
            request.ExperienceLevel,
            request.Location,
            empType,
            priority,
            request.StartDate,
            request.TargetDate);

        if (request.BudgetCeiling.HasValue)
            demand.SetBudgetCeiling(request.BudgetCeiling);

        if (request.BudgetCeiling.HasValue)
            demand.SetBudgetCeiling(request.BudgetCeiling);

        if (request.Skills != null)
        {
            demand.ClearSkills();
            foreach (var skill in request.Skills)
            {
                demand.AddSkill(skill.SkillName, skill.IsRequired, skill.MinYearsExperience, skill.Proficiency);
            }
        }

        await _context.SaveChangesAsync(ct);
        return MapToResponse(demand);
    }

    public async Task<DemandResponse> SubmitDemandAsync(long id, bool autoApprove = false, long? approverId = null, CancellationToken ct = default)
    {
        var demand = await _context.Demands
            .Include(d => d.Skills)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

        if (demand == null)
            throw new KeyNotFoundException($"Demand with ID {id} was not found.");

        demand.SubmitForApproval();
        if (autoApprove)
        {
            demand.ApproveStage(approverId ?? 0, "Auto-approved on PM submission");
        }
        else
        {
            demand.StartApprovalStage();
        }
        await _context.SaveChangesAsync(ct);

        return MapToResponse(demand);
    }

    public async Task<DemandResponse> ApproveDemandAsync(long id, long approverId, string? notes, string? searchType = null, CancellationToken ct = default)
    {
        var demand = await _context.Demands
            .Include(d => d.Skills)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

        if (demand == null)
            throw new KeyNotFoundException($"Demand with ID {id} was not found.");

        demand.Approve(approverId, notes);

        if (string.Equals(searchType, "External", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(searchType, "OpenExternal", StringComparison.OrdinalIgnoreCase))
        {
            demand.TransitionToOpenExternal();
        }
        else
        {
            // Transition to internal bench search by default as per TalentGrid business rule!
            demand.TransitionToInternalSearch();
        }

        await _context.SaveChangesAsync(ct);

        return MapToResponse(demand);
    }

    public async Task<DemandResponse> OpenExternalAsync(long id, CancellationToken ct = default)
    {
        var demand = await _context.Demands
            .Include(d => d.Skills)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

        if (demand == null)
            throw new KeyNotFoundException($"Demand with ID {id} was not found.");

        demand.TransitionToOpenExternal();
        await _context.SaveChangesAsync(ct);

        return MapToResponse(demand);
    }

    public async Task<DemandResponse?> GetDemandByIdAsync(long id, CancellationToken ct = default)
    {
        var demand = await _context.Demands
            .Include(d => d.Skills)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

        return demand == null ? null : MapToResponse(demand);
    }

    public async Task<IReadOnlyList<DemandResponse>> SearchDemandsAsync(DemandSearchRequest request, CancellationToken ct = default)
    {
        var query = _context.Demands.Include(d => d.Skills).AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var searchLower = request.Search.ToLower();
            query = query.Where(d => d.Title.ToLower().Contains(searchLower) || d.Description.ToLower().Contains(searchLower));
        }

        if (!string.IsNullOrWhiteSpace(request.Status) && Enum.TryParse<DemandStatus>(request.Status, true, out var status))
        {
            query = query.Where(d => d.Status == status);
        }

        if (request.DepartmentId.HasValue)
        {
            query = query.Where(d => d.DepartmentId == request.DepartmentId.Value);
        }

        if (request.ProjectId.HasValue)
        {
            query = query.Where(d => d.ProjectId == request.ProjectId.Value);
        }

        var page = request.Page > 0 ? request.Page : 1;
        var pageSize = request.PageSize > 0 ? request.PageSize : 20;

        var items = await query
            .OrderByDescending(d => d.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return items.Select(MapToResponse).ToList();
    }

    public async Task<int> ProcessExpiredInternalDemandsAsync(TimeSpan? timeout = null, CancellationToken ct = default)
    {
        var threshold = timeout ?? TimeSpan.FromDays(7);

        var demands = await _context.Demands
            .Where(d => d.Status == DemandStatus.InternalSearch)
            .ToListAsync(ct);

        var transitionedCount = 0;
        foreach (var demand in demands)
        {
            if (demand.CheckAndApplyAutoExternalTransition(threshold))
            {
                transitionedCount++;
            }
        }

        if (transitionedCount > 0)
        {
            await _context.SaveChangesAsync(ct);
        }

        return transitionedCount;
    }

    public async Task<bool> DeleteDemandAsync(long id, CancellationToken ct = default)
    {
        var demand = await _context.Demands
            .Include(d => d.Skills)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

        if (demand == null) return false;

        _context.Demands.Remove(demand);
        await _context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<DemandResponse> RejectDemandAsync(long id, string reason, CancellationToken ct = default)
    {
        var demand = await _context.Demands
            .Include(d => d.Skills)
            .FirstOrDefaultAsync(d => d.Id == id, ct)
            ?? throw new KeyNotFoundException($"Demand with ID {id} was not found.");

        demand.Reject(reason);
        await _context.SaveChangesAsync(ct);
        return MapToResponse(demand);
    }

    public async Task<DemandResponse> PutOnHoldAsync(long id, CancellationToken ct = default)
    {
        var demand = await _context.Demands
            .Include(d => d.Skills)
            .FirstOrDefaultAsync(d => d.Id == id, ct)
            ?? throw new KeyNotFoundException($"Demand with ID {id} was not found.");

        demand.PutOnHold();
        await _context.SaveChangesAsync(ct);
        return MapToResponse(demand);
    }

    public async Task<DemandResponse> ResumeDemandAsync(long id, string? targetStatus = null, CancellationToken ct = default)
    {
        var demand = await _context.Demands
            .Include(d => d.Skills)
            .FirstOrDefaultAsync(d => d.Id == id, ct)
            ?? throw new KeyNotFoundException($"Demand with ID {id} was not found.");

        demand.ResumeFromHold(targetStatus);
        await _context.SaveChangesAsync(ct);
        return MapToResponse(demand);
    }

    public async Task<DemandResponse> CloseDemandAsync(long id, string reason, CancellationToken ct = default)
    {
        var demand = await _context.Demands
            .Include(d => d.Skills)
            .FirstOrDefaultAsync(d => d.Id == id, ct)
            ?? throw new KeyNotFoundException($"Demand with ID {id} was not found.");

        demand.Close(reason);
        await _context.SaveChangesAsync(ct);
        return MapToResponse(demand);
    }

    public async Task<int> ProcessExpiredApprovalsAsync(TimeSpan? sla = null, CancellationToken ct = default)
    {
        var pendingDemands = await _context.Demands
            .Where(d => d.Status == DemandStatus.PendingApproval && !d.IsApprovalEscalated)
            .ToListAsync(ct);

        int escalatedCount = 0;
        foreach (var demand in pendingDemands)
        {
            if (demand.EscalateApprovalIfExpired(sla))
                escalatedCount++;
        }

        if (escalatedCount > 0)
            await _context.SaveChangesAsync(ct);

        return escalatedCount;
    }

    public async Task<DemandResponse> RecordFillAsync(long id, RecordDemandFillRequest request, CancellationToken ct = default)
    {
        var demand = await _context.Demands
            .Include(d => d.Skills)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

        if (demand == null)
            throw new KeyNotFoundException($"Demand with ID {id} was not found.");

        demand.RecordFill(request.Track, request.Count);
        await _context.SaveChangesAsync(ct);
        return MapToResponse(demand);
    }

    public Task<SuggestSkillsResponse> SuggestSkillsAsync(SuggestSkillsRequest request, CancellationToken ct = default)
    {
        var key = (request.Title.Trim().ToLowerInvariant(), request.ExperienceLevel.Trim().ToLowerInvariant());
        if (SkillSuggestionCache.TryGetValue(key, out var cached))
        {
            return Task.FromResult(new SuggestSkillsResponse(cached, FromCache: true));
        }

        var skills = new List<string>();
        var title = key.Item1;
        if (title.Contains("java") || title.Contains("spring"))
            skills.AddRange(["Java 17", "Spring Boot 3", "PostgreSQL", "Apache Kafka", "Docker"]);
        else if (title.Contains("react") || title.Contains("frontend") || title.Contains("ui"))
            skills.AddRange(["TypeScript", "React 18", "CSS", "REST APIs", "Accessibility"]);
        else if (title.Contains("data") || title.Contains("ai") || title.Contains("ml"))
            skills.AddRange(["Python", "pgvector", "RAG", "LLM Integration", "SQL"]);
        else if (title.Contains("devops") || title.Contains("cloud") || title.Contains("sre"))
            skills.AddRange(["Kubernetes", "Docker", "GitHub Actions", "OpenTelemetry", "Terraform"]);
        else
            skills.AddRange(["TypeScript", "SQL", "REST APIs", "Git", "Unit Testing"]);

        if (key.Item2.Contains("senior") || key.Item2.Contains("lead"))
            skills.Add("System Design");

        IReadOnlyList<string> result = skills.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        SkillSuggestionCache[key] = result;
        return Task.FromResult(new SuggestSkillsResponse(result, FromCache: false));
    }

    public async Task<TimeToFillPredictionResponse> PredictTimeToFillAsync(long id, CancellationToken ct = default)
    {
        var demand = await _context.Demands
            .Include(d => d.Skills)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

        if (demand == null)
            throw new KeyNotFoundException($"Demand with ID {id} was not found.");

        var historicalCount = await _context.Demands
            .CountAsync(d => d.Status == DemandStatus.Filled || d.Status == DemandStatus.Closed, ct);

        int baseDays = demand.Priority switch
        {
            DemandPriority.Critical => 14,
            DemandPriority.High => 21,
            DemandPriority.Medium => 30,
            _ => 40
        };

        int skillFactor = Math.Min(demand.Skills.Count * 2, 14);
        int headcountFactor = Math.Max(0, (demand.Headcount - 1) * 5);
        int estimated = baseDays + skillFactor + headcountFactor;
        int minDays = Math.Max(7, estimated - 5);
        int maxDays = estimated + 7;
        string confidence = historicalCount >= 5 ? "High" : historicalCount >= 1 ? "Medium" : "Low";

        return new TimeToFillPredictionResponse(
            estimated,
            minDays,
            maxDays,
            confidence,
            $"Estimated from priority ({demand.Priority}), {demand.Skills.Count} required skills, headcount {demand.Headcount}, and {historicalCount} historical closed/filled demands.");
    }

    private static DemandResponse MapToResponse(Demand d)
    {
        var skillResponses = d.Skills
            .Select(s => new DemandSkillResponse(s.Id, s.SkillName, s.IsRequired, s.MinYearsExperience, s.Proficiency))
            .ToList();

        return new DemandResponse(
            d.Id,
            d.Title,
            d.Description,
            d.DepartmentId,
            d.ProjectId,
            d.Headcount,
            d.ExperienceLevel,
            d.Location,
            d.EmploymentType.ToString(),
            d.Priority.ToString(),
            d.StartDate,
            d.TargetDate,
            d.Status.ToString(),
            d.HiringManagerId,
            d.ApprovedById,
            d.ApprovedAt,
            d.ApprovalNotes,
            d.InternalSearchStartedAt,
            d.CreatedAt,
            skillResponses,
            d.BudgetCeiling,
            d.InternalFilledCount,
            d.ExternalFilledCount,
            d.ApprovalStage,
            d.IsApprovalEscalated);
    }
}

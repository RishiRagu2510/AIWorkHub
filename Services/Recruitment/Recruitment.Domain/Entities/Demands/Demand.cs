using Recruitment.Domain.Common;
using Recruitment.Domain.Enums;

namespace Recruitment.Domain.Entities;

public class Demand : Entity
{
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public long? DepartmentId { get; private set; }
    public long? ProjectId { get; private set; }
    public int Headcount { get; private set; } = 1;
    public string ExperienceLevel { get; private set; } = "Mid";
    public string Location { get; private set; } = "Remote";
    public EmploymentType EmploymentType { get; private set; } = EmploymentType.FullTime;
    public DemandPriority Priority { get; private set; } = DemandPriority.Medium;
    public string? StartDate { get; private set; }
    public string? TargetDate { get; private set; }
    public DemandStatus Status { get; private set; } = DemandStatus.Draft;
    public long? HiringManagerId { get; private set; }
    public long? ApprovedById { get; private set; }
    public DateTimeOffset? ApprovedAt { get; private set; }
    public string? ApprovalNotes { get; private set; }
    public DateTimeOffset? InternalSearchStartedAt { get; private set; }
    public string? ClosureReason { get; private set; }
    public decimal? BudgetCeiling { get; private set; }
    public int InternalFilledCount { get; private set; }
    public int ExternalFilledCount { get; private set; }
    public string ApprovalStage { get; private set; } = "None";
    public DateTimeOffset? ApprovalStageStartedAt { get; private set; }
    public bool IsApprovalEscalated { get; private set; }

    private readonly List<DemandSkill> _skills = new();
    public IReadOnlyCollection<DemandSkill> Skills => _skills.AsReadOnly();

    protected Demand() { }

    public Demand(
        string title,
        string description,
        long? departmentId,
        long? projectId,
        int headcount,
        string experienceLevel,
        string location,
        EmploymentType employmentType,
        DemandPriority priority,
        long? hiringManagerId,
        string? startDate = null,
        string? targetDate = null)
    {
        Title = title;
        Description = description;
        DepartmentId = departmentId;
        ProjectId = projectId;
        Headcount = headcount > 0 ? headcount : 1;
        ExperienceLevel = experienceLevel;
        Location = location;
        EmploymentType = employmentType;
        Priority = priority;
        HiringManagerId = hiringManagerId;
        StartDate = startDate;
        TargetDate = targetDate;
        Status = DemandStatus.Draft;
    }

    public void AddSkill(string skillName, bool isRequired, int minYearsExperience, int proficiency)
    {
        _skills.Add(new DemandSkill(Id, skillName, isRequired, minYearsExperience, proficiency));
        Touch();
    }

    public void UpdateDraft(
        string title,
        string description,
        long? departmentId,
        long? projectId,
        int headcount,
        string experienceLevel,
        string location,
        EmploymentType employmentType,
        DemandPriority priority,
        string? startDate = null,
        string? targetDate = null)
    {
        if (Status != DemandStatus.Draft)
            throw new InvalidOperationException("Only Draft demands can be edited.");

        Title = title;
        Description = description;
        DepartmentId = departmentId;
        ProjectId = projectId;
        Headcount = headcount;
        ExperienceLevel = experienceLevel;
        Location = location;
        EmploymentType = employmentType;
        Priority = priority;
        StartDate = startDate;
        TargetDate = targetDate;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void ClearSkills() => _skills.Clear();

    public void SubmitForApproval()
    {
        if (Status != DemandStatus.Draft)
            throw new InvalidOperationException($"Demand in status '{Status}' cannot be submitted for approval.");

        Status = DemandStatus.PendingApproval;
        Touch();
    }

    public void Approve(long approverId, string? notes = null)
    {
        if (Status != DemandStatus.PendingApproval && Status != DemandStatus.Draft)
            throw new InvalidOperationException($"Demand in status '{Status}' cannot be approved.");

        Status = DemandStatus.Approved;
        ApprovedById = approverId;
        ApprovedAt = DateTimeOffset.UtcNow;
        ApprovalNotes = notes;
        Touch();
    }

    public void TransitionToInternalSearch()
    {
        if (Status != DemandStatus.Approved)
            throw new InvalidOperationException($"Demand must be Approved before transitioning to Internal Search.");

        Status = DemandStatus.InternalSearch;
        InternalSearchStartedAt = DateTimeOffset.UtcNow;
        Touch();
    }

    public bool CheckAndApplyAutoExternalTransition(TimeSpan? timeout = null)
    {
        var threshold = timeout ?? TimeSpan.FromDays(7);
        var searchStart = InternalSearchStartedAt ?? UpdatedAt;
        if (Status == DemandStatus.InternalSearch && DateTimeOffset.UtcNow - searchStart >= threshold)
        {
            TransitionToOpenExternal();
            return true;
        }
        return false;
    }

    public void SetInternalSearchStartedAtForTesting(DateTimeOffset timestamp)
    {
        InternalSearchStartedAt = timestamp;
    }

    public void TransitionToOpenExternal()
    {
        if (Status != DemandStatus.InternalSearch && Status != DemandStatus.Approved)
            throw new InvalidOperationException($"Demand must be in InternalSearch or Approved status before opening externally.");

        Status = DemandStatus.OpenExternal;
        Touch();
    }

    public void MarkFilled(string? workflowStatus = null)
    {
        Status = DemandStatus.Closed;
        ClosureReason = string.IsNullOrWhiteSpace(workflowStatus) ? "Hired" : workflowStatus;
        Touch();
    }

    public void Close(string reason)
    {
        Status = DemandStatus.Closed;
        ClosureReason = reason;
        Touch();
    }

    public void SetBudgetCeiling(decimal? budgetCeiling)
    {
        BudgetCeiling = budgetCeiling;
        Touch();
    }

    public void RecordFill(string track, int count = 1)
    {
        if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count), "Fill count must be positive.");

        if (string.Equals(track, "Internal", StringComparison.OrdinalIgnoreCase))
            InternalFilledCount += count;
        else if (string.Equals(track, "External", StringComparison.OrdinalIgnoreCase))
            ExternalFilledCount += count;
        else
            throw new ArgumentException("Track must be 'Internal' or 'External'.", nameof(track));

        if (InternalFilledCount + ExternalFilledCount >= Headcount)
        {
            Status = DemandStatus.Filled;
            ClosureReason = InternalFilledCount > 0 && ExternalFilledCount > 0
                ? "FILLED_SPLIT"
                : InternalFilledCount > 0 ? "FILLED_INTERNAL" : "FILLED_EXTERNAL";
        }
        Touch();
    }

    public void StartApprovalStage()
    {
        ApprovalStage = "DepartmentLead";
        ApprovalStageStartedAt = DateTimeOffset.UtcNow;
        IsApprovalEscalated = false;
        Touch();
    }

    public bool ApproveStage(long approverId, string? notes, string? searchType = null)
    {
        if (Status != DemandStatus.PendingApproval)
            throw new InvalidOperationException("Demand must be in PendingApproval status.");

        if (string.Equals(ApprovalStage, "DepartmentLead", StringComparison.OrdinalIgnoreCase))
        {
            ApprovalStage = "Finance";
            ApprovalStageStartedAt = DateTimeOffset.UtcNow;
            IsApprovalEscalated = false;
            ApprovedById = approverId;
            ApprovalNotes = notes;
            Touch();
            return false;
        }

        ApprovalStage = "Completed";
        ApprovalStageStartedAt = null;
        IsApprovalEscalated = false;
        ApprovedById = approverId;
        ApprovedAt = DateTimeOffset.UtcNow;
        ApprovalNotes = notes;
        if (string.Equals(searchType, "External", StringComparison.OrdinalIgnoreCase))
        {
            Status = DemandStatus.OpenExternal;
        }
        else
        {
            Status = DemandStatus.InternalSearch;
            InternalSearchStartedAt = DateTimeOffset.UtcNow;
        }
        Touch();
        return true;
    }

    public bool EscalateApprovalIfExpired(TimeSpan? sla = null)
    {
        var threshold = sla ?? TimeSpan.FromHours(72);
        if (Status == DemandStatus.PendingApproval &&
            !IsApprovalEscalated &&
            ApprovalStageStartedAt.HasValue &&
            DateTimeOffset.UtcNow - ApprovalStageStartedAt.Value >= threshold)
        {
            IsApprovalEscalated = true;
            Status = DemandStatus.Closed;
            ClosureReason = "SLA_EXPIRED";
            Touch();
            return true;
        }
        return false;
    }

    public void Reject(string reason)
    {
        if (Status != DemandStatus.PendingApproval)
            throw new InvalidOperationException("Only demands in PendingApproval status can be rejected.");
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Rejection reason is required.", nameof(reason));

        Status = DemandStatus.Closed;
        ClosureReason = reason;
        ApprovalNotes = reason;
        Touch();
    }

    public void PutOnHold()
    {
        if (Status != DemandStatus.InternalSearch && Status != DemandStatus.OpenExternal)
            throw new InvalidOperationException("Only demands in InternalSearch or OpenExternal status can be put on hold.");

        Status = DemandStatus.OnHold;
        Touch();
    }

    public void ResumeFromHold(string? targetStatus = null)
    {
        if (Status != DemandStatus.OnHold)
            throw new InvalidOperationException("Only demands in OnHold status can be resumed.");

        Status = string.Equals(targetStatus, "OpenExternal", StringComparison.OrdinalIgnoreCase)
            ? DemandStatus.OpenExternal
            : DemandStatus.InternalSearch;
        Touch();
    }
}

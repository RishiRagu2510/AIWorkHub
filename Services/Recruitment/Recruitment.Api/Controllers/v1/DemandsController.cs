using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Recruitment.Application.Services;
using Recruitment.Contracts;

namespace Recruitment.Api.Controllers.v1;

[ApiController]
[Route("api/v1/[controller]")]
public class DemandsController : ControllerBase
{
    private readonly IDemandService _demandService;
    private readonly IBenchService _benchService;

    public DemandsController(IDemandService demandService, IBenchService benchService)
    {
        _demandService = demandService;
        _benchService = benchService;
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<DemandResponse>> UpdateDemand([FromRoute] long id, [FromBody] CreateDemandRequest request, CancellationToken ct)
    {
        var response = await _demandService.UpdateDemandAsync(id, request, ct);
        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<DemandResponse>> CreateDemand([FromBody] CreateDemandRequest request, CancellationToken ct)
    {
        var response = await _demandService.CreateDemandAsync(request, ct);
        return CreatedAtAction(nameof(GetDemandById), new { id = response.Id }, response);
    }

    [Authorize(Policy = "EmployeeInternalAccess")]
    [HttpGet("{id:long}")]
    public async Task<ActionResult<DemandResponse>> GetDemandById([FromRoute] long id, CancellationToken ct)
    {
        var response = await _demandService.GetDemandByIdAsync(id, ct);
        if (response == null)
        {
            return NotFound(new { message = $"Demand with ID {id} was not found." });
        }
        if (IsEmployeeOnly() && !string.Equals(response.Status, "InternalSearch", StringComparison.OrdinalIgnoreCase))
        {
            return Forbid();
        }
        return Ok(response);
    }

    [Authorize(Policy = "EmployeeInternalAccess")]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DemandResponse>>> SearchDemands([FromQuery] DemandSearchRequest request, CancellationToken ct)
    {
        var effectiveRequest = IsEmployeeOnly()
            ? request with { Status = "InternalSearch" }
            : request;
        var responses = await _demandService.SearchDemandsAsync(effectiveRequest, ct);
        return Ok(responses);
    }

    [Authorize(Policy = "EmployeeInternalAccess")]
    [HttpPost("{id:long}/apply")]
    public async Task<ActionResult<NominationResponse>> ApplyToInternalDemand([FromRoute] long id, [FromBody] ApproveDemandRequest? request, CancellationToken ct)
    {
        var demand = await _demandService.GetDemandByIdAsync(id, ct);
        if (demand == null)
        {
            return NotFound(new { message = $"Demand with ID {id} was not found." });
        }
        if (!string.Equals(demand.Status, "InternalSearch", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new { message = "Employees can only apply to demands in InternalSearch status." });
        }

        long employeeId = long.Parse(User.FindFirst(Authentication.AiWorkHubClaimTypes.UserId)!.Value);
        string employeeName = User.Identity?.Name ?? $"Employee {employeeId}";
        string employeeEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? $"employee{employeeId}@internal.local";
        var nomination = await _benchService.NominateBenchCandidateAsync(
            new NominateBenchRequest(id, employeeId, employeeName, employeeEmail, 100m, request?.Notes ?? "Self-applied by employee"),
            ct);
        return Ok(nomination);
    }

    [HttpPost("{id:long}/submit")]
    public async Task<ActionResult<DemandResponse>> SubmitDemand([FromRoute] long id, CancellationToken ct)
    {
        var roles = User.FindAll(Authentication.AiWorkHubClaimTypes.Role).Select(c => c.Value).ToList();
        bool isPm = roles.Any(r => string.Equals(r, "PORTFOLIO_MANAGER", StringComparison.OrdinalIgnoreCase) ||
                                   string.Equals(r, "PM", StringComparison.OrdinalIgnoreCase));
        long? userId = long.TryParse(User.FindFirst(Authentication.AiWorkHubClaimTypes.UserId)?.Value, out var uid) ? uid : null;
        var response = await _demandService.SubmitDemandAsync(id, isPm, userId, ct);
        return Ok(response);
    }

    [Microsoft.AspNetCore.Authorization.Authorize(Policy = "RecruitmentApprove")]
    [HttpPost("{id:long}/approve")]
    public async Task<ActionResult<DemandResponse>> ApproveDemand([FromRoute] long id, [FromBody] ApproveDemandRequest? request, CancellationToken ct)
    {
        long approverId = long.Parse(User.FindFirst(Authentication.AiWorkHubClaimTypes.UserId)!.Value);
        var response = await _demandService.ApproveDemandAsync(id, approverId, request?.Notes, request?.SearchType, ct);
        return Ok(response);
    }

    [HttpPost("{id:long}/open-external")]
    public async Task<ActionResult<DemandResponse>> OpenExternal([FromRoute] long id, CancellationToken ct)
    {
        var response = await _demandService.OpenExternalAsync(id, ct);
        return Ok(response);
    }

    [HttpPost("process-expired-internal")]
    public async Task<ActionResult> ProcessExpiredInternalDemands([FromQuery] int? daysThreshold, CancellationToken ct)
    {
        var timeout = daysThreshold.HasValue ? TimeSpan.FromDays(daysThreshold.Value) : TimeSpan.FromDays(7);
        var transitionedCount = await _demandService.ProcessExpiredInternalDemandsAsync(timeout, ct);
        return Ok(new { transitionedCount, message = $"Successfully evaluated internal search demands and transitioned {transitionedCount} to OpenExternal." });
    }

    [HttpPost("process-expired-approvals")]
    public async Task<ActionResult> ProcessExpiredApprovals([FromQuery] int? hoursThreshold, CancellationToken ct)
    {
        var sla = hoursThreshold.HasValue ? TimeSpan.FromHours(hoursThreshold.Value) : TimeSpan.FromHours(72);
        var escalatedCount = await _demandService.ProcessExpiredApprovalsAsync(sla, ct);
        return Ok(new { escalatedCount, message = $"Evaluated pending approvals and escalated {escalatedCount} expired demands." });
    }

    [HttpPost("{id:long}/fills")]
    public async Task<ActionResult<DemandResponse>> RecordFill([FromRoute] long id, [FromBody] RecordDemandFillRequest request, CancellationToken ct)
    {
        var response = await _demandService.RecordFillAsync(id, request, ct);
        return Ok(response);
    }

    [HttpPost("suggest-skills")]
    public async Task<ActionResult<SuggestSkillsResponse>> SuggestSkills([FromBody] SuggestSkillsRequest request, CancellationToken ct)
    {
        var response = await _demandService.SuggestSkillsAsync(request, ct);
        return Ok(response);
    }

    [HttpGet("{id:long}/predict-time-to-fill")]
    public async Task<ActionResult<TimeToFillPredictionResponse>> PredictTimeToFill([FromRoute] long id, CancellationToken ct)
    {
        var response = await _demandService.PredictTimeToFillAsync(id, ct);
        return Ok(response);
    }

    [HttpPost("{id:long}/reject")]
    public async Task<ActionResult<DemandResponse>> RejectDemand([FromRoute] long id, [FromBody] RejectDemandRequest request, CancellationToken ct)
    {
        var response = await _demandService.RejectDemandAsync(id, request.Reason, ct);
        return Ok(response);
    }

    [HttpPost("{id:long}/hold")]
    public async Task<ActionResult<DemandResponse>> PutOnHold([FromRoute] long id, CancellationToken ct)
    {
        var response = await _demandService.PutOnHoldAsync(id, ct);
        return Ok(response);
    }

    [HttpPost("{id:long}/resume")]
    public async Task<ActionResult<DemandResponse>> ResumeDemand([FromRoute] long id, [FromBody] ResumeDemandRequest? request, CancellationToken ct)
    {
        var response = await _demandService.ResumeDemandAsync(id, request?.TargetStatus, ct);
        return Ok(response);
    }

    [HttpPost("{id:long}/close")]
    public async Task<ActionResult<DemandResponse>> CloseDemand([FromRoute] long id, [FromBody] CloseDemandRequest request, CancellationToken ct)
    {
        var response = await _demandService.CloseDemandAsync(id, request.Reason, ct);
        return Ok(response);
    }

    [HttpDelete("{id:long}")]
    public async Task<ActionResult> DeleteDemand([FromRoute] long id, CancellationToken ct)
    {
        var deleted = await _demandService.DeleteDemandAsync(id, ct);
        if (!deleted)
        {
            return NotFound(new { message = $"Demand with ID {id} was not found." });
        }
        return NoContent();
    }

    private bool IsEmployeeOnly()
    {
        var roles = User.FindAll(Authentication.AiWorkHubClaimTypes.Role).Select(c => c.Value).ToList();
        return roles.Contains("EMPLOYEE", StringComparer.OrdinalIgnoreCase) &&
               !roles.Any(r => new[] { "OWNER", "ADMIN", "Administrator", "TALENT_ACQUISITION", "Talent Acquisition", "PORTFOLIO_MANAGER", "TA_MANAGER", "RECRUITER" }
                   .Contains(r, StringComparer.OrdinalIgnoreCase));
    }
}

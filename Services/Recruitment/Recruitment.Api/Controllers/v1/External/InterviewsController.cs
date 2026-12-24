using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Recruitment.Application.Services;
using Recruitment.Contracts;

namespace Recruitment.Api.Controllers.v1;

[ApiController]
[Route("api/v1/[controller]")]
public class InterviewsController : ControllerBase
{
    private readonly IInterviewService _interviewService;

    public InterviewsController(IInterviewService interviewService)
    {
        _interviewService = interviewService;
    }

    [HttpPost("schedule")]
    public async Task<ActionResult<InterviewResponse>> Schedule([FromBody] ScheduleInterviewRequest request, CancellationToken ct)
    {
        var response = await _interviewService.ScheduleInterviewAsync(request, ct);
        return CreatedAtAction(nameof(GetInterviewsByApplication), new { applicationId = response.ApplicationId }, response);
    }

    [HttpPost("{id:long}/scorecard")]
    public async Task<ActionResult<InterviewResponse>> SubmitScorecard([FromRoute] long id, [FromBody] SubmitScorecardRequest request, CancellationToken ct)
    {
        var response = await _interviewService.SubmitScorecardAsync(id, request, ct);
        return Ok(response);
    }

    [Authorize]
    [HttpGet("my")]
    public async Task<ActionResult<IReadOnlyList<InterviewResponse>>> GetMyInterviews(CancellationToken ct)
    {
        var email = User.FindFirst(ClaimTypes.Email)?.Value
            ?? User.FindFirst("email")?.Value
            ?? User.Identity?.Name
            ?? string.Empty;
        var interviews = await _interviewService.GetMyInterviewsAsync(email, ct);
        return Ok(interviews);
    }

    [HttpGet("application/{applicationId:long}")]
    public async Task<ActionResult<IReadOnlyList<InterviewResponse>>> GetInterviewsByApplication([FromRoute] long applicationId, CancellationToken ct)
    {
        var interviews = await _interviewService.GetInterviewsByApplicationAsync(applicationId, ct);
        return Ok(interviews);
    }
}

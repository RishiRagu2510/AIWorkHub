using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Recruitment.Application.Services;
using Recruitment.Contracts;

namespace Recruitment.Api.Controllers.v1;

[ApiController]
[Route("api/v1/[controller]")]
public class ApplicationsController : ControllerBase
{
    private readonly IApplicationService _appService;

    public ApplicationsController(IApplicationService appService)
    {
        _appService = appService;
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult<ApplicationResponse>> Apply([FromBody] CreateApplicationRequest request, CancellationToken ct)
    {
        var response = await _appService.ApplyAsync(request, ct);
        return CreatedAtAction(nameof(GetApplicationById), new { id = response.Id }, response);
    }

    [HttpPost("{id:long}/advance")]
    public async Task<ActionResult<ApplicationResponse>> AdvanceStage([FromRoute] long id, [FromBody] AdvanceStageRequest request, CancellationToken ct)
    {
        var response = await _appService.AdvanceStageAsync(id, request, ct);
        return Ok(response);
    }

    [HttpPost("{id:long}/reject")]
    public async Task<ActionResult<ApplicationResponse>> Reject([FromRoute] long id, [FromBody] RejectApplicationRequest request, CancellationToken ct)
    {
        var response = await _appService.RejectAsync(id, request, ct);
        return Ok(response);
    }

    [HttpPost("{id:long}/confirm-rejection")]
    public async Task<ActionResult<ApplicationResponse>> ConfirmRejection([FromRoute] long id, [FromBody] RejectApplicationRequest? request = null, CancellationToken ct = default)
    {
        var response = await _appService.ConfirmRejectionAsync(id, request, ct);
        return Ok(response);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ApplicationResponse>> GetApplicationById([FromRoute] long id, CancellationToken ct)
    {
        var app = await _appService.GetApplicationByIdAsync(id, ct);
        if (app == null) return NotFound(new { message = $"Application {id} not found." });
        return Ok(app);
    }

    [HttpGet("demand/{demandId:long}")]
    public async Task<ActionResult<IReadOnlyList<ApplicationResponse>>> GetApplicationsByDemand([FromRoute] long demandId, CancellationToken ct)
    {
        var apps = await _appService.GetApplicationsByDemandAsync(demandId, ct);
        return Ok(apps);
    }
}

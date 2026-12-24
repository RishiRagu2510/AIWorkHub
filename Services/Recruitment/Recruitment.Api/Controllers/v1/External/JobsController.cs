using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Recruitment.Application.Services;
using Recruitment.Contracts;

namespace Recruitment.Api.Controllers.v1;

[ApiController]
[Route("api/v1/[controller]")]
public class JobsController : ControllerBase
{
    private readonly IJobPostingService _jobService;

    public JobsController(IJobPostingService jobService)
    {
        _jobService = jobService;
    }

    [HttpPost]
    public async Task<ActionResult<JobPostingResponse>> CreateJobPosting([FromBody] CreateJobPostingRequest request, CancellationToken ct)
    {
        var response = await _jobService.CreateJobPostingAsync(request, ct);
        return CreatedAtAction(nameof(GetJobPostingById), new { id = response.Id }, response);
    }

    [HttpPost("{id:long}/publish")]
    public async Task<ActionResult<JobPostingResponse>> PublishJobPosting([FromRoute] long id, CancellationToken ct)
    {
        var response = await _jobService.PublishJobPostingAsync(id, ct);
        return Ok(response);
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<JobPostingResponse>>> GetPublishedJobs(CancellationToken ct)
    {
        var jobs = await _jobService.GetPublishedJobsAsync(ct);
        return Ok(jobs);
    }

    [HttpGet("pending")]
    public async Task<ActionResult<IReadOnlyList<JobPostingResponse>>> GetPendingJobs(CancellationToken ct)
    {
        var jobs = await _jobService.GetPendingJobsAsync(ct);
        return Ok(jobs);
    }

    [AllowAnonymous]
    [HttpGet("{id:long}")]
    public async Task<ActionResult<JobPostingResponse>> GetJobPostingById([FromRoute] long id, CancellationToken ct)
    {
        var job = await _jobService.GetJobPostingByIdAsync(id, ct);
        if (job == null) return NotFound(new { message = $"Job posting {id} not found." });
        return Ok(job);
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Recruitment.Application.Abstractions.Storage;
using Recruitment.Application.Services;
using Recruitment.Contracts;

namespace Recruitment.Api.Controllers.v1;

[ApiController]
[Route("api/v1/[controller]")]
public class CandidatesController : ControllerBase
{
    private readonly ICandidateService _candidateService;
    private readonly IResumeStorage _resumeStorage;

    public CandidatesController(ICandidateService candidateService, IResumeStorage resumeStorage)
    {
        _candidateService = candidateService;
        _resumeStorage = resumeStorage;
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult<CandidateResponse>> CreateCandidate([FromBody] CreateCandidateRequest request, CancellationToken ct)
    {
        var response = await _candidateService.CreateCandidateAsync(request, ct);
        return CreatedAtAction(nameof(GetCandidateById), new { id = response.Id }, response);
    }

    [AllowAnonymous]
    [HttpPost("resume")]
    public async Task<ActionResult<object>> UploadResume([FromForm] IFormFile? file, CancellationToken ct)
    {
        var uploadedFile = file ?? (Request.HasFormContentType && Request.Form.Files.Count > 0 ? Request.Form.Files[0] : null);
        if (uploadedFile == null || uploadedFile.Length == 0)
            return BadRequest(new { message = "Resume file is required." });

        using var stream = uploadedFile.OpenReadStream();
        var resumeUrl = await _resumeStorage.UploadResumeAsync(uploadedFile.FileName, stream, uploadedFile.Length, uploadedFile.ContentType, ct);

        return Ok(new { resumeUrl, fileName = uploadedFile.FileName, size = uploadedFile.Length });
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<CandidateResponse>> GetCandidateById([FromRoute] long id, CancellationToken ct)
    {
        var candidate = await _candidateService.GetCandidateByIdAsync(id, ct);
        if (candidate == null) return NotFound(new { message = $"Candidate {id} not found." });
        return Ok(candidate);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CandidateResponse>>> SearchCandidates([FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var candidates = await _candidateService.SearchCandidatesAsync(search, page, pageSize, ct);
        return Ok(candidates);
    }
}

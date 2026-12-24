using Microsoft.AspNetCore.Mvc;
using Recruitment.Application.Services;
using Recruitment.Contracts;

namespace Recruitment.Api.Controllers.v1;

[ApiController]
[Route("api/v1/[controller]")]
public class BenchController : ControllerBase
{
    private readonly IBenchService _benchService;

    public BenchController(IBenchService benchService)
    {
        _benchService = benchService;
    }

    [HttpPost("search")]
    public async Task<ActionResult<IReadOnlyList<BenchCandidateMatchDto>>> SearchBench([FromBody] BenchSearchRequest request, CancellationToken ct)
    {
        var matches = await _benchService.SearchBenchCandidatesAsync(request, ct);
        return Ok(matches);
    }

    [HttpPost("nominate")]
    public async Task<ActionResult<NominationResponse>> Nominate([FromBody] NominateBenchRequest request, CancellationToken ct)
    {
        var response = await _benchService.NominateBenchCandidateAsync(request, ct);
        return CreatedAtAction(nameof(GetNominationsByDemand), new { demandId = response.DemandId }, response);
    }

    [HttpPost("nominations/{id:long}/review")]
    public async Task<ActionResult<NominationResponse>> ReviewNomination([FromRoute] long id, [FromBody] ReviewNominationRequest request, CancellationToken ct)
    {
        var response = await _benchService.ReviewNominationAsync(id, request, ct);
        return Ok(response);
    }

    [HttpGet("nominations/demand/{demandId:long}")]
    public async Task<ActionResult<IReadOnlyList<NominationResponse>>> GetNominationsByDemand([FromRoute] long demandId, CancellationToken ct)
    {
        var nominations = await _benchService.GetNominationsByDemandAsync(demandId, ct);
        return Ok(nominations);
    }

    [HttpGet("workforce")]
    public async Task<ActionResult<WorkforceOverviewResponse>> GetWorkforceOverview(CancellationToken ct)
    {
        var workforce = await _benchService.GetWorkforceOverviewAsync(ct);
        return Ok(workforce);
    }

    [HttpGet("skills-heatmap")]
    public async Task<ActionResult<SkillsHeatmapResponse>> GetSkillsHeatmap(CancellationToken ct)
    {
        var heatmap = await _benchService.GetSkillsHeatmapAsync(ct);
        return Ok(heatmap);
    }
}

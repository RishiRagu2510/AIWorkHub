using Microsoft.AspNetCore.Mvc;
using Recruitment.Application.Services;
using Recruitment.Contracts;

namespace Recruitment.Api.Controllers.v1;

[ApiController]
[Route("api/v1/[controller]")]
public class AnalyticsController : ControllerBase
{
    private readonly IAnalyticsService _analyticsService;

    public AnalyticsController(IAnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    [HttpGet("overview")]
    public async Task<ActionResult<PlatformOverviewAnalyticsResponse>> GetOverview(CancellationToken ct)
    {
        var overview = await _analyticsService.GetOverviewAnalyticsAsync(ct);
        return Ok(overview);
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Recruitment.Application.Services;
using Recruitment.Contracts;

namespace Recruitment.Api.Controllers.v1;

[ApiController]
[Route("api/v1/[controller]")]
public class WorkforceController : ControllerBase
{
    private readonly IHrisImportService _hrisImportService;

    public WorkforceController(IHrisImportService hrisImportService)
    {
        _hrisImportService = hrisImportService;
    }

    [HttpPost("hris/import")]
    public async Task<ActionResult<HrisBulkImportResponse>> ImportEmployees([FromBody] HrisBulkImportRequest request, CancellationToken ct)
    {
        var response = await _hrisImportService.ImportEmployeesAsync(request, ct);
        return Ok(response);
    }

    [HttpPost("hris/import-csv")]
    public async Task<ActionResult<HrisBulkImportResponse>> ImportCsv([FromForm] IFormFile file, [FromQuery] string sourceSystem = "Workday", CancellationToken ct = default)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { message = "A valid CSV file must be provided." });
        }

        await using var stream = file.OpenReadStream();
        var response = await _hrisImportService.ImportCsvAsync(stream, sourceSystem, ct);
        return Ok(response);
    }
}

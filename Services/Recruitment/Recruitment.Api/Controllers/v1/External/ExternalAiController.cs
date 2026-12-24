using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Recruitment.Application.Abstractions.Persistence;
using Recruitment.Domain.Enums;
using Recruitment.Infrastructure.AI;

namespace Recruitment.Api.Controllers.v1.External;

[ApiController]
[Route("api/v1/external-ai")]
public class ExternalAiController : ControllerBase
{
    private readonly IGeminiRecruitmentAiService _aiService;
    private readonly IRecruitmentDbContext _db;

    public ExternalAiController(IGeminiRecruitmentAiService aiService, IRecruitmentDbContext db)
    {
        _aiService = aiService;
        _db = db;
    }

    public sealed record GenerateJdRequest(string Title, string Skills, string Location = "Remote");
    public sealed record ParseResumeRequest(string ResumeText);
    public sealed record CareersChatbotRequest(string Question);

    [HttpPost("generate-jd")]
    public async Task<ActionResult> GenerateJd([FromBody] GenerateJdRequest request, CancellationToken ct)
    {
        var jd = await _aiService.GenerateJobDescriptionAsync(request.Title, request.Skills, request.Location, ct);
        return Ok(new { jobDescription = jd, aiGenerated = true });
    }

    [AllowAnonymous]
    [HttpPost("parse-resume")]
    public async Task<ActionResult> ParseResume([FromBody] ParseResumeRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.ResumeText))
            return BadRequest(new { message = "Resume text is required." });
        try
        {
            var parsed = await _aiService.ParseResumeAsync(request.ResumeText, ct);
            return Ok(new { parsedProfile = parsed, aiGenerated = true });
        }
        catch (ResumeParsingException exception)
        {
            return StatusCode(exception.StatusCode, new { message = exception.Message });
        }
    }

    [HttpPost("careers-chatbot")]
    public async Task<ActionResult> CareersChatbot([FromBody] CareersChatbotRequest request, CancellationToken ct)
    {
        var liveJobs = await _db.JobPostings
            .Where(j => j.Status == JobPostingStatus.Published)
            .Select(j => $"{j.JobTitle} ({j.Location}) - Skills: {j.RequiredSkills}")
            .Take(20)
            .ToListAsync(ct);

        var context = liveJobs.Count > 0 ? string.Join("\n", liveJobs) : "No published jobs currently.";
        var answer = await _aiService.AnswerCareersFaqAsync(request.Question, context, ct);
        return Ok(new { answer, aiAssisted = true, groundedJobsCount = liveJobs.Count });
    }

    [HttpPost("job-postings/{id:long}/tam-approve")]
    public async Task<ActionResult> TamApproveJobPosting([FromRoute] long id, CancellationToken ct)
    {
        var posting = await _db.JobPostings.FirstOrDefaultAsync(j => j.Id == id, ct);
        if (posting == null)
            return NotFound(new { message = $"JobPosting {id} not found." });

        posting.Publish();
        await _db.SaveChangesAsync(ct);
        return Ok(new { posting.Id, status = posting.Status.ToString(), posting.PublishedAt, posting.PublicUrl });
    }

    [HttpPost("job-postings/{id:long}/tam-decline")]
    public async Task<ActionResult> TamDeclineJobPosting([FromRoute] long id, CancellationToken ct)
    {
        var posting = await _db.JobPostings.FirstOrDefaultAsync(j => j.Id == id, ct);
        if (posting == null)
            return NotFound(new { message = $"JobPosting {id} not found." });

        posting.Close();
        await _db.SaveChangesAsync(ct);
        return Ok(new { posting.Id, status = posting.Status.ToString() });
    }
}

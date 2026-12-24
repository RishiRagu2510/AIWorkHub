using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Recruitment.Application.Services;
using Recruitment.Contracts;

namespace Recruitment.Api.Controllers.v1;

[ApiController]
[Route("api/v1/[controller]")]
public class OffersController : ControllerBase
{
    private readonly IOfferService _offerService;

    public OffersController(IOfferService offerService)
    {
        _offerService = offerService;
    }

    [HttpPost]
    public async Task<ActionResult<OfferResponse>> CreateOffer([FromBody] CreateOfferRequest request, CancellationToken ct)
    {
        var response = await _offerService.CreateOfferAsync(request, ct);
        return CreatedAtAction(nameof(GetOfferById), new { id = response.Id }, response);
    }

    [HttpPost("{id:long}/submit")]
    public async Task<ActionResult<OfferResponse>> Submit(long id, CancellationToken ct) => Ok(await _offerService.SubmitOfferAsync(id, ct));

    [Authorize(Policy = "PortfolioOfferApproval")]
    [HttpGet("review-queue")]
    public async Task<IActionResult> ReviewQueue(CancellationToken ct) => Ok(await _offerService.GetOfferReviewQueueAsync(ct));

    [Authorize(Policy = "PortfolioOfferApproval")]
    [HttpPost("{id:long}/approve")]
    public async Task<ActionResult<OfferResponse>> Approve(long id, CancellationToken ct) => Ok(await _offerService.ApproveOfferAsync(id, ct));

    [Authorize(Policy = "PortfolioOfferApproval")]
    [HttpPost("{id:long}/decline-approval")]
    public async Task<ActionResult<OfferResponse>> DeclineApproval(long id, ReviewOfferRequest request, CancellationToken ct) => Ok(await _offerService.DeclineApprovalAsync(id, request.Reason, ct));

    [HttpPost("{id:long}/send")]
    public async Task<ActionResult<OfferResponse>> SendOffer([FromRoute] long id, [FromBody] SendOfferRequest request, CancellationToken ct)
    {
        var response = await _offerService.SendOfferAsync(id, request, ct);
        return Ok(response);
    }

    [HttpPost("{id:long}/accept")]
    public async Task<ActionResult<OfferResponse>> AcceptOffer([FromRoute] long id, CancellationToken ct)
    {
        var response = await _offerService.AcceptOfferAsync(id, ct);
        return Ok(response);
    }

    [AllowAnonymous]
    [HttpPost("webhook/docusign")]
    public async Task<IActionResult> DocuSignWebhook([FromBody] JsonElement payload, CancellationToken ct)
    {
        var envelopeId =
            payload.TryGetProperty("data", out var data) && data.TryGetProperty("envelopeId", out var eid) ? eid.GetString() :
            payload.TryGetProperty("envelopeId", out var rootEid) ? rootEid.GetString() : null;

        var status =
            payload.TryGetProperty("event", out var evt) ? evt.GetString() :
            payload.TryGetProperty("status", out var rootStatus) ? rootStatus.GetString() : null;

        if (!string.IsNullOrWhiteSpace(envelopeId) && !string.IsNullOrWhiteSpace(status))
        {
            await _offerService.HandleDocuSignWebhookAsync(envelopeId, status, ct);
        }

        return Ok();
    }

    [HttpPost("{id:long}/reject")]
    public async Task<ActionResult<OfferResponse>> RejectOffer([FromRoute] long id, [FromBody] RejectOfferRequest request, CancellationToken ct)
    {
        var response = await _offerService.RejectOfferAsync(id, request, ct);
        return Ok(response);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<OfferResponse>> GetOfferById([FromRoute] long id, CancellationToken ct)
    {
        var offer = await _offerService.GetOfferByIdAsync(id, ct);
        if (offer == null) return NotFound(new { message = $"Offer {id} not found." });
        return Ok(offer);
    }

    [HttpGet("application/{applicationId:long}")]
    public async Task<ActionResult<OfferResponse>> GetOfferByApplication([FromRoute] long applicationId, CancellationToken ct)
    {
        var offer = await _offerService.GetOfferByApplicationIdAsync(applicationId, ct);
        if (offer == null) return NotFound(new { message = $"Offer for Application {applicationId} not found." });
        return Ok(offer);
    }

    [HttpGet("{id:long}/pdf")]
    public async Task<IActionResult> DownloadOfferPdf([FromRoute] long id, CancellationToken ct)
    {
        try
        {
            var pdfBytes = await _offerService.GenerateOfferPdfAsync(id, ct);
            return File(pdfBytes, "application/pdf", $"offer_{id}.pdf");
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}

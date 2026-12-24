using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Recruitment.Application.Services;
using Recruitment.Domain.Enums;
using Recruitment.Infrastructure.Persistence;

namespace Recruitment.Infrastructure.BackgroundServices;

// Connect notifications are the primary path. Reconcile older/missed notifications as a fallback.
public sealed class OfferSignatureWorker(IServiceScopeFactory scopes, ILogger<OfferSignatureWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(15));
        do
        {
            try
            {
                using var scope = scopes.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<RecruitmentDbContext>();
                var envelopes = await db.Offers.IgnoreQueryFilters().AsNoTracking()
                    .Where(o => o.Status == OfferStatus.Sent && o.DocuSignEnvelopeId != null)
                    .Select(o => o.DocuSignEnvelopeId!).ToListAsync(stoppingToken);
                foreach (var envelope in envelopes)
                {
                    try
                    {
                        using var itemScope = scopes.CreateScope();
                        await itemScope.ServiceProvider.GetRequiredService<IOfferService>()
                            .HandleDocuSignWebhookAsync(envelope, "completed", stoppingToken);
                    }
                    catch (InvalidOperationException) { /* Not signed yet. */ }
                    catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { return; }
                    catch (Exception ex) { logger.LogWarning("Offer signature reconciliation failed: {ErrorType}", ex.GetType().Name); }
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { return; }
            catch (Exception ex) { logger.LogWarning("Offer signature scan failed: {ErrorType}", ex.GetType().Name); }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}

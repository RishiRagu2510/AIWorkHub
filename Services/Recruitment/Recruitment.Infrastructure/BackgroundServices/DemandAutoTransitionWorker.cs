using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Recruitment.Infrastructure.Persistence;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Recruitment.Application.Services;

namespace Recruitment.Infrastructure.BackgroundServices;

public class DemandAutoTransitionWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<DemandAutoTransitionWorker> _logger;
    private readonly TimeSpan _checkInterval = TimeSpan.FromHours(1);

    public DemandAutoTransitionWorker(IServiceScopeFactory scopeFactory, ILogger<DemandAutoTransitionWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("DemandAutoTransitionWorker started. Monitoring 7-day internal search expiration.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var discovery = _scopeFactory.CreateScope();
                var database = discovery.ServiceProvider.GetRequiredService<RecruitmentDbContext>();
                var tenants = await database.Demands.IgnoreQueryFilters().Where(d => d.TenantId > 0)
                    .Select(d => d.TenantId).Distinct().ToListAsync(stoppingToken);
                foreach (var tenantId in tenants)
                {
                    using var scope = _scopeFactory.CreateScope();
                    scope.ServiceProvider.GetRequiredService<TenantContext.TenantContext>().Set(1, tenantId, []);
                    var service = scope.ServiceProvider.GetRequiredService<IDemandService>();
                    await service.ProcessExpiredInternalDemandsAsync(TimeSpan.FromDays(7), stoppingToken);
                    await service.ProcessExpiredApprovalsAsync(TimeSpan.FromHours(72), stoppingToken);
                }
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogError(ex, "Error occurred while executing DemandAutoTransitionWorker check.");
            }

            try
            {
                await Task.Delay(_checkInterval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }
}

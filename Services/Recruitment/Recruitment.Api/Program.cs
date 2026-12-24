using OperationalHealth;
using Authentication;
using Recruitment.Api.Security;
using Authorization;
using Kafka;
using Microsoft.EntityFrameworkCore;
using Recruitment.Application.Abstractions.Persistence;
using Recruitment.Application.Services;
using Recruitment.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("Recruitment");
if (string.IsNullOrWhiteSpace(connectionString))
{
    connectionString = "Host=127.0.0.1;Port=5432;Database=recruitment_db;Username=aiworkhub;Password=aiworkhub";
}

builder.Services.AddDbContext<RecruitmentDbContext>(options =>
{
    options.UseNpgsql(connectionString, o => o.UseVector());
});

builder.Services.AddScoped<IRecruitmentDbContext>(sp => sp.GetRequiredService<RecruitmentDbContext>());
builder.Services.AddScoped<IDemandService, DemandService>();
builder.Services.AddScoped<IBenchService, BenchService>();
builder.Services.AddScoped<IJobPostingService, JobPostingService>();
builder.Services.AddScoped<ICandidateService, CandidateService>();
builder.Services.AddScoped<IApplicationService, ApplicationService>();
builder.Services.AddScoped<IInterviewService, InterviewService>();
builder.Services.AddScoped<IOfferService, OfferService>();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
builder.Services.AddScoped<IHrisImportService, HrisImportService>();
builder.Services.AddHttpClient<Recruitment.Infrastructure.AI.IGeminiRecruitmentAiService, Recruitment.Infrastructure.AI.GeminiRecruitmentAiService>();
builder.Services.AddHttpClient<Recruitment.Application.Abstractions.External.IDocuSignService, Recruitment.Infrastructure.External.DocuSignService>();
builder.Services.AddHttpClient<Recruitment.Application.Abstractions.External.IGoogleMeetService, Recruitment.Infrastructure.External.GoogleMeetService>();
builder.Services.AddHttpClient<Recruitment.Application.Abstractions.External.IEmailService, Recruitment.Infrastructure.External.GmailEmailService>();
builder.Services.AddScoped<Recruitment.Application.Abstractions.Reports.IOfferPdfGenerator, Recruitment.Infrastructure.Reports.OfferPdfGenerator>();
builder.Services.AddScoped<Recruitment.Infrastructure.Messaging.HiringOutboxDispatcher>();
builder.Services.AddHostedService<Recruitment.Infrastructure.Messaging.HiringOutboxWorker>();
builder.Services.AddScoped<Recruitment.Application.Abstractions.Storage.IResumeStorage, Recruitment.Infrastructure.Storage.MinioResumeStorage>();
builder.Services.AddHostedService<Recruitment.Infrastructure.BackgroundServices.DemandAutoTransitionWorker>();
builder.Services.AddHostedService<Recruitment.Infrastructure.BackgroundServices.OfferSignatureWorker>();

builder.Services.AddAiWorkHubKafka(builder.Configuration);
builder.Services.AddAiWorkHubJwtAuthentication(builder.Configuration);
builder.Services.AddRecruitmentSecurity();
builder.Services.AddPermissionAuthorization();

var app = builder.Build();
app.UseOperationalHealth(async (context, ct) =>
{
    var db = context.RequestServices.GetRequiredService<RecruitmentDbContext>();
    if (!await db.Database.CanConnectAsync(ct)) return false;
    await db.Database.ExecuteSqlRawAsync("SELECT tenant_id FROM demands LIMIT 0; SELECT event_id FROM hiring_outbox LIMIT 0", ct);
    return true;
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<RecruitmentTenantMiddleware>();
app.MapControllers();

if (!app.Environment.IsEnvironment("Testing"))
using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<RecruitmentDbContext>();
        db.Database.Migrate();
        await RecruitmentDataSeeder.SeedAsync(db, app.Logger);
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex, "Recruitment database auto-migration / seeding skipped or failed on startup.");
    }
}

app.Run();

public partial class Program { }

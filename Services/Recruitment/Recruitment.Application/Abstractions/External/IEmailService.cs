namespace Recruitment.Application.Abstractions.External;

public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string bodyText, CancellationToken ct = default);
}

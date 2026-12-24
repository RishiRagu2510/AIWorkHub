namespace Recruitment.Application.Abstractions.External;

public sealed class IntegrationException(string message, int statusCode) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

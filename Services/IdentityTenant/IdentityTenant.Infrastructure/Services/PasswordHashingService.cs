using IdentityTenant.Application.Abstractions.Services;
using IdentityTenant.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace IdentityTenant.Infrastructure.Services;

public sealed class PasswordHashingService(IPasswordHasher<LocalCredential> hasher) : IPasswordHashingService
{
    private static readonly LocalCredential DummyCredential = new();

    public string HashPassword(string password)
    {
        return hasher.HashPassword(DummyCredential, password);
    }

    public bool VerifyPassword(string hashedPassword, string providedPassword)
    {
        var result = hasher.VerifyHashedPassword(DummyCredential, hashedPassword, providedPassword);
        return result != PasswordVerificationResult.Failed;
    }
}

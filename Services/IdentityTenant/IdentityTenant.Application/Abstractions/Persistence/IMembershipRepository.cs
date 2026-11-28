using IdentityTenant.Domain.Entities;
namespace IdentityTenant.Application.Abstractions.Persistence;
public interface IMembershipRepository
{
 Task LockAsync(CancellationToken ct);
 Task<List<UserExternalIdentity>> FindGoogleLinksAsync(string subject,CancellationToken ct);
 Task<List<User>> FindUsersAsync(string email,CancellationToken ct);
 Task<bool> HasGoogleIdentityAsync(long userId,CancellationToken ct);
 Task<bool> HasLocalCredentialAsync(long userId, CancellationToken ct);
 Task SaveTemporaryCredentialAsync(long userId, string passwordHash, DateTimeOffset expiresAt, CancellationToken ct);
 Task<List<TenantInvitation>> FindInvitationsAsync(string email,CancellationToken ct,long? tenantId=null);
}

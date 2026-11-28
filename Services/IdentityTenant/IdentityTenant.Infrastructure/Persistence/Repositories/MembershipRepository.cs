using IdentityTenant.Application.Abstractions.Persistence;
using IdentityTenant.Domain.Entities;
using IdentityTenant.Domain.Enums;
using Microsoft.EntityFrameworkCore;
namespace IdentityTenant.Infrastructure.Persistence.Repositories;
public sealed class MembershipRepository(IdentityTenantDbContext db):IMembershipRepository
{
 
 public async Task LockAsync(CancellationToken ct)=>await db.Database.ExecuteSqlRawAsync("SELECT pg_advisory_xact_lock(1948401201)",ct);
 public Task<List<UserExternalIdentity>> FindGoogleLinksAsync(string subject,CancellationToken ct)=>
  db.UserExternalIdentities.Where(l=>l.ExternalSubject==subject&&db.IdentityProviders.Any(p=>p.Id==l.IdentityProviderId&&p.ProviderType==IdentityProviderType.Google)).Take(2).ToListAsync(ct);
 public Task<List<User>> FindUsersAsync(string email,CancellationToken ct)=>db.Users.Where(u=>u.Email.ToLower()==email).Take(2).ToListAsync(ct);
 public Task<bool> HasGoogleIdentityAsync(long userId,CancellationToken ct)=>db.UserExternalIdentities.AnyAsync(l=>l.UserId==userId&&db.IdentityProviders.Any(p=>p.Id==l.IdentityProviderId&&p.ProviderType==IdentityProviderType.Google),ct);
 public Task<bool> HasLocalCredentialAsync(long userId, CancellationToken ct) =>
  db.LocalCredentials.AnyAsync(c => c.UserId == userId, ct);
 public async Task SaveTemporaryCredentialAsync(long userId, string passwordHash, DateTimeOffset expiresAt, CancellationToken ct)
 {
  var cred = await db.LocalCredentials.SingleOrDefaultAsync(c => c.UserId == userId, ct);
  var now = DateTimeOffset.UtcNow;
  if (cred is null)
  {
   cred = new LocalCredential
   {
    UserId = userId,
    PasswordHash = passwordHash,
    IsTemporary = true,
    MustChangePassword = true,
    PasswordExpiresAt = expiresAt,
    TempPasswordIssuedAt = now,
    CreatedAt = now,
    UpdatedAt = now
   };
   db.LocalCredentials.Add(cred);
  }
  else if (string.IsNullOrWhiteSpace(cred.PasswordHash))
  {
   cred.PasswordHash = passwordHash;
   cred.IsTemporary = true;
   cred.MustChangePassword = true;
   cred.PasswordExpiresAt = expiresAt;
   cred.TempPasswordIssuedAt = now;
   cred.UpdatedAt = now;
  }
 }
 public Task<List<TenantInvitation>> FindInvitationsAsync(string email,CancellationToken ct,long? tenantId=null)=>db.Set<TenantInvitation>().Where(i=>(tenantId==null||i.TenantId==tenantId)&&i.Email==email&&i.AcceptedAt==null&&i.RevokedAt==null&&i.ExpiresAt>DateTimeOffset.UtcNow).Take(2).ToListAsync(ct);
}

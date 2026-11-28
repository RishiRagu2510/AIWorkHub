using System.Text.Json;
using AIWorkHub.Database.Migrations.Identity;
using AIWorkHub.Database.Migrations.Identity.Entities;
using AIWorkHub.Database.Migrations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AIWorkHub.Database.Migrations.Seeding;

internal static class IdentitySeeder
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    internal static async Task SeedReferenceDataAsync(IdentitySchemaContext db)
    {
        var catalog = JsonSerializer.Deserialize<Catalog>(SchemaContract.ReadResource("Seeding.ReferenceData.json"), JsonOptions)!;
        await using var transaction = await db.Database.BeginTransactionAsync();
        var permissions = await db.Permissions.Select(p => p.Code).ToHashSetAsync();
        foreach (var item in catalog.Permissions.Where(p => !permissions.Contains(p.Code)))
            db.Permissions.Add(new Permission { Code = item.Code, Name = item.Name, Description = item.Description });

        var profiles = await db.CareerProfiles.ToListAsync();
        var selectedProfiles = new Dictionary<string, CareerProfile>();
        foreach (var item in catalog.Profiles)
        {
            var profile = profiles.SingleOrDefault(p => p.Code == item.Code && p.Name == item.Name);
            if (profile is null)
            {
                profile = new CareerProfile { Code = item.Code, Name = item.Name, IsActive = true };
                db.CareerProfiles.Add(profile);
            }
            selectedProfiles.Add(item.Code, profile);
        }

        var grades = await db.Grades.ToDictionaryAsync(g => g.Code);
        foreach (var item in catalog.Grades)
        {
            if (grades.ContainsKey(item.Code)) continue;
            var grade = new Grade { Code = item.Code, Name = item.Name, DisplayOrder = item.DisplayOrder,
                Family = item.Family, IsActive = true };
            db.Grades.Add(grade);
            grades.Add(item.Code, grade);
        }
        await db.SaveChangesAsync();

        var levels = (await db.CareerLevels.Select(l => new { l.CareerProfileId, l.GradeId }).ToListAsync())
            .Select(l => (l.CareerProfileId, l.GradeId)).ToHashSet();
        foreach (var item in catalog.Levels)
        {
            var profile = selectedProfiles[item.Profile];
            var grade = grades[item.Grade];
            if (!levels.Add((profile.Id, grade.Id))) continue;
            db.CareerLevels.Add(new CareerLevel { CareerProfileId = profile.Id, GradeId = grade.Id,
                CareerTitle = item.Title, DisplayOrder = item.DisplayOrder, IsActive = true });
        }
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    internal static async Task SeedDemoAsync(IdentitySchemaContext db)
    {
        var definitions = JsonSerializer.Deserialize<DemoRole[]>(SchemaContract.ReadResource("Seeding.DemoRoles.json"), JsonOptions)!;
        await using var transaction = await db.Database.BeginTransactionAsync();
        var tenant = await db.Tenants.SingleOrDefaultAsync(t => t.Slug == "aiworkhub-dev");
        if (tenant is null)
        {
            tenant = new Tenant { Name = "AIWorkHub Development", Slug = "aiworkhub-dev", Status = "ACTIVE" };
            db.Tenants.Add(tenant);
            await db.SaveChangesAsync();
        }
        if (!await db.TenantSettings.AnyAsync(s => s.TenantId == tenant.Id))
            db.TenantSettings.Add(new TenantSetting { TenantId = tenant.Id, Timezone = "UTC", Locale = "en-US",
                Settings = "{\"environment\":\"development\",\"aiEnabled\":true}" });
        var permissions = await db.Permissions.ToListAsync();
        var roles = await db.Roles.Where(r => r.TenantId == tenant.Id).Include(r => r.RolePermissions).ToDictionaryAsync(r => r.Code);
        foreach (var definition in definitions)
        {
            if (!roles.TryGetValue(definition.Code, out var role))
            {
                role = new Role { TenantId = tenant.Id, Code = definition.Code, Name = definition.Name, Description = definition.Description };
                db.Roles.Add(role);
            }
            var assigned = role.RolePermissions.Select(p => p.PermissionId).ToHashSet();
            foreach (var permission in permissions.Where(p => definition.Code == "ADMIN" || definition.Permissions.Contains(p.Code)))
                if (assigned.Add(permission.Id)) role.RolePermissions.Add(new RolePermission { PermissionId = permission.Id });
        }
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private sealed record Named(string Code, string Name, string? Description);
    private sealed record GradeData(string Code, string Name, int DisplayOrder, string? Family);
    private sealed record LevelData(string Profile, string Grade, string Title, int DisplayOrder);
    private sealed record Catalog(Named[] Permissions, Named[] Profiles, GradeData[] Grades, LevelData[] Levels);
    private sealed record DemoRole(string Code, string Name, string Description, string[] Permissions);
}

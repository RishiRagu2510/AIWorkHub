using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using IdentityTenant.Api.Controllers;
using IdentityTenant.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace Backend.Authorization.Tests;

public sealed class PlatformTenantsControllerSecurityTests
{
    [Fact]
    public async Task WithoutConfiguredOperatorKey_ReturnsUnauthorized()
    {
        var emptyConfig = new ConfigurationBuilder().Build();
        var controller = new PlatformTenantsController(null!, emptyConfig, NullLogger<PlatformTenantsController>.Instance)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };

        var result = await controller.ListTenantsApi(default);
        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.Equal(401, unauthorized.StatusCode);
    }

    [Fact]
    public async Task WithWrongOperatorKey_ReturnsUnauthorized()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Platform:OperatorKey"] = "correct-operator-secret-key"
            })
            .Build();

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers[PlatformTenantsController.KeyHeader] = "wrong-key";

        var controller = new PlatformTenantsController(null!, config, NullLogger<PlatformTenantsController>.Instance)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };

        var result = await controller.ListTenantsApi(default);
        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.Equal(401, unauthorized.StatusCode);
    }

    [Fact]
    public void OperatorPage_WithoutAuth_RendersKeyPromptPage()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Platform:OperatorKey"] = "correct-operator-secret-key"
            })
            .Build();

        var httpContext = new DefaultHttpContext();
        var controller = new PlatformTenantsController(null!, config, NullLogger<PlatformTenantsController>.Instance)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };

        var result = controller.CreateTenantPage(null);
        var contentResult = Assert.IsType<ContentResult>(result);
        Assert.Equal(200, contentResult.StatusCode);
        Assert.Contains("Platform Operator Access", contentResult.Content);
        Assert.Contains("Operator Secret Key", contentResult.Content);
    }

    [Fact]
    public void OperatorPage_WithValidKey_RendersAddTenantForm()
    {
        const string opKey = "correct-operator-secret-key";
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Platform:OperatorKey"] = opKey
            })
            .Build();

        var httpContext = new DefaultHttpContext();
        var controller = new PlatformTenantsController(null!, config, NullLogger<PlatformTenantsController>.Instance)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };

        var result = controller.CreateTenantPage(opKey);
        var contentResult = Assert.IsType<ContentResult>(result);
        Assert.Equal(200, contentResult.StatusCode);
        Assert.Contains("Add New Tenant", contentResult.Content);
        Assert.Contains("Organization Name", contentResult.Content);
        Assert.Contains("Tenant Slug", contentResult.Content);
        Assert.Contains("Corporate Email Domain", contentResult.Content);
        Assert.Contains("Workspace (GridHub)", contentResult.Content);
    }

    [Fact]
    public async Task AuthenticatedAsAdmin_WithoutOwnerRole_ReturnsForbidden()
    {
        var config = new ConfigurationBuilder().Build();
        var claims = new[]
        {
            new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, "1"),
            new System.Security.Claims.Claim(TenantContext.TenantClaimTypes.Role, "ADMIN")
        };
        var identity = new System.Security.Claims.ClaimsIdentity(claims, "TestAuth");
        var principal = new System.Security.Claims.ClaimsPrincipal(identity);

        var httpContext = new DefaultHttpContext { User = principal };
        var controller = new PlatformTenantsController(null!, config, NullLogger<PlatformTenantsController>.Instance)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };

        var result = await controller.ListTenantsApi(default);
        var objResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(403, objResult.StatusCode);
    }

    [Fact]
    public async Task AuthenticatedAsOwner_IsAuthorized()
    {
        var config = new ConfigurationBuilder().Build();
        var claims = new[]
        {
            new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, "1"),
            new System.Security.Claims.Claim(TenantContext.TenantClaimTypes.Role, "OWNER")
        };
        var identity = new System.Security.Claims.ClaimsIdentity(claims, "TestAuth");
        var principal = new System.Security.Claims.ClaimsPrincipal(identity);

        var httpContext = new DefaultHttpContext { User = principal };

        // Mock or create a dummy TenantProvisioningService or verify IsAuthorized logic
        var controller = new PlatformTenantsController(null!, config, NullLogger<PlatformTenantsController>.Instance)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };

        // When authorized, ListTenantsApi will attempt provisioningService.ListTenantsAsync(ct) which will throw NullReferenceException since provisioningService is null
        await Assert.ThrowsAsync<NullReferenceException>(() => controller.ListTenantsApi(default));
    }
}

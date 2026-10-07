using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using SystemTourTravel.Modules.User.Infrastructure.Authentication;
using Xunit;

namespace SystemTourTravel.Modules.User.Tests;

public sealed class CurrentUserContextTests
{
    [Fact]
    public void Authenticated_identity_returns_account_id()
    {
        var accountId = Guid.NewGuid();
        var context = CreateContext(accountId.ToString(), "Bearer");
        Assert.Equal(accountId, context.AccountId);
    }

    [Theory]
    [InlineData(null, "Bearer")]
    [InlineData("invalid", "Bearer")]
    [InlineData("00000000-0000-0000-0000-000000000000", "Bearer")]
    [InlineData("b13c165f-3d32-41c8-8d44-908b8f7f9398", null)]
    public void Missing_invalid_or_unauthenticated_identity_returns_null(string? id, string? authenticationType)
    {
        Assert.Null(CreateContext(id, authenticationType).AccountId);
    }

    [Fact]
    public void Background_execution_without_http_context_returns_null()
    {
        Assert.Null(new HttpCurrentUserContext(new HttpContextAccessor()).AccountId);
    }

    [Fact]
    public void Does_not_read_an_account_claim_from_another_identity()
    {
        var accessor = new HttpContextAccessor
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new[]
                {
                    new ClaimsIdentity(authenticationType: "Bearer"),
                    new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()) })
                })
            }
        };

        Assert.Null(new HttpCurrentUserContext(accessor).AccountId);
    }

    private static HttpCurrentUserContext CreateContext(string? id, string? authenticationType)
    {
        var claims = id is null ? Array.Empty<Claim>() : new[] { new Claim(ClaimTypes.NameIdentifier, id) };
        return new HttpCurrentUserContext(new HttpContextAccessor
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, authenticationType)) }
        });
    }
}

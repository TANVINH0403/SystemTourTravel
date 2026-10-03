using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Authentication;

public sealed class HttpCurrentAccountContext(IHttpContextAccessor httpContextAccessor)
    : ICurrentAccountContext
{
    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    public Guid? AccountId
    {
        get
        {
            var value = Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(value, out var accountId) ? accountId : null;
        }
    }

    public IReadOnlyCollection<string> Roles => Principal?
        .FindAll(ClaimTypes.Role)
        .Select(claim => claim.Value)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToArray()
        ?? [];

    public bool IsInRole(string roleCode)
    {
        return Roles.Contains(roleCode, StringComparer.OrdinalIgnoreCase);
    }
}

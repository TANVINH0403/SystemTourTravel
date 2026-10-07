using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using SystemTourTravel.Modules.User.Application.Abstractions.Authentication;

namespace SystemTourTravel.Modules.User.Infrastructure.Authentication;

public sealed class HttpCurrentUserContext(IHttpContextAccessor httpContextAccessor) : ICurrentUserContext
{
    public Guid? AccountId
    {
        get
        {
            var identity = httpContextAccessor.HttpContext?.User.Identity as ClaimsIdentity;
            if (identity?.IsAuthenticated != true)
            {
                return null;
            }

            var value = identity.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Guid.TryParse(value, out var accountId) && accountId != Guid.Empty ? accountId : null;
        }
    }
}

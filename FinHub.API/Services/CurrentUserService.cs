using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using FinHub.Application.Common.Interfaces;

namespace FinHub.API.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public Guid? UserId
    {
        get
        {
            var userIdClaim = httpContextAccessor.HttpContext?.User?
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return Guid.TryParse(userIdClaim, out var parsedGuid) ? parsedGuid : null;
        }
    }
}
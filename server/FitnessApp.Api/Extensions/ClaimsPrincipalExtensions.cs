using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace FitnessApp.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal principal)
    {
        return int.Parse(principal.FindFirstValue(JwtRegisteredClaimNames.Sub)!);
    }
}

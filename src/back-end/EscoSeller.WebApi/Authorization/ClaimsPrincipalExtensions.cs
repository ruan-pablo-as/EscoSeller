using System.Security.Claims;
using EscoSeller.WebApi.Configuration;

namespace EscoSeller.WebApi.Authorization;

public static class ClaimsPrincipalExtensions
{
    /// <summary>The Supabase user id ("sub"). Null when the request has no valid token.</summary>
    public static Guid? FindAuthUserId(this ClaimsPrincipal user) =>
        Guid.TryParse(user.FindFirst(AuthenticationSetup.UserIdClaim)?.Value, out var authUserId) ? authUserId : null;

    /// <summary>For endpoints that already require a login, so the id is always there.</summary>
    public static Guid GetAuthUserId(this ClaimsPrincipal user) =>
        user.FindAuthUserId() ?? throw new InvalidOperationException("The endpoint must require an authenticated user.");
}

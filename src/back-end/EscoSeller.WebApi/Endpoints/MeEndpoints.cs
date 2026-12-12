using System.Security.Claims;
using EscoSeller.Application.Customers;
using EscoSeller.WebApi.Authorization;

namespace EscoSeller.WebApi.Endpoints;

/// <summary>The logged-in customer's own data. Always filtered by the token's "sub", never by an id in the URL (docs/07).</summary>
public static class MeEndpoints
{
    public static IEndpointRouteBuilder MapMeEndpoints(this IEndpointRouteBuilder app)
    {
        var me = app.MapGroup("/api/me").RequireAuthorization(AuthorizationPolicies.CustomerOnly);
        me.MapGet("/profile", GetProfileAsync);
        me.MapPut("/profile", UpdateProfileAsync);
        return app;
    }

    private static async Task<IResult> GetProfileAsync(ClaimsPrincipal user, GetMyProfile getMyProfile, CancellationToken cancellationToken)
    {
        var profile = await getMyProfile.ExecuteAsync(user.GetAuthUserId(), cancellationToken);
        return profile is null ? Results.NotFound() : Results.Ok(profile);
    }

    private static async Task<IResult> UpdateProfileAsync(
        ClaimsPrincipal user,
        UpdateMyProfileRequest request,
        UpdateMyProfile updateMyProfile,
        CancellationToken cancellationToken)
    {
        var profile = await updateMyProfile.ExecuteAsync(user.GetAuthUserId(), request, cancellationToken);
        return profile is null ? Results.NotFound() : Results.Ok(profile);
    }
}

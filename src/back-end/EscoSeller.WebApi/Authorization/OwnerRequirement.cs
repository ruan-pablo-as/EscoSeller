using EscoSeller.Application.Access;
using Microsoft.AspNetCore.Authorization;

namespace EscoSeller.WebApi.Authorization;

public sealed class OwnerRequirement : IAuthorizationRequirement;

public sealed class OwnerRequirementHandler(IUserAccessReader userAccess, IHttpContextAccessor httpContext)
    : AuthorizationHandler<OwnerRequirement>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, OwnerRequirement requirement)
    {
        var authUserId = context.User.FindAuthUserId();
        if (authUserId is null)
        {
            return;
        }

        var access = await userAccess.ReadAsync(authUserId.Value, httpContext.HttpContext?.RequestAborted ?? CancellationToken.None);
        if (access.IsOwner)
        {
            context.Succeed(requirement);
        }
    }
}

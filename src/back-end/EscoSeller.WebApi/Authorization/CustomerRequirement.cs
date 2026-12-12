using EscoSeller.Application.Access;
using Microsoft.AspNetCore.Authorization;

namespace EscoSeller.WebApi.Authorization;

public sealed class CustomerRequirement : IAuthorizationRequirement;

public sealed class CustomerRequirementHandler(IUserAccessReader userAccess, IHttpContextAccessor httpContext)
    : AuthorizationHandler<CustomerRequirement>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, CustomerRequirement requirement)
    {
        var authUserId = context.User.FindAuthUserId();
        if (authUserId is null)
        {
            return;
        }

        var access = await userAccess.ReadAsync(authUserId.Value, httpContext.HttpContext?.RequestAborted ?? CancellationToken.None);
        if (access.IsCustomer)
        {
            context.Succeed(requirement);
        }
    }
}

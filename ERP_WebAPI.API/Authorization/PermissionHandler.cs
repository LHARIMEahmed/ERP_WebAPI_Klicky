using System;
using ERP_WebAPI.Application.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace ERP_WebAPI.API.Authorization;

public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        var hasPermission = context.User.Claims
            .Any(c=>
                c.Type == Permissions.ClaimType &&
                string.Equals(
                    c.Value,
                    requirement.Permission,
                    StringComparison.OrdinalIgnoreCase
                )
            );

            if (hasPermission)
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}

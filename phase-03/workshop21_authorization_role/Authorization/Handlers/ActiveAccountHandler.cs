using System;
using Microsoft.AspNetCore.Authorization;
using workshop21_authorization_role.Authorization.Requirements;
using workshop21_authorization_role.Repositories.Auth;

namespace workshop21_authorization_role.Authorization.Handlers;

public class ActiveAccountHandler : AuthorizationHandler<ActiveAccountRequirement>
{
    private readonly IAuthRepository _authRepository;

    public ActiveAccountHandler(IAuthRepository authRepository)
    {
        _authRepository = authRepository;
    }

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, ActiveAccountRequirement requirement)
    {
       if(context.User.Identity?.IsAuthenticated != true)
        {
            return;
        }

        string? userIdClaim = context.User.FindFirst("sub")?.Value;
        if(!int.TryParse(userIdClaim, out int userId))
        {
            return;
        }

        var user = await _authRepository.GetByIdAsync(userId);
        if(user is null || !user.IsActive)
        {
            return;
        }

        context.Succeed(requirement);
    }
}

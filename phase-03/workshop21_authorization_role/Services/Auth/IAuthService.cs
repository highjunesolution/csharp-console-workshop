using System;
using workshop21_authorization_role.Dtos.Auth;
using workshop21_authorization_role.Services.Results;

namespace workshop21_authorization_role.Services.Auth;

public interface IAuthService
{
    Task<AuthResponse?> RegisterAsync(RegisterAuthRequest request);

    Task<LoginAuthResult> LoginAsync(LoginAuthRequest request);
    
}

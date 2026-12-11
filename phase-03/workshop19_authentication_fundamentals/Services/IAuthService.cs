using System;
using workshop19_authentication_fundamentals.Dtos.Auth;
using workshop19_authentication_fundamentals.Services.Results;

namespace workshop19_authentication_fundamentals.Services;

public interface IAuthService
{
    Task<AuthResponse?> RegisterAsync(RegisterAuthRequest request);

    Task<LoginAuthResult> LoginAsync(LoginRequest request); 
}

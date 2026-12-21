using System;
using workshop20_jwt_authentication.Dtos.Auth;
using workshop20_jwt_authentication.Services.Results;

namespace workshop20_jwt_authentication.Services;

public interface IAuthService
{
  Task<AuthResponse?> RegisterAsync(RegisterAuthRequest request);

  Task<LoginAuthResult> LoginAsync(LoginRequest request);

}

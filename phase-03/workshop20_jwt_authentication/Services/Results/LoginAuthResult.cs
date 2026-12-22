using System;
using workshop20_jwt_authentication.Dtos.Auth;

namespace workshop20_jwt_authentication.Services.Results;

public enum LoginAuthStatus
{
    Success = 1,
    InvalidCredential,
    UserNotFound,
}

public class LoginAuthResult
{
    public LoginAuthStatus Status { get; set; }

    public LoginResponse? User { get; set; }
}

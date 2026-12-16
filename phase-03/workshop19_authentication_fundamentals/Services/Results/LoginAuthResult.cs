using System;
using workshop19_authentication_fundamentals.Dtos.Auth;

namespace workshop19_authentication_fundamentals.Services.Results;

public enum LoginAuthStatus
{
    Success=1,
    InvalidCredential,
    UserNotFound

}

public class LoginAuthResult
{
    public LoginAuthStatus Status {get; set;}

    public AuthResponse? AuthResponse {get; set;}
}

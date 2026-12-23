using System;
using workshop21_authorization_role.Dtos.Auth;

namespace workshop21_authorization_role.Services.Results;

public enum LoginAuthStatus
{
    Success,
    Notfound,
    InvalidCredential
}

public class LoginAuthResult
{
    public LoginAuthStatus Status {get; set;}

    public LoginResponse? User {get; set;}
}   

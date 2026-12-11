using System;

namespace workshop19_authentication_fundamentals.Dtos.Auth;

public class AuthResponse
{
    public int UserId {get; set;}

    public string Username {get; set;} = string.Empty;

    public string Message {get; set;} = string.Empty;
}

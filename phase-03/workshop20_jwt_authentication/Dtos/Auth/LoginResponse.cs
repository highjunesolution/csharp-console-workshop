using System;

namespace workshop20_jwt_authentication.Dtos.Auth;

public class LoginResponse
{
    public int UserId {get; set;}

    public string Username {get; set;} = string.Empty;

    public string Message {get; set;} = string.Empty;

    public string AccessToken {get; set;} = string.Empty;
}

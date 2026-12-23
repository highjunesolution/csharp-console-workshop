using System;

namespace workshop21_authorization_role.Dtos.Auth;

public class LoginResponse
{
    public int UserId {get; set;}

    public string Username {get; set;} = string.Empty;

    public string AccessToken {get; set;} = string.Empty;
}

using System;

namespace workshop21_authorization_role.Dtos.Auth;

public class AuthResponse
{
    public int UserId {get; set;}

    public string Username {get; set;} = string.Empty;

}

using System;
using System.ComponentModel.DataAnnotations;

namespace workshop20_jwt_authentication.Dtos.Auth;

public class LoginRequest
{   
    [Required]
    public string Username {get; set;} = string.Empty;

    [Required]
    public string Password {get; set;} = string.Empty;
}

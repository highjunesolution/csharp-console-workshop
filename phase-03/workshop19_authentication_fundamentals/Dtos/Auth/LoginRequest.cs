using System;
using System.ComponentModel.DataAnnotations;

namespace workshop19_authentication_fundamentals.Dtos.Auth;

public class LoginRequest
{   
    [Required]
    public string Username { get; set; } = string.Empty;


    [Required]
    public string Password { get; set; } = string.Empty;
}

using System;
using System.ComponentModel.DataAnnotations;

namespace workshop21_authorization_role.Dtos.Auth;

public class RegisterAuthRequest
{   
    [Required]
    [StringLength(30, MinimumLength = 5)]
    public string Username {get; set;} = string.Empty; 

    [Required]
    [StringLength(30, MinimumLength = 5)]
    public string Password {get; set;} = string.Empty;
}

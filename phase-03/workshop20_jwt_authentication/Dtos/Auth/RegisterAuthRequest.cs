using System;
using System.ComponentModel.DataAnnotations;

namespace workshop20_jwt_authentication.Dtos.Auth;

public class RegisterAuthRequest
{   
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Username {get; set;} = string.Empty;
    
    [Required]
    [StringLength(128, MinimumLength = 12)]
    public string Password {get; set;} = string.Empty;

}

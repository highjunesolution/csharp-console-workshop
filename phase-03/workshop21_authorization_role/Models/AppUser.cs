using System;
using workshop21_authorization_role.Authorization;

namespace workshop21_authorization_role.Models;

public class AppUser
{
    public int Id { get; set; }

    public string Username { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public string Role {get; set;} = AppRoles.Employee;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

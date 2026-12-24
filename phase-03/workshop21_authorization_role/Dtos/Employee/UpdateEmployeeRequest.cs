using System;
using System.ComponentModel.DataAnnotations;

namespace workshop21_authorization_role.Dtos.Employee;

public class UpdateEmployeeRequest
{
    [Required]
    [StringLength(10, MinimumLength = 3)]
    public string EmployeeCode { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    public string? Department { get; set; }

    public bool IsActive { get; set; } = true;
}

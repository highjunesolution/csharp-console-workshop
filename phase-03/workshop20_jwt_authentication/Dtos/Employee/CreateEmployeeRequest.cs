using System;
using System.ComponentModel.DataAnnotations;

namespace workshop20_jwt_authentication.Dtos.Employee;

public class CreateEmployeeRequest
{   
    [Required]
    [StringLength(20, MinimumLength = 3)]
    public string EmployeeCode { get; set; } = string.Empty;

    [Required]
    [StringLength(20, MinimumLength = 3)]
    public string FullName { get; set; } = string.Empty;

    public string? Department { get; set; }
}

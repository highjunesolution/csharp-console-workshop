using System;
using System.ComponentModel.DataAnnotations;

namespace workshop19_authentication_fundamentals.Dtos;

public class UpdateEmployeeRequest
{   
    [Required]
    [StringLength(20)]
    public string EmployeeCode {get; set;} = string.Empty;

    [Required]
    [StringLength(100)]
    public string FullName {get; set;} = string.Empty;

    [StringLength(50)]
    public string? Department {get; set;}

    [Required]
    public bool IsActive {get; set;}
}

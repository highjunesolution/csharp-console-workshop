using System;
using System.ComponentModel.DataAnnotations;

namespace workshop18_search_sort_pagination.Dtos.Employee;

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

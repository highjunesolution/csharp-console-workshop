using System;
using System.ComponentModel.DataAnnotations;

namespace workshop18_search_sort_pagination.Dtos.Employee;

public class CreateEmployeeRequest
{   
    [Required]
    [MaxLength(20)]
    public string EmployeeCode {get; set;} = string.Empty;

    [Required]
    [MaxLength(100)]
    public string FullName {get; set;} = string.Empty;

    [MaxLength(50)]
    public string? Department {get; set;}
}

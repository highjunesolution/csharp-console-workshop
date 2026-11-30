using System;

namespace workshop13_minimalapi.Models;

public class Employee
{
    public int Id {get; set;}
    
    public string EmployeeCode {get; set;} = string.Empty;

    public string FullName {get; set;} = string.Empty;

    public string? Department {get; set;} = string.Empty;

    public bool IsActive {get; set;}
}

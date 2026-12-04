using System;

namespace workshop18_search_sort_pagination.Models;

public class Employee
{
    public int Id {get; set;}

    public string EmployeeCode {get; set;} = string.Empty;

    public string FullName {get; set;} = string.Empty;

    public string? Department {get; set;}

    public bool IsActive {get; set;}
}

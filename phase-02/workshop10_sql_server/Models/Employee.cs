using System;

namespace workshop10_sql_server.Models;

public class Employee
{
    public int Id { get; set; }
    
    public string EmployeeCode {get; set;} = string.Empty;

    public string FullName {get; set;} = string.Empty;

    public string? Department {get; set;}

    public bool IsActive {get; set;}
}

using System;

namespace workshop16_service_repository_layer.Dtos.Employee;

public class EmployeeResponse
{
    public int Id {get; set;}

    public string EmployeeCode {get; set;} = string.Empty;

    public string FullName {get; set;} = string.Empty;

    public string? Department {get; set;}

    public bool IsActive {get; set;}
}
using System;

namespace workshop19_authentication_fundamentals.Dtos;

public class EmployeeResponse
{
    public int Id { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string? Department { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}

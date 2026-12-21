using System;

namespace workshop20_jwt_authentication.Dtos.Employee;

public class EmployeeResponse
{
    public int Id { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string? Department { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}

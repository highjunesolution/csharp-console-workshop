using System;

namespace workshop21_authorization_role.Dtos.Employee;

public class EmployeeResponse
{
    public int Id { get; set; }

    public string EmployeeCode { get; set; } = "";

    public string FullName { get; set; } = "";

    public string? Department { get; set; }

    public bool IsActive { get; set; }
}

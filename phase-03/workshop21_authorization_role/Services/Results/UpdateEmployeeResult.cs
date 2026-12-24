using System;
using workshop21_authorization_role.Dtos.Employee;

namespace workshop21_authorization_role.Services.Results;

public enum UpdateEmployeeStatus
{
    Success,
    NotFound,
    DuplicateEmployeeCode,
}

public class UpdateEmployeeResult
{
    public UpdateEmployeeStatus Status { get; set; }

    public EmployeeResponse? Employee { get; set; }
}

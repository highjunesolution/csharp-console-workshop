using System;
using workshop20_jwt_authentication.Dtos.Employee;

namespace workshop20_jwt_authentication.Services.Results;

public enum UpdateEmployeeStatus
{
    Success,
    NotFound,
    DuplicateEmployeeCode
}

public class UpdateEmployeeResult
{
    public UpdateEmployeeStatus Status {get; set;}

    public EmployeeResponse? Employee {get; set;}
}

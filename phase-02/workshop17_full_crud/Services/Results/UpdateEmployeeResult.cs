using System;
using workshop17_full_crud.Dtos.Employee;

namespace workshop17_full_crud.Services.Results;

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

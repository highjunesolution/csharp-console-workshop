using System;
using workshop19_authentication_fundamentals.Dtos;

namespace workshop19_authentication_fundamentals.Services.Results;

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

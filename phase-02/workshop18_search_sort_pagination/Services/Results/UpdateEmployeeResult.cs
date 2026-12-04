using System;
using workshop18_search_sort_pagination.Dtos.Employee;

namespace workshop18_search_sort_pagination.Services.Results;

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

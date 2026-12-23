using System;
using System.ComponentModel.DataAnnotations;

namespace workshop21_authorization_role.Dtos.Employee;

public class EmployeeQueryRequest
{
    [StringLength(100)]
    public string? Search { get; set; }

    public string SortBy { get; set; } = "id";

    [RegularExpression("^(asc|desc)$", ErrorMessage = "SortDir must be 'asc' or 'desc'")]
    public string SortDir { get; set; } = "asc";

    public int Page {get; set;} = 1;

    public int PageSize {get; set;} = 10;
}

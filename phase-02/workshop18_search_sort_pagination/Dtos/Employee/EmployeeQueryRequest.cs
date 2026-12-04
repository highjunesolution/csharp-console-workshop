using System;
using System.ComponentModel.DataAnnotations;

namespace workshop18_search_sort_pagination.Dtos.Employee;

public class EmployeeQueryRequest
{   
    [StringLength(100)]
    public string? Search {get; set;}

    public string SortBy {get; set;} = "id";

    [RegularExpression("^(asc|desc)$", ErrorMessage = "SortDir must be 'asc' or 'desc'. ")]
    public string SortDir {get; set;} = "asc";

    [Range(1, int.MaxValue)]
    public int Page {get; set;} = 1;

    [Range(1, 100)]
    public int PageSize {get; set;} = 10;



}

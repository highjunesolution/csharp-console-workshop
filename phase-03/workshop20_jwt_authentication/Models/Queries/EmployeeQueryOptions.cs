using System;

namespace workshop20_jwt_authentication.Models.Queries;

public class EmployeeQueryOptions
{
    public string? Search { get; set; }

    public string SortBy { get; set; } = "id";

    public bool Descending { get; set; }

    public int Page { get; set; }

    public int PageSize { get; set; }
}

using System;
using System.Collections.Generic;

namespace workshop12b_database_first.Models;

public partial class Employee
{
    public int Id { get; set; }

    public string EmployeeCode { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string? Department { get; set; }

    public bool IsActive { get; set; }
}

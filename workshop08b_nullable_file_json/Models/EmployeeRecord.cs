using System;

namespace workshop08b_nullable_file_json.Models;

public class EmployeeRecord
{
    public string EmployeeCode {get; set;} = string.Empty;
    public string FullName {get; set;} = string.Empty;
    public string Department {get; set;} = string.Empty;
    public decimal Salary {get; set;}

    public DateTime CreatedAt {get; set;}
    public DateTime? UpdatedAt {get; set;}
    
}

using System;

namespace workshop11_ef_core.Models;

// EF Core เรียก class ที่ Mapping กับข้อมูล Database ว่า Entity
// ดังนั้น Employee 
// เรียกได้ว่า Employee Entity
public class Employee
{
    public int Id { get; set; }

    public string EmployeeCode {get; set;} = string.Empty;

    public string FullName {get; set;} = string.Empty;

    public string? Department {get; set;}

    public bool IsActive {get; set;}
}



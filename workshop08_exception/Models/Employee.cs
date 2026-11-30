using System;

namespace workshop08_exception.Models;

public abstract class Employee
{
    public string EmployeeCode { get; protected set; }
    public string FullName { get; protected set; }
    public string Department { get; protected set; }
    public Employee(string employeeCode, string fullName, string department)
    {
        if(string.IsNullOrWhiteSpace(employeeCode))
        {
            throw new ArgumentException("Employee Code is reuiqred");
        }

        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("Full name is reuiqred");
        }

        if(string.IsNullOrWhiteSpace(department))
        {
            throw new ArgumentException("Department is required");
        }

        EmployeeCode = employeeCode.Trim();
        FullName = fullName.Trim();
        Department = department.Trim();
    }

    public abstract decimal CalcualaptePay();
}

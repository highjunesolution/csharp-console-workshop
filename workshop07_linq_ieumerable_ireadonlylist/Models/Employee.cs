using System;

namespace workshop07_linq_ieumerable_ireadonlylist.Models;

public abstract class Employee
{
    public string EmployeeCode { get; protected set; }
    public string FullName { get; protected set; }
    public string Department { get; protected set; }

    public abstract decimal CalculatePay(); // class แม่ไม่ได้ implement

    protected Employee(string employeeCode, string fullName, string department)
    {
        if (string.IsNullOrWhiteSpace(employeeCode))
        {
            throw new ArgumentException("Employee code is required");
        }

        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("Full name is required");
        }

        if (string.IsNullOrWhiteSpace(department))
        {
            throw new ArgumentException("Department is required");
        }

        EmployeeCode = employeeCode.Trim();
        FullName = fullName.Trim();
        Department = department.Trim();
    }
}

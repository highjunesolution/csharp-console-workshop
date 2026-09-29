using System;
using workshop08_exception.Services;

namespace workshop08_exception.Models;

public class FullTimeEmployee : Employee, IEditableEmplyee
{
    public decimal OtHours { get; private set; }
    public decimal OtRate { get; private set; }

    public FullTimeEmployee(
        string employeeCode,
        string fullname,
        string department,
        decimal otHours,
        decimal otRate
    )
        : base(employeeCode, fullname, department)
    {
        if (otHours < 0)
        {
            throw new ArgumentException("OT Hours cannot be negative");
        }
        if (otRate < 0)
        {
            throw new ArgumentException("OT Rate cannot be negative");
        }

        OtHours = otHours;
        OtRate = otRate;
    }

    public override decimal CalcualaptePay()
    {
        return OtHours * OtRate;
    }

    public void ChangeDepartment(string department)
    {
        if(string.IsNullOrWhiteSpace(department))
        {
            throw new ArgumentException("Department is required");
        }

        Department = department.Trim();
    }

}

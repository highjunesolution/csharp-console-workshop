using System;

namespace workshop07_linq_ieumerable_ireadonlylist.Models;

public class ContractEmployee : Employee
{
    public decimal WorkHours { get; private set; }
    public decimal HourlyRate { get; private set; }

    public ContractEmployee(
        string employeeCode,
        string fullName,
        string department,
        decimal workHours,
        decimal hourlyRate
    )
        : base(employeeCode, fullName, department)
    {
        if (workHours < 0)
        {
            throw new ArgumentException("Work hours cannot be negative");
        }
        if (hourlyRate < 0)
        {
            throw new ArgumentException("Hourly rate cannot be negative");
        }
        WorkHours = workHours;
        HourlyRate = hourlyRate;
    }

    public override decimal CalculatePay()
    {
        return WorkHours * HourlyRate;
    }
}

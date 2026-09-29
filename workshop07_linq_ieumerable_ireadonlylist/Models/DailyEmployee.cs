using System;
using workshop07_linq_ieumerable_ireadonlylist.Models;

namespace workshop07_linq_ieumerable_ireadonlylist;

public class DailyEmployee : Employee
{
    public decimal DaysWorked { get; private set; }
    public decimal DailyRate { get; private set; }

    public DailyEmployee(
        string employeeCode,
        string fullName,
        string department,
        decimal daysWorked,
        decimal dailyRate
    )
        : base(employeeCode, fullName, department)
    {
        if (daysWorked < 0)
        {
            throw new ArgumentException("Day worked cannot be negative");
        }
        if (dailyRate < 0)
        {
            throw new ArgumentException("Daily rate cannot be negative");
        }

        DaysWorked = daysWorked;
        DailyRate = dailyRate;
    }

    public override decimal CalculatePay()
    {
        return DaysWorked * DailyRate;
    }
}

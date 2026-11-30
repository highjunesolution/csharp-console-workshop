using System;

namespace workshop08_exception.Models;

public class DailyEmployee : Employee
{
    public decimal DaysWorked {get; private set;}
    public decimal DailyRate {get; private set;}

    public DailyEmployee(string employeeCode, string fullname, string department, decimal dailyRate, decimal daysWorked) : base(employeeCode, fullname, department)
    {
        if(daysWorked < 0)
        {
            throw new ArgumentException("Day worked cannot be negative");
        }

        if(dailyRate < 0)
        {
            throw new ArgumentException("Daily rate cannot be negative");
        }

        DaysWorked = daysWorked;
        DailyRate = dailyRate;
    }

    public override decimal CalcualaptePay()
    {
        return DaysWorked * DailyRate;
    }

}

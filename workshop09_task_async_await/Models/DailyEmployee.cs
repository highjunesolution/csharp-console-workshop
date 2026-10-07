using System;
using System.Net.NetworkInformation;

namespace workshop09_task_async_await.Models;

public class DailyEmployee : Employee
{
    public decimal DaysWorked {get; private set;}
    public decimal DailyRate {get; private set;}

    public DailyEmployee(string employeeCode, string fullName, string department, decimal dailyWorked, decimal dailyRate) : base(employeeCode, fullName, department)
    {
        if(dailyWorked < 0) throw new ArgumentException("Day worked cannot be negative");

        if(dailyRate < 0) throw new ArgumentException("Daily rate cannot be negative");

        DaysWorked = dailyWorked;
        DailyRate = dailyRate;
    }

    public override decimal CalculatePay()
    {
        return DaysWorked * DailyRate;
    }
}

using System;

namespace workshop09b_httpClient_external_api.Models;

public class DailyEmployee : Employee
{
    public decimal DaysWorked { get; private set; }
    public decimal DailyRate { get; private set; }

    public DailyEmployee(string employeeCode, string fullName, string department, decimal daysWorked, decimal dailyRate) : base(employeeCode, fullName, department)
    {
        if(daysWorked < 0) throw new ArgumentException("Day worked count cannot be negative");    
        if(dailyRate < 0) throw new ArgumentException("Daily rate cannot be negative");    

        DaysWorked = daysWorked;
        DailyRate = dailyRate;
    }

    public override decimal CalculateTotalPay() => DailyRate * DaysWorked;

}

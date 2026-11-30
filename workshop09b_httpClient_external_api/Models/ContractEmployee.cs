using System;

namespace workshop09b_httpClient_external_api.Models;

public class ContractEmployee : Employee
{
    public decimal WorkHours {get; private set;}
    public decimal HourlyRate {get; private set;}

    public ContractEmployee(string employeeCode, string fullName, string department, decimal workHours, decimal hourlyRate) : base(employeeCode, fullName, department)
    {
        if(workHours < 0) throw new ArgumentException("Work hours count cannot be negative");    
        if(hourlyRate < 0) throw new ArgumentException("Hourly rate cannot be negative");    
    }

    public override decimal CalculateTotalPay() => WorkHours * HourlyRate;
}

using System;

namespace workshop08_exception.Models;

public class ContractEmployee : Employee
{
    public decimal WorkHours {get; private set;}
    public decimal HourlyRate {get; private set;}
    public ContractEmployee(string employeeCode, string fullname, string department, decimal workHours, decimal hourlyRate) : base(employeeCode, fullname, department)
    {
        if(workHours < 0)
        {
            throw new ArgumentException("Work hours cannot be negative");
        }

        if(hourlyRate < 0)
        {
            throw new ArgumentException("Hourly rate cannot be negative");
        }

        WorkHours = workHours;
        HourlyRate = hourlyRate;
    }

    public override decimal CalcualaptePay()
    {
        return WorkHours * HourlyRate;
    }
}

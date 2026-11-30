using System;
using workshop09b_httpClient_external_api.Services;

namespace workshop09b_httpClient_external_api.Models;

public class FullTimeEmployee : Employee, IEditableEmployee
{
    public decimal OtHours {get; private set;}
    public decimal OtRate {get; private set;}

    public FullTimeEmployee(string employeeCode, string fullName, string department, decimal otHours, decimal otRate) : base(employeeCode, fullName, department)
    {
        if(otHours < 0) throw new ArgumentException("OT hours cannot be negative");    
        if(otRate < 0) throw new ArgumentException("OT rate cannot be negative");    

        OtHours = otHours;
        OtRate = otRate;
    }

    public override decimal CalculateTotalPay()
    {
        return OtHours * OtRate;
    }

    public void ChangeDepartment(string department)
    {
        Department = department;
    }
}

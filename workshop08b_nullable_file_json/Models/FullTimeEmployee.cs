using System;

namespace workshop08b_nullable_file_json.Models;

public class FullTimeEmployee : Employee
{
    public decimal OtHours {get; private set;}
    public decimal OtRate {get; private set;}

    public FullTimeEmployee(string employeeCode, string fullName, string department, decimal otHours, decimal otRate):base(employeeCode, fullName, department)
    {
        if(otHours < 0 ) throw new ArgumentException("OT Hours cannot be negative"); 
        if(otRate < 0 ) throw new ArgumentException("OT rate cannot be negative"); 

        OtHours = otHours;
        OtRate = otRate;
    }

    public override decimal CalculatePay()
    {
        return OtHours * OtRate;
    }
}

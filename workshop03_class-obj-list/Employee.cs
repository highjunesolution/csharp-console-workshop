public class Employee
{
    public string EmployeeCode { get; set; }
    public string FullName { get; set; }
    public int ShiftValue { get; set; }
    public string ShiftName { get; set; }
    public decimal OtHours { get; set; }
    public decimal OtRate { get; set; }
    public string Department { get; set; }

    public decimal TotalOtPay
    {
        get { return OtHours * OtRate; }
    }

    public Employee(string employeeCode, string fullName, int shiftValue, string shiftName, decimal otHours, decimal otRate, string department)
    {
        EmployeeCode = employeeCode;
        FullName = fullName;
        ShiftValue = shiftValue;
        ShiftName = shiftName;
        OtHours = otHours;
        OtRate = otRate;
        Department = department;
    }
}


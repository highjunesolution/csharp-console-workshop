namespace workshop05_inheritance_abs_interface.Models
{
    public class ContractEmployee : Employee
    {
        public decimal WorkHours { get; private set; }
        public decimal HourlyRate { get; private set; }

        // Constructor และ base ส่ง property ไปหา class แม่
        public ContractEmployee(string employeeCode, string fullName, string department, decimal workHours, decimal hourlyRate) : base(employeeCode, fullName, department)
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
}
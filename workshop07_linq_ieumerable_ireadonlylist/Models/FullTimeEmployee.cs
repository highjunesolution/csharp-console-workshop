using workshop07_linq_ieumerable_ireadonlylist.Services;

namespace workshop07_linq_ieumerable_ireadonlylist.Models
{
    public class FullTimeEmployee : Employee, IEditableEmployee
    {
        public decimal OtHours { get; private set; }
        public decimal OtRate { get; private set; }

        public FullTimeEmployee(string employeeCode, string fullName, string department, decimal otHours, decimal otRate) : base(employeeCode, fullName, department)
        {
            if (otHours < 0)
            {
                throw new ArgumentException("OT Hours cannot be negative");
            }
            if (otRate < 0)
            {
                throw new ArgumentException("OT Rate cannot be negative");
            }

            OtHours = otHours;
            OtRate = otRate;
        }

        public override decimal CalculatePay() => OtHours * OtRate;

        public void ChangeDepartment(string department)
        {
            if (string.IsNullOrWhiteSpace(department))
            {
                throw new ArgumentException("Department is required");
            }

            Department = department.Trim();
        }

    }
}

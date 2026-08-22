using workshop05_inheritance_abs_interface.Services;

namespace workshop05_inheritance_abs_interface.Models
{
    public class FullTimeEmployee : Employee, IEditableEmployee // FullTimeEmployee สืบทอดคุณสมบัติจาก Employee
    {
        // class ลูกได้ property จาก class แม่ Employee ด้วย
        // public string EmployeeCode { get; protected set; }
        // public string FullName { get; protected set; }
        // public string Department { get; protected set; }

        public decimal OtHours { get; private set; }
        public decimal OtRate { get; private set; }

        // กำหนด Constructor ของ Class ลูก
        // : base หมายถึงส่งข้อมูลไปให้ Constructor ของ Employee
        public FullTimeEmployee(string employeeCode, string fullName, string department, decimal otHours, decimal otRate) : base(employeeCode, fullName, department)
        {
            if (otHours < 0)
            {
                throw new ArgumentException("OT hours cannot be negative");
            }

            if (otRate < 0)
            {
                throw new ArgumentException("OT rate cannot be negative");
            }
            OtHours = otHours;
            OtRate = otRate;
        }

        // override คือ Implement method ที่ class แม่กำหนดไว้
        public override decimal CalculatePay()
        {
            return OtHours * OtRate;
        }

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
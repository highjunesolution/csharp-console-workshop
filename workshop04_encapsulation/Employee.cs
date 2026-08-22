namespace workshop04_encapsulation
{
    public class Employee
    {
        // Property
        public string EmployeeCode { get; private set; }
        public string FullName { get; private set; }
        public string Department { get; private set; }


        public int ShiftValue { get; private set; }
        public string ShiftName { get; private set; }

        public decimal OtHours { get; private set; }
        public decimal OtRate { get; private set; }

        public decimal TotalOtPay => OtRate * OtHours;

        // Constructor
        public Employee(string employeeCode, string fullName, string department, int shiftValue, decimal otHours)
        {
            // Guard Case
            if (string.IsNullOrWhiteSpace(employeeCode))
            {
                throw new ArgumentException("Employee Code is required");
            }

            if (string.IsNullOrWhiteSpace(fullName))
            {
                throw new ArgumentException("Employee name is required");
            }

            if (string.IsNullOrWhiteSpace(department))
            {
                throw new ArgumentException("Department is required");
            }

            ValidateOtHours(otHours);

            // Assign value to Employee Object
            EmployeeCode = employeeCode.Trim(); // assign from constructor
            FullName = fullName.Trim(); // assign from constructor
            Department = department.Trim(); // assign from constructor
            OtHours = otHours; // assign from constructor

            SetShift(shiftValue); // assign from internal method - private method
        }

        public void UpdateOtHours(decimal otHours)
        {
            ValidateOtHours(otHours);
            OtHours = otHours;
        }

        public void ChangeShift(int shiftValue)
        {
            SetShift(shiftValue);
        }

        public void ChangeDepartment(string departmentName)
        {
            if (string.IsNullOrWhiteSpace(departmentName))
            {
                throw new ArgumentException("Department name is required");
            }

            Department = departmentName.Trim();
        }

        public void ChangeFullName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
            {
                throw new ArgumentException("Full name is required");
            }

            FullName = fullName.Trim();
        }


        // เรียกใช้จากภายนอก class ไม่ได้
        private void SetShift(int shiftValue)
        {
            switch (shiftValue)
            {
                case 1:
                    ShiftValue = 1;
                    ShiftName = "Day";
                    OtRate = 100m;
                    break;
                case 2:
                    ShiftValue = 2;
                    ShiftName = "Night";
                    OtRate = 120m;
                    break;
                case 3:
                    ShiftValue = 3;
                    ShiftName = "Afternoon";
                    OtRate = 110m;
                    break;
                default:
                    throw new ArgumentException("Shift must be 1, 2, or 3.");
            }
        }

        private static void ValidateOtHours(decimal otHours)
        {
            if (otHours < 0)
            {
                throw new ArgumentException("OT Hours cannot be negative");
            }
        }
    }
}
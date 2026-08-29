namespace workshop05_inheritance_abs_interface
{
    // Abstraction เป็นแนวคิดกว้างกว่า abstract class
    //  คนใช้งานควรรู้แค่ว่าต้องเรียกอะไร ไม่จำเป็นต้องรู้รายละเอียดข้างในทำยังไง
    // เช่น คนใช้ไม่จำเป็นต้องรู้ว่า Full-Time กับ Contract คำนวณต่างกันอย่างไร


    // Abstract Class
    // Employee เป็น Class แม่สำหรับให้ Class อื่นสืบทอด แต่ไม่ควรสร้าง Employee ตรงๆ
    // Employee employee = new Employee(); จะทำไม่ได้
    public abstract class Employee // Employee เป็นแนวคิดกลาง แต่ของจริงเป็น FullTimeEmployee, ContractEmployee
    {
        // protected 
        // ภายนอกอ่านได้
        // Class Employee แก้ได้
        // Class ลูกของ Employee แก้ได้
        // Program.cs แก้ตรงๆไม่ได้
        public string EmployeeCode { get; protected set; }
        public string FullName { get; protected set; }
        public string Department { get; protected set; }

        // abstract method
        // Employee ทุกประเภทต้องคำนวณค่าตอบแทนได้
        // แต่ class แม่ไม่รู้ว่าจะคำนวณยังไง
        public abstract decimal CalculatePay(); // สังเกตว่าไม่มี {} เพราะ class แม่ไม่ได้ implement

        // จริงๆ ก็ไม่สามารถเรียกใช้งานแบบ Employee employee = new Employee() ได้อยู่แล้ว
        // เพราะ ตอนประกาศ class ใช้ abstract class Employee
        // แต่ก็ควรกำหนด access modifier เป็น protected แทน public เพื่อให้สื่อความหมายและสอดคล้องกับทำงาน จะดีกว่า
        protected Employee(string employeeCode, string fullName, string department)
        {
            if (string.IsNullOrWhiteSpace(employeeCode))
            {
                throw new ArgumentException("Employee Code is required");
            }

            if (string.IsNullOrWhiteSpace(fullName))
            {
                throw new ArgumentException("Full name is required");
            }

            if (string.IsNullOrWhiteSpace(department))
            {
                throw new ArgumentException("Department is required");
            }
            EmployeeCode = employeeCode.Trim();
            FullName = fullName.Trim();
            Department = department.Trim();
        }
    }
}
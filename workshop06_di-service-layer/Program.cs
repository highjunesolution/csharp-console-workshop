// Inheritance สืบทอดคุณบัติ ความสามารถจาก Class แม่
// Abstraction ซ่อนลายละเอียดที่ไม่จำเป็น และบังคับให้ Class ลูกทำบางอย่าง
// Interface กำหนดสัญญาว่า Class ที่ใช้ Interface นี้ต้องมี Method อะไร


// Poymorphism
// แม้ตัวแปรจะเป็น Employee แต่ Object จริงเป็นคนละประเภท
// Employee employee1 = new FullTimeEmployee("236002", "Jirayu Suriwan", "HRGA", 25, 120);
// Employee employee2 = new ContractEmployee("260129", "Jirayu Suriwan", "MIS", 1, 200);

// Console.WriteLine(employee1.CalculatePay());
// Console.WriteLine(employee2.CalculatePay());

// List<Employee> employees = new();
// employees.Add(employee1);
// employees.Add(employee2);
// foreach (Employee employee in employees)
// {
//     Console.WriteLine($"{employee.FullName} : {employee.CalculatePay():N2}");
// }

using workshop06_di_service_layer;
using workshop06_di_service_layer.Models;
using workshop06_di_service_layer.Services;

IEmployeeService employeeService = new EmployeeService();
EmployeeManager employeeManager = new EmployeeManager(employeeService);
// employeeService ไม่ได้เป็น dependency ด้วยตัวชื่อของมัน 
// แต่ object ที่ตัวแปร employeeService อ้างถึง คือ EmployeeManager มี Dependency คือ IEmployeeService

FullTimeEmployee employee1 = new FullTimeEmployee("260129", "Jirayu Suriwan", "MIS", 1, 400);
ContractEmployee employee2 = new("236002", "Jirayu Suriwan", "HRGA", 20, 200);
DailyEmployee employee3 = new("1234", "John Lennon", "B5", 20, 300);

employee1.ChangeDepartment("C0");

// employeeService.Add(employee1);
// employeeService.Add(employee2);
// employeeService.Add(employee3);
employeeManager.Register(employee1);
employeeManager.Register(employee2);
employeeManager.Register(employee3);


List<Employee> employees = employeeManager.GetEmployees();

foreach (Employee employee in employees)
{
    Console.WriteLine(
        $"{employee.EmployeeCode} | " +
        $"{employee.FullName} | " +
        $"{employee.Department} | " +
        $"{employee.CalculatePay():N2} THB"
        );
}

// 🎯 เป้าหมายคือให้คุณเข้าใจ:
// - IReadOnlyList<T> คืออะไร
// "นี่คือ Collection แบบ List แต่ให้คนข้างนอกอ่านอย่างเดียว"


// - IEnumerable<T> คืออะไร
// ============== LINQ คืออะไร ==============
// LINQ = Languae Integrated Query
// ใช้สำหรับ query collection เช่น List<Employee>
// EX: 
// employees.Where(...)
// employees.FirstOrDefault(...)
// employees.OrderBy(...)
// employees.Select(...)
// employees.Any(...)
// employees.Sum(...)
// ========================================

// ============== Where() ==============
// .Where() คืนค่า IEnumerable<T> 
// EX: var result = employees.Where(e=>e.Department == "mis")
// result ยังเป็น query ที่สามารถวนอ่านได้
// Where() return IEumerable<T>
// Where().ToList() return List<T>
// =====================================

// ============== FirstOrDefault() ==============
// หา Employee คนแรกที่ตรงเงื่อนไข
// Employee? employee = employess.FirstOrDefault(e=> e.employeeCode == "260129");
// ถ้าเจอ Employee object | ถ้าไม่เจอ null
// ==============================================

// ============== Select() ==============
// ใช้แปลงข้อมูล
// EX: สมมุติเรามี List<Employee> employees แต่ต้องการเฉพาะชื่อ
// IEnumerable<string> names = employees.Select(e=>e.FullName);
// Ex: Select เป็น Object ใหม่
// var result = employees.Select(e=> new {
//  e.EmployeeCode,
//  e.FullName,
//  Pay = e.CalculatePay()
// });
// ======================================

// ============== OrderBy() / OrderByDescending() ==============
//  OrderBy() เรียงตามชื่อ OrderByDescending() เรียงย้อนกลับ 
//  ThenBy() สมมุติเรียง Department ก่อน แล้วชื่อ
//  var result = employees.OrderBy(e=>e.Department).ThenBy(e=>e.FullName);
// =============================================================

// - Any() คืน bool
// - Sum()
// - Count()

// ============== Method Chaining ==============
//  LINQ มักเขียนต่อกันแบบนี้
// var result = employees
//                      .Where(e=>e.Department == "MIS")
//                      .OrderBy(e=>e.FullName)
//                      .ToList();
// employees -> เอาเฉพาะ MIS -> เรียงตามชื่อ -> แปลงเป็น List
// =============================================


// - ทำไมพอไป EF Core แล้วหน้าตามันคล้ายกันมาก

using System.Security.Cryptography.X509Certificates;
using workshop07_linq_ieumerable_ireadonlylist.Models;
using workshop07_linq_ieumerable_ireadonlylist.Services;

internal class Program
{
    private static void Main(string[] args)
    {
        IEmployeeService employeeService = new EmployeeService();
        EmployeeManager employeeManager = new EmployeeManager(employeeService);

        FullTimeEmployee emp1 = new FullTimeEmployee("260129", "JIRAYU SURIWAN", "MIS", 1, 400);
        ContractEmployee emp2 = new ContractEmployee("236002", "JIRAYU SURIWAN", "HRGA", 20, 200);
        DailyEmployee emp3 = new DailyEmployee("123456", "John Doe", "Development", 20, 300);
        FullTimeEmployee emp4 = new FullTimeEmployee("260130", "Jane Doe", "Development", 20, 3000);

        static void ShowTitle(string title)
        {
            Console.WriteLine();
            Console.WriteLine($"================ {title} ================");
        }

        static void ShowEmployees(List<Employee> employees)
        {
            foreach (Employee employee in employees)
            {
                Console.WriteLine(
                    $"{employee.EmployeeCode} | " +
                    $"{employee.FullName} | " +
                    $"{employee.Department} | " +
                    $"{employee.CalculatePay():N2} THB"
                );
            }
        }
        emp4.ChangeDepartment("C0");

        employeeManager.Register(emp1);
        employeeManager.Register(emp2);
        employeeManager.Register(emp3);
        employeeManager.Register(emp4);


        // IEnumerable<Employee> misEmployees = employeeManager.SearchByDepartment("MIS");
        // foreach (var item in misEmployees)
        // {
        //     Console.WriteLine(item.FullName);
        // }


        // IEnumerable<Employee> result = employeeManager.SearchByName("Jo");
        // foreach (var item in result)
        // {
        //     Console.WriteLine(item.FullName);
        // }

        // IEnumerable<Employee> resultCal = employeeManager.GetEmployeesByPay();
        // foreach (var item in resultCal)
        // {
        //     Console.WriteLine(item.CalculatePay());
        // }

        // decimal grandTotal = employeeManager.GetGrandTotalPay();
        // Console.WriteLine($"Grand Total : {grandTotal}");

        // IReadOnlyList<Employee> employees = employeeManager.GetEmployees();
        // foreach (Employee employee in employees)
        // {
        //     Console.WriteLine(
        //         $"{employee.EmployeeCode} | " +
        //         $"{employee.FullName} | " +
        //         $"{employee.Department} | " +
        //         $"{employee.CalculatePay():N2} THB"
        //     );
        // }

        ShowTitle("All Employees");
        IReadOnlyList<Employee> employees = employeeManager.GetEmployees();
        ShowEmployees(employees.ToList());

        ShowTitle("MIS Employees");
        IEnumerable<Employee> misEmployees = employeeManager.SearchByDepartment("MIS");
        ShowEmployees(misEmployees.ToList());

        ShowTitle("Highest Pay");
        IEnumerable<Employee> rankPay = employeeManager.GetEmployeesByPay();
        ShowEmployees([.. rankPay]);

        decimal grandTotal = employeeManager.GetGrandTotalPay();
        Console.WriteLine();
        Console.WriteLine($"Grand Total: {grandTotal}");
    }
}

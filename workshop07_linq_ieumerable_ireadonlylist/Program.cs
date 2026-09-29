using workshop07_linq_ieumerable_ireadonlylist;
using workshop07_linq_ieumerable_ireadonlylist.Models;
using workshop07_linq_ieumerable_ireadonlylist.Services;

IEmployeeService employeeService = new EmployeeService();
EmployeeManager employeeManager = new EmployeeManager(employeeService);

FullTimeEmployee emp1 = new("260129", "Jirayu James", "C0", 24, 500);
ContractEmployee emp2 = new("236002", "Erling Haaland", "City", 20, 200);
DailyEmployee emp3 = new DailyEmployee("123456", "Kevin", "B5", 20, 300);

emp1.ChangeDepartment("MIS");

employeeManager.Register(emp1);
employeeManager.Register(emp2);
employeeManager.Register(emp3);

// static void showOutput(string title, IReadOnlyList<Employee> employees)
// Collection อะไรก็ได้ที่ foreach ได้
static void showOutput(string title, IEnumerable<Employee> employees)
{
    Console.WriteLine($"========================= {title} =========================");
    foreach (Employee employee in employees)
    {
        Console.WriteLine(
            $"{employee.EmployeeCode} | "
                + $"{employee.FullName} | "
                + $"{employee.Department} | "
                + $"{employee.CalculatePay():N2} THB "
        );
    }
    Console.WriteLine();
}

Console.Clear();

// show all employess
IReadOnlyList<Employee> employees = employeeManager.GetEmployees();
showOutput("All Employees", employees);

// MIS Employees
IEnumerable<Employee> misEmp = employeeManager.SearchByDepartment("MIS");
showOutput("MIS Employess", misEmp.ToList().AsReadOnly());

// Hightest pay
IEnumerable<Employee> highPay = employeeManager.GetEmployeesByPay();
// showOutput("Hightest Pay", highPay.ToList().AsReadOnly()); ตัวนี้ก็ได้
showOutput("Hightest Pay", highPay);

// Grand total
Console.WriteLine($"Grand Total: {employeeManager.GetGrandTotalPay():N2} THB");

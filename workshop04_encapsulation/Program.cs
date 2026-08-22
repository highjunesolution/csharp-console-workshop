// Goal 🚀🎯
// Class คืออะไร
// Object คืออะไร
// Property คืออะไร
// Constructor คืออะไร
// คำสั่ง new ทำอะไร
// List<Employee> ใช้เก็บ Object หลายตัวอย่างไร
// Add(), Count และ foreach
// ส่ง Object เข้า Method
// Calculated Property

// ============ Programm =================
using workshop04_encapsulation;

Console.Clear();

List<Employee> employees = new();

while (true)
{
    ShowTitle("Employee OT Calculator");
    Employee employee = CreateEmployee();
    if (IsEmployeeCodeExists(employees, employee.EmployeeCode))
    {
        Console.WriteLine("Employee code is already exists!");
    }
    else
    {
        employees.Add(employee);
        PrintSummary(employee);
    }

    Console.WriteLine();
    Console.Write("Calculate another employee? (y/n): ");
    string? answer = Console.ReadLine();
    if (!string.Equals(answer, "y", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }
    Console.Clear();
}
PrintEmployeeList(employees);
PrintGrandSummary(employees);

// ============ Programm =================


static void ShowTitle(string label)
{
    Console.WriteLine($"====================== {label} ======================");
}

static Employee CreateEmployee()
{
    string employeeCode = ReadRequiredText("Employee Code");
    string employeeName = ReadRequiredText("Employee Name");
    string employeeDept = ReadRequiredText("Employee Department");
    decimal employeeOtHours = ReadOtHours();
    int employeeShift = ReadShift();

    Employee employee = new Employee(employeeCode, employeeName, employeeDept, employeeShift, employeeOtHours);
    return employee;
}

static string ReadRequiredText(string title)
{
    while (true)
    {

        Console.Write($"{title}: ");
        string? input = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(input))
        {
            return input;
        }
        Console.WriteLine($"{title} is required");
    }
}

static decimal ReadOtHours()
{
    while (true)
    {
        Console.Write("OT HOURS: ");
        string? input = Console.ReadLine();
        bool isValid = decimal.TryParse(input, out decimal otHours);
        if (isValid && otHours >= 0)
        {
            return otHours;
        }

        Console.WriteLine("OT Hours must be a number and can not less than 0");
    }
}

static int ReadShift()
{
    while (true)
    {
        Console.WriteLine("Input your shift");
        Console.WriteLine("1 : Day");
        Console.WriteLine("2 : Night");
        Console.WriteLine("3 : Afternoon");
        Console.Write("Shift :");
        string? input = Console.ReadLine();
        bool isValid = int.TryParse(input, out int shiftValue);
        if (isValid && shiftValue is 1 or 2 or 3)
        {
            return shiftValue;
        }
        Console.WriteLine("Shift must be 1 or 2 and 3");
    }

}

static bool IsEmployeeCodeExists(List<Employee> employees, string employeeCode)
{
    foreach (Employee employee in employees)
    {
        if (string.Equals(employee.EmployeeCode, employeeCode, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }
    }

    return false;
}

static void PrintSummary(Employee employee)
{
    Console.WriteLine();
    ShowTitle("OT Summary");

    Console.WriteLine(
        $"Employee Code : {employee.EmployeeCode}"
    );

    Console.WriteLine(
        $"Full name     : {employee.FullName}"
    );

    Console.WriteLine(
        $"Department    : {employee.Department}"
    );

    Console.WriteLine(
        $"Shift         : {employee.ShiftName} ({employee.ShiftValue})"
    );


    Console.WriteLine(
        $"OT Hours      : {employee.OtHours:N2}"
    );

    Console.WriteLine(
        $"OT Rate       : {employee.OtRate:N2} THB"
    );

    Console.WriteLine(
        $"Total OT Pay  : {employee.TotalOtPay:N2} THB"
    );
}

static void PrintEmployeeList(List<Employee> employees)
{
    Console.WriteLine();
    ShowTitle("Employee List");

    foreach (Employee employee in employees)
    {
        Console.WriteLine(
            $"{employee.EmployeeCode} | " +
            $"{employee.FullName} | " +
            $"{employee.Department} | " +
            $"{employee.ShiftName} | " +
            $"{employee.TotalOtPay:N2} THB"
        );
    }
}

static void PrintGrandSummary(List<Employee> employees)
{
    decimal grandTotal = 0m;
    foreach (Employee employee in employees)
    {
        grandTotal += employee.TotalOtPay;
    }

    Console.WriteLine();
    ShowTitle("Grand Summary");
    Console.WriteLine($"Total Employees : {employees.Count}");
    Console.WriteLine($"Grand Total     : {grandTotal:N2} THB");
}

// Employee first1 = new Employee("236002", "Jirayu Suriwan", "MIS", 1, 20);
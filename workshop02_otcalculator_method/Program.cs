Console.Clear();
decimal grandTotal = 0m;
int employeeCount = 0;
while (true)
{
    ShowTitle("Employee OT Calculator");
    string employeeCode = ReadRequiredText("Employee ID");
    string employeeName = ReadRequiredText("Employee Name");
    decimal employeeOtHours = ReadOtHours();
    int employeeShift = ReadShift();
    (string employeeShiftName, decimal employeeOtRate) = GetShiftInformation(employeeShift);
    decimal employeeTotalPay = CalculateOtPay(employeeOtHours, employeeOtRate);

    grandTotal += employeeTotalPay;
    employeeCount++;

    PrintSummary(employeeCode, employeeName, employeeShift, employeeShiftName, employeeOtHours, employeeOtRate, employeeTotalPay);

    Console.WriteLine();
    Console.Write("Calculate another employee? (y/n): ");
    string? answer = Console.ReadLine();
    if (!string.Equals(answer, "y", StringComparison.OrdinalIgnoreCase))
    {
        break; // ออกจาก Loop
    }
    Console.Clear();
}
Console.WriteLine();
ShowTitle("Grand Summary");
Console.WriteLine($"Total Employees : {employeeCount}");
Console.WriteLine($"Grand Total : {grandTotal:N2} THB");
Console.WriteLine("Program ended");

static string ReadRequiredText(string label)
{
    while (true)
    {
        Console.Write($"{label}: ");
        string? input = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(input))
        {
            return input.Trim();
        }

        Console.WriteLine($"{label} is required");
    }
}

static void ShowTitle(string title)
{
    Console.WriteLine($"================= {title} =================");
}

static decimal ReadOtHours()
{
    while (true)
    {
        Console.Write("OT Hours: ");
        string? input = Console.ReadLine();
        bool isValid = decimal.TryParse(input, out decimal otHours);
        if (isValid && otHours >= 0)
        {
            return otHours;
        }
        Console.WriteLine("OT Hours must be a number and cannot be negative");
    }
}

static int ReadShift()
{
    while (true)
    {
        Console.Write("Shift: ");
        string? input = Console.ReadLine();
        bool isValid = int.TryParse(input, out int shiftValue);

        if (isValid && shiftValue is 1 or 2 or 3)
        {
            return shiftValue;
        }
        Console.WriteLine("Shift must be 1 or 2 or 3");
    }
}

// tuple type
static (string ShiftName, decimal OtRate) GetShiftInformation(int shiftValue)
{
    return shiftValue switch
    {
        1 => ("Day", 100m),
        2 => ("Night", 120m),
        3 => ("Afternoon", 110m),
        _ => ("Unknown", 0m),
    };
}

static decimal CalculateOtPay(decimal otHours, decimal otRate)
{
    return otHours * otRate;
}

static void PrintSummary(
    string employeeCode,
    string fullName,
    int shiftValue,
    string shiftName,
    decimal otHours,
    decimal otRate,
    decimal totalOtPay
)
{
    Console.WriteLine();
    ShowTitle("OT Summary");
    Console.WriteLine($"Employee Code : {employeeCode}");
    Console.WriteLine($"Full name     : {fullName}");
    Console.WriteLine($"Shift         : {shiftName} ({shiftValue})");
    Console.WriteLine($"OT Hours      : {otHours:N2}");
    Console.WriteLine($"OT Rate       : {otRate:N2} THB");
    Console.WriteLine($"Total OT Pay  : {totalOtPay:N2} THB");
}
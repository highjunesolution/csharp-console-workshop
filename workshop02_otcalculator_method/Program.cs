while (true)
{
    Console.WriteLine();
    Console.WriteLine("============= Employee OT Calculator =============");

    string employeeCode = ReadRequiredText("Employee Code");
    string fullName = ReadRequiredText("Full name");
    decimal otHours = ReadOtHours();
    int shiftValue = ReadShift();

    (string shiftName, decimal otRate) =
        GetShiftInformation(shiftValue);

    decimal totalOtPay =
        CalculateOtPay(otHours, otRate);

    PrintSummary(
        employeeCode,
        fullName,
        shiftValue,
        shiftName,
        otHours,
        otRate,
        totalOtPay
    );

    Console.WriteLine();
    Console.Write("Calculate another employee? (y/n): ");
    string? answer = Console.ReadLine();

    if (!string.Equals(
        answer,
        "y",
        StringComparison.OrdinalIgnoreCase
    ))
    {
        break;
    }

    Console.Clear();
}

Console.WriteLine("Program ended.");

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

        Console.WriteLine($"{label} is required.");
    }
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

        Console.WriteLine(
            "OT Hours must be a number and cannot be negative."
        );
    }
}

static int ReadShift()
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("Shift");
        Console.WriteLine("1 = Day");
        Console.WriteLine("2 = Night");
        Console.WriteLine("3 = Afternoon");
        Console.Write("Select Shift: ");

        string? input = Console.ReadLine();

        bool isValid = int.TryParse(input, out int shiftValue);

        if (isValid && shiftValue is 1 or 2 or 3)
        {
            return shiftValue;
        }

        Console.WriteLine("Shift must be 1, 2 & 3");
    }
}

static (string ShiftName, decimal OtRate) GetShiftInformation(
    int shiftValue
)
{
    return shiftValue switch
    {
        1 => ("Day", 100m),
        2 => ("Night", 120m),
        3 => ("Afternoon", 110m),
        _ => ("Unknown", 0m)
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
    Console.WriteLine("================ OT Summary ================");
    Console.WriteLine($"Employee Code : {employeeCode}");
    Console.WriteLine($"Full name     : {fullName}");
    Console.WriteLine($"Shift         : {shiftName} ({shiftValue})");
    Console.WriteLine($"OT Hours      : {otHours:N2}");
    Console.WriteLine($"OT Rate       : {otRate:N2} THB");
    Console.WriteLine($"Total OT Pay  : {totalOtPay:N2} THB");
}
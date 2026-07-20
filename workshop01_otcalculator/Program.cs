Console.WriteLine("============= Employee OT Calculator =============");

Console.Write("Employee Code: ");
string? employeeCode = Console.ReadLine(); // string? รองรับกรณี Console.ReadLine() คืนค่า null

Console.Write("Full name: ");
string? fullName = Console.ReadLine();

Console.Write("OT Hours: ");
string? otHoursInput = Console.ReadLine();

Console.Write("Shift: ");
string? shiftInput = Console.ReadLine();

bool isValidOtHours = decimal.TryParse(
    otHoursInput,
    out decimal otHours
); // out คือ ตัวแปรผลลัพธ์

bool isValidShift = int.TryParse(shiftInput, out int shiftValue); // ใช้ try parse เพื่อกันกรณี Input เป็น "abc" มา จะไม่สามารถ parse ได้คืนค่าเป็น false โปรแกรมจะไม่เกิด Exception

if (string.IsNullOrWhiteSpace(employeeCode)) // เช็คว่าเป็นค่าว่าง หรือ " " ไหม
{
    Console.WriteLine("Employee code is required!");
    return;
}

if (string.IsNullOrWhiteSpace(fullName))
{
    Console.WriteLine("Fullname is required!");
    return;
}

if (!isValidOtHours)
{
    Console.WriteLine("OT Hours is invalid format");
    return;
}

if (otHours < 0)
{
    Console.WriteLine("OT hours cannot be negative");
    return;
}

if (!isValidShift)
{
    Console.WriteLine("Shift is invalid format");
    return;
}

decimal otRate;
string shiftName;
if (shiftValue == 1)
{
    shiftName = "Day";
    otRate = 100m;
}
else if (shiftValue == 2)
{
    shiftName = "Night";
    otRate = 120m;
}
else
{
    Console.WriteLine("Invalid Shift");
    return;
}




decimal totalOtPay = otHours * otRate;
Console.WriteLine();
Console.WriteLine("=========== OT Summary===========");
Console.WriteLine($"Employee Code : {employeeCode}");
Console.WriteLine($"Full name : {fullName}");
Console.WriteLine($"Shift : {shiftValue}");

Console.WriteLine($"Shift name : {shiftName}");
Console.WriteLine($"OT Hours : {otHours}");
Console.WriteLine($"OT rate : {otRate:N2} THB");
Console.WriteLine($"Total OT Pay : {totalOtPay:N2} THB");
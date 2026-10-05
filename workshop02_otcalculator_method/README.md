# Workshop 02: Method, Switch และ Loop

> แยกโปรแกรมคำนวณค่าล่วงเวลาออกเป็น Method ขนาดเล็ก ตรวจสอบข้อมูลด้วย Loop และรองรับการคำนวณพนักงานหลายคน

ใน Workshop 01 โปรแกรมสามารถคำนวณค่าล่วงเวลาได้แล้ว แต่คำสั่งทั้งหมดรวมอยู่ใน `Program.cs` ส่วนเดียว เมื่อโปรแกรมใหญ่ขึ้น โค้ดจะอ่าน แก้ไข และนำกลับมาใช้ซ้ำได้ยาก

Workshop นี้จะแบ่งหน้าที่ของโปรแกรมออกเป็น Method:

```text
Program
├── ReadRequiredText()      รับข้อความที่ห้ามว่าง
├── ReadOtHours()           รับและตรวจสอบชั่วโมง OT
├── ReadShift()             รับและตรวจสอบกะ
├── GetShiftInformation()   หาชื่อกะและอัตรา OT
├── CalculateOtPay()        คำนวณค่าล่วงเวลา
└── PrintSummary()          แสดงผลสรุป
```

แต่ละ Method มีหน้าที่ชัดเจน ทำให้โปรแกรมหลักอ่านเหมือนลำดับขั้นตอนการทำงาน

---

## เป้าหมายของ Workshop

เมื่อเรียนจบ ควรสามารถอธิบายและใช้งานเรื่องต่อไปนี้ได้:

- Method ช่วยจัดโครงสร้างโปรแกรมอย่างไร
- Parameter, Argument และ Return Value
- ความแตกต่างระหว่าง `void` กับ Method ที่คืนค่า
- การใช้ `while (true)` รับข้อมูลจนกว่าจะถูกต้อง
- ความแตกต่างระหว่าง `break` กับ `return`
- Switch Statement และ Switch Expression
- Pattern Matching แบบ `is 1 or 2 or 3`
- Tuple สำหรับคืนค่าหลายค่าพร้อมกัน
- การวนคำนวณพนักงานหลายคน
- การสะสม Grand Total

---

## ภาพรวมการทำงาน

```text
เริ่มโปรแกรม
     │
     ▼
รับข้อมูลพนักงาน ── ข้อมูลผิด ──► แจ้งเตือนและรับใหม่
     │ ข้อมูลถูกต้อง
     ▼
หาชื่อกะและอัตรา OT
     │
     ▼
คำนวณและแสดงผล
     │
     ▼
สะสมจำนวนพนักงานและยอดรวม
     │
     ▼
คำนวณคนถัดไปหรือไม่?
     ├── y ──► วนกลับไปรับข้อมูล
     └── ค่าอื่น ──► แสดง Grand Summary และจบโปรแกรม
```

---

## 1. Method คืออะไร?

Method คือชุดคำสั่งที่ตั้งชื่อไว้เพื่อทำงานหนึ่งอย่าง สามารถเรียกใช้ซ้ำได้โดยไม่ต้องเขียนคำสั่งชุดเดิมหลายรอบ

ตัวอย่าง Method สำหรับแสดงหัวข้อ:

```csharp
static void ShowTitle(string title)
{
    Console.WriteLine($"================= {title} =================");
}
```

เรียกใช้งานด้วย:

```csharp
ShowTitle("Employee OT Calculator");
ShowTitle("OT Summary");
```

โครงสร้างของ Method:

```text
static void ShowTitle(string title)
│      │    │         └── Parameter
│      │    └──────────── ชื่อ Method
│      └───────────────── Return Type
└──────────────────────── เรียกจาก Top-level Program ได้โดยตรง
```

| ส่วน | ความหมาย |
|---|---|
| `static` | เรียกใช้ Method ได้โดยไม่ต้องสร้าง Object ของ Class |
| `void` | Method นี้ไม่คืนค่า |
| `ShowTitle` | ชื่อ Method |
| `string title` | Parameter ชนิด `string` ชื่อ `title` |

> Workshop นี้ใช้ Top-level Statements ของ C# ดังนั้น Local Function ที่ประกาศใน `Program.cs` จึงเขียนเป็น `static` ได้

---

## 2. Parameter และ Argument

Method สามารถรับข้อมูลจากผู้เรียกผ่าน Parameter:

```csharp
static void ShowMessage(string message)
{
    Console.WriteLine(message);
}
```

เมื่อนำไปเรียกใช้:

```csharp
ShowMessage("Employee code is required.");
```

- `message` คือ Parameter ที่ประกาศไว้ใน Method
- `"Employee code is required."` คือ Argument ที่ส่งเข้าไปตอนเรียก Method

Method เดียวจึงทำงานกับข้อความที่แตกต่างกันได้:

```csharp
ShowMessage("Employee code is required.");
ShowMessage("Invalid OT Hours.");
ShowMessage("Program ended.");
```

ถ้าเคยเขียน JavaScript แนวคิดจะคล้ายกัน แต่ C# ต้องระบุชนิดข้อมูลของ Parameter:

```javascript
function showMessage(message) {
    console.log(message);
}
```

```csharp
static void ShowMessage(string message)
{
    Console.WriteLine(message);
}
```

---

## 3. Method ที่คืนค่า

Method นี้รับชั่วโมง OT และอัตราค่าจ้าง แล้วคืนผลคำนวณเป็น `decimal`:

```csharp
static decimal CalculateOtPay(decimal otHours, decimal otRate)
{
    decimal total = otHours * otRate;
    return total;
}
```

เรียกใช้งานด้วย:

```csharp
decimal totalOtPay = CalculateOtPay(3.5m, 100m);
```

ลำดับการทำงาน:

1. `3.5m` ถูกส่งให้ `otHours`
2. `100m` ถูกส่งให้ `otRate`
3. Method คำนวณ `otHours * otRate`
4. `return` ส่งค่า `350m` กลับไป
5. ค่าที่ได้ถูกเก็บใน `totalOtPay`

สามารถเขียนแบบสั้นลงได้:

```csharp
static decimal CalculateOtPay(decimal otHours, decimal otRate)
{
    return otHours * otRate;
}
```

หรือใช้ Expression-bodied Method:

```csharp
static decimal CalculateOtPay(decimal otHours, decimal otRate)
    => otHours * otRate;
```

### `void` กับ `decimal` ต่างกันอย่างไร?

| Return Type | ความหมาย |
|---|---|
| `void` | ทำงานแล้วไม่คืนค่า |
| `decimal` | ต้องคืนค่า `decimal` |
| `string` | ต้องคืนค่า `string` |
| `int` | ต้องคืนค่า `int` |
| `(string, decimal)` | คืน Tuple ที่ประกอบด้วยสองค่า |

---

## 4. รับข้อมูลจนกว่าจะถูกต้องด้วย Loop

ใน Workshop 01 เมื่อข้อมูลผิด โปรแกรมใช้ `return` และจบทันที ผู้ใช้จึงต้องเปิดโปรแกรมใหม่

Workshop นี้ใช้ `while (true)` เพื่อให้ผู้ใช้กรอกใหม่จนกว่าจะได้ข้อมูลที่ถูกต้อง:

```csharp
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
```

การทำงานของ Method:

```text
เริ่ม Loop
    │
    ▼
รับข้อความจากผู้ใช้
    │
    ▼
แปลงเป็น decimal ได้ และค่าไม่ติดลบหรือไม่?
    ├── ใช่ ──► return ค่าและออกจาก Method
    └── ไม่ใช่ ──► แสดง Error และวนรับใหม่
```

`while (true)` เป็น Loop ที่ไม่มีเงื่อนไขหยุดในวงเล็บ จึงต้องมีคำสั่งอย่าง `return` หรือ `break` เพื่อออกจาก Loop

### ทำไมใช้ `TryParse()`?

```csharp
bool isValid = decimal.TryParse(input, out decimal otHours);
```

`TryParse()` ไม่ทำให้โปรแกรมหยุดเมื่อผู้ใช้กรอกข้อความที่ไม่ใช่ตัวเลข:

- แปลงสำเร็จ: `isValid` เป็น `true` และได้ค่าใน `otHours`
- แปลงไม่สำเร็จ: `isValid` เป็น `false`

---

## 5. Method รับข้อความที่ห้ามว่าง

```csharp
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
```

Method เดียวสามารถนำกลับมาใช้กับหลายช่องข้อมูล:

```csharp
string employeeCode = ReadRequiredText("Employee ID");
string employeeName = ReadRequiredText("Employee Name");
```

`string.IsNullOrWhiteSpace(input)` จะตรวจว่า input เป็น `null` ข้อความว่าง หรือข้อความที่มีเฉพาะช่องว่าง

`Trim()` ใช้ลบช่องว่างด้านหน้าและด้านหลัง:

```text
"   JIRAYU   " → "JIRAYU"
```

การรวม Validation ไว้ใน Method ช่วยลดโค้ดซ้ำและทำให้ทุกช่องใช้กฎเดียวกัน

---

## 6. เลือกข้อมูลด้วย `switch`

กรณีที่ตรวจค่าของตัวแปรเดียวกันหลายค่า สามารถใช้ Switch Statement:

```csharp
switch (shiftValue)
{
    case 1:
        shiftName = "Day";
        otRate = 100m;
        break;

    case 2:
        shiftName = "Night";
        otRate = 120m;
        break;

    case 3:
        shiftName = "Afternoon";
        otRate = 110m;
        break;

    default:
        shiftName = "Unknown";
        otRate = 0m;
        break;
}
```

`break` ในแต่ละ `case` ใช้ออกจาก `switch` หลังทำงานเสร็จ

---

## 7. Switch Expression

C# มีรูปแบบที่กระชับกว่า เรียกว่า Switch Expression:

```csharp
static string GetShiftName(int shiftValue)
{
    return shiftValue switch
    {
        1 => "Day",
        2 => "Night",
        3 => "Afternoon",
        _ => "Unknown"
    };
}
```

เครื่องหมาย `_` คือ Discard Pattern ใช้แทนกรณีอื่นทั้งหมด คล้ายกับ `default` ใน Switch Statement

แต่ชื่อกะและอัตรา OT มาจาก `shiftValue` เดียวกัน จึงสามารถรวมเป็น Method เดียวและคืนสองค่าพร้อมกันได้

---

## 8. คืนหลายค่าด้วย Tuple

Tuple ช่วยรวมค่าหลายค่าเป็นผลลัพธ์เดียว:

```csharp
static (string ShiftName, decimal OtRate)
    GetShiftInformation(int shiftValue)
{
    return shiftValue switch
    {
        1 => ("Day", 100m),
        2 => ("Night", 120m),
        3 => ("Afternoon", 110m),
        _ => ("Unknown", 0m)
    };
}
```

Return Type `(string ShiftName, decimal OtRate)` หมายถึงผลลัพธ์ประกอบด้วย:

1. `string` ชื่อ `ShiftName`
2. `decimal` ชื่อ `OtRate`

รับค่าทั้งสองด้วย Tuple Deconstruction:

```csharp
(string shiftName, decimal otRate) =
    GetShiftInformation(shiftValue);
```

ถ้า `shiftValue` เท่ากับ `1`:

```text
shiftName = "Day"
otRate    = 100m
```

---

## 9. Pattern Matching แบบ `is 1 or 2 or 3`

การตรวจหลายค่าด้วย Logical OR:

```csharp
if (shiftValue == 1 ||
    shiftValue == 2 ||
    shiftValue == 3)
{
    // ข้อมูลถูกต้อง
}
```

เขียนด้วย Pattern Matching ได้กระชับกว่า:

```csharp
if (shiftValue is 1 or 2 or 3)
{
    // ข้อมูลถูกต้อง
}
```

นำไปใช้ใน Method รับกะ:

```csharp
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

        Console.WriteLine("Shift must be 1, 2, or 3.");
    }
}
```

---

## 10. โปรแกรมหลักหลังแยก Method

เมื่อรายละเอียดถูกย้ายไปไว้ใน Method โปรแกรมหลักจะเหลือเพียงลำดับงาน:

```csharp
string employeeCode = ReadRequiredText("Employee ID");
string employeeName = ReadRequiredText("Employee Name");
decimal employeeOtHours = ReadOtHours();
int employeeShift = ReadShift();

(string employeeShiftName, decimal employeeOtRate) =
    GetShiftInformation(employeeShift);

decimal employeeTotalPay =
    CalculateOtPay(employeeOtHours, employeeOtRate);

PrintSummary(
    employeeCode,
    employeeName,
    employeeShift,
    employeeShiftName,
    employeeOtHours,
    employeeOtRate,
    employeeTotalPay
);
```

อ่านแล้วเห็นทันทีว่าโปรแกรมทำอะไร:

1. รับรหัสพนักงาน
2. รับชื่อพนักงาน
3. รับจำนวนชั่วโมง OT
4. รับกะ
5. หาชื่อกะและอัตรา OT
6. คำนวณค่าล่วงเวลา
7. แสดงผลสรุป

รายละเอียดว่าแต่ละขั้นตอนทำอย่างไรถูกซ่อนไว้ใน Method นี่คือจุดเริ่มต้นของแนวคิด **Abstraction**

---

## 11. วนคำนวณพนักงานหลายคน

ครอบขั้นตอนหลักด้วย `while (true)`:

```csharp
while (true)
{
    ShowTitle("Employee OT Calculator");

    // รับข้อมูล คำนวณ และแสดงผล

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
```

`StringComparison.OrdinalIgnoreCase` ทำให้ระบบยอมรับทั้ง `y` และ `Y`

### `break` กับ `return` ต่างกันอย่างไร?

| คำสั่ง | ผลลัพธ์ |
|---|---|
| `break` | ออกจาก Loop หรือ `switch` ปัจจุบัน |
| `return` | ออกจาก Method และอาจส่งค่ากลับ |

หลัง `break` โปรแกรมจะทำคำสั่งถัดจาก Loop ส่วน `return` จะไม่ทำคำสั่งที่เหลือใน Method นั้น

---

## 12. สะสมจำนวนพนักงานและ Grand Total

ประกาศตัวแปรก่อนเข้า Loop:

```csharp
decimal grandTotal = 0m;
int employeeCount = 0;
```

หลังคำนวณพนักงานแต่ละคน:

```csharp
grandTotal += employeeTotalPay;
employeeCount++;
```

สองคำสั่งนี้มีความหมายเท่ากับ:

```csharp
grandTotal = grandTotal + employeeTotalPay;
employeeCount = employeeCount + 1;
```

เมื่อออกจาก Loop ให้แสดงผลรวม:

```csharp
ShowTitle("Grand Summary");
Console.WriteLine($"Total Employees : {employeeCount}");
Console.WriteLine($"Grand Total     : {grandTotal:N2} THB");
```

> Workshop นี้ยังเก็บเพียงจำนวนพนักงานและยอดรวม ไม่ได้เก็บข้อมูลของพนักงานแต่ละคนไว้ Workshop 03 จะใช้ `Employee` Object และ `List<Employee>` เพื่อเก็บข้อมูลอย่างเป็นระบบ

---

## 13. โค้ด `Program.cs` ฉบับสมบูรณ์

```csharp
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

    (string employeeShiftName, decimal employeeOtRate) =
        GetShiftInformation(employeeShift);

    decimal employeeTotalPay =
        CalculateOtPay(employeeOtHours, employeeOtRate);

    grandTotal += employeeTotalPay;
    employeeCount++;

    PrintSummary(
        employeeCode,
        employeeName,
        employeeShift,
        employeeShiftName,
        employeeOtHours,
        employeeOtRate,
        employeeTotalPay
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

Console.WriteLine();
ShowTitle("Grand Summary");
Console.WriteLine($"Total Employees : {employeeCount}");
Console.WriteLine($"Grand Total     : {grandTotal:N2} THB");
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

        Console.WriteLine($"{label} is required.");
    }
}

static void ShowTitle(string title)
{
    Console.WriteLine(
        $"================= {title} ================="
    );
}

static decimal ReadOtHours()
{
    while (true)
    {
        Console.Write("OT Hours: ");
        string? input = Console.ReadLine();

        bool isValid = decimal.TryParse(
            input,
            out decimal otHours
        );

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

        Console.WriteLine("Shift must be 1, 2, or 3.");
    }
}

static (string ShiftName, decimal OtRate)
    GetShiftInformation(int shiftValue)
{
    return shiftValue switch
    {
        1 => ("Day", 100m),
        2 => ("Night", 120m),
        3 => ("Afternoon", 110m),
        _ => ("Unknown", 0m)
    };
}

static decimal CalculateOtPay(
    decimal otHours,
    decimal otRate
)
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
```

---

## 14. ตัวอย่างผลลัพธ์

```text
================= Employee OT Calculator =================
Employee ID: 260129
Employee Name: JIRAYU
OT Hours: 3

Shift
1 = Day
2 = Night
3 = Afternoon
Select Shift: 1

================= OT Summary =================
Employee Code : 260129
Full name     : JIRAYU
Shift         : Day (1)
OT Hours      : 3.00
OT Rate       : 100.00 THB
Total OT Pay  : 300.00 THB

Calculate another employee? (y/n): n

================= Grand Summary =================
Total Employees : 1
Grand Total     : 300.00 THB
Program ended
```

---

## แบบฝึกหัด

### ข้อ 1: แสดงระดับชั่วโมง OT

สร้าง Method `static string GetOtLevel(decimal otHours)` และกำหนดผลลัพธ์:

| ชั่วโมง OT | ผลลัพธ์ |
|---|---|
| `0` | `No OT` |
| มากกว่า `0` แต่ไม่เกิน `5` | `Normal` |
| มากกว่า `5` | `High` |

นำค่าที่ได้ไปแสดงใน `PrintSummary()`

### ข้อ 2: จำกัดชั่วโมง OT

ปรับ `ReadOtHours()` ให้รับค่าได้ตั้งแต่ `0` ถึง `24` เท่านั้น และแสดงข้อความที่เหมาะสมเมื่อข้อมูลไม่ถูกต้อง

### ข้อ 3: แสดงค่าเฉลี่ย OT

เพิ่มตัวแปรสำหรับสะสมชั่วโมง OT ของพนักงานทุกคน แล้วแสดงค่าเฉลี่ยใน Grand Summary:

```text
Average OT Hours : 4.50
```

อย่าลืมป้องกันการหารด้วยศูนย์

### Bonus: ถามซ้ำเมื่อคำตอบไม่ใช่ `y` หรือ `n`

สร้าง Method `static bool ReadContinueAnswer()`:

- คืน `true` เมื่อผู้ใช้กรอก `y`
- คืน `false` เมื่อผู้ใช้กรอก `n`
- ถ้ากรอกค่าอื่น ให้แสดง Error และรับใหม่

---

## เกณฑ์ผ่าน Workshop

ควรสามารถอธิบายได้ว่า:

- Method ช่วยลดโค้ดซ้ำและแบ่งหน้าที่อย่างไร
- Parameter กับ Argument ต่างกันอย่างไร
- Return Type และ Return Value คืออะไร
- `void` แตกต่างจาก `decimal` อย่างไร
- `while (true)` หยุดได้อย่างไร
- `break` ต่างจาก `return` อย่างไร
- `TryParse()` ช่วยป้องกันปัญหาอะไร
- Switch Statement กับ Switch Expression ต่างกันอย่างไร
- `_` ใน Switch Expression หมายถึงอะไร
- Tuple `(string, decimal)` ใช้ทำอะไร
- `StringComparison.OrdinalIgnoreCase` มีประโยชน์อย่างไร

---

## สรุปคำสำคัญ

| โค้ด | ความหมาย |
|---|---|
| `static void ShowTitle(...)` | Method ที่ไม่คืนค่า |
| `static decimal CalculateOtPay(...)` | Method ที่คืนค่า `decimal` |
| `string label` | Parameter |
| `return value;` | ส่งค่ากลับและออกจาก Method |
| `while (true)` | Loop ที่ทำงานต่อเนื่องจนถูกสั่งให้ออก |
| `break;` | ออกจาก Loop หรือ `switch` ปัจจุบัน |
| `decimal.TryParse(...)` | ทดลองแปลงข้อความเป็น `decimal` |
| `shiftValue is 1 or 2 or 3` | Pattern Matching สำหรับหลายค่า |
| `shiftValue switch { ... }` | Switch Expression |
| `(string ShiftName, decimal OtRate)` | Tuple ที่ประกอบด้วยสองค่า |
| `grandTotal += employeeTotalPay` | สะสมยอดรวม |

แนวคิดสำคัญที่สุดของ Workshop นี้คือ **Method หนึ่งควรมีหน้าที่หลักที่ชัดเจน** เมื่อแยกงานเป็นส่วนเล็ก ๆ โปรแกรมจะอ่านง่าย ทดสอบง่าย และแก้ไขได้โดยไม่กระทบทุกส่วน

ขั้นต่อไป: **Workshop 03 — Class, Object และ `List<Employee>`**

# Workshop 01: เริ่มต้นเขียน C# ด้วย Employee OT Calculator

> เรียนรู้พื้นฐานภาษา C# ผ่านโปรแกรม Console สำหรับรับข้อมูลพนักงานและคำนวณค่าล่วงเวลา

Workshop นี้ออกแบบสำหรับผู้เริ่มต้น โดยค่อย ๆ พัฒนาจากโปรแกรม Hello World ไปเป็นโปรแกรมที่สามารถ:

- รับรหัสและชื่อพนักงาน
- รับจำนวนชั่วโมง OT
- รับกะการทำงาน
- ตรวจสอบข้อมูลที่ผู้ใช้กรอก
- เลือกอัตราค่าล่วงเวลาตามกะ
- คำนวณและแสดงผลในรูปแบบที่อ่านง่าย

---

## เป้าหมายของ Workshop

เมื่อเรียนจบ ควรสามารถอธิบายและใช้งานเรื่องต่อไปนี้ได้:

- โปรแกรม C# เริ่มทำงานจากตรงไหน
- Variable และ Data Type
- ความหมายของ `string?` และ `null`
- `Console.Write()`, `Console.WriteLine()` และ `Console.ReadLine()`
- String Interpolation
- การแปลงข้อความเป็นตัวเลขด้วย `TryParse()`
- `bool` และเงื่อนไข `if / else if / else`
- การตรวจข้อความว่างด้วย `string.IsNullOrWhiteSpace()`
- การหยุดโปรแกรมด้วย `return`
- การใช้ `decimal` กับข้อมูลทางการเงิน
- การจัดรูปแบบตัวเลขด้วย `N2`

---

## สิ่งที่ต้องมี

- [.NET SDK](https://dotnet.microsoft.com/download) ที่ติดตั้งเรียบร้อย
- Terminal เช่น Command Prompt, PowerShell หรือ Terminal ใน Visual Studio Code
- Text Editor หรือ IDE เช่น Visual Studio Code, Visual Studio หรือ JetBrains Rider

ตรวจสอบว่าเครื่องมองเห็น .NET SDK:

```bash
dotnet --version
```

ถ้าคำสั่งแสดงหมายเลขเวอร์ชัน แสดงว่าพร้อมเริ่ม Workshop

---

## 1. สร้าง Console Project

เปิด Terminal แล้วรันคำสั่ง:

```bash
mkdir CSharpWorkshop
cd CSharpWorkshop

dotnet new console -n Workshop01
cd Workshop01

dotnet run
```

โครงสร้างโปรเจกต์เริ่มต้น:

```text
Workshop01/
├── Program.cs
└── Workshop01.csproj
```

| ไฟล์ | หน้าที่ |
|---|---|
| `Program.cs` | เก็บคำสั่งของโปรแกรม |
| `Workshop01.csproj` | เก็บการตั้งค่าโปรเจกต์ เช่น Target Framework และ Package Reference |

ไฟล์ `.csproj` มีบทบาทคล้าย `package.json` ในโปรเจกต์ Node.js แต่ใช้รูปแบบ XML

คำสั่งที่ใช้บ่อย:

| คำสั่ง | ความหมาย |
|---|---|
| `dotnet new console` | สร้าง Console Project |
| `dotnet run` | Build และรันโปรแกรม |
| `dotnet build` | ตรวจและ Compile โปรแกรม |

---

## 2. โปรแกรม C# แรก

เปิด `Program.cs` แล้วแทนที่เนื้อหาด้วย:

```csharp
Console.WriteLine("Hello, C#!");
Console.WriteLine("Employee OT Calculator");
```

รันโปรแกรม:

```bash
dotnet run
```

ผลลัพธ์:

```text
Hello, C#!
Employee OT Calculator
```

โปรเจกต์ Console รุ่นใหม่ใช้ **Top-level Statements** จึงเขียนคำสั่งลงใน `Program.cs` ได้โดยตรง โดยยังไม่ต้องสร้าง `class Program` และ `Main()` เอง

### `WriteLine()` กับ `Write()`

```csharp
Console.WriteLine("Line 1");
Console.WriteLine("Line 2");
```

`WriteLine()` จะขึ้นบรรทัดใหม่หลังแสดงข้อความ:

```text
Line 1
Line 2
```

ส่วน `Write()` จะไม่ขึ้นบรรทัดใหม่ เหมาะสำหรับข้อความก่อนรับ Input:

```csharp
Console.Write("Employee Code: ");
```

Cursor จะรออยู่ต่อจากข้อความ เพื่อให้ผู้ใช้กรอกข้อมูลในบรรทัดเดียวกัน

---

## 3. Variable และ Data Type

Variable คือตัวแปรที่ตั้งชื่อไว้สำหรับเก็บข้อมูล:

```csharp
string employeeCode = "260129";
string fullName = "JIRAYU";
int age = 26;
decimal otHours = 3.5m;
bool isActive = true;
```

โครงสร้างการประกาศตัวแปร:

```text
string employeeCode = "260129";
│      │              │
│      │              └── ค่าเริ่มต้น
│      └───────────────── ชื่อตัวแปร
└──────────────────────── ชนิดข้อมูล
```

Data Type ที่พบบ่อย:

| Type | ใช้เก็บ | ตัวอย่าง |
|---|---|---|
| `string` | ข้อความ | `"JIRAYU"` |
| `int` | จำนวนเต็ม | `26` |
| `decimal` | ตัวเลขทศนิยม โดยเฉพาะข้อมูลทางการเงิน | `100.50m` |
| `double` | ตัวเลขทศนิยมสำหรับการคำนวณทั่วไป | `3.14159` |
| `bool` | ค่าจริงหรือเท็จ | `true`, `false` |
| `DateTime` | วันที่และเวลา | `DateTime.Now` |
| `TimeSpan` | ช่วงระยะเวลา | `TimeSpan.FromHours(2)` |

แสดงค่าของตัวแปร:

```csharp
Console.WriteLine(employeeCode);
Console.WriteLine(fullName);
Console.WriteLine(age);
Console.WriteLine(otHours);
Console.WriteLine(isActive);
```

### ทำไม `decimal` ต้องมีตัวอักษร `m`?

```csharp
decimal otHours = 3.5m;
decimal otRate = 100m;
```

ตัวอักษร `m` บอก Compiler ว่าตัวเลขนั้นเป็นชนิด `decimal` หากไม่ใส่ ตัวเลขทศนิยมจะถูกมองเป็น `double` โดยค่าเริ่มต้น

`decimal` เหมาะกับจำนวนเงิน เพราะเก็บเลขฐานสิบได้แม่นยำกว่า `double` ในงานคำนวณทางการเงิน

---

## 4. รับข้อมูลจากผู้ใช้

ใช้ `Console.ReadLine()` เพื่ออ่านข้อความหนึ่งบรรทัด:

```csharp
Console.Write("Employee Code: ");
string? employeeCode = Console.ReadLine();

Console.Write("Full name: ");
string? fullName = Console.ReadLine();
```

ลำดับการทำงาน:

1. `Console.Write()` แสดงคำถาม
2. โปรแกรมหยุดรอที่ `Console.ReadLine()`
3. ผู้ใช้กรอกข้อมูลและกด Enter
4. ข้อความถูกเก็บลงในตัวแปร

ค่าที่ได้จาก `Console.ReadLine()` เป็นข้อความเสมอ แม้ผู้ใช้จะกรอกตัวเลขก็ตาม

```text
ผู้ใช้กรอก 3.5
      │
      ▼
Console.ReadLine()
      │
      ▼
ได้ค่า "3.5" ซึ่งเป็น string
```

ถ้าต้องการนำค่าไปคำนวณ จะต้องแปลงจาก `string` เป็นตัวเลขก่อน

---

## 5. ทำไมต้องเป็น `string?`?

`Console.ReadLine()` อาจคืนค่า `null` ได้ เช่น เมื่อ Input Stream ถูกปิด จึงประกาศตัวแปรเป็น:

```csharp
string? employeeCode = Console.ReadLine();
```

เครื่องหมาย `?` หมายความว่าตัวแปรนั้นอนุญาตให้เป็น `null`:

```csharp
string name = "Jirayu";   // ไม่ควรเป็น null
string? nickname = null;  // เป็น null ได้
```

| รูปแบบ | ความหมาย |
|---|---|
| `string` | ควรมี Object ชนิด string อยู่เสมอ |
| `string?` | อาจเป็น string หรือ `null` |

C# ใช้ Nullable Reference Types เพื่อช่วยเตือนความเสี่ยงเรื่อง `null` ตั้งแต่ตอน Compile

---

## 6. String Interpolation

String Interpolation ใช้แทรกค่าตัวแปรลงในข้อความ:

```csharp
Console.WriteLine(
    $"Employee: {employeeCode} - {fullName}"
);
```

จุดสำคัญ:

- ใส่เครื่องหมาย `$` หน้าข้อความ
- ใส่ชื่อตัวแปรไว้ใน `{ }`

ตัวอย่าง:

```csharp
string name = "JIRAYU";
decimal total = 350m;

Console.WriteLine($"Name: {name}");
Console.WriteLine($"Total: {total} THB");
```

หากคุ้นเคยกับ JavaScript แนวคิดจะคล้าย Template Literal:

```javascript
console.log(`Employee: ${employeeCode} - ${fullName}`);
```

ใน C# เขียนเป็น:

```csharp
Console.WriteLine($"Employee: {employeeCode} - {fullName}");
```

---

## 7. แปลงข้อความเป็นตัวเลขอย่างปลอดภัย

ไม่แนะนำให้ใช้ `Parse()` กับข้อมูลจากผู้ใช้โดยตรง:

```csharp
decimal otHours = decimal.Parse(Console.ReadLine());
```

ถ้าผู้ใช้กรอก `"abc"` โปรแกรมจะเกิด `FormatException` และหยุดทำงาน

ใช้ `TryParse()` เพื่อให้โปรแกรมจัดการข้อมูลผิดรูปแบบได้:

```csharp
Console.Write("OT Hours: ");
string? otHoursInput = Console.ReadLine();

bool isValidOtHours = decimal.TryParse(
    otHoursInput,
    out decimal otHours
);
```

รูปแบบทั่วไป:

```csharp
decimal.TryParse(ข้อความ, out ตัวแปรผลลัพธ์);
```

ผลลัพธ์:

| Input | `isValidOtHours` | `otHours` |
|---|---:|---:|
| `"3.5"` | `true` | `3.5m` |
| `"0"` | `true` | `0m` |
| `"abc"` | `false` | `0m` |
| `null` | `false` | `0m` |

คำว่า `out` หมายถึง Method สามารถกำหนดค่าให้ตัวแปรผลลัพธ์และส่งออกมาพร้อมกับค่า `bool` ที่บอกว่าสำเร็จหรือไม่

สำหรับจำนวนเต็มใช้ `int.TryParse()`:

```csharp
bool isValidShift = int.TryParse(
    shiftInput,
    out int shiftValue
);
```

---

## 8. ตัดสินใจด้วย `if`

`if` ใช้สั่งให้โปรแกรมทำงานเมื่อเงื่อนไขเป็นจริง:

```csharp
if (!isValidOtHours)
{
    Console.WriteLine("OT Hours must be a number.");
    return;
}
```

เครื่องหมาย `!` แปลว่า “ไม่”:

| ค่าเดิม | หลังใส่ `!` |
|---|---|
| `true` | `false` |
| `false` | `true` |

ดังนั้น `!isValidOtHours` หมายถึง “การแปลง OT Hours ไม่สำเร็จ”

ตรวจสอบค่าติดลบ:

```csharp
if (otHours < 0)
{
    Console.WriteLine("OT Hours cannot be negative.");
    return;
}
```

เลือกกะและอัตรา OT ด้วย `if / else if / else`:

```csharp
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
    Console.WriteLine("Shift must be 1 or 2.");
    return;
}
```

มีเพียงหนึ่ง Branch ที่จะทำงาน:

```text
shiftValue == 1 ?
├── ใช่    → Day, 100 THB
└── ไม่ใช่ → shiftValue == 2 ?
             ├── ใช่    → Night, 120 THB
             └── ไม่ใช่ → แสดง Error และจบโปรแกรม
```

---

## 9. ตรวจสอบข้อความว่าง

`string.IsNullOrWhiteSpace()` ใช้ตรวจสอบว่าข้อความไม่มีข้อมูลที่ใช้งานได้:

```csharp
if (string.IsNullOrWhiteSpace(employeeCode))
{
    Console.WriteLine("Employee Code is required.");
    return;
}
```

ค่าต่อไปนี้จะถูกมองว่าว่างทั้งหมด:

```text
null
""
"   "
```

การตรวจเพียง `employeeCode == ""` ยังไม่ครอบคลุม `null` และข้อความที่มีเฉพาะช่องว่าง

---

## 10. คำสั่ง `return`

ใน Top-level Program คำสั่ง:

```csharp
return;
```

จะหยุดโปรแกรมทันที คำสั่งด้านล่างจะไม่ทำงานต่อ

ตัวอย่าง:

```csharp
if (!isValidShift)
{
    Console.WriteLine("Shift must be a number.");
    return;
}

// ส่วนนี้จะทำงานเมื่อ isValidShift เป็น true เท่านั้น
Console.WriteLine($"Shift: {shiftValue}");
```

รูปแบบนี้เรียกว่า **Guard Clause** คือการตรวจกรณีที่ไม่ถูกต้องแล้วออกจากการทำงานก่อน

---

## 11. คำนวณค่าล่วงเวลา

กฎของโปรแกรม:

| Shift | ชื่อกะ | OT Rate |
|---:|---|---:|
| `1` | Day | 100 THB/ชั่วโมง |
| `2` | Night | 120 THB/ชั่วโมง |

สูตรคำนวณ:

```text
Total OT Pay = OT Hours × OT Rate
```

เขียนเป็น C#:

```csharp
decimal totalOtPay = otHours * otRate;
```

ตัวอย่าง:

```text
OT Hours = 3
OT Rate  = 120

Total OT Pay = 3 × 120 = 360 THB
```

---

## 12. จัดรูปแบบตัวเลขด้วย `N2`

แสดงจำนวนเงินด้วยทศนิยมสองตำแหน่ง:

```csharp
Console.WriteLine($"OT Rate      : {otRate:N2} THB");
Console.WriteLine($"Total OT Pay : {totalOtPay:N2} THB");
```

`N2` หมายถึง Number Format ที่:

- ใส่เครื่องหมายคั่นหลักพัน
- แสดงทศนิยม 2 ตำแหน่ง

ตัวอย่าง:

| ค่า | แสดงด้วย `N2` |
|---:|---:|
| `100m` | `100.00` |
| `12500.5m` | `12,500.50` |

รูปแบบเครื่องหมายคั่นหลักพันและทศนิยมอาจแตกต่างตาม Culture ของเครื่องที่รันโปรแกรม

---

## 13. ลำดับการทำงานของ OT Calculator

```text
เริ่มโปรแกรม
     │
     ▼
รับ Employee Code, Full Name, OT Hours และ Shift
     │
     ▼
แปลง OT Hours และ Shift เป็นตัวเลข
     │
     ▼
ตรวจสอบข้อมูล
     ├── ไม่ถูกต้อง → แสดง Error → return
     └── ถูกต้อง
            │
            ▼
เลือก Shift Name และ OT Rate
            │
            ▼
คำนวณ Total OT Pay
            │
            ▼
แสดง OT Summary
```

---

## 14. โค้ด `Program.cs` ฉบับสมบูรณ์

```csharp
Console.WriteLine(
    "============= Employee OT Calculator ============="
);

Console.Write("Employee Code: ");
string? employeeCode = Console.ReadLine();

Console.Write("Full name: ");
string? fullName = Console.ReadLine();

Console.Write("OT Hours: ");
string? otHoursInput = Console.ReadLine();

Console.Write("Shift: ");
string? shiftInput = Console.ReadLine();

bool isValidOtHours = decimal.TryParse(
    otHoursInput,
    out decimal otHours
);

bool isValidShift = int.TryParse(
    shiftInput,
    out int shiftValue
);

if (string.IsNullOrWhiteSpace(employeeCode))
{
    Console.WriteLine("Employee Code is required.");
    return;
}

if (string.IsNullOrWhiteSpace(fullName))
{
    Console.WriteLine("Full name is required.");
    return;
}

if (!isValidOtHours)
{
    Console.WriteLine("OT Hours must be a number.");
    return;
}

if (otHours < 0)
{
    Console.WriteLine("OT Hours cannot be negative.");
    return;
}

if (!isValidShift)
{
    Console.WriteLine("Shift must be a number.");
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
    Console.WriteLine("Shift must be 1 or 2.");
    return;
}

decimal totalOtPay = otHours * otRate;

Console.WriteLine();
Console.WriteLine("================ OT Summary ================");
Console.WriteLine($"Employee Code : {employeeCode}");
Console.WriteLine($"Full name     : {fullName}");
Console.WriteLine($"Shift         : {shiftName} ({shiftValue})");
Console.WriteLine($"OT Hours      : {otHours:N2}");
Console.WriteLine($"OT Rate       : {otRate:N2} THB");
Console.WriteLine($"Total OT Pay  : {totalOtPay:N2} THB");
```

---

## 15. ตัวอย่างผลลัพธ์

### กรอกข้อมูลถูกต้อง

```text
============= Employee OT Calculator =============
Employee Code: 260129
Full name: JIRAYU
OT Hours: 3
Shift: 2

================ OT Summary ================
Employee Code : 260129
Full name     : JIRAYU
Shift         : Night (2)
OT Hours      : 3.00
OT Rate       : 120.00 THB
Total OT Pay  : 360.00 THB
```

### กรอก OT Hours ไม่ใช่ตัวเลข

```text
OT Hours: abc
Shift: 1
OT Hours must be a number.
```

### กรอก Shift ไม่ถูกต้อง

```text
OT Hours: 3
Shift: 5
Shift must be 1 or 2.
```

Workshop นี้จะแสดง Error แล้วจบโปรแกรม ส่วน Workshop 02 จะใช้ Loop เพื่อให้ผู้ใช้กรอกใหม่โดยไม่ต้องเปิดโปรแกรมอีกครั้ง

---

## แบบฝึกหัด

### ข้อ 1: เพิ่มข้อมูล Department

รับชื่อแผนกจากผู้ใช้:

```text
Department: IT
```

เงื่อนไข:

- Department ห้ามว่าง
- แสดง Department ใน OT Summary

### ข้อ 2: จำกัด OT Hours

กำหนดให้ OT Hours ต้องอยู่ระหว่าง `0` ถึง `24` เท่านั้น ถ้ามากกว่า `24` ให้แสดง:

```text
OT Hours cannot exceed 24.
```

### ข้อ 3: เพิ่ม Afternoon Shift

เพิ่มกะที่สาม:

| Shift | ชื่อกะ | OT Rate |
|---:|---|---:|
| `3` | Afternoon | 110 THB/ชั่วโมง |

ปรับ Validation และเงื่อนไขเลือกกะให้รองรับค่า `3`

### Bonus: เพิ่ม Allowance

กำหนดค่าเดินทาง:

| Shift | Allowance |
|---|---:|
| Day | 0 THB |
| Night | 50 THB |
| Afternoon | 30 THB |

คำนวณ:

```text
Net Pay = Total OT Pay + Allowance
```

แล้วแสดง `Allowance` และ `Net Pay` ใน Summary

---

## เกณฑ์ผ่าน Workshop

ควรสามารถอธิบายได้ว่า:

- `Program.cs` เริ่มทำงานจากคำสั่งใด
- Variable และ Data Type คืออะไร
- ทำไม `Console.ReadLine()` จึงคืนค่าเป็น `string?`
- `null` ต่างจากข้อความว่างอย่างไร
- `decimal` เหมาะกับข้อมูลเงินอย่างไร
- ตัวอักษร `m` หลังตัวเลขหมายถึงอะไร
- `TryParse()` ปลอดภัยกว่า `Parse()` อย่างไร
- `bool` เก็บค่าอะไรได้บ้าง
- `out` ใน `TryParse()` ทำหน้าที่อะไร
- `if / else if / else` เลือกการทำงานอย่างไร
- `return` ส่งผลต่อโปรแกรมอย่างไร
- `string.IsNullOrWhiteSpace()` ตรวจสอบค่าใดบ้าง
- String Interpolation เขียนอย่างไร
- `N2` ใช้ทำอะไร

---

## สรุปคำสำคัญ

| โค้ด | ความหมาย |
|---|---|
| `string employeeCode` | ตัวแปรข้อความที่ไม่ควรเป็น `null` |
| `string? input` | ตัวแปรข้อความที่อาจเป็น `null` |
| `decimal otRate = 100m` | ตัวแปรทศนิยมชนิด `decimal` |
| `Console.Write(...)` | แสดงข้อความโดยไม่ขึ้นบรรทัดใหม่ |
| `Console.ReadLine()` | รับข้อความหนึ่งบรรทัดจากผู้ใช้ |
| `decimal.TryParse(...)` | ทดลองแปลงข้อความเป็น `decimal` |
| `int.TryParse(...)` | ทดลองแปลงข้อความเป็น `int` |
| `if (...)` | ทำงานเมื่อเงื่อนไขเป็นจริง |
| `return;` | หยุดการทำงานของโปรแกรมหรือ Method ปัจจุบัน |
| `$"...{value}..."` | String Interpolation |
| `{total:N2}` | แสดงตัวเลขพร้อมทศนิยม 2 ตำแหน่ง |

แนวคิดสำคัญที่สุดของ Workshop นี้คือ **อย่าเชื่อข้อมูลจากผู้ใช้ทันที** ทุก Input ควรถูกแปลงและตรวจสอบก่อนนำไปคำนวณ

ขั้นต่อไป: **Workshop 02 — Method, Switch และ Loop**

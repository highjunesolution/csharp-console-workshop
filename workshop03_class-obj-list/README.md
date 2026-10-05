# Workshop 03: Class, Object และ `List<Employee>`

> เปลี่ยนข้อมูลพนักงานที่กระจัดกระจายในตัวแปรหลายตัว ให้กลายเป็น `Employee` Object ที่ส่งต่อ จัดเก็บ และใช้งานได้ง่ายขึ้น

ใน Workshop 02 ข้อมูลของพนักงานหนึ่งคนถูกเก็บแยกกันหลายตัวแปร:

```csharp
string employeeCode;
string employeeName;
decimal employeeOtHours;
int employeeShift;
string employeeShiftName;
decimal employeeOtRate;
decimal employeeTotalPay;
```

เมื่อต้องส่งข้อมูลไปยัง Method เราจึงต้องส่ง Parameter จำนวนมาก:

```csharp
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

Workshop นี้จะรวมข้อมูลที่เกี่ยวข้องกันไว้ใน Object เดียว:

```csharp
Employee employee;
PrintSummary(employee);
```

ผลลัพธ์คือโค้ดอ่านง่ายขึ้น ลดจำนวน Parameter และพร้อมรองรับพนักงานหลายคนด้วย `List<Employee>`

---

## เป้าหมายของ Workshop

เมื่อเรียนจบ ควรสามารถอธิบายและใช้งานเรื่องต่อไปนี้ได้:

- Class และ Object
- Property และ Constructor
- คำสั่ง `new`
- Calculated Property
- การส่ง Object เข้า Method
- `List<Employee>`
- `Add()`, `Count`, Index และ `foreach`
- การคำนวณยอดรวมจากข้อมูลใน List

---

## ภาพรวมโปรแกรม

โปรแกรมรับข้อมูลพนักงาน คำนวณค่าล่วงเวลา และเก็บพนักงานแต่ละคนไว้ใน List:

```text
รับข้อมูลจากผู้ใช้
       │
       ▼
CreateEmployee()
       │
       ▼
Employee Object
       │
       ├── PrintSummary(employee)
       │
       └── employees.Add(employee)
                    │
                    ▼
              List<Employee>
                    │
                    ├── PrintEmployeeList(employees)
                    └── PrintGrandSummary(employees)
```

โครงสร้างไฟล์ของโปรเจกต์:

```text
workshop03_class-obj-list/
├── Program.cs
├── Employee.cs
└── workshop03_class-obj-list.csproj
```

---

## 1. Class และ Object คืออะไร?

### Class คือแม่แบบ

Class กำหนดว่า Object ชนิดหนึ่งมีข้อมูลหรือพฤติกรรมอะไรบ้าง:

```csharp
public class Employee
{
    public string EmployeeCode { get; set; }
    public string FullName { get; set; }
}
```

Class นี้บอกว่า `Employee` หนึ่งคนมีรหัสพนักงานและชื่อ แต่การประกาศ Class ยังไม่ได้สร้างพนักงานจริงขึ้นมา

### Object คือสิ่งที่สร้างจาก Class

```csharp
Employee employee = new Employee(/* ข้อมูลที่ Constructor ต้องการ */);
```

คำสั่ง `new Employee(...)` จะสร้าง Employee Object ใหม่หนึ่งตัว

เปรียบเทียบอย่างง่าย:

| แนวคิด | เปรียบเทียบ |
|---|---|
| Class | แบบฟอร์มข้อมูลพนักงานที่ยังว่างอยู่ |
| Object | แบบฟอร์มหนึ่งใบที่กรอกข้อมูลแล้ว |

Class เดียวสามารถใช้สร้าง Object ได้หลายตัว และแต่ละ Object มีข้อมูลเป็นของตัวเอง

---

## 2. สร้าง Class `Employee`

ไฟล์ `Employee.cs` ใช้เก็บโครงสร้างข้อมูลของพนักงาน:

```csharp
public class Employee
{
    public string EmployeeCode { get; set; }
    public string FullName { get; set; }
    public int ShiftValue { get; set; }
    public string ShiftName { get; set; }
    public decimal OtHours { get; set; }
    public decimal OtRate { get; set; }
    public string Department { get; set; }

    public decimal TotalOtPay => OtHours * OtRate;

    public Employee(
        string employeeCode,
        string fullName,
        int shiftValue,
        string shiftName,
        decimal otHours,
        decimal otRate,
        string department
    )
    {
        EmployeeCode = employeeCode;
        FullName = fullName;
        ShiftValue = shiftValue;
        ShiftName = shiftName;
        OtHours = otHours;
        OtRate = otRate;
        Department = department;
    }
}
```

Class นี้ประกอบด้วยสามส่วนสำคัญ:

1. Property สำหรับเก็บข้อมูล
2. Constructor สำหรับกำหนดค่าเริ่มต้น
3. Calculated Property สำหรับคำนวณค่าล่วงเวลา

---

## 3. Property คืออะไร?

Property คือข้อมูลที่อยู่ภายใน Object ตัวอย่างเช่น:

```csharp
public string EmployeeCode { get; set; }
```

| ส่วน | ความหมาย |
|---|---|
| `public` | โค้ดภายนอก Class เข้าถึงได้ |
| `string` | ชนิดข้อมูลของ Property |
| `EmployeeCode` | ชื่อ Property |
| `get` | อนุญาตให้อ่านค่า |
| `set` | อนุญาตให้กำหนดหรือแก้ไขค่า |

ตัวอย่างการอ่านค่า:

```csharp
Console.WriteLine(employee.EmployeeCode);
Console.WriteLine(employee.FullName);
```

ตัวอย่างการแก้ไขค่า:

```csharp
employee.FullName = "Jirayu Suriwan";
```

การแก้ไขทำได้เพราะ `FullName` มี `set` แบบ `public` ซึ่งจะพัฒนาต่อเป็น Encapsulation ใน Workshop 04

---

## 4. Constructor และคำสั่ง `new`

Constructor เป็น Method พิเศษที่มีชื่อเหมือน Class และทำงานทันทีเมื่อใช้ `new`:

```csharp
public Employee(
    string employeeCode,
    string fullName,
    int shiftValue,
    string shiftName,
    decimal otHours,
    decimal otRate,
    string department
)
{
    EmployeeCode = employeeCode;
    FullName = fullName;
    ShiftValue = shiftValue;
    ShiftName = shiftName;
    OtHours = otHours;
    OtRate = otRate;
    Department = department;
}
```

สร้าง Object ด้วยข้อมูลที่ Constructor ต้องการ:

```csharp
Employee employee = new Employee(
    "260129",
    "Jirayu",
    1,
    "Day",
    3m,
    100m,
    "IT"
);
```

ค่าจะถูกส่งเข้า Constructor ตามลำดับ:

| Argument | Parameter |
|---|---|
| `"260129"` | `employeeCode` |
| `"Jirayu"` | `fullName` |
| `1` | `shiftValue` |
| `"Day"` | `shiftName` |
| `3m` | `otHours` |
| `100m` | `otRate` |
| `"IT"` | `department` |

พิจารณาคำสั่งนี้:

```csharp
EmployeeCode = employeeCode;
```

- ฝั่งซ้าย `EmployeeCode` คือ Property ของ Object
- ฝั่งขวา `employeeCode` คือ Parameter ที่ Constructor รับเข้ามา

> ตัวอักษร `m` ใน `3m` และ `100m` ระบุว่าค่านั้นเป็นชนิด `decimal`

---

## 5. Calculated Property

`TotalOtPay` ไม่จำเป็นต้องเก็บค่าแยก เพราะคำนวณได้จากชั่วโมง OT และอัตราค่าจ้าง:

```csharp
public decimal TotalOtPay
{
    get
    {
        return OtHours * OtRate;
    }
}
```

สามารถเขียนแบบย่อด้วย Expression-bodied Property:

```csharp
public decimal TotalOtPay => OtHours * OtRate;
```

เรียกใช้งานเหมือน Property ปกติ:

```csharp
Console.WriteLine(employee.TotalOtPay);
```

ตัวอย่างเช่น ถ้า `OtHours` เท่ากับ `3` และ `OtRate` เท่ากับ `100` ค่า `TotalOtPay` จะเท่ากับ `300`

---

## 6. เก็บหลาย Object ด้วย `List<Employee>`

ตัวแปรชนิด `Employee` เก็บพนักงานได้หนึ่งคน:

```csharp
Employee employee;
```

ถ้าต้องการเก็บพนักงานหลายคน ให้ใช้ `List<Employee>`:

```csharp
List<Employee> employees = new List<Employee>();
```

หรือเขียนแบบย่อ:

```csharp
List<Employee> employees = new();
```

`List<Employee>` หมายถึง List ที่รับเฉพาะ Object ชนิด `Employee`

### เพิ่ม Object เข้า List

```csharp
employees.Add(employee);
```

### ดูจำนวน Object

```csharp
Console.WriteLine(employees.Count);
```

### เข้าถึง Object ด้วย Index

```csharp
Employee firstEmployee = employees[0];
```

Index เริ่มต้นที่ `0`:

```text
employees[0] → คนแรก
employees[1] → คนที่สอง
employees[2] → คนที่สาม
```

> ถ้า List ยังว่าง การเรียก `employees[0]` จะทำให้เกิด `ArgumentOutOfRangeException`

---

## 7. สร้างและคืนค่า Employee Object จาก Method

Method ไม่ได้คืนค่าได้เฉพาะชนิดพื้นฐาน เช่น `int`, `decimal` หรือ `string` เท่านั้น แต่คืนค่าเป็น Class ที่เราสร้างเองได้ด้วย:

```csharp
static Employee CreateEmployee()
{
    string employeeCode = ReadRequiredText("Employee Code");
    string employeeName = ReadRequiredText("Employee Name");
    string employeeDepartment = ReadRequiredText("Employee Department");
    decimal employeeOtHours = ReadOtHours();
    int employeeShift = ReadShift();

    (string shiftName, decimal employeeOtRate) =
        GetShiftInformation(employeeShift);

    Employee employee = new Employee(
        employeeCode,
        employeeName,
        employeeShift,
        shiftName,
        employeeOtHours,
        employeeOtRate,
        employeeDepartment
    );

    return employee;
}
```

เรียกใช้งานด้วย:

```csharp
Employee employee = CreateEmployee();
```

ลำดับการทำงานคือ:

1. รับข้อมูลจากผู้ใช้
2. หา Shift Name และ OT Rate
3. สร้าง Employee Object ด้วย `new`
4. คืน Object ให้ผู้เรียก

---

## 8. ส่ง Object เข้า Method

จากเดิมที่ `PrintSummary()` ต้องรับหลาย Parameter:

```csharp
static void PrintSummary(
    string employeeCode,
    string fullName,
    int shiftValue,
    string shiftName,
    decimal otHours,
    decimal otRate,
    decimal totalOtPay
)
```

เปลี่ยนให้รับ Employee Object เพียงตัวเดียว:

```csharp
static void PrintSummary(Employee employee)
{
    Console.WriteLine();
    ShowTitle("OT Summary");

    Console.WriteLine($"Employee Code : {employee.EmployeeCode}");
    Console.WriteLine($"Full name     : {employee.FullName}");
    Console.WriteLine($"Department    : {employee.Department}");
    Console.WriteLine(
        $"Shift         : {employee.ShiftName} ({employee.ShiftValue})"
    );
    Console.WriteLine($"OT Hours      : {employee.OtHours:N2}");
    Console.WriteLine($"OT Rate       : {employee.OtRate:N2} THB");
    Console.WriteLine($"Total OT Pay  : {employee.TotalOtPay:N2} THB");
}
```

เรียกใช้เพียง:

```csharp
PrintSummary(employee);
```

ข้อดีคือข้อมูลของพนักงานเดินทางไปด้วยกันเป็นชุด ลดโอกาสส่งค่าผิดลำดับหรือส่งข้อมูลไม่ครบ

---

## 9. อ่าน Employee ทุกคนด้วย `foreach`

ใช้ `foreach` เพื่อหยิบ Employee ออกจาก List ทีละคน:

```csharp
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
```

ถ้า List มีพนักงานสามคน Loop จะทำงานสามรอบ:

```text
รอบที่ 1 → employee คือพนักงานคนแรก
รอบที่ 2 → employee คือพนักงานคนที่สอง
รอบที่ 3 → employee คือพนักงานคนที่สาม
```

ตัวแปร `employee` ภายใน Loop จะอ้างถึง Object คนปัจจุบันในแต่ละรอบ

---

## 10. คำนวณยอดรวมจาก List

```csharp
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
```

จุดสำคัญคือยอดรวมถูกคำนวณจากข้อมูลจริงใน `employees` ไม่ได้เก็บยอดสะสมแยกไว้อีกตัวแปรตลอดการทำงาน

วิธีนี้ช่วยให้ภายหลังเมื่อมีการแก้ไขหรือลบ Employee สามารถคำนวณยอดใหม่จากข้อมูลล่าสุดได้เสมอ

---

## 11. ป้องกัน Employee Code ซ้ำ

ก่อนเพิ่ม Employee เข้า List ควรตรวจสอบว่ารหัสนั้นมีอยู่แล้วหรือไม่:

```csharp
static bool IsEmployeeCodeExists(
    List<Employee> employees,
    string employeeCode
)
{
    foreach (Employee employee in employees)
    {
        if (string.Equals(
            employee.EmployeeCode,
            employeeCode,
            StringComparison.OrdinalIgnoreCase
        ))
        {
            return true;
        }
    }

    return false;
}
```

นำไปใช้ก่อน `Add()`:

```csharp
if (IsEmployeeCodeExists(employees, employee.EmployeeCode))
{
    Console.WriteLine("Employee code already exists.");
}
else
{
    employees.Add(employee);
    PrintSummary(employee);
}
```

`StringComparison.OrdinalIgnoreCase` ทำให้การเปรียบเทียบไม่สนใจตัวพิมพ์เล็กและตัวพิมพ์ใหญ่

---

## 12. โปรแกรมหลัก

ส่วนหลักของ `Program.cs` จะเชื่อมทุก Method เข้าด้วยกัน:

```csharp
Console.Clear();

List<Employee> employees = new();

while (true)
{
    ShowTitle("Employee OT Calculator");

    Employee employee = CreateEmployee();

    if (IsEmployeeCodeExists(employees, employee.EmployeeCode))
    {
        Console.WriteLine("Employee code already exists.");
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

Console.WriteLine("Program ended");
```

สังเกตว่าไม่จำเป็นต้องมีตัวแปร `employeeCount` เพราะใช้ `employees.Count` ได้ และไม่ต้องสะสม `grandTotal` ระหว่างรับข้อมูล เพราะสามารถคำนวณจาก List ตอนสรุปผลได้

---

## 13. ตัวอย่างผลลัพธ์

```text
====================== Employee List ======================
260129 | Jirayu | IT | Day | 300.00 THB
260130 | Somchai | HR | Night | 480.00 THB
260131 | Somsri | Finance | Afternoon | 220.00 THB

====================== Grand Summary ======================
Total Employees : 3
Grand Total     : 1,000.00 THB
Program ended
```

---

## 14. Class กับ Method ต่างกันอย่างไร?

Class ใช้รวมข้อมูลและพฤติกรรมที่เกี่ยวข้องกัน:

```csharp
public class Employee
{
    public string EmployeeCode { get; set; }
    public decimal TotalOtPay => OtHours * OtRate;
}
```

Method ใช้รวมขั้นตอนการทำงานที่มีเป้าหมายหนึ่งอย่าง:

```csharp
static Employee CreateEmployee()
{
    // รับข้อมูล สร้าง Employee และคืน Object กลับไป
}
```

ใน Workshop นี้ `Employee` ยังเน้นเก็บข้อมูล ส่วนขั้นตอนการรับและแสดงผลยังอยู่ใน `Program.cs` เป็นหลัก Workshop ถัดไปจะย้ายกฎบางอย่างเข้า Class เพื่อให้ Object ควบคุมความถูกต้องของข้อมูลตัวเอง

---

## แบบฝึกหัด

### ข้อ 1: ค้นหาพนักงานตามรหัส

สร้าง Method ที่คืนค่าเป็น `Employee?` เพราะผลการค้นหาอาจไม่พบ:

```csharp
static Employee? FindEmployeeByCode(
    List<Employee> employees,
    string employeeCode
)
{
    foreach (Employee employee in employees)
    {
        if (string.Equals(
            employee.EmployeeCode,
            employeeCode,
            StringComparison.OrdinalIgnoreCase
        ))
        {
            return employee;
        }
    }

    return null;
}
```

ทดลองเรียกใช้:

```csharp
Employee? foundEmployee =
    FindEmployeeByCode(employees, "260129");

if (foundEmployee is null)
{
    Console.WriteLine("Employee not found.");
}
else
{
    PrintSummary(foundEmployee);
}
```

### ข้อ 2: เพิ่มความสามารถของโปรแกรม

เลือกทำอย่างน้อยหนึ่งข้อ:

- แสดงเฉพาะพนักงานใน Department ที่ผู้ใช้ระบุ
- แสดงพนักงานที่มีค่า OT สูงที่สุด
- คำนวณค่า OT รวมแยกตาม Department
- ถ้า Employee Code ซ้ำ ให้รับรหัสใหม่แทนการข้ามพนักงานคนนั้น
- ถ้า List ว่าง ให้แสดงข้อความแทนหัวข้อ Employee List

---

## สรุปคำสำคัญ

| โค้ด | ความหมาย |
|---|---|
| `Employee` | Class หรือชนิดข้อมูลที่เราสร้างเอง |
| `new Employee(...)` | สร้าง Employee Object ใหม่ |
| `employee.FullName` | เข้าถึง Property ของ Object |
| `employee.TotalOtPay` | อ่านค่าจาก Calculated Property |
| `List<Employee>` | List ที่เก็บ Employee Object หลายตัว |
| `employees.Add(employee)` | เพิ่ม Object เข้า List |
| `employees.Count` | จำนวน Object ใน List |
| `employees[0]` | Object ตัวแรกใน List |
| `foreach (Employee employee in employees)` | วนอ่าน Employee ทีละตัว |
| `PrintSummary(employee)` | ส่ง Object ทั้งก้อนเข้า Method |

แนวคิดสำคัญที่สุดของ Workshop นี้คือ **ข้อมูลที่เกี่ยวข้องกันควรถูกรวมอยู่ใน Object เดียว** ทำให้การส่งข้อมูล จัดเก็บ และขยายโปรแกรมง่ายกว่าการใช้ตัวแปรแยกจำนวนมาก

ขั้นต่อไป: **Workshop 04 — Encapsulation และการควบคุม State ของ Object**

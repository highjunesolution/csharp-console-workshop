# Workshop 04: Encapsulation และการควบคุม State ของ Object

> เปลี่ยน `Employee` จาก Class ที่ใครก็แก้ข้อมูลได้ ให้เป็น Object ที่ปกป้องกฎและรักษาความถูกต้องของตัวเอง

ใน Workshop ก่อนหน้า เราเรียนรู้การสร้าง Class, Object, Property และ Constructor แล้ว แต่ถ้า Property ทุกตัวเปิด `set` เป็น `public` ผู้เรียกสามารถเปลี่ยนข้อมูลเป็นค่าใดก็ได้ แม้ข้อมูลนั้นจะขัดกับกฎของระบบ

ตัวอย่าง:

```csharp
employee.ShiftValue = 1;
employee.ShiftName = "Night";
employee.OtRate = 99999m;
employee.OtHours = -500m;
```

โค้ด Compile ผ่าน แต่ Object อยู่ในสถานะที่ไม่มีความหมาย:

```text
ShiftValue = 1
ShiftName  = Night
OtRate     = 99,999
OtHours    = -500
```

ทั้งที่กฎของระบบกำหนดว่า:

```text
Shift 1 → Day       → 100 THB/hour
Shift 2 → Night     → 120 THB/hour
Shift 3 → Afternoon → 110 THB/hour
```

Workshop นี้จะแก้ปัญหาด้วยแนวคิด **Encapsulation**

---

## เป้าหมายของ Workshop

เมื่อเรียนจบ ควรสามารถอธิบายและใช้งานเรื่องต่อไปนี้ได้:

- Encapsulation คืออะไร
- State ของ Object คืออะไร
- Invariant หรือกฎที่ต้องเป็นจริงเสมอ
- `public` และ `private` ต่างกันอย่างไร
- `get`, `set` และ `private set`
- ทำไมไม่ควรเปิด Setter ทุก Property
- Constructor ช่วยสร้าง Object ที่ถูกต้องอย่างไร
- Guard Clause และ Validation ภายใน Class
- Public Method สำหรับเปลี่ยน State อย่างปลอดภัย
- Private Method สำหรับซ่อนรายละเอียดภายใน
- Calculated Property
- การอัปเดตข้อมูลหลายค่าที่สัมพันธ์กันให้พร้อมกัน
- ทำไม Validation ใน Program ยังแทน Validation ใน Class ไม่ได้

---

## ภาพรวมแนวคิด

ถ้าไม่มี Encapsulation ผู้เรียกเข้าถึง State ได้โดยตรง:

```text
Program
   │
   ├── employee.OtHours = -50
   ├── employee.OtRate = 99999
   └── employee.ShiftName = "Anything"
```

เมื่อใช้ Encapsulation ผู้เรียกต้องผ่าน Method ที่ Class ออกแบบไว้:

```text
Program
   │
   ├── UpdateOtHours(5)
   ├── ChangeShift(2)
   └── ChangeDepartment("HR")
            │
            ▼
       +-----------------------+
       |       Employee        |
       |                       |
       |  validate input       |
       |  enforce rules        |
       |  update state         |
       |                       |
       +-----------------------+
```

ภายนอกสั่งว่า “ต้องการทำอะไร” ส่วน `Employee` ควบคุมว่า “ทำอย่างไรจึงถูกต้อง”

---

## 1. State ของ Object คืออะไร?

State คือค่าปัจจุบันทั้งหมดที่อธิบายสถานะของ Object

สำหรับ `Employee` State ประกอบด้วย:

```text
EmployeeCode
FullName
Department
ShiftValue
ShiftName
OtHours
OtRate
```

ตัวอย่าง Employee หนึ่งคน:

```text
EmployeeCode = 260129
FullName     = Jirayu Suriwan
Department   = MIS
ShiftValue   = 1
ShiftName    = Day
OtHours      = 3
OtRate       = 100
```

Object ที่ออกแบบดีไม่ควรยอมให้ State ขัดแย้งกับกฎของระบบ

---

## 2. Invariant คืออะไร?

Invariant คือกฎที่ต้องเป็นจริงเสมอสำหรับ Object ที่อยู่ในสถานะใช้งานได้

Invariant ของ `Employee` ใน Workshop นี้ เช่น:

- `EmployeeCode` ต้องไม่ว่าง
- `FullName` ต้องไม่ว่าง
- `Department` ต้องไม่ว่าง
- `OtHours` ต้องไม่ติดลบ
- `ShiftValue` ต้องเป็น `1`, `2` หรือ `3`
- `ShiftValue`, `ShiftName` และ `OtRate` ต้องสัมพันธ์กัน
- `TotalOtPay` ต้องเท่ากับ `OtHours × OtRate`

```text
ShiftValue = 1
ShiftName  = Day
OtRate     = 100
```

คือ State ที่ถูกต้อง

```text
ShiftValue = 1
ShiftName  = Night
OtRate     = 999
```

คือ State ที่ผิด Invariant

Encapsulation ช่วยปิดเส้นทางที่ทำให้ Object หลุดจากกฎเหล่านี้

---

## 3. Encapsulation คืออะไร?

Encapsulation คือการซ่อนหรือจำกัดการเข้าถึงรายละเอียดภายใน Object และเปิดช่องทางที่ควบคุมได้ให้ Code ภายนอกใช้งาน

แทนที่จะเปิดให้แก้โดยตรง:

```csharp
employee.OtHours = -50m;
```

ให้เปลี่ยนผ่าน Method:

```csharp
employee.UpdateOtHours(5m);
```

Method เป็นผู้ตรวจสอบข้อมูลก่อนเปลี่ยน State:

```csharp
public void UpdateOtHours(decimal otHours)
{
    if (otHours < 0)
    {
        throw new ArgumentException(
            "OT hours cannot be negative."
        );
    }

    OtHours = otHours;
}
```

Flow:

```text
UpdateOtHours(5)
        │
        ▼
ตรวจว่า otHours >= 0 หรือไม่
        │
        ├── ไม่ผ่าน → throw
        │
        └── ผ่าน ──► เปลี่ยน OtHours
```

---

## 4. `public` กับ `private`

Access Modifier กำหนดว่าสมาชิกถูกเข้าถึงจากที่ใดได้บ้าง

### `public`

สมาชิกที่เป็น `public` เข้าถึงจากภายนอก Class ได้:

```csharp
public string FullName { get; set; }
```

ผู้เรียกอ่านและเขียนได้:

```csharp
Console.WriteLine(employee.FullName);
employee.FullName = "Somchai";
```

### `private`

สมาชิกที่เป็น `private` เข้าถึงได้เฉพาะภายใน Class เดียวกัน:

```csharp
private decimal _otRate;
```

ภายใน `Employee` ใช้ได้:

```csharp
_otRate = 100m;
```

แต่จาก `Program.cs` ทำไม่ได้:

```csharp
employee._otRate = 500m;
```

Compiler จะปฏิเสธก่อนโปรแกรมทำงาน

---

## 5. Property: `get` และ `set`

Property แบบนี้:

```csharp
public string FullName { get; set; }
```

มีสอง Operation:

```text
get → อ่านค่า
set → กำหนดค่า
```

การอ่าน:

```csharp
Console.WriteLine(employee.FullName);
```

ใช้ `get`

การกำหนดค่า:

```csharp
employee.FullName = "Somchai";
```

ใช้ `set`

เมื่อทั้ง `get` และ `set` เป็น `public` Code ภายนอกสามารถอ่านและเปลี่ยนค่าได้โดยตรง

---

## 6. `get; private set;`

รูปแบบสำคัญของ Workshop นี้:

```csharp
public decimal OtRate { get; private set; }
```

อ่านได้ว่า:

```text
public get
    → Code ภายนอกอ่านค่าได้

private set
    → เฉพาะ Code ภายใน Employee เท่านั้นที่กำหนดค่าได้
```

ดังนั้น Code ภายนอกอ่านได้:

```csharp
Console.WriteLine(employee.OtRate);
```

แต่เขียนไม่ได้:

```csharp
employee.OtRate = 999m;
```

ภายใน Class ยังเปลี่ยนได้:

```csharp
OtRate = 100m;
```

ตารางเปรียบเทียบ:

| Property | ภายนอกอ่าน | ภายนอกเขียน | ภายใน Class เขียน |
| --- | :---: | :---: | :---: |
| `{ get; set; }` | ✅ | ✅ | ✅ |
| `{ get; private set; }` | ✅ | ❌ | ✅ |
| `{ get; }` | ✅ | ❌ | กำหนดผ่าน Constructor/Initializer |

---

## 7. ปิด Setter ของ `Employee`

```csharp
public class Employee
{
    public string EmployeeCode { get; private set; }
    public string FullName { get; private set; }
    public string Department { get; private set; }

    public int ShiftValue { get; private set; }
    public string ShiftName { get; private set; }

    public decimal OtHours { get; private set; }
    public decimal OtRate { get; private set; }

    public decimal TotalOtPay => OtHours * OtRate;
}
```

Code ภายนอกยังอ่าน State ได้:

```csharp
Console.WriteLine(employee.FullName);
Console.WriteLine(employee.TotalOtPay);
```

แต่แก้โดยตรงไม่ได้:

```csharp
employee.OtRate = 900m;
employee.OtHours = -10m;
employee.ShiftName = "Unknown";
```

ตอนนี้ Class เป็นผู้ควบคุมทุกจุดที่ State เปลี่ยน

---

## 8. Constructor ต้องสร้าง Object ที่ถูกต้อง

Constructor เป็นประตูแรกของ Object

ถ้า Constructor รับข้อมูลผิดแล้วยังสร้าง Object สำเร็จ Object จะเริ่มต้นชีวิตด้วย State ที่ผิดทันที

จึงควรตรวจข้อมูลก่อนกำหนด Property:

```csharp
public Employee(
    string employeeCode,
    string fullName,
    string department,
    int shiftValue,
    decimal otHours
)
{
    if (string.IsNullOrWhiteSpace(employeeCode))
    {
        throw new ArgumentException(
            "Employee code is required."
        );
    }

    if (string.IsNullOrWhiteSpace(fullName))
    {
        throw new ArgumentException(
            "Full name is required."
        );
    }

    if (string.IsNullOrWhiteSpace(department))
    {
        throw new ArgumentException(
            "Department is required."
        );
    }

    if (otHours < 0)
    {
        throw new ArgumentException(
            "OT hours cannot be negative."
        );
    }

    EmployeeCode = employeeCode.Trim();
    FullName = fullName.Trim();
    Department = department.Trim();
    OtHours = otHours;

    SetShift(shiftValue);
}
```

หลักคิดคือ:

```text
สร้าง Object สำเร็จ
    → Object ต้องอยู่ใน State ที่ถูกต้อง

ข้อมูลไม่ผ่านกฎ
    → ไม่สร้าง Object ต่อ
```

---

## 9. Guard Clause

รูปแบบการตรวจข้อมูลแล้วหยุดทันทีเรียกว่า **Guard Clause**

```csharp
if (string.IsNullOrWhiteSpace(employeeCode))
{
    throw new ArgumentException(
        "Employee code is required."
    );
}
```

Guard Clause ทำหน้าที่ป้องกันไม่ให้ Method หรือ Constructor ทำงานต่อด้วยข้อมูลที่ไม่ถูกต้อง

```text
ข้อมูลเข้ามา
    │
    ├── ผิดกฎ → throw และหยุด
    │
    └── ถูกต้อง → ทำงานต่อ
```

เรื่อง Exception จะเรียนละเอียดใน Workshop 08 ตอนนี้ให้เข้าใจว่า `throw` ใช้ปฏิเสธ Operation ที่ทำให้ Object ผิดกฎ

---

## 10. ทำไม Validation ใน Program ยังไม่พอ?

ใน `Program.cs` เราอาจตรวจ OT แล้ว:

```csharp
if (isValid && otHours >= 0)
{
    return otHours;
}
```

แต่ Code อื่นยังสามารถสร้าง Object โดยตรง:

```csharp
Employee employee = new Employee(
    "1001",
    "Somchai",
    "IT",
    1,
    -50m
);
```

ถ้า Constructor ไม่ตรวจ Object ผิดกฎก็ยังถูกสร้างได้

Validation สองตำแหน่งมีวัตถุประสงค์ต่างกัน:

| ตำแหน่ง | หน้าที่ |
| --- | --- |
| `Program` / UI | ช่วยผู้ใช้กรอกข้อมูลให้ถูกต้องและแสดงข้อความที่เป็นมิตร |
| `Employee` | ปกป้อง Invariant ไม่ว่าใครจะเป็นผู้สร้างหรือแก้ Object |

ดังนั้น UI Validation ไม่ควรเป็นแนวป้องกันเพียงชั้นเดียว

---

## 11. ให้ `Employee` จัดการ Shift ของตัวเอง

ใน Workshop ก่อนหน้า `Program.cs` อาจมี Logic นี้:

```csharp
static (string shiftName, decimal otRate)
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

แต่ Shift เป็นกฎที่กำหนด State ของ `Employee` จึงควรอยู่ใน Class:

```csharp
private void SetShift(int shiftValue)
{
    switch (shiftValue)
    {
        case 1:
            ShiftValue = 1;
            ShiftName = "Day";
            OtRate = 100m;
            break;

        case 2:
            ShiftValue = 2;
            ShiftName = "Night";
            OtRate = 120m;
            break;

        case 3:
            ShiftValue = 3;
            ShiftName = "Afternoon";
            OtRate = 110m;
            break;

        default:
            throw new ArgumentException(
                "Shift must be 1, 2, or 3."
            );
    }
}
```

Method นี้เป็น `private` เพราะเป็นรายละเอียดภายใน ไม่ต้องการให้ Code ภายนอกเรียกโดยตรง

---

## 12. อัปเดตข้อมูลที่สัมพันธ์กันพร้อมกัน

`ShiftValue`, `ShiftName` และ `OtRate` เป็นข้อมูลหนึ่งชุดที่ต้องสัมพันธ์กัน

ถ้าเปิด Setter อิสระ ผู้เรียกอาจทำให้ข้อมูลขัดแย้ง:

```csharp
employee.ShiftValue = 1;
employee.ShiftName = "Night";
employee.OtRate = 999m;
```

เมื่อรวมการเปลี่ยนไว้ใน `SetShift()` ทั้งสามค่าจะเปลี่ยนเป็นชุดเดียว:

```text
SetShift(1)
    → ShiftValue = 1
    → ShiftName  = Day
    → OtRate     = 100

SetShift(2)
    → ShiftValue = 2
    → ShiftName  = Night
    → OtRate     = 120

SetShift(3)
    → ShiftValue = 3
    → ShiftName  = Afternoon
    → OtRate     = 110
```

แนวคิดนี้ทำให้ Object ไม่อยู่ใน State ครึ่งเก่าครึ่งใหม่

---

## 13. Public Method สำหรับเปลี่ยน Shift

Code ภายนอกไม่ควรเรียก `SetShift()` เพราะเป็น `private`

เราสร้าง Public Method ที่สื่อความหมายของ Operation:

```csharp
public void ChangeShift(int shiftValue)
{
    SetShift(shiftValue);
}
```

ใช้งาน:

```csharp
employee.ChangeShift(2);
```

`Employee` จะเปลี่ยน State ที่เกี่ยวข้องทั้งหมดให้ถูกต้อง

```text
Program
   │ ChangeShift(2)
   ▼
Employee.ChangeShift()
   │
   ▼
Employee.SetShift()
   │
   ├── ShiftValue = 2
   ├── ShiftName  = Night
   └── OtRate     = 120
```

---

## 14. Public Method สำหรับแก้ OT

เมื่อ `OtHours` ใช้ `private set` Code ภายนอกทำแบบนี้ไม่ได้:

```csharp
employee.OtHours = 10m;
```

สร้าง Method ที่ตรวจสอบก่อนเปลี่ยนค่า:

```csharp
public void UpdateOtHours(decimal otHours)
{
    if (otHours < 0)
    {
        throw new ArgumentException(
            "OT hours cannot be negative."
        );
    }

    OtHours = otHours;
}
```

ใช้งาน:

```csharp
employee.UpdateOtHours(5m);
```

แต่คำสั่งนี้จะถูกปฏิเสธ:

```csharp
employee.UpdateOtHours(-5m);
```

ทุกเส้นทางที่แก้ OT จึงผ่านกฎเดียวกัน

---

## 15. ลด Validation ซ้ำด้วย Private Helper

Constructor และ `UpdateOtHours()` ต้องใช้กฎเดียวกัน:

```text
OT hours ต้องไม่ติดลบ
```

ไม่ควรเขียน Business Rule เดียวกันซ้ำหลายตำแหน่ง เพราะวันหนึ่งอาจแก้กฎไม่ครบทุกจุด

แยกเป็น Private Method:

```csharp
private static void ValidateOtHours(
    decimal otHours
)
{
    if (otHours < 0)
    {
        throw new ArgumentException(
            "OT hours cannot be negative."
        );
    }
}
```

ใช้ใน Constructor:

```csharp
ValidateOtHours(otHours);
OtHours = otHours;
```

และใช้ใน Method:

```csharp
public void UpdateOtHours(decimal otHours)
{
    ValidateOtHours(otHours);
    OtHours = otHours;
}
```

### ทำไม Method นี้เป็น `static`?

`ValidateOtHours()` ใช้เฉพาะ Parameter ที่รับเข้ามา ไม่ได้อ่านหรือเปลี่ยน State ของ Employee ตัวปัจจุบัน จึงประกาศเป็น `static` ได้

อย่างไรก็ตาม ประเด็นสำคัญกว่า `static` คือ Method นี้เป็น `private` เพราะเป็นรายละเอียดภายในของ Class

---

## 16. เปลี่ยน Department อย่างปลอดภัย

```csharp
public void ChangeDepartment(
    string departmentName
)
{
    if (string.IsNullOrWhiteSpace(departmentName))
    {
        throw new ArgumentException(
            "Department name is required."
        );
    }

    Department = departmentName.Trim();
}
```

เรียกใช้งาน:

```csharp
employee.ChangeDepartment(" HR ");
```

ค่าที่เก็บจริงคือ:

```text
HR
```

Method ไม่ได้เป็นเพียง Setter ที่เปลี่ยนชื่อ แต่เป็น Operation ที่บังคับกฎของ Department ทุกครั้ง

---

## 17. เปลี่ยนชื่ออย่างปลอดภัย

โค้ดจริงในโปรเจกต์ใช้ชื่อ Method `ChangeFullName()`:

```csharp
public void ChangeFullName(string fullName)
{
    if (string.IsNullOrWhiteSpace(fullName))
    {
        throw new ArgumentException(
            "Full name is required."
        );
    }

    FullName = fullName.Trim();
}
```

ใช้งาน:

```csharp
employee.ChangeFullName(" Somsri ");
```

ค่าใหม่จะผ่าน Validation และถูก `Trim()` ก่อนเก็บ

---

## 18. Calculated Property

ค่าตอบแทน OT คำนวณจาก:

```text
TotalOtPay = OtHours × OtRate
```

จึงไม่ควรเปิดให้กำหนดค่าแยก:

```csharp
public decimal TotalOtPay { get; set; }
```

เพราะอาจเกิด State ที่ขัดกัน:

```text
OtHours   = 2
OtRate    = 100
TotalPay  = 999,999
```

ให้สร้าง Calculated Property:

```csharp
public decimal TotalOtPay =>
    OtRate * OtHours;
```

ทุกครั้งที่อ่าน `TotalOtPay` ระบบจะคำนวณจาก State ปัจจุบัน

```text
OtHours เปลี่ยน
    หรือ
OtRate เปลี่ยน
    ↓
TotalOtPay เปลี่ยนตามอัตโนมัติ
```

ข้อมูลจึงไม่มีโอกาสไม่ตรงกัน

---

## 19. Encapsulation ไม่ได้แปลว่า `private` ทุกอย่าง

Encapsulation ไม่ใช่การซ่อนทุกอย่างจนใช้งานไม่ได้

ความหมายคือ:

> เปิดเฉพาะสิ่งที่ผู้เรียกควรใช้ และซ่อนสิ่งที่ไม่ควรให้ผู้เรียกควบคุมเอง

สำหรับ `Employee`:

### สิ่งที่ควรเปิดให้อ่าน

```csharp
EmployeeCode
FullName
Department
ShiftName
OtHours
OtRate
TotalOtPay
```

### Operation ที่ควรเปิดให้เรียก

```csharp
ChangeShift(...)
UpdateOtHours(...)
ChangeDepartment(...)
ChangeFullName(...)
```

### รายละเอียดที่ควรซ่อน

```csharp
SetShift(...)
ValidateOtHours(...)
```

Public API ของ Class ควรเล็ก ชัดเจน และป้องกันการใช้งานที่ผิด

---

## 20. Command และ Query แบบง่าย

สมาชิกของ `Employee` แบ่งแบบง่ายได้สองกลุ่ม

### Query — อ่านข้อมูลโดยไม่เปลี่ยน State

```csharp
employee.FullName
employee.Department
employee.TotalOtPay
```

### Command — สั่งให้ Object เปลี่ยน State

```csharp
employee.ChangeShift(2);
employee.UpdateOtHours(5m);
employee.ChangeDepartment("HR");
```

ชื่อ Method ที่เป็น Command ควรสื่อความหมายของสิ่งที่เกิดขึ้น ไม่ใช่เพียงเปิด Setter ทุกอย่าง

```text
ChangeShift(2)
```

สื่อความหมายมากกว่า:

```text
SetShiftValue(2)
SetShiftName("Night")
SetOtRate(120)
```

เพราะ `ChangeShift()` เป็น Operation เดียวที่รักษาความสัมพันธ์ของข้อมูลทั้งชุด

---

## `Employee.cs` ฉบับสมบูรณ์

```csharp
namespace workshop04_encapsulation;

public class Employee
{
    public string EmployeeCode { get; private set; }
    public string FullName { get; private set; }
    public string Department { get; private set; }

    public int ShiftValue { get; private set; }
    public string ShiftName { get; private set; }

    public decimal OtHours { get; private set; }
    public decimal OtRate { get; private set; }

    public decimal TotalOtPay =>
        OtRate * OtHours;

    public Employee(
        string employeeCode,
        string fullName,
        string department,
        int shiftValue,
        decimal otHours
    )
    {
        if (string.IsNullOrWhiteSpace(employeeCode))
        {
            throw new ArgumentException(
                "Employee code is required."
            );
        }

        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException(
                "Employee name is required."
            );
        }

        if (string.IsNullOrWhiteSpace(department))
        {
            throw new ArgumentException(
                "Department is required."
            );
        }

        ValidateOtHours(otHours);

        EmployeeCode = employeeCode.Trim();
        FullName = fullName.Trim();
        Department = department.Trim();
        OtHours = otHours;

        SetShift(shiftValue);
    }

    public void UpdateOtHours(decimal otHours)
    {
        ValidateOtHours(otHours);
        OtHours = otHours;
    }

    public void ChangeShift(int shiftValue)
    {
        SetShift(shiftValue);
    }

    public void ChangeDepartment(
        string departmentName
    )
    {
        if (string.IsNullOrWhiteSpace(departmentName))
        {
            throw new ArgumentException(
                "Department name is required."
            );
        }

        Department = departmentName.Trim();
    }

    public void ChangeFullName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException(
                "Full name is required."
            );
        }

        FullName = fullName.Trim();
    }

    private void SetShift(int shiftValue)
    {
        switch (shiftValue)
        {
            case 1:
                ShiftValue = 1;
                ShiftName = "Day";
                OtRate = 100m;
                break;

            case 2:
                ShiftValue = 2;
                ShiftName = "Night";
                OtRate = 120m;
                break;

            case 3:
                ShiftValue = 3;
                ShiftName = "Afternoon";
                OtRate = 110m;
                break;

            default:
                throw new ArgumentException(
                    "Shift must be 1, 2, or 3."
                );
        }
    }

    private static void ValidateOtHours(
        decimal otHours
    )
    {
        if (otHours < 0)
        {
            throw new ArgumentException(
                "OT hours cannot be negative."
            );
        }
    }
}
```

---

## ปรับ `CreateEmployee()` ใน Program

เมื่อ `Employee` จัดการ Shift เอง `Program.cs` ไม่ต้องหา `ShiftName` และ `OtRate`

```csharp
static Employee CreateEmployee()
{
    string employeeCode =
        ReadRequiredText("Employee Code");

    string employeeName =
        ReadRequiredText("Employee Name");

    string employeeDept =
        ReadRequiredText("Employee Department");

    decimal employeeOtHours =
        ReadOtHours();

    int employeeShift =
        ReadShift();

    return new Employee(
        employeeCode,
        employeeName,
        employeeDept,
        employeeShift,
        employeeOtHours
    );
}
```

Method นี้ไม่จำเป็นอีกต่อไป:

```csharp
GetShiftInformation(...)
```

เพราะกฎ Shift ถูกย้ายไปยัง Class ที่เป็นเจ้าของ State แล้ว

---

## ทำไมโครงสร้างใหม่ดีกว่าเดิม?

### ก่อนใช้ Encapsulation

`Program` ต้องรู้รายละเอียดทั้งหมด:

```text
Shift 1 = Day = 100
Shift 2 = Night = 120
Shift 3 = Afternoon = 110
```

และสามารถแก้ Property ให้ขัดกันได้

### หลังใช้ Encapsulation

`Program` รู้เพียงข้อมูลที่ใช้สร้าง Employee:

```csharp
new Employee(
    code,
    name,
    department,
    shift,
    otHours
);
```

`Employee` เป็นผู้รับผิดชอบ:

- ตรวจสอบข้อมูล
- Trim ข้อความ
- แปลง Shift เป็นชื่อและ Rate
- ป้องกัน OT ติดลบ
- คำนวณ Total OT Pay
- ควบคุมวิธีเปลี่ยน State

ถ้ากฎ Shift เปลี่ยน เราแก้ใน `Employee` แทนการตามแก้ทุกจุดที่สร้าง Employee

---

## โครงสร้างโปรเจกต์

```text
workshop04_encapsulation/
│
├── Program.cs
├── Employee.cs
└── workshop04_encapsulation.csproj
```

---

## ทดลองการเปลี่ยน State

```csharp
Employee employee = new Employee(
    "1001",
    "Somchai",
    "IT",
    1,
    3m
);

Console.WriteLine(employee.ShiftName);
Console.WriteLine(employee.OtRate);
Console.WriteLine(employee.TotalOtPay);

employee.ChangeShift(2);

Console.WriteLine(employee.ShiftName);
Console.WriteLine(employee.OtRate);
Console.WriteLine(employee.TotalOtPay);
```

ก่อนเปลี่ยน Shift:

```text
ShiftName  = Day
OtRate     = 100
TotalOtPay = 3 × 100 = 300
```

หลัง `ChangeShift(2)`:

```text
ShiftName  = Night
OtRate     = 120
TotalOtPay = 3 × 120 = 360
```

ไม่ต้องกำหนด `TotalOtPay` ใหม่ เพราะเป็น Calculated Property

---

## แบบฝึกหัด Workshop 04

### ข้อ 1: ปิด Setter

เปลี่ยน Property ที่ไม่ควรถูกแก้โดยตรงเป็น:

```csharp
public Type PropertyName { get; private set; }
```

ทดลองเขียนใน `Program.cs`:

```csharp
employee.OtRate = 999m;
```

อ่าน Compiler Error แล้วลบคำสั่งดังกล่าว

### ข้อ 2: เปลี่ยน Department

สร้าง:

```csharp
public void ChangeDepartment(
    string departmentName
)
```

กติกา:

- ห้าม `null`
- ห้ามข้อความว่าง
- ห้ามมีแต่ Space
- ต้อง `Trim()` ก่อนเก็บ

ทดลอง:

```csharp
employee.ChangeDepartment(" HR ");
```

ผลที่เก็บต้องเป็น:

```text
HR
```

### ข้อ 3: เปลี่ยนชื่อ

สร้าง:

```csharp
public void ChangeFullName(string fullName)
```

ใช้ Validation แบบเดียวกับ Constructor

### ข้อ 4: เปลี่ยน Shift

สร้าง Employee ที่ Shift 1 และ OT 3 ชั่วโมง จากนั้นเรียก:

```csharp
employee.ChangeShift(2);
```

ตรวจว่า:

- `ShiftValue` เป็น `2`
- `ShiftName` เป็น `Night`
- `OtRate` เป็น `120`
- `TotalOtPay` เป็น `360`

### ข้อ 5: อัปเดต OT

ทดลองทั้งสองกรณี:

```csharp
employee.UpdateOtHours(5m);
employee.UpdateOtHours(-5m);
```

กรณีแรกต้องสำเร็จ กรณีที่สองต้องถูกปฏิเสธ

### Bonus 1: ลด Validation ซ้ำ

สร้าง:

```csharp
private static void ValidateOtHours(
    decimal otHours
)
```

เรียกจาก Constructor และ `UpdateOtHours()`

### Bonus 2: Validation ข้อความร่วมกัน

ลองสร้าง Private Helper ที่รับชื่อ Field และข้อความ:

```csharp
private static string ValidateRequiredText(
    string? value,
    string fieldName
)
```

ให้ Method ตรวจข้อความและคืนค่าที่ `Trim()` แล้ว จากนั้นนำไปใช้กับ:

- `EmployeeCode`
- `FullName`
- `Department`

คิดต่อว่า Helper ที่ลดโค้ดซ้ำยังอ่านง่ายกว่าการตรวจแยกหรือไม่ อย่าลดโค้ดซ้ำจนความหมายของกฎหายไป

---

## จุดที่มักพลาด

### 1. เปิด Setter ทุก Property

```csharp
public decimal OtHours { get; set; }
```

ทำให้ Code ภายนอกข้าม Validation ได้

### 2. ตรวจข้อมูลเฉพาะใน Program

Class อาจถูกสร้างจาก Test, API, Database หรือ Code จุดอื่น Constructor และ Method ของ Class ยังต้องปกป้องกฎของตัวเอง

### 3. กำหนด Property ก่อนตรวจข้อมูลครบ

ควรตรวจข้อมูลที่อาจผิดก่อนเปลี่ยน State เพื่อไม่ให้ Operation ล้มเหลวหลังจากแก้ Object ไปเพียงบางส่วน

### 4. เปิด `SetShift()` เป็น `public`

รายละเอียดภายในควรถูกเรียกผ่าน Operation ที่มีความหมาย เช่น `ChangeShift()`

### 5. ให้ผู้เรียกเปลี่ยนข้อมูลที่สัมพันธ์กันแยกทีละค่า

`ShiftValue`, `ShiftName` และ `OtRate` ต้องเปลี่ยนพร้อมกันภายใน Method เดียว

### 6. เก็บ `TotalOtPay` เป็น State แยก

ถ้าค่าคำนวณจากข้อมูลอื่นได้ ควรพิจารณาใช้ Calculated Property เพื่อป้องกันข้อมูลไม่ตรงกัน

### 7. เข้าใจว่า Encapsulation คือทำทุกอย่างเป็น `private`

Class ยังต้องมี Public API สำหรับใช้งาน เพียงเปิดเฉพาะ Operation ที่ปลอดภัยและมีความหมาย

### 8. ใช้ชื่อ Method เหมือน Setter โดยไม่สื่อเจตนา

ชื่อเช่น `ChangeShift()` และ `UpdateOtHours()` บอกความหมายของ Operation ชัดกว่าการเปิด Setter ทั่วไป

### 9. เขียน Validation Rule เดียวกันซ้ำ

เมื่อกฎเปลี่ยนอาจแก้ไม่ครบทุกตำแหน่ง พิจารณารวมกฎไว้ใน Private Helper ที่เหมาะสม

### 10. สับสน Guard Clause กับ Guard Case

คำที่นิยมใช้คือ **Guard Clause** หมายถึงเงื่อนไขต้น Method ที่ปฏิเสธ Input หรือ State ที่ไม่ถูกต้องทันที

---

## Cheat Sheet

| Syntax / แนวคิด | ความหมาย |
| --- | --- |
| `public` | เข้าถึงได้จาก Code ภายนอก |
| `private` | เข้าถึงได้เฉพาะใน Class เดียวกัน |
| `{ get; set; }` | ภายนอกอ่านและเขียนได้ |
| `{ get; private set; }` | ภายนอกอ่านได้ แต่ Class เท่านั้นที่เขียนได้ |
| `Property => expression` | Calculated Property แบบอ่านอย่างเดียว |
| Constructor Validation | ป้องกันไม่ให้ Object เริ่มต้นด้วย State ที่ผิด |
| Guard Clause | ตรวจแล้วหยุดทันทีเมื่อข้อมูลผิด |
| Public Method | ช่องทางที่ Class เปิดให้ผู้เรียกใช้งาน |
| Private Method | รายละเอียดภายในที่ซ่อนจากผู้เรียก |
| Invariant | กฎที่ต้องเป็นจริงเสมอสำหรับ Object |
| Encapsulation | ให้ Object ควบคุม State ผ่าน API ที่กำหนด |

ภาพที่ควรจำ:

```text
Program
   │
   ├── อ่าน Property
   ├── ChangeShift(...)
   ├── UpdateOtHours(...)
   └── ChangeDepartment(...)
            │
            ▼
 +--------------------------+
 |         Employee         |
 |                          |
 | private setters          |
 | private validation       |
 | private SetShift()       |
 | calculated TotalOtPay    |
 |                          |
 | controls its own state   |
 +--------------------------+
```

---

## Checklist ก่อนผ่าน Workshop

ลองตอบคำถามต่อไปนี้ด้วยตัวเอง:

- [ ] State ของ Object คืออะไร?
- [ ] Invariant ของ `Employee` มีอะไรบ้าง?
- [ ] Encapsulation ช่วยรักษา Invariant อย่างไร?
- [ ] `public` ต่างจาก `private` อย่างไร?
- [ ] `get` และ `set` ทำหน้าที่อะไร?
- [ ] `get; private set;` อนุญาตให้ใครอ่านและใครเขียน?
- [ ] ทำไม Constructor ต้อง Validation ด้วย แม้ Program ตรวจข้อมูลแล้ว?
- [ ] Guard Clause คืออะไร?
- [ ] ทำไม `SetShift()` จึงควรเป็น `private`?
- [ ] `ChangeShift()` ช่วยรักษาความสัมพันธ์ของข้อมูลอย่างไร?
- [ ] ทำไม `TotalOtPay` จึงไม่ควรมี Setter?
- [ ] Read-only Calculated Property ทำงานอย่างไร?
- [ ] ทำไม Encapsulation ไม่ได้หมายถึงการทำทุกอย่างเป็น `private`?
- [ ] `ValidateOtHours()` ช่วยลดความเสี่ยงจากกฎซ้ำอย่างไร?

---

## เกณฑ์ผ่าน Workshop

ควรตอบคำถามจากโค้ดนี้ได้:

```csharp
public decimal OtRate { get; private set; }
```

คำตอบ:

```text
ข้างนอกอ่าน OtRate ได้ไหม?
    → ได้

ข้างนอกแก้ OtRate ได้ไหม?
    → ไม่ได้

ข้างใน Employee แก้ได้ไหม?
    → ได้
```

และจาก Method นี้:

```csharp
private void SetShift(int shiftValue)
```

ต้องตอบได้ว่า:

```text
Program.cs เรียก employee.SetShift() ได้ไหม?
    → ไม่ได้

Employee.ChangeShift() เรียก SetShift() ได้ไหม?
    → ได้ เพราะอยู่ใน Class เดียวกัน
```

รวมถึงอธิบายได้ว่าเหตุใด:

```csharp
employee.ChangeShift(2);
```

จึงปลอดภัยกว่าการเปิดให้เปลี่ยน `ShiftValue`, `ShiftName` และ `OtRate` แยกกัน

---

## สรุป

Encapsulation ไม่ได้มีเป้าหมายเพียงซ่อนข้อมูล แต่มีเป้าหมายให้ Object ปกป้องกฎของตัวเอง

จำหลักต่อไปนี้:

```text
1. Object ต้องเริ่มต้นใน State ที่ถูกต้อง
2. ทุกการเปลี่ยน State ต้องผ่านกฎของ Object
3. ข้อมูลที่สัมพันธ์กันควรเปลี่ยนพร้อมกัน
4. ค่าที่คำนวณได้ไม่ควรถูกกำหนดแยก
5. เปิด Public API เท่าที่ผู้เรียกจำเป็นต้องใช้
6. ซ่อนรายละเอียดภายในที่ผู้เรียกไม่ควรควบคุม
```

ประโยคสำคัญที่สุดของ Workshop:

> อย่าปล่อยให้ Code ภายนอกประกอบ State ของ Object แบบตามใจ ให้ Object เป็นผู้ควบคุมว่าตัวเองจะถูกสร้างและเปลี่ยนแปลงอย่างไร

เมื่อเข้าใจ Encapsulation แล้ว Workshop ถัดไปคือ **Workshop 05: Inheritance, Abstraction, Interface และ Polymorphism** ซึ่งจะนำ `Employee` ไปเป็นแนวคิดกลางสำหรับพนักงานหลายประเภทที่มีสูตรคำนวณค่าตอบแทนต่างกัน

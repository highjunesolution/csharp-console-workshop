# Workshop 08: Exception Handling ใน C#

> เรียนรู้ `try`, `catch`, `finally`, `throw` และ Custom Exception ผ่านระบบจัดการพนักงานที่พัฒนาต่อจาก Workshop 07

ใน Workshop ก่อนหน้า เราสร้าง `EmployeeService` สำหรับเพิ่ม ค้นหา และลบพนักงาน แต่ยังมีคำถามสำคัญว่า:

> ถ้าโปรแกรมพบข้อมูลไม่ถูกต้อง พนักงานซ้ำ หรือค้นหาพนักงานไม่เจอ โปรแกรมควรทำอย่างไร?

คำตอบคือ ให้ส่วนที่รู้ว่า **เกิดปัญหาอะไร** เป็นผู้ `throw` Exception และให้ส่วนที่รู้ว่า **ควรตอบสนองอย่างไร** เป็นผู้ `catch` Exception

---

## เป้าหมายของ Workshop

เมื่อเรียนจบ ควรสามารถอธิบายและใช้งานเรื่องต่อไปนี้ได้:

- Exception คืออะไร
- `throw` ใช้ทำอะไร
- `try`, `catch` และ `finally` ทำงานอย่างไร
- การอ่านข้อมูลจาก `Exception ex`
- การจับ Exception แบบเฉพาะเจาะจง
- ลำดับการเขียน `catch`
- Validation Error ต่างจาก Business Error อย่างไร
- การสร้าง Custom Exception
- ความแตกต่างระหว่าง `throw;` กับ `throw ex;`
- Exception ไหลย้อนผ่าน Method อย่างไร
- ควร `throw` และ `catch` ที่ Layer ใด
- ทำไมไม่ควรใช้ `catch (Exception)` ไปทั่วทั้งระบบ

---

## จุดเริ่มต้นของปัญหา

สมมติว่า `EmployeeService` ไม่อนุญาตให้มี `EmployeeCode` ซ้ำ:

```csharp
public void Add(Employee employee)
{
    bool isDuplicate = _employees.Any(
        e => string.Equals(
            e.EmployeeCode,
            employee.EmployeeCode,
            StringComparison.OrdinalIgnoreCase
        )
    );

    if (isDuplicate)
    {
        throw new ArgumentException(
            "Employee code already exists."
        );
    }

    _employees.Add(employee);
}
```

ถ้าเพิ่มพนักงานคนเดิมสองครั้ง:

```csharp
employeeManager.Register(emp1);
employeeManager.Register(emp1);
```

ครั้งที่สองจะเกิด `ArgumentException` และถ้าไม่มีใครจัดการ Exception โปรแกรม Console จะหยุดทำงานทันที

Workshop นี้จึงไม่ได้สอนแค่วิธี “กันโปรแกรมล่ม” แต่จะสอนให้แบ่งความรับผิดชอบให้ถูกต้องว่า:

```text
Service / Domain
      │
      │ ตรวจพบปัญหาและ throw
      ▼
Program / UI
      │
      │ catch และตอบสนอง
      ▼
แสดงข้อความให้ผู้ใช้
```

---

## 1. Exception คืออะไร?

Exception คือเหตุการณ์ผิดปกติที่ทำให้โปรแกรมไม่สามารถทำงานตาม Flow ปกติต่อได้

ตัวอย่างเช่น แปลงข้อความที่ไม่ใช่ตัวเลข:

```csharp
int number = int.Parse("ABC");
```

โค้ดนี้จะเกิด:

```text
FormatException
```

หรืออ่านตำแหน่งที่ไม่มีอยู่ใน `List<T>`:

```csharp
List<string> names = new();
Console.WriteLine(names[10]);
```

โค้ดนี้จะเกิด:

```text
ArgumentOutOfRangeException
```

นอกจาก Exception ที่ .NET เตรียมไว้ให้แล้ว เรายังสามารถสร้าง Exception ของระบบเราเองได้ เช่น:

```csharp
throw new DuplicateEmployeeException(employeeCode);
```

---

## 2. `throw` คืออะไร?

`throw` หมายถึง:

> หยุด Flow ปกติ ณ จุดนั้น แล้วส่ง Exception ออกไปให้ Method ที่เรียกอยู่จัดการ

ตัวอย่าง:

```csharp
static void Test()
{
    Console.WriteLine("A");

    throw new Exception("Something went wrong.");

    Console.WriteLine("B");
}
```

เมื่อถึง `throw` โปรแกรมจะไม่ทำบรรทัดถัดไป ดังนั้น `B` จะไม่ถูกแสดงผล

```text
Test()
  │
  ├── Console.WriteLine("A")
  │
  ├── throw
  │
  ✕── Console.WriteLine("B")
```

ตัวอย่างจาก Model ของเรา:

```csharp
if (otHours < 0)
{
    throw new ArgumentException(
        "OT hours cannot be negative."
    );
}
```

Constructor รู้ว่า `otHours` ติดลบเป็นข้อมูลที่ไม่ถูกต้อง จึงเป็นตำแหน่งที่เหมาะสำหรับการ `throw`

---

## 3. Exception ไหลย้อนผ่าน Method อย่างไร?

ลองดูเส้นทางการเรียก Method ในระบบของเรา:

```csharp
employeeManager.Register(emp1);
```

`EmployeeManager.Register()` เรียก Service:

```csharp
public void Register(Employee employee)
{
    _employeeService.Add(employee);
}
```

จากนั้น `EmployeeService.Add()` ตรวจสอบข้อมูล:

```csharp
public void Add(Employee employee)
{
    if (/* employee code ซ้ำ */)
    {
        throw new DuplicateEmployeeException(
            employee.EmployeeCode
        );
    }

    _employees.Add(employee);
}
```

ถ้า `Add()` โยน Exception และ `Register()` ไม่ได้จับ Exception จะไหลย้อนกลับไปยังผู้เรียก:

```text
EmployeeService.Add()
        │
        │ throw
        ▼
EmployeeManager.Register()
        │
        │ ไม่ได้ catch
        ▼
Program.cs
```

Exception จะไหลย้อนขึ้นไปเรื่อย ๆ จนกว่าจะมีใคร `catch` ถ้าไม่มีใครจับเลย โปรแกรมจะจบการทำงาน

---

## 4. ใช้ `try` และ `catch`

`try` ใช้ครอบโค้ดที่อาจเกิด Exception ส่วน `catch` ใช้กำหนดว่าจะจัดการอย่างไรเมื่อเกิด Exception

```csharp
try
{
    employeeManager.Register(emp1);

    Console.WriteLine(
        "Employee registered successfully."
    );
}
catch
{
    Console.WriteLine(
        "Cannot register employee."
    );
}
```

Flow การทำงาน:

```text
try
 │
 ├── สำเร็จ ──────────────► ทำงานต่อ
 │
 └── เกิด Exception ─────► catch
```

โค้ดด้านบนจับ Error ได้ แต่ยังไม่รู้ว่า Error ที่เกิดขึ้นคืออะไร เราจึงควรรับ Exception มาไว้ในตัวแปร

---

## 5. อ่านข้อมูลด้วย `Exception ex`

```csharp
try
{
    employeeManager.Register(emp1);
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
```

ถ้า Service โยน Exception แบบนี้:

```csharp
throw new ArgumentException(
    "Employee code already exists."
);
```

ค่าของ `ex.Message` คือ:

```text
Employee code already exists.
```

ข้อมูลที่ใช้บ่อยมีดังนี้:

| Property | ความหมาย |
| --- | --- |
| `ex.Message` | ข้อความอธิบายว่าเกิดอะไรขึ้น |
| `ex.StackTrace` | เส้นทางการเรียก Method จนถึงจุดที่เกิดปัญหา |
| `ex.InnerException` | Exception ต้นเหตุที่ถูกห่ออยู่ภายใน ถ้ามี |

---

## 6. จับ Exception ให้เฉพาะเจาะจง

การใช้ `catch (Exception)` สามารถจับ Exception ได้เกือบทุกประเภท แต่กว้างเกินไปสำหรับหลายกรณี

ถ้าเรารู้ว่าข้อมูล Argument อาจไม่ถูกต้อง ควรเขียนให้เฉพาะเจาะจง:

```csharp
try
{
    employeeManager.Register(emp1);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Invalid data: {ex.Message}");
}
```

เราสามารถมี `catch` หลายชุดได้:

```csharp
try
{
    employeeManager.Register(emp1);
}
catch (DuplicateEmployeeException ex)
{
    Console.WriteLine($"Duplicate: {ex.Message}");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Invalid data: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Unexpected error: {ex.Message}");
}
```

### กฎสำคัญ

ต้องเรียง `catch` จากประเภทที่ **เฉพาะเจาะจงที่สุด** ไปยังประเภทที่ **กว้างที่สุด**

```text
DuplicateEmployeeException ──┐
                             ├──► Exception
ArgumentException ───────────┘
```

ในตัวอย่างนี้ `DuplicateEmployeeException` และ `ArgumentException` ต่างสืบทอดจาก `Exception` โดยตรง จึงสลับลำดับกันได้ แต่ทั้งคู่ต้องอยู่ก่อน `catch (Exception)` เสมอ

ถ้าวาง `catch (Exception)` ไว้บนสุด `catch` ที่เฉพาะเจาะจงกว่าจะไม่มีโอกาสทำงาน และ Compiler จะแจ้งข้อผิดพลาด

---

## 7. ลำดับการสืบทอดของ Exception

Exception ใน .NET มีการสืบทอดเหมือน Class ทั่วไป ตัวอย่างโครงสร้างแบบย่อ:

```text
Exception
│
├── ArgumentException
│   ├── ArgumentNullException
│   └── ArgumentOutOfRangeException
│
├── InvalidOperationException
├── FormatException
└── IOException
```

ดังนั้น:

- `catch (Exception)` จับ Exception ด้านล่างได้ทั้งหมด
- `catch (ArgumentException)` จับเฉพาะ `ArgumentException` และ Class ที่สืบทอดจากมัน
- `catch (FormatException)` ไม่สามารถจับ `IOException` ได้ เพราะอยู่คนละสายการสืบทอด

---

## 8. `finally` ทำงานตอนไหน?

`finally` ใช้สำหรับโค้ดที่ต้องทำหลังจบ `try` ไม่ว่า Operation จะสำเร็จหรือเกิด Exception

```csharp
try
{
    Console.WriteLine("Registering...");
    employeeManager.Register(emp1);
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}
finally
{
    Console.WriteLine("Register process finished.");
}
```

ถ้าสำเร็จ:

```text
Registering...
Register process finished.
```

ถ้าเกิด Error:

```text
Registering...
Employee code already exists.
Register process finished.
```

`finally` มักใช้สำหรับ Cleanup Resource เช่น:

- ปิดไฟล์
- ปิด Connection
- คืน Lock
- คืน Resource ที่ยืมมาใช้งาน

ตัวอย่างแนวคิด:

```csharp
try
{
    // Open resource
    // Use resource
}
catch (Exception ex)
{
    // Handle error
}
finally
{
    // Close or clean up resource
}
```

อย่างไรก็ตาม Resource จำนวนมากใน .NET รองรับ `using` หรือ `using` declaration ซึ่งช่วยจัดการ Cleanup ให้อัตโนมัติ เราจะพบเรื่องนี้อีกครั้งตอนทำงานกับ File และ Database

---

## 9. Validation Error กับ Business Error

ทั้งสองแบบเป็น Error เหมือนกัน แต่มีความหมายต่างกัน

### Validation หรือ Argument Error

ข้อมูลที่ส่งเข้ามามีรูปแบบหรือค่าไม่ถูกต้อง เช่น:

- ชื่อเป็นค่าว่าง
- ชั่วโมง OT น้อยกว่า `0`
- Rate น้อยกว่า `0`
- Department ไม่ได้ระบุ

```csharp
if (string.IsNullOrWhiteSpace(fullName))
{
    throw new ArgumentException(
        "Full name is required."
    );
}
```

### Business Error

ข้อมูลอาจมีรูปแบบถูกต้องทุกอย่าง แต่ผิดกฎของระบบ เช่น:

- `EmployeeCode` ซ้ำ
- ไม่พบพนักงานที่ต้องการ
- พนักงานลาออกแล้ว
- Booking ซ้ำ
- จำนวนที่นั่งเต็ม
- Route ถูกปิดใช้งาน

กรณีเหล่านี้เหมาะกับ Custom Exception ที่สื่อความหมายของระบบโดยตรง เช่น:

```text
DuplicateEmployeeException
EmployeeNotFoundException
BookingAlreadyExistsException
RouteNotAvailableException
```

---

## 10. สร้าง Custom Exception

สร้างโฟลเดอร์ `Exceptions` และเพิ่มไฟล์ `DuplicateEmployeeException.cs`

```csharp
namespace workshop08_exception.Exceptions;

public class DuplicateEmployeeException : Exception
{
    public DuplicateEmployeeException(
        string employeeCode
    )
        : base(
            $"Employee code '{employeeCode}' already exists."
        )
    {
    }
}
```

ข้อความนี้:

```csharp
public class DuplicateEmployeeException : Exception
```

หมายความว่า `DuplicateEmployeeException` สืบทอดจาก `Exception`

```text
DuplicateEmployeeException
          IS AN
        Exception
```

ส่วน `base(...)` คือการส่งข้อความไปยัง Constructor ของ `Exception`:

```csharp
: base(
    $"Employee code '{employeeCode}' already exists."
)
```

เมื่อจับ Exception เราจึงอ่านข้อความนั้นผ่าน `ex.Message` ได้

---

## 11. ใช้ Custom Exception ใน Service

ปรับ `EmployeeService.Add()` ให้ตรวจสอบรหัสพนักงานซ้ำ:

```csharp
using workshop08_exception.Exceptions;
using workshop08_exception.Models;

namespace workshop08_exception.Services;

public class EmployeeService : IEmployeeService
{
    private readonly List<Employee> _employees = new();

    public void Add(Employee employee)
    {
        bool isDuplicate = _employees.Any(
            e => string.Equals(
                e.EmployeeCode,
                employee.EmployeeCode,
                StringComparison.OrdinalIgnoreCase
            )
        );

        if (isDuplicate)
        {
            throw new DuplicateEmployeeException(
                employee.EmployeeCode
            );
        }

        _employees.Add(employee);
    }

    public Employee? FindByCode(string employeeCode)
    {
        return _employees.FirstOrDefault(
            e => string.Equals(
                e.EmployeeCode,
                employeeCode,
                StringComparison.OrdinalIgnoreCase
            )
        );
    }

    public IReadOnlyList<Employee> GetAll()
    {
        return _employees.AsReadOnly();
    }
}
```

ตอนนี้ผู้เรียกสามารถจับ Error ตามความหมายของ Business ได้โดยตรง:

```csharp
try
{
    employeeManager.Register(emp1);
}
catch (DuplicateEmployeeException ex)
{
    Console.WriteLine($"Cannot register: {ex.Message}");
}
```

เมื่ออ่าน `catch (DuplicateEmployeeException)` เรารู้ทันทีว่าเกิดปัญหาอะไร ซึ่งชัดเจนกว่า `catch (ArgumentException)`

---

## 12. ควร `catch` ที่ไหน?

ไม่ควรใส่ `try/catch` ในทุก Method เช่น:

```csharp
// ไม่แนะนำ
public void Register(Employee employee)
{
    try
    {
        _employeeService.Add(employee);
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}
```

ปัญหาคือ `EmployeeManager` ไม่ควรรู้ว่า Application นี้แสดงผลผ่าน Console และไม่ควรตัดสินใจเองว่าจะสื่อสาร Error กับผู้ใช้อย่างไร

ให้ Manager ปล่อย Exception ไหลขึ้นไป:

```csharp
public void Register(Employee employee)
{
    _employeeService.Add(employee);
}
```

แล้วให้ `Program.cs` ซึ่งเป็น UI ของ Console Application เป็นผู้จัดการ:

```csharp
try
{
    employeeManager.Register(employee);
}
catch (DuplicateEmployeeException ex)
{
    Console.WriteLine(ex.Message);
}
```

### การแบ่งหน้าที่

| Layer | หน้าที่ |
| --- | --- |
| Model / Service | ตรวจสอบข้อมูลและ Business Rule แล้ว `throw` |
| Manager | ประสานการทำงานและปล่อย Exception ขึ้นไปเมื่อยังจัดการไม่ได้ |
| Program / UI | `catch` แล้วแสดงข้อความที่เหมาะกับผู้ใช้ |

แนวคิดเดียวกันนี้จะนำไปใช้ต่อใน ASP.NET Core:

```text
Service
   │ throw
   ▼
Controller / Middleware
   │ catch
   ▼
HTTP Response
```

---

## 13. สร้าง Helper สำหรับ Console

เราสามารถแยกการ Register และจัดการ Error เป็น Method เดียว:

```csharp
static void TryRegisterEmployee(
    EmployeeManager manager,
    Employee employee
)
{
    try
    {
        manager.Register(employee);

        Console.WriteLine(
            $"Registered: {employee.EmployeeCode}"
        );
    }
    catch (DuplicateEmployeeException ex)
    {
        Console.WriteLine(
            $"Duplicate: {ex.Message}"
        );
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(
            $"Invalid data: {ex.Message}"
        );
    }
    catch (Exception ex)
    {
        Console.WriteLine(
            $"Unexpected error: {ex.Message}"
        );
    }
}
```

เรียกใช้งาน:

```csharp
TryRegisterEmployee(employeeManager, emp1);
TryRegisterEmployee(employeeManager, emp2);
TryRegisterEmployee(employeeManager, emp3);

// ทดลองเพิ่ม emp1 ซ้ำ
TryRegisterEmployee(employeeManager, emp1);
```

ตัวอย่างผลลัพธ์:

```text
Registered: 260129
Registered: 236002
Registered: 123456
Duplicate: Employee code '260129' already exists.
```

แม้การเพิ่มครั้งสุดท้ายจะไม่สำเร็จ แต่โปรแกรมยังทำงานต่อได้เพราะ Exception ถูกจัดการแล้ว

---

## 14. `throw;` ต่างจาก `throw ex;` อย่างไร?

บางครั้งเราต้องจับ Exception เพื่อบันทึก Log แล้วส่ง Exception เดิมต่อให้ Layer ด้านบน

```csharp
try
{
    Something();
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);

    throw;
}
```

`throw;` หมายถึงโยน Exception ที่กำลังถูกจับอยู่ต่อ โดยรักษา Stack Trace เดิมไว้

ไม่ควรเขียนแบบนี้เมื่อเจตนาคือโยน Exception เดิมต่อ:

```csharp
catch (Exception ex)
{
    throw ex;
}
```

`throw ex;` จะทำให้ Stack Trace ถูกเริ่มใหม่จากตำแหน่งที่โยนซ้ำ ส่งผลให้ตามหาต้นเหตุจริงได้ยากขึ้น

จำง่าย ๆ:

```csharp
catch (Exception ex)
{
    // Log Exception
    Console.WriteLine(ex.Message);

    // ส่ง Exception เดิมต่อ
    throw;
}
```

---

## 15. Stack Trace คืออะไร?

สมมติว่าโปรแกรมเรียก Method ตามลำดับนี้:

```text
Program
   ↓
EmployeeManager.Register()
   ↓
EmployeeService.Add()
   ↓
throw
```

Stack Trace ช่วยบอกเส้นทางโดยประมาณว่า:

```text
Exception occurred at EmployeeService.Add()
called by EmployeeManager.Register()
called by Program
```

ดังนั้น:

- `ex.Message` บอกว่า **เกิดอะไรขึ้น**
- `ex.StackTrace` บอกว่า **เกิดผ่านเส้นทางใด**

ทดลองดูได้ด้วย:

```csharp
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
    Console.WriteLine(ex.StackTrace);
}
```

> ใน Production ไม่ควรส่ง Stack Trace ให้ผู้ใช้เห็น เพราะอาจเปิดเผยรายละเอียดภายในระบบ ควรเก็บไว้ใน Log สำหรับ Developer

---

## 16. อย่ากลืน Exception

ไม่ควรเขียน `catch` เปล่า ๆ:

```csharp
try
{
    employeeManager.Register(emp1);
}
catch
{
}
```

รูปแบบนี้เรียกว่า **กลืน Exception** เพราะเมื่อเกิด Error:

- ผู้ใช้ไม่รู้ว่าเกิดอะไรขึ้น
- Developer ไม่มีข้อมูลสำหรับตรวจสอบ
- ไม่มี Log
- Debug ได้ยาก
- โปรแกรมอาจทำงานต่อด้วย State ที่ไม่ถูกต้อง

ควรจัดการเฉพาะ Error ที่เรารู้วิธีตอบสนอง หรือบันทึก Log แล้วส่ง Exception ต่อ:

```csharp
catch (DuplicateEmployeeException ex)
{
    Console.WriteLine(ex.Message);
}
```

---

## 17. Employee Not Found

สร้าง Custom Exception อีกตัวในไฟล์ `EmployeeNotFoundException.cs`:

```csharp
namespace workshop08_exception.Exceptions;

public class EmployeeNotFoundException : Exception
{
    public EmployeeNotFoundException(
        string employeeCode
    )
        : base(
            $"Employee code '{employeeCode}' was not found."
        )
    {
    }
}
```

จากนั้นเพิ่ม Method ใน `EmployeeManager`:

```csharp
public Employee GetEmployee(string employeeCode)
{
    Employee? employee =
        _employeeService.FindByCode(employeeCode);

    if (employee is null)
    {
        throw new EmployeeNotFoundException(
            employeeCode
        );
    }

    return employee;
}
```

สังเกตว่า Return Type เป็น `Employee` ไม่ใช่ `Employee?`

Method นี้มีสัญญาว่า:

- ถ้าพบข้อมูล จะคืน `Employee` แน่นอน
- ถ้าไม่พบ จะโยน `EmployeeNotFoundException`

ผู้เรียกจึงจัดการได้แบบนี้:

```csharp
try
{
    Employee employee =
        employeeManager.GetEmployee("999999");

    Console.WriteLine(employee.FullName);
}
catch (EmployeeNotFoundException ex)
{
    Console.WriteLine($"Not found: {ex.Message}");
}
```

---

## โครงสร้างโปรเจกต์

```text
workshop08_exception/
│
├── Program.cs
│
├── Models/
│   ├── Employee.cs
│   ├── FullTimeEmployee.cs
│   ├── ContractEmployee.cs
│   └── DailyEmployee.cs
│
├── Services/
│   ├── IEmployeeService.cs
│   ├── EmployeeService.cs
│   └── EmployeeManager.cs
│
└── Exceptions/
    ├── DuplicateEmployeeException.cs
    └── EmployeeNotFoundException.cs
```

---

## ตัวอย่าง Program แบบสมบูรณ์

```csharp
using workshop08_exception.Exceptions;
using workshop08_exception.Models;
using workshop08_exception.Services;

IEmployeeService employeeService =
    new EmployeeService();

EmployeeManager employeeManager =
    new EmployeeManager(employeeService);

Employee emp1 = new FullTimeEmployee(
    "260129",
    "Jirayu",
    "MIS",
    10m,
    100m
);

Employee emp2 = new ContractEmployee(
    "236002",
    "John",
    "HR",
    20m,
    200m
);

TryRegisterEmployee(employeeManager, emp1);
TryRegisterEmployee(employeeManager, emp2);

// ทดลองเพิ่มข้อมูลซ้ำ
TryRegisterEmployee(employeeManager, emp1);

Console.WriteLine();
Console.WriteLine("Program is still running!");

static void TryRegisterEmployee(
    EmployeeManager manager,
    Employee employee
)
{
    try
    {
        manager.Register(employee);

        Console.WriteLine(
            $"Registered: {employee.EmployeeCode}"
        );
    }
    catch (DuplicateEmployeeException ex)
    {
        Console.WriteLine(
            $"Duplicate employee: {ex.Message}"
        );
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(
            $"Invalid data: {ex.Message}"
        );
    }
    catch (Exception ex)
    {
        Console.WriteLine(
            $"Unexpected error: {ex.Message}"
        );
    }
}
```

ผลลัพธ์ที่คาดหวัง:

```text
Registered: 260129
Registered: 236002
Duplicate employee: Employee code '260129' already exists.

Program is still running!
```

นี่คือเป้าหมายหลักของ Workshop: โปรแกรมรู้ว่าเกิด Error อะไร จัดการ Error ในตำแหน่งที่เหมาะสม และทำงานต่อได้เมื่อ Error นั้นถูกจัดการแล้ว

---

## แบบฝึกหัด Workshop 08

### ข้อ 1: Duplicate Employee

1. สร้าง `DuplicateEmployeeException`
2. ตรวจสอบ `EmployeeCode` ใน `EmployeeService.Add()`
3. ถ้ารหัสซ้ำ ให้โยน `DuplicateEmployeeException`
4. จับ Exception ใน `Program.cs`
5. ทดลองเพิ่มพนักงานคนเดิมสองครั้ง

### ข้อ 2: Employee Not Found

1. สร้าง `EmployeeNotFoundException`
2. เพิ่ม `GetEmployee(string employeeCode)` ใน `EmployeeManager`
3. ถ้าไม่พบพนักงาน ให้โยน `EmployeeNotFoundException`
4. จับ Exception ใน `Program.cs`
5. ยืนยันว่าโปรแกรมยังทำงานต่อได้

### ข้อ 3: Remove Employee

สร้าง Method:

```csharp
public void RemoveEmployee(string employeeCode)
```

กติกา:

1. ค้นหาพนักงานจาก `employeeCode`
2. ถ้าไม่พบ ให้โยน `EmployeeNotFoundException`
3. ถ้าพบ ให้ลบพนักงาน
4. เพิ่ม Contract นี้ใน `IEmployeeService`:

```csharp
void Remove(string employeeCode);
```

### Bonus: ทดลอง `finally`

เพิ่ม `finally` หลังจากการลบพนักงาน:

```csharp
finally
{
    Console.WriteLine("Remove process finished.");
}
```

ทดลองทั้งกรณีที่ลบสำเร็จและกรณีที่ไม่พบพนักงาน แล้วสังเกตว่า `finally` ทำงานเมื่อใด

---

## จุดที่มักพลาด

### 1. เงื่อนไข Duplicate กลับด้าน

เงื่อนไขที่ถูกต้องต้องโยน Exception เมื่อ **พบข้อมูลเดิม**:

```csharp
if (FindByCode(employee.EmployeeCode) is not null)
{
    throw new DuplicateEmployeeException(
        employee.EmployeeCode
    );
}
```

ถ้าเขียน `is null` จะกลายเป็นโยน Duplicate ตอนที่ยังไม่มีพนักงานคนนั้นอยู่ในระบบ

### 2. วาง `catch (Exception)` ไว้ก่อน

ต้องเรียงจาก Exception ที่เฉพาะเจาะจงไปหาประเภทที่กว้างกว่าเสมอ

### 3. ใช้ `try/catch` ทุก Method

จับ Exception เฉพาะตำแหน่งที่รู้ว่าจะตอบสนองกับ Error นั้นอย่างไร ถ้ายังจัดการไม่ได้ ให้ปล่อยไหลขึ้นไป

### 4. ใช้ `throw ex;` เพื่อโยน Exception เดิมต่อ

ถ้าต้องการรักษา Stack Trace ให้ใช้ `throw;`

### 5. แสดง Stack Trace ให้ผู้ใช้

Stack Trace มีไว้สำหรับ Debug หรือ Log ไม่ควรส่งรายละเอียดภายในระบบให้ผู้ใช้ใน Production

---

## Checklist ก่อนผ่าน Workshop

ลองตอบคำถามต่อไปนี้ด้วยตัวเอง:

- [ ] Exception คืออะไร?
- [ ] เมื่อเจอ `throw` บรรทัดถัดไปยังทำงานหรือไม่?
- [ ] ถ้า Method ปัจจุบันไม่ `catch` Exception จะไปที่ไหนต่อ?
- [ ] `try`, `catch` และ `finally` มีหน้าที่ต่างกันอย่างไร?
- [ ] ทำไมต้องเรียง `catch` จากเฉพาะเจาะจงไปหากว้าง?
- [ ] Validation Error ต่างจาก Business Error อย่างไร?
- [ ] ทำไม Duplicate Employee จึงเหมาะกับ Custom Exception?
- [ ] `throw;` ต่างจาก `throw ex;` อย่างไร?
- [ ] ทำไมไม่ควรกลืน Exception?
- [ ] Service และ Program ควรแบ่งหน้าที่จัดการ Error อย่างไร?

---

## สรุป

จำแนวคิดหลักของ Workshop นี้ให้ได้:

```text
Throw ใกล้จุดที่รู้ว่าอะไรผิด
Catch ใกล้จุดที่รู้ว่าควรตอบสนองอย่างไร
```

หรือมองเป็น Flow:

```text
Service / Domain
      │
      │ throw
      ▼
Manager
      │
      │ ปล่อย Exception ขึ้นไป
      ▼
Program / UI
      │
      │ catch
      ▼
แสดงข้อความหรือจัดการ Error
```

อย่าใช้ `try/catch` เพียงเพื่อซ่อน Error เป้าหมายที่แท้จริงคือทำให้แต่ละส่วนของระบบรับผิดชอบ Error ในตำแหน่งที่เหมาะสม และเก็บข้อมูลที่จำเป็นสำหรับตรวจสอบปัญหา

เมื่อเข้าใจ Exception Handling แล้ว Workshop ถัดไปคือ **Workshop 09: `Task`, `async` และ `await`** ซึ่งจะต่อยอดไปสู่งาน Database, HTTP API และ ASP.NET Core

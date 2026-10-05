# Workshop 06: Dependency Injection และ Service Layer

> เรียนรู้การแบ่งหน้าที่ของโปรแกรม ลดการผูกติดระหว่าง Class และส่ง Dependency ผ่าน Constructor ก่อนนำแนวคิดเดียวกันไปใช้กับ ASP.NET Core

ใน Workshop 05 เราได้เรียนรู้หลายแนวคิดพร้อมกัน:

- Inheritance
- Abstract Class
- Interface
- Polymorphism

Workshop นี้จะนำแนวคิดเหล่านั้นมาจัดโครงสร้างใหม่ เพื่อให้ตอบคำถามสำคัญสองข้อได้ว่า:

> ทำไมเราจึงประกาศตัวแปรเป็น `IEmployeeService` ทั้งที่ Object จริงเป็น `EmployeeService`?

และ:

> ทำไม Class ไม่ควร `new` Service ที่ตัวเองต้องใช้ แต่ควรรับ Service เข้ามาจากภายนอก?

คำตอบของคำถามที่สองคือ **Dependency Injection** หรือ DI

---

## เป้าหมายของ Workshop

เมื่อเรียนจบ ควรสามารถอธิบายและใช้งานเรื่องต่อไปนี้ได้:

- Responsibility ของ `Employee`, `EmployeeService`, `EmployeeManager` และ `Program`
- Interface เป็น Contract หรือ Abstraction อย่างไร
- Dependency คืออะไร
- Tight Coupling มีปัญหาอย่างไร
- Dependency Injection คืออะไร
- Constructor Injection ทำงานอย่างไร
- ทำไม Dependency มักเก็บใน Field แบบ `private readonly`
- Program ทำหน้าที่ประกอบ Object อย่างไร
- Service Layer มีหน้าที่อะไร
- การเปลี่ยน Implementation โดยไม่แก้ `EmployeeManager`
- การใช้ Fake Service เพื่อทดสอบแนวคิด DI
- ความสัมพันธ์ระหว่าง Manual DI ใน Console App กับ DI Container ของ ASP.NET Core

---

## ภาพรวมก่อนเริ่ม

หลังจบ Workshop นี้ โครงสร้างการทำงานจะมีลักษณะดังนี้:

```text
Program
   │
   │ สร้างและประกอบ Object
   ▼
EmployeeManager
   │
   │ ใช้งานผ่าน Contract
   ▼
IEmployeeService
   ▲
   │ implement
   │
EmployeeService
   │
   │ จัดเก็บข้อมูล
   ▼
List<Employee>
```

จุดสำคัญคือ `EmployeeManager` ไม่จำเป็นต้องรู้ว่า Service ตัวจริงเป็น `EmployeeService`, `SqlEmployeeService` หรือ `FakeEmployeeService`

มันรู้เพียงว่า Dependency ที่ได้รับมาทำตามสัญญา `IEmployeeService`

---

## 1. แยกหน้าที่ของแต่ละส่วน

ก่อนเข้าเรื่อง DI ต้องแยกให้ออกก่อนว่าแต่ละ Class รับผิดชอบอะไร

### `Employee` — ข้อมูลและกฎของพนักงานหนึ่งคน

```csharp
public abstract class Employee
{
    public string EmployeeCode { get; protected set; }
    public string FullName { get; protected set; }
    public string Department { get; protected set; }

    public abstract decimal CalculatePay();
}
```

Class ลูกเป็นพนักงานแต่ละประเภท:

```text
Employee
│
├── FullTimeEmployee
├── ContractEmployee
└── DailyEmployee
```

`Employee` สนใจว่า:

- พนักงานมีข้อมูลอะไร
- ข้อมูลพื้นฐานต้องถูกต้องอย่างไร
- พนักงานแต่ละประเภทต้องคำนวณค่าตอบแทนได้

มันไม่ได้มีหน้าที่ดูแลรายชื่อพนักงานทั้งหมด

### `EmployeeService` — จัดการข้อมูลพนักงานหลายคน

```csharp
public class EmployeeService : IEmployeeService
{
    private readonly List<Employee> _employees = new();

    public void Add(Employee employee)
    {
        // เพิ่มพนักงาน
    }

    public Employee? FindByCode(string employeeCode)
    {
        // ค้นหาพนักงาน
    }

    public List<Employee> GetAll()
    {
        // อ่านพนักงานทั้งหมด
    }
}
```

`EmployeeService` ไม่ได้แทนพนักงานคนหนึ่ง แต่เป็น Object ที่ช่วยจัดการพนักงานหลายคน

```text
Employee        = พนักงานหนึ่งคน
EmployeeService = ระบบที่เพิ่ม ค้นหา และอ่านพนักงานหลายคน
```

### `EmployeeManager` — ประสาน Use Case ของระบบ

```csharp
public class EmployeeManager
{
    public void Register(Employee employee)
    {
        // ประสานขั้นตอนการลงทะเบียนพนักงาน
    }
}
```

ใน Workshop นี้ `EmployeeManager` ยังมี Logic ไม่มาก แต่เราสร้างไว้เพื่อเป็นตำแหน่งของ Use Case และ Business Logic ที่จะเพิ่มขึ้นในอนาคต

### `Program.cs` — จุดเริ่มต้นและ UI ของ Console App

`Program.cs` มีหน้าที่:

- สร้าง Object หลัก
- เชื่อม Dependency เข้าด้วยกัน
- เรียก Use Case
- แสดงผลทาง Console

ไม่ควรกอง Business Logic ทั้งหมดไว้ใน `Program.cs`

---

## 2. `IEmployeeService` อยู่ตรงไหน?

Interface ของเราเป็นแบบนี้:

```csharp
public interface IEmployeeService
{
    void Add(Employee employee);

    Employee? FindByCode(string employeeCode);

    List<Employee> GetAll();
}
```

ให้มอง `IEmployeeService` เป็น **สัญญา** หรือ Contract:

```text
ใครก็ตามที่บอกว่าเป็น IEmployeeService
ต้องมีความสามารถอย่างน้อยดังนี้:

✓ Add()
✓ FindByCode()
✓ GetAll()
```

เมื่อเขียน:

```csharp
public class EmployeeService : IEmployeeService
```

หมายความว่า `EmployeeService` ตกลงว่าจะทำตาม Contract นี้ให้ครบ

ถ้าขาด Method ใด Method หนึ่ง โปรแกรมจะ Compile ไม่ผ่าน

---

## 3. Contract กับ Implementation

แยกสองคำนี้ให้ออก:

| ส่วน | ตัวอย่าง | ความหมาย |
| --- | --- | --- |
| Contract / Abstraction | `IEmployeeService` | บอกว่าต้องทำอะไรได้ |
| Implementation | `EmployeeService` | บอกรายละเอียดว่าทำอย่างไร |

ตัวอย่าง:

```csharp
IEmployeeService employeeService =
    new EmployeeService();
```

อ่านได้ว่า:

```text
ตัวแปร employeeService
มอง Object ผ่าน Contract IEmployeeService

Object จริงที่ถูกสร้าง
คือ EmployeeService
```

แยกภาพได้ดังนี้:

```text
IEmployeeService employeeService = new EmployeeService();
└───────┬────────┘                    └───────┬────────┘
     Contract                         Implementation
```

นี่ทำให้ผู้ใช้ Service สนใจเฉพาะ Method ที่ Contract เปิดเผย ไม่จำเป็นต้องรู้รายละเอียดการเก็บข้อมูลภายใน

---

## 4. ทำไมต้องมี Interface ถ้ามี `EmployeeService` อยู่แล้ว?

ตอนนี้ `EmployeeService` เก็บข้อมูลใน Memory:

```csharp
private readonly List<Employee> _employees = new();
```

แต่ในอนาคตเราอาจมี Implementation หลายแบบ:

```text
IEmployeeService
       │
       ├── EmployeeService
       │      └── เก็บใน List<Employee>
       │
       ├── SqlEmployeeService
       │      └── เก็บใน SQL Server
       │
       ├── ApiEmployeeService
       │      └── เรียกข้อมูลจาก HTTP API
       │
       └── FakeEmployeeService
              └── ใช้สำหรับทดสอบ
```

ทุก Implementation มี Method ตาม Contract เดียวกัน:

```text
Add()
FindByCode()
GetAll()
```

แต่รายละเอียดภายในทำงานต่างกัน

Interface ช่วยให้ Class ที่ใช้งาน Service ไม่ผูกกับรายละเอียดของ Implementation ใด Implementation หนึ่ง

> DI สามารถใช้กับ Concrete Class โดยไม่ผ่าน Interface ได้ แต่ Interface ช่วยให้สลับ Implementation และสร้าง Test Double ได้สะดวกขึ้น

---

## 5. Dependency คืออะไร?

สมมติว่า `EmployeeManager` ต้องบันทึกพนักงาน:

```csharp
public class EmployeeManager
{
    public void Register(Employee employee)
    {
        // ต้องใช้ Service เพื่อบันทึก employee
    }
}
```

ถ้า `EmployeeManager` ต้องใช้ `EmployeeService` เพื่อทำงาน เราพูดว่า:

```text
EmployeeManager
      │
      │ depends on
      ▼
EmployeeService
```

ดังนั้น:

> Dependency คือ Object หรือบริการที่ Class หนึ่งต้องใช้เพื่อทำงานของตัวเองให้สำเร็จ

ตัวอย่าง Dependency ที่จะพบใน ASP.NET Core:

- Service
- Repository
- Database Context
- Logger
- HTTP Client
- Configuration

---

## 6. ปัญหาของการสร้าง Dependency เอง

เราอาจเขียน `EmployeeManager` แบบนี้:

```csharp
public class EmployeeManager
{
    private readonly EmployeeService _employeeService;

    public EmployeeManager()
    {
        _employeeService = new EmployeeService();
    }
}
```

โค้ดนี้ใช้งานได้ แต่ `EmployeeManager` ผูกติดกับ `EmployeeService` โดยตรง

```text
EmployeeManager
      │
      │ new
      ▼
EmployeeService
```

รูปแบบนี้เรียกว่า **Tight Coupling** หรือการผูกกันแน่นเกินไป

### ปัญหาที่ตามมา

1. ถ้าต้องการใช้ `SqlEmployeeService` ต้องแก้โค้ดภายใน `EmployeeManager`
2. นำ `FakeEmployeeService` มาใช้ตอนทดสอบได้ยาก
3. `EmployeeManager` ต้องรับผิดชอบทั้งการสร้าง Service และการใช้ Service
4. Configuration และอายุการใช้งานของ Service ถูกซ่อนไว้ภายใน Class
5. เมื่อ Dependency มี Dependency ต่ออีกหลายชั้น การสร้าง Object จะซับซ้อนขึ้นเรื่อย ๆ

Class ที่ต้องการใช้ Service ไม่ควรต้องรู้รายละเอียดว่าจะสร้าง Service นั้นอย่างไร

---

## 7. เปลี่ยนให้พึ่งพา Interface

แทนที่จะเก็บ Concrete Class:

```csharp
private readonly EmployeeService _employeeService;
```

ให้เก็บ Contract:

```csharp
private readonly IEmployeeService _employeeService;
```

และรับ Dependency ผ่าน Constructor:

```csharp
public EmployeeManager(
    IEmployeeService employeeService
)
{
    _employeeService = employeeService;
}
```

ตอนนี้ไม่มีคำสั่งนี้อยู่ภายใน `EmployeeManager`:

```csharp
new EmployeeService();
```

`EmployeeManager` ประกาศเพียงว่า:

> ฉันต้องการ Object อะไรก็ได้ที่ทำตามสัญญา `IEmployeeService`

ผู้สร้างจากภายนอกเป็นคนตัดสินใจว่าจะส่ง Implementation ใดเข้ามา

---

## 8. Dependency Injection คืออะไร?

Dependency Injection คือการที่ Class:

1. ไม่สร้าง Dependency ที่ต้องใช้เอง
2. ประกาศว่าต้องการ Dependency อะไร
3. รับ Dependency นั้นเข้ามาจากภายนอก

### ไม่ใช้ DI

```text
EmployeeManager
      │
      │ สร้างเองด้วย new
      ▼
EmployeeService
```

### ใช้ DI

```text
Program
   │
   │ สร้าง EmployeeService
   │
   └──────── inject ────────┐
                            ▼
                     EmployeeManager
```

โค้ดสำคัญคือ:

```csharp
public EmployeeManager(
    IEmployeeService employeeService
)
{
    _employeeService = employeeService;
}
```

`EmployeeManager` รับสิ่งที่ต้องใช้ผ่าน Constructor แทนการสร้างเอง

---

## 9. Constructor Injection

การส่ง Dependency ผ่าน Constructor เรียกว่า **Constructor Injection**

```csharp
public class EmployeeManager
{
    private readonly IEmployeeService _employeeService;

    public EmployeeManager(
        IEmployeeService employeeService
    )
    {
        _employeeService = employeeService;
    }
}
```

ข้อดีของ Constructor Injection:

- เห็นจาก Constructor ทันทีว่า Class ต้องใช้อะไร
- สร้าง Object ไม่ได้ถ้ายังไม่มี Dependency ที่จำเป็น
- Dependency พร้อมใช้งานตั้งแต่ Object ถูกสร้าง
- เปลี่ยน Implementation ได้ง่าย
- เขียน Unit Test ได้ง่ายขึ้น

ถ้ามี Dependency หลายตัว Constructor ก็แสดงทั้งหมด:

```csharp
public EmployeeManager(
    IEmployeeService employeeService,
    ILogger logger
)
{
    _employeeService = employeeService;
    _logger = logger;
}
```

Constructor ที่เริ่มมี Dependency จำนวนมากอาจเป็นสัญญาณว่า Class รับผิดชอบหลายเรื่องเกินไป

---

## 10. ทำไมใช้ `private readonly`?

```csharp
private readonly IEmployeeService _employeeService;
```

แต่ละคำมีหน้าที่ดังนี้:

| คำ | ความหมาย |
| --- | --- |
| `private` | ใช้ได้เฉพาะภายใน `EmployeeManager` |
| `readonly` | กำหนดค่าได้ตอนประกาศหรือใน Constructor หลังจากนั้นเปลี่ยน Field ให้ชี้ Object อื่นไม่ได้ |
| `IEmployeeService` | Contract ของ Dependency |
| `_employeeService` | Field ที่เก็บ Dependency |

กำหนดค่าใน Constructor:

```csharp
public EmployeeManager(
    IEmployeeService employeeService
)
{
    _employeeService = employeeService;
}
```

หลังจากสร้าง Object แล้ว ไม่สามารถเปลี่ยน Field แบบนี้ใน Method ทั่วไป:

```csharp
_employeeService = new EmployeeService();
```

`readonly` ไม่ได้ทำให้ Object ที่อยู่ข้างในเป็น Immutable แต่ป้องกันไม่ให้ Field ถูกกำหนดให้ชี้ Dependency ตัวใหม่หลังจาก Constructor ทำงานเสร็จ

### ป้องกัน `null`

ในโปรเจกต์จริงอาจตรวจสอบ Constructor Argument เพิ่มเติม:

```csharp
public EmployeeManager(
    IEmployeeService employeeService
)
{
    _employeeService = employeeService
        ?? throw new ArgumentNullException(
            nameof(employeeService)
        );
}
```

ทำให้ Error เกิดทันทีตอนสร้าง `EmployeeManager` แทนที่จะไปเกิด `NullReferenceException` ภายหลัง

---

## 11. สร้าง `EmployeeManager`

เพิ่มไฟล์ `Services/EmployeeManager.cs`:

```csharp
using workshop06_di_service_layer;

namespace workshop06_di_service_layer.Services;

public class EmployeeManager
{
    private readonly IEmployeeService _employeeService;

    public EmployeeManager(
        IEmployeeService employeeService
    )
    {
        _employeeService = employeeService
            ?? throw new ArgumentNullException(
                nameof(employeeService)
            );
    }

    public void Register(Employee employee)
    {
        _employeeService.Add(employee);
    }

    public Employee? FindEmployee(
        string employeeCode
    )
    {
        return _employeeService.FindByCode(
            employeeCode
        );
    }

    public List<Employee> GetEmployees()
    {
        return _employeeService.GetAll();
    }
}
```

`EmployeeManager` ไม่รู้ว่า `_employeeService` เก็บข้อมูลใน List, SQL Server หรือ API

มันรู้เพียงว่า Service ทำสิ่งเหล่านี้ได้:

```text
Add()
FindByCode()
GetAll()
```

---

## 12. Program เป็นผู้ Inject Dependency

ใน Console App เรายังประกอบ Object ด้วยตัวเอง:

```csharp
IEmployeeService employeeService =
    new EmployeeService();

EmployeeManager employeeManager =
    new EmployeeManager(employeeService);
```

บรรทัดแรกสร้าง Implementation:

```csharp
IEmployeeService employeeService =
    new EmployeeService();
```

บรรทัดที่สอง Inject Service เข้า Manager:

```csharp
EmployeeManager employeeManager =
    new EmployeeManager(employeeService);
```

ภาพรวม:

```text
new EmployeeService()
          │
          ▼
  employeeService
          │
          │ inject ผ่าน Constructor
          ▼
new EmployeeManager(employeeService)
```

ตำแหน่งที่รับผิดชอบสร้างและเชื่อม Object หลักเข้าด้วยกันมักเรียกว่า **Composition Root**

สำหรับ Console App ขนาดเล็ก `Program.cs` เป็น Composition Root ได้

---

## 13. Object Graph

เมื่อ Object หนึ่งต้องใช้ Object อื่น จะเกิดโครงสร้างที่เรียกว่า Object Graph

ตัวอย่าง:

```text
Program
   │
   └── EmployeeManager
          │
          └── IEmployeeService
                    │
                    └── EmployeeService
                           │
                           └── List<Employee>
```

ใน Console App เราสร้าง Graph นี้เองทีละบรรทัด

ใน ASP.NET Core DI Container จะช่วยสร้าง Object Graph ให้จาก Registration ที่เรากำหนดไว้

---

## 14. ตัวอย่าง `EmployeeService`

```csharp
using workshop06_di_service_layer;

namespace workshop06_di_service_layer.Services;

public class EmployeeService : IEmployeeService
{
    private readonly List<Employee> _employees = new();

    public void Add(Employee employee)
    {
        if (FindByCode(employee.EmployeeCode) is not null)
        {
            throw new ArgumentException(
                "Employee code already exists."
            );
        }

        _employees.Add(employee);
    }

    public Employee? FindByCode(
        string employeeCode
    )
    {
        foreach (Employee employee in _employees)
        {
            bool isSameCode = string.Equals(
                employee.EmployeeCode,
                employeeCode,
                StringComparison.OrdinalIgnoreCase
            );

            if (isSameCode)
            {
                return employee;
            }
        }

        return null;
    }

    public List<Employee> GetAll()
    {
        return _employees;
    }
}
```

Workshop นี้ยังใช้ `List<Employee>` เพื่อให้โฟกัสที่ DI ก่อน

ใน Workshop 07 เราจะปรับ Return Type เป็น `IReadOnlyList<Employee>` เพื่อไม่ให้ผู้เรียกแก้ไข List ภายในของ Service ได้โดยตรง

---

## 15. ตัวอย่าง `Program.cs`

```csharp
using workshop06_di_service_layer;
using workshop06_di_service_layer.Models;
using workshop06_di_service_layer.Services;

IEmployeeService employeeService =
    new EmployeeService();

EmployeeManager employeeManager =
    new EmployeeManager(employeeService);

Employee employee1 = new FullTimeEmployee(
    "260129",
    "Jirayu Suriwan",
    "MIS",
    1m,
    400m
);

Employee employee2 = new ContractEmployee(
    "236002",
    "Somchai",
    "HRGA",
    20m,
    200m
);

Employee employee3 = new DailyEmployee(
    "1234",
    "John Lennon",
    "B5",
    20m,
    300m
);

employeeManager.Register(employee1);
employeeManager.Register(employee2);
employeeManager.Register(employee3);

List<Employee> employees =
    employeeManager.GetEmployees();

foreach (Employee employee in employees)
{
    Console.WriteLine(
        $"{employee.EmployeeCode} | " +
        $"{employee.FullName} | " +
        $"{employee.Department} | " +
        $"{employee.CalculatePay():N2} THB"
    );
}
```

ตัวอย่างผลลัพธ์:

```text
260129 | Jirayu Suriwan | MIS  | 400.00 THB
236002 | Somchai        | HRGA | 4,000.00 THB
1234   | John Lennon    | B5   | 6,000.00 THB
```

สังเกตว่า `EmployeeManager` ไม่รู้ว่า Object จริงที่อยู่ในตัวแปร `employeeService` คือ `EmployeeService`

มันใช้งานผ่าน `IEmployeeService` เท่านั้น

---

## 16. Service Layer คืออะไร?

Service Layer คือชั้นที่รวม Operation หรือ Logic ของระบบซึ่งไม่ควรกองอยู่ใน UI, Controller หรือ `Program.cs`

แทนที่จะให้ Program ทำรายละเอียดทุกอย่าง:

```csharp
// ไม่ควรกองรายละเอียดทั้งหมดใน Program
if (/* employee code ซ้ำ */)
{
    // จัดการ
}

employees.Add(employee);

if (/* business rule อื่น */)
{
    // จัดการ
}
```

Program ควรสั่งงานในระดับ Use Case:

```csharp
employeeManager.Register(employee);
```

รายละเอียดถูกซ่อนไว้หลัง Method ที่มีความหมายต่อระบบ

### แบ่ง Responsibility

| ส่วน | หน้าที่ |
| --- | --- |
| `Program` | UI, สร้าง Object, เรียก Use Case และแสดงผล |
| `EmployeeManager` | ประสาน Use Case และ Business Logic |
| `IEmployeeService` | Contract สำหรับการจัดการข้อมูลพนักงาน |
| `EmployeeService` | Implementation ที่จัดการข้อมูลจริง |
| `Employee` | Entity หรือ Domain Object ของพนักงานหนึ่งคน |

ในโปรเจกต์ขนาดเล็ก เส้นแบ่งระหว่าง Manager, Service และ Repository อาจยังไม่ชัดเจน ไม่เป็นไร เป้าหมายตอนนี้คือเริ่มแยก UI ออกจาก Logic และแยกผู้ใช้ Dependency ออกจากผู้สร้าง Dependency

---

## 17. Business Logic ควรอยู่ที่ไหน?

ใน Workshop นี้ กฎห้าม `EmployeeCode` ซ้ำอยู่ใน `EmployeeService`:

```csharp
public void Add(Employee employee)
{
    if (FindByCode(employee.EmployeeCode) is not null)
    {
        throw new ArgumentException(
            "Employee code already exists."
        );
    }

    _employees.Add(employee);
}
```

สำหรับโปรเจกต์ปัจจุบัน รูปแบบนี้เพียงพอและเข้าใจง่าย

เมื่อระบบใหญ่ขึ้น เราอาจแยกหน้าที่เพิ่ม:

```text
EmployeeManager / Application Service
        │
        │ Business Rules และ Use Cases
        ▼
EmployeeRepository
        │
        │ อ่านและเขียนข้อมูล
        ▼
Database
```

ตัวอย่างแนวคิดในอนาคต:

```csharp
public void Register(Employee employee)
{
    Employee? existing =
        _repository.FindByCode(
            employee.EmployeeCode
        );

    if (existing is not null)
    {
        throw new ArgumentException(
            "Employee already exists."
        );
    }

    _repository.Add(employee);
}
```

อย่ารีบสร้าง Layer จำนวนมากตั้งแต่ระบบยังเล็ก ให้แยกเมื่อ Responsibility และเหตุผลในการเปลี่ยนเริ่มต่างกันชัดเจน

---

## 18. เปลี่ยน Implementation โดยไม่แก้ Manager

สมมติเราสร้าง Service สำหรับทดสอบ:

```csharp
public class FakeEmployeeService : IEmployeeService
{
    private readonly List<Employee> _employees = new();

    public void Add(Employee employee)
    {
        Console.WriteLine(
            $"[FAKE] Add {employee.EmployeeCode}"
        );

        _employees.Add(employee);
    }

    public Employee? FindByCode(
        string employeeCode
    )
    {
        return null;
    }

    public List<Employee> GetAll()
    {
        return _employees;
    }
}
```

Program เปลี่ยนจาก:

```csharp
IEmployeeService employeeService =
    new EmployeeService();
```

เป็น:

```csharp
IEmployeeService employeeService =
    new FakeEmployeeService();
```

ส่วนนี้ไม่ต้องแก้:

```csharp
EmployeeManager employeeManager =
    new EmployeeManager(employeeService);
```

และไม่ต้องแก้โค้ดภายใน `EmployeeManager`

```text
EmployeeManager
      │
      │ พึ่ง Contract เดิม
      ▼
IEmployeeService
      ▲
      │
      ├── EmployeeService
      └── FakeEmployeeService
```

นี่คือประโยชน์สำคัญของการพึ่ง Abstraction และ Inject Dependency จากภายนอก

---

## 19. DI ช่วยเรื่อง Testing อย่างไร?

สมมติ `EmployeeManager` สร้าง Service เอง:

```csharp
public EmployeeManager()
{
    _employeeService = new EmployeeService();
}
```

Test จะควบคุม Dependency ได้ยาก เพราะ Manager เลือก Implementation ไว้แล้ว

แต่ถ้ารับผ่าน Constructor:

```csharp
public EmployeeManager(
    IEmployeeService employeeService
)
```

Test สามารถส่ง Fake หรือ Stub ที่กำหนดพฤติกรรมได้:

```csharp
IEmployeeService fakeService =
    new FakeEmployeeService();

EmployeeManager manager =
    new EmployeeManager(fakeService);
```

Test จึงสามารถ:

- เตรียมข้อมูลเฉพาะกรณี
- จำลองกรณีไม่พบข้อมูล
- ตรวจว่า Manager ส่งข้อมูลไปยัง Service ถูกต้องหรือไม่
- ทดสอบโดยไม่เชื่อม Database จริง

DI ไม่ได้ทำให้ Test เกิดขึ้นอัตโนมัติ แต่ทำให้เราเปลี่ยน Dependency ให้เหมาะกับการทดสอบได้ง่ายขึ้น

---

## 20. DI กับ Interface ไม่ใช่สิ่งเดียวกัน

สองแนวคิดนี้ทำงานร่วมกันบ่อย แต่มีหน้าที่ต่างกัน:

### Interface

บอกว่า Object ต้องทำอะไรได้:

```csharp
public interface IEmployeeService
{
    void Add(Employee employee);
}
```

### Dependency Injection

บอกว่า Object ที่ต้องใช้ Dependency จะได้รับ Dependency จากภายนอก:

```csharp
public EmployeeManager(
    IEmployeeService employeeService
)
```

เราสามารถทำ DI ด้วย Concrete Class ได้:

```csharp
public EmployeeManager(
    EmployeeService employeeService
)
```

นี่ก็ยังเป็น Constructor Injection เพราะ Manager ไม่ได้สร้าง Service เอง

แต่การรับ `IEmployeeService` ยืดหยุ่นกว่าเมื่อมีเหตุผลให้สลับ Implementation

> อย่าสร้าง Interface ให้ทุก Class โดยอัตโนมัติ ให้สร้างเมื่อ Contract ช่วยลดการผูกติด กำหนดขอบเขต หรือรองรับหลาย Implementation/Test Double ได้จริง

---

## 21. เปรียบเทียบกับชีวิตจริง

สมมติ `EmployeeManager` คือพนักงาน Office และต้องใช้ Printer

### ไม่ใช้ DI

```csharp
public EmployeeManager()
{
    _printer = new CanonPrinter();
}
```

เหมือนพนักงานต้องซื้อ Canon Printer เอง ถ้าบริษัทเปลี่ยนเป็น Epson ต้องแก้ตัวพนักงาน

### ใช้ DI

```csharp
public EmployeeManager(IPrinter printer)
{
    _printer = printer;
}
```

บริษัทเป็นคนส่ง Printer มาให้:

```text
วันนี้  → CanonPrinter
พรุ่งนี้ → EpsonPrinter
```

`EmployeeManager` ไม่สนใจยี่ห้อ ขอเพียงทำตาม Contract `IPrinter` และมีความสามารถ `Print()`

Interface จึงเปรียบได้กับรูปแบบปลั๊ก ส่วน Implementation คืออุปกรณ์หลายแบบที่เสียบปลั๊กรูปแบบเดียวกันได้

---

## 22. Manual DI กับ DI Container

สิ่งที่เราทำใน Console App เรียกว่า Manual DI:

```csharp
IEmployeeService employeeService =
    new EmployeeService();

EmployeeManager employeeManager =
    new EmployeeManager(employeeService);
```

เราเป็นคนสร้างและเชื่อม Object ด้วยตัวเอง

เมื่อใช้ ASP.NET Core จะมี DI Container ช่วยสร้าง Object Graph ให้

ตัวอย่าง Registration:

```csharp
builder.Services.AddScoped<
    IEmployeeService,
    EmployeeService
>();
```

อ่านว่า:

> เมื่อมีใครขอ `IEmployeeService` ให้ใช้ `EmployeeService`

มองคล้ายตารางจับคู่:

| เมื่อขอ | ให้ใช้ |
| --- | --- |
| `IEmployeeService` | `EmployeeService` |

Controller สามารถขอ Dependency ผ่าน Constructor:

```csharp
public class EmployeesController
{
    private readonly IEmployeeService
        _employeeService;

    public EmployeesController(
        IEmployeeService employeeService
    )
    {
        _employeeService = employeeService;
    }
}
```

Controller ไม่ต้องเขียน:

```csharp
new EmployeeService();
```

DI Container จะตรวจ Registration แล้วสร้าง `EmployeeService` เพื่อ Inject ให้

### Service Lifetime แบบย่อ

ใน ASP.NET Core จะพบ Registration หลักสามแบบ:

| Lifetime | แนวคิดโดยย่อ |
| --- | --- |
| Transient | สร้าง Instance ใหม่เมื่อถูกขอ |
| Scoped | ใช้ Instance เดียวกันภายใน Scope หนึ่ง เช่น HTTP Request |
| Singleton | ใช้ Instance เดียวตลอดอายุ Application |

Workshop นี้ยังไม่ต้องจำรายละเอียดทั้งหมด เพียงเข้าใจว่า DI Container ไม่ได้แค่สร้าง Object แต่ยังช่วยจัดการอายุการใช้งานของ Object ด้วย

---

## โครงสร้างโปรเจกต์

```text
workshop06_di-service-layer/
│
├── Program.cs
│
├── Models/
│   ├── Employee.cs
│   ├── FullTimeEmployee.cs
│   ├── ContractEmployee.cs
│   └── DailyEmployee.cs
│
└── Services/
    ├── IEditableEmployee.cs
    ├── IEmployeeService.cs
    ├── EmployeeService.cs
    └── EmployeeManager.cs
```

---

## แบบฝึกหัด Workshop 06

### ข้อ 1: สร้าง `EmployeeManager`

สร้าง Class ที่รับ `IEmployeeService` ผ่าน Constructor:

```csharp
public class EmployeeManager
{
    private readonly IEmployeeService _employeeService;

    public EmployeeManager(
        IEmployeeService employeeService
    )
    {
        _employeeService = employeeService;
    }

    public void Register(Employee employee)
    {
        _employeeService.Add(employee);
    }

    public Employee? FindEmployee(
        string employeeCode
    )
    {
        return _employeeService.FindByCode(
            employeeCode
        );
    }

    public List<Employee> GetEmployees()
    {
        return _employeeService.GetAll();
    }
}
```

### ข้อ 2: Inject Service จาก Program

สร้าง Service:

```csharp
IEmployeeService employeeService =
    new EmployeeService();
```

Inject เข้า Manager:

```csharp
EmployeeManager employeeManager =
    new EmployeeManager(employeeService);
```

เปลี่ยนจากการเรียก Service โดยตรง:

```csharp
employeeService.Add(employee);
```

เป็นการเรียก Use Case ผ่าน Manager:

```csharp
employeeManager.Register(employee);
```

### ข้อ 3: ค้นหาผ่าน Manager

เรียก:

```csharp
Employee? employee =
    employeeManager.FindEmployee("260129");
```

ตรวจสอบ `null` และแสดงชื่อเมื่อพบข้อมูล

### ข้อ 4: ป้องกัน Null Dependency

เพิ่ม Guard Clause ใน Constructor ด้วย:

```csharp
ArgumentNullException
```

จากนั้นทดลองส่ง `null` และสังเกต Error ที่เกิดขึ้น

### Bonus: สร้าง `FakeEmployeeService`

1. สร้าง Class ที่ implements `IEmployeeService`
2. ให้ `Add()` แสดงข้อความ `[FAKE]`
3. เปลี่ยนเฉพาะบรรทัดสร้าง Service ใน Program
4. ห้ามแก้ `EmployeeManager`
5. ยืนยันว่าโปรแกรมยังทำงานได้

ถ้าทำได้ แสดงว่า `EmployeeManager` พึ่ง `IEmployeeService` จริง ไม่ได้ผูกกับ `EmployeeService`

---

## จุดที่มักพลาด

### 1. สร้าง Dependency ภายใน Class

```csharp
// ผูกกับ Implementation โดยตรง
public EmployeeManager()
{
    _employeeService = new EmployeeService();
}
```

ให้รับ Dependency ผ่าน Constructor แทน

### 2. รับ Interface แล้วกลับไป `new` ทับ

```csharp
public EmployeeManager(
    IEmployeeService employeeService
)
{
    _employeeService = new EmployeeService();
}
```

โค้ดนี้ทิ้ง Object ที่ผู้เรียกส่งมา ทำให้ Injection ไม่มีประโยชน์ ต้องกำหนด Field จาก Parameter:

```csharp
_employeeService = employeeService;
```

### 3. สับสนระหว่างตัวแปรกับ Dependency

`employeeService` เป็นชื่อตัวแปร ส่วน Object ที่ตัวแปรอ้างถึงคือ Dependency ที่ถูกส่งให้ `EmployeeManager`

### 4. คิดว่า DI ต้องมี Framework

การเขียน:

```csharp
new EmployeeManager(employeeService)
```

คือ Dependency Injection แล้ว แม้ยังไม่มี DI Container

### 5. คิดว่า DI ต้องใช้ Interface เสมอ

DI คือวิธีส่ง Dependency จากภายนอก Interface เป็นเครื่องมือสำหรับสร้าง Abstraction แต่ไม่ใช่เงื่อนไขบังคับของ DI

### 6. สร้าง Interface ให้ทุก Class โดยไม่มีเหตุผล

Interface มีต้นทุนด้านโครงสร้าง ควรสร้างเมื่อ Contract นั้นช่วยแยกความรับผิดชอบ รองรับหลาย Implementation หรือช่วยให้ทดสอบได้ชัดเจนขึ้น

### 7. กอง Business Logic ไว้ใน Program

Program ควรประกอบ Object รับหรือแสดงข้อมูล และเรียก Use Case รายละเอียดของกฎระบบควรอยู่ใน Class ที่รับผิดชอบ

### 8. เข้าใจว่า `readonly` ทำให้ Object แก้ไม่ได้

`readonly` ป้องกันการเปลี่ยน Reference ใน Field หลัง Constructor แต่ไม่ได้ทำให้ State ภายใน Service เป็น Immutable

### 9. ให้ Service คืน `List<T>` ภายในโดยตรง

Workshop นี้ยังทำเพื่อความง่าย แต่ผู้เรียกสามารถแก้ List ภายในได้ Workshop 07 จะแก้ด้วย `IReadOnlyList<T>`

---

## Cheat Sheet

| คำ | ความหมาย |
| --- | --- |
| Dependency | สิ่งที่ Class ต้องใช้เพื่อทำงาน |
| Coupling | ระดับการผูกติดระหว่างส่วนต่าง ๆ |
| Tight Coupling | ผูกกับรายละเอียดมากจนเปลี่ยนหรือทดสอบยาก |
| Abstraction | มุมมองที่ซ่อนรายละเอียดและแสดงเฉพาะสิ่งจำเป็น |
| Interface | Contract ว่า Object ต้องทำอะไรได้ |
| Implementation | รายละเอียดจริงว่า Contract นั้นทำงานอย่างไร |
| Dependency Injection | ส่งสิ่งที่ Class ต้องใช้เข้ามาจากภายนอก |
| Constructor Injection | Inject Dependency ผ่าน Constructor |
| Service Layer | ชั้นที่เก็บ Operation หรือ Logic ของระบบ |
| Composition Root | จุดที่สร้างและประกอบ Object Graph |
| DI Container | เครื่องมือที่ช่วยสร้าง Inject และจัดการอายุ Object |

---

## Checklist ก่อนผ่าน Workshop

ลองตอบคำถามต่อไปนี้ด้วยตัวเอง:

- [ ] `Employee` และ `EmployeeService` รับผิดชอบต่างกันอย่างไร?
- [ ] `IEmployeeService` เป็น Contract อย่างไร?
- [ ] Contract ต่างจาก Implementation อย่างไร?
- [ ] Dependency คืออะไร?
- [ ] ทำไม `new EmployeeService()` ภายใน `EmployeeManager` จึงเกิด Tight Coupling?
- [ ] Dependency Injection คืออะไร?
- [ ] Constructor Injection มีหน้าตาอย่างไร?
- [ ] `private readonly` ช่วยอะไร?
- [ ] ใครเป็นคนสร้าง `EmployeeService` ใน Console App นี้?
- [ ] บรรทัดใดคือจุดที่ Inject Service เข้า Manager?
- [ ] ทำไมจึงเปลี่ยนเป็น `FakeEmployeeService` ได้โดยไม่แก้ Manager?
- [ ] DI จำเป็นต้องใช้ Interface หรือไม่?
- [ ] Manual DI ต่างจากการใช้ DI Container อย่างไร?
- [ ] Service Layer ช่วยแยก Logic ออกจาก Program อย่างไร?

---

## เกณฑ์ผ่าน Workshop

ถ้าอธิบายสี่บรรทัดนี้ได้ แสดงว่าเข้าใจแก่นของ Workshop:

```csharp
IEmployeeService service =
    new EmployeeService();

EmployeeManager manager =
    new EmployeeManager(service);
```

คำตอบที่ควรอธิบายได้:

```text
IEmployeeService
    = Contract / Abstraction

EmployeeService
    = Implementation จริง

service
    = ตัวแปรที่อ้างถึง Dependency

new EmployeeManager(service)
    = Inject Dependency เข้า EmployeeManager
```

และต้องอธิบายได้ว่าทำไม Constructor นี้:

```csharp
public EmployeeManager(
    IEmployeeService employeeService
)
```

จึงยืดหยุ่นกว่าการสร้าง Service เอง:

```csharp
public EmployeeManager()
{
    _employeeService =
        new EmployeeService();
}
```

---

## สรุป

จาก Workshop 05:

> Interface บอกว่า “ฉันต้องการให้ทำอะไรได้”

Workshop 06 เพิ่มแนวคิดว่า:

> Dependency Injection คือ “อย่าสร้างสิ่งที่ต้องใช้ไว้ภายใน ให้รับมันเข้ามาจากภายนอก”

รวมกันเป็น:

```csharp
public EmployeeManager(
    IEmployeeService employeeService
)
```

อ่านเป็นภาษาไทยได้ว่า:

> `EmployeeManager` ต้องการ Service อะไรก็ได้ ขอเพียงทำตามสัญญา `IEmployeeService` แล้วส่ง Service นั้นเข้ามาให้ผ่าน Constructor

ภาพสุดท้ายที่ควรจำ:

```text
Program
   │
   │ เลือก Implementation
   │ สร้าง Dependency
   │ Inject ผ่าน Constructor
   ▼
EmployeeManager
   │
   │ ใช้งานผ่าน Contract
   ▼
IEmployeeService
   ▲
   │
   ├── EmployeeService
   ├── SqlEmployeeService
   └── FakeEmployeeService
```

เมื่อเข้าใจ Dependency Injection และ Service Layer แล้ว Workshop ถัดไปคือ **Workshop 07: LINQ, `IEnumerable<T>` และ `IReadOnlyList<T>`** ซึ่งจะช่วยให้การค้นหา กรอง เรียง และเปิดเผยข้อมูลจาก Service ปลอดภัยและกระชับขึ้น

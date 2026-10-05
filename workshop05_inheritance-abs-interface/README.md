# Workshop 05: Inheritance, Abstraction, Interface และ Polymorphism

> ออกแบบพนักงานหลายประเภทให้ใช้ข้อมูลร่วมกัน แต่คำนวณค่าตอบแทนด้วยสูตรของตัวเอง พร้อมเรียนรู้ความแตกต่างระหว่าง Abstract Class และ Interface

ใน Workshop ก่อนหน้า เรามี `Employee` เพียงรูปแบบเดียว แต่ระบบจริงอาจมีพนักงานหลายประเภท เช่น:

- พนักงานประจำ คำนวณค่าตอบแทนจากชั่วโมง OT
- พนักงานสัญญาจ้าง คำนวณจากจำนวนชั่วโมงทำงาน
- พนักงานรายวัน คำนวณจากจำนวนวันที่ทำงาน

พนักงานเหล่านี้มีข้อมูลพื้นฐานร่วมกัน:

```text
EmployeeCode
FullName
Department
```

แต่มีข้อมูลและสูตรคำนวณค่าตอบแทนต่างกัน

Workshop นี้จะใช้ปัญหาดังกล่าวเพื่อทำความเข้าใจแนวคิดสำคัญสี่เรื่อง:

```text
Inheritance  → สืบทอดข้อมูลและพฤติกรรมจาก Base Class
Abstraction  → เปิดเผยเฉพาะสิ่งที่จำเป็นและซ่อนรายละเอียดภายใน
Interface    → กำหนด Contract ว่า Object ต้องทำอะไรได้
Polymorphism → เรียก Method เดียวกัน แต่ได้พฤติกรรมตามประเภทจริงของ Object
```

---

## เป้าหมายของ Workshop

เมื่อเรียนจบ ควรสามารถอธิบายและใช้งานเรื่องต่อไปนี้ได้:

- Base Class และ Derived Class
- ความสัมพันธ์แบบ “IS-A”
- การสืบทอดด้วย `:`
- การเรียก Constructor ของ Class แม่ด้วย `base(...)`
- Access Modifier `protected`
- Abstraction ต่างจาก Abstract Class อย่างไร
- การประกาศ `abstract class`
- การกำหนด `abstract` Method
- การ Implement Method ด้วย `override`
- Polymorphism
- การเก็บ Object ต่างชนิดใน `List<Employee>`
- Interface เป็น Contract อย่างไร
- การ implements Interface
- ความแตกต่างระหว่าง Abstract Class และ Interface
- การมอง Object ผ่าน Base Type หรือ Interface

---

## ภาพรวม Class ที่เราจะสร้าง

```text
                          Employee
                    (abstract base class)
                            │
             ┌──────────────┼──────────────┐
             │              │              │
             ▼              ▼              ▼
    FullTimeEmployee  ContractEmployee  DailyEmployee
             │
             │ implements
             ▼
    IEditableEmployee
```

ทุก Class ลูกเป็น `Employee` เหมือนกัน แต่แต่ละ Class มีสูตร `CalculatePay()` ของตัวเอง

---

## 1. เริ่มจากปัญหาโค้ดซ้ำ

ถ้าสร้าง Class ของพนักงานแต่ละประเภทแยกกันทั้งหมด เราอาจได้โค้ดแบบนี้:

```csharp
public class FullTimeEmployee
{
    public string EmployeeCode { get; set; }
    public string FullName { get; set; }
    public string Department { get; set; }

    public decimal OtHours { get; set; }
    public decimal OtRate { get; set; }
}
```

และ:

```csharp
public class ContractEmployee
{
    public string EmployeeCode { get; set; }
    public string FullName { get; set; }
    public string Department { get; set; }

    public decimal WorkHours { get; set; }
    public decimal HourlyRate { get; set; }
}
```

จะเห็นว่าข้อมูลต่อไปนี้ซ้ำกัน:

```text
EmployeeCode
FullName
Department
```

รวมถึง Validation ของข้อมูลพื้นฐานก็มีโอกาสถูกเขียนซ้ำในทุก Class

สิ่งที่เหมือนกันควรถูกย้ายไปไว้ในแนวคิดกลางชื่อ `Employee`

---

## 2. Inheritance คืออะไร?

Inheritance คือการสร้าง Class ใหม่โดยสืบทอดสมาชิกจาก Class ที่มีอยู่แล้ว

เริ่มจาก Base Class:

```csharp
public class Employee
{
    public string EmployeeCode { get; protected set; }
    public string FullName { get; protected set; }
    public string Department { get; protected set; }
}
```

จากนั้นสร้าง Derived Class:

```csharp
public class FullTimeEmployee : Employee
{
}
```

เครื่องหมาย `:` ในที่นี้หมายถึงการสืบทอด Class:

```csharp
FullTimeEmployee : Employee
```

อ่านว่า:

> `FullTimeEmployee` สืบทอดจาก `Employee`

หรืออธิบายเป็นความสัมพันธ์แบบ **IS-A**:

```text
FullTimeEmployee IS AN Employee
ContractEmployee IS AN Employee
DailyEmployee    IS AN Employee
```

ดังนั้น Full-time Employee ทุกคนเป็น Employee แต่ Employee ไม่จำเป็นต้องเป็น Full-time Employee เสมอไป

---

## 3. Class ลูกได้รับอะไรจาก Class แม่?

ถ้า `Employee` มี Property เหล่านี้:

```csharp
public string EmployeeCode { get; protected set; }
public string FullName { get; protected set; }
public string Department { get; protected set; }
```

`FullTimeEmployee`, `ContractEmployee` และ `DailyEmployee` สามารถใช้ Property เหล่านี้ได้โดยไม่ต้องประกาศซ้ำ

```csharp
FullTimeEmployee employee = new(...);

Console.WriteLine(employee.EmployeeCode);
Console.WriteLine(employee.FullName);
Console.WriteLine(employee.Department);
```

Class ลูกสามารถเพิ่มข้อมูลเฉพาะของตัวเองได้:

```csharp
public class FullTimeEmployee : Employee
{
    public decimal OtHours { get; private set; }
    public decimal OtRate { get; private set; }
}
```

ตอนนี้ `FullTimeEmployee` มีทั้ง:

- `EmployeeCode`, `FullName`, `Department` จาก `Employee`
- `OtHours`, `OtRate` จากตัวเอง

---

## 4. Constructor ของ Class ลูกและ `base(...)`

Class ลูกต้องรับข้อมูลทั้งหมดที่จำเป็น แล้วส่งข้อมูลส่วนกลางให้ Constructor ของ Class แม่:

```csharp
public class FullTimeEmployee : Employee
{
    public decimal OtHours { get; private set; }
    public decimal OtRate { get; private set; }

    public FullTimeEmployee(
        string employeeCode,
        string fullName,
        string department,
        decimal otHours,
        decimal otRate
    )
        : base(
            employeeCode,
            fullName,
            department
        )
    {
        OtHours = otHours;
        OtRate = otRate;
    }
}
```

ส่วนนี้:

```csharp
: base(employeeCode, fullName, department)
```

หมายถึงส่งข้อมูลไปยัง Constructor ของ `Employee`

Flow การสร้าง Object:

```text
new FullTimeEmployee(...)
          │
          ▼
FullTimeEmployee Constructor
          │
          │ base(...)
          ▼
Employee Constructor
          │
          │ ตรวจสอบและกำหนดข้อมูลพื้นฐาน
          ▼
กลับมาทำส่วนของ FullTimeEmployee
```

Constructor ของ Base Class จะทำงานก่อน Body ของ Constructor ใน Derived Class

---

## 5. ทำไมใช้ `protected`?

ก่อนหน้านี้เราใช้ `public` และ `private` ตอนนี้เพิ่ม `protected`

```csharp
public string Department { get; protected set; }
```

ความหมายของ Property นี้คือ:

- ภายนอกอ่านค่าได้ เพราะ `get` เป็น `public`
- ภายนอกกำหนดค่าโดยตรงไม่ได้ เพราะ `set` เป็น `protected`
- Class `Employee` กำหนดค่าได้
- Class ที่สืบทอดจาก `Employee` กำหนดค่าได้

จาก `Program.cs` ทำแบบนี้ไม่ได้:

```csharp
employee.Department = "IT";
```

แต่ Method ภายใน Class ลูกทำได้:

```csharp
public void ChangeDepartment(string department)
{
    Department = department;
}
```

ตารางเปรียบเทียบแบบย่อ:

| Access Modifier | Class เดียวกัน | Class ลูก | ภายนอก Class |
| --- | :---: | :---: | :---: |
| `public` | ✅ | ✅ | ✅ |
| `protected` | ✅ | ✅ | ❌ |
| `private` | ✅ | ❌ | ❌ |

---

## 6. Abstraction คืออะไร?

Abstraction เป็น **แนวคิด** ไม่ใช่เพียง Keyword

หลักคิดคือ:

> ผู้ใช้งานควรรู้ว่าต้องเรียกอะไร แต่ไม่จำเป็นต้องรู้รายละเอียดทั้งหมดว่าข้างในทำงานอย่างไร

ตัวอย่าง:

```csharp
decimal pay = employee.CalculatePay();
```

ผู้เรียกไม่จำเป็นต้องรู้ว่า:

- Full-time ใช้ `OtHours × OtRate`
- Contract ใช้ `WorkHours × HourlyRate`
- Daily ใช้ `DaysWorked × DailyRate`

ผู้เรียกรู้เพียงว่า Employee ทุกประเภทคำนวณค่าตอบแทนได้ผ่าน Method เดียวกัน:

```csharp
CalculatePay()
```

Abstract Class และ Interface เป็นเครื่องมือสองแบบที่ช่วยสร้าง Abstraction

---

## 7. Abstract Class คืออะไร?

เปลี่ยน `Employee` จาก Class ทั่วไป:

```csharp
public class Employee
```

เป็น Abstract Class:

```csharp
public abstract class Employee
```

หมายความว่า `Employee` เป็นแนวคิดกลางที่ใช้เป็น Base Class แต่ไม่อนุญาตให้สร้าง Instance โดยตรง

โค้ดนี้จึง Compile ไม่ผ่าน:

```csharp
Employee employee = new Employee(...);
```

เพราะในระบบของเรา พนักงานจริงต้องมีประเภทที่ชัดเจน:

```text
FullTimeEmployee
ContractEmployee
DailyEmployee
```

อย่างไรก็ตาม เรายังสามารถใช้ `Employee` เป็น Type ของตัวแปร Parameter และ Collection ได้

```csharp
Employee employee = new FullTimeEmployee(...);

List<Employee> employees = new();
```

สิ่งที่ห้ามคือ `new Employee(...)` ไม่ใช่การใช้ Type `Employee`

---

## 8. ทำไม Constructor ของ Abstract Class เป็น `protected`?

แม้ Abstract Class จะสร้าง Object โดยตรงไม่ได้ แต่ Constructor ยังจำเป็นสำหรับให้ Class ลูกเรียกผ่าน `base(...)`

```csharp
protected Employee(
    string employeeCode,
    string fullName,
    string department
)
{
    EmployeeCode = employeeCode;
    FullName = fullName;
    Department = department;
}
```

ใช้ `protected` เพื่อสื่อว่า Constructor นี้มีไว้สำหรับ Class ลูก ไม่ได้มีไว้ให้ Code ภายนอกเรียกโดยตรง

```text
Program.cs
    ✕ new Employee(...)

FullTimeEmployee Constructor
    ✓ base(...)
```

---

## 9. Abstract Method

Employee ทุกประเภทต้องคำนวณค่าตอบแทนได้ แต่ Base Class ไม่รู้ว่าสูตรของแต่ละประเภทเป็นอย่างไร

เราจึงประกาศ Abstract Method:

```csharp
public abstract decimal CalculatePay();
```

สังเกตว่า Method ไม่มี `{ }` และไม่มี Body

มันเป็นข้อกำหนดว่า:

> Class ลูกที่เป็น Concrete Class ต้องมี Implementation ของ `CalculatePay()`

ตัวอย่าง Base Class แบบสมบูรณ์:

```csharp
namespace workshop05_inheritance_abs_interface;

public abstract class Employee
{
    public string EmployeeCode { get; protected set; }
    public string FullName { get; protected set; }
    public string Department { get; protected set; }

    protected Employee(
        string employeeCode,
        string fullName,
        string department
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

        EmployeeCode = employeeCode.Trim();
        FullName = fullName.Trim();
        Department = department.Trim();
    }

    public abstract decimal CalculatePay();
}
```

---

## 10. Class ลูกต้องใช้ `override`

`FullTimeEmployee` ต้อง Implement `CalculatePay()` ตามที่ Base Class กำหนด:

```csharp
using workshop05_inheritance_abs_interface;

namespace workshop05_inheritance_abs_interface.Models;

public class FullTimeEmployee : Employee
{
    public decimal OtHours { get; private set; }
    public decimal OtRate { get; private set; }

    public FullTimeEmployee(
        string employeeCode,
        string fullName,
        string department,
        decimal otHours,
        decimal otRate
    )
        : base(
            employeeCode,
            fullName,
            department
        )
    {
        if (otHours < 0)
        {
            throw new ArgumentException(
                "OT hours cannot be negative."
            );
        }

        if (otRate < 0)
        {
            throw new ArgumentException(
                "OT rate cannot be negative."
            );
        }

        OtHours = otHours;
        OtRate = otRate;
    }

    public override decimal CalculatePay()
    {
        return OtHours * OtRate;
    }
}
```

Keyword `override` หมายถึง:

> Class ลูกกำลังใส่ Implementation ให้ Method ที่ Base Class กำหนดไว้

ถ้าไม่ Implement Abstract Method และ Class ลูกไม่ได้เป็น `abstract` เช่นกัน โปรแกรมจะ Compile ไม่ผ่าน

---

## 11. `ContractEmployee`

พนักงานสัญญาจ้างใช้สูตร:

```text
Pay = WorkHours × HourlyRate
```

```csharp
using workshop05_inheritance_abs_interface;

namespace workshop05_inheritance_abs_interface.Models;

public class ContractEmployee : Employee
{
    public decimal WorkHours { get; private set; }
    public decimal HourlyRate { get; private set; }

    public ContractEmployee(
        string employeeCode,
        string fullName,
        string department,
        decimal workHours,
        decimal hourlyRate
    )
        : base(
            employeeCode,
            fullName,
            department
        )
    {
        if (workHours < 0)
        {
            throw new ArgumentException(
                "Work hours cannot be negative."
            );
        }

        if (hourlyRate < 0)
        {
            throw new ArgumentException(
                "Hourly rate cannot be negative."
            );
        }

        WorkHours = workHours;
        HourlyRate = hourlyRate;
    }

    public override decimal CalculatePay()
    {
        return WorkHours * HourlyRate;
    }
}
```

ตอนนี้ `FullTimeEmployee` และ `ContractEmployee` มี Method ชื่อเดียวกัน:

```csharp
CalculatePay()
```

แต่มีรายละเอียดการคำนวณต่างกัน

---

## 12. `DailyEmployee`

พนักงานรายวันใช้สูตร:

```text
Pay = DaysWorked × DailyRate
```

```csharp
using workshop05_inheritance_abs_interface;

namespace workshop05_inheritance_abs_interface.Models;

public class DailyEmployee : Employee
{
    public decimal DaysWorked { get; private set; }
    public decimal DailyRate { get; private set; }

    public DailyEmployee(
        string employeeCode,
        string fullName,
        string department,
        decimal daysWorked,
        decimal dailyRate
    )
        : base(
            employeeCode,
            fullName,
            department
        )
    {
        if (daysWorked < 0)
        {
            throw new ArgumentException(
                "Days worked cannot be negative."
            );
        }

        if (dailyRate < 0)
        {
            throw new ArgumentException(
                "Daily rate cannot be negative."
            );
        }

        DaysWorked = daysWorked;
        DailyRate = dailyRate;
    }

    public override decimal CalculatePay()
    {
        return DaysWorked * DailyRate;
    }
}
```

---

## 13. Polymorphism คืออะไร?

Polymorphism หมายถึง Object ต่างประเภทสามารถถูกใช้งานผ่าน Type กลางเดียวกัน และตอบสนองต่อ Method เดียวกันตามประเภทจริงของตัวเอง

```csharp
Employee employee1 = new FullTimeEmployee(
    "1001",
    "Somchai",
    "IT",
    3m,
    100m
);

Employee employee2 = new ContractEmployee(
    "2001",
    "Somsri",
    "HR",
    8m,
    500m
);
```

ตัวแปรทั้งสองมี Type เป็น:

```text
Employee
```

แต่ Object จริงต่างกัน:

```text
employee1 → FullTimeEmployee
employee2 → ContractEmployee
```

เมื่อเรียก:

```csharp
Console.WriteLine(employee1.CalculatePay());
Console.WriteLine(employee2.CalculatePay());
```

C# จะเลือก Implementation ตามประเภทจริงของ Object:

```text
employee1.CalculatePay()
    → FullTimeEmployee.CalculatePay()
    → 3 × 100
    → 300

employee2.CalculatePay()
    → ContractEmployee.CalculatePay()
    → 8 × 500
    → 4,000
```

นี่คือ Runtime Polymorphism ที่เกิดจาก `abstract`/`virtual` Method และ `override`

---

## 14. Compile-time Type กับ Runtime Type

จากโค้ด:

```csharp
Employee employee =
    new FullTimeEmployee(...);
```

มี Type สองมุมที่ควรแยกให้ออก:

| มุมมอง | Type |
| --- | --- |
| Type ของตัวแปรตอน Compile | `Employee` |
| Type จริงของ Object ตอน Runtime | `FullTimeEmployee` |

Type ของตัวแปรกำหนดว่าสมาชิกใดเรียกได้:

```csharp
employee.EmployeeCode;   // ได้ เพราะ Employee มี
employee.CalculatePay(); // ได้ เพราะ Employee กำหนดไว้
employee.OtHours;        // ไม่ได้ เพราะ Employee ไม่มี Property นี้
```

แต่เมื่อเรียก `CalculatePay()` จะใช้ Implementation ของ `FullTimeEmployee` เพราะนั่นคือ Object จริง

---

## 15. `List<Employee>` เก็บพนักงานหลายประเภทได้

```csharp
List<Employee> employees = new();

employees.Add(
    new FullTimeEmployee(
        "1001",
        "Somchai",
        "IT",
        3m,
        100m
    )
);

employees.Add(
    new ContractEmployee(
        "2001",
        "Somsri",
        "HR",
        8m,
        500m
    )
);

employees.Add(
    new DailyEmployee(
        "3001",
        "Somsak",
        "Production",
        22m,
        450m
    )
);
```

ทั้งสาม Object ใส่ใน `List<Employee>` ได้ เพราะทุกตัว **IS AN Employee**

```text
List<Employee>
│
├── FullTimeEmployee
├── ContractEmployee
└── DailyEmployee
```

---

## 16. `foreach` ไม่ต้องรู้ประเภทจริง

```csharp
foreach (Employee employee in employees)
{
    Console.WriteLine(
        $"{employee.FullName} | " +
        $"{employee.CalculatePay():N2} THB"
    );
}
```

เราไม่ต้องตรวจ Type เอง:

```csharp
// ไม่จำเป็นสำหรับการคำนวณ Pay
if (employee is FullTimeEmployee)
{
    // สูตร Full-time
}
else if (employee is ContractEmployee)
{
    // สูตร Contract
}
else if (employee is DailyEmployee)
{
    // สูตร Daily
}
```

การตรวจ Type แบบนี้ทำให้ Code ฝั่งผู้ใช้ต้องรู้จักพนักงานทุกประเภท และต้องแก้ `if/else` ทุกครั้งที่เพิ่ม Class ใหม่

เมื่อใช้ Polymorphism สูตรอยู่ใน Class เจ้าของข้อมูล ผู้เรียกเพียงเรียก:

```csharp
employee.CalculatePay();
```

ถ้าเพิ่มพนักงานประเภทใหม่ที่ override `CalculatePay()` Loop เดิมยังใช้งานได้โดยไม่ต้องแก้

---

## 17. Interface คืออะไร?

Interface คือ Contract ที่บอกว่า Class ที่นำ Interface ไปใช้ต้องมีสมาชิกอะไรบ้าง

ตัวอย่าง Service สำหรับจัดการ Employee:

```csharp
public interface IEmployeeService
{
    void Add(Employee employee);

    Employee? FindByCode(string employeeCode);

    List<Employee> GetAll();
}
```

Interface นี้บอกว่า Employee Service ต้องทำได้อย่างน้อยสามอย่าง:

```text
Add Employee
Find Employee by Code
Get All Employees
```

Interface ไม่ได้บอกว่าข้อมูลถูกเก็บอย่างไร อาจเก็บใน:

- `List<Employee>`
- File
- SQL Server
- External API

รายละเอียดเหล่านั้นเป็นหน้าที่ของ Implementation

---

## 18. Implement Interface

สร้าง Class ที่ทำตาม Contract:

```csharp
public class EmployeeService : IEmployeeService
{
    private readonly List<Employee> _employees = new();

    public void Add(Employee employee)
    {
        _employees.Add(employee);
    }

    public Employee? FindByCode(
        string employeeCode
    )
    {
        foreach (Employee employee in _employees)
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

    public List<Employee> GetAll()
    {
        return _employees;
    }
}
```

ส่วนนี้:

```csharp
EmployeeService : IEmployeeService
```

นิยมอ่านว่า:

> `EmployeeService` implements `IEmployeeService`

ไม่ใช่ความสัมพันธ์แบบ “EmployeeService เป็น IEmployeeService ประเภทหนึ่ง” ในความหมาย Domain แบบเดียวกับ Class Inheritance แต่เป็นการประกาศว่า Class นี้ทำตาม Contract ดังกล่าว

ถ้า Class ไม่ Implement สมาชิกให้ครบ จะ Compile ไม่ผ่าน

---

## 19. ใช้งานผ่าน Interface

เราอาจประกาศตัวแปรด้วย Concrete Type:

```csharp
EmployeeService employeeService =
    new EmployeeService();
```

หรือมอง Object ผ่าน Interface:

```csharp
IEmployeeService employeeService =
    new EmployeeService();
```

รูปแบบที่สองหมายความว่า Code ฝั่งใช้งานสนใจเฉพาะ Contract:

```text
IEmployeeService employeeService = new EmployeeService();
└────────┬────────┘                    └───────┬────────┘
      Contract                         Implementation
```

วันนี้ Object จริงอาจเป็น `EmployeeService` ที่เก็บข้อมูลใน List

วันหน้าอาจเปลี่ยนเป็น:

```csharp
IEmployeeService employeeService =
    new DatabaseEmployeeService();
```

ถ้า Implementation ใหม่ทำตาม Contract เดิม Code ที่ใช้ `IEmployeeService` มีโอกาสทำงานต่อได้โดยไม่ต้องรู้รายละเอียดภายใน

แนวคิดนี้จะนำไปสู่ Dependency Injection ใน Workshop 06

---

## 20. Interface สำหรับความสามารถเฉพาะ

ไม่ใช่ Employee ทุกประเภทต้องแก้ไข Department ได้ สมมติว่าอนุญาตเฉพาะ `FullTimeEmployee`

สร้าง Interface:

```csharp
namespace workshop05_inheritance_abs_interface.Services;

public interface IEditableEmployee
{
    void ChangeDepartment(string department);
}
```

ให้ `FullTimeEmployee` ทำตาม Contract นี้:

```csharp
public class FullTimeEmployee
    : Employee, IEditableEmployee
{
    public void ChangeDepartment(
        string department
    )
    {
        if (string.IsNullOrWhiteSpace(department))
        {
            throw new ArgumentException(
                "Department is required."
            );
        }

        Department = department.Trim();
    }

    // สมาชิกอื่น...
}
```

บรรทัดนี้มีทั้ง Inheritance และ Interface:

```csharp
FullTimeEmployee : Employee, IEditableEmployee
```

อ่านว่า:

```text
FullTimeEmployee
    IS AN Employee

และ

FullTimeEmployee
    CAN BE EDITED ผ่าน Contract IEditableEmployee
```

Class สืบทอด Base Class ได้เพียงหนึ่ง Class แต่ Implement Interface ได้หลาย Interface

---

## 21. มอง Object ผ่าน Interface ความสามารถ

```csharp
IEditableEmployee editableEmployee =
    new FullTimeEmployee(
        "1001",
        "Somchai",
        "IT",
        3m,
        100m
    );

editableEmployee.ChangeDepartment("MIS");
```

ตัวแปร `editableEmployee` เห็นเฉพาะสมาชิกที่ `IEditableEmployee` กำหนด

```csharp
editableEmployee.ChangeDepartment("MIS"); // ได้
editableEmployee.CalculatePay();           // ไม่ได้ผ่าน Type นี้
```

แม้ Object จริงจะเป็น `FullTimeEmployee` แต่ Type ของตัวแปรกำหนดว่าสมาชิกใดเข้าถึงได้ตอน Compile

---

## 22. Inheritance กับ Interface ถามคนละคำถาม

### Inheritance

ถามว่า:

> Object นี้ “เป็น” อะไร?

```text
FullTimeEmployee IS AN Employee
```

จึงเขียน:

```csharp
public class FullTimeEmployee : Employee
```

### Interface

ถามว่า:

> Object นี้ “ทำอะไรได้” หรือทำตาม Contract ใด?

```text
FullTimeEmployee CAN ChangeDepartment
```

จึงเขียน:

```csharp
public class FullTimeEmployee
    : Employee, IEditableEmployee
```

จำแบบสั้น:

```text
Base Class → IS-A
Interface  → CAN-DO / CONTRACT
```

---

## 23. Abstract Class กับ Interface ต่างกันอย่างไร?

| หัวข้อ | Abstract Class | Interface |
| --- | --- | --- |
| จุดประสงค์หลัก | แนวคิดกลางของ Object ที่มีความสัมพันธ์กัน | Contract หรือความสามารถ |
| มี Instance Field | ✅ ได้ | ❌ ไม่มี Instance Field |
| มี Constructor | ✅ ได้ | ❌ ไม่มี Instance Constructor |
| เก็บ State | ✅ ได้ | ❌ ไม่เก็บ Instance State |
| มี Method ที่มี Logic | ✅ ได้ | ✅ รองรับ Default Implementation แต่ไม่ใช่จุดเน้นของบทนี้ |
| มี Abstract Method | ✅ ได้ | สมาชิกทั่วไปเป็น Contract ที่ผู้ Implement ต้องทำ |
| Class ใช้ได้กี่อัน | สืบทอด Base Class ได้ 1 Class | Implement ได้หลาย Interface |
| ความสัมพันธ์ที่เหมาะ | IS-A และใช้ State/Behavior ร่วมกัน | CAN-DO หรือ Contract ร่วมกัน |

### เลือก Abstract Class เมื่อ

- Class ลูกมีความสัมพันธ์ทางชนิดที่ชัดเจน
- ต้องแชร์ State หรือ Implementation
- ต้องมี Constructor กลาง
- ต้องบังคับ Method บางตัวพร้อมมี Logic กลางบางส่วน

### เลือก Interface เมื่อ

- ต้องการกำหนดความสามารถหรือ Contract
- Class ที่ไม่เกี่ยวข้องกันก็ทำความสามารถเดียวกันได้
- ต้องการให้ Class Implement หลาย Contract
- ต้องการให้ Code ฝั่งใช้งานพึ่ง Abstraction แทนรายละเอียด

ไม่จำเป็นต้องเลือกอย่างใดอย่างหนึ่งเสมอไป Class เดียวสามารถสืบทอด Abstract Class และ Implement Interface พร้อมกันได้

---

## 24. ตัวอย่าง Interface กับ Class ที่ไม่ใช่ญาติกัน

```csharp
public interface IPrintable
{
    void Print();
}
```

Class หลายประเภทสามารถ Implement ได้:

```text
EmployeeReport  ─┐
Invoice         ─┼── implements IPrintable
PurchaseOrder   ─┘
```

ทั้งสาม Class ไม่จำเป็นต้องมี Base Class เดียวกันใน Domain แต่มีความสามารถร่วมกันคือ `Print()`

นี่คือจุดแข็งของ Interface: มันรวม Object ตาม **ความสามารถ** ไม่จำเป็นต้องรวมตาม **สายการสืบทอด**

---

## 25. ตัวอย่าง `EmployeeService`

```csharp
using workshop05_inheritance_abs_interface;

namespace workshop05_inheritance_abs_interface.Services;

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

ใน Workshop นี้ยังคืน `List<Employee>` โดยตรงเพื่อให้โฟกัสกับ Inheritance และ Interface ก่อน

Workshop 07 จะปรับเป็น `IReadOnlyList<Employee>` เพื่อป้องกันผู้เรียกแก้ไข Collection ภายใน Service โดยตรง

---

## ตัวอย่าง `Program.cs`

```csharp
using workshop05_inheritance_abs_interface;
using workshop05_inheritance_abs_interface.Models;
using workshop05_inheritance_abs_interface.Services;

IEmployeeService employeeService =
    new EmployeeService();

FullTimeEmployee employee1 =
    new FullTimeEmployee(
        "1001",
        "Somchai",
        "IT",
        3m,
        100m
    );

ContractEmployee employee2 =
    new ContractEmployee(
        "2001",
        "Somsri",
        "HR",
        8m,
        500m
    );

DailyEmployee employee3 =
    new DailyEmployee(
        "3001",
        "Somsak",
        "Production",
        22m,
        450m
    );

employee1.ChangeDepartment("MIS");

employeeService.Add(employee1);
employeeService.Add(employee2);
employeeService.Add(employee3);

List<Employee> employees =
    employeeService.GetAll();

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
1001 | Somchai | MIS        | 300.00 THB
2001 | Somsri  | HR         | 4,000.00 THB
3001 | Somsak  | Production | 9,900.00 THB
```

จุดสำคัญอยู่ที่ Loop:

```csharp
foreach (Employee employee in employees)
{
    employee.CalculatePay();
}
```

Loop ไม่รู้ว่า Object แต่ละตัวเป็น `FullTimeEmployee`, `ContractEmployee` หรือ `DailyEmployee` แต่ `CalculatePay()` ยังเลือกสูตรได้ถูกต้อง

นี่คือ Polymorphism ทำงานร่วมกับ Abstraction

---

## โครงสร้างโปรเจกต์

```text
workshop05_inheritance-abs-interface/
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
    └── EmployeeService.cs
```

> ในโปรเจกต์ปัจจุบันไฟล์ `Employee.cs` อยู่ในโฟลเดอร์ `Models` แต่ namespace คือ `workshop05_inheritance_abs_interface` ส่วน Class ลูกอยู่ใน namespace `.Models` ตัวอย่างใน README ใช้ namespace ให้ตรงกับโค้ดจริง

---

## แบบฝึกหัด Workshop 05

### ข้อ 1: สร้าง Abstract Base Class

สร้าง:

```csharp
public abstract class Employee
```

ให้มี Property:

- `EmployeeCode`
- `FullName`
- `Department`

เพิ่ม Validation ใน Constructor และประกาศ:

```csharp
public abstract decimal CalculatePay();
```

### ข้อ 2: สร้าง `FullTimeEmployee`

เพิ่มข้อมูล:

- `OtHours`
- `OtRate`

สูตร:

```text
Pay = OtHours × OtRate
```

ใช้ `base(...)` ส่งข้อมูลพื้นฐานให้ `Employee` และ `override CalculatePay()`

### ข้อ 3: สร้าง `ContractEmployee`

เพิ่มข้อมูล:

- `WorkHours`
- `HourlyRate`

สูตร:

```text
Pay = WorkHours × HourlyRate
```

### ข้อ 4: สร้าง `DailyEmployee`

เพิ่มข้อมูล:

- `DaysWorked`
- `DailyRate`

สูตร:

```text
Pay = DaysWorked × DailyRate
```

เพิ่ม Object เข้า `List<Employee>` และยืนยันว่า Loop เดิมแสดงผลได้โดยไม่เพิ่ม `if/else` ตามประเภท

### ข้อ 5: สร้าง `IEmployeeService`

กำหนด Contract:

```csharp
public interface IEmployeeService
{
    void Add(Employee employee);
    Employee? FindByCode(string employeeCode);
    List<Employee> GetAll();
}
```

สร้าง `EmployeeService` ที่ implements Interface นี้

### Bonus: `IEditableEmployee`

สร้าง:

```csharp
public interface IEditableEmployee
{
    void ChangeDepartment(string department);
}
```

ให้เฉพาะ `FullTimeEmployee` Implement Interface และทดลองเรียกผ่านตัวแปร Type `IEditableEmployee`

จากนั้นอธิบายให้ได้ว่าความสัมพันธ์นี้ต่างจาก:

```csharp
FullTimeEmployee : Employee
```

อย่างไร

---

## จุดที่มักพลาด

### 1. พยายาม `new` Abstract Class

```csharp
Employee employee = new Employee(...);
```

Abstract Class ใช้เป็น Base Type ได้ แต่สร้าง Instance โดยตรงไม่ได้

### 2. ลืมเรียก `base(...)`

ถ้า Base Class ไม่มี Constructor เปล่า Class ลูกต้องเรียก Constructor ที่ถูกต้องผ่าน `base(...)`

### 3. ลืม `override` Abstract Method

Concrete Class ที่สืบทอด Abstract Class ต้อง Implement Abstract Member ให้ครบ

### 4. เขียนสูตรทุกประเภทไว้ใน `if/else`

```csharp
if (employee is FullTimeEmployee)
{
    // คำนวณ
}
else if (employee is ContractEmployee)
{
    // คำนวณ
}
```

ถ้า Behavior แตกต่างตามประเภท ควรให้แต่ละ Class override Behavior ของตัวเอง แล้วเรียกผ่าน Base Type

### 5. คิดว่า Type ของตัวแปรกับ Type จริงของ Object เหมือนกันเสมอ

```csharp
Employee employee =
    new FullTimeEmployee(...);
```

ตัวแปรเป็น `Employee` แต่ Object จริงเป็น `FullTimeEmployee`

### 6. ใช้ Inheritance เพียงเพื่อลดโค้ดซ้ำ

Inheritance ควรมีความสัมพันธ์ “IS-A” ที่ถูกต้องด้วย ถ้ามีเพียงการใช้บางอย่างร่วมกัน Composition อาจเหมาะกว่า

### 7. สับสน `:` ของ Class กับ Interface

```csharp
FullTimeEmployee : Employee
```

คือสืบทอด Base Class

```csharp
EmployeeService : IEmployeeService
```

คือ Implement Interface

### 8. คิดว่า Interface เก็บ State เหมือน Class

Interface ใช้กำหนด Contract ไม่ได้เก็บ Instance Field หรือ State ของแต่ละ Object แบบ Class

### 9. เปิด Setter เป็น `public` ทั้งหมด

ถ้าข้อมูลมีกฎ ให้ควบคุมการเปลี่ยนผ่าน Constructor หรือ Method ที่ตรวจสอบข้อมูล แทนการเปิดให้แก้ได้ทุกที่

### 10. คิดว่า Interface ต้องมีคำขึ้นต้น `I`

Compiler ไม่ได้บังคับ แต่ Convention ของ .NET นิยมขึ้นต้นชื่อ Interface ด้วย `I` เช่น `IEmployeeService`

---

## Cheat Sheet

| Syntax / คำ | ความหมาย |
| --- | --- |
| `class Child : Parent` | Child สืบทอดจาก Parent |
| `class Service : IService` | Service implements Interface |
| `abstract class` | Class กลางที่สร้าง Instance โดยตรงไม่ได้ |
| `abstract Method()` | บังคับให้ Concrete Class ลูก Implement |
| `override` | ใส่หรือเปลี่ยน Implementation ของ Method จาก Base Class |
| `base(...)` | เรียก Constructor ของ Base Class |
| `protected` | เข้าถึงได้ใน Class ตัวเองและ Class ลูก |
| Base Type Variable | ตัวแปรที่มอง Object ผ่าน Type แม่ |
| Polymorphism | Method เดียวกันทำงานตามประเภทจริงของ Object |
| Interface | Contract หรือความสามารถที่ Class นำไป Implement |

ภาพรวม:

```text
Inheritance
    FullTimeEmployee IS AN Employee

Abstraction
    ผู้เรียกใช้ CalculatePay()
    โดยไม่ต้องรู้สูตรภายใน

Polymorphism
    CalculatePay() ชื่อเดียวกัน
    แต่ทำงานตาม Object จริง

Interface
    IEmployeeService กำหนดว่า
    Service ต้องทำอะไรได้
```

---

## Checklist ก่อนผ่าน Workshop

ลองตอบคำถามต่อไปนี้ด้วยตัวเอง:

- [ ] `FullTimeEmployee : Employee` หมายความว่าอะไร?
- [ ] Class ลูกได้รับสมาชิกใดจาก Class แม่?
- [ ] `base(...)` ทำงานตอนไหน?
- [ ] `protected` ต่างจาก `private` และ `public` อย่างไร?
- [ ] Abstraction คือแนวคิดอะไร?
- [ ] ทำไม `Employee` จึงเหมาะเป็น Abstract Class?
- [ ] ทำไม Abstract Class ยังมี Constructor ได้?
- [ ] Abstract Method ต่างจาก Method ทั่วไปอย่างไร?
- [ ] ทำไม Class ลูกต้องใช้ `override`?
- [ ] Polymorphism ทำให้ Loop ไม่ต้องตรวจ Type อย่างไร?
- [ ] Compile-time Type ต่างจาก Runtime Type อย่างไร?
- [ ] `EmployeeService : IEmployeeService` หมายความว่าอะไร?
- [ ] Interface ต่างจาก Abstract Class อย่างไร?
- [ ] Class หนึ่งสืบทอด Class และ Implement Interface พร้อมกันได้หรือไม่?
- [ ] ทำไม `IEmployeeService service = new EmployeeService()` จึงมีประโยชน์?

---

## เกณฑ์ผ่าน Workshop

ควรอธิบายโค้ดต่อไปนี้ได้:

### Inheritance

```csharp
public class FullTimeEmployee : Employee
```

`FullTimeEmployee` เป็น `Employee` และสืบทอดสมาชิกจาก Base Class

### Abstract Method

```csharp
public abstract decimal CalculatePay();
```

Employee ทุกประเภทต้องคำนวณ Pay ได้ แต่ Base Class ไม่กำหนดสูตร

### Override

```csharp
public override decimal CalculatePay()
```

Class ลูกใส่ Implementation ของสูตรตัวเอง

### Polymorphism

```csharp
Employee employee =
    new FullTimeEmployee(...);

employee.CalculatePay();
```

ตัวแปรเป็น `Employee` แต่ Method ทำงานตาม Object จริงคือ `FullTimeEmployee`

### Interface

```csharp
public class EmployeeService
    : IEmployeeService
```

`EmployeeService` ทำตาม Contract ของ `IEmployeeService`

### ใช้งานผ่าน Contract

```csharp
IEmployeeService service =
    new EmployeeService();
```

Code ฝั่งใช้งานมอง Object ผ่าน Contract มากกว่าผูกกับรายละเอียดของ Implementation

---

## สรุป

จำภาพนี้ให้ได้:

```text
                          Employee
                    (abstract base class)
                            │
            ┌───────────────┼───────────────┐
            │               │               │
            ▼               ▼               ▼
   FullTimeEmployee  ContractEmployee  DailyEmployee
            │
            │ implements
            ▼
   IEditableEmployee
```

และจำความหมายหลัก:

```text
Inheritance
    → ใช้ความสัมพันธ์ IS-A
    → สืบทอด State และ Behavior จาก Base Class

Abstraction
    → ผู้ใช้รู้ว่าต้องเรียกอะไร
    → ไม่ต้องรู้รายละเอียดข้างในทั้งหมด

Polymorphism
    → เรียก Method เดียวกันผ่าน Base Type
    → ได้ Behavior ตามประเภทจริงของ Object

Interface
    → กำหนด Contract หรือความสามารถ
    → Class ที่ Implement ต้องทำตามสัญญา
```

ประโยคสำคัญที่สุดของ Workshop:

> Base Class ใช้รวมสิ่งที่ Object กลุ่มเดียวกัน “เป็น” ส่วน Interface ใช้กำหนดสิ่งที่ Object “ทำได้”

เมื่อเข้าใจ Inheritance, Abstraction, Interface และ Polymorphism แล้ว Workshop ถัดไปคือ **Workshop 06: Dependency Injection และ Service Layer** ซึ่งจะนำ `IEmployeeService` ไปใช้เป็น Dependency ที่ส่งเข้า Class ผ่าน Constructor

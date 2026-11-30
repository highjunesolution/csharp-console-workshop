# Workshop 11: Entity Framework Core + SQL Server

Workshop นี้พาเปลี่ยนจากการใช้ ADO.NET ใน Workshop 10 มาใช้ Entity Framework Core (EF Core) โดยยังเป็น Console App และยังใช้ฐานข้อมูล `CSharpWorkshop` กับตาราง `Employees` เดิม

> เป้าหมายไม่ใช่จำทุกเมธอด แต่คือเข้าใจว่า EF Core เชื่อม C# object กับฐานข้อมูล สร้าง SQL จาก LINQ ติดตามการเปลี่ยนแปลง และบันทึกข้อมูลอย่างไร

## สิ่งที่จะได้เรียน

| หัวข้อ | เนื้อหา |
|---|---|
| 11.1 | `DbContext`, `DbSet<T>` และ Basic Query |
| 11.2 | `IQueryable<T>`, LINQ to SQL และ Deferred Execution |
| 11.3 | `FirstOrDefaultAsync()`, `AnyAsync()` และ `CountAsync()` |
| 11.4 | `SingleOrDefaultAsync()`, `SingleAsync()` และ `FindAsync()` |
| 11.5 | Change Tracking, Entity State, Original/Current Value |
| 11.6 | INSERT, `Add()` และ `SaveChangesAsync()` |
| 11.7 | UPDATE ด้วย tracked entity |
| 11.8 | DELETE ด้วย `Remove()` |

## สิ่งที่ต้องมี

- .NET 10 SDK
- SQL Server Express instance ชื่อ `.\SQLEXPRESS`
- Database `CSharpWorkshop`
- Table `Employees` จาก Workshop 10
- NuGet package `Microsoft.EntityFrameworkCore.SqlServer` เวอร์ชัน `10.0.15`

ติดตั้ง package ด้วยคำสั่ง:

```powershell
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.15
```

โครงสร้างโปรเจกต์:

```text
workshop11_ef_core/
├── Data/
│   └── AppDbContext.cs
├── Models/
│   └── Employee.cs
├── Program.cs
└── workshop11_ef_core.csproj
```

## วิธีรัน Workshop

```powershell
dotnet run
```

โปรแกรมจะแสดงเมนู `11.1` ถึง `11.8` ให้เลือกทดลองทีละหัวข้อ แต่ละครั้งที่รันจะสร้าง `AppDbContext` ใหม่และทำงานเฉพาะหัวข้อที่เลือก

หัวข้อที่อ่านข้อมูลอย่างเดียว:

- `11.1`–`11.4`
- `11.5` แก้ค่าใน object เพื่อดู Change Tracking แต่ไม่เรียก `SaveChangesAsync()`

หัวข้อที่เขียนข้อมูลจริง:

- `11.6` เพิ่มข้อมูล `TEST001`
- `11.7` แก้ชื่อพนักงาน โดยต้องกรอก `Id` และยืนยัน
- `11.8` ลบพนักงาน โดยต้องกรอก `Id` และยืนยัน

> ระวัง: `11.6`–`11.8` สามารถเปลี่ยนข้อมูลใน SQL Server ได้ ควรใช้ข้อมูลทดสอบ

---

# 11.1 — DbContext, DbSet และ Basic Query

## จาก ADO.NET มาเป็น EF Core

Workshop 10 ใช้ flow ประมาณนี้:

```text
SQL Server
   ↓
SqlConnection
   ↓
SqlCommand
   ↓
ExecuteReaderAsync()
   ↓
SqlDataReader
   ↓
อ่าน Column และสร้าง Employee เอง
```

ตัวอย่างการ mapping แบบเดิม:

```csharp
while (await reader.ReadAsync())
{
    var employee = new Employee
    {
        Id = reader.GetInt32(idOrdinal),
        EmployeeCode = reader.GetString(employeeCodeOrdinal)
    };

    employees.Add(employee);
}
```

Workshop 11 เปลี่ยนเป็น:

```text
SQL Server
   ↓
EF Core SQL Server Provider
   ↓
AppDbContext
   ↓
DbSet<Employee>
   ↓
LINQ
   ↓
Employee objects
```

EF Core ช่วยจัดการ connection, command, reader และ mapping หลายส่วน แต่ SQL Server provider ด้านล่างยังทำงานผ่าน `Microsoft.Data.SqlClient`

## EF Core คือ ORM

ORM ย่อมาจาก Object-Relational Mapper มีหน้าที่จับคู่ข้อมูลแบบ relational ในฐานข้อมูลกับ object ใน C#:

| SQL Server: `Employees` | C#: `Employee` |
|---|---|
| `Id` | `Id` |
| `EmployeeCode` | `EmployeeCode` |
| `FullName` | `FullName` |
| `Department` | `Department` |
| `IsActive` | `IsActive` |

Class ที่ EF Core map กับฐานข้อมูลเรียกว่า **Entity**

```csharp
namespace workshop11_ef_core.Models;

public class Employee
{
    public int Id { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Department { get; set; }
    public bool IsActive { get; set; }
}
```

EF Core มอง property ชื่อ `Id` เป็น Primary Key ได้ด้วย convention จึงยังไม่จำเป็นต้องใส่ `[Key]`

นอกจาก convention แล้ว EF Core ยังรองรับ Data Annotation และ Fluent API แต่ Workshop นี้ยังไม่ลงรายละเอียดสองส่วนหลัง

## DbContext คืออะไร

`DbContext` เป็นตัวกลางหลักระหว่างโปรแกรมกับฐานข้อมูล และรับผิดชอบมากกว่า connection ธรรมดา:

- สร้างและ execute query
- map row เป็น entity
- ติดตามการเปลี่ยนแปลงของ entity
- สร้างคำสั่ง INSERT, UPDATE และ DELETE
- บันทึกผ่าน `SaveChangesAsync()`

`AppDbContext` สืบทอดจาก `DbContext`:

```csharp
using Microsoft.EntityFrameworkCore;
using workshop11_ef_core.Models;

namespace workshop11_ef_core.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();
}
```

ส่วนประกอบสำคัญ:

- `DbContextOptions<AppDbContext>` เก็บ provider, connection string และ configuration
- `: base(options)` ส่ง configuration ให้ constructor ของ `DbContext`
- `DbSet<Employee>` เป็นจุดเริ่มสำหรับ query และจัดการ `Employee`

## DbSet<T> ไม่ใช่ List<T>

```text
List<Employee>
→ ข้อมูล Employee อยู่ใน memory แล้ว

DbSet<Employee>
→ จุดเริ่มสร้าง query ไปยังตาราง Employees
```

การเรียก `db.Employees` ไม่ได้หมายความว่าข้อมูลทั้งหมดถูกโหลดเข้าหน่วยความจำแล้ว

## สร้าง AppDbContext

```csharp
const string connectionString =
    @"Server=.\SQLEXPRESS;Database=CSharpWorkshop;Trusted_Connection=True;TrustServerCertificate=True;";

var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
optionsBuilder.UseSqlServer(connectionString);

await using var db = new AppDbContext(optionsBuilder.Options);
```

EF Core จะเปิดและปิด connection เมื่อจำเป็น จึงไม่ต้องเรียก `OpenAsync()` เองใน flow นี้

## Basic Query

```csharp
List<Employee> employees = await db.Employees
    .OrderBy(employee => employee.Id)
    .ToListAsync();
```

`ToListAsync()` ทำให้ query ถูกส่งไป SQL Server จากนั้น EF Core จึงสร้าง `Employee` objects และคืน `List<Employee>`

## Exercise 11.1

1. สร้าง `DbContextOptionsBuilder<AppDbContext>`
2. เรียก `UseSqlServer(connectionString)`
3. สร้าง `AppDbContext`
4. โหลด Employee ทั้งหมดด้วย `ToListAsync()`
5. ใช้ `foreach` แสดง `Id`, `EmployeeCode`, `FullName`, `Department` และสถานะ

คำถามทบทวน:

- `AppDbContext` สืบทอดจาก class ใด?
- `DbContextOptions<AppDbContext>` มีหน้าที่อะไร?
- `DbSet<Employee>` ต่างจาก `List<Employee>` อย่างไร?

---

# 11.2 — IQueryable, LINQ to SQL และ Deferred Execution

## IQueryable<T>

โค้ดต่อไปนี้ยังไม่ได้ขอข้อมูลจริงทันที:

```csharp
IQueryable<Employee> query = db.Employees
    .Where(employee => employee.IsActive);
```

`IQueryable<Employee>` คือ query definition ที่ยังต่อเงื่อนไขได้ ไม่ใช่ `List<Employee>`

```csharp
query = query.Where(employee => employee.Department == "MIS");
query = query.OrderBy(employee => employee.FullName);
```

EF Core เก็บ expression ของ query ไว้ แล้วพยายามแปลงเป็น SQL เมื่อมีการขอผลลัพธ์

## LINQ ใน Memory กับ LINQ ของ EF Core

### LINQ กับ List

```csharp
List<Employee> employees = ...;
IEnumerable<Employee> active = employees.Where(employee => employee.IsActive);
```

ข้อมูลถูกโหลดมาแล้ว และ `Where()` ทำงานใน memory ของโปรแกรม

### LINQ กับ DbSet

```csharp
IQueryable<Employee> active = db.Employees
    .Where(employee => employee.IsActive);
```

EF Core แปลง expression เป็นแนวคิด SQL ประมาณนี้:

```sql
SELECT ...
FROM Employees
WHERE IsActive = 1;
```

ควรกรองข้อมูลที่ฐานข้อมูลก่อนโหลด เมื่อทำได้:

```csharp
// โหลดทุกแถวก่อน แล้วค่อยกรองใน memory
List<Employee> allEmployees = await db.Employees.ToListAsync();
IEnumerable<Employee> activeA = allEmployees.Where(employee => employee.IsActive);

// ส่ง WHERE ไปให้ Database กรอง
List<Employee> activeB = await db.Employees
    .Where(employee => employee.IsActive)
    .ToListAsync();
```

แบบหลังไม่ต้องโหลดข้อมูลที่ไม่ใช้เข้ามาก่อน

## ดู SQL ด้วย ToQueryString()

```csharp
Console.WriteLine(query.ToQueryString());
```

ผลลัพธ์อาจใกล้เคียง:

```sql
SELECT [e].[Id], [e].[Department], [e].[EmployeeCode],
       [e].[FullName], [e].[IsActive]
FROM [Employees] AS [e]
WHERE [e].[IsActive] = CAST(1 AS bit)
  AND [e].[Department] = N'MIS'
ORDER BY [e].[FullName];
```

SQL จริงอาจแตกต่างเล็กน้อยตาม EF Core version และ provider

## Deferred Execution

`Where()` และ `OrderBy()` ใช้ประกอบ query ส่วนเมธอดที่ขอผลลัพธ์จริงจะทำให้ query execute เช่น:

- `ToListAsync()`
- `FirstOrDefaultAsync()`
- `SingleOrDefaultAsync()`
- `AnyAsync()`
- `CountAsync()`

```text
DbSet<Employee>
   ↓
Where / OrderBy
   ↓
IQueryable<Employee> ที่ยังต่อได้
   ↓
ToListAsync()
   ↓
Execute SQL
   ↓
List<Employee>
```

การเลื่อน execution ทำให้สร้าง query แบบมีเงื่อนไขได้:

```csharp
IQueryable<Employee> query = db.Employees;

if (activeOnly)
{
    query = query.Where(employee => employee.IsActive);
}

if (!string.IsNullOrWhiteSpace(department))
{
    query = query.Where(employee => employee.Department == department);
}

if (!string.IsNullOrWhiteSpace(keyword))
{
    query = query.Where(employee => employee.FullName.Contains(keyword));
}

List<Employee> employees = await query.ToListAsync();
```

EF Core สามารถรวม expression เหล่านี้เป็น SQL query เดียวได้

## ทำไมใช้ ToListAsync()

Database เป็นงาน I/O จึงนิยมใช้ async API:

```csharp
List<Employee> employees = await query.ToListAsync();
```

เชื่อมกับสิ่งที่เคยเรียนจาก ADO.NET เช่น `OpenAsync()`, `ExecuteReaderAsync()` และ `ReadAsync()`

## `var` ไม่ใช่ชนิดข้อมูล

```csharp
var query = db.Employees.Where(employee => employee.IsActive);
```

Compiler infer ชนิดจริงให้ ตัวแปรนี้ยังเป็น object ที่ implement `IQueryable<Employee>` ไม่ได้มีชนิดชื่อ `var`

## Exercise 11.2

เริ่มด้วย:

```csharp
IQueryable<Employee> query = db.Employees;
```

แล้วต่อ query ทีละขั้น:

1. เลือกเฉพาะ `IsActive == true`
2. เลือกเฉพาะ `Department == "MIS"`
3. เรียง `FullName` จาก A → Z
4. แสดง SQL ด้วย `ToQueryString()` ก่อน execute
5. แสดง concrete type ด้วย `query.GetType().FullName`
6. เรียก `ToListAsync()` และแสดงผล

สิ่งที่ควรจำ:

> `Where()` และ `OrderBy()` ใช้สร้าง query ส่วน `ToListAsync()` เป็นจุดที่ขอผลลัพธ์จากฐานข้อมูล

---

# 11.3 — เลือก Query Method ให้ตรงกับผลลัพธ์

ไม่ควรใช้ `ToListAsync()` ในทุกสถานการณ์ ให้เลือกเมธอดตามข้อมูลที่ต้องการ

| ต้องการ | Method | ผลลัพธ์ |
|---|---|---|
| หลายรายการ | `ToListAsync()` | `List<T>` |
| ตัวแรกหรือ `null` | `FirstOrDefaultAsync()` | `T?` |
| ตรวจว่ามีหรือไม่ | `AnyAsync()` | `bool` |
| นับจำนวน | `CountAsync()` | `int` |

## FirstOrDefaultAsync()

```csharp
Employee? employee = await db.Employees
    .FirstOrDefaultAsync(item => item.EmployeeCode == "236002");
```

พฤติกรรม:

- ไม่พบ → `null`
- พบหนึ่งรายการขึ้นไป → รายการแรก

จึงต้องรองรับ nullable:

```csharp
if (employee is not null)
{
    Console.WriteLine(employee.FullName);
}
```

สองแบบต่อไปนี้มีความหมายใกล้กัน แต่แบบ predicate ในเมธอดกระชับกว่าเมื่อเงื่อนไขสั้น:

```csharp
await db.Employees
    .Where(item => item.EmployeeCode == employeeCode)
    .FirstOrDefaultAsync();

await db.Employees
    .FirstOrDefaultAsync(item => item.EmployeeCode == employeeCode);
```

## AnyAsync()

ถ้าต้องการเพียง `true` หรือ `false` ไม่ต้องโหลด entity:

```csharp
bool employeeCodeExists = await db.Employees
    .AnyAsync(item => item.EmployeeCode == employeeCode);
```

ชื่อ `employeeCodeExists` สื่อความหมายชัดกว่า `employeeCodeValid` เพราะ query นี้ตรวจการมีอยู่ ไม่ได้ตรวจรูปแบบของ code

## CountAsync()

ถ้าต้องการจำนวน ให้ฐานข้อมูลนับโดยตรง:

```csharp
int activeEmployeeCount = await db.Employees
    .CountAsync(item => item.IsActive);
```

ไม่ควรโหลดทุก entity มาสร้าง List แล้วค่อยนับ:

```csharp
// ทำงานเกินความจำเป็นเมื่อเราต้องการเพียงจำนวน
List<Employee> activeEmployees = await db.Employees
    .Where(item => item.IsActive)
    .ToListAsync();

int count = activeEmployees.Count;
```

## Exercise 11.3

ห้ามใช้ `ToListAsync()` ในสามข้อนี้:

1. ใช้ `FirstOrDefaultAsync()` หา `EmployeeCode = "236002"`
2. ใช้ `AnyAsync()` ตรวจว่ามี `EmployeeCode = "999999"` หรือไม่
3. ใช้ `CountAsync()` นับ Employee ที่ `IsActive == true`

ตัวอย่างผลลัพธ์:

```text
Employee: 236002 | Jirayu Suriwan
Employee 999999 exists: False
Active employees: 3
```

ค่าจริงขึ้นกับข้อมูลในฐานข้อมูล

---

# 11.4 — SingleOrDefaultAsync, SingleAsync และ FindAsync

## FirstOrDefault กับ SingleOrDefault

`FirstOrDefaultAsync()`:

| จำนวนแถว | ผลลัพธ์ |
|---:|---|
| 0 | `null` |
| 1 | entity |
| 2+ | entity ตัวแรก |

`SingleOrDefaultAsync()`:

| จำนวนแถว | ผลลัพธ์ |
|---:|---|
| 0 | `null` |
| 1 | entity |
| 2+ | `InvalidOperationException` |

```csharp
Employee? employee = await db.Employees
    .SingleOrDefaultAsync(item => item.EmployeeCode == employeeCode);
```

ใช้ `SingleOrDefaultAsync()` เมื่อ business rule คาดว่าข้อมูลมีได้ไม่เกินหนึ่งรายการ เช่น `EmployeeCode` ที่ควร unique

อย่างไรก็ตาม เมธอดนี้ไม่ได้สร้าง uniqueness ให้ฐานข้อมูล การป้องกันข้อมูลซ้ำจริงควรใช้ `UNIQUE` constraint ด้วย

## SingleAsync()

`SingleAsync()` สื่อว่าต้องพบ exactly หนึ่งรายการ:

| จำนวนแถว | ผลลัพธ์ |
|---:|---|
| 0 | `InvalidOperationException` |
| 1 | entity |
| 2+ | `InvalidOperationException` |

## FindAsync()

ใช้ `FindAsync()` เมื่อต้องการค้นด้วย Primary Key:

```csharp
Employee? employee = await db.Employees.FindAsync(1);
```

ไม่ต้องเขียน `item => item.Id == 1` เพราะเมธอดนี้รู้ metadata ของ Primary Key อยู่แล้ว

Flow สำคัญ:

```text
FindAsync(id)
   ↓
มี entity key นี้ใน Change Tracker หรือไม่?
   ├── มี    → คืน object ที่กำลัง track
   └── ไม่มี → query ฐานข้อมูล
```

เทียบกับ query ปกติ:

```csharp
await db.Employees.FindAsync(1);

await db.Employees
    .FirstOrDefaultAsync(item => item.Id == 1);
```

ทั้งสองแบบหา `Id = 1` ได้ แต่ `FindAsync()` สื่อชัดว่าค้นด้วย Primary Key และตรวจ tracked entity ก่อน

`FindAsync("260129")` ไม่ได้หมายถึงค้น `EmployeeCode` เพราะ `EmployeeCode` ไม่ใช่ Primary Key ใน model นี้

## Exercise 11.4

1. ใช้ `SingleOrDefaultAsync()` หา `EmployeeCode = "260129"`
2. ใช้ `SingleOrDefaultAsync()` หา `EmployeeCode = "999999"` และตรวจ `null`
3. ใช้ `FindAsync(1)` หา Employee ด้วย Primary Key
4. เปรียบเทียบผลเมื่อไม่พบข้อมูลระหว่าง `SingleOrDefaultAsync()` กับ `SingleAsync()`

---

# 11.5 — Change Tracking และ Entity State

## Change Tracker จำ Entity ที่โหลดมา

```csharp
Employee? employeeA = await db.Employees.FindAsync(4);
Employee? employeeB = await db.Employees.FindAsync(4);

Console.WriteLine(ReferenceEquals(employeeA, employeeB));
```

เมื่อใช้ `DbContext` ตัวเดียวกัน ผลสามารถเป็น `True` เพราะครั้งที่สอง `FindAsync()` พบ entity ใน Change Tracker และคืน object reference เดิม

`Console.Clear()` ล้างเฉพาะหน้าจอ ไม่ได้สร้าง `DbContext` ใหม่และไม่ได้ล้าง Change Tracker

## Entity State

| State | ความหมาย | สิ่งที่เกิดเมื่อ Save |
|---|---|---|
| `Detached` | Context ยังไม่ track | ไม่ทำอะไร |
| `Unchanged` | track อยู่ แต่ยังไม่เปลี่ยน | ไม่ทำอะไร |
| `Added` | entity ใหม่ | INSERT |
| `Modified` | property เปลี่ยน | UPDATE |
| `Deleted` | ถูกสั่งลบ | DELETE |

ดู state ได้ด้วย:

```csharp
Console.WriteLine(db.Entry(employee).State);
```

หลัง `FindAsync()` และยังไม่แก้ไข โดยทั่วไปจะได้:

```text
Unchanged
```

## OriginalValue และ CurrentValue

```csharp
employee.FullName = $"{employee.FullName} (Modified in memory)";
db.ChangeTracker.DetectChanges();

var fullNameEntry = db.Entry(employee)
    .Property(item => item.FullName);

Console.WriteLine(fullNameEntry.OriginalValue);
Console.WriteLine(fullNameEntry.CurrentValue);
Console.WriteLine(db.Entry(employee).State);
```

แนวคิด:

```text
โหลด Entity
   ↓
OriginalValue = ค่าจาก Database
   ↓
แก้ C# property
   ↓
CurrentValue = ค่าใหม่
   ↓
DetectChanges()
   ↓
State = Modified
```

Workshop เรียก `DetectChanges()` ให้ชัดเจนก่อนอ่าน state หลังแก้ property ส่วน `SaveChangesAsync()` จะตรวจ changes ให้อัตโนมัติก่อนบันทึก

ถ้าไม่เรียก `SaveChangesAsync()` การเปลี่ยนแปลงจะอยู่เฉพาะใน object และหายไปเมื่อ dispose context

## ระวัง null-forgiving operator

```csharp
db.Entry(employee!).State
```

เครื่องหมาย `!` ปิดคำเตือน nullable ของ compiler เท่านั้น ไม่ได้ป้องกัน `null` ตอน runtime ควรตรวจจริง:

```csharp
Employee? employee = await db.Employees.FindAsync(4);

if (employee is null)
{
    Console.WriteLine("Employee not found");
    return;
}

Console.WriteLine(db.Entry(employee).State);
```

## Exercise 11.5

1. เรียก `FindAsync(4)` สองครั้งใน `DbContext` เดียวกัน
2. ตรวจ `ReferenceEquals()`
3. แสดง state ก่อนแก้ไข ซึ่งควรเป็น `Unchanged`
4. เปลี่ยน `FullName` ใน object
5. เรียก `DetectChanges()` แล้วตรวจ state ซึ่งควรเป็น `Modified`
6. แสดง `OriginalValue` และ `CurrentValue`
7. ห้ามเรียก `SaveChangesAsync()` ใน exercise นี้

---

# 11.6 — INSERT และ SaveChangesAsync

Flow ของ INSERT:

```text
new Employee
   ↓
Detached
   ↓
Add()
   ↓
Added
   ↓
SaveChangesAsync()
   ↓
INSERT
   ↓
Unchanged
```

## สร้าง Entity ใหม่

```csharp
var newEmployee = new Employee
{
    EmployeeCode = "TEST001",
    FullName = "EF Core Test",
    Department = "MIS",
    IsActive = true
};
```

ตอนนี้เป็นเพียง C# object ฐานข้อมูลยังไม่รู้จัก และ context ยังไม่ track

## Add() ยังไม่ INSERT

```csharp
db.Employees.Add(newEmployee);
Console.WriteLine(db.Entry(newEmployee).State); // Added
```

`Add()` ทำให้ context เริ่ม track entity ด้วย state `Added` แต่ยังไม่เขียนฐานข้อมูล

## SaveChangesAsync() จึงเขียนจริง

```csharp
int affectedRows = await db.SaveChangesAsync();
```

EF Core ตรวจ Change Tracker ทั้ง context:

```text
Added     → INSERT
Modified  → UPDATE
Deleted   → DELETE
Unchanged → ไม่สร้างคำสั่งเขียน
```

ดังนั้น `SaveChangesAsync()` ไม่ได้บันทึกเฉพาะ object ล่าสุดที่เพิ่ง `Add()` แต่บันทึกทุก tracked entity ที่มี state รอเขียนใน context นั้น

นี่เป็นเหตุผลที่โปรแกรมปัจจุบันแยกการทดลองเป็นเมธอดและรันทีละหัวข้อ เพื่อไม่ให้การเปลี่ยนแปลงจาก exercise ก่อนหน้าค้างอยู่ใน context เดียวกัน

## Database-generated Id

เมื่อ `Id` เป็น `IDENTITY`:

```text
ก่อน Save: Id = 0
   ↓
SQL Server INSERT และสร้าง Id
   ↓
EF Core รับ generated Id กลับมา
   ↓
หลัง Save: newEmployee.Id = Id ที่สร้างจริง
```

ไม่ต้องกำหนด `Id` เองและไม่ต้อง query entity ใหม่เพื่ออ่าน Id

## ป้องกัน EmployeeCode ซ้ำตอนทดลอง

ถ้า `EmployeeCode` มี `UNIQUE` constraint การรัน INSERT ค่า `TEST001` ซ้ำจะถูก SQL Server ปฏิเสธ

โปรแกรมจึงตรวจด้วย `AnyAsync()` ก่อน:

```csharp
bool employeeCodeExists = await db.Employees
    .AnyAsync(employee => employee.EmployeeCode == "TEST001");

if (employeeCodeExists)
{
    Console.WriteLine("EmployeeCode TEST001 มีอยู่แล้ว");
    return;
}
```

การตรวจนี้ช่วย UX ตอนทดลอง แต่ `UNIQUE` constraint ในฐานข้อมูลยังเป็นตัวป้องกันข้อมูลซ้ำที่แท้จริง

## Exercise 11.6

1. สร้าง `Employee` ด้วย `EmployeeCode = "TEST001"`
2. แสดง state ก่อน `Add()` ซึ่งควรเป็น `Detached`
3. แสดง `Id` ก่อน Save ซึ่งควรเป็น `0`
4. เรียก `Add()`
5. แสดง state ซึ่งควรเป็น `Added`
6. เรียก `SaveChangesAsync()`
7. แสดง generated `Id`
8. แสดง state หลัง Save ซึ่งควรเป็น `Unchanged`
9. รันซ้ำและสังเกตว่าการตรวจ `AnyAsync()` ป้องกันการ INSERT code เดิม

---

# 11.7 — UPDATE ด้วย EF Core

Flow ของ UPDATE:

```text
Find Entity
   ↓
Unchanged
   ↓
แก้ Property
   ↓
Modified
   ↓
SaveChangesAsync()
   ↓
UPDATE Database
   ↓
Unchanged
```

ตัวอย่างพื้นฐาน:

```csharp
Employee? employee = await db.Employees.FindAsync(1);

if (employee is not null)
{
    employee.FullName = "Updated Name";
    employee.Department = "IT";

    await db.SaveChangesAsync();
}
```

Entity ที่ได้จาก `FindAsync()` ถูก track อยู่แล้ว จึงไม่ต้องเรียก:

```csharp
db.Employees.Update(employee);
```

สำหรับ tracked entity เพียงแก้ property แล้วเรียก `SaveChangesAsync()` ก็พอ

## Exercise 11.7

โปรแกรมจะให้ทำตามขั้นตอนนี้:

1. กรอก Primary Key ของ Employee
2. โหลดด้วย `FindAsync()`
3. แสดงข้อมูลเดิม
4. กรอก `FullName` ใหม่
5. ตรวจ state หลังแก้ property
6. ยืนยันด้วย `y` ก่อนบันทึก
7. เรียก `SaveChangesAsync()`
8. ตรวจว่า state กลับเป็น `Unchanged`

ถ้ากด Enter โดยไม่กรอกชื่อ หรือไม่ยืนยันด้วย `y` โปรแกรมจะยกเลิกโดยไม่บันทึก

---

# 11.8 — DELETE ด้วย EF Core

Flow ของ DELETE:

```text
Find Entity
   ↓
Remove()
   ↓
Deleted
   ↓
SaveChangesAsync()
   ↓
DELETE Database
   ↓
Detached
```

ตัวอย่างพื้นฐาน:

```csharp
Employee? employee = await db.Employees.FindAsync(5);

if (employee is not null)
{
    db.Employees.Remove(employee);
    await db.SaveChangesAsync();
}
```

`Remove()` ยังไม่ลบ row ทันที แต่เปลี่ยน entity state เป็น `Deleted` การลบจริงเกิดเมื่อ `SaveChangesAsync()` สำเร็จ

## Exercise 11.8

โปรแกรมจะให้ทำตามขั้นตอนนี้:

1. กรอก Primary Key ของ Employee
2. โหลด entity ด้วย `FindAsync()`
3. แสดงข้อมูลที่จะลบ
4. ยืนยันด้วย `y`
5. เรียก `Remove()` และตรวจ state `Deleted`
6. เรียก `SaveChangesAsync()`
7. ตรวจ state หลัง Save ซึ่งควรเป็น `Detached`

> แนะนำให้ทดลองกับ Employee ที่สร้างจาก 11.6 ไม่ควรทดลองกับข้อมูลจริงที่ต้องเก็บไว้

---

# สรุปภาพรวม

## ฝั่งอ่านข้อมูล

```text
AppDbContext
   ↓
DbSet<Employee>
   ↓
IQueryable<Employee>
   ↓
Where / OrderBy
   ↓
ToListAsync / First / Single / Any / Count
   ↓
SQL Server
   ↓
Employee object(s)
```

## ฝั่งเขียนข้อมูล

```text
Employee
   ↓
Change Tracker
   ↓
Added / Modified / Deleted
   ↓
SaveChangesAsync()
   ↓
INSERT / UPDATE / DELETE
```

## เลือก Query Method อย่างไร

| ความต้องการ | Method |
|---|---|
| หลายรายการ | `ToListAsync()` |
| ตัวแรกหรือ `null` | `FirstOrDefaultAsync()` |
| ได้ไม่เกินหนึ่งรายการ | `SingleOrDefaultAsync()` |
| ต้องได้ exactly หนึ่งรายการ | `SingleAsync()` |
| ตรวจว่ามีหรือไม่ | `AnyAsync()` |
| นับจำนวน | `CountAsync()` |
| ค้นด้วย Primary Key | `FindAsync()` |

## CRUD แบบจำสั้น ๆ

```text
INSERT: new Employee → Add() → SaveChangesAsync()
UPDATE: FindAsync() → แก้ Property → SaveChangesAsync()
DELETE: FindAsync() → Remove() → SaveChangesAsync()
```

สี่เรื่องที่ควรจำจาก Workshop นี้:

1. `DbContext` เป็นตัวกลางหลักระหว่าง C# กับฐานข้อมูล
2. `DbSet<T>` เป็นจุดเริ่ม query และจัดการ entity
3. LINQ บน `IQueryable<T>` ถูก EF Core แปลงเป็น SQL
4. Change Tracker และ `SaveChangesAsync()` เปลี่ยน Entity State เป็น INSERT, UPDATE และ DELETE

## ปัญหาที่พบบ่อย

### เชื่อมต่อ SQL Server ไม่ได้

ตรวจว่า SQL Server Express ทำงานอยู่ และ instance ใน connection string คือ `.\SQLEXPRESS`

### หา Employee ไม่พบ

ข้อมูลตัวอย่างใช้ `Id` และ `EmployeeCode` จาก Workshop 10 หากข้อมูลของคุณต่างออกไป ให้ปรับค่าคงที่ในเมธอดของหัวข้อนั้น

### INSERT แล้วเกิด duplicate key

ตรวจว่ามี `TEST001` อยู่แล้วหรือไม่ และอย่าลบ `UNIQUE` constraint เพียงเพื่อให้ตัวอย่างรันผ่าน

### แก้ property แล้ว state ยังไม่เป็น Modified

เรียก:

```csharp
db.ChangeTracker.DetectChanges();
```

ก่อนอ่าน state เพื่อให้การทดลองเห็นผลชัดเจน ส่วน `SaveChangesAsync()` จะตรวจ changes ให้อัตโนมัติก่อนบันทึก

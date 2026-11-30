# Workshop 10: C# เชื่อมต่อ SQL Server ด้วย ADO.NET

ใน Phase 1 ข้อมูลของเราเคยอยู่ใน `List<Employee>` และ JSON File แต่ระบบจริงมักมีข้อมูลจำนวนมาก มีผู้ใช้หลายคน และต้องค้นหา แก้ไข หรือเชื่อมโยงข้อมูลร่วมกัน

Workshop นี้จึงพา C# Console App เชื่อมต่อ SQL Server เป็นครั้งแรกด้วย ADO.NET

```text
C# Console App
       │
       │ SELECT ...
       ▼
  SQL Server
       │
       │ Rows
       ▼
Employee objects
```

> **ขอบเขตของ Workshop 10**
>
> Workshop นี้ยังไม่มี Web API, ASP.NET Core หรือ EF Core เราจะโฟกัสเฉพาะเส้นทาง `C# ↔ SQL Server` เพื่อให้เห็นกลไกพื้นฐานก่อน

---

## เป้าหมายของ Workshop

เมื่อจบ Workshop นี้ เราจะสามารถ:

- สร้าง Database และ Table บน SQL Server
- เชื่อมต่อ SQL Server ด้วย `SqlConnection`
- ส่งคำสั่ง SQL ด้วย `SqlCommand`
- อ่านผลลัพธ์ด้วย `SqlDataReader`
- แปลงข้อมูลแต่ละ Row เป็น `Employee` object
- จัดการ SQL `NULL` ให้ตรงกับ Nullable Type ใน C#
- แยกโค้ดติดต่อ Database ออกจาก `Program.cs`

Flow หลักที่ต้องเข้าใจคือ:

```text
Program.cs
    ↓
EmployeeDataAccess
    ↓
SqlConnection
    ↓
SqlCommand
    ↓
SqlDataReader
    ↓
Mapping Row → Employee
    ↓
List<Employee>
```

---

## สิ่งที่ต้องมี

- .NET 10 SDK
- SQL Server หรือ SQL Server Express
- SQL Server Management Studio (SSMS) หรือเครื่องมือ SQL อื่น
- ความรู้เรื่อง Class, List, Nullable, Exception และ `async` / `await`

ตรวจสอบ .NET SDK:

```powershell
dotnet --version
```

---

## 1. ADO.NET คืออะไร

ADO.NET คือชุด API ของ .NET สำหรับทำงานกับ Database สำหรับ SQL Server เราจะใช้ Object หลักดังนี้:

| Object | หน้าที่ |
|---|---|
| `SqlConnection` | เชื่อมต่อ SQL Server |
| `SqlCommand` | ส่งคำสั่ง SQL ไปยัง SQL Server |
| `SqlDataReader` | อ่านผลลัพธ์ทีละ Row |
| `SqlParameter` | ส่งค่าเข้า Query อย่างปลอดภัย |

Workshop นี้เริ่มจากสามตัวแรก ส่วน `SqlParameter` จะใช้เมื่อเริ่มเขียน Query ที่รับ Input เช่น:

```sql
WHERE EmployeeCode = @EmployeeCode
```

เปรียบเทียบกับ `HttpClient` จาก Workshop 09B:

```text
Workshop 09B                    Workshop 10
-------------                   -----------
HttpClient                      SqlConnection
    ↓                               ↓
HTTP Request                    SqlCommand
    ↓                               ↓
External API                    SQL Server
    ↓                               ↓
HTTP Response                   SqlDataReader
```

แนวคิดเหมือนเดิม คือ Application ส่ง Request ออกไป รอผลลัพธ์ แล้วนำผลลัพธ์กลับมาใช้งาน

---

## 2. โครงสร้าง Project

```text
phase-02/
└── workshop10_sql_server/
    ├── Data/
    │   └── EmployeeDataAccess.cs
    ├── Models/
    │   └── Employee.cs
    ├── Sql/
    │   ├── 01_create_database.sql
    │   └── 02_seed_data.sql
    ├── Program.cs
    └── workshop10_sql_server.csproj
```

| ส่วน | หน้าที่ |
|---|---|
| `Models/` | เก็บ Class ที่ใช้แทนข้อมูล เช่น `Employee` |
| `Data/` | เก็บโค้ดที่ติดต่อ Database |
| `Sql/` | เก็บ Script สำหรับสร้างและเตรียมข้อมูล |
| `Program.cs` | ควบคุม Flow และแสดงผลของ Console App |

ตอนนี้ยังไม่ต้องมี `Services`, `Repositories`, `DTOs` หรือ `Controllers` เพราะเรากำลังเรียนรู้การเชื่อมต่อ Database โดยตรง

### สร้าง Project

จาก Root ของ Repository:

```powershell
cd phase-02
dotnet new console -n workshop10_sql_server -f net10.0
cd workshop10_sql_server
mkdir Models
mkdir Data
mkdir Sql
```

ติดตั้ง Database Provider สำหรับ SQL Server:

```powershell
dotnet add package Microsoft.Data.SqlClient
dotnet restore
```

Package จะถูกบันทึกใน `.csproj`:

```xml
<ItemGroup>
  <PackageReference Include="Microsoft.Data.SqlClient" Version="..." />
</ItemGroup>
```

> Version ที่ติดตั้งอาจต่างจากตัวอย่าง ไม่จำเป็นต้องแก้ให้เป็นเลขเดียวกัน

---

## 3. สร้าง Database และข้อมูลทดลอง

สร้างไฟล์ `Sql/01_create_database.sql`:

```sql
CREATE DATABASE CSharpWorkshop;
GO

USE CSharpWorkshop;
GO

CREATE TABLE Employees
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeCode VARCHAR(20) NOT NULL UNIQUE,
    FullName NVARCHAR(100) NOT NULL,
    Department NVARCHAR(50) NULL,
    IsActive BIT NOT NULL DEFAULT 1
);
GO
```

เปิดไฟล์ใน SSMS แล้ว Execute จากนั้นสร้างไฟล์ `Sql/02_seed_data.sql`:

```sql
USE CSharpWorkshop;
GO

INSERT INTO Employees
(
    EmployeeCode,
    FullName,
    Department,
    IsActive
)
VALUES
('260129', N'HIGHJUNE DEV', N'MIS', 1),
('236002', N'Jirayu Suriwan', N'MIS', 1),
('250001', N'Tony Developer', N'HR', 1),
('250002', N'John Smith', NULL, 0);
GO
```

ตรวจสอบข้อมูล:

```sql
SELECT
    Id,
    EmployeeCode,
    FullName,
    Department,
    IsActive
FROM Employees
ORDER BY Id;
```

ผลลัพธ์ควรมีลักษณะดังนี้:

```text
Id  EmployeeCode  FullName          Department  IsActive
1   260129        HIGHJUNE DEV      MIS         1
2   236002        Jirayu Suriwan    MIS         1
3   250001        Tony Developer    HR          1
4   250002        John Smith        NULL        0
```

ถึงจุดนี้เรายังไม่ได้ใช้ C# เรากำลังพิสูจน์ก่อนว่า Database และข้อมูลทดลองทำงานถูกต้อง

### SQL Type และ C# Type

| SQL Server | C# |
|---|---|
| `INT` | `int` |
| `VARCHAR` | `string` |
| `NVARCHAR` | `string` |
| `BIT` | `bool` |
| `NULL` | Nullable Type เช่น `string?` |

Column `Department` ยอมให้ไม่มีค่า:

```sql
Department NVARCHAR(50) NULL
```

ดังนั้น Property ที่ตรงกันใน C# ต้องรองรับ `null`

---

## 4. สร้าง Employee Model

สร้างไฟล์ `Models/Employee.cs`:

```csharp
namespace workshop10_sql_server.Models;

public class Employee
{
    public int Id { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string? Department { get; set; }

    public bool IsActive { get; set; }
}
```

ใน Phase 1 เราเป็นคนกำหนดค่าของ Object เอง แต่ Workshop นี้ Database จะเป็นแหล่งข้อมูล:

```text
Database Row
     ↓
Employee Object
```

---

## 5. ทำความเข้าใจ Connection String

ตัวอย่างสำหรับ SQL Server Express:

```csharp
string connectionString =
    @"Server=.\SQLEXPRESS;Database=CSharpWorkshop;Trusted_Connection=True;TrustServerCertificate=True;";
```

| ส่วน | ความหมาย |
|---|---|
| `Server=.\SQLEXPRESS` | SQL Server Instance ที่ต้องการเชื่อมต่อ |
| `Database=CSharpWorkshop` | Database ที่ต้องการใช้ |
| `Trusted_Connection=True` | ใช้ Windows Authentication |
| `TrustServerCertificate=True` | ยอมรับ Certificate สำหรับ Local Development |

ชื่อ Server ของแต่ละเครื่องอาจไม่เหมือนกัน ตัวอย่างที่พบบ่อย:

```text
localhost
.
.\SQLEXPRESS
localhost\SQLEXPRESS
(localdb)\MSSQLLocalDB
```

ให้ใช้ Server Name เดียวกับที่เชื่อมต่อสำเร็จใน SSMS

เครื่องหมาย `@` ทำให้ String เป็น Verbatim String และ Backslash ถูกมองเป็นตัวอักษรธรรมดา:

```csharp
@"Server=.\SQLEXPRESS"
```

ถ้าไม่ใช้ `@` ต้อง Escape Backslash:

```csharp
"Server=.\\SQLEXPRESS"
```

---

## 6. ทดสอบ Connection ก่อน

ก่อนเขียน Query ให้พิสูจน์ก่อนว่า C# เชื่อมต่อ SQL Server ได้จริง:

```csharp
using Microsoft.Data.SqlClient;

string connectionString =
    @"Server=.\SQLEXPRESS;Database=CSharpWorkshop;Trusted_Connection=True;TrustServerCertificate=True;";

try
{
    await using SqlConnection connection =
        new SqlConnection(connectionString);

    await connection.OpenAsync();

    Console.WriteLine("Connected successfully.");
    Console.WriteLine($"Database: {connection.Database}");
}
catch (SqlException ex)
{
    Console.WriteLine("A database error occurred.");
    Console.WriteLine(ex.Message);
}
```

ผลลัพธ์ที่คาดหวัง:

```text
Connected successfully.
Database: CSharpWorkshop
```

การเชื่อมต่อ Database เป็นงาน I/O จึงใช้ `OpenAsync()` และ `await` ส่วน `await using` จะ Dispose Connection ให้อัตโนมัติเมื่อออกจาก Scope แม้เกิด Exception

> ถ้าขั้นตอนนี้ยังไม่ผ่าน อย่าเพิ่งเขียน Data Access เพราะจะทำให้แยกยากว่า Error มาจาก Connection, Query หรือ Mapping

---

## 7. ส่ง Query และอ่าน Result Set

`SqlConnection` มีหน้าที่เชื่อมต่อ ส่วน `SqlCommand` มีหน้าที่ส่ง Query:

```csharp
const string sql = """
    SELECT
        Id,
        EmployeeCode,
        FullName,
        Department,
        IsActive
    FROM Employees
    ORDER BY Id;
    """;

await using SqlCommand command =
    new SqlCommand(sql, connection);
```

หลีกเลี่ยง `SELECT *` ในโค้ดจริง เพราะการระบุชื่อ Column ทำให้ Dependency ชัดเจนและลดผลกระทบเมื่อ Table เปลี่ยน

Execute Query แบบ `SELECT` ด้วย `ExecuteReaderAsync()`:

```csharp
await using SqlDataReader reader =
    await command.ExecuteReaderAsync();
```

`SqlDataReader` เป็น Cursor ที่อ่านข้อมูลทีละ Row:

```text
ExecuteReaderAsync()
        ↓
SqlDataReader
        ↓
ReadAsync() → Row 1
ReadAsync() → Row 2
ReadAsync() → Row 3
ReadAsync() → false
```

จึงต้องใช้ Loop:

```csharp
while (await reader.ReadAsync())
{
    // อ่าน Column ของ Row ปัจจุบัน
}
```

---

## 8. Mapping Row เป็น Employee

SQL Server ส่งกลับมาเป็น Row ไม่ใช่ `Employee` object เราต้องอ่านแต่ละ Column แล้วสร้าง Object เอง

หา Column Ordinal เพียงครั้งเดียวก่อนเข้า Loop:

```csharp
int idOrdinal = reader.GetOrdinal("Id");
int employeeCodeOrdinal = reader.GetOrdinal("EmployeeCode");
int fullNameOrdinal = reader.GetOrdinal("FullName");
int departmentOrdinal = reader.GetOrdinal("Department");
int isActiveOrdinal = reader.GetOrdinal("IsActive");
```

จากนั้น Mapping แต่ละ Row:

```csharp
while (await reader.ReadAsync())
{
    Employee employee = new Employee
    {
        Id = reader.GetInt32(idOrdinal),
        EmployeeCode = reader.GetString(employeeCodeOrdinal),
        FullName = reader.GetString(fullNameOrdinal),
        Department = reader.IsDBNull(departmentOrdinal)
            ? null
            : reader.GetString(departmentOrdinal),
        IsActive = reader.GetBoolean(isActiveOrdinal),
    };

    employees.Add(employee);
}
```

### SQL NULL ต้องเป็น C# null

ค่า `NULL` ใน SQL ไม่ใช่ String ว่าง:

```text
SQL NULL  → ไม่มีค่า
""        → มี String แต่ไม่มีตัวอักษร
```

จึงควร Mapping เป็น `null` แล้วค่อยกำหนดรูปแบบตอนแสดงผล:

```csharp
string department =
    string.IsNullOrWhiteSpace(employee.Department)
        ? "-"
        : employee.Department;
```

---

## 9. สร้าง EmployeeDataAccess

สร้างไฟล์ `Data/EmployeeDataAccess.cs`:

```csharp
using Microsoft.Data.SqlClient;
using workshop10_sql_server.Models;

namespace workshop10_sql_server.Data;

public class EmployeeDataAccess
{
    private readonly string _connectionString;

    public EmployeeDataAccess(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<Employee>> GetAllAsync()
    {
        List<Employee> employees = [];

        const string sql = """
            SELECT
                Id,
                EmployeeCode,
                FullName,
                Department,
                IsActive
            FROM Employees
            ORDER BY Id;
            """;

        await using SqlConnection connection =
            new SqlConnection(_connectionString);

        await connection.OpenAsync();

        await using SqlCommand command =
            new SqlCommand(sql, connection);

        await using SqlDataReader reader =
            await command.ExecuteReaderAsync();

        int idOrdinal = reader.GetOrdinal("Id");
        int employeeCodeOrdinal = reader.GetOrdinal("EmployeeCode");
        int fullNameOrdinal = reader.GetOrdinal("FullName");
        int departmentOrdinal = reader.GetOrdinal("Department");
        int isActiveOrdinal = reader.GetOrdinal("IsActive");

        while (await reader.ReadAsync())
        {
            Employee employee = new Employee
            {
                Id = reader.GetInt32(idOrdinal),
                EmployeeCode = reader.GetString(employeeCodeOrdinal),
                FullName = reader.GetString(fullNameOrdinal),
                Department = reader.IsDBNull(departmentOrdinal)
                    ? null
                    : reader.GetString(departmentOrdinal),
                IsActive = reader.GetBoolean(isActiveOrdinal),
            };

            employees.Add(employee);
        }

        return employees;
    }
}
```

Class รับ Connection String ผ่าน Constructor แทนการ Hard-code:

```text
Program.cs
    │
    │ connectionString
    ▼
EmployeeDataAccess
```

นี่คือ Constructor Injection แบบพื้นฐาน ส่วน `Task<List<Employee>>` หมายถึงงานที่เมื่อทำเสร็จแล้วจะได้ `List<Employee>`

---

## 10. เรียกใช้จาก Program.cs

```csharp
using Microsoft.Data.SqlClient;
using workshop10_sql_server.Data;
using workshop10_sql_server.Models;

string connectionString =
    @"Server=.\SQLEXPRESS;Database=CSharpWorkshop;Trusted_Connection=True;TrustServerCertificate=True;";

EmployeeDataAccess dataAccess = new(connectionString);

try
{
    List<Employee> employees =
        await dataAccess.GetAllAsync();

    Console.WriteLine("Employee List from Database");
    Console.WriteLine(new string('-', 70));

    foreach (Employee employee in employees)
    {
        string department =
            string.IsNullOrWhiteSpace(employee.Department)
                ? "-"
                : employee.Department;

        string status =
            employee.IsActive ? "Active" : "Inactive";

        Console.WriteLine(
            $"{employee.Id} | " +
            $"{employee.EmployeeCode} | " +
            $"{employee.FullName} | " +
            $"{department} | " +
            $"{status}"
        );
    }

    Console.WriteLine(new string('-', 70));
    Console.WriteLine($"Total: {employees.Count}");
}
catch (SqlException ex)
{
    Console.WriteLine("A database error occurred.");
    Console.WriteLine(ex.Message);
}
```

ใช้ข้อความ `A database error occurred.` เพราะ `SqlException` อาจเกิดได้ทั้งตอนเชื่อมต่อ ตอน Execute Query หรือจาก Permission ไม่ได้หมายถึง Connection Error เพียงอย่างเดียว

รันโปรแกรม:

```powershell
dotnet run
```

ผลลัพธ์ควรมีลักษณะดังนี้:

```text
Employee List from Database
----------------------------------------------------------------------
1 | 260129 | HIGHJUNE DEV | MIS | Active
2 | 236002 | Jirayu Suriwan | MIS | Active
3 | 250001 | Tony Developer | HR | Active
4 | 250002 | John Smith | - | Inactive
----------------------------------------------------------------------
Total: 4
```

---

## 11. Checkpoint การทำ Workshop

### Checkpoint A — Database

Query นี้ต้องทำงานและได้ข้อมูล 4 Rows:

```sql
SELECT *
FROM Employees;
```

### Checkpoint B — Connection

`Program.cs` ต้องแสดงผล:

```text
Connected successfully.
Database: CSharpWorkshop
```

### Checkpoint C — อ่าน Employee

`GetAllAsync()` ต้องทำงานตาม Flow:

```text
List → Connection → Command → Reader → while → Mapping → Add → return
```

### Checkpoint D — แสดงผล

ให้ `Program.cs` ใช้ `foreach` แสดง Employee ทุกคนและจำนวนรวมท้ายรายการ

---

## 12. ปัญหาที่พบบ่อย

| อาการ | จุดที่ควรตรวจสอบ |
|---|---|
| `A network-related or instance-specific error` | ตรวจชื่อ Server และตรวจว่า SQL Server Service ทำงานอยู่ |
| `Login failed` | ตรวจ Authentication และสิทธิ์ของ User |
| `Cannot open database` | ตรวจชื่อ `CSharpWorkshop` และสิทธิ์เข้าถึง |
| `Invalid object name 'Employees'` | ตรวจว่า Query ใช้ Database ถูกตัวและ Table ถูกสร้างแล้ว |
| `Invalid column name` | ตรวจชื่อ Column ใน SQL และใน `GetOrdinal()` |
| Error ตอนอ่าน `Department` | ตรวจ `IsDBNull()` ก่อน `GetString()` |
| โปรแกรมได้ 0 Rows | ตรวจว่า Seed Script Execute สำเร็จและ Query ใช้ Database ถูกตัว |

ถ้าเกิด Error ให้แยกตรวจตามลำดับนี้:

```text
Database → Table → Seed Data → Connection → Query → Mapping
```

---

## Code Review Checklist

- [ ] Connection String ชี้ไปยัง Server และ Database ที่ถูกต้อง
- [ ] ใช้ `SqlConnection` และ `OpenAsync()`
- [ ] ใช้ `await using` กับ Connection, Command และ Reader
- [ ] Query ระบุชื่อ Column แทน `SELECT *`
- [ ] ใช้ `ExecuteReaderAsync()` และ `ReadAsync()`
- [ ] เรียก `GetOrdinal()` ก่อนเข้า Loop
- [ ] Mapping SQL Type เป็น C# Type ถูกต้อง
- [ ] Mapping SQL `NULL` เป็น C# `null`
- [ ] แยก Database Logic ไว้ใน `EmployeeDataAccess`
- [ ] Error Message ไม่ตีความ `SqlException` แคบเกินจริง
- [ ] โปรแกรมแสดง Employee ครบ 4 คน

---

## สิ่งสำคัญที่สุดจาก Workshop 10

SQL Server ไม่ได้ส่ง `Employee` object มาให้ C# โดยตรง:

```text
SQL Server
    ↓
Result Set
    ↓
SqlDataReader
    ↓
อ่านแต่ละ Column
    ↓
Manual Mapping
    ↓
Employee
    ↓
List<Employee>
```

เมื่อเข้าใจขั้นตอนนี้แล้ว Workshop 11 จะเห็นประโยชน์ของ EF Core ชัดเจน เพราะ EF Core ช่วยจัดการ Connection, Query และ Mapping ส่วนใหญ่ให้เรา

```text
Workshop 10
SqlConnection → SqlCommand → SqlDataReader → Manual Mapping

Workshop 11
DbContext → DbSet → LINQ → ToListAsync()
```

## Workshop 10 ผ่าน ✅

ตอนนี้เราสามารถเชื่อมต่อ SQL Server อ่านข้อมูล และแปลง Database Row เป็น C# Object ได้แล้ว ขั้นต่อไปคือ **Workshop 11: Entity Framework Core + SQL Server**

# 🗃️ Phase 2 — Workshop 12: EF Core Migrations & Database First

Workshop 11 เราได้เรียนรู้ว่า EF Core ใช้ `DbContext` และ Entity ติดต่อกับฐานข้อมูลอย่างไร ใน Workshop นี้เราจะตอบคำถามต่อว่า:

> เมื่อโครงสร้าง `Employee` ใน C# หรือ Table ใน SQL Server เปลี่ยน เราจะทำให้ทั้งสองฝั่งตรงกันได้อย่างไร?

เราจะทดลอง 2 แนวทางหลักของ EF Core โดยแยกเป็นคนละโปรเจกต์เพื่อให้เห็นทิศทางและหน้าที่ของแต่ละแนวทางอย่างชัดเจน

| แนวทาง | Source of truth | ทิศทาง |
|---|---|---|
| **Migrations / Code First** | C# Model | C# → Database |
| **Database First** | SQL Server | Database → C# |

---

## 🎯 เป้าหมายการเรียนรู้

เมื่อจบ Workshop นี้ คุณจะสามารถ:

- อธิบายหน้าที่ของ Migration และ Model Snapshot ได้
- สร้างและ Apply Migration ด้วย `dotnet ef`
- ตรวจสอบเมธอด `Up()` และ `Down()` ในไฟล์ Migration ได้
- Reverse Engineer ตารางจาก SQL Server เป็น Entity และ `DbContext` ได้
- เลือก Source of truth ที่เหมาะสมให้กับโปรเจกต์ได้

## 🧰 สิ่งที่ต้องมี

- .NET 10 SDK
- SQL Server Express instance ชื่อ `.\SQLEXPRESS`
- SQL Server Management Studio (SSMS)
- Database `CSharpWorkshop` จาก Workshop 10
- EF Core และ EF CLI เวอร์ชัน `10.0.15`

> [!IMPORTANT]
> Workshop นี้ใช้ EF Core `10.0.15` ให้ตรงกับ .NET 10 / EF Core 10 โดย tooling package และ runtime ควรใช้ major version เดียวกัน

---

# ส่วน A — EF Core Migrations (Code First)

## 1. Migration คืออะไร?

สมมติว่าตอนแรก `Employee` มีโครงสร้างดังนี้:

```csharp
public class Employee
{
    public int Id { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
}
```

โครงสร้างในฐานข้อมูลจึงตรงกับ Model:

```text
Employees
├── Id
├── EmployeeCode
└── FullName
```

ต่อมาเราเพิ่ม Property ใหม่ใน C#:

```csharp
public string? Email { get; set; }
```

ตอนนี้สองฝั่งจะไม่ตรงกัน:

```text
C# Employee                 SQL Employees
├── Id                      ├── Id
├── EmployeeCode            ├── EmployeeCode
├── FullName                └── FullName
└── Email  ← ใหม่
```

Migration ทำหน้าที่บันทึกและแปลงความเปลี่ยนแปลงของ Model ไปเป็นคำสั่งสำหรับฐานข้อมูล:

```text
Old Model
    ↓ เปรียบเทียบกับ
New Model
    ↓
Migration
    ↓
ALTER TABLE ...
    ↓
Database ใหม่
```

EF Core เก็บ **Model Snapshot** เพื่อใช้เปรียบเทียบ Model ในแต่ละครั้ง และใช้ตาราง `__EFMigrationsHistory` ในฐานข้อมูลเพื่อจดจำว่า Migration ใดถูก Apply แล้ว

## 2. ใช้ Database ใหม่สำหรับการทดลอง

Database เดิมจาก Workshop 10 คือ `CSharpWorkshop` ซึ่งถูกสร้างด้วย SQL Script ไม่ได้ถูกสร้างผ่าน Migration

หากสั่งคำสั่งต่อไปนี้กับ Database เดิมทันที:

```powershell
dotnet ef migrations add InitialCreate
dotnet ef database update
```

EF Core อาจพยายามสร้างตาราง `Employees` ทั้งที่ตารางมีอยู่แล้ว ดังนั้นส่วน Migration จะใช้ Database ใหม่ชื่อ:

```text
CSharpWorkshopMigration
```

> [!WARNING]
> อย่าใช้ `CSharpWorkshop` สำหรับส่วน A เพราะเราต้องการให้ EF Core เป็นผู้สร้าง Schema ตั้งแต่ต้น

## 3. เตรียมโปรเจกต์

โปรเจกต์ตัวอย่างของส่วนนี้อยู่ใน:

```text
workshop12a_migrations_first/
```

หากต้องการสร้างใหม่จากโฟลเดอร์ `workshop12_migrations` ให้รัน:

```powershell
dotnet new console -n workshop12a_migrations_first -f net10.0
cd workshop12a_migrations_first

dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.15
dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.15
```

ตรวจสอบ EF CLI:

```powershell
dotnet ef --version
```

หากยังไม่มี ให้ติดตั้งด้วยคำสั่ง:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.15
```

หากติดตั้งไว้แล้วและต้องการอัปเดตให้เวอร์ชันตรงกัน:

```powershell
dotnet tool update --global dotnet-ef --version 10.0.15
```

## 4. โครงสร้างโปรเจกต์

```text
workshop12a_migrations_first/
├── Data/
│   └── AppDbContext.cs
├── Models/
│   └── Employee.cs
├── Program.cs
└── workshop12a_migrations_first.csproj
```

ไฟล์ `Models/Employee.cs` ก่อนเพิ่ม Email:

```csharp
namespace workshop12a_migrations_first.Models;

public class Employee
{
    public int Id { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string? Department { get; set; }

    public bool IsActive { get; set; }
}
```

## 5. สร้าง `AppDbContext`

เพื่อไม่ให้ Workshop นี้ต้องเพิ่มเรื่อง Design-Time Factory เราจะกำหนด Connection String ใน `OnConfiguring()` ก่อน:

```csharp
using Microsoft.EntityFrameworkCore;
using workshop12a_migrations_first.Models;

namespace workshop12a_migrations_first.Data;

public class AppDbContext : DbContext
{
    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder
    )
    {
        optionsBuilder.UseSqlServer(
            @"Server=.\SQLEXPRESS;Database=CSharpWorkshopMigration;Trusted_Connection=True;TrustServerCertificate=True;"
        );
    }
}
```

`dotnet ef` ต้องสามารถสร้าง `AppDbContext` ได้ในช่วง Design Time จึงใช้วิธีนี้เพื่อการเรียนรู้ใน Workshop ก่อน

> [!NOTE]
> ใน ASP.NET Core เราจะย้าย Connection String ออกจาก Class และใช้ Configuration กับ Dependency Injection แทน

## 6. สร้าง Migration แรก

รันคำสั่งจากโฟลเดอร์โปรเจกต์:

```powershell
dotnet ef migrations add InitialCreate
```

EF Core จะสร้างโฟลเดอร์และไฟล์ประมาณนี้:

```text
Migrations/
├── 2026xxxxxxxxxx_InitialCreate.cs
├── 2026xxxxxxxxxx_InitialCreate.Designer.cs
└── AppDbContextModelSnapshot.cs
```

รูปแบบคำสั่งสำหรับสร้าง Migration คือ:

```powershell
dotnet ef migrations add <NAME>
```

## 7. ทำความเข้าใจ `Up()` และ `Down()`

เปิดไฟล์ `InitialCreate.cs` จะพบเมธอดสำคัญ 2 เมธอด:

```csharp
protected override void Up(MigrationBuilder migrationBuilder)
{
    // ทำให้ Database เดินหน้า
}

protected override void Down(MigrationBuilder migrationBuilder)
{
    // ย้อน Database กลับ
}
```

| Method | หน้าที่ | ตัวอย่าง |
|---|---|---|
| `Up()` | Apply การเปลี่ยนแปลง | `CREATE TABLE Employees` |
| `Down()` | ย้อนการเปลี่ยนแปลง | `DROP TABLE Employees` |

> [!TIP]
> ในขั้นนี้ยังไม่ต้องแก้ไฟล์ Migration เอง ให้เปิดอ่านและทำความเข้าใจว่า EF Core สร้างอะไรให้บ้าง

## 8. Apply Migration ไปยัง Database

คำสั่ง `migrations add` สร้างเพียงไฟล์ Migration และยังไม่เปลี่ยน SQL Server:

```text
Model
  ↓
Migration File
```

เมื่อตรวจไฟล์แล้ว ให้ Apply Migration ด้วยคำสั่ง:

```powershell
dotnet ef database update
```

Flow การทำงานจะเป็น:

```text
Migration
    ↓
Execute SQL
    ↓
SQL Server
```

เปิด SSMS แล้วควรเห็น:

```text
CSharpWorkshopMigration
├── Employees
└── __EFMigrationsHistory
```

ตาราง `__EFMigrationsHistory` จะบันทึกว่า `InitialCreate` ถูก Apply แล้ว

## 9. ทดลอง Migration ครั้งที่ 2

เพิ่ม Property ต่อไปนี้ใน `Employee`:

```csharp
public string? Email { get; set; }
```

ตอนนี้สถานะคือ:

```text
C# Model                      Database
└── มี Email                  └── ยังไม่มี Email
```

สร้าง Migration ใหม่โดยใช้ชื่อที่สื่อความหมาย:

```powershell
dotnet ef migrations add AddEmployeeEmail
```

อย่าเพิ่งสั่ง `database update` ให้เปิด Migration ที่สร้างขึ้นมาก่อน และตรวจสอบว่า `Up()` เพิ่ม Column `Email` ในตาราง `Employees`

เมื่อตรวจสอบเรียบร้อยแล้วจึงรัน:

```powershell
dotnet ef database update
```

จากนั้นตรวจใน SSMS ว่า Column ถูกเพิ่มจริง:

```text
Employees
└── Email
```

### Flow สำคัญของ Migrations

```text
แก้ C# Model
      ↓
dotnet ef migrations add
      ↓
ตรวจไฟล์ Migration
      ↓
dotnet ef database update
      ↓
Database เปลี่ยน
```

> [!CAUTION]
> ควรตรวจ Generated Migration ก่อน Apply โดยเฉพาะ Production เพราะ EF Core อาจตีความไม่ตรงเจตนาในบางกรณี เช่น การ Rename Column อาจถูกสร้างเป็น Drop/Add ซึ่งเสี่ยงทำให้ข้อมูลสูญหาย

---

# ส่วน B — Database First

คราวนี้เราจะกลับทิศทางทั้งหมด:

```text
Database → C#
```

Microsoft เรียกกระบวนการนี้ว่า **Reverse Engineering** หรือ **Scaffolding** เครื่องมือจะอ่าน Table, Column, Key, Foreign Key และ Index แล้วสร้าง Entity กับ `DbContext` ให้

แนวทางนี้เหมาะกับสถานการณ์ เช่น:

```text
บริษัทมี SQL Server อยู่แล้ว
        ↓
มี Tables ใช้งานมาหลายปี
        ↓
เริ่มสร้าง ASP.NET Core โปรเจกต์ใหม่
        ↓
ต้องการสร้าง Models จาก Database เดิม
```

## 10. เตรียมโปรเจกต์ Database First

โปรเจกต์ตัวอย่างของส่วนนี้อยู่ใน:

```text
workshop12b_database_first/
```

หากต้องการสร้างใหม่จากโฟลเดอร์ `workshop12_migrations` ให้รัน:

```powershell
dotnet new console -n workshop12b_database_first -f net10.0
cd workshop12b_database_first

dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.15
dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.15
```

ส่วนนี้จะใช้ Database เดิมจาก Workshop 10:

```text
CSharpWorkshop
```

## 11. สร้าง Model จาก Database

รันคำสั่งต่อไปนี้ในโฟลเดอร์โปรเจกต์:

```powershell
dotnet ef dbcontext scaffold "Server=.\SQLEXPRESS;Database=CSharpWorkshop;Trusted_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer --context AppDbContext --context-dir Data --output-dir Models --table Employees --no-onconfiguring
```

### ความหมายของแต่ละส่วน

| ส่วนของคำสั่ง | ความหมาย |
|---|---|
| `dbcontext scaffold` | Reverse Engineer Database |
| Connection String | ระบุฐานข้อมูลต้นทาง |
| `Microsoft.EntityFrameworkCore.SqlServer` | Database Provider |
| `--context AppDbContext` | ชื่อ `DbContext` |
| `--context-dir Data` | สร้าง Context ในโฟลเดอร์ `Data/` |
| `--output-dir Models` | สร้าง Entity ในโฟลเดอร์ `Models/` |
| `--table Employees` | Scaffold เฉพาะตาราง `Employees` |
| `--no-onconfiguring` | ไม่ฝัง Connection String ใน Generated `DbContext` |

หลังรันคำสั่งควรได้โครงสร้างประมาณนี้:

```text
workshop12b_database_first/
├── Data/
│   └── AppDbContext.cs
├── Models/
│   └── Employee.cs
├── Program.cs
└── workshop12b_database_first.csproj
```

ครั้งนี้เราไม่ได้เขียน `Employee.cs` เอง เพราะ EF Core อ่าน Schema แล้วสร้างไฟล์ให้:

```text
SQL Employees
      ↓
Columns / Types / Nullable / Key
      ↓
Employee.cs
```

นี่คือหัวใจของ **Database First**

---

# 🧠 สิ่งที่ต้องจำ

| | Migrations / Code First | Database First |
|---|---|---|
| **Source of truth** | C# Model | Database |
| **ทิศทาง** | C# → Database | Database → C# |
| **เครื่องมือหลัก** | `migrations add`, `database update` | `dbcontext scaffold` |
| **ผลลัพธ์** | Migration และ Database Schema | `DbContext` และ Entity |
| **เหมาะกับ** | โปรเจกต์ที่ควบคุม Model ด้วย Code | ระบบที่มี Database เดิมอยู่แล้ว |

```text
MIGRATIONS / CODE FIRST              DATABASE FIRST

C# Entity                            SQL Server
    ↓                                    ↓
Migration                            Scaffold
    ↓                                    ↓
SQL Server                           DbContext + Entity

Source of truth = C#                 Source of truth = Database
```

> [!WARNING]
> อย่าสลับใช้ Migration และ Scaffold ทับกันไปมาโดยไม่มีข้อตกลง เพราะสุดท้ายจะไม่ชัดเจนว่าฝั่งใดเป็นเจ้าของ Schema

---

# ✅ งานที่ให้ทำ

## A. Migrations

- [ ] สร้าง `InitialCreate`
- [ ] รัน `dotnet ef database update`
- [ ] เพิ่ม Property `Email` ใน `Employee`
- [ ] สร้าง `AddEmployeeEmail`
- [ ] ตรวจ `Up()` และ `Down()`
- [ ] รัน `dotnet ef database update` อีกครั้ง
- [ ] ตรวจว่า Column `Email` ถูกเพิ่มใน SSMS

## B. Database First

- [ ] ใช้ Database `CSharpWorkshop` เดิม
- [ ] รัน `dotnet ef dbcontext scaffold`
- [ ] ตรวจ `Models/Employee.cs`
- [ ] ตรวจ `Data/AppDbContext.cs`

## 📦 สิ่งที่ต้องส่ง

ส่งไฟล์หรือ Code ทั้งหมด 4 รายการ:

1. `Employee.cs` ฝั่ง Migrations หลังเพิ่ม `Email`
2. Migration `AddEmployeeEmail` เฉพาะส่วน `Up()` และ `Down()`
3. `Employee.cs` ที่ Database First Generate ให้
4. `AppDbContext.cs` ที่ Database First Generate ให้

เราจะเปรียบเทียบสิ่งที่เขียนเองแบบ Code First กับสิ่งที่ EF Core Reverse Engineer จาก SQL Server ว่าแตกต่างกันตรงไหน

เมื่อจบ Workshop 12 แล้ว Workshop 13 จะออกจาก Console App และเริ่มสร้าง **ASP.NET Core Minimal API** 🎉

---

## 📚 เอกสารอ้างอิง

- [Migrations Overview — Microsoft Learn](https://learn.microsoft.com/ef/core/managing-schemas/migrations/)
- [Applying Migrations — Microsoft Learn](https://learn.microsoft.com/ef/core/managing-schemas/migrations/applying)
- [Reverse Engineering (Scaffolding) — Microsoft Learn](https://learn.microsoft.com/ef/core/managing-schemas/scaffolding/)
- [EF Core Command-line Tools — Microsoft Learn](https://learn.microsoft.com/ef/core/cli/dotnet)

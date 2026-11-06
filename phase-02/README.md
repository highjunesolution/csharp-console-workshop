# Phase 2: Database & ASP.NET Core Web API

Phase 1 ปูพื้นฐาน C# ที่จำเป็นไว้แล้ว ไม่ว่าจะเป็น Class, `List<T>`, Interface, Dependency Injection, LINQ, Exception, Nullable และ `async` / `await`

ใน Phase 2 เราจะนำความรู้เหล่านั้นมาใช้กับระบบที่ใกล้เคียงงานจริงมากขึ้น ข้อมูลจะไม่ได้อยู่แค่ใน Memory, JSON File หรือ External API แต่จะถูกจัดเก็บและอ่านจาก SQL Server

```text
Phase 1
C# Fundamentals
      ↓
Phase 2A
SQL Server + EF Core
      ↓
Phase 2B
ASP.NET Core Web API
      ↓
Phase 3
Production + MVC + Deployment
```

> **สถานะปัจจุบัน**
>
> กำลังเรียน **Workshop 10 — C# เชื่อมต่อ SQL Server ด้วย ADO.NET**

---

## เป้าหมายของ Phase 2

เมื่อจบ Phase นี้ เราจะสามารถ:

- เชื่อม C# กับ SQL Server
- เข้าใจการทำงานของ ADO.NET
- ใช้ Entity Framework Core จัดการข้อมูล
- สร้างและใช้งาน Database Migration
- พัฒนา ASP.NET Core Minimal API
- พัฒนา Controller-based Web API
- ออกแบบ DTO และ CRUD Endpoint
- นำพื้นฐานทั้งหมดไปต่อยอดเป็นระบบ Employee Transport Management

---

## Roadmap ทั้งหมด

| Phase | Workshop | Technology | สถานะ |
|---|---:|---|---|
| Phase 1 — C# Fundamentals | 01–09B | Console App, OOP, LINQ, JSON, Async, HttpClient | ✅ เรียนแล้ว |
| Phase 2A — Database | 10–12 | Console App, SQL Server, ADO.NET, EF Core | 🚧 กำลังเรียน Workshop 10 |
| Phase 2B — Web API | 13–18 | Minimal API, Controller, DTO, CRUD | ⏳ ลำดับถัดไป |
| Phase 3A — Production Backend | 19–25 | Authentication, JWT, Logging, Testing | ⏳ วางแผนไว้ |
| Phase 3B — ASP.NET Core MVC | 26–27 | Razor Views, Bootstrap, Fetch API | ⏳ วางแผนไว้ |
| Phase 3C — Deployment | 28–30 | IIS, Configuration, Final Review | ⏳ วางแผนไว้ |

---

## Phase 2A — Database

Workshop 10–12 ยังใช้ Console App เพื่อให้เราเรียนรู้เรื่อง Database โดยไม่ต้องรับภาระของ HTTP และ Web Framework พร้อมกัน

### Workshop 10 — ADO.NET + SQL Server

เรียนรู้สิ่งที่เกิดขึ้นเบื้องหลังเมื่อ C# ติดต่อ Database:

```text
C# Console App
      ↓
SqlConnection
      ↓
SqlCommand
      ↓
SQL Server
      ↓
SqlDataReader
      ↓
Manual Mapping
      ↓
List<Employee>
```

ตัวอย่าง:

```csharp
List<Employee> employees =
    await dataAccess.GetAllAsync();
```

เริ่ม Workshop ได้ที่ [Workshop 10: SQL Server](./workshop10_sql_server/README.md)

### Workshop 11 — Entity Framework Core

นำสิ่งที่ทำด้วย ADO.NET มาเปรียบเทียบกับ EF Core:

```csharp
List<Employee> employees =
    await dbContext.Employees.ToListAsync();
```

EF Core จะช่วยลดงานหลายส่วน เช่น:

- จัดการ Connection
- สร้าง SQL Query
- Execute Query
- Mapping Row เป็น Object
- ติดตามการเปลี่ยนแปลงของ Entity

### Workshop 12 — Migrations และ CRUD

เรียนรู้การจัดการโครงสร้าง Database จาก Code:

```text
Entity Model
     ↓
Migration
     ↓
SQL Server Schema
```

จากนั้นฝึก Create, Read, Update และ Delete ผ่าน EF Core ให้ครบวงจร

---

## Phase 2B — ASP.NET Core Web API

เมื่อพื้นฐาน Database พร้อมแล้ว เราจะนำ Logic เดิมไปเปิดให้ Client เรียกผ่าน HTTP

### Workshop 13 — Minimal API

```csharp
app.MapGet("/api/employees", async (AppDbContext db) =>
{
    return await db.Employees.ToListAsync();
});
```

Flow จะเปลี่ยนเป็น:

```text
Client
  ↓ HTTP GET
Minimal API
  ↓
EF Core
  ↓
SQL Server
  ↓
JSON Response
```

### Workshop 14 — Controller API

```csharp
[HttpGet]
public async Task<IActionResult> GetEmployees()
{
    List<Employee> employees =
        await _context.Employees.ToListAsync();

    return Ok(employees);
}
```

### Workshop 15–18 — DTO และ CRUD

ขยาย API ให้รองรับ:

- Request และ Response DTO
- Validation
- `GET`, `POST`, `PUT` และ `DELETE`
- Status Code ที่เหมาะสม
- Service Layer และการแยก Responsibility

---

## ทำไมยังใช้ Console App ใน Workshop 10–12

การแยกเรียน Database ก่อน Web Framework ช่วยให้เห็นว่าแต่ละปัญหาเกิดจากส่วนใด

ถ้าเริ่ม Database และ Web API พร้อมกัน เราต้องรับมือหลายเรื่องในเวลาเดียวกัน:

```text
Routing
Model Binding
HTTP Status Code
Dependency Injection
Database Connection
SQL Query
Entity Mapping
```

แต่เมื่อเริ่มจาก Console App เราจะโฟกัสได้เฉพาะ:

```text
C# ↔ Database
```

พอถึง Workshop 13 เราจึงเพิ่มเฉพาะชั้น HTTP เข้าไป โดยไม่ต้องเรียน Database ใหม่ทั้งหมด

---

## ความรู้เดิมไม่ได้ถูกทิ้ง

แต่ละ Workshop เป็นการเพิ่มความสามารถบนพื้นฐานเดิม:

```text
Phase 1
Class + List + LINQ + Exception + Async
                    ↓
Workshop 10
ADO.NET + SQL Server
                    ↓
Workshop 11–12
EF Core + Migrations + CRUD
                    ↓
Workshop 13–18
ASP.NET Core Web API
                    ↓
Workshop 19–30
Production + MVC + Deployment
```

ตัวอย่างการต่อยอด:

| ความรู้จาก Phase 1 | การใช้งานใน Phase 2 |
|---|---|
| Class | Entity และ DTO |
| `List<T>` | รายการข้อมูลจาก Database |
| Interface | Service และ Repository Contract |
| Dependency Injection | Inject Service และ `DbContext` |
| LINQ | Query ผ่าน EF Core |
| Exception | จัดการ Database และ API Error |
| Nullable | รองรับ SQL `NULL` |
| `async` / `await` | Database และ HTTP I/O |

---

## โครงสร้าง Repository ตาม Roadmap

```text
csharp-console-workshop/
├── workshop01_.../
├── ...
├── workshop09b_.../
│
├── phase-02/
│   ├── workshop10_sql_server/       ← Console + ADO.NET
│   ├── workshop11_efcore/           ← Console + EF Core
│   ├── workshop12_migrations/       ← Console + Migrations
│   ├── workshop13_minimal_api/      ← ASP.NET Core Web API
│   └── ...
│
└── phase-03/
    ├── workshop19_authentication/
    ├── ...
    └── workshop30_final_review/
```

> ชื่อ Folder เป็นแนวทางการจัดระเบียบเบื้องต้น เมื่อเริ่มพัฒนา API แบบต่อเนื่อง เราอาจใช้ Project เดียวแล้วเพิ่มความสามารถในแต่ละ Workshop เพื่อให้ใกล้เคียงการทำงานจริง

---

## Project หลัก: Employee Transport Management

ทุกหัวข้อจะค่อย ๆ ถูกนำมาประกอบเป็นระบบเดียวกัน:

```text
Employees
    ↓
Database
    ↓
Business Logic
    ↓
Web API
    ↓
Authentication
    ↓
MVC / Frontend
    ↓
Deploy บน IIS
```

เป้าหมายไม่ได้มีเพียงการจำ Syntax แต่คือการเข้าใจว่าแต่ละ Layer มีหน้าที่อะไร และเชื่อมต่อกันอย่างไร

---

## ขั้นตอนถัดไป

ตอนนี้ให้เริ่มจาก [Workshop 10: C# เชื่อมต่อ SQL Server ด้วย ADO.NET](./workshop10_sql_server/README.md)

หลังจบ Workshop 10 เราจะเปรียบเทียบ Manual Mapping กับ EF Core ใน Workshop 11 เพื่อให้เห็นชัดว่า Framework ช่วยลดงานส่วนใด และเหตุใดระบบจริงจึงนิยมใช้ `DbContext`, `DbSet`, LINQ และ `ToListAsync()`

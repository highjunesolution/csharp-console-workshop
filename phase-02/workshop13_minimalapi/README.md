# 🌐 Phase 2 — Workshop 13: ASP.NET Core Minimal API

Workshop 13 คือจุดเปลี่ยนจาก Console Application ไปสู่ Web Application ที่ทำงานเป็น Server และรอรับ HTTP Request

```text
Console App (Workshop 01–12)       Web App (Workshop 13 เป็นต้นไป)

dotnet run                         dotnet run
    ↓                                  ↓
Program.cs                         ASP.NET Core Server
    ↓                                  ↓
ทำงาน                             รอ Request...
    ↓                                  ↓
จบ                                Endpoint → EF Core → SQL Server
                                       ↓
                                  JSON Response
```

Minimal API ใช้ `WebApplicationBuilder`, `WebApplication` และเมธอดอย่าง `MapGet()` เพื่อสร้าง HTTP Endpoint โดยยังไม่จำเป็นต้องมี Controller

---

## 🎯 เป้าหมายการเรียนรู้

Workshop นี้เน้น 5 เรื่องหลัก:

1. ASP.NET Core Web Application ทำงานอย่างไร
2. `builder` และ `app` มีหน้าที่ต่างกันอย่างไร
3. Endpoint, Route และ HTTP Method คืออะไร
4. Minimal API รับ Service จาก Dependency Injection อย่างไร
5. GET API อ่านข้อมูล Employee จาก SQL Server และคืน JSON อย่างไร

> [!NOTE]
> Workshop นี้ยังไม่ทำ CRUD เต็มรูปแบบ เราจะเน้นการอ่านข้อมูลด้วย GET ก่อน

| Workshop | เนื้อหา |
|---|---|
| 13 | Minimal API |
| 14 | Controller API |
| 15 | DTO + Validation |
| 17 | CRUD เต็มรูปแบบ |

## 🧰 สิ่งที่ต้องมี

- .NET 10 SDK
- SQL Server Express instance ชื่อ `.\SQLEXPRESS`
- Database `CSharpWorkshop` และตาราง `Employees` จาก Workshop 10
- EF Core SQL Server เวอร์ชัน `10.0.15`
- Browser หรือโปรแกรมทดสอบ HTTP Request

---

## 1. ภาพรวมการทำงาน

Endpoint ที่เราจะสร้างมี Flow ดังนี้:

```text
Browser / Client
      ↓  GET /api/employees
ASP.NET Core Minimal API
      ↓  AppDbContext
EF Core
      ↓
SQL Server
      ↓
List<Employee>
      ↓
JSON Response
      ↓
Browser / Client
```

สิ่งใหม่ใน Workshop นี้คือ Web Server, HTTP, Endpoint, Routing และ Request/Response ส่วน C#, LINQ, Dependency Injection และ EF Core เป็นความรู้เดิมที่นำกลับมาใช้ร่วมกัน

## 2. สร้างโปรเจกต์

จากโฟลเดอร์ `phase-02` รัน:

```powershell
dotnet new web -n workshop13_minimalapi -f net10.0
cd workshop13_minimalapi
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.15
```

โครงสร้างโปรเจกต์:

```text
workshop13_minimalapi/
├── Data/
│   └── AppDbContext.cs
├── Models/
│   └── Employee.cs
├── Properties/
│   └── launchSettings.json
├── appsettings.Development.json
├── appsettings.json
├── Program.cs
└── workshop13_minimalapi.csproj
```

ใน Workshop นี้ยังไม่ต้องมีโฟลเดอร์ต่อไปนี้:

```text
Controllers/
DTOs/
Repositories/
Services/
```

## 3. หัวใจของ `Program.cs`

โปรเจกต์ Empty Web เริ่มต้นด้วยแนวคิดเพียงไม่กี่บรรทัด:

```csharp
var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();
```

Flow สำคัญคือ:

```text
CreateBuilder()
      ↓
Register Services / Configuration
      ↓
Build()
      ↓
Map Endpoints / Configure Pipeline
      ↓
Run()
```

---

## 4. `builder` คืออะไร?

```csharp
var builder = WebApplication.CreateBuilder(args);
```

`builder` ใช้สำหรับเตรียม Application ก่อนเปิด Server:

```text
builder
├── Configuration
├── Services / DI
├── Logging
├── Environment
└── Web Server configuration
```

ตัวอย่างที่ใช้ใน Workshop นี้:

```csharp
builder.Services.AddDbContext<AppDbContext>(...);
```

คำสั่งนี้ลงทะเบียน `AppDbContext` ให้ DI Container รู้จัก

## 5. `builder.Services` คืออะไร?

`builder.Services` คือชุด Service ที่เราลงทะเบียนไว้ใน Dependency Injection Container

```text
ลงทะเบียน AppDbContext
        ↓
DI Container รู้จัก AppDbContext
        ↓
Endpoint ต้องการ AppDbContext
        ↓
DI Container สร้างและส่งให้
```

Minimal API สามารถรับ Service ที่ลงทะเบียนแล้วผ่าน Parameter ของ Route Handler ได้โดยตรง โดยไม่ต้องเขียน `[FromServices]`

## 6. `builder.Build()` คืออะไร?

หลังจากกำหนด Configuration และลงทะเบียน Service แล้ว ให้สร้าง `WebApplication`:

```csharp
var app = builder.Build();
```

```text
builder
   ↓  ตั้งค่าทุกอย่าง
Build()
   ↓
WebApplication
   ↓
app
```

จากจุดนี้ `app` พร้อมสำหรับกำหนด Middleware, Routing และ Endpoint

## 7. `app.Run()` คืออะไร?

Console App ทำงานแล้วจบ แต่ Web App ต้องเปิด Server และรอ Request ต่อไป:

```csharp
app.Run();
```

```text
Server started
      ↓
Listening...
      ↓
รับ Request
      ↓
ส่ง Response
      ↓
กลับไปรอ Request ถัดไป
```

## 8. Endpoint คืออะไร?

ตัวอย่าง Endpoint แรก:

```csharp
app.MapGet("/", () => "Hello World!");
```

| ส่วน | ความหมาย |
|---|---|
| `MapGet` | รับ HTTP Method แบบ GET |
| `"/"` | Route หรือ URL Path |
| `() => "Hello World!"` | Route Handler |

อ่านได้ว่า: **ถ้ามี GET Request มาที่ `/` ให้เรียก Function นี้และตอบข้อความ `Hello World!`**

## 9. HTTP Method เบื้องต้น

| Method | หน้าที่ทั่วไป | ตัวอย่าง Route |
|---|---|---|
| `GET` | อ่านข้อมูล | `GET /api/employees` |
| `POST` | สร้างข้อมูล | `POST /api/employees` |
| `PUT` | แก้ไขข้อมูล | `PUT /api/employees/1` |
| `DELETE` | ลบข้อมูล | `DELETE /api/employees/1` |

Workshop 13 จะเน้นเฉพาะ GET

## 10. ทดสอบ API แรก

ใช้ `Program.cs` แบบสั้นก่อน:

```csharp
var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => "Workshop 13 Minimal API");

app.Run();
```

รันโปรเจกต์:

```powershell
dotnet run
```

โปรเจกต์นี้กำหนด URL สำหรับ Development ไว้ใน `Properties/launchSettings.json`:

```text
http://localhost:5147
https://localhost:7114
```

เปิด Browser ที่:

```text
http://localhost:5147/
```

ควรเห็นข้อความ:

```text
Workshop 13 Minimal API
```

Flow ของ API แรก:

```text
Browser
   ↓  GET /
ASP.NET Core
   ↓
MapGet("/")
   ↓
"Workshop 13 Minimal API"
   ↓
Browser
```

---

## 11. เชื่อม SQL Server เข้ากับ Web App

Workshop 12 เคยเก็บ Connection String ไว้ใน `OnConfiguring()` เพื่อให้เรียน Migration ได้ง่าย แต่ใน ASP.NET Core เราจะใช้:

```text
appsettings.json
        +
Configuration
        +
Dependency Injection
```

วิธีนี้แยก Code ออกจาก Configuration และรองรับการเปลี่ยนค่าตาม Environment ได้สะดวกกว่า

## 12. กำหนด Connection String

เพิ่ม Connection String ใน `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=CSharpWorkshop;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

> [!IMPORTANT]
> JSON ต้องเขียน `.\\SQLEXPRESS` เพราะ Backslash ต้อง Escape ซึ่งต่างจาก C# Verbatim String ที่เขียน `@".\SQLEXPRESS"`

## 13. ทำไมไม่ Hard-code ใน `DbContext`?

แบ่งหน้าที่ให้ชัดเจน:

| ไฟล์ | หน้าที่ |
|---|---|
| `Data/AppDbContext.cs` | กำหนดโครงสร้างและการเข้าถึง Database |
| `appsettings.json` | เก็บ Connection String และ Configuration |
| `Program.cs` | อ่าน Configuration และลงทะเบียน `AppDbContext` |

เมื่อ Deploy ไปยัง Environment อื่น เราสามารถเปลี่ยน Connection String โดยไม่ต้องแก้ Source Code ของ `DbContext`

## 14. สร้าง `Employee`

ไฟล์ `Models/Employee.cs`:

```csharp
namespace workshop13_minimalapi.Models;

public class Employee
{
    public int Id { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string? Department { get; set; }

    public bool IsActive { get; set; }
}
```

## 15. สร้าง `AppDbContext`

ไฟล์ `Data/AppDbContext.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using workshop13_minimalapi.Models;

namespace workshop13_minimalapi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();
}
```

โค้ดส่วนนี้นำความรู้เดิมจาก Workshop 11 กลับมาใช้:

- `DbContext`
- `DbContextOptions`
- `DbSet<Employee>`
- Entity

Web API ไม่ได้มาแทน EF Core แต่ทำให้ EF Core ทำงานอยู่หลัง HTTP Endpoint

## 16. Register `AppDbContext`

เพิ่ม `using` ใน `Program.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using workshop13_minimalapi.Data;
```

อ่าน Connection String และ Register `AppDbContext`:

```csharp
string? connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlServer(connectionString)
);
```

```text
appsettings.json
       ↓
builder.Configuration
       ↓
DefaultConnection
       ↓
AddDbContext<AppDbContext>
       ↓
DI Container
```

## 17. Scoped Lifetime ของ `AppDbContext`

เมื่อ Register `AppDbContext` ด้วย `AddDbContext()`:

```csharp
builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlServer(connectionString)
);
```

`AppDbContext` จะมี Lifetime แบบ **Scoped** โดยค่าเริ่มต้น ใน ASP.NET Core หนึ่ง Scope โดยทั่วไปหมายถึงหนึ่ง HTTP Request

```text
Request A: GET /api/employees
├── สร้าง AppDbContext A
├── Endpoint ใช้ AppDbContext A
└── จบ Request → Dispose AppDbContext A

Request B: GET /api/employees/1
├── สร้าง AppDbContext B
├── Endpoint ใช้ AppDbContext B
└── จบ Request → Dispose AppDbContext B
```

จุดสำคัญคือ:

- Service ภายใน Request เดียวกันสามารถใช้ `AppDbContext` Instance เดียวกันได้
- Request ใหม่จะได้รับ `AppDbContext` Instance ใหม่
- เมื่อ Request จบ DI Container จะ Dispose `AppDbContext` ให้
- ไม่ต้องสร้าง `AppDbContext` ด้วย `new` และไม่ต้อง Dispose เองใน Endpoint
- ไม่ควรเปลี่ยน `AppDbContext` เป็น Singleton เพราะ `DbContext` เก็บ State และไม่ได้ออกแบบมาสำหรับใช้งานพร้อมกันหลาย Thread

```text
HTTP Request
     ↓
สร้าง DI Scope
     ↓
สร้าง AppDbContext
     ↓
Endpoint ทำงาน
     ↓
จบ Request
     ↓
Dispose Scope + AppDbContext
```

> [!IMPORTANT]
> Scoped ไม่ได้หมายความว่าใช้ `AppDbContext` ตัวเดียวตลอดอายุของ Application แต่หมายถึงใช้ร่วมกันได้ภายใน Scope หรือ Request เดียวเท่านั้น

## 18. สองช่วงสำคัญของ `Program.cs`

```csharp
var builder = WebApplication.CreateBuilder(args);

// =================
// REGISTER SERVICES
// =================

builder.Services.AddDbContext<AppDbContext>(...);

var app = builder.Build();

// =========================
// HTTP PIPELINE / ENDPOINTS
// =========================

app.MapGet(...);

app.Run();
```

| ตำแหน่ง | หน้าที่ |
|---|---|
| ก่อน `Build()` | Configure Services และ Dependencies |
| หลัง `Build()` | Configure Application, Pipeline และ Endpoints |

---

## 19. Endpoint ที่ใช้ EF Core

สร้าง Endpoint สำหรับอ่าน Employee ทั้งหมด:

```csharp
app.MapGet(
    "/api/employees",
    async (AppDbContext db) =>
    {
        return await db.Employees.ToListAsync();
    }
);
```

เราไม่ได้เขียน `new AppDbContext(...)` เอง เพราะ ASP.NET Core ดึง Instance จาก DI Container มาให้:

```text
GET /api/employees
       ↓
Minimal API Route Handler
       ↓  ต้องการ AppDbContext
DI Container
       ↓  Inject AppDbContext
EF Core
       ↓
SQL Server
```

นี่คือ Dependency Injection จาก Phase 1 ที่นำมาใช้กับ Framework จริง

## 20. ทำไมจึงได้ JSON Response?

เมื่อ Route Handler คืนค่า:

```csharp
return await db.Employees.ToListAsync();
```

EF Core จะคืน `List<Employee>` และ ASP.NET Core จะ Serialize Object เป็น JSON Response ให้อัตโนมัติ:

```json
[
  {
    "id": 1,
    "employeeCode": "260129",
    "fullName": "High June Dev",
    "department": "MIS",
    "isActive": true
  },
  {
    "id": 2,
    "employeeCode": "236002",
    "fullName": "Jirayu Suriwan",
    "department": "MIS",
    "isActive": true
  }
]
```

เราไม่ต้องเรียก `JsonSerializer.Serialize()` เอง

## 21. เชื่อมกับ React หรือ JavaScript

ตัวอย่าง Client เรียก API:

```javascript
const response = await fetch("/api/employees");
const employees = await response.json();
```

```text
Backend                              Frontend

GET /api/employees                  JSON Response
       ↓                                  ↓
Minimal API                         response.json()
       ↓                                  ↓
EF Core                             JavaScript Array
       ↓
SQL Server
       ↓
List<Employee>
       ↓
JSON
```

## 22. Route Parameter

หากต้องการหา Employee ตาม Id:

```http
GET /api/employees/1
```

กำหนด Route Parameter ด้วย `{id}`:

```csharp
app.MapGet(
    "/api/employees/{id}",
    async (int id, AppDbContext db) =>
    {
        // TODO
    }
);
```

ASP.NET Core จะ Bind ค่าใน Route ให้ตรงกับ Parameter:

```text
GET /api/employees/5
          ↓
        {id}
          ↓
        "5"
          ↓
       int id = 5
```

## 23. HTTP Status Code

หากเรียก `GET /api/employees/999999` แล้วไม่พบข้อมูล เราควรตอบ Status Code ที่สื่อความหมายแทนการคืน `null` เฉย ๆ

| Status Code | ความหมาย |
|---|---|
| `200 OK` | Request สำเร็จ |
| `400 Bad Request` | Request ไม่ถูกต้อง |
| `404 Not Found` | ไม่พบ Resource |
| `500 Internal Server Error` | Server เกิดข้อผิดพลาด |

Minimal API มี Result Helper เช่น:

```csharp
Results.Ok(employee);
Results.NotFound();
```

```text
พบ Employee       → 200 OK + Employee
ไม่พบ Employee    → 404 Not Found
```

---

# ✅ งานที่ให้ทำ

สร้าง GET Endpoint ทั้งหมด 3 รายการ

## Endpoint 1 — หน้าแรก

```http
GET /
```

คืนข้อความ:

```text
Workshop 13 Minimal API
```

## Endpoint 2 — Employee ทั้งหมด

```http
GET /api/employees
```

เงื่อนไข:

- อ่าน Employee ทั้งหมดจาก SQL Server
- เรียงข้อมูลตาม `Id`

คำใบ้:

```csharp
db.Employees
    .OrderBy(...)
    .ToListAsync();
```

## Endpoint 3 — Employee ตาม Id

```http
GET /api/employees/{id}
```

เงื่อนไข:

- ค้นหาด้วย Primary Key
- ถ้าพบ ให้ตอบ `200 OK` พร้อม Employee
- ถ้าไม่พบ ให้ตอบ `404 Not Found`

คำใบ้:

```csharp
FindAsync(...);
Results.Ok(...);
Results.NotFound();
```

## 24. Skeleton ของ `Program.cs`

ตัวอย่างเริ่มต้นโดยยังไม่เฉลย Endpoint 2–3:

```csharp
using Microsoft.EntityFrameworkCore;
using workshop13_minimalapi.Data;

var builder = WebApplication.CreateBuilder(args);

string? connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlServer(connectionString)
);

var app = builder.Build();

app.MapGet(
    "/",
    () => "Workshop 13 Minimal API"
);

// TODO: GET /api/employees

// TODO: GET /api/employees/{id}

app.Run();
```

## 25. Checklist ก่อนส่งงาน

- [ ] `dotnet run` ทำงานโดยไม่มี Error
- [ ] `GET /` คืนข้อความถูกต้อง
- [ ] `GET /api/employees` คืนข้อมูลเรียงตาม `Id`
- [ ] `GET /api/employees/{id}` คืน `200 OK` เมื่อพบข้อมูล
- [ ] `GET /api/employees/{id}` คืน `404 Not Found` เมื่อไม่พบข้อมูล
- [ ] Connection String อยู่ใน `appsettings.json`
- [ ] `AppDbContext` ถูก Register ผ่าน DI
- [ ] Endpoint ใช้ Async EF Core Methods

## 📦 สิ่งที่ต้องส่ง

ส่งไฟล์ทั้งหมด 4 รายการ:

1. `Program.cs`
2. `Data/AppDbContext.cs`
3. `Models/Employee.cs`
4. `appsettings.json`

---

# 🧠 สิ่งที่ต้องจำ

| คำสำคัญ | หน้าที่ |
|---|---|
| `builder` | เตรียม Application, Services และ Configuration |
| `builder.Services` | Register Dependency เข้า DI Container |
| Scoped Lifetime | หนึ่ง `AppDbContext` ต่อหนึ่ง HTTP Request / Scope |
| `builder.Build()` | สร้าง `WebApplication` |
| `app` | Web Application หลัง Build |
| `MapGet()` | กำหนด GET Endpoint |
| `AppDbContext db` | Service ที่ DI Inject เข้า Handler |
| `ToListAsync()` / `FindAsync()` | Query ข้อมูลผ่าน EF Core |
| `Results.Ok()` / `Results.NotFound()` | สร้าง HTTP Response ที่มี Status Code |
| `app.Run()` | เริ่ม Web Server และรอ Request |

```text
Phase 1                         Workshop 11
C# + LINQ + async/await         EF Core + DbContext
Dependency Injection            DbSet + Query
          \                       /
           \                     /
            ↓                   ↓
               Workshop 13
       HTTP + Routing + Minimal API
                    ↓
           GET /api/employees
```

เมื่อ API ทั้ง 3 Endpoint ทำงานแล้ว เราจะปิด Workshop 13 ด้วย HTTP Status Code, Route/Query Parameter และ DI Lifetime ของ `DbContext` ก่อนเข้าสู่ Workshop 14: Controller API 🎉

---

## 📚 เอกสารอ้างอิง

- [Minimal APIs Overview — Microsoft Learn](https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis/overview)
- [Create a Minimal API — Microsoft Learn](https://learn.microsoft.com/aspnet/core/tutorials/min-web-api)
- [Parameter Binding in Minimal APIs — Microsoft Learn](https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis/parameter-binding)
- [Route Handlers in Minimal APIs — Microsoft Learn](https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis/route-handlers)
- [EF Core in ASP.NET Core — Microsoft Learn](https://learn.microsoft.com/ef/core/dbcontext-configuration/)

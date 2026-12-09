# Phase 2 — Database & ASP.NET Core Web API

> นำพื้นฐาน C# จาก Phase 1 มาสร้าง Backend ที่เชื่อมต่อ SQL Server ตั้งแต่ ADO.NET และ EF Core ไปจนถึง Controller API, DTO, Service, Repository, Full CRUD, Search, Sorting และ Pagination

## สถานะปัจจุบัน

| รายการ | สถานะ |
|---|---|
| Workshop ที่มีใน Repository | **10–18** |
| Workshop ล่าสุด | **18 — Search, Sorting & Pagination** |
| สถานะ Phase 2 | **✅ เนื้อหาครบ Workshop 10–18** |
| Workshop 18 Build | **✅ 0 Warning(s), 0 Error(s)** |
| Technology | .NET 10, ASP.NET Core, EF Core 10, SQL Server |

## สารบัญ

- [ภาพรวมเส้นทางการเรียน](#ภาพรวมเส้นทางการเรียน)
- [เป้าหมายของ Phase 2](#เป้าหมายของ-phase-2)
- [สิ่งที่ต้องเตรียม](#สิ่งที่ต้องเตรียม)
- [Workshop ทั้งหมด](#workshop-ทั้งหมด)
- [Phase 2A — Database](#phase-2a--database)
- [Phase 2B — ASP.NET Core Web API](#phase-2b--aspnet-core-web-api)
- [Architecture ที่ค่อย ๆ พัฒนา](#architecture-evolution)
- [ความรู้จาก Phase 1 ถูกนำมาใช้อย่างไร](#ความรู้จาก-phase-1-ถูกนำมาใช้อย่างไร)
- [โครงสร้าง Repository](#โครงสร้าง-repository)
- [แนวทางการเรียน](#แนวทางการเรียน)
- [Project หลัก](#project-หลัก)
- [ขั้นตอนถัดไป](#ขั้นตอนถัดไป)

---

## ภาพรวมเส้นทางการเรียน

Phase 1 ปูพื้นฐาน C# เช่น Class, Collection, Interface, LINQ, Exception, Nullable และ `async` / `await`

Phase 2 นำพื้นฐานเหล่านั้นมาเชื่อมกับ Database และเปิดเป็น Web API ที่ Client สามารถเรียกผ่าน HTTP

```mermaid
flowchart LR
    P1[Phase 1<br/>C# Fundamentals]
    W10[10<br/>ADO.NET]
    W11[11<br/>EF Core]
    W12[12<br/>Migrations]
    W13[13<br/>Minimal API]
    W14[14<br/>Controller API]
    W15[15<br/>DTO & Validation]
    W16[16<br/>Service & Repository]
    W17[17<br/>Full CRUD]
    W18[18<br/>Search, Sort, Pagination]

    P1 --> W10 --> W11 --> W12 --> W13 --> W14 --> W15 --> W16 --> W17 --> W18

    classDef complete fill:#dcfce7,stroke:#16a34a,color:#052e16
    class P1,W10,W11,W12,W13,W14,W15,W16,W17,W18 complete
```

```text
Phase 1
C# Fundamentals
      ↓
Phase 2A
SQL Server + ADO.NET + EF Core
      ↓
Phase 2B
ASP.NET Core Web API
      ↓
Phase 3
Production + MVC + Deployment
```

---

## เป้าหมายของ Phase 2

เมื่อจบ Phase นี้ เราควรสามารถ:

- เชื่อมต่อ C# กับ SQL Server
- อธิบายการทำงานของ `SqlConnection`, `SqlCommand` และ `SqlDataReader`
- ใช้ EF Core เพื่อ Query และบันทึกข้อมูลแบบ Async
- เข้าใจ `DbContext`, `DbSet`, LINQ และ Change Tracking
- จัดการ Database Schema ด้วย Migrations หรือ Database First
- สร้าง ASP.NET Core Minimal API และ Controller-based API
- ออกแบบ Route, Model Binding และ HTTP Response
- แยก Entity ออกจาก Request/Response DTO
- ตรวจสอบข้อมูลด้วย Data Annotations และ `[ApiController]`
- แยก Controller, Service, Repository และ Data Layer
- เลือก DI Service Lifetime ได้เหมาะสม
- สร้าง API แบบ Full CRUD
- ต่อไปสู่ Search, Sorting และ Pagination

---

## สิ่งที่ต้องเตรียม

- .NET 10 SDK
- SQL Server หรือ SQL Server Express
- SQL Server Management Studio (SSMS) หรือ Database client ที่ถนัด
- Editor เช่น Visual Studio, Visual Studio Code หรือ Rider
- พื้นฐานจาก Phase 1 โดยเฉพาะ Class, Interface, LINQ, Nullable และ Async/Await

ตรวจสอบ .NET SDK:

```powershell
dotnet --version
```

แต่ละ Workshop อาจมี package และ Database setup ต่างกัน ควรอ่านหัวข้อ “สิ่งที่ต้องมี” ใน README ของ Workshop นั้นก่อนเริ่ม

---

## Workshop ทั้งหมด

| Workshop | หัวข้อ | สิ่งที่สร้าง | สถานะ |
|---:|---|---|---|
| [10](./workshop10_sql_server/README.md) | ADO.NET + SQL Server | Console App ที่ Query และ Mapping ข้อมูลด้วยตนเอง | ✅ มีเนื้อหา |
| [11](./workshop11_ef_core/README.md) | Entity Framework Core | Console App ที่ใช้ `DbContext`, LINQ และ Change Tracking | ✅ มีเนื้อหา |
| [12](./workshop12_migrations/README.md) | Migrations & Database First | จัดการ Schema ทั้ง Code First และ Reverse Engineering | ✅ มีเนื้อหา |
| [13](./workshop13_minimalapi/README.md) | ASP.NET Core Minimal API | HTTP GET API เชื่อม EF Core | ✅ มีเนื้อหา |
| [14](./workshop14_controller_api/README.md) | Controller API | Controller, Routing, Model Binding และ `ActionResult<T>` | ✅ มีเนื้อหา |
| [15](./workshop15_dto_validation/README.md) | DTO + Validation | Request/Response DTO, POST และ Validation | ✅ มีเนื้อหา |
| [16](./workshop16_service_repository_layer/README.md) | Service + Repository | Layered Architecture และ Service Lifetime | ✅ มีเนื้อหา |
| [17](./workshop17_full_crud/README.md) | Full CRUD | GET, POST, PUT, DELETE และ Result Object | ✅ มีเนื้อหาและ build ผ่าน |
| [18](./workshop18_search_sort_pagination/README.md) | Search, Sorting & Pagination | Query Parameters, `IQueryable`, `Where`, `OrderBy`, `Skip`, `Take` | ✅ มีเนื้อหาและ build ผ่าน |

---

## Phase 2A — Database

Workshop 10–12 ใช้ Console App เพื่อโฟกัสเฉพาะเส้นทาง `C# ↔ Database` ก่อนเพิ่มเรื่อง HTTP และ Web Framework

### Workshop 10 — ADO.NET + SQL Server

เรียนรู้สิ่งที่เกิดขึ้นระดับพื้นฐานเมื่อ C# ติดต่อ Database:

```mermaid
flowchart LR
    App[C# Console App]
    Connection[SqlConnection]
    Command[SqlCommand]
    Database[(SQL Server)]
    Reader[SqlDataReader]
    Mapping[Manual Mapping]
    Employees[List of Employee]

    App --> Connection --> Command --> Database
    Database --> Reader --> Mapping --> Employees
```

หัวข้อหลัก:

- Connection String
- เปิดและปิด Database Connection
- Parameterized Query
- อ่าน Row ด้วย `SqlDataReader`
- Mapping Row เป็น C# Object
- SQL `NULL` กับ Nullable Type
- Async Database I/O

[เริ่ม Workshop 10](./workshop10_sql_server/README.md)

### Workshop 11 — Entity Framework Core

เปรียบเทียบ Manual Data Access กับ ORM:

```csharp
List<Employee> employees =
    await dbContext.Employees.ToListAsync();
```

หัวข้อหลัก:

- `DbContext` และ `DbSet<T>`
- LINQ to SQL และ `IQueryable<T>`
- Deferred Execution
- `FirstOrDefaultAsync`, `AnyAsync`, `CountAsync` และ `FindAsync`
- Change Tracking และ Entity State
- Create, Read, Update และ Delete ผ่าน EF Core

[เริ่ม Workshop 11](./workshop11_ef_core/README.md)

### Workshop 12 — Migrations & Database First

เรียนรู้สองแนวทางจัดการความสัมพันธ์ระหว่าง C# Model และ Database Schema:

| แนวทาง | Source of Truth | ทิศทาง |
|---|---|---|
| Migrations / Code First | C# Model | C# → Database |
| Database First | SQL Server | Database → C# |

```mermaid
flowchart LR
    Model[C# Entity Model] -->|Migration| Schema[(Database Schema)]
    Existing[(Existing Database)] -->|Scaffold / Reverse Engineer| Generated[DbContext + Entity]
```

[เริ่ม Workshop 12](./workshop12_migrations/README.md)

---

## Phase 2B — ASP.NET Core Web API

Workshop 13 เป็นต้นไปนำ Data Access มาเปิดให้ Client เรียกผ่าน HTTP และค่อย ๆ เพิ่มโครงสร้างที่เหมาะกับ Backend ขนาดใหญ่ขึ้น

### Workshop 13 — Minimal API

เปลี่ยนจาก Console App ที่ทำงานแล้วจบ เป็น Web Server ที่รอ Request:

```csharp
app.MapGet("/api/employees", async (AppDbContext db) =>
{
    return await db.Employees.ToListAsync();
});
```

เรียนรู้ `WebApplicationBuilder`, Dependency Injection, Endpoint, Route, HTTP Method และ JSON Response

[เริ่ม Workshop 13](./workshop13_minimalapi/README.md)

### Workshop 14 — Controller API

ย้าย Endpoint ออกจาก `Program.cs` ไปไว้ใน Controller:

```csharp
[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Employee>>> GetAll()
    {
        return Ok(await _db.Employees.ToListAsync());
    }
}
```

เรียนรู้ Attribute Routing, Model Binding, Constructor Injection, HTTP Status Code และ `ActionResult<T>`

[เริ่ม Workshop 14](./workshop14_controller_api/README.md)

### Workshop 15 — DTO + Validation

สร้างขอบเขตระหว่าง Database Model กับ API Contract:

```text
JSON Request
    ↓ Model Binding
CreateEmployeeRequest
    ↓ Validation
Employee Entity
    ↓ EF Core
SQL Server
    ↓ Mapping
EmployeeResponse
    ↓
JSON Response
```

เรียนรู้:

- Request และ Response DTO
- `[Required]` และ `[StringLength]`
- Automatic `400 Bad Request` ด้วย `[ApiController]`
- Duplicate validation
- `201 Created` และ `CreatedAtAction`

[เริ่ม Workshop 15](./workshop15_dto_validation/README.md)

### Workshop 16 — Service + Repository Layer

แยก HTTP, Business Logic และ Data Access ออกจากกัน:

```text
Controller → Service → Repository → AppDbContext → SQL Server
```

เรียนรู้:

- Layer Responsibility
- Interface และ Dependency Inversion
- Constructor Injection
- `Transient`, `Scoped` และ `Singleton`
- เหตุผลที่ Service, Repository และ `DbContext` ใช้ Scoped
- Trade-off ของ Custom Repository

[เริ่ม Workshop 16](./workshop16_service_repository_layer/README.md)

### Workshop 17 — Full CRUD

เพิ่ม `PUT` และ `DELETE` ให้ครบ CRUD:

```http
GET    /api/employees
GET    /api/employees/{id}
POST   /api/employees
PUT    /api/employees/{id}
DELETE /api/employees/{id}
```

เรียนรู้:

- PUT เทียบกับ PATCH
- Update DTO และพฤติกรรมค่าเริ่มต้นของ `bool`
- Duplicate check ด้วย `excludeId`
- Result Object สำหรับหลาย failure cases
- EF Core Change Tracking
- Entity State: `Unchanged`, `Modified`, `Deleted`
- Mapping Application Result เป็น HTTP Response

[เริ่ม Workshop 17](./workshop17_full_crud/README.md)

### Workshop 18 — Search, Sorting & Pagination

เปลี่ยน List Endpoint ให้รองรับ Query String สำหรับหน้า Data Table:

```http
GET /api/employees?search=mis&sortBy=fullName&sortDir=desc&page=2&pageSize=10
```

เรียนรู้:

- Query String และ `[FromQuery]` Model Binding
- Query Request Validation และการจำกัด `pageSize`
- `PagedResult<T>` และ Pagination metadata
- `IQueryable<T>` และ Deferred Execution
- ลำดับ Filter → Count → Sort → Skip → Take
- Stable Ordering ด้วย `ThenBy(e => e.Id)`
- Read-only Query ด้วย `AsNoTracking()`
- Offset Pagination และข้อแตกต่างจาก Keyset Pagination

[เริ่ม Workshop 18](./workshop18_search_sort_pagination/README.md)

---

<a id="architecture-evolution"></a>

## Architecture ที่ค่อย ๆ พัฒนา

แต่ละ Workshop ไม่ได้ทิ้งของเดิม แต่เพิ่ม abstraction เพื่อแก้ปัญหาที่เริ่มซับซ้อนขึ้น

```mermaid
flowchart TB
    A[Workshop 10<br/>Console → ADO.NET → SQL]
    B[Workshop 11–12<br/>Console → EF Core → SQL]
    C[Workshop 13<br/>Minimal API → EF Core → SQL]
    D[Workshop 14–15<br/>Controller → DTO → EF Core → SQL]
    E[Workshop 16–17<br/>Controller → Service → Repository → EF Core → SQL]
    F[Workshop 18<br/>Query Options → IQueryable → Paged Result]

    A -->|ลด Manual Mapping| B
    B -->|เพิ่ม HTTP Layer| C
    C -->|จัดโครงสร้าง Endpoint| D
    D -->|แยก Responsibility| E
    E -->|เพิ่ม Query Composition| F
```

### Architecture ปัจจุบัน

```mermaid
flowchart LR
    Client[Client]
    Controller[EmployeesController]
    RequestDTO[Request DTO / Query Request]
    Service[IEmployeeService<br/>EmployeeService]
    Repository[IEmployeeRepository<br/>EmployeeRepository]
    Context[AppDbContext]
    Database[(SQL Server)]
    ResponseDTO[EmployeeResponse / PagedResult]

    Client -->|HTTP + JSON| Controller
    Controller --> RequestDTO --> Service
    Service --> Repository --> Context --> Database
    Database --> Context --> Repository --> Service
    Service --> ResponseDTO --> Controller
    Controller -->|HTTP Status + JSON| Client

    classDef http fill:#dbeafe,stroke:#2563eb,color:#172554
    classDef application fill:#dcfce7,stroke:#16a34a,color:#052e16
    classDef data fill:#fef3c7,stroke:#d97706,color:#451a03
    class Client,Controller,RequestDTO,ResponseDTO http
    class Service application
    class Repository,Context,Database data
```

### Responsibility ของแต่ละ Layer

| Layer | รับผิดชอบ | ตัวอย่าง |
|---|---|---|
| Controller | HTTP Request/Response | `Ok`, `NotFound`, `CreatedAtAction` |
| Service | Use Case และ Business Logic | Duplicate check flow, Mapping, Result status |
| Repository | Data Access | `AnyAsync`, `FindAsync`, `Add`, `Remove` |
| DbContext | Unit of Work และ Change Tracking | `DbSet`, `SaveChangesAsync` |
| Database | Persistence และ Data Integrity | Table, Constraint, Index |

---

## ความรู้จาก Phase 1 ถูกนำมาใช้อย่างไร

| ความรู้จาก Phase 1 | การใช้งานใน Phase 2 |
|---|---|
| Class / Object | Entity, DTO, Service และ Result Object |
| Encapsulation | ซ่อนรายละเอียดของแต่ละ Layer |
| Interface | Service และ Repository Contract |
| Inheritance | `DbContext`, `ControllerBase` |
| `List<T>` | รายการข้อมูลจาก Database และ API Response |
| LINQ | Query, Filter, Sort และ Projection |
| Nullable | SQL `NULL`, Optional field และ Validation |
| Exception | Database, Configuration และ API errors |
| `async` / `await` | Database และ HTTP I/O |
| Dependency Injection | Inject `DbContext`, Service และ Repository |

```text
Class + Interface + LINQ + Nullable + Async
                    ↓
             Database Access
                    ↓
               Web API
                    ↓
          Layered Architecture
```

---

## โครงสร้าง Repository

โฟลเดอร์ที่มีอยู่จริงใน Phase 2:

```text
phase-02/
├── README.md
├── workshop10_sql_server/
│   └── README.md
├── workshop11_ef_core/
│   └── README.md
├── workshop12_migrations/
│   └── README.md
├── workshop13_minimalapi/
│   └── README.md
├── workshop14_controller_api/
│   └── README.md
├── workshop15_dto_validation/
│   └── README.md
├── workshop16_service_repository_layer/
│   └── README.md
├── workshop17_full_crud/
│   └── README.md
└── workshop18_search_sort_pagination/
    └── README.md
```

แต่ละ Workshop เป็น snapshot ของแนวคิด ณ จุดนั้น จึงสามารถเปรียบเทียบโครงสร้างก่อนและหลังเพิ่ม concept ใหม่ได้โดยตรง

---

## แนวทางการเรียน

แนะนำให้เรียนตามลำดับ เพราะ Workshop หลังใช้ความรู้จาก Workshop ก่อนหน้า

1. อ่านเป้าหมายและ Architecture ก่อนเริ่มเขียนโค้ด
2. รันตัวอย่างเดิมให้ได้ก่อนแก้ไข
3. เขียนโค้ดตาม Workshop ด้วยตัวเอง
4. ทดลองทั้ง success case และ failure case
5. Debug และสังเกตค่าที่เปลี่ยนระหว่าง Layer
6. ตอบคำถามทบทวนท้าย Workshop โดยไม่ดูเฉลย
7. เปรียบเทียบ source code กับ Workshop ก่อนหน้า

### สิ่งที่ควรสังเกตระหว่างเรียน

- SQL หรือ Database I/O เกิดขึ้นเมื่อใด?
- ข้อมูลที่กำลังใช้เป็น Entity หรือ DTO?
- Class นี้รับผิดชอบ HTTP, Business Logic หรือ Data Access?
- Dependency ถูกสร้างด้วย `new` หรือ DI Container?
- Service ใช้ lifetime ใด และเพราะเหตุใด?
- Failure case ถูกสื่อสารข้าม Layer อย่างไร?

---

## Project หลัก

ทุก Workshop ค่อย ๆ ประกอบเป็นพื้นฐานของระบบ **Employee Transport Management**

```text
Employees
    ↓
SQL Server
    ↓
EF Core
    ↓
Repository
    ↓
Business Service
    ↓
Web API
    ↓
Authentication / Authorization
    ↓
MVC / Frontend
    ↓
Deployment
```

เป้าหมายไม่ใช่เพียงจำ Syntax แต่คือเข้าใจว่าแต่ละ Layer มีหน้าที่อะไร ข้อมูลไหลอย่างไร และควรรับมือกับ failure ที่จุดใด

---

## ขั้นตอนถัดไป

หากยังไม่ได้เริ่ม Phase 2 ให้เริ่มจาก [Workshop 10 — ADO.NET + SQL Server](./workshop10_sql_server/README.md)

หากเรียนถึง Workshop 17 แล้ว ให้ต่อด้วย [Workshop 18 — Search, Sorting & Pagination](./workshop18_search_sort_pagination/README.md) ซึ่งต่อยอด Endpoint เป็นรูปแบบ:

```http
GET /api/employees?search=jirayu&sortBy=fullName&page=1&pageSize=10
```

แนวคิดสำคัญของ Workshop 18:

```text
IQueryable
    ↓
Filtering: Where
    ↓
Sorting: OrderBy
    ↓
Total Count
    ↓
Pagination: Skip + Take
    ↓
Paged Response
```

เมื่อเรียน Workshop 18 จบแล้ว ถือว่าครบเนื้อหา Phase 2 จากนั้นสามารถต่อยอด Phase 3 ด้วยหัวข้อ:

- Authentication และ Authorization
- JWT หรือ Cookie Authentication
- Global Exception Handling
- Logging และ Observability
- Automated Testing
- Production Configuration และ Deployment

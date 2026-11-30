# Phase 2 — Workshop 16: Service Layer + Repository Layer

> แยก **HTTP**, **Business Logic** และ **Data Access** ออกจากกัน พร้อมทำความเข้าใจ Dependency Injection และ Service Lifetime ใน ASP.NET Core

## สารบัญ

- [เป้าหมายของ Workshop](#เป้าหมายของ-workshop)
- [ปัญหาที่เรากำลังแก้](#ปัญหาที่เรากำลังแก้)
- [ภาพรวม Architecture](#ภาพรวม-architecture)
- [หน้าที่ของแต่ละ Layer](#หน้าที่ของแต่ละ-layer)
- [โครงสร้างโปรเจกต์](#โครงสร้างโปรเจกต์)
- [Repository Layer](#repository-layer)
- [Service Layer](#service-layer)
- [Controller Layer](#controller-layer)
- [ลงทะเบียน Dependency Injection](#ลงทะเบียน-dependency-injection)
- [Service Lifetime](#service-lifetime)
- [Create Employee ทำงานอย่างไร](#create-employee-ทำงานอย่างไร)
- [Repository จำเป็นเสมอหรือไม่](#repository-จำเป็นเสมอหรือไม่)
- [สรุปและแบบฝึกหัด](#สรุปและแบบฝึกหัด)

---

## เป้าหมายของ Workshop

หลังจบ Workshop นี้ เราควรสามารถ:

- อธิบายหน้าที่ของ Controller, Service, Repository และ `DbContext` ได้
- ย้าย Business Logic ออกจาก Controller ไปไว้ใน Service
- ย้าย EF Core query ออกจาก Controller ไปไว้ใน Repository
- ใช้ Interface และ Constructor Injection เพื่อลดการผูกติดกับ implementation
- ลงทะเบียน dependency ด้วย `AddScoped<TInterface, TImplementation>()`
- แยกความแตกต่างระหว่าง `Transient`, `Scoped` และ `Singleton`
- อธิบายได้ว่าทำไม Service, Repository และ `DbContext` ใน Workshop นี้ควรเป็น Scoped

---

## ปัญหาที่เรากำลังแก้

ใน Workshop ก่อนหน้า `EmployeesController` ทำหลายหน้าที่พร้อมกัน:

```text
EmployeesController
├── รับ HTTP Request
├── ตรวจ EmployeeCode ซ้ำ
├── Query Database
├── Mapping DTO → Entity
├── Add Entity
├── SaveChanges
├── Mapping Entity → DTO
└── เลือก HTTP Response
```

โค้ดยังทำงานได้ แต่ Controller รู้ทั้งเรื่อง HTTP, Business Logic และ EF Core มากเกินไป ทำให้ class ใหญ่ แก้ยาก และทดสอบแต่ละส่วนแยกจากกันยากขึ้น

Workshop นี้จะแยกความรับผิดชอบออกเป็น Layer ที่ชัดเจน

---

## ภาพรวม Architecture

```mermaid
flowchart LR
    Client[Client] -->|HTTP Request| Controller[EmployeesController]
    Controller -->|เรียก Use Case| IService[IEmployeeService]
    IService -. implemented by .-> Service[EmployeeService]
    Service -->|ขอข้อมูล| IRepository[IEmployeeRepository]
    IRepository -. implemented by .-> Repository[EmployeeRepository]
    Repository --> DbContext[AppDbContext]
    DbContext -->|EF Core / SQL| Database[(SQL Server)]
    Database --> DbContext --> Repository --> Service --> Controller
    Controller -->|HTTP Response| Client

    classDef http fill:#dbeafe,stroke:#2563eb,color:#172554
    classDef business fill:#dcfce7,stroke:#16a34a,color:#052e16
    classDef data fill:#fef3c7,stroke:#d97706,color:#451a03
    classDef storage fill:#f3e8ff,stroke:#9333ea,color:#3b0764

    class Client,Controller http
    class IService,Service business
    class IRepository,Repository,DbContext data
    class Database storage
```

Dependency จะไหลจาก Layer ด้านนอกเข้าไปด้านใน:

```text
Controller → Service → Repository → DbContext → Database
```

ข้อมูลผลลัพธ์จะไหลย้อนกลับ:

```text
Database → Entity → Repository → Service → DTO → Controller → HTTP Response
```

---

## หน้าที่ของแต่ละ Layer

| Layer | รับผิดชอบ | รู้จัก | ไม่ควรรับผิดชอบ |
|---|---|---|---|
| Controller | HTTP Request/Response และ status code | `IEmployeeService`, DTO | EF Core query และ Business Logic |
| Service | Use Case, Business Logic และ Mapping | `IEmployeeRepository`, Entity, DTO | `Ok()`, `NotFound()`, SQL |
| Repository | การอ่านและเขียนข้อมูล | `AppDbContext`, Entity, EF Core | HTTP status และกฎทางธุรกิจ |
| DbContext | Change Tracking และติดต่อฐานข้อมูลผ่าน EF Core | `DbSet<Employee>` | การตัดสินใจของ Use Case |

### ตัวอย่างการแบ่งหน้าที่

กรณีสร้าง Employee:

- **Controller** รับ JSON และเลือกว่าจะตอบ `201 Created` หรือ `400 Bad Request`
- **Service** ตรวจว่ารหัสพนักงานซ้ำหรือไม่ สร้าง Entity และ Mapping ผลลัพธ์
- **Repository** ใช้ EF Core ตรวจข้อมูล เพิ่ม Entity และบันทึกการเปลี่ยนแปลง
- **DbContext** ติดตาม Entity และส่งคำสั่งไปยัง SQL Server

> จำสั้น ๆ: **Controller รู้เรื่อง HTTP, Service รู้เรื่อง Use Case, Repository รู้เรื่อง Data Access**

---

## โครงสร้างโปรเจกต์

```text
workshop16_service_repository_layer/
│
├── Controllers/
│   └── EmployeesController.cs
├── Data/
│   └── AppDbContext.cs
├── Dtos/
│   └── Employee/
│       ├── CreateEmployeeRequest.cs
│       └── EmployeeResponse.cs
├── Models/
│   └── Employee.cs
├── Repositories/
│   ├── IEmployeeRepository.cs
│   └── EmployeeRepository.cs
├── Services/
│   ├── IEmployeeService.cs
│   └── EmployeeService.cs
├── Program.cs
└── workshop16_service_repository_layer.csproj
```

สิ่งที่เพิ่มจาก Workshop ก่อนหน้าคือ `Repositories/` และ `Services/`

---

## Repository Layer

Repository ซ่อนรายละเอียดการเข้าถึงข้อมูลจาก Layer อื่น Service จึงไม่ต้องรู้ว่าใช้ `DbSet`, `AnyAsync` หรือ `FindAsync`

### 1. Repository Interface

ไฟล์ `Repositories/IEmployeeRepository.cs`

```csharp
using workshop16_service_repository_layer.Models;

namespace workshop16_service_repository_layer.Repositories;

public interface IEmployeeRepository
{
    Task<List<Employee>> GetAllAsync();
    Task<Employee?> GetByIdAsync(int id);
    Task<bool> ExistsByEmployeeCodeAsync(string employeeCode);
    Task AddAsync(Employee employee);
    Task SaveChangesAsync();
}
```

Interface ระบุเพียงว่า Repository **ทำอะไรได้บ้าง** แต่ไม่ระบุว่าต้องทำอย่างไรหรือใช้ฐานข้อมูลชนิดใด

### 2. Repository Implementation

ไฟล์ `Repositories/EmployeeRepository.cs`

```csharp
using Microsoft.EntityFrameworkCore;
using workshop16_service_repository_layer.Data;
using workshop16_service_repository_layer.Models;

namespace workshop16_service_repository_layer.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _db;

    public EmployeeRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Employee>> GetAllAsync()
    {
        return await _db.Employees
            .OrderBy(e => e.Id)
            .ToListAsync();
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        return await _db.Employees.FindAsync(id);
    }

    public async Task<bool> ExistsByEmployeeCodeAsync(string employeeCode)
    {
        return await _db.Employees
            .AnyAsync(e => e.EmployeeCode == employeeCode);
    }

    public async Task AddAsync(Employee employee)
    {
        await _db.Employees.AddAsync(employee);
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }
}
```

### ทำไมแยก `AddAsync()` กับ `SaveChangesAsync()`?

`AddAsync()` ทำให้ Entity อยู่ในสถานะ `Added` ภายใน Change Tracker แต่ยังไม่ `INSERT` ลงฐานข้อมูล การบันทึกจริงเกิดตอนเรียก `SaveChangesAsync()`

การแยกสองคำสั่งทำให้หนึ่ง Use Case สามารถเปลี่ยนหลาย Entity แล้วบันทึกพร้อมกันได้:

```text
Add Employee
Update Department
Add Audit History
        ↓
SaveChangesAsync ครั้งเดียว
```

แนวคิดนี้สัมพันธ์กับ **Unit of Work** โดย `DbContext` จะติดตามชุดการเปลี่ยนแปลงภายใน scope เดียวกัน

---

## Service Layer

Service ควบคุมลำดับของ Use Case และ Business Logic โดยไม่ติดต่อ EF Core โดยตรง

### 1. Service Interface

ไฟล์ `Services/IEmployeeService.cs`

```csharp
using workshop16_service_repository_layer.Dtos.Employee;

namespace workshop16_service_repository_layer.Services;

public interface IEmployeeService
{
    Task<List<EmployeeResponse>> GetAllAsync();
    Task<EmployeeResponse?> GetByIdAsync(int id);
    Task<EmployeeResponse?> CreateAsync(CreateEmployeeRequest request);
}
```

สังเกตชนิดข้อมูลที่แต่ละ Layer คืนค่า:

| Layer | Return Type | เหตุผล |
|---|---|---|
| Repository | `Employee` / `List<Employee>` | อยู่ใกล้ Data Layer จึงทำงานกับ Entity |
| Service | `EmployeeResponse` | ป้องกัน Entity หลุดออกไปยัง API โดยตรง |
| Controller | `ActionResult<EmployeeResponse>` | เพิ่มความหมายของ HTTP Response |

### 2. Service Implementation

```csharp
public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeService(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }
}
```

Service รับ `IEmployeeRepository` แทน `EmployeeRepository` หรือ `AppDbContext` โดยตรง จึงพึ่งพา contract มากกว่า implementation

ผลที่ได้คือ:

- เปลี่ยน implementation ของ Repository ได้โดยไม่แก้ Service
- ทดสอบ Business Logic ด้วย Fake Repository ได้ง่ายขึ้น
- Service ไม่ต้องรู้รายละเอียดของ EF Core
- ลด coupling ระหว่าง Application Logic และ Data Access

### 3. Business Logic อยู่ตรงไหน?

ตัวอย่าง `CreateAsync()`:

```csharp
public async Task<EmployeeResponse?> CreateAsync(
    CreateEmployeeRequest request)
{
    bool exists = await _employeeRepository
        .ExistsByEmployeeCodeAsync(request.EmployeeCode);

    if (exists)
    {
        return null;
    }

    Employee employee = new()
    {
        EmployeeCode = request.EmployeeCode,
        FullName = request.FullName,
        Department = request.Department,
        IsActive = true
    };

    await _employeeRepository.AddAsync(employee);
    await _employeeRepository.SaveChangesAsync();

    return new EmployeeResponse
    {
        Id = employee.Id,
        EmployeeCode = employee.EmployeeCode,
        FullName = employee.FullName,
        Department = employee.Department,
        IsActive = employee.IsActive
    };
}
```

กฎว่า “ถ้า `EmployeeCode` ซ้ำ ห้ามสร้าง Employee” เป็น Business Logic จึงควรอยู่ใน Service ไม่ใช่ Controller หรือ Repository

> ใน Workshop นี้ใช้ `null` แทนผลลัพธ์ “รหัสซ้ำ” เพื่อให้ตัวอย่างยังเรียบง่าย ในระบบจริงที่มี failure หลายแบบ อาจใช้ `Result<T>`, `ServiceResult<T>` หรือ enum เพื่อบอกสาเหตุให้ชัดเจนกว่าเดิม

---

## Controller Layer

หลังแยก Layer แล้ว Controller จะเหลือเฉพาะงานที่เกี่ยวข้องกับ HTTP

```csharp
[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeesController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EmployeeResponse>> GetById(int id)
    {
        EmployeeResponse? response =
            await _employeeService.GetByIdAsync(id);

        if (response is null)
        {
            return NotFound();
        }

        return Ok(response);
    }
}
```

Controller ยังควรรู้จัก:

- `Ok()` และ HTTP `200`
- `CreatedAtAction()` และ HTTP `201`
- `ValidationProblem()` และ HTTP `400`
- `NotFound()` และ HTTP `404`

Controller ไม่ควรมี `DbSet`, `AnyAsync`, `AddAsync` หรือ `SaveChangesAsync`

---

## ลงทะเบียน Dependency Injection

Interface และ implementation จะยังเชื่อมกันไม่ได้จนกว่าเราจะลงทะเบียนใน DI Container

ไฟล์ `Program.cs`

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
```

อ่านบรรทัดนี้ว่า:

```csharp
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
```

> “เมื่อมี class ขอ `IEmployeeService` ให้ DI Container สร้าง `EmployeeService` โดยใช้ instance เดิมตลอด scope ของ HTTP Request นั้น”

เมื่อ ASP.NET Core สร้าง Controller จะ resolve dependency ต่อกันเป็น object graph:

```mermaid
flowchart TD
    A[EmployeesController ขอ IEmployeeService]
    B[DI สร้าง EmployeeService]
    C[EmployeeService ขอ IEmployeeRepository]
    D[DI สร้าง EmployeeRepository]
    E[EmployeeRepository ขอ AppDbContext]
    F[DI นำ AppDbContext ของ Request นี้มาให้]

    A --> B --> C --> D --> E --> F
```

เราไม่ต้องเขียน `new EmployeeService(...)` เอง เพราะ DI Container รับผิดชอบการสร้าง การส่งต่อ dependency และการ dispose ตาม lifetime ที่ลงทะเบียนไว้

---

## Service Lifetime

**Service Lifetime** คือระยะเวลาที่ instance ซึ่ง DI Container สร้างขึ้นจะถูกนำกลับมาใช้และเก็บไว้ก่อนถูกทำลาย

ASP.NET Core มี lifetime หลัก 3 แบบ:

| Lifetime | Registration | สร้าง instance เมื่อใด | เหมาะกับ |
|---|---|---|---|
| Transient | `AddTransient()` | สร้างใหม่ทุกครั้งที่ถูก resolve | Service ขนาดเล็ก ไม่มี state และราคาถูกในการสร้าง |
| Scoped | `AddScoped()` | หนึ่ง instance ต่อหนึ่ง scope; ใน Web API โดยทั่วไปคือหนึ่ง HTTP Request | Business service, Repository, `DbContext` |
| Singleton | `AddSingleton()` | หนึ่ง instance ตลอดอายุของ Application | Service ที่แชร์ได้ ปลอดภัยต่อหลาย thread และไม่มี request-specific state |

### Scoped ทำงานอย่างไร?

```mermaid
flowchart TB
    subgraph R1[HTTP Request #1 — Scope A]
        C1[EmployeesController]
        S1[EmployeeService A]
        Repo1[EmployeeRepository A]
        D1[AppDbContext A]
        C1 --> S1 --> Repo1 --> D1
        S1Again[ขอ IEmployeeService อีกครั้ง]
        S1Again -. instance เดิม .-> S1
    end

    subgraph R2[HTTP Request #2 — Scope B]
        C2[EmployeesController]
        S2[EmployeeService B]
        Repo2[EmployeeRepository B]
        D2[AppDbContext B]
        C2 --> S2 --> Repo2 --> D2
    end

    R1 ~~~ R2
```

หลักสำคัญของ Scoped:

1. Request #1 ได้ `EmployeeService`, `EmployeeRepository` และ `AppDbContext` ชุดหนึ่ง
2. ถ้า resolve service เดิมซ้ำภายใน Request #1 จะได้ instance เดิม
3. Request #2 จะได้ instance ชุดใหม่
4. เมื่อ Request จบ DI Container จะ dispose scoped services ที่ต้อง dispose รวมถึง `AppDbContext`

> “หนึ่ง instance ต่อ Request” เป็นคำอธิบายที่เหมาะกับ Web API แต่ความหมายทั่วไปที่แม่นกว่าคือ “หนึ่ง instance ต่อ DI scope” เพราะเราสามารถสร้าง scope เองนอก HTTP Request ได้

### ทำไม Workshop นี้ใช้ Scoped?

`AddDbContext<AppDbContext>()` ลงทะเบียน `AppDbContext` เป็น Scoped โดยค่าเริ่มต้น และ `DbContext` ถูกออกแบบให้ทำงานเป็น unit of work ช่วงสั้น ๆ

Dependency chain ใน Workshop นี้จึงมี lifetime ที่สอดคล้องกัน:

```text
EmployeeService       Scoped
        ↓
EmployeeRepository    Scoped
        ↓
AppDbContext          Scoped (ค่าเริ่มต้นของ AddDbContext)
```

ผลคือทุกส่วนใน Request เดียวกันใช้ `AppDbContext` ชุดเดียวกัน สามารถติดตามการเปลี่ยนแปลงและ `SaveChangesAsync()` ภายใน unit of work เดียวกันได้

### เปรียบเทียบ instance ระหว่าง lifetime

สมมติว่า service เดียวกันถูกขอสองครั้งในแต่ละ Request:

| Lifetime | Request #1 | Request #2 |
|---|---|---|
| Transient | A, B | C, D |
| Scoped | A, A | B, B |
| Singleton | A, A | A, A |

### กฎการเลือก lifetime

Dependency ที่มีอายุยาวไม่ควรจับ dependency ที่มีอายุสั้นกว่าไว้ผ่าน constructor:

```text
Singleton
    └── Scoped AppDbContext   ❌ Captive Dependency
```

ตัวอย่างที่ไม่ควรทำ:

```csharp
builder.Services.AddSingleton<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
```

เพราะ Singleton `EmployeeService` จะพยายามเก็บ Scoped Repository และ Scoped `AppDbContext` ไว้นานเกิน scope ของ Request ซึ่งอาจทำให้เกิด exception, state ข้าม Request และปัญหาการทำงานพร้อมกัน

แนวทางที่ปลอดภัยสำหรับ Workshop นี้คือ:

```csharp
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
```

### ข้อควรระวังเกี่ยวกับ `DbContext`

- อย่าเก็บ `DbContext` ไว้ใน Singleton
- อย่าใช้ `DbContext` instance เดียวกันทำงานหลาย thread พร้อมกัน
- `await` EF Core async method ให้เสร็จก่อนเริ่ม operation ถัดไปบน context เดิม
- อย่าเรียก `Dispose()` เองเมื่อ instance มาจาก DI Container; Container จะจัดการตาม scope
- งานเบื้องหลัง เช่น `BackgroundService` ไม่มี HTTP Request scope อัตโนมัติ หากต้องใช้ Scoped service ให้สร้าง scope ด้วย `IServiceScopeFactory`

อ่านเพิ่มเติม:

- [Service lifetimes in dependency injection — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes)
- [DbContext lifetime, configuration, and initialization — Microsoft Learn](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/)

---

## Create Employee ทำงานอย่างไร

ลำดับการทำงานของ `POST /api/employees`:

```mermaid
sequenceDiagram
    autonumber
    actor Client
    participant Controller as EmployeesController
    participant Service as EmployeeService
    participant Repository as EmployeeRepository
    participant Db as AppDbContext
    participant SQL as SQL Server

    Client->>Controller: POST /api/employees + JSON
    Controller->>Service: CreateAsync(request)
    Service->>Repository: ExistsByEmployeeCodeAsync(code)
    Repository->>Db: Employees.AnyAsync(...)
    Db->>SQL: SELECT EXISTS
    SQL-->>Db: true / false
    Db-->>Repository: bool
    Repository-->>Service: bool

    alt EmployeeCode ซ้ำ
        Service-->>Controller: null
        Controller-->>Client: 400 Validation Problem
    else EmployeeCode ไม่ซ้ำ
        Service->>Service: DTO → Employee
        Service->>Repository: AddAsync(employee)
        Repository->>Db: Track entity as Added
        Service->>Repository: SaveChangesAsync()
        Repository->>Db: SaveChangesAsync()
        Db->>SQL: INSERT Employee
        SQL-->>Db: Employee Id
        Service->>Service: Employee → EmployeeResponse
        Service-->>Controller: EmployeeResponse
        Controller-->>Client: 201 Created
    end
```

Endpoint ที่มีใน Workshop:

| Method | URL | Use Case | Success | Not Found / Validation |
|---|---|---|---|---|
| `GET` | `/api/employees` | ดูพนักงานทั้งหมด | `200 OK` | — |
| `GET` | `/api/employees/{id}` | ดูพนักงานตาม Id | `200 OK` | `404 Not Found` |
| `POST` | `/api/employees` | สร้างพนักงาน | `201 Created` | `400 Validation Problem` |

---

## Repository จำเป็นเสมอหรือไม่

ไม่จำเป็นเสมอไป

EF Core `DbContext` และ `DbSet` มีลักษณะของ Unit of Work และ Repository อยู่แล้ว ระบบ CRUD ที่ไม่ซับซ้อนอาจใช้โครงสร้างนี้ได้:

```text
Controller → Service → DbContext
```

Custom Repository มีประโยชน์เมื่อเราต้องการ:

- ซ่อนรายละเอียดของ Data Access จาก Application Layer
- รวม query ที่ใช้ซ้ำหรือ query เฉพาะทางไว้ด้วยกัน
- ใช้ abstraction เพื่อทดสอบ Service แยกจากฐานข้อมูล
- ควบคุม dependency direction ในระบบที่มีหลาย Layer

แต่ Repository ก็มี trade-off:

- เพิ่ม Interface และ class ที่ต้องดูแล
- abstraction ที่กว้างเกินไปอาจซ่อนความสามารถของ EF Core
- ถ้า Repository คืน Entity ทั้งหมดแล้ว Mapping ภายหลัง อาจดึง column มากกว่าการ projection เป็น DTO ใน query

ดังนั้น Workshop นี้ใช้ Repository เพื่อเรียนรู้ Layering, Dependency Inversion และ Testability ไม่ใช่เพราะ EF Core บังคับว่าทุกโปรเจกต์ต้องมี Repository

---

## สรุปและแบบฝึกหัด

### Mental Model

```text
HTTP Request
    ↓
Controller        เลือก HTTP Response
    ↓
Service           ควบคุม Use Case และ Business Logic
    ↓
Repository        อ่าน/เขียนข้อมูล
    ↓
DbContext         Change Tracking และ Unit of Work
    ↓
SQL Server
```

### Checklist

- [ ] Controller inject `IEmployeeService` แทน `AppDbContext`
- [ ] Service inject `IEmployeeRepository` แทน `AppDbContext`
- [ ] Repository เป็น Layer เดียวที่ใช้ EF Core โดยตรง
- [ ] Business Logic ตรวจ EmployeeCode ซ้ำอยู่ใน Service
- [ ] HTTP status code ถูกตัดสินใน Controller
- [ ] Service และ Repository ลงทะเบียนด้วย `AddScoped()`
- [ ] อธิบายความต่างของ Transient, Scoped และ Singleton ได้
- [ ] อธิบายได้ว่าทำไม Singleton ไม่ควร inject `AppDbContext`

### คำถามทบทวน

1. ถ้า `GetByIdAsync()` หา Employee ไม่พบ แต่ละ Layer ควรคืนค่าอะไร?
2. เพราะเหตุใด Repository จึงไม่ควรคืน `NotFound()`?
3. ถ้า resolve `IEmployeeService` สองครั้งใน HTTP Request เดียวกัน จะได้ instance เดียวกันหรือไม่?
4. ถ้าเป็นคนละ HTTP Request จะได้ `AppDbContext` instance เดียวกันหรือไม่?
5. เพราะเหตุใด `EmployeeService` จึงรับ `IEmployeeRepository` แทน `EmployeeRepository`?
6. Repository แบบ custom ช่วยอะไร และเพิ่มต้นทุนอะไรให้โปรเจกต์?

---

## Workshop ถัดไป

Workshop 17 จะต่อยอดเป็น Full CRUD โดยเพิ่ม `PUT` และ `DELETE` เพื่อดูว่า Controller → Service → Repository ทำงานร่วมกันอย่างไรใน Use Case ที่มีการแก้ไขและลบข้อมูล

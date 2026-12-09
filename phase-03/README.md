# Phase 3 — Production Backend, MVC & Deployment

> ต่อยอด Web API จาก Phase 2 ให้เข้าใกล้ระบบใช้งานจริงมากขึ้น ด้วย Authentication, Authorization, Error Handling, Logging, Testing, Admin UI และการ Deploy บน IIS

## สถานะปัจจุบัน

| รายการ | สถานะ |
|---|---|
| Phase ก่อนหน้า | **✅ Phase 2 — Workshop 10–18 จบแล้ว** |
| Workshop ใน Phase 3 | **19–30** |
| Workshop ที่จะเริ่ม | **19 — Authentication & Password Hashing** |
| โฟลเดอร์ Workshop | **ยังไม่ได้สร้าง** |
| Technology หลัก | .NET 10, ASP.NET Core, EF Core, SQL Server, MVC, IIS |

> [!NOTE]
> ตอนนี้ `phase-03/` มีเพียง Roadmap นี้ Workshop 19–30 ยังเป็นแผนการเรียนและยังไม่มี source code หรือโปรเจกต์ย่อย

## สารบัญ

- [จาก Phase 2 สู่ Phase 3](#จาก-phase-2-สู่-phase-3)
- [เป้าหมายของ Phase 3](#เป้าหมายของ-phase-3)
- [ภาพรวมเส้นทางการเรียน](#ภาพรวมเส้นทางการเรียน)
- [Workshop ทั้งหมด](#workshop-ทั้งหมด)
- [Phase 3A — Security & Reliability](#phase-3a--security--reliability)
- [Phase 3B — Automated Testing](#phase-3b--automated-testing)
- [Phase 3C — MVC Admin UI](#phase-3c--mvc-admin-ui)
- [Phase 3D — Deployment & Production](#phase-3d--deployment--production)
- [Architecture เป้าหมาย](#architecture-เป้าหมาย)
- [หลักสำคัญตลอด Phase](#หลักสำคัญตลอด-phase)
- [สิ่งที่ต้องเตรียม](#สิ่งที่ต้องเตรียม)
- [โครงสร้างโฟลเดอร์ที่วางแผนไว้](#โครงสร้างโฟลเดอร์ที่วางแผนไว้)
- [Definition of Done](#definition-of-done)
- [ขั้นตอนถัดไป](#ขั้นตอนถัดไป)

---

## จาก Phase 2 สู่ Phase 3

Phase 2 สร้างพื้นฐาน Backend ครบตั้งแต่ Database จนถึง API สำหรับ Data Table:

```text
SQL Server
    ↓
EF Core
    ↓
Repository
    ↓
Service
    ↓
Controller API
    ↓
DTO + Validation
    ↓
CRUD + Search + Sorting + Pagination
```

ระบบนี้ทำงานได้ แต่ยังมีคำถามที่ระบบใช้งานจริงต้องตอบ:

- ใครกำลังเรียก API?
- ผู้ใช้นี้มีสิทธิ์ทำอะไร?
- Password ถูกจัดเก็บอย่างปลอดภัยหรือไม่?
- เมื่อเกิด Exception ทุก Endpoint ตอบรูปแบบเดียวกันหรือไม่?
- เราตรวจสอบย้อนหลังจาก Log ได้หรือไม่?
- เมื่อแก้ Business Logic เรารู้ได้อย่างไรว่าไม่ได้ทำของเดิมพัง?
- Admin จะใช้งานระบบผ่านหน้าจอใด?
- Configuration และ Secret ของแต่ละ Environment อยู่ที่ไหน?
- จะ Publish และรันระบบบน IIS อย่างไร?

Phase 3 จะตอบคำถามเหล่านี้ทีละส่วน

```mermaid
flowchart LR
    P2[Phase 2<br/>Working Web API]
    Security[Security<br/>Authentication + Authorization]
    Reliability[Reliability<br/>Errors + Logging]
    Testing[Testing<br/>Unit + Integration]
    UI[Admin UI<br/>MVC + Fetch]
    Deploy[Production<br/>IIS + Configuration]

    P2 --> Security --> Reliability --> Testing --> UI --> Deploy

    classDef done fill:#dcfce7,stroke:#16a34a,color:#052e16
    classDef planned fill:#fef3c7,stroke:#d97706,color:#451a03
    class P2 done
    class Security,Reliability,Testing,UI,Deploy planned
```

---

## เป้าหมายของ Phase 3

เมื่อจบ Phase นี้ เราควรสามารถ:

- สร้าง Register/Login flow โดยไม่เก็บ Password แบบ Plain Text
- อธิบาย Authentication และ Authorization แยกจากกันได้
- ออกและตรวจสอบ JWT Access Token
- ป้องกัน Endpoint ด้วย Role, Claim หรือ Policy
- จัดการ Exception จากจุดกลางและคืน Problem Details
- เขียน Structured Log ด้วย `ILogger<T>`
- เขียน Unit Test สำหรับ Business Logic
- เขียน Integration Test สำหรับ HTTP Request Pipeline
- สร้างหน้า Admin ด้วย ASP.NET Core MVC และ Razor View
- เรียก Web API จาก Browser ด้วย Fetch API
- Publish ASP.NET Core Application
- Host Application บน IIS
- แยก Configuration ตาม Environment
- จัดการ Secret โดยไม่ commit ลง Git
- Review Architecture, Security, Test และ Deployment ได้เป็นระบบ

---

## ภาพรวมเส้นทางการเรียน

```mermaid
flowchart LR
    W19[19<br/>Authentication]
    W20[20<br/>JWT]
    W21[21<br/>Authorization]
    W22[22<br/>Error Middleware]
    W23[23<br/>Logging]
    W24[24<br/>Unit Test]
    W25[25<br/>Integration Test]
    W26[26<br/>MVC Admin]
    W27[27<br/>Bootstrap + Fetch]
    W28[28<br/>Publish + IIS]
    W29[29<br/>Production Config]
    W30[30<br/>Final Review]

    W19 --> W20 --> W21 --> W22 --> W23 --> W24 --> W25 --> W26 --> W27 --> W28 --> W29 --> W30

    classDef planned fill:#fef3c7,stroke:#d97706,color:#451a03
    class W19,W20,W21,W22,W23,W24,W25,W26,W27,W28,W29,W30 planned
```

แบ่งเป็น 4 ช่วง:

| ช่วง | Workshop | Focus |
|---|---:|---|
| Phase 3A | 19–23 | Security, Error Handling และ Logging |
| Phase 3B | 24–25 | Unit Test และ Integration Test |
| Phase 3C | 26–27 | MVC Admin UI และ Fetch API |
| Phase 3D | 28–30 | Publish, Configuration, IIS และ Final Review |

---

## Workshop ทั้งหมด

| Workshop | หัวข้อ | ผลลัพธ์ที่ต้องการ | สถานะ |
|---:|---|---|---|
| 19 | Authentication | Register, Login และ Password Hashing | ⏳ วางแผนไว้ |
| 20 | JWT | ออกและ Validate Access Token | ⏳ วางแผนไว้ |
| 21 | Authorization | Role, Claim, Policy และ `[Authorize]` | ⏳ วางแผนไว้ |
| 22 | Middleware | Global Exception Handling และ Problem Details | ⏳ วางแผนไว้ |
| 23 | Logging | Structured Request และ Error Logs | ⏳ วางแผนไว้ |
| 24 | Unit Test | ทดสอบ Service แยกจาก Infrastructure | ⏳ วางแผนไว้ |
| 25 | Integration Test | ทดสอบ API ผ่าน Test Server | ⏳ วางแผนไว้ |
| 26 | ASP.NET Core MVC | หน้า Admin ด้วย Controller และ Razor View | ⏳ วางแผนไว้ |
| 27 | Bootstrap + Fetch API | เชื่อม Admin UI กับ Backend API | ⏳ วางแผนไว้ |
| 28 | Publish + IIS | Publish และ Host บน Windows/IIS | ⏳ วางแผนไว้ |
| 29 | Production Configuration | Environment, Secret และ Production Settings | ⏳ วางแผนไว้ |
| 30 | Final Project Review | Review ระบบ Employee Transport Management | ⏳ วางแผนไว้ |

---

## Phase 3A — Security & Reliability

### Workshop 19 — Authentication & Password Hashing

Authentication ตอบคำถามว่า:

> “ผู้ใช้คนนี้คือใคร?”

สิ่งที่จะเรียน:

- User Account และ Credential
- Register และ Login Request/Response DTO
- Password Hashing และ Verification
- Salt และเหตุผลที่ Hash เดียวกันไม่ควรให้ผลเหมือนกันทุก User
- ไม่เก็บหรือ Log Password
- Duplicate username/email
- Authentication Service และ Repository boundary

```text
Register Request
      ↓
Validate Input
      ↓
Hash Password
      ↓
Store Password Hash

Login Request
      ↓
Find User
      ↓
Verify Password against Hash
      ↓
Authentication Result
```

> [!CAUTION]
> ห้ามสร้าง Password Hash algorithm เองและห้ามเก็บ Password แบบ Plain Text ให้ใช้ implementation ที่ผ่านการออกแบบและทดสอบมาแล้ว เช่น ASP.NET Core Identity หรือ `PasswordHasher<TUser>`

### Workshop 20 — JWT Access Token

หลัง Login สำเร็จ API ต้องส่งหลักฐานให้ Client ใช้กับ Request ถัดไป

สิ่งที่จะเรียน:

- Token Service
- Claims เช่น User Id, Name และ Role
- Token expiration
- Issuer, Audience และ Signing Key
- `AddAuthentication()` และ `AddJwtBearer()`
- `UseAuthentication()`
- Authorization header แบบ Bearer
- ความแตกต่างระหว่าง Access Token และ Refresh Token

```http
Authorization: Bearer <access-token>
```

> JWT ที่ signed ไม่ได้หมายความว่า payload ถูกเข้ารหัส จึงไม่ควรใส่ Password, Secret หรือข้อมูลอ่อนไหวลงใน Token

### Workshop 21 — Authorization

Authorization ตอบคำถามว่า:

> “ผู้ใช้ที่รู้ตัวตนแล้ว ได้รับอนุญาตให้ทำสิ่งนี้หรือไม่?”

| แนวคิด | คำถาม | ตัวอย่างผลลัพธ์ |
|---|---|---|
| Authentication | คุณคือใคร? | User Id 42 |
| Authorization | คุณทำสิ่งนี้ได้หรือไม่? | Admin แก้ Employee ได้ |

สิ่งที่จะเรียน:

- `[Authorize]` และ `[AllowAnonymous]`
- Role-based Authorization
- Claims-based Authorization
- Policy-based Authorization
- `401 Unauthorized` เทียบกับ `403 Forbidden`
- Default และ Fallback Policy
- Least Privilege

```csharp
[Authorize]
[HttpGet]
public IActionResult GetProfile()

[Authorize(Roles = "Admin")]
[HttpDelete("{id:int}")]
public IActionResult Delete(int id)
```

### Authentication / Authorization Flow

```mermaid
sequenceDiagram
    autonumber
    actor Client
    participant API
    participant Auth as Authentication
    participant Token as Token Service
    participant Policy as Authorization
    participant Endpoint

    Client->>API: POST /login + credentials
    API->>Auth: Verify identity
    Auth-->>API: Authentication success
    API->>Token: Create access token
    Token-->>Client: JWT

    Client->>API: Request + Bearer token
    API->>Auth: Validate token
    Auth-->>API: ClaimsPrincipal
    API->>Policy: Check role/claim/policy

    alt Allowed
        Policy->>Endpoint: Continue
        Endpoint-->>Client: 2xx Response
    else Not authenticated
        Policy-->>Client: 401 Unauthorized
    else Authenticated but forbidden
        Policy-->>Client: 403 Forbidden
    end
```

ลำดับ middleware โดยทั่วไป:

```csharp
app.UseAuthentication();
app.UseAuthorization();
```

Authentication ต้องมาก่อน Authorization เพื่อสร้าง `HttpContext.User` ก่อนตรวจสิทธิ์

อ่านเพิ่มเติม:

- [Authentication overview — Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/?view=aspnetcore-10.0)
- [Policy-based authorization — Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/policies?view=aspnetcore-10.0)
- [Role-based authorization — Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/roles?view=aspnetcore-10.0)

### Workshop 22 — Global Exception Handling

เปลี่ยนจากการเขียน `try/catch` ซ้ำในทุก Controller เป็นการจัดการ Error จากจุดกลาง

สิ่งที่จะเรียน:

- Middleware Pipeline
- `IExceptionHandler`
- `UseExceptionHandler()`
- `ProblemDetails`
- Mapping Exception type เป็น HTTP status
- Validation, Business และ Unexpected errors
- ไม่เปิดเผย Stack Trace หรือข้อมูลภายในใน Production

```text
Exception
    ↓
Global Exception Handler
    ├── Known business error → 4xx
    ├── Resource not found   → 404
    └── Unexpected error     → 500
                               ↓
                         Problem Details
```

> ใน .NET 10 handled exceptions อาจ suppress diagnostics ตามค่าเริ่มต้น ควรออกแบบการ Log ให้ชัดเจนร่วมกับ Exception Handler

[อ่าน Handle errors in ASP.NET Core — Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling?view=aspnetcore-10.0)

### Workshop 23 — Structured Logging

Logging ไม่ใช่การเขียนข้อความแบบสุ่ม แต่เป็นข้อมูลสำหรับตรวจสอบระบบย้อนหลัง

สิ่งที่จะเรียน:

- `ILogger<T>` ผ่าน Dependency Injection
- Log Levels: Trace, Debug, Information, Warning, Error, Critical
- Structured Message Template
- Request/Response context
- Exception logging
- Correlation/Trace Id
- Log filtering ผ่าน Configuration
- ห้าม Log Password, Token หรือ Secret

```csharp
logger.LogInformation(
    "Employee {EmployeeId} updated by user {UserId}",
    employeeId,
    userId);
```

Structured Log เก็บ `EmployeeId` และ `UserId` เป็น fields ที่ค้นหาและ filter ได้ง่ายกว่าการต่อ string

```mermaid
flowchart LR
    Request[HTTP Request]
    Trace[Trace / Correlation Id]
    Auth[Authentication]
    Endpoint[Controller + Service]
    Error[Exception Handler]
    Logger[ILogger]
    Provider[Console / Debug / External Provider]

    Request --> Trace --> Auth --> Endpoint
    Endpoint -->|Success event| Logger
    Endpoint -->|Exception| Error --> Logger
    Logger --> Provider
```

[อ่าน Logging in ASP.NET Core — Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/logging/?view=aspnetcore-10.0)

---

## Phase 3B — Automated Testing

### Workshop 24 — Unit Test

Unit Test ตรวจ Business Logic เป็นหน่วยเล็กโดยไม่ต้องเปิด Web Server หรือเชื่อม Database จริง

สิ่งที่จะเรียน:

- Test Project
- Arrange, Act, Assert
- Naming test ให้สื่อ behavior
- Fake, Stub และ Mock
- ทดสอบ Service ผ่าน Interface
- Success, Failure และ Boundary cases
- Test isolation

```csharp
// แนวคิด
public async Task CreateAsync_WhenCodeExists_ReturnsDuplicate()
{
    // Arrange
    // Act
    // Assert
}
```

Architecture จาก Phase 2 ช่วยให้ Test ง่ายขึ้น:

```text
EmployeeService
      ↓
IEmployeeRepository
      ↑
FakeEmployeeRepository
```

Service ไม่พึ่ง `AppDbContext` โดยตรง จึงแทน Repository ด้วย Fake/Mock ได้

### Workshop 25 — Integration Test

Integration Test ตรวจว่าหลายส่วนทำงานร่วมกันผ่าน HTTP Pipeline จริง

สิ่งที่จะเรียน:

- System Under Test (SUT)
- `WebApplicationFactory<TEntryPoint>`
- Test Server และ `HttpClient`
- Override Dependency Injection สำหรับ Test
- Test Database และ Test Data isolation
- Assert HTTP status, headers และ JSON body
- Authentication/Authorization test cases

```mermaid
flowchart TB
    Unit[Unit Test<br/>Service Method]
    Integration[Integration Test<br/>HTTP Pipeline + Infrastructure]
    Manual[Manual / Exploratory Test]

    Unit --> Integration --> Manual

    classDef fast fill:#dcfce7,stroke:#16a34a,color:#052e16
    classDef medium fill:#fef3c7,stroke:#d97706,color:#451a03
    classDef slow fill:#fee2e2,stroke:#dc2626,color:#450a0a
    class Unit fast
    class Integration medium
    class Manual slow
```

| Test Type | Scope | Speed | Infrastructure |
|---|---|---|---|
| Unit | Class/Method | เร็ว | Fake/Mock |
| Integration | หลาย Components | ช้ากว่า | Test Host, Database หรือ Infrastructure |

[อ่าน Integration tests in ASP.NET Core — Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests?pivots=xunit&view=aspnetcore-10.0)

---

## Phase 3C — MVC Admin UI

### Workshop 26 — ASP.NET Core MVC

สร้างหน้าจอ Admin โดยใช้ Model-View-Controller และ Razor View

สิ่งที่จะเรียน:

- MVC Controller เทียบกับ API Controller
- Razor View (`.cshtml`)
- ViewModel
- Layout และ Partial View
- Tag Helpers
- Form, Model Binding และ Validation
- Separation ระหว่าง Presentation และ Business Logic

```text
Browser Request
      ↓
MVC Controller
      ↓
Application Service
      ↓
ViewModel
      ↓
Razor View
      ↓
HTML Response
```

[อ่าน ASP.NET Core MVC overview — Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/mvc/overview?view=aspnetcore-10.0)

### Workshop 27 — Bootstrap + Fetch API

ทำหน้า Admin ให้ใช้งาน CRUD และ Data Table ผ่าน Backend API

สิ่งที่จะเรียน:

- Bootstrap layout, form, modal และ table
- Fetch API
- Query String สำหรับ Search/Sort/Page
- Loading, Empty และ Error states
- Client-side validation เสริม Server validation
- ส่ง Token/Cookie ตาม Authentication design
- DOM update หลัง Create/Update/Delete

```mermaid
flowchart LR
    Browser[Admin Browser]
    View[Razor / HTML + Bootstrap]
    JS[JavaScript Fetch]
    API[ASP.NET Core API]
    Service[Application Service]
    DB[(SQL Server)]

    Browser --> View --> JS
    JS -->|HTTP + Auth| API --> Service --> DB
    DB --> Service --> API
    API -->|JSON| JS -->|Update DOM| View
```

---

## Phase 3D — Deployment & Production

### Workshop 28 — Publish & IIS

นำ Application ออกจาก Development machine ไปทำงานบน Windows Server/IIS

สิ่งที่จะเรียน:

- `dotnet publish`
- Framework-dependent เทียบกับ Self-contained deployment
- IIS Site และ Application Pool
- ASP.NET Core Hosting Bundle
- ASP.NET Core Module (ANCM)
- Folder permission
- Process identity
- `web.config`
- Health check และ Smoke test หลัง Deploy

```powershell
dotnet publish -c Release -o .\publish
```

[อ่าน Host ASP.NET Core on IIS — Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/iis/?view=aspnetcore-10.0)

### Workshop 29 — Production Configuration

แยกค่าตาม Environment และนำ Secret ออกจาก source control

สิ่งที่จะเรียน:

- Development, Staging และ Production
- `appsettings.json`
- `appsettings.{Environment}.json`
- Environment Variables
- `__` สำหรับ nested configuration key
- User Secrets สำหรับ Development
- Secret store สำหรับ Production
- Connection String, JWT Key และ Logging level
- CORS และ HTTPS settings

```text
Base Configuration
        ↓ overridden by
Environment Configuration
        ↓ overridden by
Environment Variables / Secret Provider
        ↓
Final IConfiguration
```

> [!CAUTION]
> ห้าม commit Password, Connection String ที่มี Credential, JWT signing key หรือ Production secret ลง Git ส่วน User Secrets เหมาะกับ Development และไม่ได้เป็น encrypted production vault

[อ่าน Safe storage of app secrets — Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-10.0)

### Workshop 30 — Final Project Review

Review ระบบ Employee Transport Management แบบครบวงจร

หัวข้อ Review:

- Requirements และ API Contract
- Database schema และ Migration
- DTO boundary และ Validation
- Layer responsibility
- Authentication และ Authorization
- Error response และ Logging
- Test coverage และ Test quality
- Query performance และ Pagination
- Secret และ Configuration
- Deployment และ Rollback plan
- Code readability และ Naming
- Known risks และสิ่งที่ต้องปรับปรุงต่อ

### Deployment Flow

```mermaid
flowchart LR
    Code[Source Code]
    Test[Build + Tests]
    Publish[dotnet publish Release]
    Artifact[Publish Artifact]
    Config[Production Config + Secrets]
    IIS[IIS + Hosting Bundle]
    Smoke[Smoke Test]
    Monitor[Logs + Monitoring]

    Code --> Test --> Publish --> Artifact --> IIS
    Config --> IIS
    IIS --> Smoke --> Monitor
```

---

## Architecture เป้าหมาย

Phase 3 อาจเริ่มจากโปรเจกต์เดียวแล้วค่อยแยกเมื่อเห็นปัญหาจริง ไม่จำเป็นต้องสร้างหลาย Project ตั้งแต่วันแรก

Architecture เป้าหมายระยะท้าย:

```mermaid
flowchart TB
    Client[Admin Browser / API Client]
    Presentation[API + MVC Presentation]
    Middleware[Authentication<br/>Authorization<br/>Exception Handling<br/>Logging]
    Application[Application Services<br/>DTOs + Interfaces]
    Domain[Domain Entities<br/>Rules + Enums]
    Infrastructure[EF Core<br/>Repositories<br/>External Services]
    Database[(SQL Server)]
    Tests[Unit + Integration Tests]

    Client --> Presentation
    Presentation --> Middleware
    Middleware --> Application
    Application --> Domain
    Application --> Infrastructure
    Infrastructure --> Database
    Tests -. verifies .-> Presentation
    Tests -. verifies .-> Application
    Tests -. verifies .-> Infrastructure

    classDef edge fill:#dbeafe,stroke:#2563eb,color:#172554
    classDef core fill:#dcfce7,stroke:#16a34a,color:#052e16
    classDef infra fill:#fef3c7,stroke:#d97706,color:#451a03
    class Client,Presentation,Middleware edge
    class Application,Domain core
    class Infrastructure,Database,Tests infra
```

ตัวอย่าง Solution structure เมื่อระบบโตขึ้น:

```text
TransportManagement/
│
├── TransportManagement.Api/
│   ├── Controllers/
│   ├── Middleware/
│   ├── Authentication/
│   └── Program.cs
│
├── TransportManagement.Mvc/
│   ├── Controllers/
│   ├── ViewModels/
│   ├── Views/
│   └── wwwroot/
│
├── TransportManagement.Application/
│   ├── DTOs/
│   ├── Interfaces/
│   └── Services/
│
├── TransportManagement.Domain/
│   ├── Entities/
│   └── Enums/
│
├── TransportManagement.Infrastructure/
│   ├── Data/
│   ├── Repositories/
│   └── Migrations/
│
└── TransportManagement.Tests/
    ├── Unit/
    └── Integration/
```

> โครงสร้างนี้เป็นเป้าหมาย ไม่ใช่ข้อบังคับ ควรแยก Project เมื่อ boundary และประโยชน์ชัดเจน ไม่ใช่แยกเพียงเพื่อให้ดูซับซ้อน

---

## หลักสำคัญตลอด Phase

### Security

- ไม่เก็บ Password แบบ Plain Text
- ไม่เขียน Password Hash algorithm เอง
- ไม่ใส่ Secret ใน source code หรือ Git
- Validate JWT signature, issuer, audience และ lifetime
- ใช้ HTTPS
- ใช้ Least Privilege
- ไม่ Log Password, Token หรือ Secret
- ไม่ส่ง Stack Trace ให้ Client ใน Production

### Reliability

- Error response มีรูปแบบสม่ำเสมอ
- Log มี context เพียงพอต่อการตรวจสอบ
- Async operation ต้อง `await`
- Configuration fail fast เมื่อค่าจำเป็นหาย
- Deployment ต้องมี Smoke test และแนวทาง rollback

### Testability

- Business Logic อยู่ใน Service/Domain ไม่อยู่ใน Controller
- พึ่ง Interface ที่จุดเชื่อมกับ Infrastructure
- Test behavior ไม่ผูกกับรายละเอียด implementation เกินไป
- Unit Test เร็วและ isolated
- Integration Test เน้น critical request flows

### Maintainability

- Naming สื่อความหมาย
- Layer มี responsibility ชัดเจน
- API contract มี DTO
- Avoid duplicate logic
- Document important decisions และ trade-offs

---

## สิ่งที่ต้องเตรียม

ก่อนเริ่ม Workshop 19 ควรมี:

- Phase 2 Workshop 10–18 ผ่านแล้ว
- Workshop 18 build ผ่าน `0 Warning(s), 0 Error(s)`
- SQL Server และ Database จาก Phase 2
- .NET 10 SDK
- เข้าใจ Controller → Service → Repository → DbContext
- เข้าใจ DTO, Validation และ HTTP status
- เข้าใจ Scoped lifetime
- เข้าใจ EF Core Migration และ Change Tracking
- เข้าใจ `async` / `await`

ตรวจสอบ SDK และโปรเจกต์:

```powershell
dotnet --version
dotnet build
```

---

## โครงสร้างโฟลเดอร์ที่วางแผนไว้

เมื่อสร้างแต่ละ Workshop อาจใช้ชื่อประมาณนี้:

```text
phase-03/
├── README.md
├── workshop19_authentication/
├── workshop20_jwt/
├── workshop21_authorization/
├── workshop22_global_error_handling/
├── workshop23_logging/
├── workshop24_unit_test/
├── workshop25_integration_test/
├── workshop26_mvc_admin/
├── workshop27_bootstrap_fetch_api/
├── workshop28_publish_iis/
├── workshop29_production_configuration/
└── workshop30_final_review/
```

ชื่อจริงอาจปรับเมื่อเริ่ม Workshop แต่ README นี้ต้องอัปเดตให้ตรงกับโฟลเดอร์ที่สร้างจริงเสมอ

---

## Definition of Done

Phase 3 ถือว่าจบเมื่อระบบสามารถ:

- [ ] Register และ Login ได้โดยเก็บเฉพาะ Password Hash
- [ ] ออกและ Validate Access Token ได้
- [ ] ป้องกัน Endpoint ด้วย Authentication และ Authorization
- [ ] แยกสิทธิ์ Admin/User ได้
- [ ] คืน Problem Details จาก Global Exception Handler
- [ ] เขียน Structured Log โดยไม่มีข้อมูลอ่อนไหว
- [ ] Unit Test Business Logic สำคัญได้
- [ ] Integration Test Critical API flows ได้
- [ ] แสดงและจัดการ Employee ผ่าน Admin UI ได้
- [ ] Search, Sort และ Pagination จากหน้า Admin ได้
- [ ] Publish Release artifact ได้
- [ ] Host บน IIS และผ่าน Smoke Test
- [ ] แยก Development/Production Configuration ได้
- [ ] ไม่มี Secret ถูก commit ลง Git
- [ ] ผ่าน Final Architecture และ Security Review

---

## ขั้นตอนถัดไป

เริ่มสร้าง **Workshop 19 — Authentication & Password Hashing** โดยต่อยอดจาก Workshop 18

เป้าหมายแรก:

```text
User Entity
    ↓
Register DTO
    ↓
Validate Username / Email
    ↓
Hash Password
    ↓
Store User
    ↓
Login DTO
    ↓
Verify Password
    ↓
Authentication Result
```

Workshop 19 ควรโฟกัสเฉพาะ Identity Verification และ Password Hashing ก่อน ยังไม่ต้องรวม JWT, Role และ Permission พร้อมกัน เพราะหัวข้อเหล่านั้นจะต่อยอดใน Workshop 20–21

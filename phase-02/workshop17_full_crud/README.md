# Phase 2 — Workshop 17: Full CRUD

> เพิ่ม **Update** และ **Delete** ให้ API ครบ CRUD พร้อมเรียนรู้ EF Core Change Tracking, Entity State และการส่งผลลัพธ์จาก Service ไปยัง Controller

## สารบัญ

- [เป้าหมายของ Workshop](#เป้าหมายของ-workshop)
- [จาก Workshop 16 สู่ Full CRUD](#จาก-workshop-16-สู่-full-crud)
- [ภาพรวม Architecture](#ภาพรวม-architecture)
- [โครงสร้างโปรเจกต์](#โครงสร้างโปรเจกต์)
- [Update DTO](#update-dto)
- [PUT กับ PATCH ต่างกันอย่างไร](#put-กับ-patch-ต่างกันอย่างไร)
- [Duplicate EmployeeCode ตอน Update](#duplicate-employeecode-ตอน-update)
- [Result Object](#result-object)
- [Update และ Change Tracking](#update-และ-change-tracking)
- [Delete และ Entity State](#delete-และ-entity-state)
- [Controller และ HTTP Response](#controller-และ-http-response)
- [Scoped DbContext สำคัญอย่างไร](#scoped-dbcontext-สำคัญอย่างไร)
- [ทดลองเรียก API](#ทดลองเรียก-api)
- [จุดที่ต้องแก้ใน Source Code ปัจจุบัน](#จุดที่ต้องแก้ใน-source-code-ปัจจุบัน)
- [สรุปและแบบฝึกหัด](#สรุปและแบบฝึกหัด)

---

## เป้าหมายของ Workshop

หลังจบ Workshop นี้ เราควรสามารถ:

- สร้าง API ที่มี Create, Read, Update และ Delete ครบถ้วน
- อธิบายความแตกต่างเชิงแนวคิดระหว่าง `PUT` และ `PATCH`
- ใช้ DTO แยกจาก Entity สำหรับ Update
- ตรวจ EmployeeCode ซ้ำโดยไม่นับ Employee ที่กำลังแก้ไข
- ใช้ Result Object บอกผลลัพธ์หลายแบบจาก Service
- อธิบาย EF Core Change Tracking และ Entity State ได้
- Update tracked Entity โดยไม่ต้องเรียก `DbSet.Update()`
- Mark Entity เป็น `Deleted` และบันทึกด้วย `SaveChangesAsync()`
- แยก Application Result ออกจาก HTTP Response

---

## จาก Workshop 16 สู่ Full CRUD

Workshop 16 มี Endpoint เหล่านี้แล้ว:

```http
GET  /api/employees
GET  /api/employees/{id}
POST /api/employees
```

Workshop 17 เพิ่ม:

```http
PUT    /api/employees/{id}
DELETE /api/employees/{id}
```

จึงครบ CRUD:

| Operation | HTTP Method | Endpoint | ความหมาย |
|---|---|---|---|
| Create | `POST` | `/api/employees` | สร้าง Employee |
| Read All | `GET` | `/api/employees` | อ่าน Employee ทั้งหมด |
| Read One | `GET` | `/api/employees/{id}` | อ่าน Employee ตาม Id |
| Update | `PUT` | `/api/employees/{id}` | แทนค่าข้อมูลที่แก้ไขได้ |
| Delete | `DELETE` | `/api/employees/{id}` | ลบ Employee |

```mermaid
flowchart LR
    Client[Client]
    Controller[EmployeesController]
    Service[EmployeeService]
    Repository[EmployeeRepository]
    Context[AppDbContext]
    Database[(SQL Server)]

    Client -->|GET / POST / PUT / DELETE| Controller
    Controller --> Service
    Service --> Repository
    Repository --> Context
    Context --> Database
    Database --> Context --> Repository --> Service --> Controller --> Client

    classDef http fill:#dbeafe,stroke:#2563eb,color:#172554
    classDef business fill:#dcfce7,stroke:#16a34a,color:#052e16
    classDef data fill:#fef3c7,stroke:#d97706,color:#451a03
    classDef storage fill:#f3e8ff,stroke:#9333ea,color:#3b0764

    class Client,Controller http
    class Service business
    class Repository,Context data
    class Database storage
```

สิ่งสำคัญของ Workshop นี้ไม่ใช่เพียงการเพิ่มสอง Endpoint แต่คือการเห็นว่า **Service + Repository + Scoped DbContext + Change Tracker** ทำงานร่วมกันอย่างไร

---

## ภาพรวม Architecture

แต่ละ Layer ยังคงมีหน้าที่เหมือน Workshop 16:

| Layer | หน้าที่ใน Workshop 17 |
|---|---|
| Controller | รับ Request และแปลง Application Result เป็น HTTP status |
| Service | ควบคุม Update/Delete flow, ตรวจ duplicate และ Mapping DTO |
| Repository | Query, Add, Remove และ Save Changes ผ่าน EF Core |
| AppDbContext | Track Entity และสร้าง SQL ตาม Entity State |

```text
EmployeesController
├── GET    /api/employees
├── GET    /api/employees/{id}
├── POST   /api/employees
├── PUT    /api/employees/{id}
└── DELETE /api/employees/{id}
          │
          ▼
EmployeeService
├── DTO Mapping
├── Duplicate Check
├── Create Logic
├── Update Logic
└── Delete Flow
          │
          ▼
EmployeeRepository
├── GetAllAsync
├── GetByIdAsync
├── ExistsByEmployeeCodeAsync
├── AddAsync
├── Remove
└── SaveChangesAsync
          │
          ▼
AppDbContext → SQL Server
```

Controller และ Service ไม่ควรมี `_db.Employees` เพราะ Repository เป็น Layer ที่รับผิดชอบ EF Core query ใน architecture นี้

---

## โครงสร้างโปรเจกต์

```text
workshop17_full_crud/
│
├── Controllers/
│   └── EmployeesController.cs
├── Data/
│   └── AppDbContext.cs
├── Dtos/
│   └── Employee/
│       ├── CreateEmployeeRequest.cs
│       ├── UpdateEmployeeRequest.cs       ← ใหม่
│       └── EmployeeResponse.cs
├── Models/
│   └── Employee.cs
├── Repositories/
│   ├── IEmployeeRepository.cs
│   └── EmployeeRepository.cs
├── Services/
│   ├── Results/
│   │   └── UpdateEmployeeResult.cs        ← ใหม่
│   ├── IEmployeeService.cs
│   └── EmployeeService.cs
└── Program.cs
```

---

## Update DTO

ไม่ควรรับ `Employee` Entity จาก Client โดยตรง เพราะ Client อาจส่ง field ที่ไม่ควรแก้ไข เช่น `Id` หรือ field ภายในระบบ

ไฟล์ `Dtos/Employee/UpdateEmployeeRequest.cs`:

```csharp
using System.ComponentModel.DataAnnotations;

namespace workshop17_full_crud.Dtos.Employee;

public class UpdateEmployeeRequest
{
    [Required]
    [StringLength(20)]
    public string EmployeeCode { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Department { get; set; }

    [Required]
    public bool? IsActive { get; set; }
}
```

DTO ไม่มี `Id` เพราะ Id มาจาก URL:

```text
PUT /api/employees/5
                   ↑
                   id
```

### ทำไม `IsActive` เป็น `bool?`

ถ้าใช้ `bool` แล้ว Client ไม่ส่ง `isActive` ค่า default จะเป็น `false` ทำให้ Validation แยกไม่ได้ระหว่าง:

- Client ส่ง `false` โดยตั้งใจ
- Client ไม่ได้ส่ง field นี้เลย

เมื่อใช้ `[Required] bool?`:

| JSON | Model Value | Validation |
|---|---:|---|
| `"isActive": true` | `true` | ผ่าน |
| `"isActive": false` | `false` | ผ่าน |
| ไม่ส่ง `isActive` | `null` | ไม่ผ่าน → `400` |

เนื่องจาก Controller มี `[ApiController]` invalid model จะได้รับ `400 Bad Request` อัตโนมัติก่อนเข้า Action

---

## PUT กับ PATCH ต่างกันอย่างไร

Workshop นี้ใช้ `PUT`

| หัวข้อ | PUT | PATCH |
|---|---|---|
| แนวคิด | ส่ง representation ที่ต้องการให้แทนค่าปัจจุบัน | ส่งเฉพาะการเปลี่ยนแปลงบางส่วน |
| Payload | โดยทั่วไปส่ง field ที่แก้ไขได้ให้ครบ | ส่งเฉพาะ field ที่ต้องการแก้ |
| ตัวอย่าง | เปลี่ยนข้อมูล Employee ทั้งชุด | เปลี่ยนเฉพาะ Department |
| Workshop นี้ | ใช้ | ยังไม่ใช้ |

ตัวอย่าง PUT:

```json
{
  "employeeCode": "260129",
  "fullName": "Jirayu Updated",
  "department": "IT",
  "isActive": true
}
```

ตัวอย่างแนวคิดของ PATCH:

```json
{
  "department": "MIS"
}
```

PATCH ต้องจัดการ partial update และ validation เพิ่มเติม จึงยังไม่นำมาใช้ใน Workshop นี้

---

## Duplicate EmployeeCode ตอน Update

ตอน Create เราตรวจได้ตรง ๆ ว่ามี EmployeeCode นี้หรือไม่ แต่ Update ต้องไม่นับ Employee ตัวที่กำลังแก้ไข

สมมติข้อมูลในฐานข้อมูล:

| Id | EmployeeCode |
|---:|---|
| 1 | 260001 |
| 2 | 260002 |

เมื่อ Update Employee Id `1` โดยยังใช้ code `260001` query แบบนี้จะเจอตัวเอง:

```csharp
AnyAsync(e => e.EmployeeCode == "260001")
```

จึงต้องเพิ่ม `excludeId` ใน Repository contract:

```csharp
Task<bool> ExistsByEmployeeCodeAsync(
    string employeeCode,
    int? excludeId = null);
```

Implementation:

```csharp
public async Task<bool> ExistsByEmployeeCodeAsync(
    string employeeCode,
    int? excludeId = null)
{
    return await _db.Employees.AnyAsync(e =>
        e.EmployeeCode == employeeCode &&
        (!excludeId.HasValue || e.Id != excludeId.Value));
}
```

พฤติกรรมของ method:

| การเรียก | ความหมาย |
|---|---|
| `ExistsByEmployeeCodeAsync("260001")` | ใช้ตอน Create — ตรวจทุก Employee |
| `ExistsByEmployeeCodeAsync("260001", 1)` | ใช้ตอน Update — ตรวจทุกคนยกเว้น Id 1 |

```mermaid
flowchart TD
    Start[รับ employeeCode และ excludeId]
    HasId{excludeId มีค่าหรือไม่?}
    CreateCheck[ค้นหา EmployeeCode ตรงกันทุก Id]
    UpdateCheck[ค้นหา EmployeeCode ตรงกัน<br/>และ Id ไม่เท่ากับ excludeId]
    Result[คืน true / false]

    Start --> HasId
    HasId -->|ไม่มี: Create| CreateCheck --> Result
    HasId -->|มี: Update| UpdateCheck --> Result
```

> การตรวจใน Service ช่วยสร้างข้อความผิดพลาดที่เป็นมิตร แต่ระบบจริงควรมี Unique Constraint หรือ Unique Index ในฐานข้อมูลด้วย เพื่อป้องกัน race condition เมื่อมี Request พร้อมกัน

---

## Result Object

Update มี failure มากกว่าหนึ่งแบบ:

- Id ไม่มีในระบบ
- EmployeeCode ซ้ำกับ Employee คนอื่น

ถ้า Service คืน `null` ทั้งสองกรณี Controller จะไม่รู้ว่าควรตอบ `404` หรือ `400`

จึงสร้าง Application Result:

```csharp
public enum UpdateEmployeeStatus
{
    Success,
    NotFound,
    DuplicateEmployeeCode
}

public class UpdateEmployeeResult
{
    public UpdateEmployeeStatus Status { get; set; }
    public EmployeeResponse? Employee { get; set; }
}
```

Result Object บอกว่า **เกิดอะไรขึ้นใน Use Case** โดยไม่ผูก Service กับ HTTP:

| Service Result | ความหมาย | Controller แปลงเป็น HTTP |
|---|---|---|
| `Success` | Update สำเร็จ | `200 OK` |
| `NotFound` | ไม่พบ Employee | `404 Not Found` |
| `DuplicateEmployeeCode` | รหัสซ้ำกับคนอื่น | `400 Validation Problem` |

Service จึงไม่ควรคืน `NotFound()` หรือ `BadRequest()` เพราะทั้งสองอย่างเป็น ASP.NET Core HTTP result ซึ่งเป็นหน้าที่ของ Controller

---

## Update และ Change Tracking

### Repository Contract ที่ใช้กับ Update

```csharp
public interface IEmployeeRepository
{
    Task<Employee?> GetByIdAsync(int id);

    Task<bool> ExistsByEmployeeCodeAsync(
        string employeeCode,
        int? excludeId = null);

    Task SaveChangesAsync();
}
```

ไม่จำเป็นต้องมี `Update(Employee employee)` สำหรับ flow นี้ เพราะ `GetByIdAsync()` คืน Entity ที่ `AppDbContext` กำลัง track อยู่

### UpdateAsync Flow

```csharp
public async Task<UpdateEmployeeResult> UpdateAsync(
    int id,
    UpdateEmployeeRequest request)
{
    Employee? employee =
        await _employeeRepository.GetByIdAsync(id);

    if (employee is null)
    {
        return new UpdateEmployeeResult
        {
            Status = UpdateEmployeeStatus.NotFound
        };
    }

    bool exists = await _employeeRepository
        .ExistsByEmployeeCodeAsync(request.EmployeeCode, id);

    if (exists)
    {
        return new UpdateEmployeeResult
        {
            Status = UpdateEmployeeStatus.DuplicateEmployeeCode
        };
    }

    employee.EmployeeCode = request.EmployeeCode;
    employee.FullName = request.FullName;
    employee.Department = request.Department;
    employee.IsActive = request.IsActive.Value;

    await _employeeRepository.SaveChangesAsync();

    EmployeeResponse response = new()
    {
        Id = employee.Id,
        EmployeeCode = employee.EmployeeCode,
        FullName = employee.FullName,
        Department = employee.Department,
        IsActive = employee.IsActive
    };

    return new UpdateEmployeeResult
    {
        Status = UpdateEmployeeStatus.Success,
        Employee = response
    };
}
```

### Entity State เปลี่ยนอย่างไร?

```mermaid
stateDiagram-v2
    [*] --> Unchanged: FindAsync พบ Entity
    Unchanged --> Modified: Service เปลี่ยน Property
    Modified --> DatabaseUpdate: SaveChangesAsync
    DatabaseUpdate --> Unchanged: UPDATE สำเร็จ
    Unchanged --> Deleted: Remove
    Deleted --> DatabaseDelete: SaveChangesAsync
    DatabaseDelete --> Detached: DELETE สำเร็จ
```

EF Core track ทั้งค่าเดิมและค่าปัจจุบันของ Entity เมื่อ property เปลี่ยนแล้วเรียก `SaveChangesAsync()` ระบบจะตรวจพบการเปลี่ยนแปลงและสร้าง SQL `UPDATE`

```text
FindAsync(id)
    ↓
Employee State = Unchanged
    ↓
แก้ employee.FullName
    ↓
Employee State = Modified
    ↓
SaveChangesAsync()
    ↓
SQL UPDATE
```

ดังนั้น flow นี้ไม่จำเป็นต้องเรียก:

```csharp
_db.Employees.Update(employee); // ไม่จำเป็นสำหรับ tracked entity นี้
```

### Full Update Sequence

```mermaid
sequenceDiagram
    autonumber
    actor Client
    participant Controller as EmployeesController
    participant Service as EmployeeService
    participant Repository as EmployeeRepository
    participant Db as AppDbContext
    participant SQL as SQL Server

    Client->>Controller: PUT /api/employees/{id}
    Controller->>Service: UpdateAsync(id, request)
    Service->>Repository: GetByIdAsync(id)
    Repository->>Db: FindAsync(id)
    Db->>SQL: SELECT Employee
    SQL-->>Db: Employee / null
    Db-->>Service: Tracked Employee / null

    alt ไม่พบ Id
        Service-->>Controller: Status = NotFound
        Controller-->>Client: 404 Not Found
    else พบ Employee
        Service->>Repository: ExistsByEmployeeCodeAsync(code, id)
        Repository->>SQL: SELECT EXISTS excluding id

        alt EmployeeCode ซ้ำ
            Service-->>Controller: Status = DuplicateEmployeeCode
            Controller-->>Client: 400 Validation Problem
        else EmployeeCode ไม่ซ้ำ
            Service->>Service: เปลี่ยน Property ของ tracked Entity
            Service->>Repository: SaveChangesAsync()
            Repository->>Db: Detect Changes
            Db->>SQL: UPDATE Employee
            Service-->>Controller: Status = Success + EmployeeResponse
            Controller-->>Client: 200 OK + JSON
        end
    end
```

อ่านเพิ่มเติม: [Change Tracking in EF Core — Microsoft Learn](https://learn.microsoft.com/en-us/ef/core/change-tracking/)

---

## Delete และ Entity State

### Repository

เพิ่ม method:

```csharp
void Remove(Employee employee);
```

Implementation:

```csharp
public void Remove(Employee employee)
{
    _db.Employees.Remove(employee);
}
```

`Remove()` ไม่ได้ส่ง SQL `DELETE` ทันที แต่เปลี่ยน Entity State เป็น `Deleted` การลบจริงเกิดตอน `SaveChangesAsync()`

### Service

Delete มีผลลัพธ์เพียง “พบ” หรือ “ไม่พบ” จึงใช้ `bool` ได้ใน Workshop นี้:

```csharp
public async Task<bool> DeleteAsync(int id)
{
    Employee? employee =
        await _employeeRepository.GetByIdAsync(id);

    if (employee is null)
    {
        return false;
    }

    _employeeRepository.Remove(employee);
    await _employeeRepository.SaveChangesAsync();

    return true;
}
```

### Delete Flow

```mermaid
flowchart TD
    Request[DELETE /api/employees/id]
    Find[GetByIdAsync]
    Found{พบ Employee หรือไม่?}
    NotFound[404 Not Found]
    Remove[Remove: State = Deleted]
    Save[SaveChangesAsync]
    SQL[SQL DELETE]
    Done[204 No Content]

    Request --> Find --> Found
    Found -->|ไม่พบ| NotFound
    Found -->|พบ| Remove --> Save --> SQL --> Done
```

Delete สำเร็จใช้ `204 No Content` เพราะ operation สำเร็จแล้วและไม่มี response body ที่ต้องส่งกลับ

---

## Controller และ HTTP Response

### PUT

Controller แปลง `UpdateEmployeeResult` เป็น HTTP:

```csharp
[HttpPut("{id:int}")]
public async Task<ActionResult<EmployeeResponse>> Update(
    int id,
    UpdateEmployeeRequest request)
{
    UpdateEmployeeResult result =
        await _employeeService.UpdateAsync(id, request);

    if (result.Status == UpdateEmployeeStatus.NotFound)
    {
        return NotFound();
    }

    if (result.Status == UpdateEmployeeStatus.DuplicateEmployeeCode)
    {
        ModelState.AddModelError(
            nameof(request.EmployeeCode),
            "Employee code already exists");

        return ValidationProblem(ModelState);
    }

    return Ok(result.Employee);
}
```

Workshop นี้เลือก `200 OK + EmployeeResponse` เพื่อให้ Client ได้ข้อมูลล่าสุดกลับไป การออกแบบ API บางระบบอาจเลือก `204 No Content` สำหรับ Update ได้เช่นกัน

### DELETE

```csharp
[HttpDelete("{id:int}")]
public async Task<IActionResult> Delete(int id)
{
    bool deleted = await _employeeService.DeleteAsync(id);

    if (!deleted)
    {
        return NotFound();
    }

    return NoContent();
}
```

### Endpoint และ Response Matrix

| Method | Endpoint | Success | Failure ที่รองรับ |
|---|---|---|---|
| `GET` | `/api/employees` | `200 OK` | — |
| `GET` | `/api/employees/{id}` | `200 OK` | `404 Not Found` |
| `POST` | `/api/employees` | `201 Created` | `400 Validation Problem` |
| `PUT` | `/api/employees/{id}` | `200 OK` | `400 Validation Problem`, `404 Not Found` |
| `DELETE` | `/api/employees/{id}` | `204 No Content` | `404 Not Found` |

`ActionResult<EmployeeResponse>` เหมาะกับ Action ที่ success มี payload ส่วน `IActionResult` เหมาะกับ Delete ที่คืนเฉพาะ HTTP result และไม่มี success DTO

อ่านเพิ่มเติม: [Controller action return types in ASP.NET Core — Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/web-api/action-return-types?view=aspnetcore-10.0)

---

## Scoped DbContext สำคัญอย่างไร

ใน `Program.cs`:

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
```

ทั้ง Service, Repository และ `AppDbContext` อยู่ใน HTTP Request scope เดียวกัน:

```text
HTTP Request Scope
│
├── EmployeeService
├── EmployeeRepository
└── AppDbContext A
      │
      ├── FindAsync() track Employee
      ├── Service เปลี่ยน Property ของ Employee
      └── SaveChangesAsync() เห็นการเปลี่ยนแปลงนั้น
```

ถ้า query Entity ด้วย Context หนึ่ง แต่ Save ด้วยคนละ Context Entity จะไม่ได้ถูก track ต่อเนื่องแบบ flow นี้ จึงเห็นประโยชน์ของ Scoped lifetime ชัดเจนใน Update และ Delete

---

## ทดลองเรียก API

เปลี่ยน port ให้ตรงกับ `launchSettings.json` ของเครื่องก่อนทดลอง

### 1. Create

```http
POST /api/employees
Content-Type: application/json

{
  "employeeCode": "260129",
  "fullName": "Jirayu Example",
  "department": "IT"
}
```

ผลลัพธ์ที่คาดหวัง: `201 Created`

### 2. Read All

```http
GET /api/employees
```

ผลลัพธ์ที่คาดหวัง: `200 OK`

### 3. Update

```http
PUT /api/employees/1
Content-Type: application/json

{
  "employeeCode": "260129",
  "fullName": "Jirayu Updated",
  "department": "MIS",
  "isActive": true
}
```

ผลลัพธ์ที่คาดหวัง:

- ข้อมูลถูกต้อง → `200 OK`
- Id ไม่มี → `404 Not Found`
- EmployeeCode ซ้ำกับคนอื่น → `400 Validation Problem`
- ไม่ส่ง `isActive` → `400 Bad Request`

### 4. Delete

```http
DELETE /api/employees/1
```

ผลลัพธ์ที่คาดหวัง:

- พบและลบสำเร็จ → `204 No Content`
- ไม่พบ Id → `404 Not Found`

---

## จุดที่ต้องแก้ใน Source Code ปัจจุบัน

เมื่อตรวจด้วย `dotnet build --no-restore` พบ error:

```text
CS0266: Cannot implicitly convert type 'bool?' to 'bool'
```

สาเหตุคือ `UpdateEmployeeRequest.IsActive` เป็น `bool?` แต่ `Employee.IsActive` เป็น `bool`

ใน `Services/EmployeeService.cs` ให้เปลี่ยน:

```csharp
employee.IsActive = request.IsActive;
```

เป็น:

```csharp
employee.IsActive = request.IsActive.Value;
```

เมื่อ Request เข้าผ่าน `[ApiController]`, `[Required]` จะป้องกัน `null` ก่อนเรียก Action อย่างไรก็ตาม ถ้า Service ถูกเรียกโดยตรงจากที่อื่น ควร validate หรือ guard input ที่ขอบเขตนั้นด้วย

> README นี้อธิบายโค้ดที่ถูกต้องแล้ว แต่ยังไม่ได้แก้ source code เพราะขอบเขตงานครั้งนี้คือไฟล์ README เท่านั้น

---

## สรุปและแบบฝึกหัด

### Mental Model

```text
UPDATE
Query tracked Entity
    ↓
แก้ Property
    ↓
State = Modified
    ↓
SaveChangesAsync
    ↓
SQL UPDATE

DELETE
Query tracked Entity
    ↓
Remove
    ↓
State = Deleted
    ↓
SaveChangesAsync
    ↓
SQL DELETE
```

### Checklist

- [ ] API มี GET, POST, PUT และ DELETE ครบ
- [ ] Update รับ `UpdateEmployeeRequest` แทน Entity
- [ ] Id มาจาก Route ไม่ได้ส่งซ้ำใน JSON
- [ ] Duplicate check ใช้ `excludeId`
- [ ] Update failure หลายแบบใช้ `UpdateEmployeeResult`
- [ ] Service ไม่คืน `NotFound()` หรือ `BadRequest()`
- [ ] Tracked Entity ถูกแก้โดยไม่เรียก `Update()` ซ้ำ
- [ ] `Remove()` เปลี่ยน State แต่ยังไม่ยิง SQL ทันที
- [ ] `SaveChangesAsync()` เป็นจุดที่เกิด Database I/O
- [ ] `IsActive` แยก “false” ออกจาก “ไม่ได้ส่ง” ได้

### คำถามทบทวน

1. ทำไม Entity ที่ query มาจาก Context เดิมจึงไม่จำเป็นต้องเรียก `Update()`?
2. `Remove()` ส่ง SQL `DELETE` ทันทีหรือไม่?
3. ทำไม Update duplicate check ต้อง exclude Id ของตัวเอง?
4. `UpdateEmployeeResult` ดีกว่าการใช้ `null` เพียงอย่างเดียวอย่างไร?
5. ทำไม Service ไม่ควรคืน `NotFound()` หรือ `BadRequest()`?
6. `PUT` และ `PATCH` ต่างกันอย่างไร?
7. ทำไม `IsActive` ใน Update DTO จึงเป็น `bool?`?
8. Scoped `AppDbContext` ช่วย Change Tracking ใน Update flow อย่างไร?

---

## Workshop ถัดไป

Workshop 18 จะต่อยอดด้วย **Search, Sorting และ Pagination** ผ่าน query parameters เช่น:

```http
GET /api/employees?search=jirayu&sortBy=fullName&page=1&pageSize=10
```

หัวข้อสำคัญต่อไปคือ `Where`, `OrderBy`, `Skip`, `Take`, `totalCount` และลำดับที่ถูกต้องของ filtering → sorting → pagination

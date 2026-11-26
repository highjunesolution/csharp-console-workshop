# Workshop 14: Controller API

เรียนรู้การพัฒนา ASP.NET Core Web API ด้วย **Controller** โดยนำ API สำหรับอ่านข้อมูลพนักงานจาก Workshop 13 ซึ่งเขียนด้วย Minimal API มาจัดโครงสร้างใหม่ให้เหมาะกับระบบที่มีขนาดใหญ่ขึ้น

> Workshop นี้ใช้ .NET 10, Entity Framework Core และ SQL Server

## สารบัญ

- [เป้าหมายของ Workshop](#เป้าหมายของ-workshop)
- [API ที่สร้าง](#api-ที่สร้าง)
- [ทำไมต้องใช้ Controller](#ทำไมต้องใช้-controller)
- [โครงสร้างโปรเจกต์](#โครงสร้างโปรเจกต์)
- [การเตรียมโปรเจกต์](#การเตรียมโปรเจกต์)
- [ตั้งค่า Program.cs](#ตั้งค่า-programcs)
- [สร้าง EmployeesController](#สร้าง-employeescontroller)
- [ส่วนประกอบของ Controller](#ส่วนประกอบของ-controller)
- [Routing และ Model Binding](#routing-และ-model-binding)
- [Dependency Injection](#dependency-injection)
- [ActionResult และ HTTP Status Code](#actionresult-และ-http-status-code)
- [ลำดับการทำงานของ Request](#ลำดับการทำงานของ-request)
- [การรันและทดสอบ API](#การรันและทดสอบ-api)
- [เปรียบเทียบ Minimal API กับ Controller API](#เปรียบเทียบ-minimal-api-กับ-controller-api)
- [สรุป](#สรุป)

---

## เป้าหมายของ Workshop

เมื่อจบ Workshop นี้ เราจะสามารถ:

- สร้าง Web API แบบ Controller ได้
- แยก Endpoint ออกจาก `Program.cs`
- ใช้ Attribute Routing เช่น `[Route]` และ `[HttpGet]`
- รับค่า Route Parameter ผ่าน Model Binding
- Inject `AppDbContext` เข้า Controller ผ่าน Constructor
- คืนข้อมูลและ HTTP Status Code ด้วย `ActionResult<T>`
- อธิบายเส้นทางของ Request ตั้งแต่ Client จนถึง Database ได้

## API ที่สร้าง

| Method | Endpoint | คำอธิบาย | ผลลัพธ์หลัก |
| --- | --- | --- | --- |
| `GET` | `/api/employees` | อ่านข้อมูลพนักงานทั้งหมด | `200 OK` |
| `GET` | `/api/employees/{id}` | อ่านข้อมูลพนักงานตาม ID | `200 OK`, `404 Not Found` |

ตัวอย่าง:

```http
GET /api/employees
```

```http
GET /api/employees/5
```

---

## ทำไมต้องใช้ Controller

ใน Workshop 13 เราประกาศ Endpoint ของ Minimal API ไว้ใน `Program.cs`:

```csharp
app.MapGet("/api/employees", ...);
app.MapGet("/api/employees/{id}", ...);
```

เมื่อมี Endpoint เพียงไม่กี่ตัว โค้ดยังอ่านง่าย แต่เมื่อระบบเติบโตขึ้นและมี Resource หลายกลุ่ม เช่น Employees, Departments, Users, Roles, Bookings และ Reports แต่ละ Resource อาจมี `GET`, `POST`, `PUT` และ `DELETE` ทำให้ `Program.cs` มีขนาดใหญ่และดูแลยาก

Controller ช่วยแยก Endpoint ตามความรับผิดชอบ:

```text
Controllers/
├── EmployeesController.cs
├── DepartmentsController.cs
├── UsersController.cs
└── BookingsController.cs
```

สิ่งที่เปลี่ยนคือ **ตำแหน่งที่ Backend จัดเก็บ Endpoint** ส่วน Client ยังเรียก URL เดิมได้:

```http
GET /api/employees
```

## โครงสร้างโปรเจกต์

```text
workshop14_controller_api/
├── Controllers/
│   ├── EmployeesController.cs
│   └── WeatherForecastController.cs
├── Data/
│   └── AppDbContext.cs
├── Models/
│   └── Employee.cs
├── Properties/
│   └── launchSettings.json
├── appsettings.json
├── Program.cs
├── workshop14_controller_api.csproj
└── workshop14_controller_api.http
```

| ไฟล์ | หน้าที่ |
| --- | --- |
| `Program.cs` | ลงทะเบียน Service และกำหนด HTTP Pipeline |
| `EmployeesController.cs` | รับและจัดการ HTTP Request ของ Employee |
| `AppDbContext.cs` | เชื่อม EF Core กับ Database |
| `Employee.cs` | กำหนดโครงสร้างข้อมูล Employee |
| `appsettings.json` | เก็บ Configuration เช่น Connection String |
| `workshop14_controller_api.http` | เก็บ Request สำหรับทดสอบ API |

---

## การเตรียมโปรเจกต์

### 1. สิ่งที่ต้องมี

- .NET 10 SDK
- SQL Server หรือ SQL Server Express
- Database `CSharpWorkshop` และตาราง `Employees` จาก Workshop ก่อนหน้า
- โปรแกรมที่สามารถส่ง HTTP Request ได้ เช่นไฟล์ `.http`, Postman หรือ `curl`

ตรวจสอบ .NET SDK:

```bash
dotnet --version
```

### 2. คำสั่งที่ใช้สร้างโปรเจกต์

```bash
dotnet new webapi --use-controllers -n workshop14_controller_api -f net10.0
cd workshop14_controller_api
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.15
```

Option `--use-controllers` ทำให้ Template สร้าง Web API แบบ Controller แทน Minimal API

### 3. ตั้งค่า Connection String

ไฟล์ `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=CSharpWorkshop;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

ปรับชื่อ Server และ Database ให้ตรงกับเครื่องที่ใช้งาน

> ไม่ควรเก็บ Username, Password หรือ Secret จริงไว้ใน Git สำหรับ Production ควรใช้ Environment Variable หรือ Secret Manager

---

## ตั้งค่า Program.cs

ไฟล์ `Program.cs` ของ Workshop นี้มีหน้าที่ประกอบระบบเข้าด้วยกัน:

```csharp
using Microsoft.EntityFrameworkCore;
using workshop14_controller_api.Data;

var builder = WebApplication.CreateBuilder(args);

string connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new ArgumentException(
        "ConnectionString_DefaultConnection is required!"
    );

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlServer(connectionString)
);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
```

### `AddControllers()` กับ `MapControllers()` ต่างกันอย่างไร

สองคำสั่งนี้ทำหน้าที่คนละช่วงของการเริ่ม Application

#### `builder.Services.AddControllers()`

```csharp
builder.Services.AddControllers();
```

- ทำงานก่อน `builder.Build()`
- ลงทะเบียนระบบ Controller ไว้ใน Dependency Injection Container
- เพิ่ม Service ที่จำเป็นสำหรับ Controller, Model Binding, Validation และการสร้าง Response

จำง่าย ๆ ว่า:

```text
AddControllers() = เตรียมความสามารถของ Controller
```

#### `app.MapControllers()`

```csharp
app.MapControllers();
```

- ทำงานหลัง `builder.Build()`
- นำ Route ที่ประกาศด้วย Attribute ใน Controller เข้าสู่ Routing System
- ทำให้ Request สามารถค้นหา Controller Action ที่ตรงกันได้

จำง่าย ๆ ว่า:

```text
MapControllers() = เปิดใช้งาน Route ของ Controller
```

หากขาดคำสั่งใดคำสั่งหนึ่ง Controller API จะทำงานไม่ครบ

### `AddOpenApi()` และ `MapOpenApi()`

```csharp
builder.Services.AddOpenApi();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
```

OpenAPI เป็นเอกสารที่อธิบายว่า API มี Endpoint อะไร รับ Parameter แบบใด และคืน Response แบบใด เครื่องมือสร้าง API Documentation หรือ Client สามารถนำข้อมูลนี้ไปใช้งานต่อได้

### Middleware ใน Workshop นี้

```csharp
app.UseHttpsRedirection();
app.UseAuthorization();
```

- `UseHttpsRedirection()` ช่วย Redirect Request จาก HTTP ไป HTTPS ตาม Configuration
- `UseAuthorization()` เพิ่ม Authorization Middleware เข้าสู่ Pipeline

Workshop นี้ยังไม่มี `[Authorize]` หรือระบบ Login จึงยังไม่เห็นผลของ Authorization อย่างชัดเจน

---

## สร้าง EmployeesController

ไฟล์ `Controllers/EmployeesController.cs`:

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using workshop14_controller_api.Data;
using workshop14_controller_api.Models;

namespace workshop14_controller_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly AppDbContext _db;

    public EmployeesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<Employee>>> GetAll()
    {
        List<Employee> employees = await _db.Employees
            .OrderBy(employee => employee.Id)
            .ToListAsync();

        return Ok(employees);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Employee>> GetById(int id)
    {
        Employee? employee = await _db.Employees.FindAsync(id);

        if (employee is null)
        {
            return NotFound();
        }

        return Ok(employee);
    }
}
```

Method ที่รับ HTTP Request ภายใน Controller เรียกว่า **Action** ในตัวอย่างนี้มีสอง Action:

```text
EmployeesController
├── GetAll()
└── GetById(int id)
```

---

## ส่วนประกอบของ Controller

### ชื่อ `EmployeesController`

ASP.NET Core ใช้ Convention ว่าชื่อ Controller มักลงท้ายด้วยคำว่า `Controller`:

```text
Employees + Controller = EmployeesController
```

เมื่อใช้ Route Token `[controller]` Framework จะนำชื่อ Class มาตัดคำว่า `Controller` ด้านท้ายออก:

```text
EmployeesController → Employees
```

ดังนั้น Route นี้:

```csharp
[Route("api/[controller]")]
```

Route Token ที่ได้คือ `Employees` และ ASP.NET Core จับคู่ URL โดยไม่แยกตัวพิมพ์เล็ก-ใหญ่ เราจึงนิยมเรียก URL ด้วยตัวพิมพ์เล็กเป็น `/api/employees`

### `ControllerBase`

```csharp
public class EmployeesController : ControllerBase
```

`EmployeesController` สืบทอดความสามารถสำหรับ Web API จาก `ControllerBase` เช่น:

```csharp
Ok();
NotFound();
BadRequest();
CreatedAtAction();
```

สำหรับ Web API ที่ไม่ Render HTML View โดยทั่วไปใช้ `ControllerBase` ส่วน `Controller` มีความสามารถเกี่ยวกับ MVC View เพิ่มเข้ามา

### `[ApiController]`

```csharp
[ApiController]
```

Attribute นี้บอก ASP.NET Core ว่า Class นี้เป็น API Controller และเปิด Behavior ที่เหมาะกับ Web API เช่น:

- Infer แหล่งที่มาของ Parameter
- ตรวจสอบ Model Validation
- สร้าง `400 Bad Request` อัตโนมัติเมื่อ Model Validation ไม่ผ่าน
- กำหนดให้ใช้ Attribute Routing

### `[Route("api/[controller]")]`

กำหนด Base Route ให้ทุก Action ภายใน Controller โดย `[controller]` เป็น Route Token ไม่ใช่ข้อความธรรมดา

### `[HttpGet]`

ระบุว่า Action รับ HTTP GET และไม่มี Route ต่อท้าย Base Route:

```text
[Route("api/[controller]")] + [HttpGet]
                  ↓
         GET /api/employees
```

### `[HttpGet("{id:int}")]`

ระบุว่า Action รับ HTTP GET พร้อม Route Parameter ชื่อ `id`:

```text
[Route("api/[controller]")] + [HttpGet("{id:int}")]
                         ↓
              GET /api/employees/5
```

---

## Routing และ Model Binding

Routing กับ Model Binding ทำงานต่อกัน แต่ไม่ใช่สิ่งเดียวกัน

### 1. Routing เลือก Action

เมื่อ Client ส่ง Request:

```http
GET /api/employees/5
```

Routing จะตรวจสอบ URL และ HTTP Method เพื่อหา Action ที่ตรงกัน:

```csharp
[HttpGet("{id:int}")]
public async Task<ActionResult<Employee>> GetById(int id)
```

### 2. Model Binding แปลงค่า Parameter

ค่าจาก URL เริ่มต้นเป็นข้อความ จากนั้น Model Binding จะพยายามแปลงให้ตรงกับชนิดของ Parameter:

```text
"5" → int 5 → GetById(5)
```

### Route Parameter เป็น `int` เสมอหรือไม่

ไม่เสมอไป ชนิดข้อมูลขึ้นอยู่กับ Parameter ของ Action:

```csharp
GetById(int id)
GetById(Guid id)
GetByCode(string code)
```

### Route Constraint

ส่วน `:int` คือ Route Constraint:

```csharp
[HttpGet("{id:int}")]
```

หมายความว่า Route นี้จะ Match เฉพาะเมื่อ `id` มีรูปแบบเป็น Integer เท่านั้น

| Request | ผลของ Routing |
| --- | --- |
| `/api/employees/5` | Match `GetById(int id)` |
| `/api/employees/999` | Match `GetById(int id)` |
| `/api/employees/abc` | ไม่ Match และได้ `404 Not Found` |

> Route Constraint ใช้ช่วยเลือก Route ไม่ใช่การตรวจสอบ Business Rule เช่น `id` ต้องมากกว่า `0`

### ชื่อ Route Parameter ควรตรงกับชื่อ Method Parameter

ควรเขียนให้ชื่อเหมือนกัน:

```csharp
[HttpGet("{id:int}")]
public async Task<ActionResult<Employee>> GetById(int id)
```

`{id}` ใน Route จึงถูก Bind เข้า `int id` ได้อย่างชัดเจน

---

## Dependency Injection

### ลงทะเบียน `AppDbContext`

ใน `Program.cs`:

```csharp
builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlServer(connectionString)
);
```

คำสั่งนี้ลงทะเบียน `AppDbContext` ใน Dependency Injection Container

### รับ `AppDbContext` ผ่าน Constructor

ใน `EmployeesController`:

```csharp
private readonly AppDbContext _db;

public EmployeesController(AppDbContext db)
{
    _db = db;
}
```

เมื่อมี Request เข้ามา ASP.NET Core ต้องสร้าง `EmployeesController` จึงตรวจสอบ Constructor และพบว่าต้องใช้ `AppDbContext` จากนั้น DI Container จะสร้างและส่ง Object ที่ลงทะเบียนไว้เข้ามาให้

```text
Request เข้ามา
     ↓
ASP.NET Core สร้าง EmployeesController
     ↓
Constructor ต้องการ AppDbContext
     ↓
DI Container สร้าง AppDbContext
     ↓
ส่ง AppDbContext เข้า Constructor
     ↓
เก็บ Reference ไว้ใน _db
```

จึงไม่ต้องเขียน `new AppDbContext(...)` เอง

### ทำไมต้องเก็บไว้ใน `_db`

Parameter `db` ใช้งานได้เฉพาะภายใน Constructor แต่ Action หลายตัวต้องใช้ Database จึงเก็บ Reference ไว้ใน Field:

```csharp
private readonly AppDbContext _db;
```

`readonly` หมายความว่าหลังจากกำหนดค่าใน Constructor แล้ว Field นี้ไม่ควรถูกเปลี่ยนไปอ้างถึง `AppDbContext` ตัวอื่น

### Scoped Lifetime

`AddDbContext<T>()` ลงทะเบียน DbContext แบบ Scoped เป็นค่าเริ่มต้น โดยทั่วไปหนึ่ง HTTP Request จะใช้ DbContext หนึ่งชุด:

```text
Request #1 → EmployeesController → AppDbContext A
Request จบ → Scope จบ

Request #2 → EmployeesController → AppDbContext B
Request จบ → Scope จบ
```

ช่วยป้องกันไม่ให้ Change Tracker ของ Request ก่อนหน้าปะปนกับ Request ถัดไป

---

## ActionResult และ HTTP Status Code

### ทำไมไม่คืน `Employee` โดยตรง

Action สำหรับค้นหาด้วย ID มีผลลัพธ์ได้มากกว่าหนึ่งแบบ:

- พบข้อมูล → `200 OK` พร้อม `Employee`
- ไม่พบข้อมูล → `404 Not Found`

จึงใช้:

```csharp
Task<ActionResult<Employee>>
```

`ActionResult<Employee>` รองรับทั้งข้อมูลชนิด `Employee` และ HTTP Result:

```csharp
return employee;
return Ok(employee);
return NotFound();
return BadRequest();
```

ส่วน `Task<...>` แสดงว่า Method ทำงานแบบ Asynchronous และจะได้ผลลัพธ์หลัง `await` ทำงานเสร็จ

### เปรียบเทียบชนิด Return Type

| Return Type | เหมาะกับกรณี |
| --- | --- |
| `Employee` หรือ `List<Employee>` | มี Success Result รูปแบบเดียวชัดเจน |
| `IActionResult` | ต้องคืน HTTP Result หลายรูปแบบ แต่ Signature ไม่ระบุชนิด Success Body |
| `ActionResult<T>` | ต้องคืนทั้งข้อมูลชนิด `T` และ HTTP Result หลายรูปแบบ |

### Status Code ต้องสอดคล้องกับเหตุการณ์

| Status Code | ใช้เมื่อ |
| --- | --- |
| `200 OK` | Request สำเร็จและมีข้อมูลตอบกลับ |
| `201 Created` | สร้าง Resource ใหม่สำเร็จ เช่น `POST /api/employees` |
| `400 Bad Request` | Request หรือข้อมูลที่ส่งมาไม่ถูกต้อง |
| `404 Not Found` | ไม่พบ Route หรือ Resource ที่ต้องการ |
| `500 Internal Server Error` | Server เกิดข้อผิดพลาดที่ไม่ได้จัดการ |

ไม่ควรคืน `201 Created` จาก `GET` เพราะ Request ไม่ได้สร้าง Resource ใหม่ และโดยทั่วไปไม่ควร `catch` ทุก Exception ในทุก Controller เพื่อคืน `500` เอง ระบบจริงมักจัดการด้วย Global Exception Handler

---

## ลำดับการทำงานของ Request

ตัวอย่าง Request:

```http
GET /api/employees/5
```

ลำดับการทำงานโดยย่อ:

```text
Client
  ↓
GET /api/employees/5
  ↓
ASP.NET Core Middleware Pipeline
  ↓
Routing
  ↓
[Route("api/[controller]")] + [HttpGet("{id:int}")]
  ↓
Model Binding: "5" → int 5
  ↓
EmployeesController.GetById(5)
  ↓
AppDbContext จาก Constructor Injection
  ↓
EF Core → SQL Server
  ↓
พบ Employee หรือได้ null
  ├── null → 404 Not Found
  └── พบข้อมูล → 200 OK + Employee
                         ↓
                  JSON Serialization
                         ↓
                   HTTP Response
```

Controller ควรทำหน้าที่อยู่บริเวณขอบเขต HTTP เช่น รับ Request, ตรวจ Input, เลือก Response และส่งต่องาน Business Logic ให้ Service เมื่อระบบมีขนาดใหญ่ขึ้น ไม่ควรรวม Business Logic ที่ซับซ้อนทั้งหมดไว้ใน Controller

---

## การรันและทดสอบ API

### 1. รันโปรเจกต์

จากโฟลเดอร์ `phase-02/workshop14_controller_api`:

```bash
dotnet restore
dotnet run --launch-profile http
```

โปรไฟล์ `http` กำหนด URL ไว้ที่ `http://localhost:5203`

### 2. ทดสอบด้วยไฟล์ `.http`

```http
@workshop14_controller_api_HostAddress = http://localhost:5203

### อ่านพนักงานทั้งหมด
GET {{workshop14_controller_api_HostAddress}}/api/employees
Accept: application/json

### อ่านพนักงานตาม ID
GET {{workshop14_controller_api_HostAddress}}/api/employees/1
Accept: application/json

### ทดสอบ Route Constraint
GET {{workshop14_controller_api_HostAddress}}/api/employees/abc
Accept: application/json
```

ไวยากรณ์ตัวแปรในไฟล์ `.http` ต้องมีวงเล็บปีกกาสองชั้นพอดี:

```http
{{workshop14_controller_api_HostAddress}}
```

หากเขียนวงเล็บเกินหรือขาด Request จะทำงานไม่ถูกต้อง

### 3. ผลลัพธ์ที่ควรได้

#### `GET /api/employees`

ได้ `200 OK` พร้อม Array ของ Employee ตัวอย่างเช่น:

```json
[
  {
    "id": 1,
    "employeeCode": "EMP001",
    "fullName": "Example Employee",
    "department": "IT",
    "isActive": true
  }
]
```

#### `GET /api/employees/1`

- พบข้อมูล → `200 OK`
- ไม่พบ Employee ที่มี ID ดังกล่าว → `404 Not Found`

#### `GET /api/employees/abc`

ได้ `404 Not Found` เพราะค่า `abc` ไม่ผ่าน Route Constraint `{id:int}` ทำให้ Routing ไม่เลือก `GetById()`

### Checklist เมื่อเรียก API ไม่ได้

- Application กำลังทำงานอยู่หรือไม่
- URL และ Port ตรงกับ `launchSettings.json` หรือไม่
- Connection String ตรงกับ SQL Server ในเครื่องหรือไม่
- SQL Server กำลังทำงานและมี Database ที่ต้องการหรือไม่
- เขียนตัวแปรในไฟล์ `.http` เป็น `{{ชื่อตัวแปร}}` ถูกต้องหรือไม่
- เรียก HTTP หรือ HTTPS ตรงกับ Launch Profile หรือไม่

---

## เปรียบเทียบ Minimal API กับ Controller API

### Minimal API

```csharp
app.MapGet(
    "/api/employees/{id:int}",
    async (int id, AppDbContext db) =>
    {
        Employee? employee = await db.Employees.FindAsync(id);

        return employee is null
            ? Results.NotFound()
            : Results.Ok(employee);
    }
);
```

### Controller API

```csharp
[HttpGet("{id:int}")]
public async Task<ActionResult<Employee>> GetById(int id)
{
    Employee? employee = await _db.Employees.FindAsync(id);

    if (employee is null)
    {
        return NotFound();
    }

    return Ok(employee);
}
```

### สิ่งที่ไม่เปลี่ยน

- HTTP Method และ URL ที่ Client เรียก
- การใช้ EF Core และการ Query Database
- รูปแบบ JSON Response
- แนวคิดของ Dependency Injection

### สิ่งที่เปลี่ยน

| Minimal API | Controller API |
| --- | --- |
| ประกาศ Endpoint ด้วย `app.MapGet()` | ประกาศ Action ด้วย `[HttpGet]` |
| Route อยู่ใน `Program.cs` | Route อยู่ใน Controller |
| Inject Service ผ่าน Lambda Parameter | Inject Service ผ่าน Constructor |
| ใช้ `Results.Ok()` | ใช้ `Ok()` จาก `ControllerBase` |
| เหมาะกับ API ขนาดเล็กหรือเรียบง่าย | เหมาะกับระบบที่ต้องแบ่งโครงสร้างชัดเจน |

ทั้งสองรูปแบบสามารถใช้พัฒนา API จริงได้ การเลือกใช้ขึ้นอยู่กับขนาดของระบบ รูปแบบทีม และความซับซ้อนของ Application

---

## แบบทบทวน

ลองตอบคำถามต่อไปนี้ก่อนเปิดดูคำตอบ:

1. `AddControllers()` กับ `MapControllers()` ต่างกันอย่างไร
2. เพราะเหตุใด `[controller]` จึงกลายเป็น `employees`
3. `[HttpGet]` กับ `[HttpGet("{id:int}")]` ต่างกันอย่างไร
4. Route Parameter เป็น `int` เสมอหรือไม่
5. ทำไม Web API จึงสืบทอดจาก `ControllerBase`
6. `AppDbContext` เข้ามาอยู่ใน `_db` ได้อย่างไรโดยไม่ใช้ `new`
7. ทำไม `GetById()` ใช้ `ActionResult<Employee>` แทน `Employee`
8. `/api/employees/abc` ได้ `404` เพราะอะไร

<details>
<summary>ดูแนวคำตอบ</summary>

1. `AddControllers()` ลงทะเบียน Service ที่ Controller ต้องใช้ ส่วน `MapControllers()` นำ Route ของ Controller เข้าสู่ Routing System
2. Framework นำชื่อ `EmployeesController` มาตัดคำว่า `Controller` ด้านท้ายออก
3. ตัวแรกใช้ Base Route โดยไม่มีค่าต่อท้าย ส่วนตัวที่สองต้องมี Route Parameter ซึ่งมีรูปแบบเป็น Integer
4. ไม่เสมอ ชนิดขึ้นอยู่กับ Parameter และ Route Constraint ที่กำหนด
5. เพื่อใช้ความสามารถของ Web API เช่น `Ok()`, `NotFound()` และ `BadRequest()` โดยไม่เพิ่มส่วน MVC View ที่ไม่จำเป็น
6. `AddDbContext()` ลงทะเบียนไว้ใน DI Container และ Framework ส่งให้ผ่าน Constructor Injection
7. เพราะ Action อาจคืนทั้งข้อมูล `Employee` และ HTTP Result เช่น `404 Not Found`
8. ค่า `abc` ไม่ผ่าน `{id:int}` จึงไม่มี Route ที่ Match Request นี้

</details>

## สรุป

หัวใจของ Workshop นี้คือ Flow ต่อไปนี้:

```text
AddControllers()
      ↓
ลงทะเบียนระบบ Controller
      ↓
MapControllers()
      ↓
เปิดใช้งาน Attribute Routes
      ↓
Routing เลือก Controller Action
      ↓
Model Binding แปลง Parameter
      ↓
DI ส่ง AppDbContext เข้า Controller
      ↓
EF Core อ่านข้อมูลจาก SQL Server
      ↓
ActionResult<T> สร้าง HTTP Response
```

แนวคิดสำคัญที่ควรจำ:

- Controller ช่วยจัดกลุ่ม Action ที่เกี่ยวข้องกัน
- `[Route]` กำหนด Base Route และ `[HttpGet]` กำหนด HTTP Method ของ Action
- Route Constraint ช่วย Routing เลือก Action ที่เหมาะสม
- Model Binding แปลงค่าจาก HTTP Request เป็น C# Parameter
- Dependency Injection จัดหา Dependency โดยไม่ต้องสร้างด้วย `new`
- `ActionResult<T>` รองรับทั้งข้อมูลชนิด `T` และ HTTP Status Code หลายรูปแบบ
- `DbContext` มี Scoped Lifetime โดยค่าเริ่มต้นเมื่อใช้ `AddDbContext()`

เมื่อเข้าใจภาพรวมนี้แล้ว ขั้นถัดไปคือการเพิ่ม `POST`, `PUT`, `DELETE`, DTO, Validation และแยก Business Logic ออกจาก Controller ไปไว้ใน Service Layer

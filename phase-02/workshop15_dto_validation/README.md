# Workshop 15: DTO + Validation

เรียนรู้การแยก **ข้อมูลของ Database** ออกจาก **ข้อมูลที่รับและส่งผ่าน API** ต่อจาก [Workshop 14: Controller API](../workshop14_controller_api/README.md) พร้อมตรวจสอบข้อมูลตั้งแต่รับ JSON จนถึงบันทึกลง SQL Server

> **แนวคิดหลัก:** Entity คือรูปแบบข้อมูลของ Database, Request DTO คือข้อมูลที่ Client กำหนดได้ และ Response DTO คือข้อมูลที่ API เปิดเผยให้ Client เห็น
>
> Workshop นี้ใช้ .NET 10, ASP.NET Core Controller, Entity Framework Core และ SQL Server

## เป้าหมายของ Workshop

- แยก `Employee` Entity ออกจาก Request และ Response DTO
- ใช้ `[Required]` และ `[StringLength]` ตรวจสอบข้อมูลขาเข้า
- เข้าใจ Model Binding และการตอบ `400 Bad Request` อัตโนมัติด้วย `[ApiController]`
- ตรวจสอบ `EmployeeCode` ซ้ำและคืน Error ที่ระบุชื่อ Field ได้
- Mapping ข้อมูลระหว่าง DTO กับ Entity และใช้ LINQ Projection สำหรับ GET
- คืน `201 Created` พร้อม `Location` Header หลังสร้างข้อมูลสำเร็จ

## สารบัญ

| ช่วง | เนื้อหา |
| --- | --- |
| **ทำความเข้าใจ DTO** | [1. ปัญหาของ Entity](#part-01) · [2. DTO คืออะไร](#part-02) · [3. Entity กับ DTO](#part-03) · [4. Request กับ Response](#part-04) |
| **เตรียมโปรเจกต์** | [5. โครงสร้างโปรเจกต์](#part-05) · [6. CreateEmployeeRequest](#part-06) |
| **ตรวจสอบข้อมูลขาเข้า** | [7. Required](#part-07) · [8. StringLength](#part-08) · [9. Validation อยู่ที่ไหน](#part-09) · [10. Model Binding](#part-10) · [11. ApiController](#part-11) · [12. ข้อมูลไม่ผ่าน](#part-12) |
| **ตรวจสอบข้อมูลซ้ำ** | [13. Validation สามชั้น](#part-13) · [14. เช็ก Duplicate](#part-14) · [15. ValidationProblem](#part-15) |
| **Mapping และ Response** | [16. EmployeeResponse](#part-16) · [17. DTO → Entity](#part-17) · [18. Entity → DTO](#part-18) · [19. CreatedAtAction](#part-19) · [20. nameof](#part-20) · [21. GET Projection](#part-21) · [22. Flow ของ GET](#part-22) |
| **ลงมือทำ** | [23. Create Skeleton](#part-23) · [24. FromBody](#part-24) · [25. ประเภท Error](#part-25) · [26. โจทย์และกรณีทดสอบ](#part-26) · [27. GET By ID](#part-27) · [28. ตรวจโครงสร้าง](#part-28) · [29. ทบทวนความเข้าใจ](#part-29) |

## API ที่สร้าง

| Method | Endpoint | ข้อมูลเข้า | ผลลัพธ์สำเร็จ | กรณีไม่สำเร็จที่ฝึก |
| --- | --- | --- | --- | --- |
| `GET` | `/api/employees` | — | `200 OK` + รายการ `EmployeeResponse` | — |
| `GET` | `/api/employees/{id}` | `id` จาก Route | `200 OK` + `EmployeeResponse` | `404 Not Found` เมื่อไม่พบข้อมูล |
| `POST` | `/api/employees` | `CreateEmployeeRequest` จาก Body | `201 Created` + `EmployeeResponse` | `400 Bad Request` เมื่อข้อมูลไม่ผ่านหรือรหัสซ้ำ |

---

<a id="part-01"></a>

## 1. ปัญหาของการใช้ Entity เป็น Request โดยตรง

ตอนนี้เรามี Entity ที่ใช้กับ EF Core และตาราง `Employees`:

```csharp
public class Employee
{
    public int Id { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Department { get; set; }
    public bool IsActive { get; set; } = true;
}
```

ถ้ารับ Entity โดยตรงใน POST:

```csharp
[HttpPost]
public async Task<ActionResult<Employee>> Create(Employee employee)
{
    _db.Employees.Add(employee);
    await _db.SaveChangesAsync();

    return Ok(employee);
}
```

Client สามารถส่ง Property ของ Entity มาด้วยได้ เช่น:

```json
{
  "id": 999,
  "employeeCode": "260129",
  "fullName": "Jirayu",
  "department": "MIS",
  "isActive": false
}
```

แต่เราอาจต้องการให้ Database สร้าง `Id` และให้ Server กำหนด `IsActive` เอง การรับ Entity จึงเปิดให้ Client ส่งข้อมูลที่เกินขอบเขตของการสร้างพนักงานได้

> **ประเด็นที่ต้องคิด:** Property ที่ Database ต้องใช้ ไม่จำเป็นต้องเป็น Property ที่ Client มีสิทธิ์กำหนด

<a id="part-02"></a>

## 2. DTO คืออะไร?

**DTO — Data Transfer Object** คือ Class ที่ออกแบบมาเพื่อขนข้อมูลระหว่างระบบ ใน Workshop นี้ใช้เป็นข้อมูลขาเข้าและขาออกของ API

```mermaid
flowchart LR
    Client["Client"] -->|JSON Request| Request["CreateEmployeeRequest"]
    Request --> Controller["Controller"]
    Controller -->|Mapping| Entity["Employee Entity"]
    Entity <-->|EF Core| DB[(SQL Server)]
    Entity -->|Mapping| Response["EmployeeResponse"]
    Response -->|JSON Response| Client
```

DTO ไม่ใช่ Feature พิเศษของ C# หรือ ASP.NET Core แต่เป็น Class ธรรมดาที่มีหน้าที่ชัดเจน:

```csharp
public class CreateEmployeeRequest
{
}
```

<a id="part-03"></a>

## 3. Entity กับ DTO ต่างกันตรงไหน?

| ประเภท | คำถามที่ใช้ในการออกแบบ | ตัวอย่าง |
| --- | --- | --- |
| **Entity** | Database ต้องจัดเก็บข้อมูลอะไร? | `Employee` |
| **Request DTO** | Client สามารถส่งอะไรเข้ามาได้? | `CreateEmployeeRequest` |
| **Response DTO** | API อนุญาตให้ Client เห็นอะไร? | `EmployeeResponse` |

หนึ่ง Entity อาจมีหลาย DTO ตามการใช้งาน:

```text
Employee
├── CreateEmployeeRequest
├── UpdateEmployeeRequest
├── EmployeeResponse
└── EmployeeListResponse
```

Workshop นี้เริ่มจาก **`CreateEmployeeRequest`** และ **`EmployeeResponse`** ก่อน ยังไม่ต้องสร้าง DTO ทุกแบบ

<a id="part-04"></a>

## 4. ทำไมต้องแยก Request DTO กับ Response DTO?

เพราะข้อมูลที่ Client ส่งเข้ามาและข้อมูลที่ API ส่งกลับไม่จำเป็นต้องเหมือนกัน

**Request — Client ส่งข้อมูลสำหรับสร้างพนักงาน**

```json
{
  "employeeCode": "260500",
  "fullName": "Tony Developer",
  "department": "MIS"
}
```

**Response — API ส่งข้อมูลหลังบันทึกสำเร็จ**

```json
{
  "id": 5,
  "employeeCode": "260500",
  "fullName": "Tony Developer",
  "department": "MIS",
  "isActive": true
}
```

| Property | Request | Response | ผู้กำหนดค่าเมื่อสร้าง |
| --- | :---: | :---: | --- |
| `Id` | — | ✓ | Database |
| `EmployeeCode` | ✓ | ✓ | Client |
| `FullName` | ✓ | ✓ | Client |
| `Department` | ✓ | ✓ | Client; ไม่ระบุก็ได้ |
| `IsActive` | — | ✓ | Server |

การแยกหน้าที่นี้คือการกำหนด **API Contract** ว่า Client ส่งอะไรได้และจะได้รับอะไรกลับมา

---

<a id="part-05"></a>

## 5. โครงสร้างโปรเจกต์

สร้างโปรเจกต์ใหม่ หรือคัดลอกพื้นฐานจาก Workshop 14 มาเป็น `workshop15_dto_validation` หากเริ่มใหม่ให้รันจากโฟลเดอร์ `phase-02`:

```powershell
dotnet new webapi --use-controllers -n workshop15_dto_validation -f net10.0
```

> หากมีโปรเจกต์ Workshop 15 อยู่แล้ว ให้ทำต่อในโปรเจกต์เดิมได้เลย และใช้การตั้งค่า EF Core / SQL Server จาก Workshop 14

```text
workshop15_dto_validation/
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
├── appsettings.json
└── Program.cs
```

- `Models/` เก็บ Entity สำหรับ Database
- `Dtos/` เก็บรูปแบบข้อมูลสำหรับ HTTP Request / Response

<a id="part-06"></a>

## 6. สร้าง CreateEmployeeRequest

ไฟล์: [Dtos/Employee/CreateEmployeeRequest.cs](Dtos/Employee/CreateEmployeeRequest.cs)

```csharp
using System.ComponentModel.DataAnnotations;

namespace workshop15_dto_validation.Dtos.Employee;

public class CreateEmployeeRequest
{
    [Required]
    [StringLength(20)]
    public string EmployeeCode { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Department { get; set; }
}
```

Attribute เหล่านี้มาจาก **DataAnnotations** และใช้ประกาศกฎตรวจสอบข้อมูล:

| Field | ต้องมีค่า | ความยาวสูงสุด |
| --- | :---: | ---: |
| `EmployeeCode` | ✓ | 20 ตัวอักษร |
| `FullName` | ✓ | 100 ตัวอักษร |
| `Department` | — | 50 ตัวอักษร |

<a id="part-07"></a>

## 7. `[Required]` คืออะไร?

```csharp
[Required]
public string EmployeeCode { get; set; } = string.Empty;
```

เป็น Validation Attribute ที่ประกาศว่า `EmployeeCode` ต้องมีค่า เช่น Request นี้ไม่มี `employeeCode`:

```json
{
  "fullName": "Tony"
}
```

เมื่อสร้าง DTO แล้ว `EmployeeCode` ยังคงเป็น `string.Empty` จึงไม่ผ่าน `[Required]`

<a id="part-08"></a>

## 8. `[StringLength]` คืออะไร?

```csharp
[StringLength(20)]
public string EmployeeCode { get; set; } = string.Empty;
```

หมายความว่า `EmployeeCode` มีความยาวได้ **สูงสุด 20 ตัวอักษร** หากส่งยาวกว่านี้จะไม่ผ่าน Validation

ควรกำหนดความยาวให้สอดคล้องกับ Schema ของ Database เช่น หากคอลัมน์รองรับ `VARCHAR(20)` ก็ควรตรวจจับข้อมูลที่ยาวเกินตั้งแต่ API ก่อนบันทึก

> `[StringLength]` บน DTO ใช้ตรวจสอบข้อมูลขาเข้า การกำหนดขนาดคอลัมน์ใน Database ต้องดูแลผ่าน Schema หรือ EF Core Mapping แยกต่างหาก

<a id="part-09"></a>

## 9. ทำไม Validation อยู่ที่ DTO ไม่ใช่ Entity?

เราสามารถใส่ DataAnnotations บน Entity ได้ แต่ Attribute บางตัวอาจเกี่ยวข้องทั้ง **API Validation** และ **EF Core Mapping** ทำให้ความรับผิดชอบเริ่มปนกัน

เมื่อใส่ไว้บน `CreateEmployeeRequest` หน้าที่จะชัดเจนว่า:

> กฎนี้ใช้ตรวจสอบข้อมูลที่ Client ส่งเข้ามาเพื่อสร้างพนักงาน

ส่วน Entity และ Database ยังคงต้องมีกฎการจัดเก็บข้อมูลของตัวเองตามความเหมาะสม

<a id="part-10"></a>

## 10. Model Binding + Validation ทำงานตอนไหน?

Client ส่ง JSON มาที่ API:

```http
POST /api/employees
Content-Type: application/json

{
  "employeeCode": "260500",
  "fullName": "Tony Developer",
  "department": "MIS"
}
```

Action รับข้อมูลผ่าน DTO:

```csharp
[HttpPost]
public async Task<ActionResult<EmployeeResponse>> Create(
    [FromBody] CreateEmployeeRequest request)
{
    // ทำงานกับ request ที่ผ่าน Input Validation แล้ว
}
```

แผนภาพนี้แสดงทั้งจุดที่ Framework ตรวจข้อมูลและจุดที่ Action ตรวจรหัสซ้ำ:

```mermaid
flowchart TD
    JSON["JSON Request Body"] --> Binding["Model Binding / อ่าน JSON เป็น DTO"]
    Binding --> Input{"Binding และ DataAnnotations ผ่านหรือไม่?"}
    Input -->|ไม่ผ่าน| Auto400["400 Bad Request อัตโนมัติ"]
    Input -->|ผ่าน| Action["เข้า Controller Action"]
    Action --> Duplicate{"EmployeeCode ซ้ำหรือไม่?"}
    Duplicate -->|ซ้ำ| Problem["400 จาก ValidationProblem"]
    Duplicate -->|ไม่ซ้ำ| Map["Mapping DTO เป็น Employee"]
    Map --> Save["บันทึกผ่าน EF Core / Database Constraints"]
    Save -->|สำเร็จ| Created["201 Created + EmployeeResponse"]
```

**Controller Action ไม่ได้ Parse JSON เอง** — ASP.NET Core อ่าน JSON เป็น C# Object และตรวจสอบ Model ก่อนเรียก Action ตามการตั้งค่าของ `[ApiController]`

<a id="part-11"></a>

## 11. `[ApiController]` เข้ามาช่วยตรงไหน?

```csharp
[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    // Actions
}
```

เมื่อใช้พฤติกรรมปกติของ `[ApiController]` หาก Model Validation ไม่ผ่าน Framework จะตอบ **`400 Bad Request`** พร้อมรายละเอียด Validation Errors ให้โดยอัตโนมัติ ก่อนเข้า Action

จึงไม่ต้องเขียนส่วนนี้เองที่ต้น Action:

```csharp
if (!ModelState.IsValid)
{
    return BadRequest(ModelState);
}
```

> Automatic 400 ดูแลข้อผิดพลาดจาก Model Binding และ Input Validation ส่วนการตรวจรหัสซ้ำที่เขียนภายใน Action ต้องคืนผลลัพธ์เอง

<a id="part-12"></a>

## 12. ลองส่งข้อมูลผิด

```json
{
  "employeeCode": "",
  "fullName": ""
}
```

ทั้งสอง Field ไม่ผ่าน `[Required]` จึงได้ `400 Bad Request` และไม่เข้า `Create()` ภายใต้พฤติกรรมปกติของ `[ApiController]`

ตัวอย่างเฉพาะส่วน `errors` ใน Response:

```json
{
  "errors": {
    "EmployeeCode": [
      "The EmployeeCode field is required."
    ],
    "FullName": [
      "The FullName field is required."
    ]
  }
}
```

ข้อความและรายละเอียดอื่นใน Response อาจต่างกันตามการตั้งค่า แต่สิ่งที่ควรตรวจคือ **Status Code และ Field ที่ไม่ผ่าน**

---

<a id="part-13"></a>

## 13. Validation สามชั้นที่ควรแยก

| ชั้น | ตรวจอะไร | ตัวอย่าง | ใช้อะไรตรวจ |
| --- | --- | --- | --- |
| **1. Input Validation** | รูปแบบและค่าของข้อมูลขาเข้า | รหัสห้ามว่าง, ชื่อยาวไม่เกิน 100 ตัวอักษร | DataAnnotations บน Request DTO |
| **2. Business / Data Validation** | กฎที่ต้องใช้บริบทหรือข้อมูลปัจจุบัน | รหัสพนักงานนี้มีอยู่แล้วหรือไม่ | Query เช่น `AnyAsync()` |
| **3. Database Constraint** | ความถูกต้องของข้อมูลเมื่อบันทึกจริง | รหัสพนักงานต้องไม่ซ้ำ | Unique Constraint / Unique Index |

ทั้งสามชั้นทำงานเสริมกัน เช่น การเช็กซ้ำด้วย `AnyAsync()` ช่วยให้ส่ง Error ที่เข้าใจง่าย แต่ Database ยังควรมีข้อกำหนด Unique เพื่อป้องกันการบันทึกรหัสซ้ำจริง

> ข้อกำหนด Unique เป็นสิ่งที่ควรตรวจสอบใน Schema จริง การใส่ `[Required]` หรือ `[StringLength]` บน DTO ไม่ได้สร้างข้อกำหนดนี้ให้ Database

<a id="part-14"></a>

## 14. ทำไมเช็ก Duplicate ด้วย Validation Attribute ไม่พอ?

`[Required]` บอกได้ว่ามีค่าหรือไม่ แต่ไม่รู้ว่า `EmployeeCode = "260129"` มีอยู่ใน Database แล้วหรือยัง จึงต้อง Query เพิ่มใน Action:

```csharp
bool exists = await _db.Employees
    .AnyAsync(e => e.EmployeeCode == request.EmployeeCode);

if (exists)
{
    ModelState.AddModelError(
        nameof(request.EmployeeCode),
        "Employee code already exists."
    );

    return ValidationProblem(ModelState);
}
```

1. `AnyAsync()` ตรวจว่ามีรหัสนี้อยู่แล้วหรือไม่
2. `ModelState.AddModelError()` ผูก Error กับ Field `EmployeeCode`
3. `ValidationProblem(ModelState)` ส่งรายละเอียด Error กลับให้ Client

<a id="part-15"></a>

## 15. ทำไมไม่ใช้ `BadRequest("Employee exists")` ไปเลย?

ใช้ได้ แต่รูปแบบข้อมูลที่ Client ได้รับต่างกัน:

| วิธี | ข้อมูล Error | เหมาะกับ |
| --- | --- | --- |
| `BadRequest("Employee already exists")` | ข้อความทั่วไป | แจ้งข้อความที่ไม่ได้จัดกลุ่มตาม Field |
| `ValidationProblem(ModelState)` | รายละเอียด Validation แยกตาม Field | แสดง Error ใต้ช่องกรอกข้อมูล |

ตัวอย่างเฉพาะส่วน `errors` ของ Validation Problem:

```json
{
  "errors": {
    "EmployeeCode": [
      "Employee code already exists."
    ]
  }
}
```

Frontend จึงรู้ว่า Error นี้ควรแสดงใต้ช่อง `EmployeeCode`

---

<a id="part-16"></a>

## 16. สร้าง EmployeeResponse

ไฟล์: [Dtos/Employee/EmployeeResponse.cs](Dtos/Employee/EmployeeResponse.cs)

```csharp
namespace workshop15_dto_validation.Dtos.Employee;

public class EmployeeResponse
{
    public int Id { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Department { get; set; }
    public bool IsActive { get; set; }
}
```

แม้ Property จะคล้าย `Employee` แต่หน้าที่ต่างกัน: `Employee` เป็น Entity ส่วน `EmployeeResponse` เป็น HTTP Response Contract

ในอนาคต Entity อาจเพิ่ม `CreatedAt`, `InternalNote`, `Salary` หรือ `PasswordHash` โดยไม่จำเป็นต้องเพิ่มทุก Field ลงใน Response DTO ตามไปด้วย

<a id="part-17"></a>

## 17. Mapping DTO → Entity

`CreateEmployeeRequest` ไม่ใช่ `Employee` จึงนำไปเพิ่มใน `DbSet<Employee>` โดยตรงไม่ได้:

```csharp
// ใช้ไม่ได้ เพราะชนิดข้อมูลไม่ตรงกัน
_db.Employees.Add(request);
```

ต้อง Mapping เป็น Entity ก่อน:

```csharp
Employee employee = new Employee
{
    EmployeeCode = request.EmployeeCode,
    FullName = request.FullName,
    Department = request.Department,
    IsActive = true
};
```

**Server กำหนด `IsActive = true` เอง** ส่วน Request DTO ไม่มี Property นี้ให้ใช้ Mapping จาก Client

ใน Entity ปัจจุบันมีค่าเริ่มต้น `IsActive = true` อยู่แล้ว จึงสามารถใช้ค่าเริ่มต้นนั้นได้เช่นกัน

<a id="part-18"></a>

## 18. Mapping Entity → Response DTO

หลังบันทึกสำเร็จ Database สร้าง `Id` และ EF Core นำค่ากลับมาใส่ใน Entity:

```csharp
_db.Employees.Add(employee);
await _db.SaveChangesAsync();

EmployeeResponse response = new EmployeeResponse
{
    Id = employee.Id,
    EmployeeCode = employee.EmployeeCode,
    FullName = employee.FullName,
    Department = employee.Department,
    IsActive = employee.IsActive
};
```

ภาพรวมการสร้างพนักงานเมื่อข้อมูลผ่าน Validation และรหัสไม่ซ้ำ:

```mermaid
sequenceDiagram
    participant Client
    participant API as ASP.NET Core
    participant Controller as EmployeesController
    participant DB as SQL Server / EF Core

    Client->>API: POST JSON
    API->>API: อ่าน JSON เป็น DTO และตรวจ DataAnnotations
    API->>Controller: Create(CreateEmployeeRequest)
    Controller->>DB: AnyAsync ตรวจ EmployeeCode ซ้ำ
    DB-->>Controller: ไม่พบรหัสซ้ำ
    Controller->>Controller: Mapping Request DTO เป็น Employee
    Controller->>DB: Add และ SaveChangesAsync
    DB-->>Controller: บันทึกสำเร็จ พร้อม generated Id
    Controller->>Controller: Mapping Employee เป็น EmployeeResponse
    Controller-->>Client: 201 Created + Location + JSON
```

<a id="part-19"></a>

## 19. POST ควรตอบ Status Code อะไร?

เมื่อสร้าง Resource ใหม่สำเร็จ ให้ตอบ **`201 Created`** พร้อมข้อมูลที่สร้าง และระบุ URL ผ่าน `Location` Header ด้วย `CreatedAtAction()`:

```csharp
return CreatedAtAction(
    nameof(GetById),
    new { id = employee.Id },
    response
);
```

| Argument | หน้าที่ |
| --- | --- |
| `nameof(GetById)` | ชื่อ Action ที่ใช้อ่าน Resource ที่สร้างใหม่ |
| `new { id = employee.Id }` | Route Value ที่ใช้สร้าง URL |
| `response` | ข้อมูลใน Response Body |

ตัวอย่างเมื่อสร้างพนักงาน ID `7` สำเร็จ:

```http
HTTP/1.1 201 Created
Location: https://localhost:<port>/api/employees/7
Content-Type: application/json

{
  "id": 7,
  "employeeCode": "260500",
  "fullName": "Tony Developer",
  "department": "MIS",
  "isActive": true
}
```

`<port>` ให้ใช้ค่าที่แอปรันจริง ความหมายของ Response คือ **สร้างสำเร็จ และสามารถอ่าน Resource นี้ได้จาก URL ใน `Location`**

<a id="part-20"></a>

## 20. ทำไมใช้ `nameof(GetById)`?

```csharp
nameof(GetById)
```

Compiler ตรวจสอบชื่อ Method ให้ได้ และเมื่อใช้ Rename Refactoring ใน IDE ก็สามารถแก้ชื่อที่อ้างอิงตามไปด้วย จึงดูแลได้ง่ายกว่าการเขียน String `"GetById"` เอง

<a id="part-21"></a>

## 21. GET ก็ควรเปลี่ยนเป็น Response DTO

Workshop 14 ส่ง Entity ออกไปตรง ๆ ผ่าน `Ok(employee)` ส่วน Workshop นี้ให้คืน `EmployeeResponse` ทั้งการอ่านรายการและการอ่านตาม ID

สำหรับรายการ ใช้ LINQ Projection เพื่อเลือกข้อมูลเป็น DTO ตั้งแต่ Query:

```csharp
List<EmployeeResponse> employees = await _db.Employees
    .OrderBy(e => e.Id)
    .Select(e => new EmployeeResponse
    {
        Id = e.Id,
        EmployeeCode = e.EmployeeCode,
        FullName = e.FullName,
        Department = e.Department,
        IsActive = e.IsActive
    })
    .ToListAsync();

return Ok(employees);
```

EF Core สามารถแปลง `Select()` เป็น SQL Projection เพื่อเลือกเฉพาะ Column ที่ต้องการ เช่น:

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

ตัวอย่างนี้เลือก Field ที่มีอยู่ใน Entity ปัจจุบันทั้งหมด ประโยชน์จะชัดขึ้นเมื่อ Entity มี Column เพิ่ม แต่ Response ยังต้องการเพียงบางส่วน

<a id="part-22"></a>

## 22. Flow ของ GET เปลี่ยนอย่างไร?

| Workshop | เส้นทางข้อมูล | รูปแบบที่ส่งให้ Client |
| --- | --- | --- |
| **14: Controller API** | Database → `Employee` → JSON | ผูกกับ Entity โดยตรง |
| **15: DTO + Validation** | Database → Projection เป็น `EmployeeResponse` → JSON | กำหนดผ่าน Response DTO |

DTO ช่วยให้ API Contract ไม่ต้องเปลี่ยนตาม Entity ทุกครั้งที่โครงสร้าง Database เปลี่ยน

---

<a id="part-23"></a>

## 23. `Create()` Skeleton สำหรับฝึก

ลองเติมขั้นตอนด้วยตัวเองจากโครงนี้ โดยใช้ตัวอย่างในหัวข้อก่อนหน้าเป็นคำใบ้:

```csharp
[HttpPost]
public async Task<ActionResult<EmployeeResponse>> Create(
    [FromBody] CreateEmployeeRequest request)
{
    // 1. เช็ก EmployeeCode ซ้ำด้วย AnyAsync()

    // 2. ถ้าซ้ำ: เพิ่ม ModelState Error และ return ValidationProblem(...)

    // 3. Mapping request → Employee

    // 4. Add Entity เข้า DbSet

    // 5. SaveChangesAsync()

    // 6. Mapping Employee → EmployeeResponse

    // 7. return CreatedAtAction(...)
}
```

> โค้ดนี้เป็น Skeleton สำหรับเติม ยัง Compile ไม่ผ่านจนกว่าจะเขียนการทำงานและคืนค่าให้ครบ

<a id="part-24"></a>

## 24. Request Body เข้ามายังไง?

เมื่อ Controller มี `[ApiController]` และ DTO เป็น Complex Type ที่ไม่ได้ลงทะเบียนเป็น Service ตามการตั้งค่าปกติ ASP.NET Core สามารถอนุมานให้รับข้อมูลจาก Body ได้

จึงเขียน Signature ได้ทั้งสองแบบ:

**ให้ Framework อนุมานแหล่งข้อมูล**

```csharp
public async Task<ActionResult<EmployeeResponse>> Create(
    CreateEmployeeRequest request)
```

**ระบุแหล่งข้อมูลอย่างชัดเจน**

```csharp
public async Task<ActionResult<EmployeeResponse>> Create(
    [FromBody] CreateEmployeeRequest request)
```

ในกรณีนี้ผลลัพธ์เหมือนกัน แต่ `[FromBody]` ช่วยให้ผู้อ่านเห็นทันทีว่าข้อมูลมาจาก Request Body

<a id="part-25"></a>

## 25. แยก Validation Error ออกจาก Database Error

| เหตุการณ์ | ประเภท | แนวทางตอบกลับ |
| --- | --- | --- |
| `employeeCode` หรือ `fullName` ว่าง | Input Validation Error | `400 Bad Request` อัตโนมัติ |
| ตรวจพบ `EmployeeCode` ซ้ำใน Action | Business / Data Validation Error | `400` ผ่าน `ValidationProblem()` ตามโจทย์นี้ |
| อ่านข้อมูลตาม ID แล้วไม่พบ | Resource Not Found | `404 Not Found` |
| SQL Server ล่ม หรือ Connection Timeout | Server / Infrastructure Error | จัดการเป็น Server Error ผ่านระบบ Error Handling |

กรณี Database ติดต่อไม่ได้ Client ไม่ได้ส่งข้อมูลผิด จึงไม่ควรจัดทุก Database Error เป็น `400 Bad Request` เรื่อง Global Error Handling จะขยายในบทถัดไป

<a id="part-26"></a>

## 26. โจทย์ Workshop และกรณีทดสอบ

### งานที่ต้องทำ

1. สร้าง `CreateEmployeeRequest` พร้อม DataAnnotations
2. สร้าง `EmployeeResponse`
3. ปรับ `EmployeesController` ให้มี GET ทั้งสองแบบและ POST ตามตาราง API ด้านบน

**GET ทั้งสอง Action ต้องคืน Response DTO** ส่วน POST ต้องแยก Input Validation, การเช็กซ้ำ และ Mapping ให้ชัดเจน

### กรณีที่ 1: สร้างข้อมูลถูกต้อง

ใช้ `EmployeeCode` ที่ยังไม่มีใน Database:

```http
POST /api/employees
Content-Type: application/json

{
  "employeeCode": "260500",
  "fullName": "Tony Developer",
  "department": "MIS"
}
```

คาดหวัง `201 Created`, มี `Location` Header และ Body เป็น `EmployeeResponse` ที่มี `Id` และ `IsActive = true`

### กรณีที่ 2: รหัสพนักงานซ้ำ

ส่ง Request จากกรณีที่ 1 ซ้ำอีกครั้ง คาดหวัง `400 Bad Request` พร้อม Validation Problem ที่มี Error ของ `EmployeeCode`

### กรณีที่ 3: ข้อมูลไม่ผ่าน Required

```json
{
  "employeeCode": "",
  "fullName": ""
}
```

คาดหวัง `400 Bad Request` จาก `[ApiController]` โดยไม่เข้า `Create()`

### ตารางตรวจผลเพิ่มเติม

| กรณีทดสอบ | ผลลัพธ์ที่คาดหวัง |
| --- | --- |
| `EmployeeCode` ยาวเกิน 20 ตัวอักษร | `400` พร้อม Error ของ `EmployeeCode` |
| `FullName` ยาวเกิน 100 ตัวอักษร | `400` พร้อม Error ของ `FullName` |
| `Department` ยาวเกิน 50 ตัวอักษร | `400` พร้อม Error ของ `Department` |
| ไม่ส่ง `Department` และข้อมูลอื่นถูกต้อง โดยรหัสไม่ซ้ำ | `201 Created` |
| `GET /api/employees` | `200 OK` และ JSON Array; ถ้ายังไม่มีข้อมูลได้ `[]` |
| `GET /api/employees/{id}` โดยใช้ ID ที่สร้างสำเร็จ | `200 OK` และข้อมูลตรงกับที่สร้าง |
| `GET /api/employees/{id}` โดยใช้ ID ที่ไม่มีอยู่จริง | `404 Not Found` |

<a id="part-27"></a>

## 27. คำใบ้ GET By ID

ประกาศ Route และ Signature ได้ดังนี้:

```csharp
[HttpGet("{id:int}")]
public async Task<ActionResult<EmployeeResponse>> GetById([FromRoute] int id)
```

- `[HttpGet("{id:int}")]` จับคู่ Route ที่ส่วน `id` เป็นจำนวนเต็ม
- `[FromRoute]` รับค่า `id` จาก URL
- `Task<ActionResult<EmployeeResponse>>` รองรับงาน async และการคืนทั้ง DTO กับ HTTP Status เช่น `404`

รอบนี้ลองใช้ `Where()` → `Select()` → `FirstOrDefaultAsync()` เพื่อ Projection เป็น DTO ตั้งแต่ Query:

```csharp
EmployeeResponse? employee = await _db.Employees
    .Where(e => e.Id == id)
    .Select(e => new EmployeeResponse
    {
        Id = e.Id,
        EmployeeCode = e.EmployeeCode,
        FullName = e.FullName,
        Department = e.Department,
        IsActive = e.IsActive
    })
    .FirstOrDefaultAsync();
```

จากนั้นตรวจ `null` เพื่อคืน `NotFound()` หรือคืน `Ok(employee)` เมื่อพบข้อมูล

`FindAsync()` คืน Entity จึงต้อง Mapping เพิ่มหากใช้วิธีนั้น ส่วน Projection ข้างต้นคืน `EmployeeResponse` ตามที่ API ต้องการได้เลย

<a id="part-28"></a>

## 28. ตรวจโครงสร้างที่ควรได้

ตรวจเทียบกับ [โครงสร้างโปรเจกต์ในข้อ 5](#part-05) โดยเน้นไฟล์หลักเหล่านี้:

| ไฟล์ | หน้าที่ |
| --- | --- |
| [Controllers/EmployeesController.cs](Controllers/EmployeesController.cs) | รับ Request, เช็กซ้ำ, Mapping และคืน HTTP Response |
| [Dtos/Employee/CreateEmployeeRequest.cs](Dtos/Employee/CreateEmployeeRequest.cs) | กำหนดข้อมูลขาเข้าและ Input Validation |
| [Dtos/Employee/EmployeeResponse.cs](Dtos/Employee/EmployeeResponse.cs) | กำหนดข้อมูลที่ส่งออกให้ Client |
| [Models/Employee.cs](Models/Employee.cs) | Entity สำหรับจัดเก็บข้อมูลพนักงาน |
| [Data/AppDbContext.cs](Data/AppDbContext.cs) | เชื่อม Entity กับ EF Core และ Database |

<a id="part-29"></a>

## 29. ทบทวนความเข้าใจก่อนจบ Workshop

ลองอธิบายหน้าที่ของแต่ละขั้นตอนโดยไม่เปิดโค้ด:

```text
REQUEST
JSON → Model Binding → Request DTO → Input Validation
     → Business Validation → Entity → EF Core → SQL Server

RESPONSE
SQL Server → EF Core / Projection → Response DTO → JSON
```

### Checklist ก่อนส่งงาน

- [ ] อธิบายความต่างของ Entity, Request DTO และ Response DTO ได้
- [ ] Request DTO ไม่มี `Id` และ `IsActive` ให้ Client กำหนด
- [ ] `[Required]` และ `[StringLength]` ตรวจข้อมูลได้ตามกฎ
- [ ] ข้อมูลไม่ผ่าน Input Validation ได้ `400` อัตโนมัติก่อนเข้า Action
- [ ] รหัสซ้ำได้ Validation Problem ที่ระบุ Field `EmployeeCode`
- [ ] POST สร้างสำเร็จได้ `201 Created` พร้อม `Location` Header
- [ ] GET ทั้งสองแบบคืน Response DTO และ GET By ID คืน `404` เมื่อไม่พบ
- [ ] แยก Input Validation, Business Validation และ Database Constraint ได้

**ไฟล์หลักสำหรับ Review:** `EmployeesController.cs`, `CreateEmployeeRequest.cs`, `EmployeeResponse.cs` และ `Employee.cs`

หัวข้อ Review คือ DTO Boundary, DataAnnotations, Automatic 400, Duplicate Validation, Mapping และ `CreatedAtAction()` ก่อนเข้าสู่ **Workshop 16: Service + Repository** ซึ่งจะเริ่มแยกงาน Database ออกจาก Controller

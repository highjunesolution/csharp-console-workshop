# Phase 2 — Workshop 18: Search, Sorting & Pagination

> เปลี่ยน `GET /api/employees` จาก Endpoint ที่คืนข้อมูลทั้งหมด ให้รองรับการค้นหา เรียงลำดับ และแบ่งหน้าแบบที่ใช้กับ Data Table จริง

## สถานะ Source Code ปัจจุบัน

> [!WARNING]
> Sorting และ Pagination implementation ถูกต้องแล้ว แต่โปรเจกต์ยัง build ไม่ผ่านเพราะ `EmployeeService` เรียกชื่อ method เก่า 4 จุด ดูวิธีแก้ที่ [จุดที่ต้องแก้ก่อนรัน](#จุดที่ต้องแก้ก่อนรัน)

## สารบัญ

- [เป้าหมายของ Workshop](#เป้าหมายของ-workshop)
- [ปัญหาของการคืนข้อมูลทั้งหมด](#ปัญหาของการคืนข้อมูลทั้งหมด)
- [API Contract](#api-contract)
- [ภาพรวม Request Flow](#ภาพรวม-request-flow)
- [Query Request และ Model Binding](#query-request-และ-model-binding)
- [Validation](#validation)
- [PagedResult](#pagedresult)
- [ลำดับของ Query](#ลำดับของ-query)
- [IQueryable และ Deferred Execution](#iqueryable-และ-deferred-execution)
- [Search](#search)
- [Sorting](#sorting)
- [Pagination](#pagination)
- [AsNoTracking](#asnotracking)
- [Repository Implementation](#repository-implementation)
- [Service และ Layer Mapping](#service-และ-layer-mapping)
- [Controller](#controller)
- [Database Operations](#database-operations)
- [ทดลองเรียก API](#ทดลองเรียก-api)
- [ข้อควรรู้และ Design Decisions](#ข้อควรรู้และ-design-decisions)
- [จุดที่ต้องแก้ก่อนรัน](#จุดที่ต้องแก้ก่อนรัน)
- [สรุปและแบบฝึกหัด](#สรุปและแบบฝึกหัด)

---

## เป้าหมายของ Workshop

หลังจบ Workshop นี้ เราควรสามารถ:

- รับ Search, Sorting และ Pagination options จาก Query String
- Bind Query String เข้า Request DTO ด้วย `[FromQuery]`
- จำกัด `page` และ `pageSize` ด้วย Data Annotations
- สร้าง response ที่มีทั้งรายการข้อมูลและ pagination metadata
- อธิบายสูตร `Skip()` และ `Take()` ได้
- เรียงลำดับ Query เป็น Filter → Count → Sort → Skip → Take
- อธิบายว่า `IQueryable<T>` เริ่ม Execute SQL เมื่อใด
- ใช้ `AsNoTracking()` กับ Read-only Query
- สร้าง Stable Ordering ด้วย `ThenBy(e => e.Id)`
- แยก HTTP Query DTO ออกจาก Repository Query Options
- อธิบายข้อดีและข้อจำกัดของ Offset Pagination

---

## ปัญหาของการคืนข้อมูลทั้งหมด

Endpoint เดิมคืน Employee ทุกแถว:

```csharp
List<EmployeeResponse> employees =
    await _employeeService.GetEmployeesAsync();

return Ok(employees);
```

เมื่อมีข้อมูลเพียง 20 records อาจยังไม่เห็นปัญหา แต่ถ้ามี 10,000 หรือ 1,000,000 records ระบบต้องใช้ทรัพยากรมากขึ้นทุกส่วน:

```text
SQL Server อ่านข้อมูลจำนวนมาก
          ↓
Application ใช้ Memory มากขึ้น
          ↓
JSON Response มีขนาดใหญ่
          ↓
Network ส่งข้อมูลนานขึ้น
          ↓
Browser ต้อง Render ข้อมูลทั้งหมด
```

เราจึงเปลี่ยนจาก:

```http
GET /api/employees
```

ให้รองรับ:

```http
GET /api/employees?search=mis&sortBy=fullName&sortDir=desc&page=2&pageSize=10
```

API จะส่งเฉพาะข้อมูลของหน้าที่ขอ พร้อม metadata ที่ Frontend ใช้สร้างปุ่ม Previous/Next และเลขหน้า

---

## API Contract

### Query Parameters

| Parameter | Type | Default | Validation | ความหมาย |
|---|---|---:|---|---|
| `search` | `string?` | `null` | ยาวไม่เกิน 100 ตัวอักษร | ค้นหา Code, Name หรือ Department |
| `sortBy` | `string` | `id` | ค่าอื่น fallback เป็น `id` | Field ที่ใช้เรียงลำดับ |
| `sortDir` | `string` | `asc` | `asc` หรือ `desc` ตัวเล็กเท่านั้น | ทิศทางการเรียง |
| `page` | `int` | `1` | ตั้งแต่ 1 ขึ้นไป | หน้าที่ต้องการ |
| `pageSize` | `int` | `10` | 1–100 | จำนวนรายการต่อหน้า |

### Sort Fields ที่รองรับ

| `sortBy` | Property |
|---|---|
| `id` | `Employee.Id` |
| `employeeCode` | `Employee.EmployeeCode` |
| `fullName` | `Employee.FullName` |
| ค่าอื่น | Fallback เป็น `Employee.Id` |

### ตัวอย่าง Response

```json
{
  "items": [
    {
      "id": 11,
      "employeeCode": "260011",
      "fullName": "Tony",
      "department": "MIS",
      "isActive": true
    }
  ],
  "page": 2,
  "pageSize": 10,
  "totalCount": 37,
  "totalPages": 4,
  "hasPreviousPage": true,
  "hasNextPage": true
}
```

---

## ภาพรวม Request Flow

```mermaid
flowchart LR
    Client[Client]
    QueryString[Query String]
    Controller[EmployeesController]
    Request[EmployeeQueryRequest]
    Service[EmployeeService]
    Options[EmployeeQueryOptions]
    Repository[EmployeeRepository]
    Context[AppDbContext]
    Database[(SQL Server)]
    Result[PagedResult of EmployeeResponse]

    Client -->|GET /api/employees?...| QueryString
    QueryString -->|Model Binding| Request
    Request --> Controller --> Service
    Service -->|Mapping| Options
    Options --> Repository --> Context --> Database
    Database --> Repository --> Service
    Service -->|Entity → DTO| Result
    Result --> Controller -->|200 OK + JSON| Client

    classDef http fill:#dbeafe,stroke:#2563eb,color:#172554
    classDef application fill:#dcfce7,stroke:#16a34a,color:#052e16
    classDef data fill:#fef3c7,stroke:#d97706,color:#451a03
    class Client,QueryString,Controller,Request,Result http
    class Service,Options application
    class Repository,Context,Database data
```

---

## Query Request และ Model Binding

Query String คือส่วนหลังเครื่องหมาย `?` ใน URL:

```text
/api/employees?search=mis&page=2&pageSize=10
               └──────────────────────────┘
                         Query String
```

ต่างจาก Route Parameter ที่ใช้ระบุ Resource:

```text
/api/employees/5
               ↑
          Route Parameter
```

Query Parameter เหมาะกับ Filter, Search, Sort, Pagination และ Options เพราะกำลังอธิบายว่า “ต้องการรายการแบบไหน” ไม่ได้ระบุว่า “ต้องการ Resource ตัวใด”

### EmployeeQueryRequest

ไฟล์ `Dtos/Employee/EmployeeQueryRequest.cs`:

```csharp
using System.ComponentModel.DataAnnotations;

namespace workshop18_search_sort_pagination.Dtos.Employee;

public class EmployeeQueryRequest
{
    [StringLength(100)]
    public string? Search { get; set; }

    public string SortBy { get; set; } = "id";

    [RegularExpression(
        "^(asc|desc)$",
        ErrorMessage = "SortDir must be 'asc' or 'desc'.")]
    public string SortDir { get; set; } = "asc";

    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}
```

Controller รับ object เดียวแทน parameter ยาว ๆ:

```csharp
[HttpGet]
public async Task<ActionResult<PagedResult<EmployeeResponse>>> GetAll(
    [FromQuery] EmployeeQueryRequest request)
```

ASP.NET Core Model Binding จะ map ค่าให้อัตโนมัติ:

```text
?search=mis       → request.Search
&sortBy=fullName  → request.SortBy
&sortDir=desc     → request.SortDir
&page=2           → request.Page
&pageSize=10      → request.PageSize
```

อ่านเพิ่มเติม: [Model Binding in ASP.NET Core — Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/mvc/models/model-binding?view=aspnetcore-10.0)

---

## Validation

Controller มี `[ApiController]` จึงตอบ `400 Bad Request` อัตโนมัติเมื่อ Query Request ไม่ผ่าน Data Annotations

| Request | ผลลัพธ์ | เหตุผล |
|---|---|---|
| `?page=0` | `400` | Page ต้องเริ่มที่ 1 |
| `?pageSize=0` | `400` | PageSize ต้องเริ่มที่ 1 |
| `?pageSize=5000` | `400` | PageSize สูงสุด 100 |
| `?sortDir=up` | `400` | รับเฉพาะ `asc` หรือ `desc` |
| `?sortDir=DESC` | `400` | Regex ปัจจุบันรับเฉพาะ lowercase |
| `?sortBy=banana` | `200` | Repository fallback ไปเรียงด้วย Id |

การจำกัด `pageSize` ป้องกันไม่ให้ Client ขอข้อมูลจำนวนมหาศาลใน Request เดียวและโยนภาระให้ Database, Application, Network และ Browser

> หากต้องการให้ `sortDir` รองรับตัวพิมพ์ใหญ่/เล็ก สามารถเปลี่ยน Regular Expression เป็น `(?i)^(asc|desc)$` หรือ normalize input ก่อน validation แต่ Workshop ปัจจุบันกำหนด contract ให้ใช้ lowercase

---

## PagedResult

การคืนเพียง `List<EmployeeResponse>` ไม่พอสำหรับ Pagination เพราะ Frontend ไม่รู้จำนวนข้อมูลทั้งหมดหรือจำนวนหน้า

ไฟล์ `Common/PagedResult.cs`:

```csharp
namespace workshop18_search_sort_pagination.Common;

public class PagedResult<T>
{
    public List<T> Items { get; set; } = [];

    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalCount { get; set; }

    public int TotalPages =>
        (int)Math.Ceiling(TotalCount / (double)PageSize);

    public bool HasPreviousPage => Page > 1;

    public bool HasNextPage => Page < TotalPages;
}
```

Generic type `T` ทำให้ class เดียวกันใช้กับข้อมูลหลายชนิดได้:

```csharp
PagedResult<Employee>
PagedResult<EmployeeResponse>
PagedResult<UserResponse>
```

### สูตร TotalPages

```text
TotalCount = 21
PageSize   = 10

21 / 10.0 = 2.1
Ceiling(2.1) = 3 pages
```

---

## ลำดับของ Query

หัวใจของ Workshop นี้คือลำดับการประกอบ Query:

```mermaid
flowchart TD
    Start[IQueryable Employee]
    Filter[1. Filter / Search]
    Count[2. CountAsync]
    Sort[3. OrderBy / ThenBy]
    Skip[4. Skip]
    Take[5. Take]
    Execute[6. ToListAsync]
    Result[Paged Result]

    Start --> Filter --> Count --> Sort --> Skip --> Take --> Execute --> Result

    classDef compose fill:#dbeafe,stroke:#2563eb,color:#172554
    classDef sql fill:#fef3c7,stroke:#d97706,color:#451a03
    class Start,Filter,Sort,Skip,Take compose
    class Count,Execute sql
```

จำเป็นประโยคเดียว:

> **Filter ก่อน Count, Count ก่อน Pagination และ Sort ก่อน Skip/Take**

ตัวอย่าง:

```text
Database ทั้งหมด     100 records
Search Department MIS 23 records
PageSize              10 records

TotalCount ต้องเป็น 23
ไม่ใช่ 100 และไม่ใช่ 10
```

ถ้า Count ก่อน Filter จะได้จำนวนทั้ง Table แต่ถ้า Count หลัง `Skip/Take` จะได้เพียงจำนวนของหน้าปัจจุบัน

---

## IQueryable และ Deferred Execution

Repository เริ่มจาก:

```csharp
IQueryable<Employee> query =
    _db.Employees.AsNoTracking();
```

จากนั้นต่อ Query Expression:

```csharp
query = query.Where(...);
query = query.OrderBy(...);
query = query.Skip(...);
query = query.Take(...);
```

ขั้นตอนเหล่านี้ยังไม่ได้โหลดข้อมูลทั้งหมดออกจาก Database แต่กำลังประกอบ Expression Tree เพื่อให้ EF Core แปลงเป็น SQL

```mermaid
flowchart LR
    DbSet[DbSet Employee]
    Where[Where]
    Order[OrderBy]
    Skip[Skip]
    Take[Take]
    Query[IQueryable Definition]
    Terminal{Terminal Operation}
    SQL[Execute SQL]

    DbSet --> Where --> Order --> Skip --> Take --> Query
    Query --> Terminal
    Terminal -->|CountAsync| SQL
    Terminal -->|ToListAsync| SQL
    Terminal -->|FirstOrDefaultAsync| SQL
```

Terminal Operations เช่น `CountAsync()`, `ToListAsync()` และ `FirstOrDefaultAsync()` เป็นจุดที่ Query ถูก Execute จริง

---

## Search

Repository เพิ่ม Filter เมื่อ `Search` มีค่าจริง:

```csharp
if (!string.IsNullOrWhiteSpace(options.Search))
{
    string search = options.Search.Trim();

    query = query.Where(e =>
        e.EmployeeCode.Contains(search) ||
        e.FullName.Contains(search) ||
        (e.Department != null && e.Department.Contains(search)));
}
```

เมื่อ `search=mis` เงื่อนไขคือ:

```text
EmployeeCode contains "mis"
OR FullName contains "mis"
OR Department contains "mis"
```

### Case Sensitivity

การค้นหาจะสนใจตัวพิมพ์ใหญ่/เล็กหรือไม่ขึ้นกับ Database provider และ collation ไม่ควรแก้ด้วยการเรียก `.ToLower()` ทุก column โดยไม่วัดผล เพราะอาจกระทบการใช้ Index

สำหรับระบบที่ข้อมูลใหญ่ขึ้นควรพิจารณา:

- Collation ที่ตรงกับ requirement
- Index บน column ที่ค้นหาบ่อย
- รูปแบบ `Contains` เทียบกับ Prefix Search
- Full-text Search สำหรับความต้องการที่ซับซ้อน

---

## Sorting

ห้ามนำ `sortBy` จาก Client ไปต่อเป็น Raw SQL โดยตรง เช่น:

```csharp
// ไม่ควรทำ
string sql = "ORDER BY " + request.SortBy;
```

Workshop นี้ใช้ whitelist ผ่าน `switch`:

```csharp
bool descending = options.Descending;

query = options.SortBy.ToLowerInvariant() switch
{
    "employeecode" => descending
        ? query
            .OrderByDescending(e => e.EmployeeCode)
            .ThenBy(e => e.Id)
        : query
            .OrderBy(e => e.EmployeeCode)
            .ThenBy(e => e.Id),

    "fullname" => descending
        ? query
            .OrderByDescending(e => e.FullName)
            .ThenBy(e => e.Id)
        : query
            .OrderBy(e => e.FullName)
            .ThenBy(e => e.Id),

    _ => descending
        ? query.OrderByDescending(e => e.Id)
        : query.OrderBy(e => e.Id)
};
```

### ทำไมต้องใช้ lowercase ใน switch?

เมื่อเรียก:

```csharp
options.SortBy.ToLowerInvariant()
```

ค่าจะเปลี่ยนดังนี้:

```text
employeeCode → employeecode
fullName     → fullname
```

Case ใน switch จึงต้องเป็น lowercase เช่นกัน

### ทำไมต้อง ThenBy Id?

สมมติมีชื่อซ้ำกัน:

| Id | FullName |
|---:|---|
| 1 | Tony |
| 2 | Tony |
| 3 | Tony |

ถ้าเรียงด้วย `FullName` อย่างเดียว Database ไม่ได้รับประกันลำดับของ Tony ทั้งสามคน ทำให้ข้อมูลอาจสลับหน้าระหว่าง Request

```csharp
query
    .OrderBy(e => e.FullName)
    .ThenBy(e => e.Id);
```

Id เป็นค่าที่ unique จึงทำให้ทุก record มีตำแหน่งแน่นอน หรือเรียกว่า **Stable / Fully Unique Ordering**

เมื่อเรียงด้วย Id อยู่แล้ว ไม่จำเป็นต้อง `ThenBy(e => e.Id)` ซ้ำ เพราะ Id เป็น unique key

---

## Pagination

Workshop นี้ใช้ Offset Pagination ด้วย `Skip()` และ `Take()`

### สูตร Skip

```csharp
int skip = (page - 1) * pageSize;
```

| Page | PageSize | Skip | Take | รายการโดยประมาณ |
|---:|---:|---:|---:|---|
| 1 | 10 | 0 | 10 | 1–10 |
| 2 | 10 | 10 | 10 | 11–20 |
| 3 | 10 | 20 | 10 | 21–30 |

ตัวอย่างหน้า 3:

```text
(3 - 1) × 10 = 20

Skip(20)
Take(10)
```

EF Core จะ translate `Skip/Take` เป็น Pagination operation ของ Database ไม่ได้โหลดทุกแถวมาแบ่งหน้าใน C# ก่อน

อ่านเพิ่มเติม: [Pagination — EF Core](https://learn.microsoft.com/en-us/ef/core/querying/pagination)

---

## AsNoTracking

List Endpoint เป็น Read-only Query:

```csharp
IQueryable<Employee> query =
    _db.Employees.AsNoTracking();
```

เราไม่ได้แก้ Entity ที่อ่านมาและไม่ได้เรียก `SaveChangesAsync()` สำหรับรายการเหล่านี้ จึงไม่จำเป็นต้องเก็บ snapshot และ tracking information

```text
GET Search/List
→ Read-only
→ AsNoTracking เหมาะสม

PUT/DELETE
→ แก้ไข Entity
→ ต้องการ Tracked Entity
```

`AsNoTracking()` ช่วยลด Change Tracking overhead สำหรับ Read-only Query

อ่านเพิ่มเติม: [Efficient Querying — EF Core](https://learn.microsoft.com/en-us/ef/core/performance/efficient-querying)

---

## Repository Implementation

### Query Options

Repository ไม่ควรรู้จัก `EmployeeQueryRequest` ซึ่งเป็น HTTP DTO จึงสร้าง object กลาง:

```csharp
namespace workshop18_search_sort_pagination.Models.Queries;

public class EmployeeQueryOptions
{
    public string? Search { get; set; }
    public string SortBy { get; set; } = "id";
    public bool Descending { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
```

Repository contract:

```csharp
Task<PagedResult<Employee>> GetPagedAsync(
    EmployeeQueryOptions options);
```

### GetPagedAsync

```csharp
public async Task<PagedResult<Employee>> GetPagedAsync(
    EmployeeQueryOptions options)
{
    IQueryable<Employee> query =
        _db.Employees.AsNoTracking();

    // 1. Filter
    if (!string.IsNullOrWhiteSpace(options.Search))
    {
        string search = options.Search.Trim();

        query = query.Where(e =>
            e.EmployeeCode.Contains(search) ||
            e.FullName.Contains(search) ||
            (e.Department != null &&
             e.Department.Contains(search)));
    }

    // 2. Count หลัง Filter แต่ก่อน Pagination
    int totalCount = await query.CountAsync();

    // 3. Stable Sorting
    bool descending = options.Descending;

    query = options.SortBy.ToLowerInvariant() switch
    {
        "employeecode" => descending
            ? query.OrderByDescending(e => e.EmployeeCode)
                   .ThenBy(e => e.Id)
            : query.OrderBy(e => e.EmployeeCode)
                   .ThenBy(e => e.Id),

        "fullname" => descending
            ? query.OrderByDescending(e => e.FullName)
                   .ThenBy(e => e.Id)
            : query.OrderBy(e => e.FullName)
                   .ThenBy(e => e.Id),

        _ => descending
            ? query.OrderByDescending(e => e.Id)
            : query.OrderBy(e => e.Id)
    };

    // 4. Pagination และ Execute
    int skip = (options.Page - 1) * options.PageSize;

    List<Employee> employees = await query
        .Skip(skip)
        .Take(options.PageSize)
        .ToListAsync();

    return new PagedResult<Employee>
    {
        Items = employees,
        Page = options.Page,
        PageSize = options.PageSize,
        TotalCount = totalCount
    };
}
```

---

## Service และ Layer Mapping

Service แปลง HTTP DTO เป็น Repository options:

```mermaid
flowchart LR
    Request[EmployeeQueryRequest<br/>HTTP DTO]
    Service[EmployeeService]
    Options[EmployeeQueryOptions<br/>Application/Data Options]
    Repository[EmployeeRepository]
    EntityResult[PagedResult Employee]
    ResponseResult[PagedResult EmployeeResponse]

    Request --> Service
    Service -->|Map sortDir string → bool| Options
    Options --> Repository
    Repository --> EntityResult
    EntityResult -->|Map Entity → DTO| Service
    Service --> ResponseResult
```

```csharp
public async Task<PagedResult<EmployeeResponse>> GetPagedAsync(
    EmployeeQueryRequest request)
{
    EmployeeQueryOptions options = new()
    {
        Search = request.Search,
        SortBy = request.SortBy,
        Descending = request.SortDir.Equals(
            "desc",
            StringComparison.OrdinalIgnoreCase),
        Page = request.Page,
        PageSize = request.PageSize
    };

    PagedResult<Employee> result =
        await _employeeRepository.GetPagedAsync(options);

    List<EmployeeResponse> items = result.Items
        .Select(e => new EmployeeResponse
        {
            Id = e.Id,
            EmployeeCode = e.EmployeeCode,
            FullName = e.FullName,
            Department = e.Department,
            IsActive = e.IsActive
        })
        .ToList();

    return new PagedResult<EmployeeResponse>
    {
        Items = items,
        Page = result.Page,
        PageSize = result.PageSize,
        TotalCount = result.TotalCount
    };
}
```

### Responsibility

| Layer | รับผิดชอบ |
|---|---|
| Controller | รับ Query String และคืน HTTP Response |
| Service | Map Request → Options และ Entity → Response DTO |
| Repository | Filter, Count, Sort, Paginate และ Execute EF Query |
| DbContext | Translate LINQ และติดต่อ SQL Server |

---

## Controller

Controller เหลือเพียง HTTP concern:

```csharp
[HttpGet]
public async Task<ActionResult<PagedResult<EmployeeResponse>>> GetAll(
    [FromQuery] EmployeeQueryRequest request)
{
    PagedResult<EmployeeResponse> result =
        await _employeeService.GetPagedAsync(request);

    return Ok(result);
}
```

Controller ไม่รู้จัก:

- `Where`
- `CountAsync`
- `OrderBy`
- `Skip` / `Take`
- `AsNoTracking`

นี่คือ Separation of Concerns ที่ต่อยอดจาก Workshop 16

---

## Database Operations

Flow นี้ Execute Database อย่างน้อยสองครั้ง:

```mermaid
sequenceDiagram
    autonumber
    participant Repository
    participant EF as EF Core
    participant SQL as SQL Server

    Repository->>EF: query.CountAsync()
    EF->>SQL: SELECT COUNT(...) + Filter
    SQL-->>EF: TotalCount
    EF-->>Repository: int

    Repository->>EF: query.Skip(...).Take(...).ToListAsync()
    EF->>SQL: SELECT + Filter + Order + OFFSET/FETCH
    SQL-->>EF: Current Page Rows
    EF-->>Repository: List Employee
```

สอง operations นี้เป็นเรื่องปกติ เพราะ Response ต้องการทั้ง:

1. จำนวนข้อมูลทั้งหมดหลัง Filter
2. รายการของหน้าปัจจุบัน

### อย่า Execute พร้อมกันบน DbContext เดียว

ไม่ควรทำ:

```csharp
await Task.WhenAll(
    query.CountAsync(),
    query.ToListAsync());
```

EF Core ไม่รองรับ parallel operations บน `DbContext` instance เดียว ให้ `await` operation แรกเสร็จก่อนเริ่ม operation ถัดไป หรือใช้คนละ Context เมื่อจำเป็นจริง ๆ

อ่านเพิ่มเติม: [DbContext lifetime and threading — Microsoft Learn](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/)

---

## ทดลองเรียก API

เปลี่ยน port ให้ตรงกับ `Properties/launchSettings.json` ก่อนทดลอง

### 1. ค่า Default

```http
GET /api/employees
```

เทียบเท่ากับ:

```http
GET /api/employees?sortBy=id&sortDir=asc&page=1&pageSize=10
```

### 2. Search

```http
GET /api/employees?search=mis
```

ค้นหา `mis` ใน EmployeeCode, FullName หรือ Department

### 3. Sort ด้วย FullName จากมากไปน้อย

```http
GET /api/employees?sortBy=fullName&sortDir=desc
```

### 4. Search + Sort + Page

```http
GET /api/employees?search=mis&sortBy=employeeCode&sortDir=asc&page=2&pageSize=5
```

### 5. Validation Errors

```http
GET /api/employees?page=0
GET /api/employees?pageSize=101
GET /api/employees?sortDir=up
```

ผลลัพธ์ที่คาดหวัง: `400 Bad Request`

### 6. หน้าที่เกินจำนวนข้อมูล

```http
GET /api/employees?page=999&pageSize=10
```

Design ปัจจุบันคืน `200 OK` พร้อม `items: []` ไม่ได้คืน `404` เพราะ Request list สำเร็จแต่หน้านั้นไม่มีรายการ

---

## ข้อควรรู้และ Design Decisions

### Offset Pagination

`Skip/Take` เข้าใจง่าย รองรับการกระโดดไปหน้าใดก็ได้ และเหมาะกับ Data Table แบบมีเลขหน้า แต่เมื่อ offset สูง Database อาจต้องประมวลผลข้ามข้อมูลจำนวนมาก

ถ้า UI ใช้เพียง Next/Previous และข้อมูลใหญ่มาก อาจพิจารณา Keyset Pagination:

```csharp
query
    .Where(e => e.Id > lastId)
    .OrderBy(e => e.Id)
    .Take(pageSize);
```

Workshop นี้เลือก Offset Pagination เพราะ requirement ต้องรองรับเลขหน้า

### Count กับ Items เป็นคนละ Query

ระหว่าง `CountAsync()` และ `ToListAsync()` อาจมี Request อื่นเพิ่มหรือลบข้อมูล ทำให้ metadata กับ items ต่างกันเล็กน้อยในระบบที่มี concurrent writes สูง หากต้องการ snapshot เดียวกันต้องพิจารณา transaction/isolation level ซึ่งเกินขอบเขต Workshop นี้

### Unknown Sort Field

Design ปัจจุบันเลือก fallback เป็น Id:

```http
GET /api/employees?sortBy=banana
```

จะไม่ error แต่เรียงด้วย Id อีกแนวทางหนึ่งคือเพิ่ม whitelist validation แล้วคืน `400` ซึ่งเป็น API design decision

### Search และ Index

`Contains` สะดวกสำหรับ Workshop แต่ไม่ได้รับประกันว่าจะใช้ Index ได้ดีในทุกกรณี Performance จริงต้องวัดด้วยข้อมูลและ execution plan ของระบบจริง

---

## จุดที่ต้องแก้ก่อนรัน

เมื่อตรวจด้วย:

```powershell
dotnet build --no-restore
```

โปรเจกต์ปัจจุบันพบ `CS1061` จำนวน 4 จุด เพราะชื่อ method ใน `EmployeeService.cs` ไม่ตรงกับ `IEmployeeRepository`

Interface กำหนด:

```csharp
Task<List<Employee>> GetAllAsync();
Task SaveChangesAsync();
```

แต่ Service ยังเรียกชื่อเก่า:

| บรรทัด | ชื่อปัจจุบัน | แก้เป็น |
|---:|---|---|
| 40 | `SaveChangeAsync()` | `SaveChangesAsync()` |
| 62 | `SaveChangeAsync()` | `SaveChangesAsync()` |
| 84 | `GetAllAysnc()` | `GetAllAsync()` |
| 156 | `SaveChangeAsync()` | `SaveChangesAsync()` |

ตัวอย่าง:

```csharp
// ก่อนแก้
await _employeeRepository.SaveChangeAsync();
var employees = await _employeeRepository.GetAllAysnc();

// หลังแก้
await _employeeRepository.SaveChangesAsync();
var employees = await _employeeRepository.GetAllAsync();
```

> README นี้แสดงชื่อ method ที่ถูกต้องแล้ว แต่ยังไม่ได้แก้ source code เพราะขอบเขตงานครั้งนี้คือ README

---

## สรุปและแบบฝึกหัด

### Mental Model

```text
HTTP Query String
        ↓
EmployeeQueryRequest
        ↓ Model Binding + Validation
Controller
        ↓
Service
        ↓ Map Request → Options
Repository
        ↓
IQueryable
        ↓ Filter
CountAsync ───────────────→ TotalCount
        ↓ Sort
        ↓ Skip / Take
ToListAsync ──────────────→ Current Page Items
        ↓
PagedResult<Employee>
        ↓ Map Entity → DTO
PagedResult<EmployeeResponse>
        ↓
200 OK + JSON
```

### Checklist

- [ ] Query String bind เข้า `EmployeeQueryRequest`
- [ ] `page` เริ่มที่ 1
- [ ] `pageSize` ถูกจำกัดไว้ที่ 1–100
- [ ] Filter ทำก่อน `CountAsync()`
- [ ] Count ทำก่อน `Skip/Take`
- [ ] Sort ทำก่อน Pagination
- [ ] Non-unique sort มี `ThenBy(e => e.Id)`
- [ ] List Query ใช้ `AsNoTracking()`
- [ ] Repository ไม่รับ HTTP DTO โดยตรง
- [ ] Service map `sortDir` จาก string เป็น bool
- [ ] Response มี Items และ Pagination metadata
- [ ] เข้าใจว่า Count และ Items ใช้สอง Database operations

### คำถามทบทวน

1. ทำไม `CountAsync()` ต้องอยู่หลัง Filter แต่ก่อน `Skip/Take`?
2. ทำไม Pagination ต้องมี `OrderBy()`?
3. ทำไม Sort ด้วย FullName อย่างเดียวอาจไม่ stable?
4. `IQueryable<Employee>` ต่างจาก `List<Employee>` ที่จุดใด?
5. SQL ถูก Execute เมื่อเรียก method ใดบ้าง?
6. ทำไม Read-only List Query จึงเหมาะกับ `AsNoTracking()`?
7. ทำไมไม่ควรปล่อยให้ Client กำหนด `pageSize` ได้ไม่จำกัด?
8. `PagedResult<T>` ช่วย Frontend อย่างไร?
9. Offset Pagination และ Keyset Pagination เหมาะกับ use case ต่างกันอย่างไร?
10. เพราะเหตุใดจึงไม่ควรใช้ `Task.WhenAll` กับสอง query บน `DbContext` เดียว?

---

## จบ Phase 2

Workshop 10–18 พาเราจากการเชื่อม SQL Server ด้วย ADO.NET ไปถึง Web API ที่มี Layered Architecture, Full CRUD, Validation, Search, Sorting และ Pagination

```text
HTTP Request
     ↓
Model Binding + Validation
     ↓
Controller
     ↓
Service
     ↓
Repository
     ↓
IQueryable / EF Core
     ↓
SQL Server
     ↓
DTO / Paged Result
     ↓
HTTP Response
```

Phase ถัดไปสามารถต่อยอดด้วย Authentication, Authorization, Exception Handling, Logging และ Testing

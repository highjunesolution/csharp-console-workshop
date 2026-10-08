# Workshop 09B: `HttpClient` และ External API

Workshop 09A ที่เพิ่งทำไปครอบคลุมเรื่องต่อไปนี้:

- `Task`
- `async` / `await`
- I/O-bound
- `Task.Delay()`
- Async all the way

แต่ Roadmap เดิมกำหนดให้ Workshop 09 ครอบคลุมทั้ง `async`/`await` และ `HttpClient` เพื่อเรียก API ภายนอก ดังนั้น Workshop 09 ยังไม่สมบูรณ์จนกว่าเราจะจบ Workshop 09B นี้

> **ลำดับการเรียนช่วงนี้**
>
> - Workshop 08B — Nullable, File และ JSON
> - Workshop 09A ✅ — `Task`, `async` และ `await`
> - Workshop 09B ← หัวข้อปัจจุบัน — `HttpClient` และ External API

เราจะเรียน Workshop 09B ก่อน แล้วจึงกลับไปปิด Workshop 08B เพื่อให้พื้นฐานใน Phase 1 ครบถ้วนก่อนเข้าสู่ EF Core

---

## เป้าหมายของ Workshop 09B

Workshop นี้จะนำ `async`/`await` มาใช้กับงาน I/O จริง นั่นคือการเรียก External API ผ่าน Network

```text
C# Application
     │
     │ HTTP GET
     ▼
 External API
     │
     │ JSON
     ▼
C# Application
```

ตัวอย่างการทำงาน:

```text
Application → ขอข้อมูล Todo ID 1
API         → ส่ง JSON กลับมา
```

---

## 1. `HttpClient` คืออะไร

`HttpClient` คือ Class สำหรับส่ง HTTP Request เช่น:

- `GET` — อ่านข้อมูล
- `POST` — สร้างข้อมูล
- `PUT` — แก้ไขหรือแทนที่ข้อมูล
- `DELETE` — ลบข้อมูล

สร้าง Instance ได้ดังนี้:

```csharp
HttpClient httpClient = new HttpClient();
```

จากนั้นส่ง GET Request:

```csharp
HttpResponseMessage response =
    await httpClient.GetAsync(url);
```

สังเกตว่าต้องใช้ `await` เพราะ Application กำลังรอ Network ซึ่งเป็นงานแบบ I/O-bound และเป็นสิ่งที่ Workshop 09A ปูพื้นฐานไว้พอดี

---

## 2. ทดลอง GET API ครั้งแรก

Workshop นี้ใช้ API สำหรับทดลองจาก JSONPlaceholder:

```text
https://jsonplaceholder.typicode.com/todos/1
```

ทดลองเรียก API:

```csharp
using HttpClient httpClient = new HttpClient();

HttpResponseMessage response =
    await httpClient.GetAsync(
        "https://jsonplaceholder.typicode.com/todos/1"
    );

Console.WriteLine(response.StatusCode);
```

ผลลัพธ์จะมีลักษณะดังนี้:

```text
OK
```

`OK` คือชื่อของ HTTP Status Code `200`

ลำดับของชนิดข้อมูล:

```text
GetAsync()
    ↓
Task<HttpResponseMessage>
    ↓ await
HttpResponseMessage
```

เหมือนกับแนวคิดที่เรียนมาแล้ว:

```text
Task<Employee>
    ↓ await
Employee
```

---

## 3. อ่าน Response Body

ตัวแปร `response` ยังไม่ใช่ Todo แต่มีชนิดเป็น `HttpResponseMessage` เราต้องอ่านเนื้อหาใน Response Body ก่อน:

```csharp
string json =
    await response.Content.ReadAsStringAsync();

Console.WriteLine(json);
```

ผลลัพธ์จะเป็น JSON โดยประมาณ:

```json
{
  "userId": 1,
  "id": 1,
  "title": "delectus aut autem",
  "completed": false
}
```

Flow แบบเต็มมีดังนี้:

```text
HttpClient
    ↓
GetAsync()
    ↓
HttpResponseMessage
    ↓
response.Content
    ↓
ReadAsStringAsync()
    ↓
string ที่เก็บ JSON
```

---

## 4. ต้องตรวจสอบ Status Code

การที่ `GetAsync()` คืน Response กลับมาไม่ได้หมายความว่า Request สำเร็จเสมอไป Server อาจตอบกลับด้วย Status Code ต่าง ๆ เช่น:

| Status Code | ความหมาย |
|---|---|
| `200 OK` | Request สำเร็จ |
| `401 Unauthorized` | ยังไม่ได้ยืนยันตัวตน |
| `403 Forbidden` | ไม่มีสิทธิ์เข้าถึง |
| `404 Not Found` | ไม่พบ Resource |
| `500 Internal Server Error` | Server เกิดข้อผิดพลาด |

ตรวจสอบได้ด้วย `IsSuccessStatusCode`:

```csharp
if (response.IsSuccessStatusCode)
{
    Console.WriteLine("Success");
}
else
{
    Console.WriteLine(
        $"Error: {response.StatusCode}"
    );
}
```

---

## 5. ใช้ `EnsureSuccessStatusCode()`

อีกวิธีหนึ่งคือเรียก:

```csharp
response.EnsureSuccessStatusCode();
```

ตัวอย่าง:

```csharp
HttpResponseMessage response =
    await httpClient.GetAsync(url);

response.EnsureSuccessStatusCode();

string json =
    await response.Content.ReadAsStringAsync();
```

ถ้า Response เป็น Success Status Code โปรแกรมจะทำงานต่อ แต่ถ้าเป็น `404`, `500` หรือ Status Code ที่ไม่สำเร็จ จะเกิด `HttpRequestException`

จึงสามารถนำ Exception Handling จาก Workshop 08 มาใช้ได้ทันที:

```csharp
try
{
    HttpResponseMessage response =
        await httpClient.GetAsync(url);

    response.EnsureSuccessStatusCode();

    string json =
        await response.Content.ReadAsStringAsync();

    Console.WriteLine(json);
}
catch (HttpRequestException ex)
{
    Console.WriteLine(
        $"HTTP error: {ex.Message}"
    );
}
```

Workshop ต่าง ๆ เริ่มเชื่อมต่อกันแล้ว:

```text
Workshop 08: Exception
          ↓
Workshop 09A: async / await
          ↓
Workshop 09B: HttpClient
```

---

## 6. แปลง JSON เป็น C# Object

ตอนนี้ข้อมูลยังอยู่ในรูป `string`:

```json
{
  "userId": 1,
  "id": 1,
  "title": "delectus aut autem",
  "completed": false
}
```

แต่ใน C# เราต้องการใช้งาน Property โดยตรง:

```csharp
todo.Title
todo.Completed
```

ให้สร้างไฟล์ `Models/Todo.cs`:

```csharp
namespace workshop09_httpclient.Models;

public class Todo
{
    public int UserId { get; set; }

    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public bool Completed { get; set; }
}
```

Property ของ Model สอดคล้องกับข้อมูลใน JSON:

| JSON | C# Property |
|---|---|
| `userId` | `UserId` |
| `id` | `Id` |
| `title` | `Title` |
| `completed` | `Completed` |

เป้าหมายคือแปลง JSON ให้เป็น Object ที่ C# นำไปใช้งานต่อได้

---

## 7. Deserialize JSON

นำเข้า Namespace:

```csharp
using System.Text.Json;
```

จากนั้น Deserialize ข้อมูล:

```csharp
Todo? todo =
    JsonSerializer.Deserialize<Todo>(
        json,
        new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }
    );
```

คำสำคัญสองคำนี้มีทิศทางตรงข้ามกัน:

```text
Deserialize: JSON      → C# Object
Serialize:   C# Object → JSON
```

เราจะกลับไปเรียนเรื่อง JSON โดยละเอียดใน Workshop 08B

---

## 8. วิธีที่ง่ายกว่า: `GetFromJsonAsync<T>()`

เพิ่ม Namespace:

```csharp
using System.Net.Http.Json;
```

จากนั้นสามารถส่ง GET Request และ Deserialize JSON เป็น `Todo` ได้ในคำสั่งเดียว:

```csharp
Todo? todo =
    await httpClient.GetFromJsonAsync<Todo>(
        "https://jsonplaceholder.typicode.com/todos/1"
    );
```

นำข้อมูลไปใช้งาน:

```csharp
if (todo is not null)
{
    Console.WriteLine($"ID        : {todo.Id}");
    Console.WriteLine($"Title     : {todo.Title}");
    Console.WriteLine($"Completed : {todo.Completed}");
}
```

สิ่งที่เกิดขึ้นภายในมองเป็น Flow ได้ดังนี้:

```text
HTTP GET
   ↓
JSON Response
   ↓
Deserialize
   ↓
Todo Object
```

---

## 9. ทบทวน `Task<T>` อีกครั้ง

พิจารณาบรรทัดนี้:

```csharp
Todo? todo =
    await httpClient.GetFromJsonAsync<Todo>(url);
```

ถ้านำ `await` ออก:

```csharp
Task<Todo?> todoTask =
    httpClient.GetFromJsonAsync<Todo>(url);
```

จึงสรุปชนิดข้อมูลได้ดังนี้:

```text
GetFromJsonAsync<Todo>()  → Task<Todo?>
await                     → Todo?
```

นี่คือเหตุผลที่ต้องเข้าใจ `Task<T>` ก่อนเรียน `HttpClient` ไม่เช่นนั้นเราอาจจำเพียง Syntax โดยไม่เข้าใจว่าทำไมจึงต้องใช้ `await`

---

## 10. เรียก API ที่คืนข้อมูลหลายรายการ

เปลี่ยน URL เป็น:

```text
https://jsonplaceholder.typicode.com/todos
```

API นี้คืนค่าเป็น JSON Array:

```json
[
  {
    "userId": 1,
    "id": 1,
    "title": "...",
    "completed": false
  },
  {
    "userId": 1,
    "id": 2,
    "title": "...",
    "completed": false
  }
]
```

C# จึงต้องรับค่าเป็น Collection ของ Todo:

```csharp
List<Todo>? todos =
    await httpClient.GetFromJsonAsync<List<Todo>>(
        "https://jsonplaceholder.typicode.com/todos"
    );
```

แสดงผลแต่ละรายการ:

```csharp
if (todos is not null)
{
    foreach (Todo todo in todos)
    {
        Console.WriteLine(
            $"{todo.Id} | " +
            $"{todo.Title} | " +
            $"{todo.Completed}"
        );
    }
}
```

---

## 11. นำ LINQ กลับมาใช้

เมื่อข้อมูลมีชนิดเป็น `List<Todo>` เราสามารถนำความรู้จาก Workshop 07 มาใช้ได้ทันที

เลือกเฉพาะ Todo ที่ทำเสร็จแล้ว:

```csharp
IEnumerable<Todo> completedTodos =
    todos.Where(t => t.Completed);
```

หรือกรอง เรียงลำดับ และเลือก 10 รายการแรก:

```csharp
IEnumerable<Todo> result =
    todos
        .Where(t => t.Completed)
        .OrderBy(t => t.Id)
        .Take(10);
```

ความรู้จากหลาย Workshop เชื่อมต่อกันเป็น Flow เดียว:

```text
External API
     ↓
HttpClient
     ↓
JSON
     ↓
List<Todo>
     ↓
LINQ
     ↓
Where / Select / OrderBy
```

---

## 12. แยก Logic เป็น Service

ไม่ควรรวม Logic ของ `HttpClient` ทั้งหมดไว้ใน `Program.cs` ให้สร้างโครงสร้างดังนี้:

```text
Services/
├── ITodoService.cs
└── TodoService.cs
```

สร้าง Interface `ITodoService`:

```csharp
using workshop09_httpclient.Models;

namespace workshop09_httpclient.Services;

public interface ITodoService
{
    Task<Todo?> GetByIdAsync(int id);

    Task<List<Todo>> GetAllAsync();
}
```

สังเกต Return Type ของทั้งสอง Method:

```csharp
Task<Todo?>
Task<List<Todo>>
```

---

## 13. สร้าง `TodoService`

```csharp
using System.Net.Http.Json;
using workshop09_httpclient.Models;

namespace workshop09_httpclient.Services;

public class TodoService : ITodoService
{
    private readonly HttpClient _httpClient;

    public TodoService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Todo?> GetByIdAsync(int id)
    {
        return await _httpClient
            .GetFromJsonAsync<Todo>(
                $"https://jsonplaceholder.typicode.com/todos/{id}"
            );
    }

    public async Task<List<Todo>> GetAllAsync()
    {
        List<Todo>? todos =
            await _httpClient
                .GetFromJsonAsync<List<Todo>>(
                    "https://jsonplaceholder.typicode.com/todos"
                );

        return todos ?? new List<Todo>();
    }
}
```

ตัวอย่างนี้นำแนวคิด Dependency Injection กลับมาใช้อีกครั้ง:

```csharp
private readonly HttpClient _httpClient;

public TodoService(HttpClient httpClient)
{
    _httpClient = httpClient;
}
```

`TodoService` ไม่จำเป็นต้องสร้าง `HttpClient` ภายในตัวเอง แต่รับ Dependency ผ่าน Constructor

---

## 14. เรียก Service จาก `Program.cs`

สำหรับ Console Workshop เราจะสร้าง Dependency แบบง่ายก่อน:

```csharp
using workshop09_httpclient.Services;

using HttpClient httpClient = new HttpClient();

ITodoService todoService =
    new TodoService(httpClient);

Todo? todo =
    await todoService.GetByIdAsync(1);

if (todo is not null)
{
    Console.WriteLine(todo.Title);
}
```

Flow ของโปรแกรม:

```text
Program
   ↓
TodoService
   ↓
HttpClient
   ↓
Internet
   ↓
External API
   ↓
JSON
   ↓
Todo
   ↓
Program
```

---

## 15. ASP.NET Core สร้าง `HttpClient` อย่างไร

เมื่อเข้าสู่ ASP.NET Core เราจะไม่กระจาย `new HttpClient()` ไปทั่ว Application แต่จะใช้ `IHttpClientFactory` และลงทะเบียน Typed Client ผ่าน `AddHttpClient()`:

```csharp
builder.Services.AddHttpClient<
    ITodoService,
    TodoService
>();
```

Constructor ของ Service ยังคงรับ `HttpClient` เหมือนเดิม:

```csharp
public TodoService(HttpClient httpClient)
{
    _httpClient = httpClient;
}
```

ASP.NET Core Dependency Injection จะสร้างและ Inject `HttpClient` ให้โดยอัตโนมัติ นี่คือการนำแนวคิดจาก Workshop 06 กลับมาใช้งานจริง

---

# แบบฝึกหัด Workshop 09B

สร้าง Project ต่อจาก Workshop 09 หรือสร้าง Project ใหม่ด้วยโครงสร้างดังนี้:

```text
workshop09_httpclient/
│
├── Program.cs
│
├── Models/
│   └── Todo.cs
│
└── Services/
    ├── ITodoService.cs
    └── TodoService.cs
```

## งานหลัก

1. สร้าง `GetByIdAsync(int id)` เพื่อเรียก `/todos/{id}`
2. สร้าง `GetAllAsync()` เพื่อเรียก `/todos`
3. ให้ `Program.cs` แสดง Todo จำนวน 1 รายการ
4. ใช้ LINQ เลือก Todo ที่ `Completed == true` และแสดง 10 รายการแรก

ตัวอย่างข้อ 4:

```csharp
List<Todo> todos =
    await todoService.GetAllAsync();

IEnumerable<Todo> completed =
    todos
        .Where(t => t.Completed)
        .Take(10);

foreach (Todo todo in completed)
{
    Console.WriteLine(
        $"{todo.Id} | {todo.Title}"
    );
}
```

## Bonus 1 — สร้าง Method สำหรับ Todo ที่เสร็จแล้ว

สร้าง Method:

```csharp
Task<IEnumerable<Todo>> GetCompletedTodosAsync();
```

## Bonus 2 — ทดลองจัดการ HTTP Error

ทดลองเรียก URL ที่ไม่มีจริง แล้วจัดการ `HttpRequestException`:

```csharp
try
{
    // Call API
}
catch (HttpRequestException ex)
{
    Console.WriteLine(
        $"HTTP Error: {ex.Message}"
    );
}
```

แบบฝึกหัดนี้นำ Exception Handling จาก Workshop 08 มารวมกับ Async และ `HttpClient` จาก Workshop 09

---

# Roadmap ปัจจุบัน

## Phase 1

| Workshop | หัวข้อ | สถานะ |
|---|---|:---:|
| 01 | Variable / Data Type / I/O | ✅ |
| 02 | `if` / `switch` / loop / Method | ✅ |
| 03 | Class / Object / `List<T>` | ✅ |
| 04 | Encapsulation | ✅ |
| 05 | Inheritance / Abstraction / Interface | ✅ |
| 06 | Dependency Injection / Service | ✅ |
| 07 | LINQ | ✅ |
| 08A | Exception Handling | ✅ |
| 08B | Nullable / File / JSON | ⏳ |
| 09A | `Task` / `async` / `await` | ✅ |
| 09B | `HttpClient` / External API | ⏳ ตอนนี้ |

---

## สิ่งที่ต้องส่งหลังทำ Workshop 09B

- `Program.cs`
- `Todo.cs`
- `ITodoService.cs`
- `TodoService.cs`

หลังตรวจ Workshop 09B แล้ว เราจะกลับไปปิด **Workshop 08B: Nullable + File + JSON** เพื่อให้ Phase 1 ครบถ้วน ก่อนเข้าสู่ Phase 2 และ EF Core

# Workshop 08B: Nullable + File + JSON

Workshop นี้เชื่อมสิ่งที่เรียนมาใน Phase 1 เข้าด้วยกัน:

```text
Nullable → Object / List<T> → File → JSON → async / await
```

เราจะทำโปรแกรมเก็บข้อมูล `Employee` ลงไฟล์ JSON และโหลดกลับมาใช้ เพื่อให้ข้อมูลอยู่ต่อหลังปิด Console App

> โปรเจกต์ตัวอย่างใน `Program.cs` ปัจจุบันบันทึกข้อมูลตั้งต้นทับไฟล์ทุกครั้งที่รัน หากต้องการทดลองเก็บข้อมูลข้ามรอบ ให้โหลดข้อมูลเดิมก่อนแก้ไขและบันทึกกลับ

## สารบัญ

- [เป้าหมาย Workshop 08B](#เป้าหมาย-workshop-08b)
- [Part 1 — Nullable](#part-1--nullable)
- [Part 2 — File](#part-2--file)
- [Part 3 — JSON](#part-3--json)
- [Part 4 — Workshop Project](#part-4--workshop-project)
- [แบบฝึกหัดและ Bonus](#แบบฝึกหัดและ-bonus)
- [สรุป Nullable](#สรุป-nullable)
- [Phase 1 หลังจบ Workshop นี้](#phase-1-หลังจบ-workshop-นี้)

## เป้าหมาย Workshop 08B

หลังจบควรเข้าใจ:

- `null` คืออะไร และทำไม C# เตือนเรื่อง `null`
- `string` กับ `string?`; `int` กับ `int?`
- `?.`, `??`, `??=` และ `!` รวมถึงเหตุผลที่ไม่ควรใช้ `!` พร่ำเพรื่อ
- `File.Exists()`, `File.ReadAllTextAsync()`, `File.WriteAllTextAsync()` และ `File.AppendAllTextAsync()`
- `Path.Combine()` และ `Directory.CreateDirectory()`
- JSON Serialization, Deserialization และ `JsonSerializerOptions`
- การบันทึก `List<T>` ลง JSON และโหลดกลับมาเป็น `List<T>`
- การจัดการกรณีไฟล์ไม่มีหรือ JSON เสีย

โปรเจกต์นี้ใช้ .NET 10 และเปิด Nullable Reference Types แล้ว หากต้องการรัน ให้เปิด terminal ในโฟลเดอร์ `workshop08b_nullable_file_json` แล้วใช้ `dotnet run`

## Part 1 — Nullable

### 1. `null` คืออะไร

สมมติว่า:

```csharp
string name = "Jirayu";
```

ตัวแปร `name` อ้างถึงสตริง `"Jirayu"` แต่ตัวแปรนี้ไม่มี object ให้อ้างถึง:

```csharp
string? nickname = null;
```

```text
name     → "Jirayu"
nickname → ไม่มี Object
```

`null` ต่างจาก `""`, `0` และ `false` ซึ่งเป็นค่าที่มีอยู่จริง ความหมายของ `null` คือ **ไม่มีค่า / ไม่มี Object อ้างถึงอยู่**

### 2. `string` กับ `string?`

เมื่อเปิด Nullable Reference Types ใน C#:

```csharp
string name = "Jirayu";  // ไม่ควรเป็น null
string? nickname = null;  // เป็น null ได้
```

เครื่องหมาย `?` หลัง `string` ระบุว่าตัวแปรนี้อาจไม่มีค่า คอมไพเลอร์จึงช่วยเตือนเมื่อใช้โดยไม่ตรวจ

### 3. ทำไม `Console.ReadLine()` เป็น `string?`

```csharp
string? input = Console.ReadLine();
```

`Console.ReadLine()` อาจคืน `null` ได้ ดังนั้นชนิดที่คืนคือ `string?` ไม่ใช่ `string`

### 4. Reference Type กับ Value Type

`string` เป็น reference type ส่วน `int`, `decimal`, `bool` และ `DateTime` เป็น value type โดยปกติ `int` เป็น `null` ไม่ได้:

```csharp
int age = 26;
int? unknownAge = null;
```

`int?` เป็นรูปย่อของ `Nullable<int>` สองแบบนี้มีความหมายเดียวกัน และนิยมเขียนแบบแรก:

```csharp
int? age1 = null;
Nullable<int> age2 = null;
```

### 5. ตัวอย่าง Nullable Value Type

สมมติระบบ Employee มีวันที่ลาออก:

```text
คนที่ยังทำงาน: DeletedDate = null
คนที่ลาออก:   DeletedDate = 2026-10-01
```

จึงเหมาะกับ property นี้:

```csharp
public DateTime? DeletedDate { get; set; }
```

แนวคิดนี้พบได้บ่อยกับ EF Core เช่นคัดเฉพาะพนักงานที่ยังไม่ถูก soft delete:

```csharp
.Where(e => e.DeletedDate == null)
```

### 6. Null Check

ตรวจว่าเป็นหรือไม่เป็น `null` ก่อนใช้งาน:

```csharp
if (name is null)
{
    Console.WriteLine("Name is null");
}

if (name is not null)
{
    Console.WriteLine(name);
}
```

`is null` และ `is not null` อ่านความหมายได้ตรงตัว

### 7. Null Conditional Operator `?.`

สมมติค้นหาพนักงานแล้วอาจไม่พบ:

```csharp
Employee? employee = employeeService.FindByCode("999999");
```

ถ้าเขียน `employee.FullName` ทันที คอมไพเลอร์จะเตือนเพราะ `employee` อาจเป็น `null` ให้ใช้:

```csharp
Console.WriteLine(employee?.FullName);
```

| ค่า `employee` | ผลของ `employee?.FullName` |
| --- | --- |
| ไม่เป็น `null` | อ่าน `FullName` |
| เป็น `null` | คืน `null` |

### 8. Null Coalescing Operator `??`

ใช้ค่าด้านขวาเมื่อค่าด้านซ้ายเป็น `null`:

```csharp
string? name = null;
string displayName = name ?? "Unknown";
```

กรณีพนักงาน:

```csharp
Console.WriteLine(employee?.FullName ?? "Employee not found");
```

อ่านว่า “ใช้ชื่อพนักงานถ้ามี ถ้าไม่มีก็แสดง `Employee not found`”

### 9. `??=` คืออะไร

กำหนดค่าก็ต่อเมื่อตัวแปรยังเป็น `null`:

```csharp
string? department = null;
department ??= "UNKNOWN";
```

ถ้า `department` มีค่าอยู่แล้ว คำสั่งนี้จะไม่เปลี่ยนค่าเดิม

### 10. Null Forgiving Operator `!`

ใน Workshop 09B เคยพบ `todos!.Where(...)` เครื่องหมาย `!` ตรงนี้ไม่ได้แปลว่า `not` แต่บอกคอมไพเลอร์ว่า “ฉันมั่นใจว่าตรงนี้ไม่เป็น null หยุดเตือนได้”

```csharp
string? name = GetName();
Console.WriteLine(name!.Length);
```

ถ้า `name` เป็น `null` จริงตอนรัน ก็ยังเกิด `NullReferenceException` ได้ `!` แค่ปิดคำเตือน ไม่ได้ป้องกัน `null` จึงไม่ควรใส่ไปทั่วเพื่อแก้ warning

ตรวจค่าก่อน หรือกำหนดค่าแทนจะปลอดภัยกว่า:

```csharp
if (name is not null)
{
    Console.WriteLine(name.Length);
}

Console.WriteLine(name?.Length ?? 0);
```

## Part 2 — File

ตอนนี้ข้อมูล Employee อยู่ใน `List<Employee>` ใน RAM เมื่อปิดโปรแกรม ข้อมูลนั้นจะหาย:

```text
เปิดโปรแกรม → Add Employee → List<Employee> → ปิดโปรแกรม → ข้อมูลหาย
```

ถ้าจะเก็บข้ามการเปิดโปรแกรม ต้องบันทึกไว้ที่อื่น เช่นไฟล์ ฐานข้อมูล หรือ cloud เวิร์กช็อปนี้เริ่มจากไฟล์ก่อน

### 11. เขียน Text File

```csharp
await File.WriteAllTextAsync(
    "hello.txt",
    "Hello World"
);
```

คำสั่งนี้สร้างไฟล์ `hello.txt` ที่มีข้อความ `Hello World`

### 12. อ่าน File

```csharp
string content = await File.ReadAllTextAsync("hello.txt");
Console.WriteLine(content);
```

ใช้ `await` เพราะ File I/O เป็นงาน I/O-bound เช่นเดียวกับที่เรียนใน Workshop 09

### 13. `WriteAllTextAsync()` เขียนทับ

```csharp
await File.WriteAllTextAsync("log.txt", "A");
await File.WriteAllTextAsync("log.txt", "B");
```

สุดท้าย `log.txt` มีเพียง `B` ไม่ใช่ `AB` เพราะการเรียกครั้งที่สองเขียนทับข้อมูลเดิม

### 14. ถ้าต้องการต่อท้าย ใช้ `AppendAllTextAsync()`

```csharp
await File.AppendAllTextAsync("log.txt", "Hello\n");
await File.AppendAllTextAsync("log.txt", "World\n");
```

ผลลัพธ์ในไฟล์:

```text
Hello
World
```

เหมาะกับงานอย่าง simple log

### 15. ตรวจว่า File มีหรือไม่

```csharp
if (File.Exists("employees.json"))
{
    Console.WriteLine("File exists");
}
```

เรื่องนี้สำคัญตอนโหลด JSON เพราะ `File.ReadAllTextAsync("employees.json")` จะเกิด exception ถ้าไฟล์ไม่มี

### 16. Folder และ `Path.Combine()`

ไม่ควรกระจาย path ที่เขียนเอง เช่น `"Data/employees.json"` หรือ `"Data\\employees.json"` ไปทั่วโปรแกรม ให้ประกอบจากแต่ละส่วน:

```csharp
string filePath = Path.Combine(
    "Data",
    "employees.json"
);
```

`Path.Combine` จะได้ path ที่เหมาะกับระบบปฏิบัติการ

### 17. สร้าง Directory

```csharp
Directory.CreateDirectory("Data");
```

ถ้าโฟลเดอร์มีอยู่แล้วก็ใช้ต่อได้ ไม่ต้องตรวจทุกครั้ง ดังนั้นก่อนบันทึกไฟล์อาจเขียน:

```csharp
string directory = "Data";
Directory.CreateDirectory(directory);

string filePath = Path.Combine(directory, "employees.json");
```

## Part 3 — JSON

JSON ย่อมาจาก JavaScript Object Notation ใน Workshop External API เคยเห็นข้อมูลแบบนี้:

```json
{
  "userId": 1,
  "id": 1,
  "title": "Test",
  "completed": false
}
```

เวิร์กช็อปนี้จะทำทั้งสองทิศทาง:

```text
บันทึก: C# Object → JSON → File
โหลด:   File → JSON → C# Object
```

### 18. Serialization

Serialization คือการแปลง C# object เป็น JSON:

```csharp
using System.Text.Json;

Todo todo = new Todo
{
    UserId = 1,
    Id = 10,
    Title = "Learn C#",
    Completed = false
};

string json = JsonSerializer.Serialize(todo);
Console.WriteLine(json);
```

ผลลัพธ์ประมาณนี้:

```json
{"UserId":1,"Id":10,"Title":"Learn C#","Completed":false}
```

### 19. JSON แบบอ่านง่าย

กำหนด `WriteIndented = true`:

```csharp
JsonSerializerOptions options = new JsonSerializerOptions
{
    WriteIndented = true
};

string json = JsonSerializer.Serialize(todo, options);
```

ผลลัพธ์:

```json
{
  "UserId": 1,
  "Id": 10,
  "Title": "Learn C#",
  "Completed": false
}
```

### 20. Deserialization

Deserialization คือการแปลง JSON กลับเป็น C# object:

```csharp
Todo? todo = JsonSerializer.Deserialize<Todo>(json);
```

ผลลัพธ์เป็น `Todo?` เพราะ `Deserialize` อาจคืน `null` ได้ จึงต้องตรวจหรือเตรียมค่าแทนก่อนใช้

## Part 4 — Workshop Project

### 21. ทำไมสร้าง Model ใหม่

เวิร์กช็อปก่อนมี `Employee` แบบ abstract และชนิดย่อย `FullTimeEmployee`, `ContractEmployee`, `DailyEmployee` หากนำ object หลายชนิดนี้มา serialize/deserialize โดยตรง จะมีเรื่อง polymorphism เพิ่มเข้ามาอีกชุด

เพื่อโฟกัสที่ File และ JSON ก่อน เราจึงสร้างโมเดลสำหรับข้อมูลที่จะเก็บในไฟล์โดยเฉพาะ ชื่อ `EmployeeRecord`

### 22. `EmployeeRecord.cs`

สร้างไฟล์ [`Models/EmployeeRecord.cs`](Models/EmployeeRecord.cs):

```csharp
namespace workshop08b_nullable_file_json.Models;

public class EmployeeRecord
{
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
```

`UpdatedAt` เป็น `DateTime?` เพราะพนักงานที่เพิ่งสร้างยังไม่เคยถูกแก้ไข ค่านี้จึงเป็น `null` ได้ เป็นตัวอย่าง Nullable ที่มีเหตุผลจากข้อมูลจริง

### 23. สร้างข้อมูล

```csharp
List<EmployeeRecord> employees = new()
{
    new EmployeeRecord
    {
        EmployeeCode = "260129",
        FullName = "Jirayu",
        Department = "MIS",
        Salary = 20000m,
        CreatedAt = DateTime.Now
    },

    new EmployeeRecord
    {
        EmployeeCode = "236002",
        FullName = "James",
        Department = "IT",
        Salary = 25000m,
        CreatedAt = DateTime.Now
    }
};
```

เราไม่ได้กำหนด `UpdatedAt` จึงมีค่า `null`

### 24. Serialize `List<EmployeeRecord>`

```csharp
JsonSerializerOptions options = new JsonSerializerOptions
{
    WriteIndented = true
};

string json = JsonSerializer.Serialize(employees, options);
```

```text
List<EmployeeRecord> → Serialize → string JSON
```

### 25. Save JSON ลง File

```csharp
string directory = "Data";
Directory.CreateDirectory(directory);

string filePath = Path.Combine(directory, "employees.json");
await File.WriteAllTextAsync(filePath, json);
```

จะได้โครงสร้างประมาณนี้ โดยตำแหน่ง `Data` ขึ้นอยู่กับ working directory ที่ใช้รัน:

```text
workshop08b_nullable_file_json/
├── Program.cs
├── Models/
│   └── EmployeeRecord.cs
└── Data/
    └── employees.json
```

### 26. JSON ที่ได้

เมื่อใช้ `WriteIndented` และยังไม่ได้ตั้ง `PropertyNamingPolicy` ผลลัพธ์ประมาณนี้ (เวลาจริงขึ้นอยู่กับตอนรัน):

```json
[
  {
    "EmployeeCode": "260129",
    "FullName": "Jirayu",
    "Department": "MIS",
    "Salary": 20000,
    "CreatedAt": "2026-10-16T08:30:00",
    "UpdatedAt": null
  },
  {
    "EmployeeCode": "236002",
    "FullName": "James",
    "Department": "IT",
    "Salary": 25000,
    "CreatedAt": "2026-10-16T08:31:00",
    "UpdatedAt": null
  }
]
```

### 27. Load จาก File

เริ่มจากตรวจว่าไฟล์มีหรือไม่:

```csharp
if (!File.Exists(filePath))
{
    Console.WriteLine("Employee file not found.");
    return;
}

string jsonFromFile = await File.ReadAllTextAsync(filePath);
List<EmployeeRecord>? employeesFromFile =
    JsonSerializer.Deserialize<List<EmployeeRecord>>(jsonFromFile);
```

```text
File → string JSON → Deserialize → List<EmployeeRecord>?
```

### 28. จัดการ `null`

แทนการใส่ `!` กับ `employeesFromFile` ให้เตรียมรายการว่างเมื่อ deserialize ได้ `null`:

```csharp
List<EmployeeRecord> employeesFromFile =
    JsonSerializer.Deserialize<List<EmployeeRecord>>(jsonFromFile)
    ?? new List<EmployeeRecord>();
```

อ่านว่า “ถ้าได้ List ก็ใช้ List นั้น ถ้าได้ `null` ให้สร้าง List ว่าง” นี่คือการใช้ `??` กับ Nullable ในงานจริง อย่างไรก็ตาม JSON ที่รูปแบบผิดจะโยน `JsonException` ไม่ได้เปลี่ยนเป็น List ว่างด้วย `??`

### 29. แสดง Employee ที่โหลดกลับมา

```csharp
foreach (EmployeeRecord employee in employeesFromFile)
{
    Console.WriteLine(
        $"{employee.EmployeeCode} | " +
        $"{employee.FullName} | " +
        $"{employee.Department} | " +
        $"{employee.Salary:N2}"
    );
}
```

### 30. แยกเป็น File Service

จาก Workshop 06 เราแยกความรับผิดชอบออกจาก `Program.cs` โดยสร้าง:

```text
Services/
├── IEmployeeFileService.cs
└── EmployeeFileService.cs
```

Interface ในไฟล์ [`IEmployeeFileService.cs`](Services/IEmployeeFileService.cs):

```csharp
using workshop08b_nullable_file_json.Models;

namespace workshop08b_nullable_file_json.Services;

public interface IEmployeeFileService
{
    Task SaveAsync(List<EmployeeRecord> employees);
    Task<List<EmployeeRecord>> LoadAsync();
}
```

### 31. `EmployeeFileService`

ไฟล์ [`EmployeeFileService.cs`](Services/EmployeeFileService.cs) จัดการโฟลเดอร์ การบันทึก และการโหลด JSON ตัวอย่างด้านล่างแสดงขั้นตอนหลักครบถ้วน:

```csharp
using System.Text.Json;
using workshop08b_nullable_file_json.Models;

namespace workshop08b_nullable_file_json.Services;

public class EmployeeFileService : IEmployeeFileService
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options;

    public EmployeeFileService(string filePath)
    {
        _filePath = filePath;
        _options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    public async Task SaveAsync(List<EmployeeRecord> employees)
    {
        string? directory = Path.GetDirectoryName(_filePath);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string json = JsonSerializer.Serialize(employees, _options);
        await File.WriteAllTextAsync(_filePath, json);
    }

    public async Task<List<EmployeeRecord>> LoadAsync()
    {
        if (!File.Exists(_filePath))
        {
            return new List<EmployeeRecord>();
        }

        string json = await File.ReadAllTextAsync(_filePath);
        List<EmployeeRecord>? employees =
            JsonSerializer.Deserialize<List<EmployeeRecord>>(json, _options);

        return employees ?? new List<EmployeeRecord>();
    }
}
```

### 32. Nullable ใน `Path.GetDirectoryName()`

ดูบรรทัดนี้ใน Service:

```csharp
string? directory = Path.GetDirectoryName(_filePath);
```

บาง path ไม่มีส่วน directory เช่น `"employees.json"` ดังนั้น `Path.GetDirectoryName()` อาจคืน `null` จึงต้องตรวจ:

```csharp
if (!string.IsNullOrWhiteSpace(directory))
{
    Directory.CreateDirectory(directory);
}
```

นี่คือตัวอย่าง Nullable ที่มาจาก API จริง

### 33. `Program.cs`

หลังแยก Service แล้ว `Program.cs` เรียก `SaveAsync()` และ `LoadAsync()` ผ่าน interface ได้ ตัวอย่างการบันทึกและแสดงผล:

```csharp
using workshop08b_nullable_file_json.Models;
using workshop08b_nullable_file_json.Services;

string filePath = Path.Combine("Data", "employees.json");
IEmployeeFileService fileService = new EmployeeFileService(filePath);

List<EmployeeRecord> employees = new()
{
    new EmployeeRecord
    {
        EmployeeCode = "260129",
        FullName = "Jirayu",
        Department = "MIS",
        Salary = 20000m,
        CreatedAt = DateTime.Now
    },
    new EmployeeRecord
    {
        EmployeeCode = "236002",
        FullName = "James",
        Department = "IT",
        Salary = 25000m,
        CreatedAt = DateTime.Now
    }
};

await fileService.SaveAsync(employees);
Console.WriteLine("Employees saved.");

List<EmployeeRecord> loadedEmployees = await fileService.LoadAsync();
Console.WriteLine("===== Employees From File =====");

foreach (EmployeeRecord employee in loadedEmployees)
{
    Console.WriteLine(
        $"{employee.EmployeeCode} | " +
        $"{employee.FullName} | " +
        $"{employee.Department} | " +
        $"{employee.Salary:N2} THB"
    );
}
```

ไฟล์ [`Program.cs`](Program.cs) ในโปรเจกต์มีตัวอย่างเพิ่มและแก้ไขพนักงานต่อจากขั้นตอนนี้ด้วย

### 34. Error Handling

ไฟล์ JSON อาจเสีย เช่นมีคนแก้เนื้อหาเป็น `ABC THIS IS NOT JSON` เมื่อ `JsonSerializer.Deserialize(...)` อ่านไฟล์นี้อาจเกิด `JsonException` ส่วนการเข้าถึงไฟล์อาจเกิด `IOException`

```csharp
try
{
    List<EmployeeRecord> employees = await fileService.LoadAsync();
    // ใช้ข้อมูล employees
}
catch (JsonException ex)
{
    Console.WriteLine($"Invalid JSON: {ex.Message}");
}
catch (IOException ex)
{
    Console.WriteLine($"File error: {ex.Message}");
}
```

ตรงนี้นำเรื่อง Exception Handling จาก Workshop 08A กลับมาใช้

### 35. `FileNotFoundException` ต้อง catch ไหม?

`LoadAsync()` ในตัวอย่างตรวจไฟล์ก่อน:

```csharp
if (!File.Exists(_filePath))
{
    return new List<EmployeeRecord>();
}
```

เราเลือกตีความว่า **ไฟล์ไม่มี = ยังไม่มีข้อมูล** จึงคืน List ว่าง ไม่จำเป็นต้องถือว่าเป็น error ทุกระบบอาจเลือกต่างกันได้ นี่เป็น design decision ของโปรเจกต์นี้

### 36. JSON Options

สองตัวเลือกแรกที่ใช้:

```csharp
new JsonSerializerOptions
{
    WriteIndented = true,
    PropertyNameCaseInsensitive = true
};
```

| ตัวเลือก | ผล |
| --- | --- |
| `WriteIndented = true` | เขียน JSON พร้อมย่อหน้า อ่านง่าย |
| `PropertyNameCaseInsensitive = true` | ตอน deserialize ไม่แยกตัวพิมพ์ใหญ่เล็กของชื่อ property เช่น `employeeCode`, `EmployeeCode`, `EMPLOYEECODE` |

### 37. camelCase JSON

ถ้าต้องการ JSON แบบที่พบทั่วไปใน Web API:

```json
{
  "employeeCode": "260129",
  "fullName": "Jirayu"
}
```

แทนชื่อ property แบบ C#:

```json
{
  "EmployeeCode": "260129",
  "FullName": "Jirayu"
}
```

ให้เพิ่ม `PropertyNamingPolicy = JsonNamingPolicy.CamelCase`:

```csharp
_options = new JsonSerializerOptions
{
    WriteIndented = true,
    PropertyNameCaseInsensitive = true,
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
};
```

ผลลัพธ์ประมาณนี้:

```json
{
  "employeeCode": "260129",
  "fullName": "Jirayu",
  "department": "MIS",
  "salary": 20000
}
```

ตัวเลือกนี้ใกล้เคียงกับ JSON จาก API ที่ใช้ใน Workshop 09B และ [`EmployeeFileService.cs`](Services/EmployeeFileService.cs) ปัจจุบันก็ตั้งค่าไว้แล้ว ดังนั้น JSON ที่ Service จริงเขียนจะใช้ `camelCase` แม้ตัวอย่างในหัวข้อ 26 ยังแสดงค่าเริ่มต้นแบบ `PascalCase`

## แบบฝึกหัดและ Bonus

### แบบฝึกหัด Workshop 08B

ให้สร้างโปรเจกต์ตามโครงสร้างนี้:

```text
workshop08b_nullable_file_json/
├── Program.cs
├── Data/
│   └── employees.json
├── Models/
│   └── EmployeeRecord.cs
└── Services/
    ├── IEmployeeFileService.cs
    └── EmployeeFileService.cs
```

งานหลัก:

1. สร้าง `EmployeeRecord` ที่มี `DateTime? UpdatedAt`
2. สร้างพนักงานอย่างน้อย 3 คน
3. Serialize `List<EmployeeRecord>` เป็น JSON
4. Save ลง `Data/employees.json`
5. Load ไฟล์กลับมา
6. Deserialize กลับเป็น `List<EmployeeRecord>`
7. แสดงข้อมูลพนักงานทุกคน
8. ถ้าไฟล์ไม่มี ให้คืน List ว่าง
9. ใช้ `??` แทนการใช้ `!` กับผลลัพธ์ที่อาจเป็น `null`
10. จับ `JsonException` และ `IOException`

### Bonus 1 — Add Employee แล้ว Save ใหม่

โหลดข้อมูลเดิมก่อน:

```csharp
List<EmployeeRecord> employees = await fileService.LoadAsync();
```

เพิ่มพนักงาน แล้วบันทึกอีกครั้ง:

```csharp
employees.Add(
    new EmployeeRecord
    {
        EmployeeCode = "777777",
        FullName = "New Employee",
        Department = "C0",
        Salary = 22000m,
        CreatedAt = DateTime.Now
    }
);

await fileService.SaveAsync(employees);
```

เปิดไฟล์ JSON ตรวจว่ามีพนักงานใหม่หรือไม่

### Bonus 2 — Update Employee

`FirstOrDefault` อาจหาไม่พบ จึงคืน `EmployeeRecord?` ตรวจค่าก่อนแก้โดยไม่ใช้ `!`:

```csharp
EmployeeRecord? employee = employees.FirstOrDefault(
    e => e.EmployeeCode == "260129"
);

if (employee is not null)
{
    employee.Department = "C0";
    employee.UpdatedAt = DateTime.Now;
}

await fileService.SaveAsync(employees);
```

โจทย์นี้รวม Nullable, LINQ, JSON และ File ไว้ด้วยกัน

### Bonus 3 — ป้องกัน Employee Code ซ้ำ

ตรวจด้วย `Any` ก่อนเพิ่ม:

```csharp
bool exists = employees.Any(
    e => e.EmployeeCode == newEmployee.EmployeeCode
);

if (exists)
{
    throw new DuplicateEmployeeException(newEmployee.EmployeeCode);
}
```

แล้วให้ `Program.cs` จัดการ exception:

```csharp
catch (DuplicateEmployeeException ex)
{
    Console.WriteLine(ex.Message);
}
```

ตอนนี้เนื้อหา Workshop 06–09 เริ่มเชื่อมเข้าด้วยกันแทบทั้งหมดแล้ว

## สรุป Nullable

ใช้ตารางนี้เป็น cheat sheet:

| Syntax | ความหมาย |
| --- | --- |
| `string?` | `string` เป็น `null` ได้ |
| `int?` | `int` เป็น `null` ได้ |
| `x is null` | ตรวจว่า `x` เป็น `null` |
| `x is not null` | ตรวจว่า `x` ไม่เป็น `null` |
| `x?.Name` | ถ้า `x` ไม่เป็น `null` ค่อยเข้าถึง `Name` |
| `x ?? defaultValue` | ถ้า `x` เป็น `null` ใช้ค่า default |
| `x ??= value` | ถ้า `x` เป็น `null` ค่อยกำหนดค่า |
| `x!` | บอกคอมไพเลอร์ว่าเราเชื่อว่า `x` ไม่เป็น `null` |

> **จำไว้:** `!` ไม่ได้ทำให้ Object ไม่เป็น `null` มันแค่ปิด Nullable Warning เท่านั้น

## Phase 1 หลังจบ Workshop นี้

เมื่อทำโจทย์นี้ผ่าน Roadmap Phase 1 จะครบ:

| Workshop | หัวข้อ | สถานะ |
| --- | --- | --- |
| 01 | Variable / Data Type / Input Output | ✅ |
| 02 | if / switch / Loop / Method | ✅ |
| 03 | `List<T>` / Collection | ✅ |
| 04 | Class / Object / Encapsulation | ✅ |
| 05 | Inheritance / Abstraction / Polymorphism | ✅ |
| 06 | Interface / Dependency Injection | ✅ |
| 07 | LINQ | ✅ |
| 08A | Exception Handling | ✅ |
| 08B | Nullable + File + JSON | ⏳ ตอนนี้ |
| 09A | Task / async / await | ✅ |
| 09B | HttpClient / External API | ✅ |

จากนั้นจะขึ้น Phase 2: Database + ASP.NET Core โดยเริ่มจาก SQL Server + EF Core: `DbContext`, `DbSet`, Connection String, DI และ CRUD แบบ Async

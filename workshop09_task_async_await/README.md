# Workshop 09: `Task`, `async` และ `await`

Workshop นี้สำคัญมาก เพราะเมื่อเข้าสู่ EF Core, SQL Server และ ASP.NET Core API คุณจะพบโค้ดลักษณะนี้อยู่เสมอ:

```csharp
await _context.Employees.ToListAsync();
await _context.SaveChangesAsync();

Employee? employee =
    await _context.Employees.FirstOrDefaultAsync(...);
```

ก่อนจะจำ Syntax เราจะทำความเข้าใจกันก่อนว่า **ทำไมจึงต้องใช้ `async` ตั้งแต่แรก**

> **แนวคิดหลัก**
>
> `async`/`await` เหมาะกับงานที่ต้องรอ I/O เช่น Database, API, File และ Network โดยไม่จำเป็นต้องบล็อก Thread ไว้ระหว่างรอ

---

## เป้าหมายของ Workshop 09

หลังจบ Workshop นี้ คุณควรเข้าใจเรื่องต่อไปนี้:

- Synchronous และ Asynchronous คืออะไร
- `Task` และ `Task<T>` ต่างกันอย่างไร
- `async` และ `await` ทำหน้าที่อะไร
- ทำไม `await` ไม่ได้แปลว่า “สร้าง Thread ใหม่”
- I/O-bound คืออะไร
- `Task.Delay()` ต่างจาก `Thread.Sleep()` อย่างไร
- เหตุใด Async Method จึงควรลงท้ายด้วย `Async`
- ทำไมโดยทั่วไปไม่ควรใช้ `async void`
- การทำงานแบบ “Async all the way” เป็นอย่างไร

---

## 1. เริ่มจาก Synchronous ก่อน

สมมติว่าเรามี Method ต่อไปนี้:

```csharp
static void GetEmployee()
{
    Console.WriteLine("Start");

    Thread.Sleep(3000);

    Console.WriteLine("Employee loaded");
}
```

เรียกใช้งานดังนี้:

```csharp
GetEmployee();
Console.WriteLine("Program finished");
```

ผลลัพธ์:

```text
Start

[รอ 3 วินาที]

Employee loaded
Program finished
```

จุดสำคัญอยู่ที่บรรทัดนี้:

```csharp
Thread.Sleep(3000);
```

Thread ที่กำลังทำงานจะถูกบล็อกและต้องรออยู่ 3 วินาทีเต็ม

---

## 2. ทำไมเรื่องนี้จึงสำคัญกับ Web Server

สมมติว่า ASP.NET Core ได้รับ Request:

```http
GET /employees
```

จากนั้น Application ต้องส่งคำสั่งไปยัง SQL Server:

```text
ASP.NET Core
     |
     | SELECT ...
     v
 SQL Server
```

Database อาจใช้เวลา 100 ms, 500 ms หรือ 2 วินาที ในช่วงเวลานั้น CPU ไม่ได้กำลังคำนวณข้อมูล Employee แต่กำลัง **รอ Database**

หากเราบล็อก Thread ลำดับการทำงานจะเป็นดังนี้:

```text
Thread
  |
  | ส่ง SQL
  |
  |...............รอ................
  |
  | Database ตอบ
  v
ทำงานต่อ
```

ระหว่างรอ Thread นั้นไม่สามารถนำไปทำงานอื่นได้ หากมี Request จำนวนมาก การใช้ Thread จำนวนมากเพื่อยืนรอ Database จึงไม่เหมาะสม

---

## 3. แนวคิดของ Async

การทำงานแบบ Asynchronous มีแนวคิดดังนี้:

```text
ส่งงาน I/O ออกไป
        ↓
งานยังไม่เสร็จ
        ↓
ไม่ต้องบล็อก Thread ไว้ระหว่างรอ
        ↓
เมื่อ I/O เสร็จ
        ↓
กลับมาทำงานต่อ
```

ตัวอย่าง:

```csharp
await Task.Delay(3000);
```

Method จะรอให้ Task ทำงานเสร็จ แต่ไม่ได้หมายความว่าต้องมี Thread หนึ่งตัวนั่ง `Sleep` ตลอดทั้ง 3 วินาที

---

## 4. `Task` คืออะไร

ให้เริ่มจากความหมายง่ายที่สุด:

> `Task` คือตัวแทนของงานที่อาจยังทำไม่เสร็จ

ตัวอย่าง:

```csharp
Task task = Task.Delay(3000);
```

ตัวแปร `task` ไม่ใช่ `int`, `string` หรือ `Employee` แต่เป็น Object ที่แทน “งาน Delay 3 วินาทีนี้”

เราสามารถรอให้งานนั้นเสร็จได้ด้วย:

```csharp
await task;
```

ความหมายคือ “รอจนงานนี้เสร็จ แล้วจึงทำบรรทัดถัดไป”

---

## 5. Method ปกติกับ Async Method

Method ปกติ:

```csharp
static void PrintMessage()
{
    Console.WriteLine("Hello");
}
```

Async Method:

```csharp
static async Task PrintMessageAsync()
{
    await Task.Delay(1000);

    Console.WriteLine("Hello");
}
```

สังเกตองค์ประกอบสำคัญ 3 อย่าง:

1. มีคำว่า `async`
2. คืนค่าเป็น `Task`
3. ชื่อ Method ลงท้ายด้วย `Async`

---

## 6. `async` คืออะไร

จาก Method นี้:

```csharp
static async Task PrintMessageAsync()
```

คำว่า `async` บอก Compiler ว่า Method นี้สามารถใช้ `await` ได้

โค้ดต่อไปนี้จึง Compile ไม่ผ่าน เพราะ Method ไม่ได้ประกาศเป็น `async`:

```csharp
static Task PrintMessageAsync()
{
    await Task.Delay(1000);
}
```

---

## 7. `await` คืออะไร

```csharp
await Task.Delay(1000);
```

อ่านแบบง่าย ๆ ว่า “รอ Task นี้ให้เสร็จก่อน แล้วจึงทำบรรทัดถัดไป”

ตัวอย่าง:

```csharp
Console.WriteLine("A");

await Task.Delay(2000);

Console.WriteLine("B");
```

ผลลัพธ์ยังคงเรียงตามลำดับ:

```text
A

[รอ 2 วินาที]

B
```

แล้วต่างจาก Synchronous อย่างไร ในเมื่อยังต้องรอเหมือนกัน?

คำตอบคือ **ต่างกันที่วิธีการรอ**

| รูปแบบ | การทำงานระหว่างรอ |
|---|---|
| `Thread.Sleep()` | บล็อก Thread |
| `await` กับ I/O Task | พัก Method และคืนการควบคุมระหว่างรอ |

---

## 8. `Task` กับ `Task<T>`

### ไม่มีค่าผลลัพธ์ที่ต้องคืน

Method เดิม:

```csharp
void Add(...)
```

เมื่อเป็น Async มักเปลี่ยนเป็น:

```csharp
Task AddAsync(...)
```

ตัวอย่าง:

```csharp
static async Task SaveAsync()
{
    await Task.Delay(1000);

    Console.WriteLine("Saved");
}
```

### มีค่าผลลัพธ์ที่ต้องคืน

Method เดิม:

```csharp
Employee? FindByCode(...)
```

เมื่อเป็น Async จะเปลี่ยนเป็น:

```csharp
Task<Employee?> FindByCodeAsync(...)
```

ตัวอย่าง:

```csharp
static async Task<string> GetNameAsync()
{
    await Task.Delay(1000);

    return "Jirayu";
}
```

เรียกใช้งาน:

```csharp
string name = await GetNameAsync();
```

ให้มองการเปลี่ยนชนิดข้อมูลดังนี้:

```text
string      → Task<string>
Employee?   → Task<Employee?>
```

---

## 9. `await` แกะค่าออกจาก `Task<T>`

สมมติว่ามี Method นี้:

```csharp
static async Task<int> GetNumberAsync()
{
    await Task.Delay(1000);

    return 100;
}
```

ถ้าเรียกโดยไม่ใช้ `await`:

```csharp
Task<int> numberTask = GetNumberAsync();
```

ตัวแปรที่ได้คือ `Task<int>` แต่เมื่อใช้ `await`:

```csharp
int number = await GetNumberAsync();
```

เราจะได้ค่าเป็น `int`

```text
GetNumberAsync()        → Task<int>
await GetNumberAsync()  → int
```

> `await` ไม่ได้เปลี่ยนชนิดข้อมูลแบบการ Cast แต่เป็นการรอ Task ให้เสร็จ แล้วนำผลลัพธ์จาก `Task<T>` ออกมา

---

## 10. ทดลองกับ `Employee`

สร้าง Method เพื่อจำลองการอ่านข้อมูลจาก Database:

```csharp
static async Task<Employee?> GetEmployeeFromDatabaseAsync(
    string employeeCode
)
{
    Console.WriteLine("Querying database...");

    await Task.Delay(2000);

    return new FullTimeEmployee(
        employeeCode,
        "Jirayu",
        "MIS",
        5m,
        100m
    );
}
```

เรียกใช้งาน:

```csharp
Employee? employee =
    await GetEmployeeFromDatabaseAsync("260129");

if (employee is not null)
{
    Console.WriteLine(employee.FullName);
}
```

สังเกตชนิดข้อมูล:

```text
Method คืนค่า    → Task<Employee?>
ค่าหลัง await    → Employee?
```

---

## 11. Top-level Program ใช้ `await` ได้ทันที

Workshop นี้ใช้ Top-level Statements ใน `Program.cs` จึงสามารถใช้ `await` ได้โดยตรง:

```csharp
Console.WriteLine("Start");

await Task.Delay(2000);

Console.WriteLine("Finished");
```

---

## 12. เปลี่ยน Workshop 08 ให้เป็น Async

Interface เดิม:

```csharp
public interface IEmployeeService
{
    void Add(Employee employee);
    Employee? FindByCode(string employeeCode);
    IReadOnlyList<Employee> GetAll();
    void Remove(string employeeCode);
}
```

เปลี่ยนเป็นเวอร์ชัน Async:

```csharp
public interface IEmployeeService
{
    Task AddAsync(Employee employee);

    Task<Employee?> FindByCodeAsync(
        string employeeCode
    );

    Task<IReadOnlyList<Employee>> GetAllAsync();

    Task RemoveAsync(string employeeCode);
}
```

---

## 13. ทำไมชื่อ Method ต้องลงท้ายด้วย `Async`

ในทางเทคนิค C# ไม่ได้บังคับ โค้ดนี้สามารถ Compile ได้:

```csharp
Task FindEmployee()
```

แต่ convention ของ .NET นิยมตั้งชื่อว่า:

```csharp
Task FindEmployeeAsync()
```

เมื่ออ่านโค้ดต่อไปนี้ เราจึงรู้ทันทีว่า Method ทำงานแบบ Asynchronous:

```csharp
await employeeService.FindByCodeAsync(code);
```

Workshop นี้จะใช้ convention ดังกล่าวกับ Async Method ทุกตัว

---

## 14. `EmployeeService` แบบจำลอง Async

เนื่องจากตอนนี้ยังไม่มี Database จริง เราจะใช้ `Task.Delay()` เพื่อจำลองการรอ I/O:

```csharp
public class EmployeeService : IEmployeeService
{
    private readonly List<Employee> _employees = new();

    public async Task AddAsync(Employee employee)
    {
        await Task.Delay(500);

        bool isDuplicate =
            _employees.Any(e =>
                string.Equals(
                    e.EmployeeCode,
                    employee.EmployeeCode,
                    StringComparison.OrdinalIgnoreCase
                )
            );

        if (isDuplicate)
        {
            throw new DuplicateEmployeeException(
                employee.EmployeeCode
            );
        }

        _employees.Add(employee);
    }

    public async Task<Employee?> FindByCodeAsync(
        string employeeCode
    )
    {
        await Task.Delay(500);

        return _employees.FirstOrDefault(e =>
            string.Equals(
                e.EmployeeCode,
                employeeCode,
                StringComparison.OrdinalIgnoreCase
            )
        );
    }

    public async Task<IReadOnlyList<Employee>> GetAllAsync()
    {
        await Task.Delay(500);

        return _employees.AsReadOnly();
    }

    public async Task RemoveAsync(string employeeCode)
    {
        Employee? employee =
            await FindByCodeAsync(employeeCode);

        if (employee is null)
        {
            throw new EmployeeNotFoundException(
                employeeCode
            );
        }

        _employees.Remove(employee);
    }
}
```

ตอนนี้ `Task.Delay()` มีไว้เพื่อการฝึกเท่านั้น เมื่อใช้ EF Core จะถูกแทนด้วย I/O จริง เช่น:

```csharp
await _context.Employees.ToListAsync();
```

---

## 15. ทำไม `RemoveAsync()` ต้องใช้ `await`

พิจารณาโค้ดนี้:

```csharp
Employee? employee =
    await FindByCodeAsync(employeeCode);
```

เหตุผลที่ต้องใช้ `await` คือ:

```text
FindByCodeAsync(employeeCode)  → Task<Employee?>
ค่าที่เราต้องการ                 → Employee?
```

ดังนั้นจึงต้องใช้ `await` เพื่อรอและนำค่า `Employee?` ออกมา

---

## 16. `EmployeeManager` ต้องเป็น Async ตาม

Method เดิม:

```csharp
public void Register(Employee employee)
{
    _employeeService.Add(employee);
}
```

เมื่อ Service เปลี่ยนเป็น:

```csharp
Task AddAsync(Employee employee)
```

Manager ที่เรียก Service ก็ควรเปลี่ยนตาม:

```csharp
public async Task RegisterAsync(Employee employee)
{
    await _employeeService.AddAsync(employee);
}
```

แนวคิดนี้เรียกว่า **Async all the way** กล่าวคือ เมื่อชั้นล่างเป็น Async ชั้นที่เรียกใช้งานก็มักต้องเป็น Async ต่อขึ้นมา

```text
Program
   ↓ await
EmployeeManager.RegisterAsync()
   ↓ await
EmployeeService.AddAsync()
   ↓ await
Database / I/O
```

---

## 17. `EmployeeManager` ฉบับ Async

```csharp
public class EmployeeManager
{
    private readonly IEmployeeService _employeeService;

    public EmployeeManager(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    public async Task RegisterAsync(Employee employee)
    {
        await _employeeService.AddAsync(employee);
    }

    public async Task<Employee> GetEmployeeAsync(
        string employeeCode
    )
    {
        Employee? employee =
            await _employeeService.FindByCodeAsync(
                employeeCode
            );

        if (employee is null)
        {
            throw new EmployeeNotFoundException(
                employeeCode
            );
        }

        return employee;
    }

    public async Task RemoveEmployeeAsync(
        string employeeCode
    )
    {
        await _employeeService.RemoveAsync(employeeCode);
    }

    public async Task<IReadOnlyList<Employee>>
        GetEmployeesAsync()
    {
        return await _employeeService.GetAllAsync();
    }
}
```

---

## 18. `Program.cs` ก็ต้องใช้ `await`

จากเดิม:

```csharp
employeeManager.Register(emp1);
```

เปลี่ยนเป็น:

```csharp
await employeeManager.RegisterAsync(emp1);
```

ค้นหา Employee:

```csharp
Employee employee =
    await employeeManager.GetEmployeeAsync("260129");
```

อ่านข้อมูลทั้งหมด:

```csharp
IReadOnlyList<Employee> employees =
    await employeeManager.GetEmployeesAsync();
```

---

## 19. `try`/`catch` กับ Async

สามารถใช้ `try`/`catch` ได้เหมือนเดิม:

```csharp
try
{
    await employeeManager.RegisterAsync(emp1);

    Console.WriteLine(
        $"Registered: {emp1.EmployeeCode}"
    );
}
catch (DuplicateEmployeeException ex)
{
    Console.WriteLine(
        $"Duplicate: {ex.Message}"
    );
}
```

Exception ที่เกิดใน Async Method จะกลับมาที่จุด `await` และ `catch` สามารถจับได้ตามปกติ

---

## 20. สร้าง Async Helper

```csharp
static async Task TryRegisterEmployeeAsync(
    EmployeeManager manager,
    Employee employee
)
{
    try
    {
        await manager.RegisterAsync(employee);

        Console.WriteLine(
            $"Registered: {employee.FullName}"
        );
    }
    catch (DuplicateEmployeeException ex)
    {
        Console.WriteLine(
            $"Duplicate: {ex.Message}"
        );
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(
            $"Invalid data: {ex.Message}"
        );
    }
    catch (Exception ex)
    {
        Console.WriteLine(
            $"Unexpected error: {ex.Message}"
        );
    }
}
```

เรียกใช้งาน:

```csharp
await TryRegisterEmployeeAsync(employeeManager, emp1);
await TryRegisterEmployeeAsync(employeeManager, emp2);
```

Method นี้คืนค่าเป็น `Task` ไม่ใช่ `void`:

```csharp
static async Task TryRegisterEmployeeAsync(...)
```

---

## 21. ทำไมไม่ควรใช้ `async void`

โดยทั่วไปไม่ควรเขียน:

```csharp
static async void RegisterAsync()
{
    await Task.Delay(1000);
}
```

Async Method ควรคืนค่าเป็น `Task` หรือ `Task<T>`:

```csharp
static async Task RegisterAsync()
static async Task<Employee> GetEmployeeAsync()
```

`async void` จัดการ Completion และ Exception ได้ยากกว่า อีกทั้งผู้เรียกไม่สามารถ `await` ได้ โดยมีข้อยกเว้นสำหรับกรณีพิเศษ เช่น Event Handler:

```csharp
private async void Button_Click(...)
```

> **หลักที่ควรจำ:** Async Method ใช้ `Task` หรือ `Task<T>` เป็นค่าเริ่มต้น

---

## 22. `Task.Delay()` กับ `Thread.Sleep()`

ทั้งสองคำสั่งดูคล้ายกันเพราะเป็นการ “รอเวลา” แต่มีแนวคิดต่างกันมาก

| คำสั่ง | ความหมาย |
|---|---|
| `Thread.Sleep(3000)` | หยุดและบล็อก Thread เป็นเวลา 3 วินาที |
| `await Task.Delay(3000)` | Method ยังทำงานต่อไม่ได้ แต่ไม่ต้องบล็อก Thread ไว้แบบ `Sleep` |

สำหรับการฝึก Async ใน Workshop นี้ ให้ใช้:

```csharp
await Task.Delay(3000);
```

---

## 23. Async ไม่ได้แปลว่า Parallel

โค้ดต่อไปนี้ยังทำงานตามลำดับ:

```csharp
await AddAsync(emp1);
await AddAsync(emp2);
await AddAsync(emp3);
```

```text
emp1 เสร็จ
    ↓
emp2 เสร็จ
    ↓
emp3 เสร็จ
```

`async` ไม่ได้แปลว่า “ทำทุกอย่างพร้อมกัน” แต่เกี่ยวข้องกับการไม่บล็อก Thread ระหว่างรอ Asynchronous Operation

---

## 24. ถ้าต้องการทำหลาย Task พร้อมกัน

สามารถใช้ `Task.WhenAll()` ได้:

```csharp
Task task1 = DownloadAsync();
Task task2 = SendEmailAsync();

await Task.WhenAll(task1, task2);
```

อย่างไรก็ตาม ยังไม่ควรนำวิธีนี้ไปใช้กับ `_employees.Add()` หลายรายการพร้อมกันใน Workshop นี้ เพราะ `List<T>` ทั่วไปไม่ได้ออกแบบมาให้หลาย Operation เขียนข้อมูลพร้อมกันแบบ Thread-safe

เป้าหมายของ Workshop นี้คือทำความเข้าใจ Async ก่อน ไม่ใช่ Concurrency

---

## 25. I/O-bound กับ CPU-bound

### I/O-bound

คืองานที่กำลังรอสิ่งภายนอก เช่น:

- Database
- HTTP API
- File
- Network

ตัวอย่าง:

```csharp
await _context.Employees.ToListAsync();
await httpClient.GetAsync(...);
await File.ReadAllTextAsync(...);
```

งานลักษณะนี้เหมาะกับ `async`/`await`

### CPU-bound

คืองานที่ CPU กำลังประมวลผลจริง เช่น:

- ประมวลผลภาพ
- เข้ารหัสข้อมูลขนาดใหญ่
- คำนวณตัวเลขหลายล้านรอบ

งานเหล่านี้ไม่ได้กำลังรอ I/O จึงเป็นคนละกรณีกัน

> อย่าจำว่า “อยากให้เร็วขึ้น ให้ใส่ `async`” เพราะ `async` ไม่ได้ทำให้งานทุกประเภทเร็วขึ้นโดยอัตโนมัติ

---

## 26. แล้ว `Task.Run()` ล่ะ

บางคนอาจพบโค้ดนี้:

```csharp
await Task.Run(() => SomeMethod());
```

แล้วเข้าใจว่าสามารถครอบทุกอย่างด้วย `Task.Run()` เพื่อทำให้เป็น Async ได้ ซึ่งไม่ควรทำ โดยเฉพาะใน ASP.NET Core หาก Database มี Async API อยู่แล้ว ให้ใช้โดยตรง:

```csharp
await _context.Employees.ToListAsync();
```

ไม่ควรเขียน:

```csharp
await Task.Run(() =>
{
    _context.Employees.ToList();
});
```

เราไม่ต้องการโยน Synchronous Database Operation ไปใช้ Thread Pool อีก Thread หนึ่ง หากมี Async API ที่เหมาะสมอยู่แล้ว

---

## 27. ทำไม EF Core จึงมี `ToListAsync()`

เมื่อเรียก `_employees.ToList()` CPU อ่านข้อมูลจาก Memory ได้โดยไม่มี I/O จริง แต่เมื่อเรียก:

```csharp
_context.Employees.ToListAsync();
```

จะเกิดลำดับการทำงานดังนี้:

```text
Application
    ↓
ส่ง SQL ผ่าน Network / Driver
    ↓
SQL Server
    ↓
Execute Query
    ↓
ส่ง Result กลับ
```

กระบวนการนี้มีช่วงเวลาที่ต้องรอ I/O จึงเหมาะกับ Async

---

## 28. โครงสร้าง Project ของ Workshop 09

สามารถใช้โครงสร้างจาก Workshop 08 ต่อได้:

```text
workshop09/
│
├── Program.cs
│
├── Models/
│   ├── Employee.cs
│   ├── FullTimeEmployee.cs
│   ├── ContractEmployee.cs
│   └── DailyEmployee.cs
│
├── Exceptions/
│   ├── DuplicateEmployeeException.cs
│   └── EmployeeNotFoundException.cs
│
└── Services/
    ├── IEmployeeService.cs
    ├── EmployeeService.cs
    └── EmployeeManager.cs
```

---

# แบบฝึกหัด Workshop 09

## ข้อ 1 — เปลี่ยน Interface เป็น Async

เปลี่ยนจาก:

```csharp
void Add(Employee employee);
Employee? FindByCode(string employeeCode);
IReadOnlyList<Employee> GetAll();
void Remove(string employeeCode);
```

เป็น:

```csharp
Task AddAsync(Employee employee);

Task<Employee?> FindByCodeAsync(
    string employeeCode
);

Task<IReadOnlyList<Employee>> GetAllAsync();

Task RemoveAsync(string employeeCode);
```

## ข้อ 2 — จำลอง Database Delay

เพิ่มคำสั่งต่อไปนี้ในทุก Method ของ `EmployeeService` และเปลี่ยน Method เหล่านั้นให้เป็น `async`:

```csharp
await Task.Delay(500);
```

## ข้อ 3 — เปลี่ยน `EmployeeManager` เป็น Async

เปลี่ยน `Register()` เป็น `RegisterAsync()` และปรับ Method ต่อไปนี้ให้ครบ:

- `GetEmployeeAsync()`
- `GetEmployeesAsync()`
- `RemoveEmployeeAsync()`

## ข้อ 4 — ใช้ `await` ใน Program

```csharp
await TryRegisterEmployeeAsync(
    employeeManager,
    emp1
);
```

จากนั้นทดลองเพิ่ม Employee ที่มีรหัสซ้ำเหมือนใน Workshop 08

## ข้อ 5 — สร้าง `SearchByDepartmentAsync()`

ข้อนี้ให้ลองคิดเพิ่มอีกเล็กน้อย ข้อมูลทั้งหมดอยู่ใน Memory หลังจากเรียก:

```csharp
IReadOnlyList<Employee> employees =
    await _employeeService.GetAllAsync();
```

จากนั้นจึงใช้ LINQ กรองข้อมูล:

```csharp
return employees.Where(...);
```

ลองสร้าง Method ต่อไปนี้:

```csharp
public async Task<IEnumerable<Employee>>
    SearchByDepartmentAsync(
        string department
    )
```

<details>
<summary><strong>คำใบ้</strong></summary>

```csharp
IReadOnlyList<Employee> employees =
    await _employeeService.GetAllAsync();

return employees.Where(...);
```

</details>

---

## Bonus 1 — วัดเวลา

ทดลองวัดเวลาการทำงาน:

```csharp
DateTime start = DateTime.Now;

await employeeManager.GetEmployeesAsync();

DateTime end = DateTime.Now;

Console.WriteLine(
    $"Elapsed: {(end - start).TotalMilliseconds} ms"
);
```

เนื่องจากมี `await Task.Delay(500);` จึงควรเห็นเวลาประมาณ 500 ms ขึ้นไป

## Bonus 2 — ทดลองลืม `await`

ทดลองเขียนชั่วคราว:

```csharp
Task<Employee> employeeTask =
    employeeManager.GetEmployeeAsync("260129");
```

แล้วลองเข้าถึง `employeeTask.FullName` โค้ดนี้ใช้ไม่ได้ เพราะ `employeeTask` มีชนิดเป็น `Task<Employee>` ไม่ใช่ `Employee`

ต้องใช้ `await` ก่อน:

```csharp
Employee employee = await employeeTask;

Console.WriteLine(employee.FullName);
```

ถ้าเข้าใจจุดนี้ แสดงว่าแนวคิดของ `Task<T>` เริ่มชัดเจนแล้ว

---

# ตรวจสอบความเข้าใจก่อนผ่าน Workshop 09

เมื่อเห็น:

```csharp
public async Task<Employee> GetEmployeeAsync()
```

ควรอ่านได้ว่า:

> Method นี้ทำงานแบบ Asynchronous และเมื่อทำงานเสร็จจะให้ค่า `Employee`

เมื่อเห็น:

```csharp
Employee employee = await GetEmployeeAsync();
```

ควรเข้าใจว่า:

```text
GetEmployeeAsync()  → Task<Employee>
await               → Employee
```

เมื่อเห็น:

```csharp
public async Task SaveAsync()
```

หมายความว่า Method นี้มี Asynchronous Operation แต่ไม่มีค่าผลลัพธ์ที่ต้อง `return`

## สรุปสำคัญที่สุด

```text
async ≠ สร้าง Thread ใหม่
async ≠ ทำงานแบบ Parallel
async ≠ ทำให้ทุกอย่างเร็วขึ้น
```

`async`/`await` เหมาะกับงานที่ต้อง **รอ I/O** เช่น Database, API, File และ Network

เมื่อ Workshop ถัดไปพบโค้ดเหล่านี้:

```csharp
await _context.Employees.AnyAsync(...);
await _context.Employees.ToListAsync();
await _context.SaveChangesAsync();
```

คุณจะไม่ต้องท่อง Syntax แต่จะเข้าใจว่า Application กำลังรอ Database, Operation จึงคืนค่าเป็น `Task` และเราใช้ `await` เพื่อรอผลลัพธ์

เมื่อทำ Workshop 09 เสร็จแล้ว ให้ส่งไฟล์ต่อไปนี้มาตรวจได้เลย:

- `IEmployeeService.cs`
- `EmployeeService.cs`
- `EmployeeManager.cs`
- `Program.cs`

Workshop ถัดไปคือ **Workshop 10: SQL Server + EF Core** ตั้งแต่ `DbContext`, `DbSet`, Connection String ไปจนถึง CRUD กับ Database จริง

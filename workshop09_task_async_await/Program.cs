// 🎯🚀 เป้าหมาย Workshop 09
// หลังจบควรเข้าใจ:

// Synchronous คืออะไร 
// รอการทำงาน แบบ block thread 
// ถ้ามี request มามากๆจะไม่เหมาะ

// Asynchronous คืออะไร
// รอการทำงาน แบบ ไม่ block thread
// เมื่อมี request มายังทำงานต่อได้อีก รอ I/O เสร็จแต่ไปทำงานอื่นได้

// Task คืออะไร
// ตัวแทนของงานที่อาจยังทำไม่เสร็จ

// Task<T> คืออะไร
// เมื่อทำงานเสร็จจะคืนค่าเป็นชนิดข้อมูล T

// async คืออะไร
// บอก complier ว่า method นี้สามารถใช้ await ได้

// await คืออะไร
// รอ Task นี้ให้เสร็จก่อน แล้วค่อยทำบรรทัดต่อไป
// พักการทำงานไว้ และคืนการควบคุมระหว่างรอ

// ทำไม await ไม่ได้แปลว่า "สร้าง Thread ใหม่"
// มันคือเรื่องของ ไม่บล็อกระหว่างรอ asynchronous operation

// I/O-bound คืออะไร
// คือกำลังรอของภานยอก เช่น 
// Database
// HTTP API
// File
// Network

// CPU-bound
// เช่น:
// คำนวณภาพ
// เข้ารหัสข้อมูลหนัก ๆ
// คำนวณตัวเลขหลายล้านรอบ

// Task.Delay() ต่างจาก Thread.Sleep() ยังไง
// Task.Delay(3000)
// ฉันยังทำต่อไม่ได้
// แต่ไม่ต้อง Block Thread เอาไว้รอแบบ Sleep

// Thread.Sleep(3000)
// Thread นี้หยุด
// และใช้งานอะไรไม่ได้ 3 วินาที


// Async Method ตั้งชื่อ ...Async
// ไม่ได้บังคับ แต่ตามธรรมเนียมแล้ว ตั้งชื่อลงท้ายด้วย >Async เพราะเห็นแล้วรู้เลยตอนจะเรียกใช้

// ทำไมไม่ควรใช้ async void
// จัดการ Completion และ Exception ยากกว่า และคนเรียกไม่สามารถ await ได้

// Async ไหลต่อกันเป็นทอด ๆ อย่างไร
// เมื่อชั้นล่างเป็น async ชั้นที่เรียกมันก็มักต้อง async ต่อขึ้นมา
// Async all the way

// static void GetEmployee()
// {
//     Console.WriteLine("Start");
//     Thread.Sleep(3000);
//     Console.WriteLine("Employee loaded");
// }

// static void PrintMessage() {
//     Console.WriteLine("Hello World");
// }

// static async Task PrintMessageAsync()
// {
//     await Task.Delay(1000);
//     Console.WriteLine("Hello World 2nd");
// }

using workshop09_task_async_await.Exceptions;
using workshop09_task_async_await.Models;
using workshop09_task_async_await.Services;

// static async Task<string> MessageHelloWolrd()
// {
//     await Task.Delay(1000);
//     return "Jirayu";
// }

// string name = await MessageHelloWolrd();
// Task<string> nameNoAwait = MessageHelloWolrd();

// Console.WriteLine(name);
// Console.WriteLine(nameNoAwait.ToString());

// GetEmployee();
// PrintMessage();
// await PrintMessageAsync();

IEmployeeService employeeService = new EmployeeService();
EmployeeManager employeeManager = new EmployeeManager(employeeService);

FullTimeEmployee emp1 = new("260129", "Jirayu", "MIS", 6, 200);
ContractEmployee emp2 = new("236002", "Jirayu", "IT", 0, 200);
DailyEmployee emp3 = new("123456", "James", "C2", 10, 200);


static async Task TryRegisterEmployeeAsync(EmployeeManager manager, Employee employee)
{
    try
    {   
        DateTime start = DateTime.Now;
        
        await manager.RegisterAsync(employee);

        DateTime end = DateTime.Now;
        Console.WriteLine($"Registered: {employee.FullName}");
        Console.WriteLine($"Elapsed: {(end-start).TotalMilliseconds} ms");
        Console.WriteLine();
    }
    catch (DuplicateEmployeeException ex)
    {
        Console.WriteLine($"Duplicate: {ex.Message}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Invalid data: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Unexpected error: {ex.Message}");
    }
}

await TryRegisterEmployeeAsync(employeeManager, emp1);
await TryRegisterEmployeeAsync(employeeManager, emp2);
await TryRegisterEmployeeAsync(employeeManager, emp3);

try
{
    string employeeCode = "xxx";
    await employeeManager.RemoveEmployeeAsync(employeeCode);
    Console.WriteLine($"{employeeCode} is removed");
}
catch (EmployeeNotFoundException ex)
{
    // test throw error
    Console.WriteLine($"Error message: {ex.Message}");
}
catch(Exception ex)
{
    Console.WriteLine(ex.Message);
}


static async Task<Employee?> GetEmployeeFromDatabaseAsync(string employeeCode)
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

Employee? employee = await GetEmployeeFromDatabaseAsync("260129");
if(employee is not null)
{
    Console.WriteLine(employee.FullName);
}

Console.WriteLine("Program finished");

// เป้าหมาย Workshop 08B
// หลังจบควรเข้าใจ:

// - null คืออะไร และทำไม C# เตือนเรื่อง null
// ไม่มีค่า / ไม่มี Object อ้างถึง

// - string กับ string?
// string? ตัวแปรนี้สามารถเป็น null ได้

// - int กับ int?
// int? เป็นค่า null ได้

// - ?., ??, ??=, !
// Null Conditional Operator ?.
// Console.WriteLine(employee?.FullName);
// ถ้า employee ไม่ null ให้เข้าถึง FullName
// ถ้า null ก็คืน null

// Null Coalescing Operator ??
//  string displayName = name ?? "Unknown";
// ถ้า name ไม่มีค่าใช้ "Unknown"

// ??=
// department ??= "UNKNOWN";
// ถ้า department เป็นค่า null ค่อยกำหนด "UNKNOWN"

// Null Forgiving Operator !
// บอก Compiler ว่า:
// ฉันมั่นใจว่าตรงนี้ไม่ null หยุดเตือนได้แล้ว แต่ไม่ได้ป้องกัน NULL

// - ควรใช้ ! ตอนไหน และทำไมไม่ควรใช้พร่ำเพรื่อ

// - File.Exists()
// - File.ReadAllTextAsync()
// - File.WriteAllTextAsync()
// - File.AppendAllTextAsync()
// - Path.Combine()
// - Directory.CreateDirectory()
// - JSON Serialization
// - JSON Deserialization
// - JsonSerializerOptions
// - Save List<T> ลง JSON
// - Load JSON กลับเป็น List<T>

// - จัดการกรณี File ไม่มี / JSON เสีย
// CATCH IOException JsonException

using System.Text.Json;
using workshop08b_nullable_file_json.Exceptions;
using workshop08b_nullable_file_json.Models;
using workshop08b_nullable_file_json.Services;

// await File.WriteAllTextAsync("log.txt", "A");
// await File.WriteAllTextAsync("log.txt", "B");
// await File.AppendAllTextAsync("hello.txt", "Hello\n");
// await File.AppendAllTextAsync("hello.txt", "World\n");
// Console.WriteLine(await File.ReadAllTextAsync("log.txt"));
// string content = await File.ReadAllTextAsync("hello.txt");
// Console.WriteLine(content);

// string directory = "Data";
// Directory.CreateDirectory(directory);
// string filePath = Path.Combine("Data", "employees.json");

// if (File.Exists(filePath))
// {
//     Console.WriteLine("File exists");
// }

// Todo todo = new Todo
// {
//     UserId = 1,
//     Id = 10,
//     Title = "Learn C#",
//     Completed = false,
// };

// // Serializer C# Object -> JSON
// string json = JsonSerializer.Serialize(todo, new JsonSerializerOptions { WriteIndented = true });
// await File.WriteAllTextAsync(filePath, json);

// // Deserializer JSON -> C# Object
// Todo? todoDeserialize = JsonSerializer.Deserialize<Todo>(json);
// if(todoDeserialize is not null)
// {
//     Console.WriteLine(todoDeserialize.Title);
// }

// List<EmployeeRecord> employees = new()
// {
//     new EmployeeRecord
//     {
//         EmployeeCode = "260129",
//         FullName = "Jirayu",
//         Department = "MIS",
//         Salary = 20000m,
//         CreatedAt = DateTime.Now
//     },
//     new EmployeeRecord
//     {
//         EmployeeCode = "236002",
//         FullName = "James",
//         Department = "IT",
//         Salary = 16200m,
//         CreatedAt = DateTime.Now
//     }
// };

// string employeeJson = JsonSerializer.Serialize(employees, new JsonSerializerOptions{ WriteIndented = true });

// string directory = "Data";
// Directory.CreateDirectory(directory);

// string filePath = Path.Combine(directory, "employees.json");

// await File.WriteAllTextAsync(filePath, employeeJson);

// if (!File.Exists(filePath))
// {
//     Console.WriteLine("Employee file not found");

//     return;
// }

// string employeeJsonFromFile = await File.ReadAllTextAsync(filePath);

// List<EmployeeRecord>? employeeFromFile = JsonSerializer.Deserialize<List<EmployeeRecord>>(employeeJsonFromFile) ?? new List<EmployeeRecord>();
// foreach (var item in employeeFromFile)
// {
//     Console.WriteLine(item.FullName);
// }

string filePath = Path.Combine("Data", "employees.json");

IEmployeeFileService employeeFileService = new EmployeeFileService(filePath);

List<EmployeeRecord> employees = new List<EmployeeRecord>
{
    new EmployeeRecord
    {
        EmployeeCode = "260129",
        FullName = "Jirayu Suriwan",
        Department = "MIS",
        Salary = 18000m,
        CreatedAt = DateTime.Now,
    },
    new EmployeeRecord
    {
        EmployeeCode = "236002",
        FullName = "James",
        Department = "C0",
        Salary = 16200m,
        CreatedAt = DateTime.Now,
    },
};


try
{
    await employeeFileService.SaveAsync(employees);
    Console.WriteLine("Employee saved in employee.json successfuly");
}
catch (JsonException ex)
{
    Console.WriteLine($"Invalid JSON: {ex.Message}");
}
catch (IOException ex)
{
    Console.WriteLine($"File errorL {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}






// Update
try
{
    List<EmployeeRecord> records = await employeeFileService.LoadAsync();
    EmployeeRecord newEmployee = new()
    {
        EmployeeCode = "1",
        FullName = "Manuel Neuer",
        Department = "Germany",
        Salary = 200000m,
        CreatedAt = DateTime.Now
    };

    if(records.Any(e=>e.EmployeeCode == newEmployee.EmployeeCode))
    {
        throw new DuplicateEmployeeException(newEmployee.EmployeeCode);
    }
    

    EmployeeRecord? employee = records.FirstOrDefault(e=>string.Equals(e.EmployeeCode, "260129", StringComparison.OrdinalIgnoreCase));
    if(employee is not null)
    {
        employee.Department = "Super NOVA";
        employee.UpdatedAt = DateTime.Now;
    }

    records.Add(newEmployee);
    await employeeFileService.SaveAsync(records);
}
catch (JsonException ex)
{
    Console.WriteLine($"Invalid JSON: {ex.Message}");
}
catch (IOException ex)
{
    Console.WriteLine($"File errorL {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

// Show
try
{
    List<EmployeeRecord> allEmp = await employeeFileService.LoadAsync();
    foreach (var item in allEmp)
    {
        Console.WriteLine(item.FullName);
    }
    
}
catch (JsonException ex)
{
    Console.WriteLine($"Invalid JSON: {ex.Message}");
}
catch (IOException ex)
{
    Console.WriteLine($"File errorL {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

using System.Net.Http.Json;
using System.Text.Json;
using workshop09b_httpClient_external_api.Exceptions;
using workshop09b_httpClient_external_api.Models;
using workshop09b_httpClient_external_api.Services;

static async Task TryRegisterAsync(EmployeeManager manager, Employee employee)
{
    try
    {
        DateTime start = DateTime.Now;
        await manager.RegisterAsync(employee);
        DateTime end = DateTime.Now;

        Console.WriteLine($"Registed success {employee.EmployeeCode}");
        Console.WriteLine($"time : {(end - start).TotalMilliseconds}");
    }
    catch (DuplicateEmployeeException ex)
    {
        Console.WriteLine(ex.Message);
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Invalid argument {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Unexpected error: {ex.Message}");
    }
}

IEmployeeServices employeeServices = new EmployeeServices();
EmployeeManager employeeManager = new EmployeeManager(employeeServices);

var emp1 = new ContractEmployee("123456", "James Ji", "CH3", 5, 10);
var emp2 = new DailyEmployee("260129", "Kaw Ji", "C0", 6, 10);
var emp3 = new FullTimeEmployee("236002", "Jirayu S.", "IT", 20, 450);
var emp4 = new FullTimeEmployee("236002", "Jirayu S.", "IT", 20, 450);
var emp5 = new FullTimeEmployee("236003", "kaka.", "IT", 20, 450);

await ShowTitle("Register Employee...");

await TryRegisterAsync(employeeManager, emp1);
await TryRegisterAsync(employeeManager, emp2);
await TryRegisterAsync(employeeManager, emp3);
await TryRegisterAsync(employeeManager, emp4);
await TryRegisterAsync(employeeManager, emp5);


static async Task ShowTitle(string message)
{
    await Task.Delay(1500);
    Console.Clear();

    Console.WriteLine(message);
    await Task.Delay(1000);
}


await ShowTitle("HTTP Request...");
await ShowTitle("Sample...");
HttpClient httpClient = new HttpClient();
try
{
    string url = "https://jsonplaceholder.typicode.com/todos/2";
    HttpResponseMessage res = await httpClient.GetAsync(url);

    // if (res.IsSuccessStatusCode)
    // {
    //     string json = await res.Content.ReadAsStringAsync();
    //     Console.WriteLine(json);
    // }
    // else
    // {
    //     Console.WriteLine("Err: " + res.StatusCode);
    // }
    res.EnsureSuccessStatusCode();

    string json = await res.Content.ReadAsStringAsync();
    Console.WriteLine(json);

    // Deserialize JSON
    // JSON -> C# Object
    Todo? todoDeserialize = JsonSerializer.Deserialize<Todo>(
        json,
        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
    );
    Console.WriteLine(todoDeserialize?.Title);

    // Json แบบท่าง่าย
    // JSON -> C# Object
    // GetFromJsonAsync<T>() ส่ง GET request แล้ว deserialize JSON เป็น T แบบ asynchronous ให้เราเลย
    Task<Todo?> todoTask = httpClient.GetFromJsonAsync<Todo>(url);

    Console.WriteLine("Line 82: " + (await todoTask)?.Title);

    // Serialize
    // C# Object -> JSON
    // ดู workshop08b
}
catch (HttpRequestException ex)
{
    Console.WriteLine("HTTP Err: " + ex.Message);
}
catch (Exception ex)
{
    Console.WriteLine($"Unexpected exception: {ex.Message}");
}


await ShowTitle("Return many of Todos");
// เรียก API คืนหลายรายการ
try
{
    string url = "https://jsonplaceholder.typicode.com/todos";

    // HttpResponseMessage res = await httpClient.GetAsync(url);
    // string json = await res.Content.ReadAsStringAsync();
    // Console.WriteLine(json);

    List<Todo>? todos = await httpClient.GetFromJsonAsync<List<Todo>>(url);
    IEnumerable<Todo> completedTodo = todos!.Where(t => t.Completed).OrderBy(t => t.Id).Take(10);

    foreach (var item in completedTodo)
    {
        Console.WriteLine(item.Id);
    }
}
catch (HttpRequestException ex)
{
    Console.WriteLine("HTTP Err: " + ex.Message);
}
catch (Exception ex)
{
    Console.WriteLine($"Unexpected exception: {ex.Message}");
}


await ShowTitle("Service...");
await ShowTitle("/todos/{id}");
// แยก Service
// workshop 09b
ITodoService todoService = new TodoService(httpClient);

// เรียก GetByIdAsync(int id) /todos/{id}
try
{
    Todo todo = await todoService.GetByIdAsync(1);
    Console.WriteLine(todo.Title);
}
catch (Exception ex)
{
    Console.WriteLine("Exception Err: " + ex.Message);
}


await ShowTitle("List todos...");
// เรียก GetAllAsync() /todos/
try
{
    List<Todo> todos = await todoService.GetAllAsync();


    foreach (var item in todos.Where(t => t.Completed).Take(10))
    {
        Console.WriteLine(item.Title);
    }
}
catch (HttpRequestException ex)
{
    Console.WriteLine("HTTP Error: " + ex.Message);
}


await ShowTitle("Completed todo...");
try
{
    IEnumerable<Todo> completed = await todoService.GetCompletedTodoAsync();
    Console.WriteLine("List completed");
    foreach (var item in completed)
    {
        Console.WriteLine(item.Title);
    }
}
catch (HttpRequestException ex)
{
    Console.WriteLine(ex.Message);
}

Console.WriteLine("Program has done.");

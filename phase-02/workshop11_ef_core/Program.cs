using Microsoft.EntityFrameworkCore;
using workshop11_ef_core.Data;
using workshop11_ef_core.Models;

const string connectionString =
    @"Server=.\SQLEXPRESS;Database=CSharpWorkshop;Trusted_Connection=True;TrustServerCertificate=True;";

PrintMenu();
Console.Write("เลือกหัวข้อที่ต้องการทดลอง (11.1-11.8): ");
string? selectedWorkshop = Console.ReadLine()?.Trim();

if (string.IsNullOrWhiteSpace(selectedWorkshop))
{
    Console.WriteLine("ยังไม่ได้เลือกหัวข้อ");
    return;
}

var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
optionsBuilder.UseSqlServer(connectionString);

await using var db = new AppDbContext(optionsBuilder.Options);

try
{
    switch (selectedWorkshop)
    {
        case "11.1":
            await RunBasicQueryAsync(db);
            break;
        case "11.2":
            await RunLinqToSqlAsync(db);
            break;
        case "11.3":
            await RunQueryMethodsAsync(db);
            break;
        case "11.4":
            await RunSingleAndFindAsync(db);
            break;
        case "11.5":
            await RunChangeTrackingAsync(db);
            break;
        case "11.6":
            await RunInsertAsync(db);
            break;
        case "11.7":
            await RunUpdateAsync(db);
            break;
        case "11.8":
            await RunDeleteAsync(db);
            break;
        default:
            Console.WriteLine($"ไม่พบหัวข้อ '{selectedWorkshop}'");
            break;
    }
}
catch (Exception ex)
{
    Console.WriteLine();
    Console.WriteLine($"เกิดข้อผิดพลาด: {ex.Message}");
}

static async Task RunBasicQueryAsync(AppDbContext db)
{
    PrintSection("11.1 - DbContext, DbSet และ Basic Query");

    List<Employee> employees = await db.Employees
        .OrderBy(employee => employee.Id)
        .ToListAsync();

    DisplayEmployees(employees, "Employees ทั้งหมด");
}

static async Task RunLinqToSqlAsync(AppDbContext db)
{
    PrintSection("11.2 - IQueryable, LINQ to SQL และ Deferred Execution");

    IQueryable<Employee> query = db.Employees;
    query = query.Where(employee => employee.IsActive);
    query = query.Where(employee => employee.Department == "MIS");
    query = query.OrderBy(employee => employee.FullName);

    Console.WriteLine("SQL ที่ EF Core สร้าง:");
    Console.WriteLine(query.ToQueryString());
    Console.WriteLine($"Query type: {query.GetType().FullName}");

    List<Employee> employees = await query.ToListAsync();
    DisplayEmployees(employees, "Active employees ในแผนก MIS");
}

static async Task RunQueryMethodsAsync(AppDbContext db)
{
    PrintSection("11.3 - เลือก Query Method ให้ตรงกับผลลัพธ์");

    const string existingEmployeeCode = "236002";
    const string missingEmployeeCode = "999999";

    Employee? employee = await db.Employees
        .FirstOrDefaultAsync(item => item.EmployeeCode == existingEmployeeCode);

    Console.WriteLine(
        employee is null
            ? $"ไม่พบ EmployeeCode {existingEmployeeCode}"
            : $"Employee: {employee.EmployeeCode} | {employee.FullName}"
    );

    bool missingCodeExists = await db.Employees
        .AnyAsync(item => item.EmployeeCode == missingEmployeeCode);

    int activeEmployeeCount = await db.Employees
        .CountAsync(item => item.IsActive);

    Console.WriteLine($"Employee {missingEmployeeCode} exists: {missingCodeExists}");
    Console.WriteLine($"Active employees: {activeEmployeeCount}");
}

static async Task RunSingleAndFindAsync(AppDbContext db)
{
    PrintSection("11.4 - SingleOrDefaultAsync และ FindAsync");

    const string existingEmployeeCode = "260129";
    const string missingEmployeeCode = "999999";
    const int employeeId = 1;

    Employee? employeeByCode = await db.Employees
        .SingleOrDefaultAsync(item => item.EmployeeCode == existingEmployeeCode);

    Employee? missingEmployee = await db.Employees
        .SingleOrDefaultAsync(item => item.EmployeeCode == missingEmployeeCode);

    Employee? employeeById = await db.Employees.FindAsync(employeeId);

    PrintEmployeeResult($"EmployeeCode {existingEmployeeCode}", employeeByCode);
    PrintEmployeeResult($"EmployeeCode {missingEmployeeCode}", missingEmployee);
    PrintEmployeeResult($"Primary Key {employeeId}", employeeById);
}

static async Task RunChangeTrackingAsync(AppDbContext db)
{
    PrintSection("11.5 - Change Tracking และ Entity State");

    const int employeeId = 4;
    Employee? employeeA = await db.Employees.FindAsync(employeeId);
    Employee? employeeB = await db.Employees.FindAsync(employeeId);

    if (employeeA is null)
    {
        Console.WriteLine($"ไม่พบ Employee Id {employeeId}");
        return;
    }

    Console.WriteLine($"เป็น object ตัวเดียวกัน: {ReferenceEquals(employeeA, employeeB)}");
    Console.WriteLine($"State ก่อนแก้ไข: {db.Entry(employeeA).State}");

    employeeA.FullName = $"{employeeA.FullName} (Modified in memory)";
    db.ChangeTracker.DetectChanges();

    var fullNameEntry = db.Entry(employeeA).Property(item => item.FullName);

    Console.WriteLine($"State หลังแก้ไข: {db.Entry(employeeA).State}");
    Console.WriteLine($"Original FullName: {fullNameEntry.OriginalValue}");
    Console.WriteLine($"Current FullName: {fullNameEntry.CurrentValue}");
    Console.WriteLine("ไม่ได้เรียก SaveChangesAsync(): Database จึงไม่ถูกแก้ไข");
}

static async Task RunInsertAsync(AppDbContext db)
{
    PrintSection("11.6 - INSERT และ SaveChangesAsync");

    const string employeeCode = "TEST001";
    bool employeeCodeExists = await db.Employees
        .AnyAsync(employee => employee.EmployeeCode == employeeCode);

    if (employeeCodeExists)
    {
        Console.WriteLine($"EmployeeCode {employeeCode} มีอยู่แล้ว จึงไม่ INSERT ซ้ำ");
        return;
    }

    var newEmployee = new Employee
    {
        EmployeeCode = employeeCode,
        FullName = "EF Core Test",
        Department = "MIS",
        IsActive = true
    };

    Console.WriteLine($"State ก่อน Add: {db.Entry(newEmployee).State}");
    Console.WriteLine($"Id ก่อน Save: {newEmployee.Id}");

    db.Employees.Add(newEmployee);
    Console.WriteLine($"State หลัง Add: {db.Entry(newEmployee).State}");

    int affectedRows = await db.SaveChangesAsync();

    Console.WriteLine($"Affected rows: {affectedRows}");
    Console.WriteLine($"Id หลัง Save: {newEmployee.Id}");
    Console.WriteLine($"State หลัง Save: {db.Entry(newEmployee).State}");
}

static async Task RunUpdateAsync(AppDbContext db)
{
    PrintSection("11.7 - UPDATE ด้วย Change Tracking");

    int? employeeId = ReadEmployeeId();
    if (employeeId is null)
    {
        return;
    }

    Employee? employee = await db.Employees.FindAsync(employeeId.Value);
    if (employee is null)
    {
        Console.WriteLine($"ไม่พบ Employee Id {employeeId}");
        return;
    }

    PrintEmployeeResult("ข้อมูลปัจจุบัน", employee);

    Console.Write("FullName ใหม่ (เว้นว่างเพื่อยกเลิก): ");
    string? newFullName = Console.ReadLine()?.Trim();

    if (string.IsNullOrWhiteSpace(newFullName))
    {
        Console.WriteLine("ยกเลิกการ UPDATE");
        return;
    }

    employee.FullName = newFullName;
    db.ChangeTracker.DetectChanges();
    Console.WriteLine($"State หลังแก้ Property: {db.Entry(employee).State}");

    if (!Confirm("ยืนยันการ UPDATE หรือไม่? (y/N): "))
    {
        Console.WriteLine("ยกเลิกการ UPDATE");
        return;
    }

    int affectedRows = await db.SaveChangesAsync();
    Console.WriteLine($"UPDATE สำเร็จ, affected rows: {affectedRows}");
    Console.WriteLine($"State หลัง Save: {db.Entry(employee).State}");
}

static async Task RunDeleteAsync(AppDbContext db)
{
    PrintSection("11.8 - DELETE ด้วย Remove");

    int? employeeId = ReadEmployeeId();
    if (employeeId is null)
    {
        return;
    }

    Employee? employee = await db.Employees.FindAsync(employeeId.Value);
    if (employee is null)
    {
        Console.WriteLine($"ไม่พบ Employee Id {employeeId}");
        return;
    }

    PrintEmployeeResult("ข้อมูลที่จะลบ", employee);

    if (!Confirm("ยืนยันการ DELETE หรือไม่? (y/N): "))
    {
        Console.WriteLine("ยกเลิกการ DELETE");
        return;
    }

    db.Employees.Remove(employee);
    Console.WriteLine($"State หลัง Remove: {db.Entry(employee).State}");

    int affectedRows = await db.SaveChangesAsync();
    Console.WriteLine($"DELETE สำเร็จ, affected rows: {affectedRows}");
    Console.WriteLine($"State หลัง Save: {db.Entry(employee).State}");
}

static void PrintMenu()
{
    Console.WriteLine("Workshop 11 - Entity Framework Core + SQL Server");
    Console.WriteLine("11.1  DbContext, DbSet และ Basic Query");
    Console.WriteLine("11.2  IQueryable, LINQ to SQL และ Deferred Execution");
    Console.WriteLine("11.3  FirstOrDefaultAsync, AnyAsync และ CountAsync");
    Console.WriteLine("11.4  SingleOrDefaultAsync และ FindAsync");
    Console.WriteLine("11.5  Change Tracking และ Entity State");
    Console.WriteLine("11.6  INSERT และ SaveChangesAsync");
    Console.WriteLine("11.7  UPDATE ด้วย Change Tracking");
    Console.WriteLine("11.8  DELETE ด้วย Remove");
    Console.WriteLine();
}

static void PrintSection(string title)
{
    Console.WriteLine();
    Console.WriteLine(new string('=', title.Length));
    Console.WriteLine(title);
    Console.WriteLine(new string('=', title.Length));
}

static void DisplayEmployees(IEnumerable<Employee> employees, string title)
{
    Console.WriteLine();
    Console.WriteLine(title);

    foreach (Employee employee in employees)
    {
        string department = employee.Department ?? "-";
        string status = employee.IsActive ? "Active" : "Inactive";

        Console.WriteLine(
            $"{employee.Id} | {employee.EmployeeCode} | {employee.FullName} | {department} | {status}"
        );
    }
}

static void PrintEmployeeResult(string label, Employee? employee)
{
    string result = employee is null
        ? "ไม่พบข้อมูล"
        : $"{employee.Id} | {employee.EmployeeCode} | {employee.FullName}";

    Console.WriteLine($"{label}: {result}");
}

static int? ReadEmployeeId()
{
    Console.Write("Employee Id (เว้นว่างเพื่อยกเลิก): ");
    string? input = Console.ReadLine()?.Trim();

    if (string.IsNullOrWhiteSpace(input))
    {
        Console.WriteLine("ยกเลิกการทำงาน");
        return null;
    }

    if (!int.TryParse(input, out int employeeId) || employeeId <= 0)
    {
        Console.WriteLine("Employee Id ต้องเป็นจำนวนเต็มที่มากกว่า 0");
        return null;
    }

    return employeeId;
}

static bool Confirm(string message)
{
    Console.Write(message);
    return string.Equals(Console.ReadLine()?.Trim(), "y", StringComparison.OrdinalIgnoreCase);
}

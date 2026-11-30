// 🚀 เป้าหมาย Workshop 08
// หลังจบควรเข้าใจ:

// =================================================================================
// - Exception คืออะไร
//   คือเหตุการณ์ผิดปกติที่ทำให้การทำงานปกติของโปรแกรมดำเนินการต่อไม่ได้
//   Exception จะไหลย้อนขึ้นไปเรื่อยๆจนกว่าจะมีใคร catch ถ้าไม่มีเลยโปรแกรมก็จบ
// =================================================================================


// =================================================================================
// - throw คืออะไร
//   หมายถึง หยุดการทำงานปกติ ณ จุดนี้ แล้วโยน Exception ออกไปให้คนที่เรียก Method จัดการ
// =================================================================================


// =================================================================================
// - try
//   ลองทำงาน สำเร็จ --> ไปต่อ
// - catch
//   เกิด Exception --> catch
// - finally
// ทำงานไม่ว่า สำเร็จ Exception Catch ได้
// อย่า try/catch ทุก method เพราะ EmployeeManager ไม่ควรรู้เรื่อง console
// มันควรปล่อย exception ขึ้นไปให้ UI จัดการ

// แบ่งหน้าที่
// Service
// → ตรวจ Business Rule
// → throw
// Program / UI
// → catch
// → แสดงข้อความ

// นี่จะสำคัญมากตอน ASP.NET Core:
// Service
// → throw exception

// Controller / Middleware
// → catch
// → HTTP response

// อย่ากลืน Exception
// ไม่ควรทำ try {...} catch{}
// แบบนี้เรียกว่า exception ถูกกลืน
// เกิด error แต่
// user ไม่รู้
// developer ไม่รู้
// log ไม่มี
// debug ยาก

// =================================================================================


// =================================================================================
// - Exception ex
// รับข้อมูล Exception ด้วย Exception ex
//    try
//    {
//        employeeManager.Register(emp1);
//    }
//    catch (Exception ex)
//    {
//        Console.WriteLine(
//            $"Error: {ex.Message}"
//        );
//    }
//
// ถ้า service
//    throw new ArgumentException(
//        "Employee code already exists"
//    );
// ex.Message จะเป็น "Employee code already exists"

// - Catch Exception เฉพาะประเภท
// - ทำไมไม่ควร catch (Exception) ไปทั่วทั้งระบบ
// เพราะมันไม่กว้างเกินไป เราอาจจะ handdle error ไม่ถูกต้อง
// สามารถ catch exception หลายตัว
// try... -> catch(ArgumentException ex) -> catch(InvalidOperationException ex) -> catch(Exception ex) เรียงจากเฉพาะเจาะจง ไป กว้าง
// Exception ลำดับการสืบทอด
// │
// ├── ArgumentException
// │   ├── ArgumentNullException
// │   └── ArgumentOutOfRangeException
// │
// ├── InvalidOperationException
// │
// ├── FormatException
// │
// └── IOException
// =================================================================================


// =================================================================================
// - Validation Error กับ Business Error ต่างกันอย่างไร
// validation err คือข้อมูลที่ส่งเข้ามาไม่ถูกต้อง 
// business error ข้อมูลอาจมีรูปแบบถูกหมด แต่ผิดกฎของระบบ จึงเหมาะกับ custom exception เช่น DuplicateEmployeeException
// - Custom Exception
// =================================================================================


// =================================================================================
// - throw; กับ throw ex;
// throw; หมายถึง จับไว้ทำอะไรบางอย่าง แล้ว Exception เดิมต่อขึ้นไป จะ rethrow Exception ที่กำลัง catch อยู่ พร้อมรักษาตำแหน่งต้นเหตุเดิมได้ดีกว่า
// โดยยังรักษา Stack Trace เดิมไว้
// throw ex; ไม่ได้สร้าง Exception ชนิดใหม่ มันยังโยน Object ex เดิมออกไป แต่ปัญหาคือการ rethrow แบบนี้สามารถทำให้ stack trace ดูเหมือนเริ่มใหม่จากจุด throw ex;

// Stack trace คืออะไร
// สมมุติ
// Program
//   ↓
// EmployeeManager.Register()
//   ↓
// EmployeeService.Add()
//   ↓
// throw

// Stack Trace จะช่วยบอกประมาณว่า
// Exception occurred at EmployeeService.Add()
// called by EmployeeManager.Register()
// called by Program
// ดังนั้นตอน debug มันสำคัญมาก
// ex.Message บอก เกิดอะไรขึ้น
// ex.StackTrace บอก เกิดจากเส้นทางไหน
// ใน Production ปกติไม่ควรเอา Stack Trace ไปโชว์ User แต่เอาไว้ Log
// =================================================================================


// =================================================================================
// - Exception ไหลผ่าน Method ยังไง
// Exception จะไหลย้อนขึ้นไปเรื่อยๆ จนกว่าจะใคร catch ถ้าไม่มีเลย โปรแกรมก็จบ
// =================================================================================

using workshop08_exception.Exceptions;
using workshop08_exception.Models;
using workshop08_exception.Services;

IEmployeeService employeeService = new EmployeeService();
EmployeeManager employeeManager = new EmployeeManager(employeeService);

FullTimeEmployee emp1 = new FullTimeEmployee("260129", "Jirayu Suriwan", "MIS", 0, 200);
ContractEmployee emp2 = new ContractEmployee("260129", "Jirayu Suriwan", "HRGA", 24, 300);
DailyEmployee emp3 = new DailyEmployee("123456", "JUNIOR", "IT", 500, 2);
FullTimeEmployee emp4 = new FullTimeEmployee("77777", "Wearethebegin", "MIS", 0, 200);


static void TryRegisterEmployee(EmployeeManager manager, Employee employee)
{
    try
    {
        manager.Register(employee);
        Console.WriteLine($"Registered: {employee.FullName}");
    }
    catch (DuplicateEmployeeException ex)
    {
        Console.WriteLine($"Duplicate: {ex.Message}");
    }
    catch(ArgumentException ex)
    {
        Console.WriteLine($"Invalid data: {ex.Message}");
    }
    catch(Exception ex)
    {
        Console.WriteLine($"Unexpected error: {ex.Message}");
    }
}

emp4.ChangeDepartment("DEV");

TryRegisterEmployee(employeeManager, emp1);
TryRegisterEmployee(employeeManager, emp2);
TryRegisterEmployee(employeeManager, emp3);
TryRegisterEmployee(employeeManager, emp4);

try
{
    Employee employee = employeeManager.GetEmployee("99999");
    Console.WriteLine(employee.FullName);
}
catch (EmployeeNotFoundException ex)
{
    Console.WriteLine($"Not found: {ex.Message}");
}

try
{
    string employeeCode = "xxxx";
    employeeManager.RemoveEmployee(employeeCode);
    Console.WriteLine($"{employeeCode} is removed");
}
catch (EmployeeNotFoundException ex)
{
    Console.WriteLine($"Not found: Cannot remove {ex.Message}");
    // Console.WriteLine(ex.StackTrace);
}
finally
{
    Console.WriteLine("Program is done.");
}
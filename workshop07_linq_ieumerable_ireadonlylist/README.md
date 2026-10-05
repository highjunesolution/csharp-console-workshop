# Workshop 07: LINQ, `IEnumerable<T>` และ `IReadOnlyList<T>`

> เรียนรู้การค้นหา กรอง เรียง และสรุปข้อมูล Collection ด้วย LINQ พร้อมออกแบบ Service ไม่ให้ผู้เรียกแก้ไขข้อมูลภายในได้โดยตรง

Workshop นี้พัฒนาต่อจาก `EmployeeService` ใน Workshop 06

ที่ผ่านมาเราใช้ `foreach` เพื่อค้นหาและประมวลผลข้อมูล ซึ่งเป็นวิธีที่ถูกต้อง แต่ C# มีเครื่องมือชื่อ **LINQ** ที่ช่วยให้เราอธิบายว่า “ต้องการข้อมูลอะไร” ได้กระชับและอ่านง่ายขึ้น

ตัวอย่างเช่น แทนที่จะเขียนขั้นตอนว่า:

```text
สร้าง List ใหม่
    ↓
วน foreach
    ↓
ตรวจว่า Department เป็น MIS หรือไม่
    ↓
ถ้าใช่ ให้เพิ่มลง List ใหม่
```

เราสามารถบอกความต้องการโดยตรง:

```csharp
employees.Where(e => e.Department == "MIS");
```

แนวคิดนี้จะสำคัญมากเมื่อไปต่อที่ Entity Framework Core เพราะรูปแบบการเขียน Query มีหน้าตาคล้ายกันมาก

---

## เป้าหมายของ Workshop

เมื่อเรียนจบ ควรสามารถอธิบายและใช้งานเรื่องต่อไปนี้ได้:

- LINQ คืออะไร
- Lambda Expression เช่น `e => e.Department == "MIS"`
- `IEnumerable<T>` คืออะไร
- `IReadOnlyList<T>` ต่างจาก `List<T>` อย่างไร
- `Where()` สำหรับกรองข้อมูล
- `FirstOrDefault()` สำหรับค้นหาข้อมูลหนึ่งรายการ
- `Any()` สำหรับตรวจว่ามีข้อมูลตรงเงื่อนไขหรือไม่
- `Select()` สำหรับแปลงรูปแบบข้อมูล
- `OrderBy()`, `OrderByDescending()` และ `ThenBy()`
- `Sum()` และ `Count()`
- Method Chaining
- Deferred Execution
- ทำไม LINQ ใน Memory จึงคล้ายกับ LINQ ที่ใช้กับ EF Core

---

## 1. ปัญหาจาก Workshop 06

ใน Workshop ก่อนหน้า เราค้นหาพนักงานด้วย `foreach`:

```csharp
public Employee? FindByCode(string employeeCode)
{
    foreach (Employee employee in _employees)
    {
        if (string.Equals(
            employee.EmployeeCode,
            employeeCode,
            StringComparison.OrdinalIgnoreCase
        ))
        {
            return employee;
        }
    }

    return null;
}
```

โค้ดนี้ทำงานถูกต้อง แต่เราต้องเขียนรายละเอียดหลายขั้นตอน:

1. วนพนักงานทีละคน
2. เปรียบเทียบ `EmployeeCode`
3. ถ้าพบ ให้คืนพนักงานคนนั้น
4. ถ้าวนจบแล้วยังไม่พบ ให้คืน `null`

LINQ ช่วยให้เราเขียนความต้องการเดียวกันได้สั้นลง:

```csharp
public Employee? FindByCode(string employeeCode)
{
    return _employees.FirstOrDefault(
        e => string.Equals(
            e.EmployeeCode,
            employeeCode,
            StringComparison.OrdinalIgnoreCase
        )
    );
}
```

อ่านเป็นภาษาคนได้ว่า:

> จาก `_employees` ให้เอาพนักงานคนแรกที่ `EmployeeCode` ตรงกับค่าที่ต้องการ ถ้าไม่พบให้คืนค่าเริ่มต้น ซึ่งสำหรับ Class คือ `null`

---

## 2. LINQ คืออะไร?

LINQ ย่อมาจาก **Language Integrated Query**

เป็นความสามารถของ C# สำหรับ Query ข้อมูลจากแหล่งต่าง ๆ ด้วยรูปแบบที่ใกล้เคียงกัน เช่น:

- Array
- `List<T>`
- Collection ที่เป็น `IEnumerable<T>`
- ข้อมูลจาก Database ผ่าน Entity Framework Core

ตัวอย่าง Method ที่ใช้บ่อย:

```csharp
employees.Where(...);
employees.FirstOrDefault(...);
employees.Any(...);
employees.Select(...);
employees.OrderBy(...);
employees.Sum(...);
```

### เทียบกับ JavaScript

ถ้าเคยใช้ JavaScript สามารถเทียบแนวคิดเบื้องต้นได้ดังนี้:

| C# LINQ | JavaScript | ใช้ทำอะไร |
| --- | --- | --- |
| `Where()` | `filter()` | กรองหลายรายการ |
| `FirstOrDefault()` | `find()` | หาอย่างมากหนึ่งรายการ |
| `Select()` | `map()` | แปลงข้อมูล |
| `Any()` | `some()` | ตรวจว่ามีรายการที่ตรงเงื่อนไขหรือไม่ |
| `Sum()` | คล้าย `reduce()` | รวมค่าตัวเลข |
| `OrderBy()` | คล้าย `sort()` | เรียงข้อมูล |

> ตารางนี้ใช้เทียบแนวคิดเท่านั้น รายละเอียดการทำงานและการแก้ไข Collection ของแต่ละภาษายังมีความแตกต่างกัน

---

## 3. Lambda Expression: `e => ...`

ตัวอย่าง:

```csharp
employees.Where(e => e.Department == "MIS");
```

ส่วนนี้คือ Lambda Expression:

```csharp
e => e.Department == "MIS"
```

อ่านว่า:

> รับ Employee หนึ่งตัวเข้ามาในตัวแปร `e` แล้วคืน `true` เมื่อ Department เป็น MIS

แยกส่วนได้ดังนี้:

```text
e       =>      e.Department == "MIS"
│               │
│               └── Expression ที่คืน true หรือ false
│
└── Parameter ที่แทน Employee แต่ละคน
```

เขียนแบบเต็มได้ดังนี้:

```csharp
employees.Where((Employee e) =>
{
    return e.Department == "MIS";
});
```

แต่ Compiler รู้ Type จาก `employees` อยู่แล้ว เราจึงนิยมเขียนแบบสั้น:

```csharp
employees.Where(e => e.Department == "MIS");
```

รูปแบบนี้คล้าย JavaScript:

```javascript
employees.filter(e => e.department === "MIS");
```

---

## 4. `IEnumerable<T>` คืออะไร?

ให้เริ่มจากความหมายที่ง่ายที่สุด:

> `IEnumerable<Employee>` คือสิ่งที่สามารถวนอ่าน Employee ทีละตัวด้วย `foreach` ได้

```csharp
IEnumerable<Employee> employees = ...;

foreach (Employee employee in employees)
{
    Console.WriteLine(employee.FullName);
}
```

`IEnumerable<Employee>` ไม่ได้บอกว่าข้อมูลต้องเป็น `List<Employee>` เสมอไป ข้อมูลอาจมาจาก:

- Array
- `List<Employee>`
- ผลลัพธ์จาก `Where()`
- ผลลัพธ์จาก `OrderBy()`
- Method ที่สร้างข้อมูลทีละรายการด้วย `yield return`

มันเป็น Interface ที่บอกความสามารถขั้นต่ำว่า:

```text
“ข้อมูลชุดนี้สามารถถูกวนอ่านได้”
```

แต่ไม่ได้รับประกันว่า:

- มี Index เช่น `[0]`
- มี Property `Count`
- สามารถ `Add()` หรือ `Remove()` ได้
- ข้อมูลทั้งหมดถูกสร้างและเก็บไว้ใน Memory แล้ว

---

## 5. `Where()` — กรองหลายรายการ

สมมติว่าต้องการพนักงานแผนก MIS:

```csharp
IEnumerable<Employee> misEmployees =
    employees.Where(
        e => e.Department == "MIS"
    );
```

`Where()` ไม่ได้คืน Employee เพียงคนเดียว แต่คืนชุดข้อมูลที่อาจมี:

- ไม่มีรายการเลย
- หนึ่งรายการ
- หลายรายการ

Return Type จึงเป็น:

```csharp
IEnumerable<Employee>
```

ถ้าต้องการเปรียบเทียบข้อความโดยไม่สนตัวพิมพ์ใหญ่และเล็ก:

```csharp
IEnumerable<Employee> misEmployees =
    employees.Where(
        e => string.Equals(
            e.Department,
            "MIS",
            StringComparison.OrdinalIgnoreCase
        )
    );
```

เรียกใช้งานด้วย `foreach`:

```csharp
foreach (Employee employee in misEmployees)
{
    Console.WriteLine(employee.FullName);
}
```

---

## 6. ทำไม `Where()` ไม่คืน `List<T>` ทันที?

เมื่อเขียน:

```csharp
IEnumerable<Employee> result =
    employees.Where(
        e => e.Department == "MIS"
    );
```

`result` เป็น Query ที่สามารถนำไปวนอ่านต่อได้ แต่ยังไม่จำเป็นต้องสร้าง `List<Employee>` ชุดใหม่ทันที

ถ้าต้องการ List จริง ให้เรียก `ToList()`:

```csharp
List<Employee> result = employees
    .Where(e => e.Department == "MIS")
    .ToList();
```

จำภาพนี้ไว้:

```text
Where()
   ↓
IEnumerable<Employee>

Where().ToList()
   ↓
List<Employee>
```

อย่าเรียก `ToList()` โดยไม่มีเหตุผล เพราะมันต้องสร้าง List ใหม่และนำผลลัพธ์ทั้งหมดเข้า Memory

ใช้ `ToList()` เมื่อ:

- ต้องการ Snapshot ของผลลัพธ์ ณ เวลานั้น
- ต้องการใช้งานความสามารถของ List
- ต้องการวนผล Query หลายครั้งโดยไม่ให้ Query ทำงานซ้ำ
- API หรือ Method ปลายทางต้องการ `List<T>` จริง ๆ

---

## 7. Deferred Execution

LINQ หลาย Method เช่น `Where()`, `Select()` และ `OrderBy()` ใช้แนวคิด **Deferred Execution**

หมายความว่า ตอนสร้าง Query อาจยังไม่ได้วนอ่านข้อมูลจริง การประมวลผลจะเกิดเมื่อมีการขอผลลัพธ์ เช่น:

- วนด้วย `foreach`
- เรียก `ToList()`
- เรียก `FirstOrDefault()`
- เรียก `Count()`
- เรียก `Sum()`

ตัวอย่าง:

```csharp
List<int> numbers = [1, 2, 3];

IEnumerable<int> query =
    numbers.Where(n => n > 1);

numbers.Add(4);

foreach (int number in query)
{
    Console.WriteLine(number);
}
```

ผลลัพธ์คือ:

```text
2
3
4
```

เพราะ Query ถูกประมวลผลตอน `foreach` ซึ่งเกิดหลังจากเพิ่ม `4` แล้ว

ถ้าต้องการเก็บผลลัพธ์เดิมไว้ทันที ให้สร้าง Snapshot ด้วย `ToList()`:

```csharp
List<int> result = numbers
    .Where(n => n > 1)
    .ToList();
```

> Deferred Execution เป็นแนวคิดสำคัญมาก เพราะเมื่อใช้กับ EF Core จุดที่ Query ถูก Execute มักเป็นจุดที่ SQL ถูกส่งไปยัง Database

---

## 8. `FirstOrDefault()` — หาอย่างมากหนึ่งรายการ

ใช้เมื่อต้องการข้อมูลตัวแรกที่ตรงเงื่อนไข:

```csharp
Employee? employee =
    employees.FirstOrDefault(
        e => e.EmployeeCode == "260129"
    );
```

ผลลัพธ์มีสองกรณี:

```text
พบข้อมูล      → Employee
ไม่พบข้อมูล   → null
```

Return Type จึงควรเป็น `Employee?`:

```csharp
Employee? employee
```

จากนั้นตรวจสอบ `null` ก่อนใช้งาน:

```csharp
if (employee is null)
{
    Console.WriteLine("Employee not found.");
}
else
{
    Console.WriteLine(employee.FullName);
}
```

### ใช้ใน `FindByCode()`

```csharp
public Employee? FindByCode(string employeeCode)
{
    return _employees.FirstOrDefault(
        e => string.Equals(
            e.EmployeeCode,
            employeeCode,
            StringComparison.OrdinalIgnoreCase
        )
    );
}
```

### ทำไมไม่ใช้ `First()`?

`First()` และ `FirstOrDefault()` ต่างกันเมื่อไม่พบข้อมูล:

| Method | เมื่อพบ | เมื่อไม่พบ |
| --- | --- | --- |
| `First()` | คืนรายการแรก | โยน Exception |
| `FirstOrDefault()` | คืนรายการแรก | คืนค่า Default เช่น `null` |

สำหรับ Method ที่อนุญาตให้ “หาไม่เจอ” ได้ตามปกติ `FirstOrDefault()` มักเหมาะกว่า

---

## 9. `Any()` — มีข้อมูลตรงเงื่อนไขหรือไม่?

`Any()` คืนค่า `bool`:

```text
มีอย่างน้อยหนึ่งรายการตรงเงื่อนไข → true
ไม่มีรายการตรงเงื่อนไข            → false
```

ตัวอย่างตรวจ `EmployeeCode` ซ้ำ:

```csharp
bool isDuplicate = _employees.Any(
    e => string.Equals(
        e.EmployeeCode,
        employee.EmployeeCode,
        StringComparison.OrdinalIgnoreCase
    )
);

if (isDuplicate)
{
    throw new ArgumentException(
        "Employee code already exists."
    );
}
```

หรือเขียนเงื่อนไขโดยตรง:

```csharp
if (_employees.Any(
    e => string.Equals(
        e.EmployeeCode,
        employee.EmployeeCode,
        StringComparison.OrdinalIgnoreCase
    )
))
{
    throw new ArgumentException(
        "Employee code already exists."
    );
}
```

ถ้าต้องการแค่คำตอบว่า “มีหรือไม่” ให้ใช้ `Any()` แทนการดึง Object ทั้งตัวด้วย `FirstOrDefault()`

### `Any()` แบบไม่มีเงื่อนไข

ตรวจว่า Collection มีข้อมูลอย่างน้อยหนึ่งรายการหรือไม่:

```csharp
bool hasEmployees = employees.Any();
```

---

## 10. `Select()` — แปลงข้อมูล

`Select()` ใช้เปลี่ยนข้อมูลแต่ละรายการให้เป็นอีกรูปแบบหนึ่ง

สมมติว่าเรามี:

```csharp
List<Employee> employees;
```

แต่ต้องการเฉพาะชื่อ:

```csharp
IEnumerable<string> names =
    employees.Select(
        e => e.FullName
    );
```

ก่อน `Select()`:

```text
Employee
Employee
Employee
```

หลัง `Select()`:

```text
"Jirayu"
"Somchai"
"Somsri"
```

ชนิดข้อมูลจึงเปลี่ยนจาก:

```text
IEnumerable<Employee>
```

เป็น:

```text
IEnumerable<string>
```

### สร้าง Object รูปแบบใหม่

```csharp
var result = employees.Select(e => new
{
    e.EmployeeCode,
    e.FullName,
    Pay = e.CalculatePay()
});
```

แต่ละรายการใน `result` จะมีเฉพาะ:

- `EmployeeCode`
- `FullName`
- `Pay`

แนวคิดนี้เรียกว่า **Projection** คล้ายการเลือก Column ใน SQL:

```sql
SELECT
    EmployeeCode,
    FullName,
    Pay
FROM Employees;
```

เรื่องนี้จะนำไปสู่ DTO เมื่อเราเริ่มสร้าง Web API

---

## 11. `OrderBy()` และ `OrderByDescending()`

เรียงชื่อจากน้อยไปมาก:

```csharp
IEnumerable<Employee> employeesByName =
    employees.OrderBy(
        e => e.FullName
    );
```

เรียงชื่อย้อนกลับ:

```csharp
IEnumerable<Employee> employeesByName =
    employees.OrderByDescending(
        e => e.FullName
    );
```

เรียงค่าตอบแทนจากมากไปน้อย:

```csharp
IEnumerable<Employee> employeesByPay =
    employees.OrderByDescending(
        e => e.CalculatePay()
    );
```

LINQ จะคืนลำดับข้อมูลใหม่ โดยไม่ได้สลับตำแหน่งใน `List<Employee>` ต้นฉบับ

---

## 12. `ThenBy()` — เรียงหลายเงื่อนไข

ถ้าต้องการเรียง Department ก่อน และเรียงชื่อต่อภายใน Department เดียวกัน:

```csharp
IEnumerable<Employee> result = employees
    .OrderBy(e => e.Department)
    .ThenBy(e => e.FullName);
```

ตัวอย่างผลลัพธ์:

```text
HRGA | Anan
HRGA | Somchai
MIS  | Jirayu
MIS  | Somsri
```

ถ้าต้องการให้เงื่อนไขลำดับที่สองเรียงจากมากไปน้อย ใช้:

```csharp
.ThenByDescending(...)
```

> หลัง `OrderBy()` ให้ใช้ `ThenBy()` สำหรับเงื่อนไขถัดไป ถ้าเรียก `OrderBy()` ใหม่ การเรียงชุดแรกจะถูกแทนที่

---

## 13. `Sum()` — รวมค่าตัวเลข

รวมค่าตอบแทนของพนักงานทุกคน:

```csharp
decimal grandTotal =
    employees.Sum(
        e => e.CalculatePay()
    );
```

โค้ดนี้ให้ผลเหมือนการเขียน Loop:

```csharp
decimal grandTotal = 0m;

foreach (Employee employee in employees)
{
    grandTotal += employee.CalculatePay();
}
```

LINQ ทำให้ความตั้งใจของโค้ดชัดเจนขึ้นว่าเราต้องการ “ผลรวมของ Pay”

---

## 14. `Count()` — นับตามเงื่อนไข

นับพนักงานในแผนก MIS:

```csharp
int misCount = employees.Count(
    e => e.Department == "MIS"
);
```

ระวังความแตกต่างระหว่าง:

```csharp
employees.Count
```

กับ:

```csharp
employees.Count(...)
```

| รูปแบบ | ความหมาย |
| --- | --- |
| `list.Count` | Property ของ Collection เช่น `List<T>` |
| `sequence.Count()` | LINQ Method สำหรับนับทุกตัวใน Sequence |
| `sequence.Count(condition)` | LINQ Method สำหรับนับเฉพาะตัวที่ตรงเงื่อนไข |

ถ้าต้องการรู้เพียงว่า “มีข้อมูลหรือไม่” ใช้ `Any()` จะสื่อความหมายตรงกว่า `Count() > 0`

---

## 15. Method Chaining

LINQ Method สามารถต่อกันเป็นลำดับได้:

```csharp
List<Employee> result = employees
    .Where(e => e.Department == "MIS")
    .OrderBy(e => e.FullName)
    .ToList();
```

อ่านจากบนลงล่าง:

```text
employees
    ↓
เลือกเฉพาะ Department เป็น MIS
    ↓
เรียงตาม FullName
    ↓
สร้าง List จากผลลัพธ์
```

ตัวอย่างที่ซับซ้อนขึ้น:

> ต้องการพนักงานแผนก MIS ที่มี Pay มากกว่า 500 บาท แล้วเรียงจาก Pay มากไปน้อย

```csharp
List<Employee> result = employees
    .Where(e =>
        e.Department == "MIS" &&
        e.CalculatePay() > 500m
    )
    .OrderByDescending(
        e => e.CalculatePay()
    )
    .ToList();
```

แสดงผล:

```csharp
foreach (Employee employee in result)
{
    Console.WriteLine(
        $"{employee.FullName} | " +
        $"{employee.CalculatePay():N2} THB"
    );
}
```

แต่ละ Method มีหน้าที่ชัดเจน:

```text
Where()             → กรอง
OrderByDescending() → เรียง
ToList()            → ประมวลผลและสร้าง List
```

---

## 16. ปัญหาของการคืน `List<T>` จาก Service

สมมติ Service เขียนแบบนี้:

```csharp
public List<Employee> GetAll()
{
    return _employees;
}
```

ผู้เรียกจะได้รับ List ภายในของ Service และแก้ไขได้โดยตรง:

```csharp
List<Employee> employees =
    employeeService.GetAll();

employees.Clear();
employees.Add(employee);
```

ปัญหาคือผู้เรียกสามารถ:

- ล้างข้อมูลทั้งหมดด้วย `Clear()`
- เพิ่มข้อมูลโดยไม่ผ่าน `Add()`
- ข้าม Validation หรือ Business Rule
- ทำให้ Service ควบคุม State ของตัวเองไม่ได้

---

## 17. แก้ด้วย `IReadOnlyList<T>`

เปลี่ยน Contract ใน `IEmployeeService`:

```csharp
public interface IEmployeeService
{
    void Add(Employee employee);

    Employee? FindByCode(string employeeCode);

    IReadOnlyList<Employee> GetAll();
}
```

จากนั้น Service คืนข้อมูลผ่านมุมมองแบบอ่านอย่างเดียว:

```csharp
public IReadOnlyList<Employee> GetAll()
{
    return _employees.AsReadOnly();
}
```

ผู้เรียกทำสิ่งเหล่านี้ได้:

```csharp
IReadOnlyList<Employee> employees =
    employeeService.GetAll();

int count = employees.Count;
Employee first = employees[0];

foreach (Employee employee in employees)
{
    Console.WriteLine(employee.FullName);
}
```

แต่ Interface นี้ไม่มี Method สำหรับแก้ไข Collection:

```csharp
employees.Add(employee);  // Compile ไม่ผ่าน
employees.Clear();        // Compile ไม่ผ่าน
employees.RemoveAt(0);    // Compile ไม่ผ่าน
```

### Read-only ไม่ได้แปลว่า Immutable

`IReadOnlyList<Employee>` ป้องกันไม่ให้ผู้เรียกแก้ไข **โครงสร้างของ Collection ผ่าน Interface นี้** แต่ไม่ได้ทำให้ Employee ทุก Object แก้ไขไม่ได้

เช่น ถ้า `Employee` มี Method ที่อนุญาตให้เปลี่ยน Department:

```csharp
editableEmployee.ChangeDepartment("IT");
```

ข้อมูลภายใน Object ยังเปลี่ยนได้ตาม API ที่ Class เปิดให้ใช้

นอกจากนี้ ถ้า Service เปลี่ยน `_employees` ภายหลัง มุมมองที่ได้จาก `AsReadOnly()` ก็ยังเห็นข้อมูลใหม่ เพราะมันเป็น Wrapper ของ List เดิม ไม่ใช่ Snapshot

ถ้าต้องการ Snapshot ที่แยกจาก List ภายในจริง ๆ อาจคืนสำเนา:

```csharp
return _employees.ToList();
```

แต่จะมีค่าใช้จ่ายในการสร้าง List ใหม่ทุกครั้ง การเลือกใช้ขึ้นอยู่กับ Contract ที่ระบบต้องการ

---

## 18. `IEnumerable<T>`, `IReadOnlyList<T>` และ `List<T>` ต่างกันอย่างไร?

| Type | วน `foreach` | ใช้ Index `[0]` | มี `Count` | เพิ่ม/ลบข้อมูล |
| --- | :---: | :---: | :---: | :---: |
| `IEnumerable<T>` | ✅ | ❌ | ไม่รับประกัน | ❌ |
| `IReadOnlyList<T>` | ✅ | ✅ | ✅ | ❌ |
| `List<T>` | ✅ | ✅ | ✅ | ✅ |

มองความสามารถแบบง่ายได้ดังนี้:

```text
List<Employee>
      │
      ├── มองเป็น IReadOnlyList<Employee>
      │      ├── foreach
      │      ├── Count
      │      └── [index]
      │
      └── มองเป็น IEnumerable<Employee>
             └── foreach
```

หลักคิดในการเลือก Return Type:

- ถ้าผู้เรียกต้องแค่วนข้อมูล ให้คืน `IEnumerable<T>`
- ถ้าผู้เรียกต้องอ่าน Count และ Index ด้วย ให้คืน `IReadOnlyList<T>`
- ถ้าตั้งใจให้ผู้เรียกแก้ไข Collection ได้จริง จึงค่อยคืน `List<T>` หรือ Interface ที่แก้ไขได้

> เลือก Type ที่เปิดความสามารถเท่าที่ผู้เรียกจำเป็นต้องใช้ ไม่มากเกินไป

---

## 19. ปรับ `EmployeeService`

ตัวอย่าง Service หลังใช้ LINQ และ `IReadOnlyList<T>`:

```csharp
using workshop07_linq_ieumerable_ireadonlylist.Models;

namespace workshop07_linq_ieumerable_ireadonlylist.Services;

public class EmployeeService : IEmployeeService
{
    private readonly List<Employee> _employees = new();

    public void Add(Employee employee)
    {
        bool isDuplicate = _employees.Any(
            e => string.Equals(
                e.EmployeeCode,
                employee.EmployeeCode,
                StringComparison.OrdinalIgnoreCase
            )
        );

        if (isDuplicate)
        {
            throw new ArgumentException(
                "Employee code already exists."
            );
        }

        _employees.Add(employee);
    }

    public Employee? FindByCode(string employeeCode)
    {
        return _employees.FirstOrDefault(
            e => string.Equals(
                e.EmployeeCode,
                employeeCode,
                StringComparison.OrdinalIgnoreCase
            )
        );
    }

    public IReadOnlyList<Employee> GetAll()
    {
        return _employees.AsReadOnly();
    }
}
```

สิ่งที่เปลี่ยนจาก Workshop ก่อน:

- ใช้ `Any()` ตรวจข้อมูลซ้ำ
- ใช้ `FirstOrDefault()` ค้นหาพนักงาน
- ใช้ `StringComparison.OrdinalIgnoreCase` ให้การตรวจรหัสไม่สนตัวพิมพ์ใหญ่และเล็ก
- คืน `IReadOnlyList<Employee>` แทน `List<Employee>`

---

## 20. เพิ่ม LINQ ใน `EmployeeManager`

### ค้นหาตาม Department

```csharp
public IEnumerable<Employee> SearchByDepartment(
    string department
)
{
    return _employeeService
        .GetAll()
        .Where(e =>
            string.Equals(
                e.Department,
                department,
                StringComparison.OrdinalIgnoreCase
            )
        );
}
```

ใช้งาน:

```csharp
IEnumerable<Employee> misEmployees =
    employeeManager.SearchByDepartment("MIS");

foreach (Employee employee in misEmployees)
{
    Console.WriteLine(employee.FullName);
}
```

### ค้นหาจากบางส่วนของชื่อ

```csharp
public IEnumerable<Employee> SearchByName(
    string search
)
{
    return _employeeService
        .GetAll()
        .Where(e =>
            e.FullName.Contains(
                search,
                StringComparison.OrdinalIgnoreCase
            )
        );
}
```

ถ้ามีชื่อ `Jirayu Suriwan` คำค้น `jira` ก็สามารถพบข้อมูลได้:

```csharp
IEnumerable<Employee> result =
    employeeManager.SearchByName("jira");
```

### เรียงตาม Pay

```csharp
public IEnumerable<Employee> GetEmployeesByPay()
{
    return _employeeService
        .GetAll()
        .OrderByDescending(
            e => e.CalculatePay()
        );
}
```

### รวม Pay ทั้งหมด

```csharp
public decimal GetGrandTotalPay()
{
    return _employeeService
        .GetAll()
        .Sum(e => e.CalculatePay());
}
```

### อ่านพนักงานทั้งหมด

```csharp
public IReadOnlyList<Employee> GetEmployees()
{
    return _employeeService.GetAll();
}
```

---

## 21. เขียน Helper ให้รับ Interface ที่พอดี

ถ้า Method มีหน้าที่แค่วนแสดงผล ไม่จำเป็นต้องบังคับให้ผู้เรียกส่ง `List<Employee>`:

```csharp
static void ShowEmployees(
    IEnumerable<Employee> employees
)
{
    foreach (Employee employee in employees)
    {
        Console.WriteLine(
            $"{employee.EmployeeCode} | " +
            $"{employee.FullName} | " +
            $"{employee.Department} | " +
            $"{employee.CalculatePay():N2} THB"
        );
    }
}
```

ตอนนี้ Method รับได้ทั้ง:

- `List<Employee>`
- `IReadOnlyList<Employee>`
- ผลลัพธ์จาก `Where()`
- ผลลัพธ์จาก `OrderBy()`

จึงไม่ต้องเรียก `.ToList()` เพียงเพื่อส่งข้อมูลเข้า Method:

```csharp
ShowEmployees(employeeManager.GetEmployees());
ShowEmployees(employeeManager.SearchByDepartment("MIS"));
ShowEmployees(employeeManager.GetEmployeesByPay());
```

นี่เป็นตัวอย่างของการรับ Type ที่เปิดความสามารถเท่าที่ Method ต้องใช้จริง ๆ

---

## ตัวอย่าง `Program.cs`

```csharp
using workshop07_linq_ieumerable_ireadonlylist.Models;
using workshop07_linq_ieumerable_ireadonlylist.Services;

IEmployeeService employeeService =
    new EmployeeService();

EmployeeManager employeeManager =
    new EmployeeManager(employeeService);

Employee emp1 = new FullTimeEmployee(
    "260129",
    "Jirayu Suriwan",
    "MIS",
    1m,
    400m
);

Employee emp2 = new ContractEmployee(
    "236002",
    "Somchai",
    "HRGA",
    20m,
    200m
);

Employee emp3 = new DailyEmployee(
    "1234",
    "John Lennon",
    "B5",
    20m,
    300m
);

employeeManager.Register(emp1);
employeeManager.Register(emp2);
employeeManager.Register(emp3);

ShowTitle("All Employees");
ShowEmployees(
    employeeManager.GetEmployees()
);

ShowTitle("MIS Employees");
ShowEmployees(
    employeeManager.SearchByDepartment("MIS")
);

ShowTitle("Highest Pay");
ShowEmployees(
    employeeManager.GetEmployeesByPay()
);

decimal grandTotal =
    employeeManager.GetGrandTotalPay();

Console.WriteLine();
Console.WriteLine(
    $"Grand Total: {grandTotal:N2} THB"
);

static void ShowTitle(string title)
{
    Console.WriteLine();
    Console.WriteLine(
        $"================ {title} ================"
    );
}

static void ShowEmployees(
    IEnumerable<Employee> employees
)
{
    foreach (Employee employee in employees)
    {
        Console.WriteLine(
            $"{employee.EmployeeCode} | " +
            $"{employee.FullName} | " +
            $"{employee.Department} | " +
            $"{employee.CalculatePay():N2} THB"
        );
    }
}
```

ตัวอย่างผลลัพธ์:

```text
================ All Employees ================
260129 | Jirayu Suriwan | MIS  | 400.00 THB
236002 | Somchai        | HRGA | 4,000.00 THB
1234   | John Lennon    | B5   | 6,000.00 THB

================ MIS Employees ================
260129 | Jirayu Suriwan | MIS | 400.00 THB

================ Highest Pay ================
1234   | John Lennon    | B5   | 6,000.00 THB
236002 | Somchai        | HRGA | 4,000.00 THB
260129 | Jirayu Suriwan | MIS  | 400.00 THB

Grand Total: 10,400.00 THB
```

---

## โครงสร้างโปรเจกต์

```text
workshop07_linq_ieumerable_ireadonlylist/
│
├── Program.cs
│
├── Models/
│   ├── Employee.cs
│   ├── FullTimeEmployee.cs
│   ├── ContractEmployee.cs
│   └── DailyEmployee.cs
│
└── Services/
    ├── IEditableEmployee.cs
    ├── IEmployeeService.cs
    ├── EmployeeService.cs
    └── EmployeeManager.cs
```

---

## 22. ทำไมเรื่องนี้สำคัญกับ EF Core?

ใน Workshop นี้ ข้อมูลอยู่ใน Memory:

```csharp
List<Employee> employees;

List<Employee> result = employees
    .Where(e => e.Department == "MIS")
    .OrderBy(e => e.FullName)
    .ToList();
```

เมื่อใช้ Entity Framework Core เราจะพบโค้ดคล้ายกัน:

```csharp
List<Employee> employees =
    await _context.Employees
        .Where(e => e.DeletedDate == null)
        .OrderByDescending(e => e.Id)
        .ToListAsync();
```

แนวคิดเหมือนกัน:

```text
แหล่งข้อมูล
    ↓
Where() — กรอง
    ↓
OrderByDescending() — เรียง
    ↓
ToList() / ToListAsync() — ขอผลลัพธ์
```

แต่สิ่งที่เกิดขึ้นภายในต่างกัน:

| Workshop 07 | Entity Framework Core |
| --- | --- |
| Query `List<Employee>` | Query `DbSet<Employee>` |
| ประมวลผล Object ใน Memory | แปลง Expression เป็น SQL |
| ใช้ `ToList()` | มักใช้ `ToListAsync()` |
| CPU ของ Application ทำงาน | Database ช่วยกรองและเรียงข้อมูล |

ดังนั้นการเข้าใจ `Where()`, `Select()`, `Any()` และ Deferred Execution ตั้งแต่ตอนนี้ จะช่วยให้เรียน EF Core ได้ง่ายขึ้นมาก

---

## แบบฝึกหัด Workshop 07

### ข้อ 1: ใช้ `IReadOnlyList<T>`

เปลี่ยน Return Type จาก:

```csharp
List<Employee> GetAll();
```

เป็น:

```csharp
IReadOnlyList<Employee> GetAll();
```

ปรับให้ครบใน:

- `IEmployeeService`
- `EmployeeService`
- `EmployeeManager`
- `Program.cs`

### ข้อ 2: ใช้ `FirstOrDefault()`

เปลี่ยน `FindByCode()` จาก `foreach` เป็น LINQ และให้การเปรียบเทียบรหัสไม่สนตัวพิมพ์ใหญ่และเล็ก

### ข้อ 3: ใช้ `Any()`

ปรับการตรวจ `EmployeeCode` ซ้ำให้ใช้ `Any()`

### ข้อ 4: Search by Department

สร้าง Method:

```csharp
public IEnumerable<Employee> SearchByDepartment(
    string department
)
```

โดยใช้ `Where()` และค้นหาแบบไม่สนตัวพิมพ์ใหญ่และเล็ก

### ข้อ 5: Search by Name

สร้าง Method:

```csharp
public IEnumerable<Employee> SearchByName(
    string search
)
```

ใช้ `Contains()` ร่วมกับ:

```csharp
StringComparison.OrdinalIgnoreCase
```

### ข้อ 6: เรียงตาม Pay

สร้าง Method:

```csharp
public IEnumerable<Employee> GetEmployeesByPay()
```

เรียง `CalculatePay()` จากมากไปน้อยด้วย `OrderByDescending()`

### Bonus 1: Grand Total

สร้าง Method โดยห้ามใช้ `foreach`:

```csharp
public decimal GetGrandTotalPay()
```

คำใบ้:

```csharp
Sum()
```

### Bonus 2: Employee Names

สร้าง Method:

```csharp
public IEnumerable<string> GetEmployeeNames()
```

คำใบ้:

```csharp
Select()
```

### Bonus 3: Department Summary

สร้างผลลัพธ์ที่แสดงชื่อ Department และจำนวนพนักงาน เช่น:

```text
MIS  | 2 employees
HRGA | 3 employees
```

ลองค้นคว้า Method ต่อไปนี้:

```csharp
GroupBy()
Select()
Count()
```

---

## จุดที่มักพลาด

### 1. ลืมว่า `FirstOrDefault()` อาจคืน `null`

ถ้าเป็น Reference Type ควรรับด้วย Nullable Type:

```csharp
Employee? employee =
    employees.FirstOrDefault(...);
```

และตรวจ `null` ก่อนใช้งาน

### 2. เรียก `ToList()` ทุกครั้งโดยไม่จำเป็น

ถ้าต้องการแค่วนอ่านผลลัพธ์ `IEnumerable<T>` ก็เพียงพอ การเรียก `ToList()` จะสร้าง Collection ใหม่ใน Memory

### 3. คิดว่า LINQ แก้ไข List เดิม

Method เช่น `Where()`, `Select()` และ `OrderBy()` คืน Sequence ใหม่ ไม่ได้แก้ `_employees` ต้นฉบับ

### 4. ลืม Deferred Execution

ถ้ายังไม่ได้ Materialize ด้วย `ToList()` ผล Query อาจเปลี่ยนตาม Collection ต้นทาง และ Query อาจทำงานใหม่ทุกครั้งที่วนอ่าน

### 5. ใช้ `Count() > 0` เพื่อตรวจว่ามีข้อมูล

ถ้าต้องการแค่รู้ว่ามีข้อมูลหรือไม่ ให้ใช้:

```csharp
employees.Any()
```

### 6. เปรียบเทียบข้อความแบบ Case-sensitive โดยไม่ตั้งใจ

การเขียน:

```csharp
e.EmployeeCode == employee.EmployeeCode
```

จะแยกตัวพิมพ์ใหญ่และเล็ก สำหรับรหัสหรือชื่อที่ต้องการค้นหาแบบไม่สน Case ให้ใช้ `StringComparison.OrdinalIgnoreCase`

### 7. คิดว่า `IReadOnlyList<T>` ทำให้ Object ทุกตัวแก้ไม่ได้

Interface นี้ป้องกันการเพิ่มหรือลบสมาชิกผ่าน Collection เท่านั้น ไม่ได้ทำให้ Object ข้างในเป็น Immutable

### 8. ใช้ `OrderBy()` ซ้ำเมื่อต้องการเรียงเงื่อนไขที่สอง

ใช้ `ThenBy()` หรือ `ThenByDescending()` หลัง `OrderBy()`

---

## LINQ Cheat Sheet

| ต้องการทำอะไร | Method | Return Type โดยทั่วไป |
| --- | --- | --- |
| กรองหลายรายการ | `Where()` | `IEnumerable<T>` |
| หาอย่างมากหนึ่งรายการ | `FirstOrDefault()` | `T?` |
| ตรวจว่ามีข้อมูลหรือไม่ | `Any()` | `bool` |
| แปลงข้อมูล | `Select()` | `IEnumerable<TResult>` |
| เรียงน้อยไปมาก | `OrderBy()` | `IOrderedEnumerable<T>` |
| เรียงมากไปน้อย | `OrderByDescending()` | `IOrderedEnumerable<T>` |
| เรียงเงื่อนไขถัดไป | `ThenBy()` | `IOrderedEnumerable<T>` |
| รวมตัวเลข | `Sum()` | Type ของตัวเลข เช่น `decimal` |
| นับข้อมูล | `Count()` | `int` |
| สร้าง List | `ToList()` | `List<T>` |

ภาพรวมที่ควรจำ:

```text
List<Employee>
      │
      ├── Where()
      │      ↓
      │  IEnumerable<Employee>
      │
      ├── FirstOrDefault()
      │      ↓
      │  Employee?
      │
      ├── Any()
      │      ↓
      │    bool
      │
      ├── Select()
      │      ↓
      │  IEnumerable<TResult>
      │
      ├── OrderBy()
      │      ↓
      │  IOrderedEnumerable<Employee>
      │
      └── Sum()
             ↓
           decimal
```

---

## Checklist ก่อนผ่าน Workshop

ลองตอบคำถามต่อไปนี้ด้วยตัวเอง:

- [ ] LINQ คืออะไร และช่วยลดการเขียน Loop แบบใด?
- [ ] Lambda `e => e.Department == "MIS"` อ่านว่าอย่างไร?
- [ ] `IEnumerable<T>` รับประกันความสามารถอะไร?
- [ ] `Where()` คืนข้อมูลหนึ่งรายการหรือหลายรายการ?
- [ ] `FirstOrDefault()` คืนอะไรเมื่อไม่พบข้อมูล?
- [ ] เมื่อใดควรใช้ `Any()` แทน `FirstOrDefault()`?
- [ ] `Select()` เปลี่ยน Type ของข้อมูลได้หรือไม่?
- [ ] `OrderBy()` ต่างจาก `ThenBy()` อย่างไร?
- [ ] `ToList()` ทำอะไร และควรเรียกเมื่อใด?
- [ ] Deferred Execution คืออะไร?
- [ ] `IReadOnlyList<T>` ต่างจาก `IEnumerable<T>` อย่างไร?
- [ ] Read-only ต่างจาก Immutable อย่างไร?
- [ ] ทำไม Service ไม่ควรคืน `List<T>` ภายในโดยตรง?
- [ ] LINQ ใน Workshop นี้เชื่อมโยงกับ EF Core อย่างไร?

---

## สรุป

ประโยคสำคัญที่สุดของ Workshop นี้คือ:

> LINQ คือการบอกว่า “ต้องการข้อมูลอะไร” มากกว่าการเขียนทุกขั้นตอนของการวน Loop ด้วยตัวเอง

แทนที่จะคิดเป็นขั้นตอนว่า:

```text
สร้าง List ใหม่
    ↓
วน foreach
    ↓
ตรวจ Department
    ↓
เพิ่มข้อมูลลง List
```

เราสามารถประกาศความต้องการโดยตรง:

```csharp
IEnumerable<Employee> misEmployees =
    employees.Where(
        e => e.Department == "MIS"
    );
```

ขณะเดียวกัน `IEnumerable<T>` และ `IReadOnlyList<T>` ช่วยให้เราออกแบบ Contract ที่ชัดเจน:

```text
IEnumerable<T>  → ต้องการแค่วนอ่าน
IReadOnlyList<T> → ต้องการอ่านแบบ List แต่ไม่ให้เพิ่มหรือลบ
List<T>          → ต้องการ Collection ที่แก้ไขได้
```

เมื่อเข้าใจ LINQ และการเลือก Collection Interface แล้ว Workshop ถัดไปคือ **Workshop 08: Exception Handling** ซึ่งจะเพิ่มการจัดการกรณีพนักงานซ้ำ ค้นหาไม่เจอ และ Business Rule ที่ผิดพลาดด้วย `try`, `catch`, `throw` และ Custom Exception

# Workshop C# → ASP.NET Core แบบทำงานจริง

## ภาพรวม

จากพื้นฐานที่มีทั้ง JavaScript, Node.js, Express, SQL Server และ ASP Classic คุณไม่ได้เริ่มจากศูนย์ด้านการเขียนโปรแกรม ดังนั้นเนื้อหาจะไม่ใช้เวลากับแนวคิดพื้นฐานนานเกินไป แต่จะเน้นสิ่งที่ต้องปรับตัวเมื่อต้องใช้ภาษาแบบ Strongly Typed, แนวคิด OOP และโครงสร้างของ .NET

Workshop นี้ใช้ **.NET 10** เนื่องจากในเครื่องมี SDK 10.0.300 อยู่แล้ว และ .NET 10 เป็นรุ่น LTS ที่ Microsoft รองรับถึงเดือนพฤศจิกายน 2028

## เป้าหมาย

เมื่อเรียนจบ จะสามารถสร้างระบบที่มีองค์ประกอบดังต่อไปนี้:

- ASP.NET Core Web API และ MVC
- CRUD ที่เชื่อมต่อกับ SQL Server
- Entity Framework Core
- Login, JWT, Role และ Permission
- Validation และ Error Handling
- Dependency Injection
- Logging และ Testing
- การ Publish ขึ้น IIS
- โครงสร้างโปรเจกต์ที่ดูแลและพัฒนาต่อได้

ASP.NET Core รองรับ Dependency Injection, Configuration, Logging, Middleware, Minimal API และ MVC อยู่ใน Framework โดยตรง

## รูปแบบการเรียน

แต่ละ Workshop แบ่งสัดส่วนการเรียนรู้ดังนี้:

| ส่วน | สัดส่วน |
| --- | ---: |
| ทำความเข้าใจแนวคิด | 20% |
| เขียนโค้ดตาม | 40% |
| ลงมือทำโจทย์เอง | 30% |
| ตรวจและปรับโครงสร้าง | 10% |

เราจะไม่เรียน Syntax แบบแยกส่วนโดยไม่มีจุดหมาย แต่จะพัฒนาระบบเดียวกันอย่างต่อเนื่อง

## โปรเจกต์หลัก: Employee Transport Management

ระบบจัดการข้อมูลและกระบวนการต่อไปนี้:

- พนักงาน
- แผนกและกะทำงาน
- เส้นทางรถรับส่ง
- เวลา Pickup
- การทำ OT
- User และ Role
- API และหน้า Admin
- SQL Server
- การ Deploy ขึ้น IIS

โปรเจกต์นี้สอดคล้องกับงานที่กำลังพบเจอจริง จึงสามารถนำความรู้ไปใช้ต่อได้ทันที

## Roadmap

### Phase 1: พื้นฐานภาษา C#

| Workshop | เนื้อหา | สิ่งที่ทำ |
| ---: | --- | --- |
| 1 | Program, Variable, Data Type, Input/Output | โปรแกรมคำนวณค่า OT |
| 2 | if, switch, Loop, Method | ตรวจสอบกะและเวลาทำงาน |
| 3 | Array, `List<T>`, Dictionary | เก็บรายชื่อพนักงาน |
| 4 | Class, Object, Constructor, Property | สร้าง Employee และ Shift |
| 5 | Encapsulation, Inheritance, Abstraction | ออกแบบระบบพนักงาน |
| 6 | Interface, Dependency Injection | แยก Service ออกจากโปรแกรม |
| 7 | LINQ | Filter, Search และ Group ข้อมูล |
| 8 | Exception, Nullable, File และ JSON | บันทึกข้อมูลลงไฟล์ |
| 9 | async/await, HTTP Client | เรียก API ภายนอก |

แนวคิดสำคัญที่ต้องเข้าใจในช่วงนี้:

> Variable → Method → Class → Interface → Dependency Injection

เป้าหมายไม่ใช่เพียงจำว่าแต่ละ Syntax เขียนอย่างไร แต่ต้องเข้าใจว่าแต่ละส่วนช่วยแบ่งหน้าที่ของโปรแกรมอย่างไร

### Phase 2: Database และ Web API

| Workshop | เนื้อหา | สิ่งที่ทำ |
| ---: | --- | --- |
| 10 | SQL จาก C# และ Connection String | อ่านข้อมูลพนักงาน |
| 11 | Entity Framework Core | เชื่อมต่อ SQL Server |
| 12 | Migration และ Database First | สร้างและอ่านโครงสร้างฐานข้อมูล |
| 13 | ASP.NET Core Minimal API | สร้าง Employee API |
| 14 | Controller API | แยก Endpoint เป็น Controller |
| 15 | DTO และ Validation | ป้องกันข้อมูลไม่ถูกต้อง |
| 16 | Service และ Repository | จัดโครงสร้างระบบ |
| 17 | CRUD แบบครบวงจร | สร้าง Employee และ Route API |
| 18 | Pagination, Search, Sorting | สร้าง API สำหรับตาราง Admin |

Entity Framework Core เป็นระบบจัดการข้อมูลของ .NET และมี Provider สำหรับเชื่อมต่อ SQL Server โดยตรงผ่านแพ็กเกจ `Microsoft.EntityFrameworkCore.SqlServer`

### Phase 3: ระบบระดับใช้งานจริง

| Workshop | เนื้อหา | สิ่งที่ทำ |
| ---: | --- | --- |
| 19 | Authentication | Login และ Password Hash |
| 20 | JWT | ออก Token สำหรับ API |
| 21 | Authorization | Role และ Permission |
| 22 | Middleware | Global Error Handling |
| 23 | Logging | บันทึก Request และ Error |
| 24 | Unit Test | ทดสอบ Service |
| 25 | Integration Test | ทดสอบ API |
| 26 | ASP.NET Core MVC | สร้างหน้า Admin |
| 27 | Bootstrap + Fetch API | เชื่อมหน้าเว็บกับ Backend |
| 28 | Publish และ IIS | Deploy ระบบจริง |
| 29 | Production Configuration | จัดการ Environment และ Secret |
| 30 | Final Project Review | ตรวจระบบแบบ Code Review |

## โครงสร้างโปรเจกต์เป้าหมาย

```text
TransportManagement/
│
├── TransportManagement.Api/
│   ├── Controllers/
│   ├── Middleware/
│   └── Program.cs
│
├── TransportManagement.Application/
│   ├── DTOs/
│   ├── Interfaces/
│   └── Services/
│
├── TransportManagement.Domain/
│   ├── Entities/
│   └── Enums/
│
├── TransportManagement.Infrastructure/
│   ├── Data/
│   ├── Repositories/
│   └── Migrations/
│
└── TransportManagement.Tests/
```

ในช่วงเริ่มต้นจะยังไม่ใช้โครงสร้างขนาดใหญ่นี้ เพราะอาจทำให้สับสน เราจะเริ่มจากไฟล์เดียวก่อน แล้วค่อยแยกส่วนเมื่อได้พบปัญหาจริงและเข้าใจเหตุผลของการจัดโครงสร้าง

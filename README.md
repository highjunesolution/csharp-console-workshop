<div align="center">

# C# Console Workshop

### From C# fundamentals to production-minded application design

โปรเจกต์ฝึกเขียน C# ผ่าน Console Application  
เน้นความเข้าใจเชิงโครงสร้าง การออกแบบ Object และแนวคิดที่นำไปใช้ต่อกับ ASP.NET Core

<br />

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C Sharp](https://img.shields.io/badge/C%23-Console-239120?style=for-the-badge&logo=csharp&logoColor=white)
![Platform](https://img.shields.io/badge/Platform-Cross--Platform-374151?style=for-the-badge)
![Status](https://img.shields.io/badge/Status-Active-16A34A?style=for-the-badge)

<br />

[Project Context](context.md) · [Learning Roadmap](roadmap.txt)

</div>

---

## Project Overview

**C# Console Workshop** คือ Learning Repository สำหรับพัฒนาทักษะ C# อย่างเป็นลำดับ ผ่านระบบตัวอย่างด้านพนักงาน การทำงานเป็นกะ และการคำนวณค่าตอบแทน

จุดประสงค์ของโปรเจกต์ไม่ใช่เพียงการจดจำ Syntax แต่เป็นการทำความเข้าใจว่าโค้ดควรถูกแบ่งหน้าที่ จัดการข้อมูล และขยายต่ออย่างไรเมื่อระบบมีความซับซ้อนมากขึ้น

```text
Readable Code
     ↓
Strongly Typed Design
     ↓
Object-Oriented Programming
     ↓
Maintainable Application Structure
     ↓
ASP.NET Core Readiness
```

| Project Profile | รายละเอียด |
|---|---|
| **Language** | C# |
| **Framework** | .NET 10 |
| **Application Type** | Console Application |
| **Learning Style** | Project-based, incremental development |
| **Domain** | Employee and transport management |
| **Target** | ASP.NET Core and enterprise application fundamentals |

---

## System Requirements

### Required

| รายการ | เวอร์ชัน / รายละเอียด |
|---|---|
| **.NET SDK** | .NET SDK 10.0 ขึ้นไป |
| **Text Editor / IDE** | Visual Studio Code, Visual Studio หรือ JetBrains Rider |
| **Terminal** | PowerShell, Command Prompt, Windows Terminal, Bash หรือ Terminal ภายใน IDE |
| **Operating System** | Windows, macOS หรือ Linux |

> ต้องติดตั้ง **.NET SDK** ไม่ใช่เฉพาะ .NET Runtime เพราะโปรเจกต์ต้องใช้คำสั่ง Build และ Run

### Recommended Tools

| เครื่องมือ | ใช้สำหรับ |
|---|---|
| [Git](https://git-scm.com/) | Clone Repository และจัดการ Version Control |
| [Visual Studio Code](https://code.visualstudio.com/) | Editor ที่เบาและใช้งานได้หลายระบบปฏิบัติการ |
| [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit) | IntelliSense, Debugging และ Project Navigation ใน VS Code |
| [Visual Studio](https://visualstudio.microsoft.com/) | IDE แบบครบชุดสำหรับ .NET บน Windows |
| [JetBrains Rider](https://www.jetbrains.com/rider/) | Cross-platform IDE สำหรับ .NET |

### Not Required

โปรเจกต์ส่วน Console ปัจจุบันไม่จำเป็นต้องติดตั้ง:

- SQL Server หรือ Database Server
- Docker
- Node.js หรือ npm
- Web Server หรือ IIS
- Cloud Account
- External NuGet Package เพิ่มเติม

---

## Verify Your Environment

ตรวจสอบว่า .NET SDK พร้อมใช้งาน:

```bash
dotnet --version
```

ผลลัพธ์ควรเป็นเวอร์ชัน `10.x.x` เช่น:

```text
10.0.300
```

ดู SDK ทั้งหมดที่ติดตั้ง:

```bash
dotnet --list-sdks
```

ตรวจสอบ Git:

```bash
git --version
```

หากทุกคำสั่งแสดงหมายเลขเวอร์ชัน แสดงว่า Environment พร้อมใช้งาน

---

## Quick Start

### Clone

```bash
git clone https://github.com/highjunesolution/csharp-console-workshop.git
cd csharp-console-workshop
```

### Build

แต่ละ Directory เป็น Console Project แยกจากกัน สามารถ Build ด้วย Path ของไฟล์ `.csproj`:

```bash
dotnet build workshop01_otcalculator/workshop01.csproj
```

### Run

```bash
dotnet run --project workshop01_otcalculator/workshop01.csproj
```

หรือเข้าไปใน Directory ของ Project ก่อน:

```bash
cd workshop01_otcalculator
dotnet run
```

---

## Recommended Editor Setup

### Visual Studio Code

ติดตั้ง Extension:

1. **C# Dev Kit** — Language Support, IntelliSense และ Debugging
2. **.NET Install Tool** — ช่วยตรวจสอบ Runtime และ SDK ที่ Extension ต้องใช้

เปิด Repository:

```bash
code .
```

### Visual Studio

เลือก Workload:

```text
.NET desktop development
```

จากนั้นเปิดไฟล์ `.csproj` ของ Project ที่ต้องการ

### JetBrains Rider

เปิด Directory หลักหรือไฟล์ `.csproj` ได้โดยตรง Rider จะตรวจหา .NET SDK ที่ติดตั้งในเครื่องโดยอัตโนมัติ

---

## Repository Layout

```text
csharp-console-workshop/
│
├── workshopXX_topic/
│   ├── Program.cs
│   ├── Models/
│   ├── Services/
│   ├── README.md
│   └── *.csproj
│
├── context.md
├── roadmap.txt
└── README.md
```

| เอกสาร | หน้าที่ |
|---|---|
| [README.md](README.md) | ภาพรวมโปรเจกต์และการเตรียม Environment |
| [context.md](context.md) | เป้าหมาย แนวคิด และบริบทของหลักสูตร |
| [roadmap.txt](roadmap.txt) | ลำดับหัวข้อและทิศทางการพัฒนา |
| `workshopXX_topic/README.md` | เนื้อหา ตัวอย่าง และแบบฝึกหัดเฉพาะ Workshop |

---

## Documentation

รายละเอียดหลักสูตรและเส้นทางการเรียนแยกไว้ในเอกสารต่อไปนี้:

<div align="center">

| | Document | Description |
|:---:|---|---|
| 🎯 | [Project Context](context.md) | เป้าหมาย รูปแบบการเรียน และภาพรวมระบบ |
| 🗺️ | [Learning Roadmap](roadmap.txt) | ลำดับการเรียนและหัวข้อที่พัฒนาต่อ |
| 🧪 | Workshop README | เนื้อหาและแบบฝึกหัดภายในแต่ละ Project |

</div>

---

<div align="center">

### Build the fundamentals. Understand the design. Be ready for ASP.NET Core.

**C# · .NET 10 · Console Applications · Object-Oriented Programming**

</div>

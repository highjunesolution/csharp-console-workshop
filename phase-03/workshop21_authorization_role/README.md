# Phase 3 — Workshop 21: Authorization · Role & Permission

ใน [Workshop 20](../workshop20_jwt_authentication/README.md) เราใช้ JWT ตอบคำถามว่า **ใครกำลังเรียก API** คราวนี้ลองให้ HR กับ Admin ส่งคำขอเดียวกันไปที่ `DELETE /api/employees/42` ทั้งคู่ Login สำเร็จ แต่ HR ได้ `403` ส่วน Admin ที่บัญชียังเปิดใช้งานอยู่ลบได้

ความต่างอยู่ที่สิทธิ์ `employees.delete` และการตรวจสถานะบัญชีในฐานข้อมูลก่อนลบ ลองตามเส้นทางนี้จาก Login จนถึง Controller

[ตารางสิทธิ์](#1-ตารางสิทธิ์) · [ออก-token](#2-ออก-token) · [ตรวจ-policy](#3-ตรวจ-policy) · [ตรวจบัญชี](#4-ตรวจบัญชี) · [ทดลอง](#5-ทดลอง) · [ทบทวน](#6-ทบทวน)

## เส้นทางลงมือทำ 21.1–21.13

ใช้โปรเจกต์นี้เป็นตัวอย่างที่ทำเสร็จแล้ว ถ้าต้องการฝึกเขียนเอง ให้เริ่มจากสำเนา Workshop 20 ในโฟลเดอร์ทดลอง แล้วค่อยเทียบแต่ละขั้นกับไฟล์ที่ลิงก์ไว้ ชื่อ namespace และตำแหน่งไฟล์ในตัวอย่างอิง Workshop 21 ให้ใช้ชื่อและตำแหน่งตามโปรเจกต์ที่กำลังฝึก ส่วนผู้ที่เปิด Workshop 21 อยู่แล้วสามารถอ่านโค้ดตามลำดับนี้และทดลอง API ในหัวข้อ 5 ได้เลย

| บทเรียน | สิ่งที่ลงมือทำ |
|---|---|
| 21.1–21.3 | แยก Authentication กับ Authorization แล้วออกแบบตารางสิทธิ์ |
| 21.4 | เพิ่ม Role ใน AppUser, EF Core และ Register |
| 21.5 | เพิ่ม Role Claim และตั้งค่า RoleClaimType |
| 21.6–21.7 | ทดลองตรวจ Role แบบ OR / AND แล้วรวมกฎเป็น Policy |
| 21.8 | แปลง Role เป็น Permission Claims และลงทะเบียน Policy |
| 21.9 | เขียน Requirement, Repository และ Handler |
| 21.10–21.11 | จัดลำดับ Middleware และผูก Policy กับ CRUD |
| 21.12–21.13 | ทดลองด้วยสามบัญชี ตรวจโค้ดและตอบคำถาม |

## 1. ตารางสิทธิ์

### 21.1–21.3 ตัวตน บทบาท และสิทธิ์

**Authentication** ตรวจตัวตนจาก Bearer Token แล้วสร้าง `HttpContext.User` ส่วน **Authorization** ใช้ตัวตนนั้นตัดสินว่าคำขอนี้ทำอะไรได้บ้าง

โปรเจกต์นี้ใช้ RBAC (Role-Based Access Control) โดยให้แต่ละบัญชีมีบทบาทเดียว เช่น `HR` แล้วแปลงบทบาทเป็นรายการสิทธิ์ตอน Login ตารางนี้อ่านจาก [RolePermission.cs](Authorization/RolePermission.cs) และ [EmployeesController.cs](Controllers/EmployeesController.cs)

| คำขอ | Permission ที่ต้องมี | Employee | HR | Admin |
|---|---|:---:|:---:|:---:|
| `GET /api/employees` | `employees.read` | ✅ | ✅ | ✅ |
| `GET /api/employees/{id}` | `employees.read` | ✅ | ✅ | ✅ |
| `GET /api/employees/getpage?page=1` | `employees.read` | ✅ | ✅ | ✅ |
| `POST /api/employees` | `employees.create` | — | ✅ | ✅ |
| `PUT /api/employees/{id}` | `employees.update` | — | ✅ | ✅ |
| `DELETE /api/employees/{id}` | `employees.delete` และบัญชี Active | — | — | ✅ |

✅ หมายถึงผ่านเงื่อนไขสิทธิ์เมื่อ JWT ถูกต้องและบัญชียัง Active ทั้งนี้ Action อาจตอบ `404` หากหา ID ไม่พบ หรือ `400` เมื่อข้อมูลไม่ผ่าน validation

> `Employee` ในตารางคือบทบาทของบัญชี `AppUser` ส่วน `Employee` ใน CRUD คือข้อมูลพนักงาน ผู้ใช้บทบาท Employee อ่านรายการพนักงานทั้งหมดได้ เพราะระบบตรวจสิทธิ์ระดับการกระทำโดยไม่มีเงื่อนไขเจ้าของข้อมูล

| Endpoint อื่น | เงื่อนไข |
|---|---|
| `POST /api/auth/register` | สมัครได้โดยไม่ต้องมี Token ระบบกำหนดบทบาท Employee |
| `POST /api/auth/login` | ตรวจรหัสผ่านและ `AppUser.IsActive` ก่อนออก Token |
| `GET /api/auth/me` | ต้องผ่าน `[Authorize]` เพื่อดูข้อมูลจาก Token |
| `GET /weatherforecast` | เปิดให้เรียกได้โดยไม่ต้องมี Token |

### แยก 401 กับ 403 จากคำขอเดียวกัน

| เรียก DELETE ด้วย | ผลที่คาด | เหตุผล |
|---|---|---|
| ไม่มี Token หรือ Token หมดอายุ | `401 Unauthorized` | ยืนยันตัวตนไม่ได้ |
| Token ของ HR ที่ยังใช้ได้ | `403 Forbidden` | ยืนยันตัวตนผ่าน แต่ขาดสิทธิ์ลบ |
| Token ของ Admin ที่ถูกปิดบัญชีหลัง Login | `403 Forbidden` | มีสิทธิ์ลบ แต่บัญชีไม่ผ่านเงื่อนไขเพิ่มเติม |
| Token ของ Admin ที่ยัง Active | `204 No Content` หรือ `404 Not Found` | ผ่าน Policy แล้ว ผลขึ้นกับว่าพบพนักงานหรือไม่ |

## 2. ออก Token

### เตรียมไฟล์ก่อนเริ่ม

ถ้าเริ่มจาก Workshop 20 ให้ตรวจว่าโปรเจกต์มี EF Core Design สำหรับสร้าง Migration และกำหนด Connection String ไปยังฐานข้อมูลทดลองของตัวเองก่อน หากยังไม่มีประวัติ Migration ให้สร้างชุดเริ่มต้นสำหรับฐานข้อมูลว่างหลังแก้ Model แล้ว

ใน Workshop 21 ไฟล์ใหม่อยู่ใต้ `Authorization/` ส่วนไฟล์เดิมถูกจัดกลุ่มเป็น `Services/Auth/`, `Services/Jwt/` และ `Repositories/Auth/` ถ้าใช้โครงสร้างเดิมให้เปิดไฟล์ตามชื่อคลาสได้เลย

### 21.4 ขั้นที่ 1 — สร้างชื่อบทบาทที่ใช้ร่วมกัน

สร้างโฟลเดอร์ `Authorization` แล้วเพิ่ม [AppRoles.cs](Authorization/AppRoles.cs) ใช้ namespace ของโปรเจกต์ที่กำลังฝึก เช่น `namespace workshop21_authorization_role.Authorization;`

```csharp
public static class AppRoles
{
    public const string Admin = "Admin";

    public const string HR = "HR";

    public const string Employee = "Employee";
}
```

`static class` ทำให้เรียก `AppRoles.HR` ได้ทันที ส่วน `const string` เป็นค่าคงที่ตั้งแต่ Compile Time จึงใช้ใน Attribute ได้ด้วย ลองค้นคำว่า `AppRoles.Employee` เพื่อดูว่าบทบาทเริ่มต้นถูกกำหนดไว้ตรงไหนบ้าง

#### ขั้นที่ 2 — เพิ่ม Role ใน Model และฐานข้อมูล

เปิด [Models/AppUser.cs](Models/AppUser.cs) เพิ่ม `using workshop21_authorization_role.Authorization;` เหนือ namespace แล้วเพิ่ม Property ถัดจาก `IsActive`

```csharp
public string Role { get; set; } = AppRoles.Employee;
```

เปิด [Data/AppDbContext.cs](Data/AppDbContext.cs) เพิ่ม namespace เดียวกัน แล้วเพิ่มการตั้งค่าใน `OnModelCreating()` โดยเก็บ Index ของ EmployeeCode เดิมไว้

```csharp
modelBuilder.Entity<AppUser>()
    .Property(u => u.Role)
    .HasMaxLength(20)
    .IsRequired()
    .HasDefaultValue(AppRoles.Employee);

modelBuilder.Entity<AppUser>().HasIndex(u => u.Username).IsUnique();
```

- `Property` เลือกคอลัมน์ที่จะตั้งค่า
- `HasMaxLength(20)` และ `IsRequired()` กำหนดขนาดและบังคับให้มีค่า
- `HasDefaultValue` ใช้เมื่อ SQL Server เพิ่มแถวโดยไม่ได้ระบุ Role ส่วนค่าเริ่มต้นใน C# ทำงานตั้งแต่สร้าง Object
- `IsUnique()` ให้ฐานข้อมูลปฏิเสธ Username ซ้ำ แม้คำขอสมัครสองรายการจะผ่านการตรวจใน Service พร้อมกัน

#### ขั้นที่ 3 — ตรวจ Migration ก่อนใช้

ถ้าฝึกในสำเนาของ Workshop 20 ที่มีประวัติ Migration ของตัวเอง ให้สร้าง Migration ด้วย `dotnet ef migrations add AddAppUserRole` แล้วเปิดเมธอด `Up()` ตรวจว่าเพิ่มคอลัมน์ Role ตามต้องการ หากฐานข้อมูลเดิมมีตารางอยู่แล้ว ให้ตรวจว่าประวัติ Migration ตรงกับฐานข้อมูลก่อนอัปเดต

Workshop 21 มี Migration ให้แล้วสองไฟล์ ใช้คำสั่งในหัวข้อ 5.1 ได้เลย จุดสำคัญคือไฟล์แรกสร้างตารางใหม่ทั้งคู่ ผู้อ่านที่ฝึกกับฐานข้อมูลเดิมควรใช้ฐานข้อมูลทดลองแยก

#### ขั้นที่ 4 — ตั้งค่าใน RegisterAsync

เปิด [AuthService.cs](Services/Auth/AuthService.cs) ตรงที่สร้างบัญชีใหม่ เพิ่ม Role จากค่าคงที่ฝั่ง Server

```csharp
AppUser user = new()
{
    Username = request.Username,
    Role = AppRoles.Employee
};
```

ลองคิดว่าถ้ารับ `Role` จาก JSON แล้วคัดลอกตรง ๆ ผู้สมัครจะส่ง `"role": "Admin"` เพื่อให้ตัวเองมีสิทธิ์ลบได้อย่างไร จุดนี้จึงกำหนดบทบาทไว้ใน Service และให้ผู้ดูแลเปลี่ยนภายหลัง

### ตรวจผลการสมัคร

[RegisterAuthRequest](Dtos/Auth/RegisterAuthRequest.cs) รับเพียง Username และ Password แล้ว [AuthService](Services/Auth/AuthService.cs) กำหนด `Role = AppRoles.Employee` ให้ผู้สมัครทุกคน จึงเลือกบทบาท Admin ผ่านหน้าสมัครไม่ได้

[AppUser](Models/AppUser.cs) มี `IsActive = true` และ `Role = AppRoles.Employee` เป็นค่าเริ่มต้นใน C# ส่วน [AppDbContext](Data/AppDbContext.cs) กำหนดค่าเริ่มต้นของคอลัมน์ Role ใน SQL Server ด้วย โดยบังคับให้มีค่าและยาวไม่เกิน 20 ตัวอักษร

`AppRoles` เก็บชื่อบทบาท ส่วน `AppPermission` เก็บชื่อสิทธิ์ เช่น `AppPermission.EmployeeCreate` มีค่าเป็น `employees.create` สังเกตว่าในโค้ดใช้ชื่อค่าคงที่ `EmployeeCreate` แบบเอกพจน์

### 21.5 ขั้นที่ 5 — เพิ่ม Role Claim ใน JWT

เปิด [JwtTokenService.cs](Services/Jwt/JwtTokenService.cs) ใน `CreateAccessToken()` เพิ่มบรรทัดสุดท้ายในรายการ Claims ที่มีอยู่จาก Workshop 20

```csharp
var claims = new List<Claim>
{
    new Claim("sub", user.Id.ToString()),
    new Claim("name", user.Username),
    new Claim("jti", Guid.NewGuid().ToString()),
    new Claim("role", user.Role)
};
```

เปิด [Program.cs](Program.cs) หา `AddJwtBearer` แล้วเพิ่ม `RoleClaimType` ใน `TokenValidationParameters` ถัดจาก `NameClaimType`

```csharp
NameClaimType = "name",
RoleClaimType = "role",
```

เมื่อต่อโค้ดครบถึงขั้นที่ 12 ให้ Login ใหม่แล้วเรียก `/me` ตามหัวข้อ 5 ถ้าอ่าน `User.FindFirst("role")` ได้แต่ `User.IsInRole("HR")` เป็น false ให้ตรวจว่า `RoleClaimType` ตรงกับชื่อที่สร้างใน Token หรือไม่

### 21.6 ทดลอง Role-based Authorization

ทดลองในสำเนาโปรเจกต์โดยเปลี่ยน Attribute ของ `GetAll()` ชั่วคราวทีละแบบ เพิ่ม `[Authorize]` ระดับ Controller หากยังไม่มี และเพิ่ม `using Microsoft.AspNetCore.Authorization;` กับ namespace ของ `AppRoles` ใช้ GET เพื่อสังเกตผลโดยไม่มีการแก้ข้อมูล

| Attribute ที่ใช้แทน Policy ของ GetAll | Admin | HR | Employee |
|---|---|---|---|
| `[Authorize(Roles = AppRoles.Admin)]` | ผ่าน | 403 | 403 |
| `[Authorize(Roles = "Admin,HR")]` | ผ่าน | ผ่าน | 403 |
| สอง Attribute แยกกันตามตัวอย่างด้านล่าง | 403 | 403 | 403 |

เครื่องหมายจุลภาคใน `Roles` หมายถึง OR ส่วนสอง Attribute ต้องผ่านทั้งคู่แบบ AND ผู้ใช้ใน Workshop นี้มีบทบาทเดียวจึงผ่านแถวสุดท้ายไม่ได้

```csharp
[Authorize(Roles = AppRoles.Admin)]
[Authorize(Roles = AppRoles.HR)]
[HttpGet]
```

`Roles = ...` เป็น Named Argument ที่ตั้งค่า Property ของ Attribute Framework อ่านค่าจาก Endpoint ตอนตรวจสิทธิ์ ถ้าอยากใช้ค่าคงที่แทนข้อความในตัวอย่าง OR ให้เขียน `Roles = AppRoles.Admin + "," + AppRoles.HR`

### 21.7 ทดลองรวมกฎเป็น Named Policy

สมมติว่าหลาย Action ใช้กฎ Admin หรือ HR เหมือนกัน ลองเพิ่มตัวอย่างนี้ในบล็อก `AddAuthorization(options => ...)` หากยังมีเพียง `AddAuthorization()` ให้เปลี่ยนเป็น `builder.Services.AddAuthorization(options => { ... });` ก่อน แล้วเปลี่ยน Attribute ของ GetAll เป็น `[Authorize(Policy = "EmployeeManagement")]`

```csharp
options.AddPolicy("EmployeeManagement", policy =>
{
    policy.RequireAuthenticatedUser();
    policy.RequireRole(AppRoles.Admin, AppRoles.HR);
});
```

ผลเหมือน OR แต่ถ้าต้องเพิ่มบทบาทใหม่ให้แก้ที่ Policy จุดเดียว เมื่อทดลองเสร็จให้ลบ Policy ทดลอง แล้วผูก `GetAll` กับ `AppPermission.EmployeesRead` ในขั้นที่ 12 เพื่อให้ Employee อ่านได้ตามตาราง

### 21.8 ขั้นที่ 6 — สร้างสิทธิ์และจับคู่กับบทบาท

สร้าง [AppPermission.cs](Authorization/AppPermission.cs) แล้วตั้งชื่อค่าคงที่ตามการกระทำที่ API รองรับ

```csharp
public static class AppPermission
{
    public const string EmployeesRead = "employees.read";

    public const string EmployeeCreate = "employees.create";

    public const string EmployeesUpdate = "employees.update";

    public const string EmployeesDelete = "employees.delete";
}
```

ใช้ namespace เดียวกันทั้งสองไฟล์ แล้วสร้าง [RolePermission.cs](Authorization/RolePermission.cs) ลองเขียน `GetForRole(string role)` จากตารางในหัวข้อ 1 ก่อนเปิดเฉลย ใช้ `switch` expression และคืนรายการว่างกรณีไม่รู้จักบทบาท

<details>
<summary>ดูโค้ด RolePermission.cs</summary>

```csharp
public static class RolePermission
{
    public static IReadOnlyList<string> GetForRole(string role)
    {
        return role switch
        {
            AppRoles.Admin => new[]
            {
                AppPermission.EmployeesRead,
                AppPermission.EmployeeCreate,
                AppPermission.EmployeesUpdate,
                AppPermission.EmployeesDelete
            },

            AppRoles.HR => new[]
            {
                AppPermission.EmployeesRead,
                AppPermission.EmployeeCreate,
                AppPermission.EmployeesUpdate,
            },

            AppRoles.Employee => new[]
            {
                AppPermission.EmployeesRead
            },

            _ => Array.Empty<string>()
        };
    }
}
```

</details>

`IReadOnlyList<string>` ให้ผู้เรียกอ่านรายการสิทธิ์แล้ววนด้วย `foreach` ได้ ลองเรียก `GetForRole(AppRoles.HR)` แล้วตรวจว่ามี 3 ค่า จากนั้นลองใส่ `"Unknown"` ควรได้ 0 ค่า

กลับไปที่ `JwtTokenService` วางโค้ดในหัวข้อถัดไปหลังรายการ `claims` และก่อนสร้าง `SigningCredentials` เพื่อให้สิทธิ์ทั้งหมดติดไปกับ Token

### จาก Role ไปเป็น Claims

Claim คือข้อมูลหนึ่งคู่ เช่น `role = HR` หรือ `permission = employees.update` เมื่อ Login ผ่าน [JwtTokenService](Services/Jwt/JwtTokenService.cs) อ่านบทบาทจากบัญชีแล้วเพิ่ม Claim ทีละสิทธิ์

```csharp
var permissions = RolePermission.GetForRole(user.Role);

foreach (var permission in permissions)
{
    claims.Add(new Claim("permission", permission));
}
```

ถ้า Role ไม่ตรงกับชื่อใดใน `GetForRole()` ระบบคืนรายการว่าง บัญชีที่ Login ผ่านยังเรียก `me` ได้ แต่ไม่มีสิทธิ์เข้า Employee CRUD

```mermaid
flowchart LR
    A["AppUsers.Role = HR"] --> B["GetForRole"]
    B --> C["employees.read"]
    B --> D["employees.create"]
    B --> E["employees.update"]
    C --> F["JWT permission claims"]
    D --> F
    E --> F
```

### ดูสิทธิ์จาก /me

[AuthController.Me](Controllers/AuthController.cs) ใช้ `FindFirst` อ่านค่าเดียว และ `FindAll` อ่านสิทธิ์ทั้งหมด โดย `Select` ดึงเฉพาะข้อความจากแต่ละ Claim

```csharp
var userId = User.FindFirst("sub")?.Value;
var username = User.Identity?.Name;
var role = User.FindFirst("role")?.Value;
var permissions = User.FindAll("permission").Select(c => c.Value).ToArray();
```

ตัวอย่างผลลัพธ์ของ HR

```json
{
  "userId": "2",
  "username": "hr001",
  "role": "HR",
  "permissions": ["employees.read", "employees.create", "employees.update"]
}
```

`userId` ใน Login เป็นตัวเลข แต่ใน `me` เป็นข้อความ เพราะ `Claim.Value` มีชนิด `string` ค่าใน `me` สะท้อนข้อมูลตอนออก Token

[Program.cs](Program.cs) ตั้ง `MapInboundClaims = false` เพื่อคงชื่อ Claim เดิม และ `NameClaimType = "name"` เพื่อให้ `User.Identity.Name` อ่านชื่อผู้ใช้ได้ ส่วน `RoleClaimType = "role"` ทำให้ `User.IsInRole("HR")` ตรวจบทบาทจาก Claim นี้ได้

## 3. ตรวจ Policy

**Policy** คือชุดเงื่อนไขที่ต้องผ่านก่อนเข้า Action ตัวอย่างเช่น Controller ใช้ `[Authorize]` ระดับคลาสเพื่อบังคับ Login แล้วระบุ Policy ของแต่ละ Action เพิ่มเติม

```csharp
[Authorize(Policy = AppPermission.EmployeesRead)]
[HttpGet("{id:int}")]
public async Task<ActionResult<EmployeeResponse>> GetById([FromRoute] int id)
// ตัดส่วน body ออกเพื่อดู Attribute
```

เมื่อเห็น `AppPermission.EmployeesRead` ให้ค้นชื่อนี้ใน `Program.cs` จะพบกฎที่ลงทะเบียนไว้

```csharp
options.AddPolicy(AppPermission.EmployeesRead, policy =>
{
    policy.RequireAuthenticatedUser();
    policy.RequireClaim("permission", AppPermission.EmployeesRead);
});
```

ชื่อ Policy กับค่า Permission ใช้ข้อความเดียวกันเพื่อให้ค้นหาได้ง่าย โดย `AddPolicy` ตั้งชื่อกฎ ส่วน `RequireClaim` ตรวจว่ามี Claim ชื่อ `permission` อย่างน้อยหนึ่งรายการที่มีค่า `employees.read`

ถ้าใช้ `[Authorize(Roles = "Admin,HR")]` จะตรวจว่าผู้ใช้มีบทบาทใดบทบาทหนึ่งในรายการ ตัวอย่างนี้ใช้เพื่อเปรียบเทียบ ในโปรเจกต์จริง CRUD ตรวจ Permission จึงเปลี่ยนสิทธิ์ของ HR ได้ที่ `RolePermission` โดยไม่ต้องแก้ Controller และผู้ใช้ต้องรับ Token ใหม่เพื่อใช้สิทธิ์ที่เปลี่ยนไป

### ขั้นที่ 7 — ลงทะเบียนสิทธิ์ใน Program.cs

ในโปรเจกต์ที่เริ่มจาก Workshop 20 ให้เปลี่ยน `builder.Services.AddAuthorization();` เป็นบล็อกที่รับ `options` แล้วเพิ่ม Read ตามตัวอย่างในหัวข้อ 3 จากนั้นลองเขียน Create และ Update ด้วยตัวเอง โดยเปลี่ยนทั้งชื่อ Policy และค่า Claim ให้ตรงกัน

<details>
<summary>ตรวจโค้ด Create และ Update</summary>

```csharp
options.AddPolicy(
    AppPermission.EmployeeCreate,
    policy =>
    {
        policy.RequireAuthenticatedUser();

        policy.RequireClaim("permission", AppPermission.EmployeeCreate);
    }
);

options.AddPolicy(
    AppPermission.EmployeesUpdate,
    policy =>
    {
        policy.RequireAuthenticatedUser();

        policy.RequireClaim("permission", AppPermission.EmployeesUpdate);
    }
);
```

</details>

`RequireClaim("department", "HR")` เป็นอีกตัวอย่างของการตรวจ Claim แต่ Token ของ Workshop นี้ใช้ `permission` จึงต้องอ้างชื่อให้ตรงกับที่ออกในขั้นที่ 6 สำหรับ Delete ให้เพิ่มเงื่อนไขจากหัวข้อ 4 ด้วย

### 3.1 ลำดับของคำขอ

```mermaid
flowchart TD
    A["DELETE /api/employees/42"] --> B["UseAuthentication · JWT Bearer"]
    B --> C{"ยืนยันตัวตนผ่าน?"}
    C -- "ไม่ผ่าน" --> D["401"]
    C -- "ผ่าน" --> E["UseAuthorization · Delete Policy"]
    E --> F{"มีสิทธิ์ลบและบัญชี Active?"}
    F -- "ไม่ผ่าน" --> G["403"]
    F -- "ผ่าน" --> H["EmployeesController.Delete"]
    H --> I{"พบพนักงาน 42?"}
    I -- "พบและลบสำเร็จ" --> J["204"]
    I -- "ไม่พบ" --> K["404"]
```

แผนภาพแสดงผลการตัดสินใจโดยรวม ลำดับการเรียก Handler ภายใน Policy อาจต่างกัน เช่น ระบบอาจตรวจฐานข้อมูลแม้ผู้ใช้ขาดสิทธิ์ลบ

`AddAuthentication` และ `AddAuthorization` ลงทะเบียนบริการตอนเริ่มโปรแกรม ส่วน `UseAuthentication()` และ `UseAuthorization()` ทำงานเมื่อมีคำขอเข้ามา โดยตรวจตัวตนก่อนตรวจสิทธิ์ ถ้าไม่ผ่าน Action จะไม่ทำงาน

## 4. ตรวจบัญชี

### 21.9 ขั้นที่ 8 — สร้าง Requirement และเตรียม Repository

เพิ่มไฟล์ `Authorization/Requirements/ActiveAccountRequirement.cs` โดยใช้ namespace ของโฟลเดอร์นี้

```csharp
using Microsoft.AspNetCore.Authorization;

namespace workshop21_authorization_role.Authorization.Requirements;

public class ActiveAccountRequirement : IAuthorizationRequirement
{
}
```

`IAuthorizationRequirement` เป็น Marker Interface ที่ให้ Framework รู้ว่า Object นี้ใช้เป็นเงื่อนไขได้ ในกรณีนี้กฎมีเพียง “บัญชีต้องเปิดใช้งาน” จึงยังไม่ต้องรับค่าเพิ่ม

เพิ่มเมธอดนี้ใน [IAuthRepository.cs](Repositories/Auth/IAuthRepository.cs)

```csharp
Task<AppUser?> GetByIdAsync(int id);
```

ลองเขียนเมธอดใน [AuthRepository.cs](Repositories/Auth/AuthRepository.cs) ก่อนเปิดเฉลย ใช้ `FirstOrDefaultAsync` ค้นด้วย `AppUser.Id` และ `AsNoTracking()` เพราะอ่านข้อมูลอย่างเดียว ถ้าหาไม่พบให้คืน `null`

<details>
<summary>ดูโค้ด GetByIdAsync</summary>

```csharp
public async Task<AppUser?> GetByIdAsync(int id)
{
    return await _db.AppUsers
        .AsNoTracking()
        .FirstOrDefaultAsync(user => user.Id == id);
}
```

</details>

### ขั้นที่ 9 — เขียน Handler

สร้าง `Authorization/Handlers/ActiveAccountHandler.cs` สืบทอดจาก `AuthorizationHandler<ActiveAccountRequirement>` แล้วรับ Repository ผ่าน Constructor ลองเขียนเงื่อนไขตามลำดับในหัวข้อ 4.1

<details>
<summary>ดูโค้ด ActiveAccountHandler ทั้งไฟล์</summary>

```csharp
using System;
using Microsoft.AspNetCore.Authorization;
using workshop21_authorization_role.Authorization.Requirements;
using workshop21_authorization_role.Repositories.Auth;

namespace workshop21_authorization_role.Authorization.Handlers;

public class ActiveAccountHandler : AuthorizationHandler<ActiveAccountRequirement>
{
    private readonly IAuthRepository _authRepository;

    public ActiveAccountHandler(IAuthRepository authRepository)
    {
        _authRepository = authRepository;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ActiveAccountRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true)
        {
            return;
        }

        string? userIdClaim = context.User.FindFirst("sub")?.Value;
        if (!int.TryParse(userIdClaim, out int userId))
        {
            return;
        }

        var user = await _authRepository.GetByIdAsync(userId);
        if (user is null || !user.IsActive)
        {
            return;
        }

        context.Succeed(requirement);
    }
}
```

</details>

ทำไมเมธอดนี้คืน `Task` แทน `Task<bool>`? เพราะ Framework รอการอ่านฐานข้อมูลด้วย `await` แล้วดูผลจาก `AuthorizationHandlerContext` ซึ่งเก็บสถานะของแต่ละ Requirement ส่งผลให้หลาย Handler ทำงานร่วมกันได้

### ขั้นที่ 10 — ผูก Handler กับ Delete Policy

เปิด `Program.cs` เพิ่ม `using` สำหรับ `Microsoft.AspNetCore.Authorization` และ namespace ของ `Authorization.Handlers` กับ `Authorization.Requirements` จากนั้นเพิ่ม Delete Policy ในบล็อกเดียวกับ Read, Create และ Update ตามตัวอย่างถัดไป แล้วลงทะเบียน Handler ตามหัวข้อ 4.2

### 4.1 ทำไม Delete ต้องมี Handler

สิทธิ์ใน JWT อาจยังใช้ได้หลังจากบัญชีถูกปิด จึงเพิ่มเงื่อนไขตรวจข้อมูลล่าสุดเฉพาะตอนลบ

```csharp
options.AddPolicy(AppPermission.EmployeesDelete, policy =>
{
    policy.RequireAuthenticatedUser();
    policy.RequireClaim("permission", AppPermission.EmployeesDelete);
    policy.AddRequirements(new ActiveAccountRequirement());
});
```

[ActiveAccountRequirement](Authorization/Requirements/ActiveAccountRequirement.cs) เป็นคลาสว่างที่ใช้ระบุเงื่อนไข ส่วน [ActiveAccountHandler](Authorization/Handlers/ActiveAccountHandler.cs) เป็นผู้ตรวจจริง

1. ตรวจว่า `context.User.Identity?.IsAuthenticated` เป็น `true`
2. อ่าน `sub` แล้วใช้ `int.TryParse` แปลงเป็น ID ของผู้เรียก
3. เรียก `IAuthRepository.GetByIdAsync(userId)` เพื่ออ่าน `AppUsers` ด้วย `AsNoTracking()`
4. ถ้าพบบัญชีที่ยัง Active ให้เรียก `context.Succeed(requirement)`

`Succeed` ทำเครื่องหมายว่าเงื่อนไขนี้ผ่านแล้ว อีกสองเงื่อนไขของ Policy ยังต้องผ่านด้วย ถ้า Handler ออกจากเมธอดด้วย `return` ก่อนถึงจุดนี้ เงื่อนไขยังค้างอยู่และในโปรเจกต์นี้ไม่มี Handler อื่นมาทำให้ผ่าน

> ตัวเลขใน `sub` คือ ID ของผู้เรียก ส่วน `42` ใน URL คือ ID ของพนักงานที่จะลบ การปิด `Employee.IsActive` จึงมีผลต่างจากการปิด `AppUser.IsActive`

### 4.2 ทำไมลงทะเบียนแบบ Scoped

```csharp
builder.Services.AddScoped<IAuthorizationHandler, ActiveAccountHandler>();
```

Handler ใช้ `IAuthRepository` ซึ่งใช้ `AppDbContext` อีกทอดหนึ่ง ทั้งสามใช้ Scoped lifetime เมื่อ DI ให้บริการซ้ำภายใน HTTP Request เดียวกันจะใช้ instance เดิมของแต่ละบริการ คำขอถัดไปจะมี scope ใหม่ จึงไม่ควรให้ Singleton ถือ Repository ที่ผูกกับ DbContext ของคำขอหนึ่งไว้

### 4.3 เปลี่ยนบัญชีหลัง Login แล้วเกิดอะไรขึ้น

สมมติ Admin ได้ Token ตอน 09:00 แล้วมีการแก้บัญชีตอน 09:05 ใช้ Token ใบเดิมตอน 09:06 โดยอายุ Token ตั้งไว้ 15 นาที

| สิ่งที่เปลี่ยน | `GET /api/auth/me` | อ่านพนักงาน | ลบพนักงานที่มีอยู่ | Login ใหม่ |
|---|---|---|---|---|
| ปิดบัญชี | `200` ยังเห็น Admin | `200` | `403` | `401` |
| ลด Role เป็น Employee แต่ยัง Active | `200` ยังเห็น Admin | `200` | `204` | `200` ได้สิทธิ์อ่านเท่านั้น |

แถวที่สองยังลบได้เพราะ Handler อ่านเฉพาะสถานะ Active ส่วนสิทธิ์ลบมาจาก Token เดิม เมื่อ Token หมดอายุ คำขอที่ใช้ Token นั้นจะได้ `401` ทั้งสองกรณี

### 21.10 ขั้นที่ 11 — ตรวจลำดับ Middleware

ตรวจท้ายไฟล์ `Program.cs` ให้เรียงลำดับตามนี้

```csharp
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
```

เมื่อ Routing เลือก Endpoint แล้ว ระบบใช้ข้อมูลจาก Attribute ของ Endpoint นั้นเพื่อประเมิน Policy หากผ่านจึงไปที่ Controller → Service → Repository แล้วส่งผลกลับ

- **Default Policy** ใช้กับ `[Authorize]` ที่ไม่ระบุชื่อ Policy เช่น `Me()`
- **Fallback Policy** ใช้เมื่อ Endpoint ไม่มีข้อมูลกำหนดสิทธิ์ โปรเจกต์นี้ไม่ได้ตั้ง Fallback Policy จึงเรียก Register และ Login ได้โดยตรง
- **AllowAnonymous** ใช้ยกเว้นการตรวจสิทธิ์ เช่น ถ้าย้าย `[Authorize]` ไปไว้ระดับ `AuthController` ต้องใส่ `[AllowAnonymous]` ให้ Register และ Login เพื่อให้ผู้ที่ยังไม่มี Token เข้าได้

### 21.11 ขั้นที่ 12 — ผูก Policy กับ Controller

เปิด `EmployeesController.cs` เพิ่ม `using Microsoft.AspNetCore.Authorization;` และ namespace ของ `AppPermission` แล้วเพิ่ม `[Authorize]` เหนือคลาส

```csharp
[Authorize]
[Route("api/[controller]")]
[ApiController]
public class EmployeesController : ControllerBase
{
    // เก็บ Action เดิมทั้งหมดไว้
}
```

เพิ่ม Attribute เหนือแต่ละเมธอดโดยคง Route และพารามิเตอร์เดิมไว้ ลองทำ Create กับ Update เองก่อนดูตาราง

| Action | Attribute ที่เพิ่ม |
|---|---|
| GetAll, GetById, GetPage | `[Authorize(Policy = AppPermission.EmployeesRead)]` |
| Create | `[Authorize(Policy = AppPermission.EmployeeCreate)]` |
| Update | `[Authorize(Policy = AppPermission.EmployeesUpdate)]` |
| Delete | `[Authorize(Policy = AppPermission.EmployeesDelete)]` |

การประกาศกฎไว้เหนือ Action เรียกว่า Declarative Authorization ทำให้กฎเดียวกันใช้กับทั้งสาม GET ได้ โดยเก็บโค้ดค้นหา เรียงลำดับ และแบ่งหน้าเดิมไว้

สุดท้ายเปิด `AuthController.cs` ตรวจว่า `Me()` มีทั้ง `[Authorize]` และ `[HttpGet]` แล้วเพิ่มตัวแปร `role` กับ `permissions` จากหัวข้อดูสิทธิ์จาก /me และแก้บรรทัดที่ส่งผลกลับ

```csharp
return Ok(new { userId, username, role, permissions });
```

ลอง Build ก่อนทดสอบ ถ้าพบชื่อ Policy ไม่ตรง ให้ตรวจทั้งค่าคงที่ใน `AppPermission` และชื่อที่ใช้ใน `AddPolicy`

## 5. ทดลอง

### 21.12 Workshop Assignment

ลองทำตามลำดับด้วยสามบัญชี บันทึกผลจริงแต่ละกรณีเทียบกับตารางในหัวข้อ 1

### 5.1 เตรียมโปรเจกต์

เปิด PowerShell 7 ที่ราก repository แล้วเข้าโฟลเดอร์ Workshop 21 ใช้ SQL Server Express ตาม [appsettings.Development.json](appsettings.Development.json) และฐานข้อมูลสำหรับทดลอง `CSharpWorkshop21`

```powershell
cd phase-03/workshop21_authorization_role
dotnet restore
dotnet build
dotnet ef database update
dotnet run --launch-profile https
```

ก่อนรันให้ตั้ง `Jwt:Key` สำหรับโปรเจกต์นี้ใน User Secrets โดยใช้คีย์สุ่มที่เข้ารหัสเป็น Base64 และมีขนาดอย่างน้อย 32 ไบต์หลังถอด Base64 ดูวิธีตั้งค่าใน [Workshop 20](../workshop20_jwt_authentication/README.md#7-jwt-configuration-และ-secret) โปรเจกต์นี้มี `UserSecretsId` ของตัวเอง

`dotnet ef` ต้องมีเครื่องมือ EF Core CLI ที่รองรับ EF Core 10 หรือใช้ `Update-Database` ใน Package Manager Console ของ Visual Studio โดยเลือก Workshop 21 เป็นโปรเจกต์

- [AddAppUserRole](Migrations/20261223081310_AddAppUserRole.cs) สร้างทั้ง `AppUsers` และ `Employees` สำหรับฐานข้อมูลใหม่
- [AddAppUserIndexUniqueUsername](Migrations/20261224084833_AddAppUserIndexUniqueUsername.cs) เพิ่ม Unique Index ให้ Username
- หากฐานข้อมูลมีตารางเดิมอยู่แล้ว ให้ตรวจประวัติ `__EFMigrationsHistory` ก่อนใช้ Migration แรก

### 5.2 สร้างบัญชีทดลอง

ใช้ PowerShell อีกหน้าต่างหนึ่ง ตัวอย่างใช้ HTTPS ที่พอร์ต `7241` ตาม [launchSettings.json](Properties/launchSettings.json) และใบรับรอง Development ที่เครื่องเชื่อถือแล้ว

```powershell
$api = 'https://localhost:7241/api'
$demoPassword = 'Workshop21-Demo-Only'
foreach ($account in 'emp001', 'hr001', 'admin01') {
    $body = @{ username = $account; password = $demoPassword } | ConvertTo-Json
    Invoke-RestMethod -Method Post -Uri "$api/auth/register" -ContentType 'application/json' -Body $body
}
```

ใช้เฉพาะฐานข้อมูลทดลองที่สร้างใหม่ การสมัครสำเร็จได้ `201` ทั้งสามบัญชีเริ่มต้นเป็น Employee สมัครชื่อซ้ำได้ `400` จาก `ValidationProblem` ให้ใช้ชื่อใหม่หากบัญชีมีอยู่แล้ว

ตั้งบทบาทใน SQL Server หลังสมัครและก่อน Login โดยตรวจชื่อบัญชีในฐานข้อมูลทดลองก่อน

```sql
USE CSharpWorkshop21;
UPDATE dbo.AppUsers SET Role = 'HR' WHERE Username = 'hr001';
UPDATE dbo.AppUsers SET Role = 'Admin' WHERE Username = 'admin01';
SELECT Id, Username, Role, IsActive FROM dbo.AppUsers;
```

### 5.3 Login แล้วเก็บ Token ในหน่วยความจำ

```powershell
$headers = @{}
foreach ($account in 'emp001', 'hr001', 'admin01') {
    $body = @{ username = $account; password = $demoPassword } | ConvertTo-Json
    $login = Invoke-RestMethod -Method Post -Uri "$api/auth/login" -ContentType 'application/json' -Body $body
    $headers[$account] = @{ Authorization = "Bearer $($login.accessToken)" }
    Invoke-RestMethod -Uri "$api/auth/me" -Headers $headers[$account]
}
```

ตรวจว่าบัญชี Employee มีสิทธิ์ 1 รายการ HR มี 3 รายการ และ Admin มี 4 รายการ ถ้าได้ `401` หลังรอเกิน 15 นาที ให้ Login ใหม่

### 5.4 ทดสอบสิทธิ์ด้วยข้อมูลชุดเดียว

ตัวอย่างนี้ใช้ PowerShell 7 เพื่อดู HTTP status โดยตรงด้วย `-SkipHttpErrorCheck` ใช้รหัสพนักงานที่ยังว่างในฐานข้อมูลทดลอง

```powershell
(Invoke-WebRequest -Uri "$api/employees" -SkipHttpErrorCheck).StatusCode
(Invoke-WebRequest -Uri "$api/employees" -Headers $headers['emp001'] -SkipHttpErrorCheck).StatusCode
```

คำขอแรกควรได้ `401` ส่วนคำขอที่แนบ Header ควรได้ `200` จากนั้นลองสร้างพนักงานด้วยข้อมูลเดียวกัน

```powershell
$employee = @{ employeeCode = 'W21-001'; fullName = 'Workshop Demo' } | ConvertTo-Json
$uri = "$api/employees"
(Invoke-WebRequest -Method Post -Uri $uri -Headers $headers['emp001'] -ContentType 'application/json' -Body $employee -SkipHttpErrorCheck).StatusCode
```

คาดว่าจะได้ `403` จาก Employee จากนั้นใช้ HR สร้างและเก็บ ID ที่ API คืนมา

```powershell
$created = Invoke-RestMethod -Method Post -Uri $uri -Headers $headers['hr001'] -ContentType 'application/json' -Body $employee
$item = "$uri/$($created.id)"
(Invoke-WebRequest -Method Delete -Uri $item -Headers $headers['hr001'] -SkipHttpErrorCheck).StatusCode
```

HR สร้างได้ `201` แต่ลบไม่ได้และได้ `403` ให้เก็บพนักงานนี้ไว้ทดสอบ Admin ต่อ

#### ลองแก้ไขพนักงานคนเดิมด้วย PUT

ใช้ ID จาก `$created` และส่งข้อมูลเดียวกันด้วยสองบัญชี ตรวจว่า Employee ได้ `403` ส่วน HR ได้ `200`

```powershell
$update = @{
    employeeCode = 'W21-001'
    fullName = 'Workshop Demo Updated'
    isActive = $true
} | ConvertTo-Json

foreach ($account in 'emp001', 'hr001') {
    $result = Invoke-WebRequest -Method Put -Uri $item -Headers $headers[$account] -ContentType 'application/json' -Body $update -SkipHttpErrorCheck
    "$account HTTP $($result.StatusCode)"
}
```

เรียก GET ด้วย Employee อีกครั้งเพื่อดูว่าชื่อเปลี่ยนหลัง HR แก้ไขแล้ว

### 5.5 ทดสอบบัญชีที่ถูกปิดหลัง Login

เปลี่ยนสถานะบัญชีใน SQL Server แล้วใช้ Token เดิมทันที

```sql
UPDATE dbo.AppUsers SET IsActive = 0 WHERE Username = 'admin01';
```

```powershell
$adminHeader = $headers['admin01']
(Invoke-WebRequest -Uri "$api/employees" -Headers $adminHeader -SkipHttpErrorCheck).StatusCode
(Invoke-WebRequest -Method Delete -Uri $item -Headers $adminHeader -SkipHttpErrorCheck).StatusCode
```

คาดว่าอ่านได้ `200` แต่ลบได้ `403` เปิดบัญชีกลับในฐานข้อมูลทดลองแล้วลองลบซ้ำด้วย Token เดิมที่ยังไม่หมดอายุ

```sql
UPDATE dbo.AppUsers SET IsActive = 1 WHERE Username = 'admin01';
```

```powershell
(Invoke-WebRequest -Method Delete -Uri $item -Headers $adminHeader -SkipHttpErrorCheck).StatusCode
```

ครั้งแรกควรได้ `204` กดซ้ำจะได้ `404` เพราะพนักงานถูกลบไปแล้ว

#### ทดสอบ Token หมดอายุ

ใช้ Token ใบเดิมหลังผ่านไปมากกว่า 15 นาทีจากเวลา Login แล้วเรียก `/me` โดยไม่ Login ใหม่ คาดว่าจะได้ `401` เพราะ `ClockSkew = TimeSpan.Zero` ไม่เพิ่มเวลาผ่อนผัน

```powershell
(Invoke-WebRequest -Uri "$api/auth/me" -Headers $headers['emp001'] -SkipHttpErrorCheck).StatusCode
```

### 5.6 ใช้ไฟล์ HTTP ที่มีอยู่

[auth.http](http-files/auth.http) ใช้สมัครและ Login ส่วน [employees.http](http-files/employees.http) ใช้ตัวแปร `{{TOKEN}}` สำหรับทดสอบ CRUD ให้ใส่ค่าชั่วคราวในเครื่องแล้วคืนค่า placeholder ก่อน Commit

[test-case.http](http-files/test-case.http) ใช้ Named Request ใน VS Code REST Client ให้รัน Login ของแต่ละบัญชีก่อนคำขอที่ใช้ Token ของบัญชีนั้น เช่น `{{hr001Login.response.body.$.accessToken}}` ส่วน PUT และ DELETE ใช้ ID จากผลลัพธ์ของ `createEmployee` ให้รันคำขอสร้างพนักงานด้วย HR ก่อน

### 5.7 ผลตรวจ Build

`dotnet build --no-restore -o obj/verify-workshop21` ผ่านด้วย 0 warnings และ 0 errors โดยใช้โฟลเดอร์แยกเพื่อเลี่ยงไฟล์ `.exe` ที่กำลังใช้งานอยู่ โปรเจกต์ระบุ `Microsoft.Bcl.Cryptography 10.0.16` ในไฟล์ `.csproj` แล้ว ผล HTTP ด้านบนเป็นผลที่คาดจากโค้ด

## 6. ทบทวน

### 21.13 ตรวจโค้ดก่อนจบ

- [ ] สร้าง AppRoles และเพิ่ม Role ใน AppUser
- [ ] กำหนด EF Core Configuration และสร้าง Migration
- [ ] กำหนด Role เริ่มต้นใน RegisterAsync
- [ ] เพิ่ม Role Claim และ RoleClaimType
- [ ] สร้าง AppPermission และ RolePermission
- [ ] เพิ่ม Permission Claims เข้า JWT
- [ ] สร้าง Read, Create, Update และ Delete Policy
- [ ] สร้าง GetByIdAsync ใน AuthRepository
- [ ] สร้าง ActiveAccountRequirement และ ActiveAccountHandler
- [ ] ลงทะเบียน Handler ใน DI Container
- [ ] กำหนด Policy ให้ Employee CRUD ทุก Action
- [ ] ปรับ GET /api/auth/me ให้แสดง Role และ Permissions
- [ ] ทดสอบ API ด้วย Admin, HR และ Employee

ตรวจเพิ่มว่า Login เช็ก `!user.IsActive` ก่อนออก Token และ `Program.cs` ปฏิเสธ `ExpirationMinutes <= 0` ถ้าลองแก้ Role ให้เปรียบเทียบผลจาก Token เก่ากับ Token ใหม่ด้วย

### คำถามทบทวนจากบทเรียนเดิม

1. ทำไม Request ที่มี JWT ถูกต้องจึงยังสามารถได้รับ 403 Forbidden ได้?
2. Role กับ Permission แตกต่างกันอย่างไร?
3. ทำไมจึงไม่ควรให้ Client กำหนด Role เองผ่าน RegisterRequest?
4. RoleClaimType = "role" มีหน้าที่อะไร?
5. AddAuthorization() กับ UseAuthorization() แตกต่างกันอย่างไร?
6. หาก Policy มี Requirement สองตัว แต่ผ่านเพียงตัวเดียว จะเกิดอะไรขึ้น?
7. ทำไม ActiveAccountHandler ใน Workshop นี้จึงลงทะเบียนเป็น Scoped?
8. ทำไม HandleRequirementAsync() ถึงไม่คืนค่า bool?
9. หาก Admin ถูกเปลี่ยน Role เป็น Employee ในฐานข้อมูล แต่ JWT เดิมยังไม่หมดอายุและบัญชียัง Active อยู่ เขาจะยังลบข้อมูลได้หรือไม่ เพราะอะไร?
10. การซ่อนปุ่ม Delete ใน Frontend เพียงอย่างเดียวเพียงพอสำหรับการป้องกัน User ที่ไม่มีสิทธิ์หรือไม่?

### โจทย์เพิ่มเติม

1. ถ้า HR เรียก DELETE ด้วย Token ถูกต้อง ทำไมจึงได้ `403` แม้บัญชียัง Active?
2. ถ้าเปลี่ยน `RoleClaimType` แล้ว `User.IsInRole("HR")` อ่านบทบาทไม่ได้ Policy ที่ตรวจ `permission` จะได้รับผลอย่างไร?
3. ถ้า Handler เรียก `context.Succeed(requirement)` แล้ว แต่ผู้ใช้ขาดสิทธิ์ลบ จะเข้า Action ได้หรือไม่?
4. ถ้าต้องการให้บัญชีที่ถูกปิดอ่านข้อมูลไม่ได้ทันที ควรเพิ่มเงื่อนไขที่ Policy ใด?
5. ก่อนลบในข้อ 5.5 ลองใช้ HR แก้ข้อมูลพนักงานทดลองด้วย `PUT` แล้วส่งข้อมูลเดียวกันด้วย Employee เปรียบเทียบผล `200` กับ `403`

<details>
<summary>ตรวจคำตอบข้อ 1–4</summary>

1. HR ขาด `employees.delete` แม้เงื่อนไขบัญชีจะผ่าน
2. Policy ยังตรวจ Claim `permission` ได้ตามเดิม เพราะไม่ได้ใช้ `IsInRole`
3. เข้าไม่ได้ ทุกเงื่อนไขใน Policy ต้องผ่าน
4. เพิ่ม `ActiveAccountRequirement` ใน `EmployeesRead` เพื่อครอบคลุม GET ทั้งสามแบบ โดยแลกกับการอ่านฐานข้อมูลเพิ่มในแต่ละคำขอ

</details>

Workshop ถัดไปคือ **Workshop 22 — Global Exception Handling** ซึ่งต่อยอดจากการจัดการข้อผิดพลาดใน API

## อ่านเพิ่มเติม

- [ASP.NET Core — Policy-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/policies?view=aspnetcore-10.0)
- [ASP.NET Core — JWT bearer authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0)

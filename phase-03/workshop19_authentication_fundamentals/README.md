# Phase 3 — Workshop 19: Authentication Fundamentals

> สร้าง Register และ Login API ด้วย ASP.NET Core, EF Core และ `PasswordHasher<TUser>` โดยไม่เก็บ Password แบบ Plain Text

## สถานะปัจจุบัน

| รายการ | สถานะ |
|---|---|
| Register API | ✅ พร้อมใช้งานในขอบเขต Workshop |
| Login API | ✅ พร้อมใช้งานในขอบเขต Workshop |
| Password Hash / Verify | ✅ ใช้ `IPasswordHasher<AppUser>` |
| Password Rehash | ✅ รองรับ `SuccessRehashNeeded` |
| Username Unique Index | ✅ มีใน Model และ Migration |
| Source Compile | ✅ `0 Warning(s), 0 Error(s)` |
| JWT / Cookie / Session | ⏳ ยังไม่มี — Workshop 20 |

> [!NOTE]
> การตรวจ source ใช้ `dotnet build --no-restore -t:Compile` และผ่านเรียบร้อย ส่วน full build ไม่สามารถเขียนทับ `.exe` ได้ในขณะตรวจเพราะ Application กำลังรันอยู่ หากพบ `MSB3021` หรือ `MSB3027` ให้หยุด `dotnet run` ก่อน build ใหม่

## สารบัญ

- [เป้าหมายของ Workshop](#เป้าหมายของ-workshop)
- [ขอบเขตของ Workshop](#ขอบเขตของ-workshop)
- [Authentication กับ Authorization](#authentication-กับ-authorization)
- [ภาพรวม Architecture](#ภาพรวม-architecture)
- [โครงสร้างโปรเจกต์](#โครงสร้างโปรเจกต์)
- [API Contract](#api-contract)
- [AppUser Entity และ Migration](#appuser-entity-และ-migration)
- [Password Hashing](#password-hashing)
- [Register Flow](#register-flow)
- [Login Flow](#login-flow)
- [Password Rehashing](#password-rehashing)
- [Service Result และ HTTP Response](#service-result-และ-http-response)
- [Dependency Injection](#dependency-injection)
- [Unique Index และ Race Condition](#unique-index-และ-race-condition)
- [การรันและทดสอบ](#การรันและทดสอบ)
- [Security Checklist](#security-checklist)
- [ข้อจำกัดของ Workshop](#ข้อจำกัดของ-workshop)
- [สรุปและคำถามทบทวน](#สรุปและคำถามทบทวน)

---

## เป้าหมายของ Workshop

หลังจบ Workshop นี้ เราควรสามารถ:

- อธิบาย Authentication และ Authorization แยกจากกันได้
- อธิบายว่าทำไม Password ห้ามเก็บเป็น Plain Text
- สร้าง Password Hash ด้วย `IPasswordHasher<TUser>`
- Verify Password โดยไม่ถอด Hash กลับเป็น Password
- จัดการ `SuccessRehashNeeded`
- สร้าง `AppUser` Entity และตาราง `AppUsers`
- บังคับ Username ไม่ให้ซ้ำด้วย Unique Index
- สร้าง Register และ Login Endpoint
- แยก Controller, Service, Repository และ Data Layer
- ส่ง HTTP status ที่เหมาะสมโดยไม่เปิดเผยข้อมูลเกินจำเป็น

---

## ขอบเขตของ Workshop

Workshop 19 ตรวจสอบ Username และ Password เท่านั้น

### สิ่งที่มีแล้ว

- Register User
- Hash Password ก่อนบันทึก
- Login และ Verify Password
- Reject User ที่ไม่มีอยู่, Password ผิด หรือ Account inactive
- Rehash Password เมื่อ Library แนะนำ

### สิ่งที่ยังไม่มี

- JWT Access Token
- Cookie Authentication
- Session
- Authentication middleware
- `[Authorize]`
- Role และ Permission

```text
Workshop 19
Username + Password
        ↓
ตรวจสอบ Credentials
        ↓
200 OK

ยังไม่มีหลักฐานสำหรับ Request ถัดไป
        ↓
Workshop 20: JWT
```

> Login ได้ `200 OK` ใน Workshop นี้หมายถึง Credentials ถูกต้องเท่านั้น Server ยังไม่รู้ว่า Request ถัดไปมาจาก User คนเดิม เพราะ Client ยังไม่มี Token หรือ Cookie ส่งกลับมา

---

## Authentication กับ Authorization

| แนวคิด | คำถาม | ตัวอย่าง |
|---|---|---|
| Authentication | คุณคือใคร? | Username/Password ถูกต้องหรือไม่ |
| Authorization | คุณทำสิ่งนี้ได้หรือไม่? | User มีสิทธิ์ลบ Employee หรือไม่ |

```mermaid
flowchart LR
    Credentials[Username + Password]
    Authentication[Authentication<br/>ตรวจสอบตัวตน]
    Identity[Known User]
    Authorization[Authorization<br/>ตรวจสอบสิทธิ์]
    Resource[Protected Resource]

    Credentials --> Authentication --> Identity --> Authorization --> Resource

    classDef authn fill:#dbeafe,stroke:#2563eb,color:#172554
    classDef authz fill:#dcfce7,stroke:#16a34a,color:#052e16
    class Credentials,Authentication,Identity authn
    class Authorization,Resource authz
```

Workshop 19 เรียนเฉพาะ Authentication ส่วน Authorization จะอยู่ใน Workshop 21

[อ่าน Authentication overview — Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/?view=aspnetcore-10.0)

---

## ภาพรวม Architecture

```mermaid
flowchart LR
    Client[Client]
    Controller[AuthController]
    Service[IAuthService<br/>AuthService]
    Hasher[IPasswordHasher AppUser]
    Repository[IUserRepository<br/>UserRepository]
    Context[AppDbContext]
    Database[(SQL Server<br/>AppUsers)]
    Response[AuthResponse]

    Client -->|Register / Login JSON| Controller
    Controller --> Service
    Service --> Hasher
    Service --> Repository --> Context --> Database
    Database --> Context --> Repository --> Service
    Service --> Response --> Controller -->|HTTP Response| Client

    classDef http fill:#dbeafe,stroke:#2563eb,color:#172554
    classDef business fill:#dcfce7,stroke:#16a34a,color:#052e16
    classDef data fill:#fef3c7,stroke:#d97706,color:#451a03
    class Client,Controller,Response http
    class Service,Hasher business
    class Repository,Context,Database data
```

### หน้าที่ของแต่ละส่วน

| Layer | รับผิดชอบ | ไม่ควรรับผิดชอบ |
|---|---|---|
| Controller | HTTP Request, status code และ response | Hash Password หรือ Query EF Core |
| AuthService | Register/Login flow และ Password Hash/Verify | `Ok()`, `Unauthorized()` หรือ SQL |
| UserRepository | Query และบันทึก User ผ่าน EF Core | HTTP status หรือ Password policy |
| PasswordHasher | สร้างและตรวจ Password Hash | Query Database |
| AppDbContext | Mapping, Change Tracking และ Save Changes | Login decision |

---

## โครงสร้างโปรเจกต์

```text
workshop19_authentication_fundamentals/
│
├── Controllers/
│   ├── AuthController.cs
│   └── EmployeesController.cs
├── Data/
│   └── AppDbContext.cs
├── Dtos/
│   └── Auth/
│       ├── RegisterAuthRequest.cs
│       ├── LoginRequest.cs
│       └── AuthResponse.cs
├── Models/
│   ├── AppUser.cs
│   └── Employee.cs
├── Repositories/
│   ├── IUserRepository.cs
│   └── UserRepository.cs
├── Services/
│   ├── Results/
│   │   └── LoginAuthResult.cs
│   ├── IAuthService.cs
│   └── AuthService.cs
├── Migrations/
│   └── 20261210090905_AddAppUser.cs
└── Program.cs
```

Workshop นี้ต่อยอดจาก Workshop 18 โดยเก็บ Employee CRUD เดิมไว้และเพิ่ม Authentication เข้าใน architecture เดิม

---

## API Contract

Controller ใช้ route:

```csharp
[Route("api/[controller]/[action]")]
public class AuthController : ControllerBase
```

จึงได้ Endpoint:

| Method | Endpoint | Success | Failure |
|---|---|---|---|
| `POST` | `/api/auth/register` | `201 Created` | `400 Validation`, `409 Conflict` |
| `POST` | `/api/auth/login` | `200 OK` | `400 Validation`, `401 Unauthorized` |

### Register Request

```json
{
  "username": "employee01",
  "password": "ExamplePassword123!"
}
```

Validation ปัจจุบัน:

| Field | Rules |
|---|---|
| `username` | Required, 3–100 ตัวอักษร |
| `password` | Required, 12–128 ตัวอักษร |

### Login Request

```json
{
  "username": "employee01",
  "password": "ExamplePassword123!"
}
```

### Success Response

```json
{
  "userId": 1,
  "username": "employee01",
  "message": "Login success"
}
```

Response ไม่ส่ง `PasswordHash` กลับไปยัง Client

---

## AppUser Entity และ Migration

### Entity

```csharp
public class AppUser
{
    public int Id { get; set; }

    public string Username { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
```

สังเกตว่า Entity มี `PasswordHash` แต่ไม่มี `Password` เพราะ Password จริงไม่ควรถูกเก็บใน Database

### DbContext

```csharp
public DbSet<AppUser> AppUsers => Set<AppUser>();

protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<AppUser>()
        .HasIndex(u => u.Username)
        .IsUnique();
}
```

Migration สร้าง:

- Table `AppUsers`
- Primary Key `Id`
- Columns `Username`, `PasswordHash`, `IsActive`, `CreatedAt`
- Unique Index `IX_AppUsers_Username`

[อ่าน Indexes in EF Core — Microsoft Learn](https://learn.microsoft.com/en-us/ef/core/modeling/indexes)

---

## Password Hashing

### ทำไมเก็บ Plain Text ไม่ได้?

ถ้าฐานข้อมูลเก็บข้อมูลแบบนี้:

| Username | Password |
|---|---|
| employee01 | ExamplePassword123! |

ผู้ที่เข้าถึง Database ได้จะเห็น Password ทันที และ User อาจใช้ Password เดียวกันกับระบบอื่น

ระบบนี้จึงเก็บเฉพาะ:

```text
Password
   ↓ PasswordHasher
Password Hash
   ↓
Database
```

### Hashing กับ Encryption

| Hashing | Encryption |
|---|---|
| ออกแบบให้ย้อนกลับเป็นค่าเดิมไม่ได้ในทางปฏิบัติ | ถอดกลับได้เมื่อมี Key |
| ใช้ตรวจ Password | ใช้กับข้อมูลที่ต้องอ่านกลับ |
| ไม่มี Decryption Key | ต้องป้องกัน Encryption Key |

Password ต้องใช้ Password Hasher ที่ออกแบบมาสำหรับงานนี้ ไม่ควรใช้ SHA-256 ตรง ๆ หรือสร้าง algorithm เอง

### IPasswordHasher

```csharp
string passwordHash =
    _passwordHasher.HashPassword(user, password);

PasswordVerificationResult result =
    _passwordHasher.VerifyHashedPassword(
        user,
        storedHash,
        providedPassword);
```

`PasswordHasher<TUser>` จัดการรายละเอียดของ Password Hash format และ Salt ให้ เราจึงไม่ต้องสร้าง Salt หรือเปรียบเทียบ Hash เอง

```mermaid
flowchart TB
    P1[Password เดียวกัน]
    SaltA[Random Salt A]
    SaltB[Random Salt B]
    HashA[Password Hash A]
    HashB[Password Hash B]

    P1 --> SaltA --> HashA
    P1 --> SaltB --> HashB
    HashA -. อาจไม่เท่ากัน .-> HashB
```

Password เดียวกันสามารถให้ Hash ต่างกันได้ จึงห้าม Login ด้วยวิธีนี้:

```csharp
// ไม่ควรทำ
HashPassword(inputPassword) == storedHash
```

ต้องเรียก `VerifyHashedPassword()` ซึ่งคืน `PasswordVerificationResult`

| Result | ความหมาย |
|---|---|
| `Failed` | Password ไม่ถูกต้อง |
| `Success` | Password ถูกต้อง |
| `SuccessRehashNeeded` | ถูกต้อง แต่ควรสร้าง Hash ใหม่ |

อ่านเพิ่มเติม:

- [PasswordHasher&lt;TUser&gt; — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.identity.passwordhasher-1?view=aspnetcore-10.0)
- [VerifyHashedPassword — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.identity.passwordhasher-1.verifyhashedpassword?view=aspnetcore-10.0)

---

## Register Flow

### Service Logic

```csharp
public async Task<AuthResponse?> RegisterAsync(
    RegisterAuthRequest request)
{
    AppUser? existingUser =
        await _userRepository.GetByUsernameAsync(request.Username);

    if (existingUser is not null)
    {
        return null;
    }

    AppUser newUser = new()
    {
        Username = request.Username
    };

    newUser.PasswordHash = _passwordHasher.HashPassword(
        newUser,
        request.Password);

    _userRepository.Add(newUser);
    await _userRepository.SaveChangesAsync();

    return new AuthResponse
    {
        UserId = newUser.Id,
        Username = newUser.Username,
        Message = "New user created"
    };
}
```

### Register Sequence

```mermaid
sequenceDiagram
    autonumber
    actor Client
    participant Controller as AuthController
    participant Service as AuthService
    participant Repository as UserRepository
    participant Hasher as PasswordHasher
    participant DB as SQL Server

    Client->>Controller: POST /api/auth/register
    Controller->>Service: RegisterAsync(request)
    Service->>Repository: GetByUsernameAsync(username)
    Repository->>DB: SELECT AppUser
    DB-->>Repository: User / null

    alt Username มีอยู่แล้ว
        Service-->>Controller: null
        Controller-->>Client: 409 Conflict
    else Username ยังไม่มี
        Service->>Hasher: HashPassword(user, password)
        Hasher-->>Service: PasswordHash
        Service->>Repository: Add(user)
        Service->>Repository: SaveChangesAsync()
        Repository->>DB: INSERT AppUser
        Service-->>Controller: AuthResponse
        Controller-->>Client: 201 Created
    end
```

---

## Login Flow

### Service Logic

```csharp
public async Task<LoginAuthResult> LoginAsync(
    LoginRequest request)
{
    AppUser? user =
        await _userRepository.GetByUsernameAsync(request.Username);

    if (user is null || !user.IsActive)
    {
        return new LoginAuthResult
        {
            Status = LoginAuthStatus.UserNotFound
        };
    }

    PasswordVerificationResult result =
        _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.Password);

    if (result == PasswordVerificationResult.Failed)
    {
        return new LoginAuthResult
        {
            Status = LoginAuthStatus.InvalidCredential
        };
    }

    // Rehash เมื่อจำเป็น

    return new LoginAuthResult
    {
        Status = LoginAuthStatus.Success,
        AuthResponse = new AuthResponse
        {
            UserId = user.Id,
            Username = user.Username,
            Message = "Login success"
        }
    };
}
```

### Login Sequence

```mermaid
sequenceDiagram
    autonumber
    actor Client
    participant Controller as AuthController
    participant Service as AuthService
    participant Repository as UserRepository
    participant Hasher as PasswordHasher
    participant DB as SQL Server

    Client->>Controller: POST /api/auth/login
    Controller->>Service: LoginAsync(request)
    Service->>Repository: GetByUsernameAsync(username)
    Repository->>DB: SELECT AppUser
    DB-->>Service: User / null

    alt ไม่พบ User หรือ IsActive = false
        Service-->>Controller: UserNotFound
        Controller-->>Client: 401 Unauthorized
    else พบ Active User
        Service->>Hasher: VerifyHashedPassword(...)
        Hasher-->>Service: Verification Result

        alt Password ผิด
            Service-->>Controller: InvalidCredential
            Controller-->>Client: 401 Unauthorized
        else Password ถูกต้อง
            Service-->>Controller: Success + AuthResponse
            Controller-->>Client: 200 OK
        end
    end
```

Controller คืน `401` เหมือนกันทั้ง “Username ไม่มี” และ “Password ผิด” เพื่อไม่ช่วยให้ผู้โจมตีเดาได้ว่า Username ใดมีอยู่จริง

---

## Password Rehashing

เมื่อ `VerifyHashedPassword()` คืน `SuccessRehashNeeded` หมายถึง Password ถูกต้อง แต่ Hash ควรถูกสร้างใหม่ตาม configuration ปัจจุบัน

```csharp
if (result == PasswordVerificationResult.SuccessRehashNeeded)
{
    string newPasswordHash =
        _passwordHasher.HashPassword(user, request.Password);

    user.PasswordHash = newPasswordHash;

    await _userRepository.SaveChangesAsync();
}
```

### ทำไมไม่ต้องเรียก Update(user)?

Repository query User แบบ tracking:

```csharp
await _db.AppUsers
    .FirstOrDefaultAsync(u => u.Username == username);
```

จึงเกิด flow:

```mermaid
stateDiagram-v2
    [*] --> Unchanged: Query AppUser
    Unchanged --> Modified: เปลี่ยน PasswordHash
    Modified --> DatabaseUpdate: SaveChangesAsync
    DatabaseUpdate --> Unchanged: UPDATE สำเร็จ
```

`AppDbContext` instance เดิม track User อยู่ เมื่อเปลี่ยน `PasswordHash` และเรียก `SaveChangesAsync()` EF Core จะตรวจพบการเปลี่ยนแปลงเอง

---

## Service Result และ HTTP Response

Service ไม่ควรคืน `Ok()` หรือ `Unauthorized()` เพราะสิ่งเหล่านี้เป็น HTTP concern

### LoginAuthResult

```csharp
public enum LoginAuthStatus
{
    Success = 1,
    InvalidCredential,
    UserNotFound
}

public class LoginAuthResult
{
    public LoginAuthStatus Status { get; set; }

    public AuthResponse? AuthResponse { get; set; }
}
```

Controller map Application Result เป็น HTTP:

```csharp
LoginAuthResult result =
    await _authService.LoginAsync(request);

if (result.Status != LoginAuthStatus.Success)
{
    return Unauthorized();
}

return Ok(result.AuthResponse);
```

| Service Result | Controller Response |
|---|---|
| `Success` | `200 OK` |
| `InvalidCredential` | `401 Unauthorized` |
| `UserNotFound` | `401 Unauthorized` |

Register ปัจจุบันใช้ `null` แทน Username ซ้ำ ซึ่งเพียงพอสำหรับ Workshop แต่ถ้ามี failure cases เพิ่มขึ้น ควรเปลี่ยนเป็น Result Object เช่นเดียวกับ Login

---

## Dependency Injection

ไฟล์ `Program.cs`:

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

builder.Services.AddScoped<
    IPasswordHasher<AppUser>,
    PasswordHasher<AppUser>>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
```

Dependency graph ภายใน Request scope:

```mermaid
flowchart TD
    Controller[AuthController]
    IService[IAuthService]
    Service[AuthService]
    IRepository[IUserRepository]
    Repository[UserRepository]
    Hasher[IPasswordHasher AppUser]
    Context[AppDbContext]

    Controller --> IService
    IService -. resolves .-> Service
    Service --> IRepository
    IRepository -. resolves .-> Repository
    Service --> Hasher
    Repository --> Context
```

DI Container สร้างและส่ง dependencies ให้ผ่าน Constructor เราจึงไม่ต้องเขียน `new UserRepository(...)` หรือ `new PasswordHasher<AppUser>()` ภายใน Service

---

## Unique Index และ Race Condition

Service ตรวจ Username ซ้ำก่อน Insert:

```csharp
AppUser? existing =
    await _userRepository.GetByUsernameAsync(username);
```

แต่การตรวจใน Service อย่างเดียวไม่พอเมื่อมีสอง Request พร้อมกัน:

```text
Request A: ตรวจ → ยังไม่มี ─┐
                            ├→ พยายาม INSERT Username เดียวกัน
Request B: ตรวจ → ยังไม่มี ─┘
```

Unique Index จึงเป็นด่านสุดท้ายที่ Database:

```csharp
modelBuilder.Entity<AppUser>()
    .HasIndex(u => u.Username)
    .IsUnique();
```

```text
Service Check
→ ให้ feedback เร็วและอ่านง่าย

Database Unique Index
→ รับประกัน Data Integrity เมื่อมี concurrent requests
```

### Production Gap

แม้มี Unique Index แล้ว `RegisterAsync()` ปัจจุบันยังไม่ได้ catch `DbUpdateException` จากกรณีที่ Request แข่งกันและ Database ปฏิเสธ Insert รายการหนึ่ง ระบบ Production ควรแปลง constraint violation ที่รู้จักเป็น `409 Conflict` โดยไม่กลืน Database error อื่นทั้งหมด

อีกเรื่องหนึ่งคือความไวต่อตัวพิมพ์ใหญ่/เล็กของ Username ขึ้นกับ SQL Server collation และ normalization policy ควรกำหนด policy ให้ชัดก่อนใช้จริง

---

## การรันและทดสอบ

### 1. Restore และ Compile

```powershell
cd phase-03\workshop19_authentication_fundamentals
dotnet restore
dotnet build
```

ถ้า Application กำลังรันอยู่และ build แจ้งว่า `.exe` ถูกใช้งาน:

```text
MSB3021 / MSB3027
The process cannot access the file because it is being used by another process
```

ให้หยุด `dotnet run` ด้วย `Ctrl+C` แล้ว build ใหม่ หรือใช้คำสั่งนี้เพื่อตรวจ compile อย่างเดียว:

```powershell
dotnet build --no-restore -t:Compile
```

### 2. Apply Migration

```powershell
dotnet ef database update
```

ตรวจใน Database ว่ามี:

- Table `AppUsers`
- Unique Index `IX_AppUsers_Username`

### 3. Run

```powershell
dotnet run
```

### 4. Test Cases

ไฟล์ `workshop19_authentication_fundamentals.http` มีตัวอย่าง Request สำหรับทดสอบ

| Case | Expected Result |
|---|---|
| Register สำเร็จ | `201 Created` |
| Register Username ซ้ำ | `409 Conflict` |
| Register Username สั้นเกินไป | `400 Bad Request` |
| Register Password สั้นเกินไป | `400 Bad Request` |
| Login สำเร็จ | `200 OK` |
| Login Password ผิด | `401 Unauthorized` |
| Login Username ไม่มี | `401 Unauthorized` |
| Login User inactive | `401 Unauthorized` |
| Login ไม่ส่ง Password | `400 Bad Request` |

> ใช้ Password สำหรับข้อมูลทดลองเท่านั้น อย่าใส่ Password จริงลงไฟล์ `.http` ที่ commit เข้า Git

---

## Security Checklist

- [x] Database ไม่เก็บ Plain-text Password
- [x] API Response ไม่คืน `PasswordHash`
- [x] Login ใช้ `VerifyHashedPassword()`
- [x] รองรับ `SuccessRehashNeeded`
- [x] Username มี Unique Index
- [x] Inactive User Login ไม่ได้
- [x] Username ไม่มีและ Password ผิดตอบ `401` เหมือนกัน
- [x] DTO มี Validation ขั้นพื้นฐาน
- [ ] จัดการ concurrent unique constraint violation เป็น `409`
- [ ] Normalize Username ตาม policy ที่กำหนด
- [ ] จำกัด Register Endpoint ตาม Environment/Permission
- [ ] Rate limit Register และ Login
- [ ] เพิ่ม JWT Authentication ใน Workshop 20
- [ ] เพิ่ม Authorization ใน Workshop 21
- [ ] ไม่ Log Password, PasswordHash หรือ Token

---

## ข้อจำกัดของ Workshop

### Register Endpoint ยังเปิดอยู่

`POST /api/auth/register` ยังไม่ถูกป้องกัน ในระบบภายในองค์กรไม่ควรเปิดให้สมัครบัญชีอิสระโดยไม่มี business rule หรือสิทธิ์ Admin

### Login ยังไม่สร้าง Authentication State

`200 OK` ไม่ได้ทำให้ Browser หรือ API Client authenticated Request ถัดไปยังไม่มีข้อมูลระบุตัว User

### ยังไม่มี Rate Limiting

Login Endpoint ยังไม่มีการจำกัดจำนวนครั้ง จึงยังไม่ป้องกัน brute-force attempts

### ยังไม่มี Lockout หรือ Audit

ยังไม่เก็บ failed login count, lockout time หรือ authentication audit log

### Workshop นี้ไม่ใช่ ASP.NET Core Identity เต็มระบบ

เราใช้เฉพาะ `PasswordHasher<AppUser>` เพื่อเรียน flow ของ Authentication ระบบจริงที่ต้องการ account management ครบ เช่น password reset, email confirmation, lockout และ security stamp ควรประเมินการใช้ ASP.NET Core Identity

---

## สรุปและคำถามทบทวน

### Mental Model

```text
REGISTER
Request DTO
    ↓ Validate
Check Username
    ↓
Hash Password
    ↓
Save PasswordHash
    ↓
201 Created

LOGIN
Request DTO
    ↓ Validate
Find Active User
    ↓
Verify Password Hash
    ↓
Success / Failure
    ↓
200 OK / 401 Unauthorized
```

### Checklist การเรียนรู้

- [ ] อธิบาย Authentication และ Authorization ต่างกันได้
- [ ] อธิบาย Hashing และ Encryption ต่างกันได้
- [ ] อธิบายว่าทำไม Hash ใหม่แล้วเปรียบเทียบด้วย `==` ไม่ได้
- [ ] อธิบาย `SuccessRehashNeeded` ได้
- [ ] อธิบายว่าทำไม Rehash ไม่ต้องเรียก `Update(user)` ได้
- [ ] อธิบายว่าทำไม Service check และ Unique Index ต้องมีทั้งคู่
- [ ] อธิบายว่าทำไม Login failure หลายแบบตอบ `401` เหมือนกัน
- [ ] อธิบายว่าทำไม Login สำเร็จแล้วยังไม่ authenticated ใน Request ถัดไป

### คำถามทบทวน

1. ทำไม Password Hash จึงไม่ใช่ Encryption?
2. ทำไม Password เดียวกันอาจได้ Hash ต่างกัน?
3. `VerifyHashedPassword()` ดีกว่าการ Hash input ใหม่แล้วใช้ `==` อย่างไร?
4. `SuccessRehashNeeded` หมายความว่าอย่างไร?
5. ทำไม Login Username ไม่มีและ Password ผิดจึงควรตอบข้อความเหมือนกัน?
6. Unique Index ป้องกันปัญหาที่ Service duplicate check ป้องกันไม่ได้อย่างไร?
7. ทำไมการเปลี่ยน `user.PasswordHash` แล้ว `SaveChangesAsync()` จึงสร้าง SQL UPDATE ได้?
8. `201`, `400`, `401` และ `409` ใช้ในกรณีใด?
9. หลัง Login สำเร็จ Request ถัดไป Server รู้จัก User หรือไม่ เพราะอะไร?
10. Workshop 20 ต้องเพิ่มอะไรเพื่อให้ Request ถัดไประบุตัว User ได้?

---

## Workshop ถัดไป

Workshop 20 — JWT Authentication จะต่อยอด Login flow ให้สร้าง Access Token:

```text
Login Credentials
    ↓
Verify Password
    ↓
Create Claims
    ↓
Sign JWT
    ↓
Return Access Token
    ↓
Authorization: Bearer <token>
    ↓
Authentication Middleware
    ↓
HttpContext.User
```

หัวข้อถัดไป:

- Stateful เทียบกับ Stateless Authentication
- JWT Header, Payload และ Signature
- Claims และ `ClaimsPrincipal`
- Signing Key และ Expiration
- `AddAuthentication()` และ `AddJwtBearer()`
- `UseAuthentication()`
- Bearer Token
- ป้องกัน Endpoint ด้วย `[Authorize]`

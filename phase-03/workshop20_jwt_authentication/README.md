# Phase 3 — Workshop 20: JWT Authentication

ต่อยอดจาก Workshop 19 เพื่อให้ API สามารถระบุตัวตนของผู้ใช้ใน Request ถัดไปได้ด้วย **JWT Access Token**

> Workshop นี้เน้นทำความเข้าใจกลไก JWT แบบลงมือสร้างเองในระบบปิดเพื่อการเรียนรู้ ยังไม่ใช่รูปแบบ Authentication ที่แนะนำสำหรับ Production ดูรายละเอียดในหัวข้อ [ขอบเขตและข้อจำกัด](#16-ขอบเขตและข้อจำกัดของ-workshop)

## สถานะของโปรเจกต์

| รายการ | สถานะ |
|---|---|
| Register และ Password Hashing | ✅ มีแล้วจาก Workshop 19 |
| Login และสร้าง Access Token | ✅ มีแล้ว |
| ตรวจ Signature, Issuer, Audience และ Expiration | ✅ มีแล้ว |
| Protected endpoint: `GET /api/auth/me` | ✅ มีแล้ว |
| อ่าน `sub` และ `name` จาก Claims | ✅ มีแล้ว |
| JWT Signing Key ใน User Secrets | ✅ ตรวจพบ Key โดยไม่แสดงค่า |
| Build | ✅ สำเร็จ — `0 warnings / 0 errors` |
| Package vulnerability warning | ✅ แก้แล้วด้วย `Microsoft.Bcl.Cryptography 10.0.16` |
| ป้องกัน Employee CRUD | ⏳ ยังไม่ทำใน Workshop นี้ |
| Role และ Permission | ⏳ Workshop 21 |

ผลการตรวจล่าสุด:

```text
Build succeeded.
0 Warning(s)
0 Error(s)
```

ก่อนแก้ไข Package ต้นทางดึง `Microsoft.Bcl.Cryptography 10.0.2` เข้ามาแบบ Transitive dependency ปัจจุบัน Pin รุ่นที่แก้ช่องโหว่แล้วเป็น `10.0.16` และตรวจด้วย Build ว่า `NU1903` หายแล้ว ดูรายละเอียดในหัวข้อ [Package warning มาจากไหน](#19-package-warning-มาจากไหน)

---

## สารบัญ

1. [เป้าหมายของ Workshop](#1-เป้าหมายของ-workshop)
2. [ปัญหาที่ JWT เข้ามาแก้](#2-ปัญหาที่-jwt-เข้ามาแก้)
3. [JWT คืออะไร](#3-jwt-คืออะไร)
4. [ภาพรวมการทำงาน](#4-ภาพรวมการทำงาน)
5. [โครงสร้างโปรเจกต์](#5-โครงสร้างโปรเจกต์)
6. [จุดตรวจสอบก่อนทดสอบ](#6-จุดตรวจสอบก่อนทดสอบ)
7. [JWT Configuration และ Secret](#7-jwt-configuration-และ-secret)
8. [การสร้าง Access Token](#8-การสร้าง-access-token)
9. [การนำ Token ไปใช้ตอน Login](#9-การนำ-token-ไปใช้ตอน-login)
10. [การตรวจสอบ Token ใน Program.cs](#10-การตรวจสอบ-token-ใน-programcs)
11. [Authentication Middleware และ Authorize](#11-authentication-middleware-และ-authorize)
12. [ClaimsIdentity และ ClaimsPrincipal](#12-claimsidentity-และ-claimsprincipal)
13. [DI และ Service Lifetime](#13-di-และ-service-lifetime)
14. [วิธีรันและทดสอบ](#14-วิธีรันและทดสอบ)
15. [401 กับ 403 ต่างกันอย่างไร](#15-401-กับ-403-ต่างกันอย่างไร)
16. [ขอบเขตและข้อจำกัด](#16-ขอบเขตและข้อจำกัดของ-workshop)
17. [Security Checklist](#17-security-checklist)
18. [คำถามทบทวน](#18-คำถามทบทวน)
19. [Package warning มาจากไหน](#19-package-warning-มาจากไหน)

---

## 1. เป้าหมายของ Workshop

เมื่อจบ Workshop นี้ควรอธิบายได้ว่า:

- ทำไม Login สำเร็จเพียงอย่างเดียวยังไม่ทำให้ Request ถัดไปมีตัวตน
- JWT ประกอบด้วย Header, Payload และ Signature อย่างไร
- Claim คืออะไร และ `sub`, `name`, `jti`, `iss`, `aud`, `exp` ใช้ทำอะไร
- Server สร้างและตรวจสอบ Signature ด้วย Signing Key อย่างไร
- `AddAuthentication()`, `AddJwtBearer()`, `UseAuthentication()` และ `[Authorize]` ทำงานร่วมกันอย่างไร
- เพราะเหตุใด Token ที่ถูกแก้ไขหรือหมดอายุจึงถูกปฏิเสธ
- อ่าน User ID และ Username จาก `HttpContext.User` ได้อย่างไร

สิ่งที่เพิ่มจาก Workshop 19 คือ:

```text
Workshop 19
Username + Password → ตรวจ Credentials → Login สำเร็จ

Workshop 20
Username + Password → ตรวจ Credentials → สร้าง Access Token
Access Token → แนบไปกับ Request ถัดไป → Server ตรวจและสร้าง User Principal
```

---

## 2. ปัญหาที่ JWT เข้ามาแก้

HTTP เป็น Stateless Protocol แต่ละ Request ไม่ได้จดจำ Request ก่อนหน้าโดยอัตโนมัติ

สมมติ Client เรียก Login:

```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "236002",
  "password": "password123456789"
}
```

Server ตรวจ Password สำเร็จและตอบ `200 OK` แต่ Request ถัดไปนี้ไม่มีข้อมูลบอกตัวตน:

```http
GET /api/auth/me
```

JWT แก้ปัญหาด้วยการให้ Client ส่ง Access Token กลับมาทุกครั้ง:

```http
GET /api/auth/me
Authorization: Bearer <access-token>
```

คำว่า `Bearer` หมายถึงผู้ที่ถือ Token สามารถนำไปใช้ได้ จึงต้องป้องกันไม่ให้ Token รั่วไหล

### Stateful กับ Stateless Authentication

| รูปแบบ | Client ถืออะไร | Server ตรวจอย่างไร |
|---|---|---|
| Session | Session ID | ใช้ ID ค้นหา Session ที่ Server เก็บไว้ |
| JWT | Signed Access Token | ตรวจ Signature และเงื่อนไขภายใน Token |

JWT แบบใน Workshop นี้ไม่ต้อง Query ตาราง Session ทุก Request แต่ไม่ได้แปลว่าห้าม Query Database หากระบบต้องตรวจสถานะบัญชีหรือสิทธิ์ล่าสุด

---

## 3. JWT คืออะไร

JWT ย่อมาจาก **JSON Web Token** Token ที่ใช้ใน Workshop มี 3 ส่วนคั่นด้วยจุด:

```text
xxxxx.yyyyy.zzzzz
  │     │     └── Signature
  │     └──────── Payload
  └────────────── Header
```

### 3.1 Header

บอกชนิดของ Token และ Algorithm ที่ใช้ลงลายเซ็น:

```json
{
  "alg": "HS256",
  "typ": "JWT"
}
```

โปรเจกต์นี้ใช้ `HS256` หรือ HMAC-SHA256 ซึ่งผู้สร้างและผู้ตรวจ Token ต้องใช้ Secret Key เดียวกัน

### 3.2 Payload

เก็บ Claims เกี่ยวกับตัวตนและเงื่อนไขของ Token:

```json
{
  "sub": "5",
  "name": "236002",
  "jti": "9296dfd3-bdd5-4204-8745-d5f2a54f7734",
  "iss": "WorkshopAuth",
  "aud": "WorkshopApi",
  "exp": 1797909618
}
```

| Claim | ความหมาย | มาจากไหนในโปรเจกต์ |
|---|---|---|
| `sub` | Subject หรือ User ID | `user.Id` |
| `name` | Username | `user.Username` |
| `jti` | ID เฉพาะของ Token แต่ละใบ | `Guid.NewGuid()` |
| `iss` | ผู้ออก Token | `Jwt:Issuer` |
| `aud` | API ที่ Token นี้ใช้ได้ | `Jwt:Audience` |
| `exp` | เวลาหมดอายุ | เวลาปัจจุบัน + `ExpirationMinutes` |

> Payload ถูก Encode ไม่ได้ถูก Encrypt ผู้ที่ถือ Token สามารถ Decode Header และ Payload ได้ ห้ามใส่ Password, Password Hash, Signing Key หรือข้อมูลลับลงใน Claims

### 3.3 Signature

Signature ทำให้ Server ตรวจได้ว่า Token ถูกสร้างด้วย Key ที่เชื่อถือได้และข้อมูลไม่ถูกแก้ไข

```mermaid
flowchart LR
    A[Header] --> D[HMAC-SHA256]
    B[Payload] --> D
    C[Secret Signing Key] --> D
    D --> E[Signature]
```

ถ้าแก้ `sub` จาก `5` เป็น `99` แต่ไม่มี Signing Key ก็สร้าง Signature ใหม่ที่ถูกต้องไม่ได้ Server จึงปฏิเสธ Token

Signature ให้ **Integrity และ Authenticity** แต่ไม่ได้ทำให้ Payload เป็นความลับ

---

## 4. ภาพรวมการทำงาน

### 4.1 Login และออก Token

```mermaid
sequenceDiagram
    autonumber
    participant C as Client
    participant AC as AuthController
    participant AS as AuthService
    participant AR as AuthRepository
    participant DB as SQL Server
    participant PH as PasswordHasher
    participant TS as JwtTokenService

    C->>AC: POST /api/auth/login
    AC->>AS: LoginAsync(request)
    AS->>AR: GetByUsernameAsync(username)
    AR->>DB: SELECT AppUser
    DB-->>AR: AppUser
    AR-->>AS: AppUser
    AS->>PH: VerifyHashedPassword(...)
    PH-->>AS: Success
    AS->>TS: CreateAccessToken(user)
    TS-->>AS: JWT string
    AS-->>AC: LoginAuthResult + LoginResponse
    AC-->>C: 200 OK + accessToken
```

### 4.2 ใช้ Token เรียก Protected Endpoint

```mermaid
sequenceDiagram
    autonumber
    participant C as Client
    participant A as Authentication Middleware
    participant Z as Authorization Middleware
    participant ME as AuthController.Me

    C->>A: GET /api/auth/me + Bearer Token
    A->>A: ตรวจ Signature / iss / aud / exp / alg
    A->>A: สร้าง ClaimsIdentity และ ClaimsPrincipal
    A->>Z: ส่ง HttpContext.User ต่อ
    Z->>Z: ตรวจ [Authorize]
    Z->>ME: อนุญาตให้เข้า Action
    ME-->>C: 200 OK + userId + username
```

ถ้า Token หาย หมดอายุ ผิด Issuer ผิด Audience หรือ Signature ไม่ถูกต้อง Request จะไม่เข้า `Me()` และได้รับ `401 Unauthorized`

---

## 5. โครงสร้างโปรเจกต์

```text
workshop20_jwt_authentication/
├── Controllers/
│   └── AuthController.cs          # Login และ Protected /me
├── Dtos/Auth/
│   ├── LoginRequest.cs
│   └── LoginResponse.cs           # เพิ่ม AccessToken
├── Models/
│   └── AppUser.cs
├── Options/
│   └── JwtSettings.cs             # รับค่า Jwt จาก Configuration
├── Repositories/
│   ├── IAuthRepository.cs
│   └── AuthRepository.cs
├── Services/
│   ├── AuthService.cs             # ตรวจ Credentials แล้วขอ Token
│   ├── ITokenService.cs
│   └── JwtTokenService.cs         # สร้าง JWT
├── Program.cs                     # DI + validation + middleware
├── appsettings.Development.json   # Issuer / Audience / Expiration
└── workshop20_jwt_authentication.http
```

ไม่มี Entity หรือตารางใหม่สำหรับ JWT จึงไม่ต้องสร้าง Migration ใหม่ Token ถูกสร้างเป็น String และส่งกลับ Client ไม่ได้บันทึกลง Database

---

## 6. จุดตรวจสอบก่อนทดสอบ

### 6.1 แก้แล้ว: ผู้ใช้ใหม่มีสถานะ Active

ก่อนแก้ไข `AppUser.cs` ไม่ได้กำหนดค่าเริ่มต้น:

```csharp
public bool IsActive { get; set; }
```

ค่าเริ่มต้นของ `bool` คือ `false` แต่ Login ปฏิเสธ User ที่ `IsActive == false` จึงทำให้ User ที่เพิ่ง Register อาจ Login ไม่ได้

ปัจจุบันแก้ไขแล้วเป็น:

```csharp
public bool IsActive { get; set; } = true;
```

ดังนั้น User ใหม่จะเปิดใช้งานโดยอัตโนมัติ ขณะที่เงื่อนไขป้องกันบัญชีที่ถูกปิดยังคงอยู่:

```csharp
if (user is null || !user.IsActive)
{
    // ปฏิเสธ Login
}
```

> ไม่ควรลบการตรวจ `!user.IsActive` เพราะจะทำให้บัญชีที่ถูกปิดใช้งานขอ Token ใหม่ได้

### 6.2 แก้แล้ว: ไฟล์ `.http` ใช้ Token ผ่านตัวแปร

ไฟล์ `workshop20_jwt_authentication.http` ไม่ฝัง Bearer Token จริง แต่เตรียมตัวแปรให้วาง Token ที่ได้จาก Login ชั่วคราว:

```http
@accessToken = paste-token-from-login-response-here

GET {{workshop20_jwt_authentication_HostAddress}}/api/auth/me
Authorization: Bearer {{accessToken}}
```

### 6.3 Employee CRUD ยังเป็น Public

ในโค้ดปัจจุบัน `[Authorize]` อยู่เฉพาะ `AuthController.Me()` ส่วน `EmployeesController` ยังไม่มี `[Authorize]`

| Endpoint | ต้องมี Token หรือไม่ |
|---|---:|
| `POST /api/auth/register` | ไม่ต้อง |
| `POST /api/auth/login` | ไม่ต้อง |
| `GET /api/auth/me` | ต้อง |
| `/api/employees/*` | ยังไม่ต้อง |

นี่เป็นขอบเขตของ Workshop 20 การกำหนดสิทธิ์ CRUD จะต่อยอดใน Workshop 21

### 6.4 ความสอดคล้องของ Unique Index

`AppDbContext` ปัจจุบันประกาศ Index แต่ไม่ได้ระบุ `.IsUnique()`:

```csharp
modelBuilder.Entity<AppUser>().HasIndex(u => u.Username);
```

ถ้าต้องการรักษากติกาจาก Workshop 19 ควรเป็น:

```csharp
modelBuilder.Entity<AppUser>()
    .HasIndex(u => u.Username)
    .IsUnique();
```

การตรวจ Username ซ้ำใน Service ช่วยเรื่อง UX แต่ Unique Constraint ใน Database เป็นด่านสุดท้ายสำหรับกรณี Request พร้อมกัน

---

## 7. JWT Configuration และ Secret

### 7.1 JwtSettings

```csharp
public class JwtSettings
{
    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public string Key { get; init; } = string.Empty;
    public int ExpirationMinutes { get; init; }
}
```

Strongly Typed Configuration ช่วยลดการเรียก Configuration ด้วย String ซ้ำหลายจุดและลดโอกาสสะกดชื่อ Key ผิด

### 7.2 ค่าที่เปิดเผยได้

`appsettings.Development.json` เก็บ:

```json
"Jwt": {
  "Issuer": "WorkshopAuth",
  "Audience": "WorkshopApi",
  "ExpirationMinutes": 15
}
```

| ค่า | หน้าที่ |
|---|---|
| `Issuer` | ระบุว่าใครเป็นผู้ออก Token |
| `Audience` | ระบุว่า Token ออกมาให้ API ใดใช้ |
| `ExpirationMinutes` | อายุของ Access Token |

### 7.3 Signing Key ต้องไม่อยู่ใน Git

`Jwt:Key` ถูกเก็บใน .NET User Secrets และตรวจพบว่าตั้งค่าไว้แล้ว โดยไม่ได้อ่านหรือแสดงค่าจริง

```powershell
dotnet user-secrets list
```

หากยังไม่มี Key ให้สร้าง Random Key ขนาด 32 Bytes แล้วบันทึกเป็น Base64:

```powershell
$jwtKeyBytes = New-Object byte[] 32
$randomGenerator = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$randomGenerator.GetBytes($jwtKeyBytes)
$randomGenerator.Dispose()

dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String($jwtKeyBytes))
```

User Secrets แยก Secret ออกจาก Project และ Git แต่ไม่ได้ Encrypt ข้อมูล จึงเหมาะสำหรับ Development เท่านั้น

### 7.4 Fail Fast ตอนเริ่มโปรแกรม

```csharp
var jwtSettings =
    builder.Configuration.GetRequiredSection("Jwt").Get<JwtSettings>()
    ?? throw new InvalidOperationException("JWT Configuration is missing");

var keyBytes = Convert.FromBase64String(jwtSettings.Key);

if (
    keyBytes.Length < 32
    || string.IsNullOrWhiteSpace(jwtSettings.Issuer)
    || string.IsNullOrWhiteSpace(jwtSettings.Audience)
    || jwtSettings.ExpirationMinutes <= 0
)
{
    throw new InvalidOperationException("Invalid JWT configuration");
}
```

ต้องตรวจ `keyBytes.Length` ไม่ใช่ `jwtSettings.Key.Length` เพราะ Base64 String กับจำนวน Bytes จริงเป็นคนละขนาด

ถ้า `Key` ไม่ใช่ Base64 ที่ถูกต้อง `Convert.FromBase64String()` จะโยน `FormatException` และโปรแกรมหยุดตั้งแต่ Startup

---

## 8. การสร้าง Access Token

### 8.1 แยก Interface

```csharp
public interface ITokenService
{
    string CreateAccessToken(AppUser user);
}
```

`AuthService` จึงรู้เพียงว่า “ขอ Access Token จาก User” โดยไม่ต้องรู้รายละเอียด JWT, Algorithm หรือ Library

### 8.2 สร้าง Claims

```csharp
var claims = new List<Claim>
{
    new Claim("sub", user.Id.ToString()),
    new Claim("name", user.Username),
    new Claim("jti", Guid.NewGuid().ToString())
};
```

- `Claim` รับค่าเป็น String จึงต้องใช้ `user.Id.ToString()`
- `sub` ใช้อ้างอิงเจ้าของ Token
- `name` ใช้เป็น `User.Identity.Name`
- `jti` ทำให้ Token แต่ละใบมี ID ไม่ซ้ำกัน

### 8.3 สร้าง Signing Credentials

```csharp
var key = new SymmetricSecurityKey(
    Convert.FromBase64String(_settings.Key)
);

var credentials = new SigningCredentials(
    key,
    SecurityAlgorithms.HmacSha256
);
```

`SymmetricSecurityKey` หมายถึงฝั่งออก Token และฝั่งตรวจ Token ใช้ Key เดียวกัน

### 8.4 สร้างและ Serialize Token

```csharp
var token = new JwtSecurityToken(
    issuer: _settings.Issuer,
    audience: _settings.Audience,
    claims: claims,
    expires: DateTime.UtcNow.AddMinutes(_settings.ExpirationMinutes),
    signingCredentials: credentials
);

return new JwtSecurityTokenHandler().WriteToken(token);
```

`WriteToken()` แปลง Object เป็น JWT String รูปแบบ `header.payload.signature` ที่ส่งผ่าน HTTP ได้ ใช้ `UtcNow` เพราะ Token อาจถูกสร้างและตรวจบน Server คนละ Time Zone

---

## 9. การนำ Token ไปใช้ตอน Login

`AuthService.LoginAsync()` ทำตามลำดับ:

1. ค้นหา User จาก Username
2. ปฏิเสธ User ที่ไม่มีหรือ `IsActive == false`
3. Verify Password Hash
4. Rehash Password เมื่อ Algorithm ต้องอัปเกรด
5. สร้าง Access Token หลัง Credentials ผ่านแล้วเท่านั้น

ส่วนที่เพิ่มคือ:

```csharp
var accessToken = _tokenService.CreateAccessToken(user);

return new LoginAuthResult
{
    Status = LoginAuthStatus.Success,
    User = new LoginResponse
    {
        UserId = user.Id,
        Username = user.Username,
        AccessToken = accessToken,
        Message = "Login successful"
    }
};
```

Response ตัวอย่าง:

```json
{
  "userId": 5,
  "username": "236002",
  "message": "Login successful",
  "accessToken": "eyJhbGciOiJIUzI1NiIs..."
}
```

Controller ตอบเหมือนกันทั้งกรณีไม่พบ User และ Password ผิด:

```csharp
if (result.Status != LoginAuthStatus.Success)
{
    return Unauthorized();
}
```

การไม่บอกว่า Username หรือ Password ผิดช่วยลดข้อมูลที่ผู้โจมตีใช้เดารายชื่อบัญชี

---

## 10. การตรวจสอบ Token ใน Program.cs

การสร้าง Token กับการตรวจ Token เป็นคนละหน้าที่:

```text
JwtTokenService.CreateAccessToken()  → ออก Token
AddJwtBearer(...)                    → ตรวจ Token ที่ Client ส่งกลับมา
```

### 10.1 Authentication Scheme

```csharp
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // validation configuration
    });
```

Bearer ถูกตั้งเป็น Default Scheme เมื่อ `[Authorize]` ต้องยืนยันตัวตน Framework จะใช้ JWT Bearer Handler

### 10.2 TokenValidationParameters

```csharp
options.MapInboundClaims = false;

options.TokenValidationParameters = new TokenValidationParameters
{
    ValidateIssuer = true,
    ValidIssuer = jwtSettings.Issuer,
    ValidateAudience = true,
    ValidAudience = jwtSettings.Audience,
    ValidateLifetime = true,
    ValidateIssuerSigningKey = true,
    IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
    ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
    NameClaimType = "name",
    ClockSkew = TimeSpan.Zero,
};
```

| Configuration | ป้องกันอะไร |
|---|---|
| `ValidateIssuer` | Token จากผู้ออกที่ไม่รู้จัก |
| `ValidateAudience` | Token ที่สร้างให้ระบบอื่น |
| `ValidateLifetime` | Token หมดอายุ |
| `ValidateIssuerSigningKey` | Token ปลอมหรือถูกแก้ไข |
| `ValidAlgorithms` | Token ที่ใช้ Algorithm อื่น |
| `NameClaimType = "name"` | บอกว่า Claim ใดเป็น `User.Identity.Name` |
| `ClockSkew = TimeSpan.Zero` | ไม่เพิ่มเวลาผ่อนผันหลัง `exp` |

`MapInboundClaims = false` ทำให้ชื่อ Claim คงเป็น `sub` และ `name` ไม่ถูกแปลงเป็น URI Claim Type ภายใน .NET

```mermaid
flowchart TD
    T[Bearer Token] --> S{Signature ถูกต้อง?}
    S -- ไม่ --> U[401 Unauthorized]
    S -- ใช่ --> I{Issuer ตรง?}
    I -- ไม่ --> U
    I -- ใช่ --> A{Audience ตรง?}
    A -- ไม่ --> U
    A -- ใช่ --> E{ยังไม่หมดอายุ?}
    E -- ไม่ --> U
    E -- ใช่ --> P[สร้าง ClaimsPrincipal]
```

---

## 11. Authentication Middleware และ Authorize

```csharp
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
```

ลำดับการทำงาน:

1. `UseAuthentication()` อ่าน Bearer Token ตรวจ Token และสร้าง `HttpContext.User`
2. `UseAuthorization()` ตรวจว่า User ผ่าน `[Authorize]` หรือ Policy หรือไม่
3. `MapControllers()` ส่ง Request ไปยัง Endpoint ที่อนุญาต

Protected endpoint:

```csharp
[Authorize]
[HttpGet]
public IActionResult Me()
{
    var userId = User.FindFirst("sub")?.Value;
    var username = User.Identity?.Name;

    return Ok(new { userId, username });
}
```

`[Authorize]` แบบพื้นฐานหมายถึง “ต้องผ่าน Authentication” ยังไม่ได้กำหนด Role หรือ Permission

---

## 12. ClaimsIdentity และ ClaimsPrincipal

หลัง Token ผ่านการตรวจ Framework จะสร้าง Object โดยมีโครงสร้างประมาณนี้:

```mermaid
flowchart TD
    H[HttpContext] --> U[User: ClaimsPrincipal]
    U --> I[Identity: ClaimsIdentity]
    I --> C1[Claim sub = 5]
    I --> C2[Claim name = 236002]
    I --> C3[Claim jti = unique-token-id]
```

- `ClaimsIdentity` แทนตัวตนหนึ่งชุดและเก็บ Claims
- `ClaimsPrincipal` ครอบหนึ่งหรือหลาย Identity และอยู่ที่ `HttpContext.User`
- `User.FindFirst("sub")?.Value` อ่าน User ID
- `User.Identity?.Name` อ่าน Claim ที่กำหนดด้วย `NameClaimType`

ถ้าไม่ตั้ง `NameClaimType = "name"` ให้ตรงกับ Claim ที่สร้างไว้ `User.Identity.Name` อาจเป็น `null` แม้ Authentication สำเร็จ

---

## 13. DI และ Service Lifetime

```csharp
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, JwtTokenService>();
builder.Services.AddSingleton(jwtSettings);
```

```mermaid
flowchart LR
    AC[AuthController] --> AS[IAuthService]
    AS --> AR[IAuthRepository]
    AS --> PH[IPasswordHasher]
    AS --> TS[ITokenService]
    AR --> DB[AppDbContext]
    TS --> JS[JwtSettings]
```

### Scoped

`AuthService`, `AuthRepository`, `JwtTokenService` และ `AppDbContext` ถูกสร้างหนึ่งชุดต่อ HTTP Request

`AuthService` กับ `AuthRepository` ควรเป็น Scoped เพราะ Repository ใช้ `AppDbContext` ซึ่งเป็น Scoped และมี Change Tracking ภายใน Request

`JwtTokenService` ไม่มี State และพึ่งเพียง `JwtSettings` จึงสามารถออกแบบเป็น Singleton ได้ แต่ Scoped ที่ใช้อยู่ทำงานถูกต้องและสอดคล้องกับ Auth flow

### Singleton

`jwtSettings` ถูกสร้างครั้งเดียวตอน Startup และใช้ร่วมกันตลอดอายุ Application เหมาะกับ Configuration ที่ไม่เปลี่ยนระหว่างรัน

Singleton ไม่ควรถือ Scoped Service เช่น `AppDbContext` เพราะ Scoped Service มีอายุสั้นกว่า

---

## 14. วิธีรันและทดสอบ

### 14.1 เข้าโฟลเดอร์และตรวจ Secret

```powershell
cd D:\skill\csharp\github\csharp-console-workshop\phase-03\workshop20_jwt_authentication
dotnet user-secrets list
```

ควรเห็นชื่อ `Jwt:Key` แต่ไม่ควรนำค่าจริงไปใส่ใน README, `.http`, Screenshot หรือ Git

### 14.2 Build และ Run

```powershell
dotnet build --no-restore
dotnet run
```

HTTP profile ใช้ `http://localhost:5238`

### 14.3 Register

Source Code กำหนด `IsActive = true` ให้ User ใหม่แล้ว จึง Register และ Login ต่อเนื่องกันได้

```http
POST http://localhost:5238/api/auth/register
Content-Type: application/json

{
  "username": "employee01",
  "password": "password123456"
}
```

ผลที่คาดหวัง: `201 Created`

### 14.4 Login

```http
POST http://localhost:5238/api/auth/login
Content-Type: application/json

{
  "username": "employee01",
  "password": "password123456"
}
```

ผลที่คาดหวัง: `200 OK` และมี `accessToken`

### 14.5 เรียก `/me`

ไม่มี Token:

```http
GET http://localhost:5238/api/auth/me
```

ผลที่คาดหวัง: `401 Unauthorized`

มี Token:

```http
@accessToken = paste-token-from-login-response-here

GET http://localhost:5238/api/auth/me
Authorization: Bearer {{accessToken}}
```

ผลที่คาดหวัง:

```json
{
  "userId": "5",
  "username": "employee01"
}
```

`userId` เป็น String เพราะ Claim เก็บค่าเป็น String

### Test Matrix

| กรณี | ผลที่คาดหวัง |
|---|---|
| Login ด้วย Credentials ถูกต้อง | `200` + Access Token |
| Login ด้วย Password ผิด | `401` |
| Login ด้วย User ที่ Inactive | `401` |
| `/me` ไม่มี Token | `401` |
| `/me` ใช้ Token ถูกต้อง | `200` + Claims |
| `/me` ใช้ Token ที่แก้ Payload | `401` |
| `/me` ใช้ Token หมดอายุ | `401` |
| `/me` ใช้ Issuer หรือ Audience ผิด | `401` |
| Employee API ไม่มี Token | ขณะนี้ยังเข้าได้ |

---

## 15. 401 กับ 403 ต่างกันอย่างไร

| Status | ความหมาย | ตัวอย่าง |
|---|---|---|
| `401 Unauthorized` | ยังยืนยันตัวตนไม่ได้ | ไม่มี Token, Token เสีย, Token หมดอายุ |
| `403 Forbidden` | ยืนยันตัวตนแล้วแต่ไม่มีสิทธิ์ | Login แล้วแต่ไม่ใช่ Admin |

```text
401 = คุณคือใคร ยังยืนยันไม่ได้
403 = รู้แล้วว่าคุณคือใคร แต่คุณทำสิ่งนี้ไม่ได้
```

Workshop 20 มีเพียง `[Authorize]` แบบต้อง Login จึงเน้น `401` ส่วน `403` จะชัดขึ้นเมื่อเพิ่ม Role และ Policy ใน Workshop 21

---

## 16. ขอบเขตและข้อจำกัดของ Workshop

ระบบปัจจุบันยังไม่มี:

- Refresh Token
- Logout หรือ Token Revocation
- Token Blacklist และ Key Rotation
- Role และ Permission Claims
- Rate Limiting และ Account Lockout
- Multi-factor Authentication
- OAuth 2.0 หรือ OpenID Connect flow

### ปิด User แล้ว Token เดิมยังใช้ได้

`IsActive` ถูกตรวจเฉพาะตอน Login หาก User ได้ Token แล้วถูกปิดบัญชี Token เดิมยังผ่านได้จนหมดอายุ เพราะ JWT Bearer Handler ไม่ Query Database ทุก Request

แนวทางในระบบจริงอาจใช้ Access Token อายุสั้น, Security stamp, Token version, Revocation list หรือ Authorization handler ที่ตรวจสถานะล่าสุด

### Self-issued JWT มีไว้เพื่อเรียนรู้

การรับ Username/Password แล้วออก Token เองช่วยให้เห็นกลไกภายใน แต่ Production ควรใช้ OAuth 2.0 / OpenID Connect และ Identity Provider ที่เหมาะสม โดยเฉพาะเมื่อมีหลาย Client หรือหลาย API

### HS256 ใช้ Shared Secret

HS256 เหมาะกับ Workshop ขนาดเล็ก แต่ทุกระบบที่ตรวจ Token ต้องรู้ Secret เดียวกัน หากระบบขยายเป็นหลาย Service ควรพิจารณา Asymmetric Key ซึ่งฝั่งตรวจใช้ Public Key ได้

---

## 17. Security Checklist

- [x] กำหนดให้ User ใหม่มี `IsActive = true`
- [x] Hash Password และไม่เก็บ Plain-text Password
- [x] ตรวจ `IsActive` ก่อนออก Token ใหม่
- [x] เก็บ Signing Key นอก Git ด้วย User Secrets
- [x] ตรวจขนาด Key หลัง Decode เป็น Bytes
- [x] ตรวจ Signature, Issuer, Audience และ Expiration
- [x] จำกัด Algorithm เป็น HMAC-SHA256
- [x] ใช้ HTTPS redirection
- [x] ใช้ตัวแปร `{{accessToken}}` แทนการฝัง Token จริงในไฟล์ `.http`
- [x] Pin `Microsoft.Bcl.Cryptography 10.0.16` และตรวจว่า `NU1903` หายแล้ว
- [ ] เพิ่ม Rate Limiting / Lockout หากเปิด Login สู่ภายนอก
- [ ] วางแผน Refresh และ Revocation หากต้องการ Session อายุยาว
- [ ] ใช้ OAuth/OIDC และ Identity Provider สำหรับ Production

---

## 18. คำถามทบทวน

1. เพราะเหตุใด Login สำเร็จใน Workshop 19 จึงยังไม่ทำให้ Request ถัดไปมีตัวตน?
2. JWT สามส่วนคืออะไร และส่วนใดใช้ตรวจว่าข้อมูลถูกแก้ไข?
3. Payload ของ JWT เป็นความลับหรือไม่?
4. `sub`, `name`, `jti`, `iss`, `aud` และ `exp` มีหน้าที่อะไร?
5. ถ้าแก้ Payload แต่ไม่สร้าง Signature ใหม่ จะเกิดอะไรขึ้น?
6. ทำไมต้องตรวจทั้ง Issuer และ Audience แม้ Signature ถูกต้อง?
7. `MapInboundClaims = false` มีผลอย่างไร?
8. `NameClaimType = "name"` เชื่อมกับ `User.Identity.Name` อย่างไร?
9. `UseAuthentication()` กับ `UseAuthorization()` ต่างกันอย่างไร?
10. ทำไม User ที่ถูกปิดหลังออก Token แล้วจึงยังใช้ Token เดิมได้?
11. `401` กับ `403` ต่างกันอย่างไร?
12. เหตุใด Signing Key จึงไม่ควรอยู่ใน Git?

### Mental Model

```text
Login
  └─ ตรวจ Username + Password
       └─ สร้าง JWT ด้วย Signing Key
            └─ Client เก็บ Access Token
                 └─ ส่ง Authorization: Bearer <token>
                      └─ Authentication ตรวจ Token
                           └─ สร้าง ClaimsPrincipal
                                └─ Authorization ตรวจ [Authorize]
                                     └─ Controller อ่าน User Claims
```

---

## 19. Package warning มาจากไหน

เดิม `Microsoft.Bcl.Cryptography` ไม่ได้อยู่ใน `.csproj` โดยตรง แต่ถูกดึงมาแบบ **Transitive dependency** ผ่านสองเส้นทาง:

```text
Microsoft.AspNetCore.Authentication.JwtBearer 10.0.14
└─ Microsoft.IdentityModel.Protocols.OpenIdConnect 8.19.2
   └─ Microsoft.IdentityModel.Tokens 8.19.2
      └─ Microsoft.Bcl.Cryptography 10.0.2

Microsoft.EntityFrameworkCore.SqlServer 10.0.15
└─ Microsoft.Data.SqlClient 6.1.7
   └─ Microsoft.IdentityModel.Tokens 8.19.2
      └─ Microsoft.Bcl.Cryptography 10.0.2
```

### ได้ใช้หรือไม่

Source Code ของ Workshop ไม่ได้เรียก Package นี้โดยตรง แต่ Library ด้าน JWT และ SQL Client อ้างถึงเพื่อรองรับงาน Cryptography จึงถือว่าเป็น dependency ที่ถูกใช้งานทางอ้อม

### ลบได้หรือไม่

ไม่ควรลบหรือ Exclude ด้วยตนเอง เพราะ NuGet จะ Restore กลับมาตาม dependency graph และการบังคับตัดออกอาจทำให้ Library ด้านบนทำงานผิดพลาด

### วิธีแก้คำเตือน

เวอร์ชัน `10.0.2` อยู่ในช่วงที่ได้รับผลกระทบจากช่องโหว่ Denial of Service ส่วนรุ่นที่แก้แล้วสำหรับ .NET 10 คือ `10.0.16`

โปรเจกต์นี้แก้แล้วโดยเพิ่ม Direct PackageReference เพื่อให้ NuGet เลือกรุ่นที่ปลอดภัยแทนรุ่นขั้นต่ำจาก Transitive dependency:

```xml
<PackageReference Include="Microsoft.Bcl.Cryptography" Version="10.0.16" />
```

คำสั่งที่ใช้ให้ผลลัพธ์เดียวกัน:

```powershell
dotnet add package Microsoft.Bcl.Cryptography --version 10.0.16
dotnet restore
dotnet build
```

หลัง Restore และ Build ผลเป็น `0 warnings / 0 errors` จึงยืนยันได้ว่า `NU1903` จากรุ่น `10.0.2` หายแล้ว

อีกแนวทางคืออัปเดต Top-level packages เป็น Patch version ใหม่ แล้วตรวจ dependency graph อีกครั้ง:

```powershell
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 10.0.16
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.16

dotnet restore
dotnet list package --vulnerable --include-transitive
dotnet build
```

ไม่ควรแก้ด้วยการซ่อน `NU1903` เพราะ Warning หายแต่ dependency ที่มีปัญหายังคงอยู่

---

## Workshop ถัดไป

**Workshop 21 — Authorization: Role & Permission**

- Role-based Authorization
- Role Claim และ `RoleClaimType`
- `[Authorize(Roles = "...")]`
- Policy-based Authorization
- `401 Unauthorized` กับ `403 Forbidden`
- กำหนดสิทธิ์ให้ Employee CRUD API

---

## เอกสารอ้างอิง

- [Configure JWT bearer authentication in ASP.NET Core](https://learn.microsoft.com/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0)
- [Simple authorization in ASP.NET Core](https://learn.microsoft.com/aspnet/core/security/authorization/simple?view=aspnetcore-10.0)
- [Safe storage of app secrets in development](https://learn.microsoft.com/aspnet/core/security/app-secrets?view=aspnetcore-10.0)
- [TokenValidationParameters](https://learn.microsoft.com/dotnet/api/microsoft.identitymodel.tokens.tokenvalidationparameters)
- [Security advisory GHSA-jhxf-6qff-p2jg](https://github.com/advisories/GHSA-jhxf-6qff-p2jg)
- [Microsoft.Bcl.Cryptography 10.0.16](https://www.nuget.org/packages/Microsoft.Bcl.Cryptography/10.0.16)

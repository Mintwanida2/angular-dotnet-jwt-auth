#Authentication System

ระบบ Register / Login พร้อม JWT Authentication

## Tech Stack

| Layer | Technology |
|---|---|
| Backend | C# .NET 8 Web API |
| Frontend | Angular 19 + Bootstrap 5 |
| Database | PostgreSQL |
| Authentication | JWT Bearer Token |
| Password | BCrypt Hashing |

---

## Project Structure
```
angular-dotnet-jwt-auth/
├── RegisterAPI/                  # Backend C# .NET 8
│   └── RegisterAPI/
│       ├── Controllers/
│       │   └── AuthController.cs
│       ├── Data/
│       │   └── AppDbContext.cs
│       ├── Migrations/
│       ├── Models/
│       │   ├── User.cs
│       │   └── Dtos.cs
│       ├── Services/
│       │   ├── AuthService.cs
│       │   └── JwtService.cs
│       ├── Program.cs
│       ├── appsettings.example.json
│       └── RegisterAPI.csproj
│
└── UserRegister/                 # Frontend Angular 19
    └── src/app/
        ├── user/
        │   ├── login/            # หน้า Login
        │   ├── registration/     # หน้าสมัครสมาชิก
        │   └── dashboard/        # หน้าหลังล็อกอิน
        ├── shared/
        │   ├── services/
        │   │   └── auth.service.ts
        │   ├── guards/
        │   │   └── auth.guard.ts
        │   └── interceptors/
        │       └── jwt.interceptor.ts
        └── app.routes.ts
```

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js 20+](https://nodejs.org/)
- [PostgreSQL 15+](https://www.postgresql.org/)

---

## Setup

### 1. สร้าง Database

เปิด PostgreSQL แล้วรัน:
```sql
CREATE DATABASE auth_db;
```

### 2. ตั้งค่า Backend
```bash
cd RegisterAPI/RegisterAPI

# Copy ไฟล์ config
copy appsettings.example.json appsettings.json
```

แก้ไข `appsettings.json` ให้ตรงกับเครื่องของคุณ:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=auth_db;Username=postgres;Password=YOUR_PASSWORD"
  },
  "Jwt": {
    "Key": "YOUR_SECRET_KEY_MIN_32_CHARACTERS",
    "Issuer": "RegisterAPI",
    "Audience": "AngularApp",
    "ExpirationMinutes": 60
  }
}
```

### 3. รัน Backend
```bash
cd RegisterAPI/RegisterAPI
dotnet restore
dotnet run
```

Backend จะรันที่ `http://localhost:5122`
Migration จะทำงานอัตโนมัติตอน startup

### 4. รัน Frontend
```bash
cd UserRegister
npm install
ng serve
```

Frontend จะรันที่ `http://localhost:4200`
---

## UI Pages

| หน้า | Route | รายละเอียด |
|---|---|---|
| IT 02-1 | `/login` | Login + ปุ่มสมัครสมาชิก |
| IT 02-2 | `/register` | Form สมัครสมาชิก + Validate Password |
| IT 02-3 | `/dashboard` | แสดงชื่อผู้ใช้หลัง Login สำเร็จ |

---

## Security

-  Password เข้ารหัสด้วย **BCrypt**
-  **JWT Token** validation (Issuer, Audience, Expiry, Signature)
-  Password แสดงเป็น `*` (input type password)
-  Password และ Confirm Password ต้องตรงกัน
-  Auth Guard ป้องกัน route `/dashboard`
-  JWT Interceptor แนบ `Authorization: Bearer` อัตโนมัติ
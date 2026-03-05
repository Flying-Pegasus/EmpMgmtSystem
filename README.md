# Employee Management System (EMS)

A full-stack Employee Management System built with **Blazor WebAssembly**, **ASP.NET Core Web API**, **Dapper ORM**, and **SQL Server**.

## 🏗️ Architecture

```
Emp-Mgmt-Sys/
├── EmpMgmtSys.sln
├── database/
│   ├── schema.sql            # Database tables & indexes
│   └── seed.sql              # Sample data
└── src/
    ├── EmpMgmtSys.Core/      # Models, DTOs, Enums, Interfaces
    ├── EmpMgmtSys.Infrastructure/  # Dapper repositories, DB context
    ├── EmpMgmtSys.Api/       # ASP.NET Core Web API (Controllers)
    └── EmpMgmtSys.Web/       # Blazor WebAssembly (Frontend)
```

## 🚀 Features

### Authentication & Authorization
- JWT-based login system
- Role-based access: **Admin** and **Employee**
- Registration with admin approval workflow
- Password change functionality

### Dashboard
- Real-time stats: employees, attendance, pending requests
- Recent announcements
- Quick action shortcuts

### Employee Management (Admin)
- Employee directory with search/filter
- Approve/Reject new registrations
- Suspend employee accounts
- Department management (CRUD)

### Leave Management
- Apply for leave (Casual, Sick, Earned, Maternity, Paternity, Unpaid)
- Leave balance tracking per year
- Admin can approve/reject with remarks
- Leave history

### Internal Messaging (Gmail-like)
- Inbox & Sent folders
- Compose new messages
- Reply to messages (threading)
- Star/Unstar important messages
- Mark as read/unread
- Delete messages

### Attendance
- Clock In / Clock Out
- Daily attendance history
- Admin attendance reports by date

### Announcements
- Admin posts company-wide announcements
- All employees can view active announcements

### Official Letters
- Admin issues letters: Offer, Warning, Appreciation, Termination, Experience
- Employees view their received letters

### Profile Management
- View/Edit personal information
- Change password

## 🛠️ Tech Stack

| Layer | Technology |
|-------|-----------|
| Frontend | Blazor WebAssembly |
| Backend | ASP.NET Core 9 Web API |
| ORM | Dapper |
| Database | SQL Server (MSSQL) |
| Auth | JWT Bearer Tokens + BCrypt |
| State | Blazored.LocalStorage |

## 📋 Prerequisites

- .NET 9 SDK
- SQL Server (local or remote)
- A modern web browser

## ⚙️ Setup Instructions

### 1. Database Setup
```bash
# Connect to SQL Server and run:
sqlcmd -S localhost -i database/schema.sql
sqlcmd -S localhost -i database/seed.sql
```

Or open the SQL files in SSMS/Azure Data Studio and execute them.

### 2. Configure Connection String
Edit `src/EmpMgmtSys.Api/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=EmpMgmtSysDb;User ID=YOUR_ID;Password=YOUR_PASSWORD;TrustServerCertificate=true;" for linux in which Windows Auth won't work so we used SQL login
  }
}
```

### 3. Run the API
```bash
cd src/EmpMgmtSys.Api
dotnet run --launch-profile http
```
API runs at: `http://localhost:500`

### 4. Run the Blazor Frontend
```bash
cd src/EmpMgmtSys.Web
dotnet run --launch-profile http
```
Web app runs at: `http://localhost:5003`

### 5. Default Credentials
Register a new user via the UI, then manually set their Role to `2` (Admin) in the database:
```sql
UPDATE Users SET Role = 2, Status = 1 WHERE Email = 'your@email.com';
```

## 📁 API Endpoints

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/api/auth/login` | No | Login |
| POST | `/api/auth/register` | No | Register |
| POST | `/api/auth/change-password` | Yes | Change password |
| GET | `/api/dashboard` | Yes | Dashboard stats |
| GET | `/api/employees` | Yes | All employees |
| GET | `/api/employees/profile` | Yes | My profile |
| PUT | `/api/employees/profile` | Yes | Update profile |
| GET | `/api/employees/pending-approvals` | Admin | Pending registrations |
| PUT | `/api/employees/{id}/approve` | Admin | Approve employee |
| GET | `/api/departments` | Yes | All departments |
| POST | `/api/departments` | Admin | Create department |
| GET | `/api/leaves` | Yes | My leaves |
| POST | `/api/leaves` | Yes | Apply for leave |
| GET | `/api/leaves/pending` | Admin | Pending leaves |
| PUT | `/api/leaves/{id}/action` | Admin | Approve/Reject |
| GET | `/api/leaves/balance` | Yes | Leave balance |
| GET | `/api/messages/inbox` | Yes | Inbox |
| GET | `/api/messages/sent` | Yes | Sent messages |
| POST | `/api/messages` | Yes | Send message |
| GET | `/api/attendance/today` | Yes | Today's record |
| POST | `/api/attendance/clock-in` | Yes | Clock in |
| POST | `/api/attendance/clock-out` | Yes | Clock out |
| GET | `/api/announcements` | Yes | All announcements |
| POST | `/api/announcements` | Admin | Post announcement |
| GET | `/api/letters` | Yes | My letters |
| POST | `/api/letters` | Admin | Issue letter |

## 📄 License

This project is for educational purposes.

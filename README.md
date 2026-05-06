# HeraVet API

A RESTful backend API for **HeraVet** — a comprehensive veterinary management platform that 
supports appointment scheduling, clinic management, doctor profiles, pet records, medical history, and more.

---

## 🚀 Technologies

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core (.NET 10) |
| ORM | Entity Framework Core 10 |
| Database | Microsoft SQL Server |
| Authentication | ASP.NET Core Identity + JWT Bearer |
| Validation | FluentValidation |
| Mapping | AutoMapper |
| API Docs | Scalar (OpenAPI) |

---

## 🏗️ Architecture

The solution follows an **N-Tier Architecture** with 4 projects:

```
HeraVet.API          → Presentation layer (Controllers, Middlewares)
HeraVet.API.Business → Business logic (Services, Validators, AutoMapper)
HeraVet.API.DataAccess → Data access (EF Core, Repositories, Migrations)
HeraVet.API.Core     → Domain layer (Entities, DTOs, Interfaces, Enums)
```

---

## 📦 Features

- **Authentication** — Register, login, JWT token generation with role-based authorization (Admin / User)
- **Appointments** — Create, update, cancel and list appointments with status tracking
- **Doctors** — Doctor profiles, specializations and availability management
- **Pets** — Pet registration and management per user
- **Medical Records** — Full medical history with vaccinations and service items
- **Blog** — Blog posts with category management
- **Admin Panel** — Dashboard stats, user and clinic management
- **Contact** — Contact message handling
- **File Upload** — Image upload support via static files

---

## ⚙️ Setup

### Prerequisites
- .NET 10 SDK
- Microsoft SQL Server

### 1. Clone the repository
```bash
git clone https://github.com/sudebydr/HeraVet.API.git
cd HeraVet.API
```

### 2. Configure `appsettings.json`
Fill in your own values in `HeraVet.API/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DbConn": "YOUR_CONNECTION_STRING"
  },
  "Jwt": {
    "Key": "YOUR_JWT_SECRET_KEY",
    "Issuer": "HeraVet.API",
    "Audience": "HeraVet.UI"
  },
  "AdminSettings": {
    "Email": "YOUR_ADMIN_EMAIL",
    "Password": "YOUR_ADMIN_PASSWORD"
  }
}
```

### 3. Apply database migrations
```bash
dotnet ef database update --project HeraVet.API.DataAccess --startup-project HeraVet.API
```

### 4. Run the API
```bash
dotnet run --project HeraVet.API
```

The API will be available at `https://localhost:7xxx`.  
Interactive API docs (Scalar UI) will be at `/scalar/v1`.

---

## 📡 API Endpoints (Summary)

| Resource | Endpoints |
|---|---|
| Auth | `POST /api/auth/register`, `POST /api/auth/login` |
| Appointments | `GET/POST/PUT/DELETE /api/appointments` |
| Doctors | `GET/POST/PUT/DELETE /api/doctors` |
| Pets | `GET/POST/PUT/DELETE /api/pets` |
| Medical Records | `GET/POST/PUT/DELETE /api/medicalrecords` |
| Blog | `GET/POST/PUT/DELETE /api/blog` |
| Admin | `GET /api/admin/dashboard` |
| Contact | `POST /api/contact` |
| Upload | `POST /api/upload` |

Full documentation available at `/scalar/v1` when running in development mode.

---

## 🔐 Authentication

The API uses **JWT Bearer tokens**. After login, include the token in requests:

```
Authorization: Bearer <your_token>
```

---

## 📄 License

This project is for educational and portfolio purposes.

# Dental Clinic Booking Website

Blazor Web App .NET 9 demo for a dental clinic booking system using Ant Design Blazor, EF Core, SQL Server, Clean Architecture, cookie authentication and role-based authorization.

## Solution Structure

- `DentalClinic.Domain`: entities, enums, constants.
- `DentalClinic.Application`: service contracts, DTOs, result models.
- `DentalClinic.Infrastructure`: EF Core DbContext, Fluent API, seed data, migrations, service implementations.
- `DentalClinic.Web`: Blazor Web App UI, auth endpoints, Ant Design layout/pages.

## Requirements

- .NET SDK 9
- SQL Server LocalDB or SQL Server
- EF Core CLI (`dotnet ef`)

## Run

```powershell
dotnet restore
dotnet ef database update --project DentalClinic.Infrastructure\DentalClinic.Infrastructure.csproj --startup-project DentalClinic.Web\DentalClinic.Web.csproj
dotnet run --project DentalClinic.Web\DentalClinic.Web.csproj --urls http://localhost:5140
```

Open `http://localhost:5140`.

## Demo Accounts

All accounts use password `Password123!`.

- Admin: `admin@dental.local`
- Receptionist: `reception@dental.local`
- Doctor: `doctor.anh@dental.local`
- Patient: `patient.lan@dental.local`

## Implemented Areas

- Public pages: Home, Services, Doctors, Pricing, Blog / Dental Tips, Contact, Login, Register.
- Patient flow: dashboard, booking, available slots, appointment detail, profile, treatment history, prescriptions, invoices/payment mock, notifications.
- Doctor flow: dashboard, today appointments, patient drawer, treatment notes, prescription mock, complete appointment and invoice creation.
- Receptionist flow: dashboard, calendar, create appointment, check-in/status updates, patients, invoices, notifications.
- Admin flow: dashboard, users, doctors, services, rooms, schedules, appointments, reports, settings.
- Business rules: prevents doctor overlap, room overlap, past date booking, time-off overlap and unavailable services.

## Database

Default connection string is configured in `DentalClinic.Web/appsettings.json`:

```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DentalClinicBookingDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

Change it to your SQL Server instance if LocalDB is not available.
"# DentalClinic" 

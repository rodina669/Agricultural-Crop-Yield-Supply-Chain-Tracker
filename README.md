# AgriChain — Agricultural Crop Yield & Supply Chain Tracker

*From farm to market, with full traceability.*

AgriChain is an ASP.NET Core MVC web application that tracks the whole life of a crop: **farm → crop → care operations → harvest → distribution**, with an admin dashboard, reports, a maker-checker approval workflow and live notifications.

## Features

- **Farm, crop, care-operation and harvest management** (CRUD with validation and soft delete).
- **Distributors & distributions** with over-distribution protection, and **product traceability** from a distribution back to its farm.
- **Admin Dashboard** with live statistics (farms, crops, harvest, distribution, users, blocked users, pending approvals) and Chart.js charts. One click emails the summary report to the admin.
- **Maker-Checker approvals:** an employee's farm change is saved as a pending request; only an admin can approve or reject it, and nobody can approve their own request.
- **Authentication & authorization** with ASP.NET Core Identity: cookie login that survives refresh (14-day sliding expiry), roles, `[Authorize]` everywhere.
- **User management** (Admin area): create, edit, delete, block / unblock, reset password.
- **Live notifications with SignalR:** toast + bell counter, no page refresh.
- **Gmail notifications (MailKit):** approval requests, decisions and new accounts.
- Global search, reports page, responsive UI with light / dark theme, friendly 404 page.

## Architecture

![Architecture](docs/architecture.png)

| Layer | Project | Responsibility |
|---|---|---|
| Presentation | `CropManagement.PL` | MVC controllers, Razor views, Admin area, SignalR hub, Identity & cookie setup |
| Business | `CropManagement.BLL` | Services, view models, validation rules, notification & email abstractions |
| Data | `CropManagement.DAL` | Entities, EF Core `DbContext`, repositories, migrations, seed data |

Dependency Injection is used end to end: **Controller → Service → Repository → DbContext**, all registered in `Program.cs`.

### Maker-Checker flow

![Maker-Checker](docs/maker-checker.png)

### Roles

| Role | Can do |
|---|---|
| **Admin** | Everything: dashboard, users, approvals, reports, traceability, direct CRUD |
| **Employee** | Add data; farm changes go through approval; sees own requests ("My Requests") and notifications |

## Tech stack

ASP.NET Core MVC (.NET 10) · Entity Framework Core 10 · SQL Server · ASP.NET Core Identity · SignalR · MailKit (Gmail SMTP) · Chart.js · Bootstrap 5

## Getting started

**Requirements:** .NET 10 SDK, SQL Server or LocalDB, and (optional) a Gmail account with an *App Password*.

```bash
# 1. restore + build
dotnet build

# 2. (optional) enable Gmail — keep secrets out of git
dotnet add CropManagement.BLL package MailKit          # only if the package is missing
dotnet user-secrets init --project CropManagement.PL
dotnet user-secrets set "Email:Username" "your@gmail.com" --project CropManagement.PL
dotnet user-secrets set "Email:Password" "your-16-char-app-password" --project CropManagement.PL

# 3. run — the database is created / migrated and seeded automatically
dotnet run --project CropManagement.PL
```

The connection string is `ConnectionStrings:CropManagementConnection` in `CropManagement.PL/appsettings.json` (LocalDB by default). If the e-mail settings are empty the app still works; e-mails are simply skipped.

To reset the database: `dotnet ef database drop --project CropManagement.DAL --startup-project CropManagement.PL --force` and run again.

### Demo accounts (seeded)

| Role | Email | Password |
|---|---|---|
| Admin | `admin@agrichain.com` | `Admin@1234` |
| Employee | `employee@agrichain.com` | `Employee@1234` |

> Change these passwords (in `appsettings.json` → `IdentitySeed`) before any real deployment.

## Project structure

```
CropManagement/
├── CropManagement.DAL/    Entities, Database (DbContext, seed), Repo, Migrations
├── CropManagement.BLL/    Service (Abstraction / Impelementation), ModelVM, Interfaces, Settings
└── CropManagement.PL/     Controllers, Areas/Admin, Views, Hubs, Services, wwwroot
```

## Demo scenario

1. Sign in as **Employee**, add a farm → it is saved as *Pending* (see **My Requests**).
2. In a second browser, sign in as **Admin** → a live toast + bell notification and an e-mail arrive.
3. Open **Farm Approvals** → approve. The employee gets a live notification and an e-mail.
4. The **Dashboard** refreshes by itself; block a user from **Users**; open **Reports**.
5. Refresh the page → still signed in (cookie).

## Team

| Member | Area |
|---|---|
| Person 1 | Identity, roles, cookies, user management |
| Person 2 | Maker-Checker, farms & crops |
| Person 3 | SignalR, Gmail, care operations & harvest |
| Person 4 | Distributors, distributions, traceability |
| Person 5 | UI/UX, Admin Dashboard, integration, documentation |

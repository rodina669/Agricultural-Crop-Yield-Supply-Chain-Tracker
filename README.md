# AgriChain — Agricultural Crop Yield & Supply Chain Tracker

*From farm to market, with full traceability.*

AgriChain is an ASP.NET Core MVC web application that tracks the whole life of a crop: **farm → crop → care operations → harvest → distribution**. It adds an admin dashboard with reports and smart insights, a maker-checker approval workflow, live notifications, e-mail alerts and a supply-chain map.

> Built by a five-member team as the final project of the **DEPI – Full Stack .NET** track.

## Features

**Core tracking**
- Farms, crops, care operations and harvest records (CRUD, validation, soft delete, search, CSV export).
- Distributors and distributions with over-distribution protection, and **product traceability** from a distribution back to its farm.
- Reports page with per-farm production figures.

**Security & administration**
- **ASP.NET Core Identity** with roles, cookie login that survives refresh (14-day sliding expiry, *Remember me*), global `[Authorize]`.
- **User management** (Admin area): create, edit, delete, block / unblock, reset password, change role.
- **Maker-Checker approvals:** an employee's farm change is saved as a pending request; only an admin can approve or reject it.

**Integrations (3 of the 5 required)**
| Integration | What it does |
|---|---|
| **SignalR** | Live toast + bell counter for approval requests and decisions, dashboard refreshes by itself |
| **Gmail (MailKit)** | Approval requests/decisions, welcome and block notices, harvest reminders, e-mailed summary report — all in one branded HTML template |
| **Map (Leaflet + OpenStreetMap + OSRM)** | Pick a farm / distributor location on a map, see all farms, distributors and delivery routes on one map |

*Payment is not applicable (the system has no sales flow); AI is intentionally left as future work.*

**Smart insights (Admin Dashboard)**
- **Harvest alerts:** crops due for harvest within 3 days or overdue. A background worker checks every 6 hours and notifies the admins (bell + live toast + e-mail, never twice in the same day); a *Notify now* button does it on demand.
- **Expected production:** average of past harvests of a crop type × the crops of that type that are not harvested yet (simple and explainable, not a black box).
- **Anomaly detection:** harvests distributed beyond what was harvested, and harvest quantities more than 50% away from the typical value of the same crop.

**Interface:** responsive UI with light / dark theme, modal create/edit/view windows, global search, friendly 404 page.

## Architecture

![Architecture](docs/architecture.png)

| Layer | Project | Responsibility |
|---|---|---|
| Presentation | `CropManagement.PL` | MVC controllers, Razor views, Admin area, SignalR hub, background worker, Identity & cookie setup |
| Business | `CropManagement.BLL` | Services, view models, validation rules, notification / e-mail abstractions, e-mail template |
| Data | `CropManagement.DAL` | Entities, EF Core `DbContext`, repositories, migrations, seed data |

Dependency Injection is used end to end: **Controller → Service → Repository → DbContext**, all registered in `Program.cs`.

### Maker-Checker flow

![Maker-Checker](docs/maker-checker.png)

**Design decision:** approval is required for **farms** — the root entity everything else hangs from. Day-to-day records (crops, care operations, harvests, distributors, distributions) are saved directly by employees, and the administrators are notified in real time. This keeps daily work fast without losing oversight.

### Roles

| Role | Can do |
|---|---|
| **Admin** | Everything: dashboard, users, approvals, reports, traceability, map, direct CRUD |
| **Employee** | Add and edit data; farm changes go through approval; sees *My Requests*, notifications, the map |

## Tech stack

ASP.NET Core MVC (.NET 10) · Entity Framework Core 10 · SQL Server · ASP.NET Core Identity · SignalR · MailKit (Gmail SMTP) · Leaflet + OpenStreetMap + OSRM · Chart.js · Bootstrap 5

## Getting started

**Requirements:** .NET 10 SDK, SQL Server or LocalDB, internet access (map tiles, SignalR client), and optionally a Gmail account with an *App Password*.

```bash
# 1. restore + build
dotnet build

# 2. (optional) enable Gmail — keep secrets out of git
dotnet user-secrets init --project CropManagement.PL
dotnet user-secrets set "Email:Username" "your@gmail.com" --project CropManagement.PL
dotnet user-secrets set "Email:Password" "your-16-char-app-password" --project CropManagement.PL

# 3. run — the database is created / migrated and seeded automatically
dotnet run --project CropManagement.PL
```

The connection string is `ConnectionStrings:CropManagementConnection` in `CropManagement.PL/appsettings.json` (LocalDB by default). If the e-mail settings are empty the app still works; e-mails are simply skipped.

To reset the database: `dotnet ef database drop --project CropManagement.DAL --startup-project CropManagement.PL --force`, then run again.

### Demo accounts (seeded)

| Role | Email | Password |
|---|---|---|
| Admin | `admin@agrichain.com` | `Admin@1234` |
| Employee | `employee@agrichain.com` | `Employee@1234` |

The sign-in page shows them with a **Use** button. To receive the e-mails yourself, override the seed addresses with real ones (they are read from `IdentitySeed:Admin:Email` / `IdentitySeed:Employee:Email`, e.g. via `dotnet user-secrets set`).

> Change these passwords before any real deployment and remove the demo box from the sign-in page.

## Project structure

```
CropManagement/
├── CropManagement.DAL/    Entities, Database (DbContext, seed), Repo, Migrations
├── CropManagement.BLL/    Service (Abstraction / Impelementation), ModelVM, Interfaces, Settings
└── CropManagement.PL/     Controllers, Areas/Admin, Views, Hubs, Services (SignalR, background worker), wwwroot
```

## Demo scenario

1. Sign in as **Employee**, request a new farm → it is *Pending* (see **My Requests**).
2. In a second browser, sign in as **Admin** → a live toast, the bell counter and an e-mail arrive.
3. Open **Farm Approvals** → approve. The employee gets a live notification and an e-mail.
4. Edit a farm and a distributor, pick their location on the map, add a distribution, open **Map** → markers and the delivery route.
5. On the **Dashboard**: harvest alerts, expected production, anomalies; press *Notify now* and *Email me this report*.
6. Block a user from **Users**; open **Reports** and **Traceability**; refresh the page → still signed in (cookie).

## Team

| Member | Contribution |
|---|---|
| **Ahmed Elshafei** | Identity & security foundation, user management, Dependency Injection base, first Reports page |
| **Mohamed Zaher** | Maker-Checker approvals, Farms and Crops modules |
| **Manal Radwan** | SignalR notifications, Gmail integration, Care Operations and Harvest Records |
| **Hana Waleed** | Distributors, Distributions, Traceability, and the Map integration |
| **Rodina Medhat** | UI/UX, Reports (service layer), Admin Dashboard & smart insights, integration, documentation |

### Who did what

**Ahmed Elshafei — Identity, security and the DI foundation**
- Turned the project into an Identity application: `ApplicationUser` (full name, creation date), `IdentityDbContext`, and the migrations for Identity, notifications and location columns.
- Cookie authentication with 14-day sliding expiry and *Remember me*, with Data Protection keys saved to disk so sessions survive restarts.
- `IdentitySeed`: roles and the demo Admin / Employee accounts, with credentials read from configuration rather than code.
- `AccountController` and pages: sign in, sign out, access denied, change password, profile; a clear message for blocked accounts.
- A global authorization filter (`[AllowAnonymous]` only on sign-in), `[Authorize(Roles = "Admin")]` on the Admin area.
- Admin **user management**: list, create, edit, delete, block / unblock, reset password, change role; an admin cannot delete or block themselves.
- The first version of the **Reports** page (the controller and view that the Reports service now builds on).
- Moved the `DbContext` to Dependency Injection (`AddDbContext` with the connection string from `appsettings.json`) and set the Controller → Service → Repository pattern for the team.

**Mohamed Zaher — Maker-Checker and farm/crop modules**
- The `ApprovalRequest` table with action type (create / update / delete) and status (pending / approved / rejected); the old and new values are stored as JSON.
- `MakerCheckerService`: submit a request, approve (the change is applied to the database only after approval), reject with a reason, block duplicate pending requests for the same farm and self-approval.
- Approval pages: the admin queue, request details with approve / reject, and **My Requests** for the employee.
- Notifications for every step (submitted, approved, rejected).
- The **Farms** and **Crops** modules: CRUD with validation, soft delete, filters and views.

**Manal Radwan — Real-time notifications and e-mail**
- **SignalR:** `NotificationHub` with a group per user and one for admins, the `INotificationService` abstraction, and the client script that shows toasts, updates the bell counter and refreshes an open dashboard.
- **Gmail (MailKit):** `IEmailService` / `EmailService` and `EmailSettings`; e-mails for approval requests and decisions, new accounts and blocked accounts; secrets kept in `user-secrets`.
- The **Care Operations** and **Harvest Records** modules (care types, harvest quantities, units, tracking IDs).

**Hana Waleed — Supply chain and map**
- **Distributors** and **Distributions** modules, including validation that stops distributing more than was harvested.
- **Traceability:** follow a distribution back to its harvest, crop and farm.
- **Map integration (Leaflet + OpenStreetMap):** latitude / longitude for farms and distributors, a click-to-pick location control in the forms, a map page with farm and distributor markers, and delivery routes drawn along real roads (OSRM) with line width by quantity (`MapRepo`, `MapService`, `MapController`).

**Rodina Medhat — UI/UX, dashboard, integration and documentation**
- **Reports:** rebuilt the Reports page on the Controller → Service → Repository pattern (`ReportsService`, `ReportsRepo`, the farm-report view model) and registered it in Dependency Injection.
- The **UI system:** one responsive layout, design stylesheet, icon set, modal windows, light / dark theme, sign-in screen, error and 404 pages.
- The **Admin Dashboard:** statistic cards, Chart.js charts, user / blocked-user / pending-approval counters, live refresh, and *Email me this report*.
- **Smart insights:** harvest alerts with a background worker, expected-production estimate and anomaly detection.
- The branded **HTML e-mail template** used by every message.
- **Integration:** reviewed and merged every member's work into one project, resolved migration and build conflicts, and managed the GitHub repository.
- Documentation: this README, the architecture and maker-checker diagrams, the SRS, the project infographic, and the demo.

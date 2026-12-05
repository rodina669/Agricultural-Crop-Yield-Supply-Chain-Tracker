# AgriChain-MVC

A .NET Core MVC web system that tracks agricultural production, crop life cycles and the supply chain
from the farm to the market: farms, crops, care operations, harvest records, distributors and distributions,
plus an annual productivity report per farm.

## Architecture (N-tier)

| Project | Role |
|---|---|
| `CropManagement.DAL` | Entities, Enums, `DbContext`, Migrations, Seed data |
| `CropManagement.BLL` | Business logic |
| `CropManagement.PL`  | MVC Controllers, Views, ViewModels |

Stack: .NET 10, ASP.NET Core MVC, Entity Framework Core, SQL Server.

## Requirements

- .NET 10 SDK
- SQL Server (Express or LocalDB)

## Run

1. Clone the repository:
   ```
   git clone https://github.com/rodina669/Agricultural-Crop-Yield-Supply-Chain-Tracker.git
   cd Agricultural-Crop-Yield-Supply-Chain-Tracker
   ```
2. Set the `CropManagementConnection` connection string in `CropManagement.PL/appsettings.json`
   (or a user-secrets/environment override) to your SQL Server instance.
3. Create the database (this also happens automatically on first run):
   ```
   dotnet ef database update --project CropManagement.DAL --startup-project CropManagement.PL
   ```
4. Run:
   ```
   dotnet run --project CropManagement.PL
   ```
5. Open the URL printed in the terminal (for example `http://localhost:5074`).

Sample data (3 farms, 8 crops, care operations, harvests for 2024-2025, 4 distributors and distributions)
is loaded automatically on first run.

## Accounts and permissions

The application seeds these development accounts:

| Role | Email | Password |
|---|---|---|
| Admin | `admin@agrichain.com` | `Admin@1234` |
| Employee | `employee@agrichain.com` | `Employee@1234` |

Change these credentials and keep them out of source control before deploying to production.
Public registration assigns the Employee role automatically. Admin users can manage accounts and
export the user list as CSV.

Employees can directly manage crops, care operations, harvest records, distributors and distributions.
Farm create, edit and delete actions are submitted as approval requests instead; an administrator can
approve or reject each request from **Farm Approvals**. Administrators manage farms directly and also
have access to reports, traceability and user management.

On the first startup after upgrading from the previous role setup, the seeder keeps the two configured
accounts and removes other existing users and legacy roles. Future employee registrations are retained.

## Demo scenario

1. Add a **Farm**.
2. Add a **Crop** on that farm (planting date, expected harvest date, growth stage).
3. Log a **Care Operation** (irrigation / fertilizing / pest control) for the crop.
4. Record a **Harvest** for the crop.
5. Create a **Distribution** of part of that harvest to a market or store.
6. Open **Reports**, choose the farm and year, and review production, distribution and crops in progress.

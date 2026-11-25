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
2. Open `CropManagement.DAL/Database/CropManagementDbContext.cs` and set the SQL Server name in
   `OnConfiguring` to your own server (for example `(localdb)\MSSQLLocalDB` or `.\SQLEXPRESS`).
   Do not commit this local change.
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

## Demo scenario

1. Add a **Farm**.
2. Add a **Crop** on that farm (planting date, expected harvest date, growth stage).
3. Log a **Care Operation** (irrigation / fertilizing / pest control) for the crop.
4. Record a **Harvest** for the crop.
5. Create a **Distribution** of part of that harvest to a market or store.
6. Open **Reports**, choose the farm and year, and review production, distribution and crops in progress.

# StockFlow – Inventory Management System

> A clean, modern desktop inventory management application built with **C#**, **.NET 11**, **WPF**, **Entity Framework Core 11**, and **SQL Server Express**, following a three-project Clean Architecture-inspired design.

![.NET 11](https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet)
![WPF](https://img.shields.io/badge/UI-WPF-0078D4)
![EF Core 11](https://img.shields.io/badge/ORM-EF%20Core%2011-512BD4)
![SQL Server](https://img.shields.io/badge/Database-SQL%20Server%20Express-CC2927?logo=microsoftsqlserver)
![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)

🌐 **[اقرأ التوثيق باللغة العربية (README.ar.md)](README.ar.md)**

---

## Features

- **Dashboard:** Live overview of total products, categories, suppliers, low-stock alerts, and recent stock movements.
- **Product Management:** Add, edit, search (by name, SKU, or barcode), and soft-delete (`IsActive = false`) products with cost/selling prices and reorder levels.
- **Category Management:** Organize parent categories and subcategories safely with active-child/product deactivation guards.
- **Supplier Management:** Maintain supplier details and contacts with safe deactivation guards.
- **Units of Measure:** Seeded support for pieces, boxes, kilograms, liters, and custom units.
- **Inventory Operations:** Record opening balances, purchases, sales, purchase returns, sales returns, and stock adjustments through a single transactional service.
- **Stock Movement History:** Full audit trail storing movement type, quantity, resulting balance (`BalanceAfter`), unit cost snapshot, reference number, and notes.
- **Reports:** Real-time inventory summary displaying active products, total units, inventory cost value, and potential retail value.
- **Live Bilingual UI (EN / AR):** Instant runtime switching between English (`LTR`) and Arabic (`RTL`) using native WPF `ResourceDictionary` files.

---

## Architecture

StockFlow follows a clean three-project separation of concerns:

```mermaid
graph LR
    WPF[StockFlow.WPF<br/>Views, ViewModels, Themes, Localization] --> Infra[StockFlow.Infrastructure<br/>EF Core, DbContext, Services, Seeder]
    WPF --> Core[StockFlow.Core<br/>Entities, Enums, Exceptions, Interfaces]
    Infra --> Core
```

- **`StockFlow.Core`:** Pure domain layer with zero external NuGet dependencies. Contains entities, enums, domain exceptions, and service interfaces.
- **`StockFlow.Infrastructure`:** Persistence and infrastructure layer containing `StockFlowDbContext`, Fluent API configurations, migrations, `InventoryService`, and `DatabaseSeeder`.
- **`StockFlow.WPF`:** Presentation layer built with **MVVM** (`CommunityToolkit.Mvvm`), **Dependency Injection** (`Microsoft.Extensions.Hosting`), unified `Theme.xaml`, and bilingual `ResourceDictionary` localization.

---

## Engineering Highlights

- **Atomic Transactions:** All stock balance updates and `StockMovement` inserts execute inside a single database transaction.
- **Negative Inventory Prevention:** Business rules and SQL check constraints block invalid stock operations (`CurrentStock >= 0`).
- **Optimistic Concurrency:** Uses `RowVersion` on `Product` to detect conflicting concurrent updates (`DbUpdateConcurrencyException`).
- **Short-Lived Contexts:** Uses `IDbContextFactory<StockFlowDbContext>` instead of a long-lived `DbContext` for safe async desktop operations.
- **Financial & Quantity Precision:** Uses `decimal(18, 2)` for prices and `decimal(18, 3)` for stock quantities.
- **Soft Delete:** Preserves historical reports and foreign-key integrity using `IsActive = false`.

---

## Screenshots

| Dashboard (English - LTR) | Dashboard (Arabic - RTL) |
|---|---|
| ![Dashboard EN](docs/screenshots/dashboard-en.png) | ![Dashboard AR](docs/screenshots/dashboard-ar.png) |

| Products Management | Stock Movements |
|---|---|
| ![Products](docs/screenshots/products.png) | ![Stock Movements](docs/screenshots/movements.png) |

---

## Getting Started

### Prerequisites
- Windows 10/11
- Visual Studio 2026 (with .NET desktop development workload)
- .NET 11 SDK
- Microsoft SQL Server Express

### Setup
1. **Clone the repository:**
   ```bash
   git clone [https://github.com/](https://github.com/)<your-username>/StockFlow.git
   cd StockFlow
   ```
2. **Verify the connection string:**
   Open `StockFlow.WPF/App.xaml.cs` and update the server name if your SQL Server Express instance differs from `.\SQLEXPRESS`:
   ```csharp
   "Server=.\\SQLEXPRESS;Database=StockFlowDb;Trusted_Connection=True;TrustServerCertificate=True;"
   ```
3. **Apply EF Core migrations:**
   Open **Package Manager Console** in Visual Studio, set **Default project** to `StockFlow.Infrastructure`, and run:
   ```powershell
   Update-Database
   ```
4. **Run the application:**
   Ensure `StockFlow.WPF` is set as the **Startup Project** and press **F5**. Initial units, a default category, and a default supplier are seeded automatically on first launch.

---

## License

This project is licensed under the [MIT License](LICENSE).
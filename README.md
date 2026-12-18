# StockFlow

**A modern, production-grade inventory management system built with WPF, clean architecture, and comprehensive i18n support.**

[![.NET](https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![WPF](https://img.shields.io/badge/WPF-Desktop-0078D4?logo=windows&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/)
[![EF Core](https://img.shields.io/badge/EF%20Core-11-512BD4?logo=nuget&logoColor=white)](https://learn.microsoft.com/en-us/ef/core/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-Express-CC2927?logo=microsoft-sql-server&logoColor=white)](https://www.microsoft.com/en-us/sql-server/sql-server-express)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![Languages](https://img.shields.io/badge/Languages-English%20%7C%20العربية-blue)](README.ar.md)

---

## Overview

StockFlow is a comprehensive inventory management system designed for small to medium-sized businesses. It provides real-time inventory tracking, multi-language support (English & Arabic with RTL/LTR switching), and advanced reporting capabilities. Built with a clean, layered architecture that prioritizes maintainability, testability, and scalability.

**Key Highlights:**
- 🌍 **Full Bilingual Support:** Live English/Arabic switching with automatic RTL/LTR layout adaptation
- 📊 **Rich Dashboard:** Real-time inventory metrics, low-stock alerts, recent movements, and reports
- 🏗️ **Clean Architecture:** Separation of concerns with dedicated Core, Infrastructure, and Presentation layers
- 🔒 **Data Integrity:** Soft deletes, optimistic concurrency control, atomic transactions, and comprehensive validation
- ⚡ **High Performance:** DbContextFactory pattern, AsNoTracking queries, and efficient indexes
- 🎨 **Modern UI:** Intuitive WPF interface with professional styling and responsive layouts

---

## Features

### **Dashboard**
- Real-time inventory overview: total products, categories, suppliers, low-stock alerts
- Low-stock product alerts with current/reorder levels
- Recent stock movements timeline
- Quick insights for immediate action

### **Products Management**
- Full CRUD operations with SKU, barcode, and pricing management
- Category and supplier associations
- Reorder level configuration
- Soft delete with historical preservation
- Duplicate SKU validation

### **Categories & Suppliers**
- Hierarchical category support (parent/subcategories)
- Supplier contact management
- Soft deactivation with guards (prevents deactivating if active children/products exist)
- Flexible descriptions and metadata

### **Stock Movements**
- Record purchases, sales, returns, and stock adjustments
- Atomic transactions with rollback on error
- Negative stock prevention with clear error messages
- Reference tracking and detailed notes
- Complete audit trail with movement history

### **Reports**
- Current stock level reports with cost/retail valuations
- Inventory cost analysis (total units, cost value, potential retail value)
- Exportable data for further analysis
- Real-time calculation and filtering

### **Localization (i18n)**
- **91 localized strings** covering all UI elements
- **Live language switching** without restart
- **RTL/LTR automatic adaptation** for Arabic support
- Bilingual sidebar navigation and form labels
- Dynamic resource loading via WPF ResourceDictionaries

---

## Architecture

```mermaid
graph TB
	WPF["StockFlow.WPF<br/>(Presentation)"]
	Infra["StockFlow.Infrastructure<br/>(Data Access & Services)"]
	Core["StockFlow.Core<br/>(Domain & Interfaces)"]

	WPF -->|Uses| Infra
	Infra -->|Implements| Core

	WPF --> DbFactory["IDbContextFactory<br/>StockFlowDbContext"]
	WPF --> LS["LocalizationService<br/>ToggleLanguage()"]
	WPF --> VMs["ViewModels<br/>MVVM Pattern"]

	Infra --> InventorySvc["InventoryService<br/>Atomic Transactions"]
	Infra --> DbCtx["StockFlowDbContext<br/>EF Core 11"]
	Infra --> Seeder["DatabaseSeeder<br/>Safe Initialization"]

	Core --> Entities["Entities<br/>Product, Category,<br/>Supplier, etc."]
	Core --> Interfaces["Interfaces<br/>IInventoryService"]
	Core --> Exceptions["Custom Exceptions<br/>DomainException"]

	DbCtx -->|Connects to| SQL["SQL Server Express<br/>Production Database"]

	style WPF fill:#0078D4,color:#fff
	style Infra fill:#512BD4,color:#fff
	style Core fill:#50E6FF,color:#000
	style SQL fill:#CC2927,color:#fff
```

### **Layered Design:**

**🎨 Presentation Layer (StockFlow.WPF)**
- MVVM ViewModels with `CommunityToolkit.Mvvm`
- WPF Views with modern responsive UI
- LocalizationService for i18n support
- Command bindings for event handling

**⚙️ Infrastructure Layer (StockFlow.Infrastructure)**
- EF Core DbContext with optimized queries
- InventoryService for atomic operations
- DatabaseSeeder for safe data initialization
- Repository-like data access patterns

**📋 Core Layer (StockFlow.Core)**
- Domain entities with business rules
- Interface contracts (IInventoryService, IDbContextFactory)
- Custom exceptions (DomainException, InsufficientStockException)
- Domain enums (MovementType, StockStatus)

---

## Engineering Highlights

### **Data Integrity & Concurrency**
- **Optimistic Concurrency Control:** `RowVersion` byte arrays prevent lost updates
- **Atomic Transactions:** `BeginTransactionAsync()` ensures all-or-nothing stock movements
- **Soft Deletes:** `IsActive` boolean preserves historical data for audits and reports
- **Referential Guards:** Prevents deactivating categories/suppliers with active children/products

### **Stock Movement Safety**
- **Negative Stock Prevention:** RecordMovementAsync validates balance before committing
- **Movement Type Validation:** Distinct logic for Purchase, Sale, Return, Adjustment, Opening Balance
- **Unit Cost Tracking:** Auto-fills from product cost price if not specified
- **Complete Audit Trail:** Every movement logged with timestamp, quantity, and balance snapshot

### **Performance & Scalability**
- **DbContextFactory Pattern:** Lightweight, pooled database contexts per operation
- **AsNoTracking Queries:** Read-only operations avoid change-tracking overhead
- **Strategic Indexes:** Primary keys and foreign keys optimized at database level
- **Decimal Precision:** `decimal(18, 2)` for financial accuracy in costs and prices

### **Localization Architecture**
- **WPF ResourceDictionaries:** Pure XAML, no third-party i18n framework
- **Dynamic Resource Binding:** `{DynamicResource Key}` enables runtime language swaps
- **Automatic RTL/LTR:** `MainWindow.FlowDirection` updates based on language
- **91 Localized Strings:** Comprehensive coverage of all UI text, labels, and button text

### **Validation & Error Handling**
- **Domain Exceptions:** Clear, user-friendly error messages in Arabic
- **Duplicate Prevention:** SKU uniqueness validation at save time
- **Business Rule Validation:** Self-referencing category prevention, quantity range checks
- **MessageBox Confirmations:** Critical operations (Deactivate) require explicit user consent

---

## Screenshots

![Dashboard (English)](docs/screenshots/dashboard-en.png)
*Dashboard with inventory overview and real-time metrics (English view)*

![Dashboard (Arabic)](docs/screenshots/dashboard-ar.png)
*Dashboard with RTL layout and Arabic translations*

![Products Management](docs/screenshots/products.png)
*Products CRUD with SKU validation and category assignment*

![Stock Movements](docs/screenshots/movements.png)
*Atomic stock movement recording with transaction support*

---

## Getting Started

### **Prerequisites**
- **.NET 11 SDK** ([Download](https://dotnet.microsoft.com/download))
- **SQL Server Express** ([Download](https://www.microsoft.com/en-us/sql-server/sql-server-express)) or any SQL Server 2019+
- **Visual Studio 2022** or **Visual Studio Code** (optional, can use `dotnet` CLI)

### **Setup Instructions**

#### **1. Clone the Repository**
```bash
git clone https://github.com/yourusername/StockFlow.git
cd StockFlow
```

#### **2. Update Database Connection String**
Open `StockFlow.Infrastructure/appsettings.json`:
```json
{
  "ConnectionStrings": {
	"DefaultConnection": "Server=(local)\\SQLEXPRESS;Database=StockFlowDb;Trusted_Connection=true;TrustServerCertificate=true;"
  }
}
```

**Common SQL Server instances:**
- Local SQL Server Express: `(local)\SQLEXPRESS`
- Named instance: `SERVER\INSTANCENAME`
- TCP/IP: `tcp:SERVER,1433`

#### **3. Apply Migrations**
```bash
cd StockFlow.Infrastructure
dotnet ef database update --startup-project ../StockFlow.WPF
```

Or using Package Manager Console in Visual Studio:
```powershell
Update-Database -StartupProject StockFlow.WPF
```

#### **4. Run the Application**
```bash
cd StockFlow.WPF
dotnet run
```

Or open `StockFlow.sln` in Visual Studio and press `F5`.

---

## Usage

### **Navigation**
Use the sidebar menu to navigate between modules:
- **Dashboard:** Overview and quick metrics
- **Products:** Manage inventory items
- **Categories:** Organize product categories (supports hierarchies)
- **Suppliers:** Manage vendor information
- **Stock Movements:** Record purchases, sales, returns, adjustments
- **Reports:** Generate and view inventory reports

### **Language Toggle**
Click the **"العربية / English"** button at the bottom of the sidebar to toggle between Arabic and English. The UI will instantly adapt with:
- Text translations
- Right-to-left (RTL) or Left-to-right (LTR) layout
- All form labels and buttons

### **Adding a Product**
1. Navigate to **Products**
2. Click **New / Clear** to reset the form
3. Enter **SKU** (must be unique)
4. Add **Product Name**, select **Category** and **Unit of Measure**
5. Set **Cost Price** and **Selling Price**
6. Click **Save Product**

### **Recording Stock Movement**
1. Navigate to **Stock Movements**
2. Select a **Product** from the dropdown
3. Choose **Movement Type** (Purchase, Sale, Return, Adjustment, Opening Balance)
4. Enter **Quantity** (negative allowed only for Adjustments)
5. Optionally add **Unit Cost** and **Reference #**
6. Click **Record Movement** to commit atomically

### **Deactivating Categories/Suppliers**
1. Select a category or supplier from the list
2. Click **Deactivate**
3. If there are active products/children, a warning appears
4. After confirmation, the item is soft-deleted (marked as inactive)

---

## Project Structure

```
StockFlow/
├── StockFlow.Core/                  # Domain layer
│   ├── Entities/                    # Domain objects (Product, Category, etc.)
│   ├── Enums/                       # MovementType, StockStatus
│   ├── Exceptions/                  # DomainException, InsufficientStockException
│   └── Interfaces/                  # IInventoryService, IDbContextFactory
│
├── StockFlow.Infrastructure/        # Data access & services layer
│   ├── Persistence/
│   │   ├── StockFlowDbContext.cs    # EF Core DbContext
│   │   ├── DatabaseSeeder.cs        # Initial data seeding
│   │   └── Migrations/              # EF Core migrations
│   ├── Services/
│   │   └── InventoryService.cs      # Stock movement business logic
│   └── appsettings.json             # Configuration
│
├── StockFlow.WPF/                   # Presentation layer (WPF)
│   ├── ViewModels/                  # MVVM ViewModels
│   ├── Views/                       # XAML UI views
│   ├── Resources/
│   │   ├── Strings.en.xaml          # English localization (91 strings)
│   │   ├── Strings.ar.xaml          # Arabic localization (91 strings)
│   │   └── Theme.xaml               # UI styling
│   ├── Services/
│   │   └── LocalizationService.cs   # i18n service
│   ├── App.xaml                     # Application entry
│   └── MainWindow.xaml              # Main UI window
│
├── .gitignore                       # Git ignore rules
├── LICENSE                          # MIT License
├── README.md                        # This file (English)
├── README.ar.md                     # Arabic documentation
└── docs/
	└── screenshots/                 # UI screenshots (English & Arabic)
```

---

## Database Schema Overview

### **Core Tables**

**Products**
- `Id` (PK), `SKU` (Unique), `Name`, `Description`, `CurrentStock`, `ReorderLevel`
- `CostPrice`, `SellingPrice`, `Barcode`, `RowVersion` (concurrency token)
- `CategoryId` (FK), `UnitOfMeasureId` (FK), `SupplierId` (FK, nullable)
- `IsActive`, `CreatedAt`, `UpdatedAt`

**Categories**
- `Id` (PK), `Name`, `Description`, `ParentCategoryId` (FK, nullable, self-referencing)
- `IsActive`, `CreatedAt`, `UpdatedAt`

**Suppliers**
- `Id` (PK), `Name`, `ContactPerson`, `Phone`, `Email`, `Address`
- `IsActive`, `CreatedAt`, `UpdatedAt`

**Stock Movements**
- `Id` (PK), `ProductId` (FK), `MovementType`, `Quantity`, `BalanceAfter`
- `UnitCost`, `ReferenceNumber`, `Notes`, `MovementDate`

**Units of Measure**
- `Id` (PK), `Name`, `Abbreviation`

---

## Configuration

### **appsettings.json**
```json
{
  "ConnectionStrings": {
	"DefaultConnection": "Server=(local)\\SQLEXPRESS;Database=StockFlowDb;Trusted_Connection=true;TrustServerCertificate=true;"
  }
}
```

### **Logging**
Logs are output to the console. Adjust log level in `Program.cs`:
```csharp
builder.Logging.SetMinimumLevel(LogLevel.Information);
```

---

## Development

### **Running Tests**
(If test projects are added)
```bash
dotnet test
```

### **Building Release**
```bash
dotnet build --configuration Release
```

### **Code Formatting**
Follow Microsoft C# coding conventions. Use EditorConfig (`.editorconfig`) for consistent formatting.

---

## Troubleshooting

### **Database Connection Error**
- Verify SQL Server instance name: `sqlcmd -L` to list local instances
- Check firewall allows SQL Server (default port 1433)
- Ensure `TrustServerCertificate=true;` in connection string for Express instances

### **EF Core Migration Issues**
```bash
# Reset migrations
dotnet ef database drop
dotnet ef database update
```

### **UI Not Updating on Language Change**
Ensure `{DynamicResource Key}` bindings are used (not `{StaticResource}`). Dynamic resources refresh when the ResourceDictionary changes.

---

## License

This project is licensed under the **MIT License** – see [LICENSE](LICENSE) for details.

---

## Documentation

- **[Arabic Documentation](README.ar.md)** – Complete guide in Arabic with RTL layout

---

## Roadmap

- [ ] Dark mode UI theme
- [ ] Advanced filtering and search
- [ ] Export reports to PDF/Excel
- [ ] Multi-user authentication
- [ ] Barcode scanner integration
- [ ] Mobile app (Uno Platform)
- [ ] Cloud deployment guide

---

## Contributing

Contributions are welcome! To get started:
1. Fork the repository
2. Create a feature branch: `git checkout -b feature/my-feature`
3. Commit changes: `git commit -m "Add my feature"`
4. Push to branch: `git push origin feature/my-feature`
5. Open a pull request

---

## Support

For issues, questions, or feature requests, please open a GitHub Issue or contact the development team.

---

**Made with ❤️ for inventory management excellence.**

*Last Updated: December 2026*

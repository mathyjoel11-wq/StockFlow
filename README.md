# 📦 StockFlow

StockFlow is an inventory management system developed with **C#**, **.NET** and **PostgreSQL**.

The project is designed to provide a simple and scalable solution for managing products and inventory while maintaining a clean separation between models, repositories, database access and application logic.

StockFlow is currently under active development.

## 🚀 Current Version

**StockFlow v1.4 — Stock Alerts**

## ✨ Features

### 🔐 Authentication
- User login.
- User and business identification.
- Role information.
- PostgreSQL-backed authentication.

### 📦 Product Management
- Register new products.
- List active products.
- Search products by name or code.
- Edit existing products.
- Soft-delete products by marking them as inactive.
- Products are associated with their corresponding business.

### ⚠️ Inventory Alerts
- Automatic detection of low-stock products.
- Detection of products with zero stock.
- Comparison between current stock and minimum stock.
- Automatic inventory warning displayed in the main menu.
- Detailed stock alert view.
- Inactive products are excluded from alerts.

## 🛠️ Technologies

- C#
- .NET
- PostgreSQL
- Npgsql
- SQL
- Git
- GitHub

## 🏗️ Project Structure

```text
StockFlow/
│
├── Data/
│   └── DatabaseConnection.cs
│
├── Models/
│   ├── Producto.cs
│   └── Usuario.cs
│
├── Repositories/
│   ├── ProductoRepository.cs
│   └── UsuarioRepository.cs
│
├── Program.cs
├── StockFlow.csproj
├── appsettings.example.json
├── .gitignore
└── README.md
```

## 🗄️ Database

StockFlow currently uses PostgreSQL for data persistence.

The product system stores information such as:

- Product code
- Name
- Description
- Category
- Purchase price
- Sale price
- Current stock
- Minimum stock
- Active status
- Business ownership

Sensitive database credentials are not included in the repository.

To configure the project locally, create an `appsettings.json` file based on:

```text
appsettings.example.json
```

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=stockflow;Username=postgres;Password=YOUR_PASSWORD"
  }
}
```

## ⚠️ Stock Alert System

StockFlow automatically checks inventory levels and detects products where:

```text
Current stock <= Minimum stock
```

The main menu displays a summary:

```text
⚠ INVENTORY ALERTS
🚨 1 product(s) out of stock.
⚠ 2 product(s) with low stock.
```

Users can then open the detailed alert section to identify which products require restocking.

## 🗑️ Soft Delete

Products are not permanently deleted from the database.

Instead, StockFlow changes their status:

```text
activo = FALSE
```

This preserves historical information and allows future features such as product restoration and inventory auditing.

## 🗺️ Development Roadmap

### ✅ v1.0 — Core System
- Authentication
- PostgreSQL connection
- Product registration
- Product listing

### ✅ v1.1 — Product Search
- Search by product name
- Search by product code

### ✅ v1.2 — Product Editing
- Find product by code
- Update product information
- Input validation

### ✅ v1.3 — Product Deactivation
- Soft delete
- Confirmation before deactivation
- Inactive product filtering

### ✅ v1.4 — Stock Alerts
- Minimum stock detection
- Out-of-stock detection
- Automatic alerts in the main menu
- Detailed inventory alerts

### 🔜 v1.5 — Inventory Movements
Planned features:

- Stock entries
- Stock exits
- Movement history
- Movement reasons
- Automatic stock updates
- Inventory traceability

### 🔮 Future Versions
- Categories management
- Product reactivation
- Suppliers
- Sales management
- Reports
- Dashboard
- Graphical user interface
- ASP.NET Core API
- Web interface

## 🎯 Project Goal

StockFlow started as a learning project and is evolving into a complete inventory management application.

The objective is to progressively implement real-world software development concepts including:

- Relational database design
- Repository pattern
- Authentication
- CRUD operations
- Data validation
- Inventory control
- Business logic
- Auditability
- Backend development
- Version control

Future versions will continue expanding the system toward a complete business management solution.

## 👨‍💻 Developer

**Mathias Mora**

Software Developer / Computer Engineering Student

Main technologies:

`C#` · `.NET` · `PostgreSQL` · `SQL` · `Git` · `GitHub`

---

⭐ StockFlow is actively being developed and improved with new features in each version.
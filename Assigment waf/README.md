# Online Shop: IT Peripherals and Gaming Products

An online shopping web application built with ASP.NET Core MVC and SQL Server. Customers can browse IT peripherals and gaming accessories, manage a shopping cart, and place simulated orders. Administrators can manage products, view orders, and check low stock.

Developed for ISB42403 & ISB46103 Web Application Development & Framework (UniKL MIIT, Semester OCT 2026).

---

## Table of Contents

- [Features](#features)
- [Roles](#roles)
- [Technology Stack](#technology-stack)
- [Project Structure](#project-structure)
- [Database](#database)
- [Stored Procedures](#stored-procedures)
- [Setup and Installation](#setup-and-installation)
- [Running the Project](#running-the-project)
- [Default Accounts](#default-accounts)
- [Testing](#testing)
- [Deployment](#deployment)
- [Notes and Limitations](#notes-and-limitations)
- [References](#references)

---

## Features

**Customer**

- Browse products by category
- Search, filter by category and price, and sort products
- View product details with stock availability
- Add items to a cart stored in session
- Update quantities and remove items from the cart
- Checkout with delivery details and simulated payment
- View order confirmation and order history
- Register and log in

**Administrator**

- Create, edit, and delete products, with server-side validation
- View all customer orders
- View a low-stock report
- Protected by role-based authorization, including direct URL access

**Business features**

- **Gaming setup bundles:** a discount when a keyboard, mouse, and headset are bought together
- **Low-stock alerts:** administrators see products below a stock threshold and can record restock requests

---

## Roles

| Role | Access |
|---|---|
| Guest | Home, catalogue, product details, register, login |
| Customer | Guest access, cart, checkout, order history |
| Admin | Customer access, product management, order management, low-stock report |

---

## Technology Stack

- ASP.NET Core MVC (.NET 8)
- Entity Framework Core or ADO.NET (to be confirmed with the lecturer)
- Microsoft SQL Server
- Razor Views with Bootstrap 5
- Cookie authentication with role-based authorization
- Session state for the shopping cart

---

## Project Structure

```
ShopApp/
├── Controllers/
│   ├── HomeController.cs           Home page, featured products
│   ├── ProductController.cs        Catalogue, search/filter/sort, details
│   ├── CartController.cs           Add, update, remove cart items
│   ├── CheckoutController.cs       Checkout form, simulated payment
│   ├── OrderController.cs          Confirmation, order history
│   ├── AccountController.cs        Register, login, logout
│   └── AdminController.cs          Products, orders, low stock (Admin only)
│
├── Models/
│   ├── Category.cs
│   ├── Product.cs
│   ├── Order.cs
│   ├── OrderItem.cs
│   ├── AppUser.cs
│   └── ViewModels.cs               Form models (Register, Login, Checkout, ProductForm)
│
├── Views/
│   ├── Shared/
│   │   ├── _Layout.cshtml          Navbar, footer, Bootstrap
│   │   ├── _ProductCard.cshtml     Reusable product card (partial view)
│   │   └── Error.cshtml
│   ├── Home/
│   │   └── Index.cshtml
│   ├── Product/
│   │   ├── Index.cshtml
│   │   └── Details.cshtml
│   ├── Cart/
│   │   └── Index.cshtml
│   ├── Checkout/
│   │   ├── Index.cshtml
│   │   └── Confirmation.cshtml
│   ├── Order/
│   │   └── History.cshtml
│   ├── Account/
│   │   ├── Register.cshtml
│   │   └── Login.cshtml
│   ├── Admin/
│   │   ├── Dashboard.cshtml
│   │   ├── Products.cshtml
│   │   ├── ProductForm.cshtml      Create and edit
│   │   ├── Orders.cshtml
│   │   └── LowStock.cshtml
│   ├── _ViewImports.cshtml
│   └── _ViewStart.cshtml
│
├── wwwroot/
│   ├── css/
│   │   └── site.css
│   └── img/
│       └── products/               Product images
│
├── App_Data/
│   └── Gearhub.mdf                 Local SQL Server database file
│
├── Database/
│   ├── 01_create_tables.sql
│   ├── 02_seed_users_categories.sql
│   ├── 03_seed_products.sql
│   └── 04_stored_procedures.sql
│
├── Program.cs                      Services, session, authentication, middleware
├── appsettings.json                Connection string
└── README.md
```

---

## Database

**Database name:** `Gearhub`

### Tables

| Table | Purpose |
|---|---|
| `Category` | Product categories (Keyboards, Mice, Headsets, Monitors, Gaming Accessories, etc.) |
| `Product` | Catalogue with price, stock, description, and image path |
| `Orders` | Customer orders, with date, total, and status |
| `OrderItem` | Products in each order, with quantity and the unit price paid |
| `AppUser` | Registered users and their roles |

### Schema

**Category**

| Column | Type | Constraints |
|---|---|---|
| CategoryId | INT | PRIMARY KEY, IDENTITY(1,1) |
| Name | NVARCHAR(50) | NOT NULL, UNIQUE |

**Product**

| Column | Type | Constraints |
|---|---|---|
| ProductId | INT | PRIMARY KEY, IDENTITY(1,1) |
| CategoryId | INT | NOT NULL, FOREIGN KEY → Category(CategoryId) |
| Name | NVARCHAR(100) | NOT NULL |
| Description | NVARCHAR(500) | NULL |
| Price | DECIMAL(10,2) | NOT NULL, CHECK (Price > 0) |
| StockQuantity | INT | NOT NULL, DEFAULT 0, CHECK (StockQuantity >= 0) |
| ImagePath | NVARCHAR(255) | NULL |

**AppUser**

| Column | Type | Constraints |
|---|---|---|
| UserId | INT | PRIMARY KEY, IDENTITY(1,1) |
| FullName | NVARCHAR(100) | NOT NULL |
| Email | NVARCHAR(150) | NOT NULL, UNIQUE |
| PasswordHash | NVARCHAR(255) | NOT NULL |
| Role | NVARCHAR(20) | NOT NULL, DEFAULT 'Customer', CHECK (Role IN ('Customer', 'Admin')) |
| CreatedAt | DATETIME2 | NOT NULL, DEFAULT SYSDATETIME() |

**Orders**

| Column | Type | Constraints |
|---|---|---|
| OrderId | INT | PRIMARY KEY, IDENTITY(1,1) |
| UserId | INT | NOT NULL, FOREIGN KEY → AppUser(UserId) |
| OrderDate | DATETIME2 | NOT NULL, DEFAULT SYSDATETIME() |
| TotalAmount | DECIMAL(10,2) | NOT NULL, CHECK (TotalAmount >= 0) |
| Status | NVARCHAR(20) | NOT NULL, DEFAULT 'Placed', CHECK (Status IN ('Placed', 'Paid', 'Shipped', 'Cancelled')) |

**OrderItem**

| Column | Type | Constraints |
|---|---|---|
| OrderItemId | INT | PRIMARY KEY, IDENTITY(1,1) |
| OrderId | INT | NOT NULL, FOREIGN KEY → Orders(OrderId) ON DELETE CASCADE |
| ProductId | INT | NOT NULL, FOREIGN KEY → Product(ProductId) |
| Quantity | INT | NOT NULL, CHECK (Quantity > 0) |
| UnitPrice | DECIMAL(10,2) | NOT NULL, CHECK (UnitPrice > 0) |

### Relationships

- Category → Product: one category has many products
- AppUser → Orders: one user places many orders
- Orders → OrderItem: one order has many items
- Product → OrderItem: one product appears in many order items

`UnitPrice` in `OrderItem` is stored separately from `Product.Price`, so old orders keep the price the customer paid even if the product price changes later.

### Entity Relationship Diagram

```
Category 1 ───< Product 1 ───< OrderItem >─── 1 Orders >─── 1 AppUser
 (CategoryId)   (ProductId)    (OrderId)                   (UserId)
```

---

## Stored Procedures

| Procedure | Purpose |
|---|---|
| `usp_PlaceOrder` | Checks stock, creates the order and its items, reduces stock, and returns the new OrderId, all inside a transaction |
| `usp_GetLowStockProducts` | Returns products whose stock is at or below a threshold, for the admin low-stock report |

Procedures are created in `Database/04_stored_procedures.sql` and called from the controllers.

---

## Setup and Installation

### Prerequisites

- Visual Studio 2022 with the ASP.NET and web development workload
- .NET 8 SDK
- SQL Server (Express or LocalDB)
- SQL Server Management Studio (optional, for running scripts)

### Steps

1. Clone or download the project.
2. Open `ShopApp.sln` in Visual Studio.
3. Create the database by running the scripts in `Database/` in this order:
   1. `01_create_tables.sql`
   2. `02_seed_users_categories.sql`
   3. `03_seed_products.sql`
   4. `04_stored_procedures.sql`
4. Update the connection string in `appsettings.json`:

   ```json
   "ConnectionStrings": {
     "Gearhub": "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Gearhub.mdf;Integrated Security=True;Connect Timeout=30"
   }
   ```

5. Restore NuGet packages (Visual Studio does this automatically on build).

---

## Adding Products & Images (Team Guide)

To reach **30+ distinct products**:

1. **Category IDs:** `1` = Keyboards, `2` = Mice, `3` = Headsets, `4` = Monitors, `5` = Gaming Accessories.
2. **Save Images:** Place `.jpg` or `.png` product images inside `wwwroot/img/products/` using lowercase filenames with no spaces (e.g. `keyboard-01.jpg`, `mouse-01.jpg`). Keep track of image source URLs for the report references.
3. **Add SQL Rows:** Open `Database/03_seed_products.sql` and add rows in this format:

   ```sql
   INSERT INTO dbo.Product (CategoryId, Name, Description, Price, StockQuantity, ImagePath) VALUES
   (1, 'Product Name', 'Short product description.', 299.00, 12, '/img/products/keyboard-03.jpg');
   ```

   - `Name`: max 100 chars (`''` for apostrophes)
   - `Description`: max 500 chars
   - `Price`: `> 0`
   - `StockQuantity`: `>= 0` (keep a few `<= 5` for the Low-Stock Alert report)
   - `ImagePath`: `/img/products/<filename>`

4. **Refresh Database:** Run `01_create_tables.sql` → `02_seed_users_categories.sql` → `03_seed_products.sql` → `04_stored_procedures.sql` in order on `Gearhub`.

---

## Default Accounts

| Role | Email | Password |
|---|---|---|
| Admin | admin@shop.local | Admin@123 |
| Customer | customer@shop.local | Customer@123 |

Change these passwords before the hosted version is submitted.

---

## Testing

Test cases cover:

- **Normal:** registration, login, adding to cart, checkout, viewing order history
- **Invalid:** empty required fields, negative price, checkout with quantity above stock
- **Unauthorised:** customer accessing admin URLs directly, anonymous user opening the cart

Each test records the test ID, input, expected result, actual result, and pass or fail.

---

## Deployment

The application is hosted on **[MonsterASP.NET / Somee.com]**.

**Public URL:** [insert URL here]

To deploy:

1. Publish the project from Visual Studio (right-click the project, then Publish).
2. Upload the database using the scripts in `Database/`, or restore a backup.
3. Update `appsettings.json` with the hosted connection string.
4. Test the public URL: browsing, customer login, admin functions, and simulated ordering.

After the submission deadline, do not modify the published application or database without lecturer approval.

---

## Notes and Limitations

- **Simulated payment only.** No real payment is processed. Card fields are checked for format but never charged or stored.
- **Images** are stored in `wwwroot/img/products/`, and the path is saved in `Product.ImagePath`.
- **Session cart** is cleared when the session expires or the browser closes.
- **Passwords** are hashed before storage. Plain-text passwords are never saved.
- **Data access** (EF Core or ADO.NET) must be confirmed with the lecturer.

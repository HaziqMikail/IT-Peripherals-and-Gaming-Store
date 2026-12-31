-- =============================================
-- 01_create_tables.sql
-- Creates Gearhub and all core tables
-- =============================================

IF DB_ID('Gearhub') IS NULL
BEGIN
    CREATE DATABASE Gearhub;
END
GO

USE Gearhub;
GO

-- Drop tables in dependency order if re-running
IF OBJECT_ID('dbo.OrderItem', 'U') IS NOT NULL DROP TABLE dbo.OrderItem;
IF OBJECT_ID('dbo.Orders', 'U') IS NOT NULL DROP TABLE dbo.Orders;
IF OBJECT_ID('dbo.Product', 'U') IS NOT NULL DROP TABLE dbo.Product;
IF OBJECT_ID('dbo.AppUser', 'U') IS NOT NULL DROP TABLE dbo.AppUser;
IF OBJECT_ID('dbo.Category', 'U') IS NOT NULL DROP TABLE dbo.Category;
GO

CREATE TABLE dbo.Category (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    Name       NVARCHAR(50) NOT NULL UNIQUE
);
GO

CREATE TABLE dbo.Product (
    ProductId     INT IDENTITY(1,1) PRIMARY KEY,
    CategoryId    INT NOT NULL,
    Name          NVARCHAR(100) NOT NULL,
    Description   NVARCHAR(500) NULL,
    Price         DECIMAL(10,2) NOT NULL CHECK (Price > 0),
    StockQuantity INT NOT NULL DEFAULT 0 CHECK (StockQuantity >= 0),
    ImagePath     NVARCHAR(255) NULL,
    CONSTRAINT FK_Product_Category FOREIGN KEY (CategoryId) REFERENCES dbo.Category(CategoryId)
);
GO

CREATE TABLE dbo.AppUser (
    UserId       INT IDENTITY(1,1) PRIMARY KEY,
    FullName     NVARCHAR(100) NOT NULL,
    Email        NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Role         NVARCHAR(20) NOT NULL DEFAULT 'Customer' CHECK (Role IN ('Customer', 'Admin')),
    CreatedAt    DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);
GO

CREATE TABLE dbo.Orders (
    OrderId         INT IDENTITY(1,1) PRIMARY KEY,
    UserId          INT NOT NULL,
    OrderDate       DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    TotalAmount     DECIMAL(10,2) NOT NULL CHECK (TotalAmount >= 0),
    Status          NVARCHAR(20) NOT NULL DEFAULT 'Placed' CHECK (Status IN ('Placed', 'Paid', 'Shipped', 'Cancelled')),
    DeliveryName    NVARCHAR(100) NULL,
    DeliveryAddress NVARCHAR(300) NULL,
    DeliveryPhone   NVARCHAR(30) NULL,
    CONSTRAINT FK_Orders_AppUser FOREIGN KEY (UserId) REFERENCES dbo.AppUser(UserId)
);
GO

CREATE TABLE dbo.OrderItem (
    OrderItemId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId     INT NOT NULL,
    ProductId   INT NOT NULL,
    Quantity    INT NOT NULL CHECK (Quantity > 0),
    UnitPrice   DECIMAL(10,2) NOT NULL CHECK (UnitPrice > 0),
    CONSTRAINT FK_OrderItem_Orders  FOREIGN KEY (OrderId) REFERENCES dbo.Orders(OrderId) ON DELETE CASCADE,
    CONSTRAINT FK_OrderItem_Product FOREIGN KEY (ProductId) REFERENCES dbo.Product(ProductId)
);
GO

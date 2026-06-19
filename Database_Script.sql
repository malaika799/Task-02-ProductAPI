/* =====================================================================
   ProductDB - Database Creation Script
   Task 2 : Backend API Development | Malaika Shehzadi
   Run this script in SQL Server Management Studio (SSMS) ONLY IF you
   prefer creating the database manually instead of using
   "Update-Database" (EF Core Migrations) from Visual Studio.

   If you plan to use EF Core Migrations (recommended, see README),
   you do NOT need to run this script — just create an empty
   "ProductDB" database (or let EF create it) and run Update-Database.
   ===================================================================== */

USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'ProductDB')
BEGIN
    CREATE DATABASE ProductDB;
END
GO

USE ProductDB;
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Products')
BEGIN
    CREATE TABLE Products (
        ProductId   INT IDENTITY(1,1) PRIMARY KEY,
        Name        NVARCHAR(150)   NOT NULL,
        Description NVARCHAR(500)   NULL,
        Price       DECIMAL(18,2)   NOT NULL,
        Quantity    INT             NOT NULL,
        Category    NVARCHAR(100)   NULL,
        IsActive    BIT             NOT NULL DEFAULT(1),
        CreatedAt   DATETIME2       NOT NULL DEFAULT(GETDATE()),
        UpdatedAt   DATETIME2       NULL
    );

    CREATE INDEX IX_Products_Name ON Products(Name);
END
GO

-- Seed sample data (only if table is empty)
IF NOT EXISTS (SELECT * FROM Products)
BEGIN
    INSERT INTO Products (Name, Description, Price, Quantity, Category, IsActive, CreatedAt)
    VALUES
    ('Wireless Mouse', 'Ergonomic wireless mouse with USB receiver', 1499.00, 50, 'Electronics', 1, GETDATE()),
    ('Mechanical Keyboard', 'RGB backlit mechanical keyboard, blue switches', 4999.00, 30, 'Electronics', 1, GETDATE()),
    ('Notebook A5', '200-page ruled notebook', 150.00, 200, 'Stationery', 1, GETDATE());
END
GO

SELECT * FROM Products;
GO

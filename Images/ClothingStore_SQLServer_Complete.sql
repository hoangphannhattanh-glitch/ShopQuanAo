
-- SQL Server version of ClothingStore (with sample data)
-- Created for SSMS. User requested sample name: Hoàng Phan Nhật Tân
-- Run in SSMS: Open this file -> Execute (F5)

-- Drop database if exists (SQL Server)
IF DB_ID(N'ClothingStore') IS NOT NULL
BEGIN
    ALTER DATABASE ClothingStore SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ClothingStore;
END
GO

-- Create database
CREATE DATABASE ClothingStore;
GO

USE ClothingStore;
GO

-- 1. Categories
CREATE TABLE Categories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL
);
GO

-- 2. Products
CREATE TABLE Products (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(150) NOT NULL,
    Price DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    Description NVARCHAR(255) NULL,
    ImageURL NVARCHAR(255) NULL,
    CategoryID INT NULL,
    Gender NVARCHAR(10) NULL,       -- 'Nam' / 'Nữ' / 'Unisex'
    Material NVARCHAR(50) NULL,
    Brand NVARCHAR(50) NULL,
    CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
);
GO

-- 3. Colors
CREATE TABLE Colors (
    ColorID INT IDENTITY(1,1) PRIMARY KEY,
    ColorName NVARCHAR(50) NOT NULL
);
GO

-- 4. Sizes
CREATE TABLE Sizes (
    SizeID INT IDENTITY(1,1) PRIMARY KEY,
    SizeValue NVARCHAR(50) NOT NULL
);
GO

-- 5. ProductStock (inventory by product/color/size)
CREATE TABLE ProductStock (
    ProductStockID INT IDENTITY(1,1) PRIMARY KEY,
    ProductID INT NOT NULL,
    ColorID INT NOT NULL,
    SizeID INT NOT NULL,
    Quantity INT NOT NULL DEFAULT 0,
    CONSTRAINT FK_ProductStock_Products FOREIGN KEY (ProductID) REFERENCES Products(ProductID),
    CONSTRAINT FK_ProductStock_Colors FOREIGN KEY (ColorID) REFERENCES Colors(ColorID),
    CONSTRAINT FK_ProductStock_Sizes FOREIGN KEY (SizeID) REFERENCES Sizes(SizeID)
);
GO

-- 6. InventoryLog
CREATE TABLE InventoryLog (
    LogID INT IDENTITY(1,1) PRIMARY KEY,
    ProductStockID INT NOT NULL,
    QuantityAdded BIGINT NOT NULL,
    DateAdded DATETIME NOT NULL DEFAULT GETDATE(),
    SupplierID INT NULL,
    UserID INT NULL,
    CONSTRAINT FK_InventoryLog_ProductStock FOREIGN KEY (ProductStockID) REFERENCES ProductStock(ProductStockID)
);
GO

-- 7. Users
CREATE TABLE Users (
    IdUser INT IDENTITY(1,1) PRIMARY KEY,
    Email NVARCHAR(100) NULL,
    PasswordHash NVARCHAR(255) NULL,
    IsAdmin BIT NOT NULL DEFAULT 0,
    IsEmailVerified BIT NOT NULL DEFAULT 0,
    TokenPassword NVARCHAR(255) NULL,
    Stt NVARCHAR(50) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    Ip NVARCHAR(50) NULL
);
GO

-- 8. AddressUser
CREATE TABLE AddressUser (
    IdAddress INT IDENTITY(1,1) PRIMARY KEY,
    IdUser INT NOT NULL,
    FullName NVARCHAR(200) NOT NULL,
    Phone NVARCHAR(20) NULL,
    Province NVARCHAR(100) NULL,
    Town NVARCHAR(100) NULL,
    Block NVARCHAR(100) NULL,
    SpecificAddress NVARCHAR(200) NULL,
    CONSTRAINT FK_AddressUser_Users FOREIGN KEY (IdUser) REFERENCES Users(IdUser)
);
GO

-- 9. Orders
CREATE TABLE Orders (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NULL,
    OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
    Status INT NOT NULL DEFAULT 0,
    Price DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    Phone NVARCHAR(20) NULL,
    Block NVARCHAR(100) NULL,
    SpecificAddress NVARCHAR(200) NULL,
    Town NVARCHAR(100) NULL,
    Province NVARCHAR(100) NULL,
    FullName NVARCHAR(200) NULL,
    CONSTRAINT FK_Orders_Users FOREIGN KEY (UserID) REFERENCES Users(IdUser)
);
GO

-- 10. OrderDetails
CREATE TABLE OrderDetails (
    OrderDetailID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL DEFAULT 1,
    UnitPrice DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    Size NVARCHAR(10) NULL,
    CONSTRAINT FK_OrderDetails_Orders FOREIGN KEY (OrderID) REFERENCES Orders(OrderID),
    CONSTRAINT FK_OrderDetails_Products FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);
GO

-- 11. Payments
CREATE TABLE Payments (
    PaymentID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL,
    PaymentAmount DECIMAL(10,2) NOT NULL,
    PaymentDate DATETIME NOT NULL DEFAULT GETDATE(),
    PaymentMethod NVARCHAR(50) NULL,
    PaymentStatus NVARCHAR(50) NULL,
    TransactionID NVARCHAR(100) NULL,
    CONSTRAINT FK_Payments_Orders FOREIGN KEY (OrderID) REFERENCES Orders(OrderID)
);
GO

-- 12. ImageProducts
CREATE TABLE ImageProducts (
    IdImage INT IDENTITY(1,1) PRIMARY KEY,
    ProductsID INT NOT NULL,
    ImageURL NVARCHAR(255) NULL,
    CONSTRAINT FK_ImageProducts_Products FOREIGN KEY (ProductsID) REFERENCES Products(ProductID)
);
GO

-- ===========================
-- Sample data (Users, Categories, Products, Colors, Sizes, Stock, Order)
-- ===========================

-- Users
INSERT INTO Users (Email, PasswordHash, IsAdmin, IsEmailVerified, Stt, Ip)
VALUES ('hoangphantan@example.com', NULL, 0, 1, 'active', '127.0.0.1');
GO

-- Address for the user (Full name as requested)
INSERT INTO AddressUser (IdUser, FullName, Phone, Province, Town, Block, SpecificAddress)
VALUES (1, N'Hoàng Phan Nhật Tân', '0909123456', N'Ho Chi Minh', N'District 1', N'Block A', N'123 Nguyễn Huệ');
GO

-- Categories (sample)
INSERT INTO Categories (CategoryName) VALUES (N'Áo thun'), (N'Váy'), (N'Áo khoác');
GO

-- Colors
INSERT INTO Colors (ColorName) VALUES (N'Den'), (N'Trang'), (N'Xanh');
GO

-- Sizes
INSERT INTO Sizes (SizeValue) VALUES (N'S'), (N'M'), (N'L');
GO

-- Products (sample: Nam / Nữ / Unisex)
INSERT INTO Products (ProductName, Price, Description, ImageURL, CategoryID, Gender, Material, Brand)
VALUES 
(N'Áo thun nam cổ tròn', 199000.00, N'Chất liệu cotton co giãn', N'images/aothun_nam.jpg', 1, N'Nam', N'Cotton', N'CoolMate'),
(N'Váy hoa nữ dáng dài', 359000.00, N'Vải voan nhẹ, thoáng mát', N'images/vayhoa_nu.jpg', 2, N'Nữ', N'Voan', N'Canifa'),
(N'Hoodie Unisex oversize', 459000.00, N'Phù hợp cả nam và nữ', N'images/hoodie_uni.jpg', 3, N'Unisex', N'Nỉ', N'Routine');
GO

-- ImageProducts sample
INSERT INTO ImageProducts (ProductsID, ImageURL) VALUES (1, N'images/aothun_nam_1.jpg'), (2, N'images/vayhoa_nu_1.jpg'), (3, N'images/hoodie_uni_1.jpg');
GO

-- ProductStock sample: link product 1 + color 1 + size 2 (M)
INSERT INTO ProductStock (ProductID, ColorID, SizeID, Quantity) VALUES (1, 1, 2, 50), (2, 2, 2, 30), (3, 3, 3, 20);
GO

-- InventoryLog sample (incoming)
INSERT INTO InventoryLog (ProductStockID, QuantityAdded, DateAdded, SupplierID, UserID) VALUES (1, 50, GETDATE(), NULL, 1);
GO

-- Orders sample (for user 1)
INSERT INTO Orders (UserID, OrderDate, Status, Price, Phone, Block, SpecificAddress, Town, Province, FullName)
VALUES (1, GETDATE(), 1, 358000.00, '0909123456', 'Block A', '123 Nguyễn Huệ', N'District 1', N'Ho Chi Minh', N'Hoàng Phan Nhật Tân');
GO

-- OrderDetails sample (order 1 contains product 2 quantity 1)
INSERT INTO OrderDetails (OrderID, ProductID, Quantity, UnitPrice, Size) VALUES (1, 2, 1, 359000.00, N'M');
GO

-- Payments sample
INSERT INTO Payments (OrderID, PaymentAmount, PaymentMethod, PaymentStatus, TransactionID)
VALUES (1, 359000.00, N'COD', N'Pending', N'TXN123456');
GO

-- Final check: select counts (optional)
SELECT 'Users' AS [Table], COUNT(*) AS [Rows] FROM Users;
SELECT 'Products' AS [Table], COUNT(*) AS [Rows] FROM Products;
SELECT 'Categories' AS [Table], COUNT(*) AS [Rows] FROM Categories;
SELECT 'ProductStock' AS [Table], COUNT(*) AS [Rows] FROM ProductStock;
GO

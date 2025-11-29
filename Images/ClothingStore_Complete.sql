
-- ===============================================
-- 🚀 TẠO CƠ SỞ DỮ LIỆU BÁN QUẦN ÁO (CÓ NAM / NỮ / UNISEX)
-- ===============================================

DROP DATABASE IF EXISTS ClothingStore;
CREATE DATABASE ClothingStore CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE ClothingStore;

-- 1. Categories
CREATE TABLE Categories (
    CategoryID INT PRIMARY KEY AUTO_INCREMENT,
    CategoryName NVARCHAR(100)
);

-- 2. Products
CREATE TABLE Products (
    ProductID INT PRIMARY KEY AUTO_INCREMENT,
    ProductName NVARCHAR(150),
    Price DECIMAL(10,2),
    Description NVARCHAR(255),
    ImageURL NVARCHAR(255),
    CategoryID INT,
    Gender NVARCHAR(10),
    Material NVARCHAR(50),
    Brand NVARCHAR(50),
    FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
);

-- 3. Colors
CREATE TABLE Colors (
    ColorID INT PRIMARY KEY AUTO_INCREMENT,
    ColorName NVARCHAR(50)
);

-- 4. Sizes
CREATE TABLE Sizes (
    SizeID INT PRIMARY KEY AUTO_INCREMENT,
    SizeValue NVARCHAR(50)
);

-- 5. ProductStock
CREATE TABLE ProductStock (
    ProductStockID INT PRIMARY KEY AUTO_INCREMENT,
    ProductID INT,
    ColorID INT,
    SizeID INT,
    Quantity INT,
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID),
    FOREIGN KEY (ColorID) REFERENCES Colors(ColorID),
    FOREIGN KEY (SizeID) REFERENCES Sizes(SizeID)
);

-- 6. InventoryLog
CREATE TABLE InventoryLog (
    LogID INT PRIMARY KEY AUTO_INCREMENT,
    ProductStockID INT,
    QuantityAdded BIGINT,
    DateAdded DATETIME,
    SupplierID INT,
    UserID INT,
    FOREIGN KEY (ProductStockID) REFERENCES ProductStock(ProductStockID)
);

-- 7. Users
CREATE TABLE Users (
    IdUser INT PRIMARY KEY AUTO_INCREMENT,
    Email NVARCHAR(100),
    PasswordHash NVARCHAR(255),
    IsAdmin BIT,
    IsEmailVerified BIT,
    TokenPassword NVARCHAR(255),
    Stt NVARCHAR(50),
    CreatedAt DATETIME,
    Ip NVARCHAR(50)
);

-- 8. AddressUser
CREATE TABLE AddressUser (
    IdAddress INT PRIMARY KEY AUTO_INCREMENT,
    IdUser INT,
    FullName NVARCHAR(100),
    Phone NVARCHAR(15),
    Province NVARCHAR(100),
    Town NVARCHAR(100),
    Block NVARCHAR(100),
    SpecificAddress NVARCHAR(200),
    FOREIGN KEY (IdUser) REFERENCES Users(IdUser)
);

-- 9. Orders
CREATE TABLE Orders (
    OrderID INT PRIMARY KEY AUTO_INCREMENT,
    UserID INT,
    OrderDate DATE,
    Status INT,
    Price DECIMAL(10,2),
    Phone NVARCHAR(15),
    Block NVARCHAR(100),
    SpecificAddress NVARCHAR(200),
    Town NVARCHAR(100),
    Province NVARCHAR(100),
    FullName NVARCHAR(100),
    FOREIGN KEY (UserID) REFERENCES Users(IdUser)
);

-- 10. OrderDetails
CREATE TABLE OrderDetails (
    OrderDetailID INT PRIMARY KEY AUTO_INCREMENT,
    OrderID INT,
    ProductID INT,
    Quantity INT,
    UnitPrice DECIMAL(10,2),
    Size NVARCHAR(10),
    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID),
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);

-- 11. Payments
CREATE TABLE Payments (
    PaymentID INT PRIMARY KEY AUTO_INCREMENT,
    OrderID INT,
    PaymentAmount DECIMAL(10,2),
    PaymentDate DATETIME,
    PaymentMethod NVARCHAR(50),
    PaymentStatus NVARCHAR(50),
    TransactionID NVARCHAR(100),
    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID)
);

-- 12. ImageProducts
CREATE TABLE ImageProducts (
    IdImage INT PRIMARY KEY AUTO_INCREMENT,
    ProductsID INT,
    ImageURL NVARCHAR(255),
    FOREIGN KEY (ProductsID) REFERENCES Products(ProductID)
);

-- 13. Dữ liệu mẫu
INSERT INTO Categories (CategoryName) VALUES 
('Áo thun'), 
('Váy'), 
('Áo khoác');

INSERT INTO Products (ProductName, Price, Description, ImageURL, CategoryID, Gender, Material, Brand) VALUES
('Áo thun nam cổ tròn', 199000, 'Chất liệu cotton co giãn', 'images/aothun_nam.jpg', 1, 'Nam', 'Cotton', 'CoolMate'),
('Váy hoa nữ dáng dài', 359000, 'Vải voan nhẹ, thoáng mát', 'images/vayhoa_nu.jpg', 2, 'Nữ', 'Voan', 'Canifa'),
('Áo khoác Unisex oversize', 459000, 'Phù hợp cả nam và nữ', 'images/aokhoac_uni.jpg', 3, 'Unisex', 'Nỉ', 'Routine');

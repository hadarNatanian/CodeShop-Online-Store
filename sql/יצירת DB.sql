CREATE DATABASE CodeShopDB;
GO

USE CodeShopDB;
GO

CREATE TABLE Categories (
    CategoryID INT IDENTITY PRIMARY KEY,
    CategoryName NVARCHAR(50) NOT NULL
);

CREATE TABLE Companies (
    CompanyID INT IDENTITY PRIMARY KEY,
    CompanyName NVARCHAR(50) NOT NULL
);

CREATE TABLE Products (
    ProductID INT IDENTITY PRIMARY KEY,
    ProductName NVARCHAR(100) NOT NULL,
    CategoryID INT FOREIGN KEY REFERENCES Categories(CategoryID),
    CompanyID INT FOREIGN KEY REFERENCES Companies(CompanyID),
    Description NVARCHAR(500),
    Price DECIMAL(10,2) NOT NULL,
    Image NVARCHAR(200),
    LastUpdateDate DATE DEFAULT GETDATE()
);

CREATE TABLE Customers (
    CustomerID INT IDENTITY PRIMARY KEY,
    CustomerName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20),
    Email NVARCHAR(100) UNIQUE NOT NULL,
    BirthDate DATE
);

CREATE TABLE Purchases (
    PurchaseID INT IDENTITY PRIMARY KEY,
    CustomerID INT FOREIGN KEY REFERENCES Customers(CustomerID),
    PurchaseDate DATE DEFAULT GETDATE(),
    TotalAmount DECIMAL(10,2) DEFAULT 0, -- נעדכן אותו מהקוד או בטריגר
    Note NVARCHAR(200)
);

CREATE TABLE PurchaseDetails (
    PurchaseDetailID INT IDENTITY PRIMARY KEY,
    PurchaseID INT FOREIGN KEY REFERENCES Purchases(PurchaseID),
    ProductID INT FOREIGN KEY REFERENCES Products(ProductID),
    Quantity INT CHECK (Quantity > 0)
);
ALTER TABLE Purchases
ADD IsOpen BIT NOT NULL DEFAULT 1;


ALTER TABLE PurchaseDetails
DROP CONSTRAINT CK__PurchaseD__Quant__4CA06362; 

ALTER TABLE PurchaseDetails
DROP COLUMN Quantity;
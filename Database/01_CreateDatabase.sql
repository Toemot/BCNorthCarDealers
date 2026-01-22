-- ============================================
-- BCNorthCarDealer Database Creation Script
-- Created: January 22, 2026
-- ============================================

-- Create Database
USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = N'BCNorthCarDealerDB')
BEGIN
    ALTER DATABASE BCNorthCarDealerDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE BCNorthCarDealerDB;
END
GO

CREATE DATABASE BCNorthCarDealerDB;
GO

USE BCNorthCarDealerDB;
GO

-- ============================================
-- Create Tables
-- ============================================

-- Dealers Table
CREATE TABLE Dealers (
    DealerId INT IDENTITY(1,1) PRIMARY KEY,
    DealerName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Phone NVARCHAR(20) NULL,
    Address NVARCHAR(200) NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- Cars Table
CREATE TABLE Cars (
    CarId INT IDENTITY(1,1) PRIMARY KEY,
    Make NVARCHAR(50) NOT NULL,
    Model NVARCHAR(50) NOT NULL,
    Year INT NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    VIN NVARCHAR(17) NOT NULL UNIQUE,
    Color NVARCHAR(30) NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Available',
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT CHK_Cars_Status CHECK (Status IN ('Available', 'Sold', 'Reserved'))
);
GO

-- Customers Table
CREATE TABLE Customers (
    CustomerId INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Phone NVARCHAR(20) NULL,
    Address NVARCHAR(200) NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- DealerInventory Table (Links Cars to Dealers)
CREATE TABLE DealerInventory (
    InventoryId INT IDENTITY(1,1) PRIMARY KEY,
    DealerId INT NOT NULL,
    CarId INT NOT NULL,
    DateAdded DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_DealerInventory_Dealer FOREIGN KEY (DealerId) REFERENCES Dealers(DealerId),
    CONSTRAINT FK_DealerInventory_Car FOREIGN KEY (CarId) REFERENCES Cars(CarId),
    CONSTRAINT UQ_DealerInventory_Car UNIQUE (CarId) -- Each car can only be at one dealer
);
GO

-- Sales Table (Links Customers, Cars, and Dealers)
CREATE TABLE Sales (
    SaleId INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,
    CarId INT NOT NULL,
    DealerId INT NOT NULL,
    SalePrice DECIMAL(18,2) NOT NULL,
    SaleDate DATETIME NOT NULL DEFAULT GETDATE(),
    PaymentMethod NVARCHAR(50) NULL,
    Notes NVARCHAR(500) NULL,
    CONSTRAINT FK_Sales_Customer FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId),
    CONSTRAINT FK_Sales_Car FOREIGN KEY (CarId) REFERENCES Cars(CarId),
    CONSTRAINT FK_Sales_Dealer FOREIGN KEY (DealerId) REFERENCES Dealers(DealerId),
    CONSTRAINT UQ_Sales_Car UNIQUE (CarId) -- Each car can only be sold once
);
GO

-- AuditLog Table (Tracks Sales changes only)
CREATE TABLE AuditLog (
    AuditId INT IDENTITY(1,1) PRIMARY KEY,
    TableName NVARCHAR(50) NOT NULL,
    RecordId INT NOT NULL,
    Action NVARCHAR(20) NOT NULL,
    OldValues NVARCHAR(MAX) NULL,
    NewValues NVARCHAR(MAX) NULL,
    ChangedBy NVARCHAR(100) NULL,
    ChangedDate DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT CHK_AuditLog_Action CHECK (Action IN ('INSERT', 'UPDATE', 'DELETE'))
);
GO

-- ============================================
-- Create Indexes for Performance
-- ============================================

CREATE INDEX IX_Cars_Make ON Cars(Make);
CREATE INDEX IX_Cars_Status ON Cars(Status);
CREATE INDEX IX_Cars_IsActive ON Cars(IsActive);

CREATE INDEX IX_Customers_Email ON Customers(Email);
CREATE INDEX IX_Customers_IsActive ON Customers(IsActive);

CREATE INDEX IX_Dealers_IsActive ON Dealers(IsActive);

CREATE INDEX IX_DealerInventory_DealerId ON DealerInventory(DealerId);
CREATE INDEX IX_DealerInventory_CarId ON DealerInventory(CarId);

CREATE INDEX IX_Sales_CustomerId ON Sales(CustomerId);
CREATE INDEX IX_Sales_DealerId ON Sales(DealerId);
CREATE INDEX IX_Sales_SaleDate ON Sales(SaleDate);

CREATE INDEX IX_AuditLog_TableName ON AuditLog(TableName);
CREATE INDEX IX_AuditLog_ChangedDate ON AuditLog(ChangedDate);

GO

PRINT 'Database and tables created successfully!';
GO

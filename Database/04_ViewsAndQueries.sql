-- ============================================
-- BCNorthCarDealer Useful Queries
-- Created: January 22, 2026
-- ============================================

USE BCNorthCarDealerDB;
GO

-- ============================================
-- View: Available Cars by Dealer
-- ============================================

CREATE OR ALTER VIEW vw_AvailableCarsByDealer AS
SELECT 
    d.DealerId,
    d.DealerName,
    c.CarId,
    c.Make,
    c.Model,
    c.Year,
    c.Price,
    c.Color,
    c.VIN
FROM Cars c
INNER JOIN DealerInventory di ON c.CarId = di.CarId
INNER JOIN Dealers d ON di.DealerId = d.DealerId
WHERE c.Status = 'Available' 
  AND c.IsActive = 1
  AND d.IsActive = 1;
GO

-- ============================================
-- View: Sales History with Details
-- ============================================

CREATE OR ALTER VIEW vw_SalesHistory AS
SELECT 
    s.SaleId,
    s.SaleDate,
    c.FirstName + ' ' + c.LastName AS CustomerName,
    c.Email AS CustomerEmail,
    d.DealerName,
    car.Make + ' ' + car.Model + ' (' + CAST(car.Year AS VARCHAR) + ')' AS CarDescription,
    car.VIN,
    car.Color,
    s.SalePrice,
    s.PaymentMethod,
    s.Notes
FROM Sales s
INNER JOIN Customers c ON s.CustomerId = c.CustomerId
INNER JOIN Dealers d ON s.DealerId = d.DealerId
INNER JOIN Cars car ON s.CarId = car.CarId;
GO

-- ============================================
-- View: Customer Purchase Summary
-- ============================================

CREATE OR ALTER VIEW vw_CustomerPurchaseSummary AS
SELECT 
    c.CustomerId,
    c.FirstName + ' ' + c.LastName AS CustomerName,
    c.Email,
    COUNT(s.SaleId) AS TotalPurchases,
    ISNULL(SUM(s.SalePrice), 0) AS TotalSpent,
    MAX(s.SaleDate) AS LastPurchaseDate
FROM Customers c
LEFT JOIN Sales s ON c.CustomerId = s.CustomerId
WHERE c.IsActive = 1
GROUP BY c.CustomerId, c.FirstName, c.LastName, c.Email;
GO

-- ============================================
-- View: Dealer Sales Summary
-- ============================================

CREATE OR ALTER VIEW vw_DealerSalesSummary AS
SELECT 
    d.DealerId,
    d.DealerName,
    COUNT(s.SaleId) AS TotalSales,
    ISNULL(SUM(s.SalePrice), 0) AS TotalRevenue,
    ISNULL(AVG(s.SalePrice), 0) AS AverageSalePrice,
    (SELECT COUNT(*) FROM DealerInventory di 
     INNER JOIN Cars c ON di.CarId = c.CarId 
     WHERE di.DealerId = d.DealerId AND c.Status = 'Available' AND c.IsActive = 1) AS AvailableCars
FROM Dealers d
LEFT JOIN Sales s ON d.DealerId = s.DealerId
WHERE d.IsActive = 1
GROUP BY d.DealerId, d.DealerName;
GO

-- ============================================
-- Sample Queries
-- ============================================

-- Query 1: List all available cars
PRINT 'Available Cars by Dealer:';
SELECT * FROM vw_AvailableCarsByDealer ORDER BY DealerName, Make, Model;

-- Query 2: Sales history
PRINT '';
PRINT 'Sales History:';
SELECT * FROM vw_SalesHistory ORDER BY SaleDate DESC;

-- Query 3: Customer purchase summary
PRINT '';
PRINT 'Customer Purchase Summary:';
SELECT * FROM vw_CustomerPurchaseSummary ORDER BY TotalSpent DESC;

-- Query 4: Dealer performance
PRINT '';
PRINT 'Dealer Sales Summary:';
SELECT * FROM vw_DealerSalesSummary ORDER BY TotalRevenue DESC;

-- Query 5: Find customers who bought from multiple dealers
PRINT '';
PRINT 'Customers Who Bought from Multiple Dealers:';
SELECT 
    c.FirstName + ' ' + c.LastName AS CustomerName,
    COUNT(DISTINCT s.DealerId) AS DealerCount,
    COUNT(s.SaleId) AS TotalPurchases
FROM Customers c
INNER JOIN Sales s ON c.CustomerId = s.CustomerId
GROUP BY c.CustomerId, c.FirstName, c.LastName
HAVING COUNT(DISTINCT s.DealerId) > 1;

-- Query 6: Monthly sales report
PRINT '';
PRINT 'Monthly Sales Report:';
SELECT 
    FORMAT(SaleDate, 'yyyy-MM') AS SaleMonth,
    COUNT(*) AS TotalSales,
    SUM(SalePrice) AS TotalRevenue
FROM Sales
GROUP BY FORMAT(SaleDate, 'yyyy-MM')
ORDER BY SaleMonth;

GO

PRINT '';
PRINT 'Views and sample queries created successfully!';
GO

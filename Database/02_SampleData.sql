-- ============================================
-- BCNorthCarDealer Sample Data Script
-- Created: January 22, 2026
-- ============================================

USE BCNorthCarDealerDB;
GO

-- ============================================
-- Insert Dealers (3 records)
-- ============================================

INSERT INTO Dealers (DealerName, Email, Phone, Address) VALUES
('BC North Vancouver Motors', 'sales@bcnorthvan.com', '604-555-0101', '1234 Marine Drive, North Vancouver, BC V7P 1S8'),
('BC North Surrey Auto', 'info@bcnorthsurrey.com', '604-555-0202', '5678 King George Blvd, Surrey, BC V3T 2X5'),
('BC North Richmond Cars', 'contact@bcnorthrichmond.com', '604-555-0303', '9012 Westminster Hwy, Richmond, BC V6X 1A8');

GO

-- ============================================
-- Insert Cars (30 records)
-- ============================================

INSERT INTO Cars (Make, Model, Year, Price, VIN, Color, Status) VALUES
-- Toyota (4 cars)
('Toyota', 'Camry', 2024, 32500.00, '1HGBH41JXMN109186', 'Silver', 'Available'),
('Toyota', 'RAV4', 2023, 38900.00, '2T1BURHE5JC073205', 'White', 'Available'),
('Toyota', 'Corolla', 2024, 25800.00, '5YFBURHE7JP123456', 'Blue', 'Sold'),
('Toyota', 'Highlander', 2025, 52000.00, 'JTDKN3DU5A0123789', 'Black', 'Available'),

-- Honda (4 cars)
('Honda', 'Civic', 2024, 28500.00, '19XFC2F59NE012345', 'Red', 'Available'),
('Honda', 'CR-V', 2023, 36700.00, '7FARW2H59NE067890', 'Gray', 'Sold'),
('Honda', 'Accord', 2024, 34200.00, '1HGCV1F34NA098765', 'White', 'Available'),
('Honda', 'Pilot', 2025, 48500.00, '5FNYF6H97NB111222', 'Blue', 'Reserved'),

-- Ford (4 cars)
('Ford', 'F-150', 2024, 55000.00, '1FTFW1E50NFA12345', 'Black', 'Available'),
('Ford', 'Escape', 2023, 34500.00, '1FMCU9G65NUA67890', 'Silver', 'Sold'),
('Ford', 'Mustang', 2024, 42000.00, '1FA6P8TH5N5123456', 'Red', 'Available'),
('Ford', 'Explorer', 2025, 58000.00, '1FM5K8D8XNGA98765', 'White', 'Available'),

-- Chevrolet (3 cars)
('Chevrolet', 'Silverado', 2024, 52500.00, '3GCUYDED8NG234567', 'Gray', 'Available'),
('Chevrolet', 'Equinox', 2023, 32000.00, '2GNAXUEV0N6345678', 'Blue', 'Sold'),
('Chevrolet', 'Malibu', 2024, 27500.00, '1G1ZD5ST8NF456789', 'Black', 'Available'),

-- BMW (3 cars)
('BMW', '3 Series', 2024, 48000.00, 'WBA5R1C55NA567890', 'White', 'Available'),
('BMW', 'X5', 2023, 72000.00, '5UXCR6C08N9L12345', 'Black', 'Sold'),
('BMW', 'X3', 2025, 58500.00, '5UX53DP09N9M67890', 'Blue', 'Available'),

-- Mercedes (3 cars)
('Mercedes-Benz', 'C-Class', 2024, 52000.00, 'W1KWF8DB5NR123456', 'Silver', 'Available'),
('Mercedes-Benz', 'GLC', 2023, 58000.00, 'W1N0G8EB7NF234567', 'White', 'Sold'),
('Mercedes-Benz', 'E-Class', 2025, 68000.00, 'W1KZF8KB0NA345678', 'Black', 'Available'),

-- Nissan (3 cars)
('Nissan', 'Altima', 2024, 28000.00, '1N4BL4BV5NN456789', 'Gray', 'Available'),
('Nissan', 'Rogue', 2023, 33500.00, 'JN8AT3BB5NW567890', 'Red', 'Sold'),
('Nissan', 'Maxima', 2025, 42000.00, '1N4AA6CV0NC678901', 'Blue', 'Available'),

-- Hyundai (2 cars)
('Hyundai', 'Sonata', 2024, 29500.00, '5NPE34AF8NH789012', 'White', 'Available'),
('Hyundai', 'Tucson', 2023, 34000.00, 'KM8J33A49NU890123', 'Silver', 'Sold'),

-- Kia (2 cars)
('Kia', 'Sorento', 2024, 38000.00, '5XYPG4A51NG901234', 'Black', 'Available'),
('Kia', 'Sportage', 2025, 35500.00, 'KNDPM3AC8N7012345', 'Red', 'Available'),

-- Volkswagen (2 cars)
('Volkswagen', 'Tiguan', 2024, 32500.00, '3VV3B7AX5NM123456', 'Gray', 'Available'),
('Volkswagen', 'Atlas', 2023, 45000.00, '1V2KR2CA8NC234567', 'White', 'Sold');

GO

-- ============================================
-- Insert Customers (10 records)
-- ============================================

INSERT INTO Customers (FirstName, LastName, Email, Phone, Address) VALUES
('James', 'Wilson', 'james.wilson@email.com', '604-555-1001', '123 Oak Street, Vancouver, BC V6B 2W2'),
('Sarah', 'Chen', 'sarah.chen@email.com', '604-555-1002', '456 Maple Avenue, Burnaby, BC V5H 3N4'),
('Michael', 'Thompson', 'michael.t@email.com', '604-555-1003', '789 Pine Road, Surrey, BC V3R 5K1'),
('Emily', 'Patel', 'emily.patel@email.com', '604-555-1004', '321 Cedar Lane, Richmond, BC V6Y 2B8'),
('David', 'Kim', 'david.kim@email.com', '604-555-1005', '654 Birch Boulevard, Coquitlam, BC V3K 6E2'),
('Jennifer', 'Singh', 'jennifer.singh@email.com', '604-555-1006', '987 Spruce Way, New Westminster, BC V3M 4T7'),
('Robert', 'Lee', 'robert.lee@email.com', '604-555-1007', '147 Elm Street, Delta, BC V4C 3H9'),
('Michelle', 'Brown', 'michelle.brown@email.com', '604-555-1008', '258 Willow Drive, Langley, BC V2Y 1M5'),
('Christopher', 'Nguyen', 'chris.nguyen@email.com', '604-555-1009', '369 Aspen Court, Abbotsford, BC V2S 8G3'),
('Amanda', 'Garcia', 'amanda.garcia@email.com', '604-555-1010', '741 Redwood Place, White Rock, BC V4B 4P6');

GO

-- ============================================
-- Assign Cars to Dealer Inventory
-- ============================================

-- BC North Vancouver Motors (Dealer 1) - 10 cars
INSERT INTO DealerInventory (DealerId, CarId) VALUES
(1, 1), (1, 2), (1, 3), (1, 4), (1, 5),
(1, 6), (1, 7), (1, 8), (1, 9), (1, 10);

-- BC North Surrey Auto (Dealer 2) - 10 cars
INSERT INTO DealerInventory (DealerId, CarId) VALUES
(2, 11), (2, 12), (2, 13), (2, 14), (2, 15),
(2, 16), (2, 17), (2, 18), (2, 19), (2, 20);

-- BC North Richmond Cars (Dealer 3) - 10 cars
INSERT INTO DealerInventory (DealerId, CarId) VALUES
(3, 21), (3, 22), (3, 23), (3, 24), (3, 25),
(3, 26), (3, 27), (3, 28), (3, 29), (3, 30);

GO

-- ============================================
-- Insert Sales Records (10 sales showing various scenarios)
-- ============================================

-- Scenario 1: James Wilson buys 3 cars from 3 different dealers
INSERT INTO Sales (CustomerId, CarId, DealerId, SalePrice, SaleDate, PaymentMethod, Notes) VALUES
(1, 3, 1, 24500.00, '2025-06-15', 'Finance', 'Trade-in discount applied'),
(1, 17, 2, 68000.00, '2025-08-20', 'Cash', 'Returning customer - premium package'),
(1, 23, 3, 32000.00, '2025-11-10', 'Finance', 'Extended warranty purchased');

-- Scenario 2: Sarah Chen buys 2 cars from the same dealer (Dealer 1)
INSERT INTO Sales (CustomerId, CarId, DealerId, SalePrice, SaleDate, PaymentMethod, Notes) VALUES
(2, 6, 1, 35500.00, '2025-07-22', 'Lease', 'Family vehicle'),
(2, 10, 1, 33000.00, '2025-09-05', 'Finance', 'Second family car');

-- Scenario 3: Other customers making individual purchases
INSERT INTO Sales (CustomerId, CarId, DealerId, SalePrice, SaleDate, PaymentMethod, Notes) VALUES
(3, 14, 2, 30500.00, '2025-05-18', 'Cash', 'First-time buyer discount'),
(4, 20, 2, 56000.00, '2025-10-30', 'Finance', 'Company car'),
(5, 26, 3, 33500.00, '2025-04-12', 'Lease', 'Loyalty discount applied'),
(6, 24, 3, 28500.00, '2025-12-01', 'Cash', 'Year-end sale'),
(7, 30, 3, 43500.00, '2025-08-28', 'Finance', 'Navigation upgrade included');

GO

-- ============================================
-- Verify Data
-- ============================================

PRINT 'Sample data inserted successfully!';
PRINT '';
PRINT 'Summary:';

SELECT 'Dealers' AS TableName, COUNT(*) AS RecordCount FROM Dealers
UNION ALL
SELECT 'Cars', COUNT(*) FROM Cars
UNION ALL
SELECT 'Customers', COUNT(*) FROM Customers
UNION ALL
SELECT 'DealerInventory', COUNT(*) FROM DealerInventory
UNION ALL
SELECT 'Sales', COUNT(*) FROM Sales;

GO

-- Show sales summary
PRINT '';
PRINT 'Sales Summary by Customer:';

SELECT 
    c.FirstName + ' ' + c.LastName AS CustomerName,
    COUNT(s.SaleId) AS TotalPurchases,
    SUM(s.SalePrice) AS TotalSpent
FROM Customers c
LEFT JOIN Sales s ON c.CustomerId = s.CustomerId
GROUP BY c.CustomerId, c.FirstName, c.LastName
ORDER BY TotalPurchases DESC;

GO

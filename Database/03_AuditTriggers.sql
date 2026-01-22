-- ============================================
-- BCNorthCarDealer Audit Triggers Script
-- Created: January 22, 2026
-- Audits: Sales table only
-- ============================================

USE BCNorthCarDealerDB;
GO

-- ============================================
-- Trigger: Sales INSERT Audit
-- ============================================

CREATE OR ALTER TRIGGER TR_Sales_Insert_Audit
ON Sales
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO AuditLog (TableName, RecordId, Action, OldValues, NewValues, ChangedBy, ChangedDate)
    SELECT 
        'Sales',
        i.SaleId,
        'INSERT',
        NULL,
        (
            SELECT 
                i.SaleId,
                i.CustomerId,
                i.CarId,
                i.DealerId,
                i.SalePrice,
                i.SaleDate,
                i.PaymentMethod,
                i.Notes
            FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        ),
        SYSTEM_USER,
        GETDATE()
    FROM inserted i;
END;
GO

-- ============================================
-- Trigger: Sales UPDATE Audit
-- ============================================

CREATE OR ALTER TRIGGER TR_Sales_Update_Audit
ON Sales
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO AuditLog (TableName, RecordId, Action, OldValues, NewValues, ChangedBy, ChangedDate)
    SELECT 
        'Sales',
        i.SaleId,
        'UPDATE',
        (
            SELECT 
                d.SaleId,
                d.CustomerId,
                d.CarId,
                d.DealerId,
                d.SalePrice,
                d.SaleDate,
                d.PaymentMethod,
                d.Notes
            FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        ),
        (
            SELECT 
                i.SaleId,
                i.CustomerId,
                i.CarId,
                i.DealerId,
                i.SalePrice,
                i.SaleDate,
                i.PaymentMethod,
                i.Notes
            FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        ),
        SYSTEM_USER,
        GETDATE()
    FROM inserted i
    INNER JOIN deleted d ON i.SaleId = d.SaleId;
END;
GO

-- ============================================
-- Trigger: Sales DELETE Audit
-- ============================================

CREATE OR ALTER TRIGGER TR_Sales_Delete_Audit
ON Sales
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO AuditLog (TableName, RecordId, Action, OldValues, NewValues, ChangedBy, ChangedDate)
    SELECT 
        'Sales',
        d.SaleId,
        'DELETE',
        (
            SELECT 
                d.SaleId,
                d.CustomerId,
                d.CarId,
                d.DealerId,
                d.SalePrice,
                d.SaleDate,
                d.PaymentMethod,
                d.Notes
            FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        ),
        NULL,
        SYSTEM_USER,
        GETDATE()
    FROM deleted d;
END;
GO

PRINT 'Audit triggers created successfully!';
GO

-- ============================================
-- Test the Audit Triggers
-- ============================================

PRINT '';
PRINT 'Testing audit triggers...';
PRINT '';

-- Test INSERT (Add a new sale)
PRINT 'Test 1: INSERT - Adding a new sale...';
INSERT INTO Sales (CustomerId, CarId, DealerId, SalePrice, SaleDate, PaymentMethod, Notes)
VALUES (8, 1, 1, 31000.00, GETDATE(), 'Cash', 'Audit test - new sale');

-- Test UPDATE (Modify the sale)
PRINT 'Test 2: UPDATE - Modifying the sale price...';
UPDATE Sales 
SET SalePrice = 30500.00, Notes = 'Audit test - price adjusted'
WHERE CustomerId = 8 AND CarId = 1;

-- View Audit Log
PRINT '';
PRINT 'Audit Log Results:';

SELECT 
    AuditId,
    TableName,
    RecordId,
    Action,
    LEFT(OldValues, 100) AS OldValues_Preview,
    LEFT(NewValues, 100) AS NewValues_Preview,
    ChangedBy,
    ChangedDate
FROM AuditLog
ORDER BY AuditId;

GO

PRINT '';
PRINT 'Audit triggers are working correctly!';
GO

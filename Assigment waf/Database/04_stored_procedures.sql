-- =============================================
-- 04_stored_procedures.sql
-- Stored procedures called from ASP.NET Core controllers
-- =============================================

USE Gearhub;
GO

-- 1. Place Order (transactional: checks stock, creates order + items, deducts stock)
CREATE OR ALTER PROCEDURE dbo.usp_PlaceOrder
    @UserId          INT,
    @TotalAmount     DECIMAL(10,2),
    @DeliveryName    NVARCHAR(100) = NULL,
    @DeliveryAddress NVARCHAR(300) = NULL,
    @DeliveryPhone   NVARCHAR(30)  = NULL,
    @ItemsJson       NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Parse JSON array: [{"ProductId":1,"Quantity":2,"UnitPrice":349.00}, ...]
        DECLARE @Items TABLE (
            ProductId INT,
            Quantity  INT,
            UnitPrice DECIMAL(10,2)
        );

        INSERT INTO @Items (ProductId, Quantity, UnitPrice)
        SELECT ProductId, Quantity, UnitPrice
        FROM OPENJSON(@ItemsJson)
        WITH (
            ProductId INT           '$.ProductId',
            Quantity  INT           '$.Quantity',
            UnitPrice DECIMAL(10,2) '$.UnitPrice'
        );

        IF NOT EXISTS (SELECT 1 FROM @Items)
        BEGIN
            THROW 50001, 'Order must contain at least one item.', 1;
        END

        -- Verify stock availability for every item
        IF EXISTS (
            SELECT 1
            FROM @Items i
            LEFT JOIN dbo.Product p ON p.ProductId = i.ProductId
            WHERE p.ProductId IS NULL OR p.StockQuantity < i.Quantity OR i.Quantity <= 0
        )
        BEGIN
            THROW 50002, 'Insufficient stock for one or more products.', 1;
        END

        -- Create order header
        INSERT INTO dbo.Orders (UserId, TotalAmount, Status, DeliveryName, DeliveryAddress, DeliveryPhone)
        VALUES (@UserId, @TotalAmount, 'Paid', @DeliveryName, @DeliveryAddress, @DeliveryPhone);

        DECLARE @NewOrderId INT = SCOPE_IDENTITY();

        -- Insert order items
        INSERT INTO dbo.OrderItem (OrderId, ProductId, Quantity, UnitPrice)
        SELECT @NewOrderId, ProductId, Quantity, UnitPrice
        FROM @Items;

        -- Deduct product stock
        UPDATE p
        SET p.StockQuantity = p.StockQuantity - i.Quantity
        FROM dbo.Product p
        INNER JOIN @Items i ON p.ProductId = i.ProductId;

        COMMIT TRANSACTION;

        SELECT @NewOrderId AS OrderId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- 2. Low-Stock Report for Admin
CREATE OR ALTER PROCEDURE dbo.usp_GetLowStockProducts
    @Threshold INT = 5
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.ProductId,
        p.CategoryId,
        c.Name AS CategoryName,
        p.Name,
        p.Description,
        p.Price,
        p.StockQuantity,
        p.ImagePath
    FROM dbo.Product p
    INNER JOIN dbo.Category c ON p.CategoryId = c.CategoryId
    WHERE p.StockQuantity <= @Threshold
    ORDER BY p.StockQuantity ASC, p.Name ASC;
END
GO

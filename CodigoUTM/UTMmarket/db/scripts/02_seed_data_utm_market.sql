SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;
BEGIN TRY
    -- Limpiar tabla (considerando FKs si existieran datos en DetalleVenta)
    DELETE FROM [dbo].[DetalleVenta];
    DELETE FROM [dbo].[Producto];
    DBCC CHECKIDENT ('[dbo].[Producto]', RESEED, 0);

    INSERT INTO [dbo].[Producto] (SKU, Nombre, Marca, Precio, Stock) VALUES
    ('7501000111200', 'Coca-Cola 600ml', 'Coca-Cola', 19.50, 100),
    ('7501000112122', 'Sabritas Sal 45g', 'Sabritas', 18.00, 50),
    ('7501000113333', 'Leche Alpura Clásica 1L', 'Alpura', 28.50, 40),
    ('7501000114444', 'Pan Blanco Bimbo Grande', 'Bimbo', 45.00, 30),
    ('7501000115555', 'Arroz SOS 1kg', 'SOS', 32.00, 60),
    ('7501000116666', 'Jabón Zote Blanco 400g', 'La Corona', 22.00, 80),
    ('7501000117777', 'Galletas Marías 170g', 'Gamesa', 15.00, 45),
    ('7501000118888', 'Atún Herdez Agua 130g', 'Herdez', 21.50, 70),
    ('7501000119999', 'Aceite Nutrioli 850ml', 'Nutrioli', 38.00, 55),
    ('7501000121212', 'Café Nescafé Clásico 42g', 'Nestlé', 35.00, 25);

    COMMIT TRANSACTION;
    PRINT 'Seed data inserted successfully.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
    RAISERROR (@ErrorMessage, 16, 1);
END CATCH

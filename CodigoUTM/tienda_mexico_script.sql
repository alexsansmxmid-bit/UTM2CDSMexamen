-- =================================================================================
-- Script para la creación y población de la base de datos TiendaMexicoDB
-- Plataforma: SQL Server Management Studio 22 (y compatibles)
-- Autor: Gemini
-- Descripción: Este script crea una base de datos para una tienda, define las
--              tablas de Productos, Venta y Detalles_Venta, establece sus
--              relaciones y las puebla con 250 productos y 500 ventas de ejemplo.
-- =================================================================================

-- Usar la base de datos 'master' para crear la nueva base de datos
USE master;
GO

-- Si la base de datos ya existe, se eliminará para empezar desde cero
IF DB_ID('TiendaMexicoDB') IS NOT NULL
BEGIN
    ALTER DATABASE TiendaMexicoDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE TiendaMexicoDB;
    PRINT 'Base de datos TiendaMexicoDB eliminada.';
END
GO

-- Crear la base de datos
CREATE DATABASE TiendaMexicoDB;
PRINT 'Base de datos TiendaMexicoDB creada.';
GO

-- Usar la nueva base de datos
USE TiendaMexicoDB;
GO

-- =================================================================================
-- Creación de Tablas
-- =================================================================================

PRINT 'Creando tablas...';

-- Tabla de Productos
CREATE TABLE Productos (
    ProductoID INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(150) NOT NULL,
    Precio DECIMAL(10, 2) NOT NULL CHECK (Precio >= 0),
    Marca NVARCHAR(100),
    SKU NVARCHAR(50) NOT NULL UNIQUE,
    Stock INT NOT NULL CHECK (Stock >= 0)
);

-- Tabla de Ventas
CREATE TABLE Venta (
    VentaID INT PRIMARY KEY IDENTITY(1,1),
    Folio AS 'VT-' + RIGHT('000000' + CAST(VentaID AS VARCHAR(6)), 6) PERSISTED, -- Folio autogenerado y persistido
    FechaVenta DATETIME NOT NULL DEFAULT GETDATE(),
    TotalProductos INT, -- Se actualizará después de insertar los detalles
    MetodoPago NVARCHAR(50) NOT NULL CHECK (MetodoPago IN ('Tarjeta de Crédito', 'Tarjeta de Débito', 'Efectivo', 'Transferencia')),
    TotalVenta DECIMAL(12, 2) -- Se actualizará después de insertar los detalles
);

-- Tabla de Detalles de Venta
CREATE TABLE Detalles_Venta (
    DetalleVentaID INT PRIMARY KEY IDENTITY(1,1),
    VentaID INT NOT NULL,
    ProductoID INT NOT NULL,
    PrecioUnitario DECIMAL(10, 2) NOT NULL,
    Cantidad INT NOT NULL CHECK (Cantidad > 0),
    TotalDetalle AS (PrecioUnitario * Cantidad) PERSISTED,
    
    -- Relaciones (Foreign Keys)
    CONSTRAINT FK_DetallesVenta_Venta FOREIGN KEY (VentaID) REFERENCES Venta(VentaID),
    CONSTRAINT FK_DetallesVenta_Producto FOREIGN KEY (ProductoID) REFERENCES Productos(ProductoID)
);

PRINT 'Tablas creadas exitosamente.';
GO

-- =================================================================================
-- Inserción de Datos de Ejemplo
-- =================================================================================

PRINT 'Insertando 250 productos de ejemplo...';

BEGIN TRANSACTION;
INSERT INTO Productos (Nombre, Marca, Precio, SKU, Stock) VALUES
('Refresco de Cola 600ml', 'Coca-Cola', 18.50, 'CC-RFC-600', 500),
('Papas Fritas Sal y Limón 170g', 'Sabritas', 45.00, 'SAB-PPL-170', 300),
('Pan Blanco Grande 680g', 'Bimbo', 42.00, 'BIM-PBG-680', 250),
('Leche Entera 1L', 'Lala', 25.50, 'LAL-LEN-1L', 400),
('Atún en Aceite 140g', 'Dolores', 22.00, 'DOL-ATA-140', 600),
('Frijoles Refritos Negros 430g', 'La Costeña', 15.00, 'LAC-FRN-430', 350),
('Pasta Dental Triple Acción 100ml', 'Colgate', 35.00, 'COL-PDT-100', 450),
('Jabón de Tocador Neutro 150g', 'Zest', 14.00, 'ZST-JTN-150', 800),
('Café Soluble 100g', 'Nescafé', 65.00, 'NES-CSL-100', 200),
('Cereal de Maíz Azucarado 500g', 'Kellogg''s', 70.00, 'KEL-CMA-500', 280),
('Galletas de Chocolate con Crema 114g', 'Oreo', 19.00, 'ORE-GCC-114', 700),
('Agua Purificada 1.5L', 'Bonafont', 12.50, 'BON-AP-1.5L', 1000),
('Yogurt de Fresa Batido 1kg', 'Danone', 48.00, 'DAN-YFB-1K', 220),
('Mayonesa con Limón 390g', 'McCormick', 38.00, 'MCC-MCL-390', 320),
('Salsa Picante Casera 360g', 'Herdez', 28.00, 'HER-SPC-360', 410),
('Detergente en Polvo 1kg', 'Ace', 55.00, 'ACE-DTP-1K', 180),
('Suavizante de Telas 850ml', 'Downy', 33.00, 'DOW-SVT-850', 290),
('Limpiador Multiusos Lavanda 1L', 'Fabuloso', 21.00, 'FAB-LML-1L', 550),
('Aceite Vegetal Comestible 1L', '1-2-3', 45.00, '123-AVC-1L', 330),
('Arroz Super Extra 1kg', 'Verde Valle', 30.00, 'VDV-ASE-1K', 480);

-- Generar 230 productos adicionales de forma aleatoria
DECLARE @i INT = 21;
WHILE @i <= 250
BEGIN
    DECLARE @NombreProducto NVARCHAR(150) = 'Producto Genérico ' + CAST(@i AS NVARCHAR(5));
    DECLARE @MarcaProducto NVARCHAR(100) = 'Marca ' + CHAR(65 + (RAND()*5));
    DECLARE @PrecioProducto DECIMAL(10,2) = 20 + (RAND() * 200);
    DECLARE @SKUProducto NVARCHAR(50) = 'SKU-GEN-' + RIGHT('000' + CAST(@i AS NVARCHAR(3)), 3);
    DECLARE @StockProducto INT = 100 + (RAND() * 900);
    
    INSERT INTO Productos (Nombre, Marca, Precio, SKU, Stock)
    VALUES (@NombreProducto, @MarcaProducto, @PrecioProducto, @SKUProducto, @StockProducto);
    
    SET @i = @i + 1;
END
COMMIT;
PRINT '250 productos insertados.';

GO

PRINT 'Simulando 500 ventas...';

-- Bucle para crear ventas y sus detalles
DECLARE @j INT = 1;
DECLARE @TotalVentasACrear INT = 500;

WHILE @j <= @TotalVentasACrear
BEGIN
    BEGIN TRANSACTION;
    
    -- 1. Insertar la venta principal
    DECLARE @MetodoPagoSeleccionado NVARCHAR(50);
    DECLARE @randPago FLOAT = RAND();
    SET @MetodoPagoSeleccionado = CASE 
        WHEN @randPago < 0.3 THEN 'Efectivo'
        WHEN @randPago < 0.6 THEN 'Tarjeta de Débito'
        WHEN @randPago < 0.9 THEN 'Tarjeta de Crédito'
        ELSE 'Transferencia'
    END;

    INSERT INTO Venta (FechaVenta, MetodoPago) VALUES (GETDATE() - (RAND()*30), @MetodoPagoSeleccionado);
    
    DECLARE @VentaIDActual INT = SCOPE_IDENTITY();
    
    -- 2. Insertar detalles de la venta
    DECLARE @TotalProductosVenta INT = 0;
    DECLARE @TotalVentaAcumulado DECIMAL(12, 2) = 0;
    DECLARE @NumDetalles INT = 1 + CAST(RAND() * 5 AS INT); -- Entre 1 y 5 productos por venta
    DECLARE @k INT = 1;
    
    WHILE @k <= @NumDetalles
    BEGIN
        DECLARE @ProductoIDAleatorio INT = 1 + CAST(RAND() * 249 AS INT); -- Seleccionar un producto al azar
        DECLARE @PrecioProductoActual DECIMAL(10, 2);
        DECLARE @StockDisponible INT;

        SELECT @PrecioProductoActual = Precio, @StockDisponible = Stock 
        FROM Productos WHERE ProductoID = @ProductoIDAleatorio;
        
        -- Solo vender si hay stock
        IF @StockDisponible > 0
        BEGIN
            DECLARE @CantidadVendida INT = 1 + CAST(RAND() * 3 AS INT); -- Vender entre 1 y 3 unidades
            IF @CantidadVendida > @StockDisponible SET @CantidadVendida = @StockDisponible; -- No vender más de lo que hay

            INSERT INTO Detalles_Venta (VentaID, ProductoID, PrecioUnitario, Cantidad)
            VALUES (@VentaIDActual, @ProductoIDAleatorio, @PrecioProductoActual, @CantidadVendida);
            
            -- Actualizar acumulados
            SET @TotalProductosVenta = @TotalProductosVenta + @CantidadVendida;
            SET @TotalVentaAcumulado = @TotalVentaAcumulado + (@PrecioProductoActual * @CantidadVendida);
            
            -- Disminuir el stock del producto
            UPDATE Productos SET Stock = Stock - @CantidadVendida WHERE ProductoID = @ProductoIDAleatorio;
        END

        SET @k = @k + 1;
    END
    
    -- 3. Actualizar la venta con los totales calculados
    UPDATE Venta
    SET TotalProductos = @TotalProductosVenta,
        TotalVenta = @TotalVentaAcumulado
    WHERE VentaID = @VentaIDActual;
    
    COMMIT;
    
    IF @j % 50 = 0
        PRINT CAST(@j AS VARCHAR) + ' de ' + CAST(@TotalVentasACrear AS VARCHAR) + ' ventas generadas.';

    SET @j = @j + 1;
END
GO

PRINT 'Proceso de simulación de ventas completado.';
GO

-- =================================================================================
-- Fin del Script
-- =================================================================================
PRINT 'Script ejecutado exitosamente. La base de datos TiendaMexicoDB está lista.';
GO

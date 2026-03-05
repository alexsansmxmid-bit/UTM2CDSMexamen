SET NOCOUNT ON;
SET XACT_ABORT ON;

-- 1. Crear Tabla Producto (Sin dependencias)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Producto]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Producto](
        [ProductoID] [int] IDENTITY(1,1) NOT NULL,
        [SKU] [varchar](20) NOT NULL,
        [Nombre] [nvarchar](100) NOT NULL,
        [Marca] [nvarchar](50) NULL,
        [Precio] [decimal](19, 4) NOT NULL,
        [Stock] [int] NOT NULL,
        CONSTRAINT [PK_Producto] PRIMARY KEY CLUSTERED ([ProductoID] ASC),
        CONSTRAINT [UQ_Producto_SKU] UNIQUE ([SKU]),
        CONSTRAINT [CK_Producto_Precio] CHECK ([Precio] >= 0),
        CONSTRAINT [CK_Producto_Stock] CHECK ([Stock] >= 0)
    );
END

-- 2. Crear Tabla Cliente (Sin dependencias, referenciada por Venta)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Cliente]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Cliente](
        [ClienteID] [int] IDENTITY(1,1) NOT NULL,
        [NombreCompleto] [nvarchar](150) NOT NULL,
        [Email] [nvarchar](150) NOT NULL,
        [Activo] [bit] NOT NULL DEFAULT (1),
        CONSTRAINT [PK_Cliente] PRIMARY KEY CLUSTERED ([ClienteID] ASC),
        CONSTRAINT [UQ_Cliente_Email] UNIQUE ([Email])
    );
END

-- 3. Crear Tabla Venta (Depende de Cliente)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Venta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Venta](
        [VentaID] [int] IDENTITY(1,1) NOT NULL,
        [Folio] [varchar](20) NOT NULL,
        [FechaVenta] [datetime] NOT NULL DEFAULT (GETDATE()),
        [Estado] [int] NOT NULL DEFAULT (0), -- 0=Pending, 1=Completed, 2=Cancelled
        [ClienteID] [int] NULL, 
        CONSTRAINT [PK_Venta] PRIMARY KEY CLUSTERED ([VentaID] ASC),
        CONSTRAINT [UQ_Venta_Folio] UNIQUE ([Folio]),
        CONSTRAINT [CK_Venta_Estado] CHECK ([Estado] IN (0, 1, 2)),
        CONSTRAINT [FK_Venta_Cliente] FOREIGN KEY([ClienteID]) REFERENCES [dbo].[Cliente] ([ClienteID])
    );
END

-- 4. Crear Tabla MovimientoInventario (Depende de Producto)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[MovimientoInventario]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[MovimientoInventario](
        [MovimientoID] [int] IDENTITY(1,1) NOT NULL,
        [ProductoID] [int] NOT NULL,
        [TipoMovimiento] [nvarchar](10) NOT NULL, -- 'INGRESO' o 'EGRESO'
        [Cantidad] [int] NOT NULL,
        [Fecha] [datetime] NOT NULL DEFAULT (GETDATE()),
        [Referencia] [nvarchar](100) NULL, 
        CONSTRAINT [PK_MovimientoInventario] PRIMARY KEY CLUSTERED ([MovimientoID] ASC),
        CONSTRAINT [FK_MovimientoInventario_Producto] FOREIGN KEY([ProductoID]) REFERENCES [dbo].[Producto] ([ProductoID]),
        CONSTRAINT [CK_MovimientoInventario_Tipo] CHECK ([TipoMovimiento] IN ('INGRESO', 'EGRESO')),
        CONSTRAINT [CK_MovimientoInventario_Cantidad] CHECK ([Cantidad] > 0)
    );
END

-- 5. Crear Tabla DetalleVenta (Depende de Venta y Producto)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DetalleVenta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DetalleVenta](
        [DetalleVentaID] [int] IDENTITY(1,1) NOT NULL,
        [VentaID] [int] NOT NULL,
        [ProductoID] [int] NOT NULL,
        [Cantidad] [int] NOT NULL,
        [PrecioUnitario] [decimal](19, 4) NOT NULL,
        CONSTRAINT [PK_DetalleVenta] PRIMARY KEY CLUSTERED ([DetalleVentaID] ASC),
        CONSTRAINT [FK_DetalleVenta_Venta] FOREIGN KEY([VentaID]) REFERENCES [dbo].[Venta] ([VentaID]),
        CONSTRAINT [FK_DetalleVenta_Producto] FOREIGN KEY([ProductoID]) REFERENCES [dbo].[Producto] ([ProductoID]),
        CONSTRAINT [CK_DetalleVenta_Cantidad] CHECK ([Cantidad] > 0),
        CONSTRAINT [CK_DetalleVenta_Precio] CHECK ([PrecioUnitario] >= 0)
    );
END

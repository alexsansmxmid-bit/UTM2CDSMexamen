-- FoodCampus DDL Script
-- Target: SQL Server

CREATE TABLE Restaurante (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Especialidad NVARCHAR(100) NULL,
    HorarioApertura TIME NOT NULL,
    HorarioCierre TIME NOT NULL
);

CREATE TABLE Pedido (
    IdPedido INT IDENTITY(1,1) PRIMARY KEY,
    IdUsuario INT NOT NULL,
    FechaHora DATETIME2 NOT NULL DEFAULT GETDATE(),
    CostoEnvio DECIMAL(10,2) NOT NULL CHECK (CostoEnvio >= 0)
);

CREATE TABLE DetallePedido (
    IdDetalle INT IDENTITY(1,1) PRIMARY KEY,
    IdPedido INT NOT NULL FOREIGN KEY REFERENCES Pedido(IdPedido),
    IdPlatillo INT NOT NULL,
    Cantidad INT NOT NULL CHECK (Cantidad > 0),
    Subtotal DECIMAL(10,2) NOT NULL
);

CREATE TABLE Usuario (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Direccion NVARCHAR(200) NOT NULL
);

CREATE TABLE Platillo (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RestauranteId INT NOT NULL FOREIGN KEY REFERENCES Restaurante(Id),
    Nombre NVARCHAR(100) NOT NULL,
    Precio DECIMAL(10,2) NOT NULL
);

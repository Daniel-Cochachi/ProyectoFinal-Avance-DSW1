CREATE DATABASE InventarioPOS;
GO

USE InventarioPOS;
GO

-- =========================
-- USUARIO (LOGIN)
-- =========================
CREATE TABLE Usuario (
    UsuarioId INT IDENTITY PRIMARY KEY,
    Username VARCHAR(50) UNIQUE,
    Password VARCHAR(200)
);

INSERT INTO Usuario (Username, Password)
VALUES ('admin', '123456');

-- =========================
-- CATEGORIAS
-- =========================
CREATE TABLE Categorias (
    CategoriaId INT IDENTITY PRIMARY KEY,
    Nombre VARCHAR(100),
    Estado BIT DEFAULT 1
);

-- =========================
-- PRODUCTOS
-- =========================
CREATE TABLE Productos (
    ProductoId INT IDENTITY PRIMARY KEY,
    Nombre VARCHAR(150),
    Codigo VARCHAR(50) UNIQUE,
    PrecioVenta DECIMAL(10,2),
    Stock INT,
    CategoriaId INT,
    Estado BIT DEFAULT 1,

    FOREIGN KEY (CategoriaId) REFERENCES Categorias(CategoriaId)
);

-- =========================
-- CLIENTES
-- =========================
CREATE TABLE Clientes (
    ClienteId INT IDENTITY PRIMARY KEY,
    Nombre VARCHAR(100),
    Documento VARCHAR(20),
    Telefono VARCHAR(20),
    Direccion VARCHAR(150),
    Estado BIT DEFAULT 1
);

-- =========================
-- VENTAS
-- =========================
CREATE TABLE Ventas (
    VentaId INT IDENTITY PRIMARY KEY,
    Fecha DATETIME DEFAULT GETDATE(),
    ClienteId INT NULL,
    Total DECIMAL(10,2),

    FOREIGN KEY (ClienteId) REFERENCES Clientes(ClienteId)
);

-- =========================
-- DETALLE VENTAS
-- =========================
CREATE TABLE DetalleVentas (
    DetalleVentaId INT IDENTITY PRIMARY KEY,
    VentaId INT,
    ProductoId INT,
    Cantidad INT,
    Precio DECIMAL(10,2),
    SubTotal DECIMAL(10,2),

    FOREIGN KEY (VentaId) REFERENCES Ventas(VentaId),
    FOREIGN KEY (ProductoId) REFERENCES Productos(ProductoId)
);


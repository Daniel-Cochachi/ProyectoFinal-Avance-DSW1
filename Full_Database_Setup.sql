/*
=============================================================================
SISTEMA DE INVENTARIO Y TIENDA VIRTUAL - BASE DE DATOS COMPLETA (V6)
=============================================================================
Este script recrea la base de datos 'InventarioDB' desde cero.
INCLUYE TODOS LOS PROCEDIMIENTOS ALMACENADOS CON FORMATO ESTRICTO.
=============================================================================
*/

USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'InventarioDB')
BEGIN
    ALTER DATABASE InventarioDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE InventarioDB;
END
GO

CREATE DATABASE InventarioDB;
GO

USE InventarioDB;
GO

-- =============================================
-- 1. CREACIÓN DE TABLAS
-- =============================================

CREATE TABLE Usuario (
    UsuarioId INT IDENTITY(1,1) PRIMARY KEY,
    Username VARCHAR(50) UNIQUE NOT NULL,
    Password VARCHAR(200) NOT NULL
);
GO

CREATE TABLE Categorias (
    CategoriaId INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Estado BIT DEFAULT 1
);
GO

CREATE TABLE Productos (
    ProductoId INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(150) NOT NULL,
    Codigo VARCHAR(50) UNIQUE NOT NULL,
    PrecioVenta DECIMAL(10,2) NOT NULL,
    Stock INT NOT NULL,
    CategoriaId INT NOT NULL,
    Estado BIT DEFAULT 1,
    ImagenUrl VARCHAR(500) NULL,
    FOREIGN KEY (CategoriaId) REFERENCES Categorias(CategoriaId)
);
GO

CREATE TABLE Clientes (
    ClienteId INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Documento VARCHAR(20) UNIQUE NOT NULL,
    Telefono VARCHAR(20),
    Direccion VARCHAR(150),
    Email VARCHAR(100) UNIQUE,
    Password VARCHAR(200),
    Estado BIT DEFAULT 1
);
GO

CREATE TABLE Ventas (
    VentaId INT IDENTITY(1,1) PRIMARY KEY,
    Fecha DATETIME DEFAULT GETDATE(),
    ClienteId INT NOT NULL,
    Total DECIMAL(10,2) NOT NULL,
    Origen VARCHAR(20) DEFAULT 'Tienda',
    EstadoVenta VARCHAR(20) DEFAULT 'Completado',
    FOREIGN KEY (ClienteId) REFERENCES Clientes(ClienteId)
);
GO

CREATE TABLE DetalleVentas (
    DetalleVentaId INT IDENTITY(1,1) PRIMARY KEY,
    VentaId INT NOT NULL,
    ProductoId INT NOT NULL,
    Cantidad INT NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    SubTotal DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (VentaId) REFERENCES Ventas(VentaId),
    FOREIGN KEY (ProductoId) REFERENCES Productos(ProductoId)
);
GO

-- =============================================
-- 2. INSERCIÓN DE DATOS INICIALES (SEED)
-- =============================================

INSERT INTO Usuario (Username, Password) VALUES ('admin', '123456');
GO

SET IDENTITY_INSERT Categorias ON;
INSERT INTO Categorias (CategoriaId, Nombre, Estado) VALUES 
(1, 'General', 0),
(2, 'Bebidas', 1),
(3, 'Snacks', 1),
(4, 'Lácteos', 1),
(5, 'Limpieza', 1),
(6, 'Panadería', 1);
SET IDENTITY_INSERT Categorias OFF;
GO

SET IDENTITY_INSERT Productos ON;
INSERT INTO Productos (ProductoId, Nombre, Codigo, PrecioVenta, Stock, CategoriaId, Estado, ImagenUrl) VALUES
(1, 'Coca Cola 500ml', 'BEB001', 3.50, 99, 2, 1, 'https://media.vogue.mx/photos/626194b63391783f98292415/1:1/w_1365,h_1365,c_limit/coca-cola.jpg'),
(2, 'Inca Kola 500ml', 'BEB002', 3.50, 79, 2, 1, 'https://arcacontinental.com.pe/media/1105/inca-kola-500ml.png'),
(3, 'Agua San Luis 625ml', 'BEB003', 2.00, 149, 2, 1, 'https://plazavea.vteximg.com.br/arquivos/ids/170845/20119830.jpg'),
(4, 'Gatorade 500ml', 'BEB004', 4.50, 59, 2, 1, 'https://metro.vteximg.com.br/arquivos/ids/206987/7790315000570-1.jpg'),
(5, 'Lays Clásicas', 'SNK001', 3.00, 50, 3, 1, 'https://plazavea.vteximg.com.br/arquivos/ids/2360633/20054395.jpg'),
(6, 'Doritos Nacho', 'SNK002', 3.50, 45, 3, 1, 'https://plazavea.vteximg.com.br/arquivos/ids/2360633/20054395.jpg'),
(7, 'Oreo Original', 'SNK003', 2.50, 70, 3, 1, 'https://plazavea.vteximg.com.br/arquivos/ids/444265/20128458.jpg'),
(8, 'Sublime 30g', 'SNK004', 1.50, 120, 3, 1, 'https://plazavea.vteximg.com.br/arquivos/ids/2157147/20202953.jpg'),
(9, 'Leche Gloria 1L', 'LAC001', 5.50, 90, 4, 1, 'https://plazavea.vteximg.com.br/arquivos/ids/2513903/20164803.jpg'),
(10, 'Yogurt Gloria 1L', 'LAC002', 7.00, 40, 4, 1, 'https://plazavea.vteximg.com.br/arquivos/ids/273181/20019914.jpg'),
(11, 'Queso Edam 200g', 'LAC003', 8.50, 30, 4, 1, 'https://plazavea.vteximg.com.br/arquivos/ids/444222/20119894.jpg'),
(12, 'Lejía Clorox 1L', 'LIM001', 4.00, 55, 5, 1, 'https://plazavea.vteximg.com.br/arquivos/ids/413042/20042456.jpg'),
(13, 'Detergente Ace 500g', 'LIM002', 6.00, 40, 5, 1, 'https://plazavea.vteximg.com.br/arquivos/ids/2213768/247167.jpg'),
(14, 'Jabón Bolívar', 'LIM003', 3.00, 10, 5, 1, 'https://plazavea.vteximg.com.br/arquivos/ids/2539091/20016428.jpg'),
(15, 'Pan Francés x6', 'PAN001', 2.00, 80, 6, 1, 'https://media.istockphoto.com/id/1283307525/es/foto/pan.jpg'),
(16, 'Pan Integral x6', 'PAN002', 3.50, 50, 6, 1, 'https://media.istockphoto.com/id/1283307525/es/foto/pan-integral.jpg'),
(17, 'Bizcocho Familiar', 'PAN003', 5.00, 25, 6, 1, 'https://media.istockphoto.com/id/499645934/es/foto/bizcocho.jpg'),
(18, 'Escoba', 'LIM004', 5.00, 20, 5, 1, 'https://plazavea.vteximg.com.br/arquivos/ids/513042/20042456.jpg');
SET IDENTITY_INSERT Productos OFF;
GO

INSERT INTO Clientes (Nombre, Documento, Telefono, Direccion, Email, Password, Estado)
VALUES ('Daniel Test', '12345678', '999888777', 'Av. Prueba 123', 'daniel@test.com', '123456', 1);
GO

-- =============================================
-- 3. PROCEDIMIENTOS ALMACENADOS (usp_)
-- =============================================

CREATE OR ALTER PROCEDURE usp_Usuario_Login
    @Username VARCHAR(50),
    @Password VARCHAR(200)
AS
BEGIN
    SELECT * FROM Usuario WHERE Username = @Username AND Password = @Password;
END;
GO

CREATE OR ALTER PROCEDURE usp_Categoria_Listar
AS
BEGIN
    SELECT * FROM Categorias WHERE Estado = 1;
END;
GO

CREATE OR ALTER PROCEDURE usp_Categoria_Buscar
    @CategoriaId INT
AS
BEGIN
    SELECT * FROM Categorias WHERE CategoriaId = @CategoriaId;
END;
GO

CREATE OR ALTER PROCEDURE usp_Categoria_BuscarNombre
    @Nombre VARCHAR(100)
AS
BEGIN
    SELECT * FROM Categorias WHERE Nombre LIKE '%' + @Nombre + '%' AND Estado = 1;
END;
GO

CREATE OR ALTER PROCEDURE usp_Categoria_Insertar
    @Nombre VARCHAR(100)
AS
BEGIN
    INSERT INTO Categorias (Nombre) VALUES (@Nombre);
END;
GO

CREATE OR ALTER PROCEDURE usp_Categoria_Actualizar
    @CategoriaId INT,
    @Nombre VARCHAR(100)
AS
BEGIN
    UPDATE Categorias SET Nombre = @Nombre WHERE CategoriaId = @CategoriaId;
END;
GO

CREATE OR ALTER PROCEDURE usp_Categoria_Eliminar
    @CategoriaId INT
AS
BEGIN
    UPDATE Categorias SET Estado = 0 WHERE CategoriaId = @CategoriaId;
END;
GO

CREATE OR ALTER PROCEDURE usp_Producto_Listar
AS
BEGIN
    SELECT p.*, c.Nombre AS Categoria
    FROM Productos p
    INNER JOIN Categorias c ON p.CategoriaId = c.CategoriaId
    WHERE p.Estado = 1;
END;
GO

CREATE OR ALTER PROCEDURE usp_Producto_Buscar
    @ProductoId INT
AS
BEGIN
    SELECT p.*, c.Nombre AS Categoria
    FROM Productos p
    INNER JOIN Categorias c ON p.CategoriaId = c.CategoriaId
    WHERE p.ProductoId = @ProductoId;
END;
GO

CREATE OR ALTER PROCEDURE usp_Producto_BuscarCodigo
    @Codigo VARCHAR(50)
AS
BEGIN
    SELECT p.*, c.Nombre AS Categoria
    FROM Productos p
    INNER JOIN Categorias c ON p.CategoriaId = c.CategoriaId
    WHERE p.Codigo = @Codigo AND p.Estado = 1;
END;
GO

CREATE OR ALTER PROCEDURE usp_Producto_BuscarNombre
    @Nombre VARCHAR(150)
AS
BEGIN
    SELECT p.*, c.Nombre AS Categoria
    FROM Productos p
    INNER JOIN Categorias c ON p.CategoriaId = c.CategoriaId
    WHERE p.Nombre LIKE '%' + @Nombre + '%' AND p.Estado = 1;
END;
GO

CREATE OR ALTER PROCEDURE usp_Producto_Insertar
    @Nombre VARCHAR(150),
    @Codigo VARCHAR(50),
    @PrecioVenta DECIMAL(10,2),
    @Stock INT,
    @CategoriaId INT,
    @ImagenUrl VARCHAR(500) = NULL
AS
BEGIN
    INSERT INTO Productos (Nombre, Codigo, PrecioVenta, Stock, CategoriaId, ImagenUrl)
    VALUES (@Nombre, @Codigo, @PrecioVenta, @Stock, @CategoriaId, @ImagenUrl);
END;
GO

CREATE OR ALTER PROCEDURE usp_Producto_Actualizar
    @ProductoId INT,
    @Nombre VARCHAR(150),
    @Codigo VARCHAR(50),
    @PrecioVenta DECIMAL(10,2),
    @Stock INT,
    @CategoriaId INT,
    @Estado BIT,
    @ImagenUrl VARCHAR(500) = NULL
AS
BEGIN
    UPDATE Productos 
    SET Nombre = @Nombre, 
        Codigo = @Codigo, 
        PrecioVenta = @PrecioVenta, 
        Stock = @Stock, 
        CategoriaId = @CategoriaId, 
        Estado = @Estado, 
        ImagenUrl = @ImagenUrl 
    WHERE ProductoId = @ProductoId;
END;
GO

CREATE OR ALTER PROCEDURE usp_Producto_Eliminar
    @ProductoId INT
AS
BEGIN
    UPDATE Productos SET Estado = 0 WHERE ProductoId = @ProductoId;
END;
GO

CREATE OR ALTER PROCEDURE usp_ListarClientes
AS
BEGIN
    SELECT * FROM Clientes;
END;
GO

CREATE OR ALTER PROCEDURE usp_BuscarCliente
    @ClienteId INT
AS
BEGIN
    SELECT * FROM Clientes WHERE ClienteId = @ClienteId;
END;
GO

CREATE OR ALTER PROCEDURE usp_InsertarCliente
    @Nombre VARCHAR(100),
    @Documento VARCHAR(20),
    @Telefono VARCHAR(20),
    @Direccion VARCHAR(150),
    @Email VARCHAR(100),
    @Password VARCHAR(200)
AS
BEGIN
    INSERT INTO Clientes (Nombre, Documento, Telefono, Direccion, Email, Password, Estado)
    VALUES (@Nombre, @Documento, @Telefono, @Direccion, @Email, @Password, 1);
END;
GO

CREATE OR ALTER PROCEDURE usp_ActualizarCliente
    @ClienteId INT,
    @Nombre VARCHAR(100),
    @Documento VARCHAR(20),
    @Telefono VARCHAR(20),
    @Direccion VARCHAR(150),
    @Email VARCHAR(100),
    @Password VARCHAR(200),
    @Estado BIT
AS
BEGIN
    UPDATE Clientes 
    SET Nombre=@Nombre, Documento=@Documento, Telefono=@Telefono, Direccion=@Direccion, Email=@Email, Password=@Password, Estado=@Estado 
    WHERE ClienteId=@ClienteId;
END;
GO

CREATE OR ALTER PROCEDURE usp_EliminarCliente
    @ClienteId INT
AS
BEGIN
    DELETE FROM Clientes WHERE ClienteId=@ClienteId;
END;
GO

CREATE OR ALTER PROCEDURE usp_Cliente_Login
    @Email VARCHAR(100),
    @Password VARCHAR(200)
AS
BEGIN
    SELECT * FROM Clientes WHERE Email = @Email AND Password = @Password AND Estado = 1;
END;
GO

CREATE OR ALTER PROCEDURE usp_ListarVentas
AS
BEGIN
    SELECT v.VentaId, v.Fecha, c.Nombre AS NombreCliente, v.Total, v.Origen, v.EstadoVenta
    FROM Ventas v
    INNER JOIN Clientes c ON v.ClienteId = c.ClienteId;
END;
GO

CREATE OR ALTER PROCEDURE usp_BuscarVenta
    @VentaId INT
AS
BEGIN
    SELECT v.VentaId, v.Fecha, c.Nombre AS NombreCliente, v.Total, v.ClienteId
    FROM Ventas v
    INNER JOIN Clientes c ON v.ClienteId = c.ClienteId
    WHERE v.VentaId = @VentaId;
END;
GO

CREATE OR ALTER PROCEDURE usp_InsertarVenta
    @ClienteId INT,
    @Total DECIMAL(10,2),
    @Origen VARCHAR(20) = 'Tienda',
    @EstadoVenta VARCHAR(20) = 'Completado'
AS
BEGIN
    INSERT INTO Ventas(Fecha, ClienteId, Total, Origen, EstadoVenta) VALUES (GETDATE(), @ClienteId, @Total, @Origen, @EstadoVenta);
    SELECT SCOPE_IDENTITY(); 
END;
GO

CREATE OR ALTER PROCEDURE usp_ActualizarVenta
    @VentaId INT,
    @ClienteId INT,
    @Total DECIMAL(10,2)
AS
BEGIN
    UPDATE Ventas SET ClienteId=@ClienteId, Total=@Total WHERE VentaId=@VentaId;
END;
GO

CREATE OR ALTER PROCEDURE usp_EliminarVenta
    @VentaId INT
AS
BEGIN
    DELETE FROM DetalleVentas WHERE VentaId=@VentaId;
    DELETE FROM Ventas WHERE VentaId=@VentaId;
END;
GO

CREATE OR ALTER PROCEDURE usp_ListarDetalleVentas
AS
BEGIN
    SELECT d.DetalleVentaId, d.VentaId, p.Nombre AS NombreProducto, d.Cantidad, d.Precio, d.SubTotal
    FROM DetalleVentas d
    INNER JOIN Productos p ON d.ProductoId = p.ProductoId;
END;
GO

CREATE OR ALTER PROCEDURE usp_BuscarDetalleVenta
    @DetalleVentaId INT
AS
BEGIN
    SELECT d.DetalleVentaId, d.VentaId, p.Nombre AS NombreProducto, d.Cantidad, d.Precio, d.SubTotal
    FROM DetalleVentas d
    INNER JOIN Productos p ON d.ProductoId = p.ProductoId
    WHERE d.DetalleVentaId = @DetalleVentaId;
END;
GO

CREATE OR ALTER PROCEDURE usp_InsertarDetalleVenta
    @VentaId INT,
    @ProductoId INT,
    @Cantidad INT,
    @Precio DECIMAL(10,2),
    @SubTotal DECIMAL(10,2)
AS
BEGIN
    INSERT INTO DetalleVentas(VentaId, ProductoId, Cantidad, Precio, SubTotal) VALUES (@VentaId, @ProductoId, @Cantidad, @Precio, @SubTotal);
    UPDATE Productos SET Stock = Stock - @Cantidad WHERE ProductoId = @ProductoId;
END;
GO

CREATE OR ALTER PROCEDURE usp_ListarDetallesPorVenta
    @VentaId INT
AS
BEGIN
    SELECT d.DetalleVentaId, d.VentaId, p.Nombre AS NombreProducto, d.Cantidad, d.Precio, d.SubTotal
    FROM DetalleVentas d
    INNER JOIN Productos p ON d.ProductoId = p.ProductoId
    WHERE d.VentaId = @VentaId;
END;
GO

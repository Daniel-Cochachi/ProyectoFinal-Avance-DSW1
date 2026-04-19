-- =========================
-- DATOS DE PRUEBA - CATEGORIAS
-- =========================
INSERT INTO Categorias (Nombre) VALUES ('Bebidas');
INSERT INTO Categorias (Nombre) VALUES ('Snacks');
INSERT INTO Categorias (Nombre) VALUES ('Lácteos');
INSERT INTO Categorias (Nombre) VALUES ('Limpieza');
INSERT INTO Categorias (Nombre) VALUES ('Panadería');

-- =========================
-- DATOS DE PRUEBA - PRODUCTOS
-- =========================
-- Bebidas (CategoriaId = 1)
INSERT INTO Productos (Nombre, Codigo, PrecioVenta, Stock, CategoriaId) VALUES ('Coca Cola 500ml', 'BEB001', 3.50, 100, 1);
INSERT INTO Productos (Nombre, Codigo, PrecioVenta, Stock, CategoriaId) VALUES ('Inca Kola 500ml', 'BEB002', 3.50, 80, 1);
INSERT INTO Productos (Nombre, Codigo, PrecioVenta, Stock, CategoriaId) VALUES ('Agua San Luis 625ml', 'BEB003', 2.00, 150, 1);
INSERT INTO Productos (Nombre, Codigo, PrecioVenta, Stock, CategoriaId) VALUES ('Gatorade 500ml', 'BEB004', 4.50, 60, 1);

-- Snacks (CategoriaId = 2)
INSERT INTO Productos (Nombre, Codigo, PrecioVenta, Stock, CategoriaId) VALUES ('Lays Clásicas', 'SNK001', 3.00, 50, 2);
INSERT INTO Productos (Nombre, Codigo, PrecioVenta, Stock, CategoriaId) VALUES ('Doritos Nacho', 'SNK002', 3.50, 45, 2);
INSERT INTO Productos (Nombre, Codigo, PrecioVenta, Stock, CategoriaId) VALUES ('Oreo Original', 'SNK003', 2.50, 70, 2);
INSERT INTO Productos (Nombre, Codigo, PrecioVenta, Stock, CategoriaId) VALUES ('Sublime 30g', 'SNK004', 1.50, 120, 2);

-- Lácteos (CategoriaId = 3)
INSERT INTO Productos (Nombre, Codigo, PrecioVenta, Stock, CategoriaId) VALUES ('Leche Gloria 1L', 'LAC001', 5.50, 90, 3);
INSERT INTO Productos (Nombre, Codigo, PrecioVenta, Stock, CategoriaId) VALUES ('Yogurt Gloria 1L', 'LAC002', 7.00, 40, 3);
INSERT INTO Productos (Nombre, Codigo, PrecioVenta, Stock, CategoriaId) VALUES ('Queso Edam 200g', 'LAC003', 8.50, 30, 3);

-- Limpieza (CategoriaId = 4)
INSERT INTO Productos (Nombre, Codigo, PrecioVenta, Stock, CategoriaId) VALUES ('Lejía Clorox 1L', 'LIM001', 4.00, 55, 4);
INSERT INTO Productos (Nombre, Codigo, PrecioVenta, Stock, CategoriaId) VALUES ('Detergente Ace 500g', 'LIM002', 6.00, 40, 4);
INSERT INTO Productos (Nombre, Codigo, PrecioVenta, Stock, CategoriaId) VALUES ('Jabón Bolívar', 'LIM003', 3.00, 65, 4);

-- Panadería (CategoriaId = 5)
INSERT INTO Productos (Nombre, Codigo, PrecioVenta, Stock, CategoriaId) VALUES ('Pan Francés x6', 'PAN001', 2.00, 80, 5);
INSERT INTO Productos (Nombre, Codigo, PrecioVenta, Stock, CategoriaId) VALUES ('Pan Integral x6', 'PAN002', 3.50, 50, 5);
INSERT INTO Productos (Nombre, Codigo, PrecioVenta, Stock, CategoriaId) VALUES ('Bizcocho Familiar', 'PAN003', 5.00, 25, 5);



--SP CATEGORIAS

--LISTAR
CREATE PROCEDURE sp_Categoria_Listar
AS
BEGIN
    SELECT * FROM Categorias
    WHERE Estado = 1;
END;
GO


--buscar por id
CREATE PROCEDURE sp_Categoria_Buscar
    @CategoriaId INT
AS
BEGIN
    SELECT *
    FROM Categorias
    WHERE CategoriaId = @CategoriaId
      AND Estado = 1;
END;
GO
--buscar por nombres para filtros o combos
CREATE PROCEDURE sp_Categoria_BuscarNombre
    @Nombre VARCHAR(100)
AS
BEGIN
    SELECT *
    FROM Categorias
    WHERE Nombre LIKE '%' + @Nombre + '%'
      AND Estado = 1;
END;
GO


--insertar categoria
CREATE PROCEDURE sp_Categoria_Insertar
    @Nombre VARCHAR(100)
AS
BEGIN
    INSERT INTO Categorias (Nombre)
    VALUES (@Nombre);
END;
GO


--actualizar
CREATE PROCEDURE sp_Categoria_Actualizar
    @CategoriaId INT,
    @Nombre VARCHAR(100)
AS
BEGIN
    UPDATE Categorias
    SET Nombre = @Nombre
    WHERE CategoriaId = @CategoriaId;
END;
GO


--Eliminar Logico
CREATE PROCEDURE sp_Categoria_Eliminar
    @CategoriaId INT
AS
BEGIN
    UPDATE Categorias
    SET Estado = 0
    WHERE CategoriaId = @CategoriaId;
END;
GO




--SP PARA PRODUCTOS
--listar
CREATE PROCEDURE sp_Producto_Listar
AS
BEGIN
    SELECT p.*, c.Nombre AS Categoria
    FROM Productos p
    INNER JOIN Categorias c ON p.CategoriaId = c.CategoriaId
    WHERE p.Estado = 1;
END;
GO

--buscar por id
CREATE PROCEDURE sp_Producto_Buscar
    @ProductoId INT
AS
BEGIN
    SELECT p.*, c.Nombre AS Categoria
    FROM Productos p
    INNER JOIN Categorias c ON p.CategoriaId = c.CategoriaId
    WHERE p.ProductoId = @ProductoId;
END;
GO

--buscar por codigo para POS
CREATE PROCEDURE sp_Producto_BuscarCodigo
    @Codigo VARCHAR(50)
AS
BEGIN
    SELECT *
    FROM Productos
    WHERE Codigo = @Codigo
      AND Estado = 1;
END;
GO

--buscar por nombre 
CREATE PROCEDURE sp_Producto_BuscarNombre
    @Nombre VARCHAR(150)
AS
BEGIN
    SELECT p.*, c.Nombre AS Categoria
    FROM Productos p
    INNER JOIN Categorias c ON p.CategoriaId = c.CategoriaId
    WHERE p.Nombre LIKE '%' + @Nombre + '%'
      AND p.Estado = 1;
END;
GO


--INSERTAR
CREATE PROCEDURE sp_Producto_Insertar
    @Nombre VARCHAR(150),
    @Codigo VARCHAR(50),
    @PrecioVenta DECIMAL(10,2),
    @Stock INT,
    @CategoriaId INT
AS
BEGIN
    INSERT INTO Productos (Nombre, Codigo, PrecioVenta, Stock, CategoriaId)
    VALUES (@Nombre, @Codigo, @PrecioVenta, @Stock, @CategoriaId);
END;
GO


--ACTUALIZAR
CREATE PROCEDURE sp_Producto_Actualizar
    @ProductoId INT,
    @Nombre VARCHAR(150),
    @Codigo VARCHAR(50),
    @PrecioVenta DECIMAL(10,2),
    @Stock INT,
    @CategoriaId INT
AS
BEGIN
    UPDATE Productos
    SET Nombre = @Nombre,
        Codigo = @Codigo,
        PrecioVenta = @PrecioVenta,
        Stock = @Stock,
        CategoriaId = @CategoriaId
    WHERE ProductoId = @ProductoId;
END;
GO


--ELIMINAR LOGICO
CREATE PROCEDURE sp_Producto_Eliminar
    @ProductoId INT
AS
BEGIN
    UPDATE Productos
    SET Estado = 0
    WHERE ProductoId = @ProductoId;
END;
GO



--SP PARA LOGIN USUARIO

-- SP LOGIN
CREATE PROCEDURE sp_Usuario_Login
    @Username VARCHAR(50),
    @Password VARCHAR(200)
AS
BEGIN
    SELECT *
    FROM Usuario
    WHERE Username = @Username
      AND Password = @Password;
END;
GO





-- SP Clientes

CREATE or alter PROCEDURE usp_ListarClientes
AS
BEGIN
    SELECT ClienteId, Nombre, Documento, Telefono, Direccion, Estado
    FROM Clientes
END
GO

CREATE or alter PROCEDURE usp_BuscarCliente
    @ClienteId INT
AS
BEGIN
    SELECT ClienteId, Nombre, Documento, Telefono, Direccion, Estado
    FROM Clientes
    WHERE ClienteId = @ClienteId
END
GO

CREATE or alter PROCEDURE usp_InsertarCliente
    @Nombre VARCHAR(100),
    @Documento VARCHAR(20),
    @Telefono VARCHAR(20),
    @Direccion VARCHAR(150)
AS
BEGIN
    INSERT INTO Clientes (Nombre, Documento, Telefono, Direccion)
    VALUES (@Nombre, @Documento, @Telefono, @Direccion)
END
GO

CREATE or alter PROCEDURE usp_ActualizarCliente
    @ClienteId INT,
    @Nombre VARCHAR(100),
    @Documento VARCHAR(20),
    @Telefono VARCHAR(20),
    @Direccion VARCHAR(150),
    @Estado BIT
AS
BEGIN
    UPDATE Clientes
    SET Nombre = @Nombre,
        Documento = @Documento,
        Telefono = @Telefono,
        Direccion = @Direccion,
        Estado = @Estado
    WHERE ClienteId = @ClienteId
END
GO

CREATE or alter PROCEDURE usp_EliminarCliente
    @ClienteId INT
AS
BEGIN
    DELETE FROM Clientes
    WHERE ClienteId = @ClienteId
END
GO

-- =========================
-- VENTAS
-- =========================

CREATE or alter PROCEDURE usp_ListarVentas
AS
BEGIN
    SELECT v.VentaId, v.Fecha, c.Nombre AS NombreCliente, v.Total
    FROM Ventas v
    LEFT JOIN Clientes c ON v.ClienteId = c.ClienteId
END
GO

CREATE or alter PROCEDURE usp_BuscarVenta
    @VentaId INT
AS
BEGIN
    SELECT v.VentaId, v.Fecha, c.Nombre AS NombreCliente, v.Total, v.ClienteId
    FROM Ventas v
    LEFT JOIN Clientes c ON v.ClienteId = c.ClienteId
    WHERE v.VentaId = @VentaId
END
GO






-- Insertar venta
ALTER PROCEDURE usp_InsertarVenta
    @ClienteId INT,
    @Total DECIMAL(10,2)
AS
BEGIN
    INSERT INTO Ventas(Fecha, ClienteId, Total) 
    VALUES (GETDATE(), @ClienteId, @Total);

    --Retornar ID de la Venta
    SELECT SCOPE_IDENTITY(); 
END
GO


CREATE or alter PROCEDURE usp_ActualizarVenta
    @VentaId INT,
    @ClienteId INT,
    @Total DECIMAL(10,2)
AS
BEGIN
    UPDATE Ventas
    SET ClienteId = @ClienteId,
        Total = @Total
    WHERE VentaId = @VentaId
END
GO

CREATE or alter PROCEDURE usp_EliminarVenta
    @VentaId INT
AS
BEGIN
    DELETE FROM Ventas
    WHERE VentaId = @VentaId
END
GO

-- =========================
-- DETALLE VENTAS
-- =========================


CREATE or alter PROCEDURE usp_ListarDetalleVentas
AS
BEGIN
    SELECT 
        dv.DetalleVentaId,
        dv.VentaId,
        p.Nombre AS NombreProducto,
        dv.Cantidad,
        dv.Precio,
        dv.SubTotal
    FROM DetalleVentas dv
    INNER JOIN Productos p ON dv.ProductoId = p.ProductoId
END
GO

CREATE or alter PROCEDURE usp_BuscarDetalleVenta
    @DetalleVentaId INT
AS
BEGIN
    SELECT 
        dv.DetalleVentaId,
        dv.VentaId,
        p.Nombre AS NombreProducto,
        dv.Cantidad,
        dv.Precio,
        dv.SubTotal
    FROM DetalleVentas dv
    INNER JOIN Productos p ON dv.ProductoId = p.ProductoId
    WHERE dv.DetalleVentaId = @DetalleVentaId
END
GO
--  Creamos InsertarDetalle que amarra la tabla y descuenta stock
ALTER PROCEDURE usp_InsertarDetalleVenta
    @VentaId INT,
    @ProductoId INT,
    @Cantidad INT,
    @Precio DECIMAL(10,2),
    @SubTotal DECIMAL(10,2)
AS
BEGIN
    -- Se inserta la línea en el recibo
    INSERT INTO DetalleVentas(VentaId, ProductoId, Cantidad, Precio, SubTotal)
    VALUES (@VentaId, @ProductoId, @Cantidad, @Precio, @SubTotal);

    -- ¡Se actualiza el almacén!
    UPDATE Productos
    SET Stock = Stock - @Cantidad 
    WHERE ProductoId = @ProductoId;
END
GO


-- Clientes
INSERT INTO Clientes (Nombre, Documento, Telefono, Direccion, Estado) VALUES 
('Juan Pérez', '72345678', '987654321', 'Av. Las Palmas 123, Lima', 1),
('Ana Gómez', '45678912', '912345678', 'Calle Los Jazmines 45, Miraflores', 1),
('Carlos Ruiz', '78912345', '987123654', 'Av. Arequipa 1000, Lince', 1),
('Maria Rodríguez', '12345678', '999888777', 'Jr. Unión 500, Cercado de Lima', 1),
('Luis Fernández', '45127896', '956473829', 'Av. Brasil 400, Jesús María', 1),
('Marta López', '73516248', '918273645', 'Calle Grau 75, Callao', 1),
('Jorge Sánchez', '61234578', '911222333', 'Av. Javier Prado 1500, San Isidro', 1),
('Carmen Torres', '18273645', '966555444', 'Jr. Puno 330, La Victoria', 1),
('Pedro Castillo', '84756123', '977888999', 'Av. Larco 800, Miraflores', 1),
('Lucía Ramírez', '29384756', '922333444', 'Calle Esperanza 210, Surco', 1);
GO

-- Ventas
INSERT INTO Ventas (Fecha, ClienteId, Total) VALUES 
(GETDATE() - 5, 1, 15.50),
(GETDATE() - 4, 3, 22.00),
(GETDATE() - 4, 2, 8.50),
(GETDATE() - 2, 5, 34.00),
(GETDATE() - 1, 1, 12.00),
(GETDATE() - 0, 7, 50.00),
(GETDATE() - 0, 8, 14.50),
(GETDATE() - 0, 10, 10.50);
GO

-- Detalle Ventas
INSERT INTO DetalleVentas (VentaId, ProductoId, Cantidad, Precio, SubTotal) VALUES 
(1, 1, 2, 3.50, 7.00), 
(1, 11, 1, 8.50, 8.50),
(2, 9, 2, 5.50, 11.00),
(2, 16, 2, 3.50, 7.00),
(2, 12, 1, 4.00, 4.00),
(3, 11, 1, 8.50, 8.50),
(4, 17, 2, 5.00, 10.00),
(4, 13, 4, 6.00, 24.00),
(5, 15, 6, 2.00, 12.00),
(6, 17, 10, 5.00, 50.00),
(7, 10, 1, 7.00, 7.00),
(7, 7, 3, 2.50, 7.50),
(8, 6, 3, 3.50, 10.50);
GO


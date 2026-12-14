-- Base de datos del punto de venta (TIENDAC#MySQL)
-- Ejecutar en MySQL Workbench antes de abrir la aplicación.

CREATE DATABASE IF NOT EXISTS tienda;
USE tienda;

-- TABLA PRODUCTO
CREATE TABLE producto(
    idproducto int auto_increment NOT NULL PRIMARY KEY,
    nombre varchar(100),
    precioProducto decimal(10,2),
    stock int
);

-- Datos de prueba
INSERT INTO producto (nombre, precioProducto, stock) VALUES
('Maniquie fibra Dama', 1600, 5),
('Mini boy plastico', 350, 12),
('Cascada cromada', 75, 150),
('Maniquie caballero', 850, 7);

-- TABLA CLIENTE
CREATE TABLE cliente(
    idCliente int auto_increment NOT NULL PRIMARY KEY,
    nombres varchar(100),
    appaterno varchar(100),
    apmaterno varchar(100)
);

-- Datos de prueba
INSERT INTO cliente (nombres, appaterno, apmaterno) VALUES
('Carlos', 'Hernandez', 'Lopez'),
('Lucia', 'Gomez', 'Ramirez'),
('Maria', 'Perez', 'Torres'),
('Ana', 'Martínez', 'Soto');

-- TABLA FACTURA
CREATE TABLE factura(
    idfactura int auto_increment NOT NULL PRIMARY KEY,
    fechaFactura date,
    fkCliente int,
    FOREIGN KEY(fkCliente) REFERENCES cliente(idCliente)
);

-- Datos de prueba
INSERT INTO factura (fechaFactura, fkCliente) VALUES
('2025-01-10', 1),
('2025-01-10', 2),
('2025-01-11', 3),
('2025-01-12', 4);

-- TABLA DETALLE
CREATE TABLE detalle(
    iddetalle int auto_increment NOT NULL PRIMARY KEY,
    fkfactura int,
    fkproducto int,
    cantidad int,
    precioventa decimal(10,2),
    FOREIGN KEY(fkfactura) REFERENCES factura(idfactura),
    FOREIGN KEY(fkproducto) REFERENCES producto(idproducto)
);

-- Datos de prueba
INSERT INTO detalle (fkfactura, fkproducto, cantidad, precioventa) VALUES
(1, 1, 2, 1600),  -- 2 maniquie fibra dama
(1, 2, 1, 350),   -- 1 mini boy plastico
(2, 4, 3, 850),   -- 3 maniquie caballero
(3, 3, 1, 75),    -- 1 cascada cromada
(4, 1, 1, 1600);  -- 1 maniquie fibra dama
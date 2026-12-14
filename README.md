<div align="center">

# Punto de venta en C# y MySQL

**Productos, clientes, ventas y reportes en una aplicación de escritorio.**

![C#](https://img.shields.io/badge/C%23-512BD4?style=for-the-badge&logo=csharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET_Framework_4.7.2-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL-4479A1?style=for-the-badge&logo=mysql&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows_Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)

</div>

Aplicación de escritorio para registrar ventas de una tienda: administra productos y clientes, genera facturas con IVA, descuenta el inventario y consulta los ingresos por rango de fechas.

---

## Qué incluye

- Alta, modificación y eliminación de productos, con precio y stock.
- Alta, modificación y eliminación de clientes.
- Ventas con resumen de la compra, IVA del 16 % y total a pagar.
- Actualización automática del inventario al registrar cada venta.
- Búsqueda de comprobantes por número de factura.
- Reporte de ventas e ingresos totales por rango de fechas.

## Capturas

<!-- Agrega aquí las capturas: ventas, productos, clientes y reporte por fechas -->

## Tecnologías

| Capa | Herramientas |
|---|---|
| Lenguaje | C# |
| Interfaz | Windows Forms (.NET Framework 4.7.2) |
| Base de datos | MySQL, con el conector MySql.Data |
| Entorno | Visual Studio 2022 |

## Arquitectura en tres capas

```
Formularios/     Capa de presentación: ventas, productos, clientes, reporte y búsqueda de comprobantes
Controlador/     Lógica de negocio: ventas, productos, clientes y reportes
Modelos/         Clases del dominio: producto y cliente
Configuracion/   Acceso a datos: conexión con MySQL (CConexion.cs)
```

## Base de datos

El sistema usa la base `tienda`, con estas tablas:

| Tabla | Contenido |
|---|---|
| `producto` | Nombre, precio y stock de cada producto |
| `cliente` | Datos de los clientes |
| `factura` | Encabezado de cada venta |
| `detalle` | Productos y cantidades de cada factura |

El script de creación está en `database/tienda.sql`.

## Cómo ejecutarlo

**Requisitos:** Windows, Visual Studio 2022 y MySQL Server.

1. Crear la base de datos importando `database/tienda.sql` en MySQL Workbench.
2. Abrir `TIENDAC#MySQL.sln` en Visual Studio. Los paquetes NuGet se restauran solos.
3. En `Configuracion/CConexion.cs`, ajustar usuario, contraseña, base y puerto. Son valores de desarrollo para una instalación local de MySQL; no los uses en un servidor real.
4. Presionar F5 para ejecutar.

## Mi contribución

<!-- Escribe aquí qué hiciste tú: diseño de la base de datos, capas, formularios, reporte, etc. -->

## Aprendizajes

- Separar una aplicación en capas de presentación, lógica y acceso a datos.
- Conectar una aplicación de escritorio con MySQL y escribir consultas con parámetros.
- Mantener consistente el inventario al registrar ventas.
- Generar reportes por rango de fechas.
using System;


namespace TIENDAC_MySQL.Modelos
{
    /// <summary>
    /// ModeloProducto
    /// Representa la estructura de un producto dentro del sistema.
    /// Esta clase funciona como contenedor de datos (DTO) para 
    /// transferir información entre la capa de datos y la lógica de negocio.
    /// </summary>
    internal class ModeloProducto
    {
        // Campos privados del producto
        int idProducto;
        string nombreProducto;
        double precioProducto;
        int stockProducto;

        /// <summary>
        /// Identificador único del producto en la base de datos.
        /// </summary>
        public int IdProducto { get => idProducto; set => idProducto = value; }

        /// <summary>
        /// Nombre del producto.
        /// </summary>
        public string NombreProducto { get => nombreProducto; set => nombreProducto = value; }

        /// <summary>
        /// Precio unitario del producto.
        /// </summary>
        public double PrecioProducto { get => precioProducto; set => precioProducto = value; }

        /// <summary>
        /// Cantidad disponible en inventario.
        /// </summary>
        public int StockProducto { get => stockProducto; set => stockProducto = value; }
    }
}


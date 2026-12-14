using MySql.Data.MySqlClient;
using System;

namespace TIENDAC_MySQL.Configuracion
{
    /// <summary>
    /// Clase encargada de gestionar la conexión con la base de datos MySQL.
    /// Proporciona métodos para establecer, abrir y cerrar la conexión.
    /// Forma parte de la capa de acceso a datos del sistema.
    /// </summary>
    internal class CConexion
    {
        /// <summary>
        /// Objeto de conexión reutilizable para evitar múltiples instancias.
        /// </summary>
        private MySqlConnection conectar = null;

        // --- Parámetros de conexión ---
        private static string usuario = "root";           // Usuario del servidor MySQL
        private static string contrasenia = "tu_contraseña";    // Contraseña del usuario
        private static string bd = "tienda";              // Base de datos utilizada
        private static string ip = "localhost";           // Dirección del servidor
        private static string puerto = "3306";            // Puerto de conexión

        /// <summary>
        /// Cadena de conexión construida con los parámetros definidos.
        /// </summary>
        private string cadena = $"server={ip};Port={puerto};Database={bd};Uid={usuario};Pwd={contrasenia};";

        /// <summary>
        /// Método que crea o devuelve la conexión MySQL lista para usarse.
        /// Si la conexión ya está creada, solo la retorna.
        /// </summary>
        /// <returns>Instancia de <see cref="MySqlConnection"/> configurada.</returns>
        public MySqlConnection EstableceConexion()
        {
            if (conectar == null)
            {
                // Se inicializa la conexión solo una vez.
                conectar = new MySqlConnection(cadena);
            }
            return conectar;
        }

        /// <summary>
        /// Abre la conexión con la base de datos si aún no está abierta.
        /// </summary>
        public void AbrirConexion()
        {
            MySqlConnection cnn = EstableceConexion();

            // Solo abre si está cerrada para evitar excepciones.
            if (cnn.State == System.Data.ConnectionState.Closed)
            {
                cnn.Open();
            }
        }

        /// <summary>
        /// Cierra la conexión con la base de datos si está actualmente abierta.
        /// </summary>
        public void CerrarConexion()
        {
            MySqlConnection cnn = EstableceConexion();

            // Solo cierra si está abierta para evitar errores.
            if (cnn.State == System.Data.ConnectionState.Open)
            {
                cnn.Close();
            }
        }
    }
}




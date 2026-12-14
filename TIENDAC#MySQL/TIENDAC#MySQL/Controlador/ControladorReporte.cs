using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TIENDAC_MySQL.Controlador
{
    /// <summary>
    /// Clase encargada de gestionar las consultas relacionadas con reportes,
    /// incluyendo búsqueda de facturas, detalle de productos y reportes por fecha.
    /// </summary>
    internal class ControladorReporte
    {
        /// <summary>
        /// Busca una factura por su número e inserta los datos del cliente
        /// en los controles correspondientes.
        /// </summary>
        /// <param name="numeroFactura">Caja de texto con el ID de factura a buscar.</param>
        /// <param name="numeroFacturaEncontrado">Etiqueta donde se mostrará el ID encontrado.</param>
        /// <param name="fechaFacturaEncontrado">Etiqueta donde se mostrará la fecha de la factura.</param>
        /// <param name="nombreClienteEncontrado">Etiqueta donde se mostrará el nombre del cliente.</param>
        /// <param name="appaternoClienteEncontrado">Etiqueta donde se mostrará el apellido paterno.</param>
        /// <param name="apmaternoClienteEncontrado">Etiqueta donde se mostrará el apellido materno.</param>
        public void BuscarFacturaMostrarDatosCliente(
            TextBox numeroFactura,
            Label numeroFacturaEncontrado,
            Label fechaFacturaEncontrado,
            Label nombreClienteEncontrado,
            Label appaternoClienteEncontrado,
            Label apmaternoClienteEncontrado)
        {
            Configuracion.CConexion objetoConexion = new Configuracion.CConexion();

            // Consulta SQL para obtener datos de factura + cliente
            string sql =
                "SELECT factura.idfactura, factura.fechafactura, cliente.nombres, cliente.appaterno, cliente.apmaterno " +
                "FROM factura " +
                "INNER JOIN cliente ON cliente.idCliente = factura.fkcliente " +
                "WHERE factura.idfactura = @idfactura;";

            try
            {
                MySqlConnection conexion = objetoConexion.EstableceConexion();

                // Asegurar que la conexión esté abierta
                if (conexion.State != System.Data.ConnectionState.Open)
                    conexion.Open();

                MySqlCommand comando = new MySqlCommand(sql, conexion);
                comando.Parameters.AddWithValue("@idfactura", int.Parse(numeroFactura.Text));

                MySqlDataReader reader = comando.ExecuteReader();

                // Si existe la factura, mostrar datos
                if (reader.Read())
                {
                    numeroFacturaEncontrado.Text = reader["idfactura"].ToString();
                    fechaFacturaEncontrado.Text = DateTime.Parse(reader["fechafactura"].ToString())
                                                  .ToString("yyyy-MM-dd");
                    nombreClienteEncontrado.Text = reader["nombres"].ToString();
                    appaternoClienteEncontrado.Text = reader["appaterno"].ToString();
                    apmaternoClienteEncontrado.Text = reader["apmaterno"].ToString();
                }
                else
                {
                    // Si no existe, limpiar campos
                    numeroFacturaEncontrado.Text = "-----";
                    fechaFacturaEncontrado.Text = "-----";
                    nombreClienteEncontrado.Text = "-----";
                    appaternoClienteEncontrado.Text = "-----";
                    apmaternoClienteEncontrado.Text = "-----";

                    MessageBox.Show("No se encontró la factura.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar la factura: " + ex.Message);
            }
            finally
            {
                objetoConexion.CerrarConexion();
            }
        }

        /// <summary>
        /// Obtiene los productos asociados a una factura y los muestra en un DataGridView.
        /// También calcula el total y el IVA.
        /// </summary>
        /// <param name="numeroFactura">Número de factura a buscar.</param>
        /// <param name="tablaTotalProductos">Tabla donde se mostrarán los productos vendidos.</param>
        /// <param name="IVA">Etiqueta para mostrar el valor del IVA.</param>
        /// <param name="total">Etiqueta para mostrar el total general.</param>
        public void BuscarFacturaMostrarDatosProductos(
            TextBox numeroFactura,
            DataGridView tablaTotalProductos,
            Label IVA,
            Label total)
        {
            Configuracion.CConexion objetoConexion = new Configuracion.CConexion();

            // Modelo para la tabla
            DataTable modelo = new DataTable();
            modelo.Columns.Add("N.Producto", typeof(string));
            modelo.Columns.Add("Cantidad", typeof(int));
            modelo.Columns.Add("PrecioVenta", typeof(double));
            modelo.Columns.Add("Subtotal", typeof(double));

            tablaTotalProductos.DataSource = modelo;

            NumberFormatInfo formato = new NumberFormatInfo();
            formato.NumberDecimalDigits = 2;

            string sql =
                "SELECT producto.nombre, detalle.cantidad, detalle.precioventa " +
                "FROM detalle " +
                "INNER JOIN factura ON factura.idfactura = detalle.fkfactura " +
                "INNER JOIN producto ON producto.idproducto = detalle.fkproducto " +
                "WHERE factura.idfactura = @idfactura;";

            try
            {
                MySqlConnection conexion = objetoConexion.EstableceConexion();

                if (conexion.State != ConnectionState.Open)
                    conexion.Open();

                MySqlCommand comando = new MySqlCommand(sql, conexion);
                comando.Parameters.AddWithValue("@idfactura", int.Parse(numeroFactura.Text));

                MySqlDataReader rs = comando.ExecuteReader();

                double totalFactura = 0.0;
                double valorIVA = 0.16;

                // Llenar tabla con cada producto
                while (rs.Read())
                {
                    string nombreProducto = rs["nombre"].ToString();
                    int cantidad = rs.GetInt32("cantidad");
                    double precioVenta = rs.GetDouble("precioVenta");
                    double subtotal = cantidad * precioVenta;

                    totalFactura += subtotal;

                    modelo.Rows.Add(nombreProducto, cantidad, precioVenta, subtotal);
                }

                // Cálculo final
                double totalIVA = totalFactura * valorIVA;

                IVA.Text = totalIVA.ToString("N", formato);
                total.Text = totalFactura.ToString("N", formato);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar datos: " + ex.ToString());
            }
            finally
            {
                objetoConexion.CerrarConexion();
            }
        }

        /// <summary>
        /// Muestra todas las ventas realizadas entre dos fechas,
        /// desglosando los productos de cada factura y calculando el total general.
        /// </summary>
        /// <param name="desde">Fecha inicial seleccionada.</param>
        /// <param name="hasta">Fecha final seleccionada.</param>
        /// <param name="tablaventas">Tabla donde se mostrarán todas las ventas.</param>
        /// <param name="totalGeneral">Etiqueta donde se mostrará el total acumulado.</param>
        public void MostrarTotalVentasPorFecha(
            DateTimePicker desde,
            DateTimePicker hasta,
            DataGridView tablaventas,
            Label totalGeneral)
        {
            Configuracion.CConexion objetoConexion = new Configuracion.CConexion();

            DataTable modelo = new DataTable();
            modelo.Columns.Add("idFactura", typeof(int));
            modelo.Columns.Add("FechaFactura", typeof(DateTime));
            modelo.Columns.Add("N.Producto", typeof(string));
            modelo.Columns.Add("Cantidad", typeof(int));
            modelo.Columns.Add("PrecioVenta", typeof(double));
            modelo.Columns.Add("Subtotal", typeof(double));

            tablaventas.DataSource = modelo;

            NumberFormatInfo formato = new NumberFormatInfo();
            formato.NumberDecimalDigits = 2;

            string sql =
                "SELECT factura.idfactura, factura.fechaFactura, producto.nombre, detalle.cantidad, detalle.precioventa " +
                "FROM detalle " +
                "INNER JOIN factura ON factura.idfactura = detalle.fkfactura " +
                "INNER JOIN producto ON producto.idproducto = detalle.fkproducto " +
                "WHERE factura.fechaFactura BETWEEN @fechadesde AND @fechahasta;";

            try
            {
                MySqlConnection conexion = objetoConexion.EstableceConexion();

                if (conexion.State != ConnectionState.Open)
                    conexion.Open();

                MySqlCommand comando = new MySqlCommand(sql, conexion);
                comando.Parameters.AddWithValue("@fechadesde", desde.Value);
                comando.Parameters.AddWithValue("@fechahasta", hasta.Value);

                MySqlDataReader rs = comando.ExecuteReader();

                double totalFactura = 0.0;

                while (rs.Read())
                {
                    int idFactura = rs.GetInt32("idfactura");
                    DateTime fechaFactura = rs.GetDateTime("fechaFactura");

                    string nombreProducto = rs.GetString("nombre");
                    int cantidad = rs.GetInt32("cantidad");
                    double precioVenta = rs.GetDouble("precioVenta");
                    double subtotal = cantidad * precioVenta;

                    totalFactura += subtotal;

                    modelo.Rows.Add(idFactura, fechaFactura, nombreProducto, cantidad, precioVenta, subtotal);
                }

                totalGeneral.Text = totalFactura.ToString("N", formato);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar los datos: " + ex.ToString());
            }
            finally
            {
                objetoConexion.CerrarConexion();
            }
        }
    }
}


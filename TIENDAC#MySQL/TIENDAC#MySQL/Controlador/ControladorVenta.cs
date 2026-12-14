using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TIENDAC_MySQL.Configuracion;
using TIENDAC_MySQL.Modelos;

namespace TIENDAC_MySQL.Controlador
{
    internal class ControladorVenta
    {
        /// <summary>
        /// Busca productos usando coincidencia parcial por nombre.
        /// Muestra los resultados en un DataGridView.
        /// </summary>
        public void BuscarProducto(TextBox nombreProducto, DataGridView tablaTotalProductos)
        {
            Configuracion.CConexion objetoConexion = new Configuracion.CConexion();
            Modelos.ModeloProducto objetoProducto = new Modelos.ModeloProducto();

            // Modelo de tabla para mostrar los productos encontrados
            DataTable modelo = new DataTable();
            modelo.Columns.Add("id", typeof(int));
            modelo.Columns.Add("NombreP", typeof(string));
            modelo.Columns.Add("PrecioP", typeof(double));
            modelo.Columns.Add("Stock", typeof(int));

            tablaTotalProductos.DataSource = modelo;

            try
            {
                if (nombreProducto.Text == "")
                {
                    tablaTotalProductos.DataSource = null;
                }
                else
                {
                    string sql = "SELECT * FROM producto WHERE nombre LIKE CONCAT('%', @nombre, '%');";

                    MySqlConnection conexion = objetoConexion.EstableceConexion();
                    objetoConexion.AbrirConexion();

                    MySqlCommand comando = new MySqlCommand(sql, conexion);
                    comando.Parameters.AddWithValue("@nombre", nombreProducto.Text);

                    // Obtener los resultados de la BD
                    MySqlDataAdapter adaptador = new MySqlDataAdapter(comando);
                    DataSet ds = new DataSet();
                    adaptador.Fill(ds);
                    DataTable dt = ds.Tables[0];

                    // Pasar valores al modelo
                    foreach (DataRow row in dt.Rows)
                    {
                        objetoProducto.IdProducto = Convert.ToInt32(row["idproducto"]);
                        objetoProducto.NombreProducto = row["nombre"].ToString();
                        objetoProducto.PrecioProducto = Convert.ToDouble(row["precioProducto"]);
                        objetoProducto.StockProducto = Convert.ToInt32(row["stock"]);

                        modelo.Rows.Add(
                            objetoProducto.IdProducto,
                            objetoProducto.NombreProducto,
                            objetoProducto.PrecioProducto,
                            objetoProducto.StockProducto
                        );
                    }

                    tablaTotalProductos.DataSource = modelo;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar los productos: " + ex.Message);
            }
            finally
            {
                objetoConexion.CerrarConexion();
            }
        }

        /// <summary>
        /// Llena los campos de producto cuando el usuario selecciona una fila.
        /// </summary>
        public void SeleccionarProductoVenta(DataGridView totalProductos, TextBox id, TextBox nombre, TextBox precioProducto, TextBox stock, TextBox precioFinal)
        {
            try
            {
                int fila = totalProductos.CurrentRow.Index;

                id.Text = totalProductos.Rows[fila].Cells[0].Value.ToString();
                nombre.Text = totalProductos.Rows[fila].Cells[1].Value.ToString();
                precioProducto.Text = totalProductos.Rows[fila].Cells[2].Value.ToString();
                stock.Text = totalProductos.Rows[fila].Cells[3].Value.ToString();

                // Precio inicial mostrado como precio final
                precioFinal.Text = precioProducto.Text;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al seleccionar producto: " + ex.Message);
            }
        }

        /// <summary>
        /// Busca clientes por nombre y los muestra en un DataGridView.
        /// </summary>
        public void BuscarCliente(TextBox nombreCliente, DataGridView tablaTotalCliente)
        {
            Configuracion.CConexion objetoConexion = new Configuracion.CConexion();
            Modelos.ModeloCliente objetoCliente = new Modelos.ModeloCliente();

            DataTable modelo = new DataTable();
            modelo.Columns.Add("id", typeof(int));
            modelo.Columns.Add("Nombres", typeof(string));
            modelo.Columns.Add("ApPaterno", typeof(string));
            modelo.Columns.Add("ApMaterno", typeof(string));

            tablaTotalCliente.DataSource = modelo;

            try
            {
                if (nombreCliente.Text == "")
                {
                    tablaTotalCliente.DataSource = null;
                }
                else
                {
                    string sql = "select * from cliente where cliente.nombres like concat('%', @nombres, '%');";

                    MySqlConnection conexion = objetoConexion.EstableceConexion();
                    objetoConexion.AbrirConexion();

                    MySqlCommand comando = new MySqlCommand(sql, conexion);
                    comando.Parameters.AddWithValue("@nombres", nombreCliente.Text);

                    MySqlDataAdapter adaptador = new MySqlDataAdapter(comando);
                    DataSet ds = new DataSet();
                    adaptador.Fill(ds);

                    DataTable dt = ds.Tables[0];

                    foreach (DataRow row in dt.Rows)
                    {
                        objetoCliente.IdCliente = Convert.ToInt32(row["idcliente"]);
                        objetoCliente.Nombres = row["nombres"].ToString();
                        objetoCliente.ApPaterno = row["appaterno"].ToString();
                        objetoCliente.ApMaterno = row["apmaterno"].ToString();

                        modelo.Rows.Add(
                            objetoCliente.IdCliente,
                            objetoCliente.Nombres,
                            objetoCliente.ApPaterno,
                            objetoCliente.ApMaterno
                        );
                    }

                    tablaTotalCliente.DataSource = modelo;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar el cliente " + ex.Message);
            }
            finally
            {
                objetoConexion.CerrarConexion();
            }
        }

        /// <summary>
        /// Llena los cuadros de texto con los datos del cliente seleccionado.
        /// </summary>
        public void SeleccionarClienteVenta(DataGridView totalclientes, TextBox id, TextBox nombres, TextBox appaterno, TextBox apmaterno)
        {
            try
            {
                int fila = totalclientes.CurrentRow.Index;

                id.Text = totalclientes.Rows[fila].Cells[0].Value.ToString();
                nombres.Text = totalclientes.Rows[fila].Cells[1].Value.ToString();
                appaterno.Text = totalclientes.Rows[fila].Cells[2].Value.ToString();
                apmaterno.Text = totalclientes.Rows[fila].Cells[3].Value.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al seleccionar el cliente: " + ex.Message);
            }
        }

        /// <summary>
        /// Agrega un producto al resumen de venta, evitando duplicados y validando stock.
        /// </summary>
        public void PasarProductosVenta(DataGridView tablaresumen, TextBox idProducto, TextBox nombreProducto, TextBox precioProducto, TextBox cantidadVenta, TextBox stock)
        {
            try
            {
                DataTable modelo = (DataTable)tablaresumen.DataSource;

                // Si la tabla está vacía, se crea la estructura.
                if (modelo == null)
                {
                    modelo = new DataTable();
                    modelo.Columns.Add("id", typeof(string));
                    modelo.Columns.Add("NombreProducto", typeof(string));
                    modelo.Columns.Add("precioProducto", typeof(double));
                    modelo.Columns.Add("Cantidad", typeof(double));
                    modelo.Columns.Add("Subtotal", typeof(double));

                    tablaresumen.DataSource = modelo;
                }

                int stockDisponible = int.Parse(stock.Text);
                string idProductoTexo = idProducto.Text;

                // Evitar productos duplicados
                foreach (DataRow row in modelo.Rows)
                {
                    if (row["id"].ToString() == idProductoTexo)
                    {
                        MessageBox.Show("El producto ya fue registrado :)");
                        return;
                    }
                }

                // Validaciones de cantidad
                if (string.IsNullOrWhiteSpace(cantidadVenta.Text))
                {
                    MessageBox.Show("Ingresa una cantidad válida");
                    return;
                }

                if (!int.TryParse(cantidadVenta.Text, out int cantidad))
                {
                    MessageBox.Show("La cantidad debe ser un número entero");
                    return;
                }

                if (cantidad <= 0)
                {
                    MessageBox.Show("La cantidad debe ser mayor que 0");
                    return;
                }

                if (cantidad > stockDisponible)
                {
                    MessageBox.Show("La cantidad es mayor al stock disponible");
                    return;
                }

                double precioUnitario = double.Parse(precioProducto.Text);
                double subtotal = precioUnitario * cantidad;

                modelo.Rows.Add(idProductoTexo, nombreProducto.Text, precioUnitario, cantidad, subtotal);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar los productos :C " + ex.Message);
            }
        }

        /// <summary>
        /// Elimina la fila seleccionada en la tabla de resumen.
        /// </summary>
        public void EliminarProductoSeleccionado(DataGridView tablaResumen)
        {
            try
            {
                int indiceSeleccionado = tablaResumen.CurrentRow.Index;

                if (indiceSeleccionado >= 0)
                    tablaResumen.Rows.RemoveAt(indiceSeleccionado);
                else
                    MessageBox.Show("Seleccione una fila para eliminar");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar y seleccionar :C " + ex.Message);
            }
        }

        /// <summary>
        /// Calcula subtotal, IVA y total a pagar.
        /// </summary>
        public void CalcularTotalPagar(DataGridView tablaResumen, Label IVA, Label totalPagar)
        {
            double totalSubtotal = 0;
            double iva = 0.18;
            double totalIva = 0;

            foreach (DataGridViewRow row in tablaResumen.Rows)
            {
                if (row.Cells[4].Value != null)
                {
                    totalSubtotal += Convert.ToDouble(row.Cells[4].Value);
                }
            }

            totalIva = iva * totalSubtotal;

            totalPagar.Text = totalSubtotal.ToString("N");
            IVA.Text = totalIva.ToString("N");
        }

        /// <summary>
        /// Crea una factura nueva para el cliente seleccionado.
        /// </summary>
        public void CrearFactura(TextBox codCliente)
        {
            Configuracion.CConexion objetoConexion = new Configuracion.CConexion();
            Modelos.ModeloCliente objetoCliente = new ModeloCliente();

            string consulta = "INSERT INTO factura (fechaFactura, fkcliente) VALUES (CURDATE(), @fkcliente);";

            try
            {
                objetoCliente.IdCliente = int.Parse(codCliente.Text);

                using (MySqlConnection conexion = objetoConexion.EstableceConexion())
                {
                    conexion.Open();

                    using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@fkcliente", objetoCliente.IdCliente);
                        comando.ExecuteNonQuery();

                        MessageBox.Show("Se creó la factura correctamente 💗✨");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear la factura: " + ex.Message);
            }
        }

        /// <summary>
        /// Inserta cada producto de la venta en la tabla detalle y descuenta stock.
        /// </summary>
        public void RealizarVenta(DataGridView tablaResumenVenta)
        {
            Configuracion.CConexion objetoConexion = new Configuracion.CConexion();

            string consultaDetalle =
            "INSERT INTO detalle (fkfactura, fkproducto, cantidad, precioVenta) " +
            "VALUES ((SELECT MAX(idfactura) FROM factura), @fkproducto, @cantidad, @precioVenta);";

            string consultaStock = "UPDATE producto SET stock = stock - @cantidad WHERE idproducto = @idproducto;";

            MySqlConnection conexion = null;

            try
            {
                conexion = objetoConexion.EstableceConexion();
                conexion.Open();

                MySqlCommand comandoDetalle = new MySqlCommand(consultaDetalle, conexion);
                MySqlCommand comandoStock = new MySqlCommand(consultaStock, conexion);

                foreach (DataGridViewRow row in tablaResumenVenta.Rows)
                {
                    if (row.Cells[0].Value != null)
                    {
                        int idProducto = Convert.ToInt32(row.Cells[0].Value);
                        int cantidad = Convert.ToInt32(row.Cells[3].Value);
                        double precioVenta = Convert.ToDouble(row.Cells[2].Value);

                        // Insertar detalle
                        comandoDetalle.Parameters.Clear();
                        comandoDetalle.Parameters.AddWithValue("@fkproducto", idProducto);
                        comandoDetalle.Parameters.AddWithValue("@cantidad", cantidad);
                        comandoDetalle.Parameters.AddWithValue("@precioVenta", precioVenta);
                        comandoDetalle.ExecuteNonQuery();

                        // Actualizar stock
                        comandoStock.Parameters.Clear();
                        comandoStock.Parameters.AddWithValue("@cantidad", cantidad);
                        comandoStock.Parameters.AddWithValue("@idproducto", idProducto);
                        comandoStock.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Venta realizada");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al vender; error: " + ex.ToString());
            }
            finally
            {
                if (conexion != null && conexion.State == ConnectionState.Open)
                {
                    conexion.Close();
                }
            }
        }

        /// <summary>
        /// Limpia todos los campos luego de completar una venta.
        /// </summary>
        public void LimpiarCamposLuegoVenta(TextBox buscarCliente, DataGridView tablaCliente, TextBox buscarProducto, DataGridView tablaProductos,
            TextBox selectIdCliente, TextBox selectNombreCliente, TextBox selectAppaternoCliente, TextBox selectApmaternoCliente,
            TextBox selectIdProducto, TextBox selectNombreProducto, TextBox selectPrecioProducto, TextBox selectStockProducto,
            TextBox precioVentaFinal, TextBox cantidadVenta, DataGridView tablaResumenVenta, Label lbliva, Label totalApagar)
        {
            buscarCliente.Text = "";
            tablaCliente.DataSource = null;

            buscarProducto.Text = "";
            tablaProductos.DataSource = null;

            selectIdCliente.Text = "";
            selectNombreCliente.Text = "";
            selectAppaternoCliente.Text = "";
            selectApmaternoCliente.Text = "";

            selectIdProducto.Text = "";
            selectNombreProducto.Text = "";
            selectPrecioProducto.Text = "";
            selectStockProducto.Text = "";

            precioVentaFinal.Text = "";
            precioVentaFinal.ReadOnly = true;

            cantidadVenta.Text = "";

            tablaResumenVenta.DataSource = null;

            lbliva.Text = "-----";
            totalApagar.Text = "-----";
        }

        /// <summary>
        /// Obtiene el número de la última factura registrada en la base de datos
        /// y lo muestra en el Label correspondiente.
        /// </summary>
        /// <param name="ultimaFactura">Label donde se mostrará el número de la última factura encontrada.</param>

        public void MostrarUltimaFactura(Label ultimaFactura)
        {
            // Crear instancia de la clase de conexión
            Configuracion.CConexion objetoConexion = new Configuracion.CConexion();

            // Consulta SQL para obtener el ID más alto (última factura)
            string sql = "SELECT MAX(idfactura) AS UltimaFactura FROM factura;";

            try
            {
                // Obtener conexión
                MySqlConnection conexion = objetoConexion.EstableceConexion();

                // Asegurar que la conexión esté abierta
                if (conexion.State != ConnectionState.Open)
                {
                    conexion.Open();
                }

                // Ejecutar comando SQL
                MySqlCommand comando = new MySqlCommand(sql, conexion);
                MySqlDataReader reader = comando.ExecuteReader();

                // Si la consulta devuelve datos, mostrar la última factura
                if (reader.Read())
                {
                    ultimaFactura.Text = reader["UltimaFactura"].ToString();
                }
            }
            catch (Exception ex)
            {
                // Mostrar error si algo falló durante la ejecución
                MessageBox.Show("Error al mostrar la última factura: " + ex.Message);
            }
            finally
            {
                // Cerrar conexión siempre, haya error o no
                objetoConexion.CerrarConexion();
            }
        }
    }
}

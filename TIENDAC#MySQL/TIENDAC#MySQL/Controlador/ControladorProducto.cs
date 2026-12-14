using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TIENDAC_MySQL.Configuracion;
using TIENDAC_MySQL.Modelos;

namespace TIENDAC_MySQL.Controlador
{
    /// <summary>
    /// Controlador encargado de gestionar las operaciones CRUD de los productos.
    /// Incluye métodos para mostrar, agregar, seleccionar, modificar y eliminar productos.
    /// </summary>
    internal class ControladorProducto
    {
        /// <summary>
        /// Consulta la base de datos y muestra todos los productos en un DataGridView.
        /// </summary>
        /// <param name="tablaTotalProductos">Tabla destino donde se mostrarán los productos.</param>
        public void MostrarProductos(DataGridView tablaTotalProductos)
        {
            CConexion objetoConexion = new CConexion();
            ModeloProducto objetoProducto = new ModeloProducto();

            // Crear estructura de la tabla
            DataTable modelo = new DataTable();
            modelo.Columns.Add("id", typeof(int));
            modelo.Columns.Add("NombreP", typeof(string));
            modelo.Columns.Add("Precio", typeof(double));
            modelo.Columns.Add("Stock", typeof(double));

            tablaTotalProductos.DataSource = modelo;

            string sql = "SELECT idproducto, nombre, precioProducto, stock FROM producto;";

            try
            {
                MySqlConnection conexion = objetoConexion.EstableceConexion();
                MySqlCommand comando = new MySqlCommand(sql, conexion);
                MySqlDataAdapter adaptador = new MySqlDataAdapter(comando);

                DataSet ds = new DataSet();
                adaptador.Fill(ds);

                DataTable dt = ds.Tables[0];

                // Se recorren los resultados y se agregan al modelo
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
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar los productos: " + ex.ToString());
            }
            finally
            {
                objetoConexion.CerrarConexion();
            }
        }

        // ==========================================
        // AGREGAR PRODUCTO
        // ==========================================

        /// <summary>
        /// Inserta un nuevo producto en la base de datos.
        /// </summary>
        public void AgregarProducto(TextBox nombres, TextBox precioProducto, TextBox stock)
        {
            CConexion objetoConexion = new CConexion();
            ModeloProducto objetoProducto = new ModeloProducto();

            string consulta =
                "INSERT INTO producto(nombre, precioProducto, stock) VALUES (@nombre, @precioProducto, @stock);";

            try
            {
                // Asignación de valores del formulario
                objetoProducto.NombreProducto = nombres.Text;
                objetoProducto.PrecioProducto = double.Parse(precioProducto.Text);
                objetoProducto.StockProducto = int.Parse(stock.Text);

                MySqlConnection conexion = objetoConexion.EstableceConexion();
                objetoConexion.AbrirConexion();

                MySqlCommand comando = new MySqlCommand(consulta, conexion);

                comando.Parameters.AddWithValue("@nombre", objetoProducto.NombreProducto);
                comando.Parameters.AddWithValue("@precioProducto", objetoProducto.PrecioProducto);
                comando.Parameters.AddWithValue("@stock", objetoProducto.StockProducto);

                comando.ExecuteNonQuery();
                MessageBox.Show("Producto agregado correctamente ✨");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar producto: " + ex.Message);
            }
            finally
            {
                objetoConexion.CerrarConexion();
            }
        }

        // ==========================================
        // SELECCIONAR PRODUCTO
        // ==========================================

        /// <summary>
        /// Copia los datos de una fila seleccionada del DataGridView hacia TextBox del formulario.
        /// </summary>
        public void Seleccionar(DataGridView totalProductos, TextBox id, TextBox nombre, TextBox precioProducto, TextBox stock)
        {
            try
            {
                int fila = totalProductos.CurrentRow.Index;

                id.Text = totalProductos.Rows[fila].Cells[0].Value.ToString();
                nombre.Text = totalProductos.Rows[fila].Cells[1].Value.ToString();
                precioProducto.Text = totalProductos.Rows[fila].Cells[2].Value.ToString();
                stock.Text = totalProductos.Rows[fila].Cells[3].Value.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al seleccionar producto: " + ex.Message);
            }
        }

        // ==========================================
        // MODIFICAR PRODUCTO
        // ==========================================

        /// <summary>
        /// Modifica los datos de un producto existente en la base de datos.
        /// </summary>
        public void ModificarProducto(TextBox id, TextBox nombre, TextBox precioProducto, TextBox stock)
        {
            CConexion objetoConexion = new CConexion();
            ModeloProducto objetoProducto = new ModeloProducto();

            string consulta =
                "UPDATE producto SET nombre=@nombre, precioProducto=@precio, stock=@stock " +
                "WHERE idproducto=@idProducto;";

            try
            {
                objetoProducto.IdProducto = int.Parse(id.Text);
                objetoProducto.NombreProducto = nombre.Text;
                objetoProducto.PrecioProducto = double.Parse(precioProducto.Text);
                objetoProducto.StockProducto = int.Parse(stock.Text);

                MySqlConnection conexion = objetoConexion.EstableceConexion();
                objetoConexion.AbrirConexion();

                MySqlCommand comando = new MySqlCommand(consulta, conexion);

                comando.Parameters.AddWithValue("@idProducto", objetoProducto.IdProducto);
                comando.Parameters.AddWithValue("@nombre", objetoProducto.NombreProducto);
                comando.Parameters.AddWithValue("@precio", objetoProducto.PrecioProducto);
                comando.Parameters.AddWithValue("@stock", objetoProducto.StockProducto);

                comando.ExecuteNonQuery();
                MessageBox.Show("Producto modificado correctamente ✔");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar producto: " + ex.Message);
            }
            finally
            {
                objetoConexion.CerrarConexion();
            }
        }

        // ==========================================
        // ELIMINAR PRODUCTO
        // ==========================================

        /// <summary>
        /// Elimina un producto por su ID.
        /// </summary>
        public void EliminarProducto(TextBox id)
        {
            CConexion objetoConexion = new CConexion();
            ModeloProducto objetoProducto = new ModeloProducto();

            string consulta = "DELETE FROM producto WHERE idproducto=@idProducto;";

            try
            {
                objetoProducto.IdProducto = int.Parse(id.Text);

                MySqlConnection conexion = objetoConexion.EstableceConexion();
                objetoConexion.AbrirConexion();

                MySqlCommand comando = new MySqlCommand(consulta, conexion);

                comando.Parameters.AddWithValue("@idProducto", objetoProducto.IdProducto);

                comando.ExecuteNonQuery();
                MessageBox.Show("Producto eliminado correctamente ❌✔");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar producto: " + ex.Message);
            }
            finally
            {
                objetoConexion.CerrarConexion();
            }
        }

        // ==========================================
        // LIMPIAR CAMPOS
        // ==========================================

        /// <summary>
        /// Limpia todos los campos del formulario asociados a los productos.
        /// </summary>
        public void LimpiarCampos(TextBox id, TextBox nombre, TextBox precioProducto, TextBox stock)
        {
            id.Text = "";
            nombre.Text = "";
            precioProducto.Text = "";
            stock.Text = "";
        }
    }
}





using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using System;
using System.Data;
using System.Windows.Forms;
using TIENDAC_MySQL.Configuracion;
using TIENDAC_MySQL.Modelos;

namespace TIENDAC_MySQL.Controlador
{
    /// <summary>
    /// Controlador encargado de gestionar las operaciones CRUD de los clientes.
    /// Permite mostrar, agregar, modificar, eliminar y seleccionar registros
    /// desde la base de datos hacia los formularios.
    /// </summary>
    internal class ControladorCliente
    {
        /// <summary>
        /// Muestra todos los clientes registrados en la base de datos 
        /// y los carga en un DataGridView.
        /// </summary>
        /// <param name="tablaTotalClientes">Tabla donde se mostrarán los datos.</param>
        public void MostrarClientes(DataGridView tablaTotalClientes)
        {
            CConexion objetoConexion = new CConexion();
            ModeloCliente objetoCliente = new ModeloCliente();
            DataTable modelo = new DataTable();

            // Definir columnas del modelo visual.
            modelo.Columns.Add("id", typeof(int));
            modelo.Columns.Add("Nombres", typeof(string));
            modelo.Columns.Add("ApPaterno", typeof(string));
            modelo.Columns.Add("ApMaterno", typeof(string));

            tablaTotalClientes.DataSource = modelo;

            string sql = "SELECT idCliente, nombres, appaterno, apmaterno FROM cliente;";

            try
            {
                MySqlConnection conexion = objetoConexion.EstableceConexion();
                MySqlCommand comando = new MySqlCommand(sql, conexion);
                MySqlDataAdapter adaptador = new MySqlDataAdapter(comando);

                DataSet ds = new DataSet();
                adaptador.Fill(ds);

                DataTable dt = ds.Tables[0];

                // Rellenar el DataTable con los datos obtenidos de la BD
                foreach (DataRow row in dt.Rows)
                {
                    objetoCliente.IdCliente = Convert.ToInt32(row["idCliente"]);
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

                tablaTotalClientes.DataSource = modelo;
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
        /// Inserta un nuevo cliente en la base de datos.
        /// </summary>
        public void AgregarCliente(TextBox nombre, TextBox appaterno, TextBox apmaterno)
        {
            CConexion objetoConexion = new CConexion();
            ModeloCliente cliente = new ModeloCliente();

            string consulta = "INSERT INTO cliente(nombres, appaterno, apmaterno) " +
                              "VALUES (@nombre, @appaterno, @apmaterno);";

            try
            {
                // Obtener valores desde el formulario
                cliente.Nombres = nombre.Text;
                cliente.ApPaterno = appaterno.Text;
                cliente.ApMaterno = apmaterno.Text;

                MySqlConnection conexion = objetoConexion.EstableceConexion();
                objetoConexion.AbrirConexion();

                MySqlCommand comando = new MySqlCommand(consulta, conexion);

                comando.Parameters.AddWithValue("@nombre", cliente.Nombres);
                comando.Parameters.AddWithValue("@appaterno", cliente.ApPaterno);
                comando.Parameters.AddWithValue("@apmaterno", cliente.ApMaterno);

                comando.ExecuteNonQuery();
                MessageBox.Show("Se guardó correctamente 💗✨");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar los datos: " + ex.Message);
            }
            finally
            {
                objetoConexion.CerrarConexion();
            }
        }

        /// <summary>
        /// Llena los TextBox con los datos del cliente seleccionado en la tabla.
        /// </summary>
        public void Seleccionar(DataGridView totalClientes, TextBox id, TextBox nombres, TextBox appaterno, TextBox apmaterno)
        {
            int fila = totalClientes.CurrentRow.Index;

            try
            {
                if (fila >= 0)
                {
                    id.Text = totalClientes.Rows[fila].Cells[0].Value.ToString();
                    nombres.Text = totalClientes.Rows[fila].Cells[1].Value.ToString();
                    appaterno.Text = totalClientes.Rows[fila].Cells[2].Value.ToString();
                    apmaterno.Text = totalClientes.Rows[fila].Cells[3].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al seleccionar el cliente: " + ex.Message);
            }
        }

        /// <summary>
        /// Modifica los datos de un cliente existente en la base de datos.
        /// </summary>
        public void ModificarCliente(TextBox id, TextBox nombres, TextBox appaterno, TextBox apmaterno)
        {
            CConexion objetoConexion = new CConexion();
            ModeloCliente cliente = new ModeloCliente();

            string consulta = "UPDATE cliente SET nombres=@nombres, appaterno=@appaterno, " +
                              "apmaterno=@apmaterno WHERE idcliente=@idCliente;";

            try
            {
                cliente.IdCliente = int.Parse(id.Text);
                cliente.Nombres = nombres.Text;
                cliente.ApPaterno = appaterno.Text;
                cliente.ApMaterno = apmaterno.Text;

                MySqlConnection conexion = objetoConexion.EstableceConexion();
                objetoConexion.AbrirConexion();

                MySqlCommand comando = new MySqlCommand(consulta, conexion);

                comando.Parameters.AddWithValue("@idCliente", cliente.IdCliente);
                comando.Parameters.AddWithValue("@nombres", cliente.Nombres);
                comando.Parameters.AddWithValue("@appaterno", cliente.ApPaterno);
                comando.Parameters.AddWithValue("@apmaterno", cliente.ApMaterno);

                comando.ExecuteNonQuery();

                MessageBox.Show("Se modificó correctamente ✨");
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo modificar: " + ex.Message);
            }
            finally
            {
                objetoConexion.CerrarConexion();
            }
        }

        /// <summary>
        /// Limpia los campos del formulario de clientes.
        /// </summary>
        public void LimpiarCampos(TextBox id, TextBox nombres, TextBox appaterno, TextBox apmaterno)
        {
            id.Text = "";
            nombres.Text = "";
            appaterno.Text = "";
            apmaterno.Text = "";
        }

        /// <summary>
        /// Elimina un cliente de la base de datos según su ID.
        /// </summary>
        public void EliminarCliente(TextBox id)
        {
            CConexion objetoConexion = new CConexion();
            ModeloCliente cliente = new ModeloCliente();

            string consulta = "DELETE FROM cliente WHERE idcliente=@idCliente;";

            try
            {
                cliente.IdCliente = int.Parse(id.Text);

                MySqlConnection conexion = objetoConexion.EstableceConexion();
                objetoConexion.AbrirConexion();

                MySqlCommand comando = new MySqlCommand(consulta, conexion);

                comando.Parameters.AddWithValue("@idCliente", cliente.IdCliente);

                comando.ExecuteNonQuery();

                MessageBox.Show("Se eliminó correctamente ❗");
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se eliminó el cliente: " + ex.Message);
            }
            finally
            {
                objetoConexion.CerrarConexion();
            }
        }
    }
}



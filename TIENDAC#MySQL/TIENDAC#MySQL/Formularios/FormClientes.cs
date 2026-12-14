using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TIENDAC_MySQL.Configuracion;

namespace TIENDAC_MySQL.Formularios
{
    /// <summary>
    /// Formulario encargado de gestionar la información de los clientes.
    /// Permite agregar, modificar, eliminar y visualizar la lista de clientes 
    /// almacenados en la base de datos utilizando un DataGridView.
    /// </summary>
    public partial class FormClientes : Form
    {
        /// <summary>
        /// Constructor del formulario. Inicializa la interfaz,
        /// carga los clientes en el DataGridView y deja el campo ID como solo lectura.
        /// </summary>
        public FormClientes()
        {
            InitializeComponent();

            // Al cargar el formulario, se muestran los clientes.
            Controlador.ControladorCliente objetoCliente = new Controlador.ControladorCliente();
            objetoCliente.MostrarClientes(dgvclientes);

            // El ID no debe ser modificado manualmente por el usuario.
            txtid.ReadOnly = true;
        }

        private void label5_Click(object sender, EventArgs e)
        {
            // Vacío intencionalmente — solo para evitar errores del diseñador.
        }

        private void FormClientes_Load(object sender, EventArgs e)
        {
            // Evento preparado por si se necesita cargar algo adicional al iniciar.
        }

        private void dgvclientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Vacío para permitir el funcionamiento del diseñador.
        }

        /// <summary>
        /// Botón "Guardar". Agrega un nuevo cliente utilizando los datos
        /// ingresados en los TextBox, actualiza la tabla y limpia los campos.
        /// </summary>
        private void btnguardar_Click(object sender, EventArgs e)
        {
            Controlador.ControladorCliente objetoCliente = new Controlador.ControladorCliente();

            // Agrega un cliente nuevo.
            objetoCliente.AgregarCliente(txtnombres, txtappaterno, txtapmaterno);

            // Refresca la tabla con los nuevos datos.
            objetoCliente.MostrarClientes(dgvclientes);

            // Limpia los campos después de guardar.
            objetoCliente.LimpiarCampos(txtid, txtnombres, txtappaterno, txtapmaterno);
        }

        /// <summary>
        /// Evento que permite seleccionar un cliente desde el DataGridView
        /// y cargar sus datos en los controles correspondientes.
        /// </summary>
        private void dgvclientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Controlador.ControladorCliente objetoCliente = new Controlador.ControladorCliente();

            // Envía los datos seleccionados hacia los TextBox.
            objetoCliente.Seleccionar(dgvclientes, txtid, txtnombres, txtappaterno, txtapmaterno);
        }

        /// <summary>
        /// Botón "Modificar". Actualiza la información del cliente seleccionado
        /// usando los valores capturados en los TextBox.
        /// </summary>
        private void btnmodificar_Click(object sender, EventArgs e)
        {
            Controlador.ControladorCliente objetoCliente = new Controlador.ControladorCliente();

            // Modifica el registro actual del cliente.
            objetoCliente.ModificarCliente(txtid, txtnombres, txtappaterno, txtapmaterno);

            // Muestra la tabla actualizada.
            objetoCliente.MostrarClientes(dgvclientes);

            // Limpia los campos para una nueva operación.
            objetoCliente.LimpiarCampos(txtid, txtnombres, txtappaterno, txtapmaterno);
        }

        /// <summary>
        /// Botón "Eliminar". Elimina el cliente seleccionado utilizando el ID,
        /// actualiza el DataGridView y limpia los campos.
        /// </summary>
        private void btneliminar_Click(object sender, EventArgs e)
        {
            Controlador.ControladorCliente objetoCliente = new Controlador.ControladorCliente();

            // Elimina el cliente por ID.
            objetoCliente.EliminarCliente(txtid);

            // Refresca los datos del DataGridView.
            objetoCliente.MostrarClientes(dgvclientes);

            // Limpia los TextBox.
            objetoCliente.LimpiarCampos(txtid, txtnombres, txtappaterno, txtapmaterno);
        }
    }
}


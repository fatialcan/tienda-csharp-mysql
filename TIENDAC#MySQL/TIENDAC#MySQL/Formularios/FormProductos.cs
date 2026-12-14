using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TIENDAC_MySQL.Formularios
{
    /// <summary>
    /// Formulario encargado de gestionar los productos de la tienda.
    /// Permite agregar, modificar, eliminar y visualizar productos directamente
    /// desde la interfaz usando el DataGridView y los controles correspondientes.
    /// </summary>
    public partial class FormProductos : Form
    {
        /// <summary>
        /// Constructor del formulario. Carga los productos existentes en el DataGridView
        /// y marca el campo ID como solo lectura.
        /// </summary>
        public FormProductos()
        {
            InitializeComponent();

            // Al iniciar el formulario se llenan los productos en la tabla.
            Controlador.ControladorProducto objetoProducto = new Controlador.ControladorProducto();
            objetoProducto.MostrarProductos(dgvproductos);

            // El ID no debe ser modificado por el usuario manualmente.
            txtid.ReadOnly = true;
        }

        /// <summary>
        /// Evento del botón "Guardar". Inserta un nuevo producto utilizando los datos
        /// de los TextBox y actualiza la tabla de productos.
        /// </summary>
        private void btnguardar_Click(object sender, EventArgs e)
        {
            Controlador.ControladorProducto objetoProducto = new Controlador.ControladorProducto();

            // Inserta un nuevo producto en la base de datos.
            objetoProducto.AgregarProducto(txtnombreproducto, txtprecioproducto, txtstockproducto);

            // Refresca el DataGridView para mostrar el registro recién creado.
            objetoProducto.MostrarProductos(dgvproductos);

            // Limpia los campos para permitir nuevas capturas.
            objetoProducto.LimpiarCampos(txtid, txtnombreproducto, txtprecioproducto, txtstockproducto);
        }

        /// <summary>
        /// Evento necesario para que el diseñador de Visual Studio no marque error.
        /// Actualmente no implementa ninguna acción.
        /// </summary>
        private void dgvproductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Intencionalmente vacío.
        }

        /// <summary>
        /// Evento que se ejecuta al hacer clic en una fila del DataGridView.
        /// Permite seleccionar un producto y cargar sus datos en los TextBox.
        /// </summary>
        private void dgvproductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Controlador.ControladorProducto objetoProducto = new Controlador.ControladorProducto();

            // Carga la información del producto seleccionado.
            objetoProducto.Seleccionar(dgvproductos, txtid, txtnombreproducto, txtprecioproducto, txtstockproducto);
        }

        /// <summary>
        /// Evento del botón "Modificar". Actualiza los datos del producto seleccionado
        /// utilizando los valores capturados en los controles.
        /// </summary>
        private void btnmodificar_Click(object sender, EventArgs e)
        {
            Controlador.ControladorProducto objetoProducto = new Controlador.ControladorProducto();

            // Modifica el producto en la base de datos.
            objetoProducto.ModificarProducto(txtid, txtnombreproducto, txtprecioproducto, txtstockproducto);

            // Actualiza la tabla.
            objetoProducto.MostrarProductos(dgvproductos);

            // Limpia los campos.
            objetoProducto.LimpiarCampos(txtid, txtnombreproducto, txtprecioproducto, txtstockproducto);
        }

        /// <summary>
        /// Evento del botón "Limpiar". Borra el contenido de los TextBox del formulario.
        /// </summary>
        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            Controlador.ControladorProducto objetoProducto = new Controlador.ControladorProducto();

            // Limpia todos los TextBox del formulario.
            objetoProducto.LimpiarCampos(txtid, txtnombreproducto, txtprecioproducto, txtstockproducto);
        }

        /// <summary>
        /// Evento del botón "Eliminar". Borra completamente el producto seleccionado,
        /// actualiza la tabla y limpia los campos de texto.
        /// </summary>
        private void btneliminar_Click(object sender, EventArgs e)
        {
            Controlador.ControladorProducto objetoProducto = new Controlador.ControladorProducto();

            // Elimina el producto en base al ID cargado.
            objetoProducto.EliminarProducto(txtid);

            // Refresca la tabla de productos.
            objetoProducto.MostrarProductos(dgvproductos);

            // Limpia los campos después de eliminar.
            objetoProducto.LimpiarCampos(txtid, txtnombreproducto, txtprecioproducto, txtstockproducto);
        }
    }
}


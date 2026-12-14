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
    /// Formulario principal para realizar ventas dentro del sistema.
    /// Permite buscar clientes y productos, agregarlos a la venta,
    /// calcular el total, generar factura y mostrar la última factura creada.
    /// </summary>
    public partial class FormVentas : Form
    {
        /// <summary>
        /// Constructor del formulario.
        /// Inicializa componentes, bloquea campos que no deben editarse
        /// manualmente y muestra el número de la última factura registrada.
        /// </summary>
        public FormVentas()
        {
            InitializeComponent();

            // Campos de cliente no editables manualmente.
            txtidcliente.ReadOnly = true;
            txtnombrescliente.ReadOnly = true;
            txtappaternocliente.ReadOnly = true;
            txtapmaternocliente.ReadOnly = true;

            // Campos de producto no editables manualmente.
            txtidproducto.ReadOnly = true;
            txtnombreproducto.ReadOnly = true;
            txtprecioproducto.ReadOnly = true;
            txtstockproducto.ReadOnly = true;
            txtprecioventafinal.ReadOnly = true;

            // Mostrar la última factura registrada.
            Controlador.ControladorVenta objetoVenta = new Controlador.ControladorVenta();
            objetoVenta.MostrarUltimaFactura(lblultimafactura);
        }

        private void label5_Click(object sender, EventArgs e)
        {
            // Evento vacío generado automáticamente.
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Evento vacío generado automáticamente.
        }

        /// <summary>
        /// Evento del botón PAGAR.
        /// Crea la factura, registra la venta completa,
        /// limpia todos los campos y actualiza el número de la última factura.
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            Controlador.ControladorVenta objetoVenta = new Controlador.ControladorVenta();

            objetoVenta.CrearFactura(txtidcliente);
            objetoVenta.RealizarVenta(dgvresumenventa);
            objetoVenta.LimpiarCamposLuegoVenta(
                txtbuscarcliente, dgvclientes, txtbuscarproducto, dgvproductos,
                txtidcliente, txtnombrescliente, txtappaternocliente, txtapmaternocliente,
                txtidproducto, txtnombreproducto, txtprecioproducto, txtstockproducto,
                txtprecioventafinal, txtcantidadventa, dgvresumenventa, lbliva, lbltotalpagar
            );

            objetoVenta.MostrarUltimaFactura(lblultimafactura);
        }

        /// <summary>
        /// Busca productos en tiempo real conforme se escribe en la caja de búsqueda.
        /// </summary>
        private void txtbuscarproducto_TextChanged(object sender, EventArgs e)
        {
            Controlador.ControladorVenta objetoVenta = new Controlador.ControladorVenta();
            objetoVenta.BuscarProducto(txtbuscarproducto, dgvproductos);
        }

        /// <summary>
        /// Selecciona un producto desde el DataGridView y carga sus datos en los campos correspondientes.
        /// </summary>
        private void dgvproductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Controlador.ControladorVenta objetoVenta = new Controlador.ControladorVenta();
            objetoVenta.SeleccionarProductoVenta(dgvproductos, txtidproducto, txtnombreproducto, txtprecioproducto, txtstockproducto, txtprecioventafinal);
        }

        /// <summary>
        /// Busca clientes en tiempo real conforme se escribe.
        /// </summary>
        private void txtbuscarcliente_TextChanged(object sender, EventArgs e)
        {
            Controlador.ControladorVenta objetoCliente = new Controlador.ControladorVenta();
            objetoCliente.BuscarCliente(txtbuscarcliente, dgvclientes);
        }

        /// <summary>
        /// Selecciona un cliente de la tabla y muestra sus datos en los TextBox.
        /// </summary>
        private void dgvclientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Controlador.ControladorVenta objetoCliente = new Controlador.ControladorVenta();
            objetoCliente.SeleccionarClienteVenta(dgvclientes, txtidcliente, txtnombrescliente, txtappaternocliente, txtapmaternocliente);
        }

        /// <summary>
        /// Habilita la edición manual del precio de venta final.
        /// </summary>
        private void btnhabilitar_Click(object sender, EventArgs e)
        {
            txtprecioventafinal.ReadOnly = false;
        }

        /// <summary>
        /// Deshabilita la edición del precio de venta final.
        /// </summary>
        private void btndeshabilitar_Click(object sender, EventArgs e)
        {
            txtprecioventafinal.ReadOnly = true;
        }

        /// <summary>
        /// Agrega el producto seleccionado al resumen de venta y recalcula los totales.
        /// </summary>
        private void btnagregarproducto_Click(object sender, EventArgs e)
        {
            Controlador.ControladorVenta objetoVenta = new Controlador.ControladorVenta();
            objetoVenta.PasarProductosVenta(dgvresumenventa, txtidproducto, txtnombreproducto, txtprecioventafinal, txtcantidadventa, txtstockproducto);
            objetoVenta.CalcularTotalPagar(dgvresumenventa, lbliva, lbltotalpagar);
        }

        private void dgvresumenventa_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Evento vacío generado automáticamente.
        }

        /// <summary>
        /// Elimina el producto seleccionado del resumen de venta y recalcula los totales.
        /// </summary>
        private void eliminarseleccionproducto_Click(object sender, EventArgs e)
        {
            Controlador.ControladorVenta objetoVenta = new Controlador.ControladorVenta();
            objetoVenta.EliminarProductoSeleccionado(dgvresumenventa);
            objetoVenta.CalcularTotalPagar(dgvresumenventa, lbliva, lbltotalpagar);
        }

        private void lblultimafactura_Click(object sender, EventArgs e)
        {
            // Evento vacío generado automáticamente.
        }
    }
}


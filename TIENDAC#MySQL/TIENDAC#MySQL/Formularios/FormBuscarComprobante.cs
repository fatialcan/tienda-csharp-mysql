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
    /// Formulario encargado de buscar un comprobante (factura) mediante
    /// su número e imprimir la información relacionada al cliente y los productos
    /// asociados a dicha factura.
    /// </summary>
    public partial class FormBuscarComprobante : Form
    {
        /// <summary>
        /// Constructor del formulario. Inicializa los componentes visuales.
        /// </summary>
        public FormBuscarComprobante()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Evento del botón "Buscar".  
        /// Realiza dos acciones:
        /// 1. Busca la factura y muestra la información del cliente (nombres, fecha, apellidos).  
        /// 2. Busca los productos asociados a la factura y los muestra en un DataGridView,
        ///    además de actualizar los labels de IVA y total.
        /// </summary>
        private void btnbuscar_Click(object sender, EventArgs e)
        {
            Controlador.ControladorReporte objetoReporte = new Controlador.ControladorReporte();

            // Obtiene los datos del cliente asociados a la factura ingresada.
            objetoReporte.BuscarFacturaMostrarDatosCliente(
                txtnumerofactura,
                lblnumerofactura,
                lblfechaventas,
                lblnombres,
                lblappaterno,
                lblapmaterno
            );

            // Obtiene los productos y totales asociados a la factura.
            objetoReporte.BuscarFacturaMostrarDatosProductos(
                txtnumerofactura,
                dgvproducto,
                lbliva,
                lbltotal
            );
        }

        private void label12_Click(object sender, EventArgs e)
        {
            // Método generado por el diseñador; sin uso funcional.
        }
    }
}


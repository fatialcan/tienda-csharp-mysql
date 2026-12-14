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
using TIENDAC_MySQL.Formularios;

namespace TIENDAC_MySQL
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();  // Inicializa los controles del formulario

        }

        // Evento del menú: Buscar Comprobante
        private void cToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            // Abre el formulario donde se buscan comprobantes
            FormBuscarComprobante f = new FormBuscarComprobante();
            f.Show();
        }

        // Evento del menú: Vender / Ventas
        private void administraciónToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Abre el formulario donde se realizan las ventas
            FormVentas f = new FormVentas();
            f.Show();
        }

        // Evento vacío (aún no asignado a ningún formulario)
        private void administraciónToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            // Aún no hay acción asignada aquí
        }

        // Evento del menú: Clientes
        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Abre el formulario de registro/administración de clientes
            FormClientes f = new FormClientes();
            f.Show();
        }

        // Evento del menú: Productos
        private void productosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Abre el formulario para administrar productos
            FormProductos f = new FormProductos();
            f.Show();
        }

        // Evento del menú: Consulta por Fecha
        private void consultaPorFechaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Abre el formulario para generar reportes según una fecha
            FormReportePorFechas f = new FormReportePorFechas();
            f.Show();
        }
    }
}


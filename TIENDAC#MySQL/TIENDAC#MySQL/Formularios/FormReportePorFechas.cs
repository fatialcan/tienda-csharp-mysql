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
    /// Formulario encargado de mostrar un reporte de ventas filtrado por un rango de fechas.
    /// Permite seleccionar una fecha inicial y una final, y mostrar las ventas realizadas
    /// entre ese periodo, junto con el total generado.
    /// </summary>
    public partial class FormReportePorFechas : Form
    {
        /// <summary>
        /// Constructor del formulario. Inicializa los componentes visuales.
        /// </summary>
        public FormReportePorFechas()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Evento inutilizado del clic en la etiqueta (label). 
        /// Se mantiene generado automáticamente por el diseñador.
        /// </summary>
        private void label4_Click(object sender, EventArgs e)
        {
            // No se utiliza.
        }

        /// <summary>
        /// Evento asociado al cambio de valor del segundo DateTimePicker.
        /// Actualmente no realiza ninguna acción.
        /// </summary>
        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            // No se utiliza.
        }

        /// <summary>
        /// Evento del botón "Buscar".
        /// Llama al controlador encargado de consultar las ventas realizadas entre
        /// las fechas seleccionadas y muestra los resultados en un DataGridView
        /// y el total en un Label.
        /// </summary>
        private void btnbuscar_Click(object sender, EventArgs e)
        {
            // Se crea una instancia del controlador de reportes.
            Controlador.ControladorReporte objetoReporte = new Controlador.ControladorReporte();

            // Se envían los controles necesarios para realizar la consulta:
            // - dtpdesde: fecha inicial
            // - dtphasta: fecha final
            // - dgvventas: tabla donde se mostrarán las ventas del rango
            // - lbltotal: etiqueta donde se mostrará el total sumado
            objetoReporte.MostrarTotalVentasPorFecha(dtpdesde, dtphasta, dgvventas, lbltotal);
        }
    }
}


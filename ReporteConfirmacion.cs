using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class ReporteConfirmacion : Form
    {
        public ReporteConfirmacion()
        {
            InitializeComponent();
        }

        private void ReporteConfirmacion_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'confirmacionConexion.Confirmacion' Puede moverla o quitarla según sea necesario.
            this.confirmacionTableAdapter.Fill(this.confirmacionConexion.Confirmacion);

            this.reportViewer1.RefreshReport();
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {
            this.confirmacionTableAdapter.Fill(this.confirmacionConexion.Confirmacion);
            this.reportViewer1.RefreshReport();
        }
    }
}

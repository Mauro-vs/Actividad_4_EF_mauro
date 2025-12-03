using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividad_4_EF_mauro
{
    public partial class Parking : Form
    {
        public Parking()
        {
            InitializeComponent();
        }

        private void btnAbrirTipo_Click(object sender, EventArgs e)
        {
            FrmTipoVehiculos frm = new FrmTipoVehiculos();
            frm.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmVehiculo frm = new FrmVehiculo();
            frm.ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

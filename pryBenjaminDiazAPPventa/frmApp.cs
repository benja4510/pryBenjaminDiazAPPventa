using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryBenjaminDiazAPPventa
{
    public partial class frmApp : Form
    {
        public frmApp()
        {
            InitializeComponent();
        }

        DateTime vFecha=DateTime.Now;
        string vProducto = "";
        int vCantidad = 0;
        int vPrecio = 0;

        

        private void lblCantidad_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cboProducto_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void maskedTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            vFecha = dtpFecha.Value;
            vProducto = cboProducto.Text;
            vCantidad=Convert.ToInt32(nudCantidad.Value);
            vCantidad=int.Parse(nudCantidad.Value.ToString());
            vPrecio = Convert.ToInt32(mtbPrecioUnitario.Text);

            lblResultadoRegistro.Text +=
                vFecha + "" + vProducto
                + "" + vCantidad + "" + vPrecio + "\n";


            private void LimpiarControles();
             dtpFecha.Value=DateTime.Now;
            cboProducto.SelectedIndex = -1;


                





        }
    }
}

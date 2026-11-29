using Proyecto_prestamo.Formularios;
using SistemaPrestamos.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_prestamo
{


    public partial class Form1 : Form
    {

        private void MostrarControl(UserControl control)
        {
            contenido.Controls.Clear();

            control.Dock = DockStyle.Fill;

            contenido.Controls.Add(control);
        }

        public Form1(string username)
        {
            InitializeComponent();
            this.MaximumSize = System.Drawing.Size.Empty;
            this.MinimumSize = System.Drawing.Size.Empty;
            this.WindowState = FormWindowState.Maximized;
            panel_nigth.Text = "PRESTAMO HERNANDEZ - : " + username;

          

        }

        private void panel1_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void menuStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void menuStrip7_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void menuStrip1_ItemClicked_1(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void btn_cliente_Click(object sender, EventArgs e)
        {
            MostrarControl(new cliente_control());
        }

        private void btn_reci_Click(object sender, EventArgs e)
        {
            MostrarControl(new ingresos());
        }
    }
}

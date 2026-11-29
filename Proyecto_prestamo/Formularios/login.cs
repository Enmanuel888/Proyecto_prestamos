using FontAwesome.Sharp;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_prestamo
{
    public partial class login : Form
    {
        public login()
        {

            InitializeComponent();

  

            txt_contra.UseSystemPasswordChar = true;

        }
        MySqlConnection conexion = new MySqlConnection(
 "server=localhost;database=sistema_prestamos;uid=root;pwd=greciamora;"
);

       

        private void btn_salir_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            string consulta = @"SELECT COUNT(*) FROM user WHERE user = @user AND contrasena = @contra";

            try
            {
                conexion.Open();

                MySqlCommand comando = new MySqlCommand(consulta, conexion);

                comando.Parameters.AddWithValue("@user", txt_user.Text);
                comando.Parameters.AddWithValue("@contra", txt_contra.Text);

                int resultado = Convert.ToInt32(comando.ExecuteScalar());

                if (resultado > 0)
                {
                    MessageBox.Show("Bienvenido al sistema");

                    this.Hide();

                    Form1 principal = new Form1(txt_user.Text);
                    principal.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Contraseña o usuario incorrectos");
                    txt_user.Text = string.Empty;
                    txt_contra.Text = string.Empty;
                    txt_user.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message);
            }
            finally
            {
                conexion.Close();
            }
        }

        private void iconPictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        

        private void btn_salir_Click(object sender, EventArgs e)
        {

        }

        private void pnl_login_Click(object sender, EventArgs e)
        {

        }

        private void lbl_titulo_Click(object sender, EventArgs e)
        {

        }

        private void lbl_user_Click(object sender, EventArgs e)
        {

        }

        private void lbl_contra_Click(object sender, EventArgs e)
        {

        }

        private void txt_user_KeyPress(object sender, KeyPressEventArgs e)

        {
            if (e.KeyChar == (char)Keys.Enter)
                txt_contra.Focus();
         
        }

        private void txt_contra_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
               btn_login_Click(sender, e);
        }

        private void txt_user_KeyDown(object sender, KeyEventArgs e)
        {
    
        }

        private void txt_user_Enter(object sender, EventArgs e)
        {
            
           
        }

        private void txt_user_KeyPress_1(object sender, KeyPressEventArgs e)
        {
          
       
        }
    }
}

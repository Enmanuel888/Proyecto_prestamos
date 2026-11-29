using MySql.Data.MySqlClient;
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
    public partial class cliente_control : UserControl
    {
        public cliente_control()
        {
            InitializeComponent();
            llenar_tabla();
        }
        MySqlConnection conexion = new MySqlConnection(
 "server=localhost;database=sistema_prestamos;uid=root;pwd=greciamora;"
);

        public void llenar_tabla()
        {
            string consulta = "SELECT * FROM cliente";

            MySqlDataAdapter adaptador =
                new MySqlDataAdapter(consulta, conexion);

            DataTable dt = new DataTable();
            adaptador.Fill(dt);

            table_cliente.DataSource = dt;
        }

        // Limpiar los campos
        public void limpiar_datos()
        {
            txt_apellido.Clear();
            txt_nombre.Clear();
            txt_direccion.Clear();
            txt_telefono.Clear();
            txt_documento.Clear();

            txt_direccion_ga.Clear();
            txt_correo_ga.Clear();
            txt_tel_ga.Clear();
            txt_ape_ga.Clear();
            txt_nombre_garante.Clear();
            txt_doc_ga.Clear();

            txt_sueldo.Clear();

            txt_nombre_re1.Clear();
            txt_nombre_re2.Clear();
            txt_tel_re1.Clear();
            txt_tel_re2.Clear();

            txt_nombre.Focus();
        }


        private void metroTabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void headerLabel1_Click(object sender, EventArgs e)
        {

        }

        private void nightLabel1_Click(object sender, EventArgs e)
        {

        }

        private void tab_datos_Click(object sender, EventArgs e)
        {

        }

        private void comboBoxEdit3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void hopeTabPage1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxEdit4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void nightLabel9_Click(object sender, EventArgs e)
        {

        }

        private void tab_garante_Click(object sender, EventArgs e)
        {

        }

        private void nightLabel17_Click(object sender, EventArgs e)
        {

        }

        private void crownSectionPanel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void nightLabel18_Click(object sender, EventArgs e)
        {

        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_guardar_Click(object sender, EventArgs e)
        {
            string consulta = @"
        INSERT INTO cliente
        (
            documento,
            nombres,
            apellidos,
            nacionalidad,
            correo,
            direccion,
            referencia_direccion,
            telefono,
            limite_credito,
            clasificacion,
            estado
        )
        VALUES
        (
            @documento,
            @nombres,
            @apellidos,
            @nacionalidad,
            @correo,
            @direccion,
            @referencia_direccion,
            @telefono,
            @limite_credito,
            @clasificacion,
            'Activo'
        )";

            try
            {
                using (MySqlConnection conexion = new MySqlConnection(
                    "server=localhost;database=sistema_prestamos;uid=root;pwd=greciamora;"))
                {
                    conexion.Open();

                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@documento", txt_documento.Text.Trim());
                        cmd.Parameters.AddWithValue("@nombres", txt_nombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@apellidos", txt_apellido.Text.Trim());

                        // Estos controles debes sustituirlos por los nombres
                        // reales de tus controles si son diferentes.
                        cmd.Parameters.AddWithValue("@nacionalidad", cmb_nacionalidad.Text);

                        cmd.Parameters.AddWithValue("@correo", txt_correo.Text.Trim());

                        cmd.Parameters.AddWithValue("@direccion", txt_direccion.Text.Trim());
                        cmd.Parameters.AddWithValue("@referencia_direccion", txt_refe.Text.Trim());
                        cmd.Parameters.AddWithValue("@telefono", txt_telefono.Text.Trim());

                        cmd.Parameters.AddWithValue("@limite_credito", Convert.ToDecimal(txt_limi.Text));
                        cmd.Parameters.AddWithValue("@clasificacion", cmb_clasificacion.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Cliente registrado correctamente.");

                llenar_tabla();
                limpiar_datos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar cliente: " + ex.Message);
            }
        }

        private void btn_modi_Click(object sender, EventArgs e)
        {
            string consulta = @"
        UPDATE cliente SET
            nombres = @nombres,
            apellidos = @apellidos,
            nacionalidad = @nacionalidad,
            correo = @correo,
            direccion = @direccion,
            referencia_direccion = @referencia_direccion,
            telefono = @telefono,
            limite_credito = @limite_credito,
            clasificacion = @clasificacion,
            estado = 'Activo'
        WHERE documento = @documento";  // Usar documento para identificar registro
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(
                    "server=localhost;database=sistema_prestamos;uid=root;pwd=greciamora;"))
                {
                    conexion.Open();
                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@documento", txt_documento.Text.Trim());
                        cmd.Parameters.AddWithValue("@nombres", txt_nombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@apellidos", txt_apellido.Text.Trim());
                        cmd.Parameters.AddWithValue("@nacionalidad", cmb_nacionalidad.Text);
                        cmd.Parameters.AddWithValue("@correo", txt_correo.Text.Trim());
                        cmd.Parameters.AddWithValue("@direccion", txt_direccion.Text.Trim());
                        cmd.Parameters.AddWithValue("@referencia_direccion", txt_refe.Text.Trim());
                        cmd.Parameters.AddWithValue("@telefono", txt_telefono.Text.Trim());
                        cmd.Parameters.AddWithValue("@limite_credito", Convert.ToDecimal(txt_limi.Text));
                        cmd.Parameters.AddWithValue("@clasificacion", cmb_estado.Text);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Cliente modificado correctamente.");
                llenar_tabla();
                limpiar_datos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar cliente: " + ex.Message);
            }

        }

        private void table_cliente_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = table_cliente.Rows[e.RowIndex];  // Corrige nombre del DataGridView
                txt_documento.Text = fila.Cells["documento"].Value.ToString();
                txt_nombre.Text = fila.Cells["nombres"].Value.ToString();
                txt_apellido.Text = fila.Cells["apellidos"].Value.ToString();
                cmb_nacionalidad.Text = fila.Cells["nacionalidad"].Value.ToString();
                txt_correo.Text = fila.Cells["correo"].Value.ToString();
                txt_direccion.Text = fila.Cells["direccion"].Value.ToString();
                txt_refe.Text = fila.Cells["referencia_direccion"].Value.ToString();
                txt_telefono.Text = fila.Cells["telefono"].Value.ToString();
                txt_limi.Text = fila.Cells["limite_credito"].Value.ToString();
                cmb_estado.Text = fila.Cells["clasificacion"].Value.ToString();
            }
        }

        private void btn_buscar_cli_Click(object sender, EventArgs e)
        {
            string consulta = "";

            if (rbtn_documento.Checked)
            {
                consulta = @"SELECT * FROM cliente
                     WHERE documento LIKE CONCAT('%', @valor, '%')";
            }
            else if (rbt_nombre.Checked)
            {
                consulta = @"SELECT * FROM cliente
                     WHERE nombres LIKE CONCAT('%', @valor, '%')
                     OR apellidos LIKE CONCAT('%', @valor, '%')";
            }
            else if (rbtn_correo.Checked)
            {
                consulta = @"SELECT * FROM cliente
                     WHERE correo LIKE CONCAT('%', @valor, '%')";
            }
            else
            {
                MessageBox.Show("Seleccione un criterio de búsqueda.");
                return;
            }

            try
            {
                using (MySqlConnection conexion = new MySqlConnection(
                    "server=localhost;database=sistema_prestamos;uid=root;pwd=greciamora;"))
                {
                    conexion.Open();

                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@valor",
                            txt_buscar.Text.Trim());

                        MySqlDataAdapter adaptador =
                            new MySqlDataAdapter(cmd);

                        DataTable dt = new DataTable();

                        adaptador.Fill(dt);

                        table_cliente.DataSource = dt;

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("No se encontraron cliente.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message);
            }
        }

        private void btn_buscar_ga_Click(object sender, EventArgs e)
        {
            string consulta = @"
        SELECT *
        FROM cliente
        WHERE documento = @documento";

            try
            {
                using (MySqlConnection conexion = new MySqlConnection(
                    "server=localhost;database=sistema_prestamos;uid=root;pwd=greciamora;"))
                {
                    conexion.Open();

                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue(
                            "@documento",
                            txt_doc_ga.Text.Trim()
                        );

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txt_nombre_garante.Text = reader["nombres"].ToString();
                                txt_ape_ga.Text = reader["apellidos"].ToString();
                                txt_doc_ga.Text = reader["documento"].ToString();
                                txt_direccion_ga.Text = reader["direccion"].ToString();
                                txt_tel_ga.Text = reader["telefono"].ToString();
                                txt_correo_ga.Text = reader["correo"].ToString();

                                MessageBox.Show("Garante encontrado correctamente.");
                            }
                            else
                            {
                                MessageBox.Show("No se encontró ningún garante con ese documento.");

                                txt_nombre_garante.Clear();
                                txt_ape_ga.Clear();
                                txt_direccion_ga.Clear();
                                txt_tel_ga.Clear();
                                txt_correo_ga.Clear();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar garante: " + ex.Message);
            }
        }
    }
}

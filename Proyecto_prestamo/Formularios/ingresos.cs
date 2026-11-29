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

namespace Proyecto_prestamo.Formularios
{
    public partial class ingresos : UserControl
    {
        public ingresos()
        {
            InitializeComponent();
        }
        private MySqlConnection conexion = new MySqlConnection(
"server=localhost;database=sistema_prestamos;uid=root;pwd=greciamora;"
);


        private void btn_buscar_pres_Click(object sender, EventArgs e)
        {
            string consulta = @"
    SELECT
        p.id_prestamo,
        p.monto,
        p.fecha_apertura,
        p.capital_pendiente,
        p.balance_actual,
        p.mora_pendiente,
        p.cuotas_restantes,
        c.documento,
        c.nombres,
        c.apellidos
    FROM prestamo p
    INNER JOIN cliente c
        ON p.id_cliente = c.id_cliente
    WHERE c.documento = @documento";

            try
            {
                conexion.Open();

                using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                {
                    cmd.Parameters.AddWithValue(
                        "@documento",
                        txt_doc_cli.Text.Trim());

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txt_num_pres.Text =
                                reader["id_prestamo"].ToString();

                            txt_nom_cli.Text =
                                reader["nombres"].ToString() + " " +
                                reader["apellidos"].ToString();

                            txt_monto.Text =
                                reader["monto"].ToString();

                            date_aper.Text =
                                Convert.ToDateTime(
                                    reader["fecha_apertura"])
                                .ToString("dd/MM/yyyy");

                            txt_capi.Text =
                                reader["capital_pendiente"].ToString();

                            txt_balan.Text =
                                reader["balance_actual"].ToString();

                            txt_mora_pen.Text =
                                reader["mora_pendiente"].ToString();

                            txt_cuo.Text =
                                reader["cuotas_restantes"].ToString();
                        }
                        else
                        {
                            MessageBox.Show(
                                "No se encontró ningún préstamo.");

                            txt_num_pres.Clear();
                            txt_nom_cli.Clear();
                            txt_monto.Clear();
                            date_aper.Text = "";
                            txt_capi.Clear();
                            txt_balan.Clear();
                            txt_mora_pen.Clear();
                            txt_cuo.Clear();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al buscar préstamo: "
                    + ex.Message);
            }
            finally
            {
                conexion.Close();
            }
        }
        }
}

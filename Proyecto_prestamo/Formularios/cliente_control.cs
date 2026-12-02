using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Net.Http;
using System.Windows.Forms;

namespace Proyecto_prestamo
{
    public partial class cliente_control : UserControl
    {
        public cliente_control()
        {
            InitializeComponent();
            rncService = new RncService(httpClient);
            this.Dock = DockStyle.Fill;
            this.Margin = Padding.Empty;
            this.AutoScaleMode = AutoScaleMode.None;

            table_cliente.EnableHeadersVisualStyles = false;
            table_cliente.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            table_cliente.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            table_cliente.ColumnHeadersHeight = 38;
            table_cliente.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            table_cliente.RowTemplate.Height = 31;

            llenar_tabla();
        }

        private static readonly HttpClient httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://rnc.megaplus.com.do/")
        };

        private readonly RncService rncService;

        private readonly MySqlConnection conexion = new MySqlConnection(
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

        public void mostrar_garante()
        {
            string consulta = @"
        SELECT
            c.id_cliente AS ID,
            c.documento AS Documento,
            c.nombres AS Nombres,
            c.apellidos AS Apellidos,
            c.telefono AS Telefono,
            c.correo AS Correo,
            cg.fecha_asignacion AS Fecha
        FROM cliente_garante cg
        INNER JOIN cliente c
            ON cg.garante_id = c.id_cliente
        WHERE cg.cliente_id = @cliente";

            try
            {
                {
                    conexion.Open();


                    string buscar = @"SELECT id_cliente  FROM cliente WHERE documento = @documento";

                    int clienteId;

                    using (MySqlCommand cmd = new MySqlCommand(buscar, conexion))
                    {
                        cmd.Parameters.AddWithValue("@documento", txt_documento.Text.Trim());

                        object resultado = cmd.ExecuteScalar();

                        if (resultado == null)
                        {
                            tabla_garante.DataSource = null;
                            return;
                        }

                        clienteId = Convert.ToInt32(resultado);
                    }

                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@cliente", clienteId);

                        MySqlDataAdapter adaptador = new MySqlDataAdapter(cmd);

                        DataTable dt = new DataTable();

                        adaptador.Fill(dt);

                        tabla_garante.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar garantes: " + ex.Message);
            }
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
        INSERT INTO cliente(documento,nombres,apellidos,nacionalidad,correo,direccion,referencia_direccion,telefono,limite_credito,clasificacion,estado )
        VALUES
        (  @documento,@nombres,@apellidos, @nacionalidad, @correo, @direccion,@referencia_direccion, @telefono, @limite_credito @clasificacion,'Activo'  )";

            try
            {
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
        WHERE documento = @documento";
            try
            {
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
                DataGridViewRow fila = table_cliente.Rows[e.RowIndex];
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
            string consulta;

            if (rbtn_documento.Checked)
            {
                consulta = @"SELECT * FROM cliente WHERE documento LIKE CONCAT('%', @valor, '%')";
            }
            else if (rbt_nombre.Checked)
            {
                consulta = @"SELECT * FROM cliente WHERE nombres LIKE CONCAT('%', @valor, '%')  OR apellidos LIKE CONCAT('%', @valor, '%')";
            }
            else if (rbtn_correo.Checked)
            {
                consulta = @"SELECT * FROM cliente  WHERE correo LIKE CONCAT('%', @valor, '%')";
            }
            else
            {
                MessageBox.Show("Seleccione un criterio de búsqueda.");
                return;
            }

            try
            {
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
            string consulta = @"SELECT * FROM cliente WHERE documento = @documento";

            try
            {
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

        private void btn_limpiar_Click(object sender, EventArgs e)
        {
            limpiar_datos();
        }

        private void nightLabel5_Click(object sender, EventArgs e)
        {
        }

        private async void btn_buscar_empre_Click(object sender, EventArgs e)
        {
            try
            {
                btn_buscar_empre.Enabled = false;

                var resultado = await rncService.ConsultarAsync(txt_rnc_empre.Text);

                txt_rnc_empre.Text = resultado.CedulaRnc;
                txt_empresa.Text = resultado.NombreRazonSocial;
                txt_nombre_social.Text = resultado.NombreRazonSocial;
                txt_nombre_comercial.Text = resultado.NombreComercial;
                txt_actividad_eco.Text = resultado.ActividadEconomica;

                MessageBox.Show("Empresa encontrada correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                btn_buscar_empre.Enabled = true;
            }
        }

        private void txt_nombre_TextChanged(object sender, EventArgs e)
        {
        }

        private void btn_regi_Click(object sender, EventArgs e)
        {
            if (txt_documento.Text.Trim() == "" ||
        txt_doc_ga.Text.Trim() == "")
            {
                MessageBox.Show("Debe tener el documento del cliente y del garante.");
                return;
            }

            if (txt_documento.Text.Trim() == txt_doc_ga.Text.Trim())
            {
                MessageBox.Show("Un cliente no puede ser su propio garante.");
                return;
            }

            try
            {
                {
                    conexion.Open();

                    int clienteId = 0;
                    int garanteId = 0;

                    string consultaCliente = @"SELECT id_cliente FROM cliente WHERE documento = @documento";

                    using (MySqlCommand cmd = new MySqlCommand(consultaCliente, conexion))
                    {
                        cmd.Parameters.AddWithValue("@documento", txt_documento.Text.Trim());

                        object resultado = cmd.ExecuteScalar();

                        if (resultado != null)
                        {
                            clienteId = Convert.ToInt32(resultado);
                        }
                        else
                        {
                            MessageBox.Show("El cliente principal no está registrado.");
                            return;
                        }
                    }

                    // Buscar ID del garante
                    string consultaGarante = @"SELECT id_cliente  FROM cliente WHERE documento = @documento";

                    using (MySqlCommand cmd = new MySqlCommand(consultaGarante, conexion))
                    {
                        cmd.Parameters.AddWithValue("@documento", txt_doc_ga.Text.Trim());

                        object resultado = cmd.ExecuteScalar();

                        if (resultado != null)
                        {
                            garanteId = Convert.ToInt32(resultado);
                        }
                        else
                        {
                            MessageBox.Show("El garante no está registrado como cliente.");
                            return;
                        }
                    }

                    // Verificar si ya existe la relación
                    string verificar = @"SELECT COUNT(*) FROM cliente_garante WHERE cliente_id = @cliente AND garante_id = @garante";

                    using (MySqlCommand cmd = new MySqlCommand(verificar, conexion))
                    {
                        cmd.Parameters.AddWithValue("@cliente", clienteId);
                        cmd.Parameters.AddWithValue("@garante", garanteId);

                        int existe = Convert.ToInt32(cmd.ExecuteScalar());

                        if (existe > 0)
                        {
                            MessageBox.Show("Este garante ya está asignado a este cliente.");
                            return;
                        }
                    }

                    // Registrar relación
                    string consulta = @"INSERT INTO cliente_garante
                               (cliente_id, garante_id, fecha_asignacion)
                               VALUES (@cliente, @garante, CURDATE())";

                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@cliente", clienteId);
                        cmd.Parameters.AddWithValue("@garante", garanteId);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Garante registrado correctamente.");

                mostrar_garante();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar garante: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            decimal sueldo;

            if (txt_documento.Text.Trim() == "")
            {
                MessageBox.Show("Primero debe seleccionar un cliente.");
                return;
            }

            if (!decimal.TryParse(txt_sueldo.Text, out sueldo))
            {
                MessageBox.Show("Ingrese un sueldo válido.");
                return;
            }

            try
            {
                {
                    conexion.Open();

                    // Buscar el ID del cliente
                    string buscar = @"SELECT id_cliente
                              FROM cliente
                              WHERE documento = @documento";

                    int idCliente;

                    using (MySqlCommand cmd = new MySqlCommand(buscar, conexion))
                    {
                        cmd.Parameters.AddWithValue(
                            "@documento", txt_documento.Text.Trim());

                        object resultado = cmd.ExecuteScalar();

                        if (resultado == null)
                        {
                            MessageBox.Show("El cliente no está registrado.");
                            return;
                        }

                        idCliente = Convert.ToInt32(resultado);
                    }


                    string consulta = @"
                INSERT INTO clientes_laborales
                ( id_cliente, empresa,cargo_ocupacion,tiempo_laborando,sueldo,telefono_empresa )
                VALUES
                ( @cliente_id, @empresa,@cargo,@tiempo,@sueldo, @telefono)";

                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@cliente_id", idCliente);
                        cmd.Parameters.AddWithValue("@empresa", txt_empresa.Text.Trim());
                        cmd.Parameters.AddWithValue("@cargo", txt_cargo.Text.Trim());
                        cmd.Parameters.AddWithValue("@tiempo", date_tiempo.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@sueldo", sueldo);
                        cmd.Parameters.AddWithValue("@telefono", txt_tel_empresa.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Información laboral registrada correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar información laboral: " + ex.Message);
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string consulta = "DELETE FROM cliente WHERE documento = @documento";

            try
            {
                conexion.Open();

                MySqlCommand ejecutar = new MySqlCommand(consulta, conexion);

                ejecutar.Parameters.AddWithValue("@documento   ", txt_documento.Text);

                int cant = ejecutar.ExecuteNonQuery();

                if (cant > 0)
                {
                    MessageBox.Show("Registro eliminado con éxito");
                    llenar_tabla();
                    limpiar_datos();
                }
                else
                {
                    MessageBox.Show("No se encontró el cliente");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conexion.Close();
            }
        }

        private void txt_documento_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
                txt_nombre.Focus();

        }

        private void txt_nombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
                txt_apellido.Focus();

        }

        private void txt_buscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
                btn_buscar_ga_Click(sender, e);
        }
    }
}
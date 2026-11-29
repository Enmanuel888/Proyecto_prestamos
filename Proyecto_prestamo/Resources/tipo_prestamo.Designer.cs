namespace Proyecto_prestamo.Resources
{
    partial class tipo_prestamo
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.tab_datos = new System.Windows.Forms.TabPage();
            this.btn_guardar = new ReaLTaiizor.Controls.Button();
            this.btn_modi = new ReaLTaiizor.Controls.Button();
            this.btn_limpiar = new ReaLTaiizor.Controls.Button();
            this.cmb_estado = new ReaLTaiizor.Controls.ComboBoxEdit();
            this.lbl_esta_clie = new ReaLTaiizor.Controls.NightLabel();
            this.panel_datos = new ReaLTaiizor.Controls.CrownSectionPanel();
            this.txt_descrip = new System.Windows.Forms.TextBox();
            this.txt_tipo = new System.Windows.Forms.TextBox();
            this.lbl_doc = new ReaLTaiizor.Controls.NightLabel();
            this.lbl_descrip = new ReaLTaiizor.Controls.NightLabel();
            this.nightPanel1 = new ReaLTaiizor.Controls.NightPanel();
            this.panel1 = new ReaLTaiizor.Controls.Panel();
            this.hope_tap = new ReaLTaiizor.Controls.HopeTabPage();
            this.tab_consult = new System.Windows.Forms.TabPage();
            this.btn_buscar_cli = new ReaLTaiizor.Controls.Button();
            this.txt_buscar = new System.Windows.Forms.TextBox();
            this.table_cliente = new System.Windows.Forms.DataGridView();
            this.nightLabel1 = new ReaLTaiizor.Controls.NightLabel();
            this.headerLabel1 = new ReaLTaiizor.Controls.HeaderLabel();
            this.tab_datos.SuspendLayout();
            this.panel_datos.SuspendLayout();
            this.nightPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.hope_tap.SuspendLayout();
            this.tab_consult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.table_cliente)).BeginInit();
            this.SuspendLayout();
            // 
            // tab_datos
            // 
            this.tab_datos.Controls.Add(this.btn_guardar);
            this.tab_datos.Controls.Add(this.btn_modi);
            this.tab_datos.Controls.Add(this.panel_datos);
            this.tab_datos.Controls.Add(this.btn_limpiar);
            this.tab_datos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tab_datos.Location = new System.Drawing.Point(0, 35);
            this.tab_datos.Name = "tab_datos";
            this.tab_datos.Padding = new System.Windows.Forms.Padding(3);
            this.tab_datos.Size = new System.Drawing.Size(932, 232);
            this.tab_datos.TabIndex = 0;
            this.tab_datos.Text = "Administrar tipos";
            this.tab_datos.UseVisualStyleBackColor = true;
            this.tab_datos.Click += new System.EventHandler(this.tab_datos_Click);
            // 
            // btn_guardar
            // 
            this.btn_guardar.BackColor = System.Drawing.Color.Transparent;
            this.btn_guardar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(34)))), ((int)(((byte)(37)))));
            this.btn_guardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_guardar.EnteredBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btn_guardar.EnteredColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(34)))), ((int)(((byte)(37)))));
            this.btn_guardar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_guardar.Image = null;
            this.btn_guardar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_guardar.InactiveColor = System.Drawing.Color.DarkGreen;
            this.btn_guardar.Location = new System.Drawing.Point(22, 157);
            this.btn_guardar.Name = "btn_guardar";
            this.btn_guardar.PressedBorderColor = System.Drawing.Color.White;
            this.btn_guardar.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btn_guardar.Size = new System.Drawing.Size(120, 40);
            this.btn_guardar.TabIndex = 13;
            this.btn_guardar.Text = "Guardar cliente";
            this.btn_guardar.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // btn_modi
            // 
            this.btn_modi.BackColor = System.Drawing.Color.Transparent;
            this.btn_modi.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(34)))), ((int)(((byte)(37)))));
            this.btn_modi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_modi.EnteredBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btn_modi.EnteredColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(34)))), ((int)(((byte)(37)))));
            this.btn_modi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_modi.Image = null;
            this.btn_modi.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_modi.InactiveColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(44)))), ((int)(((byte)(61)))));
            this.btn_modi.Location = new System.Drawing.Point(148, 157);
            this.btn_modi.Name = "btn_modi";
            this.btn_modi.PressedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btn_modi.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btn_modi.Size = new System.Drawing.Size(120, 40);
            this.btn_modi.TabIndex = 15;
            this.btn_modi.Text = "Modificar";
            this.btn_modi.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // btn_limpiar
            // 
            this.btn_limpiar.BackColor = System.Drawing.Color.Transparent;
            this.btn_limpiar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(34)))), ((int)(((byte)(37)))));
            this.btn_limpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_limpiar.EnteredBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btn_limpiar.EnteredColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(34)))), ((int)(((byte)(37)))));
            this.btn_limpiar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_limpiar.Image = null;
            this.btn_limpiar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_limpiar.InactiveColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(44)))), ((int)(((byte)(61)))));
            this.btn_limpiar.Location = new System.Drawing.Point(274, 157);
            this.btn_limpiar.Name = "btn_limpiar";
            this.btn_limpiar.PressedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btn_limpiar.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btn_limpiar.Size = new System.Drawing.Size(120, 40);
            this.btn_limpiar.TabIndex = 14;
            this.btn_limpiar.Text = "Limpiar";
            this.btn_limpiar.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // cmb_estado
            // 
            this.cmb_estado.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.cmb_estado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.cmb_estado.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmb_estado.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmb_estado.DropDownHeight = 100;
            this.cmb_estado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_estado.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmb_estado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(142)))), ((int)(((byte)(142)))));
            this.cmb_estado.FormattingEnabled = true;
            this.cmb_estado.HoverSelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(241)))), ((int)(((byte)(241)))));
            this.cmb_estado.IntegralHeight = false;
            this.cmb_estado.ItemHeight = 20;
            this.cmb_estado.Items.AddRange(new object[] {
            "Activo",
            "Inactivo"});
            this.cmb_estado.Location = new System.Drawing.Point(579, 69);
            this.cmb_estado.Name = "cmb_estado";
            this.cmb_estado.Size = new System.Drawing.Size(167, 26);
            this.cmb_estado.StartIndex = 0;
            this.cmb_estado.TabIndex = 13;
            // 
            // lbl_esta_clie
            // 
            this.lbl_esta_clie.AutoSize = true;
            this.lbl_esta_clie.BackColor = System.Drawing.Color.Transparent;
            this.lbl_esta_clie.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_esta_clie.ForeColor = System.Drawing.Color.LightGray;
            this.lbl_esta_clie.Location = new System.Drawing.Point(576, 43);
            this.lbl_esta_clie.Name = "lbl_esta_clie";
            this.lbl_esta_clie.Size = new System.Drawing.Size(42, 15);
            this.lbl_esta_clie.TabIndex = 12;
            this.lbl_esta_clie.Text = "Estado";
            // 
            // panel_datos
            // 
            this.panel_datos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(44)))), ((int)(((byte)(61)))));
            this.panel_datos.Controls.Add(this.txt_descrip);
            this.panel_datos.Controls.Add(this.cmb_estado);
            this.panel_datos.Controls.Add(this.txt_tipo);
            this.panel_datos.Controls.Add(this.lbl_esta_clie);
            this.panel_datos.Controls.Add(this.lbl_doc);
            this.panel_datos.Controls.Add(this.lbl_descrip);
            this.panel_datos.Location = new System.Drawing.Point(6, 17);
            this.panel_datos.Name = "panel_datos";
            this.panel_datos.SectionHeader = "Datos del tipo de préstamos";
            this.panel_datos.SectionHeaderColor = System.Drawing.Color.Empty;
            this.panel_datos.SectionHeaderTextColor = System.Drawing.Color.Empty;
            this.panel_datos.Size = new System.Drawing.Size(920, 134);
            this.panel_datos.TabIndex = 0;
            // 
            // txt_descrip
            // 
            this.txt_descrip.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_descrip.Location = new System.Drawing.Point(285, 69);
            this.txt_descrip.Multiline = true;
            this.txt_descrip.Name = "txt_descrip";
            this.txt_descrip.Size = new System.Drawing.Size(269, 61);
            this.txt_descrip.TabIndex = 8;
            // 
            // txt_tipo
            // 
            this.txt_tipo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_tipo.Location = new System.Drawing.Point(10, 72);
            this.txt_tipo.Name = "txt_tipo";
            this.txt_tipo.Size = new System.Drawing.Size(220, 23);
            this.txt_tipo.TabIndex = 7;
            // 
            // lbl_doc
            // 
            this.lbl_doc.AutoSize = true;
            this.lbl_doc.BackColor = System.Drawing.Color.Transparent;
            this.lbl_doc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_doc.ForeColor = System.Drawing.Color.LightGray;
            this.lbl_doc.Location = new System.Drawing.Point(10, 43);
            this.lbl_doc.Name = "lbl_doc";
            this.lbl_doc.Size = new System.Drawing.Size(99, 15);
            this.lbl_doc.TabIndex = 4;
            this.lbl_doc.Text = "Nombre del tipo*";
            this.lbl_doc.Click += new System.EventHandler(this.lbl_doc_Click);
            // 
            // lbl_descrip
            // 
            this.lbl_descrip.AutoSize = true;
            this.lbl_descrip.BackColor = System.Drawing.Color.Transparent;
            this.lbl_descrip.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_descrip.ForeColor = System.Drawing.Color.LightGray;
            this.lbl_descrip.Location = new System.Drawing.Point(282, 43);
            this.lbl_descrip.Name = "lbl_descrip";
            this.lbl_descrip.Size = new System.Drawing.Size(69, 15);
            this.lbl_descrip.TabIndex = 3;
            this.lbl_descrip.Text = "Descripcion";
            // 
            // nightPanel1
            // 
            this.nightPanel1.Controls.Add(this.panel1);
            this.nightPanel1.Controls.Add(this.nightLabel1);
            this.nightPanel1.Controls.Add(this.headerLabel1);
            this.nightPanel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.nightPanel1.LeftSideColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(93)))), ((int)(((byte)(89)))));
            this.nightPanel1.Location = new System.Drawing.Point(3, 3);
            this.nightPanel1.Name = "nightPanel1";
            this.nightPanel1.Padding = new System.Windows.Forms.Padding(18, 0, 18, 0);
            this.nightPanel1.RightSideColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(44)))), ((int)(((byte)(61)))));
            this.nightPanel1.Side = ReaLTaiizor.Controls.NightPanel.PanelSide.Right;
            this.nightPanel1.Size = new System.Drawing.Size(948, 527);
            this.nightPanel1.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(51)))), ((int)(((byte)(63)))));
            this.panel1.Controls.Add(this.hope_tap);
            this.panel1.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(41)))), ((int)(((byte)(50)))));
            this.panel1.Location = new System.Drawing.Point(0, 33);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(5);
            this.panel1.Size = new System.Drawing.Size(942, 277);
            this.panel1.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.panel1.TabIndex = 3;
            this.panel1.Text = "panel1";
            // 
            // hope_tap
            // 
            this.hope_tap.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(55)))), ((int)(((byte)(66)))));
            this.hope_tap.Controls.Add(this.tab_datos);
            this.hope_tap.Controls.Add(this.tab_consult);
            this.hope_tap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hope_tap.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hope_tap.ForeColorA = System.Drawing.Color.Silver;
            this.hope_tap.ForeColorB = System.Drawing.Color.LightGray;
            this.hope_tap.ForeColorC = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.hope_tap.ItemSize = new System.Drawing.Size(125, 35);
            this.hope_tap.Location = new System.Drawing.Point(5, 5);
            this.hope_tap.Name = "hope_tap";
            this.hope_tap.Padding = new System.Drawing.Point(5, 1);
            this.hope_tap.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.hope_tap.SelectedIndex = 0;
            this.hope_tap.Size = new System.Drawing.Size(932, 267);
            this.hope_tap.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.hope_tap.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.hope_tap.TabIndex = 0;
            this.hope_tap.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            this.hope_tap.ThemeColorA = System.Drawing.SystemColors.ActiveCaption;
            this.hope_tap.ThemeColorB = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(64)))), ((int)(((byte)(158)))), ((int)(((byte)(255)))));
            this.hope_tap.TitleTextState = ReaLTaiizor.Controls.HopeTabPage.TextState.Normal;
            // 
            // tab_consult
            // 
            this.tab_consult.Controls.Add(this.btn_buscar_cli);
            this.tab_consult.Controls.Add(this.txt_buscar);
            this.tab_consult.Controls.Add(this.table_cliente);
            this.tab_consult.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tab_consult.Location = new System.Drawing.Point(0, 35);
            this.tab_consult.Name = "tab_consult";
            this.tab_consult.Size = new System.Drawing.Size(932, 232);
            this.tab_consult.TabIndex = 5;
            this.tab_consult.Text = "Tipos Registrados";
            this.tab_consult.UseVisualStyleBackColor = true;
            // 
            // btn_buscar_cli
            // 
            this.btn_buscar_cli.BackColor = System.Drawing.Color.Transparent;
            this.btn_buscar_cli.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(34)))), ((int)(((byte)(37)))));
            this.btn_buscar_cli.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_buscar_cli.EnteredBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btn_buscar_cli.EnteredColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(34)))), ((int)(((byte)(37)))));
            this.btn_buscar_cli.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_buscar_cli.Image = null;
            this.btn_buscar_cli.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_buscar_cli.InactiveColor = System.Drawing.Color.Teal;
            this.btn_buscar_cli.Location = new System.Drawing.Point(190, 3);
            this.btn_buscar_cli.Name = "btn_buscar_cli";
            this.btn_buscar_cli.PressedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btn_buscar_cli.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btn_buscar_cli.Size = new System.Drawing.Size(183, 41);
            this.btn_buscar_cli.TabIndex = 18;
            this.btn_buscar_cli.Text = "Buscar tipo de préstamo";
            this.btn_buscar_cli.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // txt_buscar
            // 
            this.txt_buscar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_buscar.Location = new System.Drawing.Point(16, 8);
            this.txt_buscar.Name = "txt_buscar";
            this.txt_buscar.Size = new System.Drawing.Size(168, 23);
            this.txt_buscar.TabIndex = 8;
            // 
            // table_cliente
            // 
            this.table_cliente.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.table_cliente.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.table_cliente.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.table_cliente.GridColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.table_cliente.Location = new System.Drawing.Point(0, -137);
            this.table_cliente.Name = "table_cliente";
            this.table_cliente.Size = new System.Drawing.Size(932, 369);
            this.table_cliente.TabIndex = 0;
            // 
            // nightLabel1
            // 
            this.nightLabel1.AutoSize = true;
            this.nightLabel1.BackColor = System.Drawing.Color.Transparent;
            this.nightLabel1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nightLabel1.ForeColor = System.Drawing.Color.Gainsboro;
            this.nightLabel1.Location = new System.Drawing.Point(684, -14);
            this.nightLabel1.Name = "nightLabel1";
            this.nightLabel1.Padding = new System.Windows.Forms.Padding(18, 15, 18, 0);
            this.nightLabel1.Size = new System.Drawing.Size(258, 30);
            this.nightLabel1.TabIndex = 2;
            this.nightLabel1.Text = "Gestión y administración de información";
            // 
            // headerLabel1
            // 
            this.headerLabel1.AutoSize = true;
            this.headerLabel1.BackColor = System.Drawing.Color.Transparent;
            this.headerLabel1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.headerLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.headerLabel1.Location = new System.Drawing.Point(0, -3);
            this.headerLabel1.Name = "headerLabel1";
            this.headerLabel1.Size = new System.Drawing.Size(203, 30);
            this.headerLabel1.TabIndex = 1;
            this.headerLabel1.Text = "Tipos de préstamos";
            // 
            // tipo_prestamo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.nightPanel1);
            this.Name = "tipo_prestamo";
            this.Size = new System.Drawing.Size(1034, 533);
            this.tab_datos.ResumeLayout(false);
            this.panel_datos.ResumeLayout(false);
            this.panel_datos.PerformLayout();
            this.nightPanel1.ResumeLayout(false);
            this.nightPanel1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.hope_tap.ResumeLayout(false);
            this.tab_consult.ResumeLayout(false);
            this.tab_consult.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.table_cliente)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabPage tab_datos;
        private ReaLTaiizor.Controls.Button btn_guardar;
        private ReaLTaiizor.Controls.Button btn_modi;
        private ReaLTaiizor.Controls.CrownSectionPanel panel_datos;
        private System.Windows.Forms.TextBox txt_descrip;
        private ReaLTaiizor.Controls.ComboBoxEdit cmb_estado;
        private System.Windows.Forms.TextBox txt_tipo;
        private ReaLTaiizor.Controls.NightLabel lbl_esta_clie;
        private ReaLTaiizor.Controls.NightLabel lbl_doc;
        private ReaLTaiizor.Controls.NightLabel lbl_descrip;
        private ReaLTaiizor.Controls.Button btn_limpiar;
        private ReaLTaiizor.Controls.NightPanel nightPanel1;
        private ReaLTaiizor.Controls.Panel panel1;
        private ReaLTaiizor.Controls.HopeTabPage hope_tap;
        private System.Windows.Forms.TabPage tab_consult;
        private ReaLTaiizor.Controls.Button btn_buscar_cli;
        private System.Windows.Forms.TextBox txt_buscar;
        private System.Windows.Forms.DataGridView table_cliente;
        private ReaLTaiizor.Controls.NightLabel nightLabel1;
        private ReaLTaiizor.Controls.HeaderLabel headerLabel1;
    }
}

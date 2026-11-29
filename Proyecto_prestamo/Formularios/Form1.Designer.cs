namespace Proyecto_prestamo
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel_nigth = new ReaLTaiizor.Forms.NightForm();
            this.panel1 = new ReaLTaiizor.Controls.Panel();
            this.contenido = new ReaLTaiizor.Controls.NightPanel();
            this.menu_lateral = new System.Windows.Forms.FlowLayoutPanel();
            this.btn_das = new ReaLTaiizor.Controls.NightButton();
            this.btn_cliente = new ReaLTaiizor.Controls.NightButton();
            this.btn_tipo = new ReaLTaiizor.Controls.NightButton();
            this.btn_apert = new ReaLTaiizor.Controls.NightButton();
            this.btn_reci = new ReaLTaiizor.Controls.NightButton();
            this.btn_reno = new ReaLTaiizor.Controls.NightButton();
            this.btn_consul = new ReaLTaiizor.Controls.NightButton();
            this.nightControlBox1 = new ReaLTaiizor.Controls.NightControlBox();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.panel_nigth.SuspendLayout();
            this.panel1.SuspendLayout();
            this.menu_lateral.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel_nigth
            // 
            this.panel_nigth.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(48)))), ((int)(((byte)(51)))));
            this.panel_nigth.Controls.Add(this.panel1);
            this.panel_nigth.Controls.Add(this.nightControlBox1);
            this.panel_nigth.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_nigth.DrawIcon = false;
            this.panel_nigth.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel_nigth.HeadColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(58)))), ((int)(((byte)(61)))));
            this.panel_nigth.Location = new System.Drawing.Point(0, 0);
            this.panel_nigth.MinimumSize = new System.Drawing.Size(100, 42);
            this.panel_nigth.Name = "panel_nigth";
            this.panel_nigth.Padding = new System.Windows.Forms.Padding(0, 31, 0, 0);
            this.panel_nigth.Size = new System.Drawing.Size(1043, 576);
            this.panel_nigth.TabIndex = 0;
            this.panel_nigth.Text = "PRESTAMOS HERNADEZ";
            this.panel_nigth.TextAlignment = ReaLTaiizor.Forms.NightForm.Alignment.Left;
            this.panel_nigth.TitleBarTextColor = System.Drawing.Color.Gainsboro;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(51)))), ((int)(((byte)(63)))));
            this.panel1.Controls.Add(this.contenido);
            this.panel1.Controls.Add(this.menu_lateral);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(41)))), ((int)(((byte)(50)))));
            this.panel1.Location = new System.Drawing.Point(0, 31);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(5);
            this.panel1.Size = new System.Drawing.Size(1043, 545);
            this.panel1.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.panel1.TabIndex = 1;
            this.panel1.Text = "panel1";
            // 
            // contenido
            // 
            this.contenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contenido.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.contenido.LeftSideColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(44)))), ((int)(((byte)(61)))));
            this.contenido.Location = new System.Drawing.Point(210, 5);
            this.contenido.Name = "contenido";
            this.contenido.RightSideColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(44)))), ((int)(((byte)(61)))));
            this.contenido.Side = ReaLTaiizor.Controls.NightPanel.PanelSide.Left;
            this.contenido.Size = new System.Drawing.Size(828, 535);
            this.contenido.TabIndex = 1;
            // 
            // menu_lateral
            // 
            this.menu_lateral.AutoScroll = true;
            this.menu_lateral.Controls.Add(this.btn_das);
            this.menu_lateral.Controls.Add(this.btn_cliente);
            this.menu_lateral.Controls.Add(this.btn_tipo);
            this.menu_lateral.Controls.Add(this.btn_apert);
            this.menu_lateral.Controls.Add(this.btn_reci);
            this.menu_lateral.Controls.Add(this.btn_reno);
            this.menu_lateral.Controls.Add(this.btn_consul);
            this.menu_lateral.Dock = System.Windows.Forms.DockStyle.Left;
            this.menu_lateral.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.menu_lateral.Location = new System.Drawing.Point(5, 5);
            this.menu_lateral.Name = "menu_lateral";
            this.menu_lateral.Padding = new System.Windows.Forms.Padding(12, 15, 12, 0);
            this.menu_lateral.Size = new System.Drawing.Size(205, 535);
            this.menu_lateral.TabIndex = 0;
            // 
            // btn_das
            // 
            this.btn_das.BackColor = System.Drawing.Color.Transparent;
            this.btn_das.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_das.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_das.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btn_das.ForeColor = System.Drawing.Color.White;
            this.btn_das.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(242)))), ((int)(((byte)(93)))), ((int)(((byte)(89)))));
            this.btn_das.HoverForeColor = System.Drawing.Color.Black;
            this.btn_das.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.btn_das.Location = new System.Drawing.Point(15, 18);
            this.btn_das.MinimumSize = new System.Drawing.Size(144, 47);
            this.btn_das.Name = "btn_das";
            this.btn_das.NormalBackColor = System.Drawing.Color.Transparent;
            this.btn_das.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.btn_das.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(242)))), ((int)(((byte)(93)))), ((int)(((byte)(89)))));
            this.btn_das.PressedForeColor = System.Drawing.Color.White;
            this.btn_das.Radius = 1;
            this.btn_das.Size = new System.Drawing.Size(177, 48);
            this.btn_das.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.btn_das.TabIndex = 0;
            this.btn_das.Text = "▦  Dashboard";
            // 
            // btn_cliente
            // 
            this.btn_cliente.BackColor = System.Drawing.Color.Transparent;
            this.btn_cliente.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_cliente.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_cliente.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btn_cliente.ForeColor = System.Drawing.Color.White;
            this.btn_cliente.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(242)))), ((int)(((byte)(93)))), ((int)(((byte)(89)))));
            this.btn_cliente.HoverForeColor = System.Drawing.Color.Black;
            this.btn_cliente.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.btn_cliente.Location = new System.Drawing.Point(15, 72);
            this.btn_cliente.MinimumSize = new System.Drawing.Size(144, 47);
            this.btn_cliente.Name = "btn_cliente";
            this.btn_cliente.NormalBackColor = System.Drawing.Color.Transparent;
            this.btn_cliente.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.btn_cliente.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(242)))), ((int)(((byte)(93)))), ((int)(((byte)(89)))));
            this.btn_cliente.PressedForeColor = System.Drawing.Color.White;
            this.btn_cliente.Radius = 1;
            this.btn_cliente.Size = new System.Drawing.Size(177, 48);
            this.btn_cliente.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.btn_cliente.TabIndex = 1;
            this.btn_cliente.Text = "♙  Clientes y garantes";
            this.btn_cliente.Click += new System.EventHandler(this.btn_cliente_Click);
            // 
            // btn_tipo
            // 
            this.btn_tipo.BackColor = System.Drawing.Color.Transparent;
            this.btn_tipo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_tipo.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_tipo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btn_tipo.ForeColor = System.Drawing.Color.White;
            this.btn_tipo.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(242)))), ((int)(((byte)(93)))), ((int)(((byte)(89)))));
            this.btn_tipo.HoverForeColor = System.Drawing.Color.Black;
            this.btn_tipo.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.btn_tipo.Location = new System.Drawing.Point(15, 126);
            this.btn_tipo.MinimumSize = new System.Drawing.Size(144, 47);
            this.btn_tipo.Name = "btn_tipo";
            this.btn_tipo.NormalBackColor = System.Drawing.Color.Transparent;
            this.btn_tipo.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.btn_tipo.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(242)))), ((int)(((byte)(93)))), ((int)(((byte)(89)))));
            this.btn_tipo.PressedForeColor = System.Drawing.Color.White;
            this.btn_tipo.Radius = 1;
            this.btn_tipo.Size = new System.Drawing.Size(177, 48);
            this.btn_tipo.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.btn_tipo.TabIndex = 2;
            this.btn_tipo.Text = "⚙  Tipos de préstamos";
            // 
            // btn_apert
            // 
            this.btn_apert.BackColor = System.Drawing.Color.Transparent;
            this.btn_apert.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_apert.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_apert.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btn_apert.ForeColor = System.Drawing.Color.White;
            this.btn_apert.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(242)))), ((int)(((byte)(93)))), ((int)(((byte)(89)))));
            this.btn_apert.HoverForeColor = System.Drawing.Color.Black;
            this.btn_apert.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.btn_apert.Location = new System.Drawing.Point(15, 180);
            this.btn_apert.MinimumSize = new System.Drawing.Size(144, 47);
            this.btn_apert.Name = "btn_apert";
            this.btn_apert.NormalBackColor = System.Drawing.Color.Transparent;
            this.btn_apert.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.btn_apert.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(242)))), ((int)(((byte)(93)))), ((int)(((byte)(89)))));
            this.btn_apert.PressedForeColor = System.Drawing.Color.White;
            this.btn_apert.Radius = 1;
            this.btn_apert.Size = new System.Drawing.Size(177, 48);
            this.btn_apert.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.btn_apert.TabIndex = 3;
            this.btn_apert.Text = "＋  Apertura de préstamos";
            // 
            // btn_reci
            // 
            this.btn_reci.BackColor = System.Drawing.Color.Transparent;
            this.btn_reci.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_reci.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_reci.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btn_reci.ForeColor = System.Drawing.Color.White;
            this.btn_reci.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(242)))), ((int)(((byte)(93)))), ((int)(((byte)(89)))));
            this.btn_reci.HoverForeColor = System.Drawing.Color.Black;
            this.btn_reci.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.btn_reci.Location = new System.Drawing.Point(15, 234);
            this.btn_reci.MinimumSize = new System.Drawing.Size(144, 47);
            this.btn_reci.Name = "btn_reci";
            this.btn_reci.NormalBackColor = System.Drawing.Color.Transparent;
            this.btn_reci.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.btn_reci.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(242)))), ((int)(((byte)(93)))), ((int)(((byte)(89)))));
            this.btn_reci.PressedForeColor = System.Drawing.Color.White;
            this.btn_reci.Radius = 1;
            this.btn_reci.Size = new System.Drawing.Size(177, 48);
            this.btn_reci.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.btn_reci.TabIndex = 4;
            this.btn_reci.Text = "＄  Recibos de ingresos";
            this.btn_reci.Click += new System.EventHandler(this.btn_reci_Click);
            // 
            // btn_reno
            // 
            this.btn_reno.BackColor = System.Drawing.Color.Transparent;
            this.btn_reno.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_reno.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_reno.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btn_reno.ForeColor = System.Drawing.Color.White;
            this.btn_reno.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(242)))), ((int)(((byte)(93)))), ((int)(((byte)(89)))));
            this.btn_reno.HoverForeColor = System.Drawing.Color.Black;
            this.btn_reno.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.btn_reno.Location = new System.Drawing.Point(15, 288);
            this.btn_reno.MinimumSize = new System.Drawing.Size(144, 47);
            this.btn_reno.Name = "btn_reno";
            this.btn_reno.NormalBackColor = System.Drawing.Color.Transparent;
            this.btn_reno.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.btn_reno.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(242)))), ((int)(((byte)(93)))), ((int)(((byte)(89)))));
            this.btn_reno.PressedForeColor = System.Drawing.Color.White;
            this.btn_reno.Radius = 1;
            this.btn_reno.Size = new System.Drawing.Size(177, 48);
            this.btn_reno.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.btn_reno.TabIndex = 5;
            this.btn_reno.Text = "↻  Renovaciones";
            // 
            // btn_consul
            // 
            this.btn_consul.BackColor = System.Drawing.Color.Transparent;
            this.btn_consul.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_consul.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_consul.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btn_consul.ForeColor = System.Drawing.Color.White;
            this.btn_consul.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(242)))), ((int)(((byte)(93)))), ((int)(((byte)(89)))));
            this.btn_consul.HoverForeColor = System.Drawing.Color.Black;
            this.btn_consul.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.btn_consul.Location = new System.Drawing.Point(15, 342);
            this.btn_consul.MinimumSize = new System.Drawing.Size(144, 47);
            this.btn_consul.Name = "btn_consul";
            this.btn_consul.NormalBackColor = System.Drawing.Color.Transparent;
            this.btn_consul.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.btn_consul.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(242)))), ((int)(((byte)(93)))), ((int)(((byte)(89)))));
            this.btn_consul.PressedForeColor = System.Drawing.Color.White;
            this.btn_consul.Radius = 1;
            this.btn_consul.Size = new System.Drawing.Size(177, 48);
            this.btn_consul.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.btn_consul.TabIndex = 6;
            this.btn_consul.Text = "⌕  Consultas e historial";
            // 
            // nightControlBox1
            // 
            this.nightControlBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.nightControlBox1.BackColor = System.Drawing.Color.Transparent;
            this.nightControlBox1.CloseHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.nightControlBox1.CloseHoverForeColor = System.Drawing.Color.White;
            this.nightControlBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.nightControlBox1.DefaultLocation = true;
            this.nightControlBox1.DisableMaximizeColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(105)))), ((int)(((byte)(105)))));
            this.nightControlBox1.DisableMinimizeColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(105)))), ((int)(((byte)(105)))));
            this.nightControlBox1.EnableCloseColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.nightControlBox1.EnableMaximizeButton = true;
            this.nightControlBox1.EnableMaximizeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.nightControlBox1.EnableMinimizeButton = true;
            this.nightControlBox1.EnableMinimizeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.nightControlBox1.Location = new System.Drawing.Point(904, 0);
            this.nightControlBox1.MaximizeHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.nightControlBox1.MaximizeHoverForeColor = System.Drawing.Color.White;
            this.nightControlBox1.MinimizeHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.nightControlBox1.MinimizeHoverForeColor = System.Drawing.Color.White;
            this.nightControlBox1.Name = "nightControlBox1";
            this.nightControlBox1.Size = new System.Drawing.Size(139, 31);
            this.nightControlBox1.TabIndex = 0;
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(32, 19);
            this.toolStripMenuItem1.Text = "toolStripMenuItem1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1043, 576);
            this.Controls.Add(this.panel_nigth);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximumSize = new System.Drawing.Size(1366, 768);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panel_nigth.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.menu_lateral.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Forms.NightForm panel_nigth;
        private ReaLTaiizor.Controls.NightControlBox nightControlBox1;
        private ReaLTaiizor.Controls.Panel panel1;
        private System.Windows.Forms.FlowLayoutPanel menu_lateral;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private ReaLTaiizor.Controls.NightButton btn_das;
        private ReaLTaiizor.Controls.NightButton btn_cliente;
        private ReaLTaiizor.Controls.NightButton btn_tipo;
        private ReaLTaiizor.Controls.NightButton btn_apert;
        private ReaLTaiizor.Controls.NightButton btn_reci;
        private ReaLTaiizor.Controls.NightButton btn_reno;
        private ReaLTaiizor.Controls.NightButton btn_consul;
        private ReaLTaiizor.Controls.NightPanel contenido;
    }
}
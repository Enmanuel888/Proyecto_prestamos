namespace Proyecto_prestamo
{
    partial class login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(login));
            this.pnl_login = new ReaLTaiizor.Forms.ThemeForm();
            this.btn_salir = new FontAwesome.Sharp.IconPictureBox();
            this.btn_login = new ReaLTaiizor.Controls.Button();
            this.lbl_contra = new ReaLTaiizor.Controls.LabelEdit();
            this.lbl_user = new ReaLTaiizor.Controls.LabelEdit();
            this.txt_contra = new ReaLTaiizor.Controls.TextBoxEdit();
            this.txt_user = new ReaLTaiizor.Controls.TextBoxEdit();
            this.lbl_titulo = new ReaLTaiizor.Controls.BigLabel();
            this.smallLabel1 = new ReaLTaiizor.Controls.SmallLabel();
            this.pnl_login.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btn_salir)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_login
            // 
            this.pnl_login.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnl_login.Controls.Add(this.btn_salir);
            this.pnl_login.Controls.Add(this.btn_login);
            this.pnl_login.Controls.Add(this.lbl_contra);
            this.pnl_login.Controls.Add(this.lbl_user);
            this.pnl_login.Controls.Add(this.txt_contra);
            this.pnl_login.Controls.Add(this.txt_user);
            this.pnl_login.Controls.Add(this.lbl_titulo);
            this.pnl_login.Controls.Add(this.smallLabel1);
            this.pnl_login.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_login.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.pnl_login.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.pnl_login.Image = ((System.Drawing.Image)(resources.GetObject("pnl_login.Image")));
            this.pnl_login.Location = new System.Drawing.Point(0, 0);
            this.pnl_login.Name = "pnl_login";
            this.pnl_login.Padding = new System.Windows.Forms.Padding(10, 70, 10, 9);
            this.pnl_login.RoundCorners = true;
            this.pnl_login.Sizable = true;
            this.pnl_login.Size = new System.Drawing.Size(343, 428);
            this.pnl_login.SmartBounds = true;
            this.pnl_login.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.pnl_login.TabIndex = 0;
            this.pnl_login.Text = "Login";
            this.pnl_login.Click += new System.EventHandler(this.pnl_login_Click);
            // 
            // btn_salir
            // 
            this.btn_salir.BackColor = System.Drawing.Color.Transparent;
            this.btn_salir.ForeColor = System.Drawing.Color.Red;
            this.btn_salir.IconChar = FontAwesome.Sharp.IconChar.X;
            this.btn_salir.IconColor = System.Drawing.Color.Red;
            this.btn_salir.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btn_salir.IconSize = 23;
            this.btn_salir.Location = new System.Drawing.Point(775, 0);
            this.btn_salir.Name = "btn_salir";
            this.btn_salir.Size = new System.Drawing.Size(25, 23);
            this.btn_salir.TabIndex = 13;
            this.btn_salir.TabStop = false;
            this.btn_salir.Click += new System.EventHandler(this.btn_salir_Click);
            // 
            // btn_login
            // 
            this.btn_login.BackColor = System.Drawing.Color.Transparent;
            this.btn_login.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(34)))), ((int)(((byte)(37)))));
            this.btn_login.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_login.EnteredBorderColor = System.Drawing.Color.White;
            this.btn_login.EnteredColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(34)))), ((int)(((byte)(37)))));
            this.btn_login.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_login.Image = null;
            this.btn_login.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_login.InactiveColor = System.Drawing.Color.Transparent;
            this.btn_login.Location = new System.Drawing.Point(68, 370);
            this.btn_login.Name = "btn_login";
            this.btn_login.PressedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btn_login.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btn_login.Size = new System.Drawing.Size(211, 40);
            this.btn_login.TabIndex = 11;
            this.btn_login.Text = "Iniciar Secion";
            this.btn_login.TextAlignment = System.Drawing.StringAlignment.Center;
            this.btn_login.Click += new System.EventHandler(this.btn_login_Click);
            // 
            // lbl_contra
            // 
            this.lbl_contra.AutoSize = true;
            this.lbl_contra.BackColor = System.Drawing.Color.Transparent;
            this.lbl_contra.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_contra.ForeColor = System.Drawing.Color.White;
            this.lbl_contra.Location = new System.Drawing.Point(61, 252);
            this.lbl_contra.Name = "lbl_contra";
            this.lbl_contra.Size = new System.Drawing.Size(123, 25);
            this.lbl_contra.TabIndex = 7;
            this.lbl_contra.Text = "Contraseña";
            this.lbl_contra.Click += new System.EventHandler(this.lbl_contra_Click);
            // 
            // lbl_user
            // 
            this.lbl_user.AutoSize = true;
            this.lbl_user.BackColor = System.Drawing.Color.Transparent;
            this.lbl_user.Font = new System.Drawing.Font("Microsoft YaHei", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_user.ForeColor = System.Drawing.Color.White;
            this.lbl_user.Location = new System.Drawing.Point(63, 145);
            this.lbl_user.Name = "lbl_user";
            this.lbl_user.Size = new System.Drawing.Size(58, 28);
            this.lbl_user.TabIndex = 6;
            this.lbl_user.Text = "User";
            this.lbl_user.Click += new System.EventHandler(this.lbl_user_Click);
            // 
            // txt_contra
            // 
            this.txt_contra.BackColor = System.Drawing.Color.Transparent;
            this.txt_contra.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_contra.ForeColor = System.Drawing.Color.White;
            this.txt_contra.Image = null;
            this.txt_contra.Location = new System.Drawing.Point(66, 295);
            this.txt_contra.MaxLength = 32767;
            this.txt_contra.Multiline = false;
            this.txt_contra.Name = "txt_contra";
            this.txt_contra.ReadOnly = false;
            this.txt_contra.Size = new System.Drawing.Size(213, 46);
            this.txt_contra.TabIndex = 5;
            this.txt_contra.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.txt_contra.UseSystemPasswordChar = false;
            this.txt_contra.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_contra_KeyPress);
            // 
            // txt_user
            // 
            this.txt_user.BackColor = System.Drawing.Color.Transparent;
            this.txt_user.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_user.ForeColor = System.Drawing.Color.White;
            this.txt_user.Image = null;
            this.txt_user.Location = new System.Drawing.Point(66, 182);
            this.txt_user.MaxLength = 32767;
            this.txt_user.Multiline = false;
            this.txt_user.Name = "txt_user";
            this.txt_user.ReadOnly = false;
            this.txt_user.Size = new System.Drawing.Size(213, 46);
            this.txt_user.TabIndex = 4;
            this.txt_user.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.txt_user.UseSystemPasswordChar = false;
            this.txt_user.TextChanged += new System.EventHandler(this.txt_user_TextChanged);
            this.txt_user.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_user_KeyPress);
            // 
            // lbl_titulo
            // 
            this.lbl_titulo.AutoSize = true;
            this.lbl_titulo.BackColor = System.Drawing.Color.Transparent;
            this.lbl_titulo.Font = new System.Drawing.Font("Courier New", 24.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_titulo.ForeColor = System.Drawing.Color.White;
            this.lbl_titulo.Location = new System.Drawing.Point(112, 81);
            this.lbl_titulo.Name = "lbl_titulo";
            this.lbl_titulo.Size = new System.Drawing.Size(117, 37);
            this.lbl_titulo.TabIndex = 1;
            this.lbl_titulo.Text = "Login";
            this.lbl_titulo.Click += new System.EventHandler(this.lbl_titulo_Click);
            // 
            // smallLabel1
            // 
            this.smallLabel1.AutoSize = true;
            this.smallLabel1.BackColor = System.Drawing.Color.Transparent;
            this.smallLabel1.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.smallLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(142)))), ((int)(((byte)(142)))));
            this.smallLabel1.Image = ((System.Drawing.Image)(resources.GetObject("smallLabel1.Image")));
            this.smallLabel1.Location = new System.Drawing.Point(279, 180);
            this.smallLabel1.Name = "smallLabel1";
            this.smallLabel1.Size = new System.Drawing.Size(0, 13);
            this.smallLabel1.TabIndex = 0;
            // 
            // login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(343, 428);
            this.Controls.Add(this.pnl_login);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximumSize = new System.Drawing.Size(343, 428);
            this.MinimumSize = new System.Drawing.Size(261, 61);
            this.Name = "login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.pnl_login.ResumeLayout(false);
            this.pnl_login.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btn_salir)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Forms.ThemeForm pnl_login;
        private ReaLTaiizor.Controls.SmallLabel smallLabel1;
        private ReaLTaiizor.Controls.BigLabel lbl_titulo;
        private ReaLTaiizor.Controls.TextBoxEdit txt_contra;
        private ReaLTaiizor.Controls.TextBoxEdit txt_user;
        private ReaLTaiizor.Controls.LabelEdit lbl_contra;
        private ReaLTaiizor.Controls.LabelEdit lbl_user;
        private ReaLTaiizor.Controls.Button btn_login;
        private FontAwesome.Sharp.IconPictureBox btn_salir;
    }
}
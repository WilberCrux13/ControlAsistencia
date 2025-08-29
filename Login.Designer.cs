namespace ControlDeAsistencia
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            this.panel1 = new System.Windows.Forms.Panel();
            this.BtnMinimizar = new System.Windows.Forms.PictureBox();
            this.BtnCerrar = new System.Windows.Forms.PictureBox();
            this.ClaveUsuComp = new System.Windows.Forms.Label();
            this.UsuarioComp = new System.Windows.Forms.Label();
            this.pbContraEnable = new System.Windows.Forms.PictureBox();
            this.label8 = new System.Windows.Forms.Label();
            this.pbContraDisable = new System.Windows.Forms.PictureBox();
            this.btnIngresarIS = new System.Windows.Forms.Button();
            this.btnSalirIS = new System.Windows.Forms.Button();
            this.lbRecuperar = new System.Windows.Forms.Label();
            this.tbContrasenaIS = new System.Windows.Forms.TextBox();
            this.tbUsuarioIS = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BtnMinimizar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BtnCerrar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbContraEnable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbContraDisable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkOrange;
            this.panel1.Controls.Add(this.BtnMinimizar);
            this.panel1.Controls.Add(this.BtnCerrar);
            this.panel1.Location = new System.Drawing.Point(-1, -1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(669, 32);
            this.panel1.TabIndex = 0;
            // 
            // BtnMinimizar
            // 
            this.BtnMinimizar.Image = global::ControlDeAsistencia.Properties.Resources.minimizar_signo;
            this.BtnMinimizar.Location = new System.Drawing.Point(591, 3);
            this.BtnMinimizar.Name = "BtnMinimizar";
            this.BtnMinimizar.Size = new System.Drawing.Size(24, 26);
            this.BtnMinimizar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.BtnMinimizar.TabIndex = 6;
            this.BtnMinimizar.TabStop = false;
            this.BtnMinimizar.Click += new System.EventHandler(this.BtnMinimizar_Click);
            // 
            // BtnCerrar
            // 
            this.BtnCerrar.Image = global::ControlDeAsistencia.Properties.Resources.cerrar;
            this.BtnCerrar.Location = new System.Drawing.Point(627, 3);
            this.BtnCerrar.Name = "BtnCerrar";
            this.BtnCerrar.Size = new System.Drawing.Size(24, 26);
            this.BtnCerrar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.BtnCerrar.TabIndex = 5;
            this.BtnCerrar.TabStop = false;
            this.BtnCerrar.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // ClaveUsuComp
            // 
            this.ClaveUsuComp.AutoSize = true;
            this.ClaveUsuComp.Location = new System.Drawing.Point(36, 283);
            this.ClaveUsuComp.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.ClaveUsuComp.Name = "ClaveUsuComp";
            this.ClaveUsuComp.Size = new System.Drawing.Size(35, 13);
            this.ClaveUsuComp.TabIndex = 50;
            this.ClaveUsuComp.Text = "label4";
            this.ClaveUsuComp.Visible = false;
            // 
            // UsuarioComp
            // 
            this.UsuarioComp.AutoSize = true;
            this.UsuarioComp.Location = new System.Drawing.Point(36, 262);
            this.UsuarioComp.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.UsuarioComp.Name = "UsuarioComp";
            this.UsuarioComp.Size = new System.Drawing.Size(35, 13);
            this.UsuarioComp.TabIndex = 49;
            this.UsuarioComp.Text = "label1";
            this.UsuarioComp.Visible = false;
            // 
            // pbContraEnable
            // 
            this.pbContraEnable.Image = ((System.Drawing.Image)(resources.GetObject("pbContraEnable.Image")));
            this.pbContraEnable.Location = new System.Drawing.Point(473, 262);
            this.pbContraEnable.Margin = new System.Windows.Forms.Padding(2);
            this.pbContraEnable.Name = "pbContraEnable";
            this.pbContraEnable.Size = new System.Drawing.Size(52, 27);
            this.pbContraEnable.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbContraEnable.TabIndex = 48;
            this.pbContraEnable.TabStop = false;
            this.pbContraEnable.Visible = false;
            this.pbContraEnable.Click += new System.EventHandler(this.pbContraEnable_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(529, 262);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(69, 32);
            this.label8.TabIndex = 47;
            this.label8.Text = "Mostrar\r\ncontraseña";
            // 
            // pbContraDisable
            // 
            this.pbContraDisable.Image = ((System.Drawing.Image)(resources.GetObject("pbContraDisable.Image")));
            this.pbContraDisable.Location = new System.Drawing.Point(473, 262);
            this.pbContraDisable.Margin = new System.Windows.Forms.Padding(2);
            this.pbContraDisable.Name = "pbContraDisable";
            this.pbContraDisable.Size = new System.Drawing.Size(52, 27);
            this.pbContraDisable.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbContraDisable.TabIndex = 46;
            this.pbContraDisable.TabStop = false;
            this.pbContraDisable.Click += new System.EventHandler(this.pbContraDisable_Click);
            // 
            // btnIngresarIS
            // 
            this.btnIngresarIS.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightGray;
            this.btnIngresarIS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIngresarIS.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIngresarIS.Image = ((System.Drawing.Image)(resources.GetObject("btnIngresarIS.Image")));
            this.btnIngresarIS.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIngresarIS.Location = new System.Drawing.Point(508, 371);
            this.btnIngresarIS.Margin = new System.Windows.Forms.Padding(2);
            this.btnIngresarIS.Name = "btnIngresarIS";
            this.btnIngresarIS.Size = new System.Drawing.Size(140, 42);
            this.btnIngresarIS.TabIndex = 44;
            this.btnIngresarIS.Text = "       Ingresar";
            this.btnIngresarIS.UseVisualStyleBackColor = true;
            this.btnIngresarIS.Click += new System.EventHandler(this.btnIngresarIS_Click);
            // 
            // btnSalirIS
            // 
            this.btnSalirIS.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightGray;
            this.btnSalirIS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalirIS.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalirIS.Image = ((System.Drawing.Image)(resources.GetObject("btnSalirIS.Image")));
            this.btnSalirIS.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSalirIS.Location = new System.Drawing.Point(19, 371);
            this.btnSalirIS.Margin = new System.Windows.Forms.Padding(2);
            this.btnSalirIS.Name = "btnSalirIS";
            this.btnSalirIS.Size = new System.Drawing.Size(140, 42);
            this.btnSalirIS.TabIndex = 45;
            this.btnSalirIS.Text = "       Salir";
            this.btnSalirIS.UseVisualStyleBackColor = true;
            this.btnSalirIS.Click += new System.EventHandler(this.btnSalirIS_Click);
            // 
            // lbRecuperar
            // 
            this.lbRecuperar.AutoSize = true;
            this.lbRecuperar.Font = new System.Drawing.Font("Century Gothic", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRecuperar.ForeColor = System.Drawing.Color.Black;
            this.lbRecuperar.Location = new System.Drawing.Point(244, 316);
            this.lbRecuperar.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbRecuperar.Name = "lbRecuperar";
            this.lbRecuperar.Size = new System.Drawing.Size(183, 20);
            this.lbRecuperar.TabIndex = 43;
            this.lbRecuperar.Text = "¿Olvido su contraseña?";
            // 
            // tbContrasenaIS
            // 
            this.tbContrasenaIS.Font = new System.Drawing.Font("Century Gothic", 9F);
            this.tbContrasenaIS.Location = new System.Drawing.Point(333, 262);
            this.tbContrasenaIS.Margin = new System.Windows.Forms.Padding(2);
            this.tbContrasenaIS.Name = "tbContrasenaIS";
            this.tbContrasenaIS.Size = new System.Drawing.Size(115, 22);
            this.tbContrasenaIS.TabIndex = 42;
            // 
            // tbUsuarioIS
            // 
            this.tbUsuarioIS.Font = new System.Drawing.Font("Century Gothic", 9F);
            this.tbUsuarioIS.Location = new System.Drawing.Point(333, 221);
            this.tbUsuarioIS.Margin = new System.Windows.Forms.Padding(2);
            this.tbUsuarioIS.Name = "tbUsuarioIS";
            this.tbUsuarioIS.Size = new System.Drawing.Size(115, 22);
            this.tbUsuarioIS.TabIndex = 41;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(208, 266);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 20);
            this.label3.TabIndex = 40;
            this.label3.Text = "Contraseña:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(208, 223);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 20);
            this.label2.TabIndex = 39;
            this.label2.Text = "Usuario:";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(103, 67);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(408, 106);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 38;
            this.pictureBox2.TabStop = false;
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(243)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(667, 446);
            this.Controls.Add(this.ClaveUsuComp);
            this.Controls.Add(this.UsuarioComp);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.pbContraDisable);
            this.Controls.Add(this.btnIngresarIS);
            this.Controls.Add(this.btnSalirIS);
            this.Controls.Add(this.lbRecuperar);
            this.Controls.Add(this.tbContrasenaIS);
            this.Controls.Add(this.tbUsuarioIS);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pbContraEnable);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.Load += new System.EventHandler(this.Login_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.BtnMinimizar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BtnCerrar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbContraEnable)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbContraDisable)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox BtnMinimizar;
        private System.Windows.Forms.PictureBox BtnCerrar;
        private System.Windows.Forms.Label ClaveUsuComp;
        private System.Windows.Forms.Label UsuarioComp;
        private System.Windows.Forms.PictureBox pbContraEnable;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.PictureBox pbContraDisable;
        private System.Windows.Forms.Button btnIngresarIS;
        private System.Windows.Forms.Button btnSalirIS;
        private System.Windows.Forms.Label lbRecuperar;
        private System.Windows.Forms.TextBox tbContrasenaIS;
        private System.Windows.Forms.TextBox tbUsuarioIS;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}
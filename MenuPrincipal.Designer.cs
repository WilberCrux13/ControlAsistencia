namespace ControlDeAsistencia
{
    partial class MenuPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuPrincipal));
            this.ConfigServerBtn = new System.Windows.Forms.Button();
            this.PanelMenu = new System.Windows.Forms.Panel();
            this.Btnregistros = new System.Windows.Forms.Button();
            this.btnInscripcion = new System.Windows.Forms.Button();
            this.btnReportes = new System.Windows.Forms.Button();
            this.btnAsistencia = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.PanelHeaders = new System.Windows.Forms.Panel();
            this.BtnMinimizar = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelContenedor = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.PanelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.PanelHeaders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BtnMinimizar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // ConfigServerBtn
            // 
            this.ConfigServerBtn.FlatAppearance.BorderSize = 0;
            this.ConfigServerBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ConfigServerBtn.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.ConfigServerBtn.ForeColor = System.Drawing.Color.White;
            this.ConfigServerBtn.Image = ((System.Drawing.Image)(resources.GetObject("ConfigServerBtn.Image")));
            this.ConfigServerBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ConfigServerBtn.Location = new System.Drawing.Point(0, 577);
            this.ConfigServerBtn.Name = "ConfigServerBtn";
            this.ConfigServerBtn.Size = new System.Drawing.Size(249, 46);
            this.ConfigServerBtn.TabIndex = 0;
            this.ConfigServerBtn.Text = "Configuración servidor";
            this.ConfigServerBtn.UseVisualStyleBackColor = true;
            this.ConfigServerBtn.Click += new System.EventHandler(this.ConfigServer_Click);
            // 
            // PanelMenu
            // 
            this.PanelMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(31)))), ((int)(((byte)(71)))));
            this.PanelMenu.Controls.Add(this.button1);
            this.PanelMenu.Controls.Add(this.Btnregistros);
            this.PanelMenu.Controls.Add(this.btnInscripcion);
            this.PanelMenu.Controls.Add(this.btnReportes);
            this.PanelMenu.Controls.Add(this.btnAsistencia);
            this.PanelMenu.Controls.Add(this.pictureBox2);
            this.PanelMenu.Controls.Add(this.ConfigServerBtn);
            this.PanelMenu.Location = new System.Drawing.Point(0, 31);
            this.PanelMenu.Name = "PanelMenu";
            this.PanelMenu.Size = new System.Drawing.Size(249, 645);
            this.PanelMenu.TabIndex = 1;
            // 
            // Btnregistros
            // 
            this.Btnregistros.FlatAppearance.BorderSize = 0;
            this.Btnregistros.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btnregistros.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.Btnregistros.ForeColor = System.Drawing.Color.White;
            this.Btnregistros.Image = ((System.Drawing.Image)(resources.GetObject("Btnregistros.Image")));
            this.Btnregistros.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Btnregistros.Location = new System.Drawing.Point(6, 151);
            this.Btnregistros.Name = "Btnregistros";
            this.Btnregistros.Size = new System.Drawing.Size(249, 46);
            this.Btnregistros.TabIndex = 8;
            this.Btnregistros.Text = "Modulo de Registros";
            this.Btnregistros.UseVisualStyleBackColor = true;
            this.Btnregistros.Click += new System.EventHandler(this.BtnInscripciones_Click);
            // 
            // btnInscripcion
            // 
            this.btnInscripcion.FlatAppearance.BorderSize = 0;
            this.btnInscripcion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInscripcion.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.btnInscripcion.ForeColor = System.Drawing.Color.White;
            this.btnInscripcion.Image = ((System.Drawing.Image)(resources.GetObject("btnInscripcion.Image")));
            this.btnInscripcion.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInscripcion.Location = new System.Drawing.Point(7, 255);
            this.btnInscripcion.Name = "btnInscripcion";
            this.btnInscripcion.Size = new System.Drawing.Size(249, 46);
            this.btnInscripcion.TabIndex = 7;
            this.btnInscripcion.Text = "Inscripcion";
            this.btnInscripcion.UseVisualStyleBackColor = true;
            this.btnInscripcion.Click += new System.EventHandler(this.btnInscripcion_Click);
            // 
            // btnReportes
            // 
            this.btnReportes.FlatAppearance.BorderSize = 0;
            this.btnReportes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReportes.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.btnReportes.ForeColor = System.Drawing.Color.White;
            this.btnReportes.Image = ((System.Drawing.Image)(resources.GetObject("btnReportes.Image")));
            this.btnReportes.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReportes.Location = new System.Drawing.Point(4, 307);
            this.btnReportes.Name = "btnReportes";
            this.btnReportes.Size = new System.Drawing.Size(249, 46);
            this.btnReportes.TabIndex = 5;
            this.btnReportes.Text = "Modulo de Reportes";
            this.btnReportes.UseVisualStyleBackColor = true;
            this.btnReportes.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnAsistencia
            // 
            this.btnAsistencia.FlatAppearance.BorderSize = 0;
            this.btnAsistencia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAsistencia.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.btnAsistencia.ForeColor = System.Drawing.Color.White;
            this.btnAsistencia.Image = ((System.Drawing.Image)(resources.GetObject("btnAsistencia.Image")));
            this.btnAsistencia.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAsistencia.Location = new System.Drawing.Point(4, 203);
            this.btnAsistencia.Name = "btnAsistencia";
            this.btnAsistencia.Size = new System.Drawing.Size(238, 46);
            this.btnAsistencia.TabIndex = 4;
            this.btnAsistencia.Text = "Asistencias Alumnas";
            this.btnAsistencia.UseVisualStyleBackColor = true;
            this.btnAsistencia.Click += new System.EventHandler(this.btnAsistencia_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(10, 7);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(225, 81);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox2.TabIndex = 3;
            this.pictureBox2.TabStop = false;
            // 
            // PanelHeaders
            // 
            this.PanelHeaders.BackColor = System.Drawing.Color.DarkOrange;
            this.PanelHeaders.Controls.Add(this.BtnMinimizar);
            this.PanelHeaders.Controls.Add(this.pictureBox1);
            this.PanelHeaders.Location = new System.Drawing.Point(0, 0);
            this.PanelHeaders.Name = "PanelHeaders";
            this.PanelHeaders.Size = new System.Drawing.Size(1095, 32);
            this.PanelHeaders.TabIndex = 2;
            // 
            // BtnMinimizar
            // 
            this.BtnMinimizar.Image = global::ControlDeAsistencia.Properties.Resources.minimizar_signo;
            this.BtnMinimizar.Location = new System.Drawing.Point(1023, 3);
            this.BtnMinimizar.Name = "BtnMinimizar";
            this.BtnMinimizar.Size = new System.Drawing.Size(24, 26);
            this.BtnMinimizar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.BtnMinimizar.TabIndex = 4;
            this.BtnMinimizar.TabStop = false;
            this.BtnMinimizar.Click += new System.EventHandler(this.BtnMinimizar_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::ControlDeAsistencia.Properties.Resources.cerrar;
            this.pictureBox1.Location = new System.Drawing.Point(1059, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(24, 26);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // panelContenedor
            // 
            this.panelContenedor.Location = new System.Drawing.Point(250, 34);
            this.panelContenedor.Name = "panelContenedor";
            this.panelContenedor.Size = new System.Drawing.Size(844, 642);
            this.panelContenedor.TabIndex = 3;
            this.panelContenedor.Paint += new System.Windows.Forms.PaintEventHandler(this.panelContenedor_Paint);
            // 
            // button1
            // 
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(1, 525);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(249, 46);
            this.button1.TabIndex = 9;
            this.button1.Text = "Cerrar Sesion";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // MenuPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(243)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(1095, 675);
            this.Controls.Add(this.panelContenedor);
            this.Controls.Add(this.PanelHeaders);
            this.Controls.Add(this.PanelMenu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MenuPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MenuPrincipal";
            this.PanelMenu.ResumeLayout(false);
            this.PanelMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.PanelHeaders.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.BtnMinimizar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button ConfigServerBtn;
        private System.Windows.Forms.Panel PanelMenu;
        private System.Windows.Forms.Panel PanelHeaders;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox BtnMinimizar;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button btnAsistencia;
        private System.Windows.Forms.Panel panelContenedor;
        private System.Windows.Forms.Button Btnregistros;
        private System.Windows.Forms.Button btnInscripcion;
        private System.Windows.Forms.Button btnReportes;
        private System.Windows.Forms.Button button1;
    }
}
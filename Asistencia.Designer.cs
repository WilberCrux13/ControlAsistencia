namespace ControlDeAsistencia
{
    partial class Asistencia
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Asistencia));
            this.dgvAsitencia = new System.Windows.Forms.DataGridView();
            this.IdInscripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NombreCompleto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Asistio = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.NoAsistio = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.RepClase = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Covid = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.cbcurso = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbgrupo = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAsitencia)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvAsitencia
            // 
            this.dgvAsitencia.AllowUserToAddRows = false;
            this.dgvAsitencia.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAsitencia.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IdInscripcion,
            this.NombreCompleto,
            this.Asistio,
            this.NoAsistio,
            this.RepClase,
            this.Covid});
            this.dgvAsitencia.Location = new System.Drawing.Point(64, 179);
            this.dgvAsitencia.Name = "dgvAsitencia";
            this.dgvAsitencia.Size = new System.Drawing.Size(704, 349);
            this.dgvAsitencia.TabIndex = 0;
            this.dgvAsitencia.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAsitencia_CellClick);
            this.dgvAsitencia.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAsitencia_CellContentClick);
            this.dgvAsitencia.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAsitencia_CellValueChanged);
            // 
            // IdInscripcion
            // 
            this.IdInscripcion.HeaderText = "IdInscripcion";
            this.IdInscripcion.Name = "IdInscripcion";
            this.IdInscripcion.Visible = false;
            // 
            // NombreCompleto
            // 
            this.NombreCompleto.HeaderText = "Alumna";
            this.NombreCompleto.Name = "NombreCompleto";
            this.NombreCompleto.Width = 250;
            // 
            // Asistio
            // 
            this.Asistio.HeaderText = "Asistio";
            this.Asistio.Name = "Asistio";
            this.Asistio.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Asistio.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Asistio.Width = 80;
            // 
            // NoAsistio
            // 
            this.NoAsistio.HeaderText = "No Asistio";
            this.NoAsistio.Name = "NoAsistio";
            this.NoAsistio.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.NoAsistio.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.NoAsistio.Width = 80;
            // 
            // RepClase
            // 
            this.RepClase.HeaderText = "Reposición de clase";
            this.RepClase.Name = "RepClase";
            this.RepClase.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.RepClase.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.RepClase.Width = 150;
            // 
            // Covid
            // 
            this.Covid.HeaderText = "COVID";
            this.Covid.Name = "Covid";
            this.Covid.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Covid.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // cbcurso
            // 
            this.cbcurso.FormattingEnabled = true;
            this.cbcurso.Location = new System.Drawing.Point(157, 70);
            this.cbcurso.Name = "cbcurso";
            this.cbcurso.Size = new System.Drawing.Size(225, 21);
            this.cbcurso.TabIndex = 1;
            this.cbcurso.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(130, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "label2";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // cbgrupo
            // 
            this.cbgrupo.FormattingEnabled = true;
            this.cbgrupo.Location = new System.Drawing.Point(419, 41);
            this.cbgrupo.Name = "cbgrupo";
            this.cbgrupo.Size = new System.Drawing.Size(236, 25);
            this.cbgrupo.TabIndex = 4;
            this.cbgrupo.SelectedIndexChanged += new System.EventHandler(this.cbgrupo_SelectedIndexChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.cbgrupo);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.dateTimePicker1);
            this.groupBox1.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(52, 27);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(700, 128);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Asistencia";
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.White;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardar.Image")));
            this.btnGuardar.Location = new System.Drawing.Point(207, 556);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(64, 45);
            this.btnGuardar.TabIndex = 10;
            this.btnGuardar.Text = "    ";
            this.btnGuardar.UseVisualStyleBackColor = false;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker1.Location = new System.Drawing.Point(273, 79);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(264, 22);
            this.dateTimePicker1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(38, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "Curso:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(361, 44);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "Grupo:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(181, 84);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 17);
            this.label4.TabIndex = 3;
            this.label4.Text = "Fecha:";
            // 
            // Asistencia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(243)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(844, 642);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.cbcurso);
            this.Controls.Add(this.dgvAsitencia);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Asistencia";
            this.Text = "Asistencia";
            this.Load += new System.EventHandler(this.Asistencia_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAsitencia)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvAsitencia;
        private System.Windows.Forms.ComboBox cbcurso;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbgrupo;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdInscripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn NombreCompleto;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Asistio;
        private System.Windows.Forms.DataGridViewCheckBoxColumn NoAsistio;
        private System.Windows.Forms.DataGridViewCheckBoxColumn RepClase;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Covid;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ControlDeAsistencia
{
    public partial class MenuPrincipal : Form
    {
        public MenuPrincipal()
        {
            InitializeComponent();
        }

        //Método para abrir formulario dentro del Panel Contenedor
        public void AbrirFormInPanel(object FormHijo)
        {
            if (this.panelContenedor.Controls.Count > 0)
                this.panelContenedor.Controls.RemoveAt(0);
            Form fh = FormHijo as Form;
            fh.TopLevel = false;
            fh.Dock = DockStyle.Fill;
            this.panelContenedor.Controls.Add(fh);
            this.panelContenedor.Tag = fh;
            fh.Show();
            
        }


        private void ConfigServer_Click(object sender, EventArgs e)
        {
            //// Se crea una instancia del formulario que se desea abrir
            //ConfigServer configserver = new ConfigServer();
            //// Muestra el formulario
            //configserver.Show();

            AbrirFormInPanel(new ConfigServer());
            if (PanelMenu.Width == 173)
                PanelMenu.Width = 50;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            //Salir de Aplicación
            Application.Exit();
        }

        private void BtnMinimizar_Click(object sender, EventArgs e)
        {
            //Minimiza la aplicación
            this.WindowState = FormWindowState.Minimized;
        }
        public void RolDocente(bool Enabled)
        {
            Btnregistros.Enabled = Enabled;
            btnInscripcion.Enabled = Enabled;
            btnReportes.Enabled = Enabled;
        }
        public void RolRecepcion(bool Enabled)
        {
            btnAsistencia.Enabled = Enabled;
            btnReportes.Enabled = Enabled;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }
        private void BtnInscripciones_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new ModuloInscripciones());
            //if (PanelMenu.Width == 173)
            //    PanelMenu.Width = 50;
            panelConfig();
        }

        public void panelConfig() {
            if (PanelMenu.Width == 173)
                PanelMenu.Width = 50;
        }

        private void panelContenedor_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnInscripcion_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new InscripcionAlumno());
        }

        private void btnAsistencia_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new Asistencia());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Cierra el formulario actual
            this.Close();

            // Abre un nuevo formulario de inicio de sesión (reemplaza 'FormInicioSesion' con el nombre de tu formulario de inicio de sesión)
            Login formInicioSesion = new Login();
            formInicioSesion.Show();

        }
    }
}

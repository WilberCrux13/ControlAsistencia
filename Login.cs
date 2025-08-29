using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ControlDeAsistencia
{
    public partial class Login : Form
    {
        RetrievalDB r = new RetrievalDB();
        public static int IdUsuario { get; set; }
        public static string usuario { get; set; }
        public static string contraseña { get; set; }
        public Login()
        {
            InitializeComponent();
            //Ocultamos caracteres de la contraseña
            tbContrasenaIS.UseSystemPasswordChar = true;
            
        }

        private void pbContraEnable_Click(object sender, EventArgs e)
        {
            if (pbContraEnable.Visible == true)
            {
                pbContraDisable.Visible = true;
                pbContraEnable.Visible = false;
                tbContrasenaIS.UseSystemPasswordChar = true;
            }
        }

        private void btnIngresarIS_Click(object sender, EventArgs e)
        {
            int roleId = r.ValidateLogin(tbUsuarioIS.Text, tbContrasenaIS.Text);
            usuario= tbUsuarioIS.Text;
            contraseña=tbContrasenaIS.Text;

            // Lógica para mostrar/ocultar elementos según el rol del usuario
            if (roleId == 1) 
            {
                new MenuPrincipal().Show();
                this.Hide();                
            }
            else if (roleId == 2) 
            {
                MenuPrincipal menu = new MenuPrincipal();
                menu.Show();
                menu.RolDocente(false);
                this.Hide();
            }
            else if(roleId == 3)
            {
                MenuPrincipal menu = new MenuPrincipal();
                menu.Show();
                menu.RolRecepcion(false);
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o Clave no válidos... Intente de nuevo", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbUsuarioIS.Text = "";
                tbContrasenaIS.Text = "";
            }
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

        private void btnSalirIS_Click(object sender, EventArgs e)
        {
            //Salir de Aplicación
            Application.Exit();
        }

        private void pbContraDisable_Click(object sender, EventArgs e)
        {
            if (pbContraDisable.Visible == true)
            {
                pbContraDisable.Visible = false;
                pbContraEnable.Visible = true;
                tbContrasenaIS.UseSystemPasswordChar = false;
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
        public int ObtenerId()
        {
             r.ValidatId(usuario, contraseña);
            return Login.IdUsuario;
        }
    }
}

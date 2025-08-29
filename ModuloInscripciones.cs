using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ControlDeAsistencia;

namespace ControlDeAsistencia
{
    public partial class ModuloInscripciones : Form
    {
        MenuPrincipal menu = new MenuPrincipal();

        public ModuloInscripciones()
        {
            InitializeComponent();
        }

        private void ModuloInscripciones_Load(object sender, EventArgs e)
        {
            
            
        }

        public void button1_Click(object sender, EventArgs e)
        {
            if (this.ParentForm is MenuPrincipal menuPrincipal)
            {
                menuPrincipal.AbrirFormInPanel(new IngresoAlumnos());
            }
        }

        private void BtnInscripcionGrupos_Click(object sender, EventArgs e)
        {
            if (this.ParentForm is MenuPrincipal menuPrincipal)
            {
                menuPrincipal.AbrirFormInPanel(new Grupos());
            }
        }

        private void BtnInscripcionCursos_Click(object sender, EventArgs e)
        {
            if (this.ParentForm is MenuPrincipal menuPrincipal)
            {
                menuPrincipal.AbrirFormInPanel(new Cursos());
            }
        }

        private void BtnInscripcionDocentes_Click(object sender, EventArgs e)
        {
            if (this.ParentForm is MenuPrincipal menuPrincipal)
            {
                menuPrincipal.AbrirFormInPanel(new Docentes());
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (this.ParentForm is MenuPrincipal menuPrincipal)
            {
                menuPrincipal.AbrirFormInPanel(new Usuarios());
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (this.ParentForm is MenuPrincipal menuPrincipal)
            {
                menuPrincipal.AbrirFormInPanel(new Roles());
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (this.ParentForm is MenuPrincipal menuPrincipal)
            {
                menuPrincipal.AbrirFormInPanel(new Evaluaciones());
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (this.ParentForm is MenuPrincipal menuPrincipal)
            {
                menuPrincipal.AbrirFormInPanel(new TiposCurso());
            }
        }
    }
}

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
    public partial class Roles : Form
    {
        RetrievalDB r = new RetrievalDB();
        MenuPrincipal menu = new MenuPrincipal();
        InsertDB i = new InsertDB();
        UpdateDB u = new UpdateDB();
        public Roles()
        {
            InitializeComponent();
        }
        public void Limpiar()
        {
            txtId.Text = "";
            txtNombre.Text = "";
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (this.ParentForm is MenuPrincipal menuPrincipal)
            {
                menuPrincipal.AbrirFormInPanel(new ModuloInscripciones());
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            //Validacion de los campos para que no queden vacios
            if (txtNombre.Text == "")
            {
                errorProvider1.SetError(txtNombre, "¡Rellenar Campo!");
            }
            else
            {
                try
                {
                    //Insertamos los datos                
                    i.InsertRol(txtNombre.Text);
                    r.ShowRoles("Sp_Get_Roles", dgvRoles, IdRol, NombreRol);
                }
                catch (Exception ex)
                { MessageBox.Show(ex.ToString()); }
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "")
            {
                errorProvider1.SetError(txtNombre, "¡Rellenar Campo!");
            }
            else
            {
                try
                {
                    //Insertamos los datos                
                   u.UpdateRol(Convert.ToInt32(txtId.Text),txtNombre.Text);
                   r.ShowRoles("Sp_Get_Roles", dgvRoles, IdRol, NombreRol);
                }
                catch (Exception ex)
                { MessageBox.Show(ex.ToString()); }
            }
        }

        private void Roles_Load(object sender, EventArgs e)
        {
            r.ShowRoles("Sp_Get_Roles", dgvRoles, IdRol, NombreRol);
        }
        private void dgvRoles_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dgvRoles.Rows[e.RowIndex];
                txtId.Text = row.Cells["IdRol"].Value.ToString();
                txtNombre.Text = row.Cells["NombreRol"].Value.ToString();
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void dgvRoles_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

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
    public partial class Usuarios : Form
    {
        DeleteDB d = new DeleteDB();
        RetrievalDB r = new RetrievalDB();
        MenuPrincipal menu = new MenuPrincipal();
        InsertDB i = new InsertDB();
        UpdateDB u = new UpdateDB();
        public Usuarios()
        {
            InitializeComponent();
        }
        public void Limpiar()
        {
            txtId.Text = "";
            txtUsuario.Text = "";
            txtPass.Text = "";
            cbRol.SelectedIndex = -1;
            txtBuscar.Text = "";
            chActivo.Checked = false;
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

            if (txtUsuario.Text == "" || txtPass.Text == "")
            {
                errorProvider1.SetError(txtUsuario, "¡Rellenar Campo!");
                errorProvider1.SetError(txtPass, "¡Rellenar Campo!");
            }
            else
            {
                try
                {
                    //Insertamos los datos                
                    i.InsertUsuario(txtUsuario.Text, txtPass.Text,System.Convert.ToInt32(cbRol.SelectedValue.ToString()),true);
                    r.ShowUsuarios("Sp_Get_Usuarios", dgvUsuarios, IdUsuario, Usuario, Contraseña, IdRol, NombreRol, IsActive);
                    Limpiar();
                }
                catch (Exception ex)
                { MessageBox.Show(ex.ToString()); }
            }
        }

        private void Usuarios_Load(object sender, EventArgs e)
        {
            btnModificar.Enabled = false;
            btnEliminar.Enabled = false;
            chActivo.Enabled = false;
            r.ShowUsuarios("Sp_Get_Usuarios", dgvUsuarios, IdUsuario, Usuario, Contraseña, IdRol, NombreRol,IsActive);
            r.GetCbList("Sp_Get_Roles", cbRol, "NombreRol", "IdRol");
            Limpiar();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (txtBuscar.Text != "")
            {
                //Filtro de datos por nombre
                string data = txtBuscar.Text;
                r.ShowData("Sp_Get_Usuarios_Name", dgvUsuarios, data);
            }
            else if (txtBuscar.Text == "")
            {
                r.ShowUsuarios("Sp_Get_Usuarios", dgvUsuarios, IdUsuario, Usuario, Contraseña, IdRol, NombreRol, IsActive);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "" || txtPass.Text == "")
            {
                errorProvider1.SetError(txtUsuario, "¡Rellenar Campo!");
                errorProvider1.SetError(txtPass, "¡Rellenar Campo!");
            }
            else
            {
                try
                {
                    bool activo;
                    if (chActivo.Checked)
                    {
                        activo = true;
                    }
                    else
                    {
                        activo = false;
                    }
                    //Insertamos los datos                
                    u.Updateusuarios(Convert.ToInt32(txtId.Text), txtUsuario.Text, txtPass.Text, System.Convert.ToInt32(cbRol.SelectedValue.ToString()),activo);
                    r.ShowUsuarios("Sp_Get_Usuarios", dgvUsuarios, IdUsuario, Usuario, Contraseña, IdRol, NombreRol, IsActive);
                    Limpiar();
                    btnModificar.Enabled = false;
                    btnEliminar.Enabled = false;
                    btnGuardar.Enabled = true;
                    chActivo.Enabled = false;
                }
                catch (Exception ex)
                { MessageBox.Show(ex.ToString()); }
            }
        }

        private void dgvUsuarios_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnModificar.Enabled = true;
            btnEliminar.Enabled = true;
            btnGuardar.Enabled = false;
            chActivo.Enabled = true;
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dgvUsuarios.Rows[e.RowIndex];
                txtId.Text = row.Cells["IdUsuario"].Value.ToString();
                txtUsuario.Text = row.Cells["Usuario"].Value.ToString();
                txtPass.Text = row.Cells["Contraseña"].Value.ToString();
                cbRol.SelectedValue = row.Cells["IdRol"].Value.ToString();
                bool isActive = Convert.ToBoolean(row.Cells["IsActive"].Value);
                chActivo.Checked = isActive;
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
            btnModificar.Enabled = false;
            btnEliminar.Enabled = false;
            btnGuardar.Enabled = true;
            chActivo.Checked = false;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            d.DeleteUsuario(Convert.ToInt32(txtId.Text), txtUsuario.Text, txtPass.Text, System.Convert.ToInt32(cbRol.SelectedValue.ToString()), false);
            r.ShowUsuarios("Sp_Get_Usuarios", dgvUsuarios, IdUsuario, Usuario, Contraseña, IdRol, NombreRol, IsActive);
            Limpiar();
            btnModificar.Enabled = false;
            btnEliminar.Enabled = false;
            btnGuardar.Enabled = true;
            chActivo.Enabled = false;
        }
    }
}

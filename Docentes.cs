using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ControlDeAsistencia
{
    public partial class Docentes : Form
    {
        Validate v = new Validate();
        DeleteDB d =new DeleteDB();
        RetrievalDB r = new RetrievalDB();
        MenuPrincipal menu = new MenuPrincipal();
        InsertDB i = new InsertDB();
        UpdateDB u = new UpdateDB();
        public int tipoDocumento;
        public Docentes()
        {
            InitializeComponent();
        }

        public void Limpiar()
        {
            txtApellidos.Text = "";
            txtBuscarN.Text = "";
            txtBuscarDoc.Text = "";
            txtcorreo.Text = "";
            TxtBuscarApe.Text = "";
            txtIdDocente.Text = "";
            txtTelefono.Text = "";
            TxtNombres.Text = "";
            txtNumeroDoc.Text = "";
            cbTipoDoc.SelectedIndex = -1;
            cbUsuario.SelectedIndex = -1;
            chIsActive.Checked = false;
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void txtBuscarN_TextChanged(object sender, EventArgs e)
        {
            if (txtBuscarN.Text != "")
            {
                //Filtro de datos por nombre
                string data = txtBuscarN.Text;
                r.ShowData("Sp_GetDocente_Name", dgvDocentes, data);
                //Deshabilitamos los demás textBox
                txtBuscarDoc.Enabled = false;
                TxtBuscarApe.Enabled = false;
            }
            else if (txtBuscarN.Text == "")
            {
                ;
                //Habilitamos textBox
                txtBuscarDoc.Enabled = true;
                TxtBuscarApe.Enabled = true;
                //Mostramos los top 10
                r.ShowDocentesTop10("Sp_GetDocente_info", dgvDocentes, IdDocente, Nombres, Apellidos, Correo, Telefono, IdUsuario, Usuario, IdTipoDoc, TipoDoc, NumeroDoc, IsActive);
            }
        }

        private void dgvDocentes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void TxtBuscarApe_TextChanged(object sender, EventArgs e)
        {
            if (TxtBuscarApe.Text != "")
            {
                //Filtro de datos por Apellido
                string data = TxtBuscarApe.Text;
                r.ShowData("Sp_GetDocente_Lastname", dgvDocentes, data);
                //Deshabilitamos los demás textBox
                txtBuscarDoc.Enabled = false;
                txtBuscarN.Enabled = false;
            }
            else if (TxtBuscarApe.Text == "")
            {
                ;
                //Habilitamos textBox
                txtBuscarDoc.Enabled = true;
                txtBuscarN.Enabled = true;
                //Mostramos los top 10
                r.ShowDocentesTop10("Sp_GetDocente_info", dgvDocentes, IdDocente, Nombres, Apellidos, Correo, Telefono, IdUsuario, Usuario, IdTipoDoc, TipoDoc, NumeroDoc, IsActive);
            }
        }

        private void txtBuscarDoc_TextChanged(object sender, EventArgs e)
        {
            if (txtBuscarDoc.Text != "")
            {
                //Filtro de datos por NumeroDoc
                string data = txtBuscarDoc.Text;
                r.ShowData("Sp_GetDocente_ByNumDoc", dgvDocentes, data);
                //Deshabilitamos los demás textBox
                TxtBuscarApe.Enabled = false;
                txtBuscarN.Enabled = false;
            }
            else if (txtBuscarDoc.Text == "")
            {
                ;
                //Habilitamos textBox
                TxtBuscarApe.Enabled = true;
                txtBuscarN.Enabled = true;
                //Mostramos los top 10
                r.ShowDocentesTop10("Sp_GetDocente_info", dgvDocentes, IdDocente, Nombres, Apellidos, Correo, Telefono, IdUsuario, Usuario, IdTipoDoc, TipoDoc, NumeroDoc, IsActive);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            //Validacion de los campos para que no queden vacios

            if (TxtNombres.Text == "" || txtApellidos.Text == "" || txtNumeroDoc.Text == "" || txtTelefono.Text == "" || cbTipoDoc.Text == "")
            {
                errorProvider1.SetError(TxtNombres, "¡Rellenar Campo!");
                errorProvider1.SetError(txtApellidos, "¡Rellenar Campo!");
                errorProvider1.SetError(txtNumeroDoc, "¡Rellenar Campo!");
                errorProvider1.SetError(txtTelefono, "¡Rellenar Campo!");
                errorProvider1.SetError(cbTipoDoc, "¡Rellenar Campo!");
            }
            else
            {
                try
                {
                    //Insertamos los datos                
                    i.InsertDocentes(TxtNombres.Text, txtApellidos.Text, txtcorreo.Text, txtTelefono.Text, System.Convert.ToInt32(cbUsuario.SelectedValue.ToString()), System.Convert.ToInt32(cbTipoDoc.SelectedValue.ToString()), txtNumeroDoc.Text,true);
                    r.ShowDocentesTop10("Sp_GetDocente_info", dgvDocentes, IdDocente, Nombres, Apellidos, Correo, Telefono, IdUsuario, Usuario, IdTipoDoc, TipoDoc, NumeroDoc, IsActive);
                    Limpiar();
                }
                catch (Exception ex)
                { MessageBox.Show(ex.ToString()); }
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            //Validacion de los campos para que no queden vacios

            if (TxtNombres.Text == "" || txtApellidos.Text == "" || txtNumeroDoc.Text == "" || txtTelefono.Text == "" || cbTipoDoc.Text == "")
            {
                errorProvider1.SetError(TxtNombres, "¡Rellenar Campo!");
                errorProvider1.SetError(txtApellidos, "¡Rellenar Campo!");
                errorProvider1.SetError(txtNumeroDoc, "¡Rellenar Campo!");
                errorProvider1.SetError(txtTelefono, "¡Rellenar Campo!");
                errorProvider1.SetError(cbTipoDoc, "¡Rellenar Campo!");
            }
            else
            {
                try
                {
                    bool activo;
                    if (chIsActive.Checked)
                    {
                        activo = true;
                    }
                    else
                    {
                        activo = false;
                    }
                    //Insertamos los datos                
                   u.UpdateDocentes(Convert.ToInt32(txtIdDocente.Text),TxtNombres.Text, txtApellidos.Text, txtcorreo.Text, txtTelefono.Text, System.Convert.ToInt32(cbUsuario.SelectedValue.ToString()), System.Convert.ToInt32(cbTipoDoc.SelectedValue.ToString()), txtNumeroDoc.Text, activo);
                    r.ShowDocentesTop10("Sp_GetDocente_info", dgvDocentes, IdDocente, Nombres, Apellidos, Correo, Telefono, IdUsuario, Usuario, IdTipoDoc, TipoDoc, NumeroDoc, IsActive);
                    Limpiar();
                    btnModificar.Enabled = false;
                    btnEliminar.Enabled = false;
                    btnGuardar.Enabled = true;
                    chIsActive.Enabled = false;
                }
                catch (Exception ex)
                { MessageBox.Show(ex.ToString()); }
            }
        }

        private void dgvDocentes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnModificar.Enabled = true;
            btnEliminar.Enabled = true;
            btnGuardar.Enabled = false;
            chIsActive.Enabled = true;

            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dgvDocentes.Rows[e.RowIndex];
                txtIdDocente.Text = row.Cells["IdDocente"].Value.ToString();
                TxtNombres.Text = row.Cells["Nombres"].Value.ToString();
                txtApellidos.Text = row.Cells["Apellidos"].Value.ToString();
                txtcorreo.Text = row.Cells["Correo"].Value.ToString();
                txtTelefono.Text = row.Cells["Telefono"].Value.ToString();
                cbUsuario.SelectedValue = row.Cells["IdUsuario"].Value.ToString();
                cbTipoDoc.SelectedValue = row.Cells["IdTipoDoc"].Value.ToString();
                txtNumeroDoc.Text = row.Cells["NumeroDoc"].Value.ToString();
                bool isActive = Convert.ToBoolean(row.Cells["IsActive"].Value);
                chIsActive.Checked = isActive;
            }
        }

        private void Docentes_Load(object sender, EventArgs e)
        {
            btnModificar.Enabled = false;
            btnEliminar.Enabled = false;
            r.ShowDocentesTop10("Sp_GetDocente_info", dgvDocentes, IdDocente, Nombres, Apellidos, Correo, Telefono, IdUsuario, Usuario, IdTipoDoc, TipoDoc, NumeroDoc, IsActive);
            r.GetCbList("Sp_Get_TipoDoc_data", cbTipoDoc, "Documento", "Id_doc"); 
            r.GetCbList("Sp_ListUsuario", cbUsuario, "Usuario", "IdUsuario");
            chIsActive.Enabled = false;
            Limpiar();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (this.ParentForm is MenuPrincipal menuPrincipal)
            {
                menuPrincipal.AbrirFormInPanel(new ModuloInscripciones());
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
            btnModificar.Enabled = false;
            btnEliminar.Enabled = false;
            btnGuardar.Enabled = true;
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            d.DeleteDocente(Convert.ToInt32(txtIdDocente.Text), TxtNombres.Text, txtApellidos.Text, txtcorreo.Text, txtTelefono.Text, System.Convert.ToInt32(cbUsuario.SelectedValue.ToString()), System.Convert.ToInt32(cbTipoDoc.SelectedValue.ToString()), txtNumeroDoc.Text, false);
            r.ShowDocentesTop10("Sp_GetDocente_info", dgvDocentes, IdDocente, Nombres, Apellidos, Correo, Telefono, IdUsuario, Usuario, IdTipoDoc, TipoDoc, NumeroDoc, IsActive);
            Limpiar();
            btnModificar.Enabled = false;
            btnEliminar.Enabled = false;
            btnGuardar.Enabled = true;
            chIsActive.Enabled = false;
        }

        private void txtcorreo_Leave(object sender, EventArgs e)
        {
            if (txtcorreo.Text != "" && !v.ValidateEmail(txtcorreo.Text))
            {
                MessageBox.Show("Correo electrónico no válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtcorreo.Focus();
            }
        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            v.ValidateNumbers(e);
            // Formatear el número telefónico con guion después de los primeros 4 dígitos
            if (char.IsDigit(e.KeyChar) && txtTelefono.Text.Length < 8)
            {
                if (txtTelefono.Text.Length == 4)
                {
                    txtTelefono.Text += "-";
                    txtTelefono.SelectionStart = txtTelefono.Text.Length;  // Mover el cursor al final
                }
            }
            else if (e.KeyChar == (char)Keys.Back && txtTelefono.Text.Length == 5)
            {
                txtTelefono.SelectionStart = txtTelefono.Text.Length;  // Mover el cursor al final
            }

            // Evitar que se ingresen más de 8 dígitos
            if (txtTelefono.Text.Replace("-", "").Length >= 8 && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void txtTelefono_Leave(object sender, EventArgs e)
        {
            if (txtTelefono.Text != "" && txtTelefono.Text.Length < 9)
            {
                v.CantidadDigitos(txtTelefono);
                txtTelefono.Focus();
            }
        }

        private void txtNumeroDoc_Leave(object sender, EventArgs e)
        {
            if (txtNumeroDoc.Text != "" && txtNumeroDoc.Text.Length < 9)
            {
                v.CantidadNumDoc(txtNumeroDoc);
                txtNumeroDoc.Focus();
            }
        }

        private void txtNumeroDoc_KeyPress(object sender, KeyPressEventArgs e)
        {
            tipoDocumento = cbTipoDoc.SelectedIndex;
            if (tipoDocumento == 0)
            {
                v.ValidateNumbers(e);
                if (char.IsDigit(e.KeyChar) && txtNumeroDoc.Text.Length < 9)
                {
                    if (txtNumeroDoc.Text.Length == 8)
                    {
                        txtNumeroDoc.Text += "-";
                        txtNumeroDoc.SelectionStart = txtNumeroDoc.Text.Length;  // Mover el cursor al final
                    }
                }
                // Evitar que se ingresen más de 9 dígitos
                if (txtNumeroDoc.Text.Replace("-", "").Length >= 9 && e.KeyChar != (char)Keys.Back)
                {
                    e.Handled = true;
                }
            }
            else if (tipoDocumento == 1)
            {
                txtNumeroDoc.Text = txtNumeroDoc.Text.ToUpper();
                txtNumeroDoc.SelectionStart = txtNumeroDoc.Text.Length;  // Mover el cursor al final
                // Evitar que se ingresen más de 9 dígitos
                if (txtNumeroDoc.Text.Replace("-", "").Length >= 9 && e.KeyChar != (char)Keys.Back)
                {
                    e.Handled = true;
                }
            }
        }
    }
}

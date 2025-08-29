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
    public partial class TiposCurso : Form
    {
        DeleteDB d = new DeleteDB();
        RetrievalDB r = new RetrievalDB();
        MenuPrincipal menu = new MenuPrincipal();
        InsertDB i = new InsertDB();
        UpdateDB u = new UpdateDB();
        public TiposCurso()
        {
            InitializeComponent();
        }
        public void Limpiar()
        {
            txtId.Text = "";
            txtTipoCurso.Text = "";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtTipoCurso.Text == "")
            {
                errorProvider1.SetError(txtTipoCurso, "¡Rellenar Campo!");
            }
            else
            {
                try
                {
                    i.InsertTipoCurso(txtTipoCurso.Text);
                    r.ShowTiposCurso("Sp_Get_TipoCurso", dgvTiposC, IdTipoCurso, NombreTipo);
                    Limpiar();

                }
                catch (Exception ex)
                { MessageBox.Show(ex.ToString()); }
            }
           
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (txtTipoCurso.Text == "")
            {
                errorProvider1.SetError(txtTipoCurso, "¡Rellenar Campo!");
            }
            else
            {
                try
                {
                    u.UpdateTipoCurso(Convert.ToInt32(txtId.Text), txtTipoCurso.Text);
                    r.ShowTiposCurso("Sp_Get_TipoCurso", dgvTiposC, IdTipoCurso, NombreTipo);
                    Limpiar();
                    btnEliminar.Enabled = false;
                    btnModificar.Enabled = false;

                }
                catch (Exception ex)
                { MessageBox.Show(ex.ToString()); }
            }
           
        }       

        private void dgvRoles_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dgvTiposC.Rows[e.RowIndex];
                txtId.Text = row.Cells["IdTipoCurso"].Value.ToString();
                txtTipoCurso.Text = row.Cells["NombreTipo"].Value.ToString();
                btnGuardar.Enabled = false;
                btnEliminar.Enabled = true;
                btnModificar.Enabled = true;
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
            btnGuardar.Enabled = true;
            btnEliminar.Enabled = false;
            btnModificar.Enabled = false;
        }

        private void TiposCurso_Load(object sender, EventArgs e)
        {
            r.ShowTiposCurso("Sp_Get_TipoCurso", dgvTiposC, IdTipoCurso, NombreTipo);
            btnEliminar.Enabled = false;
            btnModificar.Enabled = false;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (this.ParentForm is MenuPrincipal menuPrincipal)
            {
                menuPrincipal.AbrirFormInPanel(new ModuloInscripciones());
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            d.DeleteData("SP_deleteTipoCursos", Convert.ToInt32(txtId.Text));
            r.ShowTiposCurso("Sp_Get_TipoCurso", dgvTiposC, IdTipoCurso, NombreTipo);
            Limpiar();
            btnEliminar.Enabled = false;
            btnModificar.Enabled = false;
            btnGuardar.Enabled=true;
        }
    }
}

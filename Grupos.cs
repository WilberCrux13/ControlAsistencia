using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace ControlDeAsistencia
{
    public partial class Grupos : Form
    {
        DeleteDB d =new DeleteDB();
        RetrievalDB r = new RetrievalDB();
        MenuPrincipal menu = new MenuPrincipal();
        InsertDB i = new InsertDB();
        UpdateDB u = new UpdateDB();
        public Grupos()
        {
            InitializeComponent();
        }
        public void Limpiar()
        {
            txtGrupos.Text = "";
            txtIdG.Text = "";
            txtBusquedaG.Text = "";
            cbTurno.SelectedIndex = -1;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtGrupos.Text == "")
            {
                errorProvider1.SetError(txtGrupos, "¡Rellenar Campo!");
            }
            else
            {
                try
                {
                    i.InsertGrupos(txtGrupos.Text,cbTurno.Text);
                    r.GetGruposData(dgvGrupos, IdGrupo, NombreGrupo,Turno);

                }
                catch (Exception ex)
                { MessageBox.Show(ex.ToString()); }
            }
            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (txtGrupos.Text == "")
            {
                errorProvider1.SetError(txtGrupos, "¡Rellenar Campo!");
            }
            else
            {
                try
                {
                    u.Updategrupos(Convert.ToInt32(txtIdG.Text),txtGrupos.Text,cbTurno.Text);
                    r.GetGruposData(dgvGrupos, IdGrupo, NombreGrupo,Turno);
                    btnGuardar.Enabled = true;
                    btnEliminar.Enabled = false;
                    btnModificar.Enabled = false;
                    Limpiar();

                }
                catch (Exception ex)
                { MessageBox.Show(ex.ToString()); }
            }
        }

        private void txtBusquedaG_TextChanged(object sender, EventArgs e)
        {
            if (txtBusquedaG.Text != "")
            {
                r.GetGruposData(dgvGrupos,IdGrupo,NombreGrupo,Turno, txtBusquedaG.Text);
            }
            else
            {
                r.GetGruposData(dgvGrupos, IdGrupo, NombreGrupo,Turno);
            }
        }

        private void Grupos_Load(object sender, EventArgs e)
        {
            r.GetGruposData(dgvGrupos, IdGrupo, NombreGrupo,Turno);
            btnEliminar.Enabled = false;
            btnModificar.Enabled = false;
        }

        private void dgvGrupos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnGuardar.Enabled = false;
            btnEliminar.Enabled = true;
            btnModificar.Enabled = true;
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dgvGrupos.Rows[e.RowIndex];
                txtIdG.Text = row.Cells["IdGrupo"].Value.ToString();
                txtGrupos.Text = row.Cells["NombreGrupo"].Value.ToString();
                cbTurno.Text= row.Cells["Turno"].Value.ToString();
                btnGuardar.Enabled = false;
            }
        }

        private void dgvGrupos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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
            btnGuardar.Enabled = true;
            btnEliminar.Enabled = false;
            btnModificar.Enabled = false;
        }

        private void txtGrupos_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtGrupos.Text = txtGrupos.Text.ToUpper();
            txtGrupos.SelectionStart = txtGrupos.Text.Length;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show("¿Esta seguro de eliminar este Grupo?. Todas las inscripciones realizadas en este grupo se eliminaran", "Pregunta", MessageBoxButtons.YesNo);

            if (resultado == DialogResult.Yes)
            {
                d.DeleteData("SP_deleteGrupos", Convert.ToInt32(txtIdG.Text));
                r.GetGruposData(dgvGrupos, IdGrupo, NombreGrupo, Turno);
                btnModificar.Enabled = false;
                btnGuardar.Enabled = true;
                btnEliminar.Enabled = false;
                Limpiar();
            }
            else
            {

            }
           
        }
    }
}

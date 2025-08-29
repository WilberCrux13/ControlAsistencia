using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ControlDeAsistencia
{
    public partial class Evaluaciones : Form
    {

        RetrievalDB r = new RetrievalDB();
        MenuPrincipal menu = new MenuPrincipal();
        InsertDB i = new InsertDB();
        UpdateDB u = new UpdateDB();
        public Evaluaciones()
        {
            InitializeComponent();
        }
        public void Limpiar()
        {
            txtBuscarE.Text = "";
            txtIdNombreE.Text = "";
            txtNombreEva.Text = "";
            txtporcentaje.Text = "";
            cbCurso.SelectedIndex = -1;
            cbTipoE.SelectedIndex = -1;
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (this.ParentForm is MenuPrincipal menuPrincipal)
            {
                menuPrincipal.AbrirFormInPanel(new ModuloInscripciones());
            }
        }

        private void txtporcentaje_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void Evaluaciones_Load(object sender, EventArgs e)
        {
            r.GetCbList("Sp_GetCatalogo_data", cbCurso, "NombreCurso", "IdCatalogo");
            r.GetRegistroEvaData(dgvEvaluacion, IdRegistroEva, NombreEvaluacion, PorcentajeEvaluacion, IdCatalogo, NombreCurso,TipoEvaluacion);
            Limpiar();
            //decimal porcentaje=0.0m;
            //txtporcentaje.Text = Convert.ToString(porcentaje);
        }

        private void dgvEvaluacion_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dgvEvaluacion.Rows[e.RowIndex];
                cbCurso.SelectedValue = row.Cells["IdCatalogo"].Value.ToString();
                txtIdNombreE.Text = row.Cells["IdRegistroEva"].Value.ToString();
                txtNombreEva.Text = row.Cells["NombreEvaluacion"].Value.ToString();
                txtporcentaje.Text = row.Cells["PorcentajeEvaluacion"].Value.ToString();
                cbTipoE.Text = row.Cells["TipoEvaluacion"].Value.ToString();
                btnGuardar.Enabled = false;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombreEva.Text == "" || txtporcentaje.Text == "" || cbCurso.SelectedIndex == -1)
            {
                errorProvider1.SetError(txtNombreEva, "¡Rellenar Campo!");
                errorProvider1.SetError(txtporcentaje, "¡Rellenar Campo!");
                errorProvider1.SetError(cbCurso, "¡Rellenar Campo!");
            }
            else
            {
                try
                {
                    int porcentaje = Convert.ToInt32(txtporcentaje.Text);
                    i.InsertRegistroEvaluacion(txtNombreEva.Text, porcentaje, Convert.ToInt32(cbCurso.SelectedValue),cbTipoE.Text);
                    r.GetRegistroEvaData(dgvEvaluacion, IdRegistroEva, NombreEvaluacion, PorcentajeEvaluacion, IdCatalogo, NombreCurso, TipoEvaluacion);
                    Limpiar();
                }
                catch (Exception ex)
                { MessageBox.Show(ex.ToString()); }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
            btnGuardar.Enabled = true;
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (txtNombreEva.Text == "" || txtporcentaje.Text == "" || cbCurso.SelectedIndex == -1)
            {
                errorProvider1.SetError(txtNombreEva, "¡Rellenar Campo!");
                errorProvider1.SetError(txtporcentaje, "¡Rellenar Campo!");
                errorProvider1.SetError(cbCurso, "¡Rellenar Campo!");
            }
            else
            {
                try
                {
                    int porcentaje=Convert.ToInt32(txtporcentaje.Text);
                    u.UpdateRegistroEvaluacion(Convert.ToInt32(txtIdNombreE.Text), txtNombreEva.Text, porcentaje, Convert.ToInt32(cbCurso.SelectedValue),cbTipoE.Text);
                    r.GetRegistroEvaData(dgvEvaluacion, IdRegistroEva, NombreEvaluacion, PorcentajeEvaluacion, IdCatalogo, NombreCurso, TipoEvaluacion);
                    btnGuardar.Enabled = true;
                    Limpiar();
                }
                catch (Exception ex)
                { MessageBox.Show(ex.ToString()); }
            }
        }

        private void txtBuscarE_TextChanged(object sender, EventArgs e)
        {
            if (txtBuscarE.Text != "")
            {
                r.GetRegistroEvaData(dgvEvaluacion, IdRegistroEva, NombreEvaluacion, PorcentajeEvaluacion, IdCatalogo, NombreCurso, TipoEvaluacion, txtBuscarE.Text); 
            }
            else
            {
                r.GetRegistroEvaData(dgvEvaluacion, IdRegistroEva, NombreEvaluacion, PorcentajeEvaluacion, IdCatalogo, NombreCurso, TipoEvaluacion);
            }
        }
    }
}

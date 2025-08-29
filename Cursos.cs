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
    public partial class Cursos : Form
    {
        DeleteDB d=new DeleteDB();
        RetrievalDB r = new RetrievalDB();
        MenuPrincipal menu = new MenuPrincipal();
        InsertDB i = new InsertDB();
        UpdateDB u = new UpdateDB();
        public Cursos()
        {
            InitializeComponent();
        }
        public void Limpiar()
        {
            txtBusquedaC.Text = "";
            txtCosto.Text = "";
            txtIdC.Text = "";
            txtNombreCurso.Text = "";
            btnGuardar.Enabled = Enabled;
            cbDocente.SelectedIndex = -1;
            cbTipoCurso.SelectedIndex = -1;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombreCurso.Text == "" || txtCosto.Text=="")
            {
                errorProvider1.SetError(txtNombreCurso, "¡Rellenar Campo!");
            }
            else
            {
                try
                {
                    i.InsertCatalogo(txtNombreCurso.Text,double.Parse(txtCosto.Text),dtInicio.Value,dtFin.Value, System.Convert.ToInt32(cbTipoCurso.SelectedValue.ToString()), System.Convert.ToInt32(cbDocente.SelectedValue.ToString()));
                    r.GetCatalogoData(dgvCursos, IdCurso,NombreCurso,CostoCurso,FechaInicio,FechaFin,IdTipoCurso,NombreTipo,IdDocente,Nombres);
                    Limpiar();

                }
                catch (Exception ex)
                { MessageBox.Show(ex.ToString()); }
            }

        }

        private void Cursos_Load(object sender, EventArgs e)
        {
            r.GetCatalogoData(dgvCursos, IdCurso, NombreCurso, CostoCurso, FechaInicio, FechaFin, IdTipoCurso, NombreTipo, IdDocente, Nombres);
            r.GetCbList("Sp_GetDocente_info", cbDocente, "Nombres", "IdDocente");
            r.GetCbList("Sp_Get_TipoCurso", cbTipoCurso, "NombreTipo", "IdTipoCurso");
            btnEliminar.Enabled = false;
            btnModificar.Enabled = false;
            Limpiar();
            
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (txtNombreCurso.Text == "" || txtCosto.Text == "")
            {
                errorProvider1.SetError(txtNombreCurso, "¡Rellenar Campo!");
            }
            else
            {
                try
                {
                    u.UpdateCatalogo(Convert.ToInt32(txtIdC.Text),txtNombreCurso.Text,double.Parse(txtCosto.Text),dtInicio.Value,dtFin.Value, System.Convert.ToInt32(cbTipoCurso.SelectedValue.ToString()), System.Convert.ToInt32(cbDocente.SelectedValue.ToString()));
                    r.GetCatalogoData(dgvCursos, IdCurso, NombreCurso, CostoCurso, FechaInicio, FechaFin, IdTipoCurso, NombreTipo, IdDocente, Nombres);
                    btnModificar.Enabled = false;
                    btnGuardar.Enabled = true;
                    btnEliminar.Enabled = false;
                    Limpiar();

                }
                catch (Exception ex)
                { MessageBox.Show(ex.ToString()); }
            }
        }

        private void dgvCursos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            try
            {
                btnEliminar.Enabled = true;
                btnGuardar.Enabled =false;
                btnModificar.Enabled =true;

                if (e.RowIndex != -1)
                {
                    DataGridViewRow row = dgvCursos.Rows[e.RowIndex];
                    txtIdC.Text = row.Cells["IdCurso"].Value.ToString();
                    txtNombreCurso.Text = row.Cells["NombreCurso"].Value.ToString();
                    txtCosto.Text = row.Cells["CostoCurso"].Value.ToString();

                    // Validar y asignar valor al ComboBox de TipoCurso
                    if (row.Cells["IdTipoCurso"].Value != null && !string.IsNullOrEmpty(row.Cells["IdTipoCurso"].Value.ToString()))
                    {
                        cbTipoCurso.SelectedValue = row.Cells["IdTipoCurso"].Value.ToString();
                    }
                    else
                    {
                        cbTipoCurso.SelectedIndex = 0; // o realizar la acción adecuada si es nulo o cadena vacía
                    }

                    // Validar y asignar valor al ComboBox de Docente
                    if (row.Cells["IdDocente"].Value != null && !string.IsNullOrEmpty(row.Cells["IdDocente"].Value.ToString()))
                    {
                        cbDocente.SelectedValue = row.Cells["IdDocente"].Value.ToString();
                    }
                    else
                    {
                        cbDocente.SelectedIndex = 0; // o realizar la acción adecuada si es nulo o cadena vacía
                    }
                    string fechaInicioString = row.Cells["FechaInicio"].Value.ToString();

                    DateTime fechaInicio;
                    // Intentar convertir la cadena a un objeto DateTime
                    if (DateTime.TryParse(fechaInicioString, out fechaInicio))
                    {
                        dtInicio.Value = fechaInicio; // Asignar la fecha al DateTimePicker
                    }
                    else
                    {
                        throw new Exception("Error no controlado");
                    }

                    string fechafinstring = row.Cells["FechaFin"].Value.ToString();

                    DateTime fechaFin;
                    // Intentar convertir la cadena a un objeto DateTime
                    if (DateTime.TryParse(fechafinstring, out fechaFin))
                    {
                        dtFin.Value = fechaFin; // Asignar la fecha al DateTimePicker
                    }
                    else
                    {
                        throw new Exception("Error no controlado");
                    }

                    btnGuardar.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Se ha producido un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
            btnGuardar.Enabled=true;
            btnEliminar.Enabled=false;  
        }

        private void dgvCursos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtBusquedaC_TextChanged(object sender, EventArgs e)
        {
            if (txtBusquedaC.Text != "")
            {
                r.GetCatalogoData(dgvCursos, IdCurso, NombreCurso, CostoCurso, FechaInicio, FechaFin, IdTipoCurso, NombreTipo, IdDocente, Nombres,txtBusquedaC.Text);
            }
            else
            {
                r.GetCatalogoData(dgvCursos, IdCurso, NombreCurso, CostoCurso, FechaInicio, FechaFin, IdTipoCurso, NombreTipo, IdDocente, Nombres);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show("¿Esta seguro de eliminar este curso?. Todas las inscripciones que contengan realizadas en este curso se eliminaran", "Pregunta", MessageBoxButtons.YesNo);

            if (resultado == DialogResult.Yes)
            {
                d.DeleteData("SP_deleteCatalogoC", Convert.ToInt32(txtIdC.Text));
                r.GetCatalogoData(dgvCursos, IdCurso, NombreCurso, CostoCurso, FechaInicio, FechaFin, IdTipoCurso, NombreTipo, IdDocente, Nombres);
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

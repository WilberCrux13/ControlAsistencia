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
    public partial class InscripcionAlumno : Form
    {
        DeleteDB d = new DeleteDB();
        RetrievalDB r = new RetrievalDB();
        MenuPrincipal menu = new MenuPrincipal();
        InsertDB i = new InsertDB();
        UpdateDB u = new UpdateDB();
        private int tipoIngreso;
        public InscripcionAlumno()
        {
            InitializeComponent();
        }

        public void Limpiar()
        {
            CbNombreAlumno.SelectedIndex = -1;
            txtnunDoc.Text = "";
            txtDocente.Text = "";
            txtTipoCurso.Text = "";
            txtIdInscripcion.Text = "";
            cbEstado.SelectedIndex = -1;
            CbCursos.SelectedIndex = -1;
            CbGrupos.SelectedIndex = -1;
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void txtDocente_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void InscripcionAlumno_Load(object sender, EventArgs e)
        {
            panelBuscar.Visible = false;
            btnEliminar.Enabled = false;
            btnModificar.Enabled = false;
            r.GetCbList("Sp_GetCatalogo_data", CbCursos, "NombreCurso", "IdCatalogo");
            r.GetCbList("Sp_Getgrupos_Turnos", CbGrupos, "nombre", "IdGrupo");

            Limpiar();
            //panel1.Visible = false;
        }

        private void CbNombreAlumno_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CbNombreAlumno.SelectedValue != null && int.TryParse(CbNombreAlumno.SelectedValue.ToString(), out int idAlum))
            {
                txtnunDoc.Text = r.GetDocumento(idAlum);
            }
            else
            {
                // throw new Exception("Error no controlado");
            }
        }

        private void CbCursos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CbCursos.SelectedValue != null && int.TryParse(CbCursos.SelectedValue.ToString(), out int idcatalogo))
            {
                var fechas = r.GetData_Bycursos(idcatalogo, txtTipoCurso, txtDocente);
                dtFechaInicio.Value = fechas.Item1; // Asignar la primera fecha obtenida
                dtFechaFin.Value = fechas.Item2;
            }
            else
            {
                // throw new Exception("Error no controlado");
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cbEstado.SelectedIndex == -1 || CbNombreAlumno.SelectedIndex == -1 || CbCursos.SelectedIndex == -1 || CbGrupos.SelectedIndex == -1)
            {
                errorProvider1.SetError(cbEstado, "¡Rellenar Campo!");
                errorProvider1.SetError(CbNombreAlumno, "¡Rellenar Campo!");
                errorProvider1.SetError(CbCursos, "¡Rellenar Campo!");
                errorProvider1.SetError(CbGrupos, "¡Rellenar Campo!");
                return;
            }
            else
            {
                try
                {
                    //Insertamos los datos       
                    i.InsertInscripcion(cbEstado.Text, HoraInicio.Value, HoraFin.Value, System.Convert.ToInt32(CbNombreAlumno.SelectedValue.ToString()), System.Convert.ToInt32(CbGrupos.SelectedValue.ToString()), System.Convert.ToInt32(CbCursos.SelectedValue.ToString()));
                    Limpiar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }

        private void cbEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            tipoIngreso = cbEstado.SelectedIndex;
            if (tipoIngreso == 0)
            {
                r.GetCbList("Sp_Get_NombreInscripcion", CbNombreAlumno, "Nombres", "IdAlumno");
            }
            else if (tipoIngreso == 1)
            {
                r.GetCbList("Sp_Get_NombreByEstado", CbNombreAlumno, "Nombres", "IdAlumno");
            }
        }

        private void CbGrupos_SelectedIndexChanged(object sender, EventArgs e)
        {
            string textoSeleccionado = CbGrupos.Text;

            if (textoSeleccionado.Contains("AM"))
            {
                HoraInicio.MinDate = DateTime.Today.AddHours(6);
                HoraInicio.MaxDate = DateTime.Today.AddHours(12);
                HoraFin.MinDate = DateTime.Today.AddHours(6);
                HoraFin.MaxDate = DateTime.Today.AddHours(12);
            }
            else if (textoSeleccionado.Contains("PM"))
            {
                HoraInicio.MinDate = DateTime.Today.AddHours(12);
                HoraInicio.MaxDate = DateTime.Today.AddHours(20);
                HoraFin.MinDate = DateTime.Today.AddHours(12);
                HoraFin.MaxDate = DateTime.Today.AddHours(20);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            u.UpdateInscripcion(Convert.ToInt32(txtIdInscripcion.Text),cbEstado.Text, HoraInicio.Value, HoraFin.Value, System.Convert.ToInt32(CbNombreAlumno.SelectedValue.ToString()), System.Convert.ToInt32(CbGrupos.SelectedValue.ToString()), System.Convert.ToInt32(CbCursos.SelectedValue.ToString()));
            Limpiar();
            btnModificar.Enabled = false;
            btnEliminar.Enabled = false;
            btnGuardar.Enabled = true;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
            btnModificar.Enabled = false;
            btnEliminar.Enabled = false;
            btnGuardar.Enabled = true;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            d.DeleteData("SP_deleteInscripcion", Convert.ToInt32(txtIdInscripcion.Text));
            Limpiar();
            btnModificar.Enabled = false;
            btnEliminar.Enabled = false;
            btnGuardar.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //panel1.Visible = true;
        }

        private void lblIdIns_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            panelBuscar.Visible = true;
        }

        private void panelBuscar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string data = cbEstado.Text;
            r.ShowData("Sp_GetInscripcion_byEstado", dgvInscripcion, data);
        }
    }
}

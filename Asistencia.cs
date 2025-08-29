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
    public partial class Asistencia : Form
    {
        Login l = new Login();
        DeleteDB d = new DeleteDB();
        RetrievalDB r = new RetrievalDB();
        MenuPrincipal menu = new MenuPrincipal();
        InsertDB i = new InsertDB();
        UpdateDB u = new UpdateDB();
        public Asistencia()
        {
            InitializeComponent();
        }
       

        private void Asistencia_Load(object sender, EventArgs e)
        {
            int IdUsuario = l.ObtenerId();
           // label2.Text=idusuario.ToString();
            r.GetListCursoByUsuario(cbcurso, IdUsuario);
            r.GetListGrupoByUsuario(cbgrupo, IdUsuario);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //r.GetNombres4Asistencia(dgvAsitencia, IdInscripcion, NombreCompleto, System.Convert.ToInt32(cbcurso.SelectedValue.ToString()), System.Convert.ToInt32(cbgrupo.SelectedValue.ToString()));
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void cbgrupo_SelectedIndexChanged(object sender, EventArgs e)
        {
            r.GetNombres4Asistencia(dgvAsitencia, IdInscripcion, NombreCompleto, System.Convert.ToInt32(cbcurso.SelectedValue.ToString()), System.Convert.ToInt32(cbgrupo.SelectedValue.ToString()));
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dgvAsitencia_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgvAsitencia_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verifica si la columna seleccionada es del tipo DataGridViewCheckBoxColumn
            if (e.ColumnIndex.GetType() == typeof(DataGridViewCheckBoxColumn))
            {
                // Obtiene la fila y la columna seleccionadas
                int fila = e.RowIndex;
                int columna = e.ColumnIndex;

                // Verifica si la columna anterior estaba seleccionada
                if (fila >= 0 && fila < dgvAsitencia.Rows.Count)
                {
                    // Desmarca la columna anterior
                    dgvAsitencia.Rows[fila].Cells[columna - 1].Value = false;
                }
            }
        }

        private void dgvAsitencia_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // Verifica si la columna cambiada es del tipo DataGridViewCheckBoxColumn
            if (e.ColumnIndex.GetType() == typeof(DataGridViewCheckBoxColumn))
            {
                // Obtiene la fila y la columna cambiadas
                int fila = e.RowIndex;
                int columna = e.ColumnIndex;

                // Verifica si la columna anterior estaba seleccionada
                if (fila >= 0 && fila < dgvAsitencia.Rows.Count)
                {
                    // Desmarca la columna anterior
                    dgvAsitencia.Rows[fila].Cells[columna - 1].Value = false;
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using System.Text.RegularExpressions;

namespace ControlDeAsistencia
{
    public partial class IngresoAlumnos : Form
    {
        Validate v=new Validate();
        DeleteDB d= new DeleteDB();
        RetrievalDB r = new RetrievalDB();
        MenuPrincipal menu=new MenuPrincipal();
        InsertDB i = new InsertDB();
        UpdateDB u  = new UpdateDB();
        public int tipoDocumento;
        public IngresoAlumnos()
        {
            InitializeComponent();           
        }
        public void Limpiar()
        {
            txtNombreAlumno.Text = "";
            txtApellidosAlumno.Text = "";
            txtCorreoAlumno.Text = "";
            txtTelefono1Alumno.Text = "";
            txtTelefono2Alumno.Text = "";
            txtApellidosAlumno.Text = "";
            txtNombreContacto.Text = "";
            txttelefono_contacto.Text = "";
            txtNumerDoc.Text = "";
            txtDireccionAlumno.Text = "";
            cbTipoDoc.SelectedIndex= -1;
            CbMunicipio.SelectedIndex = -1;
            CbGradoAcademico.SelectedIndex = -1;
            CbDepartamento.SelectedIndex = -1;
            txtedad.Text = "";
            errorProvider1.Clear();
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            bool huboExcepcion = false;
            //Validacion de los campos para que no queden vacios

            if (txtNombreAlumno.Text == "" || txtApellidosAlumno.Text == "" || txtedad.Text == "" || txtTelefono1Alumno.Text == "" || CbGradoAcademico.Text == "" || cbTipoDoc.Text == "" || txtNumerDoc.Text == "" || CbDepartamento.SelectedIndex==-1)
            {
                errorProvider1.SetError(txtNombreAlumno, "¡Rellenar Campo!");
                errorProvider1.SetError(txtApellidosAlumno, "¡Rellenar Campo!");
                errorProvider1.SetError(txtTelefono1Alumno, "¡Rellenar Campo!");
                errorProvider1.SetError(CbGradoAcademico, "¡Rellenar Campo!");
                errorProvider1.SetError(cbTipoDoc, "¡Rellenar Campo!");
                errorProvider1.SetError(txtNumerDoc, "¡Rellenar Campo!");
                errorProvider1.SetError(CbDepartamento, "¡Rellenar Campo!");
                errorProvider1.SetError(txtedad, "¡Rellenar Campo!");

                return;
            }
            else
            {
                try
                {
                    //Insertamos los datos                
                    i.insertAlumnos(txtNombreAlumno.Text, txtApellidosAlumno.Text, txtCorreoAlumno.Text, txtTelefono1Alumno.Text, txtTelefono2Alumno.Text,txttelefono_contacto.Text, txtNombreContacto.Text, txtNumerDoc.Text, txtDireccionAlumno.Text, System.Convert.ToInt32(cbTipoDoc.SelectedValue.ToString()), System.Convert.ToInt32(CbMunicipio.SelectedValue.ToString()), System.Convert.ToInt32(CbEstadoAlumno.SelectedValue.ToString()), System.Convert.ToInt32(CbGradoAcademico.SelectedValue.ToString()), Convert.ToInt32(txtedad.Text),true);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    huboExcepcion = true;
                }                
            }
            if (huboExcepcion==false)
            {
                DialogResult resultado = MessageBox.Show("¿Desea realizar inscripción?", "Pregunta", MessageBoxButtons.YesNo);

                if (resultado == DialogResult.Yes)
                {
                    // Si el usuario hizo clic en Aceptar, abrir el formulario
                        //Habilitamos panel de inscripciones
                        InscripcionesPanel.Visible = true;
                        BuscarAlumnoPanel.Visible = false;
                        DatosPersonalesAlumnos.Visible = false;
                        DatosGenerales.Visible = false;
                        ContactoEmergencia.Visible = false;

                        //  string getinfo = r.GetInfoAlumnoInscripcion();
                        //Enviamos la data al panel inscripciones
                        txtNameAlumnoIns.Text = txtNombreAlumno.Text + " " + txtApellidosAlumno.Text;
                        txtNumDocumentoIns.Text = txtNumerDoc.Text;
                        IdAlumnoIns.Text = r.GetInfoAlumnoInscripcion().ToString();
                }
                else
                {
                    Limpiar();
                }
            }
            else
            {
                MessageBox.Show("Hubo un problema verifique los datos");
            }
        }

        private void IngresoAlumnos_Load(object sender, EventArgs e)
        {
                r.GetDepartmentList(CbDepartamento);
                r.GetCbList("Sp_Get_EstadoAlumno_data", CbEstadoAlumno, "Estado_alumno", "Id_estado");
                r.GetCbList("Sp_Get_GradoAcademico_data", CbGradoAcademico, "Grado_academico", "Id_grado");
                r.GetCbList("Sp_Get_TipoDoc_data", cbTipoDoc, "Documento", "Id_doc");
            //Mostramos los ultimos 20 registros
            r.ShowDataAlumnoTop20("Sp_GetAlumnosInfo", DgvAlumnos, IdAlumno, Nombres, Apellidos, Correo, Telefono1, Telefono2, NumContactoEmergencia, NombreContactoEmergencia,
             NumeroDocumento, Direccion, IdTipoDoc, TipoDocumento, IdDepartamento, Departamento, IdMunicipio, Municipio, IdEstadoA, Estado, IdGrado, EstudiosRealizados);

            btnEliminar.Enabled = false;
            btnModificar.Enabled = false;
            CbEstadoAlumno.SelectedValue = 1;
            CbEstadoAlumno.Visible = false;
            label14.Visible = false;
            txtId.Visible= false;
                Limpiar();
            //Ocultamos el panel de buscar y panel de inscripciones

                BuscarAlumnoPanel.Visible = false;
             InscripcionesPanel.Visible = false;

        }

        private void CbDepartamento_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CbDepartamento.SelectedValue != null)
            {
                string IdDepartment = CbDepartamento.SelectedValue.ToString();
                r.GetMunicipalityData(CbMunicipio, IdDepartment);
            }
        }

        private void CbMunicipio_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            //Validacion de los campos para que no queden vacios

            if (txtNombreAlumno.Text == "" || txtApellidosAlumno.Text == "" || txtedad.Text == "" || txtTelefono1Alumno.Text == "" || CbGradoAcademico.Text == "" || cbTipoDoc.Text == "" || txtNumerDoc.Text == "" || CbDepartamento.SelectedIndex == -1)
            {
                errorProvider1.SetError(txtNombreAlumno, "¡Rellenar Campo!");
                errorProvider1.SetError(txtApellidosAlumno, "¡Rellenar Campo!");
                errorProvider1.SetError(txtTelefono1Alumno, "¡Rellenar Campo!");
                errorProvider1.SetError(CbGradoAcademico, "¡Rellenar Campo!");
                errorProvider1.SetError(cbTipoDoc, "¡Rellenar Campo!");
                errorProvider1.SetError(txtNumerDoc, "¡Rellenar Campo!");
                errorProvider1.SetError(CbDepartamento, "¡Rellenar Campo!");
                errorProvider1.SetError(txtedad, "¡Rellenar Campo!");
                return;
            }
            else
            {
                try
                {
                    //Actualizamos los datos                                       
                    u.UpdateAlumnos(Convert.ToInt32(txtId.Text),txtNombreAlumno.Text, txtApellidosAlumno.Text, txtCorreoAlumno.Text, txtTelefono1Alumno.Text, txtTelefono2Alumno.Text, txttelefono_contacto.Text, txtNombreContacto.Text, txtNumerDoc.Text, txtDireccionAlumno.Text, System.Convert.ToInt32(cbTipoDoc.SelectedValue.ToString()), System.Convert.ToInt32(CbMunicipio.SelectedValue.ToString()), System.Convert.ToInt32(CbEstadoAlumno.SelectedValue.ToString()), System.Convert.ToInt32(CbGradoAcademico.SelectedValue.ToString()), Convert.ToInt32(txtedad.Text),true);
                    Limpiar();
                    btnModificar.Enabled = false;
                    btnEliminar.Enabled = false;
                    btnGuardar.Enabled = true;
                }
                catch (Exception ex)
                { MessageBox.Show(ex.ToString()); }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            foreach (Control control in Controls)
            {
                if (control is TextBox textBox && string.IsNullOrWhiteSpace(textBox.Text))
                {
                    // Asigna valores predeterminados solo a los TextBox vacíos
                    switch (textBox.Name)
                    {
                        case "txtNombreAlumno":
                            textBox.Text = "Desconocido";
                            break;
                        case "txtApellidosAlumno":
                            textBox.Text = "Desconocido";
                            break;
                        case "txtNumerDoc":
                            textBox.Text = "Desconocido";
                            break;
                        case "txtTelefono1Alumno":
                            textBox.Text = "Desconocido";
                            break;
                            
                    }
                }
                else if (control is ComboBox comboBox && comboBox.SelectedIndex == -1)
                {
                    // Asigna un valor predeterminado al ComboBox solo si no se ha seleccionado ningún ítem
                    switch (comboBox.Name)
                    {
                        case "CbGradoAcademico":
                            comboBox.SelectedIndex = 1; // Puedes establecer el índice del ítem predeterminado
                            break;
                        case "cbTipoDoc":
                            comboBox.SelectedIndex = 1; 
                            break;
                        case "CbDepartamento":
                            comboBox.SelectedIndex = 1; 
                            break;                            
                    }
                }         
            }
            try
            {
                CbEstadoAlumno.SelectedValue = 5;
                //Actualizamos los datos                                       
                d.DeleteAlumno(Convert.ToInt32(txtId.Text), txtNombreAlumno.Text, txtApellidosAlumno.Text, txtCorreoAlumno.Text, txtTelefono1Alumno.Text, txtTelefono2Alumno.Text, txttelefono_contacto.Text, txtNombreContacto.Text, txtNumerDoc.Text, txtDireccionAlumno.Text, System.Convert.ToInt32(cbTipoDoc.SelectedValue.ToString()), System.Convert.ToInt32(CbMunicipio.SelectedValue.ToString()), System.Convert.ToInt32(CbEstadoAlumno.SelectedValue.ToString()), System.Convert.ToInt32(CbGradoAcademico.SelectedValue.ToString()), Convert.ToInt32(txtedad.Text), false);
                Limpiar();
                btnModificar.Enabled = false;
                btnEliminar.Enabled = false;
                btnGuardar.Enabled = true;
            }
            catch (Exception ex)
            { MessageBox.Show(ex.ToString()); }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
            btnGuardar.Enabled= true;
            btnEliminar.Enabled = false;
            btnModificar.Enabled = false;
            CbEstadoAlumno.SelectedValue = 1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BuscarAlumnoPanel.Visible = true;
            r.ShowDataAlumnoTop20("Sp_GetAlumnosInfo", DgvAlumnos,IdAlumno,Nombres,Apellidos,Correo,Telefono1,Telefono2,NumContactoEmergencia,NombreContactoEmergencia,
                NumeroDocumento,Direccion,IdTipoDoc,TipoDocumento,IdDepartamento,Departamento,IdMunicipio,Municipio,IdEstadoA,Estado,IdGrado,EstudiosRealizados);
            DatosPersonalesAlumnos.Visible = false;
            DatosGenerales.Visible = false;
            ContactoEmergencia.Visible = false;
            InscripcionesPanel.Visible = false;

        }

        private void DgvAlumnos_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            

        }

        private void DgvAlumnos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex != -1)
            {
                BuscarAlumnoPanel.Visible = false;
                DatosPersonalesAlumnos.Visible = true;
                DatosGenerales.Visible = true;
                ContactoEmergencia.Visible = true;
                btnGuardar.Enabled = false;
                btnEliminar.Enabled = true;
                btnModificar.Enabled = true;

                DataGridViewRow row = DgvAlumnos.Rows[e.RowIndex];
                txtId.Text = row.Cells["IdAlumno"].Value.ToString();
                txtNombreAlumno.Text = row.Cells["Nombres"].Value.ToString();
                txtApellidosAlumno.Text = row.Cells["Apellidos"].Value.ToString();
                txtCorreoAlumno.Text = row.Cells["Correo"].Value.ToString();
                txtTelefono1Alumno.Text = row.Cells["Telefono1"].Value.ToString();
                txtTelefono2Alumno.Text = row.Cells["Telefono2"].Value.ToString();
                txttelefono_contacto.Text = row.Cells["NumContactoEmergencia"].Value.ToString();
                txtNombreContacto.Text = row.Cells["NombreContactoEmergencia"].Value.ToString();
                txtNumerDoc.Text = row.Cells["NumeroDocumento"].Value.ToString();
                txtDireccionAlumno.Text = row.Cells["Direccion"].Value.ToString();
                cbTipoDoc.SelectedValue = row.Cells["IdTipoDoc"].Value.ToString();
                CbDepartamento.SelectedValue = row.Cells["IdDepartamento"].Value.ToString();
                CbMunicipio.SelectedValue = row.Cells["IdMunicipio"].Value.ToString();
                CbEstadoAlumno.SelectedValue = row.Cells["IdEstadoA"].Value.ToString();
                CbGradoAcademico.SelectedValue = row.Cells["IdGrado"].Value.ToString();
                txtedad.Text= row.Cells["Edad"].Value.ToString();

            }
        }

        private void FiltroNombres_TextChanged(object sender, EventArgs e)
        {
            if (FiltroNombres.Text != "")
            {
                //Filtro de datos por nombre
                string data = FiltroNombres.Text;
                r.ShowData("Sp_GetAlumno_ByName", DgvAlumnos, data);
                //Deshabilitamos los demás textBox
                FiltroApellidos.Enabled = false;
                FiltroDoc.Enabled = false;
            }
            else if (FiltroNombres.Text == "")
            {
                ;
                //Habilitamos textBox
                FiltroApellidos.Enabled = true;
                FiltroDoc.Enabled = true;
                //Mostramos los top 20
                r.ShowDataAlumnoTop20("Sp_GetAlumnosInfo", DgvAlumnos, IdAlumno, Nombres, Apellidos, Correo, Telefono1, Telefono2, NumContactoEmergencia, NombreContactoEmergencia,
               NumeroDocumento, Direccion, IdTipoDoc, TipoDocumento, IdDepartamento, Departamento, IdMunicipio, Municipio, IdEstadoA, Estado, IdGrado, EstudiosRealizados);
            }
        }

        private void FiltroApellidos_TextChanged(object sender, EventArgs e)
        {
            if (FiltroApellidos.Text != "")
            {
                //Filtro de datos por nombre
                string data = FiltroApellidos.Text;
                r.ShowData("Sp_GetAlumno_ByLastName", DgvAlumnos, data);

                //Deshabilitamos los demás textBox
                FiltroDoc.Enabled = false;
                FiltroNombres.Enabled = false;

            }
            else if (FiltroApellidos.Text == "")
            {
                
                //Habilitamos los demás textBox
                FiltroDoc.Enabled = true;
                FiltroNombres.Enabled = true;
                //Mostramos los top 20
                r.ShowDataAlumnoTop20("Sp_GetAlumnosInfo", DgvAlumnos, IdAlumno, Nombres, Apellidos, Correo, Telefono1, Telefono2, NumContactoEmergencia, NombreContactoEmergencia,
               NumeroDocumento, Direccion, IdTipoDoc, TipoDocumento, IdDepartamento, Departamento, IdMunicipio, Municipio, IdEstadoA, Estado, IdGrado, EstudiosRealizados);
            }
        }

        private void FiltroDoc_TextChanged(object sender, EventArgs e)
        {
            if (FiltroDoc.Text != "")
            {
                //Filtro de datos por nombre
                string data = FiltroDoc.Text;
                r.ShowData("Sp_GetAlumno_ByNumDoc", DgvAlumnos, data);
                //Deshabilitamos los demás textBox
                FiltroApellidos.Enabled = false;
                FiltroNombres.Enabled = false;
            }
            else if (FiltroDoc.Text == "")
            {
                
                //Habilitamos los demás textBox
                FiltroApellidos.Enabled = true;
                FiltroNombres.Enabled = true;
                //Mostramos los top 20
                r.ShowDataAlumnoTop20("Sp_GetAlumnosInfo", DgvAlumnos, IdAlumno, Nombres, Apellidos, Correo, Telefono1, Telefono2, NumContactoEmergencia, NombreContactoEmergencia,
               NumeroDocumento, Direccion, IdTipoDoc, TipoDocumento, IdDepartamento, Departamento, IdMunicipio, Municipio, IdEstadoA, Estado, IdGrado, EstudiosRealizados);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            //Deshabilitamos el panel buscar y habilitamos los datos personales
            BuscarAlumnoPanel.Visible = false;
            DatosPersonalesAlumnos.Visible = true;
            DatosGenerales.Visible = true;
            ContactoEmergencia.Visible = true;
            FiltroNombres.Text = "";
            FiltroApellidos.Text = "";
            FiltroDoc.Text = "";
            InscripcionesPanel.Visible = false;
        }

        private void grbBuscar_Enter(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (this.ParentForm is MenuPrincipal menuPrincipal)
            {
                menuPrincipal.AbrirFormInPanel(new ModuloInscripciones());
            }
        }

        private void pictureBox2_Click_1(object sender, EventArgs e)
        {
            if (this.ParentForm is MenuPrincipal menuPrincipal)
            {
                menuPrincipal.AbrirFormInPanel(new ModuloInscripciones());
            }
        }

        private void txtCorreoAlumno_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCorreoAlumno_Leave(object sender, EventArgs e)
        {
            if (txtCorreoAlumno.Text != "" && !v.ValidateEmail(txtCorreoAlumno.Text)) 
            {
                    MessageBox.Show("Correo electrónico no válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                   txtCorreoAlumno.Focus();
            }
        }

        private void txtTelefono1Alumno_KeyPress(object sender, KeyPressEventArgs e)
        {
            v.ValidateNumbers(e);
            // Formatear el número telefónico con guion después de los primeros 4 dígitos
            if (char.IsDigit(e.KeyChar) && txtTelefono1Alumno.Text.Length < 8)
            {
                if (txtTelefono1Alumno.Text.Length == 4)
                {
                    txtTelefono1Alumno.Text += "-";
                    txtTelefono1Alumno.SelectionStart = txtTelefono1Alumno.Text.Length;  // Mover el cursor al final
                }
            }
            else if (e.KeyChar == (char)Keys.Back && txtTelefono1Alumno.Text.Length == 5)
            {
                txtTelefono1Alumno.SelectionStart = txtTelefono1Alumno.Text.Length;  // Mover el cursor al final
            }

            // Evitar que se ingresen más de 8 dígitos
            if (txtTelefono1Alumno.Text.Replace("-", "").Length >= 8 && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void txtTelefono1Alumno_Leave(object sender, EventArgs e)
        {
            if (txtTelefono1Alumno.Text != "" && txtTelefono1Alumno.Text.Length<9)
            {
                v.CantidadDigitos(txtTelefono1Alumno);
                txtTelefono1Alumno.Focus();
            }
        }

        private void txttelefono_contacto_KeyPress(object sender, KeyPressEventArgs e)
        {
            v.ValidateNumbers(e);
            // Formatear el número telefónico con guion después de los primeros 4 dígitos
            if (char.IsDigit(e.KeyChar) && txttelefono_contacto.Text.Length < 8)
            {
                if (txttelefono_contacto.Text.Length == 4)
                {
                    txttelefono_contacto.Text += "-";
                    txttelefono_contacto.SelectionStart = txttelefono_contacto.Text.Length;  // Mover el cursor al final
                }
            }
            else if (e.KeyChar == (char)Keys.Back && txttelefono_contacto.Text.Length == 5)
            {
                txttelefono_contacto.SelectionStart = txttelefono_contacto.Text.Length;  // Mover el cursor al final
            }

            // Evitar que se ingresen más de 8 dígitos
            if (txttelefono_contacto.Text.Replace("-", "").Length >= 8 && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void txtTelefono2Alumno_KeyPress(object sender, KeyPressEventArgs e)
        {
            v.ValidateNumbers(e);
            //Formatear el número telefónico con guion después de los primeros 4 dígitos
            if (char.IsDigit(e.KeyChar) && txtTelefono2Alumno.Text.Length < 8)
            {
                if (txtTelefono2Alumno.Text.Length == 4)
                {
                    txtTelefono2Alumno.Text += "-";
                    txtTelefono2Alumno.SelectionStart = txtTelefono2Alumno.Text.Length;  // Mover el cursor al final
                }
            }
            else if (e.KeyChar == (char)Keys.Back && txtTelefono2Alumno.Text.Length == 5)
            {
                txtTelefono2Alumno.SelectionStart = txtTelefono2Alumno.Text.Length;  // Mover el cursor al final
            }

            // Evitar que se ingresen más de 8 dígitos
            if (txtTelefono2Alumno.Text.Replace("-", "").Length >= 8 && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void txtTelefono2Alumno_Leave(object sender, EventArgs e)
        {
            if (txtTelefono2Alumno.Text != "" && txtTelefono2Alumno.Text.Length < 9)
            {
                v.CantidadDigitos(txtTelefono2Alumno);
                txtTelefono2Alumno.Focus();
            }
        }

        private void txttelefono_contacto_Leave(object sender, EventArgs e)
        {
            if (txttelefono_contacto.Text != "" && txttelefono_contacto.Text.Length < 9)
            {
                v.CantidadDigitos(txttelefono_contacto);
                txttelefono_contacto.Focus();
            }
        }

        private void txtNumerDoc_KeyPress(object sender, KeyPressEventArgs e)
        {
           
            tipoDocumento = cbTipoDoc.SelectedIndex;
            if (tipoDocumento == 0)
            {
                v.ValidateNumbers(e);
                if (char.IsDigit(e.KeyChar) && txtNumerDoc.Text.Length < 9)
                {
                    if (txtNumerDoc.Text.Length == 8)
                    {
                        txtNumerDoc.Text += "-";
                        txtNumerDoc.SelectionStart = txtNumerDoc.Text.Length;  // Mover el cursor al final
                    }
                }
                // Evitar que se ingresen más de 9 dígitos
                if (txtNumerDoc.Text.Replace("-", "").Length >= 9 && e.KeyChar != (char)Keys.Back)
                {
                    e.Handled = true;
                }
            }
            else if (tipoDocumento == 1)
            {
                txtNumerDoc.Text =txtNumerDoc.Text.ToUpper();
                txtNumerDoc.SelectionStart = txtNumerDoc.Text.Length;  // Mover el cursor al final
                // Evitar que se ingresen más de 9 dígitos
                if (txtNumerDoc.Text.Replace("-", "").Length >= 9 && e.KeyChar != (char)Keys.Back)
                {
                    e.Handled = true;
                }
            }
        }

        private void txtNumerDoc_Leave(object sender, EventArgs e)
        {
            if (txtNumerDoc.Text != "" && txtNumerDoc.Text.Length<9)
            {
                v.CantidadNumDoc(txtNumerDoc);
                txtNumerDoc.Focus();
            }
        }

        private void txtNumerDoc_KeyUp(object sender, KeyEventArgs e)
        {
          
        }

        private void IngresoAlumnos_Click(object sender, EventArgs e)
        {
            
        }

        private void txtedad_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtedad_KeyPress(object sender, KeyPressEventArgs e)
        {
            v.ValidateNumbers(e);
        }
    }
}

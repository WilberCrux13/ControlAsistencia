using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Xml;
using ControlDeAsistencia;
using System.Diagnostics;

namespace ControlDeAsistencia
{
    public class RetrievalDB
    {
        public void GetCbList(string proceso, ComboBox cb, string displayMember, string valueMember)
        {
            try
            {
                SqlCommand cmd = new SqlCommand(proceso, MainClass.con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cb.DataSource = dt;
                cb.DisplayMember = displayMember; //nombre 
                cb.ValueMember = valueMember; //ID 
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");

            }
        }

        public void GetDepartmentList(ComboBox cb)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_Get_deparment_data", MainClass.con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cb.DisplayMember = "NombreDepartamento"; //nombre 
                cb.ValueMember = "IdDepartamento"; //ID 
                cb.DataSource = dt;
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");

            }
        }

        public void GetMunicipalityData(ComboBox cb, string IdDepartamento)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_Get_Municipios_data", MainClass.con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("IdDepartamento", IdDepartamento);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cb.DisplayMember = "NombreMunicipio"; //nombre 
                cb.ValueMember = "IdMunicipio"; //ID 
                cb.DataSource = dt;
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");

            }
        }
        public void ShowData(string proceso, DataGridView gv, string data) // DataGridViewColumn Id, DataGridViewColumn Nombre
        {
            try
            {
                SqlCommand cmd;
                cmd = new SqlCommand(proceso, MainClass.con);
                cmd.Parameters.AddWithValue("@filtro", data);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
        }
        public void GetListCursoByUsuario(ComboBox cb, int data) // DataGridViewColumn Id, DataGridViewColumn Nombre
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_GetCurso_byUsuario", MainClass.con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdUsuario", data);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cb.DisplayMember = "NombreCurso"; //nombre 
                cb.ValueMember = "IdCatalogo"; //ID 
                cb.DataSource = dt;
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");

            }
        }

        public void GetListGrupoByUsuario(ComboBox cb, int data) // DataGridViewColumn Id, DataGridViewColumn Nombre
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_GetGrupo_byUsuario", MainClass.con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdUsuario", data);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cb.DisplayMember = "Grupo"; //nombre 
                cb.ValueMember = "IdGrupo"; //ID 
                cb.DataSource = dt;
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");

            }
        }

        public void ShowDataAlumnoTop20(string proceso, DataGridView gv, DataGridViewColumn IdAlumno, DataGridViewColumn Nombres, DataGridViewColumn Apellidos, DataGridViewColumn Correo,
            DataGridViewColumn Telefono1, DataGridViewColumn Telefono2, DataGridViewColumn NumContactoEmergencia, DataGridViewColumn NombreContactoEmergencia, DataGridViewColumn NumeroDocumento,
            DataGridViewColumn Direccion, DataGridViewColumn IdTipoDoc, DataGridViewColumn TipoDocumento, DataGridViewColumn IdDepartamento, DataGridViewColumn Departamento, DataGridViewColumn IdMunicipio,
            DataGridViewColumn Municipio, DataGridViewColumn IdEstadoA, DataGridViewColumn Estado, DataGridViewColumn IdGrado, DataGridViewColumn EstudiosRealizados) // DataGridViewColumn Id, DataGridViewColumn Nombre
        {
            try
            {
                SqlCommand cmd;
                cmd = new SqlCommand(proceso, MainClass.con);
                //cmd.Parameters.AddWithValue("@filtro", data);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                IdAlumno.DataPropertyName = dt.Columns["IdAlumno"].ToString();
                Nombres.DataPropertyName = dt.Columns["Nombres"].ToString();
                Apellidos.DataPropertyName = dt.Columns["Apellidos"].ToString();
                Correo.DataPropertyName = dt.Columns["Correo"].ToString();
                Telefono1.DataPropertyName = dt.Columns["Telefono1"].ToString();
                Telefono2.DataPropertyName = dt.Columns["Telefono2"].ToString();
                NumContactoEmergencia.DataPropertyName = dt.Columns["NumContactoEmergencia"].ToString();
                NombreContactoEmergencia.DataPropertyName = dt.Columns["NombreContactoEmergencia"].ToString();
                NumeroDocumento.DataPropertyName = dt.Columns["NumeroDocumento"].ToString();
                Direccion.DataPropertyName = dt.Columns["Direccion"].ToString();
                IdTipoDoc.DataPropertyName = dt.Columns["IdTipoDoc"].ToString();
                TipoDocumento.DataPropertyName = dt.Columns["TipoDocumento"].ToString();
                IdDepartamento.DataPropertyName = dt.Columns["IdDepartamento"].ToString();
                Departamento.DataPropertyName = dt.Columns["Departamento"].ToString();
                IdMunicipio.DataPropertyName = dt.Columns["IdMunicipio"].ToString();
                Municipio.DataPropertyName = dt.Columns["Municipio"].ToString();
                IdEstadoA.DataPropertyName = dt.Columns["IdEstadoA"].ToString();
                Estado.DataPropertyName = dt.Columns["Estado"].ToString();
                IdGrado.DataPropertyName = dt.Columns["IdGrado"].ToString();
                EstudiosRealizados.DataPropertyName = dt.Columns["EstudiosRealizados"].ToString();

                gv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
        }

        public void GetGruposData(DataGridView gv, DataGridViewColumn IdGrupo, DataGridViewColumn NombreGrupo, DataGridViewColumn turno, string data = null)
        {
            try
            {
                SqlCommand cmd;
                if (data == null)
                {
                    cmd = new SqlCommand("Sp_Getgrupos_data", MainClass.con);
                }
                else
                {
                    cmd = new SqlCommand("Sp_Getgrupos_byName", MainClass.con);
                    cmd.Parameters.AddWithValue("@filtro", data);
                }
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                IdGrupo.DataPropertyName = dt.Columns["IdGrupo"].ToString();
                NombreGrupo.DataPropertyName = dt.Columns["NombreGrupo"].ToString();
                turno.DataPropertyName = dt.Columns["Turno"].ToString();

                gv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
        }

        public void GetNombres4Asistencia(DataGridView gv, DataGridViewColumn idinscripcion , DataGridViewColumn nombreAlumno, int curso,int grupo)
        {
            try
            {
                SqlCommand cmd;
                cmd = new SqlCommand("Sp_GetAlumno4Asistencia", MainClass.con);
                cmd.Parameters.AddWithValue("@IdCatalogo", curso);
                cmd.Parameters.AddWithValue("@IdGrupo", grupo);

                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                idinscripcion.DataPropertyName = dt.Columns["IdInscripcion"].ToString();
                nombreAlumno.DataPropertyName = dt.Columns["NombreCompleto"].ToString();

                gv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
        }

        public void GetCatalogoData(DataGridView gv, DataGridViewColumn IdCatalogo, DataGridViewColumn NombreCurso, DataGridViewColumn Costo, DataGridViewColumn fechainicio, DataGridViewColumn fechafin, DataGridViewColumn Idtipoc, DataGridViewColumn tipoc, DataGridViewColumn iddocente, DataGridViewColumn nombres, string data = null)
        {
            try
            {
                SqlCommand cmd;
                if (data == null)
                {
                    cmd = new SqlCommand("Sp_GetCatalogo_data", MainClass.con);
                }
                else
                {
                    cmd = new SqlCommand("Sp_GetCatalogo_byName", MainClass.con);
                    cmd.Parameters.AddWithValue("@filtro", data);
                }
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                IdCatalogo.DataPropertyName = dt.Columns["IdCatalogo"].ToString();
                NombreCurso.DataPropertyName = dt.Columns["NombreCurso"].ToString();
                Costo.DataPropertyName = dt.Columns["CostoCurso"].ToString();
                fechainicio.DataPropertyName = dt.Columns["FechaInicio"].ToString();
                fechafin.DataPropertyName = dt.Columns["FechaFin"].ToString();
                Idtipoc.DataPropertyName = dt.Columns["IdTipoCurso"].ToString();
                tipoc.DataPropertyName = dt.Columns["NombreTipo"].ToString();
                iddocente.DataPropertyName = dt.Columns["IdDocente"].ToString();
                nombres.DataPropertyName = dt.Columns["Nombres"].ToString();

                gv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
        }


        #region Inicio de sesión
        public int ValidateLogin(string user, string pass)
        {
            int roleId = -1;
            try
            {

                // Crear un objeto SqlCommand
                SqlCommand cmd = new SqlCommand("Sp_GetRol", MainClass.con);
                cmd.CommandType = CommandType.StoredProcedure;
                // Definir los parámetros del procedimiento almacenado
                cmd.Parameters.AddWithValue("@usuario", user);
                cmd.Parameters.AddWithValue("@contraseña", pass);


                MainClass.con.Open();
                //Verificamos si hay filas afectadas con el procedimiento almacenado
                //  int filasAfectadas = cmd.ExecuteNonQuery();
                var result = cmd.ExecuteScalar();

                if (result != null)
                {
                    roleId = Convert.ToInt32(result);
                }

            }
            catch (Exception)
            {

                MainClass.con.Close();
                throw;
            }
            finally { MainClass.con.Close(); }
            return roleId;
        }

        public int ValidatId (string user, string pass)
        {
            try
            {

                // Crear un objeto SqlCommand
                SqlCommand cmd = new SqlCommand("Sp_GetIdUsuario", MainClass.con);
                cmd.CommandType = CommandType.StoredProcedure;
                // Definir los parámetros del procedimiento almacenado
                cmd.Parameters.AddWithValue("@usuario", user);
                cmd.Parameters.AddWithValue("@contraseña", pass);


                MainClass.con.Open();
                //Verificamos si hay filas afectadas con el procedimiento almacenado
                //  int filasAfectadas = cmd.ExecuteNonQuery();
                var result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    Login.IdUsuario = Convert.ToInt32(result);
                }

            }
            catch (Exception)
            {

                MainClass.con.Close();
                throw;
            }
            finally { MainClass.con.Close(); }
            return Login.IdUsuario;
        }

        public void GetAlumnosInsList(ComboBox cb)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_GetAlumno_ByName", MainClass.con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cb.DisplayMember = "NombreDepartamento"; //nombre 
                cb.ValueMember = "IdAlumno"; //ID 
                cb.DataSource = dt;
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");

            }
        }
       
        public string GetInfoAlumnoInscripcion()
        {
            try
            {
                MainClass.con.Open();
                SqlCommand cmd = new SqlCommand("Sp_Get_AlumnoInscripcion", MainClass.con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read()) { return reader["IdAlumno"].ToString(); }

                MainClass.con.Close();

            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");

            }
            return "";
        }       
    #endregion
    #region Docentes
    public void ShowDocentesTop10(string proceso, DataGridView gv, DataGridViewColumn Iddocente, DataGridViewColumn Nombres, DataGridViewColumn Apellidos, DataGridViewColumn Correo,
            DataGridViewColumn Telefono,DataGridViewColumn IdUsuario, DataGridViewColumn Usuario ,DataGridViewColumn IdTipoDoc, DataGridViewColumn TipoDocumento, DataGridViewColumn NumeroDoc, DataGridViewColumn isactive) // DataGridViewColumn Id, DataGridViewColumn Nombre
        {
            try
            {
                SqlCommand cmd;
                cmd = new SqlCommand(proceso, MainClass.con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                Iddocente.DataPropertyName = dt.Columns["IdDocente"].ToString();
                Nombres.DataPropertyName = dt.Columns["Nombres"].ToString();
                Apellidos.DataPropertyName = dt.Columns["Apellidos"].ToString();
                Correo.DataPropertyName = dt.Columns["Correo"].ToString();
                Telefono.DataPropertyName = dt.Columns["Telefono"].ToString();
                IdUsuario.DataPropertyName = dt.Columns["IdUsuario"].ToString();
                Usuario.DataPropertyName = dt.Columns["Usuario"].ToString();
                IdTipoDoc.DataPropertyName = dt.Columns["IdTipoDoc"].ToString();
                TipoDocumento.DataPropertyName = dt.Columns["NombreTipo"].ToString();
                NumeroDoc.DataPropertyName = dt.Columns["NumeroDoc"].ToString();
                isactive.DataPropertyName = dt.Columns["IsActive"].ToString();

                gv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
        }
        #endregion
        #region Usuarios
        public void ShowUsuarios(string proceso, DataGridView gv, DataGridViewColumn Idusuario, DataGridViewColumn usuario, DataGridViewColumn contraseña, DataGridViewColumn idRol, DataGridViewColumn nombrerol, DataGridViewColumn isactive) 
        {
            try
            {
                SqlCommand cmd;
                cmd = new SqlCommand(proceso, MainClass.con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                Idusuario.DataPropertyName = dt.Columns["IdUsuario"].ToString();
                usuario.DataPropertyName = dt.Columns["Usuario"].ToString();
                contraseña.DataPropertyName = dt.Columns["Contraseña"].ToString();
                idRol.DataPropertyName = dt.Columns["IdRol"].ToString();
                nombrerol.DataPropertyName = dt.Columns["NombreRol"].ToString();
                isactive.DataPropertyName = dt.Columns["IsActive"].ToString();

                gv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
        }
        #endregion
        #region roles
        public void ShowRoles(string proceso, DataGridView gv, DataGridViewColumn IdRol, DataGridViewColumn Nombre)
        {
            try
            {
                SqlCommand cmd;
                cmd = new SqlCommand(proceso, MainClass.con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                IdRol.DataPropertyName = dt.Columns["IdRol"].ToString();
                Nombre.DataPropertyName = dt.Columns["NombreRol"].ToString();
                gv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
        }
        #endregion
        public void GetRegistroEvaData(DataGridView gv, DataGridViewColumn Idregistro, DataGridViewColumn NombreE, DataGridViewColumn Porcentaje, DataGridViewColumn idcatalogo, DataGridViewColumn Nombrecurso, DataGridViewColumn tipoeva, string data = null)
        {
            try
            {
                SqlCommand cmd;
                if (data == null)
                {
                    cmd = new SqlCommand("Sp_Get_RegistroEv", MainClass.con);
                }
                else
                {
                    cmd = new SqlCommand("Sp_Get_RegistroEv_ByName", MainClass.con);
                    cmd.Parameters.AddWithValue("@filtro", data);
                }
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                Idregistro.DataPropertyName = dt.Columns["IdRegistroEva"].ToString();
                NombreE.DataPropertyName = dt.Columns["NombreEvaluacion"].ToString();
                Porcentaje.DataPropertyName = dt.Columns["PorcentajeEvaluacion"].ToString();
                idcatalogo.DataPropertyName = dt.Columns["IdCatalogo"].ToString();
                Nombrecurso.DataPropertyName = dt.Columns["NombreCurso"].ToString();
                tipoeva.DataPropertyName = dt.Columns["TipoEvaluacion"].ToString();

                gv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
        }
        public void ShowTiposCurso(string proceso, DataGridView gv, DataGridViewColumn IdTipo, DataGridViewColumn Nombre)
        {
            try
            {
                SqlCommand cmd;
                cmd = new SqlCommand(proceso, MainClass.con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                IdTipo.DataPropertyName = dt.Columns["IdTipoCurso"].ToString();
                Nombre.DataPropertyName = dt.Columns["NombreTipo"].ToString();
                gv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
        }
        public string GetDocumento(int idAlumno)
        {
           string doc=null;
            try
            {

                // Crear un objeto SqlCommand
                SqlCommand cmd = new SqlCommand("Sp_GetNumeroDoc", MainClass.con);
                cmd.CommandType = CommandType.StoredProcedure;
                // Definir los parámetros del procedimiento almacenado
                cmd.Parameters.AddWithValue("@IdAlumno", idAlumno);             
                MainClass.con.Open();
                //Verificamos si hay filas afectadas con el procedimiento almacenado
                //  int filasAfectadas = cmd.ExecuteNonQuery();
                var result = cmd.ExecuteScalar();

                if (result != null)
                {
                    doc = result.ToString();
                }

            }
            catch (Exception)
            {

                MainClass.con.Close();
                throw;
            }
            finally { MainClass.con.Close(); }
            return doc;
        }
        #region Curso_Docente_TipoCurso
        public (DateTime, DateTime) GetData_Bycursos(int idcatalogo, TextBox NombreTipo, TextBox NombreDocente)
        {
            DateTime fechainicio1 = DateTime.MinValue; // Valor predeterminado o valor que desees asignar
            DateTime fechafin1 = DateTime.MinValue;
            try
            {
                // Crear un objeto SqlCommand
                SqlCommand cmd = new SqlCommand("Sp_GetData_ByCursos", MainClass.con);
                cmd.CommandType = CommandType.StoredProcedure;
                // Definir los parámetros del procedimiento almacenado
                cmd.Parameters.AddWithValue("@IdCatalogo", idcatalogo);
                MainClass.con.Open();
               SqlDataReader rd= cmd.ExecuteReader();

                if (rd.Read() == true)
                {
                    // Convertir la cadena de FechaInicio a DateTime
                    string fechaInicioStr = rd["FechaInicio"].ToString();
                    DateTime fechaInicio;

                    if (DateTime.TryParse(fechaInicioStr, out fechaInicio))
                    {
                        // La conversión fue exitosa, ahora puedes usar la variable fechaInicio
                        // para trabajar con la fecha en el resto del código
                        fechainicio1 = fechaInicio;
                    }
                    else
                    {
                        // Manejar el caso en el que la conversión falle
                        // Aquí puedes asignar un valor predeterminado o lanzar una excepción según tu lógica
                    }
                    // Convertir la cadena de FechaInicio a DateTime
                    string fechaFinStr = rd["FechaFin"].ToString();
                    DateTime fechaFin;

                    if (DateTime.TryParse(fechaFinStr, out fechaFin))
                    {
                        // La conversión fue exitosa, ahora puedes usar la variable fechaInicio
                        // para trabajar con la fecha en el resto del código
                        fechafin1 = fechaFin;
                    }
                    else
                    {
                        // Manejar el caso en el que la conversión falle
                        // Aquí puedes asignar un valor predeterminado o lanzar una excepción según tu lógica
                    }
                    NombreTipo.Text = rd["NombreTipo"].ToString();
                    NombreDocente.Text = rd["Nombre"].ToString();
                }
                else
                {

                }             
            }
            catch (Exception)
            {

                MainClass.con.Close();
                throw;
            }
           finally { MainClass.con.Close(); }
            return (fechainicio1, fechafin1);
        }
        #endregion
        //public void GetInscripcionData(string proceso,DataGridView gv, DataGridViewColumn IdInscripcion, DataGridViewColumn EstadoIngreso, DataGridViewColumn IdAlumno, DataGridViewColumn NombreCompleto, DataGridViewColumn NumeroDoc, DataGridViewColumn idcatalogo, DataGridViewColumn NombreCurso, DataGridViewColumn Docente, DataGridViewColumn fechainicio, DataGridViewColumn fechafin, DataGridViewColumn idgrupo, DataGridViewColumn Nombregrupo, DataGridViewColumn horainicio, DataGridViewColumn Horafin)
        //{
        //    try
        //    {
        //        SqlCommand cmd;
        //        cmd = new SqlCommand(proceso, MainClass.con);
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        SqlDataAdapter da = new SqlDataAdapter(cmd);
        //        DataTable dt = new DataTable();
        //        da.Fill(dt);
        //        Idusuario.DataPropertyName = dt.Columns["IdUsuario"].ToString();
        //        usuario.DataPropertyName = dt.Columns["Usuario"].ToString();
        //        contraseña.DataPropertyName = dt.Columns["Contraseña"].ToString();
        //        idRol.DataPropertyName = dt.Columns["IdRol"].ToString();
        //        nombrerol.DataPropertyName = dt.Columns["NombreRol"].ToString();
        //        isactive.DataPropertyName = dt.Columns["IsActive"].ToString();

        //        gv.DataSource = dt;
        //    }
        //    catch (Exception ex)
        //    {
        //        MainClass.con.Close();
        //        MainClass.ShowMSG(ex.Message, "Error...", "Error");
        //    }
        //}
    }
}

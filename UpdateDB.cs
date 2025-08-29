using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace ControlDeAsistencia
{
    public class UpdateDB
    {
        public void UpdateAlumnos(int Idalumno, string nombre, string apellido, string correo, string telefono1, string telefono2, string contacto_emergencia, string nombre_contacto_emergencia, string numero_doc, string direccion, int Id_tipo_doc, int Id_municipio, int Id_estado_alumno, int Id_grado,int edad, bool isactive)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_Alumnos_Upd", MainClass.con); //Uso del procedimiento almacenado
                cmd.CommandType = CommandType.StoredProcedure; //especificamos que el tipo de comando es un procedimiento almacenado
                                                               //procedemos a llenar los parametros
                cmd.Parameters.AddWithValue("@IdAlumno ", Idalumno);
                cmd.Parameters.AddWithValue("@Nombres ", nombre);
                cmd.Parameters.AddWithValue("@Apellidos", apellido);
                cmd.Parameters.AddWithValue("@Correo", correo);
                cmd.Parameters.AddWithValue("@Telefono1", telefono1);
                cmd.Parameters.AddWithValue("@Telefono2", telefono2);
                cmd.Parameters.AddWithValue("@ContactoEmergencia", contacto_emergencia);
                cmd.Parameters.AddWithValue("@NombreContactoEmergencia", nombre_contacto_emergencia);
                cmd.Parameters.AddWithValue("@NumeroDoc", numero_doc);
                cmd.Parameters.AddWithValue("@Direccion", direccion);
                cmd.Parameters.AddWithValue("@IdTipoDoc", Id_tipo_doc);
                cmd.Parameters.AddWithValue("@IdMunicipio", Id_municipio);
                cmd.Parameters.AddWithValue("@IdEstadoA", Id_estado_alumno);
                cmd.Parameters.AddWithValue("@IdGrado", Id_grado);
                cmd.Parameters.AddWithValue("@Edad", edad);
                cmd.Parameters.AddWithValue("@IsActive", isactive);
                //cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isactive;

                MainClass.con.Open();
                cmd.ExecuteNonQuery();
                MainClass.con.Close();
                MainClass.ShowMSG("Informacion Actualizada", "Guardado...", "Success");
            }
            catch (Exception ex)
            {

                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
        }

        #region Update Alumnos



        #endregion
        public void Updategrupos(int Idgrupo,string nombre,string turno)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_Grupos_Upd", MainClass.con); //Uso del procedimiento almacenado
                cmd.CommandType = CommandType.StoredProcedure; //especificamos que el tipo de comando es un procedimiento almacenado
                                                               //procedemos a llenar los parametros
                cmd.Parameters.AddWithValue("@IdGrupo ", Idgrupo);
                cmd.Parameters.AddWithValue("@NombreGrupo ", string.IsNullOrEmpty(nombre) ? (object)DBNull.Value : nombre);
                cmd.Parameters.AddWithValue("@Turno ", string.IsNullOrEmpty(turno) ? (object)DBNull.Value : turno);
                MainClass.con.Open();
                cmd.ExecuteNonQuery();
                MainClass.con.Close();
                MainClass.ShowMSG("Informacion Actualizada", "Guardado...", "Success");
            }
            catch (Exception ex)
            {

                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
        }
        public void UpdateCatalogo(int IdCatalogo,string nombre, double costo, DateTime fechainicio, DateTime fechafin,int idtipo,int iddocente)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_Catalogo_Upd", MainClass.con); //Uso del procedimiento almacenado
                cmd.CommandType = CommandType.StoredProcedure; //especificamos que el tipo de comando es un procedimiento almacenado
                                                               //procedemos a llenar los parametros
                cmd.Parameters.AddWithValue("@IdCatalogo ", IdCatalogo);
                cmd.Parameters.AddWithValue("@NombreCurso ", string.IsNullOrEmpty(nombre) ? (object)DBNull.Value : nombre);
                cmd.Parameters.AddWithValue("@CostoCurso ", string.IsNullOrEmpty(nombre) ? (object)DBNull.Value : costo);
                cmd.Parameters.AddWithValue("@FechaInicio", fechainicio);
                cmd.Parameters.AddWithValue("@FechaFin", fechafin);
                cmd.Parameters.AddWithValue("@IdTipoCurso", idtipo);
                cmd.Parameters.AddWithValue("@IdDocente", iddocente);

                MainClass.con.Open();
                cmd.ExecuteNonQuery();
                MainClass.con.Close();
                MainClass.ShowMSG("Informacion Actualizada", "Guardado...", "Success");
            }
            catch (Exception ex)
            {

                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
        }
        public void UpdateDocentes(int IdDocente,string nombre, string apellido, string correo, string telefono, int Id_Usuario, int Id_tipo_doc, string numero_doc,bool isactive)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_Docentes_Upd", MainClass.con); //Uso del procedimiento almacenado
                cmd.CommandType = CommandType.StoredProcedure; //especificamos que el tipo de comando es un procedimiento almacenado
                                                               //procedemos a llenar los parametros
                cmd.Parameters.AddWithValue("@IdDocente", IdDocente);
                cmd.Parameters.AddWithValue("@Nombres ", string.IsNullOrEmpty(nombre) ? (object)DBNull.Value : nombre);
                cmd.Parameters.AddWithValue("@Apellidos", string.IsNullOrEmpty(apellido) ? (object)DBNull.Value : apellido);
                cmd.Parameters.AddWithValue("@Correo", string.IsNullOrEmpty(correo) ? (object)DBNull.Value : correo);
                cmd.Parameters.AddWithValue("@Telefono", string.IsNullOrEmpty(telefono) ? (object)DBNull.Value : telefono);
                cmd.Parameters.AddWithValue("@IdUsuario", Id_Usuario);
                cmd.Parameters.AddWithValue("@IdTipoDoc", Id_tipo_doc);
                cmd.Parameters.AddWithValue("@NumeroDoc", string.IsNullOrEmpty(numero_doc) ? (object)DBNull.Value : numero_doc);
                cmd.Parameters.AddWithValue("@IsActive", isactive);
                MainClass.con.Open();
                cmd.ExecuteNonQuery();
                MainClass.con.Close();
                MainClass.ShowMSG("Informacion Actualizada", "Guardado...", "Success");
            }
            catch (Exception ex)
            {

                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
        }
        public void Updateusuarios(int Id_usuario,string usuario, string contraseña, int Id_rol,bool isactive)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_Usuarios_Upd", MainClass.con); //Uso del procedimiento almacenado
                cmd.CommandType = CommandType.StoredProcedure; //especificamos que el tipo de comando es un procedimiento almacenado
                //procedemos a llenar los parametros
                cmd.Parameters.AddWithValue("@IdUsuario", Id_usuario);
                cmd.Parameters.AddWithValue("@Usuario ", string.IsNullOrEmpty(usuario) ? (object)DBNull.Value : usuario);
                cmd.Parameters.AddWithValue("@Contraseña ", string.IsNullOrEmpty(contraseña) ? (object)DBNull.Value : contraseña);
                cmd.Parameters.AddWithValue("@IdRol", Id_rol);
                cmd.Parameters.AddWithValue("@IsActive", isactive);
                MainClass.con.Open();
                cmd.ExecuteNonQuery();
                MainClass.con.Close();
                MainClass.ShowMSG("Informacion Actualizada", "Guardado...", "Success");
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
        }
        public void UpdateRol(int IdRol,string nombre)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_Roles_Upd", MainClass.con); //Uso del procedimiento almacenado
                cmd.CommandType = CommandType.StoredProcedure; //especificamos que el tipo de comando es un procedimiento almacenado
                                                               //procedemos a llenar los parametros
                cmd.Parameters.AddWithValue("@IdRol", IdRol);
                cmd.Parameters.AddWithValue("@NombreRol ", string.IsNullOrEmpty(nombre) ? (object)DBNull.Value : nombre);
                MainClass.con.Open();
                cmd.ExecuteNonQuery();
                MainClass.con.Close();
                MainClass.ShowMSG("Informacion Actualizada", "Guardado...", "Success");
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }

        }
        public void UpdateRegistroEvaluacion(int idregistro,string nombre, int porcentaje, int idcatalogo,string tipoeva)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_RegistroEvaluacion_Upd", MainClass.con); //Uso del procedimiento almacenado
                cmd.CommandType = CommandType.StoredProcedure; //especificamos que el tipo de comando es un procedimiento almacenado
                                                               //procedemos a llenar los parametros

                cmd.Parameters.AddWithValue("@IdRegistroEva", idregistro);
                cmd.Parameters.AddWithValue("@NombreEvaluacion ", string.IsNullOrEmpty(nombre) ? (object)DBNull.Value : nombre);
                cmd.Parameters.AddWithValue("@PorcentajeEvaluacion", porcentaje);
                cmd.Parameters.AddWithValue("@IdCatalogo", idcatalogo);
                cmd.Parameters.AddWithValue("@TipoEvaluacion", tipoeva);

                MainClass.con.Open();
                cmd.ExecuteNonQuery();
                MainClass.con.Close();
                MainClass.ShowMSG("Informacion Actualizada", "Guardado...", "Success");
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }

        }
        public void UpdateTipoCurso(int id,string nombre)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_TipoCurso_Upd", MainClass.con); //Uso del procedimiento almacenado
                cmd.CommandType = CommandType.StoredProcedure; //especificamos que el tipo de comando es un procedimiento almacenado
                                                               //procedemos a llenar los parametros

                cmd.Parameters.AddWithValue("@IdTipoCurso", id);
                cmd.Parameters.AddWithValue("@NombreTipo ", string.IsNullOrEmpty(nombre) ? (object)DBNull.Value : nombre);
                MainClass.con.Open();
                cmd.ExecuteNonQuery();
                MainClass.con.Close();
                MainClass.ShowMSG("Informacion Actualizada", "Guardado...", "Success");
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }

        }
        public void UpdateInscripcion(int idInscripcion,string EstadoAlumno, DateTime inicio, DateTime fin, int alumno, int grupo, int curso)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_Inscripcion_Upd", MainClass.con); //Uso del procedimiento almacenado
                cmd.CommandType = CommandType.StoredProcedure; //especificamos que el tipo de comando es un procedimiento almacenado
                                                               //procedemos a llenar los parametros

                cmd.Parameters.AddWithValue("@IdInscripcion", idInscripcion);
                cmd.Parameters.AddWithValue("@EstadoIngresoAlumno ", string.IsNullOrEmpty(EstadoAlumno) ? (object)DBNull.Value : EstadoAlumno);
                cmd.Parameters.AddWithValue("@HorarioInicio", inicio);
                cmd.Parameters.AddWithValue("@HoraFin", fin);
                cmd.Parameters.AddWithValue("@IdAlumno", alumno);
                cmd.Parameters.AddWithValue("@IdGrupo", grupo);
                cmd.Parameters.AddWithValue("@IdCatalogo", curso);

                MainClass.con.Open();
                cmd.ExecuteNonQuery();
                MainClass.con.Close();
                MainClass.ShowMSG("INSCRIPCION EXITOSA", "Guardado...", "Success");
            }
            catch (Exception ex)
            {

                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
        }
    }
}

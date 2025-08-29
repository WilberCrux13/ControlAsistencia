using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace ControlDeAsistencia
{
    public class InsertDB
    {
        public void insertAlumnos(string nombre, string apellido,string correo,string telefono1,string telefono2,string contacto_emergencia,string nombre_contacto_emergencia,string numero_doc,string direccion,int Id_tipo_doc,int Id_municipio,int Id_estado_alumno,int Id_grado,int edad,bool isactive)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_Alumnos_Ins", MainClass.con); //Uso del procedimiento almacenado
                cmd.CommandType = CommandType.StoredProcedure; //especificamos que el tipo de comando es un procedimiento almacenado
                                                               //procedemos a llenar los parametros

                cmd.Parameters.AddWithValue("@Nombres ", string.IsNullOrEmpty(nombre) ? (object)DBNull.Value : nombre);
                cmd.Parameters.AddWithValue("@Apellidos", string.IsNullOrEmpty(apellido) ? (object)DBNull.Value : apellido);
                cmd.Parameters.AddWithValue("@Correo", string.IsNullOrEmpty(correo) ? (object)DBNull.Value : correo);
                cmd.Parameters.AddWithValue("@Telefono1", string.IsNullOrEmpty(telefono1) ? (object)DBNull.Value : telefono1);
                cmd.Parameters.AddWithValue("@Telefono2", string.IsNullOrEmpty(telefono2) ? (object)DBNull.Value : telefono2);
                cmd.Parameters.AddWithValue("@ContactoEmer", string.IsNullOrEmpty(contacto_emergencia) ? (object)DBNull.Value : contacto_emergencia);
                cmd.Parameters.AddWithValue("@NombreContactoEmer", string.IsNullOrEmpty(nombre_contacto_emergencia) ? (object)DBNull.Value : nombre_contacto_emergencia);
                cmd.Parameters.AddWithValue("@NumeroDoc", string.IsNullOrEmpty(numero_doc) ? (object)DBNull.Value : numero_doc);
                cmd.Parameters.AddWithValue("@Direccion", string.IsNullOrEmpty(direccion) ? (object)DBNull.Value : direccion);
                cmd.Parameters.AddWithValue("@IdTipoDoc", Id_tipo_doc);
                cmd.Parameters.AddWithValue("@IdMunicipio", Id_municipio);
                cmd.Parameters.AddWithValue("@IdEstadoAlumno", Id_estado_alumno);
                cmd.Parameters.AddWithValue("@IdGrado", Id_grado);
                cmd.Parameters.AddWithValue("@Edad", edad);
                cmd.Parameters.AddWithValue("@IsActive", isactive);
               //cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isactive;

                MainClass.con.Open();
                cmd.ExecuteNonQuery();
                MainClass.con.Close();
                MainClass.ShowMSG(nombre +" "+ " Ha sido guardado correctamente", "Guardado...", "Success");
            }
            catch (Exception ex)
            {

                MainClass.con.Close();
                throw ex;
            }
        }
        public void InsertGrupos(string nombre,string turno)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_Grupos_Ins", MainClass.con); //Uso del procedimiento almacenado
                cmd.CommandType = CommandType.StoredProcedure; //especificamos que el tipo de comando es un procedimiento almacenado
                                                               //procedemos a llenar los parametros

                cmd.Parameters.AddWithValue("@NombreGrupo ", string.IsNullOrEmpty(nombre) ? (object)DBNull.Value : nombre);
                cmd.Parameters.AddWithValue("@Turno ", string.IsNullOrEmpty(turno) ? (object)DBNull.Value : turno);
                MainClass.con.Open();
                cmd.ExecuteNonQuery();
                MainClass.con.Close();
                MainClass.ShowMSG(nombre + " " + " Ha sido guardado correctamente", "Guardado...", "Success");
            }
            catch (Exception ex)
            {

                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
        }
        public void InsertCatalogo(string nombre,double costo,DateTime fechainicio,DateTime fechafin,int IdTipo,int iddocente)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_CatalogoCursos_Ins", MainClass.con); //Uso del procedimiento almacenado
                cmd.CommandType = CommandType.StoredProcedure; //especificamos que el tipo de comando es un procedimiento almacenado
                                                               //procedemos a llenar los parametros

                cmd.Parameters.AddWithValue("@NombreCurso ", string.IsNullOrEmpty(nombre) ? (object)DBNull.Value : nombre);
                cmd.Parameters.AddWithValue("@CostoCurso ", string.IsNullOrEmpty(nombre) ? (object)DBNull.Value : costo);
                cmd.Parameters.AddWithValue("@FechaInicio", fechainicio);
                cmd.Parameters.AddWithValue("@FechaFin", fechafin);
                cmd.Parameters.AddWithValue("@IdTipoCurso", IdTipo);
                cmd.Parameters.AddWithValue("@IdDocente", iddocente);

                MainClass.con.Open();
                cmd.ExecuteNonQuery();
                MainClass.con.Close();
                MainClass.ShowMSG(nombre + " " + " Ha sido guardado correctamente", "Guardado...", "Success");
            }
            catch (Exception ex)
            {

                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
        }
        public void InsertDocentes(string nombre, string apellido, string correo, string telefono, int Id_Usuario, int Id_tipo_doc, string numero_doc,bool isactive)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_Docentes_Ins", MainClass.con); //Uso del procedimiento almacenado
                cmd.CommandType = CommandType.StoredProcedure; //especificamos que el tipo de comando es un procedimiento almacenado
                                                               //procedemos a llenar los parametros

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
                MainClass.ShowMSG("El Docente" + " " + nombre + " " + " Ha sido guardado correctamente", "Guardado...", "Success");
            }
            catch (Exception ex)
            {

                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
        }
        public void InsertUsuario(string usuario, string contraseña,int Id_rol,bool isactive)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_Usuarios_Ins", MainClass.con); //Uso del procedimiento almacenado
                cmd.CommandType = CommandType.StoredProcedure; //especificamos que el tipo de comando es un procedimiento almacenado
                                                               //procedemos a llenar los parametros

                cmd.Parameters.AddWithValue("@Usuario ", string.IsNullOrEmpty(usuario) ? (object)DBNull.Value : usuario);
                cmd.Parameters.AddWithValue("@Contraseña ", string.IsNullOrEmpty(contraseña) ? (object)DBNull.Value : contraseña);
                cmd.Parameters.AddWithValue("@IdRol", Id_rol);
                cmd.Parameters.AddWithValue("@IsActive", isactive);
                MainClass.con.Open();
                cmd.ExecuteNonQuery();
                MainClass.con.Close();
                MainClass.ShowMSG(usuario + " " + " Ha sido guardado correctamente", "Guardado...", "Success");
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
        }
        public void InsertRol(string nombre)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_Roles_Ins", MainClass.con); //Uso del procedimiento almacenado
                cmd.CommandType = CommandType.StoredProcedure; //especificamos que el tipo de comando es un procedimiento almacenado
                                                               //procedemos a llenar los parametros

                cmd.Parameters.AddWithValue("@NombreRol ", string.IsNullOrEmpty(nombre) ? (object)DBNull.Value : nombre);
                MainClass.con.Open();
                cmd.ExecuteNonQuery();
                MainClass.con.Close();
                MainClass.ShowMSG(nombre + " " + " Ha sido guardado correctamente", "Guardado...", "Success");
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
            
        }
        public void InsertRegistroEvaluacion(string nombre, int porcentaje,int idcatalogo,string tipoeva)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_RegistroEvaluaciones_Ins", MainClass.con); //Uso del procedimiento almacenado
                cmd.CommandType = CommandType.StoredProcedure; //especificamos que el tipo de comando es un procedimiento almacenado
                                                               //procedemos a llenar los parametros

                cmd.Parameters.AddWithValue("@NombreEvaluacion ", string.IsNullOrEmpty(nombre) ? (object)DBNull.Value : nombre);
                cmd.Parameters.AddWithValue("@PorcentajeEvaluacion", porcentaje);
                cmd.Parameters.AddWithValue("@IdCatalogo", idcatalogo);
                cmd.Parameters.AddWithValue("@TipoEvaluacion", tipoeva);
                MainClass.con.Open();
                cmd.ExecuteNonQuery();
                MainClass.con.Close();
                MainClass.ShowMSG(nombre + " " + " Ha sido guardado correctamente", "Guardado...", "Success");
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }

        }
        public void InsertTipoCurso(string nombre)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_TipoCurso_Ins", MainClass.con); //Uso del procedimiento almacenado
                cmd.CommandType = CommandType.StoredProcedure; //especificamos que el tipo de comando es un procedimiento almacenado
                                                               //procedemos a llenar los parametros

                cmd.Parameters.AddWithValue("@NombreTipo ", string.IsNullOrEmpty(nombre) ? (object)DBNull.Value : nombre);
                MainClass.con.Open();
                cmd.ExecuteNonQuery();
                MainClass.con.Close();
                MainClass.ShowMSG(nombre + " " + " Ha sido guardado correctamente", "Guardado...", "Success");
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }

        }
        public void InsertInscripcion(string EstadoAlumno, DateTime inicio, DateTime fin, int alumno, int grupo, int curso)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_Insripcion_Ins", MainClass.con); //Uso del procedimiento almacenado
                cmd.CommandType = CommandType.StoredProcedure; //especificamos que el tipo de comando es un procedimiento almacenado
                                                               //procedemos a llenar los parametros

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

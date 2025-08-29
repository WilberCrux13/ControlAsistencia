using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;

namespace ControlDeAsistencia
{
    public class DeleteDB
    {
        public void DeleteAlumno(int Idalumno, string nombre, string apellido, string correo, string telefono1, string telefono2, string contacto_emergencia, string nombre_contacto_emergencia, string numero_doc, string direccion, int Id_tipo_doc, int Id_municipio, int Id_estado_alumno, int Id_grado, int edad, bool isactive)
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
                MainClass.ShowMSG("Informacion Eliminada", "Eliminado...", "Success");
            }
            catch (Exception ex)
            {

                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
        }

        public void DeleteDocente(int IdDocente, string nombre, string apellido, string correo, string telefono, int Id_Usuario, int Id_tipo_doc, string numero_doc, bool isactive)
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
                MainClass.ShowMSG("Informacion Eliminada", "Eliminado...", "Success");
            }
            catch (Exception ex)
            {

                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
        }

        public void DeleteUsuario(int Id_usuario, string usuario, string contraseña, int Id_rol, bool isactive)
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
                MainClass.ShowMSG("Informacion Eliminada", "Eliminado...", "Success");
            }
            catch (Exception ex)
            {
                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
        }

        public void DeleteData(string proceso,int filtro)
        {
            try
            {
                SqlCommand cmd = new SqlCommand(proceso, MainClass.con);
                cmd.CommandType = CommandType.StoredProcedure;
                //procedemos a llenar los parametros
                cmd.Parameters.AddWithValue("@filtro ", filtro);

                MainClass.con.Open();
                cmd.ExecuteNonQuery();
                MainClass.con.Close();
                MainClass.ShowMSG("Informacion Eliminada", "Eliminado...", "Success");
            }
            catch (Exception ex)
            {

                MainClass.con.Close();
                MainClass.ShowMSG(ex.Message, "Error...", "Error");
            }
        }
    }
}

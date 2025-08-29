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
using System.Text.RegularExpressions;

namespace ControlDeAsistencia
{
    public class Validate
    {
        public void ValidateNumbers(KeyPressEventArgs e)
        {
            if (!(char.IsNumber(e.KeyChar)) && (e.KeyChar != (char)Keys.Back))
            {
                MessageBox.Show("Solo se permiten numeros", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        public void CantidadDigitos(TextBox textBox)
        {
            if (textBox.Text.Length < 8)
            {
                MessageBox.Show("El numero de telefono tiene que contener 8 digitos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void CantidadNumDoc(TextBox textBox)
        {
            if (textBox.Text.Length < 9)
            {
                MessageBox.Show("Numero De Documento Invalido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public bool ValidateEmail(string email)
        {
            string expresion = @"\w+([-+'.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*";
            return Regex.IsMatch(email, expresion);
        }
    }
}

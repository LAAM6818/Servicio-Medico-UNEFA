using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRESENTACION.Funciones
{
    internal class SeguridadDeCampos
    {
        internal static void AlternarSeguridad(TextBox textbox)
        {
            if (textbox.UseSystemPasswordChar == true)
            {
                textbox.UseSystemPasswordChar = false;
            }
            else
            {
                textbox.UseSystemPasswordChar = true;
            }
        }
    }
}

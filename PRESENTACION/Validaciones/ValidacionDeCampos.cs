using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


internal static class ValidacionDeCampo
{
   
    internal static bool CamposVacios(Dictionary<Control, string> campos, Label labelError)
    {
        labelError.Text = string.Empty;
        labelError.Visible = true;

        Control? primerCampoVacio = null;
        string nombrePrimerCampoVacio = string.Empty;
        bool esValido = true;

        foreach (var (control, nombre) in campos)
        {
            
            if (string.IsNullOrWhiteSpace(control.Text))
            {
                esValido = false;
                primerCampoVacio = control;
                nombrePrimerCampoVacio = nombre;

                break;
            }
        }

        if (!esValido)
        {
            
            labelError.Text ="     "+$"{nombrePrimerCampoVacio} es obligatorio.";

            primerCampoVacio?.Focus();
        }

        return esValido;
    }
}
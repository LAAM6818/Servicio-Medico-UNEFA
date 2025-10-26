using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace PRESENTACION.Funciones
{
    internal class GestorDeMovimientoPantalla
    {
        static internal readonly int WM_NCLBUTTONDOWN = 0xA1;
        static internal readonly int HT_CAPTION = 0x2;

        [DllImport("user32.dll")]
        internal static extern int SendMessage(IntPtr hWnd, int wMsg, IntPtr wParam, IntPtr IParam);
        [DllImport("user32.dll")]
        internal static extern bool ReleaseCapture();
    }
}

using PRESENTACION.Funciones;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PRESENTACION.Vistas
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            SeguridadDeCampos.AlternarSeguridad(txtContraseña);
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Estamos actualizando esta característica para ofrecerte una mejor experiencia. Volveremos pronto con mejoras.", "MANTENIMIENTO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        private void lblRegistrarse_Click(object sender, EventArgs e)
        {
            Registro registro = new Registro();
            this.Hide();
            registro.Show();
        }

        private void kpnLogin_MouseDown(object sender, MouseEventArgs e)
        {
            GestorDeMovimientoPantalla.ReleaseCapture();
            GestorDeMovimientoPantalla.SendMessage(this.Handle, GestorDeMovimientoPantalla.WM_NCLBUTTONDOWN, (IntPtr)GestorDeMovimientoPantalla.HT_CAPTION, (IntPtr.Zero));
        }
        private bool ValidandoCamposLogin()
        {

            var camposDeLogin = new Dictionary<Control, string>
    {

        { txtUsuario, "Usuario" },
        { txtContraseña, "Contraseña" }
    };
            Label labelDeError = lblMensajeError;


            if (ValidacionDeCampo.CamposVacios(camposDeLogin, labelDeError))
            {
                return true;

            }
            return false;
        }

        private void kbtnIniciarSecion_Click(object sender, EventArgs e)
        {
           if(!ValidandoCamposLogin())
           { 
            return;
           }
            
           
           //AQUI LA LOGICA DE INICIAR SECION


          MessageBox.Show("Campos llenos. Intentando autenticar...", "Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
            
          
    }
}
    




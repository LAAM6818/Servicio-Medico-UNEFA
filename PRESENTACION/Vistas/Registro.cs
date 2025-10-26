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
    public partial class Registro : Form
    {
        public Registro()
        {
            InitializeComponent();
        }
        private void lblkIniciarSecion_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Login login = new Login();
            this.Close();
            login.Show();
        }
        private void BtnExitRegistro_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void chkRegistro_CheckedChanged(object sender, EventArgs e)
        {
            SeguridadDeCampos.AlternarSeguridad(txtRegistroContraseña);
            SeguridadDeCampos.AlternarSeguridad(txtVerificarContraseña);
        }

        private void kryptonPanel1_MouseDown(object sender, MouseEventArgs e)
        {
            GestorDeMovimientoPantalla.ReleaseCapture();
            GestorDeMovimientoPantalla.SendMessage(this.Handle, GestorDeMovimientoPantalla.WM_NCLBUTTONDOWN, (IntPtr)GestorDeMovimientoPantalla.HT_CAPTION, (IntPtr.Zero));
        }
        private bool ValidandoCampos()
        {
            var CamposDeRegistro = new Dictionary<Control, string>
            {
                {txtImail,"i-mail"},
                {txtRegistroUsuario, "Usuario"},
                {txtRegistroContraseña, "Contraseña"},
                {txtVerificarContraseña, "Repetir contraseña"},
            };
            Label labelDeErrorRegistro = lblErrorRegistro;
            {
                return ValidacionDeCampo.CamposVacios(CamposDeRegistro, labelDeErrorRegistro);
            }
        }
        private void btnRegistrarse_Click(object sender, EventArgs e)
        {
            if (!ValidandoCampos())
            {
                return;
            }

            //AQUI VA LALOGICA DE REGISTRO
        }
    }
}



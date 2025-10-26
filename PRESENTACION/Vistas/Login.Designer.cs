namespace PRESENTACION.Vistas
{
    partial class Login
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            kpnLogin = new Krypton.Toolkit.KryptonPanel();
            lblMensajeError = new Label();
            BtnExit = new Button();
            lblRegistrarse = new Label();
            linkLabel1 = new LinkLabel();
            checkBox1 = new CheckBox();
            kbtnIniciarSecion = new Krypton.Toolkit.KryptonButton();
            picLogo = new PictureBox();
            lblServicioMedico = new Label();
            pnlContraseña = new Krypton.Toolkit.KryptonPanel();
            picContraseña = new PictureBox();
            txtContraseña = new TextBox();
            pnlUsuario = new Krypton.Toolkit.KryptonPanel();
            picUsuario = new PictureBox();
            txtUsuario = new TextBox();
            ((System.ComponentModel.ISupportInitialize)kpnLogin).BeginInit();
            kpnLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlContraseña).BeginInit();
            pnlContraseña.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picContraseña).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlUsuario).BeginInit();
            pnlUsuario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picUsuario).BeginInit();
            SuspendLayout();
            // 
            // kpnLogin
            // 
            kpnLogin.Controls.Add(lblMensajeError);
            kpnLogin.Controls.Add(BtnExit);
            kpnLogin.Controls.Add(lblRegistrarse);
            kpnLogin.Controls.Add(linkLabel1);
            kpnLogin.Controls.Add(checkBox1);
            kpnLogin.Controls.Add(kbtnIniciarSecion);
            kpnLogin.Controls.Add(picLogo);
            kpnLogin.Controls.Add(lblServicioMedico);
            kpnLogin.Controls.Add(pnlContraseña);
            kpnLogin.Controls.Add(pnlUsuario);
            kpnLogin.Dock = DockStyle.Fill;
            kpnLogin.Location = new Point(0, 0);
            kpnLogin.Name = "kpnLogin";
            kpnLogin.Size = new Size(450, 650);
            kpnLogin.StateCommon.Color1 = Color.FromArgb(37, 56, 98);
            kpnLogin.StateCommon.Color2 = Color.FromArgb(74, 172, 211);
            kpnLogin.StateCommon.ColorAngle = 90F;
            kpnLogin.StateCommon.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Linear25;
            kpnLogin.StateCommon.ImageStyle = Krypton.Toolkit.PaletteImageStyle.Stretch;
            kpnLogin.StateDisabled.Image = Properties.Resources.Gemini_Generated_Image_ugjvjjugjvjjugjv;
            kpnLogin.StateDisabled.ImageStyle = Krypton.Toolkit.PaletteImageStyle.BottomLeft;
            kpnLogin.TabIndex = 0;
            kpnLogin.MouseDown += kpnLogin_MouseDown;
            // 
            // lblMensajeError
            // 
            lblMensajeError.AutoSize = true;
            lblMensajeError.BackColor = Color.Transparent;
            lblMensajeError.Font = new Font("MS Reference Sans Serif", 6.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMensajeError.ForeColor = Color.Black;
            lblMensajeError.Image = Properties.Resources.exclamacion;
            lblMensajeError.ImageAlign = ContentAlignment.MiddleLeft;
            lblMensajeError.Location = new Point(75, 368);
            lblMensajeError.Name = "lblMensajeError";
            lblMensajeError.Size = new Size(0, 12);
            lblMensajeError.TabIndex = 6;
            // 
            // BtnExit
            // 
            BtnExit.BackColor = Color.Transparent;
            BtnExit.FlatAppearance.BorderSize = 0;
            BtnExit.FlatAppearance.MouseDownBackColor = Color.Transparent;
            BtnExit.FlatAppearance.MouseOverBackColor = Color.Transparent;
            BtnExit.FlatStyle = FlatStyle.Flat;
            BtnExit.Image = Properties.Resources.circulo_cruzado;
            BtnExit.Location = new Point(398, 12);
            BtnExit.Name = "BtnExit";
            BtnExit.Size = new Size(25, 25);
            BtnExit.TabIndex = 9;
            BtnExit.UseVisualStyleBackColor = false;
            BtnExit.Click += BtnExit_Click;
            // 
            // lblRegistrarse
            // 
            lblRegistrarse.AutoSize = true;
            lblRegistrarse.BackColor = Color.Transparent;
            lblRegistrarse.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRegistrarse.ForeColor = Color.White;
            lblRegistrarse.Location = new Point(298, 469);
            lblRegistrarse.Name = "lblRegistrarse";
            lblRegistrarse.Size = new Size(74, 17);
            lblRegistrarse.TabIndex = 8;
            lblRegistrarse.Text = "Registrarse";
            lblRegistrarse.Click += lblRegistrarse_Click;
            // 
            // linkLabel1
            // 
            linkLabel1.ActiveLinkColor = Color.Black;
            linkLabel1.AutoSize = true;
            linkLabel1.BackColor = Color.Transparent;
            linkLabel1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            linkLabel1.LinkColor = Color.WhiteSmoke;
            linkLabel1.Location = new Point(72, 471);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(132, 15);
            linkLabel1.TabIndex = 7;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "¿Olvido su contraseña?";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.BackColor = Color.Transparent;
            checkBox1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkBox1.ForeColor = Color.White;
            checkBox1.Location = new Point(249, 366);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(128, 19);
            checkBox1.TabIndex = 5;
            checkBox1.Text = "Mostrar contraseña";
            checkBox1.UseVisualStyleBackColor = false;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // kbtnIniciarSecion
            // 
            kbtnIniciarSecion.Location = new Point(72, 417);
            kbtnIniciarSecion.Name = "kbtnIniciarSecion";
            kbtnIniciarSecion.OverrideDefault.Back.Color1 = Color.FromArgb(49, 178, 238);
            kbtnIniciarSecion.OverrideFocus.Border.Rounding = 10F;
            kbtnIniciarSecion.Size = new Size(300, 37);
            kbtnIniciarSecion.StateCommon.Back.Color1 = Color.FromArgb(49, 178, 238);
            kbtnIniciarSecion.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            kbtnIniciarSecion.StateCommon.Border.Color1 = Color.FromArgb(49, 178, 238);
            kbtnIniciarSecion.StateCommon.Border.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            kbtnIniciarSecion.StateCommon.Border.Rounding = 10F;
            kbtnIniciarSecion.StateCommon.Content.ShortText.Color1 = Color.White;
            kbtnIniciarSecion.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            kbtnIniciarSecion.TabIndex = 4;
            kbtnIniciarSecion.Values.DropDownArrowColor = Color.Empty;
            kbtnIniciarSecion.Values.Text = "INICIAR SESIÓN";
            kbtnIniciarSecion.Click += kbtnIniciarSecion_Click;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Image = Properties.Resources.universidad_nacional_experimental_politecnica_logo_png_seeklogo_299707;
            picLogo.Location = new Point(69, 67);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(119, 128);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 3;
            picLogo.TabStop = false;
            // 
            // lblServicioMedico
            // 
            lblServicioMedico.BackColor = Color.Transparent;
            lblServicioMedico.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblServicioMedico.ForeColor = Color.White;
            lblServicioMedico.Location = new Point(201, 83);
            lblServicioMedico.Name = "lblServicioMedico";
            lblServicioMedico.RightToLeft = RightToLeft.Yes;
            lblServicioMedico.Size = new Size(198, 80);
            lblServicioMedico.TabIndex = 2;
            lblServicioMedico.Text = "SERVICIO MÉDICO UNEFA";
            lblServicioMedico.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlContraseña
            // 
            pnlContraseña.Controls.Add(picContraseña);
            pnlContraseña.Controls.Add(txtContraseña);
            pnlContraseña.Location = new Point(72, 314);
            pnlContraseña.Name = "pnlContraseña";
            pnlContraseña.Size = new Size(300, 40);
            pnlContraseña.StateCommon.Color1 = Color.White;
            pnlContraseña.TabIndex = 1;
            // 
            // picContraseña
            // 
            picContraseña.Image = Properties.Resources.cerrar1;
            picContraseña.Location = new Point(10, 10);
            picContraseña.Name = "picContraseña";
            picContraseña.Size = new Size(17, 17);
            picContraseña.SizeMode = PictureBoxSizeMode.StretchImage;
            picContraseña.TabIndex = 6;
            picContraseña.TabStop = false;
            // 
            // txtContraseña
            // 
            txtContraseña.BorderStyle = BorderStyle.None;
            txtContraseña.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtContraseña.Location = new Point(33, 11);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.PlaceholderText = "Contraseña";
            txtContraseña.Size = new Size(239, 18);
            txtContraseña.TabIndex = 1;
            txtContraseña.TabStop = false;
            txtContraseña.UseSystemPasswordChar = true;
            // 
            // pnlUsuario
            // 
            pnlUsuario.Controls.Add(picUsuario);
            pnlUsuario.Controls.Add(txtUsuario);
            pnlUsuario.Location = new Point(72, 251);
            pnlUsuario.Name = "pnlUsuario";
            pnlUsuario.Size = new Size(300, 40);
            pnlUsuario.StateCommon.Color1 = Color.White;
            pnlUsuario.TabIndex = 0;
            // 
            // picUsuario
            // 
            picUsuario.Image = (Image)resources.GetObject("picUsuario.Image");
            picUsuario.Location = new Point(10, 12);
            picUsuario.Name = "picUsuario";
            picUsuario.Size = new Size(17, 17);
            picUsuario.SizeMode = PictureBoxSizeMode.StretchImage;
            picUsuario.TabIndex = 7;
            picUsuario.TabStop = false;
            // 
            // txtUsuario
            // 
            txtUsuario.BorderStyle = BorderStyle.None;
            txtUsuario.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsuario.Location = new Point(33, 13);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.PlaceholderText = "Usuario123";
            txtUsuario.Size = new Size(239, 18);
            txtUsuario.TabIndex = 0;
            txtUsuario.TabStop = false;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 650);
            Controls.Add(kpnLogin);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "login";
            ((System.ComponentModel.ISupportInitialize)kpnLogin).EndInit();
            kpnLogin.ResumeLayout(false);
            kpnLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlContraseña).EndInit();
            pnlContraseña.ResumeLayout(false);
            pnlContraseña.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picContraseña).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlUsuario).EndInit();
            pnlUsuario.ResumeLayout(false);
            pnlUsuario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picUsuario).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Krypton.Toolkit.KryptonPanel kpnLogin;
        private Krypton.Toolkit.KryptonPanel pnlUsuario;
        private Label lblServicioMedico;
        private Krypton.Toolkit.KryptonPanel pnlContraseña;
        private PictureBox picLogo;
        private Krypton.Toolkit.KryptonButton kbtnIniciarSecion;
        private TextBox txtContraseña;
        private TextBox txtUsuario;
        private CheckBox checkBox1;
        private PictureBox picContraseña;
        private PictureBox picUsuario;
        private LinkLabel linkLabel1;
        private Label lblRegistrarse;
        private Button BtnExit;
        private Label lblMensajeError;
    }
}
namespace PRESENTACION.Vistas
{
    partial class Registro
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Registro));
            kryptonPanel1 = new Krypton.Toolkit.KryptonPanel();
            lblErrorRegistro = new Label();
            chkRegistro = new CheckBox();
            btnRegistrarse = new Krypton.Toolkit.KryptonButton();
            BtnExitRegistro = new Button();
            lblkIniciarSecion = new LinkLabel();
            picLogo = new PictureBox();
            lblServicioMedico = new Label();
            lblRegistro = new Label();
            pnlVerificarContraseña = new Krypton.Toolkit.KryptonPanel();
            picVerificarContraseña = new PictureBox();
            txtVerificarContraseña = new TextBox();
            pnlRegistroContraseña = new Krypton.Toolkit.KryptonPanel();
            picRegistroContraseña = new PictureBox();
            txtRegistroContraseña = new TextBox();
            pnlRegistroUsuario = new Krypton.Toolkit.KryptonPanel();
            picRegistroUsuario = new PictureBox();
            txtRegistroUsuario = new TextBox();
            pnlImail = new Krypton.Toolkit.KryptonPanel();
            picImail = new PictureBox();
            txtImail = new TextBox();
            ((System.ComponentModel.ISupportInitialize)kryptonPanel1).BeginInit();
            kryptonPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlVerificarContraseña).BeginInit();
            pnlVerificarContraseña.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picVerificarContraseña).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlRegistroContraseña).BeginInit();
            pnlRegistroContraseña.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picRegistroContraseña).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlRegistroUsuario).BeginInit();
            pnlRegistroUsuario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picRegistroUsuario).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlImail).BeginInit();
            pnlImail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picImail).BeginInit();
            SuspendLayout();
            // 
            // kryptonPanel1
            // 
            kryptonPanel1.Controls.Add(lblErrorRegistro);
            kryptonPanel1.Controls.Add(chkRegistro);
            kryptonPanel1.Controls.Add(btnRegistrarse);
            kryptonPanel1.Controls.Add(BtnExitRegistro);
            kryptonPanel1.Controls.Add(lblkIniciarSecion);
            kryptonPanel1.Controls.Add(picLogo);
            kryptonPanel1.Controls.Add(lblServicioMedico);
            kryptonPanel1.Controls.Add(lblRegistro);
            kryptonPanel1.Controls.Add(pnlVerificarContraseña);
            kryptonPanel1.Controls.Add(pnlRegistroContraseña);
            kryptonPanel1.Controls.Add(pnlRegistroUsuario);
            kryptonPanel1.Controls.Add(pnlImail);
            kryptonPanel1.Dock = DockStyle.Fill;
            kryptonPanel1.Location = new Point(0, 0);
            kryptonPanel1.Name = "kryptonPanel1";
            kryptonPanel1.Size = new Size(450, 650);
            kryptonPanel1.StateCommon.Color1 = Color.FromArgb(37, 56, 98);
            kryptonPanel1.StateCommon.Color2 = Color.FromArgb(74, 172, 211);
            kryptonPanel1.StateCommon.ColorAngle = 90F;
            kryptonPanel1.StateCommon.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Linear25;
            kryptonPanel1.TabIndex = 0;
            kryptonPanel1.MouseDown += kryptonPanel1_MouseDown;
            // 
            // lblErrorRegistro
            // 
            lblErrorRegistro.AutoSize = true;
            lblErrorRegistro.BackColor = Color.Transparent;
            lblErrorRegistro.Font = new Font("MS Reference Sans Serif", 6.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblErrorRegistro.ForeColor = Color.Black;
            lblErrorRegistro.Image = Properties.Resources.exclamacion;
            lblErrorRegistro.ImageAlign = ContentAlignment.MiddleLeft;
            lblErrorRegistro.Location = new Point(75, 491);
            lblErrorRegistro.Name = "lblErrorRegistro";
            lblErrorRegistro.Size = new Size(0, 12);
            lblErrorRegistro.TabIndex = 13;
            // 
            // chkRegistro
            // 
            chkRegistro.AutoSize = true;
            chkRegistro.BackColor = Color.Transparent;
            chkRegistro.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkRegistro.ForeColor = Color.White;
            chkRegistro.Location = new Point(256, 462);
            chkRegistro.Name = "chkRegistro";
            chkRegistro.Size = new Size(126, 17);
            chkRegistro.TabIndex = 12;
            chkRegistro.Text = "Mostrar contraseña";
            chkRegistro.UseVisualStyleBackColor = false;
            chkRegistro.CheckedChanged += chkRegistro_CheckedChanged;
            // 
            // btnRegistrarse
            // 
            btnRegistrarse.Location = new Point(93, 510);
            btnRegistrarse.Name = "btnRegistrarse";
            btnRegistrarse.OverrideDefault.Back.Color1 = Color.FromArgb(49, 178, 238);
            btnRegistrarse.OverrideFocus.Border.Rounding = 10F;
            btnRegistrarse.Size = new Size(254, 37);
            btnRegistrarse.StateCommon.Back.Color1 = Color.FromArgb(49, 178, 238);
            btnRegistrarse.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            btnRegistrarse.StateCommon.Border.Color1 = Color.FromArgb(49, 178, 238);
            btnRegistrarse.StateCommon.Border.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            btnRegistrarse.StateCommon.Border.Rounding = 10F;
            btnRegistrarse.StateCommon.Content.ShortText.Color1 = Color.White;
            btnRegistrarse.StateCommon.Content.ShortText.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrarse.TabIndex = 11;
            btnRegistrarse.Values.DropDownArrowColor = Color.Empty;
            btnRegistrarse.Values.Text = "REGISTRARSE";
            btnRegistrarse.Click += btnRegistrarse_Click;
            // 
            // BtnExitRegistro
            // 
            BtnExitRegistro.BackColor = Color.Transparent;
            BtnExitRegistro.FlatAppearance.BorderSize = 0;
            BtnExitRegistro.FlatAppearance.MouseDownBackColor = Color.Transparent;
            BtnExitRegistro.FlatAppearance.MouseOverBackColor = Color.Transparent;
            BtnExitRegistro.FlatStyle = FlatStyle.Flat;
            BtnExitRegistro.Image = Properties.Resources.circulo_cruzado;
            BtnExitRegistro.Location = new Point(413, 12);
            BtnExitRegistro.Name = "BtnExitRegistro";
            BtnExitRegistro.Size = new Size(25, 25);
            BtnExitRegistro.TabIndex = 10;
            BtnExitRegistro.UseVisualStyleBackColor = false;
            BtnExitRegistro.Click += BtnExitRegistro_Click;
            // 
            // lblkIniciarSecion
            // 
            lblkIniciarSecion.ActiveLinkColor = Color.Black;
            lblkIniciarSecion.AutoSize = true;
            lblkIniciarSecion.BackColor = Color.Transparent;
            lblkIniciarSecion.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblkIniciarSecion.LinkColor = SystemColors.Window;
            lblkIniciarSecion.Location = new Point(178, 559);
            lblkIniciarSecion.Name = "lblkIniciarSecion";
            lblkIniciarSecion.Size = new Size(89, 17);
            lblkIniciarSecion.TabIndex = 8;
            lblkIniciarSecion.TabStop = true;
            lblkIniciarSecion.Text = "Iniciar sesiòn";
            lblkIniciarSecion.LinkClicked += lblkIniciarSecion_LinkClicked;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Image = Properties.Resources.universidad_nacional_experimental_politecnica_logo_png_seeklogo_299707;
            picLogo.Location = new Point(69, 56);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(119, 128);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 7;
            picLogo.TabStop = false;
            // 
            // lblServicioMedico
            // 
            lblServicioMedico.BackColor = Color.Transparent;
            lblServicioMedico.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblServicioMedico.ForeColor = Color.White;
            lblServicioMedico.Location = new Point(201, 72);
            lblServicioMedico.Name = "lblServicioMedico";
            lblServicioMedico.RightToLeft = RightToLeft.Yes;
            lblServicioMedico.Size = new Size(198, 80);
            lblServicioMedico.TabIndex = 6;
            lblServicioMedico.Text = "SERVICIO MÉDICO UNEFA";
            lblServicioMedico.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblRegistro
            // 
            lblRegistro.BackColor = Color.Transparent;
            lblRegistro.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRegistro.ForeColor = Color.White;
            lblRegistro.Location = new Point(0, 197);
            lblRegistro.Name = "lblRegistro";
            lblRegistro.RightToLeft = RightToLeft.Yes;
            lblRegistro.Size = new Size(447, 36);
            lblRegistro.TabIndex = 5;
            lblRegistro.Text = "REGISTRO";
            lblRegistro.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlVerificarContraseña
            // 
            pnlVerificarContraseña.Controls.Add(picVerificarContraseña);
            pnlVerificarContraseña.Controls.Add(txtVerificarContraseña);
            pnlVerificarContraseña.Location = new Point(75, 415);
            pnlVerificarContraseña.Name = "pnlVerificarContraseña";
            pnlVerificarContraseña.Size = new Size(300, 40);
            pnlVerificarContraseña.StateCommon.Color1 = Color.White;
            pnlVerificarContraseña.TabIndex = 4;
            // 
            // picVerificarContraseña
            // 
            picVerificarContraseña.Image = (Image)resources.GetObject("picVerificarContraseña.Image");
            picVerificarContraseña.Location = new Point(10, 12);
            picVerificarContraseña.Name = "picVerificarContraseña";
            picVerificarContraseña.Size = new Size(17, 17);
            picVerificarContraseña.SizeMode = PictureBoxSizeMode.StretchImage;
            picVerificarContraseña.TabIndex = 7;
            picVerificarContraseña.TabStop = false;
            // 
            // txtVerificarContraseña
            // 
            txtVerificarContraseña.BorderStyle = BorderStyle.None;
            txtVerificarContraseña.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtVerificarContraseña.Location = new Point(33, 13);
            txtVerificarContraseña.Name = "txtVerificarContraseña";
            txtVerificarContraseña.PlaceholderText = "Repitir contraseña";
            txtVerificarContraseña.Size = new Size(239, 18);
            txtVerificarContraseña.TabIndex = 0;
            txtVerificarContraseña.TabStop = false;
            txtVerificarContraseña.UseSystemPasswordChar = true;
            // 
            // pnlRegistroContraseña
            // 
            pnlRegistroContraseña.Controls.Add(picRegistroContraseña);
            pnlRegistroContraseña.Controls.Add(txtRegistroContraseña);
            pnlRegistroContraseña.Location = new Point(75, 357);
            pnlRegistroContraseña.Name = "pnlRegistroContraseña";
            pnlRegistroContraseña.Size = new Size(300, 40);
            pnlRegistroContraseña.StateCommon.Color1 = Color.White;
            pnlRegistroContraseña.TabIndex = 3;
            // 
            // picRegistroContraseña
            // 
            picRegistroContraseña.Image = Properties.Resources.cerrar1;
            picRegistroContraseña.Location = new Point(10, 14);
            picRegistroContraseña.Name = "picRegistroContraseña";
            picRegistroContraseña.Size = new Size(17, 17);
            picRegistroContraseña.SizeMode = PictureBoxSizeMode.StretchImage;
            picRegistroContraseña.TabIndex = 7;
            picRegistroContraseña.TabStop = false;
            // 
            // txtRegistroContraseña
            // 
            txtRegistroContraseña.BorderStyle = BorderStyle.None;
            txtRegistroContraseña.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRegistroContraseña.Location = new Point(33, 13);
            txtRegistroContraseña.Name = "txtRegistroContraseña";
            txtRegistroContraseña.PlaceholderText = "Contraseña";
            txtRegistroContraseña.Size = new Size(239, 18);
            txtRegistroContraseña.TabIndex = 0;
            txtRegistroContraseña.TabStop = false;
            txtRegistroContraseña.UseSystemPasswordChar = true;
            // 
            // pnlRegistroUsuario
            // 
            pnlRegistroUsuario.Controls.Add(picRegistroUsuario);
            pnlRegistroUsuario.Controls.Add(txtRegistroUsuario);
            pnlRegistroUsuario.Location = new Point(75, 300);
            pnlRegistroUsuario.Name = "pnlRegistroUsuario";
            pnlRegistroUsuario.Size = new Size(300, 40);
            pnlRegistroUsuario.StateCommon.Color1 = Color.White;
            pnlRegistroUsuario.TabIndex = 2;
            // 
            // picRegistroUsuario
            // 
            picRegistroUsuario.Image = (Image)resources.GetObject("picRegistroUsuario.Image");
            picRegistroUsuario.Location = new Point(10, 14);
            picRegistroUsuario.Name = "picRegistroUsuario";
            picRegistroUsuario.Size = new Size(17, 17);
            picRegistroUsuario.SizeMode = PictureBoxSizeMode.StretchImage;
            picRegistroUsuario.TabIndex = 7;
            picRegistroUsuario.TabStop = false;
            // 
            // txtRegistroUsuario
            // 
            txtRegistroUsuario.BorderStyle = BorderStyle.None;
            txtRegistroUsuario.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRegistroUsuario.Location = new Point(33, 13);
            txtRegistroUsuario.Name = "txtRegistroUsuario";
            txtRegistroUsuario.PlaceholderText = "Usuario123";
            txtRegistroUsuario.Size = new Size(239, 18);
            txtRegistroUsuario.TabIndex = 0;
            txtRegistroUsuario.TabStop = false;
            // 
            // pnlImail
            // 
            pnlImail.Controls.Add(picImail);
            pnlImail.Controls.Add(txtImail);
            pnlImail.Location = new Point(75, 244);
            pnlImail.Name = "pnlImail";
            pnlImail.Size = new Size(300, 40);
            pnlImail.StateCommon.Color1 = Color.White;
            pnlImail.TabIndex = 1;
            // 
            // picImail
            // 
            picImail.Image = Properties.Resources.sobre;
            picImail.Location = new Point(10, 12);
            picImail.Name = "picImail";
            picImail.Size = new Size(17, 17);
            picImail.SizeMode = PictureBoxSizeMode.StretchImage;
            picImail.TabIndex = 7;
            picImail.TabStop = false;
            // 
            // txtImail
            // 
            txtImail.BorderStyle = BorderStyle.None;
            txtImail.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtImail.Location = new Point(33, 12);
            txtImail.Name = "txtImail";
            txtImail.PlaceholderText = "I-mail";
            txtImail.Size = new Size(239, 18);
            txtImail.TabIndex = 0;
            txtImail.TabStop = false;
            // 
            // Registro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 650);
            Controls.Add(kryptonPanel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Registro";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registro";
            ((System.ComponentModel.ISupportInitialize)kryptonPanel1).EndInit();
            kryptonPanel1.ResumeLayout(false);
            kryptonPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlVerificarContraseña).EndInit();
            pnlVerificarContraseña.ResumeLayout(false);
            pnlVerificarContraseña.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picVerificarContraseña).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlRegistroContraseña).EndInit();
            pnlRegistroContraseña.ResumeLayout(false);
            pnlRegistroContraseña.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picRegistroContraseña).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlRegistroUsuario).EndInit();
            pnlRegistroUsuario.ResumeLayout(false);
            pnlRegistroUsuario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picRegistroUsuario).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlImail).EndInit();
            pnlImail.ResumeLayout(false);
            pnlImail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picImail).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Krypton.Toolkit.KryptonPanel kryptonPanel1;
        private Krypton.Toolkit.KryptonPanel pnlVerificarContraseña;
        private PictureBox picVerificarContraseña;
        private TextBox txtVerificarContraseña;
        private Krypton.Toolkit.KryptonPanel pnlRegistroContraseña;
        private PictureBox picRegistroUsuario;
        private TextBox txtRegistroContraseña;
        private Krypton.Toolkit.KryptonPanel pnlRegistroUsuario;
        private TextBox txtRegistroUsuario;
        private Krypton.Toolkit.KryptonPanel pnlImail;
        private PictureBox picImail;
        private TextBox txtImail;
        private Label lblRegistro;
        private Label lblServicioMedico;
        private PictureBox picLogo;
        private PictureBox picRegistroContraseña;
        private LinkLabel lblkIniciarSecion;
        private Button BtnExitRegistro;
        private Krypton.Toolkit.KryptonButton btnRegistrarse;
        private CheckBox chkRegistro;
        private Label lblErrorRegistro;
    }
}
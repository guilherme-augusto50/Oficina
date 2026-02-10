namespace Oficina
{
    partial class login
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            panel1 = new Panel();
            label1 = new Label();
            linkLabel1 = new LinkLabel();
            linkCadastrar = new LinkLabel();
            pictureBox3 = new PictureBox();
            btnLogin = new Guna.UI2.WinForms.Guna2Button();
            txtSenha = new TextBox();
            txtEmail = new TextBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(18, 38, 54);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(linkLabel1);
            panel1.Controls.Add(linkCadastrar);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(btnLogin);
            panel1.Controls.Add(txtSenha);
            panel1.Controls.Add(txtEmail);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 419);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("LEMON MILK Bold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(165, 118);
            label1.Name = "label1";
            label1.Size = new Size(69, 23);
            label1.TabIndex = 8;
            label1.Text = "Login";
            // 
            // linkLabel1
            // 
            linkLabel1.ActiveLinkColor = Color.SteelBlue;
            linkLabel1.AutoSize = true;
            linkLabel1.DisabledLinkColor = Color.FromArgb(64, 0, 64);
            linkLabel1.LinkColor = Color.DeepSkyBlue;
            linkLabel1.Location = new Point(210, 255);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(118, 15);
            linkLabel1.TabIndex = 7;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Esqueci minha senha";
            linkLabel1.VisitedLinkColor = Color.FromArgb(0, 0, 64);
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // linkCadastrar
            // 
            linkCadastrar.ActiveLinkColor = Color.SteelBlue;
            linkCadastrar.AutoSize = true;
            linkCadastrar.DisabledLinkColor = Color.FromArgb(64, 0, 64);
            linkCadastrar.LinkColor = Color.DeepSkyBlue;
            linkCadastrar.Location = new Point(124, 378);
            linkCadastrar.Name = "linkCadastrar";
            linkCadastrar.Size = new Size(142, 15);
            linkCadastrar.TabIndex = 6;
            linkCadastrar.TabStop = true;
            linkCadastrar.Text = "Cadastrar novo Mecanico";
            linkCadastrar.VisitedLinkColor = Color.FromArgb(0, 0, 64);
            linkCadastrar.LinkClicked += linkCadastrar_LinkClicked;
            // 
            // pictureBox3
            // 
            pictureBox3.Cursor = Cursors.Hand;
            pictureBox3.Image = Properties.Resources.eye_off;
            pictureBox3.Location = new Point(287, 228);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(24, 24);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 5;
            pictureBox3.TabStop = false;
            pictureBox3.Click += pictureBox3_Click;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.Transparent;
            btnLogin.BorderRadius = 6;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.CustomizableEdges = customizableEdges1;
            btnLogin.DisabledState.BorderColor = Color.DarkGray;
            btnLogin.DisabledState.CustomBorderColor = Color.DarkGray;
            btnLogin.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnLogin.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnLogin.FillColor = Color.DeepSkyBlue;
            btnLogin.Font = new Font("Segoe UI", 9F);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(143, 288);
            btnLogin.Name = "btnLogin";
            btnLogin.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnLogin.Size = new Size(114, 27);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Login";
            btnLogin.UseTransparentBackground = true;
            btnLogin.Click += guna2Button1_Click;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(101, 229);
            txtSenha.Name = "txtSenha";
            txtSenha.PlaceholderText = "Senha:";
            txtSenha.Size = new Size(180, 23);
            txtSenha.TabIndex = 3;
            txtSenha.UseSystemPasswordChar = true;
            // 
            // txtEmail
            // 
            txtEmail.ForeColor = Color.Black;
            txtEmail.Location = new Point(101, 160);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email:";
            txtEmail.Size = new Size(180, 23);
            txtEmail.TabIndex = 2;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.OIP;
            pictureBox2.Location = new Point(151, 3);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(106, 83);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Right;
            pictureBox1.Image = Properties.Resources._14bcaf57_4598_4a95_a1af_763dae195732;
            pictureBox1.Location = new Point(386, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(414, 419);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "login";
            Size = new Size(800, 419);
            Load += login_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private Guna.UI2.WinForms.Guna2Button btnLogin;
        private TextBox txtSenha;
        private TextBox txtEmail;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private LinkLabel linkCadastrar;
        private LinkLabel linkLabel1;
        private Label label1;
    }
}

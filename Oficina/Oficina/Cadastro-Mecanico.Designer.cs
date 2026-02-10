namespace Oficina
{
    partial class Cadastro_Mecanico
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
            guna2CheckBox1 = new Guna.UI2.WinForms.Guna2CheckBox();
            pictureBox2 = new PictureBox();
            linkCadastrar = new LinkLabel();
            btnCadastro = new Guna.UI2.WinForms.Guna2Button();
            txtSenha = new TextBox();
            txtEmail = new TextBox();
            txtNome = new TextBox();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(18, 38, 54);
            panel1.Controls.Add(guna2CheckBox1);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(linkCadastrar);
            panel1.Controls.Add(btnCadastro);
            panel1.Controls.Add(txtSenha);
            panel1.Controls.Add(txtEmail);
            panel1.Controls.Add(txtNome);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 419);
            panel1.TabIndex = 0;
            // 
            // guna2CheckBox1
            // 
            guna2CheckBox1.AutoSize = true;
            guna2CheckBox1.CheckedState.BorderColor = Color.FromArgb(94, 148, 255);
            guna2CheckBox1.CheckedState.BorderRadius = 0;
            guna2CheckBox1.CheckedState.BorderThickness = 0;
            guna2CheckBox1.CheckedState.FillColor = Color.FromArgb(94, 148, 255);
            guna2CheckBox1.CheckMarkColor = Color.DeepSkyBlue;
            guna2CheckBox1.Cursor = Cursors.Hand;
            guna2CheckBox1.ForeColor = Color.White;
            guna2CheckBox1.Location = new Point(104, 257);
            guna2CheckBox1.Name = "guna2CheckBox1";
            guna2CheckBox1.Size = new Size(101, 19);
            guna2CheckBox1.TabIndex = 10;
            guna2CheckBox1.Text = "Mostrar senha";
            guna2CheckBox1.UncheckedState.BorderColor = Color.FromArgb(125, 137, 149);
            guna2CheckBox1.UncheckedState.BorderRadius = 0;
            guna2CheckBox1.UncheckedState.BorderThickness = 0;
            guna2CheckBox1.UncheckedState.FillColor = Color.FromArgb(125, 137, 149);
            guna2CheckBox1.UseVisualStyleBackColor = false;
            guna2CheckBox1.CheckedChanged += guna2CheckBox1_CheckedChanged;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources._3891530;
            pictureBox2.Location = new Point(72, 19);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(228, 83);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 8;
            pictureBox2.TabStop = false;
            // 
            // linkCadastrar
            // 
            linkCadastrar.ActiveLinkColor = Color.SteelBlue;
            linkCadastrar.AutoSize = true;
            linkCadastrar.DisabledLinkColor = Color.FromArgb(64, 0, 64);
            linkCadastrar.LinkColor = Color.DeepSkyBlue;
            linkCadastrar.Location = new Point(124, 388);
            linkCadastrar.Name = "linkCadastrar";
            linkCadastrar.Size = new Size(103, 15);
            linkCadastrar.TabIndex = 7;
            linkCadastrar.TabStop = true;
            linkCadastrar.Text = "Voltar para o login";
            linkCadastrar.VisitedLinkColor = Color.FromArgb(0, 0, 64);
            linkCadastrar.LinkClicked += linkCadastrar_LinkClicked;
            // 
            // btnCadastro
            // 
            btnCadastro.BorderRadius = 6;
            btnCadastro.CustomizableEdges = customizableEdges1;
            btnCadastro.DisabledState.BorderColor = Color.DarkGray;
            btnCadastro.DisabledState.CustomBorderColor = Color.DarkGray;
            btnCadastro.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnCadastro.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnCadastro.FillColor = Color.DeepSkyBlue;
            btnCadastro.Font = new Font("Segoe UI", 9F);
            btnCadastro.ForeColor = Color.White;
            btnCadastro.Location = new Point(113, 297);
            btnCadastro.Name = "btnCadastro";
            btnCadastro.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnCadastro.Size = new Size(133, 28);
            btnCadastro.TabIndex = 4;
            btnCadastro.Text = "Cadastra mecanico";
            btnCadastro.Click += btnCadastro_Click;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(104, 228);
            txtSenha.Name = "txtSenha";
            txtSenha.PlaceholderText = "Senha:";
            txtSenha.Size = new Size(159, 23);
            txtSenha.TabIndex = 3;
            txtSenha.UseSystemPasswordChar = true;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(104, 175);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email:";
            txtEmail.Size = new Size(159, 23);
            txtEmail.TabIndex = 2;
            txtEmail.TextChanged += txtEmail_TextChanged;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(104, 122);
            txtNome.Name = "txtNome";
            txtNome.PlaceholderText = "Nome:";
            txtNome.Size = new Size(159, 23);
            txtNome.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._14bcaf57_4598_4a95_a1af_763dae195732;
            pictureBox1.Location = new Point(386, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(414, 419);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // Cadastro_Mecanico
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "Cadastro_Mecanico";
            Size = new Size(800, 419);
            Load += Cadastro_Mecanico_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private TextBox txtSenha;
        private TextBox txtEmail;
        private TextBox txtNome;
        private Guna.UI2.WinForms.Guna2Button btnCadastro;
        private LinkLabel linkCadastrar;
        private PictureBox pictureBox2;
        private Guna.UI2.WinForms.Guna2CheckBox guna2CheckBox1;
    }
}

namespace Oficina
{
    partial class Esqueceu_senha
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            txtEmail = new TextBox();
            txtSenha = new TextBox();
            btnRedefinirSenha = new Guna.UI2.WinForms.Guna2Button();
            linkLabel1 = new LinkLabel();
            panel1 = new Panel();
            pictureBox3 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._14bcaf57_4598_4a95_a1af_763dae195732;
            pictureBox1.Location = new Point(386, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(414, 419);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("LEMON MILK Bold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(106, 55);
            label1.Name = "label1";
            label1.Size = new Size(200, 27);
            label1.TabIndex = 1;
            label1.Text = "Esqueceu Senha";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(106, 143);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email:";
            txtEmail.Size = new Size(200, 23);
            txtEmail.TabIndex = 2;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(106, 196);
            txtSenha.Name = "txtSenha";
            txtSenha.PlaceholderText = "Senha:";
            txtSenha.Size = new Size(200, 23);
            txtSenha.TabIndex = 3;
            txtSenha.UseSystemPasswordChar = true;
            // 
            // btnRedefinirSenha
            // 
            btnRedefinirSenha.BorderRadius = 6;
            btnRedefinirSenha.CustomizableEdges = customizableEdges3;
            btnRedefinirSenha.DisabledState.BorderColor = Color.DarkGray;
            btnRedefinirSenha.DisabledState.CustomBorderColor = Color.DarkGray;
            btnRedefinirSenha.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnRedefinirSenha.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnRedefinirSenha.FillColor = Color.DeepSkyBlue;
            btnRedefinirSenha.Font = new Font("Segoe UI", 9F);
            btnRedefinirSenha.ForeColor = Color.White;
            btnRedefinirSenha.Location = new Point(133, 263);
            btnRedefinirSenha.Name = "btnRedefinirSenha";
            btnRedefinirSenha.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnRedefinirSenha.Size = new Size(133, 32);
            btnRedefinirSenha.TabIndex = 4;
            btnRedefinirSenha.Text = "Redefinir Senha";
            btnRedefinirSenha.Click += btnRedefinirSenha_Click;
            // 
            // linkLabel1
            // 
            linkLabel1.ActiveLinkColor = Color.SteelBlue;
            linkLabel1.AutoSize = true;
            linkLabel1.DisabledLinkColor = Color.FromArgb(64, 0, 64);
            linkLabel1.LinkColor = Color.DeepSkyBlue;
            linkLabel1.Location = new Point(133, 367);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(140, 15);
            linkLabel1.TabIndex = 8;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Voltar para a tela de login";
            linkLabel1.VisitedLinkColor = Color.FromArgb(0, 0, 64);
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(linkLabel1);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(btnRedefinirSenha);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtSenha);
            panel1.Controls.Add(txtEmail);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 419);
            panel1.TabIndex = 9;
            // 
            // pictureBox3
            // 
            pictureBox3.Cursor = Cursors.Hand;
            pictureBox3.Image = Properties.Resources.eye_off;
            pictureBox3.Location = new Point(312, 196);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(24, 24);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 9;
            pictureBox3.TabStop = false;
            pictureBox3.Click += pictureBox3_Click;
            // 
            // Esqueceu_senha
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 38, 54);
            Controls.Add(panel1);
            Name = "Esqueceu_senha";
            Size = new Size(800, 419);
            Load += Esqueceu_senha_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private TextBox txtEmail;
        private TextBox txtSenha;
        private Guna.UI2.WinForms.Guna2Button btnRedefinirSenha;
        private LinkLabel linkLabel1;
        private Panel panel1;
        private PictureBox pictureBox3;
    }
}

namespace Oficina
{
    partial class Principal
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            panel1 = new Panel();
            Atulizar = new Guna.UI2.WinForms.Guna2Button();
            datagridPrincipal = new DataGridView();
            btnDeslogar = new Button();
            BtnExcluir = new Guna.UI2.WinForms.Guna2Button();
            BtnEditar = new Guna.UI2.WinForms.Guna2Button();
            btnAdiconarCarros = new Guna.UI2.WinForms.Guna2Button();
            txtPesquisar = new TextBox();
            lblNome = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)datagridPrincipal).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackgroundImage = Properties.Resources.ChatGPT_Image_21_de_mai__de_2025__23_15_35;
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Controls.Add(lblNome);
            panel1.Controls.Add(Atulizar);
            panel1.Controls.Add(datagridPrincipal);
            panel1.Controls.Add(btnDeslogar);
            panel1.Controls.Add(BtnExcluir);
            panel1.Controls.Add(BtnEditar);
            panel1.Controls.Add(btnAdiconarCarros);
            panel1.Controls.Add(txtPesquisar);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 419);
            panel1.TabIndex = 0;
            // 
            // Atulizar
            // 
            Atulizar.BackColor = Color.Transparent;
            Atulizar.BorderRadius = 6;
            Atulizar.CustomizableEdges = customizableEdges1;
            Atulizar.DisabledState.BorderColor = Color.DarkGray;
            Atulizar.DisabledState.CustomBorderColor = Color.DarkGray;
            Atulizar.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            Atulizar.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            Atulizar.Font = new Font("Segoe UI", 9F);
            Atulizar.ForeColor = Color.White;
            Atulizar.Location = new Point(18, 51);
            Atulizar.Name = "Atulizar";
            Atulizar.ShadowDecoration.CustomizableEdges = customizableEdges2;
            Atulizar.Size = new Size(118, 24);
            Atulizar.TabIndex = 8;
            Atulizar.Text = "Atualizar";
            Atulizar.Click += Atulizar_Click;
            // 
            // datagridPrincipal
            // 
            datagridPrincipal.AllowUserToAddRows = false;
            datagridPrincipal.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            datagridPrincipal.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            datagridPrincipal.Location = new Point(18, 81);
            datagridPrincipal.Name = "datagridPrincipal";
            datagridPrincipal.Size = new Size(763, 220);
            datagridPrincipal.TabIndex = 7;
            datagridPrincipal.CellContentClick += datagridPrincipal_CellContentClick_1;
            // 
            // btnDeslogar
            // 
            btnDeslogar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeslogar.BackColor = Color.Transparent;
            btnDeslogar.Cursor = Cursors.Hand;
            btnDeslogar.Image = Properties.Resources.images1;
            btnDeslogar.ImageAlign = ContentAlignment.MiddleLeft;
            btnDeslogar.Location = new Point(680, 21);
            btnDeslogar.Name = "btnDeslogar";
            btnDeslogar.Size = new Size(96, 23);
            btnDeslogar.TabIndex = 6;
            btnDeslogar.Text = "Deslogar";
            btnDeslogar.TextAlign = ContentAlignment.MiddleRight;
            btnDeslogar.UseVisualStyleBackColor = false;
            btnDeslogar.Click += btnDeslogar_Click;
            // 
            // BtnExcluir
            // 
            BtnExcluir.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnExcluir.BackColor = Color.Transparent;
            BtnExcluir.BorderRadius = 6;
            BtnExcluir.CustomizableEdges = customizableEdges3;
            BtnExcluir.DisabledState.BorderColor = Color.DarkGray;
            BtnExcluir.DisabledState.CustomBorderColor = Color.DarkGray;
            BtnExcluir.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            BtnExcluir.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            BtnExcluir.Font = new Font("Segoe UI", 9F);
            BtnExcluir.ForeColor = Color.White;
            BtnExcluir.Location = new Point(640, 333);
            BtnExcluir.Name = "BtnExcluir";
            BtnExcluir.ShadowDecoration.CustomizableEdges = customizableEdges4;
            BtnExcluir.Size = new Size(141, 35);
            BtnExcluir.TabIndex = 4;
            BtnExcluir.Text = "Excluir";
            BtnExcluir.Click += BtnExcluir_Click;
            // 
            // BtnEditar
            // 
            BtnEditar.Anchor = AnchorStyles.Bottom;
            BtnEditar.BackColor = Color.Transparent;
            BtnEditar.BorderRadius = 6;
            BtnEditar.CustomizableEdges = customizableEdges5;
            BtnEditar.DisabledState.BorderColor = Color.DarkGray;
            BtnEditar.DisabledState.CustomBorderColor = Color.DarkGray;
            BtnEditar.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            BtnEditar.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            BtnEditar.Font = new Font("Segoe UI", 9F);
            BtnEditar.ForeColor = Color.White;
            BtnEditar.Location = new Point(299, 333);
            BtnEditar.Name = "BtnEditar";
            BtnEditar.ShadowDecoration.CustomizableEdges = customizableEdges6;
            BtnEditar.Size = new Size(145, 35);
            BtnEditar.TabIndex = 3;
            BtnEditar.Text = "Editar";
            BtnEditar.Click += BtnEditar_Click;
            // 
            // btnAdiconarCarros
            // 
            btnAdiconarCarros.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAdiconarCarros.BackColor = Color.Transparent;
            btnAdiconarCarros.BorderRadius = 6;
            btnAdiconarCarros.CustomizableEdges = customizableEdges7;
            btnAdiconarCarros.DisabledState.BorderColor = Color.DarkGray;
            btnAdiconarCarros.DisabledState.CustomBorderColor = Color.DarkGray;
            btnAdiconarCarros.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnAdiconarCarros.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnAdiconarCarros.Font = new Font("Segoe UI", 9F);
            btnAdiconarCarros.ForeColor = Color.White;
            btnAdiconarCarros.Location = new Point(47, 333);
            btnAdiconarCarros.Name = "btnAdiconarCarros";
            btnAdiconarCarros.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnAdiconarCarros.Size = new Size(116, 35);
            btnAdiconarCarros.TabIndex = 2;
            btnAdiconarCarros.Text = "Adicionar carros";
            btnAdiconarCarros.Click += btnAdiconarCarros_Click;
            // 
            // txtPesquisar
            // 
            txtPesquisar.Anchor = AnchorStyles.Top;
            txtPesquisar.Location = new Point(280, 21);
            txtPesquisar.Name = "txtPesquisar";
            txtPesquisar.PlaceholderText = "Pesquisar carro:";
            txtPesquisar.Size = new Size(277, 23);
            txtPesquisar.TabIndex = 1;
            txtPesquisar.TextChanged += textBox1_TextChanged;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.BackColor = Color.Transparent;
            lblNome.ForeColor = Color.White;
            lblNome.Location = new Point(18, 21);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(38, 15);
            lblNome.TabIndex = 9;
            lblNome.Text = "label1";
            lblNome.Click += lblNome_Click;
            // 
            // Principal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            BackgroundImageLayout = ImageLayout.Stretch;
            Controls.Add(panel1);
            Name = "Principal";
            Size = new Size(800, 419);
            Load += Principal_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)datagridPrincipal).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Guna.UI2.WinForms.Guna2Button btnAdiconarCarros;
        private TextBox txtPesquisar;
        private Guna.UI2.WinForms.Guna2Button BtnExcluir;
        private Guna.UI2.WinForms.Guna2Button BtnEditar;
        private Button btnDeslogar;
        private DataGridView datagridPrincipal;
        private Guna.UI2.WinForms.Guna2Button Atulizar;
        private Label lblNome;
    }
}

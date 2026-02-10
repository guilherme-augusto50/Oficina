namespace Oficina
{
    partial class Adicionarcarros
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
            txtCarro = new TextBox();
            txtPlaca = new TextBox();
            txtModelo = new TextBox();
            txtCor = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtAno = new MaskedTextBox();
            txtDescriçao = new TextBox();
            lblDescriçao = new Label();
            btnAdicionar = new Guna.UI2.WinForms.Guna2Button();
            SuspendLayout();
            // 
            // txtCarro
            // 
            txtCarro.Location = new Point(34, 47);
            txtCarro.Name = "txtCarro";
            txtCarro.Size = new Size(155, 23);
            txtCarro.TabIndex = 0;
            // 
            // txtPlaca
            // 
            txtPlaca.Location = new Point(195, 47);
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(155, 23);
            txtPlaca.TabIndex = 2;
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(356, 47);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(183, 23);
            txtModelo.TabIndex = 4;
            // 
            // txtCor
            // 
            txtCor.Location = new Point(34, 114);
            txtCor.Name = "txtCor";
            txtCor.Size = new Size(155, 23);
            txtCor.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 29);
            label1.Name = "label1";
            label1.Size = new Size(36, 15);
            label1.TabIndex = 9;
            label1.Text = "Carro";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(195, 29);
            label2.Name = "label2";
            label2.Size = new Size(35, 15);
            label2.TabIndex = 10;
            label2.Text = "Placa";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(356, 29);
            label3.Name = "label3";
            label3.Size = new Size(48, 15);
            label3.TabIndex = 11;
            label3.Text = "Modelo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(405, 90);
            label4.Name = "label4";
            label4.Size = new Size(29, 15);
            label4.TabIndex = 12;
            label4.Text = "Ano";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(34, 90);
            label5.Name = "label5";
            label5.Size = new Size(26, 15);
            label5.TabIndex = 13;
            label5.Text = "Cor";
            // 
            // txtAno
            // 
            txtAno.Location = new Point(398, 114);
            txtAno.Mask = "0000";
            txtAno.Name = "txtAno";
            txtAno.Size = new Size(36, 23);
            txtAno.TabIndex = 16;
            // 
            // txtDescriçao
            // 
            txtDescriçao.Location = new Point(34, 173);
            txtDescriçao.Multiline = true;
            txtDescriçao.Name = "txtDescriçao";
            txtDescriçao.Size = new Size(261, 140);
            txtDescriçao.TabIndex = 17;
            // 
            // lblDescriçao
            // 
            lblDescriçao.AutoSize = true;
            lblDescriçao.Location = new Point(37, 155);
            lblDescriçao.Name = "lblDescriçao";
            lblDescriçao.Size = new Size(105, 15);
            lblDescriçao.TabIndex = 18;
            lblDescriçao.Text = "Descriçao/Servirço";
            // 
            // btnAdicionar
            // 
            btnAdicionar.BorderRadius = 6;
            btnAdicionar.CustomizableEdges = customizableEdges3;
            btnAdicionar.DisabledState.BorderColor = Color.DarkGray;
            btnAdicionar.DisabledState.CustomBorderColor = Color.DarkGray;
            btnAdicionar.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnAdicionar.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnAdicionar.Font = new Font("Segoe UI", 9F);
            btnAdicionar.ForeColor = Color.White;
            btnAdicionar.Location = new Point(344, 238);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnAdicionar.Size = new Size(135, 39);
            btnAdicionar.TabIndex = 8;
            btnAdicionar.Text = "Adicionar";
            btnAdicionar.Click += guna2Button1_Click;
            // 
            // Adicionarcarros
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.AppWorkspace;
            Controls.Add(lblDescriçao);
            Controls.Add(txtDescriçao);
            Controls.Add(txtAno);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnAdicionar);
            Controls.Add(txtCor);
            Controls.Add(txtModelo);
            Controls.Add(txtPlaca);
            Controls.Add(txtCarro);
            Name = "Adicionarcarros";
            Size = new Size(562, 361);
            Load += Adicionarcarros_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCarro;
        private TextBox txtPlaca;
        private TextBox txtModelo;
        private TextBox txtCor;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private MaskedTextBox txtAno;
        private TextBox txtDescriçao;
        private Label lblDescriçao;
        private Guna.UI2.WinForms.Guna2Button btnAdicionar;
    }
}

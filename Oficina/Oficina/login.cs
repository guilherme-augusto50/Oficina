using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Oficina
{
    public partial class login : UserControl
    {
        public login()
        {
            InitializeComponent();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            txtSenha.UseSystemPasswordChar = !txtSenha.UseSystemPasswordChar;
            if (txtSenha.UseSystemPasswordChar)
            {
                pictureBox3.Image = Properties.Resources.eye_off;
            }
            else
            {
                pictureBox3.Image = Properties.Resources.eye_icon_png_13;
            }
        }

        private void login_Load(object sender, EventArgs e)
        {
            txtSenha.UseSystemPasswordChar = true;
            pictureBox3.Image = Properties.Resources.eye_off;
        }

        private void linkCadastrar_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var Cadastro = new Cadastro_Mecanico();
            panel1.Controls.Clear();
            panel1.Controls.Add(Cadastro);
            Cadastro.Dock = DockStyle.Fill;
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtSenha.Text))
                {
                    MessageBox.Show("Por favor, preencha todos os campos.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else if (!database.verificarEmail(txtEmail.Text))
                {
                    MessageBox.Show("Por favor, insira um email válido.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    Mecanicos mecanicos = new Mecanicos()
                    {
                        Email = txtEmail.Text,
                        Senha = txtSenha.Text
                    };
                    database db = new database();
                    if (db.LoginMecanico(mecanicos))
                    {
                        //MessageBox.Show("Login realizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        var formPrincipal = new FormPrincipal(mecanicos.Name, mecanicos.ID);
                        formPrincipal.Show();
                        this.FindForm().Hide();
                    }
                    else
                    {
                        MessageBox.Show("Email ou senha incorretos.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao fazer login " + ex.Message);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var esquecisenha = new Esqueceu_senha();
            panel1.Controls.Clear();
            panel1.Controls.Add(esquecisenha);
            esquecisenha.Dock = DockStyle.Fill;
        }
    }
}

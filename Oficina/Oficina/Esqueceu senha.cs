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
    public partial class Esqueceu_senha : UserControl
    {
        public Esqueceu_senha()
        {
            InitializeComponent();
        }

        private void btnRedefinirSenha_Click(object sender, EventArgs e)
        {
            try
            {
                database db = new database();
                Mecanicos mecanicos = new Mecanicos();
                string email = txtEmail.Text;
                string senha = txtSenha.Text;

                if (txtEmail.Text.Equals("") || txtSenha.Text.Equals(""))
                {
                    MessageBox.Show("Por favor, preencha todos os campos.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    bool resultado = db.RedefinirSenha(email, senha);
                    if (resultado)
                    {
                        // MessageBox.Show("Senha redefinida com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        var loginForm = new login();
                        panel1.Controls.Clear();
                        panel1.Controls.Add(loginForm);
                        loginForm.Dock = DockStyle.Fill;

                    }
                    else
                    {
                        //MessageBox.Show("Erro ao redefinir a senha. Verifique o email informado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao redefinir a senha: " + ex.Message);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var loginForm = new login();
            panel1.Controls.Clear();
            panel1.Controls.Add(loginForm);
            loginForm.Dock = DockStyle.Fill;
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

        private void Esqueceu_senha_Load(object sender, EventArgs e)
        {
            txtSenha.UseSystemPasswordChar = true;
            pictureBox3.Image = Properties.Resources.eye_off;
        }
    }
}

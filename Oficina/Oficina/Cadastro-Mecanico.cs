using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;

namespace Oficina
{
    public partial class Cadastro_Mecanico : UserControl
    {
        public Cadastro_Mecanico()
        {
            InitializeComponent();
        }

        private void linkCadastrar_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var login = new login();
            panel1.Controls.Clear();
            panel1.Controls.Add(login);
            login.Dock = DockStyle.Fill;
        }

        private void guna2CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (guna2CheckBox1.Checked)
                {
                    txtSenha.UseSystemPasswordChar = false;
                }
                else
                {
                    txtSenha.UseSystemPasswordChar = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao msotrar senha " + ex.Message);
            }
        }

        private void Cadastro_Mecanico_Load(object sender, EventArgs e)
        {
            txtSenha.UseSystemPasswordChar = true;
        }

        private void btnCadastro_Click(object sender, EventArgs e)
        {
            try
            {
                database db = new database();
                if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtSenha.Text))
                {
                    MessageBox.Show("Por favor, preencha todos os campos.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else if (!database.verificarEmail(txtEmail.Text))
                {
                    MessageBox.Show("Por favor, insira um email válido.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
               else if (database.verificarEmailExistente(txtEmail.Text))
                {
                    MessageBox.Show("Este email já está cadastrado. Por favor, use outro email.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    Mecanicos mecanico = new Mecanicos()
                    {
                        Name = txtNome.Text,
                        Email = txtEmail.Text,
                        Senha = txtSenha.Text
                    };
                    db.InserirMecanico(mecanico);

                    var login = new login();
                    panel1.Controls.Clear();
                    panel1.Controls.Add(login);
                    login.Dock = DockStyle.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar no banco " + ex.Message);
            }
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

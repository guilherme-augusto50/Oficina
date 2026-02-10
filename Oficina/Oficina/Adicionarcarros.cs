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
    public partial class Adicionarcarros : UserControl
    {
        public event EventHandler CarroAdicionado; // Evento para notificar quando um carro é adicionado

        int id;
        string nomeUsuario;
        public Adicionarcarros(int id, string nomeUsuario)
        {
            InitializeComponent();
            this.id = id;
            this.nomeUsuario = nomeUsuario;
        }

        private void Adicionarcarros_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCarro.Text) || string.IsNullOrWhiteSpace(txtPlaca.Text) ||
                    string.IsNullOrWhiteSpace(txtModelo.Text) || string.IsNullOrWhiteSpace(txtAno.Text) ||
                    string.IsNullOrWhiteSpace(txtCor.Text) || string.IsNullOrWhiteSpace(txtDescriçao.Text))
                {
                    MessageBox.Show("Por favor, preencha todos os campos.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else if (txtAno.Text.Length != 4 || !int.TryParse(txtAno.Text, out _))
                {
                    MessageBox.Show("Por favor, insira um ano válido com 4 dígitos.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else if (txtPlaca.Text.Length < 7 || txtPlaca.Text.Length > 8)
                {
                    MessageBox.Show("Por favor, insira uma placa válida (7 ou 8 caracteres).", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    Carros carro = new Carros();
                    carro.Carro = txtCarro.Text;
                    carro.Placa = txtPlaca.Text;
                    carro.Modelo = txtModelo.Text;
                    carro.Ano = txtAno.Text;
                    carro.Cor = txtCor.Text;
                    carro.Servico = txtDescriçao.Text;

                    carro.Mecanico_id = this.id;   // ID do mecânico logado


                    carro.inserirCarros();
                    MessageBox.Show("Carro adicionado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Principal principalForm = new Principal(id, nomeUsuario);
                    principalForm.atualizarGrid(); // Atualiza a lista de carros no formulário principal

                    CarroAdicionado?.Invoke(this, EventArgs.Empty); // Dispara o evento para notificar que um carro foi adicionado
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message, "erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

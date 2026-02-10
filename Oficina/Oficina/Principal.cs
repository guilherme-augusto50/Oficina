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
    public partial class Principal : UserControl
    {
        string nomeUsuario;
        int id; 
        public Principal(int id, string nomeUsuario)
        {
            InitializeComponent();
            this.nomeUsuario = nomeUsuario;
            this.id = id;
        }

        public DataTable atualizarGrid()
        {
            try
            {
                var Carros = new Carros();
                Carros.Mecanico_id = id;
                DataTable dt = Carros.visualizarcarros(id);
                datagridPrincipal.DataSource = dt;

                if (dt != null && dt.Columns.Contains("mecanico_id"))
                    datagridPrincipal.Columns["mecanico_id"].Visible = false;

                datagridPrincipal.AllowUserToAddRows = false;

                return dt;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao carregar carros " + ex.Message);
                return null;
            }
        }

        private void btnAdiconarCarros_Click(object sender, EventArgs e)
        {
            using (var adicionar = new Adicionar(id, nomeUsuario))
            {
                var result = adicionar.ShowDialog();
                if (result == DialogResult.OK)
                {
                    // Recarregar os dados no DataGridView após adicionar um carro
                    try
                    {
                        var Carros = new Carros();
                        Carros.Mecanico_id = id;
                        DataTable carroslist = atualizarGrid();
                        datagridPrincipal.DataSource = carroslist;
                        if (carroslist != null && carroslist.Columns.Contains("mecanico_id"))
                            datagridPrincipal.Columns["mecanico_id"].Visible = false;
                        datagridPrincipal.AllowUserToAddRows = false;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Erro ao caregar carros " + ex.Message);
                    }
                }
            }
        }
        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Principal_Load(object sender, EventArgs e)
        {
            try
            {
                lblNome.Text = nomeUsuario;
                Adicionarcarros ad = new Adicionarcarros(id, nomeUsuario);
                ad.CarroAdicionado += (s, e) =>
                {
                    atualizarGrid(); // sua função que recarrega os dados no DataGridView
                };
                var Carros = new Carros();
                Carros.Mecanico_id = id;
                DataTable carroslist = atualizarGrid();

                datagridPrincipal.DataSource = carroslist;

                if (carroslist != null && carroslist.Columns.Contains("mecanico_id"))
                    datagridPrincipal.Columns["mecanico_id"].Visible = false;

                datagridPrincipal.AllowUserToAddRows = false;
                datagridPrincipal.Columns["id"].Visible = false;
                datagridPrincipal.AutoResizeColumns();
                datagridPrincipal.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                datagridPrincipal.Columns["servico"].HeaderText = "Seviços";
                datagridPrincipal.Columns["carro"].HeaderText = "Carro";
                datagridPrincipal.Columns["placa"].HeaderText = "Placa";
                datagridPrincipal.Columns["modelo"].HeaderText = "Modelo";
                datagridPrincipal.Columns["ano"].HeaderText = "Ano";
                datagridPrincipal.Columns["cor"].HeaderText = "Cor";
                datagridPrincipal.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                datagridPrincipal.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                datagridPrincipal.RowHeadersVisible = false;

            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao caregar carros " + ex.Message);
            }
        }

        private void btnDeslogar_Click(object sender, EventArgs e)
        {
            var Form1 = new Lg();
            Form1.Show();
            this.FindForm().Hide();
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            try
            {

                var resultado = MessageBox.Show("Deseja editar o carro?.", "Atenção", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);

                if (resultado == DialogResult.Yes)
                {
                    if (datagridPrincipal.CurrentRow != null)
                    {
                        var carro = new Carros();
                        carro.ID = Convert.ToInt32(datagridPrincipal.CurrentRow.Cells["id"].Value);
                        carro.Carro = datagridPrincipal.CurrentRow.Cells["carro"].Value?.ToString();
                        carro.Placa = datagridPrincipal.CurrentRow.Cells["placa"].Value?.ToString();
                        carro.Modelo = datagridPrincipal.CurrentRow.Cells["modelo"].Value?.ToString();
                        carro.Ano = datagridPrincipal.CurrentRow.Cells["ano"].Value?.ToString();
                        carro.Cor = datagridPrincipal.CurrentRow.Cells["cor"].Value?.ToString();
                        carro.Servico = datagridPrincipal.CurrentRow.Cells["servico"].Value?.ToString();

                        carro.editarcarros();
                        MessageBox.Show("Carro editado com sucesso!", "sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Recarregar os dados no DataGridView
                        var Carros = new Carros();
                        carro.Mecanico_id = id;
                        DataTable carroslist = atualizarGrid();


                    }
                    else
                    {
                        MessageBox.Show("Selecione um carro para editar.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                    }
                }
                else
                {
                    if (resultado == DialogResult.No)
                    {
                        MessageBox.Show("Edição cancelada.", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao editar carro " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void datagridPrincipal_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void datagridPrincipal_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Atulizar_Click(object sender, EventArgs e)
        {
            atualizarGrid();
        }

        private void BtnExcluir_Click(object sender, EventArgs e)
        {
            try
            {
                if (datagridPrincipal.CurrentRow != null)
                {
                    var resultado = MessageBox.Show("Deseja excluir o carro?.", "Atenção", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
                    if (resultado == DialogResult.Yes)
                    {
                        var carro = new Carros();
                        carro.ID = Convert.ToInt32(datagridPrincipal.CurrentRow.Cells["id"].Value);
                        carro.excluircarros(carro.ID);
                        MessageBox.Show("Carro excluído com sucesso!", "sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        // Recarregar os dados no DataGridView
                        var Carros = new Carros();
                        carro.Mecanico_id = id;
                        DataTable carroslist = atualizarGrid();
                    }
                    else
                    {
                        if (resultado == DialogResult.No)
                        {
                            MessageBox.Show("Exclusão cancelada.", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao excluir carro " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            Carros carro = new Carros();
            carro.Mecanico_id = id;
            datagridPrincipal.DataSource = carro.listarpornome(id, txtPesquisar.Text);
        }

        private void lblNome_Click(object sender, EventArgs e)
        {

        }


        //fazer testes 
        //Ver oq poder fazer para melhorar o codigo/sistema
        //subir para o github
    }
}

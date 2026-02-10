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
    public partial class Adicionar : Form
    {
        int id;
        string nomeUsuario;
        public Adicionar(int id, string nomeUsuario)
        {
            InitializeComponent();
            this.id = id;
            this.nomeUsuario = nomeUsuario;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Adicionar_Load(object sender, EventArgs e)
        {
            var adicionar = new Adicionarcarros(id, nomeUsuario);
            panel1.Controls.Clear();
            panel1.Controls.Add(adicionar);
            adicionar.Dock = DockStyle.Fill;
        }

        private void Adicionar_FormClosing(object sender, FormClosingEventArgs e)
        {
            Principal principal = new Principal(id, nomeUsuario);
            principal.atualizarGrid();
        }

        private void Adicionar_FormClosed(object sender, FormClosedEventArgs e)
        {
            Principal principal = new Principal(id, nomeUsuario);
            principal.atualizarGrid();
        }
    }
}

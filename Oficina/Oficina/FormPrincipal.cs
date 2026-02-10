using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Oficina
{
    public partial class FormPrincipal : Form
    {
        string nomeUsuario;
        int id;
        public FormPrincipal(string nomeUsuario, int id)
        {
            InitializeComponent();
            this.nomeUsuario = nomeUsuario;
            this.id = id;
        }
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern bool SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            try
            {
                if (WindowState == FormWindowState.Maximized)
                {
                    this.WindowState = FormWindowState.Normal;
                    pictureBox3.Image = Properties.Resources.tela_cheia_11;
                }
                else
                {
                    this.WindowState = FormWindowState.Maximized;
                    pictureBox3.Image = Properties.Resources.tela_cheia_2;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Erro ao redimensionar a tela!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            var principal = new Principal(id, nomeUsuario);
            panel1.Controls.Clear();
            panel1.Controls.Add(principal);
            principal.Dock = DockStyle.Fill;
        }

        private void FormPrincipal_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblNomeUsuario_Click(object sender, EventArgs e)
        {

        }
    }
}

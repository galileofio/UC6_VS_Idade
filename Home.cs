using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace idade
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void idadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 tela = new Form1();
            tela.Show();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void modulo1ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void parImparToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 tela = new Form2();
            tela.Show();
        }

        private void tabuadaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 tela = new Form3();
            tela.Show();
        }

        private void Home_Load(object sender, EventArgs e)
        {

        }

        private void cadastroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormCadastro tela = new FormCadastro();
            tela.ShowDialog();
        }

        private void semImagemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.BackgroundImage = null;
        }

        private void rJToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BackgroundImage = Image.FromFile(@"C:\Users\edvaldo.asilva4\Documents\Edvaldo Aleixo\UC6\C#\idade\img_rj.jpg");
            BackgroundImageLayout = ImageLayout.Stretch; // ou Zoom, Center, etc.
        }

        private void sPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BackgroundImage = Image.FromFile(@"C:\Users\edvaldo.asilva4\Documents\EdvaldoAleixo\UC6\C#\idade\img_sp.jpg");
            BackgroundImageLayout = ImageLayout.Stretch; // ou Zoom, Center, etc.
        }

        private void convocaçãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Convocacao tela = new Convocacao();
            tela.Show();
        }

        private void análiseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Desempenho tela = new Desempenho();
            tela.Show();
        }
    }
}

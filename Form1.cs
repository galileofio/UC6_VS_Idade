using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace idade
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {


            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Digite um Numero!", "AVISO!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            int idade;

            if (!int.TryParse(textBox1.Text, out idade))
            {
                MessageBox.Show("Digite uma idade válida!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox1.Clear();
                textBox1.Focus();
                return;
            }

            //String maiormenor;

            //if (idade < 18)
            //{
            //    maiormenor = "Menor de Idade"
            //}
            //else
            //{
            //    maiormenor = "Maior de Idade"
            //}


            string classificacao;

            if (idade <= 12)
                classificacao = "Criança";
            else if (idade <= 17)
                classificacao = "Adolescente";
            else if (idade <= 59)
                classificacao = "Adulto";
            else
                classificacao = "Idoso";

            string estado = "";

            if (radioButton1.Checked)
            {
                estado = "São Paulo!";
                pictureBox1.Image = Image.FromFile(@"C:\Users\edvaldo.asilva4\Documents\Edvaldo Aleixo\UC6\C#\idade\img_sp.jpg");
                
            }
            else if (radioButton2.Checked)
            {
                estado = "Rio de Janeiro!";
                pictureBox1.Image = Image.FromFile(@"C:\Users\edvaldo.asilva4\Documents\Edvaldo Aleixo\UC6\C#\idade\img_rj.jpg");
                
            }
            else
            {
                MessageBox.Show("Selecione um estado!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }


            label2.Text = classificacao;
            label4.Text = "Você tem " + textBox1.Text + " anos e mora em(no) " + estado;
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            label2.Text = "";
            label4.Text = "";
            pictureBox1.Image = null;
            textBox1.Focus();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sair da Aplicação?", "AVISO!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            Close();

        }
    }
}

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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {

                MessageBox.Show("Digite um Numero!", "AVISO!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;

            }

            int num;

            if (!int.TryParse(textBox1.Text, out num))
            {
                MessageBox.Show("Digite um Número Válido!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox1.Clear();
                textBox1.Focus();
                return;
            }

            //string texto = "";
            for (int i = 0; i <= 10; i++)
            {



                //texto += $"{num} x {i} = {num*i} \r\n";
                //textBox2.Text = texto;
                int cont = num * i;
                textBox2.Text += ($"{num} x {i} = {cont}\r\n");
                //textBox2.Focus();
            }
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox1.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

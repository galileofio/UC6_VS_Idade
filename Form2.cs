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
    public partial class Form2 : Form
    {
        public Form2()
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
                MessageBox.Show("Digite um Numero válido!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox1.Clear();
                textBox1.Focus();
                return;
            }

            if (num % 2 == 0)
            {
                label2.Text = "O número " + num + " é PAR!";
                
            }
            else
            {
                label2.Text = "O número " + num + " é IMPAR!";
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            label2.Text = "";
            textBox1.Focus();
        }
    }
}

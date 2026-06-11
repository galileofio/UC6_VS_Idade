using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace idade
{
    public partial class Convocacao : Form
    {
        public Convocacao()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            VerificaFormulario();
        }

        private void Convocacao_Load(object sender, EventArgs e)
        {
            //carregar lista
            cbPosicao.Items.Add("Goleiro");
            cbPosicao.Items.Add("Defensor");
            cbPosicao.Items.Add("Meio Campista");
            cbPosicao.Items.Add("Atacante");

            //situacao dos botoes
            btnConvocar.Enabled = false;
            btnEspera.Enabled = false;
        }
        private void VerificaFormulario()
        {
            int idade;

            bool nomeOk = !String.IsNullOrWhiteSpace(txtNomeJogador.Text);
            bool idadeOk = int.TryParse(nudIdade.Text, out idade);
            bool posicaoOk = cbPosicao.SelectedIndex != -1;

            if (nomeOk && idadeOk && posicaoOk)
            {
                btnConvocar.Enabled = true;
                btnEspera.Enabled = true;
            }
            else
            {
                btnConvocar.Enabled = false;
                btnEspera.Enabled = false;
            }
        }

        private void LimpaCampos()
        {
            txtNomeJogador.Clear();
            //nudIdade.Text = string.Empty;
            nudIdade.Value = 16;
            //cbPosicao.SelectedIndex == -1;
            cbPosicao.SelectedIndex = -1;
            txtNomeJogador.Focus();
        }


        private void txtNomeJogador_TextChanged(object sender, EventArgs e)
        {
            VerificaFormulario();
        }

        private void nudIdade_ValueChanged(object sender, EventArgs e)
        {
            VerificaFormulario();
        }



        private void btnLimpar_Click(object sender, EventArgs e)
        {
                        
        }

        private bool JogadorApto(int idade, string posicao)
        {
            // Goleiro minimo 20 anos; Jogador minimo 16 anos;
            if (posicao == "Goleiro")
            {
                return idade >= 20;
            }
            else
            {
                return idade >= 16;
            }
        }

        private void btnConvocar_Click(object sender, EventArgs e)
        {

            // precisa declarar as variaveis: nome; idade e posicao
            String nome = txtNomeJogador.Text;
            int idade; 
            
            int.TryParse(nudIdade.Text, out idade);
            string posicao = cbPosicao.Text;
            
            bool apto = JogadorApto(idade, posicao);

            if (apto == true)
            {
                LstConvocar.Items.Add($"{nome} - {idade} anos - {posicao}");
                lblMensagem.Text = "O Jogador " + nome + " esta na Lista de Convocados!";
                //MessageBox.Show("O Jogador "+ nome + " esta na Lista de Convocados!");
                
            }
            else
            {
                MessageBox.Show("Jogador não Convocado - Menor de Idade");
                nudIdade.Text = string.Empty;
                nudIdade.Focus();
                return;
            }
                LimpaCampos();
        }

        private void btnEspera_Click(object sender, EventArgs e)
        {
            // precisa declarar as variaveis: nome; idade e posicao
            String nome = txtNomeJogador.Text;
            int idade;

            int.TryParse(nudIdade.Text, out idade);
            string posicao = cbPosicao.Text;

            bool apto = JogadorApto(idade, posicao);

            if (apto == true)
            {
                LstEspera.Items.Add($"{nome} - {idade} anos - {posicao}");
                lblMensagem.Text = "O Jogador " + nome + " esta na Lista de Espera!";
                //MessageBox.Show("O Jogador "+ nome + " esta na Lista de Convocados!");

            }
            else
            {
                MessageBox.Show("Jogador não Convocado - Menor de Idade");
                nudIdade.Text = string.Empty;
                nudIdade.Focus();
                return;
            }
            LimpaCampos();
        }
    }
}

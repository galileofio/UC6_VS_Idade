using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace idade
{
    public partial class Desempenho : Form
    {
        public Desempenho()
        {
            InitializeComponent();
        }

        private int Pontuacao(int gols, int assistencias)
        {   
            return (gols * 2) + (assistencias * 1);
        }

        private double Media(int pontos, int jogos )
        {
            return pontos / jogos;
        }

        private string Classificacao(double media)
        {
            if (media <= 1)
            {
               return "Ruim";
            }
            else if (media <= 2)
            {
               return "Regular";
            }
            else if (media <= 3)
            {
               return "Bom";
            }
            else
            {
               return "CRAQUE";
            }
        }

        private string Status(double media, int gols)
        {
            if (media >= 2 && gols >= 3)
            {
                return "Convocado";
            }
            else
            {
                return "Não Convocado";
            }
        }

        private void Limpar()
        {
            txtJogador.Text = "";
            txtJogos.Text = "";
            txtAssistencias.Text = "";
            txtGols.Text = "";
            btnDesempenho.Enabled = false;
            txtJogador.Focus();
            
            return;
        }

        private void Desempenho_Load(object sender, EventArgs e)
        {
            btnDesempenho.Enabled = false;
        }

        private void VerificaFormulario()
        {
            int jogos, assistencias, gols;

            bool jogadorOk = !String.IsNullOrWhiteSpace(txtJogador.Text);
            bool jogosOk = int.TryParse(txtJogos.Text, out jogos);
            bool assistenciasOk = int.TryParse(txtAssistencias.Text, out assistencias);
            bool golsOk = int.TryParse(txtGols.Text, out gols);

            if (jogadorOk && jogosOk && assistenciasOk && golsOk)
            {
                btnDesempenho.Enabled = true;                
            }
            else
            {
                btnDesempenho.Enabled = false;                
            }
        }

        private void txtJogador_TextChanged(object sender, EventArgs e)
        {
            VerificaFormulario();
        }

        private void txtJogos_TextChanged(object sender, EventArgs e)
        {
            VerificaFormulario();
        }

        private void txtAssistencias_TextChanged(object sender, EventArgs e)
        {
            VerificaFormulario();
        }
        private void txtGols_TextChanged(object sender, EventArgs e)
        {
            VerificaFormulario();
        }

        private void btnDesempenho_Click(object sender, EventArgs e)
        {
            string jogador = txtJogador.Text;
            int jogos = int.Parse(txtJogos.Text);            
            int assistencias = int.Parse(txtAssistencias.Text);
            int gols = int.Parse(txtGols.Text);

            int pontos = Pontuacao(gols,assistencias);
            double media = Media(pontos, jogos);
            string classficacao = Classificacao(media);
            string status = Status(media,gols);

            //lblExibir.Text = $"Nome: {jogador} | Média: {media:F2} | Classificação: {classificacao} | Status: {status}";

            //lstConvocados.Items.Add($"{jogador} -  Média: {media:F2} - Classificação: {Classificacao} - Status: {status}");

            //lstConvocados.Items.Add($"{jogador} - Jogos: {jogos} - Gols: {gols} - Assist: {assistencias} - Pontos: {pontos} - Média: {media:F2}");

            //Limpar();

            lblExibir.Text = "Pontos: " + pontos + " Media: " + media + " Status: " + status; // "Classificação: " + classficacao ;
        }
    }
}

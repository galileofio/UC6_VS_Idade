using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace idade
{
    public partial class FormCadastro : Form
    {
        public FormCadastro()
        {
            InitializeComponent();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            
        }
        private void Form4_Load(object sender, EventArgs e)
        {
            
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }
        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (txtNome.Text == "")
            {
                txtNome.Text = "Informe o nome completo";
                txtNome.ForeColor = Color.Gray;
            }
        }
        private void txtSenha_Enter(object sender, EventArgs e)
        {
            if (txtSenha.Text == "minimo 6 digitos")
            {
                txtSenha.Text = "";
                txtSenha.ForeColor = Color.Black;
                txtSenha.UseSystemPasswordChar = true;
            }
        }
        private void txtSenha_Leave(object sender, EventArgs e)
        {            

            if (txtSenha.Text == "")
            {                
                txtSenha.Text = "minimo 6 digitos";
                txtSenha.ForeColor = Color.Gray;
                txtSenha.UseSystemPasswordChar = false;
            }

            if (txtSenha.Text.Length < 6)
            {
                MessageBox.Show("A senha deve conter no mínimo 6 dígitos!");
                txtSenha.Text = "minimo 6 digitos";
                txtSenha.ForeColor = Color.Gray;
                txtSenha.UseSystemPasswordChar = false;
                return;
            }

        }
        private void txtConfirmaSenha_Enter(object sender, EventArgs e)
        {
            if (txtConfirmaSenha.Text == "confirme a nova senha")
            {
                txtConfirmaSenha.Text = "";
                txtConfirmaSenha.ForeColor = Color.Black;
                txtConfirmaSenha.UseSystemPasswordChar = true;
            }
        }
        private void txtConfirmaSenha_Leave(object sender, EventArgs e)
        {
            if (txtConfirmaSenha.Text == "")
            {                
                txtConfirmaSenha.Text = "confirme a nova senha";
                txtConfirmaSenha.ForeColor = Color.Gray;
                txtConfirmaSenha.UseSystemPasswordChar = false;
            }

            if (txtConfirmaSenha.Text.Length < 6)
            {
                MessageBox.Show("A senha deve conter no mínimo 6 dígitos!");
                txtConfirmaSenha.Text = "minimo 6 digitos";
                txtConfirmaSenha.ForeColor = Color.Gray;
                txtConfirmaSenha.UseSystemPasswordChar = false;
            }

        }
        private void txtEmail_Enter(object sender, EventArgs e)
        {
            if (txtEmail.Text == "nome@email.com")
            {
                txtEmail.Text = "";
                txtEmail.ForeColor = Color.Black;
            }
        }
        private void txtEmail_Leave(object sender, EventArgs e)
        {          

            if (txtEmail.Text == "")
            {
                txtEmail.Text = "nome@email.com";
                txtEmail.ForeColor = Color.Gray;
            }

            if (txtEmail.Text.Contains("@") && txtEmail.Text.Contains("."))
            {
                //MessageBox.Show("E-mail válido!");
            }
            else
            {
                MessageBox.Show("E-mail inválido!", "AVISO!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Clear();
                txtEmail.Focus();
                lblAstE.Visible = true;
                return;
            }
        }
        private void txtDataNascimento_Enter(object sender, EventArgs e)
        {
            if (txtDataNascimento.Text == "dd/mm/aaaa")
            {
                txtDataNascimento.Text = "";
                txtDataNascimento.ForeColor = Color.Black;                
            }
        }
        private void txtDataNascimento_Leave(object sender, EventArgs e)
        {
            if (txtDataNascimento.Text == "")
            {
                txtDataNascimento.Text = "dd/mm/aaaa";
                txtDataNascimento.ForeColor = Color.Gray;
            }
        }
        private void txtNome_Leave(object sender, EventArgs e)
        {
            if (txtNome.Text == "")
            {
                txtNome.Text = "Informe o nome completo";
                txtNome.ForeColor = Color.Gray;
            }
        }

        private void txtNome_Enter(object sender, EventArgs e)
        {
            if (txtNome.Text == "Informe o nome completo")
            {
                txtNome.Text = "";
                txtNome.ForeColor = Color.Black;
            }
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {

            if (txtNome.Text == "Informe o nome completo")
            {
                MessageBox.Show("Digite seu Nome!", "AVISO!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Clear();
                txtNome.Focus();
                lblAstN.Visible = true;
                return;
            }            

                if (!System.Text.RegularExpressions.Regex.IsMatch(txtNome.Text, @"^[A-Za-zÀ-ÿ]+(?:\s[A-Za-zÀ-ÿ]+)*$"))
            {
                MessageBox.Show("Digite seu Nome!", "AVISO!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Clear();
                txtNome.Focus();
                lblAstN.Visible = true;
                return;
            }
            
            if (txtEmail.Text == "nome@email.com"){

                MessageBox.Show("Digite seu E-mail!", "AVISO!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Clear();
                txtEmail.Focus();
                lblAstE.Visible = true;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Digite seu E-mail!", "AVISO!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Clear();
                txtEmail.Focus();
                lblAstE.Visible = true;
                return;
            }

            DateTime data;

            if (txtDataNascimento.Text == "dd/mm/aaaa")
            {
                MessageBox.Show("Digite sua Data Nascimento!", "AVISO!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDataNascimento.Clear();
                txtDataNascimento.Focus();
                lblAstDN.Visible = true;
                return;
            }

            if (!DateTime.TryParse(txtDataNascimento.Text, out data))
            {
                MessageBox.Show("Data inválida!", "AVISO!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDataNascimento.Clear();
                txtDataNascimento.Focus();
                lblAstDN.Visible = true;
                return;
            }
            
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtDataNascimento.Text,
                @"^(0[1-9]|[12][0-9]|3[01])\/(0[1-9]|1[0-2])\/([0-9]{4})$"))
            {
                MessageBox.Show("Digite sua Data Nascimento!", "AVISO!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDataNascimento.Clear();
                txtDataNascimento.Focus();
                lblAstDN.Visible = true;
                return;
            }

            if (txtSenha.Text == "minimo 6 digito")
            {
                MessageBox.Show("Digite uma Senha!", "AVISO!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSenha.Clear();
                txtSenha.Focus();
                lblAstSen.Visible = true;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                MessageBox.Show("Digite uma Senha!", "AVISO!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSenha.Clear();
                txtSenha.Focus();
                lblAstSen.Visible = true;
                return;
            }

            if (txtConfirmaSenha.Text == "confirme a nova senha")
            {
                MessageBox.Show("Confirme sua Senha!", "AVISO!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmaSenha.Clear();
                txtConfirmaSenha.Focus();
                lblAstConSe.Visible = true;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtConfirmaSenha.Text))
            {
                MessageBox.Show("Confirme sua Senha!", "AVISO!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmaSenha.Clear();
                txtConfirmaSenha.Focus();
                lblAstConSe.Visible = true;
                return;
            }

            if (txtSenha.Text != txtConfirmaSenha.Text)
            {
                MessageBox.Show("Senhas não Conferem!", "AVISO!", MessageBoxButtons.OK, MessageBoxIcon.Warning);                
                txtConfirmaSenha.Clear();
                txtConfirmaSenha.Focus();
                lblAstConSe.Visible = true;

                return;
            }

            if (txtSenha.Text == "minimo 6 digitos")
            {
                txtSenha.Focus();
                return;
            }

            if (txtConfirmaSenha.Text == "confirme a nova senha")
            {
                txtConfirmaSenha.Focus();
                return; 
            }


            MessageBox.Show("Usuário " + txtNome.Text + " Cadastrado!", "Cadastro Concluído!!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtNome.Text = "Informe o nome completo";
            txtEmail.Text = "nome@email.com";
            txtDataNascimento.Text = "dd/mm/aaaa";
            txtSenha.Text = "minimo 6 digito";
            txtConfirmaSenha.Text = "confirme a nova senha";
            txtConfirmaSenha.UseSystemPasswordChar = false;
            txtSenha.UseSystemPasswordChar = false;
            lblAstN.Visible = false;
            lblAstE.Visible = false;
            lblAstDN.Visible = false;
            lblAstSen.Visible = false;
            lblAstConSe.Visible = false;
            txtNome.ForeColor = Color.Gray;
            txtEmail.ForeColor = Color.Gray;
            txtDataNascimento.ForeColor = Color.Gray;
            txtSenha.ForeColor = Color.Gray;
            txtConfirmaSenha.ForeColor= Color.Gray;
            //txtNome.Focus();            
        }

        private void lblConfirmaSenha_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtConfirmaSenha_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

// ForeColor = Color.Black;
// ForeColor = Color.Gray;
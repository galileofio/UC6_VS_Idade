namespace idade
{
    partial class Convocacao
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Convocacao));
            this.lblNomeJogador = new System.Windows.Forms.Label();
            this.txtNomeJogador = new System.Windows.Forms.TextBox();
            this.lblIdade = new System.Windows.Forms.Label();
            this.lblPosicao = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.LstConvocar = new System.Windows.Forms.ListBox();
            this.LstEspera = new System.Windows.Forms.ListBox();
            this.btnConvocar = new System.Windows.Forms.Button();
            this.btnEspera = new System.Windows.Forms.Button();
            this.cbPosicao = new System.Windows.Forms.ComboBox();
            this.nudIdade = new System.Windows.Forms.NumericUpDown();
            this.lblMensagem = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIdade)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNomeJogador
            // 
            this.lblNomeJogador.AutoSize = true;
            this.lblNomeJogador.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomeJogador.ForeColor = System.Drawing.Color.White;
            this.lblNomeJogador.Location = new System.Drawing.Point(13, 56);
            this.lblNomeJogador.Name = "lblNomeJogador";
            this.lblNomeJogador.Size = new System.Drawing.Size(110, 13);
            this.lblNomeJogador.TabIndex = 0;
            this.lblNomeJogador.Text = "Nome do Jogador:";
            // 
            // txtNomeJogador
            // 
            this.txtNomeJogador.Location = new System.Drawing.Point(123, 53);
            this.txtNomeJogador.Name = "txtNomeJogador";
            this.txtNomeJogador.Size = new System.Drawing.Size(193, 20);
            this.txtNomeJogador.TabIndex = 1;
            this.txtNomeJogador.TextChanged += new System.EventHandler(this.txtNomeJogador_TextChanged);
            // 
            // lblIdade
            // 
            this.lblIdade.AutoSize = true;
            this.lblIdade.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIdade.ForeColor = System.Drawing.Color.White;
            this.lblIdade.Location = new System.Drawing.Point(13, 120);
            this.lblIdade.Name = "lblIdade";
            this.lblIdade.Size = new System.Drawing.Size(43, 13);
            this.lblIdade.TabIndex = 2;
            this.lblIdade.Text = "Idade:";
            // 
            // lblPosicao
            // 
            this.lblPosicao.AutoSize = true;
            this.lblPosicao.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPosicao.ForeColor = System.Drawing.Color.White;
            this.lblPosicao.Location = new System.Drawing.Point(13, 178);
            this.lblPosicao.Name = "lblPosicao";
            this.lblPosicao.Size = new System.Drawing.Size(56, 13);
            this.lblPosicao.TabIndex = 3;
            this.lblPosicao.Text = "Posição:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(321, 24);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(172, 186);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // LstConvocar
            // 
            this.LstConvocar.Enabled = false;
            this.LstConvocar.FormattingEnabled = true;
            this.LstConvocar.Location = new System.Drawing.Point(57, 323);
            this.LstConvocar.Name = "LstConvocar";
            this.LstConvocar.Size = new System.Drawing.Size(162, 95);
            this.LstConvocar.TabIndex = 5;
            this.LstConvocar.TabStop = false;
            // 
            // LstEspera
            // 
            this.LstEspera.Enabled = false;
            this.LstEspera.FormattingEnabled = true;
            this.LstEspera.Location = new System.Drawing.Point(267, 323);
            this.LstEspera.Name = "LstEspera";
            this.LstEspera.Size = new System.Drawing.Size(162, 95);
            this.LstEspera.TabIndex = 6;
            this.LstEspera.TabStop = false;
            // 
            // btnConvocar
            // 
            this.btnConvocar.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnConvocar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConvocar.FlatAppearance.BorderSize = 0;
            this.btnConvocar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConvocar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConvocar.ForeColor = System.Drawing.Color.Black;
            this.btnConvocar.Image = ((System.Drawing.Image)(resources.GetObject("btnConvocar.Image")));
            this.btnConvocar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnConvocar.Location = new System.Drawing.Point(57, 280);
            this.btnConvocar.Name = "btnConvocar";
            this.btnConvocar.Size = new System.Drawing.Size(162, 35);
            this.btnConvocar.TabIndex = 4;
            this.btnConvocar.Text = "&Convocar";
            this.btnConvocar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnConvocar.UseVisualStyleBackColor = false;
            this.btnConvocar.Click += new System.EventHandler(this.btnConvocar_Click);
            // 
            // btnEspera
            // 
            this.btnEspera.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnEspera.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEspera.FlatAppearance.BorderSize = 0;
            this.btnEspera.FlatAppearance.MouseDownBackColor = System.Drawing.Color.CornflowerBlue;
            this.btnEspera.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEspera.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEspera.ForeColor = System.Drawing.Color.Black;
            this.btnEspera.Image = ((System.Drawing.Image)(resources.GetObject("btnEspera.Image")));
            this.btnEspera.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnEspera.Location = new System.Drawing.Point(267, 280);
            this.btnEspera.Name = "btnEspera";
            this.btnEspera.Size = new System.Drawing.Size(162, 35);
            this.btnEspera.TabIndex = 5;
            this.btnEspera.Text = "&Espera";
            this.btnEspera.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnEspera.UseVisualStyleBackColor = false;
            this.btnEspera.Click += new System.EventHandler(this.btnEspera_Click);
            // 
            // cbPosicao
            // 
            this.cbPosicao.FormattingEnabled = true;
            this.cbPosicao.Location = new System.Drawing.Point(123, 175);
            this.cbPosicao.Name = "cbPosicao";
            this.cbPosicao.Size = new System.Drawing.Size(121, 21);
            this.cbPosicao.TabIndex = 3;
            this.cbPosicao.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // nudIdade
            // 
            this.nudIdade.Location = new System.Drawing.Point(123, 118);
            this.nudIdade.Maximum = new decimal(new int[] {
            45,
            0,
            0,
            0});
            this.nudIdade.Minimum = new decimal(new int[] {
            16,
            0,
            0,
            0});
            this.nudIdade.Name = "nudIdade";
            this.nudIdade.Size = new System.Drawing.Size(64, 20);
            this.nudIdade.TabIndex = 2;
            this.nudIdade.Value = new decimal(new int[] {
            16,
            0,
            0,
            0});
            this.nudIdade.ValueChanged += new System.EventHandler(this.nudIdade_ValueChanged);
            // 
            // lblMensagem
            // 
            this.lblMensagem.AutoSize = true;
            this.lblMensagem.Font = new System.Drawing.Font("Century Gothic", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMensagem.ForeColor = System.Drawing.Color.White;
            this.lblMensagem.Location = new System.Drawing.Point(54, 244);
            this.lblMensagem.Name = "lblMensagem";
            this.lblMensagem.Size = new System.Drawing.Size(0, 18);
            this.lblMensagem.TabIndex = 7;
            // 
            // Convocacao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(36)))), ((int)(((byte)(48)))));
            this.ClientSize = new System.Drawing.Size(492, 447);
            this.Controls.Add(this.lblMensagem);
            this.Controls.Add(this.nudIdade);
            this.Controls.Add(this.cbPosicao);
            this.Controls.Add(this.btnEspera);
            this.Controls.Add(this.btnConvocar);
            this.Controls.Add(this.LstEspera);
            this.Controls.Add(this.LstConvocar);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblPosicao);
            this.Controls.Add(this.lblIdade);
            this.Controls.Add(this.txtNomeJogador);
            this.Controls.Add(this.lblNomeJogador);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Convocacao";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Convocação";
            this.Load += new System.EventHandler(this.Convocacao_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIdade)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNomeJogador;
        private System.Windows.Forms.TextBox txtNomeJogador;
        private System.Windows.Forms.Label lblIdade;
        private System.Windows.Forms.Label lblPosicao;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ListBox LstConvocar;
        private System.Windows.Forms.ListBox LstEspera;
        private System.Windows.Forms.Button btnConvocar;
        private System.Windows.Forms.Button btnEspera;
        private System.Windows.Forms.ComboBox cbPosicao;
        private System.Windows.Forms.NumericUpDown nudIdade;
        private System.Windows.Forms.Label lblMensagem;
    }
}
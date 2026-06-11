namespace idade
{
    partial class Desempenho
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Desempenho));
            this.lblJogador = new System.Windows.Forms.Label();
            this.txtJogador = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtGols = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtAssistencias = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtJogos = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lstConvocados = new System.Windows.Forms.ListBox();
            this.btnDesempenho = new System.Windows.Forms.Button();
            this.lblExibir = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblJogador
            // 
            this.lblJogador.AutoSize = true;
            this.lblJogador.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJogador.ForeColor = System.Drawing.Color.White;
            this.lblJogador.Location = new System.Drawing.Point(24, 36);
            this.lblJogador.Name = "lblJogador";
            this.lblJogador.Size = new System.Drawing.Size(69, 16);
            this.lblJogador.TabIndex = 0;
            this.lblJogador.Text = "Jogador :";
            // 
            // txtJogador
            // 
            this.txtJogador.Location = new System.Drawing.Point(121, 36);
            this.txtJogador.Name = "txtJogador";
            this.txtJogador.Size = new System.Drawing.Size(113, 20);
            this.txtJogador.TabIndex = 1;
            this.txtJogador.TextChanged += new System.EventHandler(this.txtJogador_TextChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(261, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(211, 195);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // txtGols
            // 
            this.txtGols.Location = new System.Drawing.Point(121, 174);
            this.txtGols.Name = "txtGols";
            this.txtGols.Size = new System.Drawing.Size(35, 20);
            this.txtGols.TabIndex = 4;
            this.txtGols.TextChanged += new System.EventHandler(this.txtGols_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(24, 174);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Gols :";
            // 
            // txtAssistencias
            // 
            this.txtAssistencias.Location = new System.Drawing.Point(121, 131);
            this.txtAssistencias.Name = "txtAssistencias";
            this.txtAssistencias.Size = new System.Drawing.Size(35, 20);
            this.txtAssistencias.TabIndex = 3;
            this.txtAssistencias.TextChanged += new System.EventHandler(this.txtAssistencias_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(24, 131);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Assistencias :";
            // 
            // txtJogos
            // 
            this.txtJogos.Location = new System.Drawing.Point(121, 85);
            this.txtJogos.Name = "txtJogos";
            this.txtJogos.Size = new System.Drawing.Size(35, 20);
            this.txtJogos.TabIndex = 2;
            this.txtJogos.TextChanged += new System.EventHandler(this.txtJogos_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(24, 85);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "Jogos :";
            // 
            // lstConvocados
            // 
            this.lstConvocados.Enabled = false;
            this.lstConvocados.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstConvocados.FormattingEnabled = true;
            this.lstConvocados.ItemHeight = 15;
            this.lstConvocados.Location = new System.Drawing.Point(9, 325);
            this.lstConvocados.Name = "lstConvocados";
            this.lstConvocados.Size = new System.Drawing.Size(463, 79);
            this.lstConvocados.TabIndex = 8;
            // 
            // btnDesempenho
            // 
            this.btnDesempenho.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDesempenho.FlatAppearance.BorderSize = 0;
            this.btnDesempenho.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDesempenho.Font = new System.Drawing.Font("Century Gothic", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDesempenho.ForeColor = System.Drawing.Color.Black;
            this.btnDesempenho.Image = ((System.Drawing.Image)(resources.GetObject("btnDesempenho.Image")));
            this.btnDesempenho.Location = new System.Drawing.Point(121, 268);
            this.btnDesempenho.Name = "btnDesempenho";
            this.btnDesempenho.Size = new System.Drawing.Size(237, 47);
            this.btnDesempenho.TabIndex = 9;
            this.btnDesempenho.Text = "&Calcular Desempenho";
            this.btnDesempenho.UseVisualStyleBackColor = true;
            this.btnDesempenho.Click += new System.EventHandler(this.btnDesempenho_Click);
            // 
            // lblExibir
            // 
            this.lblExibir.AutoSize = true;
            this.lblExibir.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExibir.ForeColor = System.Drawing.Color.White;
            this.lblExibir.Location = new System.Drawing.Point(7, 226);
            this.lblExibir.Name = "lblExibir";
            this.lblExibir.Size = new System.Drawing.Size(0, 16);
            this.lblExibir.TabIndex = 10;
            // 
            // Desempenho
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(36)))), ((int)(((byte)(48)))));
            this.ClientSize = new System.Drawing.Size(484, 416);
            this.Controls.Add(this.lblExibir);
            this.Controls.Add(this.btnDesempenho);
            this.Controls.Add(this.lstConvocados);
            this.Controls.Add(this.txtJogos);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtAssistencias);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtGols);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.txtJogador);
            this.Controls.Add(this.lblJogador);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Desempenho";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Avaliação de Desempenho";
            this.Load += new System.EventHandler(this.Desempenho_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblJogador;
        private System.Windows.Forms.TextBox txtJogador;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox txtGols;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtAssistencias;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtJogos;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ListBox lstConvocados;
        private System.Windows.Forms.Button btnDesempenho;
        private System.Windows.Forms.Label lblExibir;
    }
}
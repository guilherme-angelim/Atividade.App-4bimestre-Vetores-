namespace Atividade.APP_vetor
{
    partial class frmex1vetor
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblresul = new System.Windows.Forms.Label();
            this.lblvalores = new System.Windows.Forms.Label();
            this.btncalcular = new System.Windows.Forms.Button();
            this.btnlimpar = new System.Windows.Forms.Button();
            this.btnvoltar = new System.Windows.Forms.Button();
            this.txtvalores = new System.Windows.Forms.TextBox();
            this.txtresul = new System.Windows.Forms.TextBox();
            this.txtdigit = new System.Windows.Forms.TextBox();
            this.lbldigit = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblresul
            // 
            this.lblresul.AutoSize = true;
            this.lblresul.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblresul.Location = new System.Drawing.Point(26, 121);
            this.lblresul.Name = "lblresul";
            this.lblresul.Size = new System.Drawing.Size(260, 24);
            this.lblresul.TabIndex = 1;
            this.lblresul.Text = "O quadrado de cada número:";
            // 
            // lblvalores
            // 
            this.lblvalores.AutoSize = true;
            this.lblvalores.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblvalores.Location = new System.Drawing.Point(26, 43);
            this.lblvalores.Name = "lblvalores";
            this.lblvalores.Size = new System.Drawing.Size(274, 24);
            this.lblvalores.TabIndex = 3;
            this.lblvalores.Text = "Digite até 15 valores desejados:";
            // 
            // btncalcular
            // 
            this.btncalcular.Location = new System.Drawing.Point(30, 348);
            this.btncalcular.Name = "btncalcular";
            this.btncalcular.Size = new System.Drawing.Size(148, 55);
            this.btncalcular.TabIndex = 4;
            this.btncalcular.Text = "Calcular";
            this.btncalcular.UseVisualStyleBackColor = true;
            this.btncalcular.Click += new System.EventHandler(this.btncalcular_Click);
            // 
            // btnlimpar
            // 
            this.btnlimpar.Location = new System.Drawing.Point(314, 348);
            this.btnlimpar.Name = "btnlimpar";
            this.btnlimpar.Size = new System.Drawing.Size(148, 55);
            this.btnlimpar.TabIndex = 5;
            this.btnlimpar.Text = "Limpar";
            this.btnlimpar.UseVisualStyleBackColor = true;
            this.btnlimpar.Click += new System.EventHandler(this.btnlimpar_Click);
            // 
            // btnvoltar
            // 
            this.btnvoltar.Location = new System.Drawing.Point(622, 348);
            this.btnvoltar.Name = "btnvoltar";
            this.btnvoltar.Size = new System.Drawing.Size(148, 55);
            this.btnvoltar.TabIndex = 6;
            this.btnvoltar.Text = "Voltar";
            this.btnvoltar.UseVisualStyleBackColor = true;
            this.btnvoltar.Click += new System.EventHandler(this.btnvoltar_Click);
            // 
            // txtvalores
            // 
            this.txtvalores.Location = new System.Drawing.Point(336, 48);
            this.txtvalores.Name = "txtvalores";
            this.txtvalores.Size = new System.Drawing.Size(381, 20);
            this.txtvalores.TabIndex = 7;
            // 
            // txtresul
            // 
            this.txtresul.Location = new System.Drawing.Point(336, 126);
            this.txtresul.Multiline = true;
            this.txtresul.Name = "txtresul";
            this.txtresul.ReadOnly = true;
            this.txtresul.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtresul.Size = new System.Drawing.Size(381, 59);
            this.txtresul.TabIndex = 8;
            // 
            // txtdigit
            // 
            this.txtdigit.Location = new System.Drawing.Point(336, 217);
            this.txtdigit.Multiline = true;
            this.txtdigit.Name = "txtdigit";
            this.txtdigit.ReadOnly = true;
            this.txtdigit.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtdigit.Size = new System.Drawing.Size(381, 42);
            this.txtdigit.TabIndex = 9;
            // 
            // lbldigit
            // 
            this.lbldigit.AutoSize = true;
            this.lbldigit.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldigit.Location = new System.Drawing.Point(26, 212);
            this.lbldigit.Name = "lbldigit";
            this.lbldigit.Size = new System.Drawing.Size(159, 24);
            this.lbldigit.TabIndex = 11;
            this.lbldigit.Text = "Valores digitados:";
            // 
            // frmex1vetor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.ControlBox = false;
            this.Controls.Add(this.lbldigit);
            this.Controls.Add(this.txtdigit);
            this.Controls.Add(this.txtresul);
            this.Controls.Add(this.txtvalores);
            this.Controls.Add(this.btnvoltar);
            this.Controls.Add(this.btnlimpar);
            this.Controls.Add(this.btncalcular);
            this.Controls.Add(this.lblvalores);
            this.Controls.Add(this.lblresul);
            this.Name = "frmex1vetor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Exercício 1 - vetor";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblresul;
        private System.Windows.Forms.Label lblvalores;
        private System.Windows.Forms.Button btncalcular;
        private System.Windows.Forms.Button btnlimpar;
        private System.Windows.Forms.Button btnvoltar;
        private System.Windows.Forms.TextBox txtvalores;
        private System.Windows.Forms.TextBox txtresul;
        private System.Windows.Forms.TextBox txtdigit;
        private System.Windows.Forms.Label lbldigit;
    }
}


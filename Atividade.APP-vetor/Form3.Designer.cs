namespace Atividade.APP_vetor
{
    partial class frmex3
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
            this.btnvoltar = new System.Windows.Forms.Button();
            this.btnlimpar = new System.Windows.Forms.Button();
            this.btncalcular = new System.Windows.Forms.Button();
            this.txtvalores = new System.Windows.Forms.TextBox();
            this.lblvalores = new System.Windows.Forms.Label();
            this.lblnega = new System.Windows.Forms.Label();
            this.txtnega = new System.Windows.Forms.TextBox();
            this.lbldigit = new System.Windows.Forms.Label();
            this.txtdigit = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnvoltar
            // 
            this.btnvoltar.Location = new System.Drawing.Point(620, 353);
            this.btnvoltar.Name = "btnvoltar";
            this.btnvoltar.Size = new System.Drawing.Size(148, 55);
            this.btnvoltar.TabIndex = 9;
            this.btnvoltar.Text = "Voltar";
            this.btnvoltar.UseVisualStyleBackColor = true;
            this.btnvoltar.Click += new System.EventHandler(this.btnvoltar_Click);
            // 
            // btnlimpar
            // 
            this.btnlimpar.Location = new System.Drawing.Point(312, 353);
            this.btnlimpar.Name = "btnlimpar";
            this.btnlimpar.Size = new System.Drawing.Size(148, 55);
            this.btnlimpar.TabIndex = 8;
            this.btnlimpar.Text = "Limpar";
            this.btnlimpar.UseVisualStyleBackColor = true;
            this.btnlimpar.Click += new System.EventHandler(this.btnlimpar_Click);
            // 
            // btncalcular
            // 
            this.btncalcular.Location = new System.Drawing.Point(28, 353);
            this.btncalcular.Name = "btncalcular";
            this.btncalcular.Size = new System.Drawing.Size(148, 55);
            this.btncalcular.TabIndex = 7;
            this.btncalcular.Text = "Calcular";
            this.btncalcular.UseVisualStyleBackColor = true;
            this.btncalcular.Click += new System.EventHandler(this.btncalcular_Click);
            // 
            // txtvalores
            // 
            this.txtvalores.Location = new System.Drawing.Point(326, 53);
            this.txtvalores.Name = "txtvalores";
            this.txtvalores.Size = new System.Drawing.Size(344, 20);
            this.txtvalores.TabIndex = 11;
            // 
            // lblvalores
            // 
            this.lblvalores.AutoSize = true;
            this.lblvalores.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblvalores.Location = new System.Drawing.Point(47, 48);
            this.lblvalores.Name = "lblvalores";
            this.lblvalores.Size = new System.Drawing.Size(229, 24);
            this.lblvalores.TabIndex = 12;
            this.lblvalores.Text = "Digite 10 valores positivos:";
            // 
            // lblnega
            // 
            this.lblnega.AutoSize = true;
            this.lblnega.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnega.Location = new System.Drawing.Point(47, 122);
            this.lblnega.Name = "lblnega";
            this.lblnega.Size = new System.Drawing.Size(164, 24);
            this.lblnega.TabIndex = 13;
            this.lblnega.Text = "Valores negativos:";
            // 
            // txtnega
            // 
            this.txtnega.Location = new System.Drawing.Point(326, 107);
            this.txtnega.Multiline = true;
            this.txtnega.Name = "txtnega";
            this.txtnega.ReadOnly = true;
            this.txtnega.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtnega.Size = new System.Drawing.Size(344, 71);
            this.txtnega.TabIndex = 14;
            // 
            // lbldigit
            // 
            this.lbldigit.AutoSize = true;
            this.lbldigit.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldigit.Location = new System.Drawing.Point(47, 241);
            this.lbldigit.Name = "lbldigit";
            this.lbldigit.Size = new System.Drawing.Size(159, 24);
            this.lbldigit.TabIndex = 15;
            this.lbldigit.Text = "Valores digitados:";
            // 
            // txtdigit
            // 
            this.txtdigit.Location = new System.Drawing.Point(326, 221);
            this.txtdigit.Multiline = true;
            this.txtdigit.Name = "txtdigit";
            this.txtdigit.ReadOnly = true;
            this.txtdigit.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtdigit.Size = new System.Drawing.Size(344, 71);
            this.txtdigit.TabIndex = 16;
            // 
            // frmex3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.ControlBox = false;
            this.Controls.Add(this.txtdigit);
            this.Controls.Add(this.lbldigit);
            this.Controls.Add(this.txtnega);
            this.Controls.Add(this.lblnega);
            this.Controls.Add(this.lblvalores);
            this.Controls.Add(this.txtvalores);
            this.Controls.Add(this.btnvoltar);
            this.Controls.Add(this.btnlimpar);
            this.Controls.Add(this.btncalcular);
            this.Name = "frmex3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Exercício 2 - vetor";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnvoltar;
        private System.Windows.Forms.Button btnlimpar;
        private System.Windows.Forms.Button btncalcular;
        private System.Windows.Forms.TextBox txtvalores;
        private System.Windows.Forms.Label lblvalores;
        private System.Windows.Forms.Label lblnega;
        private System.Windows.Forms.TextBox txtnega;
        private System.Windows.Forms.Label lbldigit;
        private System.Windows.Forms.TextBox txtdigit;
    }
}
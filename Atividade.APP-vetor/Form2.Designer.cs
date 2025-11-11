namespace Atividade.APP_vetor
{
    partial class frmmenu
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
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.tsmvetores = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiex1 = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiex2 = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmsair = new System.Windows.Forms.ToolStripMenuItem();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.tsmiex3 = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.statusStrip1.SuspendLayout();
            this.menuStrip2.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Location = new System.Drawing.Point(0, 24);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 428);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(800, 22);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(33, 17);
            this.toolStripStatusLabel1.Text = "1.D.S";
            // 
            // menuStrip2
            // 
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmvetores,
            this.tsmsair});
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(800, 24);
            this.menuStrip2.TabIndex = 2;
            this.menuStrip2.Text = "menuStrip2";
            // 
            // tsmvetores
            // 
            this.tsmvetores.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiex1,
            this.tsmiex2,
            this.tsmiex3});
            this.tsmvetores.Name = "tsmvetores";
            this.tsmvetores.Size = new System.Drawing.Size(138, 20);
            this.tsmvetores.Text = "Exercícios com vetores";
            // 
            // tsmiex1
            // 
            this.tsmiex1.Name = "tsmiex1";
            this.tsmiex1.Size = new System.Drawing.Size(210, 22);
            this.tsmiex1.Text = "Exercício 1 - 15 elementos";
            this.tsmiex1.Click += new System.EventHandler(this.tsmiex1_Click);
            // 
            // tsmiex2
            // 
            this.tsmiex2.Name = "tsmiex2";
            this.tsmiex2.Size = new System.Drawing.Size(210, 22);
            this.tsmiex2.Text = "Exercício 2 - 10 elementos";
            this.tsmiex2.Click += new System.EventHandler(this.tsmiex2_Click);
            // 
            // tsmsair
            // 
            this.tsmsair.Name = "tsmsair";
            this.tsmsair.Size = new System.Drawing.Size(38, 20);
            this.tsmsair.Text = "Sair";
            this.tsmsair.Click += new System.EventHandler(this.tsmsair_Click);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // tsmiex3
            // 
            this.tsmiex3.Name = "tsmiex3";
            this.tsmiex3.Size = new System.Drawing.Size(210, 22);
            this.tsmiex3.Text = "Exercício 3 - 30 elementos";
            this.tsmiex3.Click += new System.EventHandler(this.tsmiex3_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 403);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(328, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "Criado por: Guilherme Ferreira Angelim 1°D.S";
            // 
            // frmmenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.ControlBox = false;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.menuStrip2);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmmenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menu";
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem tsmvetores;
        private System.Windows.Forms.ToolStripMenuItem tsmsair;
        private System.Windows.Forms.ToolStripMenuItem tsmiex1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ToolStripMenuItem tsmiex2;
        private System.Windows.Forms.ToolStripMenuItem tsmiex3;
        private System.Windows.Forms.Label label1;
    }
}
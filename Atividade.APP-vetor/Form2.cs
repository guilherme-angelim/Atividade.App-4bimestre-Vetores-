using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Atividade.APP_vetor
{
    public partial class frmmenu : Form
    {
        public frmmenu()
        {
            InitializeComponent();
        }

        private void tsmsair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void tsmiex1_Click(object sender, EventArgs e)
        {
            Hide();
            frmex1vetor ex1 = new frmex1vetor();
            ex1.Show();
        }

        private void tstimer_Click(object sender, EventArgs e)
        {
  
        }

        private void tsdate_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Interval = 1000;
            timer1.Start();
        }

        private void tsmiex2_Click(object sender, EventArgs e)
        {
            Hide();
            frmex3 ex2 = new frmex3();
            ex2.Show();
        }

        private void tsmiex3_Click(object sender, EventArgs e)
        {
            Hide();
            frmex33 ex33 = new frmex33();
            ex33.Show();
        }
    }
}

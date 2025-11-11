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
    public partial class frmex3 : Form
    {
        public frmex3()
        {
            InitializeComponent();
        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            Hide();
            frmmenu menu = new frmmenu();
            menu.Show();
        }

        int[] A = new int[10];
        int[] B = new int[10];
        int i = 0, x, y=-1;

        private void btncalcular_Click(object sender, EventArgs e)
        {

            if (i < 10)
            {
                x = int.Parse(txtvalores.Text);
                A[i] = x;
                txtdigit.Text = String.Concat(txtdigit.Text, "\r\n", A[i]);
                txtvalores.Clear();
                txtvalores.Focus();
                i++;

                if (i == 10)
                {
                    for (i = 0; i < 10; i++)
                    {
                        B[i] = A[i] * y;
                        txtnega.Text += "\r\n" + B[i];

                        if (i == 9)
                        {
                            btncalcular.Enabled = false;
                        }
                    }
                }
            }
        }

        private void btnlimpar_Click(object sender, EventArgs e)
        {
            txtdigit.Clear();
            txtnega.Clear();
            txtvalores.Clear();
            txtvalores.Focus();
            btncalcular.Enabled = true;
        }
    }
}

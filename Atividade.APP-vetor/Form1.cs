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
    public partial class frmex1vetor : Form
    {
        public frmex1vetor()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnlimpar_Click(object sender, EventArgs e)
        {
            txtresul.Clear();
            txtvalores.Clear();
            txtdigit.Clear();
            txtvalores.Focus();
            btncalcular.Enabled = true;
        }

        int[] A = new int[15];
        int[] B = new int[15];
        int x, i = 0;
        private void btncalcular_Click(object sender, EventArgs e)
        {


            if (i < 15)
            {
                x = int.Parse(txtvalores.Text);
                /*converte o texto digitado em int*/
                A[i] = x;
                txtdigit.Text = String.Concat(txtdigit.Text, "\r\n", A[i]);
                txtvalores.Clear();
                txtvalores.Focus();
                i++;

                if (i == 15)
                {


                    for (i = 0; i < 15; i++)
                    {
                        B[i] = A[i] * A[i];
                        txtresul.Text += "\r\n" + B[i];

                        if (i == 14)
                        {
                            btncalcular.Enabled = false;
                        }
                    }
                }
            }
            }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            Hide();
            frmmenu menu = new frmmenu();
            menu.Show();
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }
    }
}

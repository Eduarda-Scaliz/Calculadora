using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Calculadora;

namespace Calculadora
{
    public partial class tela1 : Form
    {
        public tela1()
        {
            InitializeComponent();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            painel.Text += 1;
        }
		private void btn2_Click_1(object sender, EventArgs e)
		{
			painel.Text += 2;
		}
		
        private void btn3_Click(object sender, EventArgs e)
        {
            painel.Text += 3;
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            painel.Text += 4;
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            painel.Text += 5;
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            painel.Text += 6;
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            painel.Text += 7;
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            painel.Text += 8;
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            painel.Text += 9;
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            painel.Text += 0;
        }

        private void btnApaga_Click(object sender, EventArgs e)
        {
            painel.Text = "";
        }

        private void btnSoma_Click(object sender, EventArgs e)
        {
            painel.Text += "+";
        }

        private void btnSubtrai_Click(object sender, EventArgs e)
        {
            painel.Text += "-";
        }

        private void btnMultiplica_Click(object sender, EventArgs e)
        {
            painel.Text += "X";
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            painel.Text += "/";
        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            string letraA = "";
            string letraB = "";
            char OP = ' ';
            int fimA = 0;
            string conta = painel.Text;
            for (int i = 0; i < conta.Length; i++) 
            { 
                if(conta[i] != '+' && conta[i] != '-' && conta[i] != 'X' && conta[i] != '/')
                {
                    letraA += conta[i];
                }
                else
                {
                    OP = (char)conta[i];
                    fimA = i;
                    i = conta.Length + 1;
                    
                }
            }
            for (int i = fimA; i < conta.Length; i++)
            {
                if (conta[i] != '+' && conta[i] != '-' && conta[i] != 'X' && conta[i] != '/')
                {
                    letraB += conta[i];
                }
            }
            int a = int.Parse(letraA);
            int b = int.Parse(letraB);
            switch (OP)
            {
                case '+':
                    painel.Text = Program.somar(a, b).ToString();
                    break;
                case '-':
                    painel.Text = Program.subtrair(a, b).ToString();
                    break;
                case 'X':
                    painel.Text = Program.multiplicar(a, b).ToString();
                    break;
                case '/':
                    if(b != 0) 
                    {
                        painel.Text = Program.dividir(a, b).ToString();
                    }
                    else painel.Text = "Impossível Realizar";
                    
                    break;

            }
        }
    }
}

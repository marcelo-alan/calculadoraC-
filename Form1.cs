using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class frmCalculadora : Form
    {
        float num1, num2, result;
        string op;

        public frmCalculadora()
        {
            InitializeComponent();
        }

        private void btnSubtraction_Click(object sender, EventArgs e)
        {
            op = btnSubtraction.Text;
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnResult_Click(object sender, EventArgs e)
        {
            num1 = float.Parse(txtNumber1.Text);
            num2 = float.Parse(txtNumber2.Text);

            switch (op)
            {
                case "+":
                    result = num1 + num2;
                    break;
                case "-":
                    result = num1 - num2;
                    break;
                case "*":
                    result = num1 * num2;
                    break;
                case "/":
                    if (num2 != 0)
                        result = num1 / num2;
                    else
                    {
                        MessageBox.Show("Não é possível dividir por zero.");
                        return;
                    }
                    break;
                default:
                    MessageBox.Show("Operação inválida.");
                    return;
            }

            txtResult.Text = result.ToString();

        }

        private void btnDivision_Click(object sender, EventArgs e)
        {
            op = btnDivision.Text;
        }

        private void txtNumber2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            op = btnTimes.Text;
        }

        private void btnSum_Click(object sender, EventArgs e)
        {
            op = btnSum.Text;
        }
    }
}

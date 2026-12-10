using System;
using System.Windows.Forms;

namespace MiPrimeraAplicacion
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSaludo_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hola Chicos de Progra I, bienvenidos a Programacion I");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double num1, num2, resultado;
            num1 = Double.Parse(txtNum1.Text);
            num2 = Double.Parse(txtNum2.Text);
            resultado = 0;

            if (rdbSuma.Checked)
            {
                resultado = num1 + num2;
            }

            if (rdbResta.Checked)
            {
                resultado = num1 - num2;
            }

            if (rdbMultiplicacion.Checked)
            {
                resultado = num1 * num2;
            }

            if (rdbDivision.Checked)
            {
                resultado = num1 / num2;
            }

            if (rdbExponente.Checked)
            {
                resultado = Math.Pow(num1, num2);
            }

            if (rdbRaiz.Checked)
            {
                resultado = Math.Pow(num1, 1 / num2);
            }

            if (rdbFactorial.Checked)
            {
                resultado = 1;
                for (int i = 1; i <= num1; i++)
                {
                    resultado = resultado * i;
                }
            }

            lblRespuesta.Text = "Respuesta: " + Math.Round(resultado, 2).ToString();
        }
    }
}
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

            if (cmbOperacion.SelectedItem.ToString() == "Suma")
            {
                resultado = num1 + num2;
            }

            if (cmbOperacion.SelectedItem.ToString() == "Resta")
            {
                resultado = num1 - num2;
            }

            if (cmbOperacion.SelectedItem.ToString() == "Multiplicacion")
            {
                resultado = num1 * num2;
            }

            if (cmbOperacion.SelectedItem.ToString() == "Division")
            {
                resultado = num1 / num2;
            }

            if (cmbOperacion.SelectedItem.ToString() == "Exponente")
            {
                resultado = Math.Pow(num1, num2);
            }

            if (cmbOperacion.SelectedItem.ToString() == "Raiz")
            {
                resultado = Math.Pow(num1, 1 / num2);
            }

            if (cmbOperacion.SelectedItem.ToString() == "Factorial")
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
},
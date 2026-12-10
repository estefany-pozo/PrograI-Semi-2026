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
            MessageBox.Show("Hola Chicos de Progra I, bienvenidos a Programacion I"); ;
        }
    }
}
using System;
using System.Windows.Forms;

namespace SistemaExpertoSIEM
{
    public partial class Form1 : Form
    {
        private MotorInferencia motor;

        public Form1()
        {
            InitializeComponent();
            motor = new MotorInferencia();
        }

        private void btnInferir_Click(object sender, EventArgs e)
        {
            txtRazonamiento.Clear();
            string objetivo = txtObjetivo.Text.Trim();

            if (string.IsNullOrEmpty(objetivo))
            {
                MessageBox.Show("Por favor, ingresa un objetivo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool resultado = motor.Inferir(objetivo);

            txtRazonamiento.AppendText("=== PROCESO DE INFERENCIA ===\r\n");
            foreach (var paso in motor.Razonamiento)
            {
                txtRazonamiento.AppendText(paso + "\r\n");
            }

            txtRazonamiento.AppendText($"\r\nResultado final: {(resultado ? "✔ Se logró demostrar" : "❌ No se pudo demostrar")} el objetivo '{objetivo}'.");
        }
    }
}

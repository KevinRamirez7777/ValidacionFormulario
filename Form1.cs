using System;
using System.Windows.Forms;

namespace ValidacionFormularioCSharp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnValidar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string edadTexto = txtEdad.Text.Trim();
            int edad;

            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(edadTexto))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(edadTexto, out edad))
            {
                MessageBox.Show("La edad debe ser un número válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (edad < 18)
            {
                MessageBox.Show("Debe tener al menos 18 años para continuar.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Bienvenido {nombre}, acceso permitido.", "Acceso concedido", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtEdad_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtEdad.Text, out _) && txtEdad.Text != "")
            {
                MessageBox.Show("Solo se permiten números en el campo de edad.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEdad.Clear();
            }
        }
    }
}

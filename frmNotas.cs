
 


using System;
using System.Windows.Forms;

namespace AppNotas
{
    public partial class frmNotas : Form
    {
        
        int estudiantes = 0;
        int aprobados = 0;
        int reprobados = 0;
        double sumaPromedios = 0;
        double promedioMayor = 0;

        public frmNotas()
        {
            InitializeComponent();
        }

        
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            
            if (!CamposValidos())
            {
                MessageBox.Show("Hay campos inválidos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            
            double nota1 = double.Parse(txtNota1.Text);
            double nota2 = double.Parse(txtNota2.Text);
            double nota3 = double.Parse(txtNota3.Text);
            double promedio = (nota1 + nota2 + nota3) / 3;

            string estado;
            if (promedio >= 70)
                estado = "Aprobado";
            else
                estado = "Reprobado";

            
            lblPromedio.Text = "Promedio: " + promedio.ToString("0.00") + "   Estado: " + estado;

            
            estudiantes++;
            sumaPromedios += promedio;

            if (promedio >= 70)
                aprobados++;
            else
                reprobados++;

            if (promedio > promedioMayor)
                promedioMayor = promedio;

            double promedioCurso = sumaPromedios / estudiantes;
            lblResumen.Text = "Aprobados: " + aprobados +
                              "   Reprobados: " + reprobados +
                              "   Promedio del curso: " + promedioCurso.ToString("0.00") +
                              "   Mayor: " + promedioMayor.ToString("0.00");

           
            btnRegistrar.Enabled = false;

            
            if (promedio < 70)
            {
                MessageBox.Show("El estudiante tiene un promedio menor de 70.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            
            txtMatricula.Clear();
            txtNombre.Clear();
            txtNota1.Clear();
            txtNota2.Clear();
            txtNota3.Clear();
            lblPromedio.Text = "Promedio:    Estado:";
            errorProvider1.Clear();

            btnRegistrar.Enabled = true;
            txtMatricula.Focus();
        }

        
        private void btnResumen_Click(object sender, EventArgs e)
        {
            if (estudiantes == 0)
            {
                MessageBox.Show("No hay estudiantes registrados.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double promedioCurso = sumaPromedios / estudiantes;

            MessageBox.Show(
                "Aprobados: " + aprobados + "\n" +
                "Reprobados: " + reprobados + "\n" +
                "Promedio del curso: " + promedioCurso.ToString("0.00") + "\n" +
                "Promedio mayor: " + promedioMayor.ToString("0.00"),
                "Resumen del curso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        
        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Desea salir?", "Salir",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
                Application.Exit();
        }

        
        private bool CamposValidos()
        {
            bool valido = true;
            errorProvider1.Clear();

            
            if (txtMatricula.Text.Trim() == "")
            {
                errorProvider1.SetError(txtMatricula, "La matrícula está vacía.");
                valido = false;
            }

            
            if (txtNombre.Text.Trim() == "")
            {
                errorProvider1.SetError(txtNombre, "El nombre está vacío.");
                valido = false;
            }
            else if (!SoloLetras(txtNombre.Text))
            {
                errorProvider1.SetError(txtNombre, "El nombre no puede tener números ni símbolos.");
                valido = false;
            }

            
            if (!NotaValida(txtNota1)) valido = false;
            if (!NotaValida(txtNota2)) valido = false;
            if (!NotaValida(txtNota3)) valido = false;

            return valido;
        }

        private bool SoloLetras(string texto)
        {
            foreach (char c in texto)
            {
                if (!char.IsLetter(c) && c != ' ')
                    return false;
            }
            return true;
        }

        private bool NotaValida(TextBox txt)
        {
            double nota;
            if (!double.TryParse(txt.Text, out nota) || nota < 0 || nota > 100)
            {
                errorProvider1.SetError(txt, "Debe ser un número entre 0 y 100.");
                return false;
            }
            return true;
        }
    }
}

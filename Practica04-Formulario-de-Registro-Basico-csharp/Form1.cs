using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Practica04_Formulario_de_Registro_Basico_csharp
{
    public partial class Form1 : Form
    {
        string ConexionSQL = "Server=localhost;Port=3306;Database=Practica07_Jorge;Uid=root;Pwd=1234;";

        public Form1()
        {
            InitializeComponent();
            tbNombre.TextChanged += validarNombre;
            tbApellidos.TextChanged += validarApellido;
            tbEdad.TextChanged += validarEdad;
            tbEstatura.TextChanged += validarEstatura;
            tbTelefono.Leave += validarTelefono;
        }

        private void insertarregistro(string nombre, string apellidos, string telefono, float estatura, int edad, string genero)
        {
            using (MySqlConnection conexion = new MySqlConnection(ConexionSQL))
            {
                conexion.Open();
                string insertquery = "INSERT INTO registro (nombre, apellidos, telefono, estatura, edad, genero) VALUES (@nombre, @apellidos, @telefono, @estatura, @edad, @genero)";
                using (MySqlCommand comando = new MySqlCommand(insertquery, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", nombre);
                    comando.Parameters.AddWithValue("@apellidos", apellidos);
                    comando.Parameters.AddWithValue("@telefono", telefono);
                    comando.Parameters.AddWithValue("@estatura", estatura);
                    comando.Parameters.AddWithValue("@edad", edad);
                    comando.Parameters.AddWithValue("@genero", genero);
                    comando.ExecuteNonQuery();
                }
                conexion.Close();
            }
        }

        private bool esTextoValido(string valor)
        {
            return Regex.IsMatch(valor, @"^[a-zA-Z\s]+$");
        }

        private bool esNumeroValido(string valor)
        {
            return Regex.IsMatch(valor, @"^[0-9]+$");
        }

        private bool esDecimalValido(string valor)
        {
            return Regex.IsMatch(valor, @"^\d+(\.\d{1,2})?$");
        }

        private void validarNombre(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!esTextoValido(textBox.Text))
            {
                MessageBox.Show("Por favor ingrese un nombre válido", "ERROR");
                textBox.Clear();
            }
        }

        private void validarApellido(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!esTextoValido(textBox.Text))
            {
                MessageBox.Show("Por favor ingrese un apellido válido", "ERROR");
                textBox.Clear();
            }
        }

        private void validarEdad(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!esNumeroValido(textBox.Text))
            {
                MessageBox.Show("Por favor ingrese una edad válida", "ERROR");
                textBox.Clear();
            }
        }

        private void validarEstatura(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!float.TryParse(textBox.Text, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float estatura))
            {
                MessageBox.Show("Por favor ingrese una estatura válida (ej. 1.76)", "ERROR");
                textBox.Clear();
            }
        }

        private void validarTelefono(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!esNumeroValido(textBox.Text))
            {
                MessageBox.Show("Por favor ingrese un teléfono válido", "ERROR");
                textBox.Clear();
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            tbNombre.Clear();
            tbApellidos.Clear();
            tbTelefono.Clear();
            tbEstatura.Clear();
            tbEdad.Clear();
            rbHombre.Checked = false;
            rbMujer.Checked = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = tbNombre.Text;
            string apellidos = tbApellidos.Text;
            string telefono = tbTelefono.Text;
            string estatura = tbEstatura.Text;
            string edad = tbEdad.Text;
            string genero = rbHombre.Checked ? "masculino" :
                            rbMujer.Checked ? "femenino" : "no";

            if (!float.TryParse(estatura, out float estaturaFloat) ||
                !int.TryParse(edad, out int edadInt))
            {
                MessageBox.Show("Edad o estatura no válidas. Verifica los datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            insertarregistro(nombre, apellidos, telefono, estaturaFloat, edadInt, genero);

            MessageBox.Show("Registro insertado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

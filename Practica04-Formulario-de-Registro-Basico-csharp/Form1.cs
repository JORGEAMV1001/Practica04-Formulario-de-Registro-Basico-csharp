using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practica04_Formulario_de_Registro_Basico_csharp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            tbNombre.Clear();
            tbApellidos.Clear();
            tbEdad.Clear();
            tbEstatura.Clear();
            tbTelefono.Clear();
            rbMujer.Checked = false;
            rbHombre.Checked = false;

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = tbNombre.Text;
            string apellidos = tbApellidos.Text;
            string edad = tbEdad.Text;
            string estatura = tbEstatura.Text;
            string telefono = tbTelefono.Text;
            string genero = "";
            if (rbHombre.Checked)
            {
                genero = "Hombre";
            }
            else if (rbMujer.Checked)
            {
                genero = "mujer";
            }
            string datos = $"nombre : {nombre}\r\nApellidos : {apellidos} \r\n " +
                $"edad :{edad}\r\nEstatura :{estatura}\r\nTleofno :{telefono}\r\n" +
                $"genero:{genero}\r\n";
            MessageBox.Show(datos, "valores Registros",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

    }
}


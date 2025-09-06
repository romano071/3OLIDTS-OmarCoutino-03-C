using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using System.IO; //Libreria para lectura y escritura

namespace Formulario
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            tbApellido.Clear();
            tbNombre.Clear();
            tbEstatura.Clear();
            tbTeléfono.Clear();
            tbEdad.Clear();
            rbMujer.Checked = false;
            rbHombre.Checked = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string Apellidos = tbApellido.Text;
            string Nombre = tbNombre.Text;
            string Telefono = tbTeléfono.Text;
            string Edad = tbEdad.Text;
            string Estatura = tbEstatura.Text;
            string Genero = "";
            if (rbMujer.Checked)
            {
                Genero = "Mujer";
            }
            else if (rbHombre.Checked)
            {
                Genero = "Hombre";
            }
            string datos = $"Nombre: {Nombre}\n\rApellidos: {Apellidos}\r\n" +
                $"Telefono: {Telefono}\r\nEstatura: {Estatura}\r\n" +
                $"Edad: {Edad}\r\nGenero: {Genero}";
            MessageBox.Show(datos,"Valores ingresados",MessageBoxButtons.OK,MessageBoxIcon.Information);
            //string ruta = "C:/Users/Omar/Downloads/3OLIDTS.text"
            //string ruta = "C:\\Users\\Omar\\Downloads\\3OLIDTS.text"
            string ruta = "C:\\Users\\Omar\\Downloads\\3OLIDTS.text";
            bool archivoExiste = File.Exists(ruta);
            using (StreamWriter writer = new StreamWriter(ruta, true))
            {
                if (archivoExiste)
                {
                    writer.WriteLine();
                }
                writer.WriteLine(datos);
            }

            MessageBox.Show(datos, "Valores ingresados", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

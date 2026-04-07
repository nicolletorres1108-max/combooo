using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace combooo
{
    public partial class calculoarea : Form
    {
        public calculoarea()
        {
            InitializeComponent();
        }

        private void calculoarea_Load(object sender, EventArgs e)
        {
            cmbfigura.Items.Add("Cuadrado");
            cmbfigura.Items.Add("Rectangulo");
            cmbfigura.Items.Add("Triangulo");
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            double dato1 = Convert.ToDouble(txtprimer.Text);
            double dato2 = Convert.ToDouble(txtsegundo.Text);
            double area = 0;

            if (cmbfigura.Text == "Cuadrado")
            {
                area = dato1 * dato1;
            }
            else if (cmbfigura.Text == "Rectangulo")
            {
                area = dato1 * dato2;
            }
            else if (cmbfigura.Text == "Triangulo")
            {
                area = (dato1 * dato2) / 2;
            }

            txtresultado.Text = area.ToString();
        }

        private void cmbfigura_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtprimer.Clear();
            txtsegundo.Clear();
            txtresultado.Clear();
            txtprimer.Focus();
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta;

            respuesta = MessageBox.Show("¿Desea salir del programa?",
                                        "Confirmar salida",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}

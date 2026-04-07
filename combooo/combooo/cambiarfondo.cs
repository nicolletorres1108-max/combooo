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
    public partial class cambiarfondo : Form
    {
        public cambiarfondo()
        {
            InitializeComponent();
        }

        private void cambiarfondo_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Rojo");
            comboBox1.Items.Add("Verde");
            comboBox1.Items.Add("Azul");
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.Text == "Rojo")
            {
                this.BackColor = Color.Red;
            }
            else if (comboBox1.Text == "Verde")
            {
                this.BackColor = Color.Green;
            }
            else if (comboBox1.Text == "Azul")
            {
                this.BackColor = Color.Blue;
            }
        }

        private void button1_Click(object sender, EventArgs e)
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

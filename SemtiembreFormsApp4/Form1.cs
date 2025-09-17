using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SemtiembreFormsApp4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBoxDESDE_TextChanged(object sender, EventArgs e)
        {

        }

        // aca empieza a contar
        private void buttonContar_Click(object sender, EventArgs e)
        {
          


            try
            {
                int desde = Convert.ToInt32(textBoxDESDE.Text);
                int hasta = Convert.ToInt32(textBoxHASTA.Text);

                 int suma = 0;
                 textBoxHASTA.Clear(); // usamos este TextBox para mostrar el proceso

                for (int i = desde; i <= hasta; i++)
                {
                    suma +=i;

                    // mostramos el número en el TextBox paso a paso
                    if 
                        (i < hasta)
                        textBoxHASTA.AppendText(i.ToString() + " + ");
                    else
                        textBoxHASTA.AppendText(i.ToString());
                }

                // mostramos el resultado final
                lblmsg.Text = " = " + suma.ToString();
            }
            catch (Exception err)
            {
                lblmsg.Text = "Error: " + err.Message;
            }
            }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
}
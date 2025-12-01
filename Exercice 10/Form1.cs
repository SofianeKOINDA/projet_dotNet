using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Exercice_10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            // Convertir les valeurs saisies en entiers
            int A = int.Parse(textBox1.Text);
            int B = int.Parse(textBox2.Text);

            // Trouver le maximum entre A et B
            int max = (A > B) ? A : B;

            // Affichage dans une boîte de dialogue
            MessageBox.Show("La valeur la plus grande est : " + max);
        }
    }
}

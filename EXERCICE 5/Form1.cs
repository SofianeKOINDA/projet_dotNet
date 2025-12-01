using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXERCICE_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCalculer_Click(object sender, EventArgs e)
        {
            // Récupération des valeurs saisies
            double capital = double.Parse(textBox1.Text);
            double taux = double.Parse(textBox2.Text);
            double duree = double.Parse(textBox3.Text);

            // Calcul du montant
            double montant = capital * (1 + (taux / 100 * duree));

            // Affichage du résultat
            textBox4.Text = montant.ToString();
        }

        private void btnInitialisation_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
        }

        private void btnAide_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            f.ShowDialog();
        }

        private void Fin_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

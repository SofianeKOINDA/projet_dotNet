using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXERCICE_11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculer_Click(object sender, EventArgs e)
        {
            // Salaire fixe donné dans l'énoncé
            double fixe = 4000;

            // Récupérer le chiffre d'affaire
            double CA = double.Parse(textBox1.Text);

            // Variable commission
            double commission = 0;

            // --------------- Première tranche : 0 - 1000 DH ---------------
            if (CA <= 1000)
                commission = CA * 0.05;   // 5%

            // --------------- Deuxième tranche : 1000 - 3000 DH ---------------
            else if (CA <= 3000)
                commission = CA * 0.10;   // 10%

            // --------------- Troisième tranche : + de 3000 DH ---------------
            else
                commission = CA * 0.14;   // 14%

            // Calcul salaire total
            double total = fixe + commission;

            // Afficher le résultat dans la TextBox
            textBox3.Text = total.ToString();
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {

            textBox1.Text = "";       // vide le TextBox
            textBox2.Text = "";
            textBox3.Text = "";
        }
    }
}

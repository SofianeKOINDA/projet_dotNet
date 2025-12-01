using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace EXERCICE_8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAfficher_Click(object sender, EventArgs e)
        {
            // Récupérer la chaîne entrée par l’utilisateur en minuscule
            string chaine = textBox1.Text.ToLower();

            // Récupérer le type de recherche
            string choix = comboBox1.Text;

            // Variable pour compter
            int compteur = 0;

            // ------------------ VOYELLES ------------------
            if (choix == "Voyelles")
            {
                // Parcourir chaque caractère de la chaîne
                foreach (char c in chaine)
                    // Vérifier si le caractère est une voyelle
                    if ("aeiouy".Contains(c))
                        compteur++;  // Incrémenter

                textBox2.Text = "Il y a " + compteur + " voyelles";
            }

            // ------------------ CONSONNES ------------------
            else if (choix == "Consonnes")
            {
                foreach (char c in chaine)
                    // Vérifier que c’est une lettre ET pas une voyelle
                    if (char.IsLetter(c) && !"aeiouy".Contains(c))
                        compteur++;

                textBox2.Text = "Il y a " + compteur + " consonnes";
            }

            // ------------------ ESPACES ------------------
            else if (choix == "Espaces")
            {
                foreach (char c in chaine)
                    if (c == ' ')   // Si espace
                        compteur++;

                textBox2.Text = "Il y a " + compteur + " espaces";
            }
        }

        private void btnEffacer_Click(object sender, EventArgs e)
        {
            textBox1.Clear();      // vider la chaîne
            comboBox1.Text = "";    // désélectionner
            textBox2.Clear();    // vider le résultat

            textBox1.Focus();      // remettre le curseur
        }

        private void btnFin_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            comboBox1.Items.Add("Voyelles");
            comboBox1.Items.Add("Consonnes");
            comboBox1.Items.Add("Espaces");
            comboBox1.SelectedIndex = 0; // option par défaut
        }
    }
}

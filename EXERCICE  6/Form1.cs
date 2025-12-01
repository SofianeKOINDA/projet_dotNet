using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXERCICE__6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Color couleurParDefaut = Color.Yellow;
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

            // Vérifier si le bouton est coché
            if (radioRouge.Checked)
                // Changer la couleur de fond du formulaire
              radioRouge.BackColor = Color.Red;
        }

        private void radioVert_CheckedChanged(object sender, EventArgs e)
        {
            if (radioVert.Checked)
                radioVert.BackColor = Color.Green;  // Changer fond en vert
        }

        private void radioBleu_CheckedChanged(object sender, EventArgs e)
        {
            
            if (radioBleu.Checked)
                radioBleu.BackColor = Color.Blue;   // Changer fond en bleu
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}

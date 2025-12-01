using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Exercice_9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void clockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Si l'utilisateur choisit "Time"
            if (comboClock.Text == "Time")
                // Afficher l'heure actuelle
                textBox1.Text = DateTime.Now.ToLongTimeString();

            // Si l'utilisateur choisit "Date"
            if (comboClock.Text == "Date")
                // Afficher la date au format jj-mm-aaaa
                textBox1.Text = DateTime.Now.ToString("dd-MM-yyyy");
        }
    }
}

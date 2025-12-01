using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
<<<<<<< HEAD
using System.Windows.Forms.VisualStyles;

namespace EXERCICE_3
=======
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace EXERCICE_2
>>>>>>> 2505fbd87ea1bb43c4eff8c076c8abf67d4d3362
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

<<<<<<< HEAD
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            // Si la case est cochée
            if (checkBox1.Checked)
            {
                // Ajouter dans la ListBox la valeur tapée dans textBoxNom
                listBox1.Items.Add("Nom : " + textBox1.Text);
            }
            else
            {
                // Si la case est décochée : retirer cette valeur de la ListBox
                listBox1.Items.Remove("Nom : " + textBox1.Text);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
=======
        private void button2_Click(object sender, EventArgs e)
        {

            if (listBox1.SelectedItem != null)
            {
                listBox1.Items.Remove(listBox1.SelectedItem);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Berlin");
            comboBox1.Items.Add("Rome");
            comboBox1.Items.Add("Londres");
            comboBox1.Items.Add("Bruxelles");

        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                listBox1.Items.Add(comboBox1.SelectedItem.ToString());
            }
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnToutSupprimer_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
>>>>>>> 2505fbd87ea1bb43c4eff8c076c8abf67d4d3362
        {

        }

<<<<<<< HEAD
        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                // Ajoute dans la liste
                listBox1.Items.Add("Prénom : " + textBox1.Text);
            }
            else
            {
                // Enlève de la liste
                listBox1.Items.Remove("Prénom : " + textBox1.Text);
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked)
            {
                // Ajoute la date saisie
                listBox1.Items.Add("Date de naissance : " + textBox1.Text);
            }
            else
            {
                // Retire de la liste
                listBox1.Items.Remove("Date de naissance : " + textBox1.Text);
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked)
            {
                // Ajoute la date saisie
                listBox1.Items.Add("Lieu de naissance : " + textBox1.Text);
            }
            else
            {
                // Retire de la liste
                listBox1.Items.Remove("Lieu de naissance : " + textBox1.Text);
            }
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            if (checkBox5.Checked)
            {
                // Ajout dans la ListBox
                listBox1.Items.Add("Téléphone : " + textBox1.Text);
            }
            else
            {
                // Retrait dans la ListBox
                listBox1.Items.Remove("Téléphone : " + textBox1.Text);
            }
=======
        private void listBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

>>>>>>> 2505fbd87ea1bb43c4eff8c076c8abf67d4d3362
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExerciceWindows
{
    public partial class frmacceuil : Form
    {
        public frmacceuil()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(String.Format("Bienvenue {0} {1}, votre email est  {2} ", txtPrenom.Text, txtNom.Text, txtEmail.Text));
            txtEmail.Text= String.Empty;
            txtNom.Text= String.Empty;
            txtPrenom.Text= String.Empty;
            txtNom.Focus(); 
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNom_TextChanged(object sender, EventArgs e)
        {

        }

        private void frmacceuil_Load(object sender, EventArgs e)
        {

        }
    }
}

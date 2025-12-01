using System.Data;

namespace CalculatriceWinForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            textBoxDisplay.Text = "0";
        }

        private void Digit_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;

            if (textBoxDisplay.Text == "0")
                textBoxDisplay.Text = b.Text;
            else
                textBoxDisplay.Text += b.Text;
        }


        private void Operator_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;
            textBoxDisplay.Text += " " + b.Text + " ";
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            textBoxDisplay.Text = "0";
        }

        private void Equal_Click(object sender, EventArgs e)
        {
            try
            {
                string expression = textBoxDisplay.Text;

                expression = expression.Replace("×", "*");
                expression = expression.Replace("÷", "/");

                var result = new DataTable().Compute(expression, null);
                textBoxDisplay.Text = result.ToString();
            }
            catch
            {
                MessageBox.Show("Erreur de calcul");
            }
        }

        private void Backspace_Click(object sender, EventArgs e)
        {
            if (textBoxDisplay.Text.Length > 1)
                textBoxDisplay.Text = textBoxDisplay.Text.Remove(textBoxDisplay.Text.Length - 1);
            else
                textBoxDisplay.Text = "0";
        }

        private void Percent_Click(object sender, EventArgs e)
        {
            textBoxDisplay.Text += "%";
        }

        private void Prenthesis_Click(object sender, EventArgs e)
        {

        }

        private void textBoxDisplay_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

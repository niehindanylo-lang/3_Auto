using System;
using System.Windows.Forms;

namespace _3_Auto
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbBenz.Items.Add("А92");
            cmbBenz.Items.Add("А95");
            cmbBenz.Items.Add("А98");
            cmbBenz.Items.Add("ДП");
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            int n = cmbBenz.SelectedIndex;
            double price = 0.0;
            double sum, litres;

            switch (n)
            {
                case 0:
                    price = 23.45;
                    break;
                case 1:
                    price = 23.95;
                    break;
                case 2:
                    price = 27.30;
                    break;
                case 3:
                    price = 22.00;
                    break;
                default:
                    price = 0.0;
                    break;
            }

            if (price == 0.0 || string.IsNullOrWhiteSpace(txtSum.Text))
            {
                lblPrice.Text = "";
                lblLitr.Text = "Введіть дані";
            }
            else
            {
                try
                {
                    lblPrice.Text = price.ToString("F");
                    sum = double.Parse(txtSum.Text);
                    litres = sum / price;
                    lblLitr.Text = litres.ToString("F1");
                }
                catch (FormatException)
                {
                    MessageBox.Show("Будь ласка, введіть коректне числове значення суми.", "Помилка введення", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
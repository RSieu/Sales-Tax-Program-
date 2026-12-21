using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace r_sieunarine_SalesTaxPayments
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        // part 2
        public string TaxRatesFile = "TaxRates.txt";

        private void btnReturn_Click(object sender, EventArgs e)
        {
            bool isNyValid = decimal.TryParse(txtNewYorkRate.Text, out decimal nyRate);
            bool isNjValid = decimal.TryParse(txtNewJerseyRate.Text, out decimal njRate);
            bool isCtValid = decimal.TryParse(txtConnecticutRate.Text, out decimal ctRate);

            if (isNyValid && isNjValid && isCtValid)
            {
                RSSalesTaxPayment.NewYorkTaxRate = nyRate;
                RSSalesTaxPayment.NewJerseyTaxRate = njRate;
                RSSalesTaxPayment.ConnecticutTaxRate = ctRate;

                StreamWriter sw = File.CreateText(TaxRatesFile);
                sw.WriteLine(RSSalesTaxPayment.NewYorkTaxRate);
                sw.WriteLine(RSSalesTaxPayment.NewJerseyTaxRate);
                sw.WriteLine(RSSalesTaxPayment.ConnecticutTaxRate);
                sw.Close();

                lblError.Text = "";
                this.Hide();
            }
            else
            {
                lblError.Text = "Please enter valid decimal numbers for all tax rates.";
            }
        }

        private void Form2_Shown(object sender, EventArgs e)
        {
            lblError.Text = "";
            txtNewYorkRate.Text = RSSalesTaxPayment.NewYorkTaxRate.ToString();
            txtNewJerseyRate.Text = RSSalesTaxPayment.NewJerseyTaxRate.ToString();
            txtConnecticutRate.Text = RSSalesTaxPayment.ConnecticutTaxRate.ToString();
        }
    }
}
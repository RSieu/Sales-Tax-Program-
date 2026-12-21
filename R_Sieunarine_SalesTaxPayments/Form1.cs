namespace r_sieunarine_SalesTaxPayments
{
    public partial class Form1 : Form
    {
        private Form2 settingsForm;
        private string selectedState;
        private string salesTaxOutput = "SalesTaxOutput.txt";

        private const int LISTBOX = 1;
        private const int FILE = 2;
        private const int BOTH = 3;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            rdoNewYork.Checked = true;

            settingsForm = new Form2();
            StreamReader sr;
            bool fileExists = false;
            int numTries = 0;
            const int MAX_TRIES = 3;
            do // post Test loop
            {
                try 
                {
                    numTries++;
                    sr = File.OpenText(settingsForm.TaxRatesFile);
                    fileExists = true;

                    string temp = sr.ReadLine();
                    RSSalesTaxPayment.NewYorkTaxRate = decimal.Parse(temp);
                    temp = sr.ReadLine();
                    RSSalesTaxPayment.NewJerseyTaxRate = decimal.Parse(temp);
                    temp = sr.ReadLine();
                    RSSalesTaxPayment.ConnecticutTaxRate = decimal.Parse(temp);
                    sr.Close();
                }
                catch (FileNotFoundException ex)
                {
                    if (numTries <= MAX_TRIES)
                    {
                        MessageBox.Show("The configuration file " +
                            settingsForm.TaxRatesFile +
                            " was not found. Please select the file. \n The message was " + ex.Message,
                            "File Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        openFileDialog1.FileName = settingsForm.TaxRatesFile;
                        openFileDialog1.InitialDirectory = Directory.GetCurrentDirectory();
                        openFileDialog1.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                        openFileDialog1.ShowDialog();
                        settingsForm.TaxRatesFile = openFileDialog1.FileName;
                    }
                    else
                    {
                        fileExists = true;
                        outputMsg("The configuration file " + settingsForm.TaxRatesFile +
                            " was not found after " + MAX_TRIES + " tries. Default values will be used.", LISTBOX);
                    }
                }
            } while (!fileExists);
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            DialogResult buttonSelected;
            buttonSelected = MessageBox.Show("Are you sure you want to quit?", "Quitting...",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (buttonSelected == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtMonthlyTotalSales.Clear();
            txtMonth.Clear();
            lstOutput.Items.Clear();
            rdoNewYork.Checked = true;
            txtMonth.Focus();
        }

        private void btnCalculateTaxPayment_Click(object sender, EventArgs e)
        {
            decimal monthlyTotalSales;
            string month;

            // part 2
            bool isSalesValid = false;

            month = txtMonth.Text.Trim();
            isSalesValid = decimal.TryParse(txtMonthlyTotalSales.Text, out monthlyTotalSales);
            if (isSalesValid)
            {
                RSSalesTaxPayment taxPayment = new RSSalesTaxPayment(month, monthlyTotalSales, selectedState);
                outputMsg(taxPayment.ToString(), BOTH);
            }
            else
            {
                outputMsg("Please enter a valid monthly total sales amount.", LISTBOX);
                txtMonthlyTotalSales.Focus();
            }
        }

        // part 2
        private void outputMsg(string msg, int type)
        {
            StreamWriter sw;
            if (type == FILE || type == BOTH)
            {
                sw = File.AppendText(salesTaxOutput);
                sw.WriteLine(msg);
                sw.Close();
            }
            if (type == LISTBOX || type == BOTH)
            {
                string[] lines = msg.Split('\n');
                for (int i = 0; i < lines.Length; i++)
                {
                    lstOutput.Items.Add(lines[i]);
                }
            }
        }

        // part 1
        private void rdoNewYork_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoNewYork.Checked)
            {
                selectedState = RSSalesTaxPayment.NEW_YORK;
            }
        }

        private void rdoNewJersey_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoNewJersey.Checked)
            {
                selectedState = RSSalesTaxPayment.NEW_JERSEY;
            }
        }

        private void rdoConnecticut_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoConnecticut.Checked)
            {
                selectedState = RSSalesTaxPayment.CONNECTICUT;
            }
        }
        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            settingsForm.ShowDialog();
        }
    }
}
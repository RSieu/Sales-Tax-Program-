namespace r_sieunarine_SalesTaxPayments
{
    public partial class Form1 : Form
    {
        // part 1
        private string selectedState = RSSalesTaxPayment.NEW_YORK;
        private Form2 settingsForm = new Form2();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // part 1
            rdoNewYork.Checked = true;
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            // part 1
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
            // part 1
            txtMonth.Clear();
            txtMonthlyTotalSales.Clear();
            lstOutput.Items.Clear();
            rdoNewYork.Checked = true;
            txtMonth.Focus();
        }

        private void btnCalculateTaxPayment_Click(object sender, EventArgs e)
        {
            // part 1
            string month;
            decimal monthlyTotalSales;

            month = txtMonth.Text.Trim();
            decimal.TryParse(txtMonthlyTotalSales.Text, out monthlyTotalSales);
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

        // optional step 19
        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            settingsForm.ShowDialog();
        }
    }
}
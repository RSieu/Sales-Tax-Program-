namespace r_sieunarine_SalesTaxPayments
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            groupBox1 = new GroupBox();
            rdoConnecticut = new RadioButton();
            rdoNewJersey = new RadioButton();
            rdoNewYork = new RadioButton();
            txtMonth = new TextBox();
            txtMonthlyTotalSales = new TextBox();
            lstOutput = new ListBox();
            btnCalculateTaxPayment = new Button();
            btnClear = new Button();
            btnQuit = new Button();
            menuStrip1 = new MenuStrip();
            settingsToolStripMenuItem = new ToolStripMenuItem();
            openFileDialog1 = new OpenFileDialog();
            groupBox1.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(165, 30);
            label1.Name = "label1";
            label1.Size = new Size(242, 21);
            label1.TabIndex = 0;
            label1.Text = "Sales Tax Payment Calculation";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(23, 172);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 1;
            label2.Text = "Month";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(23, 227);
            label3.Name = "label3";
            label3.Size = new Size(109, 15);
            label3.TabIndex = 2;
            label3.Text = "Monthly Total Sales";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdoConnecticut);
            groupBox1.Controls.Add(rdoNewJersey);
            groupBox1.Controls.Add(rdoNewYork);
            groupBox1.Location = new Point(23, 60);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(486, 82);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "States";
            // 
            // rdoConnecticut
            // 
            rdoConnecticut.AutoSize = true;
            rdoConnecticut.Location = new Point(390, 32);
            rdoConnecticut.Name = "rdoConnecticut";
            rdoConnecticut.Size = new Size(90, 19);
            rdoConnecticut.TabIndex = 13;
            rdoConnecticut.TabStop = true;
            rdoConnecticut.Text = "Connecticut";
            rdoConnecticut.UseVisualStyleBackColor = true;
            rdoConnecticut.CheckedChanged += rdoConnecticut_CheckedChanged;
            // 
            // rdoNewJersey
            // 
            rdoNewJersey.AutoSize = true;
            rdoNewJersey.Location = new Point(215, 32);
            rdoNewJersey.Name = "rdoNewJersey";
            rdoNewJersey.Size = new Size(83, 19);
            rdoNewJersey.TabIndex = 12;
            rdoNewJersey.TabStop = true;
            rdoNewJersey.Text = "New Jersey";
            rdoNewJersey.UseVisualStyleBackColor = true;
            rdoNewJersey.CheckedChanged += rdoNewJersey_CheckedChanged;
            // 
            // rdoNewYork
            // 
            rdoNewYork.AutoSize = true;
            rdoNewYork.Location = new Point(28, 32);
            rdoNewYork.Name = "rdoNewYork";
            rdoNewYork.Size = new Size(75, 19);
            rdoNewYork.TabIndex = 11;
            rdoNewYork.TabStop = true;
            rdoNewYork.Text = "New York";
            rdoNewYork.UseVisualStyleBackColor = true;
            rdoNewYork.CheckedChanged += rdoNewYork_CheckedChanged;
            // 
            // txtMonth
            // 
            txtMonth.Location = new Point(171, 164);
            txtMonth.Name = "txtMonth";
            txtMonth.Size = new Size(150, 23);
            txtMonth.TabIndex = 0;
            // 
            // txtMonthlyTotalSales
            // 
            txtMonthlyTotalSales.Location = new Point(171, 219);
            txtMonthlyTotalSales.Name = "txtMonthlyTotalSales";
            txtMonthlyTotalSales.Size = new Size(150, 23);
            txtMonthlyTotalSales.TabIndex = 1;
            // 
            // lstOutput
            // 
            lstOutput.FormattingEnabled = true;
            lstOutput.Location = new Point(23, 283);
            lstOutput.Name = "lstOutput";
            lstOutput.Size = new Size(486, 94);
            lstOutput.TabIndex = 6;
            lstOutput.TabStop = false;
            // 
            // btnCalculateTaxPayment
            // 
            btnCalculateTaxPayment.Location = new Point(23, 417);
            btnCalculateTaxPayment.Name = "btnCalculateTaxPayment";
            btnCalculateTaxPayment.Size = new Size(110, 57);
            btnCalculateTaxPayment.TabIndex = 2;
            btnCalculateTaxPayment.Text = "&Calculate Tax Payment";
            btnCalculateTaxPayment.UseVisualStyleBackColor = true;
            btnCalculateTaxPayment.Click += btnCalculateTaxPayment_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(233, 417);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(90, 57);
            btnClear.TabIndex = 3;
            btnClear.Text = "C&lear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnQuit
            // 
            btnQuit.Location = new Point(419, 417);
            btnQuit.Name = "btnQuit";
            btnQuit.Size = new Size(90, 57);
            btnQuit.TabIndex = 4;
            btnQuit.Text = "&Quit";
            btnQuit.UseVisualStyleBackColor = true;
            btnQuit.Click += btnQuit_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { settingsToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(540, 24);
            menuStrip1.TabIndex = 11;
            menuStrip1.Text = "menuStrip1";
            // 
            // settingsToolStripMenuItem
            // 
            settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            settingsToolStripMenuItem.Size = new Size(61, 20);
            settingsToolStripMenuItem.Text = "Settings";
            settingsToolStripMenuItem.Click += settingsToolStripMenuItem_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(540, 491);
            Controls.Add(btnQuit);
            Controls.Add(btnClear);
            Controls.Add(btnCalculateTaxPayment);
            Controls.Add(lstOutput);
            Controls.Add(txtMonthlyTotalSales);
            Controls.Add(txtMonth);
            Controls.Add(groupBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Sieunarine's Store";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private GroupBox groupBox1;
        private RadioButton rdoConnecticut;
        private RadioButton rdoNewJersey;
        private RadioButton rdoNewYork;
        private TextBox txtMonth;
        private TextBox txtMonthlyTotalSales;
        private ListBox lstOutput;
        private Button btnCalculateTaxPayment;
        private Button btnClear;
        private Button btnQuit;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem settingsToolStripMenuItem;
        private OpenFileDialog openFileDialog1;
    }
}
namespace r_sieunarine_SalesTaxPayments
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lblError = new Label();
            txtNewYorkRate = new TextBox();
            txtNewJerseyRate = new TextBox();
            txtConnecticutRate = new TextBox();
            btnReturn = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(47, 38);
            label1.Name = "label1";
            label1.Size = new Size(402, 20);
            label1.TabIndex = 0;
            label1.Text = "Enter State Tax Rates as a decimal (e.g., 0.08875 for 8.875%)";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(47, 94);
            label2.Name = "label2";
            label2.Size = new Size(103, 15);
            label2.TabIndex = 1;
            label2.Text = "New York Tax Rate";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(47, 148);
            label3.Name = "label3";
            label3.Size = new Size(111, 15);
            label3.TabIndex = 2;
            label3.Text = "New Jersey Tax Rate";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(47, 206);
            label4.Name = "label4";
            label4.Size = new Size(118, 15);
            label4.TabIndex = 3;
            label4.Text = "Connecticut Tax Rate";
            // 
            // lblError
            // 
            lblError.AutoSize = true;
            lblError.Location = new Point(47, 340);
            lblError.Name = "lblError";
            lblError.Size = new Size(0, 15);
            lblError.TabIndex = 4;
            // 
            // txtNewYorkRate
            // 
            txtNewYorkRate.Location = new Point(217, 91);
            txtNewYorkRate.Name = "txtNewYorkRate";
            txtNewYorkRate.Size = new Size(100, 23);
            txtNewYorkRate.TabIndex = 5;
            // 
            // txtNewJerseyRate
            // 
            txtNewJerseyRate.Location = new Point(217, 145);
            txtNewJerseyRate.Name = "txtNewJerseyRate";
            txtNewJerseyRate.Size = new Size(100, 23);
            txtNewJerseyRate.TabIndex = 6;
            // 
            // txtConnecticutRate
            // 
            txtConnecticutRate.Location = new Point(217, 203);
            txtConnecticutRate.Name = "txtConnecticutRate";
            txtConnecticutRate.Size = new Size(100, 23);
            txtConnecticutRate.TabIndex = 7;
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point(183, 280);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(75, 23);
            btnReturn.TabIndex = 8;
            btnReturn.Text = "&Return";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(477, 345);
            Controls.Add(btnReturn);
            Controls.Add(txtConnecticutRate);
            Controls.Add(txtNewJerseyRate);
            Controls.Add(txtNewYorkRate);
            Controls.Add(lblError);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form2";
            Text = "State Tax Rate Settings";
            Shown += Form2_Shown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lblError;
        private TextBox txtNewYorkRate;
        private TextBox txtNewJerseyRate;
        private TextBox txtConnecticutRate;
        private Button btnReturn;
    }
}
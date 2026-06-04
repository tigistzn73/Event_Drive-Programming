namespace belay
{
    partial class PaymentManagementForm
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
            panel1 = new Panel();
            label2 = new Label();
            label1 = new Label();
            panelRevenue = new Panel();
            lblRevenue = new Label();
            label3 = new Label();
            panelSuccessful = new Panel();
            lblSuccessful = new Label();
            hh = new Label();
            panelTransactions = new Panel();
            lblTransactions = new Label();
            label9 = new Label();
            panelPending = new Panel();
            lblPending = new Label();
            label7 = new Label();
            panelFailed = new Panel();
            label12 = new Label();
            lblFailed = new Label();
            panel1.SuspendLayout();
            panelRevenue.SuspendLayout();
            panelSuccessful.SuspendLayout();
            panelTransactions.SuspendLayout();
            panelPending.SuspendLayout();
            panelFailed.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1434, 93);
            panel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(46, 60);
            label2.Name = "label2";
            label2.Size = new Size(395, 25);
            label2.TabIndex = 1;
            label2.Text = "Track and manage all payments and transactions";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 0);
            label1.Name = "label1";
            label1.Size = new Size(495, 60);
            label1.TabIndex = 0;
            label1.Text = "Payment Management";
            // 
            // panelRevenue
            // 
            panelRevenue.Controls.Add(lblRevenue);
            panelRevenue.Controls.Add(label3);
            panelRevenue.Location = new Point(12, 111);
            panelRevenue.Name = "panelRevenue";
            panelRevenue.Size = new Size(297, 126);
            panelRevenue.TabIndex = 1;
            panelRevenue.Paint += panelRevenue_Paint;
            // 
            // lblRevenue
            // 
            lblRevenue.AutoSize = true;
            lblRevenue.Location = new Point(52, 64);
            lblRevenue.Name = "lblRevenue";
            lblRevenue.Size = new Size(22, 25);
            lblRevenue.TabIndex = 1;
            lblRevenue.Text = "0";
            lblRevenue.Click += lblRevenue_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 20);
            label3.Name = "label3";
            label3.Size = new Size(125, 25);
            label3.TabIndex = 0;
            label3.Text = "Total Revenue ";
            label3.Click += label4_Click;
            // 
            // panelSuccessful
            // 
            panelSuccessful.Controls.Add(lblSuccessful);
            panelSuccessful.Controls.Add(hh);
            panelSuccessful.Location = new Point(623, 111);
            panelSuccessful.Name = "panelSuccessful";
            panelSuccessful.Size = new Size(236, 126);
            panelSuccessful.TabIndex = 2;
            panelSuccessful.Paint += panelSuccessful_Paint;
            // 
            // lblSuccessful
            // 
            lblSuccessful.AutoSize = true;
            lblSuccessful.Location = new Point(40, 64);
            lblSuccessful.Name = "lblSuccessful";
            lblSuccessful.Size = new Size(22, 25);
            lblSuccessful.TabIndex = 2;
            lblSuccessful.Text = "0";
            lblSuccessful.Click += lblSuccessful_Click;
            // 
            // hh
            // 
            hh.AutoSize = true;
            hh.Location = new Point(19, 20);
            hh.Name = "hh";
            hh.Size = new Size(174, 25);
            hh.TabIndex = 1;
            hh.Text = "Successful Payments";
            hh.Click += label6_Click;
            // 
            // panelTransactions
            // 
            panelTransactions.Controls.Add(lblTransactions);
            panelTransactions.Controls.Add(label9);
            panelTransactions.Location = new Point(341, 111);
            panelTransactions.Name = "panelTransactions";
            panelTransactions.Size = new Size(276, 126);
            panelTransactions.TabIndex = 2;
            panelTransactions.Paint += panelTransactions_Paint;
            // 
            // lblTransactions
            // 
            lblTransactions.AutoSize = true;
            lblTransactions.Location = new Point(54, 68);
            lblTransactions.Name = "lblTransactions";
            lblTransactions.Size = new Size(22, 25);
            lblTransactions.TabIndex = 2;
            lblTransactions.Text = "0";
            lblTransactions.Click += lblTransactions_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(31, 20);
            label9.Name = "label9";
            label9.Size = new Size(150, 25);
            label9.TabIndex = 1;
            label9.Text = "Total Transactions";
            label9.Click += label5_Click;
            // 
            // panelPending
            // 
            panelPending.Controls.Add(lblPending);
            panelPending.Controls.Add(label7);
            panelPending.Location = new Point(900, 111);
            panelPending.Name = "panelPending";
            panelPending.Size = new Size(236, 126);
            panelPending.TabIndex = 2;
            panelPending.Paint += panelPending_Paint;
            // 
            // lblPending
            // 
            lblPending.AutoSize = true;
            lblPending.Location = new Point(56, 68);
            lblPending.Name = "lblPending";
            lblPending.Size = new Size(22, 25);
            lblPending.TabIndex = 1;
            lblPending.Text = "0";
            lblPending.Click += lblPending_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(35, 33);
            label7.Name = "label7";
            label7.Size = new Size(157, 25);
            label7.TabIndex = 1;
            label7.Text = "Pending Payments";
            label7.Click += label7_Click;
            // 
            // panelFailed
            // 
            panelFailed.Controls.Add(label12);
            panelFailed.Controls.Add(lblFailed);
            panelFailed.Location = new Point(1164, 111);
            panelFailed.Name = "panelFailed";
            panelFailed.Size = new Size(258, 126);
            panelFailed.TabIndex = 3;
            panelFailed.Paint += panelFailed_Paint;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(24, 20);
            label12.Name = "label12";
            label12.Size = new Size(138, 25);
            label12.TabIndex = 1;
            label12.Text = "Failed Payments";
            // 
            // lblFailed
            // 
            lblFailed.AutoSize = true;
            lblFailed.Location = new Point(57, 68);
            lblFailed.Name = "lblFailed";
            lblFailed.Size = new Size(22, 25);
            lblFailed.TabIndex = 1;
            lblFailed.Text = "0";
            lblFailed.Click += lblFailed_Click;
            // 
            // PaymentManagementForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1434, 655);
            Controls.Add(panelFailed);
            Controls.Add(panelSuccessful);
            Controls.Add(panelTransactions);
            Controls.Add(panelPending);
            Controls.Add(panelRevenue);
            Controls.Add(panel1);
            Name = "PaymentManagementForm";
            Text = "PaymentManagementForm";
            Load += PaymentManagementForm_Load_1;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelRevenue.ResumeLayout(false);
            panelRevenue.PerformLayout();
            panelSuccessful.ResumeLayout(false);
            panelSuccessful.PerformLayout();
            panelTransactions.ResumeLayout(false);
            panelTransactions.PerformLayout();
            panelPending.ResumeLayout(false);
            panelPending.PerformLayout();
            panelFailed.ResumeLayout(false);
            panelFailed.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label2;
        private Label label1;
        private Panel panelRevenue;
        private Panel panelSuccessful;
        private Panel panelTransactions;
        private Panel panelPending;
        private Panel panelFailed;
        private Label hh;
        private Label label7;
        private Label lblFailed;
        private Label label3;
        private Label label9;
        private Label lblPending;
        private Label label12;
        private Label lblSuccessful;
        private Label lblTransactions;
        private Label lblRevenue;
    }
}
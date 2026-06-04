namespace belay
{
    partial class ReportForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up resources
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing &&
                (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panel1 = new Panel();
            label1 = new Label();
            label2 = new Label();
            panelRevenue = new Panel();
            label7 = new Label();
            lblRevenue = new Label();
            panelOrders = new Panel();
            label8 = new Label();
            lblOrders = new Label();
            panelCustomers = new Panel();
            label5 = new Label();
            lblCustomers = new Label();
            panelAverage = new Panel();
            label6 = new Label();
            lblAverage = new Label();
            panelRefund = new Panel();
            label4 = new Label();
            lblRefund = new Label();
            panel1.SuspendLayout();
            panelRevenue.SuspendLayout();
            panelOrders.SuspendLayout();
            panelCustomers.SuspendLayout();
            panelAverage.SuspendLayout();
            panelRefund.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.RosyBrown;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1250, 90);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            label1.Location = new Point(20, 0);
            label1.Name = "label1";
            label1.Size = new Size(455, 60);
            label1.TabIndex = 0;
            label1.Text = "Report Management";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F);
            label2.Location = new Point(30, 55);
            label2.Name = "label2";
            label2.Size = new Size(337, 25);
            label2.TabIndex = 1;
            label2.Text = "View and analyze restaurant performance";
            // 
            // panelRevenue
            // 
            panelRevenue.BackColor = Color.White;
            panelRevenue.BorderStyle = BorderStyle.FixedSingle;
            panelRevenue.Controls.Add(label7);
            panelRevenue.Controls.Add(lblRevenue);
            panelRevenue.Location = new Point(15, 110);
            panelRevenue.Name = "panelRevenue";
            panelRevenue.Size = new Size(220, 128);
            panelRevenue.TabIndex = 1;
            panelRevenue.Paint += panelRevenue_Paint;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label7.Location = new Point(20, 15);
            label7.Name = "label7";
            label7.Size = new Size(93, 28);
            label7.TabIndex = 0;
            label7.Text = "Revenue";
            // 
            // lblRevenue
            // 
            lblRevenue.AutoSize = true;
            lblRevenue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblRevenue.ForeColor = Color.MediumPurple;
            lblRevenue.Location = new Point(20, 50);
            lblRevenue.Name = "lblRevenue";
            lblRevenue.Size = new Size(62, 48);
            lblRevenue.TabIndex = 1;
            lblRevenue.Text = "$0";
            lblRevenue.Click += lblRevenue_Click;
            // 
            // panelOrders
            // 
            panelOrders.BackColor = Color.White;
            panelOrders.BorderStyle = BorderStyle.FixedSingle;
            panelOrders.Controls.Add(label8);
            panelOrders.Controls.Add(lblOrders);
            panelOrders.Location = new Point(255, 110);
            panelOrders.Name = "panelOrders";
            panelOrders.Size = new Size(220, 128);
            panelOrders.TabIndex = 2;
            panelOrders.Paint += panelOrders_Paint;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label8.Location = new Point(20, 15);
            label8.Name = "label8";
            label8.Size = new Size(75, 28);
            label8.TabIndex = 0;
            label8.Text = "Orders";
            // 
            // lblOrders
            // 
            lblOrders.AutoSize = true;
            lblOrders.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblOrders.ForeColor = Color.SeaGreen;
            lblOrders.Location = new Point(20, 50);
            lblOrders.Name = "lblOrders";
            lblOrders.Size = new Size(41, 48);
            lblOrders.TabIndex = 1;
            lblOrders.Text = "0";
            lblOrders.Click += lblOrders_Click;
            // 
            // panelCustomers
            // 
            panelCustomers.BackColor = Color.White;
            panelCustomers.BorderStyle = BorderStyle.FixedSingle;
            panelCustomers.Controls.Add(label5);
            panelCustomers.Controls.Add(lblCustomers);
            panelCustomers.Location = new Point(495, 110);
            panelCustomers.Name = "panelCustomers";
            panelCustomers.Size = new Size(220, 128);
            panelCustomers.TabIndex = 3;
            panelCustomers.Paint += panelCustomers_Paint;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label5.Location = new Point(20, 15);
            label5.Name = "label5";
            label5.Size = new Size(111, 28);
            label5.TabIndex = 0;
            label5.Text = "Customers";
            // 
            // lblCustomers
            // 
            lblCustomers.AutoSize = true;
            lblCustomers.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblCustomers.ForeColor = Color.RoyalBlue;
            lblCustomers.Location = new Point(20, 50);
            lblCustomers.Name = "lblCustomers";
            lblCustomers.Size = new Size(41, 48);
            lblCustomers.TabIndex = 1;
            lblCustomers.Text = "0";
            // 
            // panelAverage
            // 
            panelAverage.BackColor = Color.White;
            panelAverage.BorderStyle = BorderStyle.FixedSingle;
            panelAverage.Controls.Add(label6);
            panelAverage.Controls.Add(lblAverage);
            panelAverage.Location = new Point(735, 110);
            panelAverage.Name = "panelAverage";
            panelAverage.Size = new Size(220, 128);
            panelAverage.TabIndex = 4;
            panelAverage.Paint += panelAverage_Paint;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label6.Location = new Point(20, 15);
            label6.Name = "label6";
            label6.Size = new Size(90, 28);
            label6.TabIndex = 0;
            label6.Text = "Average";
            // 
            // lblAverage
            // 
            lblAverage.AutoSize = true;
            lblAverage.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblAverage.ForeColor = Color.DarkOrange;
            lblAverage.Location = new Point(20, 50);
            lblAverage.Name = "lblAverage";
            lblAverage.Size = new Size(62, 48);
            lblAverage.TabIndex = 1;
            lblAverage.Text = "$0";
            lblAverage.Click += lblAverage_Click;
            // 
            // panelRefund
            // 
            panelRefund.BackColor = Color.White;
            panelRefund.BorderStyle = BorderStyle.FixedSingle;
            panelRefund.Controls.Add(label4);
            panelRefund.Controls.Add(lblRefund);
            panelRefund.Location = new Point(975, 110);
            panelRefund.Name = "panelRefund";
            panelRefund.Size = new Size(220, 128);
            panelRefund.TabIndex = 5;
            panelRefund.Paint += panelRefund_Paint;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label4.Location = new Point(20, 15);
            label4.Name = "label4";
            label4.Size = new Size(80, 28);
            label4.TabIndex = 0;
            label4.Text = "Refund";
            // 
            // lblRefund
            // 
            lblRefund.AutoSize = true;
            lblRefund.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblRefund.ForeColor = Color.Red;
            lblRefund.Location = new Point(20, 50);
            lblRefund.Name = "lblRefund";
            lblRefund.Size = new Size(41, 48);
            lblRefund.TabIndex = 1;
            lblRefund.Text = "0";
            lblRefund.Click += lblRefund_Click;
            // 
            // ReportForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1250, 700);
            Controls.Add(panelRefund);
            Controls.Add(panelAverage);
            Controls.Add(panelCustomers);
            Controls.Add(panelOrders);
            Controls.Add(panelRevenue);
            Controls.Add(panel1);
            Name = "ReportForm";
            Text = "Report Management";
            Load += ReportForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelRevenue.ResumeLayout(false);
            panelRevenue.PerformLayout();
            panelOrders.ResumeLayout(false);
            panelOrders.PerformLayout();
            panelCustomers.ResumeLayout(false);
            panelCustomers.PerformLayout();
            panelAverage.ResumeLayout(false);
            panelAverage.PerformLayout();
            panelRefund.ResumeLayout(false);
            panelRefund.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;

        private Panel panelRevenue;
        private Panel panelOrders;
        private Panel panelCustomers;
        private Panel panelAverage;
        private Panel panelRefund;

        private Label label1;
        private Label label2;

        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;

        private Label lblRevenue;
        private Label lblOrders;
        private Label lblCustomers;
        private Label lblAverage;
        private Label lblRefund;
    }
}
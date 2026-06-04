namespace belay
{
    partial class DeliveryManagementForm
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
            panelTotal = new Panel();
            label3 = new Label();
            lblTotalDelivery = new Label();
            panelDelivered = new Panel();
            lblDelivered = new Label();
            label7 = new Label();
            panelOnWay = new Panel();
            label4 = new Label();
            lblOnTheWay = new Label();
            panelCancelled = new Panel();
            lblCancelled = new Label();
            label8 = new Label();
            panel1.SuspendLayout();
            panelTotal.SuspendLayout();
            panelDelivered.SuspendLayout();
            panelOnWay.SuspendLayout();
            panelCancelled.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1098, 89);
            panel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(96, 55);
            label2.Name = "label2";
            label2.Size = new Size(299, 25);
            label2.TabIndex = 1;
            label2.Text = "Track and manage all delivery orders";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(78, 0);
            label1.Name = "label1";
            label1.Size = new Size(487, 60);
            label1.TabIndex = 0;
            label1.Text = "Delivery Management";
            // 
            // panelTotal
            // 
            panelTotal.Controls.Add(label3);
            panelTotal.Controls.Add(lblTotalDelivery);
            panelTotal.Location = new Point(0, 95);
            panelTotal.Name = "panelTotal";
            panelTotal.Size = new Size(238, 152);
            panelTotal.TabIndex = 1;
            panelTotal.Paint += panelTotal_Paint;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 16);
            label3.Name = "label3";
            label3.Size = new Size(117, 25);
            label3.TabIndex = 12;
            label3.Text = "Total Delivery";
            // 
            // lblTotalDelivery
            // 
            lblTotalDelivery.AutoSize = true;
            lblTotalDelivery.Location = new Point(78, 74);
            lblTotalDelivery.Name = "lblTotalDelivery";
            lblTotalDelivery.Size = new Size(117, 25);
            lblTotalDelivery.TabIndex = 12;
            lblTotalDelivery.Text = "Total Delivery";
            lblTotalDelivery.Click += lblTotalDelivery_Click;
            // 
            // panelDelivered
            // 
            panelDelivered.Controls.Add(lblDelivered);
            panelDelivered.Controls.Add(label7);
            panelDelivered.Location = new Point(538, 95);
            panelDelivered.Name = "panelDelivered";
            panelDelivered.Size = new Size(238, 139);
            panelDelivered.TabIndex = 2;
            panelDelivered.Paint += panelDelivered_Paint;
            // 
            // lblDelivered
            // 
            lblDelivered.AutoSize = true;
            lblDelivered.Location = new Point(103, 55);
            lblDelivered.Name = "lblDelivered";
            lblDelivered.Size = new Size(86, 25);
            lblDelivered.TabIndex = 5;
            lblDelivered.Text = "Delivered";
            lblDelivered.Click += lblDelivered_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(3, 16);
            label7.Name = "label7";
            label7.Size = new Size(86, 25);
            label7.TabIndex = 5;
            label7.Text = "Delivered";
            // 
            // panelOnWay
            // 
            panelOnWay.Controls.Add(label4);
            panelOnWay.Controls.Add(lblOnTheWay);
            panelOnWay.Location = new Point(269, 95);
            panelOnWay.Name = "panelOnWay";
            panelOnWay.Size = new Size(238, 139);
            panelOnWay.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 12);
            label4.Name = "label4";
            label4.Size = new Size(108, 25);
            label4.TabIndex = 5;
            label4.Text = "On The Way";
            // 
            // lblOnTheWay
            // 
            lblOnTheWay.AutoSize = true;
            lblOnTheWay.Location = new Point(83, 74);
            lblOnTheWay.Name = "lblOnTheWay";
            lblOnTheWay.Size = new Size(108, 25);
            lblOnTheWay.TabIndex = 5;
            lblOnTheWay.Text = "On The Way";
            lblOnTheWay.Click += lblOnTheWay_Click;
            // 
            // panelCancelled
            // 
            panelCancelled.Controls.Add(lblCancelled);
            panelCancelled.Controls.Add(label8);
            panelCancelled.Location = new Point(811, 95);
            panelCancelled.Name = "panelCancelled";
            panelCancelled.Size = new Size(238, 139);
            panelCancelled.TabIndex = 2;
            panelCancelled.Paint += panelCancelled_Paint;
            // 
            // lblCancelled
            // 
            lblCancelled.AutoSize = true;
            lblCancelled.Location = new Point(104, 74);
            lblCancelled.Name = "lblCancelled";
            lblCancelled.Size = new Size(87, 25);
            lblCancelled.TabIndex = 5;
            lblCancelled.Text = "Cancelled";
            lblCancelled.Click += lblCancelled_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(27, 16);
            label8.Name = "label8";
            label8.Size = new Size(87, 25);
            label8.TabIndex = 5;
            label8.Text = "Cancelled";
            // 
            // DeliveryManagementForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1098, 756);
            Controls.Add(panelDelivered);
            Controls.Add(panelOnWay);
            Controls.Add(panelCancelled);
            Controls.Add(panelTotal);
            Controls.Add(panel1);
            Name = "DeliveryManagementForm";
            Text = "DeliveryManagementForm";
            Load += DeliveryManagementForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelTotal.ResumeLayout(false);
            panelTotal.PerformLayout();
            panelDelivered.ResumeLayout(false);
            panelDelivered.PerformLayout();
            panelOnWay.ResumeLayout(false);
            panelOnWay.PerformLayout();
            panelCancelled.ResumeLayout(false);
            panelCancelled.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private Panel panelTotal;
        private Panel panelDelivered;
        private Panel panelOnWay;
        private Panel panelCancelled;
        private Label lblTotalDelivery;
        private Label label7;
        private Label lblOnTheWay;
        private Label label8;
        private Label label3;
        private Label lblDelivered;
        private Label label4;
        private Label label10;
        private Label lblCancelled;
    }
}
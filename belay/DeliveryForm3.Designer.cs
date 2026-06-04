namespace belay
{
    partial class DeliveryForm3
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
            columnHeader22 = new ColumnHeader();
            columnHeader9 = new ColumnHeader();
            columnHeader10 = new ColumnHeader();
            columnHeader11 = new ColumnHeader();
            columnHeader12 = new ColumnHeader();
            lvOnWayOrders = new ListView();
            columnHeader13 = new ColumnHeader();
            columnHeader14 = new ColumnHeader();
            columnHeader15 = new ColumnHeader();
            columnHeader16 = new ColumnHeader();
            columnHeader17 = new ColumnHeader();
            columnHeader19 = new ColumnHeader();
            label8 = new Label();
            lvDeliveredOrders = new ListView();
            columnHeader18 = new ColumnHeader();
            columnHeader20 = new ColumnHeader();
            columnHeader21 = new ColumnHeader();
            columnHeader23 = new ColumnHeader();
            label9 = new Label();
            columnHeader8 = new ColumnHeader();
            columnHeader7 = new ColumnHeader();
            panel1 = new Panel();
            label1 = new Label();
            panelAssigned = new Panel();
            label2 = new Label();
            lblAssignedCount = new Label();
            panelAssigneds = new Panel();
            label3 = new Label();
            lblPickedUpCount = new Label();
            panelOnWay = new Panel();
            label4 = new Label();
            lblOnWayCount = new Label();
            panelDelivered = new Panel();
            label5 = new Label();
            lblDeliveredCount = new Label();
            lvAssignedOrders = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            label6 = new Label();
            lvPickedOrders = new ListView();
            label7 = new Label();
            button1 = new Button();
            panel1.SuspendLayout();
            panelAssigned.SuspendLayout();
            panelAssigneds.SuspendLayout();
            panelOnWay.SuspendLayout();
            panelDelivered.SuspendLayout();
            SuspendLayout();
            // 
            // columnHeader22
            // 
            columnHeader22.Text = "Delivery At";
            columnHeader22.Width = 180;
            // 
            // columnHeader9
            // 
            columnHeader9.Text = "Address";
            columnHeader9.Width = 150;
            // 
            // columnHeader10
            // 
            columnHeader10.Text = "Picked Up At";
            columnHeader10.Width = 150;
            // 
            // columnHeader11
            // 
            columnHeader11.Text = "Status";
            columnHeader11.Width = 150;
            // 
            // columnHeader12
            // 
            columnHeader12.Text = "Action";
            columnHeader12.Width = 150;
            // 
            // lvOnWayOrders
            // 
            lvOnWayOrders.Columns.AddRange(new ColumnHeader[] { columnHeader13, columnHeader14, columnHeader15, columnHeader16, columnHeader17, columnHeader19 });
            lvOnWayOrders.FullRowSelect = true;
            lvOnWayOrders.GridLines = true;
            lvOnWayOrders.Location = new Point(0, 664);
            lvOnWayOrders.Name = "lvOnWayOrders";
            lvOnWayOrders.Size = new Size(909, 172);
            lvOnWayOrders.TabIndex = 22;
            lvOnWayOrders.UseCompatibleStateImageBehavior = false;
            lvOnWayOrders.View = View.Details;
            lvOnWayOrders.SelectedIndexChanged += lvOnWayOrders_SelectedIndexChanged;
            // 
            // columnHeader13
            // 
            columnHeader13.Text = "Order ID";
            columnHeader13.Width = 150;
            // 
            // columnHeader14
            // 
            columnHeader14.Text = "Customer";
            columnHeader14.Width = 150;
            // 
            // columnHeader15
            // 
            columnHeader15.Text = "Address";
            columnHeader15.Width = 150;
            // 
            // columnHeader16
            // 
            columnHeader16.Text = "On the way since";
            columnHeader16.Width = 180;
            // 
            // columnHeader17
            // 
            columnHeader17.Text = "Status";
            columnHeader17.Width = 150;
            // 
            // columnHeader19
            // 
            columnHeader19.Text = "Action";
            columnHeader19.Width = 150;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(0, 636);
            label8.Name = "label8";
            label8.Size = new Size(157, 25);
            label8.TabIndex = 21;
            label8.Text = "on the way order";
            // 
            // lvDeliveredOrders
            // 
            lvDeliveredOrders.Columns.AddRange(new ColumnHeader[] { columnHeader18, columnHeader20, columnHeader21, columnHeader22, columnHeader23 });
            lvDeliveredOrders.FullRowSelect = true;
            lvDeliveredOrders.GridLines = true;
            lvDeliveredOrders.Location = new Point(8, 882);
            lvDeliveredOrders.Name = "lvDeliveredOrders";
            lvDeliveredOrders.Size = new Size(894, 165);
            lvDeliveredOrders.TabIndex = 24;
            lvDeliveredOrders.UseCompatibleStateImageBehavior = false;
            lvDeliveredOrders.View = View.Details;
            lvDeliveredOrders.SelectedIndexChanged += lvDeliveredOrders_SelectedIndexChanged;
            // 
            // columnHeader18
            // 
            columnHeader18.Text = "Order ID";
            columnHeader18.Width = 180;
            // 
            // columnHeader20
            // 
            columnHeader20.Text = "Customer";
            columnHeader20.Width = 180;
            // 
            // columnHeader21
            // 
            columnHeader21.Text = "Address";
            columnHeader21.Width = 180;
            // 
            // columnHeader23
            // 
            columnHeader23.Text = "Status";
            columnHeader23.Width = 180;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(6, 854);
            label9.Name = "label9";
            label9.Size = new Size(142, 25);
            label9.TabIndex = 23;
            label9.Text = "Deliverd orders";
            // 
            // columnHeader8
            // 
            columnHeader8.Text = "Customer";
            columnHeader8.Width = 150;
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "Order ID";
            columnHeader7.Width = 150;
            // 
            // panel1
            // 
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(925, 72);
            panel1.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(51, 0);
            label1.Name = "label1";
            label1.Size = new Size(435, 60);
            label1.TabIndex = 0;
            label1.Text = "Delivery Dashboard";
            label1.Click += label1_Click;
            // 
            // panelAssigned
            // 
            panelAssigned.BackColor = Color.CornflowerBlue;
            panelAssigned.BorderStyle = BorderStyle.FixedSingle;
            panelAssigned.Controls.Add(label2);
            panelAssigned.Controls.Add(lblAssignedCount);
            panelAssigned.Location = new Point(12, 91);
            panelAssigned.Name = "panelAssigned";
            panelAssigned.Size = new Size(208, 92);
            panelAssigned.TabIndex = 13;
            panelAssigned.Paint += panelAssigned_Paint;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(64, 64, 64);
            label2.Location = new Point(38, 53);
            label2.Name = "label2";
            label2.Size = new Size(151, 25);
            label2.TabIndex = 0;
            label2.Text = "Assigned Orders";
            label2.Click += lblAssignedCount_Click;
            // 
            // lblAssignedCount
            // 
            lblAssignedCount.AutoSize = true;
            lblAssignedCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAssignedCount.ForeColor = Color.FromArgb(64, 64, 64);
            lblAssignedCount.Location = new Point(39, 17);
            lblAssignedCount.Name = "lblAssignedCount";
            lblAssignedCount.Size = new Size(151, 25);
            lblAssignedCount.TabIndex = 0;
            lblAssignedCount.Text = "Assigned Orders";
            lblAssignedCount.Click += lblAssignedCount_Click;
            // 
            // panelAssigneds
            // 
            panelAssigneds.BackColor = Color.IndianRed;
            panelAssigneds.BorderStyle = BorderStyle.FixedSingle;
            panelAssigneds.Controls.Add(label3);
            panelAssigneds.Controls.Add(lblPickedUpCount);
            panelAssigneds.Location = new Point(238, 91);
            panelAssigneds.Name = "panelAssigneds";
            panelAssigneds.Size = new Size(208, 92);
            panelAssigneds.TabIndex = 14;
            panelAssigneds.Paint += panelAssigneds_Paint;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(64, 64, 64);
            label3.Location = new Point(31, 17);
            label3.Name = "label3";
            label3.Size = new Size(97, 25);
            label3.TabIndex = 1;
            label3.Text = "Picked Up";
            label3.Click += lblPickedUpCount_Click;
            // 
            // lblPickedUpCount
            // 
            lblPickedUpCount.AutoSize = true;
            lblPickedUpCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPickedUpCount.ForeColor = Color.FromArgb(64, 64, 64);
            lblPickedUpCount.Location = new Point(31, 53);
            lblPickedUpCount.Name = "lblPickedUpCount";
            lblPickedUpCount.Size = new Size(97, 25);
            lblPickedUpCount.TabIndex = 1;
            lblPickedUpCount.Text = "Picked Up";
            lblPickedUpCount.Click += lblPickedUpCount_Click;
            // 
            // panelOnWay
            // 
            panelOnWay.BackColor = Color.FromArgb(0, 192, 0);
            panelOnWay.BorderStyle = BorderStyle.FixedSingle;
            panelOnWay.Controls.Add(label4);
            panelOnWay.Controls.Add(lblOnWayCount);
            panelOnWay.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            panelOnWay.Location = new Point(466, 91);
            panelOnWay.Name = "panelOnWay";
            panelOnWay.Size = new Size(208, 92);
            panelOnWay.TabIndex = 15;
            panelOnWay.Paint += panelOnWay_Paint;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.Black;
            label4.Location = new Point(45, 17);
            label4.Name = "label4";
            label4.Size = new Size(107, 25);
            label4.TabIndex = 2;
            label4.Text = "On the Way";
            label4.Click += lblOnWayCount_Click;
            // 
            // lblOnWayCount
            // 
            lblOnWayCount.AutoSize = true;
            lblOnWayCount.ForeColor = Color.Black;
            lblOnWayCount.Location = new Point(45, 53);
            lblOnWayCount.Name = "lblOnWayCount";
            lblOnWayCount.Size = new Size(107, 25);
            lblOnWayCount.TabIndex = 2;
            lblOnWayCount.Text = "On the Way";
            lblOnWayCount.Click += lblOnWayCount_Click;
            // 
            // panelDelivered
            // 
            panelDelivered.BackColor = Color.Purple;
            panelDelivered.BorderStyle = BorderStyle.FixedSingle;
            panelDelivered.Controls.Add(label5);
            panelDelivered.Controls.Add(lblDeliveredCount);
            panelDelivered.ForeColor = Color.Purple;
            panelDelivered.Location = new Point(701, 91);
            panelDelivered.Name = "panelDelivered";
            panelDelivered.Size = new Size(208, 92);
            panelDelivered.TabIndex = 16;
            panelDelivered.Paint += panelDelivered_Paint;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.White;
            label5.Location = new Point(31, 17);
            label5.Name = "label5";
            label5.Size = new Size(138, 25);
            label5.TabIndex = 3;
            label5.Text = "Delivered Today";
            label5.Click += lblDeliveredCount_Click;
            // 
            // lblDeliveredCount
            // 
            lblDeliveredCount.AutoSize = true;
            lblDeliveredCount.ForeColor = Color.White;
            lblDeliveredCount.Location = new Point(31, 53);
            lblDeliveredCount.Name = "lblDeliveredCount";
            lblDeliveredCount.Size = new Size(138, 25);
            lblDeliveredCount.TabIndex = 3;
            lblDeliveredCount.Text = "Delivered Today";
            lblDeliveredCount.Click += lblDeliveredCount_Click;
            // 
            // lvAssignedOrders
            // 
            lvAssignedOrders.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5, columnHeader6 });
            lvAssignedOrders.FullRowSelect = true;
            lvAssignedOrders.GridLines = true;
            lvAssignedOrders.Location = new Point(12, 214);
            lvAssignedOrders.Name = "lvAssignedOrders";
            lvAssignedOrders.Size = new Size(897, 174);
            lvAssignedOrders.TabIndex = 18;
            lvAssignedOrders.UseCompatibleStateImageBehavior = false;
            lvAssignedOrders.View = View.Details;
            lvAssignedOrders.SelectedIndexChanged += lvAssignedOrders_SelectedIndexChanged;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Order ID";
            columnHeader1.Width = 150;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Customer";
            columnHeader2.Width = 150;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Customer";
            columnHeader3.Width = 150;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Order Time";
            columnHeader4.Width = 150;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Status";
            columnHeader5.Width = 150;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "Action";
            columnHeader6.Width = 150;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(64, 64, 64);
            label6.Location = new Point(12, 186);
            label6.Name = "label6";
            label6.Size = new Size(151, 25);
            label6.TabIndex = 17;
            label6.Text = "Assigned Orders";
            // 
            // lvPickedOrders
            // 
            lvPickedOrders.Columns.AddRange(new ColumnHeader[] { columnHeader7, columnHeader8, columnHeader9, columnHeader10, columnHeader11, columnHeader12 });
            lvPickedOrders.FullRowSelect = true;
            lvPickedOrders.GridLines = true;
            lvPickedOrders.Location = new Point(0, 442);
            lvPickedOrders.Name = "lvPickedOrders";
            lvPickedOrders.Size = new Size(909, 170);
            lvPickedOrders.TabIndex = 20;
            lvPickedOrders.UseCompatibleStateImageBehavior = false;
            lvPickedOrders.View = View.Details;
            lvPickedOrders.SelectedIndexChanged += lvPickedOrders_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(0, 414);
            label7.Name = "label7";
            label7.Size = new Size(97, 25);
            label7.TabIndex = 19;
            label7.Text = "Picked Up";
            // 
            // button1
            // 
            button1.Location = new Point(801, 12);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 1;
            button1.Text = "Logout";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // DeliveryForm3
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(925, 1050);
            Controls.Add(lvOnWayOrders);
            Controls.Add(label8);
            Controls.Add(lvDeliveredOrders);
            Controls.Add(label9);
            Controls.Add(panel1);
            Controls.Add(panelAssigned);
            Controls.Add(panelAssigneds);
            Controls.Add(panelOnWay);
            Controls.Add(panelDelivered);
            Controls.Add(lvAssignedOrders);
            Controls.Add(label6);
            Controls.Add(lvPickedOrders);
            Controls.Add(label7);
            Name = "DeliveryForm3";
            Text = "DeliveryForm3";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelAssigned.ResumeLayout(false);
            panelAssigned.PerformLayout();
            panelAssigneds.ResumeLayout(false);
            panelAssigneds.PerformLayout();
            panelOnWay.ResumeLayout(false);
            panelOnWay.PerformLayout();
            panelDelivered.ResumeLayout(false);
            panelDelivered.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ColumnHeader columnHeader22;
        private ColumnHeader columnHeader9;
        private ColumnHeader columnHeader10;
        private ColumnHeader columnHeader11;
        private ColumnHeader columnHeader12;
        private ListView lvOnWayOrders;
        private ColumnHeader columnHeader13;
        private ColumnHeader columnHeader14;
        private ColumnHeader columnHeader15;
        private ColumnHeader columnHeader16;
        private ColumnHeader columnHeader17;
        private ColumnHeader columnHeader19;
        private Label label8;
        private ListView lvDeliveredOrders;
        private ColumnHeader columnHeader18;
        private ColumnHeader columnHeader20;
        private ColumnHeader columnHeader21;
        private ColumnHeader columnHeader23;
        private Label label9;
        private ColumnHeader columnHeader8;
        private ColumnHeader columnHeader7;
        private Panel panel1;
        private Label label1;
        private Panel panelAssigned;
        private Label lblAssignedCount;
        private Panel panelAssigneds;
        private Label lblPickedUpCount;
        private Panel panelOnWay;
        private Label lblOnWayCount;
        private Panel panelDelivered;
        private Label lblDeliveredCount;
        private ListView lvAssignedOrders;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private Label label6;
        private ListView lvPickedOrders;
        private Label label7;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button button1;
    }
}
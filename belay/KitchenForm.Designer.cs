namespace nebii
{
    partial class KitchenForm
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
            panel1 = new Panel();
            comboBox1 = new ComboBox();
            panelIncoming = new Panel();
            label12 = new Label();
            lblIncomingCount = new Label();
            panelPreparing = new Panel();
            lblPreparingCount = new Label();
            label3 = new Label();
            panelReady = new Panel();
            lblReadyCount = new Label();
            label4 = new Label();
            panelCompleted = new Panel();
            lblCompletedCount = new Label();
            label5 = new Label();
            panel6 = new Panel();
            btnViewIncoming = new Button();
            lvIncomingOrders = new ListView();
            colReadyOrderId = new ColumnHeader();
            colReadyCustomer = new ColumnHeader();
            colReadyItems = new ColumnHeader();
            colReadyAt = new ColumnHeader();
            colReadyStatus = new ColumnHeader();
            colReadyAction = new ColumnHeader();
            label6 = new Label();
            panel7 = new Panel();
            btnViewPreparing = new Button();
            lvPreparingOrders = new ListView();
            colPreparingOrderId = new ColumnHeader();
            colPreparingCustomer = new ColumnHeader();
            colPreparingItems = new ColumnHeader();
            colPreparingStartedAt = new ColumnHeader();
            colPreparingStatus = new ColumnHeader();
            colPreparingAction = new ColumnHeader();
            label8 = new Label();
            panel8 = new Panel();
            btnViewReady = new Button();
            lvReadyOrders = new ListView();
            colReadyOrderIds = new ColumnHeader();
            colReadyCustomers = new ColumnHeader();
            colReadyItemss = new ColumnHeader();
            colReadyAts = new ColumnHeader();
            colReadyStatuss = new ColumnHeader();
            colReadyActions = new ColumnHeader();
            panelReadyOrders = new Label();
            button1 = new Button();
            panel1.SuspendLayout();
            panelIncoming.SuspendLayout();
            panelPreparing.SuspendLayout();
            panelReady.SuspendLayout();
            panelCompleted.SuspendLayout();
            panel6.SuspendLayout();
            panel7.SuspendLayout();
            panel8.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(407, 32);
            label1.TabIndex = 0;
            label1.Text = "KITCHEN STAFF DASHOARD";
            // 
            // panel1
            // 
            panel1.Controls.Add(comboBox1);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(956, 66);
            panel1.TabIndex = 1;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(813, 12);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(135, 33);
            comboBox1.TabIndex = 1;
            comboBox1.Text = "Kitchen Staff";
            // 
            // panelIncoming
            // 
            panelIncoming.BackColor = Color.FromArgb(255, 128, 128);
            panelIncoming.Controls.Add(label12);
            panelIncoming.Controls.Add(lblIncomingCount);
            panelIncoming.Location = new Point(12, 72);
            panelIncoming.Name = "panelIncoming";
            panelIncoming.Size = new Size(237, 109);
            panelIncoming.TabIndex = 2;
            panelIncoming.Paint += panelIncoming_Paint;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(3, 18);
            label12.Name = "label12";
            label12.Size = new Size(224, 38);
            label12.TabIndex = 6;
            label12.Text = "Incoming Order";
            // 
            // lblIncomingCount
            // 
            lblIncomingCount.AutoSize = true;
            lblIncomingCount.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIncomingCount.Location = new Point(3, 58);
            lblIncomingCount.Name = "lblIncomingCount";
            lblIncomingCount.Size = new Size(33, 38);
            lblIncomingCount.TabIndex = 6;
            lblIncomingCount.Text = "0";
            lblIncomingCount.Click += lblIncomingCount_Click;
            // 
            // panelPreparing
            // 
            panelPreparing.BackColor = Color.FromArgb(255, 255, 128);
            panelPreparing.Controls.Add(lblPreparingCount);
            panelPreparing.Controls.Add(label3);
            panelPreparing.Location = new Point(284, 72);
            panelPreparing.Name = "panelPreparing";
            panelPreparing.Size = new Size(178, 109);
            panelPreparing.TabIndex = 3;
            panelPreparing.Paint += panelPreparing_Paint;
            // 
            // lblPreparingCount
            // 
            lblPreparingCount.AutoSize = true;
            lblPreparingCount.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPreparingCount.Location = new Point(13, 58);
            lblPreparingCount.Name = "lblPreparingCount";
            lblPreparingCount.Size = new Size(28, 32);
            lblPreparingCount.TabIndex = 0;
            lblPreparingCount.Text = "0";
            lblPreparingCount.Click += lblPreparingCount_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(13, 9);
            label3.Name = "label3";
            label3.Size = new Size(143, 32);
            label3.TabIndex = 0;
            label3.Text = "Prepairing";
            // 
            // panelReady
            // 
            panelReady.BackColor = Color.Cyan;
            panelReady.Controls.Add(lblReadyCount);
            panelReady.Controls.Add(label4);
            panelReady.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panelReady.Location = new Point(491, 72);
            panelReady.Name = "panelReady";
            panelReady.Size = new Size(207, 109);
            panelReady.TabIndex = 4;
            panelReady.Paint += panelReady_Paint;
            // 
            // lblReadyCount
            // 
            lblReadyCount.AutoSize = true;
            lblReadyCount.Location = new Point(43, 58);
            lblReadyCount.Name = "lblReadyCount";
            lblReadyCount.Size = new Size(28, 32);
            lblReadyCount.TabIndex = 0;
            lblReadyCount.Text = "0";
            lblReadyCount.Click += lblReadyCount_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(43, 9);
            label4.Name = "label4";
            label4.Size = new Size(90, 32);
            label4.TabIndex = 0;
            label4.Text = "Ready";
            // 
            // panelCompleted
            // 
            panelCompleted.BackColor = Color.Teal;
            panelCompleted.Controls.Add(lblCompletedCount);
            panelCompleted.Controls.Add(label5);
            panelCompleted.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panelCompleted.Location = new Point(717, 72);
            panelCompleted.Name = "panelCompleted";
            panelCompleted.Size = new Size(227, 109);
            panelCompleted.TabIndex = 5;
            panelCompleted.Paint += panelCompleted_Paint;
            // 
            // lblCompletedCount
            // 
            lblCompletedCount.AutoSize = true;
            lblCompletedCount.Location = new Point(2, 58);
            lblCompletedCount.Name = "lblCompletedCount";
            lblCompletedCount.Size = new Size(28, 32);
            lblCompletedCount.TabIndex = 0;
            lblCompletedCount.Text = "0";
            lblCompletedCount.Click += lblCompletedCount_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(3, 9);
            label5.Name = "label5";
            label5.Size = new Size(222, 32);
            label5.TabIndex = 0;
            label5.Text = "Completed Today";
            // 
            // panel6
            // 
            panel6.Controls.Add(btnViewIncoming);
            panel6.Controls.Add(lvIncomingOrders);
            panel6.Controls.Add(label6);
            panel6.Location = new Point(12, 187);
            panel6.Name = "panel6";
            panel6.Size = new Size(936, 250);
            panel6.TabIndex = 6;
            // 
            // btnViewIncoming
            // 
            btnViewIncoming.Location = new Point(763, 11);
            btnViewIncoming.Name = "btnViewIncoming";
            btnViewIncoming.Size = new Size(112, 35);
            btnViewIncoming.TabIndex = 3;
            btnViewIncoming.Text = "View All";
            btnViewIncoming.UseVisualStyleBackColor = true;
            btnViewIncoming.Click += btnViewIncoming_Click;
            // 
            // lvIncomingOrders
            // 
            lvIncomingOrders.Columns.AddRange(new ColumnHeader[] { colReadyOrderId, colReadyCustomer, colReadyItems, colReadyAt, colReadyStatus, colReadyAction });
            lvIncomingOrders.GridLines = true;
            lvIncomingOrders.Location = new Point(12, 57);
            lvIncomingOrders.Name = "lvIncomingOrders";
            lvIncomingOrders.Size = new Size(863, 165);
            lvIncomingOrders.TabIndex = 2;
            lvIncomingOrders.UseCompatibleStateImageBehavior = false;
            lvIncomingOrders.View = View.Details;
            lvIncomingOrders.SelectedIndexChanged += lvIncomingOrders_SelectedIndexChanged;
            // 
            // colReadyOrderId
            // 
            colReadyOrderId.Text = "Order ID";
            colReadyOrderId.Width = 100;
            // 
            // colReadyCustomer
            // 
            colReadyCustomer.Text = "Customer";
            colReadyCustomer.Width = 160;
            // 
            // colReadyItems
            // 
            colReadyItems.Text = "Items";
            colReadyItems.Width = 160;
            // 
            // colReadyAt
            // 
            colReadyAt.Text = "Order Time";
            colReadyAt.Width = 160;
            // 
            // colReadyStatus
            // 
            colReadyStatus.Text = "Status";
            colReadyStatus.Width = 160;
            // 
            // colReadyAction
            // 
            colReadyAction.Text = "Action";
            colReadyAction.Width = 160;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(26, 15);
            label6.Name = "label6";
            label6.Size = new Size(246, 26);
            label6.TabIndex = 0;
            label6.Text = "INCOMING ORDERS";
            // 
            // panel7
            // 
            panel7.Controls.Add(btnViewPreparing);
            panel7.Controls.Add(lvPreparingOrders);
            panel7.Controls.Add(label8);
            panel7.Location = new Point(12, 457);
            panel7.Name = "panel7";
            panel7.Size = new Size(936, 228);
            panel7.TabIndex = 7;
            // 
            // btnViewPreparing
            // 
            btnViewPreparing.Location = new Point(763, 9);
            btnViewPreparing.Name = "btnViewPreparing";
            btnViewPreparing.Size = new Size(112, 35);
            btnViewPreparing.TabIndex = 4;
            btnViewPreparing.Text = "View All";
            btnViewPreparing.UseVisualStyleBackColor = true;
            btnViewPreparing.Click += btnViewPreparing_Click;
            // 
            // lvPreparingOrders
            // 
            lvPreparingOrders.Columns.AddRange(new ColumnHeader[] { colPreparingOrderId, colPreparingCustomer, colPreparingItems, colPreparingStartedAt, colPreparingStatus, colPreparingAction });
            lvPreparingOrders.GridLines = true;
            lvPreparingOrders.Location = new Point(12, 48);
            lvPreparingOrders.Name = "lvPreparingOrders";
            lvPreparingOrders.Size = new Size(863, 151);
            lvPreparingOrders.TabIndex = 3;
            lvPreparingOrders.UseCompatibleStateImageBehavior = false;
            lvPreparingOrders.View = View.Details;
            lvPreparingOrders.SelectedIndexChanged += lvPreparingOrders_SelectedIndexChanged;
            // 
            // colPreparingOrderId
            // 
            colPreparingOrderId.Text = "Order ID";
            colPreparingOrderId.Width = 100;
            // 
            // colPreparingCustomer
            // 
            colPreparingCustomer.Text = "Customer";
            colPreparingCustomer.Width = 160;
            // 
            // colPreparingItems
            // 
            colPreparingItems.Text = "Items";
            colPreparingItems.Width = 160;
            // 
            // colPreparingStartedAt
            // 
            colPreparingStartedAt.Text = "Started At";
            colPreparingStartedAt.Width = 160;
            // 
            // colPreparingStatus
            // 
            colPreparingStatus.Text = "Status";
            colPreparingStatus.Width = 160;
            // 
            // colPreparingAction
            // 
            colPreparingAction.Text = "Action";
            colPreparingAction.Width = 160;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(31, 9);
            label8.Name = "label8";
            label8.Size = new Size(319, 26);
            label8.TabIndex = 0;
            label8.Text = "ORDERS IN PREPARATION";
            // 
            // panel8
            // 
            panel8.Controls.Add(btnViewReady);
            panel8.Controls.Add(lvReadyOrders);
            panel8.Controls.Add(panelReadyOrders);
            panel8.Location = new Point(12, 714);
            panel8.Name = "panel8";
            panel8.Size = new Size(936, 221);
            panel8.TabIndex = 8;
            // 
            // btnViewReady
            // 
            btnViewReady.Location = new Point(773, 13);
            btnViewReady.Name = "btnViewReady";
            btnViewReady.Size = new Size(112, 35);
            btnViewReady.TabIndex = 5;
            btnViewReady.Text = "View All";
            btnViewReady.UseVisualStyleBackColor = true;
            btnViewReady.Click += btnViewReady_Click;
            // 
            // lvReadyOrders
            // 
            lvReadyOrders.Columns.AddRange(new ColumnHeader[] { colReadyOrderIds, colReadyCustomers, colReadyItemss, colReadyAts, colReadyStatuss, colReadyActions });
            lvReadyOrders.GridLines = true;
            lvReadyOrders.Location = new Point(12, 59);
            lvReadyOrders.Name = "lvReadyOrders";
            lvReadyOrders.Size = new Size(873, 147);
            lvReadyOrders.TabIndex = 4;
            lvReadyOrders.UseCompatibleStateImageBehavior = false;
            lvReadyOrders.View = View.Details;
            lvReadyOrders.SelectedIndexChanged += lvReadyOrders_SelectedIndexChanged;
            // 
            // colReadyOrderIds
            // 
            colReadyOrderIds.Text = "Order ID";
            colReadyOrderIds.Width = 100;
            // 
            // colReadyCustomers
            // 
            colReadyCustomers.Text = "Customer";
            colReadyCustomers.Width = 160;
            // 
            // colReadyItemss
            // 
            colReadyItemss.Text = "Items";
            colReadyItemss.Width = 160;
            // 
            // colReadyAts
            // 
            colReadyAts.Text = "Ready At";
            colReadyAts.Width = 160;
            // 
            // colReadyStatuss
            // 
            colReadyStatuss.Text = "Status";
            colReadyStatuss.Width = 160;
            // 
            // colReadyActions
            // 
            colReadyActions.Text = "Action";
            colReadyActions.Width = 160;
            // 
            // panelReadyOrders
            // 
            panelReadyOrders.AutoSize = true;
            panelReadyOrders.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panelReadyOrders.Location = new Point(26, 13);
            panelReadyOrders.Name = "panelReadyOrders";
            panelReadyOrders.Size = new Size(201, 26);
            panelReadyOrders.TabIndex = 1;
            panelReadyOrders.Text = "ORDERS READY";
            // 
            // button1
            // 
            button1.Location = new Point(15, 941);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 4;
            button1.Text = "Logout";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // KitchenForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(956, 1005);
            Controls.Add(button1);
            Controls.Add(panel8);
            Controls.Add(panel7);
            Controls.Add(panel6);
            Controls.Add(panelCompleted);
            Controls.Add(panelReady);
            Controls.Add(panelPreparing);
            Controls.Add(panelIncoming);
            Controls.Add(panel1);
            Name = "KitchenForm";
            Text = "Form3";
            Load += KitchenForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelIncoming.ResumeLayout(false);
            panelIncoming.PerformLayout();
            panelPreparing.ResumeLayout(false);
            panelPreparing.PerformLayout();
            panelReady.ResumeLayout(false);
            panelReady.PerformLayout();
            panelCompleted.ResumeLayout(false);
            panelCompleted.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private ComboBox comboBox1;
        private Panel panelIncoming;
        private Label lblIncomingCount;
        private Panel panelPreparing;
        private Label label3;
        private Panel panelReady;
        private Label label4;
        private Panel panelCompleted;
        private Label label5;
        private Panel panel6;
        private ListView lvIncomingOrders;
        private ColumnHeader colReadyOrderId;
        private ColumnHeader colReadyCustomer;
        private ColumnHeader colReadyItems;
        private ColumnHeader colReadyAt;
        private ColumnHeader colReadyStatus;
        private ColumnHeader colReadyAction;
        private Label label6;
        private Panel panel7;
        private ListView lvPreparingOrders;
        private ColumnHeader colPreparingOrderId;
        private ColumnHeader colPreparingCustomer;
        private ColumnHeader colPreparingItems;
        private ColumnHeader colPreparingStatus;
        private ColumnHeader colPreparingAction;
        private Label label8;
        private Panel panel8;
        private ListView lvReadyOrders;
        private ColumnHeader colReadyOrderIds;
        private ColumnHeader colReadyCustomers;
        private ColumnHeader colReadyItemss;
        private ColumnHeader colReadyAts;
        private ColumnHeader colReadyStatuss;
        private ColumnHeader colReadyActions;
        private Label panelReadyOrders;
        private Label label12;
        private Label lblPreparingCount;
        private Label lblReadyCount;
        private Label lblCompletedCount;
        private Button btnViewIncoming;
        private Button btnViewPreparing;
        private Button btnViewReady;
        public ColumnHeader colPreparingStartedAt;
        private Button button1;
    }
}
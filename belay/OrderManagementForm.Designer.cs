namespace belay
{
    partial class OrderManagementForm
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
            panelTop = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            panelTotalOrders = new Panel();
            label13 = new Label();
            lblTotalOrders = new Label();
            panelCancelledOrders = new Panel();
            lblCancelledOrders = new Label();
            label16 = new Label();
            panelPendingOrders = new Panel();
            label15 = new Label();
            lblPendingOrders = new Label();
            panelCompletedOrders = new Panel();
            lblCompletedOrders = new Label();
            label14 = new Label();
            panel6 = new Panel();
            cmbStatus = new ComboBox();
            cmbType = new ComboBox();
            btnResetFilters = new Button();
            btnApplyFilters = new Button();
            dtpFrom = new DateTimePicker();
            txtSearch = new TextBox();
            lblSearchOrders = new Label();
            lblOrderType = new Label();
            lblDateRange = new Label();
            lblOrderStatus = new Label();
            lblFiltersTitle = new Label();
            panel7 = new Panel();
            lvOrders = new ListView();
            colOrderId = new ColumnHeader();
            colCustomer = new ColumnHeader();
            colType = new ColumnHeader();
            colItems = new ColumnHeader();
            colTotal = new ColumnHeader();
            colStatus = new ColumnHeader();
            colOrderTime = new ColumnHeader();
            colActions = new ColumnHeader();
            btnRefresh = new Button();
            btnNewOrder = new Button();
            lblOrdersList = new Label();
            panelTop.SuspendLayout();
            panelTotalOrders.SuspendLayout();
            panelCancelledOrders.SuspendLayout();
            panelPendingOrders.SuspendLayout();
            panelCompletedOrders.SuspendLayout();
            panel6.SuspendLayout();
            panel7.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.Controls.Add(lblSubtitle);
            panelTop.Controls.Add(lblTitle);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1751, 104);
            panelTop.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.Location = new Point(93, 69);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(393, 25);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Manage and track all customer orders i real time";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(67, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(433, 60);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Order Management";
            // 
            // panelTotalOrders
            // 
            panelTotalOrders.Controls.Add(label13);
            panelTotalOrders.Controls.Add(lblTotalOrders);
            panelTotalOrders.Location = new Point(0, 110);
            panelTotalOrders.Name = "panelTotalOrders";
            panelTotalOrders.Size = new Size(334, 103);
            panelTotalOrders.TabIndex = 1;
            panelTotalOrders.Paint += panelTotalOrders_Paint;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(15, 28);
            label13.Name = "label13";
            label13.Size = new Size(100, 25);
            label13.TabIndex = 0;
            label13.Text = "Total Order";
            // 
            // lblTotalOrders
            // 
            lblTotalOrders.AutoSize = true;
            lblTotalOrders.Location = new Point(147, 28);
            lblTotalOrders.Name = "lblTotalOrders";
            lblTotalOrders.Size = new Size(100, 25);
            lblTotalOrders.TabIndex = 0;
            lblTotalOrders.Text = "Total Order";
            lblTotalOrders.Click += lblTotalOrders_Click;
            // 
            // panelCancelledOrders
            // 
            panelCancelledOrders.Controls.Add(lblCancelledOrders);
            panelCancelledOrders.Controls.Add(label16);
            panelCancelledOrders.Location = new Point(1081, 110);
            panelCancelledOrders.Name = "panelCancelledOrders";
            panelCancelledOrders.Size = new Size(323, 103);
            panelCancelledOrders.TabIndex = 2;
            panelCancelledOrders.Paint += panelCancelledOrders_Paint;
            // 
            // lblCancelledOrders
            // 
            lblCancelledOrders.AutoSize = true;
            lblCancelledOrders.Location = new Point(174, 28);
            lblCancelledOrders.Name = "lblCancelledOrders";
            lblCancelledOrders.Size = new Size(146, 25);
            lblCancelledOrders.TabIndex = 2;
            lblCancelledOrders.Text = "Cancelled Orders";
            lblCancelledOrders.Click += lblCancelledOrders_Click;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(3, 28);
            label16.Name = "label16";
            label16.Size = new Size(146, 25);
            label16.TabIndex = 1;
            label16.Text = "Cancelled Orders";
            label16.Click += label12_Click;
            // 
            // panelPendingOrders
            // 
            panelPendingOrders.Controls.Add(label15);
            panelPendingOrders.Controls.Add(lblPendingOrders);
            panelPendingOrders.Location = new Point(753, 110);
            panelPendingOrders.Name = "panelPendingOrders";
            panelPendingOrders.Size = new Size(312, 103);
            panelPendingOrders.TabIndex = 2;
            panelPendingOrders.Paint += panelPendingOrders_Paint;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(3, 37);
            label15.Name = "label15";
            label15.Size = new Size(135, 25);
            label15.TabIndex = 1;
            label15.Text = "Pending Orders";
            // 
            // lblPendingOrders
            // 
            lblPendingOrders.AutoSize = true;
            lblPendingOrders.Location = new Point(164, 37);
            lblPendingOrders.Name = "lblPendingOrders";
            lblPendingOrders.Size = new Size(135, 25);
            lblPendingOrders.TabIndex = 1;
            lblPendingOrders.Text = "Pending Orders";
            lblPendingOrders.Click += lblPendingOrders_Click;
            // 
            // panelCompletedOrders
            // 
            panelCompletedOrders.Controls.Add(lblCompletedOrders);
            panelCompletedOrders.Controls.Add(label14);
            panelCompletedOrders.Location = new Point(377, 110);
            panelCompletedOrders.Name = "panelCompletedOrders";
            panelCompletedOrders.Size = new Size(343, 103);
            panelCompletedOrders.TabIndex = 2;
            panelCompletedOrders.Paint += panelCompletedOrders_Paint;
            // 
            // lblCompletedOrders
            // 
            lblCompletedOrders.AutoSize = true;
            lblCompletedOrders.Location = new Point(168, 28);
            lblCompletedOrders.Name = "lblCompletedOrders";
            lblCompletedOrders.Size = new Size(159, 25);
            lblCompletedOrders.TabIndex = 2;
            lblCompletedOrders.Text = "Complated Orders";
            lblCompletedOrders.Click += lblCompletedOrders_Click;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(3, 28);
            label14.Name = "label14";
            label14.Size = new Size(159, 25);
            label14.TabIndex = 1;
            label14.Text = "Completed Orders";
            // 
            // panel6
            // 
            panel6.BorderStyle = BorderStyle.FixedSingle;
            panel6.Controls.Add(cmbStatus);
            panel6.Controls.Add(cmbType);
            panel6.Controls.Add(btnResetFilters);
            panel6.Controls.Add(btnApplyFilters);
            panel6.Controls.Add(dtpFrom);
            panel6.Controls.Add(txtSearch);
            panel6.Controls.Add(lblSearchOrders);
            panel6.Controls.Add(lblOrderType);
            panel6.Controls.Add(lblDateRange);
            panel6.Controls.Add(lblOrderStatus);
            panel6.Controls.Add(lblFiltersTitle);
            panel6.Location = new Point(0, 233);
            panel6.Name = "panel6";
            panel6.Size = new Size(300, 570);
            panel6.TabIndex = 3;
            panel6.Paint += panel6_Paint;
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "All Status", "", "Pending", "", "Preparing", "", "Completed", "", "Cancelled", "", "Out For Delivery" });
            cmbStatus.Location = new Point(7, 173);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(288, 33);
            cmbStatus.TabIndex = 4;
            cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;
            // 
            // cmbType
            // 
            cmbType.FormattingEnabled = true;
            cmbType.Items.AddRange(new object[] { "All Types", "Dine In", "Takeaway", "", "Delivery" });
            cmbType.Location = new Point(7, 254);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(288, 33);
            cmbType.TabIndex = 4;
            cmbType.SelectedIndexChanged += cmbType_SelectedIndexChanged;
            // 
            // btnResetFilters
            // 
            btnResetFilters.ForeColor = SystemColors.Highlight;
            btnResetFilters.Location = new Point(3, 502);
            btnResetFilters.Name = "btnResetFilters";
            btnResetFilters.Size = new Size(280, 51);
            btnResetFilters.TabIndex = 3;
            btnResetFilters.Text = "Reset Filiters";
            btnResetFilters.UseVisualStyleBackColor = true;
            btnResetFilters.Click += btnResetFilters_Click;
            // 
            // btnApplyFilters
            // 
            btnApplyFilters.BackColor = Color.Blue;
            btnApplyFilters.ForeColor = Color.White;
            btnApplyFilters.Location = new Point(11, 414);
            btnApplyFilters.Name = "btnApplyFilters";
            btnApplyFilters.Size = new Size(280, 52);
            btnApplyFilters.TabIndex = 3;
            btnApplyFilters.Text = "Apply Filters";
            btnApplyFilters.UseVisualStyleBackColor = false;
            btnApplyFilters.Click += btnApplyFilters_Click;
            // 
            // dtpFrom
            // 
            dtpFrom.Location = new Point(7, 347);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(284, 31);
            dtpFrom.TabIndex = 2;
            dtpFrom.ValueChanged += dtpFrom_ValueChanged;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(7, 102);
            txtSearch.Multiline = true;
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by order ID";
            txtSearch.Size = new Size(288, 40);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblSearchOrders
            // 
            lblSearchOrders.AutoSize = true;
            lblSearchOrders.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearchOrders.Location = new Point(7, 74);
            lblSearchOrders.Name = "lblSearchOrders";
            lblSearchOrders.Size = new Size(131, 25);
            lblSearchOrders.TabIndex = 0;
            lblSearchOrders.Text = "Search Orders";
            lblSearchOrders.Click += label4_Click;
            // 
            // lblOrderType
            // 
            lblOrderType.AutoSize = true;
            lblOrderType.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOrderType.Location = new Point(7, 226);
            lblOrderType.Name = "lblOrderType";
            lblOrderType.Size = new Size(107, 25);
            lblOrderType.TabIndex = 0;
            lblOrderType.Text = "Order Type";
            lblOrderType.Click += label4_Click;
            // 
            // lblDateRange
            // 
            lblDateRange.AutoSize = true;
            lblDateRange.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDateRange.Location = new Point(7, 308);
            lblDateRange.Name = "lblDateRange";
            lblDateRange.Size = new Size(111, 25);
            lblDateRange.TabIndex = 0;
            lblDateRange.Text = "Data Range";
            lblDateRange.Click += label4_Click;
            // 
            // lblOrderStatus
            // 
            lblOrderStatus.AutoSize = true;
            lblOrderStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOrderStatus.Location = new Point(3, 145);
            lblOrderStatus.Name = "lblOrderStatus";
            lblOrderStatus.Size = new Size(119, 25);
            lblOrderStatus.TabIndex = 0;
            lblOrderStatus.Text = "Order Status";
            lblOrderStatus.Click += label4_Click;
            // 
            // lblFiltersTitle
            // 
            lblFiltersTitle.AutoSize = true;
            lblFiltersTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFiltersTitle.Location = new Point(23, 10);
            lblFiltersTitle.Name = "lblFiltersTitle";
            lblFiltersTitle.Size = new Size(163, 32);
            lblFiltersTitle.TabIndex = 0;
            lblFiltersTitle.Text = "Order Filiters";
            lblFiltersTitle.Click += lblFiltersTitle_Click;
            // 
            // panel7
            // 
            panel7.Controls.Add(lvOrders);
            panel7.Location = new Point(331, 272);
            panel7.Name = "panel7";
            panel7.Size = new Size(1340, 531);
            panel7.TabIndex = 4;
            // 
            // lvOrders
            // 
            lvOrders.Columns.AddRange(new ColumnHeader[] { colOrderId, colCustomer, colType, colItems, colTotal, colStatus, colOrderTime, colActions });
            lvOrders.Location = new Point(0, 0);
            lvOrders.Name = "lvOrders";
            lvOrders.Size = new Size(1337, 531);
            lvOrders.TabIndex = 0;
            lvOrders.UseCompatibleStateImageBehavior = false;
            lvOrders.View = View.Details;
            lvOrders.SelectedIndexChanged += lvOrders_SelectedIndexChanged;
            // 
            // colOrderId
            // 
            colOrderId.Text = "Order ID";
            colOrderId.Width = 100;
            // 
            // colCustomer
            // 
            colCustomer.Text = "Customer";
            colCustomer.Width = 150;
            // 
            // colType
            // 
            colType.Text = "Type";
            colType.TextAlign = HorizontalAlignment.Center;
            colType.Width = 150;
            // 
            // colItems
            // 
            colItems.Text = "Items";
            colItems.Width = 200;
            // 
            // colTotal
            // 
            colTotal.Text = "Total";
            colTotal.Width = 150;
            // 
            // colStatus
            // 
            colStatus.Text = "Status";
            colStatus.Width = 150;
            // 
            // colOrderTime
            // 
            colOrderTime.Text = "Order Time";
            colOrderTime.Width = 300;
            // 
            // colActions
            // 
            colActions.Text = "Actions";
            colActions.Width = 150;
            // 
            // btnRefresh
            // 
            btnRefresh.ForeColor = SystemColors.Highlight;
            btnRefresh.Location = new Point(1255, 219);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(185, 47);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnNewOrder
            // 
            btnNewOrder.ForeColor = SystemColors.Highlight;
            btnNewOrder.Location = new Point(1515, 207);
            btnNewOrder.Name = "btnNewOrder";
            btnNewOrder.Size = new Size(192, 47);
            btnNewOrder.TabIndex = 6;
            btnNewOrder.Text = "+ New Order";
            btnNewOrder.UseVisualStyleBackColor = true;
            btnNewOrder.Click += button4_Click;
            // 
            // lblOrdersList
            // 
            lblOrdersList.AutoSize = true;
            lblOrdersList.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOrdersList.Location = new Point(331, 233);
            lblOrdersList.Name = "lblOrdersList";
            lblOrdersList.Size = new Size(137, 32);
            lblOrdersList.TabIndex = 5;
            lblOrdersList.Text = "Orders List";
            lblOrdersList.Click += label8_Click;
            // 
            // OrderManagementForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1751, 813);
            Controls.Add(lblOrdersList);
            Controls.Add(btnNewOrder);
            Controls.Add(panel7);
            Controls.Add(panel6);
            Controls.Add(btnRefresh);
            Controls.Add(panelCancelledOrders);
            Controls.Add(panelPendingOrders);
            Controls.Add(panelCompletedOrders);
            Controls.Add(panelTotalOrders);
            Controls.Add(panelTop);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "OrderManagementForm";
            Text = "OrderManagementForm";
            WindowState = FormWindowState.Maximized;
            Load += OrderManagementForm_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelTotalOrders.ResumeLayout(false);
            panelTotalOrders.PerformLayout();
            panelCancelledOrders.ResumeLayout(false);
            panelCancelledOrders.PerformLayout();
            panelPendingOrders.ResumeLayout(false);
            panelPendingOrders.PerformLayout();
            panelCompletedOrders.ResumeLayout(false);
            panelCompletedOrders.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel7.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelTop;
        private Label lblSubtitle;
        private Label lblTitle;
        private Panel panelTotalOrders;
        private Panel panelCancelledOrders;
        private Panel panelPendingOrders;
        private Panel panelCompletedOrders;
        private Panel panel6;
        private Label lblFiltersTitle;
        private Label lblOrderStatus;
        private TextBox txtSearch;
        private Label lblSearchOrders;
        private Label lblDateRange;
        private Button btnResetFilters;
        private Button btnApplyFilters;
        private DateTimePicker dtpFrom;
        private Label lblOrderType;
        private ComboBox cmbType;
        private ComboBox cmbStatus;
        private Panel panel7;
        private ListView lvOrders;
        private ColumnHeader colOrderId;
        private ColumnHeader colCustomer;
        private ColumnHeader colType;
        private ColumnHeader colItems;
        private ColumnHeader colTotal;
        private ColumnHeader colStatus;
        private ColumnHeader colOrderTime;
        private ColumnHeader colActions;
        private Button btnRefresh;
        private Button btnNewOrder;
        private Label lblOrdersList;
        private Label lblTotalOrders;
        private Label lblPendingOrders;
        private Label label13;
        private Label label14;
        private Label label15;
        private Label label16;
        private Label lblCompletedOrders;
        private Label lblCancelledOrders;
    }
}
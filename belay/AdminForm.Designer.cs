namespace belay
{
    partial class AdminForm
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
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelSidebar = new Panel();
            btnuser = new Button();
            btnPayment = new Button();
            pictureLogo = new PictureBox();
            btnDashboard = new Button();
            btnMenu = new Button();
            btnOrders = new Button();
            btnKitchen = new Button();
            btnDelivery = new Button();
            btnReports = new Button();
            btnSettings = new Button();
            btnLogout = new Button();
            panelTopbar = new Panel();
            lblTitle = new Label();
            lblSubTitle = new Label();
            panelMain = new Panel();
            panelTotalOrders = new Panel();
            lblOrdersTitle = new Label();
            lblTotalOrders = new Label();
            panelRevenue = new Panel();
            lblRevenueTitle = new Label();
            lblRevenue = new Label();
            panelCustomers = new Panel();
            lblCustomersTitle = new Label();
            lblTotalCustomers = new Label();
            panelPending = new Panel();
            lblPendingTitle = new Label();
            lblPendingOrders = new Label();
            panelDelivery = new Panel();
            lblDeliveryTitle = new Label();
            lblOutDelivery = new Label();
            lblRecentOrders = new Label();
            dgvRecentOrders = new DataGridView();
            colOrderId = new DataGridViewTextBoxColumn();
            colItems = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureLogo).BeginInit();
            panelTopbar.SuspendLayout();
            panelMain.SuspendLayout();
            panelTotalOrders.SuspendLayout();
            panelRevenue.SuspendLayout();
            panelCustomers.SuspendLayout();
            panelPending.SuspendLayout();
            panelDelivery.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentOrders).BeginInit();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.SlateGray;
            panelSidebar.Controls.Add(btnuser);
            panelSidebar.Controls.Add(btnPayment);
            panelSidebar.Controls.Add(pictureLogo);
            panelSidebar.Controls.Add(btnDashboard);
            panelSidebar.Controls.Add(btnMenu);
            panelSidebar.Controls.Add(btnOrders);
            panelSidebar.Controls.Add(btnKitchen);
            panelSidebar.Controls.Add(btnDelivery);
            panelSidebar.Controls.Add(btnReports);
            panelSidebar.Controls.Add(btnSettings);
            panelSidebar.Controls.Add(btnLogout);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(240, 1047);
            panelSidebar.TabIndex = 2;
            panelSidebar.Paint += panelSidebar_Paint_1;
            // 
            // btnuser
            // 
            btnuser.Location = new Point(68, 601);
            btnuser.Name = "btnuser";
            btnuser.Size = new Size(112, 34);
            btnuser.TabIndex = 11;
            btnuser.Text = "User";
            btnuser.UseVisualStyleBackColor = true;
            btnuser.Click += btnuser_Click_1;
            // 
            // btnPayment
            // 
            btnPayment.Location = new Point(68, 681);
            btnPayment.Name = "btnPayment";
            btnPayment.Size = new Size(112, 34);
            btnPayment.TabIndex = 10;
            btnPayment.Text = "Payment";
            btnPayment.UseVisualStyleBackColor = true;
            btnPayment.Click += btnPayment_Click;
            // 
            // pictureLogo
            // 
            pictureLogo.Location = new Point(15, 20);
            pictureLogo.Name = "pictureLogo";
            pictureLogo.Size = new Size(200, 120);
            pictureLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureLogo.TabIndex = 0;
            pictureLogo.TabStop = false;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.SlateGray;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(10, 170);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(220, 55);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click_1;
            // 
            // btnMenu
            // 
            btnMenu.FlatAppearance.BorderSize = 0;
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnMenu.ForeColor = Color.White;
            btnMenu.Location = new Point(10, 240);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(220, 55);
            btnMenu.TabIndex = 2;
            btnMenu.Text = "Menu Management";
            btnMenu.Click += btnMenu_Click_1;
            // 
            // btnOrders
            // 
            btnOrders.FlatAppearance.BorderSize = 0;
            btnOrders.FlatStyle = FlatStyle.Flat;
            btnOrders.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnOrders.ForeColor = Color.White;
            btnOrders.Location = new Point(10, 310);
            btnOrders.Name = "btnOrders";
            btnOrders.Size = new Size(220, 55);
            btnOrders.TabIndex = 3;
            btnOrders.Text = "Order Management";
            btnOrders.Click += btnOrders_Click_1;
            // 
            // btnKitchen
            // 
            btnKitchen.FlatAppearance.BorderSize = 0;
            btnKitchen.FlatStyle = FlatStyle.Flat;
            btnKitchen.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnKitchen.ForeColor = Color.White;
            btnKitchen.Location = new Point(10, 380);
            btnKitchen.Name = "btnKitchen";
            btnKitchen.Size = new Size(220, 55);
            btnKitchen.TabIndex = 4;
            btnKitchen.Text = "Kitchen Management";
            btnKitchen.Click += btnKitchen_Click_1;
            // 
            // btnDelivery
            // 
            btnDelivery.FlatAppearance.BorderSize = 0;
            btnDelivery.FlatStyle = FlatStyle.Flat;
            btnDelivery.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDelivery.ForeColor = Color.White;
            btnDelivery.Location = new Point(10, 450);
            btnDelivery.Name = "btnDelivery";
            btnDelivery.Size = new Size(220, 55);
            btnDelivery.TabIndex = 5;
            btnDelivery.Text = "Delivery Management";
            btnDelivery.Click += btnDelivery_Click_1;
            // 
            // btnReports
            // 
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnReports.ForeColor = Color.White;
            btnReports.Location = new Point(10, 520);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(220, 55);
            btnReports.TabIndex = 6;
            btnReports.Text = "Reports";
            btnReports.Click += btnReports_Click_1;
            // 
            // btnSettings
            // 
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSettings.ForeColor = Color.White;
            btnSettings.Location = new Point(10, 734);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(220, 55);
            btnSettings.TabIndex = 7;
            btnSettings.Text = "Settings";
            btnSettings.Click += btnSettings_Click_2;
            // 
            // btnLogout
            // 
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(10, 980);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(220, 55);
            btnLogout.TabIndex = 8;
            btnLogout.Text = "Logout";
            btnLogout.Click += btnLogout_Click_1;
            // 
            // panelTopbar
            // 
            panelTopbar.BackColor = Color.White;
            panelTopbar.Controls.Add(lblTitle);
            panelTopbar.Controls.Add(lblSubTitle);
            panelTopbar.Dock = DockStyle.Top;
            panelTopbar.Location = new Point(240, 0);
            panelTopbar.Name = "panelTopbar";
            panelTopbar.Size = new Size(1560, 90);
            panelTopbar.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(25, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(203, 48);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Dashboard";
            // 
            // lblSubTitle
            // 
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("Segoe UI", 10F);
            lblSubTitle.ForeColor = Color.Gray;
            lblSubTitle.Location = new Point(30, 50);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(490, 28);
            lblSubTitle.TabIndex = 1;
            lblSubTitle.Text = "Welcome back, Admin! Here's what's happening today.";
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(245, 247, 250);
            panelMain.Controls.Add(panelTotalOrders);
            panelMain.Controls.Add(panelRevenue);
            panelMain.Controls.Add(panelCustomers);
            panelMain.Controls.Add(panelPending);
            panelMain.Controls.Add(panelDelivery);
            panelMain.Controls.Add(lblRecentOrders);
            panelMain.Controls.Add(dgvRecentOrders);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(240, 90);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1560, 957);
            panelMain.TabIndex = 0;
            panelMain.Paint += panelMain_Paint;
            // 
            // panelTotalOrders
            // 
            panelTotalOrders.BackColor = Color.White;
            panelTotalOrders.Controls.Add(lblOrdersTitle);
            panelTotalOrders.Controls.Add(lblTotalOrders);
            panelTotalOrders.Location = new Point(30, 30);
            panelTotalOrders.Name = "panelTotalOrders";
            panelTotalOrders.Size = new Size(250, 132);
            panelTotalOrders.TabIndex = 0;
            panelTotalOrders.Paint += panelTotalOrders_Paint;
            // 
            // lblOrdersTitle
            // 
            lblOrdersTitle.AutoSize = true;
            lblOrdersTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblOrdersTitle.Location = new Point(20, 20);
            lblOrdersTitle.Name = "lblOrdersTitle";
            lblOrdersTitle.Size = new Size(141, 30);
            lblOrdersTitle.TabIndex = 0;
            lblOrdersTitle.Text = "Total Orders";
            // 
            // lblTotalOrders
            // 
            lblTotalOrders.AutoSize = true;
            lblTotalOrders.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalOrders.ForeColor = Color.RoyalBlue;
            lblTotalOrders.Location = new Point(20, 50);
            lblTotalOrders.Name = "lblTotalOrders";
            lblTotalOrders.Size = new Size(50, 60);
            lblTotalOrders.TabIndex = 1;
            lblTotalOrders.Text = "0";
            lblTotalOrders.Click += lblTotalOrders_Click_1;
            // 
            // panelRevenue
            // 
            panelRevenue.BackColor = Color.White;
            panelRevenue.Controls.Add(lblRevenueTitle);
            panelRevenue.Controls.Add(lblRevenue);
            panelRevenue.Location = new Point(300, 30);
            panelRevenue.Name = "panelRevenue";
            panelRevenue.Size = new Size(250, 132);
            panelRevenue.TabIndex = 1;
            panelRevenue.Paint += panelRevenue_Paint_1;
            // 
            // lblRevenueTitle
            // 
            lblRevenueTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRevenueTitle.Location = new Point(20, 20);
            lblRevenueTitle.Name = "lblRevenueTitle";
            lblRevenueTitle.Size = new Size(159, 30);
            lblRevenueTitle.TabIndex = 0;
            lblRevenueTitle.Text = "Total Revenue";
            // 
            // lblRevenue
            // 
            lblRevenue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblRevenue.ForeColor = Color.SeaGreen;
            lblRevenue.Location = new Point(20, 50);
            lblRevenue.Name = "lblRevenue";
            lblRevenue.Size = new Size(159, 55);
            lblRevenue.TabIndex = 1;
            lblRevenue.Text = "$0";
            lblRevenue.Click += lblRevenue_Click;
            // 
            // panelCustomers
            // 
            panelCustomers.BackColor = Color.White;
            panelCustomers.Controls.Add(lblCustomersTitle);
            panelCustomers.Controls.Add(lblTotalCustomers);
            panelCustomers.Location = new Point(570, 30);
            panelCustomers.Name = "panelCustomers";
            panelCustomers.Size = new Size(250, 132);
            panelCustomers.TabIndex = 2;
            panelCustomers.Paint += panelCustomers_Paint_1;
            // 
            // lblCustomersTitle
            // 
            lblCustomersTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCustomersTitle.Location = new Point(20, 20);
            lblCustomersTitle.Name = "lblCustomersTitle";
            lblCustomersTitle.Size = new Size(193, 23);
            lblCustomersTitle.TabIndex = 0;
            lblCustomersTitle.Text = "Total Customers";
            // 
            // lblTotalCustomers
            // 
            lblTotalCustomers.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalCustomers.ForeColor = Color.MediumPurple;
            lblTotalCustomers.Location = new Point(20, 50);
            lblTotalCustomers.Name = "lblTotalCustomers";
            lblTotalCustomers.Size = new Size(100, 55);
            lblTotalCustomers.TabIndex = 1;
            lblTotalCustomers.Text = "0";
            lblTotalCustomers.Click += lblTotalCustomers_Click;
            // 
            // panelPending
            // 
            panelPending.BackColor = Color.White;
            panelPending.Controls.Add(lblPendingTitle);
            panelPending.Controls.Add(lblPendingOrders);
            panelPending.Location = new Point(840, 30);
            panelPending.Name = "panelPending";
            panelPending.Size = new Size(250, 132);
            panelPending.TabIndex = 3;
            panelPending.Paint += panelPending_Paint_1;
            // 
            // lblPendingTitle
            // 
            lblPendingTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPendingTitle.Location = new Point(20, 20);
            lblPendingTitle.Name = "lblPendingTitle";
            lblPendingTitle.Size = new Size(201, 23);
            lblPendingTitle.TabIndex = 0;
            lblPendingTitle.Text = "Pending Orders";
            // 
            // lblPendingOrders
            // 
            lblPendingOrders.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblPendingOrders.ForeColor = Color.Orange;
            lblPendingOrders.Location = new Point(63, 55);
            lblPendingOrders.Name = "lblPendingOrders";
            lblPendingOrders.Size = new Size(100, 55);
            lblPendingOrders.TabIndex = 1;
            lblPendingOrders.Text = "0";
            lblPendingOrders.Click += lblPendingOrders_Click;
            // 
            // panelDelivery
            // 
            panelDelivery.BackColor = Color.White;
            panelDelivery.Controls.Add(lblDeliveryTitle);
            panelDelivery.Controls.Add(lblOutDelivery);
            panelDelivery.Location = new Point(1110, 30);
            panelDelivery.Name = "panelDelivery";
            panelDelivery.Size = new Size(250, 132);
            panelDelivery.TabIndex = 4;
            panelDelivery.Paint += panelDelivery_Paint;
            // 
            // lblDeliveryTitle
            // 
            lblDeliveryTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDeliveryTitle.Location = new Point(20, 12);
            lblDeliveryTitle.Name = "lblDeliveryTitle";
            lblDeliveryTitle.Size = new Size(207, 31);
            lblDeliveryTitle.TabIndex = 0;
            lblDeliveryTitle.Text = "Out For Delivery";
            // 
            // lblOutDelivery
            // 
            lblOutDelivery.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblOutDelivery.ForeColor = Color.DeepSkyBlue;
            lblOutDelivery.Location = new Point(20, 50);
            lblOutDelivery.Name = "lblOutDelivery";
            lblOutDelivery.Size = new Size(100, 55);
            lblOutDelivery.TabIndex = 1;
            lblOutDelivery.Text = "0";
            lblOutDelivery.Click += lblOutDelivery_Click;
            // 
            // lblRecentOrders
            // 
            lblRecentOrders.AutoSize = true;
            lblRecentOrders.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblRecentOrders.Location = new Point(30, 180);
            lblRecentOrders.Name = "lblRecentOrders";
            lblRecentOrders.Size = new Size(256, 48);
            lblRecentOrders.TabIndex = 5;
            lblRecentOrders.Text = "Recent Orders";
            // 
            // dgvRecentOrders
            // 
            dgvRecentOrders.AllowUserToAddRows = false;
            dgvRecentOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentOrders.BackgroundColor = Color.White;
            dgvRecentOrders.BorderStyle = BorderStyle.None;
            dgvRecentOrders.ColumnHeadersHeight = 40;
            dgvRecentOrders.Columns.AddRange(new DataGridViewColumn[] { colOrderId, colItems, colStatus, colPrice });
            dgvRecentOrders.Location = new Point(30, 240);
            dgvRecentOrders.Name = "dgvRecentOrders";
            dgvRecentOrders.RowHeadersVisible = false;
            dgvRecentOrders.RowHeadersWidth = 62;
            dgvRecentOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentOrders.Size = new Size(700, 500);
            dgvRecentOrders.TabIndex = 6;
            dgvRecentOrders.CellContentClick += dgvRecentOrders_CellContentClick_1;
            // 
            // colOrderId
            // 
            colOrderId.HeaderText = "Order ID";
            colOrderId.MinimumWidth = 8;
            colOrderId.Name = "colOrderId";
            // 
            // colItems
            // 
            colItems.HeaderText = "Items";
            colItems.MinimumWidth = 8;
            colItems.Name = "colItems";
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 8;
            colStatus.Name = "colStatus";
            // 
            // colPrice
            // 
            colPrice.HeaderText = "Price";
            colPrice.MinimumWidth = 8;
            colPrice.Name = "colPrice";
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1800, 1047);
            Controls.Add(panelMain);
            Controls.Add(panelTopbar);
            Controls.Add(panelSidebar);
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Dashboard";
            Load += AdminForm_Load_2;
            panelSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureLogo).EndInit();
            panelTopbar.ResumeLayout(false);
            panelTopbar.PerformLayout();
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            panelTotalOrders.ResumeLayout(false);
            panelTotalOrders.PerformLayout();
            panelRevenue.ResumeLayout(false);
            panelCustomers.ResumeLayout(false);
            panelPending.ResumeLayout(false);
            panelDelivery.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecentOrders).EndInit();
            ResumeLayout(false);


        }

        #endregion

        private Panel panelSidebar;
        private PictureBox pictureLogo;

        private Button btnDashboard;
        private Button btnMenu;
        private Button btnOrders;
        private Button btnKitchen;
        private Button btnDelivery;
        private Button btnReports;
        private Button btnSettings;
        private Button btnLogout;

        private Panel panelTopbar;
        private Label lblTitle;
        private Label lblSubTitle;

        private Panel panelMain;

        private Panel panelTotalOrders;
        private Label lblOrdersTitle;
        private Label lblTotalOrders;

        private Panel panelRevenue;
        private Label lblRevenueTitle;
        private Label lblRevenue;

        private Panel panelCustomers;
        private Label lblCustomersTitle;
        private Label lblTotalCustomers;

        private Panel panelPending;
        private Label lblPendingTitle;
        private Label lblPendingOrders;

        private Panel panelDelivery;
        private Label lblDeliveryTitle;
        private Label lblOutDelivery;

        private Label lblRecentOrders;

        private DataGridView dgvRecentOrders;

        private DataGridViewTextBoxColumn colOrderId;
        private DataGridViewTextBoxColumn colItems;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colPrice;
        private Button btnPayment;
        private Button btnuser;
    }
}
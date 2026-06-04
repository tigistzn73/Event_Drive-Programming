using Microsoft.AspNetCore.Identity;
using MyApp.API.DTOs;
using nebii;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace belay
{
    public partial class AdminForm : Form
    {
        // =========================================
        // API CLIENT
        // =========================================
        private readonly ApiClient api =
            new ApiClient();

        // =========================================
        // CONSTRUCTOR
        // =========================================
        public AdminForm()
        {
            InitializeComponent();

            this.Load +=
                AdminForm_Load;
        }

        // =========================================
        // FORM LOAD
        // =========================================
        private async void AdminForm_Load(
            object sender,
            EventArgs e)
        {
            try
            {
                // =====================================
                // FORM DESIGN
                // =====================================
                this.BackColor =
                    Color.FromArgb(245, 247, 250);

                this.WindowState =
                    FormWindowState.Maximized;

                // =====================================
                // SIDEBAR DESIGN
                // =====================================
                panelSidebar.BackColor =
                    Color.FromArgb(30, 41, 59);

                panelSidebar.Width = 230;

                // =====================================
                // TOPBAR DESIGN
                // =====================================
                panelTopbar.BackColor =
                    Color.White;

                panelTopbar.Height = 100;

                // =====================================
                // MAIN PANEL DESIGN
                // =====================================
                panelMain.BackColor =
                    Color.FromArgb(245, 247, 250);

                // =====================================
                // BUTTON DESIGN
                // =====================================
                DesignSidebarButton(btnDashboard);
                DesignSidebarButton(btnMenu);
                DesignSidebarButton(btnOrders);
                DesignSidebarButton(btnKitchen);
                DesignSidebarButton(btnDelivery);
                DesignSidebarButton(btnReports);
                DesignSidebarButton(btnSettings);
                DesignSidebarButton(btnLogout);

                // =====================================
                // ACTIVE BUTTON
                // =====================================
                btnDashboard.BackColor =
                    Color.RoyalBlue;

                // =====================================
                // CARD DESIGN
                // =====================================
                DesignCard(panelTotalOrders);
                DesignCard(panelRevenue);
                DesignCard(panelCustomers);
                DesignCard(panelPending);
                DesignCard(panelDelivery);

                // =====================================
                // LABEL DESIGN
                // =====================================
                lblTitle.Font =
                    new Font(
                        "Segoe UI",
                        24,
                        FontStyle.Bold);

                lblSubTitle.Font =
                    new Font(
                        "Segoe UI",
                        12,
                        FontStyle.Regular);

                lblSubTitle.ForeColor =
                    Color.Gray;

                // =====================================
                // TOTAL LABELS
                // =====================================
                lblTotalOrders.Font =
                    new Font(
                        "Segoe UI",
                        28,
                        FontStyle.Bold);

                lblRevenue.Font =
                    new Font(
                        "Segoe UI",
                        28,
                        FontStyle.Bold);

                lblTotalCustomers.Font =
                    new Font(
                        "Segoe UI",
                        28,
                        FontStyle.Bold);

                lblPendingOrders.Font =
                    new Font(
                        "Segoe UI",
                        28,
                        FontStyle.Bold);

                lblOutDelivery.Font =
                    new Font(
                        "Segoe UI",
                        28,
                        FontStyle.Bold);

                // =====================================
                // LABEL COLORS
                // =====================================
                lblTotalOrders.ForeColor =
                    Color.RoyalBlue;

                lblRevenue.ForeColor =
                    Color.SeaGreen;

                lblTotalCustomers.ForeColor =
                    Color.MediumPurple;

                lblPendingOrders.ForeColor =
                    Color.Orange;

                lblOutDelivery.ForeColor =
                    Color.DeepSkyBlue;

                // =====================================
                // DATAGRIDVIEW DESIGN
                // =====================================
                dgvRecentOrders.BackgroundColor =
                    Color.White;

                dgvRecentOrders.BorderStyle =
                    BorderStyle.None;

                dgvRecentOrders.AllowUserToAddRows =
                    false;

                dgvRecentOrders.AllowUserToDeleteRows =
                    false;

                dgvRecentOrders.ReadOnly =
                    true;

                dgvRecentOrders.RowHeadersVisible =
                    false;

                dgvRecentOrders.SelectionMode =
                    DataGridViewSelectionMode
                    .FullRowSelect;

                dgvRecentOrders.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode
                    .Fill;

                dgvRecentOrders.ColumnHeadersHeight =
                    45;

                dgvRecentOrders.RowTemplate.Height =
                    40;

                dgvRecentOrders.EnableHeadersVisualStyles =
                    false;

                dgvRecentOrders.ColumnHeadersDefaultCellStyle.BackColor =
                    Color.FromArgb(240, 240, 240);

                dgvRecentOrders.ColumnHeadersDefaultCellStyle.ForeColor =
                    Color.Black;

                dgvRecentOrders.ColumnHeadersDefaultCellStyle.Font =
                    new Font(
                        "Segoe UI",
                        11,
                        FontStyle.Bold);

                dgvRecentOrders.DefaultCellStyle.Font =
                    new Font(
                        "Segoe UI",
                        10,
                        FontStyle.Regular);

                dgvRecentOrders.DefaultCellStyle.SelectionBackColor =
                    Color.RoyalBlue;

                dgvRecentOrders.DefaultCellStyle.SelectionForeColor =
                    Color.White;

                dgvRecentOrders.GridColor =
                    Color.LightGray;

                // =====================================
                // CLEAR OLD COLUMNS
                // =====================================
                dgvRecentOrders.Columns.Clear();

                // =====================================
                // ADD COLUMNS
                // =====================================
                dgvRecentOrders.Columns.Add(
                    "OrderId",
                    "Order ID");

                dgvRecentOrders.Columns.Add(
                    "Items",
                    "Items");

                dgvRecentOrders.Columns.Add(
                    "Status",
                    "Status");

                dgvRecentOrders.Columns.Add(
                    "Price",
                    "Price");

                // =====================================
                // LOAD ORDERS FROM API
                // =====================================
                var orders =
                    await api.GetOrdersAsync();

                // =====================================
                // IF API RETURNS NULL
                // =====================================
                if (orders == null)
                {
                    return;
                }

                // =====================================
                // TOTAL ORDERS
                // =====================================
                lblTotalOrders.Text =
                    orders.Count.ToString();

                // =====================================
                // TOTAL REVENUE
                // =====================================
                decimal revenue =
                    orders.Sum(x =>
                        x.TotalAmount);

                lblRevenue.Text =
                    "$" + revenue.ToString("0");

                // =====================================
                // TOTAL CUSTOMERS
                // =====================================
                int customers =
                    orders.Select(x =>
                        x.CustomerName)
                    .Distinct()
                    .Count();

                lblTotalCustomers.Text =
                    customers.ToString();

                // =====================================
                // PENDING ORDERS
                // =====================================
                int pending =
                    orders.Count(x =>
                        x.Status == "Pending");

                lblPendingOrders.Text =
                    pending.ToString();

                // =====================================
                // OUT FOR DELIVERY
                // =====================================
                int delivery =
                    orders.Count(x =>
                        x.Status == "Delivered");

                lblOutDelivery.Text =
                    delivery.ToString();

                // =====================================
                // CLEAR ROWS
                // =====================================
                dgvRecentOrders.Rows.Clear();

                // =====================================
                // DISPLAY RECENT ORDERS
                // =====================================
                foreach (var order in
                    orders.Take(10))
                {
                    string items = "";

                    if (order.Items != null)
                    {
                        items =
                            string.Join(
                                ", ",
                                order.Items.Select(i =>
                                    i.ItemName));
                    }

                    dgvRecentOrders.Rows.Add(
                        "ORD-" + order.Id,
                        items,
                        order.Status,
                        "$" + order.TotalAmount
                            .ToString("0.00"));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading dashboard : "
                    + ex.Message);
            }
        }

        // =========================================
        // CARD DESIGN
        // =========================================
        private void DesignCard(
            Panel panel)
        {
            panel.BackColor =
                Color.White;

            panel.BorderStyle =
                BorderStyle.FixedSingle;
        }

        // =========================================
        // SIDEBAR BUTTON DESIGN
        // =========================================
        private void DesignSidebarButton(
            Button btn)
        {
            btn.FlatStyle =
                FlatStyle.Flat;

            btn.FlatAppearance.BorderSize =
                0;

            btn.BackColor =
                Color.FromArgb(30, 41, 59);

            btn.ForeColor =
                Color.White;

            btn.Font =
                new Font(
                    "Segoe UI",
                    12,
                    FontStyle.Bold);

            btn.Height = 55;

            btn.Cursor =
                Cursors.Hand;
        }

        // =========================================
        // MENU BUTTON
        // =========================================
        private void btnMenu_Click_1(
            object sender,
            EventArgs e)
        {

            AdminMenu product = new AdminMenu();
            product.TopLevel = false;
            product.FormBorderStyle = FormBorderStyle.None;
            panelMain.Controls.Clear();
            product.Dock = DockStyle.Fill;
            panelMain.Controls.Add(product);
            product.Show();








        }

        // =========================================
        // DASHBOARD BUTTON
        // =========================================
        private void btnDashboard_Click_1(
            object sender,
            EventArgs e)
        {
            AdminForm form =
                new AdminForm();

            form.Show();

            this.Hide();
        }

        // =========================================
        // ORDERS BUTTON
        // =========================================
        private void btnOrders_Click_1(
            object sender,
            EventArgs e)
        {


            OrderManagementForm product = new
            OrderManagementForm();
            product.TopLevel = false;
            product.FormBorderStyle = FormBorderStyle.None;
            panelMain.Controls.Clear();
            product.Dock = DockStyle.Fill;
            panelMain.Controls.Add(product);
            product.Show();


        }

        // =========================================
        // KITCHEN BUTTON
        // =========================================
        private void btnKitchen_Click_1(
            object sender,
            EventArgs e)
        {


            KitchenManagementForm product = new

            KitchenManagementForm();
            product.TopLevel = false;
            product.FormBorderStyle = FormBorderStyle.None;
            panelMain.Controls.Clear();
            product.Dock = DockStyle.Fill;
            panelMain.Controls.Add(product);
            product.Show();


        }

        // =========================================
        // DELIVERY BUTTON
        // =========================================
        private void btnDelivery_Click_1(
            object sender,
            EventArgs e)
        {




            DeliveryManagementForm product = new


            DeliveryManagementForm();
            product.TopLevel = false;
            product.FormBorderStyle = FormBorderStyle.None;
            panelMain.Controls.Clear();
            product.Dock = DockStyle.Fill;
            panelMain.Controls.Add(product);
            product.Show();
        }

        // =========================================
        // REPORT BUTTON
        // =========================================
        private void btnReports_Click_1(
            object sender,
            EventArgs e)
        {




            ReportForm product = new



            ReportForm();
            product.TopLevel = false;
            product.FormBorderStyle = FormBorderStyle.None;
            panelMain.Controls.Clear();
            product.Dock = DockStyle.Fill;
            panelMain.Controls.Add(product);
            product.Show();

        }

        // =========================================
        // SETTINGS BUTTON
        // =========================================
        private void btnSettings_Click_2(
            object sender,
            EventArgs e)
        {

            Settingss product = new

            Settingss();
            product.TopLevel = false;
            product.FormBorderStyle = FormBorderStyle.None;
            panelMain.Controls.Clear();
            product.Dock = DockStyle.Fill;
            panelMain.Controls.Add(product);
            product.Show();

        }

        // =========================================
        // LOGOUT BUTTON
        // =========================================
        private void btnLogout_Click_1(
            object sender,
            EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Logout ?",
                    "Confirm",
                    MessageBoxButtons.YesNo);

            if (result ==
                DialogResult.Yes)
            {
                hana login =
                    new hana();

                login.Show();

                this.Hide();
            }
        }

        // =========================================
        // EMPTY EVENTS
        // =========================================
        private void panelSidebar_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void label6_Click(
            object sender,
            EventArgs e)
        {

        }

        private void label7_Click(
            object sender,
            EventArgs e)
        {

        }

        private void label8_Click(
            object sender,
            EventArgs e)
        {

        }

        private void panel1_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void pictureLogo_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblTitle_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblSubTitle_Click(
            object sender,
            EventArgs e)
        {

        }

        private void panelTop_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panelOrder_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void lblOrdersTitle_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblTotalOrders_Click(
            object sender,
            EventArgs e)
        {

        }

        private void panelRevenue_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void lblRevenueTitle_Click(
            object sender,
            EventArgs e)
        {

        }

        private void panelCustomers_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panelPending_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panelChart_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void lblRecentOrders_Click(
            object sender,
            EventArgs e)
        {

        }

        private void dgvRecentOrders_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {

        }

        private void AdminForm_Load_1(
            object sender,
            EventArgs e)
        {

        }

        private void dgvRecentOrders_CellContentClick_1(
            object sender,
            DataGridViewCellEventArgs e)
        {

        }

        private void panelTotalOrders_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panelRevenue_Paint_1(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panelCustomers_Paint_1(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panelPending_Paint_1(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panelDelivery_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void lblTotalOrders_Click_1(
            object sender,
            EventArgs e)
        {

        }

        private void lblRevenue_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblTotalCustomers_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblPendingOrders_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblOutDelivery_Click(
            object sender,
            EventArgs e)
        {

        }

        private void panelSidebar_Paint_1(
            object sender,
            PaintEventArgs e)
        {

        }

        private void AdminForm_Load_2(
            object sender,
            EventArgs e)
        {

        }

        private void panelMain_Paint(
            object sender,
            PaintEventArgs e)
        {

        }


        private void btnPayment_Click(object sender, EventArgs e)
        {

            PaymentManagementForm product = new PaymentManagementForm();
            product.TopLevel = false;
            product.FormBorderStyle = FormBorderStyle.None;
            panelMain.Controls.Clear();
            product.Dock = DockStyle.Fill;
            panelMain.Controls.Add(product);
            product.Show();
        }

        private void btnuser_Click_1(object sender, EventArgs e)
        {
            // CLEAR PANEL
            panelMain.Controls.Clear();

            // CREATE FORM
            UserForm2 userForm = new UserForm2();

            // FORM SETTINGS
            userForm.TopLevel = false;

            userForm.FormBorderStyle =
                FormBorderStyle.None;

            userForm.Dock = DockStyle.Fill;

            // ADD FORM TO PANEL
            panelMain.Controls.Add(userForm);

            // SHOW FORM
            userForm.Show();
        }
    }
}
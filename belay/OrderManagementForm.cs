using MyApp.API.DTOs;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace belay
{
    public partial class OrderManagementForm : Form
    {
        // =========================================
        // API CLIENT
        // =========================================
        private readonly ApiClient api =
            new ApiClient();

        // =========================================
        // ORDER LIST
        // =========================================
        private List<OrderDto> allOrders =
            new List<OrderDto>();

        // =========================================
        // CONSTRUCTOR
        // =========================================
        public OrderManagementForm()
        {
            InitializeComponent();
        }

        // =========================================
        // FORM LOAD
        // =========================================
        private async void OrderManagementForm_Load(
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

                // =====================================
                // PANEL DESIGN
                // =====================================
                panelTotalOrders.BackColor =
                    Color.White;

                panelCompletedOrders.BackColor =
                    Color.White;

                panelPendingOrders.BackColor =
                    Color.White;

                panelCancelledOrders.BackColor =
                    Color.White;

                panel6.BackColor =
                    Color.White;

                // =====================================
                // PANEL BORDER
                // =====================================
                panelTotalOrders.BorderStyle =
                    BorderStyle.FixedSingle;

                panelCompletedOrders.BorderStyle =
                    BorderStyle.FixedSingle;

                panelPendingOrders.BorderStyle =
                    BorderStyle.FixedSingle;

                panelCancelledOrders.BorderStyle =
                    BorderStyle.FixedSingle;

                panel6.BorderStyle =
                    BorderStyle.FixedSingle;

                // =====================================
                // BUTTON DESIGN
                // =====================================
                btnApplyFilters.BackColor =
                    Color.RoyalBlue;

                btnApplyFilters.ForeColor =
                    Color.White;

                btnApplyFilters.FlatStyle =
                    FlatStyle.Flat;

                btnApplyFilters.FlatAppearance.BorderSize =
                    0;

                btnResetFilters.BackColor =
                    Color.Gainsboro;

                btnResetFilters.ForeColor =
                    Color.Black;

                btnResetFilters.FlatStyle =
                    FlatStyle.Flat;

                btnResetFilters.FlatAppearance.BorderSize =
                    0;

                btnRefresh.BackColor =
                    Color.RoyalBlue;

                btnRefresh.ForeColor =
                    Color.White;

                btnRefresh.FlatStyle =
                    FlatStyle.Flat;

                btnRefresh.FlatAppearance.BorderSize =
                    0;

                // =====================================
                // COMBOBOX ITEMS
                // =====================================
                cmbStatus.Items.Clear();

                cmbStatus.Items.Add(
                    "All Status");

                cmbStatus.Items.Add(
                    "Pending");

                cmbStatus.Items.Add(
                    "Preparing");

                cmbStatus.Items.Add(
                    "Completed");

                cmbStatus.Items.Add(
                    "Cancelled");

                cmbStatus.Items.Add(
                    "Delivered");

                cmbStatus.SelectedIndex = 0;

                cmbType.Items.Clear();

                cmbType.Items.Add(
                    "All Types");

                cmbType.Items.Add(
                    "Dine In");

                cmbType.Items.Add(
                    "Takeaway");

                cmbType.Items.Add(
                    "Delivery");

                cmbType.SelectedIndex = 0;

                // =====================================
                // LISTVIEW DESIGN
                // =====================================
                lvOrders.View =
                    View.Details;

                lvOrders.FullRowSelect =
                    true;

                lvOrders.GridLines =
                    true;

                lvOrders.HideSelection =
                    false;

                lvOrders.BackColor =
                    Color.White;

                lvOrders.Font =
                    new Font(
                        "Segoe UI",
                        10,
                        FontStyle.Regular);

                // =====================================
                // CLEAR OLD COLUMNS
                // =====================================
                lvOrders.Columns.Clear();

                // =====================================
                // ADD COLUMNS
                // =====================================
                lvOrders.Columns.Add(
                    "Order ID",
                    120);

                lvOrders.Columns.Add(
                    "Customer",
                    180);

                lvOrders.Columns.Add(
                    "Type",
                    150);

                lvOrders.Columns.Add(
                    "Items",
                    220);

                lvOrders.Columns.Add(
                    "Total",
                    100);

                lvOrders.Columns.Add(
                    "Status",
                    120);

                lvOrders.Columns.Add(
                    "Order Time",
                    180);

                lvOrders.Columns.Add(
                    "Actions",
                    100);

                // =====================================
                // LOAD ORDERS
                // =====================================
                allOrders =
                    await api.GetOrdersAsync();

                if (allOrders != null)
                {
                    // =================================
                    // TOTAL ORDERS
                    // =================================
                    lblTotalOrders.Text =
                        allOrders.Count
                        .ToString();

                    // =================================
                    // COMPLETED ORDERS
                    // =================================
                    lblCompletedOrders.Text =
                        allOrders.Count(x =>
                            x.Status ==
                            "Completed")
                        .ToString();

                    // =================================
                    // PENDING ORDERS
                    // =================================
                    lblPendingOrders.Text =
                        allOrders.Count(x =>
                            x.Status ==
                            "Pending")
                        .ToString();

                    // =================================
                    // CANCELLED ORDERS
                    // =================================
                    lblCancelledOrders.Text =
                        allOrders.Count(x =>
                            x.Status ==
                            "Cancelled")
                        .ToString();

                    // =================================
                    // DISPLAY ORDERS
                    // =================================
                    DisplayOrders(allOrders);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading orders : "
                    + ex.Message);
            }
        }

        // =========================================
        // DISPLAY ORDERS
        // =========================================
        private void DisplayOrders(
            List<OrderDto> orders)
        {
            lvOrders.Items.Clear();

            foreach (var order in orders)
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

                // =====================================
                // FIX EMPTY ORDER TIME
                // =====================================
                string orderTime =
                    order.OrderTime.Year < 2000
                    ? DateTime.Now.ToString(
                        "MMM dd, yyyy hh:mm tt")
                    : order.OrderTime.ToString(
                        "MMM dd, yyyy hh:mm tt");

                // =====================================
                // FIX EMPTY ORDER TYPE
                // =====================================
                string orderType =
                    string.IsNullOrWhiteSpace(
                        order.OrderType)
                    ? "Delivery"
                    : order.OrderType;

                ListViewItem item =
                    new ListViewItem(
                        "ORD-" + order.Id);

                item.SubItems.Add(
                    order.CustomerName);

                item.SubItems.Add(
                    orderType);

                item.SubItems.Add(
                    items);

                item.SubItems.Add(
                    "$" +
                    order.TotalAmount
                    .ToString("0.00"));

                item.SubItems.Add(
                    order.Status);

                item.SubItems.Add(
                    orderTime);

                item.SubItems.Add(
                    "View");

                lvOrders.Items.Add(item);
            }
        }

        // =========================================
        // APPLY FILTERS
        // =========================================
        private void btnApplyFilters_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                var filtered =
                    allOrders.AsQueryable();

                // =================================
                // SEARCH FILTER
                // =================================
                if (!string.IsNullOrWhiteSpace(
                    txtSearch.Text))
                {
                    filtered =
                        filtered.Where(x =>
                            x.CustomerName
                            .ToLower()
                            .Contains(
                                txtSearch.Text
                                .ToLower())
                            ||
                            x.Id.ToString()
                            .Contains(
                                txtSearch.Text));
                }

                // =================================
                // STATUS FILTER
                // =================================
                if (cmbStatus.Text !=
                    "All Status")
                {
                    filtered =
                        filtered.Where(x =>
                            x.Status ==
                            cmbStatus.Text);
                }

                // =================================
                // TYPE FILTER
                // =================================
                if (cmbType.Text !=
                    "All Types")
                {
                    filtered =
                        filtered.Where(x =>
                            x.OrderType ==
                            cmbType.Text);
                }

                // =================================
                // DATE FILTER
                // =================================
                filtered =
                    filtered.Where(x =>
                        x.OrderTime.Date ==
                        dtpFrom.Value.Date);

                // =================================
                // DISPLAY FILTERED
                // =================================
                DisplayOrders(
                    filtered.ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // =========================================
        // RESET FILTERS
        // =========================================
        private void btnResetFilters_Click(
            object sender,
            EventArgs e)
        {
            txtSearch.Clear();

            cmbStatus.SelectedIndex = 0;

            cmbType.SelectedIndex = 0;

            DisplayOrders(allOrders);
        }

        // =========================================
        // REFRESH BUTTON
        // =========================================
        private async void btnRefresh_Click(
            object sender,
            EventArgs e)
        {
            allOrders =
                await api.GetOrdersAsync();

            DisplayOrders(allOrders);
        }

        // =========================================
        // EMPTY EVENTS
        // =========================================
        private void label4_Click(
            object sender,
            EventArgs e)
        {

        }

        private void button4_Click(
            object sender,
            EventArgs e)
        {

        }

        private void label12_Click(
            object sender,
            EventArgs e)
        {

        }

        private void label8_Click(
            object sender,
            EventArgs e)
        {

        }

        private void panelTotalOrders_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void lblTotalOrders_Click(
            object sender,
            EventArgs e)
        {

        }

        private void panelCompletedOrders_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panelPendingOrders_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void lblPendingOrders_Click(
            object sender,
            EventArgs e)
        {

        }

        private void panelCancelledOrders_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panel6_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void lblFiltersTitle_Click(
            object sender,
            EventArgs e)
        {

        }

        private void txtSearch_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void cmbStatus_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {

        }

        private void cmbType_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {

        }

        private void dtpFrom_ValueChanged(
            object sender,
            EventArgs e)
        {

        }

        private void lvOrders_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {

        }

        private void lblCompletedOrders_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblCancelledOrders_Click(
            object sender,
            EventArgs e)
        {

        }
    }
}
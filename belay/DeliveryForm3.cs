using MyApp.API.DTOs;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace belay
{
    public partial class DeliveryForm3 : Form
    {
        // =====================================
        // API CLIENT
        // =====================================
        private readonly ApiClient api =
            new ApiClient();

        // =====================================
        // CONSTRUCTOR
        // =====================================
        public DeliveryForm3()
        {
            InitializeComponent();

            // IMPORTANT
            this.Load += DeliveryForm3_Load;
        }

        // =====================================
        // FORM LOAD
        // =====================================
        private async void DeliveryForm3_Load(
            object sender,
            EventArgs e)
        {
            try
            {
                // =================================
                // FORM DESIGN
                // =================================
                this.BackColor =
                    Color.FromArgb(245, 247, 250);

                // =================================
                // PANELS
                // =================================
                panelAssigned.BackColor =
                    Color.CornflowerBlue;

                panelAssigneds.BackColor =
                    Color.IndianRed;

                panelOnWay.BackColor =
                    Color.LimeGreen;

                panelDelivered.BackColor =
                    Color.DarkMagenta;

                // =================================
                // LISTVIEW DESIGN
                // =================================
                SetupAssignedOrders();

                SetupPickedOrders();

                SetupOnWayOrders();

                SetupDeliveredOrders();

                // =================================
                // LOAD DATA
                // =================================
                await LoadDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // =====================================
        // LOAD DASHBOARD
        // =====================================
        private async System.Threading.Tasks.Task
            LoadDashboard()
        {
            var orders =
                (await api.GetOrdersAsync())
                .ToList();

            // =================================
            // TEST
            // =================================
            MessageBox.Show(
                "Total Orders : "
                + orders.Count);

            // =================================
            // FILTERS
            // =================================
            var assignedOrders =
                orders.Where(x =>
                    x.Status == "Ready")
                .ToList();

            var pickedOrders =
                orders.Where(x =>
                    x.Status == "Preparing")
                .ToList();

            var onWayOrders =
                orders.Where(x =>
                    x.Status == "Pending")
                .ToList();

            var deliveredOrders =
                orders.Where(x =>
                    x.Status == "Delivered")
                .ToList();

            // =================================
            // COUNTS
            // =================================
            lblAssignedCount.Text =
                assignedOrders.Count
                .ToString();

            lblPickedUpCount.Text =
                pickedOrders.Count
                .ToString();

            lblOnWayCount.Text =
                onWayOrders.Count
                .ToString();

            lblDeliveredCount.Text =
                deliveredOrders.Count
                .ToString();

            // =================================
            // DISPLAY
            // =================================
            DisplayAssignedOrders(
                assignedOrders);

            DisplayPickedOrders(
                pickedOrders);

            DisplayOnWayOrders(
                onWayOrders);

            DisplayDeliveredOrders(
                deliveredOrders);
        }

        // =====================================
        // ASSIGNED LISTVIEW
        // =====================================
        private void SetupAssignedOrders()
        {
            lvAssignedOrders.View =
                View.Details;

            lvAssignedOrders.FullRowSelect =
                true;

            lvAssignedOrders.GridLines =
                true;

            lvAssignedOrders.HideSelection =
                false;

            lvAssignedOrders.Columns.Clear();

            lvAssignedOrders.Columns.Add(
                "Order ID", 100);

            lvAssignedOrders.Columns.Add(
                "Customer", 180);

            lvAssignedOrders.Columns.Add(
                "Address", 180);

            lvAssignedOrders.Columns.Add(
                "Order Time", 120);

            lvAssignedOrders.Columns.Add(
                "Status", 120);

            lvAssignedOrders.Columns.Add(
                "Action", 120);
        }

        // =====================================
        // PICKED LISTVIEW
        // =====================================
        private void SetupPickedOrders()
        {
            lvPickedOrders.View =
                View.Details;

            lvPickedOrders.FullRowSelect =
                true;

            lvPickedOrders.GridLines =
                true;

            lvPickedOrders.HideSelection =
                false;

            lvPickedOrders.Columns.Clear();

            lvPickedOrders.Columns.Add(
                "Order ID", 100);

            lvPickedOrders.Columns.Add(
                "Customer", 180);

            lvPickedOrders.Columns.Add(
                "Address", 180);

            lvPickedOrders.Columns.Add(
                "Picked Up At", 120);

            lvPickedOrders.Columns.Add(
                "Status", 120);

            lvPickedOrders.Columns.Add(
                "Action", 120);
        }

        // =====================================
        // ON WAY LISTVIEW
        // =====================================
        private void SetupOnWayOrders()
        {
            lvOnWayOrders.View =
                View.Details;

            lvOnWayOrders.FullRowSelect =
                true;

            lvOnWayOrders.GridLines =
                true;

            lvOnWayOrders.HideSelection =
                false;

            lvOnWayOrders.Columns.Clear();

            lvOnWayOrders.Columns.Add(
                "Order ID", 100);

            lvOnWayOrders.Columns.Add(
                "Customer", 180);

            lvOnWayOrders.Columns.Add(
                "Address", 180);

            lvOnWayOrders.Columns.Add(
                "On Way Since", 120);

            lvOnWayOrders.Columns.Add(
                "Status", 120);

            lvOnWayOrders.Columns.Add(
                "Action", 120);
        }

        // =====================================
        // DELIVERED LISTVIEW
        // =====================================
        private void SetupDeliveredOrders()
        {
            lvDeliveredOrders.View =
                View.Details;

            lvDeliveredOrders.FullRowSelect =
                true;

            lvDeliveredOrders.GridLines =
                true;

            lvDeliveredOrders.HideSelection =
                false;

            lvDeliveredOrders.Columns.Clear();

            lvDeliveredOrders.Columns.Add(
                "Order ID", 100);

            lvDeliveredOrders.Columns.Add(
                "Customer", 180);

            lvDeliveredOrders.Columns.Add(
                "Address", 180);

            lvDeliveredOrders.Columns.Add(
                "Delivered At", 120);

            lvDeliveredOrders.Columns.Add(
                "Status", 120);
        }

        // =====================================
        // DISPLAY ASSIGNED
        // =====================================
        private void DisplayAssignedOrders(
            List<OrderDto> orders)
        {
            lvAssignedOrders.Items.Clear();

            foreach (var order in orders)
            {
                ListViewItem item =
                    new ListViewItem(
                        "ORD" + order.Id);

                item.SubItems.Add(
                    order.CustomerName);

                item.SubItems.Add(
                    "City Address");

                item.SubItems.Add(
                    order.OrderTime
                    .ToString("hh:mm tt"));

                item.SubItems.Add(
                    order.Status);

                item.SubItems.Add(
                    "Pick Up");

                lvAssignedOrders.Items.Add(item);
            }
        }

        // =====================================
        // DISPLAY PICKED
        // =====================================
        private void DisplayPickedOrders(
            List<OrderDto> orders)
        {
            lvPickedOrders.Items.Clear();

            foreach (var order in orders)
            {
                ListViewItem item =
                    new ListViewItem(
                        "ORD" + order.Id);

                item.SubItems.Add(
                    order.CustomerName);

                item.SubItems.Add(
                    "City Address");

                item.SubItems.Add(
                    order.OrderTime
                    .ToString("hh:mm tt"));

                item.SubItems.Add(
                    order.Status);

                item.SubItems.Add(
                    "On The Way");

                lvPickedOrders.Items.Add(item);
            }
        }

        // =====================================
        // DISPLAY ON WAY
        // =====================================
        private void DisplayOnWayOrders(
            List<OrderDto> orders)
        {
            lvOnWayOrders.Items.Clear();

            foreach (var order in orders)
            {
                ListViewItem item =
                    new ListViewItem(
                        "ORD" + order.Id);

                item.SubItems.Add(
                    order.CustomerName);

                item.SubItems.Add(
                    "City Address");

                item.SubItems.Add(
                    order.OrderTime
                    .ToString("hh:mm tt"));

                item.SubItems.Add(
                    order.Status);

                item.SubItems.Add(
                    "Delivered");

                lvOnWayOrders.Items.Add(item);
            }
        }

        // =====================================
        // DISPLAY DELIVERED
        // =====================================
        private void DisplayDeliveredOrders(
            List<OrderDto> orders)
        {
            lvDeliveredOrders.Items.Clear();

            foreach (var order in orders)
            {
                ListViewItem item =
                    new ListViewItem(
                        "ORD" + order.Id);

                item.SubItems.Add(
                    order.CustomerName);

                item.SubItems.Add(
                    "City Address");

                item.SubItems.Add(
                    order.OrderTime
                    .ToString("hh:mm tt"));

                item.SubItems.Add(
                    order.Status);

                lvDeliveredOrders.Items.Add(item);
            }
        }

        // =====================================
        // EVENTS
        // =====================================
        private void label1_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblAssignedCount_Click(
            object sender,
            EventArgs e)
        {

        }

        private void panelAssigned_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panelAssigneds_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void lblPickedUpCount_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblOnWayCount_Click(
            object sender,
            EventArgs e)
        {

        }

        private void panelOnWay_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panelDelivered_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void lblDeliveredCount_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lvAssignedOrders_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {

        }

        private void lvPickedOrders_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {

        }

        private void lvOnWayOrders_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {

        }

        private void lvDeliveredOrders_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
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
    }
}
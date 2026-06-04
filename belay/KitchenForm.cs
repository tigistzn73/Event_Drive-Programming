using belay;
using MyApp.API.DTOs;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace nebii
{
    public partial class KitchenForm : Form
    {
        // =====================================
        // API CLIENT
        // =====================================
        private readonly ApiClient api =
            new ApiClient();

        // =====================================
        // ORDER LISTS
        // =====================================
        private List<OrderDto> incomingOrders =
            new List<OrderDto>();

        private List<OrderDto> preparingOrders =
            new List<OrderDto>();

        private List<OrderDto> readyOrders =
            new List<OrderDto>();

        // =====================================
        // CONSTRUCTOR
        // =====================================
        public KitchenForm()
        {
            InitializeComponent();
        }

        // =====================================
        // FORM LOAD
        // =====================================
        private async void KitchenForm_Load(
            object sender,
            EventArgs e)
        {
            // =================================
            // FORM COLOR
            // =================================
            this.BackColor =
                Color.FromArgb(245, 247, 250);

            // =================================
            // PANELS
            // =================================
            panelIncoming.BackColor =
                Color.MistyRose;

            panelPreparing.BackColor =
                Color.Khaki;

            panelReady.BackColor =
                Color.Honeydew;

            panelCompleted.BackColor =
                Color.LightCyan;

            // =================================
            // LOAD TABLE DESIGN
            // =================================
            SetupIncomingTable();

            SetupPreparingTable();

            SetupReadyTable();

            // =================================
            // LOAD DATA
            // =================================
            await LoadKitchenData();
        }

        // =====================================
        // LOAD ALL DATA
        // =====================================
        private async System.Threading.Tasks.Task
            LoadKitchenData()
        {
            try
            {
                // =============================
                // GET DATA FROM API
                // =============================
                incomingOrders =
                    (await api
                    .GetIncomingOrdersAsync())
                    .ToList();

                preparingOrders =
                    (await api
                    .GetPreparingOrdersAsync())
                    .ToList();

                readyOrders =
                    (await api
                    .GetReadyOrdersAsync())
                    .ToList();

                var completedToday =
      (await api
      .GetCompletedOrdersAsync(
          DateTime.Today))
      .ToList();

                // =============================
                // COUNTS
                // =============================
                lblIncomingCount.Text =
                    incomingOrders.Count
                    .ToString();

                lblPreparingCount.Text =
                    preparingOrders.Count
                    .ToString();

                lblReadyCount.Text =
                    readyOrders.Count
                    .ToString();

                lblCompletedCount.Text =
                    completedToday.Count
                    .ToString();

                // =============================
                // DISPLAY TABLES
                // =============================
                DisplayIncomingOrders();

                DisplayPreparingOrders();

                DisplayReadyOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // =====================================
        // SETUP INCOMING TABLE
        // =====================================
        private void SetupIncomingTable()
        {
            lvIncomingOrders.View =
                View.Details;

            lvIncomingOrders.FullRowSelect =
                true;

            lvIncomingOrders.GridLines =
                true;

            lvIncomingOrders.Columns.Clear();

            lvIncomingOrders.Columns.Add(
                "Order ID", 100);

            lvIncomingOrders.Columns.Add(
                "Customer", 180);

            lvIncomingOrders.Columns.Add(
                "Items", 220);

            lvIncomingOrders.Columns.Add(
                "Order Time", 120);

            lvIncomingOrders.Columns.Add(
                "Status", 120);

            lvIncomingOrders.Columns.Add(
                "Action", 180);
        }

        // =====================================
        // SETUP PREPARING TABLE
        // =====================================
        private void SetupPreparingTable()
        {
            lvPreparingOrders.View =
                View.Details;

            lvPreparingOrders.FullRowSelect =
                true;

            lvPreparingOrders.GridLines =
                true;

            lvPreparingOrders.Columns.Clear();

            lvPreparingOrders.Columns.Add(
                "Order ID", 100);

            lvPreparingOrders.Columns.Add(
                "Customer", 180);

            lvPreparingOrders.Columns.Add(
                "Items", 220);

            lvPreparingOrders.Columns.Add(
                "Started At", 120);

            lvPreparingOrders.Columns.Add(
                "Status", 120);

            lvPreparingOrders.Columns.Add(
                "Action", 180);
        }

        // =====================================
        // SETUP READY TABLE
        // =====================================
        private void SetupReadyTable()
        {
            lvReadyOrders.View =
                View.Details;

            lvReadyOrders.FullRowSelect =
                true;

            lvReadyOrders.GridLines =
                true;

            lvReadyOrders.Columns.Clear();

            lvReadyOrders.Columns.Add(
                "Order ID", 100);

            lvReadyOrders.Columns.Add(
                "Customer", 180);

            lvReadyOrders.Columns.Add(
                "Items", 220);

            lvReadyOrders.Columns.Add(
                "Ready At", 120);

            lvReadyOrders.Columns.Add(
                "Status", 120);

            lvReadyOrders.Columns.Add(
                "Action", 180);
        }

        // =====================================
        // DISPLAY INCOMING
        // =====================================
        private void DisplayIncomingOrders()
        {
            lvIncomingOrders.Items.Clear();

            foreach (var order in incomingOrders)
            {
                string items =
                    string.Join(
                        ", ",
                        order.Items.Select(i =>
                            i.ItemName));

                ListViewItem item =
                    new ListViewItem(
                        "ORD" + order.Id);

                item.Tag = order.Id;

                item.SubItems.Add(
                    order.CustomerName);

                item.SubItems.Add(
                    items);

                item.SubItems.Add(
                    order.OrderTime
                    .ToString("hh:mm tt"));

                item.SubItems.Add(
                    order.Status);

                item.SubItems.Add(
                    "Start Preparing");

                lvIncomingOrders.Items
                    .Add(item);
            }
        }

        // =====================================
        // DISPLAY PREPARING
        // =====================================
        private void DisplayPreparingOrders()
        {
            lvPreparingOrders.Items.Clear();

            foreach (var order in preparingOrders)
            {
                string items =
                    string.Join(
                        ", ",
                        order.Items.Select(i =>
                            i.ItemName));

                ListViewItem item =
                    new ListViewItem(
                        "ORD" + order.Id);

                item.Tag = order.Id;

                item.SubItems.Add(
                    order.CustomerName);

                item.SubItems.Add(
                    items);

                item.SubItems.Add(
                    order.OrderTime
                    .ToString("hh:mm tt"));

                item.SubItems.Add(
                    order.Status);

                item.SubItems.Add(
                    "Mark Ready");

                lvPreparingOrders.Items
                    .Add(item);
            }
        }

        // =====================================
        // DISPLAY READY
        // =====================================
        private void DisplayReadyOrders()
        {
            lvReadyOrders.Items.Clear();

            foreach (var order in readyOrders)
            {
                string items =
                    string.Join(
                        ", ",
                        order.Items.Select(i =>
                            i.ItemName));

                ListViewItem item =
                    new ListViewItem(
                        "ORD" + order.Id);

                item.Tag = order.Id;

                item.SubItems.Add(
                    order.CustomerName);

                item.SubItems.Add(
                    items);

                item.SubItems.Add(
                    order.OrderTime
                    .ToString("hh:mm tt"));

                item.SubItems.Add(
                    order.Status);

                item.SubItems.Add(
                    "Mark Delivered");

                lvReadyOrders.Items
                    .Add(item);
            }
        }

        // =====================================
        // INCOMING CLICK
        // =====================================
        private async void
            lvIncomingOrders_DoubleClick(
            object sender,
            EventArgs e)
        {
            if (lvIncomingOrders
                .SelectedItems.Count == 0)
                return;

            int orderId =
                Convert.ToInt32(
                    lvIncomingOrders
                    .SelectedItems[0]
                    .Tag);

            bool updated =
                await api
                .UpdateOrderStatusAsync(
                    orderId,
                    "Preparing");

            if (updated)
            {
                await LoadKitchenData();
            }
        }

        // =====================================
        // PREPARING CLICK
        // =====================================
        private async void
            lvPreparingOrders_DoubleClick(
            object sender,
            EventArgs e)
        {
            if (lvPreparingOrders
                .SelectedItems.Count == 0)
                return;

            int orderId =
                Convert.ToInt32(
                    lvPreparingOrders
                    .SelectedItems[0]
                    .Tag);

            bool updated =
                await api
                .UpdateOrderStatusAsync(
                    orderId,
                    "Ready");

            if (updated)
            {
                await LoadKitchenData();
            }
        }

        // =====================================
        // READY CLICK
        // =====================================
        private async void
            lvReadyOrders_DoubleClick(
            object sender,
            EventArgs e)
        {
            if (lvReadyOrders
                .SelectedItems.Count == 0)
                return;

            int orderId =
                Convert.ToInt32(
                    lvReadyOrders
                    .SelectedItems[0]
                    .Tag);

            bool updated =
                await api
                .UpdateOrderStatusAsync(
                    orderId,
                    "Delivered");

            if (updated)
            {
                await LoadKitchenData();
            }
        }

        // =====================================
        // EMPTY EVENTS
        // =====================================
        private void panelIncoming_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void lblIncomingCount_Click(
            object sender,
            EventArgs e)
        {

        }

        private void panelPreparing_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void lblPreparingCount_Click(
            object sender,
            EventArgs e)
        {

        }

        private void panelReady_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void lblReadyCount_Click(
            object sender,
            EventArgs e)
        {

        }

        private void panelCompleted_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void lblCompletedCount_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lvIncomingOrders_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {

        }

        private void btnViewIncoming_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lvPreparingOrders_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {

        }

        private void btnViewPreparing_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lvReadyOrders_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {

        }

        private void btnViewReady_Click(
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
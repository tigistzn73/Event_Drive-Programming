using MyApp.API.DTOs;
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace belay
{
    public partial class HistoryForm : Form
    {
        // =====================================
        // API CLIENT
        // =====================================
        private readonly ApiClient api =
            new ApiClient();

        // =====================================
        // USER ID
        // =====================================
        private readonly int userId;

        // =====================================
        // CONSTRUCTOR
        // =====================================
        public HistoryForm(int userId)
        {
            InitializeComponent();

            this.userId = userId;
        }

        // =====================================
        // FORM LOAD
        // =====================================
        private async void HistoryForm_Load(
            object sender,
            EventArgs e)
        {
            SetupGrid();

            await LoadHistory();
        }

        // =====================================
        // GRID DESIGN
        // =====================================
        private void SetupGrid()
        {
            dgvHistory.Columns.Clear();

            dgvHistory.AllowUserToAddRows = false;

            dgvHistory.ReadOnly = true;

            dgvHistory.RowHeadersVisible = false;

            dgvHistory.SelectionMode =
                DataGridViewSelectionMode
                .FullRowSelect;

            dgvHistory.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode
                .Fill;

            dgvHistory.BackgroundColor =
                Color.White;

            // ORDER ID
            dgvHistory.Columns.Add(
                "OrderId",
                "Order ID");

            // DATE
            dgvHistory.Columns.Add(
                "Date",
                "Date");

            // ITEMS
            dgvHistory.Columns.Add(
                "Items",
                "Items");

            // TOTAL
            dgvHistory.Columns.Add(
                "Total",
                "Total");

            // STATUS
            dgvHistory.Columns.Add(
                "Status",
                "Status");

            // PAYMENT
            dgvHistory.Columns.Add(
                "Payment",
                "Payment");

            // VIEW BUTTON
            DataGridViewButtonColumn btn =
                new DataGridViewButtonColumn();

            btn.Name = "View";

            btn.HeaderText = "View";

            btn.Text = "View";

            btn.UseColumnTextForButtonValue =
                true;

            dgvHistory.Columns.Add(btn);
        }

        // =====================================
        // LOAD HISTORY
        // =====================================
        private async Task LoadHistory()
        {
            try
            {
                dgvHistory.Rows.Clear();

                var orders =
                    await api.GetOrdersAsync();

                if (orders == null)
                {
                    MessageBox.Show(
                        "No Orders Found");

                    return;
                }

                foreach (var order in orders)
                {
                    int itemCount = 0;

                    decimal total = 0;

                    // =============================
                    // COUNT ITEMS
                    // =============================
                    if (order.Items != null)
                    {
                        foreach (var item in order.Items)
                        {
                            itemCount += item.Quantity;

                            total +=
                                item.Price *
                                item.Quantity;
                        }
                    }

                    dgvHistory.Rows.Add(
                        order.Id,

                        order.OrderTime
                            .ToString(
                                "dd MMM yyyy hh:mm tt"),

                        itemCount + " Items",

                        "$" + total
                            .ToString("0.00"),

                        order.Status,

                        "Paid",

                        "View");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // =====================================
        // VIEW BUTTON
        // =====================================
        private void dgvHistory_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                    return;

                if (dgvHistory.Columns[e.ColumnIndex]
                    .Name == "View")
                {
                    int orderId =
                        Convert.ToInt32(
                            dgvHistory.Rows[e.RowIndex]
                            .Cells["OrderId"]
                            .Value);

                    ReceiptForm form =
                        new ReceiptForm(orderId);

                    form.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // =====================================
        // RECEIPT BUTTON
        // =====================================
        private void button2_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                if (dgvHistory.CurrentRow == null)
                {
                    MessageBox.Show(
                        "Select Order");

                    return;
                }

                int orderId =
                    Convert.ToInt32(
                        dgvHistory.CurrentRow
                        .Cells["OrderId"]
                        .Value);

                ReceiptForm form =
                    new ReceiptForm(orderId);

                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // =====================================
        // BACK BUTTON
        // =====================================
        private void btnBack_Click(
            object sender,
            EventArgs e)
        {
            this.Close();
        }
    }
}
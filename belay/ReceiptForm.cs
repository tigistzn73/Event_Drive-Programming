using MyApp.API.DTOs;
using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace belay
{
    public partial class ReceiptForm : Form
    {
        // =====================================
        // API CLIENT
        // =====================================
        private readonly ApiClient api =
            new ApiClient();

        // =====================================
        // ORDER ID
        // =====================================
        private readonly int orderId;

        // =====================================
        // PRINT DOCUMENT
        // =====================================
        private readonly PrintDocument printDocument =
            new PrintDocument();

        // =====================================
        // CONSTRUCTOR
        // =====================================
        public ReceiptForm(int orderId)
        {
            InitializeComponent();

            this.orderId = orderId;

            printDocument.PrintPage +=
                PrintDocument_PrintPage;
        }

        // =====================================
        // FORM LOAD
        // =====================================
        private async void ReceiptForm_Load(
            object sender,
            EventArgs e)
        {
            SetupGrid();

            await LoadReceipt();
        }

        // =====================================
        // GRID DESIGN
        // =====================================
        private void SetupGrid()
        {
            dgvReceipt.AllowUserToAddRows =
                false;

            dgvReceipt.ReadOnly =
                true;

            dgvReceipt.RowHeadersVisible =
                false;

            dgvReceipt.SelectionMode =
                DataGridViewSelectionMode
                .FullRowSelect;

            dgvReceipt.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode
                .Fill;

            dgvReceipt.BackgroundColor =
                Color.White;

            dgvReceipt.Columns.Clear();

            dgvReceipt.Columns.Add(
                "Item",
                "Item");

            dgvReceipt.Columns.Add(
                "Qty",
                "Qty");

            dgvReceipt.Columns.Add(
                "Price",
                "Price");

            dgvReceipt.Columns.Add(
                "Total",
                "Total");

            dgvReceipt.Rows.Clear();
        }

        // =====================================
        // LOAD RECEIPT
        // =====================================
        private async Task LoadReceipt()
        {
            try
            {
                // =================================
                // GET ORDER USING ORDER ID
                // =================================
                OrderDto order =
                    await api.GetByIdAsync(
                        orderId);

                if (order == null)
                {
                    MessageBox.Show(
                        "Order Not Found");

                    return;
                }

                // =================================
                // ORDER INFO
                // =================================

                txtOrderId.Text =
                    order.Id.ToString();

                // CUSTOMER NAME
                txtCustomer.Text =
                    !string.IsNullOrWhiteSpace(
                        order.CustomerName)
                    ? order.CustomerName
                    : "Unknown Customer";

                // PHONE
                txtPhone.Text =
                    !string.IsNullOrWhiteSpace(
                        order.Phone)
                    ? order.Phone
                    : "N/A";

                // ADDRESS
                txtAddress.Text =
                    !string.IsNullOrWhiteSpace(
                        order.Address)
                    ? order.Address
                    : "N/A";

                // PAYMENT METHOD
                txtPayment.Text =
                    !string.IsNullOrWhiteSpace(
                        order.PaymentMethod)
                    ? order.PaymentMethod
                    : "Cash";

                // STATUS
                txtStatus.Text =
                    !string.IsNullOrWhiteSpace(
                        order.Status)
                    ? order.Status
                    : "Pending";

                // =================================
                // CLEAR GRID
                // =================================
                dgvReceipt.Rows.Clear();

                decimal subtotal = 0;

                // =================================
                // LOAD ORDER ITEMS
                // =================================
                if (order.Items != null &&
                    order.Items.Any())
                {
                    foreach (var item in order.Items)
                    {
                        decimal total =
                            item.Price *
                            item.Quantity;

                        subtotal += total;

                        dgvReceipt.Rows.Add(
                            item.ItemName ?? "",
                            item.Quantity,
                            item.Price.ToString("0.00"),
                            total.ToString("0.00"));
                    }
                }

                // =================================
                // CALCULATIONS
                // =================================
                decimal delivery = 5m;

                decimal tax =
                    subtotal * 0.15m;

                decimal grandTotal =
                    subtotal +
                    delivery +
                    tax;

                // =================================
                // RECEIPT TEXT
                // =================================
                txtReceipt.Clear();

                txtReceipt.Text =
                    "==================================" +
                    Environment.NewLine +

                    "       BELAY RESTAURANT" +
                    Environment.NewLine +

                    "==================================" +
                    Environment.NewLine +
                    Environment.NewLine +

                    "Order ID : " +
                    order.Id +
                    Environment.NewLine +

                    "Customer : " +
                    txtCustomer.Text +
                    Environment.NewLine +

                    "Phone : " +
                    txtPhone.Text +
                    Environment.NewLine +

                    "Address : " +
                    txtAddress.Text +
                    Environment.NewLine +

                    "Order Type : " +
                    order.OrderType +
                    Environment.NewLine +

                    "Payment : " +
                    txtPayment.Text +
                    Environment.NewLine +

                    "Status : " +
                    txtStatus.Text +
                    Environment.NewLine +

                    "Date : " +
                    order.OrderTime.ToString(
                        "dd MMM yyyy hh:mm tt") +
                    Environment.NewLine +
                    Environment.NewLine +

                    "----------------------------------" +
                    Environment.NewLine +

                    "Subtotal : $" +
                    subtotal.ToString("0.00") +
                    Environment.NewLine +

                    "Delivery : $" +
                    delivery.ToString("0.00") +
                    Environment.NewLine +

                    "Tax : $" +
                    tax.ToString("0.00") +
                    Environment.NewLine +

                    "----------------------------------" +
                    Environment.NewLine +

                    "TOTAL : $" +
                    grandTotal.ToString("0.00") +
                    Environment.NewLine +
                    Environment.NewLine +

                    "THANK YOU!" +
                    Environment.NewLine +

                    "==================================";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "ERROR : " + ex.Message);
            }
        }

        // =====================================
        // PRINT BUTTON
        // =====================================
        private void btnPrint_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                PrintPreviewDialog preview =
                    new PrintPreviewDialog();

                preview.Document =
                    printDocument;

                preview.ShowDialog();

                SaveFileDialog save =
                    new SaveFileDialog();

                save.Filter =
                    "Text File|*.txt";

                save.FileName =
                    "Receipt_" +
                    txtOrderId.Text;

                if (save.ShowDialog() ==
                    DialogResult.OK)
                {
                    File.WriteAllText(
                        save.FileName,
                        txtReceipt.Text);

                    MessageBox.Show(
                        "Receipt Downloaded");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // =====================================
        // PRINT DOCUMENT
        // =====================================
        private void PrintDocument_PrintPage(
            object sender,
            PrintPageEventArgs e)
        {
            e.Graphics.DrawString(
                txtReceipt.Text,
                new Font("Arial", 12),
                Brushes.Black,
                50,
                50);
        }

        // =====================================
        // EMPTY EVENTS
        // =====================================
        private void label1_Click(
            object sender,
            EventArgs e)
        {

        }

        private void groupBox1_Enter(
            object sender,
            EventArgs e)
        {

        }

        private void textBox1_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void txtReceipt_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void dgvReceipt_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {

        }

        // =====================================
        // LOGOUT BUTTON
        // =====================================
        private void button2_Click(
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

        // =====================================
        // BACK BUTTON
        // =====================================
        private void button1_Click(
            object sender,
            EventArgs e)
        {
            PaymentForms cs =
                new PaymentForms(orderId);

            cs.Show();

            this.Hide();
        }
    }
}
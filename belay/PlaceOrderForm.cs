using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace belay
{
    public partial class PlaceOrderForm : Form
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
        public PlaceOrderForm(int userId)
        {
            InitializeComponent();

            this.userId = userId;
        }

        public PlaceOrderForm()
        {
        }

        // =====================================
        // FORM LOAD
        // =====================================
        private async void PlaceOrderForm_Load(
            object sender,
            EventArgs e)
        {
            try
            {
                // =================================
                // DELIVERY TYPES
                // =================================
                cmbDelivery.Items.Clear();

                cmbDelivery.Items.Add(
                    "Standard Delivery");

                cmbDelivery.Items.Add(
                    "Express Delivery");

                cmbDelivery.SelectedIndex = 0;

                // =================================
                // GRID DESIGN
                // =================================
                SetupGrid();

                // =================================
                // LOAD CART
                // =================================
                await LoadOrderSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // =====================================
        // SETUP GRID
        // =====================================
        private void SetupGrid()
        {
            dgvOrder.Columns.Clear();

            dgvOrder.AllowUserToAddRows =
                false;

            dgvOrder.RowTemplate.Height =
                40;

            dgvOrder.SelectionMode =
                DataGridViewSelectionMode
                .FullRowSelect;

            dgvOrder.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode
                .Fill;

            // =================================
            // ITEM
            // =================================
            dgvOrder.Columns.Add(
                "Item",
                "Item");

            // =================================
            // PRICE
            // =================================
            dgvOrder.Columns.Add(
                "Price",
                "Price");

            // =================================
            // QTY
            // =================================
            dgvOrder.Columns.Add(
                "Qty",
                "Qty");

            // =================================
            // TOTAL
            // =================================
            dgvOrder.Columns.Add(
                "Total",
                "Total");
        }

        // =====================================
        // LOAD ORDER SUMMARY
        // =====================================
        private async Task LoadOrderSummary()
        {
            try
            {
                dgvOrder.Rows.Clear();

                var cart =
                    await api.GetCartAsync(
                        userId);

                // =============================
                // EMPTY CART
                // =============================
                if (cart == null ||
                    cart.Items == null ||
                    cart.Items.Count == 0)
                {
                    MessageBox.Show(
                        "Cart Empty");

                    return;
                }

                decimal subtotal = 0;

                // =============================
                // LOOP ITEMS
                // =============================
                foreach (var item in cart.Items)
                {
                    decimal total =
                        item.Price *
                        item.Quantity;

                    subtotal += total;

                    dgvOrder.Rows.Add(
                        item.ItemName,
                        item.Price.ToString("0.00"),
                        item.Quantity,
                        total.ToString("0.00"));
                }

                // =============================
                // DELIVERY FEE
                // =============================
                decimal deliveryFee = 5;

                if (cmbDelivery.SelectedIndex == 1)
                {
                    deliveryFee = 10;
                }

                // =============================
                // TAX
                // =============================
                decimal tax =
                    subtotal * 0.15m;

                // =============================
                // GRAND TOTAL
                // =============================
                decimal grandTotal =
                    subtotal +
                    deliveryFee +
                    tax;

                // =============================
                // DISPLAY TOTALS
                // =============================
                lblSubtotal.Text =
                    subtotal.ToString("0.00");

                lblDeliveryFee.Text =
                    deliveryFee.ToString("0.00");

                lblTaxs.Text =
                    tax.ToString("0.00");

                lblTotal.Text =
                    grandTotal.ToString("0.00");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Load Order Error\n\n" +
                    ex.Message);
            }
        }

        // =====================================
        // PROCEED TO PAYMENT
        // =====================================
        private void btnNext_Click(
            object sender,
            EventArgs e)
        {
            // =============================
            // VALIDATION
            // =============================
            if (string.IsNullOrWhiteSpace(
                txtName.Text))
            {
                MessageBox.Show(
                    "Enter Full Name");

                return;
            }

            if (string.IsNullOrWhiteSpace(
                txtPhone.Text))
            {
                MessageBox.Show(
                    "Enter Phone");

                return;
            }

            if (string.IsNullOrWhiteSpace(
                txtAddress.Text))
            {
                MessageBox.Show(
                    "Enter Address");

                return;
            }

            if (string.IsNullOrWhiteSpace(
                txtCity.Text))
            {
                MessageBox.Show(
                    "Enter City");

                return;
            }

            // =============================
            // OPEN PAYMENT FORM
            // =============================
            PaymentForms pm =
                new PaymentForms(userId);

            pm.Show();

            this.Hide();
        }

        // =====================================
        // CLEAR CART BUTTON
        // =====================================
        private async void button1_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                bool result =
                    await api.ClearCartAsync(
                        userId);

                if (result)
                {
                    MessageBox.Show(
                        "Cart Cleared");

                    dgvOrder.Rows.Clear();

                    lblSubtotal.Text = "0";

                    lblDeliveryFee.Text = "0";

                    lblTaxs.Text = "0";

                    lblTotal.Text = "0";
                }
                else
                {
                    MessageBox.Show(
                        "Failed To Clear Cart");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // =====================================
        // DELIVERY CHANGED
        // =====================================
        private async void cmbDelivery_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            await LoadOrderSummary();
        }

        // =====================================
        // EMPTY EVENTS
        // =====================================
        private void button5_Click(
            object sender,
            EventArgs e)
        {

        }

        private void txtName_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void button7_Click(
            object sender,
            EventArgs e)
        {

        }

        private void txtPhone_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void txtAddress_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void txtCity_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void lblTotal_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void lblDeliveryFee_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void lblSubtotal_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void dgvOrder_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {

        }

        private void lblTaxs_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            CartForm bs = new();
            bs.Show();
            this.Hide();
        }
    }
}
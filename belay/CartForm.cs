using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace belay
{
    public partial class CartForm : Form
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
        // API URL
        // =====================================
        private readonly string baseUrl =
            "https://localhost:7185";

        // =====================================
        // CONSTRUCTOR
        // =====================================
        public CartForm(int userId)
        {
            InitializeComponent();

            this.userId = userId;
        }

        public CartForm()
        {
        }

        // =====================================
        // FORM LOAD
        // =====================================
        private async void CartForm_Load(
            object sender,
            EventArgs e)
        {
            SetupGrid();

            await LoadCart();
        }

        // =====================================
        // SETUP GRID
        // =====================================
        private void SetupGrid()
        {
            dgvCart.Columns.Clear();

            dgvCart.RowTemplate.Height = 70;

            dgvCart.AllowUserToAddRows = false;

            dgvCart.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvCart.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // =================================
            // HIDDEN MENU ITEM ID
            // =================================
            DataGridViewTextBoxColumn menuId =
                new DataGridViewTextBoxColumn();

            menuId.Name = "MenuItemId";

            menuId.Visible = false;

            dgvCart.Columns.Add(menuId);

            // =================================
            // IMAGE COLUMN
            // =================================
            DataGridViewImageColumn img =
                new DataGridViewImageColumn();

            img.Name = "Image";

            img.HeaderText = "Image";

            img.Width = 80;

            img.ImageLayout =
                DataGridViewImageCellLayout.Stretch;

            dgvCart.Columns.Add(img);

            // =================================
            // ITEM NAME
            // =================================
            dgvCart.Columns.Add(
                "ItemName",
                "Item");

            // =================================
            // PRICE
            // =================================
            dgvCart.Columns.Add(
                "Price",
                "Price");

            // =================================
            // MINUS BUTTON
            // =================================
            DataGridViewButtonColumn minus =
                new DataGridViewButtonColumn();

            minus.Name = "Minus";

            minus.HeaderText = "";

            minus.Text = "-";

            minus.UseColumnTextForButtonValue =
                true;

            minus.Width = 40;

            dgvCart.Columns.Add(minus);

            // =================================
            // QUANTITY
            // =================================
            dgvCart.Columns.Add(
                "Quantity",
                "Qty");

            // =================================
            // PLUS BUTTON
            // =================================
            DataGridViewButtonColumn plus =
                new DataGridViewButtonColumn();

            plus.Name = "Plus";

            plus.HeaderText = "";

            plus.Text = "+";

            plus.UseColumnTextForButtonValue =
                true;

            plus.Width = 40;

            dgvCart.Columns.Add(plus);

            // =================================
            // TOTAL
            // =================================
            dgvCart.Columns.Add(
                "Total",
                "Total");

            // =================================
            // DELETE BUTTON
            // =================================
            DataGridViewButtonColumn delete =
                new DataGridViewButtonColumn();

            delete.Name = "Delete";

            delete.HeaderText = "";

            delete.Text = "X";

            delete.UseColumnTextForButtonValue =
                true;

            delete.Width = 50;

            dgvCart.Columns.Add(delete);
        }

        // =====================================
        // LOAD CART
        // =====================================
        private async Task LoadCart()
        {
            try
            {
                dgvCart.Rows.Clear();

                var cart =
                    await api.GetCartAsync(userId);

                // =================================
                // EMPTY CART
                // =================================
                if (cart == null ||
                    cart.Items == null ||
                    cart.Items.Count == 0)
                {
                    txtSubtotal.Text = "0";

                    txtDelivery.Text = "0";

                    txtTax.Text = "0";

                    txtTotal.Text = "0";

                    return;
                }

                decimal subtotal = 0;

                // =================================
                // LOOP ITEMS
                // =================================
                foreach (var item in cart.Items)
                {
                    Image foodImage = null;

                    try
                    {
                        if (!string.IsNullOrEmpty(
                            item.ImageUrl))
                        {
                            string fullImageUrl =
                                baseUrl + item.ImageUrl;

                            foodImage =
                                LoadImageFromUrl(
                                    fullImageUrl);
                        }
                    }
                    catch
                    {
                        foodImage = null;
                    }

                    decimal rowTotal =
                        item.Price * item.Quantity;

                    subtotal += rowTotal;

                    // =================================
                    // ADD ROW
                    // =================================
                    dgvCart.Rows.Add(
                        item.MenuItemId,
                        foodImage,
                        item.ItemName,
                        item.Price.ToString("0.00"),
                        "-",
                        item.Quantity,
                        "+",
                        rowTotal.ToString("0.00"),
                        "X"
                    );
                }

                // =================================
                // TOTALS
                // =================================
                decimal delivery = 5;

                decimal tax =
                    subtotal * 0.15m;

                decimal grandTotal =
                    subtotal + delivery + tax;

                txtSubtotal.Text =
                    subtotal.ToString("0.00");

                txtDelivery.Text =
                    delivery.ToString("0.00");

                txtTax.Text =
                    tax.ToString("0.00");

                txtTotal.Text =
                    grandTotal.ToString("0.00");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Load Cart Error\n\n" +
                    ex.Message);
            }
        }

        // =====================================
        // GRID BUTTON CLICK
        // =====================================
        private async void dgvCart_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                    return;

                string columnName =
                    dgvCart.Columns[e.ColumnIndex]
                    .Name;

                int menuItemId =
                    Convert.ToInt32(
                        dgvCart.Rows[e.RowIndex]
                        .Cells["MenuItemId"]
                        .Value);

                int quantity =
                    Convert.ToInt32(
                        dgvCart.Rows[e.RowIndex]
                        .Cells["Quantity"]
                        .Value);

                // =============================
                // PLUS BUTTON
                // =============================
                if (columnName == "Plus")
                {
                    quantity++;

                    bool result =
                        await api.UpdateQuantityAsync(
                            userId,
                            menuItemId,
                            quantity);

                    if (result)
                    {
                        await LoadCart();
                    }
                }

                // =============================
                // MINUS BUTTON
                // =============================
                else if (columnName == "Minus")
                {
                    quantity--;

                    if (quantity <= 0)
                    {
                        bool result =
                            await api.RemoveFromCartAsync(
                                userId,
                                menuItemId);

                        if (result)
                        {
                            await LoadCart();
                        }
                    }
                    else
                    {
                        bool result =
                            await api.UpdateQuantityAsync(
                                userId,
                                menuItemId,
                                quantity);

                        if (result)
                        {
                            await LoadCart();
                        }
                    }
                }

                // =============================
                // DELETE BUTTON
                // =============================
                else if (columnName == "Delete")
                {
                    bool result =
                        await api.RemoveFromCartAsync(
                            userId,
                            menuItemId);

                    if (result)
                    {
                        await LoadCart();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // =====================================
        // LOAD IMAGE FROM URL
        // =====================================
        private static Image LoadImageFromUrl(
            string url)
        {
            using (WebClient client =
                new WebClient())
            {
                byte[] data =
                    client.DownloadData(url);

                using (MemoryStream ms =
                    new MemoryStream(data))
                {
                    return Image.FromStream(ms);
                }
            }
        }

        // =====================================
        // ORDER BUTTON
        // =====================================
        private void btnOrder_Click(
            object sender,
            EventArgs e)
        {
            MessageBox.Show(
                "Proceed To Order");
        }

        // =====================================
        // CLEAR CART
        // =====================================
        private async void btnClearCart_Click_1(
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

                    await LoadCart();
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
        // EMPTY EVENTS
        // =====================================
        private void txtSubtotal_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void txtDelivery_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void txtTax_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void btnOrder_Click_1(object sender, EventArgs e)
        {
            PlaceOrderForm order = new PlaceOrderForm(userId);

            order.Show();

            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PaymentForms cs = new PaymentForms(userId);
            cs.Show();
            this.Hide(); 

        }
    }
}
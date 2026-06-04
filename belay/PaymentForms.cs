using MyApp.API.DTOs;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace belay
{
    public partial class PaymentForms : Form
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
        // TOTALS
        // =====================================
        private decimal subtotal = 0;

        private decimal delivery = 5;

        private decimal tax = 0;

        private decimal total = 0;

        // =====================================
        // CONSTRUCTOR
        // =====================================
        public PaymentForms(int userId)
        {
            InitializeComponent();

            this.userId = userId;
        }

        // =====================================
        // FORM LOAD
        // =====================================
        private async void PaymentForm_Load(
            object sender,
            EventArgs e)
        {
            await LoadPaymentSummary();
        }

        // =====================================
        // LOAD PAYMENT SUMMARY
        // =====================================
        private async Task LoadPaymentSummary()
        {
            try
            {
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

                // =============================
                // SUBTOTAL
                // =============================
                subtotal = cart.SubTotal;

                // =============================
                // TAX
                // =============================
                tax =
                    subtotal * 0.15m;

                // =============================
                // TOTAL
                // =============================
                total =
                    subtotal +
                    delivery +
                    tax;

                // =============================
                // DISPLAY TOTALS
                // =============================
                lblSubtotal.Text =
                    "Subtotal : $" +
                    subtotal.ToString("0.00");

                lblDelivery.Text =
                    "Delivery Fee : $" +
                    delivery.ToString("0.00");

                lblTax.Text =
                    "Tax : $" +
                    tax.ToString("0.00");

                lblTotal.Text =
                    "Total : $" +
                    total.ToString("0.00");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // =====================================
        // CONFIRM PAYMENT
        // =====================================
        private async void btnConfrmTpay_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                // =============================
                // PAYMENT METHOD
                // =============================
                string paymentMethod = "";

                // =============================
                // CASH
                // =============================
                if (rbtnCash.Checked)
                {
                    paymentMethod =
                        "Cash On Delivery";
                }

                // =============================
                // MOBILE MONEY
                // =============================
                else if (rtnMoile.Checked)
                {
                    paymentMethod =
                        "Mobile Money";

                    PayForm pay =
                        new PayForm(
                            "Mobile Money");

                    pay.ShowDialog();

                    // =========================
                    // PAYMENT CANCELLED
                    // =========================
                    if (!pay.PaymentSuccess)
                    {
                        MessageBox.Show(
                            "Payment Cancelled");

                        return;
                    }
                }

                // =============================
                // CARD PAYMENT
                // =============================
                else if (RtnCard.Checked)
                {
                    paymentMethod =
                        "Card Payment";

                    PayForm pay =
                        new PayForm(
                            "Card Payment");

                    pay.ShowDialog();

                    // =========================
                    // PAYMENT CANCELLED
                    // =========================
                    if (!pay.PaymentSuccess)
                    {
                        MessageBox.Show(
                            "Payment Cancelled");

                        return;
                    }
                }

                // =============================
                // NO PAYMENT METHOD
                // =============================
                else
                {
                    MessageBox.Show(
                        "Select Payment Method");

                    return;
                }

                // =============================
                // GET CART
                // =============================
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

                // =============================
                // CREATE ORDER DTO
                // =============================
                CreateOrderDto order =
                    new CreateOrderDto();

                order.UserId =
                    userId;

                order.OrderType =
                    paymentMethod;

                order.Items =
                    new System.Collections.Generic
                    .List<CreateOrderItemDto>();

                // =============================
                // ADD ITEMS
                // =============================
                foreach (var item in cart.Items)
                {
                    CreateOrderItemDto orderItem =
                        new CreateOrderItemDto
                        {
                            MenuItemId =
                                item.MenuItemId,

                            Quantity =
                                item.Quantity
                        };

                    order.Items.Add(
                        orderItem);
                }

                // =============================
                // CREATE ORDER
                // =============================
                var orderResult =
                    await api.CreateOrderAsync(
                        order);

                // =============================
                // ORDER FAILED
                // =============================
                if (orderResult == null)
                {
                    MessageBox.Show(
                        "Order Failed");

                    return;
                }

                // =============================
                // CREATE PAYMENT DTO
                // =============================
                CreatePaymentDto payment =
                    new CreatePaymentDto
                    {
                        OrderId =
                            orderResult.Id,

                        Amount =
                            total,

                        Method =
                            paymentMethod
                    };

                // =============================
                // SAVE PAYMENT
                // =============================
                var paymentResult =
                    await api.CreatePaymentAsync(
                        payment);

                // =============================
                // PAYMENT FAILED
                // =============================
                if (paymentResult == null)
                {
                    MessageBox.Show(
                        "Payment Failed");

                    return;
                }

                // =============================
                // CLEAR CART
                // =============================
                await api.ClearCartAsync(
                    userId);

                // =============================
                // SUCCESS
                // =============================
                MessageBox.Show(
                    "Payment Successful\n\n" +
                    "Order Created Successfully");

                // =============================
                // OPEN HISTORY FORM
                // =============================
                HistoryForm history = new HistoryForm(
                        userId);

                history.Show();

                // =============================
                // HIDE PAYMENT FORM
                // =============================
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // =====================================
        // CASH RADIO
        // =====================================
        private void rbtnCash_CheckedChanged(
            object sender,
            EventArgs e)
        {

        }

        // =====================================
        // MOBILE RADIO
        // =====================================
        private void rtnMoile_CheckedChanged(
            object sender,
            EventArgs e)
        {

        }

        // =====================================
        // CARD RADIO
        // =====================================
        private void RtnCard_CheckedChanged(
            object sender,
            EventArgs e)
        {

        }

        // =====================================
        // EMPTY EVENTS
        // =====================================
        private void groupBox2_Enter(
            object sender,
            EventArgs e)
        {

        }

        private void lblDelivery_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblTax_Click(
            object sender,
            EventArgs e)
        {

        }

        private void grbOrderSum_Enter(
            object sender,
            EventArgs e)
        {

        }

        private void grbPaymentDetail_Enter(
            object sender,
            EventArgs e)
        {

        }

        private void label1_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblSubtotal_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblTotal_Click(
            object sender,
            EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            PlaceOrderForm ps= new PlaceOrderForm();
            ps.Show();
            this.Hide();
        }
    }
}
using System;
using System.Windows.Forms;

namespace belay
{
    public partial class PayForm : Form
    {
        // =====================================
        // PAYMENT SUCCESS
        // =====================================
        public bool PaymentSuccess = false;

        // =====================================
        // PAYMENT TYPE
        // =====================================
        private readonly string paymentMethod;

        // =====================================
        // CONSTRUCTOR
        // =====================================
        public PayForm(string method)
        {
            InitializeComponent();

            paymentMethod = method;
        }

        // =====================================
        // FORM LOAD
        // =====================================
        private void PayForm_Load(
            object sender,
            EventArgs e)
        {
            // =================================
            // DISPLAY PAYMENT METHOD
            // =================================
            this.Text =
                paymentMethod;

            // OPTIONAL LABEL
            // lblMethod.Text = paymentMethod;
        }

        // =====================================
        // ACCOUNT TEXT
        // =====================================
        private void txtAccount_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        // =====================================
        // AMOUNT TEXT
        // =====================================
        private void txtAmount_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        // =====================================
        // PAY BUTTON
        // =====================================
        private void btnPay_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                // =============================
                // ACCOUNT VALIDATION
                // =============================
                if (string.IsNullOrWhiteSpace(
                    txtAccount.Text))
                {
                    MessageBox.Show(
                        "Enter Account Number");

                    return;
                }

                // =============================
                // AMOUNT VALIDATION
                // =============================
                if (string.IsNullOrWhiteSpace(
                    txtAmount.Text))
                {
                    MessageBox.Show(
                        "Enter Amount");

                    return;
                }

                // =============================
                // CHECK NUMBER
                // =============================
                decimal amount;

                bool isNumber =
                    decimal.TryParse(
                        txtAmount.Text,
                        out amount);

                if (!isNumber)
                {
                    MessageBox.Show(
                        "Invalid Amount");

                    return;
                }

                // =============================
                // PAYMENT SUCCESS
                // =============================
                PaymentSuccess = true;

                MessageBox.Show(
                    paymentMethod +
                    " Payment Successful");

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // =====================================
        // CANCEL BUTTON
        // =====================================
        private void btnCancel_Click(
            object sender,
            EventArgs e)
        {
            PaymentSuccess = false;

            this.Close();
        }

        // =====================================
        // EXTRA LOAD EVENT
        // =====================================
        private void PayForm_Load_1(
            object sender,
            EventArgs e)
        {

        }
    }
}
using MyApp.API.DTOs;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace belay
{
    public partial class PaymentManagementForm : Form
    {
        // =========================================
        // API CLIENT
        // =========================================

        private readonly ApiClient api =
            new ApiClient();

        // =========================================
        // PAYMENT LIST
        // =========================================

        private List<PaymentDto> payments =
            new List<PaymentDto>();

        // =========================================
        // CONSTRUCTOR
        // =========================================

        public PaymentManagementForm()
        {
            InitializeComponent();

            // IMPORTANT
            this.Load += PaymentManagementForm_Load;
        }

        // =========================================
        // FORM LOAD
        // =========================================

        private async void PaymentManagementForm_Load(
            object sender,
            EventArgs e)
        {
            // =====================================
            // FORM DESIGN
            // =====================================

            this.BackColor =
                Color.WhiteSmoke;

            panel1.BackColor =
                Color.White;

            // =====================================
            // CARD DESIGN
            // =====================================

            DesignCard(panelRevenue);
            DesignCard(panelTransactions);
            DesignCard(panelSuccessful);
            DesignCard(panelPending);
            DesignCard(panelFailed);

            // =====================================
            // VALUE LABEL FONT
            // =====================================

            lblRevenue.Font =
                new Font(
                    "Segoe UI",
                    22,
                    FontStyle.Bold);

            lblTransactions.Font =
                new Font(
                    "Segoe UI",
                    22,
                    FontStyle.Bold);

            lblSuccessful.Font =
                new Font(
                    "Segoe UI",
                    22,
                    FontStyle.Bold);

            lblPending.Font =
                new Font(
                    "Segoe UI",
                    22,
                    FontStyle.Bold);

            lblFailed.Font =
                new Font(
                    "Segoe UI",
                    22,
                    FontStyle.Bold);

            // =====================================
            // VALUE LABEL COLORS
            // =====================================

            lblRevenue.ForeColor =
                Color.MediumPurple;

            lblTransactions.ForeColor =
                Color.SeaGreen;

            lblSuccessful.ForeColor =
                Color.RoyalBlue;

            lblPending.ForeColor =
                Color.DarkOrange;

            lblFailed.ForeColor =
                Color.Red;

            // =====================================
            // TITLE LABEL FONT
            // =====================================

            label3.Font =
                new Font(
                    "Segoe UI",
                    11,
                    FontStyle.Bold);

            label9.Font =
                new Font(
                    "Segoe UI",
                    11,
                    FontStyle.Bold);

            hh.Font =
                new Font(
                    "Segoe UI",
                    11,
                    FontStyle.Bold);

            label7.Font =
                new Font(
                    "Segoe UI",
                    11,
                    FontStyle.Bold);

            label12.Font =
                new Font(
                    "Segoe UI",
                    11,
                    FontStyle.Bold);

            // =====================================
            // LOAD DASHBOARD
            // =====================================

            await LoadPaymentDashboard();
        }

        // =========================================
        // DESIGN CARD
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
        // LOAD PAYMENT DATA
        // =========================================

        private async Task LoadPaymentDashboard()
        {
            try
            {
                // =================================
                // GET DATA FROM API
                // =================================

                payments =
                    await api.GetPaymentsAsync();

                // =================================
                // NULL CHECK
                // =================================

                if (payments == null)
                {
                    payments =
                        new List<PaymentDto>();
                }

                // =================================
                // TOTAL REVENUE
                // =================================

                decimal totalRevenue =
                    payments.Sum(p =>
                        p.Amount);

                // =================================
                // TOTAL TRANSACTIONS
                // =================================

                int totalTransactions =
                    payments.Count;

                // =================================
                // SUCCESSFUL PAYMENTS
                // =================================

                int successfulPayments =
                    payments.Count(p =>
                        p.Status != null &&
                        (
                            p.Status.ToLower()
                            .Contains("success")

                            ||

                            p.Status.ToLower()
                            .Contains("paid")

                            ||

                            p.Status.ToLower()
                            .Contains("complete")
                        ));

                // =================================
                // PENDING PAYMENTS
                // =================================

                int pendingPayments =
                    payments.Count(p =>
                        p.Status != null &&
                        p.Status.ToLower()
                        .Contains("pending"));

                // =================================
                // FAILED PAYMENTS
                // =================================

                int failedPayments =
                    payments.Count(p =>
                        p.Status != null &&
                        (
                            p.Status.ToLower()
                            .Contains("fail")

                            ||

                            p.Status.ToLower()
                            .Contains("cancel")
                        ));

                // =================================
                // DISPLAY VALUES
                // =================================

                lblRevenue.Text =
                    "$ " +
                    totalRevenue
                    .ToString("0.00");

                lblTransactions.Text =
                    totalTransactions
                    .ToString();

                lblSuccessful.Text =
                    successfulPayments
                    .ToString();

                lblPending.Text =
                    pendingPayments
                    .ToString();

                lblFailed.Text =
                    failedPayments
                    .ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to load payments\n\n"
                    + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // PANEL EVENTS
        // =========================================

        private void panelRevenue_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panelTransactions_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panelSuccessful_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panelPending_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panelFailed_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        // =========================================
        // LABEL EVENTS
        // =========================================

        private void lblRevenue_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblTransactions_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblSuccessful_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblPending_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblFailed_Click(
            object sender,
            EventArgs e)
        {

        }

        // =========================================
        // OTHER LABEL EVENTS
        // =========================================

        private void label7_Click(
            object sender,
            EventArgs e)
        {

        }

        private void label4_Click(
            object sender,
            EventArgs e)
        {

        }

        private void label5_Click(
            object sender,
            EventArgs e)
        {

        }

        private void label6_Click(
            object sender,
            EventArgs e)
        {

        }

        // =========================================
        // EMPTY LOAD METHOD
        // =========================================

        private void PaymentManagementForm_Load_1(
            object sender,
            EventArgs e)
        {

        }
    }
}
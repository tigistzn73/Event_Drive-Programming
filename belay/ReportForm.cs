using MyApp.API.DTOs;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace belay
{
    public partial class ReportForm : Form
    {
        // =========================================
        // API CLIENT
        // =========================================

        private readonly ApiClient api =
            new ApiClient();

        // =========================================
        // DATA LIST
        // =========================================

        private List<OrderDto> orders =
            new List<OrderDto>();

        private List<PaymentDto> payments =
            new List<PaymentDto>();

        private List<UserDto> users =
            new List<UserDto>();

        // =========================================
        // CONSTRUCTOR
        // =========================================

        public ReportForm()
        {
            InitializeComponent();
        }

        // =========================================
        // FORM LOAD
        // =========================================

        private async void ReportForm_Load(
            object sender,
            EventArgs e)
        {
            // =====================================
            // FORM BACKGROUND
            // =====================================

            this.BackColor =
                Color.WhiteSmoke;

            // =====================================
            // PANEL DESIGN
            // =====================================

            panelRevenue.BackColor =
                Color.White;

            panelRevenue.BorderStyle =
                BorderStyle.FixedSingle;

            panelOrders.BackColor =
                Color.White;

            panelOrders.BorderStyle =
                BorderStyle.FixedSingle;

            panelCustomers.BackColor =
                Color.White;

            panelCustomers.BorderStyle =
                BorderStyle.FixedSingle;

            panelAverage.BackColor =
                Color.White;

            panelAverage.BorderStyle =
                BorderStyle.FixedSingle;

            panelRefund.BackColor =
                Color.White;

            panelRefund.BorderStyle =
                BorderStyle.FixedSingle;

            // =====================================
            // LABEL FONT
            // =====================================

            lblRevenue.Font =
                new Font(
                    "Segoe UI",
                    20,
                    FontStyle.Bold);

            lblOrders.Font =
                new Font(
                    "Segoe UI",
                    20,
                    FontStyle.Bold);

            lblCustomers.Font =
                new Font(
                    "Segoe UI",
                    20,
                    FontStyle.Bold);

            lblAverage.Font =
                new Font(
                    "Segoe UI",
                    20,
                    FontStyle.Bold);

            lblRefund.Font =
                new Font(
                    "Segoe UI",
                    20,
                    FontStyle.Bold);

            // =====================================
            // LABEL COLORS
            // =====================================

            lblRevenue.ForeColor =
                Color.MediumPurple;

            lblOrders.ForeColor =
                Color.SeaGreen;

            lblCustomers.ForeColor =
                Color.RoyalBlue;

            lblAverage.ForeColor =
                Color.DarkOrange;

            lblRefund.ForeColor =
                Color.Red;

            // =====================================
            // LOAD REPORT DATA
            // =====================================

            await LoadReportData();
        }

        // =========================================
        // LOAD REPORT DATA
        // =========================================

        private async Task LoadReportData()
        {
            try
            {
                // =================================
                // GET ORDERS
                // =================================

                orders =
                    await api.GetOrdersAsync();

                if (orders == null)
                {
                    orders =
                        new List<OrderDto>();
                }

                // =================================
                // GET PAYMENTS
                // =================================

                payments =
                    await api.GetPaymentsAsync();

                if (payments == null)
                {
                    payments =
                        new List<PaymentDto>();
                }

                // =================================
                // GET USERS
                // =================================

                users =
                    await api.GetUsersAsync();

                if (users == null)
                {
                    users =
                        new List<UserDto>();
                }

             
                // =================================
                // TOTAL REVENUE
                // =================================

                decimal totalRevenue =
                    payments.Sum(p => p.Amount);

                // =================================
                // TOTAL ORDERS
                // =================================

                int totalOrders =
                    orders.Count;

                // =================================
                // TOTAL CUSTOMERS
                // =================================

                int totalCustomers =
                    users.Count;

                // =================================
                // AVERAGE ORDER VALUE
                // =================================

                decimal averageValue = 0;

                if (totalOrders > 0)
                {
                    averageValue =
                        totalRevenue / totalOrders;
                }

                // =================================
                // REFUND PAYMENTS
                // =================================

                int refundPayments =
                    payments.Count(p =>
                        p.Status != null &&
                        p.Status.ToLower().Contains(
                            "refund"));

                // =================================
                // DISPLAY VALUES
                // =================================

                lblRevenue.Text =
                    "$" +
                    totalRevenue.ToString("0.00");

                lblOrders.Text =
                    totalOrders.ToString();

                lblCustomers.Text =
                    totalCustomers.ToString();

                lblAverage.Text =
                    "$" +
                    averageValue.ToString("0.00");

                lblRefund.Text =
                    refundPayments.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to load reports\n\n"
                    + ex.Message);
            }
        }

        // =========================================
        // LABEL EVENTS
        // =========================================

        private void label3_Click(
            object sender,
            EventArgs e)
        {

        }

        private void label9_Click(
            object sender,
            EventArgs e)
        {

        }

        // =========================================
        // PANEL EVENTS
        // =========================================

        private void panel2_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panelRevenue_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panelOrders_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panelCustomers_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panelAverage_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panelRefund_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        // =========================================
        // VALUE LABEL EVENTS
        // =========================================

        private void lblRevenue_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblOrders_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblAverage_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblRefund_Click(
            object sender,
            EventArgs e)
        {

        }
    }
}
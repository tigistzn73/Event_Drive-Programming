using MyApp.API.DTOs;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace belay
{
    public partial class DeliveryManagementForm : Form
    {
        private readonly ApiClient api = new ApiClient();

        private List<OrderDto> allOrders = new();

        public DeliveryManagementForm()
        {
            InitializeComponent();
        }

        // =========================================
        // FORM LOAD
        // =========================================
        private async void DeliveryManagementForm_Load(
            object sender,
            EventArgs e)
        {
            // FORM
            this.BackColor = Color.WhiteSmoke;

            // =====================================
            // PANEL DESIGNS
            // =====================================

            // TOTAL DELIVERY
            panelTotal.BackColor = Color.White;
            panelTotal.BorderStyle = BorderStyle.FixedSingle;

            // ON THE WAY
            panelOnWay.BackColor = Color.White;
            panelOnWay.BorderStyle = BorderStyle.FixedSingle;

            // DELIVERED
            panelDelivered.BackColor = Color.White;
            panelDelivered.BorderStyle = BorderStyle.FixedSingle;

            // CANCELLED
            panelCancelled.BackColor = Color.White;
            panelCancelled.BorderStyle = BorderStyle.FixedSingle;

            // =====================================
            // LABEL STYLES
            // =====================================

            lblTotalDelivery.Font =
                new Font("Segoe UI", 24, FontStyle.Bold);

            lblOnTheWay.Font =
                new Font("Segoe UI", 24, FontStyle.Bold);

            lblDelivered.Font =
                new Font("Segoe UI", 24, FontStyle.Bold);

            lblCancelled.Font =
                new Font("Segoe UI", 24, FontStyle.Bold);

            // COLORS
            lblTotalDelivery.ForeColor = Color.MediumSlateBlue;
            lblOnTheWay.ForeColor = Color.DarkOrange;
            lblDelivered.ForeColor = Color.RoyalBlue;
            lblCancelled.ForeColor = Color.SeaGreen;

            // =====================================
            // LOAD API DATA
            // =====================================

            await LoadDashboardData();
        }

        // =========================================
        // LOAD DATA FROM API
        // =========================================
        private async System.Threading.Tasks.Task LoadDashboardData()
        {
            try
            {
                allOrders = await api.GetOrdersAsync();

                if (allOrders == null)
                {
                    allOrders = new List<OrderDto>();
                }

                // TOTAL
                int total =
                    allOrders.Count;

                // ON THE WAY
                int onWay =
                    allOrders.Count(o =>
                        o.Status != null &&
                        o.Status.ToLower() == "on the way");

                // DELIVERED
                int delivered =
                    allOrders.Count(o =>
                        o.Status != null &&
                        o.Status.ToLower() == "delivered");

                // CANCELLED
                int cancelled =
                    allOrders.Count(o =>
                        o.Status != null &&
                        o.Status.ToLower() == "cancelled");

                // DISPLAY
                lblTotalDelivery.Text = total.ToString();

                lblOnTheWay.Text = onWay.ToString();

                lblDelivered.Text = delivered.ToString();

                lblCancelled.Text = cancelled.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to load dashboard\n\n" + ex.Message);
            }
        }

        // =========================================
        // PANEL EVENTS
        // =========================================
        private void panelTotal_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panelDelivered_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panelCancelled_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        // =========================================
        // LABEL EVENTS
        // =========================================
        private void lblTotalDelivery_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblOnTheWay_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblDelivered_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblCancelled_Click(
            object sender,
            EventArgs e)
        {

        }
    }
}
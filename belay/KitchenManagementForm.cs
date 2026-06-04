using MyApp.API.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace belay
{
    public partial class KitchenManagementForm : Form
    {
        private readonly ApiClient api = new ApiClient();

        public KitchenManagementForm()
        {
            InitializeComponent();
        }

        private async void KitchenManagementForm_Load_1(object sender, EventArgs e)
        {
            await LoadKitchenOrders();
        }

        private async Task LoadKitchenOrders()
        {
            try
            {
               // lvKitchenOrders.Items.Clear();

                List<OrderDto> orders =
                    await api.GetOrdersAsync();

                if (orders == null)
                    return;

                int active = 0;
                int preparing = 0;
                int ready = 0;
                int completed = 0;

                foreach (var order in orders)
                {
                    string items = "";

                    if (order.Items != null)
                    {
                        items = string.Join(", ",
                            order.Items.Select(i =>
                            $"{i.ItemName} x{i.Quantity}"));
                    }

                    string station = "Kitchen";

                    ListViewItem row =
                        new ListViewItem(order.Id.ToString());

                    row.SubItems.Add(items);
                    row.SubItems.Add(station);
                    row.SubItems.Add(order.Status);
                    row.SubItems.Add(
                        order.OrderTime.ToString("hh:mm tt"));

                    row.SubItems.Add("View");

                   // lvKitchenOrders.Items.Add(row);

                    switch (order.Status.ToLower())
                    {
                        case "pending":
                            active++;
                            break;

                        case "preparing":
                            preparing++;
                            break;

                        case "ready":
                            ready++;
                            break;

                        case "completed":
                            completed++;
                            break;
                    }
                }

                lblActiveOrders.Text = active.ToString();
                lblPreparingOrders.Text = preparing.ToString();
                lblReadyOrders.Text = ready.ToString();
                lblCompletedOrders.Text = completed.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadKitchenOrders();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
        }

        private void cmbStations_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void lvKitchenOrders_SelectedIndexChanged(object sender, EventArgs e)
        {
        }


    }
}
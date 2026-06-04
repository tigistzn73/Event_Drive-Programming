using MyApp.API.DTOs;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace belay
{
    public partial class Burgers : Form
    {
        private readonly ApiClient api =
            new ApiClient();

        // LOGGED USER
        private int userId = 2;

        public Burgers()
        {
            InitializeComponent();
        }

        // =====================================
        // FORM LOAD
        // =====================================
        private async void Burgers_Load(object sender, EventArgs e)
        {
            await LoadBurgers();
        }

        // =====================================
        // LOAD BURGERS
        // =====================================
        private async Task LoadBurgers()
        {
            try
            {
                var items =
                    await api.GetMenuAsync();

                if (items == null || items.Count == 0)
                {
                    MessageBox.Show("No Menu Found");
                    return;
                }

                var burgers = items
                    .Where(x =>
                        x.CategoryName != null &&
                        x.CategoryName.ToLower()
                        .Contains("burger"))
                    .ToList();

                // BURGER 1
                if (burgers.Count > 0)
                {
                    label2.Text = burgers[0].Name;
                    label5.Text = "$" + burgers[0].Price;

                    br2.Tag = burgers[0].Id;
                }

                // BURGER 2
                if (burgers.Count > 1)
                {
                    label3.Text = burgers[1].Name;
                    label7.Text = "$" + burgers[1].Price;

                    br1.Tag = burgers[1].Id;
                }

                // BURGER 3
                if (burgers.Count > 2)
                {
                    label4.Text = burgers[2].Name;
                    label8.Text = "$" + burgers[2].Price;

                    br3.Tag = burgers[2].Id;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // =====================================
        // ADD TO CART
        // =====================================
        private async Task AddBurger(Button btn)
        {
            try
            {
                int menuId =
                    Convert.ToInt32(btn.Tag);

                AddToCartDto dto =
                    new AddToCartDto()
                    {
                        UserId = userId,
                        MenuItemId = menuId,
                        Quantity = 1
                    };

                bool result =
                    await api.AddToCartAsync(dto);

                if (result)
                {
                    MessageBox.Show(
                        "Added To Cart ✅");

                    CartForm cart =
                        new CartForm(userId);

                    cart.Show();

                    this.Hide();
                }
                else
                {
                    MessageBox.Show(
                        "Failed ❌");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // =====================================
        // BUTTONS
        // =====================================

        private async void br2_Click(
            object sender,
            EventArgs e)
        {
            await AddBurger(br2);
        }

        private async void br1_Click(
            object sender,
            EventArgs e)
        {
            await AddBurger(br1);
        }

        private async void br3_Click(
            object sender,
            EventArgs e)
        {
            await AddBurger(br3);
        }

        private void br3_Click_1(object sender, EventArgs e)
        {
            // TODO: Add logic for adding the corresponding burger to the cart
            MessageBox.Show("Burger added to cart!");
        }

        // =====================================
        // BACK
        // =====================================
        private void button7_Click(
            object sender,
            EventArgs e)
        {
            this.Close();
        }

        private void panel1_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void label1_Click(
            object sender,
            EventArgs e)
        {

        }

        private void button4_Click(
            object sender,
            EventArgs e)
        {

        }

        private void button3_Click(
            object sender,
            EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
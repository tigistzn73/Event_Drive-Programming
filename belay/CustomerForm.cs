using MyApp.API.DTOs;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace belay
{
    public partial class CustomerForm : Form
    {
        private ApiClient api = new ApiClient();

        public CustomerForm()
        {
            InitializeComponent();
        }

        // =========================
        // BUTTON EVENTS (FIXED)
        // =========================
        private async void btnBurgers_Click(object sender, EventArgs e)
        {
            await LoadCategory(1); // ✅ Burgers ID
            Burgers product = new Burgers();
            product.TopLevel = false;
            product.FormBorderStyle = FormBorderStyle.None;
            groupBox1.Controls.Clear();
            product.Dock = DockStyle.Fill;
            groupBox1.Controls.Add(product);
            product.Show();
        }


        private async void btnDrinks_Click(object sender, EventArgs e)
        {
          
        }

        private async void btnPizza_Click(object sender, EventArgs e)
        {
        
        }

        private async void btnDeserts_Click(object sender, EventArgs e)
        {
            await LoadCategory(4); // ✅ Dessert ID
            Desert product = new Desert();
            product.TopLevel = false;
            product.FormBorderStyle = FormBorderStyle.None;
            groupBox1.Controls.Clear();
            product.Dock = DockStyle.Fill;
            groupBox1.Controls.Add(product);
            product.Show();
        }

        // =========================
        // LOAD DATA FROM API (FIXED)
        // =========================
        private async Task LoadCategory(int categoryId)
        {
            try
            {
                var items = await api.GetMenuByCategoryAsync(categoryId);

                groupBox1.Controls.Clear();

                if (items == null || items.Count == 0)
                {
                    return;
                }

                FlowLayoutPanel flow = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true
                };

                foreach (var item in items)
                {
                    Panel card = new Panel
                    {
                        Width = 180,
                        Height = 220,
                        BackColor = Color.WhiteSmoke,
                        Margin = new Padding(10)
                    };

                    PictureBox pic = new PictureBox
                    {
                        SizeMode = PictureBoxSizeMode.StretchImage,
                        Dock = DockStyle.Top,
                        Height = 100
                    };

                    if (!string.IsNullOrEmpty(item.ImageUrl))
                        pic.ImageLocation = item.ImageUrl;

                    Label name = new Label
                    {
                        Text = item.Name,
                        Dock = DockStyle.Top,
                        TextAlign = ContentAlignment.MiddleCenter
                    };

                    Label price = new Label
                    {
                        Text = "$" + item.Price,
                        Dock = DockStyle.Top,
                        ForeColor = Color.Green,
                        TextAlign = ContentAlignment.MiddleCenter
                    };

                    Button btn = new Button
                    {
                        Text = "Add To Cart",
                        Dock = DockStyle.Bottom,
                        BackColor = Color.SteelBlue,
                        ForeColor = Color.White,
                        Tag = item.Id
                    };

                    btn.Click += async (s, e) =>
                    {
                        var dto = new AddToCartDto
                        {
                            UserId = 2,
                            MenuItemId = item.Id,
                            Quantity = 1
                        };

                        bool result = await api.AddToCartAsync(dto);

                        if (result)
                        {
                            MessageBox.Show("Added To Cart ✅");

                            CartForm cart = new CartForm(2);
                            cart.Show();
                        }
                    };

                    card.Controls.Add(btn);
                    card.Controls.Add(price);
                    card.Controls.Add(name);
                    card.Controls.Add(pic);

                    flow.Controls.Add(card);
                }

                groupBox1.Controls.Add(flow);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // =========================
        // EMPTY EVENTS
        // =========================
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void pictureBox8_Click(object sender, EventArgs e) { this.Close(); }
        private void groupBox1_Enter(object sender, EventArgs e) { }
    }
}
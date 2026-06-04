using MyApp.API.DTOs;
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace belay
{
    public partial class Desert : Form
    {
        // =====================================
        // API CLIENT
        // =====================================
        private readonly ApiClient api =
            new ApiClient();

        // =====================================
        // USER ID
        // IMPORTANT:
        // THIS USER MUST EXIST IN DATABASE
        // =====================================
        private int userId = 21;

        // =====================================
        // API URL
        // =====================================
        private string baseUrl =
            "https://localhost:7185";

        // =====================================
        // CONSTRUCTOR
        // =====================================
        public Desert()
        {
            InitializeComponent();

            this.AutoScroll = true;
        }

        // =====================================
        // FORM LOAD
        // =====================================
        private async void Desert_Load(
            object sender,
            EventArgs e)
        {
            try
            {
                // =====================================
                // FLOWLAYOUTPANEL SETTINGS
                // =====================================
                flowLayoutPanel1.AutoScroll = true;

                flowLayoutPanel1.WrapContents = true;

                flowLayoutPanel1.FlowDirection =
                    FlowDirection.LeftToRight;

                flowLayoutPanel1.Controls.Clear();

                // =====================================
                // GET MENU ITEMS
                // =====================================
                var menus =
                    await api.GetMenuAsync();

                // =====================================
                // CHECK MENU
                // =====================================
                if (menus == null ||
                    menus.Count == 0)
                {
                    MessageBox.Show(
                        "No Menu Found");

                    return;
                }

                // =====================================
                // LOOP ALL MENU ITEMS
                // =====================================
                foreach (var item in menus)
                {
                    // =====================================
                    // CARD PANEL
                    // =====================================
                    Panel card =
                        new Panel();

                    card.Width = 300;

                    card.Height = 430;

                    card.BackColor =
                        Color.White;

                    card.BorderStyle =
                        BorderStyle.FixedSingle;

                    card.Margin =
                        new Padding(15);

                    // =====================================
                    // PICTURE
                    // =====================================
                    PictureBox picture =
                        new PictureBox();

                    picture.Width = 280;

                    picture.Height = 220;

                    picture.Left = 10;

                    picture.Top = 10;

                    picture.SizeMode =
                        PictureBoxSizeMode.StretchImage;

                    // =====================================
                    // LOAD IMAGE
                    // =====================================
                    if (!string.IsNullOrEmpty(
                        item.ImageUrl))
                    {
                        picture.ImageLocation =
                            baseUrl + item.ImageUrl;
                    }

                    // =====================================
                    // ITEM NAME
                    // =====================================
                    Label lblName =
                        new Label();

                    lblName.Text =
                        item.Name;

                    lblName.Font =
                        new Font(
                            "Arial",
                            16,
                            FontStyle.Bold);

                    lblName.Width = 260;

                    lblName.Height = 40;

                    lblName.Left = 10;

                    lblName.Top = 240;

                    // =====================================
                    // DESCRIPTION
                    // =====================================
                    Label lblDescription =
                        new Label();

                    lblDescription.Text =
                        item.Description;

                    lblDescription.Font =
                        new Font(
                            "Arial",
                            10,
                            FontStyle.Regular);

                    lblDescription.Width = 260;

                    lblDescription.Height = 40;

                    lblDescription.Left = 10;

                    lblDescription.Top = 280;

                    // =====================================
                    // PRICE
                    // =====================================
                    Label lblPrice =
                        new Label();

                    lblPrice.Text =
                        "$" + item.Price.ToString("0.00");

                    lblPrice.Font =
                        new Font(
                            "Arial",
                            18,
                            FontStyle.Bold);

                    lblPrice.ForeColor =
                        Color.Green;

                    lblPrice.AutoSize = true;

                    lblPrice.Left = 10;

                    lblPrice.Top = 330;

                    // =====================================
                    // ADD TO CART BUTTON
                    // =====================================
                    Button btnAdd =
                        new Button();

                    btnAdd.Text =
                        "Add To Cart";

                    btnAdd.Width = 260;

                    btnAdd.Height = 45;

                    btnAdd.Left = 10;

                    btnAdd.Top = 360;

                    btnAdd.BackColor =
                        Color.DodgerBlue;

                    btnAdd.ForeColor =
                        Color.White;

                    btnAdd.FlatStyle =
                        FlatStyle.Flat;

                    // =====================================
                    // ADD TO CART CLICK
                    // =====================================
                    // ADD TO CART CLICK
                    // =====================================
                    btnAdd.Click += async (s, e) =>
                    {
                        try
                        {
                            AddToCartDto dto =
                                new AddToCartDto
                                {
                                    UserId = userId,

                                    MenuItemId = item.Id,

                                    ItemName = item.Name,

                                    Price = item.Price,

                                    Quantity = 1,

                                    ImageUrl = item.ImageUrl
                                };

                            bool result =
                                await api.AddToCartAsync(dto);

                            if (result)
                            {
                                MessageBox.Show(
                                    item.Name +
                                    " Added To Cart");

                                CartForm cart =
                                    new CartForm(userId);

                                cart.Show();
                            }
                            else
                            {
                                MessageBox.Show(
                                    "Add To Cart Failed");
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(
                                ex.Message);
                        }
                    };

                    // =====================================
                    // ADD CONTROLS TO CARD
                    // =====================================
                    card.Controls.Add(
                        picture);

                    card.Controls.Add(
                        lblName);

                    card.Controls.Add(
                        lblDescription);

                    card.Controls.Add(
                        lblPrice);

                    card.Controls.Add(
                        btnAdd);

                    // =====================================
                    // ADD CARD TO FLOWLAYOUTPANEL
                    // =====================================
                    flowLayoutPanel1.Controls.Add(
                        card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // =====================================
        // CART BUTTON
        // =====================================
        private void btnCart_Click(
            object sender,
            EventArgs e)
        {
            CartForm cart =
                new CartForm(userId);

            cart.Show();
        }

        // =====================================
        // EMPTY EVENTS
        // =====================================
        private void label4_Click(
            object sender,
            EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(
            object sender,
            PaintEventArgs e)
        {

        }
    }
}
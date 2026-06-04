using MyApp.API.DTOs;
using nebii;
using projectdesktop;
using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace belay
{
    public partial class hana : Form
    {
        private readonly HttpClient _httpClient;

        public hana()
        {
            InitializeComponent();
            _httpClient = new HttpClient();

            // ✅ Only needed events
            this.Load += hana_Load;
            label6.Click += label6_Click;

            // ❌ DO NOT add button1.Click here (already in Designer)
        }

        // =========================
        // FORM LOAD
        // =========================
        private void hana_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();

          comboBox1.Items.Add("Admin");
            comboBox1.Items.Add("Kitchen");   // ✅ FIXED (was Kitchens)
            comboBox1.Items.Add("Delivery");
            comboBox1.Items.Add("Customer");

            comboBox1.SelectedIndex = 0;

            txtPassword.PasswordChar = '*';
        }

        // =========================
        // LOGIN BUTTON
        // =========================
        private async void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false; // ✅ prevent double click

            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string role = comboBox1.SelectedItem?.ToString() ?? "Customer";

            // Validation
            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Please enter email");
                txtEmail.Focus();
                button1.Enabled = true;
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter password");
                txtPassword.Focus();
                button1.Enabled = true;
                return;
            }

            try
            {
                var loginData = new
                {
                    Email = email,
                    Password = password,
                    Role = role
                };

                var json = JsonSerializer.Serialize(loginData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(
                    "https://localhost:7185/api/Auth/login",
                    content
                );

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Login successful");

                    OpenDashboard(role);
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Email, Password, or Role");
                }
            }
            catch (HttpRequestException)
            {
                MessageBox.Show("Cannot connect to server. Make sure API is running.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                button1.Enabled = true;
            }
        }

        // =========================
        // ROLE BASED NAVIGATION
        // =========================
        private void OpenDashboard(string role)
        {
            Form nextForm;

            switch (role)
            {
                case "Admin":
                    nextForm = new AdminForm();
                    break;

                case "Kitchen":
                    nextForm = new KitchenForm();
                    break;

                case "Delivery":
                    nextForm = new DeliveryForm3();
                    break;

                default:
                    nextForm = new CustomerForm();
                    break;
            }

            nextForm.Show();
        }

        // =========================
        // REGISTER LINK
        // =========================y
        private void label6_Click(object sender, EventArgs e)
        {
            new RegisterForm().Show();
            this.Hide();
        }

        private void picBottom_Click(object sender, EventArgs e)
        {
            // optional
        }
    }
}
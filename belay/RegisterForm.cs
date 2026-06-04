using belay;
using System;
using System.Windows.Forms;
using MyApp.API.DTOs;
using projectdesktop;

namespace projectdesktop
{
    public partial class RegisterForm : Form
    {
        private readonly ApiClient _apiClient;

        public RegisterForm()
        {
            InitializeComponent();
            _apiClient = new ApiClient();
        }

        // FORM LOAD
        private void LoginFormm_Load(object sender, EventArgs e)
        {
            comboRole.Items.Clear();

            comboRole.Items.Add("Admin");
            comboRole.Items.Add("Kitchen");
            comboRole.Items.Add("Delivery");
            comboRole.Items.Add("Customer");

            comboRole.SelectedIndex = 3;

            txtPassword.PasswordChar = '*';
            txtConfirmPassword.PasswordChar = '*';
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        // 🔹 BACK TO LOGIN
        private void linkRegister_Click(object sender, EventArgs e)
        {
            hana login = new hana();
            login.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        // 🔹 REGISTER BUTTON (IMPORTANT PART)
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string fullName = txtUsername.Text.Trim();
            string email = textEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string password = txtPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();
            string role = comboRole.SelectedItem?.ToString();

            // VALIDATION
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill all required fields");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match");
                return;
            }

            var user = new CreateUserDto
            {
                FullName = fullName,
                Email = email,
                Phone = phone,
                Password = password,
                Role = role
            };

            try
            {
                bool success = await _apiClient.RegisterAsync(user);

                if (success)
                {
               

                    new hana().Show(); // go to login
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Registration Failed");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtConfirmPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboRole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textEmail_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
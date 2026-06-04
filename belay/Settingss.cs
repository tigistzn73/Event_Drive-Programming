using belay;
using MyApp.API.DTOs;
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Settingss : Form
    {
        // =====================================
        // API CLIENT
        // =====================================

        private readonly ApiClient api =
            new ApiClient();

        // =====================================
        // CONSTRUCTOR
        // =====================================

        public Settingss()
        {
            InitializeComponent();
        }

        // =====================================
        // FORM LOAD
        // =====================================

        private async void Settingss_Load(
            object sender,
            EventArgs e)
        {
            // =================================
            // FORM COLOR
            // =================================

            this.BackColor =
                Color.WhiteSmoke;

            // =================================
            // PANEL DESIGN
            // =================================

            panelProfile.BackColor =
                Color.White;

            panelSecurity.BackColor =
                Color.White;

            panelRestaurant.BackColor =
                Color.White;

            panelSystem.BackColor =
                Color.White;

            panelProfile.BorderStyle =
                BorderStyle.FixedSingle;

            panelSecurity.BorderStyle =
                BorderStyle.FixedSingle;

            panelRestaurant.BorderStyle =
                BorderStyle.FixedSingle;

            panelSystem.BorderStyle =
                BorderStyle.FixedSingle;

            // =================================
            // BUTTON COLORS
            // =================================

            btnSaveProfile.BackColor =
                Color.MediumPurple;

            btnSaveProfile.ForeColor =
                Color.White;

            btnChangePassword.BackColor =
                Color.Green;

            btnChangePassword.ForeColor =
                Color.White;

            btnSaveRestaurant.BackColor =
                Color.DarkOrange;

            btnSaveRestaurant.ForeColor =
                Color.White;

            btnApply.BackColor =
                Color.RoyalBlue;

            btnApply.ForeColor =
                Color.White;

            // =================================
            // PASSWORD STYLE
            // =================================

            txtCurrentPassword.UseSystemPasswordChar =
                true;

            txtNewPassword.UseSystemPasswordChar =
                true;

            txtConfirmPassword.UseSystemPasswordChar =
                true;

            // =================================
            // COMBOBOX ITEMS
            // =================================

            cmbLanguage.Items.Add("English");
            cmbLanguage.Items.Add("Amharic");

            cmbTheme.Items.Add("Light");
            cmbTheme.Items.Add("Dark");

            cmbLogout.Items.Add("10 Minutes");
            cmbLogout.Items.Add("30 Minutes");
            cmbLogout.Items.Add("1 Hour");

            cmbLanguage.SelectedIndex = 0;
            cmbTheme.SelectedIndex = 0;
            cmbLogout.SelectedIndex = 1;

            // =================================
            // LOAD DATA
            // =================================

            await LoadSettings();
        }

        // =====================================
        // LOAD SETTINGS
        // =====================================

        private async Task LoadSettings()
        {
            try
            {
                // =============================
                // USER INFO
                // =============================

                UserDto user =
                    await api.GetCurrentUserAsync();

                if (user != null)
                {
                    txtFullName.Text =
                        user.FullName;

                    txtEmail.Text =
                        user.Email;

                    txtPhone.Text =
                        user.Phone;
                }

                // =============================
                // RESTAURANT INFO
                // =============================

                RestaurantDto restaurant =
                    await api.GetRestaurantAsync();

                if (restaurant != null)
                {
                    txtRestaurantName.Text =
                        restaurant.Name;

                    txtAddress.Text =
                        restaurant.Address;

                    txtRestaurantPhone.Text =
                        restaurant.Phone;

                    txtRestaurantEmail.Text =
                        restaurant.Email;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // =====================================
        // SAVE PROFILE
        // =====================================
        private async void btnSaveProfile_Click(
    object sender,
    EventArgs e)
        {
            try
            {
                MessageBox.Show("Save button clicked");

                // ==========================
                // CHECK EMPTY
                // ==========================

                if (txtFullName.Text.Trim() == "")
                {
                    MessageBox.Show(
                        "Enter full name");

                    return;
                }

                // ==========================
                // DTO
                // ==========================

                UpdateProfileDto dto =
                    new UpdateProfileDto
                    {
                        FullName = txtFullName.Text,
                        Email = txtEmail.Text,
                        Phone = txtPhone.Text
                    };

                // ==========================
                // API CALL
                // ==========================

                bool result =
                    await api.UpdateProfileAsync(dto);

                // ==========================
                // RESULT
                // ==========================

                if (result)
                {
                    MessageBox.Show(
                        "Profile updated successfully");
                }
                else
                {
                    MessageBox.Show(
                        "API returned FALSE");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString());
            }
        }
        // =====================================
        // CHANGE PASSWORD
        // =====================================
        private async void btnChangePassword_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                if (txtNewPassword.Text !=
                    txtConfirmPassword.Text)
                {
                    MessageBox.Show(
                        "Passwords do not match");

                    return;
                }

                ChangePasswordDto dto =
                    new ChangePasswordDto
                    {
                        CurrentPassword =
                            txtCurrentPassword.Text,

                        NewPassword =
                            txtNewPassword.Text
                    };

                bool result =
                    await api.ChangePasswordAsync(dto);

                if (result)
                {
                    MessageBox.Show(
                        "Password changed");
                }
                else
                {
                    MessageBox.Show(
                        "Password change failed");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString());
            }
        }

        // =====================================
        // SAVE RESTAURANT
        // =====================================

        private async void btnSaveRestaurant_Click(
          object sender,
          EventArgs e)
        {
            try
            {
                // ==========================
                // VALIDATION
                // ==========================

                if (txtRestaurantName.Text.Trim() == "")
                {
                    MessageBox.Show(
                        "Enter restaurant name");

                    return;
                }

                if (txtAddress.Text.Trim() == "")
                {
                    MessageBox.Show(
                        "Enter address");

                    return;
                }

                // ==========================
                // CREATE DTO
                // ==========================

                RestaurantDto dto =
                    new RestaurantDto
                    {
                        Name =
                            txtRestaurantName.Text,

                        Address =
                            txtAddress.Text,

                        Phone =
                            txtRestaurantPhone.Text,

                        Email =
                            txtRestaurantEmail.Text
                    };

                // ==========================
                // API CALL
                // ==========================

                bool result =
                    await api.UpdateRestaurantAsync(dto);

                // ==========================
                // RESULT
                // ==========================

                if (result)
                {
                    MessageBox.Show(
                        "Restaurant settings saved successfully");
                }
                else
                {
                    MessageBox.Show(
                        "Failed to save restaurant settings");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }
        // =====================================
        // APPLY SETTINGS
        // =====================================

        private async void btnApply_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                // =============================
                // DTO
                // =============================

                SystemSettingsDto dto =
                    new SystemSettingsDto();

                dto.Language =
                    cmbLanguage.Text;

                dto.Theme =
                    cmbTheme.Text;

                dto.Notifications =
                    chkNotification.Checked;

                dto.AutoLogout =
                    cmbLogout.Text;

                // =============================
                // API
                // =============================

                bool result =
                    await api.UpdateSystemSettingsAsync(dto);

                if (result)
                {
                    MessageBox.Show(
                        "Settings applied");
                }
                else
                {
                    MessageBox.Show(
                        "Failed to apply settings");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }




        // =====================================
        // EMPTY EVENTS
        // =====================================

        private void groupBox4_Enter(
            object sender,
            EventArgs e)
        {

        }

        private void label3_Click(
            object sender,
            EventArgs e)
        {

        }

        private void label10_Click(
            object sender,
            EventArgs e)
        {

        }

        private void textBox6_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void label19_Click(
            object sender,
            EventArgs e)
        {

        }

        private void label1_Click(
            object sender,
            EventArgs e)
        {

        }

        private void label2_Click(
            object sender,
            EventArgs e)
        {

        }

        private void textBox5_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void textBox7_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void txtCurrentPassword_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void txtNewPassword_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void panelHeader_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panelProfile_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void txtFullName_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void txtEmail_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void txtPhone_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void panelSecurity_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void txtConfirmPassword_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void panelRestaurant_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void txtRestaurantName_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void txtAddress_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void txtRestaurantPhone_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void txtRestaurantEmail_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void panelSystem_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void cmbLanguage_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {

        }

        private void cmbTheme_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {

        }

        private void chkNotification_CheckedChanged(
            object sender,
            EventArgs e)
        {

        }

        private void cmbLogout_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {

        }
    }
}
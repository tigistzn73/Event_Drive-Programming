using belay;
using MyApp.API.DTOs;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace nebii
{
    public partial class UserForm2 : Form
    {
        // =========================================
        // API CLIENT
        // =========================================

        private readonly ApiClient api =
            new ApiClient();

        // =========================================
        // USER LIST
        // =========================================

        private List<UserDto> users =
            new List<UserDto>();

        // =========================================
        // SELECTED USER ID
        // =========================================

        private int selectedUserId = 0;

        // =========================================
        // CONSTRUCTOR
        // =========================================

        public UserForm2()
        {
            InitializeComponent();
        }

        // =========================================
        // FORM LOAD
        // =========================================

        private async void Form2_Load(
            object sender,
            EventArgs e)
        {
            // =====================================
            // FORM DESIGN
            // =====================================

            this.BackColor =
                Color.WhiteSmoke;

            panelHeader.BackColor =
                Color.White;

            panelUserList.BackColor =
                Color.White;

            panel7.BackColor =
                Color.White;

            // =====================================
            // BUTTON DESIGN
            // =====================================

            btnAddUser.BackColor =
                Color.DodgerBlue;

            btnAddUser.ForeColor =
                Color.White;

            btnSave.BackColor =
                Color.SeaGreen;

            btnSave.ForeColor =
                Color.White;

            btnDelete.BackColor =
                Color.Red;

            btnDelete.ForeColor =
                Color.White;

            // =====================================
            // DATAGRIDVIEW DESIGN
            // =====================================

            dgvUsers.BackgroundColor =
                Color.White;

            dgvUsers.BorderStyle =
                BorderStyle.None;

            dgvUsers.RowTemplate.Height = 35;

            dgvUsers.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvUsers.MultiSelect = false;

            dgvUsers.AllowUserToAddRows = false;

            dgvUsers.ReadOnly = true;

            // =====================================
            // ROLE FILTER
            // =====================================

            cmbFilterRole.Items.Clear();

            cmbFilterRole.Items.Add("All Roles");
            cmbFilterRole.Items.Add("Admin");
            cmbFilterRole.Items.Add("Staff");
            cmbFilterRole.Items.Add("Customer");

            cmbFilterRole.SelectedIndex = 0;

            // =====================================
            // LOAD USERS
            // =====================================

            await LoadUsers();
        }

        // =========================================
        // LOAD USERS
        // =========================================

        private async Task LoadUsers()
        {
            try
            {
                users =
                    await api.GetUsersAsync();

                if (users == null)
                {
                    users =
                        new List<UserDto>();
                }

                // =================================
                // DISPLAY COUNTS
                // =================================

                lblTotalUsers.Text =
                    users.Count.ToString();

                lblAdmins.Text =
                    users.Count(u =>
                        u.Role != null &&
                        u.Role.ToLower() == "admin")
                    .ToString();

                lblStaff.Text =
                    users.Count(u =>
                        u.Role != null &&
                        u.Role.ToLower() == "staff")
                    .ToString();

                lblActive.Text =
                    users.Count(u =>
                        u.IsActive)
                    .ToString();

                // =================================
                // DISPLAY GRID
                // =================================

                LoadGrid(users);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to load users\n\n"
                    + ex.Message);
            }
        }

        // =========================================
        // LOAD GRID
        // =========================================

        private void LoadGrid(
            List<UserDto> list)
        {
            dgvUsers.Rows.Clear();

            foreach (var user in list)
            {
                dgvUsers.Rows.Add(
                    user.Id,
                    user.FullName,
                    user.Role,
                    user.Phone,
                    user.IsActive
                        ? "Active"
                        : "Inactive",
                    "Edit");
            }
        }

        // =========================================
        // ADD USER BUTTON
        // =========================================

        private void btnAddUser_Click(
            object sender,
            EventArgs e)
        {
            selectedUserId = 0;

            txtFullName.Clear();
            cmbRole.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtPassword.Clear();

            chkActive.Checked = true;
        }

        // =========================================
        // SAVE USER
        // =========================================

        private async void btnSave_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                // =============================
                // VALIDATION
                // =============================

                if (txtFullName.Text.Trim() == "")
                {
                    MessageBox.Show(
                        "Enter full name");

                    return;
                }

                if (cmbRole.Text.Trim() == "")
                {
                    MessageBox.Show(
                        "Enter role");

                    return;
                }

                // =============================
                // CREATE DTO
                // =============================

                CreateUserDto dto =
                    new CreateUserDto();

                dto.FullName =
                    txtFullName.Text;

                dto.Role =
                    cmbRole.Text;

                dto.Phone =
                    txtPhone.Text;

                dto.Email =
                    txtEmail.Text;

                dto.Password =
                    txtPassword.Text;

                dto.IsActive =
                    chkActive.Checked;

                // =============================
                // ADD USER
                // =============================

                bool result =
                    await api.CreateUserAsync(dto);

                if (result)
                {
                    MessageBox.Show(
                        "User saved successfully");

                    await LoadUsers();

                    btnAddUser.PerformClick();
                }
                else
                {
                    MessageBox.Show(
                        "Failed to save user");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // =========================================
        // DELETE USER
        // =========================================

        private async void btnDelete_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                if (selectedUserId == 0)
                {
                    MessageBox.Show(
                        "Select user first");

                    return;
                }

                DialogResult result =
                    MessageBox.Show(
                        "Delete this user?",
                        "Confirm",
                        MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    bool deleted =
                        await api.DeleteUserAsync(
                            selectedUserId);

                    if (deleted)
                    {
                        MessageBox.Show(
                            "User deleted");

                        await LoadUsers();

                        btnAddUser.PerformClick();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Delete failed");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // =========================================
        // GRID CLICK
        // =========================================

        private void dataGridView1_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
         
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dgvUsers.Rows[e.RowIndex];

                selectedUserId =
                    Convert.ToInt32(
                        row.Cells[0].Value);

                txtFullName.Text =
                    row.Cells[1].Value.ToString();

                cmbRole.Text =
                    row.Cells[2].Value.ToString();

                txtPhone.Text =
                    row.Cells[3].Value.ToString();
            }
        }

        // =========================================
        // EMPTY EVENTS
        // =========================================

        private void label1_Click(
            object sender,
            EventArgs e)
        {

        }

        private void label7_Click(
            object sender,
            EventArgs e)
        {

        }

        private void panel6_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void label2_Click(
            object sender,
            EventArgs e)
        {

        }

        private void panelHeader_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void txtSearch_Click(
            object sender,
            EventArgs e)
        {

        }

        private void panelTotalUsers_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void lblTotalUsers_Click(
            object sender,
            EventArgs e)
        {

        }

        private void panelAdmin_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void lblAdmins_Click(
            object sender,
            EventArgs e)
        {

        }

        private void panelStaff_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void lblStaff_Click(
            object sender,
            EventArgs e)
        {

        }

        private void panelActive_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void lblActive_Click(
            object sender,
            EventArgs e)
        {

        }

        private void panel7_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void txtFullName_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void cmbRole_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void txtPhone_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void txtEmail_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void txtPassword_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void chkActive_CheckedChanged(
            object sender,
            EventArgs e)
        {

        }

        private void lblStatus_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblPassword_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblEmail_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblPhone_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblRole_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblFullName_Click(
            object sender,
            EventArgs e)
        {

        }
        private void cmbFilterRole_SelectedIndexChanged(
    object sender,
    EventArgs e)
        {

        }
    }
}
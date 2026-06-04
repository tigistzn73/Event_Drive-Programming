namespace nebii
{
    partial class UserForm2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelHeader = new Panel();
            btnAddUser = new Button();
            panelActive = new Panel();
            lblActive = new Label();
            label18 = new Label();
            panelStaff = new Panel();
            lblStaff = new Label();
            label17 = new Label();
            panelAdmin = new Panel();
            label3 = new Label();
            lblAdmins = new Label();
            panelTotalUsers = new Panel();
            lblTotalUsers = new Label();
            label15 = new Label();
            lblAdmin = new Label();
            txtSearch = new Label();
            label2 = new Label();
            lblTitle = new Label();
            panelUserList = new Panel();
            dgvUsers = new DataGridView();
            colUserId = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colRole = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colActions = new DataGridViewTextBoxColumn();
            txtSearchUser = new Label();
            cmbFilterRole = new ComboBox();
            lblUserList = new Label();
            panel7 = new Panel();
            btnDelete = new Button();
            btnSave = new Button();
            chkActive = new CheckBox();
            lblStatus = new Label();
            txtPassword = new TextBox();
            lblPassword = new Label();
            lblEmail = new Label();
            txtEmail = new TextBox();
            txtPhone = new TextBox();
            lblPhone = new Label();
            cmbRole = new TextBox();
            lblRole = new Label();
            txtFullName = new TextBox();
            lblFullName = new Label();
            panelAddEdit = new Label();
            panelHeader.SuspendLayout();
            panelActive.SuspendLayout();
            panelStaff.SuspendLayout();
            panelAdmin.SuspendLayout();
            panelTotalUsers.SuspendLayout();
            panelUserList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            panel7.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.Controls.Add(btnAddUser);
            panelHeader.Controls.Add(panelActive);
            panelHeader.Controls.Add(panelStaff);
            panelHeader.Controls.Add(panelAdmin);
            panelHeader.Controls.Add(panelTotalUsers);
            panelHeader.Controls.Add(lblAdmin);
            panelHeader.Controls.Add(txtSearch);
            panelHeader.Controls.Add(label2);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1767, 230);
            panelHeader.TabIndex = 0;
            panelHeader.Paint += panelHeader_Paint;
            // 
            // btnAddUser
            // 
            btnAddUser.Location = new Point(1638, 32);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(112, 34);
            btnAddUser.TabIndex = 9;
            btnAddUser.Text = "AddUser";
            btnAddUser.UseVisualStyleBackColor = true;
            btnAddUser.Click += btnAddUser_Click;
            // 
            // panelActive
            // 
            panelActive.BackColor = Color.Chocolate;
            panelActive.Controls.Add(lblActive);
            panelActive.Controls.Add(label18);
            panelActive.Font = new Font("Times New Roman", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panelActive.Location = new Point(1237, 96);
            panelActive.Name = "panelActive";
            panelActive.Size = new Size(332, 113);
            panelActive.TabIndex = 8;
            panelActive.Paint += panelActive_Paint;
            // 
            // lblActive
            // 
            lblActive.AutoSize = true;
            lblActive.Location = new Point(20, 68);
            lblActive.Name = "lblActive";
            lblActive.Size = new Size(40, 45);
            lblActive.TabIndex = 0;
            lblActive.Text = "0";
            lblActive.Click += lblActive_Click;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(20, 12);
            label18.Name = "label18";
            label18.Size = new Size(236, 45);
            label18.TabIndex = 0;
            label18.Text = "Active Users";
            // 
            // panelStaff
            // 
            panelStaff.BackColor = Color.OrangeRed;
            panelStaff.Controls.Add(lblStaff);
            panelStaff.Controls.Add(label17);
            panelStaff.Font = new Font("Times New Roman", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panelStaff.Location = new Point(875, 96);
            panelStaff.Name = "panelStaff";
            panelStaff.Size = new Size(317, 113);
            panelStaff.TabIndex = 7;
            panelStaff.Paint += panelStaff_Paint;
            // 
            // lblStaff
            // 
            lblStaff.AutoSize = true;
            lblStaff.Location = new Point(92, 45);
            lblStaff.Name = "lblStaff";
            lblStaff.Size = new Size(40, 45);
            lblStaff.TabIndex = 0;
            lblStaff.Text = "0";
            lblStaff.Click += lblStaff_Click;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(0, 0);
            label17.Name = "label17";
            label17.Size = new Size(277, 45);
            label17.TabIndex = 0;
            label17.Text = "Staff Members";
            // 
            // panelAdmin
            // 
            panelAdmin.BackColor = Color.IndianRed;
            panelAdmin.Controls.Add(label3);
            panelAdmin.Controls.Add(lblAdmins);
            panelAdmin.Font = new Font("Times New Roman", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panelAdmin.Location = new Point(455, 96);
            panelAdmin.Name = "panelAdmin";
            panelAdmin.Size = new Size(346, 113);
            panelAdmin.TabIndex = 6;
            panelAdmin.Paint += panelAdmin_Paint;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(3, 0);
            label3.Name = "label3";
            label3.Size = new Size(265, 45);
            label3.TabIndex = 0;
            label3.Text = "Administrator";
            // 
            // lblAdmins
            // 
            lblAdmins.AutoSize = true;
            lblAdmins.Font = new Font("Times New Roman", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdmins.Location = new Point(16, 45);
            lblAdmins.Name = "lblAdmins";
            lblAdmins.Size = new Size(40, 45);
            lblAdmins.TabIndex = 0;
            lblAdmins.Text = "0";
            lblAdmins.Click += lblAdmins_Click;
            // 
            // panelTotalUsers
            // 
            panelTotalUsers.BackColor = SystemColors.MenuHighlight;
            panelTotalUsers.Controls.Add(lblTotalUsers);
            panelTotalUsers.Controls.Add(label15);
            panelTotalUsers.Font = new Font("Times New Roman", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panelTotalUsers.Location = new Point(22, 96);
            panelTotalUsers.Name = "panelTotalUsers";
            panelTotalUsers.Size = new Size(366, 113);
            panelTotalUsers.TabIndex = 5;
            panelTotalUsers.Paint += panelTotalUsers_Paint;
            // 
            // lblTotalUsers
            // 
            lblTotalUsers.AutoSize = true;
            lblTotalUsers.Font = new Font("Times New Roman", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalUsers.Location = new Point(32, 45);
            lblTotalUsers.Name = "lblTotalUsers";
            lblTotalUsers.Size = new Size(40, 45);
            lblTotalUsers.TabIndex = 0;
            lblTotalUsers.Text = "0";
            lblTotalUsers.Click += lblTotalUsers_Click;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Times New Roman", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.Location = new Point(23, 0);
            label15.Name = "label15";
            label15.Size = new Size(197, 45);
            label15.TabIndex = 0;
            label15.Text = "Total User";
            // 
            // lblAdmin
            // 
            lblAdmin.AutoSize = true;
            lblAdmin.BackColor = SystemColors.ButtonHighlight;
            lblAdmin.BorderStyle = BorderStyle.FixedSingle;
            lblAdmin.Location = new Point(1683, 0);
            lblAdmin.Name = "lblAdmin";
            lblAdmin.Size = new Size(67, 27);
            lblAdmin.TabIndex = 4;
            lblAdmin.Text = "Admin";
            // 
            // txtSearch
            // 
            txtSearch.AutoSize = true;
            txtSearch.BackColor = SystemColors.ButtonHighlight;
            txtSearch.Location = new Point(1205, 41);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(133, 25);
            txtSearch.TabIndex = 2;
            txtSearch.Text = "search users .....";
            txtSearch.Click += txtSearch_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(27, 54);
            label2.Name = "label2";
            label2.Size = new Size(361, 25);
            label2.TabIndex = 1;
            label2.Text = "Manage System users,roles and permissions";
            label2.Click += label2_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Times New Roman", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(27, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(266, 36);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "User Management";
            lblTitle.Click += label1_Click;
            // 
            // panelUserList
            // 
            panelUserList.Controls.Add(dgvUsers);
            panelUserList.Controls.Add(txtSearchUser);
            panelUserList.Controls.Add(cmbFilterRole);
            panelUserList.Controls.Add(lblUserList);
            panelUserList.Location = new Point(0, 245);
            panelUserList.Name = "panelUserList";
            panelUserList.Size = new Size(1156, 436);
            panelUserList.TabIndex = 1;
            panelUserList.Paint += panel6_Paint;
            // 
            // dgvUsers
            // 
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Columns.AddRange(new DataGridViewColumn[] { colUserId, colName, colRole, colPhone, colStatus, colActions });
            dgvUsers.Location = new Point(0, 88);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.RowHeadersWidth = 62;
            dgvUsers.Size = new Size(963, 338);
            dgvUsers.TabIndex = 3;
            dgvUsers.CellContentClick += dataGridView1_CellContentClick;
            // 
            // colUserId
            // 
            colUserId.HeaderText = "User ID";
            colUserId.MinimumWidth = 8;
            colUserId.Name = "colUserId";
            colUserId.ReadOnly = true;
            colUserId.Width = 150;
            // 
            // colName
            // 
            colName.HeaderText = "Name";
            colName.MinimumWidth = 8;
            colName.Name = "colName";
            colName.ReadOnly = true;
            colName.Width = 150;
            // 
            // colRole
            // 
            colRole.HeaderText = "Role";
            colRole.MinimumWidth = 8;
            colRole.Name = "colRole";
            colRole.ReadOnly = true;
            colRole.Width = 150;
            // 
            // colPhone
            // 
            colPhone.HeaderText = "Phone";
            colPhone.MinimumWidth = 8;
            colPhone.Name = "colPhone";
            colPhone.ReadOnly = true;
            colPhone.Width = 150;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 8;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            colStatus.Width = 150;
            // 
            // colActions
            // 
            colActions.HeaderText = "Actions";
            colActions.MinimumWidth = 8;
            colActions.Name = "colActions";
            colActions.ReadOnly = true;
            colActions.Width = 150;
            // 
            // txtSearchUser
            // 
            txtSearchUser.AutoSize = true;
            txtSearchUser.Location = new Point(423, 11);
            txtSearchUser.Name = "txtSearchUser";
            txtSearchUser.Size = new Size(270, 25);
            txtSearchUser.TabIndex = 2;
            txtSearchUser.Text = "Search by name,phone or roles...";
            txtSearchUser.Click += label7_Click;
            // 
            // cmbFilterRole
            // 
            cmbFilterRole.FormattingEnabled = true;
            cmbFilterRole.Location = new Point(235, 8);
            cmbFilterRole.Name = "cmbFilterRole";
            cmbFilterRole.Size = new Size(145, 33);
            cmbFilterRole.TabIndex = 1;
            cmbFilterRole.Text = "All Roles";
            cmbFilterRole.SelectedIndexChanged += cmbFilterRole_SelectedIndexChanged;
            // 
            // lblUserList
            // 
            lblUserList.AutoSize = true;
            lblUserList.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserList.Location = new Point(14, 11);
            lblUserList.Name = "lblUserList";
            lblUserList.Size = new Size(111, 32);
            lblUserList.TabIndex = 0;
            lblUserList.Text = "User list";
            // 
            // panel7
            // 
            panel7.Controls.Add(btnDelete);
            panel7.Controls.Add(btnSave);
            panel7.Controls.Add(chkActive);
            panel7.Controls.Add(lblStatus);
            panel7.Controls.Add(txtPassword);
            panel7.Controls.Add(lblPassword);
            panel7.Controls.Add(lblEmail);
            panel7.Controls.Add(txtEmail);
            panel7.Controls.Add(txtPhone);
            panel7.Controls.Add(lblPhone);
            panel7.Controls.Add(cmbRole);
            panel7.Controls.Add(lblRole);
            panel7.Controls.Add(txtFullName);
            panel7.Controls.Add(lblFullName);
            panel7.Controls.Add(panelAddEdit);
            panel7.Location = new Point(1178, 245);
            panel7.Name = "panel7";
            panel7.Size = new Size(423, 436);
            panel7.TabIndex = 2;
            panel7.Paint += panel7_Paint;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.DarkTurquoise;
            btnDelete.Location = new Point(261, 392);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.DodgerBlue;
            btnSave.Location = new Point(49, 394);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 34);
            btnSave.TabIndex = 13;
            btnSave.Text = "Save User";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // chkActive
            // 
            chkActive.AutoSize = true;
            chkActive.Location = new Point(81, 359);
            chkActive.Name = "chkActive";
            chkActive.Size = new Size(86, 29);
            chkActive.TabIndex = 12;
            chkActive.Text = "Active";
            chkActive.UseVisualStyleBackColor = true;
            chkActive.CheckedChanged += chkActive_CheckedChanged;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(15, 359);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(60, 25);
            lblStatus.TabIndex = 11;
            lblStatus.Text = "Status";
            lblStatus.Click += lblStatus_Click;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(35, 315);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(388, 31);
            txtPassword.TabIndex = 10;
            txtPassword.TextChanged += txtPassword_TextChanged;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(35, 287);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(87, 25);
            lblPassword.TabIndex = 9;
            lblPassword.Text = "Password";
            lblPassword.Click += lblPassword_Click;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(35, 225);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(54, 25);
            lblEmail.TabIndex = 8;
            lblEmail.Text = "Email";
            lblEmail.Click += lblEmail_Click;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(35, 253);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(385, 31);
            txtEmail.TabIndex = 7;
            txtEmail.TextChanged += txtEmail_TextChanged;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(35, 191);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(385, 31);
            txtPhone.TabIndex = 6;
            txtPhone.TextChanged += txtPhone_TextChanged;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(31, 163);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(129, 25);
            lblPhone.TabIndex = 5;
            lblPhone.Text = "Phone number";
            lblPhone.Click += lblPhone_Click;
            // 
            // cmbRole
            // 
            cmbRole.Location = new Point(31, 129);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(389, 31);
            cmbRole.TabIndex = 4;
            cmbRole.TextChanged += cmbRole_TextChanged;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Location = new Point(35, 101);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(46, 25);
            lblRole.TabIndex = 3;
            lblRole.Text = "Role";
            lblRole.Click += lblRole_Click;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(31, 67);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(389, 31);
            txtFullName.TabIndex = 2;
            txtFullName.TextChanged += txtFullName_TextChanged;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(28, 39);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(91, 25);
            lblFullName.TabIndex = 1;
            lblFullName.Text = "Full Name";
            lblFullName.Click += lblFullName_Click;
            // 
            // panelAddEdit
            // 
            panelAddEdit.AutoSize = true;
            panelAddEdit.Location = new Point(15, 10);
            panelAddEdit.Name = "panelAddEdit";
            panelAddEdit.Size = new Size(131, 25);
            panelAddEdit.TabIndex = 0;
            panelAddEdit.Text = "Add/Edit Users";
            // 
            // UserForm2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1626, 693);
            Controls.Add(panel7);
            Controls.Add(panelUserList);
            Controls.Add(panelHeader);
            Name = "UserForm2";
            Text = "Form2";
            Load += Form2_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelActive.ResumeLayout(false);
            panelActive.PerformLayout();
            panelStaff.ResumeLayout(false);
            panelStaff.PerformLayout();
            panelAdmin.ResumeLayout(false);
            panelAdmin.PerformLayout();
            panelTotalUsers.ResumeLayout(false);
            panelTotalUsers.PerformLayout();
            panelUserList.ResumeLayout(false);
            panelUserList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblTitle;
        private Label label2;
        private Label lblAdmin;
        private Label txtSearch;
        private Panel panelActive;
        private Panel panelStaff;
        private Panel panelAdmin;
        private Panel panelTotalUsers;
        private Panel panelUserList;
        private Label txtSearchUser;
        private ComboBox cmbFilterRole;
        private Label lblUserList;
        private Panel panel7;
        private ListView listView1;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private Label lblPhone;
        private TextBox cmbRole;
        private Label lblRole;
        private TextBox txtFullName;
        private Label lblFullName;
        private Label panelAddEdit;
        private Button btnDelete;
        private Button btnSave;
        private CheckBox chkActive;
        private Label lblStatus;
        private TextBox txtPassword;
        private Label lblPassword;
        private Label lblEmail;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private Label label18;
        private Label label17;
        private Label lblAdmins;
        private Label label15;
        private Button btnAddUser;
        private Label lblTotalUsers;
        private Label label3;
        private Label lblStaff;
        private Label lblActive;
        private DataGridView dgvUsers;
        private DataGridViewTextBoxColumn colUserId;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colRole;
        private DataGridViewTextBoxColumn colPhone;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colActions;
    }
}
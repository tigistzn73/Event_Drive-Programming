namespace WinFormsApp1
{
    partial class Settingss
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelHeader = new Panel();
            lblSubtitle = new Label();
            lblAdmin = new Label();
            lblTitle = new Label();
            panelProfile = new Panel();
            txtFullName = new TextBox();
            btnSaveProfile = new Button();
            lblPhone = new Label();
            txtPhone = new TextBox();
            txtEmail = new TextBox();
            lblEmail = new Label();
            lblFullName = new Label();
            lblProfileTitle = new Label();
            panelSecurity = new Panel();
            lblSecurityTitle = new Label();
            btnChangePassword = new Button();
            txtConfirmPassword = new TextBox();
            lblConfirmPassword = new Label();
            txtNewPassword = new TextBox();
            lblNewPassword = new Label();
            txtCurrentPassword = new TextBox();
            label8 = new Label();
            lblCurrentPassword = new Label();
            panelRestaurant = new Panel();
            lblRestaurantTitle = new Label();
            btnSaveRestaurant = new Button();
            txtRestaurantEmail = new TextBox();
            txtRestaurantPhone = new TextBox();
            lblRestaurantEmail = new Label();
            lblRestaurantPhone = new Label();
            txtAddress = new TextBox();
            lblAddress = new Label();
            txtRestaurantName = new TextBox();
            lblRestaurantName = new Label();
            panelSystem = new Panel();
            lblSystemTitle = new Label();
            chkNotification = new CheckBox();
            cmbLogout = new ComboBox();
            cmbTheme = new ComboBox();
            cmbLanguage = new ComboBox();
            btnApply = new Button();
            label18 = new Label();
            lblNotification = new Label();
            lblTheme = new Label();
            lblLanguage = new Label();
            panelHeader.SuspendLayout();
            panelProfile.SuspendLayout();
            panelSecurity.SuspendLayout();
            panelRestaurant.SuspendLayout();
            panelSystem.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.Controls.Add(lblSubtitle);
            panelHeader.Controls.Add(lblAdmin);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1202, 127);
            panelHeader.TabIndex = 0;
            panelHeader.Paint += panelHeader_Paint;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.BackColor = SystemColors.ButtonHighlight;
            lblSubtitle.Location = new Point(69, 85);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(614, 25);
            lblSubtitle.TabIndex = 8;
            lblSubtitle.Text = "Manage your profile,security,restaurant information and system preferences.";
            lblSubtitle.Click += label19_Click;
            // 
            // lblAdmin
            // 
            lblAdmin.AutoSize = true;
            lblAdmin.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdmin.Location = new Point(1077, 69);
            lblAdmin.Name = "lblAdmin";
            lblAdmin.Size = new Size(87, 26);
            lblAdmin.TabIndex = 1;
            lblAdmin.Text = "Admin ";
            lblAdmin.Click += label2_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = SystemColors.ActiveCaption;
            lblTitle.Font = new Font("Times New Roman", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(15, 38);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(313, 36);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Settings Management";
            lblTitle.Click += label1_Click;
            // 
            // panelProfile
            // 
            panelProfile.BackColor = SystemColors.ButtonHighlight;
            panelProfile.Controls.Add(txtFullName);
            panelProfile.Controls.Add(btnSaveProfile);
            panelProfile.Controls.Add(lblPhone);
            panelProfile.Controls.Add(txtPhone);
            panelProfile.Controls.Add(txtEmail);
            panelProfile.Controls.Add(lblEmail);
            panelProfile.Controls.Add(lblFullName);
            panelProfile.Controls.Add(lblProfileTitle);
            panelProfile.Location = new Point(12, 133);
            panelProfile.Name = "panelProfile";
            panelProfile.Size = new Size(550, 348);
            panelProfile.TabIndex = 5;
            panelProfile.Paint += panelProfile_Paint;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(69, 73);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(382, 31);
            txtFullName.TabIndex = 8;
            txtFullName.TextChanged += txtFullName_TextChanged;
            // 
            // btnSaveProfile
            // 
            btnSaveProfile.BackColor = Color.DodgerBlue;
            btnSaveProfile.Location = new Point(178, 294);
            btnSaveProfile.Name = "btnSaveProfile";
            btnSaveProfile.Size = new Size(176, 34);
            btnSaveProfile.TabIndex = 7;
            btnSaveProfile.Text = "Save Changes";
            btnSaveProfile.UseVisualStyleBackColor = false;
            btnSaveProfile.Click += btnSaveProfile_Click;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(60, 203);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(132, 25);
            lblPhone.TabIndex = 6;
            lblPhone.Text = "Phone Number";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(72, 245);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(379, 31);
            txtPhone.TabIndex = 5;
            txtPhone.TextChanged += txtPhone_TextChanged;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(72, 157);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(379, 31);
            txtEmail.TabIndex = 4;
            txtEmail.TextChanged += txtEmail_TextChanged;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(60, 113);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(124, 25);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email Address";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(60, 38);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(91, 25);
            lblFullName.TabIndex = 1;
            lblFullName.Text = "Full Name";
            // 
            // lblProfileTitle
            // 
            lblProfileTitle.AutoSize = true;
            lblProfileTitle.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProfileTitle.Location = new Point(3, 0);
            lblProfileTitle.Name = "lblProfileTitle";
            lblProfileTitle.Size = new Size(196, 32);
            lblProfileTitle.TabIndex = 0;
            lblProfileTitle.Text = "Profile Settings";
            lblProfileTitle.Click += label3_Click;
            // 
            // panelSecurity
            // 
            panelSecurity.BackColor = SystemColors.ButtonHighlight;
            panelSecurity.Controls.Add(lblSecurityTitle);
            panelSecurity.Controls.Add(btnChangePassword);
            panelSecurity.Controls.Add(txtConfirmPassword);
            panelSecurity.Controls.Add(lblConfirmPassword);
            panelSecurity.Controls.Add(txtNewPassword);
            panelSecurity.Controls.Add(lblNewPassword);
            panelSecurity.Controls.Add(txtCurrentPassword);
            panelSecurity.Controls.Add(label8);
            panelSecurity.Controls.Add(lblCurrentPassword);
            panelSecurity.Location = new Point(580, 133);
            panelSecurity.Name = "panelSecurity";
            panelSecurity.Size = new Size(610, 348);
            panelSecurity.TabIndex = 6;
            panelSecurity.Paint += panelSecurity_Paint;
            // 
            // lblSecurityTitle
            // 
            lblSecurityTitle.AutoSize = true;
            lblSecurityTitle.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSecurityTitle.Location = new Point(14, 13);
            lblSecurityTitle.Name = "lblSecurityTitle";
            lblSecurityTitle.Size = new Size(215, 32);
            lblSecurityTitle.TabIndex = 16;
            lblSecurityTitle.Text = "Security Settings";
            // 
            // btnChangePassword
            // 
            btnChangePassword.BackColor = Color.Lime;
            btnChangePassword.Location = new Point(180, 294);
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.Size = new Size(210, 33);
            btnChangePassword.TabIndex = 15;
            btnChangePassword.Text = "Change Password";
            btnChangePassword.UseVisualStyleBackColor = false;
            btnChangePassword.Click += btnChangePassword_Click;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(103, 245);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(404, 31);
            txtConfirmPassword.TabIndex = 14;
            txtConfirmPassword.TextChanged += txtConfirmPassword_TextChanged;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Location = new Point(115, 203);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(196, 25);
            lblConfirmPassword.TabIndex = 13;
            lblConfirmPassword.Text = "Confirm New Password";
            // 
            // txtNewPassword
            // 
            txtNewPassword.Location = new Point(103, 169);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(404, 31);
            txtNewPassword.TabIndex = 12;
            txtNewPassword.TextChanged += txtNewPassword_TextChanged;
            // 
            // lblNewPassword
            // 
            lblNewPassword.AutoSize = true;
            lblNewPassword.Location = new Point(126, 131);
            lblNewPassword.Name = "lblNewPassword";
            lblNewPassword.Size = new Size(127, 25);
            lblNewPassword.TabIndex = 11;
            lblNewPassword.Text = "New Password";
            // 
            // txtCurrentPassword
            // 
            txtCurrentPassword.Location = new Point(103, 91);
            txtCurrentPassword.Name = "txtCurrentPassword";
            txtCurrentPassword.Size = new Size(404, 31);
            txtCurrentPassword.TabIndex = 10;
            txtCurrentPassword.TextChanged += txtCurrentPassword_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(130, 97);
            label8.Name = "label8";
            label8.Size = new Size(0, 25);
            label8.TabIndex = 9;
            // 
            // lblCurrentPassword
            // 
            lblCurrentPassword.AutoSize = true;
            lblCurrentPassword.Location = new Point(115, 53);
            lblCurrentPassword.Name = "lblCurrentPassword";
            lblCurrentPassword.Size = new Size(150, 25);
            lblCurrentPassword.TabIndex = 8;
            lblCurrentPassword.Text = "Current Password";
            // 
            // panelRestaurant
            // 
            panelRestaurant.BackColor = SystemColors.ButtonHighlight;
            panelRestaurant.Controls.Add(lblRestaurantTitle);
            panelRestaurant.Controls.Add(btnSaveRestaurant);
            panelRestaurant.Controls.Add(txtRestaurantEmail);
            panelRestaurant.Controls.Add(txtRestaurantPhone);
            panelRestaurant.Controls.Add(lblRestaurantEmail);
            panelRestaurant.Controls.Add(lblRestaurantPhone);
            panelRestaurant.Controls.Add(txtAddress);
            panelRestaurant.Controls.Add(lblAddress);
            panelRestaurant.Controls.Add(txtRestaurantName);
            panelRestaurant.Controls.Add(lblRestaurantName);
            panelRestaurant.Location = new Point(12, 495);
            panelRestaurant.Name = "panelRestaurant";
            panelRestaurant.Size = new Size(550, 331);
            panelRestaurant.TabIndex = 7;
            panelRestaurant.Paint += panelRestaurant_Paint;
            // 
            // lblRestaurantTitle
            // 
            lblRestaurantTitle.AutoSize = true;
            lblRestaurantTitle.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRestaurantTitle.Location = new Point(3, 10);
            lblRestaurantTitle.Name = "lblRestaurantTitle";
            lblRestaurantTitle.Size = new Size(249, 32);
            lblRestaurantTitle.TabIndex = 17;
            lblRestaurantTitle.Text = "Restaurant Settings";
            // 
            // btnSaveRestaurant
            // 
            btnSaveRestaurant.BackColor = Color.FromArgb(255, 128, 0);
            btnSaveRestaurant.Location = new Point(142, 286);
            btnSaveRestaurant.Name = "btnSaveRestaurant";
            btnSaveRestaurant.Size = new Size(184, 34);
            btnSaveRestaurant.TabIndex = 8;
            btnSaveRestaurant.Text = "Save Changes";
            btnSaveRestaurant.UseVisualStyleBackColor = false;
            btnSaveRestaurant.Click += btnSaveRestaurant_Click;
            // 
            // txtRestaurantEmail
            // 
            txtRestaurantEmail.Location = new Point(288, 249);
            txtRestaurantEmail.Name = "txtRestaurantEmail";
            txtRestaurantEmail.Size = new Size(209, 31);
            txtRestaurantEmail.TabIndex = 16;
            txtRestaurantEmail.TextChanged += txtRestaurantEmail_TextChanged;
            // 
            // txtRestaurantPhone
            // 
            txtRestaurantPhone.Location = new Point(15, 249);
            txtRestaurantPhone.Name = "txtRestaurantPhone";
            txtRestaurantPhone.Size = new Size(217, 31);
            txtRestaurantPhone.TabIndex = 15;
            txtRestaurantPhone.TextChanged += txtRestaurantPhone_TextChanged;
            // 
            // lblRestaurantEmail
            // 
            lblRestaurantEmail.AutoSize = true;
            lblRestaurantEmail.Location = new Point(327, 210);
            lblRestaurantEmail.Name = "lblRestaurantEmail";
            lblRestaurantEmail.Size = new Size(124, 25);
            lblRestaurantEmail.TabIndex = 14;
            lblRestaurantEmail.Text = "Email Address";
            // 
            // lblRestaurantPhone
            // 
            lblRestaurantPhone.AutoSize = true;
            lblRestaurantPhone.Location = new Point(32, 210);
            lblRestaurantPhone.Name = "lblRestaurantPhone";
            lblRestaurantPhone.Size = new Size(132, 25);
            lblRestaurantPhone.TabIndex = 13;
            lblRestaurantPhone.Text = "Phone Number";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(68, 176);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(378, 31);
            txtAddress.TabIndex = 12;
            txtAddress.TextChanged += txtAddress_TextChanged;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(46, 141);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(77, 25);
            lblAddress.TabIndex = 11;
            lblAddress.Text = "Address";
            // 
            // txtRestaurantName
            // 
            txtRestaurantName.Location = new Point(68, 107);
            txtRestaurantName.Name = "txtRestaurantName";
            txtRestaurantName.Size = new Size(379, 31);
            txtRestaurantName.TabIndex = 10;
            txtRestaurantName.TextChanged += txtRestaurantName_TextChanged;
            // 
            // lblRestaurantName
            // 
            lblRestaurantName.AutoSize = true;
            lblRestaurantName.Location = new Point(46, 65);
            lblRestaurantName.Name = "lblRestaurantName";
            lblRestaurantName.Size = new Size(147, 25);
            lblRestaurantName.TabIndex = 9;
            lblRestaurantName.Text = "Restaurant Name";
            // 
            // panelSystem
            // 
            panelSystem.BackColor = SystemColors.ButtonHighlight;
            panelSystem.Controls.Add(lblSystemTitle);
            panelSystem.Controls.Add(chkNotification);
            panelSystem.Controls.Add(cmbLogout);
            panelSystem.Controls.Add(cmbTheme);
            panelSystem.Controls.Add(cmbLanguage);
            panelSystem.Controls.Add(btnApply);
            panelSystem.Controls.Add(label18);
            panelSystem.Controls.Add(lblNotification);
            panelSystem.Controls.Add(lblTheme);
            panelSystem.Controls.Add(lblLanguage);
            panelSystem.Location = new Point(580, 495);
            panelSystem.Name = "panelSystem";
            panelSystem.Size = new Size(610, 331);
            panelSystem.TabIndex = 8;
            panelSystem.Paint += panelSystem_Paint;
            // 
            // lblSystemTitle
            // 
            lblSystemTitle.AutoSize = true;
            lblSystemTitle.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSystemTitle.Location = new Point(14, 23);
            lblSystemTitle.Name = "lblSystemTitle";
            lblSystemTitle.Size = new Size(200, 32);
            lblSystemTitle.TabIndex = 22;
            lblSystemTitle.Text = "System Settings";
            // 
            // chkNotification
            // 
            chkNotification.AutoSize = true;
            chkNotification.Location = new Point(163, 172);
            chkNotification.Name = "chkNotification";
            chkNotification.Size = new Size(187, 29);
            chkNotification.TabIndex = 21;
            chkNotification.Text = "Enable Notification";
            chkNotification.UseVisualStyleBackColor = true;
            chkNotification.CheckedChanged += chkNotification_CheckedChanged;
            // 
            // cmbLogout
            // 
            cmbLogout.FormattingEnabled = true;
            cmbLogout.Location = new Point(163, 212);
            cmbLogout.Name = "cmbLogout";
            cmbLogout.Size = new Size(389, 33);
            cmbLogout.TabIndex = 20;
            cmbLogout.SelectedIndexChanged += cmbLogout_SelectedIndexChanged;
            // 
            // cmbTheme
            // 
            cmbTheme.FormattingEnabled = true;
            cmbTheme.Location = new Point(163, 130);
            cmbTheme.Name = "cmbTheme";
            cmbTheme.Size = new Size(389, 33);
            cmbTheme.TabIndex = 19;
            cmbTheme.SelectedIndexChanged += cmbTheme_SelectedIndexChanged;
            // 
            // cmbLanguage
            // 
            cmbLanguage.FormattingEnabled = true;
            cmbLanguage.Location = new Point(163, 91);
            cmbLanguage.Name = "cmbLanguage";
            cmbLanguage.Size = new Size(389, 33);
            cmbLanguage.TabIndex = 18;
            cmbLanguage.SelectedIndexChanged += cmbLanguage_SelectedIndexChanged;
            // 
            // btnApply
            // 
            btnApply.BackColor = Color.CornflowerBlue;
            btnApply.Location = new Point(219, 271);
            btnApply.Name = "btnApply";
            btnApply.Size = new Size(233, 38);
            btnApply.TabIndex = 17;
            btnApply.Text = "Apply Setting";
            btnApply.UseVisualStyleBackColor = false;
            btnApply.Click += btnApply_Click;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(39, 212);
            label18.Name = "label18";
            label18.Size = new Size(113, 25);
            label18.TabIndex = 16;
            label18.Text = "Auto Logout";
            // 
            // lblNotification
            // 
            lblNotification.AutoSize = true;
            lblNotification.Location = new Point(41, 172);
            lblNotification.Name = "lblNotification";
            lblNotification.Size = new Size(104, 25);
            lblNotification.TabIndex = 15;
            lblNotification.Text = "Notification";
            // 
            // lblTheme
            // 
            lblTheme.AutoSize = true;
            lblTheme.Location = new Point(52, 130);
            lblTheme.Name = "lblTheme";
            lblTheme.Size = new Size(65, 25);
            lblTheme.TabIndex = 14;
            lblTheme.Text = "Theme";
            // 
            // lblLanguage
            // 
            lblLanguage.AutoSize = true;
            lblLanguage.Location = new Point(41, 96);
            lblLanguage.Name = "lblLanguage";
            lblLanguage.Size = new Size(89, 25);
            lblLanguage.TabIndex = 13;
            lblLanguage.Text = "Language";
            // 
            // Settingss
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1202, 827);
            Controls.Add(panelSystem);
            Controls.Add(panelRestaurant);
            Controls.Add(panelSecurity);
            Controls.Add(panelProfile);
            Controls.Add(panelHeader);
            Name = "Settingss";
            Text = "Form1";
            Load += Settingss_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelProfile.ResumeLayout(false);
            panelProfile.PerformLayout();
            panelSecurity.ResumeLayout(false);
            panelSecurity.PerformLayout();
            panelRestaurant.ResumeLayout(false);
            panelRestaurant.PerformLayout();
            panelSystem.ResumeLayout(false);
            panelSystem.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblAdmin;
        private Label lblTitle;
        private Panel panelProfile;
        private TextBox txtEmail;
        private Label lblEmail;
        private Label lblFullName;
        private Label lblProfileTitle;
        private Button btnSaveProfile;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblSubtitle;
        private Panel panelSecurity;
        private Label lblSecurityTitle;
        private Button btnChangePassword;
        private TextBox txtConfirmPassword;
        private Label lblConfirmPassword;
        private TextBox txtNewPassword;
        private Label lblNewPassword;
        private TextBox txtCurrentPassword;
        private Label label8;
        private Label lblCurrentPassword;
        private Panel panelRestaurant;
        private Label lblRestaurantTitle;
        private Button btnSaveRestaurant;
        private TextBox txtRestaurantEmail;
        private TextBox txtRestaurantPhone;
        private Label lblRestaurantEmail;
        private Label lblRestaurantPhone;
        private TextBox txtAddress;
        private Label lblAddress;
        private TextBox txtRestaurantName;
        private Label lblRestaurantName;
        private Panel panelSystem;
        private Label lblSystemTitle;
        private CheckBox chkNotification;
        private ComboBox cmbLogout;
        private ComboBox cmbTheme;
        private ComboBox cmbLanguage;
        private Button btnApply;
        private Label label18;
        private Label lblNotification;
        private Label lblTheme;
        private Label lblLanguage;
        private TextBox txtFullName;
    }
}

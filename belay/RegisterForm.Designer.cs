namespace projectdesktop
{
    partial class RegisterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterForm));
            lblTitle = new Label();
            label1 = new Label();
            label3 = new Label();
            txtUsername = new TextBox();
            label4 = new Label();
            txtPassword = new TextBox();
            btnRegister = new Button();
            lblLogin = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            label5 = new Label();
            txtConfirmPassword = new TextBox();
            label6 = new Label();
            txtPhone = new TextBox();
            txtFullName = new TextBox();
            comboRole = new ComboBox();
            label8 = new Label();
            label7 = new Label();
            textEmail = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Blue;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ImageAlign = ContentAlignment.TopCenter;
            lblTitle.Location = new Point(-4, -5);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(956, 46);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Restaurant Order Management System";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Click += lblTitle_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(292, 43);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(299, 45);
            label1.TabIndex = 1;
            label1.Text = " Registration Form";
            label1.Click += label1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(295, 234);
            label3.Name = "label3";
            label3.Size = new Size(135, 32);
            label3.TabIndex = 4;
            label3.Text = "Username:";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtUsername.ForeColor = Color.Black;
            txtUsername.Location = new Point(538, 227);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(310, 39);
            txtUsername.TabIndex = 5;
            txtUsername.TextChanged += txtUsername_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(292, 303);
            label4.Name = "label4";
            label4.Size = new Size(129, 32);
            label4.TabIndex = 6;
            label4.Text = "Password:";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPassword.ForeColor = Color.Black;
            txtPassword.Location = new Point(538, 296);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(310, 39);
            txtPassword.TabIndex = 8;
            txtPassword.TextChanged += txtPassword_TextChanged;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.Green;
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(538, 545);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(186, 50);
            btnRegister.TabIndex = 9;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnLogin_Click;
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogin.ForeColor = Color.DodgerBlue;
            lblLogin.Location = new Point(419, 641);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(172, 32);
            lblLogin.TabIndex = 10;
            lblLogin.Text = "Back To Login";
            lblLogin.Click += linkRegister_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-4, 43);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(289, 656);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(288, 109);
            label2.Name = "label2";
            label2.Size = new Size(136, 32);
            label2.TabIndex = 4;
            label2.Text = "Full Name:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(292, 367);
            label5.Name = "label5";
            label5.Size = new Size(222, 32);
            label5.TabIndex = 6;
            label5.Text = "Confirm Password";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtConfirmPassword.ForeColor = Color.Black;
            txtConfirmPassword.Location = new Point(538, 360);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '*';
            txtConfirmPassword.Size = new Size(310, 39);
            txtConfirmPassword.TabIndex = 8;
            txtConfirmPassword.TextChanged += txtConfirmPassword_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(299, 424);
            label6.Name = "label6";
            label6.Size = new Size(86, 32);
            label6.TabIndex = 6;
            label6.Text = "Phone";
            // 
            // txtPhone
            // 
            txtPhone.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPhone.ForeColor = Color.Black;
            txtPhone.Location = new Point(538, 417);
            txtPhone.Name = "txtPhone";
            txtPhone.PasswordChar = '*';
            txtPhone.Size = new Size(310, 39);
            txtPhone.TabIndex = 8;
            txtPhone.TextChanged += txtPhone_TextChanged;
            // 
            // txtFullName
            // 
            txtFullName.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtFullName.ForeColor = Color.Black;
            txtFullName.Location = new Point(538, 106);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(310, 39);
            txtFullName.TabIndex = 5;
            txtFullName.TextChanged += txtUsername_TextChanged;
            // 
            // comboRole
            // 
            comboRole.FormattingEnabled = true;
            comboRole.Items.AddRange(new object[] { "Customer", "", "Admin", "", "Delivery", "Kitchen" });
            comboRole.Location = new Point(538, 474);
            comboRole.Name = "comboRole";
            comboRole.Size = new Size(310, 40);
            comboRole.TabIndex = 16;
            comboRole.SelectedIndexChanged += comboRole_SelectedIndexChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(299, 482);
            label8.Name = "label8";
            label8.Size = new Size(64, 32);
            label8.TabIndex = 6;
            label8.Text = "Role";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(299, 182);
            label7.Name = "label7";
            label7.Size = new Size(73, 26);
            label7.TabIndex = 17;
            label7.Text = "Email";
            // 
            // textEmail
            // 
            textEmail.Location = new Point(538, 174);
            textEmail.Name = "textEmail";
            textEmail.Size = new Size(310, 39);
            textEmail.TabIndex = 18;
            textEmail.TextChanged += textEmail_TextChanged;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.White;
            ClientSize = new Size(939, 711);
            Controls.Add(textEmail);
            Controls.Add(label7);
            Controls.Add(comboRole);
            Controls.Add(pictureBox1);
            Controls.Add(lblLogin);
            Controls.Add(btnRegister);
            Controls.Add(txtPhone);
            Controls.Add(txtConfirmPassword);
            Controls.Add(txtPassword);
            Controls.Add(label8);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(txtFullName);
            Controls.Add(txtUsername);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI Light", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 5, 4, 5);
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Restaurant System";
            Load += Registration_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label label1;
        private Label label3;
        private TextBox txtUsername;
        private Label label4;
        private TextBox txtPassword;
        private Button btnRegister;
        private Label lblLogin;
        private PictureBox pictureBox1;

        private void Registration_Load(object sender, EventArgs e)
        {
            // You can leave this empty or add initialization code here if needed.
        }

        private Label label2;
        private Label label5;
        private TextBox txtConfirmPassword;
        private Label label6;
        private TextBox txtPhone;
        private TextBox txtFullName;
        private ComboBox comboRole;
        private Label label8;
        private Label label7;
        private TextBox textEmail;
    }
}
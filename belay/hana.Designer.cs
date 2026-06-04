
namespace belay
{
    partial class hana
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(hana));
            picTop = new PictureBox();
            picBottom = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtPassword = new TextBox();
            txtEmail = new TextBox();
            button1 = new Button();
            label6 = new Label();
            pictureBox2 = new PictureBox();
            comboBox1 = new ComboBox();
            lblRemember = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)picTop).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picBottom).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // picTop
            // 
            picTop.Image = (Image)resources.GetObject("picTop.Image");
            picTop.Location = new Point(233, 12);
            picTop.Name = "picTop";
            picTop.Size = new Size(202, 203);
            picTop.SizeMode = PictureBoxSizeMode.StretchImage;
            picTop.TabIndex = 1;
            picTop.TabStop = false;
            picTop.Click += pictureBox2_Click;
            // 
            // picBottom
            // 
            picBottom.Image = (Image)resources.GetObject("picBottom.Image");
            picBottom.Location = new Point(-100, 521);
            picBottom.Name = "picBottom";
            picBottom.Size = new Size(260, 219);
            picBottom.SizeMode = PictureBoxSizeMode.StretchImage;
            picBottom.TabIndex = 2;
            picBottom.TabStop = false;
            picBottom.Click += picBottom_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 0, 192);
            label1.Location = new Point(5, 79);
            label1.Name = "label1";
            label1.Size = new Size(217, 32);
            label1.TabIndex = 3;
            label1.Text = "Restaurant Order ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(0, 0, 192);
            label2.Location = new Point(5, 111);
            label2.Name = "label2";
            label2.Size = new Size(232, 32);
            label2.TabIndex = 4;
            label2.Text = "ManagmentSystem";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 398);
            label3.Name = "label3";
            label3.Size = new Size(50, 25);
            label3.TabIndex = 5;
            label3.Text = "Role";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 243);
            label4.Name = "label4";
            label4.Size = new Size(76, 32);
            label4.TabIndex = 7;
            label4.Text = "Email";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(12, 312);
            label5.Name = "label5";
            label5.Size = new Size(129, 32);
            label5.TabIndex = 8;
            label5.Text = "Password:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(12, 347);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.PlaceholderText = "enter the password";
            txtPassword.Size = new Size(354, 31);
            txtPassword.TabIndex = 9;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(12, 278);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "enter the username";
            txtEmail.Size = new Size(354, 31);
            txtEmail.TabIndex = 10;
            // 
            // button1
            // 
            button1.BackColor = Color.MediumSeaGreen;
            button1.Location = new Point(233, 549);
            button1.Name = "button1";
            button1.Size = new Size(112, 47);
            button1.TabIndex = 11;
            button1.Text = "Login";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.DodgerBlue;
            label6.Location = new Point(228, 635);
            label6.Name = "label6";
            label6.Size = new Size(117, 25);
            label6.TabIndex = 12;
            label6.Text = "Register Now";
            label6.Click += label6_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(53, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(107, 76);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 13;
            pictureBox2.TabStop = false;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Customer", "", "Admin", "", "Delivery", "Kitchen" });
            comboBox1.Location = new Point(12, 426);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(354, 33);
            comboBox1.TabIndex = 15;
            // 
            // lblRemember
            // 
            lblRemember.AutoSize = true;
            lblRemember.Location = new Point(23, 476);
            lblRemember.Name = "lblRemember";
            lblRemember.Size = new Size(154, 29);
            lblRemember.TabIndex = 16;
            lblRemember.Text = "Remember me";
            lblRemember.UseVisualStyleBackColor = true;
            // 
            // hana
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(442, 750);
            Controls.Add(lblRemember);
            Controls.Add(comboBox1);
            Controls.Add(pictureBox2);
            Controls.Add(label6);
            Controls.Add(button1);
            Controls.Add(txtEmail);
            Controls.Add(txtPassword);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(picBottom);
            Controls.Add(picTop);
            FormBorderStyle = FormBorderStyle.None;
            Name = "hana";
            Text = "hana";
            Load += hana_Load;
            ((System.ComponentModel.ISupportInitialize)picTop).EndInit();
            ((System.ComponentModel.ISupportInitialize)picBottom).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
           
        }

        #endregion

        private PictureBox pictureBox1;
        private PictureBox picTop;
        private PictureBox picBottom;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtPassword;
        private TextBox txtEmail;
        private Button button1;
        private Label label6;
        private PictureBox pictureBox2;
        private ComboBox comboBox1;
        private CheckBox lblRemember;
    }
}
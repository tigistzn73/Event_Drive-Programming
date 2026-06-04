
namespace belay
{
    partial class CustomerForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PaymentForms));
            panelLeft = new Panel();
            panel5 = new Panel();
            pictureBox2 = new PictureBox();
            btnDeserts = new Button();
            label1 = new Label();
            panel2 = new Panel();
            pictureBox6 = new PictureBox();
            pictureBox7 = new PictureBox();
            pictureBox8 = new PictureBox();
            label7 = new Label();
            panel9 = new Panel();
            groupBox1 = new GroupBox();
            panelLeft.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            SuspendLayout();
            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.FromArgb(255, 224, 192);
            panelLeft.Controls.Add(panel5);
            panelLeft.Controls.Add(label1);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panelLeft.Location = new Point(0, 0);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(314, 823);
            panelLeft.TabIndex = 0;
            panelLeft.Paint += panel1_Paint;
            // 
            // panel5
            // 
            panel5.Controls.Add(pictureBox2);
            panel5.Controls.Add(btnDeserts);
            panel5.Location = new Point(5, 144);
            panel5.Name = "panel5";
            panel5.Size = new Size(300, 79);
            panel5.TabIndex = 6;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(3, -3);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(95, 75);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // btnDeserts
            // 
            btnDeserts.BackColor = Color.White;
            btnDeserts.ForeColor = Color.SteelBlue;
            btnDeserts.Location = new Point(3, 4);
            btnDeserts.Name = "btnDeserts";
            btnDeserts.Size = new Size(292, 72);
            btnDeserts.TabIndex = 0;
            btnDeserts.Text = "Food";
            btnDeserts.UseVisualStyleBackColor = false;
            btnDeserts.Click += btnDeserts_Click;
            // 
            // label1
            // 
            label1.BackColor = Color.SteelBlue;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Century Gothic", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(314, 49);
            label1.TabIndex = 0;
            label1.Text = "Menu";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            panel2.BackColor = Color.SteelBlue;
            panel2.Controls.Add(pictureBox6);
            panel2.Controls.Add(pictureBox7);
            panel2.Controls.Add(pictureBox8);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(panel9);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(314, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1283, 49);
            panel2.TabIndex = 1;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(1343, 3);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(42, 48);
            pictureBox6.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox6.TabIndex = 4;
            pictureBox6.TabStop = false;
            // 
            // pictureBox7
            // 
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(1404, 3);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(36, 48);
            pictureBox7.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox7.TabIndex = 5;
            pictureBox7.TabStop = false;
            // 
            // pictureBox8
            // 
            pictureBox8.Image = (Image)resources.GetObject("pictureBox8.Image");
            pictureBox8.Location = new Point(1456, 6);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(37, 48);
            pictureBox8.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox8.TabIndex = 6;
            pictureBox8.TabStop = false;
            pictureBox8.Click += pictureBox8_Click;
            // 
            // label7
            // 
            label7.BackColor = Color.SteelBlue;
            label7.Font = new Font("Century Gothic", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(1010, -3);
            label7.Name = "label7";
            label7.Size = new Size(314, 49);
            label7.TabIndex = 3;
            label7.Text = "12:24 PM";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel9
            // 
            panel9.Location = new Point(594, 0);
            panel9.Name = "panel9";
            panel9.Size = new Size(144, 59);
            panel9.TabIndex = 3;
            // 
            // groupBox1
            // 
            groupBox1.BackgroundImage = (Image)resources.GetObject("groupBox1.BackgroundImage");
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(314, 49);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1283, 774);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // CustomerForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1597, 823);
            Controls.Add(groupBox1);
            Controls.Add(panel2);
            Controls.Add(panelLeft);
            Name = "CustomerForm";
            Text = "Mainmenuu";
            panelLeft.ResumeLayout(false);
            panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ResumeLayout(false);
        }

        internal void Show()
        {
            throw new NotImplementedException();
        }

        #endregion

        private Panel panelLeft;
        private Panel panel2;
        private Label label1;
        private Panel panel5;
        private PictureBox pictureBox2;
        private Panel panel9;
        private PictureBox pictureBox6;
        private PictureBox pictureBox7;
        private PictureBox pictureBox8;
        private Label label7;
        private GroupBox groupBox1;
        private Button btnDeserts;
    }
}
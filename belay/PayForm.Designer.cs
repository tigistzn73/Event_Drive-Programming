namespace belay
{
    partial class PayForm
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
            txtAccount = new TextBox();
            txtAmount = new TextBox();
            btnPay = new Button();
            ksfd = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // txtAccount
            // 
            txtAccount.Location = new Point(109, 82);
            txtAccount.Name = "txtAccount";
            txtAccount.Size = new Size(150, 31);
            txtAccount.TabIndex = 0;
            txtAccount.TextChanged += txtAccount_TextChanged;
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(109, 177);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(150, 31);
            txtAmount.TabIndex = 0;
            txtAmount.TextChanged += txtAmount_TextChanged;
            // 
            // btnPay
            // 
            btnPay.Location = new Point(159, 275);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(112, 34);
            btnPay.TabIndex = 1;
            btnPay.Text = "Pay";
            btnPay.UseVisualStyleBackColor = true;
            btnPay.Click += btnPay_Click;
            // 
            // ksfd
            // 
            ksfd.AutoSize = true;
            ksfd.Location = new Point(17, 85);
            ksfd.Name = "ksfd";
            ksfd.Size = new Size(77, 25);
            ksfd.TabIndex = 2;
            ksfd.Text = "Account";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 183);
            label2.Name = "label2";
            label2.Size = new Size(77, 25);
            label2.TabIndex = 2;
            label2.Text = "Amount";
            // 
            // PayForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(ksfd);
            Controls.Add(btnPay);
            Controls.Add(txtAmount);
            Controls.Add(txtAccount);
            Name = "PayForm";
            Text = "PayForm";
            Load += PayForm_Load_1;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAccount;
        private TextBox txtAmount;
        private Button btnPay;
        private Label ksfd;
        private Label label2;
    }
}
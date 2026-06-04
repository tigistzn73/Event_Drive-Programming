namespace belay
{
    partial class PaymentForms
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
            label1 = new Label();
            grbOrderSum = new GroupBox();
            lblTotal = new Label();
            lblSubtotal = new Label();
            lblTax = new Label();
            lblDelivery = new Label();
            groupBox2 = new GroupBox();
            RtnCard = new RadioButton();
            rtnMoile = new RadioButton();
            rbtnCash = new RadioButton();
            grbPaymentDetail = new GroupBox();
            btnConfrmTpay = new Button();
            button1 = new Button();
            grbOrderSum.SuspendLayout();
            groupBox2.SuspendLayout();
            grbPaymentDetail.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 31);
            label1.Name = "label1";
            label1.Size = new Size(89, 25);
            label1.TabIndex = 0;
            label1.Text = "PAYMENT";
            label1.Click += label1_Click;
            // 
            // grbOrderSum
            // 
            grbOrderSum.Controls.Add(lblTotal);
            grbOrderSum.Controls.Add(lblSubtotal);
            grbOrderSum.Controls.Add(lblTax);
            grbOrderSum.Controls.Add(lblDelivery);
            grbOrderSum.Location = new Point(12, 73);
            grbOrderSum.Name = "grbOrderSum";
            grbOrderSum.Size = new Size(300, 266);
            grbOrderSum.TabIndex = 1;
            grbOrderSum.TabStop = false;
            grbOrderSum.Text = "Order Summary";
            grbOrderSum.Enter += grbOrderSum_Enter;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(29, 201);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(49, 25);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "Total";
            lblTotal.Click += lblTotal_Click;
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(29, 47);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(77, 25);
            lblSubtotal.TabIndex = 6;
            lblSubtotal.Text = "subtotal";
            lblSubtotal.Click += lblSubtotal_Click;
            // 
            // lblTax
            // 
            lblTax.AutoSize = true;
            lblTax.Location = new Point(29, 152);
            lblTax.Name = "lblTax";
            lblTax.Size = new Size(36, 25);
            lblTax.TabIndex = 3;
            lblTax.Text = "Tax";
            lblTax.Click += lblTax_Click;
            // 
            // lblDelivery
            // 
            lblDelivery.AutoSize = true;
            lblDelivery.Location = new Point(29, 93);
            lblDelivery.Name = "lblDelivery";
            lblDelivery.Size = new Size(113, 25);
            lblDelivery.TabIndex = 5;
            lblDelivery.Text = "Delivery Free";
            lblDelivery.Click += lblDelivery_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(RtnCard);
            groupBox2.Controls.Add(rtnMoile);
            groupBox2.Controls.Add(rbtnCash);
            groupBox2.Location = new Point(12, 357);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(300, 216);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Payment Method";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // RtnCard
            // 
            RtnCard.AutoSize = true;
            RtnCard.Location = new Point(29, 155);
            RtnCard.Name = "RtnCard";
            RtnCard.Size = new Size(147, 29);
            RtnCard.TabIndex = 2;
            RtnCard.TabStop = true;
            RtnCard.Text = "Card Payment";
            RtnCard.UseVisualStyleBackColor = true;
            RtnCard.CheckedChanged += RtnCard_CheckedChanged;
            // 
            // rtnMoile
            // 
            rtnMoile.AutoSize = true;
            rtnMoile.Location = new Point(29, 98);
            rtnMoile.Name = "rtnMoile";
            rtnMoile.Size = new Size(152, 29);
            rtnMoile.TabIndex = 1;
            rtnMoile.TabStop = true;
            rtnMoile.Text = "Mobile Money";
            rtnMoile.UseVisualStyleBackColor = true;
            rtnMoile.CheckedChanged += rtnMoile_CheckedChanged;
            // 
            // rbtnCash
            // 
            rbtnCash.AutoSize = true;
            rbtnCash.Location = new Point(29, 48);
            rbtnCash.Name = "rbtnCash";
            rbtnCash.Size = new Size(169, 29);
            rbtnCash.TabIndex = 0;
            rbtnCash.TabStop = true;
            rbtnCash.Text = "Cash on Delivery";
            rbtnCash.UseVisualStyleBackColor = true;
            rbtnCash.CheckedChanged += rbtnCash_CheckedChanged;
            // 
            // grbPaymentDetail
            // 
            grbPaymentDetail.Controls.Add(btnConfrmTpay);
            grbPaymentDetail.Location = new Point(332, 357);
            grbPaymentDetail.Name = "grbPaymentDetail";
            grbPaymentDetail.Size = new Size(300, 216);
            grbPaymentDetail.TabIndex = 3;
            grbPaymentDetail.TabStop = false;
            grbPaymentDetail.Text = "Payment Details";
            grbPaymentDetail.Enter += grbPaymentDetail_Enter;
            // 
            // btnConfrmTpay
            // 
            btnConfrmTpay.Location = new Point(0, 176);
            btnConfrmTpay.Name = "btnConfrmTpay";
            btnConfrmTpay.Size = new Size(294, 34);
            btnConfrmTpay.TabIndex = 4;
            btnConfrmTpay.Text = "Confirm Payment";
            btnConfrmTpay.UseVisualStyleBackColor = true;
            btnConfrmTpay.Click += btnConfrmTpay_Click;
            // 
            // button1
            // 
            button1.Location = new Point(661, 688);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 4;
            button1.Text = "Logout";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // PaymentForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 764);
            Controls.Add(button1);
            Controls.Add(grbPaymentDetail);
            Controls.Add(groupBox2);
            Controls.Add(grbOrderSum);
            Controls.Add(label1);
            Name = "PaymentForm";
            Text = "PaymentForm";
            Load += PaymentForm_Load;
            grbOrderSum.ResumeLayout(false);
            grbOrderSum.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            grbPaymentDetail.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox grbOrderSum;
        private Label lblTax;
        private Label lblDelivery;
        private GroupBox groupBox2;
        private RadioButton RtnCard;
        private RadioButton rtnMoile;
        private RadioButton rbtnCash;
        private GroupBox grbPaymentDetail;
        private Button btnConfrmTpay;
        private Label lblSubtotal;
        private Label lblTotal;
        private Button button1;
    }
}
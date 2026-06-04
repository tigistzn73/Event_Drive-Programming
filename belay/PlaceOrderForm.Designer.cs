namespace belay
{
    partial class PlaceOrderForm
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
            groupBox1 = new GroupBox();
            label6 = new Label();
            cmbDelivery = new ComboBox();
            txtCity = new TextBox();
            label5 = new Label();
            txtAddress = new TextBox();
            txtPhone = new TextBox();
            label4 = new Label();
            label3 = new Label();
            txtName = new TextBox();
            label2 = new Label();
            button6 = new Button();
            groupBox2 = new GroupBox();
            lblTaxs = new TextBox();
            lblTax = new Label();
            dgvOrder = new DataGridView();
            Item = new DataGridViewTextBoxColumn();
            Price = new DataGridViewTextBoxColumn();
            Qty = new DataGridViewTextBoxColumn();
            Total = new DataGridViewTextBoxColumn();
            btnNext = new Button();
            button1 = new Button();
            lblTotal = new TextBox();
            lblDeliveryFee = new TextBox();
            lblSubtotal = new TextBox();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            button2 = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrder).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(2, 47);
            label1.Name = "label1";
            label1.Size = new Size(312, 45);
            label1.TabIndex = 1;
            label1.Text = "PLACE ORDER";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(cmbDelivery);
            groupBox1.Controls.Add(txtCity);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtAddress);
            groupBox1.Controls.Add(txtPhone);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtName);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(35, 123);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(350, 624);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Delivery Information";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 518);
            label6.Name = "label6";
            label6.Size = new Size(115, 25);
            label6.TabIndex = 9;
            label6.Text = "Delivery type";
            // 
            // cmbDelivery
            // 
            cmbDelivery.FormattingEnabled = true;
            cmbDelivery.Items.AddRange(new object[] { "Delivery", "", "Takeaway" });
            cmbDelivery.Location = new Point(0, 546);
            cmbDelivery.Name = "cmbDelivery";
            cmbDelivery.Size = new Size(338, 33);
            cmbDelivery.TabIndex = 8;
            cmbDelivery.SelectedIndexChanged += cmbDelivery_SelectedIndexChanged;
            // 
            // txtCity
            // 
            txtCity.Location = new Point(0, 446);
            txtCity.Multiline = true;
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(344, 50);
            txtCity.TabIndex = 7;
            txtCity.TextChanged += txtCity_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(0, 418);
            label5.Name = "label5";
            label5.Size = new Size(42, 25);
            label5.TabIndex = 6;
            label5.Text = "City";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(0, 328);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(344, 50);
            txtAddress.TabIndex = 5;
            txtAddress.TextChanged += txtAddress_TextChanged;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(0, 211);
            txtPhone.Multiline = true;
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(350, 50);
            txtPhone.TabIndex = 4;
            txtPhone.TextChanged += txtPhone_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(0, 300);
            label4.Name = "label4";
            label4.Size = new Size(77, 25);
            label4.TabIndex = 3;
            label4.Text = "Address";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(0, 185);
            label3.Name = "label3";
            label3.Size = new Size(62, 25);
            label3.TabIndex = 2;
            label3.Text = "Phone";
            // 
            // txtName
            // 
            txtName.Location = new Point(0, 102);
            txtName.Multiline = true;
            txtName.Name = "txtName";
            txtName.Size = new Size(350, 50);
            txtName.TabIndex = 1;
            txtName.TextChanged += txtName_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 74);
            label2.Name = "label2";
            label2.Size = new Size(91, 25);
            label2.TabIndex = 0;
            label2.Text = "Full Name";
            // 
            // button6
            // 
            button6.FlatStyle = FlatStyle.Flat;
            button6.ForeColor = Color.Black;
            button6.Location = new Point(640, 807);
            button6.Name = "button6";
            button6.Size = new Size(150, 50);
            button6.TabIndex = 5;
            button6.Text = "Logout";
            button6.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblTaxs);
            groupBox2.Controls.Add(lblTax);
            groupBox2.Controls.Add(dgvOrder);
            groupBox2.Controls.Add(btnNext);
            groupBox2.Controls.Add(button1);
            groupBox2.Controls.Add(lblTotal);
            groupBox2.Controls.Add(lblDeliveryFee);
            groupBox2.Controls.Add(lblSubtotal);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Location = new Point(404, 132);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(496, 615);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            groupBox2.Text = "Order Summary";
            // 
            // lblTaxs
            // 
            lblTaxs.Location = new Point(236, 419);
            lblTaxs.Name = "lblTaxs";
            lblTaxs.Size = new Size(150, 31);
            lblTaxs.TabIndex = 11;
            lblTaxs.TextChanged += lblTaxs_TextChanged;
            // 
            // lblTax
            // 
            lblTax.AutoSize = true;
            lblTax.Location = new Point(148, 425);
            lblTax.Name = "lblTax";
            lblTax.Size = new Size(36, 25);
            lblTax.TabIndex = 10;
            lblTax.Text = "Tax";
            // 
            // dgvOrder
            // 
            dgvOrder.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrder.Columns.AddRange(new DataGridViewColumn[] { Item, Price, Qty, Total });
            dgvOrder.Location = new Point(6, 54);
            dgvOrder.Name = "dgvOrder";
            dgvOrder.RowHeadersWidth = 62;
            dgvOrder.Size = new Size(484, 262);
            dgvOrder.TabIndex = 9;
            // 
            // Item
            // 
            Item.HeaderText = "Item";
            Item.MinimumWidth = 8;
            Item.Name = "Item";
            Item.ReadOnly = true;
            Item.Width = 150;
            // 
            // Price
            // 
            Price.HeaderText = "Price";
            Price.MinimumWidth = 8;
            Price.Name = "Price";
            Price.ReadOnly = true;
            Price.Width = 150;
            // 
            // Qty
            // 
            Qty.HeaderText = "Qty";
            Qty.MinimumWidth = 8;
            Qty.Name = "Qty";
            Qty.ReadOnly = true;
            Qty.Width = 150;
            // 
            // Total
            // 
            Total.HeaderText = "total";
            Total.MinimumWidth = 8;
            Total.Name = "Total";
            Total.ReadOnly = true;
            Total.Width = 150;
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.Blue;
            btnNext.ForeColor = Color.White;
            btnNext.Location = new Point(146, 564);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(198, 45);
            btnNext.TabIndex = 8;
            btnNext.Text = "Proceed to Payment";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // button1
            // 
            button1.Location = new Point(6, 564);
            button1.Name = "button1";
            button1.Size = new Size(107, 45);
            button1.TabIndex = 7;
            button1.Text = "Clear cart";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lblTotal
            // 
            lblTotal.Location = new Point(236, 472);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(150, 31);
            lblTotal.TabIndex = 6;
            lblTotal.TextChanged += lblTotal_TextChanged;
            // 
            // lblDeliveryFee
            // 
            lblDeliveryFee.Location = new Point(247, 382);
            lblDeliveryFee.Name = "lblDeliveryFee";
            lblDeliveryFee.Size = new Size(150, 31);
            lblDeliveryFee.TabIndex = 5;
            lblDeliveryFee.TextChanged += lblDeliveryFee_TextChanged;
            // 
            // lblSubtotal
            // 
            lblSubtotal.Location = new Point(247, 340);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(150, 31);
            lblSubtotal.TabIndex = 4;
            lblSubtotal.TextChanged += lblSubtotal_TextChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(137, 388);
            label9.Name = "label9";
            label9.Size = new Size(111, 25);
            label9.TabIndex = 3;
            label9.Text = "Delivery Fee:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(146, 478);
            label8.Name = "label8";
            label8.Size = new Size(53, 25);
            label8.TabIndex = 2;
            label8.Text = "Total:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(137, 346);
            label7.Name = "label7";
            label7.Size = new Size(83, 25);
            label7.TabIndex = 1;
            label7.Text = "Subtotal:";
            // 
            // button2
            // 
            button2.Location = new Point(1183, 687);
            button2.Name = "button2";
            button2.Size = new Size(112, 34);
            button2.TabIndex = 7;
            button2.Text = "Back";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // PlaceOrderForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1326, 857);
            Controls.Add(button2);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(button6);
            Controls.Add(label1);
            Name = "PlaceOrderForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PlaceOrderForm";
            Load += PlaceOrderForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrder).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private GroupBox groupBox1;
        private Label label3;
        private TextBox txtName;
        private Label label2;
        private ComboBox cmbDelivery;
        private TextBox txtCity;
        private Label label5;
        private TextBox txtAddress;
        private TextBox txtPhone;
        private Label label4;
        private Button button6;
        private Label label6;
        private GroupBox groupBox2;
        private TextBox lblSubtotal;
        private Label label9;
        private Label label8;
        private Label label7;
        private Button btnNext;
        private Button button1;
        private TextBox lblTotal;
        private TextBox lblDeliveryFee;
        private DataGridView dgvOrder;
        private DataGridViewTextBoxColumn Item;
        private DataGridViewTextBoxColumn Price;
        private DataGridViewTextBoxColumn Qty;
        private DataGridViewTextBoxColumn Total;
        private Label lblTax;
        private TextBox lblTaxs;
        private Button button2;
    }
}
namespace belay
{
    partial class ReceiptForm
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
            button2 = new Button();
            btnPrint = new Button();
            txtStatus = new TextBox();
            txtPayment = new TextBox();
            txtAddress = new TextBox();
            txtPhone = new TextBox();
            txtCustomer = new TextBox();
            txtOrderId = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtReceipt = new RichTextBox();
            dgvReceipt = new DataGridView();
            colItem = new DataGridViewTextBoxColumn();
            colQty = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            button1 = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReceipt).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 29);
            label1.Name = "label1";
            label1.Size = new Size(214, 25);
            label1.TabIndex = 0;
            label1.Text = "ORDER DETAILS & RECEIPT";
            label1.Click += label1_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(btnPrint);
            groupBox1.Controls.Add(txtStatus);
            groupBox1.Controls.Add(txtPayment);
            groupBox1.Controls.Add(txtAddress);
            groupBox1.Controls.Add(txtPhone);
            groupBox1.Controls.Add(txtCustomer);
            groupBox1.Controls.Add(txtOrderId);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(36, 71);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(700, 761);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Order Details";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(224, 224, 224);
            button2.Location = new Point(6, 696);
            button2.Name = "button2";
            button2.Size = new Size(173, 59);
            button2.TabIndex = 6;
            button2.Text = "Logout";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.FromArgb(0, 192, 0);
            btnPrint.Location = new Point(332, 608);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(264, 59);
            btnPrint.TabIndex = 6;
            btnPrint.Text = "Print Receipt/Dowloade";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // txtStatus
            // 
            txtStatus.Location = new Point(284, 452);
            txtStatus.Multiline = true;
            txtStatus.Name = "txtStatus";
            txtStatus.Size = new Size(361, 52);
            txtStatus.TabIndex = 5;
            txtStatus.TextChanged += textBox1_TextChanged;
            // 
            // txtPayment
            // 
            txtPayment.Location = new Point(284, 361);
            txtPayment.Multiline = true;
            txtPayment.Name = "txtPayment";
            txtPayment.Size = new Size(361, 52);
            txtPayment.TabIndex = 5;
            txtPayment.TextChanged += textBox1_TextChanged;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(284, 271);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(361, 52);
            txtAddress.TabIndex = 5;
            txtAddress.TextChanged += textBox1_TextChanged;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(284, 198);
            txtPhone.Multiline = true;
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(361, 52);
            txtPhone.TabIndex = 5;
            txtPhone.TextChanged += textBox1_TextChanged;
            // 
            // txtCustomer
            // 
            txtCustomer.Location = new Point(284, 130);
            txtCustomer.Multiline = true;
            txtCustomer.Name = "txtCustomer";
            txtCustomer.Size = new Size(361, 52);
            txtCustomer.TabIndex = 5;
            txtCustomer.TextChanged += textBox1_TextChanged;
            // 
            // txtOrderId
            // 
            txtOrderId.Location = new Point(284, 57);
            txtOrderId.Multiline = true;
            txtOrderId.Name = "txtOrderId";
            txtOrderId.Size = new Size(361, 52);
            txtOrderId.TabIndex = 5;
            txtOrderId.TextChanged += textBox1_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 16F, FontStyle.Bold);
            label7.Location = new Point(6, 73);
            label7.Name = "label7";
            label7.Size = new Size(141, 36);
            label7.TabIndex = 4;
            label7.Text = "Order ID";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 16F, FontStyle.Bold);
            label6.Location = new Point(0, 468);
            label6.Name = "label6";
            label6.Size = new Size(101, 36);
            label6.TabIndex = 3;
            label6.Text = "Status";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 16F, FontStyle.Bold);
            label5.Location = new Point(0, 377);
            label5.Name = "label5";
            label5.Size = new Size(252, 36);
            label5.TabIndex = 3;
            label5.Text = "Payment Method";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 16F, FontStyle.Bold);
            label4.Location = new Point(0, 300);
            label4.Name = "label4";
            label4.Size = new Size(125, 36);
            label4.TabIndex = 3;
            label4.Text = "Address";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 16F, FontStyle.Bold);
            label3.Location = new Point(6, 214);
            label3.Name = "label3";
            label3.Size = new Size(101, 36);
            label3.TabIndex = 3;
            label3.Text = "Phone";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 16F, FontStyle.Bold);
            label2.Location = new Point(0, 146);
            label2.Name = "label2";
            label2.Size = new Size(237, 36);
            label2.TabIndex = 2;
            label2.Text = "Customer Name";
            // 
            // txtReceipt
            // 
            txtReceipt.Location = new Point(742, 364);
            txtReceipt.Name = "txtReceipt";
            txtReceipt.Size = new Size(457, 290);
            txtReceipt.TabIndex = 3;
            txtReceipt.Text = "";
            txtReceipt.TextChanged += txtReceipt_TextChanged;
            // 
            // dgvReceipt
            // 
            dgvReceipt.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReceipt.Columns.AddRange(new DataGridViewColumn[] { colItem, colQty, colPrice, colTotal });
            dgvReceipt.Location = new Point(751, 96);
            dgvReceipt.Name = "dgvReceipt";
            dgvReceipt.ReadOnly = true;
            dgvReceipt.RowHeadersWidth = 62;
            dgvReceipt.Size = new Size(668, 225);
            dgvReceipt.TabIndex = 4;
            dgvReceipt.CellContentClick += dgvReceipt_CellContentClick;
            // 
            // colItem
            // 
            colItem.HeaderText = "Item";
            colItem.MinimumWidth = 8;
            colItem.Name = "colItem";
            colItem.ReadOnly = true;
            colItem.Width = 150;
            // 
            // colQty
            // 
            colQty.HeaderText = "Qty";
            colQty.MinimumWidth = 8;
            colQty.Name = "colQty";
            colQty.ReadOnly = true;
            colQty.Width = 150;
            // 
            // colPrice
            // 
            colPrice.HeaderText = "Price";
            colPrice.MinimumWidth = 8;
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            colPrice.Width = 150;
            // 
            // colTotal
            // 
            colTotal.HeaderText = "Total";
            colTotal.MinimumWidth = 8;
            colTotal.Name = "colTotal";
            colTotal.ReadOnly = true;
            colTotal.Width = 150;
            // 
            // button1
            // 
            button1.Location = new Point(1163, 679);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 5;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // ReceiptForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1544, 844);
            Controls.Add(button1);
            Controls.Add(dgvReceipt);
            Controls.Add(txtReceipt);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "ReceiptForm";
            Text = "ReceiptForm";
            Load += ReceiptForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReceipt).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Label label3;
        private Label label2;
        private Label label6;
        private Label label5;
        private Label label4;
        private TextBox txtOrderId;
        private Label label7;
        private TextBox txtStatus;
        private TextBox txtPayment;
        private TextBox txtAddress;
        private TextBox txtPhone;
        private TextBox txtCustomer;
        private Button btnPrint;
        private RichTextBox txtReceipt;
        private Button button2;
        private DataGridView dgvReceipt;
        private DataGridViewTextBoxColumn colItem;
        private DataGridViewTextBoxColumn colQty;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colTotal;
        private Button button1;
    }
}
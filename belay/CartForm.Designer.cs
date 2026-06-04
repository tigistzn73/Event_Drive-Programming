namespace belay
{
    partial class CartForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up resources
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing &&
                (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panel1 = new Panel();
            label1 = new Label();
            panelSummary = new Panel();
            label2 = new Label();
            label3 = new Label();
            txtSubtotal = new TextBox();
            label6 = new Label();
            txtDelivery = new TextBox();
            label5 = new Label();
            txtTax = new TextBox();
            label4 = new Label();
            txtTotal = new TextBox();
            btnOrder = new Button();
            btnClearCart = new Button();
            dgvCart = new DataGridView();
            button1 = new Button();
            panel1.SuspendLayout();
            panelSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Orange;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1600, 70);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.Location = new Point(700, 10);
            label1.Name = "label1";
            label1.Size = new Size(90, 48);
            label1.TabIndex = 0;
            label1.Text = "Cart";
            // 
            // panelSummary
            // 
            panelSummary.Controls.Add(label2);
            panelSummary.Controls.Add(label3);
            panelSummary.Controls.Add(txtSubtotal);
            panelSummary.Controls.Add(label6);
            panelSummary.Controls.Add(txtDelivery);
            panelSummary.Controls.Add(label5);
            panelSummary.Controls.Add(txtTax);
            panelSummary.Controls.Add(label4);
            panelSummary.Controls.Add(txtTotal);
            panelSummary.Controls.Add(btnOrder);
            panelSummary.Controls.Add(btnClearCart);
            panelSummary.Location = new Point(1030, 100);
            panelSummary.Name = "panelSummary";
            panelSummary.Size = new Size(520, 650);
            panelSummary.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 16F, FontStyle.Bold);
            label2.Location = new Point(100, 40);
            label2.Name = "label2";
            label2.Size = new Size(222, 36);
            label2.TabIndex = 0;
            label2.Text = "Cart Summary";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 16F, FontStyle.Bold);
            label3.Location = new Point(30, 150);
            label3.Name = "label3";
            label3.Size = new Size(132, 36);
            label3.TabIndex = 1;
            label3.Text = "Subtotal";
            // 
            // txtSubtotal
            // 
            txtSubtotal.Location = new Point(280, 150);
            txtSubtotal.Name = "txtSubtotal";
            txtSubtotal.ReadOnly = true;
            txtSubtotal.Size = new Size(200, 31);
            txtSubtotal.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 16F, FontStyle.Bold);
            label6.Location = new Point(30, 220);
            label6.Name = "label6";
            label6.Size = new Size(129, 36);
            label6.TabIndex = 3;
            label6.Text = "Delivery";
            // 
            // txtDelivery
            // 
            txtDelivery.Location = new Point(280, 220);
            txtDelivery.Name = "txtDelivery";
            txtDelivery.ReadOnly = true;
            txtDelivery.Size = new Size(200, 31);
            txtDelivery.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 16F, FontStyle.Bold);
            label5.Location = new Point(30, 290);
            label5.Name = "label5";
            label5.Size = new Size(65, 36);
            label5.TabIndex = 5;
            label5.Text = "Tax";
            // 
            // txtTax
            // 
            txtTax.Location = new Point(280, 290);
            txtTax.Name = "txtTax";
            txtTax.ReadOnly = true;
            txtTax.Size = new Size(200, 31);
            txtTax.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 16F, FontStyle.Bold);
            label4.Location = new Point(30, 360);
            label4.Name = "label4";
            label4.Size = new Size(85, 36);
            label4.TabIndex = 7;
            label4.Text = "Total";
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(280, 360);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(200, 31);
            txtTotal.TabIndex = 8;
            // 
            // btnOrder
            // 
            btnOrder.BackColor = Color.RoyalBlue;
            btnOrder.ForeColor = Color.White;
            btnOrder.Location = new Point(30, 450);
            btnOrder.Name = "btnOrder";
            btnOrder.Size = new Size(450, 60);
            btnOrder.TabIndex = 9;
            btnOrder.Text = "Proceed To Order";
            btnOrder.UseVisualStyleBackColor = false;
            btnOrder.Click += btnOrder_Click_1;
            // 
            // btnClearCart
            // 
            btnClearCart.Location = new Point(30, 530);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Size = new Size(450, 60);
            btnClearCart.TabIndex = 10;
            btnClearCart.Text = "Clear Cart";
            btnClearCart.UseVisualStyleBackColor = true;
            btnClearCart.Click += btnClearCart_Click_1;
            // 
            // dgvCart
            // 
            dgvCart.ColumnHeadersHeight = 34;
            dgvCart.Location = new Point(20, 100);
            dgvCart.Name = "dgvCart";
            dgvCart.RowHeadersWidth = 62;
            dgvCart.Size = new Size(980, 650);
            dgvCart.TabIndex = 1;
            dgvCart.CellContentClick += dgvCart_CellContentClick;
            // 
            // button1
            // 
            button1.Location = new Point(1176, 793);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 3;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // CartForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1600, 850);
            Controls.Add(button1);
            Controls.Add(dgvCart);
            Controls.Add(panelSummary);
            Controls.Add(panel1);
            Name = "CartForm";
            Text = "CartForm";
            Load += CartForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelSummary.ResumeLayout(false);
            panelSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;

        private Label label1;

        private Panel panelSummary;

        private TextBox txtDelivery;

        private TextBox txtTax;

        private TextBox txtTotal;

        private TextBox txtSubtotal;

        private Label label6;

        private Label label5;

        private Label label4;

        private Label label3;

        private Label label2;

        private Button btnOrder;

        private Button btnClearCart;

        private DataGridView dgvCart;
        private Button button1;
    }
}
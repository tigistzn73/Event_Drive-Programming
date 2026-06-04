namespace belay
{
    partial class HistoryForm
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
            btnBack = new Button();
            btnReciept = new Button();
            dgvHistory = new DataGridView();
            OrderId = new DataGridViewTextBoxColumn();
            Date = new DataGridViewTextBoxColumn();
            Items = new DataGridViewTextBoxColumn();
            Total = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            Payment = new DataGridViewTextBoxColumn();
            Action = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(44, 36);
            label1.Name = "label1";
            label1.Size = new Size(146, 25);
            label1.TabIndex = 0;
            label1.Text = "ORDER HISTORY";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(0, 192, 192);
            btnBack.Location = new Point(63, 393);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(155, 50);
            btnBack.TabIndex = 2;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnReciept
            // 
            btnReciept.BackColor = Color.FromArgb(0, 192, 192);
            btnReciept.Location = new Point(284, 393);
            btnReciept.Name = "btnReciept";
            btnReciept.Size = new Size(153, 50);
            btnReciept.TabIndex = 2;
            btnReciept.Text = "Receipt";
            btnReciept.UseVisualStyleBackColor = false;
            btnReciept.Click += button2_Click;
            // 
            // dgvHistory
            // 
            dgvHistory.AllowUserToResizeRows = false;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.BackgroundColor = Color.White;
            dgvHistory.BorderStyle = BorderStyle.None;
            dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistory.Columns.AddRange(new DataGridViewColumn[] { OrderId, Date, Items, Total, Status, Payment, Action });
            dgvHistory.Location = new Point(12, 84);
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.RowHeadersWidth = 62;
            dgvHistory.Size = new Size(752, 225);
            dgvHistory.TabIndex = 3;
            dgvHistory.CellContentClick += dgvHistory_CellContentClick;
            // 
            // OrderId
            // 
            OrderId.HeaderText = "Order ID";
            OrderId.MinimumWidth = 8;
            OrderId.Name = "OrderId";
            OrderId.ReadOnly = true;
            // 
            // Date
            // 
            Date.HeaderText = "Date";
            Date.MinimumWidth = 8;
            Date.Name = "Date";
            Date.ReadOnly = true;
            // 
            // Items
            // 
            Items.HeaderText = "Items";
            Items.MinimumWidth = 8;
            Items.Name = "Items";
            Items.ReadOnly = true;
            // 
            // Total
            // 
            Total.HeaderText = "Total";
            Total.MinimumWidth = 8;
            Total.Name = "Total";
            Total.ReadOnly = true;
            // 
            // Status
            // 
            Status.HeaderText = "Status";
            Status.MinimumWidth = 8;
            Status.Name = "Status";
            Status.ReadOnly = true;
            // 
            // Payment
            // 
            Payment.HeaderText = "Payment";
            Payment.MinimumWidth = 8;
            Payment.Name = "Payment";
            Payment.ReadOnly = true;
            // 
            // Action
            // 
            Action.HeaderText = "View";
            Action.MinimumWidth = 8;
            Action.Name = "Action";
            Action.ReadOnly = true;
            // 
            // HistoryForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvHistory);
            Controls.Add(btnReciept);
            Controls.Add(btnBack);
            Controls.Add(label1);
            Name = "HistoryForm";
            Text = "HistoryForm";
            Load += HistoryForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnBack;
        private Button btnReciept;
        private DataGridView dgvHistory;
        private DataGridViewTextBoxColumn OrderId;
        private DataGridViewTextBoxColumn Date;
        private DataGridViewTextBoxColumn Items;
        private DataGridViewTextBoxColumn Total;
        private DataGridViewTextBoxColumn Status;
        private DataGridViewTextBoxColumn Payment;
        private DataGridViewTextBoxColumn Action;
    }
}
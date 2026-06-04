
namespace belay
{
    partial class KitchenManagementForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelHeader = new Panel();
            lblTitle = new Label();
            lblSubTitle = new Label();
            panelActive = new Panel();
            lblActiveTitle = new Label();
            lblActiveOrders = new Label();
            panelPreparing = new Panel();
            lblPreparingTitle = new Label();
            lblPreparingOrders = new Label();
            panelReady = new Panel();
            lblReadyTitle = new Label();
            lblReadyOrders = new Label();
            panelCompleted = new Panel();
            lblCompletedTitle = new Label();
            lblCompletedOrders = new Label();
            panelHeader.SuspendLayout();
            panelActive.SuspendLayout();
            panelPreparing.SuspendLayout();
            panelReady.SuspendLayout();
            panelCompleted.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.WhiteSmoke;
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Controls.Add(lblSubTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1400, 90);
            panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(470, 60);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Kitchen Management";
            // 
            // lblSubTitle
            // 
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("Segoe UI", 10F);
            lblSubTitle.ForeColor = Color.Gray;
            lblSubTitle.Location = new Point(25, 60);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(425, 28);
            lblSubTitle.TabIndex = 1;
            lblSubTitle.Text = "Monitor kitchen operations and manage orders";
            // 
            // panelActive
            // 
            panelActive.BackColor = Color.White;
            panelActive.BorderStyle = BorderStyle.FixedSingle;
            panelActive.Controls.Add(lblActiveTitle);
            panelActive.Controls.Add(lblActiveOrders);
            panelActive.Location = new Point(20, 110);
            panelActive.Name = "panelActive";
            panelActive.Size = new Size(250, 100);
            panelActive.TabIndex = 1;
            // 
            // lblActiveTitle
            // 
            lblActiveTitle.AutoSize = true;
            lblActiveTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblActiveTitle.Location = new Point(20, 10);
            lblActiveTitle.Name = "lblActiveTitle";
            lblActiveTitle.Size = new Size(169, 32);
            lblActiveTitle.TabIndex = 0;
            lblActiveTitle.Text = "Active Orders";
            // 
            // lblActiveOrders
            // 
            lblActiveOrders.AutoSize = true;
            lblActiveOrders.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblActiveOrders.ForeColor = Color.Red;
            lblActiveOrders.Location = new Point(20, 45);
            lblActiveOrders.Name = "lblActiveOrders";
            lblActiveOrders.Size = new Size(46, 54);
            lblActiveOrders.TabIndex = 1;
            lblActiveOrders.Text = "0";
            // 
            // panelPreparing
            // 
            panelPreparing.BackColor = Color.White;
            panelPreparing.BorderStyle = BorderStyle.FixedSingle;
            panelPreparing.Controls.Add(lblPreparingTitle);
            panelPreparing.Controls.Add(lblPreparingOrders);
            panelPreparing.Location = new Point(320, 110);
            panelPreparing.Name = "panelPreparing";
            panelPreparing.Size = new Size(250, 100);
            panelPreparing.TabIndex = 2;
            // 
            // lblPreparingTitle
            // 
            lblPreparingTitle.AutoSize = true;
            lblPreparingTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPreparingTitle.Location = new Point(20, 10);
            lblPreparingTitle.Name = "lblPreparingTitle";
            lblPreparingTitle.Size = new Size(127, 32);
            lblPreparingTitle.TabIndex = 0;
            lblPreparingTitle.Text = "Preparing";
            // 
            // lblPreparingOrders
            // 
            lblPreparingOrders.AutoSize = true;
            lblPreparingOrders.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblPreparingOrders.ForeColor = Color.DarkOrange;
            lblPreparingOrders.Location = new Point(20, 45);
            lblPreparingOrders.Name = "lblPreparingOrders";
            lblPreparingOrders.Size = new Size(46, 54);
            lblPreparingOrders.TabIndex = 1;
            lblPreparingOrders.Text = "0";
            // 
            // panelReady
            // 
            panelReady.BackColor = Color.White;
            panelReady.BorderStyle = BorderStyle.FixedSingle;
            panelReady.Controls.Add(lblReadyTitle);
            panelReady.Controls.Add(lblReadyOrders);
            panelReady.Location = new Point(620, 110);
            panelReady.Name = "panelReady";
            panelReady.Size = new Size(250, 100);
            panelReady.TabIndex = 3;
            // 
            // lblReadyTitle
            // 
            lblReadyTitle.AutoSize = true;
            lblReadyTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblReadyTitle.Location = new Point(20, 10);
            lblReadyTitle.Name = "lblReadyTitle";
            lblReadyTitle.Size = new Size(83, 32);
            lblReadyTitle.TabIndex = 0;
            lblReadyTitle.Text = "Ready";
            // 
            // lblReadyOrders
            // 
            lblReadyOrders.AutoSize = true;
            lblReadyOrders.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblReadyOrders.ForeColor = Color.Green;
            lblReadyOrders.Location = new Point(20, 45);
            lblReadyOrders.Name = "lblReadyOrders";
            lblReadyOrders.Size = new Size(46, 54);
            lblReadyOrders.TabIndex = 1;
            lblReadyOrders.Text = "0";
            // 
            // panelCompleted
            // 
            panelCompleted.BackColor = Color.White;
            panelCompleted.BorderStyle = BorderStyle.FixedSingle;
            panelCompleted.Controls.Add(lblCompletedTitle);
            panelCompleted.Controls.Add(lblCompletedOrders);
            panelCompleted.Location = new Point(920, 110);
            panelCompleted.Name = "panelCompleted";
            panelCompleted.Size = new Size(250, 100);
            panelCompleted.TabIndex = 4;
            // 
            // lblCompletedTitle
            // 
            lblCompletedTitle.AutoSize = true;
            lblCompletedTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCompletedTitle.Location = new Point(20, 10);
            lblCompletedTitle.Name = "lblCompletedTitle";
            lblCompletedTitle.Size = new Size(138, 32);
            lblCompletedTitle.TabIndex = 0;
            lblCompletedTitle.Text = "Completed";
            // 
            // lblCompletedOrders
            // 
            lblCompletedOrders.AutoSize = true;
            lblCompletedOrders.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblCompletedOrders.ForeColor = Color.Blue;
            lblCompletedOrders.Location = new Point(20, 45);
            lblCompletedOrders.Name = "lblCompletedOrders";
            lblCompletedOrders.Size = new Size(46, 54);
            lblCompletedOrders.TabIndex = 1;
            lblCompletedOrders.Text = "0";
            // 
            // KitchenManagementForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(1400, 850);
            Controls.Add(panelHeader);
            Controls.Add(panelActive);
            Controls.Add(panelPreparing);
            Controls.Add(panelReady);
            Controls.Add(panelCompleted);
            Font = new Font("Segoe UI", 9F);
            Name = "KitchenManagementForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kitchen Management";
            Load += KitchenManagementForm_Load_1;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelActive.ResumeLayout(false);
            panelActive.PerformLayout();
            panelPreparing.ResumeLayout(false);
            panelPreparing.PerformLayout();
            panelReady.ResumeLayout(false);
            panelReady.PerformLayout();
            panelCompleted.ResumeLayout(false);
            panelCompleted.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;

        private Label lblTitle;
        private Label lblSubTitle;

        private Panel panelActive;
        private Panel panelPreparing;
        private Panel panelReady;
        private Panel panelCompleted;

        private Label lblActiveTitle;
        private Label lblPreparingTitle;
        private Label lblReadyTitle;
        private Label lblCompletedTitle;

        private Label lblActiveOrders;
        private Label lblPreparingOrders;
        private Label lblReadyOrders;
        private Label lblCompletedOrders;
    }
}


namespace belay
{
    partial class AdminMenu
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
            panelTop = new Panel();
            label2 = new Label();
            label1 = new Label();
            panelMain = new Panel();
            panel1 = new Panel();
            txtSearch = new TextBox();
            btnAddNew = new Button();
            listViewMenu = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            panelRight = new Panel();
            btnBrowse = new Button();
            pictureBox1 = new PictureBox();
            chkAvailable = new CheckBox();
            btnDelete = new Button();
            btnSave = new Button();
            btnUpload = new Button();
            picItem = new PictureBox();
            txtCategorys = new TextBox();
            txtDescriptions = new TextBox();
            txtPrices = new TextBox();
            txtNames = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            txtName = new Label();
            label3 = new Label();
            panelLeft = new Panel();
            listBoxCategory = new ListBox();
            lblUnavailable = new Panel();
            label12 = new Label();
            lblUnavailables = new Label();
            lblAvailable = new Panel();
            label11 = new Label();
            lblAvailables = new Label();
            lblCategories = new Panel();
            label9 = new Label();
            lblCategoriess = new Label();
            lblTotalItems = new Panel();
            label8 = new Label();
            lblTotalItemss = new Label();
            label10 = new Label();
            panelTop.SuspendLayout();
            panelMain.SuspendLayout();
            panel1.SuspendLayout();
            panelRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picItem).BeginInit();
            panelLeft.SuspendLayout();
            lblUnavailable.SuspendLayout();
            lblAvailable.SuspendLayout();
            lblCategories.SuspendLayout();
            lblTotalItems.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.OldLace;
            panelTop.Controls.Add(label2);
            panelTop.Controls.Add(label1);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1328, 77);
            panelTop.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 41);
            label2.Name = "label2";
            label2.Size = new Size(513, 25);
            label2.TabIndex = 1;
            label2.Text = "managed your restaurant menu items,catagories and availablity";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(41, 0);
            label1.Name = "label1";
            label1.Size = new Size(246, 32);
            label1.TabIndex = 0;
            label1.Text = "Menu Management";
            // 
            // panelMain
            // 
            panelMain.BorderStyle = BorderStyle.FixedSingle;
            panelMain.Controls.Add(panel1);
            panelMain.Controls.Add(panelRight);
            panelMain.Controls.Add(panelLeft);
            panelMain.Controls.Add(lblUnavailable);
            panelMain.Controls.Add(lblAvailable);
            panelMain.Controls.Add(lblCategories);
            panelMain.Controls.Add(lblTotalItems);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 77);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1328, 840);
            panelMain.TabIndex = 1;
            panelMain.Paint += panelMain_Paint_1;
            // 
            // panel1
            // 
            panel1.Controls.Add(txtSearch);
            panel1.Controls.Add(btnAddNew);
            panel1.Controls.Add(listViewMenu);
            panel1.Location = new Point(259, 202);
            panel1.Name = "panel1";
            panel1.Size = new Size(763, 507);
            panel1.TabIndex = 6;
            panel1.Paint += panel1_Paint;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(358, 41);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "search menu item";
            txtSearch.Size = new Size(192, 31);
            txtSearch.TabIndex = 7;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnAddNew
            // 
            btnAddNew.Location = new Point(580, 41);
            btnAddNew.Name = "btnAddNew";
            btnAddNew.Size = new Size(151, 34);
            btnAddNew.TabIndex = 6;
            btnAddNew.Text = "add new item";
            btnAddNew.UseVisualStyleBackColor = true;
            btnAddNew.Click += btnAddNew_Click;
            // 
            // listViewMenu
            // 
            listViewMenu.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5, columnHeader6 });
            listViewMenu.FullRowSelect = true;
            listViewMenu.GridLines = true;
            listViewMenu.Location = new Point(0, 88);
            listViewMenu.Name = "listViewMenu";
            listViewMenu.Size = new Size(760, 416);
            listViewMenu.TabIndex = 4;
            listViewMenu.UseCompatibleStateImageBehavior = false;
            listViewMenu.View = View.Details;
            listViewMenu.SelectedIndexChanged += listViewMenu_SelectedIndexChanged;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Image";
            columnHeader1.Width = 200;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Item Name";
            columnHeader2.TextAlign = HorizontalAlignment.Center;
            columnHeader2.Width = 100;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Category";
            columnHeader3.TextAlign = HorizontalAlignment.Center;
            columnHeader3.Width = 100;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Price";
            columnHeader4.TextAlign = HorizontalAlignment.Center;
            columnHeader4.Width = 100;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Availability";
            columnHeader5.TextAlign = HorizontalAlignment.Center;
            columnHeader5.Width = 100;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "Actions";
            columnHeader6.TextAlign = HorizontalAlignment.Center;
            columnHeader6.Width = 150;
            // 
            // panelRight
            // 
            panelRight.BackColor = Color.White;
            panelRight.Controls.Add(btnBrowse);
            panelRight.Controls.Add(pictureBox1);
            panelRight.Controls.Add(chkAvailable);
            panelRight.Controls.Add(btnDelete);
            panelRight.Controls.Add(btnSave);
            panelRight.Controls.Add(btnUpload);
            panelRight.Controls.Add(picItem);
            panelRight.Controls.Add(txtCategorys);
            panelRight.Controls.Add(txtDescriptions);
            panelRight.Controls.Add(txtPrices);
            panelRight.Controls.Add(txtNames);
            panelRight.Controls.Add(label7);
            panelRight.Controls.Add(label6);
            panelRight.Controls.Add(label5);
            panelRight.Controls.Add(label4);
            panelRight.Controls.Add(txtName);
            panelRight.Controls.Add(label3);
            panelRight.Dock = DockStyle.Right;
            panelRight.Location = new Point(1026, 0);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(300, 838);
            panelRight.TabIndex = 5;
            panelRight.Paint += panelRight_Paint;
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(48, 793);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(186, 34);
            btnBrowse.TabIndex = 7;
            btnBrowse.Text = "Browse Image";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(43, 699);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(150, 75);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // chkAvailable
            // 
            chkAvailable.AutoSize = true;
            chkAvailable.Location = new Point(15, 624);
            chkAvailable.Name = "chkAvailable";
            chkAvailable.Size = new Size(109, 29);
            chkAvailable.TabIndex = 9;
            chkAvailable.Text = "Available";
            chkAvailable.UseVisualStyleBackColor = true;
            chkAvailable.CheckedChanged += chkAvailable_CheckedChanged;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(143, 659);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(92, 34);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Blue;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(16, 659);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(92, 34);
            btnSave.TabIndex = 8;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnUpload
            // 
            btnUpload.Location = new Point(43, 559);
            btnUpload.Name = "btnUpload";
            btnUpload.Size = new Size(191, 34);
            btnUpload.TabIndex = 8;
            btnUpload.Text = "Upload Image";
            btnUpload.UseVisualStyleBackColor = true;
            btnUpload.Click += btnUpload_Click;
            // 
            // picItem
            // 
            picItem.Location = new Point(11, 543);
            picItem.Name = "picItem";
            picItem.Size = new Size(277, 75);
            picItem.TabIndex = 7;
            picItem.TabStop = false;
            // 
            // txtCategorys
            // 
            txtCategorys.Location = new Point(9, 202);
            txtCategorys.Multiline = true;
            txtCategorys.Name = "txtCategorys";
            txtCategorys.Size = new Size(288, 46);
            txtCategorys.TabIndex = 6;
            txtCategorys.TextChanged += txtCategorys_TextChanged;
            // 
            // txtDescriptions
            // 
            txtDescriptions.Location = new Point(9, 415);
            txtDescriptions.Multiline = true;
            txtDescriptions.Name = "txtDescriptions";
            txtDescriptions.Size = new Size(288, 46);
            txtDescriptions.TabIndex = 6;
            txtDescriptions.TextChanged += txtDescriptions_TextChanged;
            // 
            // txtPrices
            // 
            txtPrices.Location = new Point(9, 305);
            txtPrices.Multiline = true;
            txtPrices.Name = "txtPrices";
            txtPrices.Size = new Size(288, 46);
            txtPrices.TabIndex = 6;
            txtPrices.TextChanged += txtPrices_TextChanged;
            // 
            // txtNames
            // 
            txtNames.Location = new Point(9, 105);
            txtNames.Multiline = true;
            txtNames.Name = "txtNames";
            txtNames.Size = new Size(288, 46);
            txtNames.TabIndex = 6;
            txtNames.TextChanged += txtNames_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(3, 503);
            label7.Name = "label7";
            label7.Size = new Size(70, 28);
            label7.TabIndex = 1;
            label7.Text = "Image";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(3, 384);
            label6.Name = "label6";
            label6.Size = new Size(121, 28);
            label6.TabIndex = 1;
            label6.Text = "Description";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(3, 274);
            label5.Name = "label5";
            label5.Size = new Size(59, 28);
            label5.TabIndex = 1;
            label5.Text = "Price";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(9, 171);
            label4.Name = "label4";
            label4.Size = new Size(98, 28);
            label4.TabIndex = 1;
            label4.Text = "Category";
            // 
            // txtName
            // 
            txtName.AutoSize = true;
            txtName.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtName.Location = new Point(3, 74);
            txtName.Name = "txtName";
            txtName.Size = new Size(117, 28);
            txtName.TabIndex = 1;
            txtName.Text = "Item Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(11, 19);
            label3.Name = "label3";
            label3.Size = new Size(277, 32);
            label3.TabIndex = 0;
            label3.Text = "Add / Edit Menu Item";
            label3.Click += label3_Click;
            // 
            // panelLeft
            // 
            panelLeft.Controls.Add(listBoxCategory);
            panelLeft.Location = new Point(24, 127);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(229, 315);
            panelLeft.TabIndex = 3;
            panelLeft.Paint += panelLeft_Paint;
            // 
            // listBoxCategory
            // 
            listBoxCategory.FormattingEnabled = true;
            listBoxCategory.Items.AddRange(new object[] { "All Categories", "", "Breakfast", "", "Lunch", "", "Dinner", "", "Drinks", "", "Snacks" });
            listBoxCategory.Location = new Point(3, 6);
            listBoxCategory.Name = "listBoxCategory";
            listBoxCategory.Size = new Size(220, 279);
            listBoxCategory.TabIndex = 0;
            listBoxCategory.SelectedIndexChanged += listBoxCategory_SelectedIndexChanged;
            // 
            // lblUnavailable
            // 
            lblUnavailable.Controls.Add(label12);
            lblUnavailable.Controls.Add(label10);
            lblUnavailable.Controls.Add(lblUnavailables);
            lblUnavailable.Location = new Point(723, 19);
            lblUnavailable.Name = "lblUnavailable";
            lblUnavailable.Size = new Size(208, 83);
            lblUnavailable.TabIndex = 2;
            lblUnavailable.Paint += lblUnavailable_Paint;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(3, 47);
            label12.Name = "label12";
            label12.Size = new Size(0, 25);
            label12.TabIndex = 1;
            // 
            // lblUnavailables
            // 
            lblUnavailables.AutoSize = true;
            lblUnavailables.Location = new Point(25, 7);
            lblUnavailables.Name = "lblUnavailables";
            lblUnavailables.Size = new Size(150, 25);
            lblUnavailables.TabIndex = 1;
            lblUnavailables.Text = "Unavailable items";
            // 
            // lblAvailable
            // 
            lblAvailable.Controls.Add(label11);
            lblAvailable.Controls.Add(lblAvailables);
            lblAvailable.Location = new Point(494, 19);
            lblAvailable.Name = "lblAvailable";
            lblAvailable.Size = new Size(208, 83);
            lblAvailable.TabIndex = 1;
            lblAvailable.Paint += lblAvailable_Paint;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(3, 7);
            label11.Name = "label11";
            label11.Size = new Size(131, 25);
            label11.TabIndex = 1;
            label11.Text = "Available items";
            // 
            // lblAvailables
            // 
            lblAvailables.AutoSize = true;
            lblAvailables.Location = new Point(57, 47);
            lblAvailables.Name = "lblAvailables";
            lblAvailables.Size = new Size(22, 25);
            lblAvailables.TabIndex = 1;
            lblAvailables.Text = "0";
            lblAvailables.Click += lblAvailables_Click;
            // 
            // lblCategories
            // 
            lblCategories.Controls.Add(label9);
            lblCategories.Controls.Add(lblCategoriess);
            lblCategories.Location = new Point(262, 19);
            lblCategories.Name = "lblCategories";
            lblCategories.Size = new Size(208, 83);
            lblCategories.TabIndex = 1;
            lblCategories.Paint += lblCategories_Paint;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(59, 6);
            label9.Name = "label9";
            label9.Size = new Size(96, 25);
            label9.TabIndex = 1;
            label9.Text = "Catagories";
            // 
            // lblCategoriess
            // 
            lblCategoriess.AutoSize = true;
            lblCategoriess.Location = new Point(83, 38);
            lblCategoriess.Name = "lblCategoriess";
            lblCategoriess.Size = new Size(22, 25);
            lblCategoriess.TabIndex = 1;
            lblCategoriess.Text = "0";
            lblCategoriess.Click += lblCategoriess_Click;
            // 
            // lblTotalItems
            // 
            lblTotalItems.Controls.Add(label8);
            lblTotalItems.Controls.Add(lblTotalItemss);
            lblTotalItems.Location = new Point(24, 19);
            lblTotalItems.Name = "lblTotalItems";
            lblTotalItems.Size = new Size(208, 83);
            lblTotalItems.TabIndex = 0;
            lblTotalItems.Paint += lblTotalItems_Paint;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(79, 7);
            label8.Name = "label8";
            label8.Size = new Size(97, 25);
            label8.TabIndex = 1;
            label8.Text = "Total items";
            // 
            // lblTotalItemss
            // 
            lblTotalItemss.AutoSize = true;
            lblTotalItemss.Location = new Point(79, 47);
            lblTotalItemss.Name = "lblTotalItemss";
            lblTotalItemss.Size = new Size(22, 25);
            lblTotalItemss.TabIndex = 0;
            lblTotalItemss.Text = "0";
            lblTotalItemss.Click += lblTotalItemss_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(25, 47);
            label10.Name = "label10";
            label10.Size = new Size(22, 25);
            label10.TabIndex = 1;
            label10.Text = "0";
            // 
            // AdminMenu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1328, 917);
            Controls.Add(panelMain);
            Controls.Add(panelTop);
            Name = "AdminMenu";
            Text = "AdminMenu";
            Load += AdminMenu_Load_1;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelMain.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)picItem).EndInit();
            panelLeft.ResumeLayout(false);
            lblUnavailable.ResumeLayout(false);
            lblUnavailable.PerformLayout();
            lblAvailable.ResumeLayout(false);
            lblAvailable.PerformLayout();
            lblCategories.ResumeLayout(false);
            lblCategories.PerformLayout();
            lblTotalItems.ResumeLayout(false);
            lblTotalItems.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Label label2;
        private Label label1;
        private Panel panelMain;
        private Panel lblAvailable;
        private Panel lblCategories;
        private Panel lblTotalItems;
        private Panel lblUnavailable;
        private Panel panelLeft;
        private ListBox listBoxCategory;
        private ListView listViewMenu;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private Panel panelRight;
        private Label label4;
        private Label txtName;
        private Label label3;
        private TextBox txtPrices;
        private TextBox txtNames;
        private TextBox txtCategorys;
        private Label label5;
        private TextBox txtDescriptions;
        private Label label6;
        private CheckBox chkAvailable;
        private Button btnDelete;
        private Button btnSave;
        private Button btnUpload;
        private PictureBox picItem;
        private Label label7;
        private Panel panel1;
        private Label lblUnavailables;
        private Label lblAvailables;
        private Label lblCategoriess;
        private TextBox txtSearch;
        private Button btnAddNew;
        private Label lblTotalItemss;
        private Button btnBrowse;
        private PictureBox pictureBox1;
        private Label label12;
        private Label label11;
        private Label label9;
        private Label label8;
        private Label label10;
    }
}
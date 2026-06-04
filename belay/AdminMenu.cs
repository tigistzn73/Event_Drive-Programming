using MyApp.API.DTOs;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace belay
{
    public partial class AdminMenu : Form
    {
        // =====================================
        // API
        // =====================================
        private readonly ApiClient api =
            new ApiClient();

        // =====================================
        // IMAGE PATH
        // =====================================
        private string imagePath = "";

        // =====================================
        // IMAGE FILE NAME
        // =====================================
        private string imageName = "";

        // =====================================
        // SELECTED ID
        // =====================================
        private int selectedId = 0;

        public AdminMenu()
        {
            InitializeComponent();
        }

        // =====================================
        // FORM LOAD
        // =====================================
        private async void AdminMenu_Load(
            object sender,
            EventArgs e)
        {
            SetupListView();

            await LoadMenuItems();
        }

        // =====================================
        // SETUP LISTVIEW
        // =====================================
        private void SetupListView()
        {
            listViewMenu.View =
                View.Details;

            listViewMenu.FullRowSelect =
                true;

            listViewMenu.GridLines =
                true;

            listViewMenu.HideSelection =
                false;

            listViewMenu.Columns.Clear();

            listViewMenu.Columns.Add(
                "ID", 60);

            listViewMenu.Columns.Add(
                "Item Name", 180);

            listViewMenu.Columns.Add(
                "Category", 120);

            listViewMenu.Columns.Add(
                "Price", 100);

            listViewMenu.Columns.Add(
                "Description", 200);

            listViewMenu.Columns.Add(
                "Image", 150);

            listViewMenu.Columns.Add(
                "Available", 100);
        }

        // =====================================
        // LOAD MENU
        // =====================================
        private async Task LoadMenuItems()
        {
            try
            {
                listViewMenu.Items.Clear();

                var menu =
                    await api.GetMenuAsync();

                if (menu == null)
                    return;

                foreach (var item in menu)
                {
                    ListViewItem row =
                        new ListViewItem(
                            item.Id.ToString());

                    row.SubItems.Add(
                        item.Name);

                    row.SubItems.Add(
                        item.CategoryName);

                    row.SubItems.Add(
                        item.Price.ToString());

                    row.SubItems.Add(
                        item.Description);

                    row.SubItems.Add(
                        item.ImageUrl);

                    row.SubItems.Add(
                        item.IsAvailable.ToString());

                    listViewMenu.Items.Add(row);
                }

                // TOTALS
                lblTotalItemss.Text =
                    menu.Count.ToString();

                lblAvailables.Text =
                    menu.Count(x =>
                        x.IsAvailable)
                    .ToString();

                lblUnavailable.Text =
                    menu.Count(x =>
                        !x.IsAvailable)
                    .ToString();

                lblCategoriess.Text =
                    menu.Select(x =>
                        x.CategoryName)
                    .Distinct()
                    .Count()
                    .ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // =====================================
        // UPLOAD IMAGE
        // =====================================
        private void btnUpload_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                OpenFileDialog op =
                    new OpenFileDialog();

                op.Filter =
                    "Image Files|*.jpg;*.png;*.jpeg";

                if (op.ShowDialog() ==
                    DialogResult.OK)
                {
                    // FULL PATH
                    imagePath =
                        op.FileName;

                    // FILE NAME ONLY
                    imageName =
                        Path.GetFileName(
                            op.FileName);

                    // SHOW IMAGE
                    pictureBox1.Image =
                        Image.FromFile(
                            imagePath);

                    pictureBox1.SizeMode =
                        PictureBoxSizeMode.StretchImage;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // =====================================
        // =====================================
        // SAVE BUTTON
        // =====================================
        // SAVE BUTTON
        // =====================================
        private async void btnSave_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                // =================================
                // VALIDATION
                // =================================
                if (string.IsNullOrEmpty(
                    txtNames.Text))
                {
                    MessageBox.Show(
                        "Enter Item Name");

                    return;
                }

                if (string.IsNullOrEmpty(
                    txtPrices.Text))
                {
                    MessageBox.Show(
                        "Enter Price");

                    return;
                }

                if (string.IsNullOrEmpty(
                    imagePath))
                {
                    MessageBox.Show(
                        "Select Image");

                    return;
                }

                // =================================
                // FILE NAME
                // =================================
                string fileName =
                    Path.GetFileName(
                        imagePath);

                // =================================
                // IMAGE FOLDER
                // =================================
                string destinationFolder =
                    @"C:\Users\tigist\source\repos\MyApp.API\wwwroot\images\";

                // =================================
                // CREATE FOLDER
                // =================================
                if (!Directory.Exists(
                    destinationFolder))
                {
                    Directory.CreateDirectory(
                        destinationFolder);
                }

                // =================================
                // FINAL PATH
                // =================================
                string fullPath =
                    Path.Combine(
                        destinationFolder,
                        fileName);

                // =================================
                // COPY IMAGE
                // =================================
                File.Copy(
                    imagePath,
                    fullPath,
                    true);

                // =================================
                // IMAGE URL
                // =================================
                string imageUrl =
                    "/images/" + fileName;

                // =================================
                // DTO
                // =================================
                CreateMenuItemDto dto =
                    new CreateMenuItemDto
                    {
                        Name =
                            txtNames.Text,

                        Description =
                            txtDescriptions.Text,

                        Price =
                            Convert.ToDecimal(
                                txtPrices.Text),

                        CategoryId =
                            Convert.ToInt32(
                                txtCategorys.Text),

                        ImageUrl =
                            imageUrl,

                        IsAvailable =
                            chkAvailable.Checked
                    };

                // =================================
                // SAVE TO API
                // =================================
                var result =
                    await api.CreateMenuAsync(
                        dto);

                // =================================
                // RESULT
                // =================================
                if (result != null)
                {
                    MessageBox.Show(
                        "Menu Saved Successfully");

                    await LoadMenuItems();

                    ClearFields();
                }
                else
                {
                    MessageBox.Show(
                        "Save Failed");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }
        // =====================================
        // DELETE
        // =====================================
        private async void btnDelete_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                if (selectedId == 0)
                {
                    MessageBox.Show(
                        "Select Item");

                    return;
                }

                bool result =
                    await api.DeleteMenuAsync(
                        selectedId);

                if (result)
                {
                    MessageBox.Show(
                        "Deleted");

                    await LoadMenuItems();

                    ClearFields();
                }
                else
                {
                    MessageBox.Show(
                        "Delete Failed");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // =====================================
        // SELECT ITEM
        // =====================================
        private void listViewMenu_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            try
            {
                if (listViewMenu.SelectedItems
                    .Count == 0)
                    return;

                var row =
                    listViewMenu
                    .SelectedItems[0];

                selectedId =
                    Convert.ToInt32(
                        row.SubItems[0]
                        .Text);

                txtNames.Text =
                    row.SubItems[1].Text;

                txtCategorys.Text =
                    row.SubItems[2].Text;

                txtPrices.Text =
                    row.SubItems[3].Text;

                txtDescriptions.Text =
                    row.SubItems[4].Text;

                chkAvailable.Checked =
                    row.SubItems[6].Text
                    == "True";

                // =========================
                // LOAD IMAGE
                // =========================
                string imageUrl =
                    row.SubItems[5].Text;

                pictureBox1.ImageLocation =
                    "https://localhost:7185" +
                    imageUrl;
            }
            catch
            {

            }
        }

        // =====================================
        // SEARCH
        // =====================================
        private async void txtSearch_TextChanged(
            object sender,
            EventArgs e)
        {
            await LoadMenuItems();

            string search =
                txtSearch.Text
                .ToLower();

            foreach (ListViewItem item
                in listViewMenu.Items)
            {
                if (!item.SubItems[1]
                    .Text
                    .ToLower()
                    .Contains(search))
                {
                    item.Remove();
                }
            }
        }

        // =====================================
        // ADD NEW
        // =====================================
        private void btnAddNew_Click(
            object sender,
            EventArgs e)
        {
            ClearFields();
        }

        // =====================================
        // CLEAR
        // =====================================
        private void ClearFields()
        {
            txtNames.Clear();

            txtCategorys.Clear();

            txtPrices.Clear();

            txtDescriptions.Clear();

            chkAvailable.Checked =
                false;

            pictureBox1.Image = null;

            imagePath = "";

            imageName = "";

            selectedId = 0;
        }

        // =====================================
        // EMPTY EVENTS
        // =====================================
        private void label5_Click(
            object sender,
            EventArgs e)
        {

        }

        private void panelMain_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void lblTotalItems_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void lblTotalItemss_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblCategories_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void lblCategoriess_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblAvailable_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void lblAvailables_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblUnavailable_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panelRight_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void txtNames_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void txtCategorys_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void txtPrices_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void txtDescriptions_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void chkAvailable_CheckedChanged(
            object sender,
            EventArgs e)
        {

        }

        private void panel1_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void listBoxCategory_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {

        }

        private void panelLeft_Paint(
            object sender,
            PaintEventArgs e)
        {

        }

        private void panelMain_Paint_1(
            object sender,
            PaintEventArgs e)
        {

        }

        private void AdminMenu_Load_1(
            object sender,
            EventArgs e)
        {

        }

        private void label3_Click(
            object sender,
            EventArgs e)
        {

        }

        // =====================================
        // BROWSE IMAGE
        // =====================================
        private void btnBrowse_Click(
            object sender,
            EventArgs e)
        {
            OpenFileDialog open =
                new OpenFileDialog();

            open.Filter =
                "Image Files|*.jpg;*.jpeg;*.png";

            if (open.ShowDialog() ==
                DialogResult.OK)
            {
                imagePath =
                    open.FileName;

                imageName =
                    Path.GetFileName(
                        open.FileName);

                pictureBox1.ImageLocation =
                    imagePath;

                pictureBox1.SizeMode =
                    PictureBoxSizeMode.StretchImage;
            }
        }

        private void pictureBox1_Click(
            object sender,
            EventArgs e)
        {

        }
    }
}
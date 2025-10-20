using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace POS
{
    public partial class ProductsFrm : Form
    {
        // Database connection
        MySqlConnection conn = new MySqlConnection(
            @"server=localhost;port=3306;user id=root;password=;database=dbpos"
        );

        private BindingSource bsource = new BindingSource();
        private MySqlCommand cmd = new MySqlCommand();
        private int selectedCategoryID = 0; // Store selected category ID
        private bool imageChanged = false;  // track image updates

        public ProductsFrm()
        {
            InitializeComponent();
            getProducts();
            PopulateComboBox();
        }

        private void ProductsFrm_Load(object sender, EventArgs e)
        {
            cmd.Connection = conn;
            btnBrowseImage.Enabled = false;
            txtCategory.Enabled = false;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
            btnUpdate.Enabled = false;
            btnClear.Enabled = false;

            StyleDataGridView();
            SetupGridColumns();
            picProduct.Image = Properties.Resources.defaultImage;
        }
        

        // ✅ Centralized style application
        private void ApplyGridStyle()
        {
            foreach (DataGridViewColumn col in DGVProducts.Columns)
            {
                if (col is DataGridViewImageColumn imgCol)
                {
                    imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                else
                {
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }

            foreach (DataGridViewRow row in DGVProducts.Rows)
            {
                row.Height = 70;
                row.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            DGVProducts.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;



            
        }

        // Populate Category ComboBox
        private void PopulateComboBox()
        {
            try
            {
                conn.Open();
                string query = "SELECT product_desc FROM dbpos.tbl_category";
                using (MySqlCommand command = new MySqlCommand(query, conn))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    txtCategory.Items.Clear();
                    while (reader.Read())
                    {
                        txtCategory.Items.Add(reader["product_desc"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally { conn.Close(); }
        }




        // Load products into DataGridView
        private void getProducts()
        {
            try
            {
                MySqlCommand cmd = new MySqlCommand(
                    "SELECT p.*, c.product_desc FROM dbpos.tbl_products AS p " +
                    "INNER JOIN dbpos.tbl_category AS c ON p.prod_category = c.cat_id", conn
                );

                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable dtset = new DataTable();
                adapter.Fill(dtset);

                DGVProducts.Rows.Clear();

                if (!DGVProducts.Columns.Contains("prod_image_display"))
                {
                    DataGridViewImageColumn imgCol = new DataGridViewImageColumn();
                    imgCol.HeaderText = "Product Image";
                    imgCol.Name = "prod_image_display";
                    imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                    DGVProducts.Columns.Add(imgCol);
                }

                foreach (DataRow row in dtset.Rows)
                {
                    int rowIndex = DGVProducts.Rows.Add();
                    DataGridViewRow dgvRow = DGVProducts.Rows[rowIndex];

                    dgvRow.Cells["prod_id"].Value = row["prod_id"];
                    dgvRow.Cells["prod_code"].Value = row["prod_code"];
                    dgvRow.Cells["prod_desc"].Value = row["prod_desc"];
                    dgvRow.Cells["product_desc"].Value = row["product_desc"];
                    dgvRow.Cells["prod_unit_price"].Value = row["prod_unit_price"];
                    dgvRow.Cells["prod_reorder_level"].Value = row["prod_reorder_level"];

                    if (row["product_image"] != DBNull.Value)
                    {
                        byte[] imgData = (byte[])row["product_image"];
                        using (MemoryStream ms = new MemoryStream(imgData))
                        {
                            dgvRow.Cells["prod_image_display"].Value = Image.FromStream(ms);
                        }
                    }

                    dgvRow.Height = 70;
                }

                // 🔥 Always restyle after reload
                ApplyGridStyle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        private byte[] ImageToByteArray(PictureBox pb)
        {
            if (pb.Image != null)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    using (Bitmap bmp = new Bitmap(pb.Image))
                    {
                        bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                    }
                    return ms.ToArray();
                }
            }
            return null;
        }


        // Enable/disable textboxes
        void disableTextBox()
        {
            txtReorderLevel.Enabled = false;
            txtCategory.Enabled = false;
            txtPrice.Enabled = false;
            txtProductCode.Enabled = false;
            txtDescription.Enabled = false;
            btnBrowseImage.Enabled = false;
        }

        void enableTextBox()
        {
            txtProductCode.Enabled = true;
            txtDescription.Enabled = true;
            txtCategory.Enabled = true;
            txtPrice.Enabled = true;
            txtReorderLevel.Enabled = true;
            btnBrowseImage.Enabled = true;
        }

        void clearTextBox()
        {
            txtID.Text = "";
            txtProductCode.Text = "";
            txtDescription.Text = "";
            txtCategory.SelectedIndex = -1;
            txtCategory.Text = "";
            txtPrice.Text = "";
            txtReorderLevel.Text = "";
            
            selectedCategoryID = 0;
        }

        // DataGridView row click
        private void DGVProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            

            if (e.RowIndex < 0) return;

            DataGridViewRow row = DGVProducts.Rows[e.RowIndex];

            txtID.Text = row.Cells["prod_id"].Value.ToString();
            txtProductCode.Text = row.Cells["prod_code"].Value.ToString();
            txtDescription.Text = row.Cells["prod_desc"].Value.ToString();
            txtCategory.Text = row.Cells["product_desc"].Value.ToString();
            txtPrice.Text = row.Cells["prod_unit_price"].Value.ToString();
            txtReorderLevel.Text = row.Cells["prod_reorder_level"].Value.ToString();

            if (row.Cells["prod_image_display"].Value != null)
                picProduct.Image = (Image)row.Cells["prod_image_display"].Value;
            else
                picProduct.Image = null;





            selectedCategoryID = GetCategoryID(txtCategory.Text);

            disableTextBox();
            btnAdd.Visible = true;
            btnAdd.Enabled = true;
            btnEdit.Visible = true;
            btnEdit.Enabled = true;
            btnDelete.Enabled = true;
            btnSave.Visible = false;
            btnSave.Enabled = false;
            btnUpdate.Visible = false;
            btnUpdate.Enabled = false;
            btnClear.Enabled = true;
        }



        // === DataGridView Styling ===
        private void StyleDataGridView()
        {
            // === Basic Behavior ===
            DGVProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGVProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DGVProducts.MultiSelect = false;
            DGVProducts.RowTemplate.Height = 70;
            DGVProducts.BorderStyle = BorderStyle.None;
            DGVProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            DGVProducts.EnableHeadersVisualStyles = false;
            DGVProducts.GridColor = Color.FromArgb(230, 230, 230);

            // === Column Header Styling ===
            DGVProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 152, 219); // blue header
            DGVProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            DGVProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            DGVProducts.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DGVProducts.ColumnHeadersHeight = 40;

            // === Row Styling ===
            DGVProducts.DefaultCellStyle.BackColor = Color.White;
            DGVProducts.DefaultCellStyle.ForeColor = Color.FromArgb(44, 62, 80);
            DGVProducts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(173, 216, 230); // light blue
            DGVProducts.DefaultCellStyle.SelectionForeColor = Color.Black;
            DGVProducts.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            DGVProducts.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // === Alternating Row Color ===
            DGVProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);

            // === Row Header (hide it) ===
            DGVProducts.RowHeadersVisible = false;

            // === Image Column Handling (if any) ===
            foreach (DataGridViewColumn col in DGVProducts.Columns)
            {
                if (col is DataGridViewImageColumn imgCol)
                {
                    imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                }
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }


        private void SetupGridColumns()
        {
            if (DGVProducts.Columns.Count == 0) return;

            if (DGVProducts.Columns.Contains("prod_id"))
                DGVProducts.Columns["prod_id"].Visible = false;

            if (DGVProducts.Columns.Contains("prod_code"))
                DGVProducts.Columns["prod_code"].HeaderText = "PCode";

            if (DGVProducts.Columns.Contains("prod_desc"))
                DGVProducts.Columns["prod_desc"].HeaderText = "Description";

            if (DGVProducts.Columns.Contains("product_desc"))
                DGVProducts.Columns["product_desc"].HeaderText = "Category";

            if (DGVProducts.Columns.Contains("prod_unit_price"))
                DGVProducts.Columns["prod_unit_price"].HeaderText = "Unit Price";

            if (DGVProducts.Columns.Contains("prod_reorder_level"))
                DGVProducts.Columns["prod_reorder_level"].HeaderText = "Reorder Level";

            if (DGVProducts.Columns.Contains("prod_image_display"))
                DGVProducts.Columns["prod_image_display"].HeaderText = "Image";
        }

        private void DGVProducts_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in DGVProducts.Rows)
            {
                row.Height = 70;
            }

            // Fix image layout if you have image column
            if (DGVProducts.Columns.Contains("prod_image_display"))
            {
                DataGridViewImageColumn imgCol = (DataGridViewImageColumn)DGVProducts.Columns["prod_image_display"];
                imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
            }

            MessageBox.Show("Row styling applied");

        }







        // Get category ID by name
        private int GetCategoryID(string categoryName)
        {
            if (string.IsNullOrEmpty(categoryName)) return 0;

            int catId = 0;
            try
            {
                conn.Open();
                string query = "SELECT cat_id FROM dbpos.tbl_category WHERE product_desc = @desc";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@desc", categoryName);
                    object result = cmd.ExecuteScalar();
                    if (result != null && int.TryParse(result.ToString(), out int id))
                        catId = id;
                }
            }
            catch
            {
                // optional logging
            }
            finally
            {
                conn.Close();
            }
            return catId;
        }

        // ComboBox selection
        private void txtCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedCategoryID = GetCategoryID(txtCategory.SelectedItem?.ToString());
        }

        

        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                using (Bitmap temp = new Bitmap(ofd.FileName))
                {
                    picProduct.Image = new Bitmap(temp); // create a fresh copy
                }
                imageChanged = true; // mark image as changed
            }
        }

        // Add button
        private void btnAdd_Click(object sender, EventArgs e)
        {
            clearTextBox();
            enableTextBox();

            btnAdd.Visible = false;
            btnAdd.Enabled = false;
            btnEdit.Visible = true;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
            btnSave.Visible = true;
            btnSave.Enabled = true;
            btnUpdate.Visible = false;
            btnUpdate.Enabled = false;
            btnClear.Enabled = true;
        }

        // Edit button
        private void btnEdit_Click(object sender, EventArgs e)
        {
            enableTextBox();

            btnEdit.Visible = false;
            btnEdit.Enabled = false;
            btnAdd.Visible = true;
            btnAdd.Enabled = false;
            btnDelete.Enabled = false;
            btnSave.Visible = false;
            btnSave.Enabled = false;
            btnUpdate.Visible = true;
            btnUpdate.Enabled = true;
            btnClear.Enabled = true;
        }

        // Clear button
        private void btnClear_Click(object sender, EventArgs e)
        {
            clearTextBox();
            disableTextBox();
            btnAdd.Visible = true;
            btnAdd.Enabled = true;
            btnEdit.Visible = true;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
            btnSave.Visible = false;
            btnSave.Enabled = false;
            btnUpdate.Visible = false;
            btnUpdate.Enabled = false;
            btnClear.Enabled = false;
            picProduct.Image = Properties.Resources.defaultImage;
            ResetButtonsAfterAction();

        }

        // Save button
        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(txtProductCode.Text))
            {
                MessageBox.Show("Product Code is required.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("Product Description is required.");
                return;
            }

            selectedCategoryID = GetCategoryID(txtCategory.Text);
            if (selectedCategoryID == 0)
            {
                MessageBox.Show("Please select a valid category.");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price))
            {
                MessageBox.Show("Please enter a valid price.");
                return;
            }

            if (!int.TryParse(txtReorderLevel.Text.Trim(), out int reorderLevel))
            {
                MessageBox.Show("Please enter a valid reorder level.");
                return;
            }

            if (picProduct.Image == null || IsSameImage(picProduct.Image, Properties.Resources.defaultImage))
            {
                MessageBox.Show("Please upload a product image.");
                return;
            }

            // ✅ Check for duplicate Product Code OR Description before saving
            if (ProductExists(txtProductCode.Text.Trim(), txtDescription.Text.Trim()))
            {
                MessageBox.Show("A product with the same code or description already exists.",
                                "Duplicate Product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conn.Open();
                string query = @"INSERT INTO dbpos.tbl_products 
                (prod_code, prod_desc, prod_category, prod_unit_price, prod_reorder_level, product_image) 
                VALUES (@code, @desc, @cat, @price, @reorder, @image)";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@code", txtProductCode.Text.Trim());
                    cmd.Parameters.AddWithValue("@desc", txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@cat", selectedCategoryID);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@reorder", reorderLevel);
                    cmd.Parameters.AddWithValue("@image", ImageToByteArray(picProduct));

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Product added successfully!");
                getProducts();
                clearTextBox();
                disableTextBox();

                // Reset buttons
                btnAdd.Visible = true;
                btnAdd.Enabled = true;
                btnEdit.Visible = true;
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
                btnSave.Visible = false;
                btnSave.Enabled = false;
                btnUpdate.Visible = false;
                btnUpdate.Enabled = false;
                btnClear.Enabled = false;

                picProduct.Image = Properties.Resources.defaultImage;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while saving: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }


        private bool ProductExists(string code, string desc)
        {
            bool exists = false;
            try
            {
                conn.Open();
                string query = @"SELECT COUNT(*) 
                         FROM dbpos.tbl_products 
                         WHERE prod_code = @code OR prod_desc = @desc";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@code", code);
                    cmd.Parameters.AddWithValue("@desc", desc);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    exists = count > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking duplicates: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return exists;
        }



        private bool IsSameImage(Image img1, Image img2)
        {
            if (img1 == null || img2 == null) return false;
            if (img1.Size != img2.Size) return false;

            Bitmap bmp1 = new Bitmap(img1);
            Bitmap bmp2 = new Bitmap(img2);

            for (int y = 0; y < bmp1.Height; y++)
            {
                for (int x = 0; x < bmp1.Width; x++)
                {
                    if (bmp1.GetPixel(x, y) != bmp2.GetPixel(x, y))
                        return false;
                }
            }

            return true;
        }






        // Update button
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductCode.Text))
            {
                MessageBox.Show("Product Code is required.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("Product Description is required.");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price))
            {
                MessageBox.Show("Please enter a valid price.");
                return;
            }

            if (!int.TryParse(txtReorderLevel.Text.Trim(), out int reorderLevel))
            {
                MessageBox.Show("Please enter a valid reorder level.");
                return;
            }

            if (picProduct.Image == null || IsSameImage(picProduct.Image, Properties.Resources.defaultImage))
            {
                MessageBox.Show("Please upload a product image.");
                return;
            }

            selectedCategoryID = GetCategoryID(txtCategory.Text);
            if (selectedCategoryID == 0)
            {
                MessageBox.Show("Please select a valid category.");
                return;
            }

            // ✅ Check for duplicates excluding current product ID
            if (ProductExistsForUpdate(txtProductCode.Text.Trim(), txtDescription.Text.Trim(), txtID.Text.Trim()))

            {
                MessageBox.Show("A product with the same code or description already exists.",
                                "Duplicate Product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conn.Open();
                string query = @"UPDATE dbpos.tbl_products 
                                 SET prod_code = @code, 
                                     prod_desc = @desc, 
                                     prod_category = @cat, 
                                     prod_unit_price = @price, 
                                     prod_reorder_level = @reorder, 
                                     product_image = @image 
                                 WHERE prod_id = @id";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@code", txtProductCode.Text.Trim());
                    cmd.Parameters.AddWithValue("@desc", txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@cat", selectedCategoryID);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@reorder", reorderLevel);
                    cmd.Parameters.AddWithValue("@image", ImageToByteArray(picProduct));
                    cmd.Parameters.AddWithValue("@id", txtID.Text.Trim());

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("✅ Product updated successfully!");
                getProducts();
                clearTextBox();
                disableTextBox();
                picProduct.Image = Properties.Resources.defaultImage;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while updating: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            // ✅ Fix button states
            ResetButtonsAfterAction();
        }

        private bool ProductExistsForUpdate(string code, string desc, string productId)
        {
            bool exists = false;
            try
            {
                conn.Open();
                string query = @"SELECT COUNT(*) 
                                 FROM dbpos.tbl_products 
                                 WHERE (prod_code = @code OR prod_desc = @desc) 
                                 AND prod_id <> @id";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@code", code);
                    cmd.Parameters.AddWithValue("@desc", desc);
                    cmd.Parameters.AddWithValue("@id", productId);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    exists = count > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking duplicates: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return exists;
        }



        // Delete button
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("Please select a product to delete.");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this product?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    conn.Open();
                    cmd.CommandText = "DELETE FROM dbpos.tbl_products WHERE prod_id=@id";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@id", txtID.Text);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Product deleted successfully!");
                    getProducts();
                    clearTextBox();
                    disableTextBox();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string query = "SELECT p.prod_id, p.prod_code, p.prod_desc, c.product_desc, " +
                               "p.prod_unit_price, p.prod_reorder_level, p.product_image " +
                               "FROM dbpos.tbl_products AS p " +
                               "INNER JOIN dbpos.tbl_category AS c ON p.prod_category = c.cat_id " +
                               "WHERE p.prod_desc LIKE @search OR p.prod_code LIKE @search";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");

                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable dtset = new DataTable();
                adapter.Fill(dtset);

                DGVProducts.Rows.Clear();

                foreach (DataRow row in dtset.Rows)
                {
                    int rowIndex = DGVProducts.Rows.Add();
                    DataGridViewRow dgvRow = DGVProducts.Rows[rowIndex];

                    dgvRow.Cells["prod_id"].Value = row["prod_id"];
                    dgvRow.Cells["prod_code"].Value = row["prod_code"];
                    dgvRow.Cells["prod_desc"].Value = row["prod_desc"];
                    dgvRow.Cells["product_desc"].Value = row["product_desc"];
                    dgvRow.Cells["prod_unit_price"].Value = row["prod_unit_price"];
                    dgvRow.Cells["prod_reorder_level"].Value = row["prod_reorder_level"];

                    if (row["product_image"] != DBNull.Value)
                    {
                        byte[] imgData = (byte[])row["product_image"];
                        using (MemoryStream ms = new MemoryStream(imgData))
                        {
                            dgvRow.Cells["prod_image_display"].Value = Image.FromStream(ms);
                        }
                    }

                    dgvRow.Height = 70;
                }
                ApplyGridStyle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error: " + ex.Message);
            }

        }



        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            DashboardFrm dshbrd = new DashboardFrm();
            dshbrd.Show();
        }

        
        private bool ProductCodeExists(string code, string excludeId = null)
{
    bool exists = false;
    try
    {
        conn.Open();
        string query = "SELECT COUNT(*) FROM dbpos.tbl_products WHERE prod_code = @code";

        // If excludeId is provided, exclude that row (useful for update)
        if (!string.IsNullOrEmpty(excludeId))
        {
            query += " AND prod_id <> @id";
        }

        using (MySqlCommand cmd = new MySqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@code", code);
            if (!string.IsNullOrEmpty(excludeId))
            {
                cmd.Parameters.AddWithValue("@id", excludeId);
            }

            int count = Convert.ToInt32(cmd.ExecuteScalar());
            exists = count > 0;
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show("Error checking product code: " + ex.Message);
    }
    finally
    {
        conn.Close();
    }
    return exists;
}

        private void txtDescription_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCategory_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtReorderLevel_TextChanged(object sender, EventArgs e)
        {

        }
        
        private void txtProductCode_TextChanged(object sender, EventArgs e)
        {
            // Optional: implement code validation or formatting
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void ResetButtonsAfterAction()
        {
            btnAdd.Visible = true;
            btnAdd.Enabled = true;

            btnEdit.Visible = true;
            btnEdit.Enabled = false;

            btnDelete.Enabled = false;

            btnSave.Visible = false;
            btnSave.Enabled = false;

            btnUpdate.Visible = false;
            btnUpdate.Enabled = false;

            btnClear.Enabled = false;
        }

    }
}

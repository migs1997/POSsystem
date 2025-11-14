using Guna.UI2.WinForms;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks; 
using System.Windows.Forms;

namespace POS
{
    public partial class ProductsFrm : Form
    {
        // MongoDB client & collections
        private readonly IMongoClient mongoClient;
        
        private BindingSource bsource = new BindingSource();
        private string selectedCategoryID = "0";
        private bool imageChanged = false;


        private readonly IMongoDatabase mobappDb;
        private readonly IMongoCollection<BsonDocument> productsCol;
        private readonly IMongoCollection<BsonDocument> categoryCol;

        private DashboardFrm dashboard;

        public ProductsFrm(DashboardFrm dash)
        {
            InitializeComponent();
            dashboard = dash;

            // Initialize MongoDB (using the provided connection string)
            mongoClient = new MongoClient("mongodb+srv://MobApp:admin123@cluster0.k28aler.mongodb.net/dbpos?retryWrites=true&w=majority&appName=Cluster0");
            
            // Target database
            mobappDb = mongoClient.GetDatabase("mobapp");
            productsCol = mobappDb.GetCollection<BsonDocument>("products");
            categoryCol = mobappDb.GetCollection<BsonDocument>("descategory");

            // Call async method from the constructor (use Task.Run to avoid making constructor async)
            Task.Run(async () => await getProductsAsync());
            PopulateComboBox();
        }

        private void ProductsFrm_Load(object sender, EventArgs e)
        {
            // Initial state setup
            disableTextBox();
            ResetButtonsAfterAction(); 
            StyleDataGridView();
            SetupGridColumns();
            picProduct.Image = Properties.Resources.defaultImage;


            // Apply specific Guna control styling
            // NOTE: Assuming guna2ComboBox1 is your category ComboBox (txtCategory) 
            // If it is NOT txtCategory, you should remove or rename these lines.
            // If txtCategory is the name, it must be declared as a Guna.UI2.WinForms.Guna2ComboBox
            // in the designer file for this code to work.
            // Assuming the control name is actually txtCategory, I'll update the name here:
            // ((Guna.UI2.WinForms.Guna2ComboBox)txtCategory).AutoRoundedCorners = false;
            // ((Guna.UI2.WinForms.Guna2ComboBox)txtCategory).BorderRadius = 6;
            // ... (Rest of styling) ...
            
            // Reverted to original name 'guna2ComboBox1' for safety based on previous code.
            // If this line causes an error, it's because this control doesn't exist or isn't Guna.
            // For now, I'll comment out the guna2 specific styling if the control name is not known.
            /*
            guna2ComboBox1.AutoRoundedCorners = false;
            guna2ComboBox1.BorderRadius = 6;
            guna2ComboBox1.ItemHeight = 30;
            guna2ComboBox1.Size = new Size(220, 40);
            guna2ComboBox1.Font = new Font("Trebuchet MS", 11F, FontStyle.Regular);
            guna2ComboBox1.ForeColor = Color.Black;
            guna2ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            */
        }

        private void EnsureGridColumnsExist()
        {
             if (!DGVProducts.Columns.Contains("prod_image_display"))
            {
                DataGridViewImageColumn imgCol = new DataGridViewImageColumn();
                imgCol.HeaderText = "Product Image";
                imgCol.Name = "prod_image_display";
                imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                DGVProducts.Columns.Add(imgCol);
            }

            if (!DGVProducts.Columns.Contains("is_bestseller"))
            {
                var bestSellerCol = new DataGridViewTextBoxColumn();
                bestSellerCol.HeaderText = "Bestseller";
                bestSellerCol.Name = "is_bestseller";
                bestSellerCol.Visible = false; // hide right away ✅
                DGVProducts.Columns.Add(bestSellerCol);
            }

            if (!DGVProducts.Columns.Contains("prod_desc_extra"))
            {
                DGVProducts.Columns.Add("prod_desc_extra", "Extra Description");
            }
        }

        // --- Data Loading (Async) ---
        private async Task getProductsAsync()
        {
            try
            {
                var productList = await Task.Run(() => 
                {
                    var docs = productsCol.Find(new BsonDocument()).ToList();
                    return docs;
                });
                
                this.Invoke((MethodInvoker)delegate
                {
                    DGVProducts.Rows.Clear();
                    
                    EnsureGridColumnsExist();

                    foreach (var doc in productList)
                    {
                        int rowIndex = DGVProducts.Rows.Add();
                        DataGridViewRow dgvRow = DGVProducts.Rows[rowIndex];

                        if (doc.Contains("_id"))
                            dgvRow.Cells["prod_id"].Value = doc["_id"].ToString();

                        if (doc.Contains("prod_code"))
                            dgvRow.Cells["prod_code"].Value = doc["prod_code"].AsString;

                        if (doc.Contains("prod_desc"))
                            dgvRow.Cells["prod_desc"].Value = doc["prod_desc"].AsString;
                        
                        dgvRow.Cells["prod_desc_extra"].Value = doc.Contains("prod_desc_extra")
                            ? doc["prod_desc_extra"].AsString
                            : "";

                        string categoryText = "";
                        if (doc.Contains("product_desc"))
                            categoryText = doc["product_desc"].AsString;
                        else if (doc.Contains("prod_category"))
                            categoryText = doc["prod_category"].ToString(); 
                        dgvRow.Cells["product_desc"].Value = categoryText;

                        if (doc.Contains("prod_unit_price"))
                            dgvRow.Cells["prod_unit_price"].Value = doc["prod_unit_price"].ToDecimal();

                        if (doc.Contains("prod_reorder_level"))
                            dgvRow.Cells["prod_reorder_level"].Value = doc["prod_reorder_level"].ToInt32();

                        if (doc.Contains("product_image") && doc["product_image"].IsBsonBinaryData)
                        {
                            byte[] imgData = doc["product_image"].AsByteArray;
                            if (imgData != null && imgData.Length > 0)
                            {
                                using (MemoryStream ms = new MemoryStream(imgData))
                                {
                                    try
                                    {
                                        dgvRow.Cells["prod_image_display"].Value = Image.FromStream(ms);
                                    }
                                    catch (ArgumentException)
                                    {
                                        dgvRow.Cells["prod_image_display"].Value = Properties.Resources.defaultImage;
                                    }
                                }
                            }
                        } else
                        {
                             dgvRow.Cells["prod_image_display"].Value = Properties.Resources.defaultImage;
                        }

                        bool isBestseller = doc.Contains("is_bestseller") && doc["is_bestseller"].ToBoolean();
                        dgvRow.Cells["is_bestseller"].Value = isBestseller;

                        if (isBestseller)
                        {
                            dgvRow.DefaultCellStyle.BackColor = Color.LightGoldenrodYellow;
                            dgvRow.DefaultCellStyle.Font = new Font(DGVProducts.Font, FontStyle.Bold);
                        }

                        dgvRow.Height = 70;
                    }

                    ApplyGridStyle();

                    // ✅ Force-hide after loading
                    if (DGVProducts.Columns.Contains("prod_desc_extra"))
                        DGVProducts.Columns["prod_desc_extra"].Visible = false;

                    if (DGVProducts.Columns.Contains("is_bestseller"))
                        DGVProducts.Columns["is_bestseller"].Visible = false;
                });
            }
            catch (Exception ex)
            {
                 this.Invoke((MethodInvoker)delegate
                 {
                     MessageBox.Show("Error loading products: " + ex.Message);
                 });
            }
        }

        // --- Fixed Return Path Warnings ---

        private byte[] ImageToByteArray(PictureBox pb)
        {
            if (pb.Image != null)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    pb.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                    return ms.ToArray();
                }
            }
            // FIX: Ensure all code paths return a value
            return new byte[0]; 
        }

        private string GetCategoryID(string categoryName)
        {
            if (string.IsNullOrEmpty(categoryName)) return "0";

            try
            {
                var filter = Builders<BsonDocument>.Filter.Eq("product_desc", categoryName);
                var doc = categoryCol.Find(filter).FirstOrDefault(); 
                if (doc != null && doc.Contains("_id"))
                    return doc["_id"].ToString();
            }
            catch
            {
                // optional logging
            }
            // FIX: Ensure all code paths return a value
            return "0";
        }
        
        // Used for insertion (checks against all other products)
        private bool ProductExists(string code, string desc)
        {
            try
            {
                var filter = Builders<BsonDocument>.Filter.Or(
                    Builders<BsonDocument>.Filter.Eq("prod_code", code),
                    Builders<BsonDocument>.Filter.Eq("prod_desc", desc)
                );
                long count = productsCol.CountDocuments(filter);
                return count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking duplicates: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // FIX: Ensure all code paths return a value (assume true on error to prevent bad data)
                return true; 
            }
        }

        // Used for update (checks against all *other* products)
        private bool ProductExistsForUpdate(string code, string desc, string productId)
        {
            try
            {
                var idFilter = Builders<BsonDocument>.Filter.Ne("_id", ObjectId.Parse(productId));
                var orFilter = Builders<BsonDocument>.Filter.Or(
                    Builders<BsonDocument>.Filter.Eq("prod_code", code),
                    Builders<BsonDocument>.Filter.Eq("prod_desc", desc)
                );
                var filter = Builders<BsonDocument>.Filter.And(idFilter, orFilter);
                long count = productsCol.CountDocuments(filter);
                return count > 0;
            }
            catch (FormatException)
            {
                // FIX: Ensure all code paths return a value
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking duplicates: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // FIX: Ensure all code paths return a value (assume true on error to prevent bad data)
                return true; 
            }
        }

        // --- Button/Event Handlers (Async) ---
        
        void disableTextBox()
        {
            txtReorderLevel.Enabled = false;
            txtCategory.Enabled = false;
            txtPrice.Enabled = false;
            txtProductCode.Enabled = false;
            txtDescription.Enabled = false;
            txtDesc.Enabled = false;
            btnBrowseImage.Enabled = false;
            chkBestseller.Enabled = false;
        }

        void enableTextBox()
        {
            txtProductCode.Enabled = true;
            txtDescription.Enabled = true;
            txtDesc.Enabled = true;
            txtCategory.Enabled = true;
            txtPrice.Enabled = true;
            txtReorderLevel.Enabled = true;
            btnBrowseImage.Enabled = true;
            chkBestseller.Enabled = true;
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
            txtDesc.Text = "";
            chkBestseller.Checked = false;
            picProduct.Image = Properties.Resources.defaultImage;

            selectedCategoryID = "0";
            imageChanged = false;
        }
        
        private void ResetButtonsAfterAction()
        {
            btnAdd.Visible = true;
            btnAdd.Enabled = true;

            btnEdit.Visible = true;
            btnEdit.Enabled = false;

            btnDelete.Enabled = false;

            btnSave.Visible = true;
            btnSave.Enabled = false;


            btnUpdate.Visible = false;
            btnUpdate.Enabled = false;

            btnClear.Enabled = false;
            imageChanged = false;
        }

        private void DGVProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = DGVProducts.Rows[e.RowIndex];

            txtID.Text = row.Cells["prod_id"].Value?.ToString() ?? "";
            txtProductCode.Text = row.Cells["prod_code"].Value?.ToString() ?? "";
            txtDescription.Text = row.Cells["prod_desc"].Value?.ToString() ?? "";
            txtCategory.Text = row.Cells["product_desc"].Value?.ToString() ?? "";
            txtPrice.Text = row.Cells["prod_unit_price"].Value?.ToString() ?? "";
            txtReorderLevel.Text = row.Cells["prod_reorder_level"].Value?.ToString() ?? "";
            txtDesc.Text = row.Cells["prod_desc_extra"]?.Value?.ToString() ?? "";


            if (row.Cells["prod_image_display"].Value is Image img)
            {
                picProduct.Image = img;
                imageChanged = false;
            }
            else
            {
                picProduct.Image = Properties.Resources.defaultImage;
                imageChanged = false;
            }


            if (row.Cells["is_bestseller"]?.Value != null)
                chkBestseller.Checked = Convert.ToBoolean(row.Cells["is_bestseller"].Value);
            else
                chkBestseller.Checked = false;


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

        private void StyleDataGridView()
        {
            DGVProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGVProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DGVProducts.MultiSelect = false;
            DGVProducts.RowTemplate.Height = 70;
            DGVProducts.BorderStyle = BorderStyle.None;
            DGVProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            DGVProducts.EnableHeadersVisualStyles = false;
            DGVProducts.GridColor = Color.HotPink;

            DGVProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.HotPink;
            DGVProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            DGVProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            DGVProducts.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DGVProducts.ColumnHeadersHeight = 50;
            DGVProducts.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.HotPink;

            DGVProducts.DefaultCellStyle.BackColor = Color.White;
            DGVProducts.DefaultCellStyle.ForeColor = Color.FromArgb(44, 62, 80);
            DGVProducts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(173, 216, 230);
            DGVProducts.DefaultCellStyle.SelectionForeColor = Color.Black;
            DGVProducts.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            DGVProducts.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            DGVProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            DGVProducts.RowHeadersVisible = false;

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
                DGVProducts.Columns["prod_desc"].HeaderText = "Name";

            if (DGVProducts.Columns.Contains("product_desc"))
                DGVProducts.Columns["product_desc"].HeaderText = "Category";

            if (DGVProducts.Columns.Contains("prod_unit_price"))
                DGVProducts.Columns["prod_unit_price"].HeaderText = "Unit Price";

            if (DGVProducts.Columns.Contains("prod_reorder_level"))
                DGVProducts.Columns["prod_reorder_level"].HeaderText = "Reorder Level";

            if (DGVProducts.Columns.Contains("prod_image_display"))
                DGVProducts.Columns["prod_image_display"].HeaderText = "Image";

            // ✅ Hide these columns
            if (DGVProducts.Columns.Contains("is_bestseller"))
                DGVProducts.Columns["is_bestseller"].Visible = false;

            if (DGVProducts.Columns.Contains("prod_desc_extra"))
                DGVProducts.Columns["prod_desc_extra"].Visible = false;
        }

        private void PopulateComboBox()
        {
            try
            {
                txtCategory.Items.Clear();

                var categories = categoryCol.Find(new BsonDocument()).ToList();
                foreach (var cat in categories)
                {
                    if (cat.Contains("product_desc"))
                        txtCategory.Items.Add(cat["product_desc"].AsString);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading categories: " + ex.Message);
            }
        }
        
        private void DGVProducts_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in DGVProducts.Rows)
            {
                row.Height = 70;
            }

            if (DGVProducts.Columns.Contains("prod_image_display"))
            {
                DataGridViewImageColumn imgCol = (DataGridViewImageColumn)DGVProducts.Columns["prod_image_display"];
                imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
            }
        }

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
                    picProduct.Image = new Bitmap(temp);
                }
                imageChanged = true;
            }
        }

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

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                 MessageBox.Show("Please select a product to edit.");
                 return;
            }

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
            imageChanged = false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            clearTextBox();
            disableTextBox();
            ResetButtonsAfterAction();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductCode.Text) ||
                string.IsNullOrWhiteSpace(txtDescription.Text) ||
                string.IsNullOrWhiteSpace(txtCategory.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text) ||
                string.IsNullOrWhiteSpace(txtReorderLevel.Text))
            {
                MessageBox.Show("All fields (Code, Description, Category, Price, Reorder Level) are required.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            selectedCategoryID = GetCategoryID(txtCategory.Text.Trim());
            if (selectedCategoryID == "0")
            {
                MessageBox.Show("Please select a valid category from the list.", "Category Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price) || price <= 0)
            {
                MessageBox.Show("Please enter a valid positive price.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtReorderLevel.Text.Trim(), out int reorderLevel) || reorderLevel < 0)
            {
                MessageBox.Show("Please enter a valid non-negative reorder level.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (picProduct.Image == Properties.Resources.defaultImage && !imageChanged)
            {
                MessageBox.Show("Please upload a product image before saving.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ProductExists(txtProductCode.Text.Trim(), txtDescription.Text.Trim()))
            {
                MessageBox.Show("A product with the same code or description already exists.",
                                "Duplicate Product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var doc = new BsonDocument
                {
                    { "prod_code", txtProductCode.Text.Trim() },
                    { "prod_desc", txtDescription.Text.Trim() },
                    { "prod_desc_extra", txtDesc.Text.Trim() },
                    { "prod_category", selectedCategoryID }, 
                    { "product_desc", txtCategory.Text.Trim() }, 
                    { "prod_unit_price", price },
                    { "prod_reorder_level", reorderLevel },
                    { "product_image", new BsonBinaryData(ImageToByteArray(picProduct)) },
                    { "is_bestseller", chkBestseller.Checked }
                };

                await productsCol.InsertOneAsync(doc);

                MessageBox.Show("✅ Product added successfully!");

                await getProductsAsync();
                clearTextBox();
                disableTextBox();
                ResetButtonsAfterAction();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while saving: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("Please select a product to update.");
                return;
            }
            
            if (string.IsNullOrWhiteSpace(txtProductCode.Text) ||
                string.IsNullOrWhiteSpace(txtDescription.Text) ||
                string.IsNullOrWhiteSpace(txtCategory.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text) ||
                string.IsNullOrWhiteSpace(txtReorderLevel.Text))
            {
                MessageBox.Show("All fields (Code, Description, Category, Price, Reorder Level) are required.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price) || price <= 0)
            {
                MessageBox.Show("Please enter a valid positive price.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtReorderLevel.Text.Trim(), out int reorderLevel) || reorderLevel < 0)
            {
                MessageBox.Show("Please enter a valid non-negative reorder level.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            selectedCategoryID = GetCategoryID(txtCategory.Text.Trim());
            if (selectedCategoryID == "0")
            {
                MessageBox.Show("Please select a valid category.", "Category Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ProductExistsForUpdate(txtProductCode.Text.Trim(), txtDescription.Text.Trim(), txtID.Text.Trim()))
            {
                MessageBox.Show("A product with the same code or description already exists.",
                                "Duplicate Product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var objectId = ObjectId.Parse(txtID.Text.Trim());
                var filter = Builders<BsonDocument>.Filter.Eq("_id", objectId);
                
                var update = Builders<BsonDocument>.Update
                    .Set("prod_code", txtProductCode.Text.Trim())
                    .Set("prod_desc", txtDescription.Text.Trim())
                    .Set("prod_desc_extra", txtDesc.Text.Trim())
                    .Set("prod_category", selectedCategoryID)
                    .Set("prod_unit_price", price)
                    .Set("prod_reorder_level", reorderLevel)
                    .Set("product_desc", txtCategory.Text.Trim())
                    .Set("is_bestseller", chkBestseller.Checked); 

                if (imageChanged)
                {
                    update = update.Set("product_image", new BsonBinaryData(ImageToByteArray(picProduct)));
                }

                var result = await productsCol.UpdateOneAsync(filter, update);

                if (result.ModifiedCount > 0)
                {
                    MessageBox.Show("✅ Product updated successfully!");
                } else
                {
                     MessageBox.Show("No changes detected or product not found.", "Update Status");
                }

                await getProductsAsync();
                clearTextBox();
                disableTextBox();
                ResetButtonsAfterAction();
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid Product ID format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while updating: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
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
                    var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(txtID.Text.Trim()));
                    var result = await productsCol.DeleteOneAsync(filter);
                    
                    if (result.DeletedCount > 0)
                    {
                        MessageBox.Show("Product deleted successfully!");
                    } else
                    {
                        MessageBox.Show("Product not found.", "Delete Status");
                    }

                    await getProductsAsync();
                    clearTextBox();
                    disableTextBox();
                    ResetButtonsAfterAction();
                }
                catch (FormatException)
                {
                     MessageBox.Show("Invalid Product ID format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string search = txtSearch.Text.Trim();
                var filter = Builders<BsonDocument>.Filter.Or(
                    Builders<BsonDocument>.Filter.Regex("prod_desc", new BsonRegularExpression(search, "i")),
                    Builders<BsonDocument>.Filter.Regex("prod_code", new BsonRegularExpression(search, "i"))
                );

                var dtset = productsCol.Find(filter).ToList();

                DGVProducts.Rows.Clear();

                foreach (var rowDoc in dtset)
                {
                    int rowIndex = DGVProducts.Rows.Add();
                    DataGridViewRow dgvRow = DGVProducts.Rows[rowIndex];

                    dgvRow.Cells["prod_id"].Value = rowDoc["_id"].ToString();
                    dgvRow.Cells["prod_code"].Value = rowDoc.GetValue("prod_code", "").AsString;
                    dgvRow.Cells["prod_desc"].Value = rowDoc.GetValue("prod_desc", "").AsString;
                    dgvRow.Cells["product_desc"].Value = rowDoc.GetValue("product_desc", rowDoc.GetValue("prod_category", "")).ToString(); 
                    dgvRow.Cells["prod_unit_price"].Value = rowDoc.GetValue("prod_unit_price", 0).ToDecimal();
                    dgvRow.Cells["prod_reorder_level"].Value = rowDoc.GetValue("prod_reorder_level", 0).ToInt32();

                    if (rowDoc.Contains("product_image") && rowDoc["product_image"].IsBsonBinaryData)
                    {
                        byte[] imgData = rowDoc["product_image"].AsByteArray;
                        if (imgData != null && imgData.Length > 0)
                        {
                            using (MemoryStream ms = new MemoryStream(imgData))
                            {
                                try
                                {
                                    dgvRow.Cells["prod_image_display"].Value = Image.FromStream(ms);
                                }
                                catch (ArgumentException)
                                {
                                    dgvRow.Cells["prod_image_display"].Value = Properties.Resources.defaultImage;
                                }
                            }
                        }
                    } else
                    {
                         dgvRow.Cells["prod_image_display"].Value = Properties.Resources.defaultImage;
                    }
                    
                    bool isBestseller = rowDoc.Contains("is_bestseller") && rowDoc["is_bestseller"].ToBoolean();
                    dgvRow.Cells["is_bestseller"].Value = isBestseller;
                    
                    if (isBestseller)
                    {
                        dgvRow.DefaultCellStyle.BackColor = Color.LightGoldenrodYellow;
                        dgvRow.DefaultCellStyle.Font = new Font(DGVProducts.Font, FontStyle.Bold);
                    }

                    dgvRow.Height = 70;
                }
                ApplyGridStyle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            DashboardFrm dshbrd = new DashboardFrm();
            dshbrd.Show();
        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {
            dashboard.LoadForm(new ITEMSS(dashboard));
        }

        // --- Event Handlers to Fix "does not contain a definition for" Errors ---
        // These methods are necessary because they are linked in the Designer.cs file, 
        // even if they do not contain any logic.

        private void txtReorderLevel_TextChanged(object sender, EventArgs e) { /* Required by Designer.cs */ }

        private void txtPrice_TextChanged(object sender, EventArgs e) { /* Required by Designer.cs */ }

        private void txtDescription_TextChanged(object sender, EventArgs e) { /* Required by Designer.cs */ }

        private void txtProductCode_TextChanged(object sender, EventArgs e) { /* Required by Designer.cs */ }

        private void groupBox1_Enter(object sender, EventArgs e) { /* Required by Designer.cs */ }
        
        private void groupBox2_Enter(object sender, EventArgs e) { /* Already in original code, kept for completeness */ }

        private void txtCategory_SelectedIndexChanged_1(object sender, EventArgs e) { /* Already in original code, kept for completeness */ }
    }

    // BsonExtensions remains the same
    internal static class BsonExtensions
    {
        public static decimal ToDecimal(this BsonValue v)
        {
            if (v == null || v.IsBsonNull) return 0m;
            if (v.IsDecimal128) return (decimal)v.AsDecimal128;
            if (v.IsDouble) return Convert.ToDecimal(v.AsDouble);
            if (v.IsInt32) return Convert.ToDecimal(v.AsInt32);
            if (v.IsInt64) return Convert.ToDecimal(v.AsInt64);
            if (v.IsString && decimal.TryParse(v.AsString, out var d)) return d;
            return 0m;
        }

        public static int ToInt32(this BsonValue v)
        {
            if (v == null || v.IsBsonNull) return 0;
            if (v.IsInt32) return v.AsInt32;
            if (v.IsInt64) return Convert.ToInt32(v.AsInt64);
            if (v.IsDouble) return Convert.ToInt32(v.AsDouble);
            if (v.IsString && int.TryParse(v.AsString, out var i)) return i;
            return 0;
        }
    }
}
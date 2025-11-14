using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace POS
{
    public partial class CategoryFrm : Form
    {
        // MongoDB connection
        private readonly MongoClient client;
        private readonly IMongoDatabase database;
        private readonly IMongoCollection<BsonDocument> categoryCollection;

        private BindingSource bsource = new BindingSource();

        private DashboardFrm dashboard; // ✅ Holds reference to dashboard

        // ✅ Correct constructor that receives DashboardFrm
        public CategoryFrm(DashboardFrm dash)
        {
            InitializeComponent();
            this.dashboard = dash; // ✅ Store dashboard reference

            try
            {
                // ✅ Connect to MongoDB Atlas
                client = new MongoClient("mongodb+srv://MobApp:admin123@cluster0.k28aler.mongodb.net/mobapp?retryWrites=true&w=majority&appName=Cluster0");
                database = client.GetDatabase("mobapp");
                categoryCollection = database.GetCollection<BsonDocument>("descategory");

                // ✅ Test connection
                var test = client.ListDatabaseNames().ToList();
                Console.WriteLine("Connected to MongoDB Atlas successfully!");

                getCategory();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("MongoDB connection failed: " + ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CategoryFrm_Load(object sender, EventArgs e) {StyleDGV(); }

        // ---------------------- GET CATEGORY -----------------------
        void getCategory()
        {
            try
            {
                var documents = categoryCollection.Find(new BsonDocument())
                                                  .Sort(Builders<BsonDocument>.Sort.Ascending("product_desc"))
                                                  .ToList();

                DataTable dtset = new DataTable();
                dtset.Columns.Add("cat_id");
                dtset.Columns.Add("product_desc");

                foreach (var doc in documents)
                {
                    dtset.Rows.Add(
                        doc.GetValue("_id", "").ToString(),
                        doc.Contains("product_desc") ? doc["product_desc"].AsString : ""
                    );
                }

                bsource.DataSource = dtset;
                DGVCategory.DataSource = bsource;

                // Hide ID column
                if (DGVCategory.Columns.Contains("cat_id"))
                    DGVCategory.Columns["cat_id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading category: " + ex.Message);
            }
        }

        // ---------------------- STYLE DGV -----------------------
        void StyleDGV()
        {
            // horizontal styles
            DGVCategory.BorderStyle = BorderStyle.None;
            DGVCategory.EnableHeadersVisualStyles = false;           // required
            DGVCategory.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            // Guna2 ThemeStyle header force
            DGVCategory.ThemeStyle.HeaderStyle.BackColor = Color.HotPink;
            DGVCategory.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            DGVCategory.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Also set ColumnHeadersDefaultCellStyle to be safe
            DGVCategory.ColumnHeadersDefaultCellStyle.BackColor = Color.HotPink;
            DGVCategory.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            // rest of your styling
            DGVCategory.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            DGVCategory.RowTemplate.Height = 35;
            DGVCategory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGVCategory.RowHeadersVisible = false;
        }


        private void DGVCategory_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                DGVCategory.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(220, 235, 255);
        }

        private void DGVCategory_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                DGVCategory.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
        }

        // ---------------------- CELL CLICK -----------------------
        private void DGVCategory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.DGVCategory.Rows[e.RowIndex];
                txtID.Text = row.Cells["cat_id"].Value.ToString();
                txtDescription.Text = row.Cells["product_desc"].Value.ToString();
            }
        }

        // ---------------------- ADD -----------------------
        private void btnAdd_Click(object sender, EventArgs e)
        {
            EnableEditingMode();
        }

        // ---------------------- SAVE -----------------------
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("Please enter a product description.");
                return;
            }

            try
            {
                var doc = new BsonDocument
                {
                    { "product_desc", txtDescription.Text }
                };

                categoryCollection.InsertOne(doc);

                MessageBox.Show("Category successfully added!");
                getCategory();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding category: " + ex.Message);
            }
        }

        // ---------------------- UPDATE -----------------------
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("Please select a category to update.");
                return;
            }

            try
            {
                var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(txtID.Text));
                var update = Builders<BsonDocument>.Update.Set("product_desc", txtDescription.Text);
                var result = categoryCollection.UpdateOne(filter, update);

                if (result.ModifiedCount > 0)
                    MessageBox.Show("Category successfully updated!");
                else
                    MessageBox.Show("No record was updated.");

                getCategory();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating category: " + ex.Message);
            }
        }

        // ---------------------- DELETE -----------------------
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("Please select a category to delete.");
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this category?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes)
                return;

            try
            {
                var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(txtID.Text));
                var deleted = categoryCollection.DeleteOne(filter);

                if (deleted.DeletedCount > 0)
                    MessageBox.Show("Category successfully deleted!");
                else
                    MessageBox.Show("No record was deleted.");

                getCategory();
                txtDescription.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting category: " + ex.Message);
            }
        }

        // ---------------------- SEARCH -----------------------
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (bsource.DataSource is DataTable dt)
                {
                    string searchValue = txtSearch.Text.Replace("'", "''");
                    bsource.Filter = $"CONVERT(product_desc, 'System.String') LIKE '%{searchValue}%'";
                }
            }
            catch
            {
                bsource.RemoveFilter();
            }
        }

        // ---------------------- EDIT -----------------------
        private void btnEdit_Click(object sender, EventArgs e)
        {
            EnableEditingMode();
        }

        // ---------------------- CLEAR -----------------------
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDescription.Text = "";
        }

        // ---------------------- LOGOUT -----------------------
        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            DashboardFrm dashboardFrm = new DashboardFrm();
            dashboardFrm.Show();
        }

        // ---------------------- RESET FORM -----------------------
        void ResetForm()
        {
            btnAdd.Visible = true;
            btnEdit.Visible = true;
            btnEdit.Enabled = true;
            btnDelete.Enabled = true;
            txtDescription.Enabled = false;
            txtDescription.Text = "";
            txtID.Text = "";
        }

        void EnableEditingMode()
        {
            btnAdd.Visible = false;
            btnEdit.Visible = false;
            btnDelete.Enabled = false;
            txtDescription.Enabled = true;
        }

        private void txtDescription_TextChanged(object sender, EventArgs e) { }
        private void txtID_TextChanged(object sender, EventArgs e) { }

        // ---------------------- BACK BUTTON -----------------------
        

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {
            // ✅ Go back to ITEMSS using the same dashboard
            dashboard.LoadForm(new ITEMSS(dashboard));
        }
    }
}

using Guna.UI2.WinForms;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks; // 💡 MUST BE ADDED FOR ASYNC/AWAIT

namespace POS
{
    public partial class StockFrm : Form
    {
        private readonly string connString = "mongodb+srv://MobApp:admin123@cluster0.k28aler.mongodb.net/mobapp?retryWrites=true&w=majority";
        private readonly string dbName = "mobapp";
        private readonly string collectionName = "products";

        private IMongoCollection<BsonDocument> productsCollection;
        private DataTable productsTable;
        private BindingSource productBinding = new BindingSource();
        private DashboardFrm dashboard;

        public StockFrm(DashboardFrm dash)
        {
            InitializeComponent();
            // Load event must call the async handler
            Load += StockFrm_Load;
            dashboard = dash;
        }

        // 🚀 StockFrm_Load is now async to accommodate the database call
        private async void StockFrm_Load(object sender, EventArgs e)
        {
            // 🛡️ Prevent Designer from breaking
            if (DesignMode) return;

            InitializeDataGridView(DGVStocks1);

            try
            {
                // MongoDB setup
                var client = new MongoClient(connString);
                var database = client.GetDatabase(dbName);
                productsCollection = database.GetCollection<BsonDocument>(collectionName);

                // Load product data asynchronously
                await LoadProductsAsync();

                SetFormState("View");

                // Event handlers
                txtSearch.TextChanged += TxtSearch_TextChanged;
                DGVStocks1.CellClick += DGVStocks1_CellClick;
                DGVStocks1.DataBindingComplete += DGVStocks1_DataBindingComplete;
                btnAddStock.Click += btnAddStock_Click;
                btnSave.Click += btnSave_Click;
                btnCancel.Click += btnCancel_Click;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing Stock Form: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region === DataGridView Setup ===
        private void InitializeDataGridView(Guna2DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;

            // Header Style
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.HotPink;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeight = 45;

            // Row Style
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
            dgv.RowsDefaultCellStyle.SelectionBackColor = Color.Pink;
            dgv.RowsDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.RowsDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            dgv.RowsDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.GridColor = Color.LightGray;
            dgv.RowTemplate.Height = 45;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;


            
        }
        #endregion

        #region === Form State ===
        private void SetFormState(string state)
        {
            btnAddStock.Enabled = state == "Selected";
            btnSave.Enabled = state == "Edit";
            btnCancel.Enabled = state == "Edit";
            txtQty.Enabled = state == "Edit";

            if (state == "View")
            {
                // Clear inputs when done editing
                txtProductCode.Clear();
                txtDescription.Clear();
                txtQty.Clear();
                DGVStocks1.ClearSelection();
            }
        }
        #endregion

        #region === Load Products (Refactored to Async) ===
        // 🚀 Renamed to Async and returns a Task
        private async Task LoadProductsAsync()
        {
            try
            {
                // 1. AWAIT the MongoDB network call (Non-blocking)
                var products = await productsCollection.Find(new BsonDocument()).ToListAsync();

                productsTable = new DataTable();
                productsTable.Columns.Add("prod_code");
                productsTable.Columns.Add("prod_desc");
                productsTable.Columns.Add("prod_qty", typeof(int));
                productsTable.Columns.Add("prod_reorder_level", typeof(int));

                foreach (var prod in products)
                {
                    productsTable.Rows.Add(
                        prod.GetValue("prod_code", "").AsString,
                        prod.GetValue("prod_desc", "").AsString,
                        prod.GetValue("prod_qty", 0).ToInt32(),
                        prod.GetValue("prod_reorder_level", 0).ToInt32()
                    );
                }

                productBinding.DataSource = productsTable;
                DGVStocks1.DataSource = productBinding;


                // ✅ Rename headers here
                DGVStocks1.Columns["prod_code"].HeaderText = "Product Code";
                DGVStocks1.Columns["prod_desc"].HeaderText = "Description";
                DGVStocks1.Columns["prod_qty"].HeaderText = "Quantity";
                DGVStocks1.Columns["prod_reorder_level"].HeaderText = "Reorder Level";

                // Apply highlight right after loading
                HighlightLowAndOutOfStock();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region === Highlight Logic ===
        private void HighlightLowAndOutOfStock()
        {
            if (DGVStocks1.Rows.Count == 0 || DGVStocks1.Columns.Count == 0) return;

            // Use column names to find indexes safely
            int qtyIndex = DGVStocks1.Columns["prod_qty"]?.Index ?? -1;
            int reorderIndex = DGVStocks1.Columns["prod_reorder_level"]?.Index ?? -1;

            if (qtyIndex == -1 || reorderIndex == -1) return;

            foreach (DataGridViewRow row in DGVStocks1.Rows)
            {
                if (row.IsNewRow) continue;

                int qty = 0;
                int reorder = 0;

                // Ensure try parsing works
                int.TryParse(row.Cells[qtyIndex].Value?.ToString(), out qty);
                int.TryParse(row.Cells[reorderIndex].Value?.ToString(), out reorder);

                // Reset to default style first (in case of filtering/re-sorting)
                row.DefaultCellStyle.BackColor = Color.White;
                row.DefaultCellStyle.ForeColor = Color.Black;

                // Out of stock = red
                if (qty == 0)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 200, 200);
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                }
                // Low stock = yellow
                else if (qty <= reorder)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 180);
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }
            }
        }

        // Reapply after binding complete
        private void DGVStocks1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            HighlightLowAndOutOfStock();
            DGVStocks1.ClearSelection();
        }
        #endregion

        #region === Search ===
        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            // Escape single quotes for SQL-like filtering on the DataTable
            string filter = txtSearch.Text.Replace("'", "''");

            // Apply filter to the BindingSource (client-side filtering)
            productBinding.Filter = $"prod_desc LIKE '%{filter}%' OR prod_code LIKE '%{filter}%'";

            HighlightLowAndOutOfStock(); // keep highlight after filtering
        }
        #endregion

        #region === Row Click & Edit ===
        private void DGVStocks1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || DGVStocks1.Rows[e.RowIndex].IsNewRow) return;

            var row = DGVStocks1.Rows[e.RowIndex];
            txtProductCode.Text = row.Cells["prod_code"].Value?.ToString();
            txtDescription.Text = row.Cells["prod_desc"].Value?.ToString();
            txtQty.Text = row.Cells["prod_qty"].Value?.ToString();

            SetFormState("Selected");
        }

        private void btnAddStock_Click(object sender, EventArgs e)
        {
            SetFormState("Edit");
        }

        // 🚀 btnSave_Click is now async
        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtQty.Text, out int newQty))
            {
                MessageBox.Show("Please enter a valid quantity.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Build the update command
                var filter = Builders<BsonDocument>.Filter.Eq("prod_code", txtProductCode.Text);
                var update = Builders<BsonDocument>.Update.Set("prod_qty", newQty);

                // 2. AWAIT the MongoDB update (Non-blocking)
                await productsCollection.UpdateOneAsync(filter, update);

                // Reload the data asynchronously
                await LoadProductsAsync();

                SetFormState("View");
                MessageBox.Show("Stock updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating stock: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Go back to the initial state, which clears the textboxes
            SetFormState("View");
        }
        #endregion

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {
            // Go back to ITEMSS form
            // NOTE: ITEMSS must be defined in your project
            dashboard.LoadForm(new ITEMSS(dashboard));
        }
    }
}
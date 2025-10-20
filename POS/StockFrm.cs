using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace POS
{
    public partial class StockFrm : Form
    {
        private readonly string connString = @"datasource=localhost;port=3306;username=root;password=;";
        private DataTable productsTable;
        private BindingSource productBinding = new BindingSource();

        public StockFrm()
        {
            InitializeComponent();
            Load += StockFrm_Load;
        }

        private void StockFrm_Load(object sender, EventArgs e)
        {
            InitializeDataGridView(DGVStocks1);

            DGVStocks1.ReadOnly = true;
            DGVStocks1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DGVStocks1.MultiSelect = false;
            DGVStocks1.RowTemplate.Height = 50;

            // Trigger highlighting after grid is fully bound
            DGVStocks1.DataBindingComplete += DGVStocks1_DataBindingComplete;

            LoadProducts();

            SetFormState("View");

            txtSearch.TextChanged += TxtSearch_TextChanged;
            DGVStocks1.CellClick += DGVStocks1_CellClick;
            
        }


        private void DGVStocks1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            HighlightLowStock();

            DGVStocks1.ClearSelection();
        }

        #region Initialization
        private void InitializeDataGridView(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.LightGray;
            dgv.BackgroundColor = Color.White;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgv.RowsDefaultCellStyle.BackColor = Color.White;
            dgv.RowsDefaultCellStyle.ForeColor = Color.Black;
            dgv.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(100, 149, 237);
            dgv.RowsDefaultCellStyle.SelectionForeColor = Color.White;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Prevent header click sorting
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            // Optional: prevent selecting the header
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        }
        #endregion

        #region Form State
        private void SetFormState(string state)
        {
            switch (state)
            {
                case "View":
                    btnAddStock.Enabled = false;
                    btnSave.Enabled = false;
                    btnCancel.Enabled = false;
                    txtQty.Enabled = false;
                    break;

                case "Edit":
                    btnAddStock.Enabled = false;
                    btnSave.Enabled = true;
                    btnCancel.Enabled = true;
                    txtQty.Enabled = true;
                    break;

                case "Selected":
                    btnAddStock.Enabled = true;
                    btnSave.Enabled = false;
                    btnCancel.Enabled = false;
                    txtQty.Enabled = false;
                    break;
            }
        }
        #endregion

        #region Load Products
        private void LoadProducts()
        {
            try
            {
                using (var conn = new MySqlConnection(connString))
                {
                    string query = "SELECT * FROM dbpos.tbl_products";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    productsTable = new DataTable();
                    adapter.Fill(productsTable);

                    productBinding.DataSource = productsTable;
                    DGVStocks1.DataSource = productBinding;

                    // Hide unnecessary columns
                    foreach (DataGridViewColumn col in DGVStocks1.Columns)
                    {
                        string colName = col.Name.ToLower();
                        if (colName.Contains("image") || colName == "prod_unit_price" || colName == "prod_category")
                            col.Visible = false;
                    }
                }

                // No need to call HighlightLowStock here — DataBindingComplete handles it
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Low Stock Highlight
        private void HighlightLowStock()
        {
            if (DGVStocks1.Rows.Count == 0) return;

            int qtyIndex = DGVStocks1.Columns["prod_qty"]?.Index ?? -1;
            int reorderIndex = DGVStocks1.Columns["prod_reorder_level"]?.Index ?? -1;

            if (qtyIndex == -1 || reorderIndex == -1) return;

            foreach (DataGridViewRow row in DGVStocks1.Rows)
            {
                if (row.IsNewRow) continue;

                int qty = 0, reorder = 0;

                if (row.Cells[qtyIndex].Value != null)
                    int.TryParse(row.Cells[qtyIndex].Value.ToString(), out qty);

                if (row.Cells[reorderIndex].Value != null)
                    int.TryParse(row.Cells[reorderIndex].Value.ToString(), out reorder);

                if (qty == 0)
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 200, 200); // Out of stock
                else if (qty <= reorder)
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 180); // Low stock
                else
                    row.DefaultCellStyle.BackColor = Color.White; // Normal
            }
        }
        #endregion

        #region Search
        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            string filter = txtSearch.Text.Replace("'", "''");
            productBinding.Filter = $"prod_desc LIKE '%{filter}%' OR prod_code LIKE '%{filter}%'";
        }
        #endregion

        #region Row Click
        private void DGVStocks1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = DGVStocks1.Rows[e.RowIndex];
            txtProductCode.Text = row.Cells["prod_code"].Value.ToString();
            txtDescription.Text = row.Cells["prod_desc"].Value.ToString();

            SetFormState("Selected");
        }
        #endregion

        #region Add / Edit Stock
        private void btnAddStock_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductCode.Text)) return;

            SetFormState("Edit");

            if (int.TryParse(DGVStocks1.CurrentRow.Cells["prod_qty"].Value?.ToString(), out int currentQty))
                txtQty.Text = currentQty.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtQty.Text, out int newQty) || string.IsNullOrEmpty(txtProductCode.Text)) return;

            try
            {
                using (var conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string query = "UPDATE dbpos.tbl_products SET prod_qty = @qty WHERE prod_code = @code";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@qty", newQty);
                        cmd.Parameters.AddWithValue("@code", txtProductCode.Text);
                        cmd.ExecuteNonQuery();
                    }
                }

                ResetForm();
                LoadProducts(); // reload and highlight via DataBindingComplete
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating stock: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            txtProductCode.Clear();
            txtDescription.Clear();
            txtQty.Clear();
            SetFormState("View");
        }
        #endregion


        
    }
}

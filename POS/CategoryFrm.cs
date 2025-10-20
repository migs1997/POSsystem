using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace POS
{
    public partial class CategoryFrm : Form
    {
        MySqlConnection conn = new MySqlConnection(@"datasource=localhost;port=3306;username=root;password=;");
        MySqlCommand cmd = new MySqlCommand();
        private BindingSource bsource = new BindingSource();

        public CategoryFrm()
        {
            InitializeComponent();
            cmd.Connection = conn;
            getCategory();
            StyleDGV(); // Apply modern style
        }

        private void CategoryFrm_Load(object sender, EventArgs e)
        {
            cmd.Connection = conn;
        }

        // ---------------------- GET CATEGORY -----------------------
        void getCategory()
        {
            try
            {
                MySqlCommand cmd = new MySqlCommand("SELECT * FROM dbpos.tbl_category", conn);
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable dtset = new DataTable();
                adapter.Fill(dtset);

                bsource.DataSource = dtset;
                DGVCategory.DataSource = bsource;
                // hide ID column
                if (DGVCategory.Columns.Contains("cat_id"))
                {
                    DGVCategory.Columns["cat_id"].Visible = false;
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Error loading category: " + ex.Message);
            }
        }

        // ---------------------- STYLE DGV -----------------------
        void StyleDGV()
        {
            DGVCategory.BorderStyle = BorderStyle.None;
            DGVCategory.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            DGVCategory.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            DGVCategory.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 153, 51);
            DGVCategory.DefaultCellStyle.SelectionForeColor = Color.White;
            DGVCategory.BackgroundColor = Color.White;
            DGVCategory.EnableHeadersVisualStyles = false;
            DGVCategory.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            DGVCategory.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 120, 215);
            DGVCategory.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            DGVCategory.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            DGVCategory.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            DGVCategory.RowTemplate.Height = 35;
            DGVCategory.GridColor = Color.FromArgb(230, 230, 230);

            // ✅ Fix click selection behavior
            DGVCategory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DGVCategory.MultiSelect = false;
            DGVCategory.ReadOnly = true;

            // ✅ Fit inside its box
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
            btnAdd.Visible = false;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
            txtDescription.Enabled = true;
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
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                cmd.CommandText = "INSERT INTO dbpos.tbl_category (product_desc) VALUES (@desc)";
                cmd.Parameters.Clear();
                cmd.Parameters.Add("@desc", MySqlDbType.VarChar).Value = txtDescription.Text;

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                    MessageBox.Show("Product description successfully added!");
                else
                    MessageBox.Show("Failed to add product description.");

                getCategory();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding category: " + ex.Message);
            }
            finally
            {
                conn.Close();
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
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                cmd.CommandText = "UPDATE dbpos.tbl_category SET product_desc = @desc WHERE cat_id = @id";
                cmd.Parameters.Clear();
                cmd.Parameters.Add("@desc", MySqlDbType.VarChar).Value = txtDescription.Text;
                cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = Convert.ToInt32(txtID.Text);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                    MessageBox.Show("Category successfully updated!");
                else
                    MessageBox.Show("No record was updated. Please check the selected category.");

                getCategory();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating category: " + ex.Message);
            }
            finally
            {
                conn.Close();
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
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                cmd.CommandText = "DELETE FROM dbpos.tbl_category WHERE cat_id = @id";
                cmd.Parameters.Clear();
                cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = Convert.ToInt32(txtID.Text);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                    MessageBox.Show("Category successfully deleted!");
                else
                    MessageBox.Show("No record was deleted. Please check the selected category.");

                getCategory();
                txtDescription.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting category: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        // ---------------------- SEARCH -----------------------
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            bsource.Filter = string.Format("[product_desc] LIKE '%{0}%'", txtSearch.Text);
        }

        // ---------------------- EDIT -----------------------
        private void btnEdit_Click(object sender, EventArgs e)
        {
            btnAdd.Enabled = false;
            btnEdit.Visible = false;
            btnDelete.Enabled = false;
            txtDescription.Enabled = true;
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
            btnEdit.Enabled = true;
            btnDelete.Enabled = true;
            txtDescription.Enabled = false;
            txtDescription.Text = "";
            txtID.Text = "";
        }



        private void txtDescription_TextChanged(object sender, EventArgs e)
        {
            // This event is required by the Designer. You can leave it empty.
        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {
            // This event is required by the Designer. You can leave it empty.
        }

    }
}

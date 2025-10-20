using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace POS
{
    public partial class ReportsForm : Form
    {
        private string connString = "server=localhost;port=3306;user id=root;password=;database=dbpos;";
        private PrintDocument printDocument = new PrintDocument();
        private PrintPreviewDialog printPreviewDialog = new PrintPreviewDialog();
        private string selectedTransactionNumber = null;

        public ReportsForm()
        {
            InitializeComponent();
            printDocument.PrintPage += PrintDocument_PrintPage;
            printPreviewDialog.Document = printDocument;
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            datePicker.Value = DateTime.Now;
            rbAll.Checked = true;

            // Radio buttons
            rbDaily.CheckedChanged += Radio_CheckedChanged;
            rbTransaction.CheckedChanged += Radio_CheckedChanged;
            rbMonthly.CheckedChanged += Radio_CheckedChanged;
            rbAll.CheckedChanged += Radio_CheckedChanged;

            datePicker.ValueChanged += DatePicker_ValueChanged;

            // Style DataGridViews
            StyleDataGridView(dgvTransactions);
            StyleDataGridView(dgvProducts);

            // Disable header clicks completely
            dgvTransactions.ColumnHeaderMouseClick += (s, ev) =>
            {
                dgvTransactions.ClearSelection(); // remove selection caused by click
            };
            dgvTransactions.SelectionChanged += (s, ev) =>
            {
                if (dgvTransactions.CurrentCell != null && dgvTransactions.CurrentCell.RowIndex < 0)
                    dgvTransactions.ClearSelection();
            };

            dgvTransactions.DataBindingComplete += (s, ev) =>
            {
                dgvTransactions.ClearSelection();
                FixColumnOrder();
            };

            rbMonthly.CheckedChanged += ReportModeChanged;
            rbTransaction.CheckedChanged += ReportModeChanged;
            rbDaily.CheckedChanged += ReportModeChanged;
            rbAll.CheckedChanged += ReportModeChanged;

            ReportModeChanged(null, null);
            LoadTransactions();
        }

        private void ReportModeChanged(object sender, EventArgs e)
        {
            if (rbMonthly.Checked)
            {
                label2.Visible = false;
                dgvProducts.Visible = false;
            }
            else
            {
                label2.Visible = true;
                dgvProducts.Visible = true;
            }
        }

        private void StyleDataGridView(DataGridView dgv)
        {
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = SystemColors.InactiveCaption;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible = false;
            dgv.GridColor = Color.FromArgb(230, 230, 230);
            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeight = 35;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(45, 45, 45);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            dgv.RowTemplate.Height = 32;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private void FixColumnOrder()
        {
            if (dgvTransactions.Columns.Contains("Total"))
                dgvTransactions.Columns["Total"].DisplayIndex = dgvTransactions.Columns.Count - 1;

            if (dgvTransactions.Columns.Contains("Total Delivery Fees"))
                dgvTransactions.Columns["Total Delivery Fees"].DisplayIndex = dgvTransactions.Columns.Count - 1;

            if (dgvTransactions.Columns.Contains("Delivery Fee"))
                dgvTransactions.Columns["Delivery Fee"].DisplayIndex = dgvTransactions.Columns.Count - 2;
        }

        private void Radio_CheckedChanged(object sender, EventArgs e)
        {
            if (((RadioButton)sender).Checked)
            {
                LoadTransactions();
                if (!rbTransaction.Checked)
                {
                    dgvProducts.DataSource = null;
                    selectedTransactionNumber = null;
                }
            }
        }

        private void DatePicker_ValueChanged(object sender, EventArgs e)
        {
            LoadTransactions();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            LoadTransactions();
        }

        private void LoadTransactions()
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                MySqlCommand cmd;

                if (rbDaily.Checked || rbTransaction.Checked)
                {
                    cmd = new MySqlCommand(@"
                        SELECT transaction_number AS `Transaction #`,
                               cashier_name AS `Cashier`,
                               transaction_date AS `Date/Time`,
                               payment_type AS `Payment`,
                               delivery_fee AS `Delivery Fee`,
                               total_amount AS `Total`
                        FROM tbl_transactions
                        WHERE DATE(transaction_date) = @date", conn);
                    cmd.Parameters.AddWithValue("@date", datePicker.Value.Date);
                }
                else if (rbMonthly.Checked)
                {
                    cmd = new MySqlCommand(@"
                        SELECT MONTHNAME(t.transaction_date) AS `Month`,
                               IFNULL(SUM(items.TotalItemsSold), 0) AS `Items Sold`,
                               SUM(t.total_amount) AS `Total`,
                               SUM(t.delivery_fee) AS `Total Delivery Fees`
                        FROM tbl_transactions t
                        LEFT JOIN (
                            SELECT transaction_number, SUM(quantity) AS TotalItemsSold
                            FROM tbl_transaction_items
                            GROUP BY transaction_number
                        ) AS items ON t.transaction_number = items.transaction_number
                        WHERE YEAR(t.transaction_date) = @year
                        GROUP BY MONTH(t.transaction_date)
                        ORDER BY MONTH(t.transaction_date)", conn);
                    cmd.Parameters.AddWithValue("@year", datePicker.Value.Year);
                }
                else
                {
                    cmd = new MySqlCommand(@"
                        SELECT transaction_number AS `Transaction #`,
                               cashier_name AS `Cashier`,
                               transaction_date AS `Date/Time`,
                               payment_type AS `Payment`,
                               delivery_fee AS `Delivery Fee`,
                               total_amount AS `Total`
                        FROM tbl_transactions
                        ORDER BY transaction_date DESC", conn);
                }

                DataTable dt = new DataTable();
                new MySqlDataAdapter(cmd).Fill(dt);
                dgvTransactions.DataSource = dt;
                FixColumnOrder();

                decimal totalSales = 0m;
                decimal totalDeliveryFees = 0m;

                foreach (DataRow row in dt.Rows)
                {
                    if (rbMonthly.Checked)
                    {
                        if (decimal.TryParse(row["Total"].ToString(), out decimal t)) totalSales += t;
                        if (decimal.TryParse(row["Total Delivery Fees"].ToString(), out decimal f)) totalDeliveryFees += f;
                    }
                    else
                    {
                        if (decimal.TryParse(row["Total"].ToString(), out decimal t)) totalSales += t;
                        if (dt.Columns.Contains("Delivery Fee") && decimal.TryParse(row["Delivery Fee"].ToString(), out decimal f)) totalDeliveryFees += f;
                    }
                }

                lblTotalSales.Text = $"Total Sales: ₱{totalSales:N2} | Total Delivery Fees: ₱{totalDeliveryFees:N2}";

                if (!rbTransaction.Checked)
                {
                    dgvProducts.DataSource = null;
                    selectedTransactionNumber = null;
                }
            }
        }

        private void dgvTransactions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if ((rbTransaction.Checked || rbAll.Checked) && dgvTransactions.Columns.Contains("Transaction #"))
            {
                var row = dgvTransactions.Rows[e.RowIndex];
                var cellValue = row.Cells["Transaction #"].Value;
                if (cellValue != null)
                {
                    selectedTransactionNumber = cellValue.ToString();
                    using (MySqlConnection conn = new MySqlConnection(connString))
                    {
                        conn.Open();
                        string query = @"
                            SELECT product_desc AS 'Product', quantity AS 'Qty', price AS 'Price', total AS 'Subtotal'
                            FROM tbl_transaction_items
                            WHERE transaction_number = @transNo";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@transNo", selectedTransactionNumber);
                        DataTable dt = new DataTable();
                        new MySqlDataAdapter(cmd).Fill(dt);
                        dgvProducts.DataSource = dt;
                    }
                }
            }
            else
            {
                dgvProducts.DataSource = null;
                selectedTransactionNumber = null;
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            printPreviewDialog.ShowDialog();
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font titleFont = new Font("Segoe UI", 14, FontStyle.Bold);
            Font headerFont = new Font("Segoe UI", 10, FontStyle.Bold);
            Font bodyFont = new Font("Segoe UI", 9);
            float y = 40;

            e.Graphics.DrawString("Sales Report", titleFont, Brushes.Black, new PointF(50, y));
            y += 30;

            decimal totalDeliveryFees = 0m;

            if (rbMonthly.Checked)
            {
                e.Graphics.DrawString("Month", headerFont, Brushes.Black, 50, y);
                e.Graphics.DrawString("Items Sold", headerFont, Brushes.Black, 200, y);
                e.Graphics.DrawString("Total", headerFont, Brushes.Black, 320, y);
                e.Graphics.DrawString("Delivery Fees", headerFont, Brushes.Black, 440, y);
                y += 25;

                foreach (DataGridViewRow row in dgvTransactions.Rows)
                {
                    if (row.IsNewRow) continue;
                    e.Graphics.DrawString(row.Cells["Month"].Value.ToString(), bodyFont, Brushes.Black, 50, y);
                    e.Graphics.DrawString(row.Cells["Items Sold"].Value.ToString(), bodyFont, Brushes.Black, 200, y);
                    e.Graphics.DrawString(row.Cells["Total"].Value.ToString(), bodyFont, Brushes.Black, 320, y);
                    e.Graphics.DrawString(row.Cells["Total Delivery Fees"].Value.ToString(), bodyFont, Brushes.Black, 440, y);
                    if (decimal.TryParse(row.Cells["Total Delivery Fees"].Value.ToString(), out decimal f)) totalDeliveryFees += f;
                    y += 20;
                }
            }
            else
            {
                e.Graphics.DrawString("Transaction #", headerFont, Brushes.Black, 50, y);
                e.Graphics.DrawString("Cashier", headerFont, Brushes.Black, 170, y);
                e.Graphics.DrawString("Date/Time", headerFont, Brushes.Black, 300, y);
                e.Graphics.DrawString("Payment", headerFont, Brushes.Black, 450, y);
                e.Graphics.DrawString("Delivery Fee", headerFont, Brushes.Black, 560, y);
                e.Graphics.DrawString("Total", headerFont, Brushes.Black, 650, y);
                y += 25;

                foreach (DataGridViewRow row in dgvTransactions.Rows)
                {
                    if (row.IsNewRow) continue;
                    e.Graphics.DrawString(row.Cells["Transaction #"].Value.ToString(), bodyFont, Brushes.Black, 50, y);
                    e.Graphics.DrawString(row.Cells["Cashier"].Value.ToString(), bodyFont, Brushes.Black, 170, y);
                    e.Graphics.DrawString(row.Cells["Date/Time"].Value.ToString(), bodyFont, Brushes.Black, 300, y);
                    e.Graphics.DrawString(row.Cells["Payment"].Value.ToString(), bodyFont, Brushes.Black, 450, y);
                    e.Graphics.DrawString(row.Cells["Delivery Fee"].Value.ToString(), bodyFont, Brushes.Black, 560, y);
                    e.Graphics.DrawString(row.Cells["Total"].Value.ToString(), bodyFont, Brushes.Black, 650, y);
                    if (decimal.TryParse(row.Cells["Delivery Fee"].Value.ToString(), out decimal f)) totalDeliveryFees += f;
                    y += 20;
                }
            }

            y += 30;
            e.Graphics.DrawString(lblTotalSales.Text, new Font("Segoe UI", 11, FontStyle.Bold), Brushes.Black, new PointF(50, y));
            y += 25;
            e.Graphics.DrawString("Total Delivery Fees: ₱" + totalDeliveryFees.ToString("N2"),
                new Font("Segoe UI", 11, FontStyle.Bold), Brushes.Black, new PointF(50, y));
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string filterText = txtSearch.Text.Trim();
            if (dgvTransactions.DataSource is DataTable dt)
            {
                dt.DefaultView.RowFilter = string.IsNullOrEmpty(filterText) ?
                    "" :
                    $"Convert([Transaction #], 'System.String') LIKE '%{filterText}%' OR Cashier LIKE '%{filterText}%' OR Payment LIKE '%{filterText}%'";
            }
        }
    }
}

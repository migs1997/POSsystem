using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace POS
{
    public partial class ReportsForm : Form
    {
        private IMongoDatabase db;
        private string mongoConnString = "mongodb+srv://MobApp:admin123@cluster0.k28aler.mongodb.net/mobapp?retryWrites=true&w=majority&appName=Cluster0";

        private PrintDocument printDocument;
        private PrintPreviewDialog printPreviewDialog;

        public ReportsForm()
        {
            InitializeComponent();

            var client = new MongoClient(mongoConnString);
            db = client.GetDatabase("mobapp");

            printDocument = new PrintDocument();
            printDocument.PrintPage += PrintDocument_PrintPage;

            printPreviewDialog = new PrintPreviewDialog
            {
                Document = printDocument,
                Width = 800,
                Height = 600,
                StartPosition = FormStartPosition.CenterParent
            };
        }

        // --- Report Type Properties ---
        private bool IsDaily => cbReportType.SelectedItem?.ToString() == "Daily Report";
        private bool IsWeekly => cbReportType.SelectedItem?.ToString() == "Weekly Report";
        private bool IsMonthly => cbReportType.SelectedItem?.ToString() == "Monthly Report";
        private bool IsAll => cbReportType.SelectedItem?.ToString() == "All Transactions";
        private bool IsRefunded => cbReportType.SelectedItem?.ToString() == "Refunded Transactions";

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            datePicker.Value = DateTime.Now;
            datePicker.Checked = false; // disables date filtering initially

            cbReportType.Items.Clear();
            cbReportType.Items.AddRange(new object[]
            {
        "All Transactions",
        "Daily Report",
        "Weekly Report",
        "Monthly Report",
        "Refunded Transactions"
            });
            cbReportType.SelectedIndex = 0;

            cbReportType.SelectedIndexChanged += (s, ev) =>
            {
                UpdateDatePickerVisibility();
                LoadTransactions();
            };

            datePicker.ValueChanged += (s, ev) =>
            {
                // Only reload when date is picked and Daily/Weekly is selected
                if (IsDaily || IsWeekly)
                    LoadTransactions();
            };

            StyleDataGridView(dgvTransactions);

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

            dgvTransactions.CellClick -= dgvTransactions_CellClick;
            dgvTransactions.CellClick += DgvTransactions_CellClick_OpenDetails;

            UpdateDatePickerVisibility();

            LoadTransactions();
        }

        // Helper method to show/hide datePicker
        private void UpdateDatePickerVisibility()
        {
            if (IsAll || IsMonthly || IsRefunded)
            {
                datePicker.Visible = false;
                label1.Visible = false;
            }
            else if (IsDaily || IsWeekly)
            {
                datePicker.Visible = true;
                label1.Visible = true;
            }
        }




        private void dgvTransactions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Placeholder for designer reference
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
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.HotPink;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeight = 50;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(45, 45, 45);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            dgv.RowTemplate.Height = 40;

            foreach (DataGridViewColumn col in dgv.Columns)
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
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

        private void LoadTransactions()
        {
            var transactionsColl = db.GetCollection<BsonDocument>("transactions");
            var ordersColl = db.GetCollection<BsonDocument>("orders");
            DataTable dt = new DataTable();

            DateTime selectedDate = datePicker.Value.Date;
            DateTime startOfWeek = selectedDate.AddDays(-(int)selectedDate.DayOfWeek);
            DateTime endOfWeek = startOfWeek.AddDays(7);

            if (IsDaily || IsWeekly || IsAll || IsRefunded)
            {
                // Columns for All/Daily/Weekly/Refunded
                dt.Columns.Add("Transaction #");
                dt.Columns.Add("Cashier");
                dt.Columns.Add("Customer");
                dt.Columns.Add("Date/Time", typeof(DateTime));
                dt.Columns.Add("Payment");
                dt.Columns.Add("Delivery Fee");
                dt.Columns.Add("Total");

                // --- Transactions ---
                var transactionsFilter = IsRefunded
                    ? Builders<BsonDocument>.Filter.Eq("status", "refunded")
                    : Builders<BsonDocument>.Filter.Ne("status", "refunded");

                var transactionsSort = IsRefunded
                    ? Builders<BsonDocument>.Sort.Descending("refunded_at")
                    : Builders<BsonDocument>.Sort.Descending("transaction_date");

                var transactions = transactionsColl.Find(transactionsFilter).Sort(transactionsSort).ToList();

                foreach (var t in transactions)
                {
                    DateTime tDate = IsRefunded
                        ? (t.Contains("refunded_at") && t["refunded_at"] != BsonNull.Value
                            ? t.GetValue("refunded_at").ToUniversalTime().ToLocalTime()
                            : DateTime.MinValue)
                        : (t.Contains("transaction_date") && t["transaction_date"] != BsonNull.Value
                            ? t.GetValue("transaction_date").ToUniversalTime().ToLocalTime()
                            : DateTime.MinValue);

                    if ((IsDaily && tDate.Date != selectedDate) ||
                        (IsWeekly && (tDate < startOfWeek || tDate >= endOfWeek)))
                        continue;

                    dt.Rows.Add(
                        t.GetValue("transaction_number", "").AsString,
                        t.GetValue("cashier_name", "").AsString,
                        t.GetValue("customer_name", "").AsString,
                        tDate,
                        t.GetValue("payment_type", "").AsString,
                        t.GetValue("delivery_fee", 0).ToDecimal(),
                        t.GetValue("total_amount", 0).ToDecimal()
                    );
                }

                // --- Orders ---
                var ordersFilter = IsRefunded
                    ? Builders<BsonDocument>.Filter.Eq("Status", "refunded")
                    : Builders<BsonDocument>.Filter.Ne("Status", "refunded");

                var ordersSort = IsRefunded
                    ? Builders<BsonDocument>.Sort.Descending("refunded_at")
                    : Builders<BsonDocument>.Sort.Descending("CompletedAt");

                var orders = ordersColl.Find(ordersFilter).Sort(ordersSort).ToList();

                foreach (var o in orders)
                {
                    DateTime oDate = IsRefunded
                        ? (o.Contains("refunded_at") && o["refunded_at"] != BsonNull.Value
                            ? o.GetValue("refunded_at").ToUniversalTime().ToLocalTime()
                            : DateTime.MinValue)
                        : (o.Contains("CompletedAt") && o["CompletedAt"] != BsonNull.Value
                            ? o.GetValue("CompletedAt").ToUniversalTime().ToLocalTime()
                            : DateTime.MinValue);

                    if ((IsDaily && oDate.Date != selectedDate) ||
                        (IsWeekly && (oDate < startOfWeek || oDate >= endOfWeek)))
                        continue;

                    dt.Rows.Add(
                        o.GetValue("_id", "").ToString(),
                        "",
                        o.GetValue("Name", "").AsString,
                        oDate,
                        o.GetValue("PaymentMethod", "").AsString,
                        o.GetValue("ShippingFee", 0).ToDecimal(),
                        o.GetValue("Total", 0).ToDecimal()
                    );
                }
            }
            else if (IsMonthly)
            {
                dt.Columns.Add("Month");
                dt.Columns.Add("Items Sold");
                dt.Columns.Add("Total");
                dt.Columns.Add("Total Delivery Fees");

                var allTransactions = transactionsColl.Find(Builders<BsonDocument>.Filter.Empty).ToList();
                var allOrders = ordersColl.Find(Builders<BsonDocument>.Filter.Eq("Status", "COMPLETED")).ToList();
                var combined = allTransactions.Concat(allOrders).ToList();

                var monthlyGroups = combined.GroupBy(t =>
                {
                    DateTime dateValue = t.Contains("transaction_date") && t["transaction_date"] != BsonNull.Value
                        ? t.GetValue("transaction_date").ToUniversalTime().ToLocalTime()
                        : t.Contains("CreatedAt") && t["CreatedAt"] != BsonNull.Value
                            ? t.GetValue("CreatedAt").ToUniversalTime().ToLocalTime()
                            : DateTime.MinValue;
                    return new { dateValue.Year, dateValue.Month };
                }).OrderByDescending(g => g.Key.Year).ThenByDescending(g => g.Key.Month);

                foreach (var g in monthlyGroups)
                {
                    int itemsSold = 0;
                    decimal total = 0m;
                    decimal delivery = 0m;

                    foreach (var t in g)
                    {
                        if (!IsRefunded)
                        {
                            if (t.Contains("status") && t["status"] == "refunded") continue;
                            if (t.Contains("Status") && t["Status"].AsString == "refunded") continue;
                        }

                        if (t.Contains("transaction_number"))
                        {
                            var itemsColl = db.GetCollection<BsonDocument>("transaction_items");
                            var transNo = t.GetValue("transaction_number", "").AsString;
                            var items = itemsColl.Find(Builders<BsonDocument>.Filter.Eq("transaction_number", transNo)).ToList();
                            itemsSold += items.Sum(i => i.GetValue("quantity", 0).ToInt32());
                            total += t.GetValue("total_amount", 0).ToDecimal();
                            delivery += t.GetValue("delivery_fee", 0).ToDecimal();
                        }
                        else
                        {
                            var itemsArray = t.GetValue("Items", new BsonArray()).AsBsonArray;
                            itemsSold += itemsArray.Sum(i => i["Quantity"].ToInt32());
                            total += t.GetValue("Total", 0).ToDecimal();
                            delivery += t.GetValue("ShippingFee", 0).ToDecimal();
                        }
                    }

                    dt.Rows.Add(
                        new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMMM yyyy"),
                        itemsSold,
                        total,
                        delivery
                    );
                }
            }

            // --- Sort Data ---
            DataView view = dt.DefaultView;
            if (dt.Columns.Contains("Date/Time"))
                view.Sort = "[Date/Time] DESC";
            else if (dt.Columns.Contains("Month"))
                view.Sort = "Month DESC";

            dgvTransactions.DataSource = view.ToTable();
            FixColumnOrder();

            // --- Totals ---
            decimal totalSales = 0m, totalDeliveryFees = 0m;
            foreach (DataRow row in dt.Rows)
            {
                if (IsMonthly)
                {
                    decimal.TryParse(row["Total"].ToString(), out decimal t);
                    decimal.TryParse(row["Total Delivery Fees"].ToString(), out decimal f);
                    totalSales += t;
                    totalDeliveryFees += f;
                }
                else
                {
                    decimal.TryParse(row["Total"].ToString(), out decimal t);
                    decimal.TryParse(row["Delivery Fee"].ToString(), out decimal f);
                    totalSales += t;
                    totalDeliveryFees += f;
                }
            }

            // --- Total Refund ---
            decimal totalRefund = 0m;
            totalRefund += transactionsColl.Find(Builders<BsonDocument>.Filter.Eq("status", "refunded"))
                                           .Sort(Builders<BsonDocument>.Sort.Descending("refunded_at"))
                                           .ToList()
                                           .Sum(t => t.GetValue("total_amount", 0).ToDecimal());

            totalRefund += ordersColl.Find(Builders<BsonDocument>.Filter.Eq("Status", "refunded"))
                                     .Sort(Builders<BsonDocument>.Sort.Descending("refunded_at"))
                                     .ToList()
                                     .Sum(o => o.GetValue("Total", 0).ToDecimal());

            lblTotalSales.Text = $"Total Sales: ₱{totalSales:N2} | Total Delivery Fees: ₱{totalDeliveryFees:N2} | Total Refund: ₱{totalRefund:N2}";
        }




        private void DgvTransactions_CellClick_OpenDetails(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || IsMonthly) return;

                var row = dgvTransactions.Rows[e.RowIndex];
                var cellValue = row.Cells["Transaction #"].Value;
                if (cellValue == null) return;

                string txnId = cellValue.ToString();

                var detailsForm = new ItemSoldDetailsForm(db, txnId)
                {
                    StartPosition = FormStartPosition.CenterParent
                };


                detailsForm.FormClosed += (s, ev) => LoadTransactions();
                detailsForm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening details: " + ex.Message);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (printPreviewDialog != null)
                printPreviewDialog.ShowDialog();
            else
                MessageBox.Show("Print preview is not initialized properly.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (dgvTransactions == null || dgvTransactions.Rows.Count == 0)
            {
                e.Graphics.DrawString("No data available to print.", new Font("Segoe UI", 12, FontStyle.Bold), Brushes.Black, new PointF(100, 100));
                return;
            }

            Font titleFont = new Font("Segoe UI", 14, FontStyle.Bold);
            Font headerFont = new Font("Segoe UI", 10, FontStyle.Bold);
            Font bodyFont = new Font("Segoe UI", 9);
            float y = 40;

            e.Graphics.DrawString("Sales Report", titleFont, Brushes.Black, new PointF(50, y));
            y += 30;

            decimal totalDeliveryFees = 0m;

            if (IsMonthly)
            {
                e.Graphics.DrawString("Month", headerFont, Brushes.Black, 50, y);
                e.Graphics.DrawString("Items Sold", headerFont, Brushes.Black, 200, y);
                e.Graphics.DrawString("Total", headerFont, Brushes.Black, 320, y);
                e.Graphics.DrawString("Delivery Fees", headerFont, Brushes.Black, 440, y);
                y += 25;

                foreach (DataGridViewRow row in dgvTransactions.Rows)
                {
                    if (row.IsNewRow) continue;

                    e.Graphics.DrawString(row.Cells["Month"].Value?.ToString() ?? "", bodyFont, Brushes.Black, 50, y);
                    e.Graphics.DrawString(row.Cells["Items Sold"].Value?.ToString() ?? "", bodyFont, Brushes.Black, 200, y);
                    e.Graphics.DrawString(row.Cells["Total"].Value?.ToString() ?? "", bodyFont, Brushes.Black, 320, y);
                    e.Graphics.DrawString(row.Cells["Total Delivery Fees"].Value?.ToString() ?? "", bodyFont, Brushes.Black, 440, y);

                    if (decimal.TryParse(row.Cells["Total Delivery Fees"].Value?.ToString(), out decimal f)) totalDeliveryFees += f;
                    y += 20;
                }
            }
            else
            {
                e.Graphics.DrawString("Transaction #", headerFont, Brushes.Black, 50, y);
                e.Graphics.DrawString("Cashier", headerFont, Brushes.Black, 170, y);
                e.Graphics.DrawString("Customer", headerFont, Brushes.Black, 300, y);
                e.Graphics.DrawString("Date/Time", headerFont, Brushes.Black, 450, y);
                e.Graphics.DrawString("Payment", headerFont, Brushes.Black, 560, y);
                e.Graphics.DrawString("Delivery Fee", headerFont, Brushes.Black, 650, y);
                e.Graphics.DrawString("Total", headerFont, Brushes.Black, 740, y);
                y += 25;

                foreach (DataGridViewRow row in dgvTransactions.Rows)
                {
                    if (row.IsNewRow) continue;

                    e.Graphics.DrawString(row.Cells["Transaction #"].Value?.ToString() ?? "", bodyFont, Brushes.Black, 50, y);
                    e.Graphics.DrawString(row.Cells["Cashier"].Value?.ToString() ?? "", bodyFont, Brushes.Black, 170, y);
                    e.Graphics.DrawString(row.Cells["Customer"].Value?.ToString() ?? "", bodyFont, Brushes.Black, 300, y);
                    e.Graphics.DrawString(row.Cells["Date/Time"].Value?.ToString() ?? "", bodyFont, Brushes.Black, 450, y);
                    e.Graphics.DrawString(row.Cells["Payment"].Value?.ToString() ?? "", bodyFont, Brushes.Black, 560, y);
                    e.Graphics.DrawString(row.Cells["Delivery Fee"].Value?.ToString() ?? "", bodyFont, Brushes.Black, 650, y);
                    e.Graphics.DrawString(row.Cells["Total"].Value?.ToString() ?? "", bodyFont, Brushes.Black, 740, y);

                    if (decimal.TryParse(row.Cells["Delivery Fee"].Value?.ToString(), out decimal f)) totalDeliveryFees += f;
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
                if (dt.Columns.Contains("Transaction #"))
                {
                    dt.DefaultView.RowFilter = string.IsNullOrEmpty(filterText)
                        ? ""
                        : $"Convert([Transaction #], 'System.String') LIKE '%{filterText}%' OR Cashier LIKE '%{filterText}%' OR Customer LIKE '%{filterText}%' OR Payment LIKE '%{filterText}%'";
                }
                else if (dt.Columns.Contains("Month"))
                {
                    dt.DefaultView.RowFilter = string.IsNullOrEmpty(filterText)
                        ? ""
                        : $"Month LIKE '%{filterText}%'";
                }
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            LoadTransactions();
        }
    }
}

using Guna.UI2.WinForms;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace POS
{
    public partial class DASH : Form
    {
        private MongoClient mongoClient;
        private IMongoDatabase database;

        // Designer-visible buttons
        private Guna2Button btnDaily;
        private Guna2Button btnWeekly;
        private Guna2Button btnMonthly;
        private Guna2Button btnYearly;

        public DASH()
        {
            InitializeComponent();

            if (IsInDesignMode())
                return;

            // Attach click events here (after InitializeComponent)
            btnDaily.Click += BtnDaily_Click;
            btnWeekly.Click += BtnWeekly_Click;
            btnMonthly.Click += BtnMonthly_Click;
            btnYearly.Click += BtnYearly_Click;
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime ||
                   System.Diagnostics.Process.GetCurrentProcess().ProcessName == "devenv";
        }

        private void DASH_Load(object sender, EventArgs e)
        {
            if (IsInDesignMode())
                return;

            try
            {
                mongoClient = new MongoClient("mongodb+srv://MobApp:admin123@cluster0.k28aler.mongodb.net/mobapp");
                database = mongoClient.GetDatabase("mobapp");

                LoadSummaryCards();
                LoadSalesChart("weekly"); // default
                LoadTopProductsChart();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard: " + ex.Message);
            }
        }

        // ====================== BUTTON CLICK HANDLERS ======================
        private void BtnDaily_Click(object sender, EventArgs e) => LoadSalesChart("daily");
        private void BtnWeekly_Click(object sender, EventArgs e) => LoadSalesChart("weekly");
        private void BtnMonthly_Click(object sender, EventArgs e) => LoadSalesChart("monthly");
        private void BtnYearly_Click(object sender, EventArgs e) => LoadSalesChart("yearly");

        // ====================== SUMMARY CARDS ======================
        private void LoadSummaryCards()
        {
            var transactions = database.GetCollection<BsonDocument>("transactions");
            var items = database.GetCollection<BsonDocument>("transaction_items");
            var orders = database.GetCollection<BsonDocument>("orders");
            var phCulture = new CultureInfo("en-PH");

            // ====================== FILTERS ======================
            var nonRefundedFilter = Builders<BsonDocument>.Filter.Ne("status", "refunded");
            var refundedFilter = Builders<BsonDocument>.Filter.Eq("status", "refunded");
            var orderNonRefundedFilter = Builders<BsonDocument>.Filter.Ne("Status", "refunded");
            var orderRefundedFilter = Builders<BsonDocument>.Filter.Eq("Status", "refunded");

            // ====================== TOTAL SALES ======================
            decimal totalSales = 0m;

            // POS sales (non-refunded)
            var posSalesDocs = transactions.Find(nonRefundedFilter).ToList();
            totalSales += posSalesDocs.Sum(t => t.GetValue("total_amount", 0).ToDecimal());

            // Mobile sales (non-refunded)
            var mobileOrders = orders.Find(orderNonRefundedFilter).ToList();
            totalSales += mobileOrders.Sum(o => o.GetValue("Total", 0).ToDecimal());

            lblSales.Text = totalSales.ToString("C0", phCulture);

            // ====================== ITEMS SOLD (exclude refunded) ======================
            int totalItemsSold = 0;

            // POS refunded transaction numbers
            var refundedTransNos = transactions.Find(refundedFilter).ToList()
                                               .Select(t => t.GetValue("transaction_number", "").AsString)
                                               .ToHashSet();

            // POS items (exclude refunded transactions)
            var posItemDocs = items.Find(Builders<BsonDocument>.Filter.Empty).ToList();
            totalItemsSold += posItemDocs
                .Where(i => !refundedTransNos.Contains(i.GetValue("transaction_number", "").AsString))
                .Sum(i => i.GetValue("quantity", 0).ToInt32());

            // Mobile refunded order IDs
            var refundedOrderIds = orders.Find(orderRefundedFilter).ToList()
                                         .Select(o => o.GetValue("_id", "").ToString())
                                         .ToHashSet();

            // Mobile order items (exclude refunded orders)
            foreach (var order in mobileOrders)
            {
                if (refundedOrderIds.Contains(order.GetValue("_id", "").ToString()))
                    continue;

                if (order.Contains("Items"))
                {
                    var arr = order["Items"].AsBsonArray;
                    totalItemsSold += arr.Sum(i => i["Quantity"].ToInt32());
                }
            }

            lblSold.Text = totalItemsSold.ToString("N0");

            // ====================== TOTAL DELIVERY FEES ======================
            decimal totalDelivery = 0m;
            totalDelivery += posSalesDocs.Sum(t => t.GetValue("delivery_fee", 0).ToDecimal());
            totalDelivery += mobileOrders.Sum(o => o.GetValue("ShippingFee", 0).ToDecimal());
            lblProductsCount.Text = totalDelivery.ToString("C0", phCulture);

            // ====================== TOTAL REFUNDS ======================
            decimal totalRefund = 0m;
            var refundedTrans = transactions.Find(refundedFilter).ToList();
            totalRefund += refundedTrans.Sum(t => t.GetValue("total_amount", 0).ToDecimal());

            var refundedOrders = orders.Find(orderRefundedFilter).ToList();
            totalRefund += refundedOrders.Sum(o => o.GetValue("Total", 0).ToDecimal());

            lblTotalStock.Text = totalRefund.ToString("C0", phCulture);
        }


        // ====================== TOP PRODUCTS CHART ======================
        private void LoadTopProductsChart()
        {
            chartTopProducts.Series.Clear();
            chartTopProducts.ChartAreas.Clear();
            chartTopProducts.Titles.Clear();
            chartTopProducts.Legends.Clear();

            ChartArea area = new ChartArea("TopProductsArea");
            chartTopProducts.ChartAreas.Add(area);

            Legend legend = new Legend("ProductsLegend")
            {
                Docking = Docking.Right,
                LegendStyle = LegendStyle.Column
            };
            chartTopProducts.Legends.Add(legend);

            Series series = new Series("Top Products")
            {
                ChartType = SeriesChartType.Doughnut,
                IsValueShownAsLabel = true,
                Legend = "ProductsLegend"
            };
            chartTopProducts.Series.Add(series);

            var transItems = database.GetCollection<BsonDocument>("transaction_items");
            var orders = database.GetCollection<BsonDocument>("orders");

            // Exclude refunded
            var posRefundFilter = Builders<BsonDocument>.Filter.Ne("status", "refunded");
            var orderRefundFilter = Builders<BsonDocument>.Filter.Ne("Status", "refunded");

            // POS items
            var posItems = transItems.Find(Builders<BsonDocument>.Filter.Empty).ToList();
            var trans = database.GetCollection<BsonDocument>("transactions").Find(posRefundFilter).ToList();

            // Filter items by non-refunded transactions
            var validTransNos = trans.Select(t => t.GetValue("transaction_number", "").AsString).ToHashSet();
            var filteredItems = posItems.Where(i => validTransNos.Contains(i.GetValue("transaction_number", "").AsString)).ToList();

            // Mobile items (fixed type inference)
            var orderData = orders.Find(orderRefundFilter).ToList();
            var mobileItems = orderData.SelectMany(o =>
            {
                if (!o.Contains("Items") || !o["Items"].IsBsonArray)
                    return Enumerable.Empty<(string Product, int Quantity)>();

                return o["Items"].AsBsonArray
                    .Where(i => i.IsBsonDocument && i.AsBsonDocument.Contains("Name") && i.AsBsonDocument.Contains("Quantity"))
                    .Select(i => (
                        Product: i["Name"].AsString,
                        Quantity: i["Quantity"].ToInt32()
                    ));
            }).ToList();


            // Combine
            var combined = filteredItems
                .GroupBy(i => i.GetValue("product_desc", "").AsString)
                .Select(g => new { Product = g.Key, Sold = g.Sum(x => x.GetValue("quantity", 0).ToInt32()) })
                .Concat(mobileItems.GroupBy(m => m.Product)
                    .Select(g => new { Product = g.Key, Sold = g.Sum(x => x.Quantity) }))
                .GroupBy(x => x.Product)
                .Select(g => new { Product = g.Key, Sold = g.Sum(x => x.Sold) })
                .OrderByDescending(x => x.Sold)
                .ToList();

            Color[] palette = new[]
            {
                Color.FromArgb(52,152,219),
                Color.FromArgb(46,204,113),
                Color.FromArgb(231,76,60),
                Color.FromArgb(155,89,182),
                Color.FromArgb(241,196,15),
                Color.FromArgb(52,73,94)
            };

            int colorIndex = 0;
            int othersTotal = 0;

            for (int i = 0; i < combined.Count; i++)
            {
                string product = combined[i].Product;
                int sold = combined[i].Sold;

                if (i < 5)
                {
                    int pointIndex = series.Points.AddXY(product, sold);
                    series.Points[pointIndex].Color = palette[colorIndex++ % palette.Length];
                }
                else
                {
                    othersTotal += sold;
                }
            }

            if (othersTotal > 0)
                series.Points.AddXY("Others", othersTotal);

            chartTopProducts.Titles.Add("Top Products");
        }

        // ====================== SALES CHART ======================
        private void LoadSalesChart(string timeframe)
        {
            chartMonthlySales.Series.Clear();
            chartMonthlySales.ChartAreas.Clear();
            chartMonthlySales.Titles.Clear();

            ChartArea area = new ChartArea("SalesArea") { BackColor = Color.Transparent };
            chartMonthlySales.ChartAreas.Add(area);

            Series series = new Series("Sales")
            {
                ChartType = SeriesChartType.Spline,
                BorderWidth = 4,
                Color = Color.FromArgb(52, 152, 219),
                IsValueShownAsLabel = true,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8
            };
            chartMonthlySales.Series.Add(series);

            var transactions = database.GetCollection<BsonDocument>("transactions");
            var orders = database.GetCollection<BsonDocument>("orders");

            var phCulture = new CultureInfo("en-PH");

            // Filter out refunded
            var posFilter = Builders<BsonDocument>.Filter.Ne("status", "refunded");
            var orderFilter = Builders<BsonDocument>.Filter.Ne("Status", "refunded");

            var posData = transactions.Find(posFilter).ToList();
            var orderData = orders.Find(orderFilter).ToList();

            var combined = posData.Concat(orderData).ToList();

            var grouped = timeframe switch
            {
                "daily" => combined
                    .GroupBy(t => GetTransactionDate(t).ToString("yyyy-MM-dd")),
                "weekly" => combined
                    .GroupBy(t =>
                    {
                        DateTime date = GetTransactionDate(t);
                        var cal = CultureInfo.CurrentCulture.Calendar;
                        int week = cal.GetWeekOfYear(date, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                        return $"{date.Year}-W{week:D2}";
                    }),
                "monthly" => combined
                    .GroupBy(t =>
                    {
                        DateTime date = GetTransactionDate(t);
                        return $"{date:yyyy-MM}";
                    }),
                "yearly" => combined
                    .GroupBy(t =>
                    {
                        DateTime date = GetTransactionDate(t);
                        return date.Year.ToString();
                    }),
                _ => combined
                    .GroupBy(t => GetTransactionDate(t).ToString("yyyy-MM-dd"))
            };


            foreach (var g in grouped.OrderBy(g => g.Key))
            {
                decimal total = g.Sum(t =>
                    t.Contains("total_amount") ? t["total_amount"].ToDecimal() :
                    t.Contains("Total") ? t["Total"].ToDecimal() : 0);

                string label = g.Key; // since now Key is string
                int idx = series.Points.AddXY(label, total);
                series.Points[idx].Label = total.ToString("C0", phCulture);
            }


            chartMonthlySales.Titles.Add($"{char.ToUpper(timeframe[0]) + timeframe.Substring(1)} Sales");
        }

        private DateTime GetTransactionDate(BsonDocument t)
        {
            if (t.Contains("transaction_date") && t["transaction_date"] != BsonNull.Value)
                return t["transaction_date"].ToUniversalTime().ToLocalTime();
            if (t.Contains("CreatedAt") && t["CreatedAt"] != BsonNull.Value)
                return t["CreatedAt"].ToUniversalTime().ToLocalTime();
            return DateTime.MinValue;
        }

        // ====================== HELPERS ======================
        private decimal BsonToDecimal(BsonValue value) =>
            value == null || value.IsBsonNull ? 0 :
            (value.IsDecimal128 ? (decimal)value.AsDecimal128 : Convert.ToDecimal(value));

        private int BsonToInt32(BsonValue value) =>
            value == null || value.IsBsonNull ? 0 : Convert.ToInt32(value);
    }
}

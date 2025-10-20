using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace POS
{
    public partial class DASH : Form
    {
        MySqlConnection conn = new MySqlConnection(
            @"server=localhost;user id=root;password=;database=dbpos;"
        );

        public DASH()
        {
            InitializeComponent();
        }

        private void DASH_Load(object sender, EventArgs e)
        {
            try
            {
                LoadSummaryCards();
                LoadWeeklySalesChart();
                LoadTopProductsChart();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard: " + ex.Message);
            }
        }

        private void LoadSummaryCards()
        {
            // Total delivery amount (instead of total products)
            using (MySqlCommand cmd = new MySqlCommand("SELECT IFNULL(SUM(delivery_fee),0) FROM tbl_transactions", conn))
            {
                conn.Open();
                object res = cmd.ExecuteScalar();
                conn.Close();
                decimal totalDelivery = res == DBNull.Value ? 0 : Convert.ToDecimal(res);
                lblProductsCount.Text = totalDelivery.ToString("C", new CultureInfo("en-PH")); // Use currency format
            }

            // Total stock quantity
            using (MySqlCommand cmd = new MySqlCommand("SELECT IFNULL(SUM(prod_qty),0) FROM tbl_products", conn))
            {
                conn.Open();
                object res = cmd.ExecuteScalar();
                conn.Close();
                lblTotalStock.Text = (res != DBNull.Value) ? res.ToString() : "0";
            }

            // Total sales
            using (MySqlCommand cmd = new MySqlCommand("SELECT IFNULL(SUM(total_amount),0) FROM tbl_transactions", conn))
            {
                conn.Open();
                object res = cmd.ExecuteScalar();
                conn.Close();
                decimal totalSales = res == DBNull.Value ? 0 : Convert.ToDecimal(res);
                lblSales.Text = totalSales.ToString("C", new CultureInfo("en-PH"));
            }

            // Total items sold
            using (MySqlCommand cmd = new MySqlCommand("SELECT IFNULL(SUM(quantity),0) FROM tbl_transaction_items", conn))
            {
                conn.Open();
                object res = cmd.ExecuteScalar();
                conn.Close();
                lblSold.Text = (res != DBNull.Value) ? res.ToString() : "0";
            }
        }

        private void LoadWeeklySalesChart()
        {
            chartMonthlySales.Series.Clear();
            chartMonthlySales.ChartAreas.Clear();
            chartMonthlySales.Titles.Clear();

            ChartArea area = new ChartArea("WeeklySalesArea");
            area.BackColor = System.Drawing.Color.WhiteSmoke;
            area.AxisX.Title = "Week";
            area.AxisX.TitleFont = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            area.AxisX.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 9);
            area.AxisY.Title = "Sales (₱)";
            area.AxisY.TitleFont = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            area.AxisY.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 9);
            area.AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            area.AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chartMonthlySales.ChartAreas.Add(area);

            Series series = new Series("Weekly Sales");
            series.ChartType = SeriesChartType.Spline;
            series.BorderWidth = 3;
            series.Color = System.Drawing.Color.FromArgb(52, 152, 219);
            series.IsValueShownAsLabel = true;
            series.LabelForeColor = System.Drawing.Color.Black;
            series.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            chartMonthlySales.Series.Add(series);

            CultureInfo phCulture = new CultureInfo("en-PH");

            // Fetch last 8 weeks sales
            using (MySqlCommand cmd = new MySqlCommand(@"
        SELECT YEAR(transaction_date) AS yr, WEEK(transaction_date, 1) AS wk,
               IFNULL(SUM(total_amount),0) AS sales
        FROM tbl_transactions
        WHERE transaction_date >= DATE_SUB(CURDATE(), INTERVAL 8 WEEK)
        GROUP BY YEAR(transaction_date), WEEK(transaction_date, 1)
        ORDER BY yr, wk", conn))
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int yr = reader.GetInt32("yr");
                    int wk = reader.GetInt32("wk");
                    decimal sales = reader.GetDecimal("sales");

                    string label = $"W{wk}"; // You can also do "Week of YYYY-MM-DD" if needed
                    int pointIndex = series.Points.AddXY(label, sales);
                    DataPoint p = series.Points[pointIndex];
                    p.Label = sales.ToString("C0", phCulture);
                }
                reader.Close();
                conn.Close();
            }

            chartMonthlySales.Titles.Add("Weekly Sales (Last 8 Weeks)");
            chartMonthlySales.Titles[0].Font = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold);
            chartMonthlySales.Titles[0].ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            chartMonthlySales.BackColor = System.Drawing.Color.White;
        }




        private void LoadTopProductsChart()
        {
            // Clear previous chart data
            chartTopProducts.Series.Clear();
            chartTopProducts.ChartAreas.Clear();
            chartTopProducts.Titles.Clear();
            chartTopProducts.Legends.Clear();

            // Chart area
            ChartArea area = new ChartArea("TopProductsArea");
            area.BackColor = System.Drawing.Color.WhiteSmoke;
            chartTopProducts.ChartAreas.Add(area);

            // Legend on the left
            Legend legend = new Legend("ProductsLegend");
            legend.Docking = Docking.Left;
            legend.Alignment = StringAlignment.Center;
            legend.LegendStyle = LegendStyle.Table;
            legend.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            chartTopProducts.Legends.Add(legend);

            // Series (no labels on slices)
            Series series = new Series("Top Products");
            series.ChartType = SeriesChartType.Doughnut;
            series.IsValueShownAsLabel = false; // no labels on slices
            series.Legend = "ProductsLegend";
            chartTopProducts.Series.Add(series);

            // Color palette
            System.Drawing.Color[] palette = new System.Drawing.Color[]
            {
        System.Drawing.Color.FromArgb(52, 152, 219),
        System.Drawing.Color.FromArgb(46, 204, 113),
        System.Drawing.Color.FromArgb(231, 76, 60),
        System.Drawing.Color.FromArgb(155, 89, 182),
        System.Drawing.Color.FromArgb(241, 196, 15),
        System.Drawing.Color.FromArgb(52, 73, 94) // color for "Others"
            };

            // Fetch all product sales
            var products = new System.Collections.Generic.List<(string product, int sold)>();
            int totalSold = 0;

            using (MySqlCommand cmd = new MySqlCommand(@"
        SELECT product_desc, IFNULL(SUM(quantity),0) AS sold
        FROM tbl_transaction_items
        GROUP BY product_desc
        ORDER BY sold DESC", conn))
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string product = reader.GetString("product_desc");
                    int sold = reader.GetInt32("sold");
                    products.Add((product, sold));
                    totalSold += sold;
                }

                reader.Close();
                conn.Close();
            }

            // Add top 5 products
            int i = 0;
            int othersTotal = 0;

            for (int idx = 0; idx < products.Count; idx++)
            {
                if (idx < 5)
                {
                    var p = products[idx];
                    int pointIndex = series.Points.AddXY(p.product, p.sold);
                    DataPoint point = series.Points[pointIndex];
                    point.Color = palette[i % palette.Length];
                    point.LegendText = $"{p.product}: {p.sold} pcs";
                    i++;
                }
                else
                {
                    othersTotal += products[idx].sold;
                }
            }

            // Add "Others" if needed
            if (othersTotal > 0)
            {
                int pointIndex = series.Points.AddXY("Others", othersTotal);
                DataPoint point = series.Points[pointIndex];
                point.Color = palette[i % palette.Length];
                point.LegendText = $"Others: {othersTotal} pcs";
            }

            // Add chart title
            chartTopProducts.Titles.Add("Top Products (Dynamic)");
            chartTopProducts.Titles[0].Font = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold);
            chartTopProducts.Titles[0].ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            chartTopProducts.BackColor = System.Drawing.Color.White;
        }







    }
}

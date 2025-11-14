using Guna.UI2.WinForms;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Linq;
using System.Windows.Forms;

namespace POS
{
    public partial class ITEMSS : Form
    {
        private DashboardFrm dashboard;
        private IMongoDatabase db;
        private readonly string mongoConnString = "mongodb+srv://MobApp:admin123@cluster0.k28aler.mongodb.net/mobapp?retryWrites=true&w=majority";
        private readonly string dbName = "mobapp";
        private readonly string collectionName = "products";

        public ITEMSS(DashboardFrm dash)
        {
            InitializeComponent();
            this.dashboard = dash;
            InitializeDatabase();
            LoadDashboardStats();
        }

        // ✅ Connect to MongoDB
        private void InitializeDatabase()
        {
            try
            {
                var client = new MongoClient(mongoConnString);
                db = client.GetDatabase(dbName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection failed:\n" + ex.Message, "MongoDB Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✅ Load dashboard statistics
        private async void LoadDashboardStats()
        {
            try
            {
                var productsCollection = db.GetCollection<BsonDocument>(collectionName);

                var products = await productsCollection.Find(Builders<BsonDocument>.Filter.Empty).ToListAsync();

                int totalProducts = products.Count;

                // 🟡 Low stock = prod_qty > 0 && prod_qty <= prod_reorder_level
                int lowStocks = products.Count(p =>
                    p.Contains("prod_qty") && p.Contains("prod_reorder_level") &&
                    p["prod_qty"].ToInt32() > 0 &&
                    p["prod_qty"].ToInt32() <= p["prod_reorder_level"].ToInt32()
                );

                // 🔴 Out of stock = prod_qty <= 0
                int outOfStocks = products.Count(p =>
                    p.Contains("prod_qty") &&
                    p["prod_qty"].ToInt32() <= 0
                );

                // ✅ Update labels
                lblTotalProduct.Text = totalProducts.ToString();
                lblLowStocks.Text = lowStocks.ToString();
                lblOutofStock.Text = outOfStocks.ToString();

                // Optional: color feedback
                if (lowStocks > 0)
                    lblLowStocks.ForeColor = System.Drawing.Color.DarkRed;
                else
                    lblLowStocks.ForeColor = System.Drawing.Color.Gray;

                if (outOfStocks > 0)
                    lblOutofStock.ForeColor = System.Drawing.Color.LavenderBlush;
                else
                    lblOutofStock.ForeColor = System.Drawing.Color.Gray;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching product stats:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 🧭 Navigation Buttons
        private void btnCategory_Click(object sender, EventArgs e)
        {
            dashboard.LoadForm(new CategoryFrm(dashboard));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dashboard.LoadForm(new ProductsFrm(dashboard));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            dashboard.LoadForm(new StockFrm(dashboard));
        }

        private void guna2GradientPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2GradientPanel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MongoDB.Bson;
using MongoDB.Driver;
using Guna.UI2.WinForms;
using System.Threading.Tasks; // <-- Add this for async/await

namespace POS
{
    public partial class posnewFrm : Form
    {
        private MongoClient mongoClient;
        private IMongoDatabase database;

        private decimal cartTotal = 0;
        private string cashierName;
        private string cashierRole;

        private Panel flpBottomSpacer;
        private int bottomSpacerHeight = 30;

        public posnewFrm()
        {
            InitializeComponent();
            this.Resize += (s, e) => { if (flpBottomSpacer != null) EnsureFlowBottomSpacer(); };
            flpProducts.SizeChanged += (s, e) => { if (flpBottomSpacer != null) EnsureFlowBottomSpacer(); };
        }

        public posnewFrm(string username, string role) : this()
        {
            txtSearch.TextChanged += TxtSearch_TextChanged;
            cashierName = username;
            cashierRole = role;
            lblCashier.Text = !string.IsNullOrEmpty(cashierName) && !string.IsNullOrEmpty(cashierRole)
                ? $"{cashierRole}: {cashierName}"
                : "Cashier/Admin: ---";
        }

        // 1. Changed to async void
        private async void posnewFrm_Load(object sender, EventArgs e)
        {
            try
            {
                // This line is fast, but subsequent calls to MongoDB are slow.
                mongoClient = new MongoClient("mongodb+srv://MobApp:admin123@cluster0.k28aler.mongodb.net/mobapp?retryWrites=true&w=majority&appName=Cluster0");
                database = mongoClient.GetDatabase("mobapp");

                await LoadProductsAsync(); // 2. Await the async loading method
                lblTotal.Text = "Total: ₱0.00";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing POS: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region Product Loading

        // 3. Changed to async Task
        private async Task LoadProductsAsync(string filter = "")
        {
            flpProducts.Controls.Clear();
            flpProducts.FlowDirection = FlowDirection.LeftToRight;
            flpProducts.WrapContents = true;
            flpProducts.AutoScroll = true;
            flpProducts.Padding = new Padding(10);

            try
            {
                var collection = database.GetCollection<BsonDocument>("products");
                FilterDefinition<BsonDocument> filterDef = FilterDefinition<BsonDocument>.Empty;

                if (!string.IsNullOrWhiteSpace(filter))
                {
                    var regex = new BsonRegularExpression(filter, "i");
                    filterDef = Builders<BsonDocument>.Filter.Or(
                        Builders<BsonDocument>.Filter.Regex("prod_desc", regex),
                        Builders<BsonDocument>.Filter.Regex("prod_code", regex)
                    );
                }

                // *** FIX: Use ToListAsync() and await to prevent freezing ***
                var products = await collection.Find(filterDef).ToListAsync();

                foreach (var doc in products)
                {
                    string name = SafeString(doc.GetValue("prod_desc", BsonNull.Value));
                    decimal price = GetDecimalFromBson(doc.GetValue("prod_unit_price", BsonNull.Value));
                    // Since GetImageFromBson is CPU-bound (converting Bson to Image), 
                    // we wrap it in Task.Run() to keep the UI responsive while images load.
                    Image img = await Task.Run(() => GetImageFromBson(doc.GetValue("product_image", BsonNull.Value)));

                    var card = new ProductCard(name, price, img);
                    card.Margin = new Padding(3);
                    card.AddToCartClicked += (s, e) => AddToCart(name, price, img);

                    flpProducts.Controls.Add(card);
                }

                EnsureFlowBottomSpacer();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 4. Changed to async void
        private async void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            await LoadProductsAsync(txtSearch.Text.Trim());
        }

        private void EnsureFlowBottomSpacer()
        {
            if (flpBottomSpacer == null)
            {
                flpBottomSpacer = new Panel
                {
                    BackColor = Color.Transparent,
                    Enabled = false,
                    Margin = new Padding(0),
                    Height = bottomSpacerHeight
                };
                flpProducts.Controls.Add(flpBottomSpacer);
            }
            flpBottomSpacer.Width = flpProducts.ClientSize.Width;
            flpProducts.SetFlowBreak(flpBottomSpacer, true);
        }

        #endregion

        #region Cart Management
        // (No changes needed here as these are UI-only operations)

        private void AddToCart(string name, decimal price, Image img)
        {
            var existing = flpCart.Controls
                .OfType<CartItemControl>()
                .FirstOrDefault(c => c.Desc == name);

            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                var item = new CartItemControl(name, price, img);
                item.QuantityChanged += CartItem_QuantityChanged;
                item.Removed += CartItem_Removed;

                flpCart.Controls.Add(item);
            }

            UpdateCartTotal();
        }

        private void CartItem_QuantityChanged(object sender, EventArgs e) => UpdateCartTotal();

        private void CartItem_Removed(object sender, EventArgs e)
        {
            var item = sender as CartItemControl;
            flpCart.Controls.Remove(item);
            UpdateCartTotal();
        }

        private void UpdateCartTotal()
        {
            cartTotal = flpCart.Controls.OfType<CartItemControl>().Sum(c => c.Price * c.Quantity);
            lblTotal.Text = "Total: ₱" + cartTotal.ToString("N2");
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            flpCart.Controls.Clear();
            cartTotal = 0;
            lblTotal.Text = "Total: ₱0.00";
        }

        #endregion

        #region Payment & Stock Management

        // 5. Changed to async void
        private async void btnPayment_Click(object sender, EventArgs e)
        {
            if (flpCart.Controls.Count == 0)
            {
                MessageBox.Show("Cart is empty!", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string currentCashier = cashierName;
            var itemsToPay = flpCart.Controls.OfType<CartItemControl>().ToList();

            // Use the class level database variable instead of re-creating MongoClient
            var productsCollection = database.GetCollection<BsonDocument>("products");

            // --- Stock Check (Now Async) ---
            foreach (var item in itemsToPay)
            {
                var filter = Builders<BsonDocument>.Filter.Eq("prod_desc", item.Desc);

                // *** FIX: Use FirstOrDefaultAsync() and await ***
                var doc = await productsCollection.Find(filter).FirstOrDefaultAsync();

                if (doc == null)
                {
                    MessageBox.Show($"Product '{item.Desc}' not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // ... Stock validation logic (remains the same) ...
                int stock = doc.Contains("prod_qty") ? doc["prod_qty"].AsInt32 : 0;
                if (stock <= 0)
                {
                    MessageBox.Show($"Product '{item.Desc}' is out of stock.", "Out of Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (stock < item.Quantity)
                {
                    MessageBox.Show($"Not enough stock for '{item.Desc}'. Available: {stock}, Needed: {item.Quantity}.",
                        "Insufficient Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            using (PaymentForm paymentForm = new PaymentForm(cartTotal, itemsToPay, currentCashier))
            {
                var result = paymentForm.ShowDialog();
                if (result == DialogResult.OK)
                {
                    try
                    {
                        bool allUpdated = true;

                        // --- Stock Update (Now Async) ---
                        foreach (var item in itemsToPay)
                        {
                            var filter = Builders<BsonDocument>.Filter.And(
                                Builders<BsonDocument>.Filter.Eq("prod_desc", item.Desc),
                                Builders<BsonDocument>.Filter.Gte("prod_qty", item.Quantity)
                            );
                            var update = Builders<BsonDocument>.Update.Inc("prod_qty", -item.Quantity);

                            // *** FIX: Use UpdateOneAsync() and await ***
                            var updateResult = await productsCollection.UpdateOneAsync(filter, update);

                            if (updateResult.ModifiedCount == 0)
                            {
                                allUpdated = false;
                                MessageBox.Show($"Failed to update stock for '{item.Desc}'. Try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                break;
                            }
                        }

                        if (allUpdated)
                        {
                            await LoadProductsAsync(); // 6. Await product reload
                            flpCart.Controls.Clear();
                            cartTotal = 0;
                            lblTotal.Text = "Total: ₱0.00";
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error processing payment: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        #endregion

        #region Helper Methods
        // (No changes needed here as these methods are synchronous and don't access the network)

        private string SafeString(BsonValue v)
        {
            try
            {
                if (v == null || v.IsBsonNull) return string.Empty;
                return v.AsString;
            }
            catch { return v.ToString(); }
        }

        private decimal GetDecimalFromBson(BsonValue v)
        {
            if (v == null || v.IsBsonNull) return 0m;
            if (v.IsDecimal128) return Convert.ToDecimal(v.AsDecimal128);
            if (v.IsDouble) return Convert.ToDecimal(v.AsDouble);
            if (v.IsInt32) return v.AsInt32;
            if (v.IsInt64) return v.AsInt64;
            if (v.IsString && decimal.TryParse(v.AsString, out var d)) return d;
            return 0m;
        }

        private int GetIntFromBson(BsonValue v)
        {
            if (v == null || v.IsBsonNull) return 0;
            if (v.IsInt32) return v.AsInt32;
            if (v.IsInt64) return (int)v.AsInt64;
            if (v.IsDouble) return Convert.ToInt32(v.AsDouble);
            if (v.IsString && int.TryParse(v.AsString, out var i)) return i;
            return 0;
        }

        private Image GetImageFromBson(BsonValue v)
        {
            if (v == null || v.IsBsonNull) return null;
            try
            {
                if (v.IsString)
                {
                    string b64 = v.AsString;
                    if (string.IsNullOrEmpty(b64)) return null;
                    byte[] bytes = Convert.FromBase64String(b64);
                    using (var ms = new MemoryStream(bytes))
                    {
                        return Image.FromStream(ms);
                    }
                }
                if (v.IsBsonBinaryData)
                {
                    var bytes = v.AsBsonBinaryData.Bytes;
                    using (var ms = new MemoryStream(bytes))
                    {
                        return Image.FromStream(ms);
                    }
                }
            }
            catch { }
            return null;
        }

        #endregion
    }
}
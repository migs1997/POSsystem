using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace POS
{
    public partial class ItemSoldDetailsForm : Form
    {
        private readonly IMongoDatabase _db;
        private readonly string _transactionId;
        private BsonDocument _transactionDoc = null;

        private ReceiptPrinter printer;

        public ItemSoldDetailsForm(IMongoDatabase db, string transactionId)
        {
            InitializeComponent();
            _db = db;
            _transactionId = transactionId;

            printer = new ReceiptPrinter(); // Initialize unified printer

            btnPrintPreview.Click += (s, e) => PrintTransaction(); // Wire print button
        }

        private void ItemSoldDetailsForm_Load(object sender, EventArgs e)
        {
            LoadTransactionDetails();
        }

        private void LoadTransactionDetails()
        {
            try
            {
                // --- POS transaction ---
                var transColl = _db.GetCollection<BsonDocument>("transactions");
                var filterPos = Builders<BsonDocument>.Filter.Eq("transaction_number", _transactionId);
                var posDoc = transColl.Find(filterPos).FirstOrDefault();

                if (posDoc != null)
                {
                    _transactionDoc = posDoc;
                    PopulateTransactionDetails(
                        transactionNumber: posDoc.GetValue("transaction_number", "").AsString,
                        cashier: posDoc.GetValue("cashier_name", "").AsString,
                        date: posDoc.GetValue("transaction_date", BsonNull.Value).ToUniversalTime().ToLocalTime(),
                        payment: posDoc.GetValue("payment_type", "").AsString,
                        deliveryFee: posDoc.GetValue("delivery_fee", 0).ToDecimal(),
                        total: posDoc.GetValue("total_amount", 0).ToDecimal(),
                        isRefunded: posDoc.Contains("status") && posDoc["status"].AsString == "refunded",
                        itemsCollection: _db.GetCollection<BsonDocument>("transaction_items"),
                        itemsFilter: Builders<BsonDocument>.Filter.Eq("transaction_number", _transactionId)
                    );
                    return;
                }

                // --- Mobile orders ---
                var ordersColl = _db.GetCollection<BsonDocument>("orders");
                if (ObjectId.TryParse(_transactionId, out ObjectId oid))
                {
                    var order = ordersColl.Find(Builders<BsonDocument>.Filter.Eq("_id", oid)).FirstOrDefault();
                    if (order != null)
                    {
                        _transactionDoc = order;
                        var itemsArray = order.GetValue("Items", new BsonArray()).AsBsonArray;
                        var dtItems = new DataTable();
                        dtItems.Columns.Add("Product");
                        dtItems.Columns.Add("Qty");
                        dtItems.Columns.Add("Price");
                        dtItems.Columns.Add("Subtotal");

                        foreach (var item in itemsArray)
                        {
                            var doc = item.AsBsonDocument;
                            int qty = doc.GetValue("Quantity", 0).ToInt32();
                            decimal price = doc.GetValue("Price", 0).ToDecimal();
                            dtItems.Rows.Add(
                                doc.GetValue("Title", "").AsString,
                                qty,
                                price,
                                qty * price
                            );
                        }

                        dgvItems.DataSource = dtItems;

                        PopulateTransactionDetails(
                            transactionNumber: order.GetValue("_id", "").ToString(),
                            cashier: order.GetValue("Name", "").AsString,
                            date: order.GetValue("CreatedAt", BsonNull.Value).ToUniversalTime().ToLocalTime(),
                            payment: order.GetValue("PaymentMethod", "").AsString,
                            deliveryFee: order.GetValue("ShippingFee", 0).ToDecimal(),
                            total: order.GetValue("Total", 0).ToDecimal(),
                            isRefunded: order.Contains("Status") && order["Status"].AsString == "refunded"
                        );

                        return;
                    }
                }

                // Not found
                MessageBox.Show("Transaction details not found.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading details: " + ex.Message);
                this.Close();
            }
        }

        private void PopulateTransactionDetails(
            string transactionNumber,
            string cashier,
            DateTime date,
            string payment,
            decimal deliveryFee,
            decimal total,
            bool isRefunded,
            IMongoCollection<BsonDocument> itemsCollection = null,
            FilterDefinition<BsonDocument> itemsFilter = null
        )
        {
            lblTxnId.Text = transactionNumber;
            lblName.Text = cashier;
            lblDate.Text = date.ToString("yyyy-MM-dd HH:mm");
            lblPayment.Text = payment;
            lblDelivery.Text = "₱" + deliveryFee.ToString("N2");
            lblTotal.Text = "₱" + total.ToString("N2");

            btnRefund.Visible = !isRefunded;

            // Load items from POS collection if available
            if (itemsCollection != null && itemsFilter != null)
            {
                var items = itemsCollection.Find(itemsFilter).ToList();
                var dtItems = new DataTable();
                dtItems.Columns.Add("Product");
                dtItems.Columns.Add("Qty");
                dtItems.Columns.Add("Price");
                dtItems.Columns.Add("Subtotal");

                foreach (var it in items)
                {
                    dtItems.Rows.Add(
                        it.GetValue("product_desc", "").AsString,
                        it.GetValue("quantity", 0).ToInt32(),
                        it.GetValue("price", 0).ToDecimal(),
                        it.GetValue("total", 0).ToDecimal()
                    );
                }

                dgvItems.DataSource = dtItems;
            }
        }

        private void PrintTransaction()
        {
            if (_transactionDoc == null)
            {
                MessageBox.Show("No transaction loaded.");
                return;
            }

            var items = new System.Collections.Generic.List<(string Name, int Quantity, decimal Price)>();

            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                if (row.IsNewRow) continue;
                string name = row.Cells["Product"].Value?.ToString() ?? "";
                int qty = int.TryParse(row.Cells["Qty"].Value?.ToString(), out int q) ? q : 0;
                decimal price = decimal.TryParse(row.Cells["Price"].Value?.ToString().Replace("₱", ""), out decimal p) ? p : 0;
                items.Add((name, qty, price));
            }

            decimal deliveryFee = decimal.TryParse(lblDelivery.Text.Replace("₱", ""), out decimal d) ? d : 0;
            decimal totalAmount = decimal.TryParse(lblTotal.Text.Replace("₱", ""), out decimal t) ? t : 0;

            printer.PrintReceipt(
                transactionNumber: lblTxnId.Text,
                cashier: lblName.Text,
                items: items,
                deliveryFee: deliveryFee,
                totalAmount: totalAmount
            );
        }

        private void btnRefund_Click(object sender, EventArgs e)
        {
            RefundTransactionAsync();
        }

        private async void RefundTransactionAsync()
        {
            if (_transactionDoc == null)
            {
                MessageBox.Show("No transaction loaded.");
                return;
            }

            var result = MessageBox.Show("Are you sure you want to refund/void this transaction?",
                                         "Confirm Refund", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            try
            {
                var transColl = _db.GetCollection<BsonDocument>("transactions");
                var ordersColl = _db.GetCollection<BsonDocument>("orders");
                bool isPOS = _transactionDoc.Contains("transaction_number");

                var filter = isPOS
                    ? Builders<BsonDocument>.Filter.Eq("transaction_number", _transactionId)
                    : Builders<BsonDocument>.Filter.Eq("_id", _transactionDoc["_id"]);

                var update = Builders<BsonDocument>.Update
                                .Set("status", "refunded")
                                .Set("refunded_at", DateTime.UtcNow);

                if (isPOS)
                    await transColl.UpdateOneAsync(filter, update);
                else
                    await ordersColl.UpdateOneAsync(filter, Builders<BsonDocument>.Update
                                                        .Set("Status", "refunded")
                                                        .Set("refunded_at", DateTime.UtcNow));

                // Update stock
                var productsColl = _db.GetCollection<BsonDocument>("products");
                if (isPOS)
                {
                    var itemsColl = _db.GetCollection<BsonDocument>("transaction_items");
                    var items = await itemsColl.Find(Builders<BsonDocument>.Filter.Eq("transaction_number", _transactionId)).ToListAsync();
                    foreach (var item in items)
                    {
                        var prodFilter = Builders<BsonDocument>.Filter.Eq("product_name", item.GetValue("product_desc", "").AsString);
                        var prodUpdate = Builders<BsonDocument>.Update.Inc("stock", item.GetValue("quantity", 0).ToInt32());
                        await productsColl.UpdateOneAsync(prodFilter, prodUpdate);
                    }
                }
                else
                {
                    var itemsArray = _transactionDoc.GetValue("Items", new BsonArray()).AsBsonArray;
                    foreach (var item in itemsArray)
                    {
                        var doc = item.AsBsonDocument;
                        var prodFilter = Builders<BsonDocument>.Filter.Eq("product_name", doc.GetValue("Title", "").AsString);
                        var prodUpdate = Builders<BsonDocument>.Update.Inc("stock", doc.GetValue("Quantity", 0).ToInt32());
                        await productsColl.UpdateOneAsync(prodFilter, prodUpdate);
                    }
                }

                // Log refund
                var refundsColl = _db.GetCollection<BsonDocument>("refunds");
                var refundLog = new BsonDocument
                {
                    { "transaction_id", _transactionId },
                    { "type", isPOS ? "POS" : "Mobile" },
                    { "items", _transactionDoc.GetValue(isPOS ? "transaction_items" : "Items", new BsonArray()) },
                    { "refunded_at", DateTime.UtcNow },
                    { "cashier", lblName.Text }
                };
                await refundsColl.InsertOneAsync(refundLog);

                MessageBox.Show("Transaction refunded and stock updated.");
                btnRefund.Visible = false;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Refund failed: " + ex.Message);
            }
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MongoDB.Bson;
using MongoDB.Driver;

namespace POS
{
    public partial class PaymentForm : Form
    {
        // ===================== MONGODB CONFIG =====================
        private string mongoConnection = "mongodb+srv://MobApp:admin123@cluster0.k28aler.mongodb.net/mobapp?retryWrites=true&w=majority";
        private MongoClient client;
        private IMongoDatabase db;
        private IMongoCollection<BsonDocument> transactionsCollection;
        private IMongoCollection<BsonDocument> transactionItemsCollection;
        private IMongoCollection<BsonDocument> productsCollection;
        // ============================================================

        public decimal TotalAmount { get; set; }
        public bool PaymentSuccess { get; private set; } = false;

        private List<CartItemControl> CartItems;
        private string CashierName;
        private string TransactionNumber;
        private decimal deliveryFee = 0;

        private ReceiptPrinter receiptPrinter;

        public PaymentForm(decimal total, List<CartItemControl> items, string cashierName)
        {
            InitializeComponent();

            TotalAmount = total;
            CartItems = items ?? new List<CartItemControl>();
            CashierName = cashierName;
            TransactionNumber = GenerateTransactionNumber();

            lblTotal.Text = "Total: ₱" + TotalAmount.ToString("N2");
            lblChange.Text = "Change: ₱0.00";
            btnCash.Enabled = false;

            txtTendered.TextChanged += txtTendered_TextChanged;

            // Initialize ReceiptPrinter
            receiptPrinter = new ReceiptPrinter();

            // ================= MongoDB Init =================
            try
            {
                client = new MongoClient(mongoConnection);
                db = client.GetDatabase("mobapp");
                transactionsCollection = db.GetCollection<BsonDocument>("transactions");
                transactionItemsCollection = db.GetCollection<BsonDocument>("transaction_items");
                productsCollection = db.GetCollection<BsonDocument>("products");

                var productCount = productsCollection.CountDocuments(new BsonDocument());
                Console.WriteLine($"Connected to MongoDB. Products count: {productCount}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to connect to MongoDB:\n" + ex.Message, "MongoDB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
            // =================================================
        }

        private string GenerateTransactionNumber()
        {
            return "TXN" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
        }

        // ================= DELIVERY =================
        private void btnDelivery_Click(object sender, EventArgs e)
        {
            using (Form inputForm = new Form())
            {
                inputForm.Text = "Enter Delivery Fee";
                inputForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                inputForm.StartPosition = FormStartPosition.CenterParent;
                inputForm.Width = 250;
                inputForm.Height = 150;

                Label lbl = new Label() { Left = 20, Top = 20, Text = "Delivery Fee (₱):" };
                TextBox txt = new TextBox() { Left = 20, Top = 45, Width = 180, Text = deliveryFee > 0 ? deliveryFee.ToString("N2") : "" };
                Button btnOk = new Button() { Text = "OK", Left = 20, Width = 80, Top = 80, DialogResult = DialogResult.OK };
                inputForm.Controls.Add(lbl);
                inputForm.Controls.Add(txt);
                inputForm.Controls.Add(btnOk);

                if (inputForm.ShowDialog() == DialogResult.OK)
                {
                    if (decimal.TryParse(txt.Text, out decimal newFee) && newFee >= 0)
                    {
                        TotalAmount -= deliveryFee;
                        deliveryFee = newFee;
                        TotalAmount += deliveryFee;

                        lblTotal.Text = "Total: ₱" + TotalAmount.ToString("N2");

                        MessageBox.Show($"Delivery fee set to ₱{deliveryFee:N2}.", "Delivery Fee Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Invalid delivery fee.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        // ================= TENDERED =================
        private void txtTendered_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtTendered.Text, out decimal tendered))
            {
                decimal change = tendered - TotalAmount;
                if (change < 0)
                {
                    lblChange.Text = "Change: ₱0.00";
                    btnCash.Enabled = false;
                }
                else
                {
                    lblChange.Text = "Change: ₱" + change.ToString("N2");
                    btnCash.Enabled = true;
                }
            }
            else
            {
                lblChange.Text = "Change: ₱0.00";
                btnCash.Enabled = false;
            }
        }

        // ================= CASH PAYMENT =================
        private void btnCash_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtTendered.Text, out decimal tendered))
            {
                MessageBox.Show("Enter a valid cash amount.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (tendered < TotalAmount)
            {
                MessageBox.Show("Insufficient cash.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            receiptPrinter.PrintReceipt(
                transactionNumber: TransactionNumber,
                cashier: CashierName,
                items: CartItems.ConvertAll(c => (c.Desc, c.Quantity, c.Price)),
                deliveryFee: deliveryFee,
                totalAmount: TotalAmount,
                tendered: tendered,
                onlinePayment: false
            );

            LogTransaction("Cash", tendered);
            PaymentSuccess = true;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // ================= ONLINE PAYMENT =================
        private void btnOnline_Click(object sender, EventArgs e)
        {
            receiptPrinter.PrintReceipt(
                transactionNumber: TransactionNumber,
                cashier: CashierName,
                items: CartItems.ConvertAll(c => (c.Desc, c.Quantity, c.Price)),
                deliveryFee: deliveryFee,
                totalAmount: TotalAmount,
                onlinePayment: true
            );

            LogTransaction("Online");
            MessageBox.Show("Online payment successful!", "Payment Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            PaymentSuccess = true;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // ================= LOG TRANSACTION TO MONGODB =================
        private void LogTransaction(string paymentType, decimal tendered = 0)
        {
            try
            {
                var transaction = new BsonDocument
                {
                    { "transaction_number", TransactionNumber },
                    { "cashier_name", CashierName },
                    { "transaction_date", DateTime.Now },
                    { "total_amount", TotalAmount },
                    { "payment_type", paymentType },
                    { "delivery_fee", deliveryFee }
                };

                transactionsCollection.InsertOne(transaction);

                foreach (var item in CartItems)
                {
                    if (item == null) continue;

                    var itemDoc = new BsonDocument
                    {
                        { "transaction_number", TransactionNumber },
                        { "product_desc", item.Desc },
                        { "quantity", item.Quantity },
                        { "price", item.Price },
                        { "total", item.Quantity * item.Price }
                    };

                    transactionItemsCollection.InsertOne(itemDoc);

                    UpdateProductStock(item.Desc, item.Quantity);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving transaction: " + ex.Message, "MongoDB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= UPDATE PRODUCT STOCK =================
        private void UpdateProductStock(string productDesc, int quantitySold)
        {
            try
            {
                var filter = Builders<BsonDocument>.Filter.Eq("product_desc", productDesc);
                var update = Builders<BsonDocument>.Update.Inc("stock", -quantitySold);
                productsCollection.UpdateOne(filter, update);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating stock for {productDesc}: {ex.Message}", "MongoDB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

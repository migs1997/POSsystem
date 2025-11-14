using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POS
{
    public partial class AdminFrm : Form
    {
        private IMongoCollection<BsonDocument> ordersCollection;
        private MongoClient mongoClient;
        private CancellationTokenSource cts;

        public AdminFrm()
        {
            InitializeComponent();

            mongoClient = new MongoClient("mongodb+srv://MobApp:admin123@cluster0.k28aler.mongodb.net/?retryWrites=true&w=majority");
            var database = mongoClient.GetDatabase("mobapp");
            ordersCollection = database.GetCollection<BsonDocument>("orders");

            this.Load += AdminFrm_Load;
            this.FormClosing += AdminFrm_FormClosing;
        }

        private async void AdminFrm_Load(object sender, EventArgs e)
        {
            // Initial load
            await LoadOrdersAsync();

            // Start listening for changes
            StartChangeStreamListener();
        }

        private void AdminFrm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Stop background listener when closing form
            cts?.Cancel();
        }

        private void StartChangeStreamListener()
        {
            cts = new CancellationTokenSource();

            Task.Run(async () =>
            {
                try
                {
                    using (var cursor = await ordersCollection.WatchAsync(cancellationToken: cts.Token))
                    {
                        while (await cursor.MoveNextAsync(cts.Token))
                        {
                            foreach (var change in cursor.Current)
                            {
                                Console.WriteLine($"Change detected: {change.OperationType}");

                                // Safely update the UI
                                this.Invoke((MethodInvoker)(async () =>
                                {
                                    await LoadOrdersAsync(); // reload all orders
                                }));
                            }
                        }
                    }
                }
                catch (OperationCanceledException)
                {
                    // Ignore when the form closes
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Change stream error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }, cts.Token);
        }


        private async Task LoadOrdersAsync()
        {
            try
            {
                var allOrders = await ordersCollection
                    .Find(Builders<BsonDocument>.Filter.Empty)
                    .Sort(Builders<BsonDocument>.Sort.Descending("CreatedAt"))
                    .ToListAsync();

                flowPending.Controls.Clear();
                flowPreparing.Controls.Clear();
                flowCompleted.Controls.Clear();
                flowRejected.Controls.Clear();

                foreach (var order in allOrders)
                {
                    string id = order["_id"].ToString();
                    string status = order.GetValue("Status", "Pending").AsString;
                    string customerName = order.GetValue("CustomerName", "N/A").AsString;
                    string payment = order.GetValue("PaymentMethod", "Cash").AsString;
                    string contact = order.GetValue("ContactNumber", "N/A").AsString;
                    string orderType = order.GetValue("DeliveryOption", "Delivery").AsString;
                    DateTime createdAt = order.GetValue("CreatedAt", DateTime.MinValue).ToUniversalTime();

                    // Calculate total
                    double totalPrice = 0;
                    string itemsText = "";
                    if (order.Contains("Items") && order["Items"].IsBsonArray)
                    {
                        var items = order["Items"].AsBsonArray;
                        itemsText = string.Join(", ", items.Select(i =>
                        {
                            var doc = i.AsBsonDocument;
                            string name = doc.GetValue("Title", "Item").AsString;
                            int qty = doc.GetValue("Quantity", 0).ToInt32();
                            double price = doc.GetValue("Price", 0.0).ToDouble();
                            totalPrice += qty * price;
                            return $"{name} x{qty}";
                        }));
                    }

                    string address = "N/A";
                    if (order.Contains("DeliveryAddress") && order["DeliveryAddress"].IsBsonDocument)
                    {
                        var addr = order["DeliveryAddress"].AsBsonDocument;
                        address = $"Blk {addr.GetValue("Blk", "")}, Lot {addr.GetValue("Lot", "")}, {addr.GetValue("Barangay", "")}, {addr.GetValue("City", "")}";
                    }

                    var card = new OrderCard();
                    card.Initialize(id, itemsText, payment, totalPrice, contact, status, orderType, customerName, address, createdAt);

                    card.OnStatusChanged += async (newStatus) =>
                    {
                        await UpdateOrderStatusAsync(id, newStatus);
                    };

                    if (status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                        flowPending.Controls.Add(card);
                    else if (status.Equals("Confirmed", StringComparison.OrdinalIgnoreCase) ||
                             status.Equals("Out for Delivery", StringComparison.OrdinalIgnoreCase) ||
                             status.Equals("Ready for Pick-up", StringComparison.OrdinalIgnoreCase))
                        flowPreparing.Controls.Add(card);
                    else if (status.Equals("Completed", StringComparison.OrdinalIgnoreCase))
                        flowCompleted.Controls.Add(card);
                    else if (status.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
                        flowRejected.Controls.Add(card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load orders:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task UpdateOrderStatusAsync(string orderId, string newStatus)
        {
            try
            {
                if (!ObjectId.TryParse(orderId, out ObjectId objectId))
                {
                    MessageBox.Show($"Invalid Order ID: {orderId}");
                    return;
                }

                var filter = Builders<BsonDocument>.Filter.Eq("_id", objectId);
                var update = Builders<BsonDocument>.Update.Set("Status", newStatus);
                await ordersCollection.UpdateOneAsync(filter, update);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update order: {ex.Message}");
            }
        }
    }
}

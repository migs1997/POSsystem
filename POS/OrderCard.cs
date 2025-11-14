using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace POS
{
    public partial class OrderCard : UserControl
    {
        private string _orderId;
        private string _orderType;
        private string _status;
        private DateTime _createdAt;

        public event Action<string> OnStatusChanged;

        public OrderCard()
        {
            InitializeComponent();

            btnConfirm.Click += BtnConfirm_Click;
            btnReject.Click += BtnReject_Click;
            btnView.Click += BtnView_Click;
        }

        public void Initialize(string orderId, string items, string payment,
                               double price, string contact, string status,
                               string orderType, string customerName, string address,
                               DateTime createdAt)
        {
            _orderId = orderId;
            _orderType = orderType;
            _status = status;
            _createdAt = createdAt;

            string shortId = _orderId.Length > 6 ? _orderId.Substring(_orderId.Length - 6) : _orderId;
            lblOrderId.Text = $"Order ID: #{shortId}";

            string[] itemList = items.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            lblItems.Text = itemList.Length > 1
                ? $"Items: {itemList[0].Trim()} +{itemList.Length - 1} more"
                : itemList.Length == 1
                    ? $"Items: {itemList[0].Trim()}"
                    : "Items: (0 pcs)";

            lblPayment.Text = $"Payment: {payment}";
            lblPrice.Text = $"₱{price:N2}";
            lblContact.Text = $"Contact: {contact}";
            lblOrderType.Text = orderType;

            // 🔹 Start timer to update date/time
            UpdateDateLabel();
            var timer = new Timer();
            timer.Interval = 1000; // every second
            timer.Tick += (s, e) => UpdateDateLabel();
            timer.Start();

            SetStatus(status);
        }

        private void UpdateDateLabel()
        {
            lblDate.Text = _createdAt.ToLocalTime().ToString("MMM dd, yyyy hh:mm:ss tt");
        }

        public void SetStatus(string status)
        {
            _status = status;
            if (status.Equals("CONFIRMED", StringComparison.OrdinalIgnoreCase))
                cardPanel.FillColor = Color.Olive;
            else if (status.Equals("REJECTED", StringComparison.OrdinalIgnoreCase))
                cardPanel.FillColor = Color.Crimson;
            else if (status.Equals("OUT FOR DELIVERY", StringComparison.OrdinalIgnoreCase) ||
                     status.Equals("READY FOR PICK-UP", StringComparison.OrdinalIgnoreCase))
                cardPanel.FillColor = Color.SteelBlue;
            else if (status.Equals("COMPLETED", StringComparison.OrdinalIgnoreCase))
                cardPanel.FillColor = Color.DeepPink;
            else
                cardPanel.FillColor = Color.HotPink;

            UpdateButtons();
        }

        private void UpdateButtons()
        {
            btnConfirm.Visible = false;
            btnReject.Visible = false;
            btnView.Location = new Point(15, 120);
            btnView.Size = new Size(110, 35);

            if (_status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
            {
                btnConfirm.Visible = true;
                btnReject.Visible = true;
                btnConfirm.Text = "Confirm";
                btnReject.Text = "Reject";
            }
            else if (_status.Equals("CONFIRMED", StringComparison.OrdinalIgnoreCase))
            {
                btnConfirm.Visible = true;
                btnReject.Visible = true;
                btnConfirm.Text = _orderType.Equals("Delivery", StringComparison.OrdinalIgnoreCase)
                    ? "Out for Delivery"
                    : "Ready for Pick-up";
                btnReject.Text = "Cancel"; // act as Cancel button
                btnReject.Location = new Point(273, 120); // next to Confirm/View
            }
            else if (_status.Equals("OUT FOR DELIVERY", StringComparison.OrdinalIgnoreCase) ||
                     _status.Equals("READY FOR PICK-UP", StringComparison.OrdinalIgnoreCase))
            {
                btnConfirm.Visible = true;
                btnReject.Visible = true;
                btnConfirm.Text = "Completed";
                btnReject.Text = "Cancel"; // act as Cancel button
                btnReject.Location = new Point(273, 120); // next to Confirm/View
            }
        }


        private async void BtnConfirm_Click(object sender, EventArgs e)
        {
            string newStatus = _status;

            if (_status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                newStatus = "CONFIRMED";
            else if (_status.Equals("CONFIRMED", StringComparison.OrdinalIgnoreCase))
                newStatus = _orderType.Equals("Delivery", StringComparison.OrdinalIgnoreCase)
                    ? "OUT FOR DELIVERY"
                    : "READY FOR PICK-UP";
            else if (_status.Equals("OUT FOR DELIVERY", StringComparison.OrdinalIgnoreCase) ||
                     _status.Equals("READY FOR PICK-UP", StringComparison.OrdinalIgnoreCase))
                newStatus = "COMPLETED";

            SetStatus(newStatus);
            OnStatusChanged?.Invoke(newStatus);

            try
            {
                var client = new MongoClient("mongodb+srv://MobApp:admin123@cluster0.k28aler.mongodb.net/?retryWrites=true&w=majority");
                var database = client.GetDatabase("mobapp");
                var ordersCollection = database.GetCollection<BsonDocument>("orders");

                var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(_orderId));

                // Build update
                var update = Builders<BsonDocument>.Update.Set("Status", newStatus);

                if (newStatus.Equals("COMPLETED", StringComparison.OrdinalIgnoreCase))
                    update = update.Set("CompletedAt", DateTime.UtcNow); // timestamp for reporting

                await ordersCollection.UpdateOneAsync(filter, update);

                MessageBox.Show(newStatus == "COMPLETED"
                    ? "Order completed successfully."
                    : $"Order status updated to {newStatus}.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating order status:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private async void BtnReject_Click(object sender, EventArgs e)
        {
            if (!(_status.Equals("Pending", StringComparison.OrdinalIgnoreCase) ||
                  _status.Equals("CONFIRMED", StringComparison.OrdinalIgnoreCase) ||
                  _status.Equals("OUT FOR DELIVERY", StringComparison.OrdinalIgnoreCase) ||
                  _status.Equals("READY FOR PICK-UP", StringComparison.OrdinalIgnoreCase)))
                return;

            var confirm = MessageBox.Show(
                "Are you sure you want to cancel this order?",
                "Cancel Order",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                var client = new MongoClient("mongodb+srv://MobApp:admin123@cluster0.k28aler.mongodb.net/?retryWrites=true&w=majority");
                var database = client.GetDatabase("mobapp");
                var ordersCollection = database.GetCollection<BsonDocument>("orders");
                var productsCollection = database.GetCollection<BsonDocument>("products");
                var cancellationsColl = database.GetCollection<BsonDocument>("cancellations"); // optional log

                var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(_orderId));
                var order = await ordersCollection.Find(filter).FirstOrDefaultAsync();

                if (order != null && order.Contains("Items") && order["Items"].IsBsonArray)
                {
                    var itemsArray = order["Items"].AsBsonArray;

                    foreach (var item in itemsArray)
                    {
                        var doc = item.AsBsonDocument;

                        var prodFilter = Builders<BsonDocument>.Filter.Eq(
                            "prod_desc",
                            doc.GetValue("Title", "").AsString
                        );

                        var prodUpdate = Builders<BsonDocument>.Update.Inc(
                            "prod_qty",
                            doc.GetValue("Quantity", 0).ToInt32()
                        );

                        await productsCollection.UpdateOneAsync(prodFilter, prodUpdate);
                    }
                }

                // Update order status to REJECTED
                var updateOrder = Builders<BsonDocument>.Update
                    .Set("Status", "REJECTED")
                    .Set("CancelledAt", DateTime.UtcNow); // add timestamp for reporting
                await ordersCollection.UpdateOneAsync(filter, updateOrder);

                // Optional: log cancellation
                var cancellationLog = new BsonDocument
        {
            { "order_id", _orderId },
            { "status", "REJECTED" },
            { "items", order.GetValue("Items", new BsonArray()) },
            { "cancelled_at", DateTime.UtcNow },
            { "action_by", Environment.UserName } // or your cashier label
        };
                await cancellationsColl.InsertOneAsync(cancellationLog);

                // Update UI
                SetStatus("REJECTED");
                OnStatusChanged?.Invoke("REJECTED");
                MessageBox.Show("Order cancelled and stock updated.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error cancelling order:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private async void BtnView_Click(object sender, EventArgs e)
        {
            try
            {
                var client = new MongoClient("mongodb+srv://MobApp:admin123@cluster0.k28aler.mongodb.net/?retryWrites=true&w=majority");
                var database = client.GetDatabase("mobapp");
                var ordersCollection = database.GetCollection<BsonDocument>("orders");

                var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(_orderId));
                var order = await ordersCollection.Find(filter).FirstOrDefaultAsync();

                if (order != null)
                {
                    string date = order.GetValue("CreatedAt", BsonNull.Value).IsBsonNull
                        ? "N/A"
                        : order["CreatedAt"].ToUniversalTime().ToString("MMM dd, yyyy hh:mm tt");

                    string payment = order.GetValue("PaymentMethod", "Cash").AsString;
                    string contact = order.GetValue("ContactNumber", "N/A").AsString;
                    string status = order.GetValue("Status", "Pending").AsString;
                    string orderType = order.GetValue("DeliveryOption", "Delivery").AsString;
                    double shippingFee = order.GetValue("ShippingFee", 0.0).ToDouble();

                    string address = $"Blk {order.GetValue("Blk", "")}, Lot {order.GetValue("Lot", "")}, " +
                                     $"{order.GetValue("Barangay", "")}, {order.GetValue("City", "")}, " +
                                     $"{order.GetValue("Province", "")}, {order.GetValue("Zipcode", "")}";

                    string customerName = order.GetValue("Name", "N/A").AsString;
                    string note = order.GetValue("Note", "").AsString;

                    var itemsList = new List<(string Name, int Quantity, double Price)>();
                    if (order.Contains("Items") && order["Items"].IsBsonArray)
                    {
                        foreach (var i in order["Items"].AsBsonArray)
                        {
                            var doc = i.AsBsonDocument;
                            string name = doc.GetValue("Title", "Item").AsString;
                            int qty = doc.GetValue("Quantity", 0).ToInt32();
                            double priceItem = doc.GetValue("Price", 0.0).ToDouble();
                            itemsList.Add((name, qty, priceItem));
                        }
                    }

                    var detailsForm = new OrderDetailsFrm();
                    detailsForm.OrderId = _orderId;
                    detailsForm.InitializeOrder(_orderId, date, payment, contact, status, orderType, shippingFee);
                    detailsForm.SetCustomerInfo(customerName, address, note, shippingFee);
                    detailsForm.SetItems(itemsList);

                    detailsForm.OnStatusChanged += (newStatus) =>
                    {
                        SetStatus(newStatus);
                        OnStatusChanged?.Invoke(newStatus);
                    };

                    detailsForm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Order not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching order details:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

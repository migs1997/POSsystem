using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace POS
{
    public partial class AdminFrm : Form
    {
        private int sampleOrderCounter = 1;

        public AdminFrm()
        {
            InitializeComponent();
        }

        private void AdminFrm_Load(object sender, EventArgs e)
        {
            // No automatic sample orders
        }

        private void btnAddSampleOrder_Click(object sender, EventArgs e)
        {
            // Randomly choose Delivery or Pickup
            var types = new[] { "Delivery", "Pickup" };
            string orderType = types[new Random().Next(types.Length)];

            // Add order card (your existing method)
            AddOrderCard(
                700 + sampleOrderCounter,
                DateTime.Now.ToString("MMM dd, yyyy, hh:mm tt"),
                $"Sample Item x{sampleOrderCounter}",
                "Cash",
                100 + sampleOrderCounter * 10,
                "0912345678",
                "Pending",
                orderType
            );

            // Show toast notification with sound
            string wavPath = @"C:\xampp\htdocs\POS\Sounds\notify.wav"; // absolute path
            NotificationFrm notification = new NotificationFrm(
                $"New Pending Order Added: {sampleOrderCounter}",
                wavPath,
                2500
            );
            notification.ShowNotification();

            // Increment counter for next order
            sampleOrderCounter++;
        }


        private void AddOrderCard(int orderId, string date, string items, string payment, double price, string contact, string status, string orderType)
        {
            Panel card = new Panel
            {
                Size = new Size(400, 140),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10)
            };

            Label lblOrderId = new Label
            {
                Text = $"ORDER ID - {orderId}",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(10, 10),
                AutoSize = true
            };

            Label lblDate = new Label
            {
                Text = $"DATE - {date}",
                Font = new Font("Segoe UI", 8, FontStyle.Regular),
                Location = new Point(200, 10),
                AutoSize = true
            };

            Label lblOrderType = new Label
            {
                Text = orderType,
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                Location = new Point(200, 30),
                AutoSize = true
            };

            Label lblItems = new Label
            {
                Text = items,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                Location = new Point(10, 40),
                AutoSize = true
            };

            Label lblPayment = new Label
            {
                Text = $"Payment - {payment}",
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                Location = new Point(10, 65),
                AutoSize = true
            };

            Label lblPrice = new Label
            {
                Text = $"Price - ₱{price:F2}",
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                Location = new Point(200, 65),
                AutoSize = true
            };

            Label lblContact = new Label
            {
                Text = $"Contact - {contact}",
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                Location = new Point(10, 90),
                AutoSize = true
            };

            // Reject button
            Button btnReject = new Button
            {
                Text = "Reject",
                BackColor = Color.LightCoral,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(200, 90),
                Size = new Size(60, 25)
            };
            btnReject.FlatAppearance.BorderSize = 0;
            btnReject.Click += (s, e) => MoveOrderCard(card, "Rejected");

            // View button
            Button btnView = new Button
            {
                Text = "View",
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(265, 90),
                Size = new Size(60, 25)
            };
            btnView.FlatAppearance.BorderSize = 0;
            btnView.Click += (s, e) =>
            {
                // Open OrderDetailsFrm
                OrderDetailsFrm detailsForm = new OrderDetailsFrm();

                detailsForm.InitializeOrder(
                    orderId: orderId,
                    date: date,
                    itemsText: items,
                    payment: payment,
                    price: price,
                    contact: contact,
                    status: status,
                    orderType: orderType
                );

                // When user accepts/rejects in OrderDetailsFrm
                detailsForm.OnStatusChanged += (newStatus) =>
                {
                    MoveOrderCard(card, newStatus);
                };

                detailsForm.ShowDialog();
            };

            // Confirm button
            Button btnConfirm = new Button
            {
                Text = "Confirm",
                BackColor = Color.SeaGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(330, 90),
                Size = new Size(60, 25)
            };
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.Click += (s, e) => MoveOrderCard(card, "Confirmed");

            card.Controls.Add(lblOrderId);
            card.Controls.Add(lblDate);
            card.Controls.Add(lblOrderType);
            card.Controls.Add(lblItems);
            card.Controls.Add(lblPayment);
            card.Controls.Add(lblPrice);
            card.Controls.Add(lblContact);

            // Only show buttons in Pending tab
            if (status == "Pending")
            {
                card.Controls.Add(btnReject);
                card.Controls.Add(btnView);
                card.Controls.Add(btnConfirm);
            }

            flowPending.Controls.Add(card);
        }

        private void MoveOrderCard(Panel card, string newStatus)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => MoveOrderCard(card, newStatus)));
                return;
            }

            if (card.Parent != null)
                card.Parent.Controls.Remove(card);

            // Remove buttons after action
            card.Controls.OfType<Button>().ToList().ForEach(b => b.Dispose());

            if (newStatus == "Confirmed") card.BackColor = Color.Honeydew;
            else if (newStatus == "Rejected") card.BackColor = Color.MistyRose;

            if (newStatus == "Confirmed") flowConfirmed.Controls.Add(card);
            else if (newStatus == "Rejected") flowRejected.Controls.Add(card);
        }
    }
}

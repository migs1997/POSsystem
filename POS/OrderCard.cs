using System;
using System.Windows.Forms;
using System.Drawing;

namespace POS
{
    public partial class OrderCard : UserControl
    {
        public int OrderId { get; private set; }
        public string Status { get; private set; }
        public string OrderType { get; private set; } // Pickup or Delivery

        public event Action<string> OnStatusChanged;

        public OrderCard()
        {
            InitializeComponent();
            SetEventHandlers();
        }

        // DESIGNER STUBS
        private void btnView_Click(object sender, EventArgs e) { }
        private void btnReject_Click(object sender, EventArgs e) { }
        private void btnConfirm_Click(object sender, EventArgs e) { }

        public void Initialize(int orderId, string date, string items, string payment, double price, string contact, string status, string orderType)
        {
            this.OrderId = orderId;
            this.Status = status;
            this.OrderType = orderType;

            lblOrderId.Text = "ORDER ID: " + orderId;
            lblDate.Text = "DATE: " + date;
            lblOrderType.Text = orderType;
            lblItems.Text = items;
            lblPayment.Text = "Payment: " + payment;
            lblPrice.Text = "₱" + price.ToString("F2");
            lblContact.Text = "Contact: " + contact;

            btnView.Visible = btnReject.Visible = btnConfirm.Visible = (status == "Pending");

            if (status == "Pending") this.BackColor = Color.White;
            else if (status == "Confirmed") this.BackColor = Color.Honeydew;
            else if (status == "Rejected") this.BackColor = Color.MistyRose;
            else this.BackColor = Color.White;
        }

        public void SetEventHandlers()
        {
            btnView.Click += (s, e) =>
            {
                // Create a new OrderDetails form
                OrderDetailsFrm detailsForm = new OrderDetailsFrm();

                // Initialize it with the order data from this card
                detailsForm.InitializeOrder(
                    orderId: this.OrderId,
                    date: this.lblDate.Text.Replace("DATE: ", ""),
                    itemsText: this.lblItems.Text,
                    payment: this.lblPayment.Text.Replace("Payment: ", ""),
                    price: double.Parse(this.lblPrice.Text.Replace("₱", "")),
                    contact: this.lblContact.Text.Replace("Contact: ", ""),
                    status: this.Status,
                    orderType: this.OrderType
                );

                // Update the OrderCard status if user accepts/rejects in OrderDetailsFrm
                detailsForm.OnStatusChanged += (newStatus) =>
                {
                    this.Status = newStatus;

                    if (newStatus == "Confirmed") this.BackColor = Color.Honeydew;
                    else if (newStatus == "Rejected") this.BackColor = Color.MistyRose;
                    else this.BackColor = Color.White;

                    btnView.Visible = btnReject.Visible = btnConfirm.Visible = (newStatus == "Pending");
                };

                // Open the OrderDetails form as a modal dialog
                detailsForm.ShowDialog();
            };

            btnReject.Click += (s, e) =>
            {
                Status = "Rejected";
                OnStatusChanged?.Invoke(Status);
                this.BackColor = Color.MistyRose;
                btnView.Visible = btnReject.Visible = btnConfirm.Visible = false;
            };

            btnConfirm.Click += (s, e) =>
            {
                Status = "Confirmed";
                OnStatusChanged?.Invoke(Status);
                this.BackColor = Color.Honeydew;
                btnView.Visible = btnReject.Visible = btnConfirm.Visible = false;
            };
        }

    }
}

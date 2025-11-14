using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace POS
{
    public partial class OrderDetailsFrm : Form
    {
        public string OrderId { get; set; }
        public Action<string> OnStatusChanged;
        public string Status { get; private set; }
        public string OrderType { get; private set; }

        private ReceiptPrinter printer;


        private double shippingFee = 0;

        public OrderDetailsFrm()
        {
            InitializeComponent();

            // FIX 1: Remove the border style override. 
            // The designer sets FormBorderStyle.None, which is what you likely want
            // when using a custom close button (btnClose).
            // this.FormBorderStyle = FormBorderStyle.FixedDialog; // REMOVED

            this.StartPosition = FormStartPosition.CenterScreen;

            // Initialize Status property to a default value and call UpdateBackColor
            // to ensure the form's initial background color is consistent (White).
            Status = "Pending";
            

            
            btnAccept.Click += BtnAccept_Click;
            btnReject.Click += BtnReject_Click;

            txtShippingFee.TextChanged += (s, e) => UpdateTotal();


            printer = new ReceiptPrinter(); // Initialize printer


            btnPrint.Click += btnPrint_Click;

        }

        public void InitializeOrder(string orderId, string date, string payment, string contact,
                                    string status, string orderType, double shipping)
        {
            // Set properties
            Status = status;
            OrderType = orderType;
            shippingFee = shipping;
            OrderId = orderId; // Set OrderId property

            // Set Labels
            string shortId = orderId.Length > 6 ? orderId.Substring(orderId.Length - 6) : orderId;
            lblOrderId.Text = $"Order ID: #{shortId}";
            lblDate.Text = $"Date: {date}";
            lblPayment.Text = $"Payment: {payment}";
            lblContact.Text = $"Contact: {contact}";
            lblOrderType.Text = $"Type: {orderType}";
            lblStatus.Text = $"Status: {status}";

            // Control button visibility
            btnAccept.Visible = btnReject.Visible = status.Equals("Pending", StringComparison.OrdinalIgnoreCase);

            // Set shipping fee and update total
            txtShippingFee.Text = shipping.ToString("0.00");

            // Apply background color based on the actual status
            
        }

        public void SetCustomerInfo(string name, string address, string note, double shipping)
        {
            lblCustomer.Text = $"Customer: {name}";
            lblAddress.Text = $"Address: {address}";
            lblNotes.Text = $"Note: {note}";

            // Only update txtShippingFee if shipping is different from the initialized one
            if (shipping != shippingFee)
            {
                txtShippingFee.Text = shipping.ToString("0.00");
                shippingFee = shipping;
            }
        }

        public void SetItems(List<(string Name, int Quantity, double Price)> items)
        {
            dgvItems.Rows.Clear();
            foreach (var item in items)
            {
                double subtotal = item.Quantity * item.Price;
                dgvItems.Rows.Add(item.Name, item.Quantity, $"₱{item.Price:0.00}", $"₱{subtotal:0.00}");
            }
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            double itemsTotal = dgvItems.Rows.Cast<DataGridViewRow>()
                                    .Where(r => !r.IsNewRow)
                                    // Safely parse the subtotal value from the 4th column
                                    .Sum(r => double.TryParse(r.Cells[3].Value?.ToString().Replace("₱", ""), out double sub) ? sub : 0);

            double shipping = double.TryParse(txtShippingFee.Text, out double s) ? s : 0;
            lblTotal.Text = $"Total: ₱{itemsTotal + shipping:0.00}";
        }

        private void BtnAccept_Click(object sender, EventArgs e)
        {
            Status = "Confirmed";
            lblStatus.Text = "Status: Confirmed";
            lblStatus.ForeColor = Color.SeaGreen;
            OnStatusChanged?.Invoke("CONFIRMED");
            
            Close();
        }

        private void BtnReject_Click(object sender, EventArgs e)
        {
            Status = "Rejected";
            lblStatus.Text = "Status: Rejected";
            lblStatus.ForeColor = Color.Red;
            OnStatusChanged?.Invoke("REJECTED");
            
            Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PrintOrder()
        {
            var items = new List<(string Name, int Quantity, decimal Price)>();

            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                if (row.IsNewRow) continue;
                string name = row.Cells[0].Value?.ToString() ?? "";
                int qty = int.TryParse(row.Cells[1].Value?.ToString(), out int q) ? q : 0;
                decimal price = decimal.TryParse(row.Cells[2].Value?.ToString().Replace("₱", ""), out decimal p) ? p : 0;
                items.Add((name, qty, price));
            }

            decimal shipping = decimal.TryParse(txtShippingFee.Text, out decimal s) ? s : 0;
            decimal total = items.Sum(i => i.Quantity * i.Price) + shipping;

            printer.PrintReceipt(
                transactionNumber: OrderId,
                cashier: "N/A", // or you can pass logged-in cashier name
                items: items,
                deliveryFee: shipping,
                totalAmount: total
            );
        }


        private void btnPrint_Click(object sender, EventArgs e)
        {
            PrintOrder();
        }


    }
}
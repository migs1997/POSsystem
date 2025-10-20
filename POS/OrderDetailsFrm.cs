using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace POS
{
    public partial class OrderDetailsFrm : Form
    {
        private int orderId;
        public Action<string> OnStatusChanged;
        public string Status { get; private set; }
        public string OrderType { get; private set; }

        private PrintDocument printDocument;

        public OrderDetailsFrm()
        {
            InitializeComponent();

            if (!DesignMode && listViewItems.Columns.Count > 0)
            {
                listViewItems.Columns[listViewItems.Columns.Count - 1].Width = -2;
            }

            // Initialize print document
            printDocument = new PrintDocument();
            printDocument.PrintPage += PrintDocument_PrintPage;
        }

        /// <summary>
        /// Runtime initializer to open OrderDetailsFrm from OrderCard
        /// </summary>
        public void InitializeOrder(
            int orderId,
            string date,
            string itemsText,
            string payment,
            double price,
            string contact,
            string status,
            string orderType)
        {
            this.orderId = orderId;
            this.Status = status;
            this.OrderType = orderType;

            lblOrderId.Text = $"Order ID: {orderId}";
            lblDate.Text = $"Date: {date}";
            lblPayment.Text = $"Payment: {payment}";
            lblContact.Text = $"Contact: {contact}";
            lblOrderType.Text = $"Type: {orderType}";
            lblStatus.Text = $"Status: {status}";

            // Populate items into ListView
            listViewItems.Items.Clear();
            var listItem = new ListViewItem(itemsText);
            listItem.SubItems.Add("1"); // default quantity
            listItem.SubItems.Add($"₱{price:F2}");
            listItem.SubItems.Add($"₱{price:F2}"); // subtotal
            listViewItems.Items.Add(listItem);

            lblTotal.Text = $"Total: ₱{price:F2}";

            // Buttons visibility based on status
            btnAccept.Visible = btnReject.Visible = (status == "Pending");

            UpdateBackColor();
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            Status = "Confirmed";
            lblStatus.Text = "Status: Confirmed";
            lblStatus.ForeColor = Color.SeaGreen;
            MessageBox.Show($"Order {orderId} has been accepted.", "Order Accepted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            OnStatusChanged?.Invoke("Confirmed");
            this.Close();
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            Status = "Rejected";
            lblStatus.Text = "Status: Rejected";
            lblStatus.ForeColor = Color.Red;
            MessageBox.Show($"Order {orderId} has been rejected.", "Order Rejected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            OnStatusChanged?.Invoke("Rejected");
            this.Close();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            // Show print preview
            PrintPreviewDialog preview = new PrintPreviewDialog
            {
                Document = printDocument,
                Width = 800,
                Height = 600
            };
            preview.ShowDialog();
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            float y = 20;
            float leftMargin = 50;
            Font titleFont = new Font("Arial", 14, FontStyle.Bold);
            Font headerFont = new Font("Arial", 12, FontStyle.Bold);
            Font regularFont = new Font("Arial", 10);

            // Header
            e.Graphics.DrawString($"Order Receipt", titleFont, Brushes.Black, leftMargin, y);
            y += 40;
            e.Graphics.DrawString($"Order ID: {orderId}", regularFont, Brushes.Black, leftMargin, y);
            y += 20;
            e.Graphics.DrawString($"Date: {lblDate.Text.Replace("Date: ", "")}", regularFont, Brushes.Black, leftMargin, y);
            y += 20;
            e.Graphics.DrawString($"Contact: {lblContact.Text.Replace("Contact: ", "")}", regularFont, Brushes.Black, leftMargin, y);
            y += 20;
            e.Graphics.DrawString($"Payment: {lblPayment.Text.Replace("Payment: ", "")}", regularFont, Brushes.Black, leftMargin, y);
            y += 20;
            e.Graphics.DrawString($"Type: {lblOrderType.Text.Replace("Type: ", "")}", regularFont, Brushes.Black, leftMargin, y);
            y += 30;

            // Table headers
            e.Graphics.DrawString("Item", headerFont, Brushes.Black, leftMargin, y);
            e.Graphics.DrawString("Qty", headerFont, Brushes.Black, leftMargin + 250, y);
            e.Graphics.DrawString("Price", headerFont, Brushes.Black, leftMargin + 300, y);
            e.Graphics.DrawString("Subtotal", headerFont, Brushes.Black, leftMargin + 380, y);
            y += 25;

            // Draw line
            e.Graphics.DrawLine(Pens.Black, leftMargin, y, leftMargin + 450, y);
            y += 5;

            // Items
            foreach (ListViewItem item in listViewItems.Items)
            {
                e.Graphics.DrawString(item.Text, regularFont, Brushes.Black, leftMargin, y);
                e.Graphics.DrawString(item.SubItems[1].Text, regularFont, Brushes.Black, leftMargin + 250, y);
                e.Graphics.DrawString(item.SubItems[2].Text, regularFont, Brushes.Black, leftMargin + 300, y);
                e.Graphics.DrawString(item.SubItems[3].Text, regularFont, Brushes.Black, leftMargin + 380, y);
                y += 20;
            }

            y += 20;
            e.Graphics.DrawLine(Pens.Black, leftMargin, y, leftMargin + 450, y);
            y += 10;

            // Total
            e.Graphics.DrawString(lblTotal.Text, titleFont, Brushes.Black, leftMargin + 300, y);
        }

        private void UpdateBackColor()
        {
            if (Status == "Confirmed") this.BackColor = Color.Honeydew;
            else if (Status == "Rejected") this.BackColor = Color.MistyRose;
            else this.BackColor = Color.White;
        }
    }
}

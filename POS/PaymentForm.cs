using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace POS
{
    public partial class PaymentForm : Form
    {
        private string connString = "server=localhost;port=3306;user id=root;password=;database=dbpos;";
        public decimal TotalAmount { get; set; }
        public bool PaymentSuccess { get; private set; } = false;

        private PrintDocument printDoc;
        private string receiptText = "";

        private List<CartItemControl> CartItems;
        private string CashierName;
        private string TransactionNumber;

        // New fields for delivery fee
        private decimal deliveryFee = 0;
        private bool deliveryApplied = false;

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

            printDoc = new PrintDocument();
            printDoc.PrintPage += PrintDoc_PrintPage;
        }

        private string GenerateTransactionNumber()
        {
            return "TXN" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
        }

        // =================== DELIVERY BUTTON ===================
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
                        // ✅ Remove old fee before adding the new one
                        TotalAmount -= deliveryFee;

                        // ✅ Update with new fee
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


        // ======================================================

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

            PrepareReceipt(tendered, onlinePayment: false);
            PrintReceipt();
            LogTransaction("Cash", tendered);
            PaymentSuccess = true;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnOnline_Click(object sender, EventArgs e)
        {
            PrepareReceipt(onlinePayment: true);
            PrintReceipt();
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

        private void LogTransaction(string paymentType, decimal tendered = 0)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                string insertTransaction = @"INSERT INTO tbl_transactions 
                (transaction_number, cashier_name, transaction_date, total_amount, payment_type, delivery_fee)
                VALUES (@txn, @cashier, @date, @total, @paymentType, @deliveryFee)";

                using (MySqlCommand cmd = new MySqlCommand(insertTransaction, conn))
                {
                    cmd.Parameters.AddWithValue("@txn", TransactionNumber);
                    cmd.Parameters.AddWithValue("@cashier", CashierName);
                    cmd.Parameters.AddWithValue("@date", DateTime.Now);
                    cmd.Parameters.AddWithValue("@total", TotalAmount);
                    cmd.Parameters.AddWithValue("@paymentType", paymentType);
                    cmd.Parameters.AddWithValue("@deliveryFee", deliveryFee);
                    cmd.ExecuteNonQuery();
                }

                foreach (var item in CartItems)
                {
                    string insertItem = @"INSERT INTO tbl_transaction_items
                    (transaction_number, product_desc, quantity, price, total)
                    VALUES (@txn, @desc, @qty, @price, @total)";

                    using (MySqlCommand cmd = new MySqlCommand(insertItem, conn))
                    {
                        cmd.Parameters.AddWithValue("@txn", TransactionNumber);
                        cmd.Parameters.AddWithValue("@desc", item.Desc);
                        cmd.Parameters.AddWithValue("@qty", item.Quantity);
                        cmd.Parameters.AddWithValue("@price", item.Price);
                        cmd.Parameters.AddWithValue("@total", item.Quantity * item.Price);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        private void PrepareReceipt(decimal tendered = 0, bool onlinePayment = false)
        {
            receiptText = "";
            receiptText += "***** MY STORE POS *****\n";
            receiptText += $"Transaction #: {TransactionNumber}\n";
            receiptText += $"Cashier: {CashierName}\n";
            receiptText += $"Date: {DateTime.Now:yyyy-MM-dd HH:mm}\n";
            receiptText += new string('-', 32) + "\n";

            receiptText += string.Format("{0,-16}{1,3}{2,6}{3,7}\n", "Item", "Qty", "Price", "Total");
            receiptText += new string('-', 32) + "\n";

            foreach (var item in CartItems)
            {
                if (item == null) continue;

                List<string> nameLines = SplitText(item.Desc, 16);
                string qty = item.Quantity.ToString();
                string price = item.Price.ToString("N2");
                string total = (item.Quantity * item.Price).ToString("N2");

                for (int i = 0; i < nameLines.Count; i++)
                {
                    if (i == 0)
                        receiptText += string.Format("{0,-16}{1,3}{2,6}{3,7}\n", nameLines[i], qty, price, total);
                    else
                        receiptText += nameLines[i] + "\n";
                }
            }

            receiptText += new string('-', 32) + "\n";

            // ✅ Include delivery fee if any
            if (deliveryFee > 0)
            {
                receiptText += string.Format("{0,-25}{1,7}\n", "Delivery Fee:", deliveryFee.ToString("N2"));
            }

            receiptText += string.Format("{0,-25}{1,7}\n", "TOTAL:", TotalAmount.ToString("N2"));
            receiptText += new string('-', 32) + "\n";

            if (onlinePayment)
            {
                receiptText += "PAID ONLINE\n";
            }
            else
            {
                receiptText += $"Tendered: ₱{tendered:N2}\n";
                decimal change = tendered - TotalAmount;
                receiptText += $"Change: ₱{change:N2}\n";
            }

            receiptText += "\nThank you for your purchase!\n";
            receiptText += new string('-', 32) + "\n";
        }


        private List<string> SplitText(string text, int maxLength)
        {
            List<string> lines = new List<string>();
            while (text.Length > maxLength)
            {
                lines.Add(text.Substring(0, maxLength));
                text = text.Substring(maxLength);
            }
            lines.Add(text);
            return lines;
        }

        private void PrintReceipt()
        {
            PrintPreviewDialog preview = new PrintPreviewDialog
            {
                Document = printDoc,
                Width = 600,
                Height = 600
            };
            preview.ShowDialog();
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font font = new Font("Consolas", 10);
            e.Graphics.DrawString(receiptText, font, Brushes.Black, new PointF(10, 10));
        }
    }
}

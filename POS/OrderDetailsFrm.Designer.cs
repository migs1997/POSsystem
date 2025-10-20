using System;
using System.Drawing;
using System.Windows.Forms;

namespace POS
{
    partial class OrderDetailsFrm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblOrderId;
        private Label lblDate;
        private Label lblPayment;
        private Label lblContact;
        private Label lblCustomer;
        private Label lblAddress;
        private Label lblStatus;
        private Label lblOrderType; // NEW
        private Label lblNotes;
        private Label lblTotal;
        private ListView listViewItems;
        private ColumnHeader colItem;
        private ColumnHeader colQty;
        private ColumnHeader colPrice;
        private ColumnHeader colSubtotal;
        private Panel panelCustomer;
        private Panel panelItems;
        private Button btnAccept;
        private Button btnReject;
        private Button btnPrint;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelCustomer = new Panel();
            this.lblOrderId = new Label();
            this.lblDate = new Label();
            this.lblCustomer = new Label();
            this.lblContact = new Label();
            this.lblAddress = new Label();
            this.lblPayment = new Label();
            this.lblStatus = new Label();
            this.lblOrderType = new Label(); // NEW
            this.lblNotes = new Label();
            this.panelItems = new Panel();
            this.listViewItems = new ListView();
            this.colItem = new ColumnHeader();
            this.colQty = new ColumnHeader();
            this.colPrice = new ColumnHeader();
            this.colSubtotal = new ColumnHeader();
            this.lblTotal = new Label();
            this.btnAccept = new Button();
            this.btnReject = new Button();
            this.btnPrint = new Button();

            this.panelCustomer.SuspendLayout();
            this.panelItems.SuspendLayout();
            this.SuspendLayout();

            Font labelFont = new Font("Segoe UI", 10F);

            // Panel Customer
            this.panelCustomer.BorderStyle = BorderStyle.FixedSingle;
            this.panelCustomer.Controls.Add(this.lblOrderId);
            this.panelCustomer.Controls.Add(this.lblDate);
            this.panelCustomer.Controls.Add(this.lblCustomer);
            this.panelCustomer.Controls.Add(this.lblContact);
            this.panelCustomer.Controls.Add(this.lblAddress);
            this.panelCustomer.Controls.Add(this.lblPayment);
            this.panelCustomer.Controls.Add(this.lblStatus);
            this.panelCustomer.Controls.Add(this.lblOrderType); // NEW
            this.panelCustomer.Controls.Add(this.lblNotes);
            this.panelCustomer.Location = new Point(15, 15);
            this.panelCustomer.Size = new Size(250, 360);
            this.panelCustomer.BackColor = Color.White;

            // Labels
            lblOrderId.AutoSize = true;
            lblOrderId.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOrderId.Location = new Point(10, 15);
            lblOrderId.Text = "Order ID:";

            lblDate.AutoSize = true;
            lblDate.Font = labelFont;
            lblDate.Location = new Point(10, 45);
            lblDate.Text = "Date:";

            lblCustomer.AutoSize = true;
            lblCustomer.Font = labelFont;
            lblCustomer.Location = new Point(10, 75);
            lblCustomer.Text = "Customer:";

            lblContact.AutoSize = true;
            lblContact.Font = labelFont;
            lblContact.Location = new Point(10, 105);
            lblContact.Text = "Contact:";

            lblAddress.AutoSize = true;
            lblAddress.Font = labelFont;
            lblAddress.Location = new Point(10, 135);
            lblAddress.Text = "Address:";

            lblPayment.AutoSize = true;
            lblPayment.Font = labelFont;
            lblPayment.Location = new Point(10, 165);
            lblPayment.Text = "Payment:";

            lblStatus.AutoSize = true;
            lblStatus.Font = labelFont;
            lblStatus.Location = new Point(10, 195);
            lblStatus.Text = "Status:";

            lblOrderType.AutoSize = true;
            lblOrderType.Font = labelFont;
            lblOrderType.Location = new Point(10, 225);
            lblOrderType.Text = "Type:"; // NEW

            lblNotes.AutoSize = true;
            lblNotes.Font = labelFont;
            lblNotes.MaximumSize = new Size(230, 0);
            lblNotes.Location = new Point(10, 255);
            lblNotes.Text = "Notes:";

            // Panel Items
            this.panelItems.BorderStyle = BorderStyle.FixedSingle;
            this.panelItems.Controls.Add(this.listViewItems);
            this.panelItems.Controls.Add(this.lblTotal);
            this.panelItems.Location = new Point(280, 15);
            this.panelItems.Size = new Size(480, 330);
            this.panelItems.BackColor = Color.White;

            // ListView Items
            this.listViewItems.Columns.AddRange(new ColumnHeader[] { colItem, colQty, colPrice, colSubtotal });
            this.listViewItems.FullRowSelect = true;
            this.listViewItems.GridLines = true;
            this.listViewItems.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            this.listViewItems.Location = new Point(10, 10);
            this.listViewItems.Size = new Size(460, 260);
            this.listViewItems.View = View.Details;
            this.listViewItems.BorderStyle = BorderStyle.FixedSingle;
            this.listViewItems.Font = new Font("Segoe UI", 9F);

            colItem.Text = "Item"; colItem.Width = 160;
            colQty.Text = "Qty"; colQty.Width = 60;
            colPrice.Text = "Price"; colPrice.Width = 90;
            colSubtotal.Text = "Subtotal"; colSubtotal.Width = 140;

            // lblTotal
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.Location = new Point(10, 280);
            lblTotal.Text = "Total: ₱0.00";

            // Buttons
            btnAccept.BackColor = Color.SeaGreen;
            btnAccept.FlatStyle = FlatStyle.Flat;
            btnAccept.FlatAppearance.BorderSize = 0;
            btnAccept.ForeColor = Color.White;
            btnAccept.Location = new Point(280, 360);
            btnAccept.Size = new Size(100, 32);
            btnAccept.Text = "Accept";
            btnAccept.Click += new EventHandler(btnAccept_Click);

            btnReject.BackColor = Color.IndianRed;
            btnReject.FlatStyle = FlatStyle.Flat;
            btnReject.FlatAppearance.BorderSize = 0;
            btnReject.ForeColor = Color.White;
            btnReject.Location = new Point(390, 360);
            btnReject.Size = new Size(100, 32);
            btnReject.Text = "Reject";
            btnReject.Click += new EventHandler(btnReject_Click);

            btnPrint.BackColor = Color.SteelBlue;
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.ForeColor = Color.White;
            btnPrint.Location = new Point(500, 360);
            btnPrint.Size = new Size(100, 32);
            btnPrint.Text = "Print";
            btnPrint.Click += new EventHandler(btnPrint_Click);

            // Form
            this.ClientSize = new Size(780, 410);
            this.Controls.Add(panelCustomer);
            this.Controls.Add(panelItems);
            this.Controls.Add(btnAccept);
            this.Controls.Add(btnReject);
            this.Controls.Add(btnPrint);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Order Details";

            this.panelCustomer.ResumeLayout(false);
            this.panelCustomer.PerformLayout();
            this.panelItems.ResumeLayout(false);
            this.panelItems.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}

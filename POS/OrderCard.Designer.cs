using Guna.UI2.WinForms;
using System.Windows.Forms;

namespace POS
{
    partial class OrderCard
    {
        private System.ComponentModel.IContainer components = null;

        private Guna2Panel cardPanel;
        private Guna2HtmlLabel lblOrderId;
        private Guna2HtmlLabel lblDate;
        private Guna2HtmlLabel lblOrderType;
        private Guna2HtmlLabel lblItems;
        private Guna2HtmlLabel lblPayment;
        private Guna2HtmlLabel lblPrice;
        private Guna2HtmlLabel lblContact;
        private Guna2Button btnView;
        private Guna2Button btnReject;
        private Guna2Button btnConfirm;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cardPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.lblOrderId = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblDate = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblOrderType = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblItems = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblPayment = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblPrice = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblContact = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btnView = new Guna.UI2.WinForms.Guna2Button();
            this.btnReject = new Guna.UI2.WinForms.Guna2Button();
            this.btnConfirm = new Guna.UI2.WinForms.Guna2Button();
            this.cardPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // cardPanel
            // 
            this.cardPanel.BackColor = System.Drawing.Color.Transparent;
            this.cardPanel.BorderColor = System.Drawing.Color.Transparent;
            this.cardPanel.BorderRadius = 15;
            this.cardPanel.Controls.Add(this.lblOrderId);
            this.cardPanel.Controls.Add(this.lblDate);
            this.cardPanel.Controls.Add(this.lblOrderType);
            this.cardPanel.Controls.Add(this.lblItems);
            this.cardPanel.Controls.Add(this.lblPayment);
            this.cardPanel.Controls.Add(this.lblPrice);
            this.cardPanel.Controls.Add(this.lblContact);
            this.cardPanel.Controls.Add(this.btnView);
            this.cardPanel.Controls.Add(this.btnReject);
            this.cardPanel.Controls.Add(this.btnConfirm);
            this.cardPanel.FillColor = System.Drawing.Color.HotPink;
            this.cardPanel.Location = new System.Drawing.Point(0, 0);
            this.cardPanel.Name = "cardPanel";
            this.cardPanel.Size = new System.Drawing.Size(400, 170);
            this.cardPanel.TabIndex = 0;
            // 
            // lblOrderId
            // 
            this.lblOrderId.BackColor = System.Drawing.Color.Transparent;
            this.lblOrderId.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblOrderId.ForeColor = System.Drawing.SystemColors.Info;
            this.lblOrderId.Location = new System.Drawing.Point(15, 15);
            this.lblOrderId.Name = "lblOrderId";
            this.lblOrderId.Size = new System.Drawing.Size(101, 22);
            this.lblOrderId.TabIndex = 0;
            this.lblOrderId.Text = "Order #12345";
            // 
            // lblDate
            // 
            this.lblDate.BackColor = System.Drawing.Color.Transparent;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDate.ForeColor = System.Drawing.Color.LightPink;
            this.lblDate.Location = new System.Drawing.Point(250, 15);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(112, 17);
            this.lblDate.TabIndex = 1;
            this.lblDate.Text = "2025/10/27 12:30 PM";
            // 
            // lblOrderType
            // 
            this.lblOrderType.BackColor = System.Drawing.Color.MidnightBlue;
            this.lblOrderType.Font = new System.Drawing.Font("Segoe UI", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderType.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblOrderType.Location = new System.Drawing.Point(316, 38);
            this.lblOrderType.Name = "lblOrderType";
            this.lblOrderType.Size = new System.Drawing.Size(49, 17);
            this.lblOrderType.TabIndex = 2;
            this.lblOrderType.Text = "Delivery";
            // 
            // lblItems
            // 
            this.lblItems.BackColor = System.Drawing.Color.Transparent;
            this.lblItems.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItems.ForeColor = System.Drawing.Color.Black;
            this.lblItems.Location = new System.Drawing.Point(15, 50);
            this.lblItems.Name = "lblItems";
            this.lblItems.Size = new System.Drawing.Size(173, 17);
            this.lblItems.TabIndex = 3;
            this.lblItems.Text = "Items: 3 products (5 total items)";
            // 
            // lblPayment
            // 
            this.lblPayment.BackColor = System.Drawing.Color.Transparent;
            this.lblPayment.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPayment.ForeColor = System.Drawing.Color.Black;
            this.lblPayment.Location = new System.Drawing.Point(15, 96);
            this.lblPayment.Name = "lblPayment";
            this.lblPayment.Size = new System.Drawing.Size(144, 17);
            this.lblPayment.TabIndex = 4;
            this.lblPayment.Text = "Payment: Cash on Delivery";
            // 
            // lblPrice
            // 
            this.lblPrice.BackColor = System.Drawing.Color.Transparent;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrice.ForeColor = System.Drawing.Color.Honeydew;
            this.lblPrice.Location = new System.Drawing.Point(250, 73);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(63, 27);
            this.lblPrice.TabIndex = 5;
            this.lblPrice.Text = "$99.99";
            // 
            // lblContact
            // 
            this.lblContact.BackColor = System.Drawing.Color.Transparent;
            this.lblContact.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContact.ForeColor = System.Drawing.Color.Black;
            this.lblContact.Location = new System.Drawing.Point(15, 73);
            this.lblContact.Name = "lblContact";
            this.lblContact.Size = new System.Drawing.Size(149, 17);
            this.lblContact.TabIndex = 6;
            this.lblContact.Text = "Contact: +1 (555) 123-4567";
            // 
            // btnView
            // 
            this.btnView.BorderRadius = 8;
            this.btnView.FillColor = System.Drawing.Color.Green;
            this.btnView.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnView.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnView.Location = new System.Drawing.Point(15, 120);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(110, 35);
            this.btnView.TabIndex = 7;
            this.btnView.Text = "View Details";
            // 
            // btnReject
            // 
            this.btnReject.BorderRadius = 8;
            this.btnReject.FillColor = System.Drawing.Color.DarkRed;
            this.btnReject.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnReject.ForeColor = System.Drawing.Color.White;
            this.btnReject.Location = new System.Drawing.Point(273, 120);
            this.btnReject.Name = "btnReject";
            this.btnReject.Size = new System.Drawing.Size(110, 35);
            this.btnReject.TabIndex = 8;
            this.btnReject.Text = "Reject";
            // 
            // btnConfirm
            // 
            this.btnConfirm.BorderRadius = 8;
            this.btnConfirm.FillColor = System.Drawing.Color.DarkMagenta;
            this.btnConfirm.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnConfirm.ForeColor = System.Drawing.Color.White;
            this.btnConfirm.Location = new System.Drawing.Point(148, 119);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(110, 35);
            this.btnConfirm.TabIndex = 9;
            this.btnConfirm.Text = "Confirm";
            // 
            // OrderCard
            // 
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.cardPanel);
            this.Name = "OrderCard";
            this.Size = new System.Drawing.Size(400, 170);
            this.cardPanel.ResumeLayout(false);
            this.cardPanel.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}

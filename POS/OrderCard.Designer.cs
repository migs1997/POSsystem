using System;
using System.Windows.Forms;
using System.Drawing;

namespace POS
{
    partial class OrderCard
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblOrderId;
        private Label lblDate;
        private Label lblOrderType;
        private Label lblItems;
        private Label lblPayment;
        private Label lblPrice;
        private Label lblContact;
        private Button btnView;
        private Button btnReject;
        private Button btnConfirm;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblOrderId = new Label();
            this.lblDate = new Label();
            this.lblOrderType = new Label();
            this.lblItems = new Label();
            this.lblPayment = new Label();
            this.lblPrice = new Label();
            this.lblContact = new Label();
            this.btnView = new Button();
            this.btnReject = new Button();
            this.btnConfirm = new Button();
            this.SuspendLayout();

            // lblOrderId
            this.lblOrderId.AutoSize = true;
            this.lblOrderId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblOrderId.Location = new Point(10, 10);

            // lblDate
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new Font("Segoe UI", 8F);
            this.lblDate.Location = new Point(200, 10);

            // lblOrderType (moved under lblDate)
            this.lblOrderType.AutoSize = true;
            this.lblOrderType.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            this.lblOrderType.Location = new Point(200, 30);

            // lblItems
            this.lblItems.AutoSize = true;
            this.lblItems.Location = new Point(10, 50);

            // lblPayment
            this.lblPayment.AutoSize = true;
            this.lblPayment.Location = new Point(10, 75);

            // lblPrice
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new Point(200, 75);

            // lblContact
            this.lblContact.AutoSize = true;
            this.lblContact.Location = new Point(10, 100);

            // btnReject
            this.btnReject.Location = new Point(200, 100);
            this.btnReject.Size = new Size(60, 25);
            this.btnReject.Click += new System.EventHandler(this.btnReject_Click);

            // btnView
            this.btnView.Location = new Point(270, 100);
            this.btnView.Size = new Size(60, 25);
            this.btnView.Click += new System.EventHandler(this.btnView_Click);

            // btnConfirm
            this.btnConfirm.Location = new Point(335, 100);
            this.btnConfirm.Size = new Size(60, 25);
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);

            // Buttons style and color
            btnView.BackColor = Color.SteelBlue;
            btnView.ForeColor = Color.White;
            btnView.FlatStyle = FlatStyle.Flat;
            btnView.FlatAppearance.BorderSize = 0;

            btnReject.BackColor = Color.LightCoral;
            btnReject.ForeColor = Color.White;
            btnReject.FlatStyle = FlatStyle.Flat;
            btnReject.FlatAppearance.BorderSize = 0;

            btnConfirm.BackColor = Color.SeaGreen;
            btnConfirm.ForeColor = Color.White;
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.FlatAppearance.BorderSize = 0;

            // Add controls
            this.Controls.Add(lblOrderId);
            this.Controls.Add(lblDate);
            this.Controls.Add(lblOrderType);
            this.Controls.Add(lblItems);
            this.Controls.Add(lblPayment);
            this.Controls.Add(lblPrice);
            this.Controls.Add(lblContact);
            this.Controls.Add(btnView);
            this.Controls.Add(btnReject);
            this.Controls.Add(btnConfirm);

            this.Size = new Size(400, 140);
            this.BackColor = Color.White;
            this.BorderStyle = BorderStyle.FixedSingle;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
using System;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace POS
{
    partial class PaymentForm
    {
        private Guna2Elipse guna2Elipse1;
        private Guna2HtmlLabel lblTotal;
        private Guna2HtmlLabel lblChange;
        private Guna2HtmlLabel lblEnter;
        private Guna2TextBox txtTendered;
        private Guna2Button btnCash;
        private Guna2Button btnOnline;
        private Guna2Button btnCancel;
        private Guna2Button btnDelivery;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.lblTotal = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblChange = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblEnter = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.txtTendered = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnCash = new Guna.UI2.WinForms.Guna2Button();
            this.btnOnline = new Guna.UI2.WinForms.Guna2Button();
            this.btnCancel = new Guna.UI2.WinForms.Guna2Button();
            this.btnDelivery = new Guna.UI2.WinForms.Guna2Button();
            this.SuspendLayout();
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 20;
            this.guna2Elipse1.TargetControl = this;
            // 
            // lblTotal
            // 
            this.lblTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(56, 195);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(80, 47);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "Total";
            // 
            // lblChange
            // 
            this.lblChange.BackColor = System.Drawing.Color.Pink;
            this.lblChange.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChange.Location = new System.Drawing.Point(56, 150);
            this.lblChange.Name = "lblChange";
            this.lblChange.Size = new System.Drawing.Size(185, 39);
            this.lblChange.TabIndex = 1;
            this.lblChange.Text = "Change: ₱0.00";
            // 
            // lblEnter
            // 
            this.lblEnter.BackColor = System.Drawing.Color.Transparent;
            this.lblEnter.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEnter.Location = new System.Drawing.Point(93, 35);
            this.lblEnter.Name = "lblEnter";
            this.lblEnter.Size = new System.Drawing.Size(239, 34);
            this.lblEnter.TabIndex = 2;
            this.lblEnter.Text = "Enter Cash Received:";
            // 
            // txtTendered
            // 
            this.txtTendered.BorderRadius = 8;
            this.txtTendered.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTendered.DefaultText = "";
            this.txtTendered.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTendered.Location = new System.Drawing.Point(56, 75);
            this.txtTendered.Name = "txtTendered";
            this.txtTendered.PlaceholderText = "₱0.00";
            this.txtTendered.SelectedText = "";
            this.txtTendered.Size = new System.Drawing.Size(323, 69);
            this.txtTendered.TabIndex = 3;
            // 
            // btnCash
            // 
            this.btnCash.BorderRadius = 10;
            this.btnCash.FillColor = System.Drawing.Color.DarkMagenta;
            this.btnCash.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCash.ForeColor = System.Drawing.Color.White;
            this.btnCash.Location = new System.Drawing.Point(56, 248);
            this.btnCash.Name = "btnCash";
            this.btnCash.Size = new System.Drawing.Size(154, 83);
            this.btnCash.TabIndex = 4;
            this.btnCash.Text = "Cash";
            this.btnCash.Click += new System.EventHandler(this.btnCash_Click);
            // 
            // btnOnline
            // 
            this.btnOnline.BorderRadius = 10;
            this.btnOnline.FillColor = System.Drawing.Color.Peru;
            this.btnOnline.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnOnline.ForeColor = System.Drawing.Color.White;
            this.btnOnline.Location = new System.Drawing.Point(56, 337);
            this.btnOnline.Name = "btnOnline";
            this.btnOnline.Size = new System.Drawing.Size(154, 83);
            this.btnOnline.TabIndex = 5;
            this.btnOnline.Text = "Online";
            this.btnOnline.Click += new System.EventHandler(this.btnOnline_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BorderRadius = 10;
            this.btnCancel.FillColor = System.Drawing.Color.IndianRed;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(225, 337);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(154, 83);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnDelivery
            // 
            this.btnDelivery.BorderRadius = 10;
            this.btnDelivery.FillColor = System.Drawing.Color.Chocolate;
            this.btnDelivery.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnDelivery.ForeColor = System.Drawing.Color.White;
            this.btnDelivery.Location = new System.Drawing.Point(225, 248);
            this.btnDelivery.Name = "btnDelivery";
            this.btnDelivery.Size = new System.Drawing.Size(154, 83);
            this.btnDelivery.TabIndex = 7;
            this.btnDelivery.Text = "Add DelFee";
            this.btnDelivery.Click += new System.EventHandler(this.btnDelivery_Click);
            // 
            // PaymentForm
            // 
            this.BackColor = System.Drawing.Color.HotPink;
            this.ClientSize = new System.Drawing.Size(437, 435);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblChange);
            this.Controls.Add(this.lblEnter);
            this.Controls.Add(this.txtTendered);
            this.Controls.Add(this.btnCash);
            this.Controls.Add(this.btnOnline);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnDelivery);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "PaymentForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Payment";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.ComponentModel.IContainer components;
    }
}

using Guna.UI2.WinForms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace POS
{
    partial class posnewFrm
    {
        private System.ComponentModel.IContainer components = null;
        private Guna2TextBox txtSearch;
        private Guna2HtmlLabel lblCashier;
        private Guna2HtmlLabel lblTotal;
        private Guna2Button btnClearCart;
        private Guna2Button btnPayment;
        private FlowLayoutPanel flpProducts;
        private FlowLayoutPanel flpCart;
        private Guna2Panel panelSummary;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.flpProducts = new System.Windows.Forms.FlowLayoutPanel();
            this.flpCart = new System.Windows.Forms.FlowLayoutPanel();
            this.panelSummary = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTotal = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btnClearCart = new Guna.UI2.WinForms.Guna2Button();
            this.btnPayment = new Guna.UI2.WinForms.Guna2Button();
            this.txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblCashier = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.panelSummary.SuspendLayout();
            this.SuspendLayout();
            // 
            // flpProducts
            // 
            this.flpProducts.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.flpProducts.AutoScroll = true;
            this.flpProducts.BackColor = System.Drawing.Color.Pink;
            this.flpProducts.Location = new System.Drawing.Point(0, 80);
            this.flpProducts.Name = "flpProducts";
            this.flpProducts.Size = new System.Drawing.Size(716, 530);
            this.flpProducts.TabIndex = 2;
            // 
            // flpCart
            // 
            this.flpCart.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.flpCart.AutoScroll = true;
            this.flpCart.BackColor = System.Drawing.Color.Lavender;
            this.flpCart.Location = new System.Drawing.Point(717, 31);
            this.flpCart.Name = "flpCart";
            this.flpCart.Size = new System.Drawing.Size(341, 439);
            this.flpCart.TabIndex = 3;
            // 
            // panelSummary
            // 
            this.panelSummary.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.panelSummary.BackColor = System.Drawing.Color.LavenderBlush;
            this.panelSummary.BorderRadius = 15;
            this.panelSummary.Controls.Add(this.lblTotal);
            this.panelSummary.Controls.Add(this.btnClearCart);
            this.panelSummary.Controls.Add(this.btnPayment);
            this.panelSummary.Location = new System.Drawing.Point(714, 468);
            this.panelSummary.Name = "panelSummary";
            this.panelSummary.Size = new System.Drawing.Size(344, 139);
            this.panelSummary.TabIndex = 4;
            // 
            // lblTotal
            // 
            this.lblTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(31, 11);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(139, 34);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "Total: ₱0.00";
            // 
            // btnClearCart
            // 
            this.btnClearCart.BorderRadius = 10;
            this.btnClearCart.FillColor = System.Drawing.Color.Sienna;
            this.btnClearCart.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearCart.ForeColor = System.Drawing.Color.White;
            this.btnClearCart.Location = new System.Drawing.Point(31, 86);
            this.btnClearCart.Name = "btnClearCart";
            this.btnClearCart.Size = new System.Drawing.Size(105, 41);
            this.btnClearCart.TabIndex = 1;
            this.btnClearCart.Text = "CLEAR";
            this.btnClearCart.Click += new System.EventHandler(this.btnClearCart_Click);
            // 
            // btnPayment
            // 
            this.btnPayment.BorderRadius = 10;
            this.btnPayment.FillColor = System.Drawing.Color.DarkMagenta;
            this.btnPayment.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPayment.ForeColor = System.Drawing.Color.Linen;
            this.btnPayment.Location = new System.Drawing.Point(155, 51);
            this.btnPayment.Name = "btnPayment";
            this.btnPayment.Size = new System.Drawing.Size(177, 76);
            this.btnPayment.TabIndex = 2;
            this.btnPayment.Text = "PAY";
            this.btnPayment.Click += new System.EventHandler(this.btnPayment_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.BorderRadius = 10;
            this.txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearch.DefaultText = "";
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearch.Location = new System.Drawing.Point(12, 38);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search product...";
            this.txtSearch.SelectedText = "";
            this.txtSearch.Size = new System.Drawing.Size(236, 36);
            this.txtSearch.TabIndex = 1;
            // 
            // lblCashier
            // 
            this.lblCashier.BackColor = System.Drawing.Color.Transparent;
            this.lblCashier.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCashier.Location = new System.Drawing.Point(440, 47);
            this.lblCashier.Name = "lblCashier";
            this.lblCashier.Size = new System.Drawing.Size(100, 27);
            this.lblCashier.TabIndex = 5;
            this.lblCashier.Text = "Cashier: ---";
            // 
            // posnewFrm
            // 
            this.BackColor = System.Drawing.Color.Pink;
            this.ClientSize = new System.Drawing.Size(1058, 610);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.flpProducts);
            this.Controls.Add(this.flpCart);
            this.Controls.Add(this.panelSummary);
            this.Controls.Add(this.lblCashier);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "posnewFrm";
            this.Load += new System.EventHandler(this.posnewFrm_Load);
            this.panelSummary.ResumeLayout(false);
            this.panelSummary.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}

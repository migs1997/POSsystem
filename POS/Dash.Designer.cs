

using System.Drawing;

namespace POS
{
    partial class DASH
    {
        private System.ComponentModel.IContainer components = null;

        private Guna.UI2.WinForms.Guna2Panel panelProducts;
        private Guna.UI2.WinForms.Guna2Panel panelStock;
        private Guna.UI2.WinForms.Guna2Panel panelSold;

        private Guna.UI2.WinForms.Guna2HtmlLabel lblProductsCount;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTotalStock;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSold;

        private Guna.UI2.WinForms.Guna2HtmlLabel labelProducts;
        private Guna.UI2.WinForms.Guna2HtmlLabel labelStock;
        private Guna.UI2.WinForms.Guna2HtmlLabel labelSold;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelProducts = new Guna.UI2.WinForms.Guna2Panel();
            this.labelProducts = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblProductsCount = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.panelStock = new Guna.UI2.WinForms.Guna2Panel();
            this.labelStock = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblTotalStock = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.panelSold = new Guna.UI2.WinForms.Guna2Panel();
            this.labelSold = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblSold = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.chartMonthlySales = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartTopProducts = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelSales = new Guna.UI2.WinForms.Guna2Panel();
            this.labelSales = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblSales = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btnDaily = new Guna.UI2.WinForms.Guna2Button();
            this.btnWeekly = new Guna.UI2.WinForms.Guna2Button();
            this.btnMonthly = new Guna.UI2.WinForms.Guna2Button();
            this.btnYearly = new Guna.UI2.WinForms.Guna2Button();
            this.panelProducts.SuspendLayout();
            this.panelStock.SuspendLayout();
            this.panelSold.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartMonthlySales)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopProducts)).BeginInit();
            this.panelSales.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelProducts
            // 
            this.panelProducts.BackColor = System.Drawing.Color.Pink;
            this.panelProducts.BorderRadius = 15;
            this.panelProducts.Controls.Add(this.labelProducts);
            this.panelProducts.Controls.Add(this.lblProductsCount);
            this.panelProducts.FillColor = System.Drawing.Color.DarkMagenta;
            this.panelProducts.Location = new System.Drawing.Point(28, 76);
            this.panelProducts.Name = "panelProducts";
            this.panelProducts.Size = new System.Drawing.Size(250, 110);
            this.panelProducts.TabIndex = 0;
            // 
            // labelProducts
            // 
            this.labelProducts.BackColor = System.Drawing.Color.Transparent;
            this.labelProducts.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.labelProducts.ForeColor = System.Drawing.Color.LavenderBlush;
            this.labelProducts.Location = new System.Drawing.Point(15, 15);
            this.labelProducts.Name = "labelProducts";
            this.labelProducts.Size = new System.Drawing.Size(147, 25);
            this.labelProducts.TabIndex = 0;
            this.labelProducts.Text = "Total Delivery Fees";
            // 
            // lblProductsCount
            // 
            this.lblProductsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblProductsCount.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblProductsCount.ForeColor = System.Drawing.Color.LavenderBlush;
            this.lblProductsCount.Location = new System.Drawing.Point(15, 55);
            this.lblProductsCount.Name = "lblProductsCount";
            this.lblProductsCount.Size = new System.Drawing.Size(67, 34);
            this.lblProductsCount.TabIndex = 1;
            this.lblProductsCount.Text = "₱0.00";
            // 
            // panelStock
            // 
            this.panelStock.BackColor = System.Drawing.Color.Pink;
            this.panelStock.BorderRadius = 15;
            this.panelStock.Controls.Add(this.labelStock);
            this.panelStock.Controls.Add(this.lblTotalStock);
            this.panelStock.FillColor = System.Drawing.Color.DarkMagenta;
            this.panelStock.ForeColor = System.Drawing.Color.Crimson;
            this.panelStock.Location = new System.Drawing.Point(28, 206);
            this.panelStock.Name = "panelStock";
            this.panelStock.Size = new System.Drawing.Size(250, 110);
            this.panelStock.TabIndex = 1;
            // 
            // labelStock
            // 
            this.labelStock.BackColor = System.Drawing.Color.Transparent;
            this.labelStock.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.labelStock.ForeColor = System.Drawing.Color.LavenderBlush;
            this.labelStock.Location = new System.Drawing.Point(15, 15);
            this.labelStock.Name = "labelStock";
            this.labelStock.Size = new System.Drawing.Size(52, 25);
            this.labelStock.TabIndex = 0;
            this.labelStock.Text = "Stocks";
            // 
            // lblTotalStock
            // 
            this.lblTotalStock.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalStock.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTotalStock.ForeColor = System.Drawing.Color.LavenderBlush;
            this.lblTotalStock.Location = new System.Drawing.Point(15, 55);
            this.lblTotalStock.Name = "lblTotalStock";
            this.lblTotalStock.Size = new System.Drawing.Size(17, 34);
            this.lblTotalStock.TabIndex = 1;
            this.lblTotalStock.Text = "0";
            // 
            // panelSold
            // 
            this.panelSold.BackColor = System.Drawing.Color.Pink;
            this.panelSold.BorderRadius = 15;
            this.panelSold.Controls.Add(this.labelSold);
            this.panelSold.Controls.Add(this.lblSold);
            this.panelSold.FillColor = System.Drawing.Color.DarkMagenta;
            this.panelSold.ForeColor = System.Drawing.Color.Crimson;
            this.panelSold.Location = new System.Drawing.Point(28, 336);
            this.panelSold.Name = "panelSold";
            this.panelSold.Size = new System.Drawing.Size(250, 110);
            this.panelSold.TabIndex = 3;
            // 
            // labelSold
            // 
            this.labelSold.BackColor = System.Drawing.Color.Transparent;
            this.labelSold.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.labelSold.ForeColor = System.Drawing.Color.LavenderBlush;
            this.labelSold.Location = new System.Drawing.Point(15, 15);
            this.labelSold.Name = "labelSold";
            this.labelSold.Size = new System.Drawing.Size(83, 25);
            this.labelSold.TabIndex = 0;
            this.labelSold.Text = "Items Sold";
            // 
            // lblSold
            // 
            this.lblSold.BackColor = System.Drawing.Color.Transparent;
            this.lblSold.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblSold.ForeColor = System.Drawing.Color.LavenderBlush;
            this.lblSold.Location = new System.Drawing.Point(15, 55);
            this.lblSold.Name = "lblSold";
            this.lblSold.Size = new System.Drawing.Size(17, 34);
            this.lblSold.TabIndex = 1;
            this.lblSold.Text = "0";
            // 
            // chartMonthlySales
            // 
            this.chartMonthlySales.BackColor = System.Drawing.Color.WhiteSmoke;
            this.chartMonthlySales.Location = new System.Drawing.Point(308, 336);
            this.chartMonthlySales.Name = "chartMonthlySales";
            this.chartMonthlySales.Size = new System.Drawing.Size(605, 240);
            this.chartMonthlySales.TabIndex = 5;
            // 
            // chartTopProducts
            // 
            this.chartTopProducts.BackColor = System.Drawing.Color.WhiteSmoke;
            this.chartTopProducts.Location = new System.Drawing.Point(308, 76);
            this.chartTopProducts.Name = "chartTopProducts";
            this.chartTopProducts.Size = new System.Drawing.Size(700, 240);
            this.chartTopProducts.TabIndex = 4;
            // 
            // panelSales
            // 
            this.panelSales.BackColor = System.Drawing.Color.Pink;
            this.panelSales.BorderRadius = 15;
            this.panelSales.Controls.Add(this.labelSales);
            this.panelSales.Controls.Add(this.lblSales);
            this.panelSales.FillColor = System.Drawing.Color.DarkMagenta;
            this.panelSales.ForeColor = System.Drawing.Color.Crimson;
            this.panelSales.Location = new System.Drawing.Point(28, 466);
            this.panelSales.Name = "panelSales";
            this.panelSales.Size = new System.Drawing.Size(250, 110);
            this.panelSales.TabIndex = 2;
            // 
            // labelSales
            // 
            this.labelSales.BackColor = System.Drawing.Color.Transparent;
            this.labelSales.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.labelSales.ForeColor = System.Drawing.Color.LavenderBlush;
            this.labelSales.Location = new System.Drawing.Point(15, 15);
            this.labelSales.Name = "labelSales";
            this.labelSales.Size = new System.Drawing.Size(84, 25);
            this.labelSales.TabIndex = 0;
            this.labelSales.Text = "Total Sales";
            // 
            // lblSales
            // 
            this.lblSales.BackColor = System.Drawing.Color.Transparent;
            this.lblSales.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblSales.ForeColor = System.Drawing.Color.LavenderBlush;
            this.lblSales.Location = new System.Drawing.Point(15, 55);
            this.lblSales.Name = "lblSales";
            this.lblSales.Size = new System.Drawing.Size(67, 34);
            this.lblSales.TabIndex = 1;
            this.lblSales.Text = "₱0.00";
            // 
            // btnDaily
            // 
            this.btnDaily.BorderRadius = 5;
            this.btnDaily.FillColor = System.Drawing.Color.DarkMagenta;
            this.btnDaily.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDaily.ForeColor = System.Drawing.Color.LavenderBlush;
            this.btnDaily.HoverState.FillColor = System.Drawing.Color.MediumPurple;
            this.btnDaily.Location = new System.Drawing.Point(928, 531);
            this.btnDaily.Name = "btnDaily";
            this.btnDaily.Size = new System.Drawing.Size(80, 45);
            this.btnDaily.TabIndex = 6;
            this.btnDaily.Text = "Daily";
            // 
            // btnWeekly
            // 
            this.btnWeekly.BorderRadius = 5;
            this.btnWeekly.FillColor = System.Drawing.Color.DarkMagenta;
            this.btnWeekly.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnWeekly.ForeColor = System.Drawing.Color.LavenderBlush;
            this.btnWeekly.HoverState.FillColor = System.Drawing.Color.MediumPurple;
            this.btnWeekly.Location = new System.Drawing.Point(928, 466);
            this.btnWeekly.Name = "btnWeekly";
            this.btnWeekly.Size = new System.Drawing.Size(80, 45);
            this.btnWeekly.TabIndex = 7;
            this.btnWeekly.Text = "Weekly";
            // 
            // btnMonthly
            // 
            this.btnMonthly.BorderRadius = 5;
            this.btnMonthly.FillColor = System.Drawing.Color.DarkMagenta;
            this.btnMonthly.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnMonthly.ForeColor = System.Drawing.Color.LavenderBlush;
            this.btnMonthly.HoverState.FillColor = System.Drawing.Color.MediumPurple;
            this.btnMonthly.Location = new System.Drawing.Point(928, 401);
            this.btnMonthly.Name = "btnMonthly";
            this.btnMonthly.Size = new System.Drawing.Size(80, 45);
            this.btnMonthly.TabIndex = 8;
            this.btnMonthly.Text = "Monthly";
            // 
            // btnYearly
            // 
            this.btnYearly.BorderRadius = 5;
            this.btnYearly.FillColor = System.Drawing.Color.DarkMagenta;
            this.btnYearly.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnYearly.ForeColor = System.Drawing.Color.LavenderBlush;
            this.btnYearly.HoverState.FillColor = System.Drawing.Color.MediumPurple;
            this.btnYearly.Location = new System.Drawing.Point(928, 336);
            this.btnYearly.Name = "btnYearly";
            this.btnYearly.Size = new System.Drawing.Size(80, 45);
            this.btnYearly.TabIndex = 9;
            this.btnYearly.Text = "Yearly";
            // 
            // DASH
            // 
            this.BackColor = System.Drawing.Color.Pink;
            this.ClientSize = new System.Drawing.Size(1040, 600);
            this.Controls.Add(this.panelProducts);
            this.Controls.Add(this.panelStock);
            this.Controls.Add(this.panelSold);
            this.Controls.Add(this.panelSales);
            this.Controls.Add(this.chartTopProducts);
            this.Controls.Add(this.btnDaily);
            this.Controls.Add(this.btnWeekly);
            this.Controls.Add(this.btnMonthly);
            this.Controls.Add(this.btnYearly);
            this.Controls.Add(this.chartMonthlySales);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "DASH";
            this.Text = "Dashboard";
            this.Load += new System.EventHandler(this.DASH_Load);
            this.panelProducts.ResumeLayout(false);
            this.panelProducts.PerformLayout();
            this.panelStock.ResumeLayout(false);
            this.panelStock.PerformLayout();
            this.panelSold.ResumeLayout(false);
            this.panelSold.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartMonthlySales)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopProducts)).EndInit();
            this.panelSales.ResumeLayout(false);
            this.panelSales.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.DataVisualization.Charting.Chart chartMonthlySales;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTopProducts;
        private Guna.UI2.WinForms.Guna2Panel panelSales;
        private Guna.UI2.WinForms.Guna2HtmlLabel labelSales;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSales;
    }
}

namespace POS
{
    partial class DASH
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelProducts;
        private System.Windows.Forms.Panel panelStock;
        private System.Windows.Forms.Panel panelSales;
        private System.Windows.Forms.Panel panelSold;

        private System.Windows.Forms.Label lblProductsCount;
        private System.Windows.Forms.Label lblTotalStock;
        private System.Windows.Forms.Label lblSales;
        private System.Windows.Forms.Label lblSold;

        private System.Windows.Forms.DataVisualization.Charting.Chart chartMonthlySales;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTopProducts;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.panelProducts = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblProductsCount = new System.Windows.Forms.Label();
            this.panelStock = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.lblTotalStock = new System.Windows.Forms.Label();
            this.panelSales = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.lblSales = new System.Windows.Forms.Label();
            this.panelSold = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.lblSold = new System.Windows.Forms.Label();
            this.chartMonthlySales = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartTopProducts = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelProducts.SuspendLayout();
            this.panelStock.SuspendLayout();
            this.panelSales.SuspendLayout();
            this.panelSold.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartMonthlySales)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopProducts)).BeginInit();
            this.SuspendLayout();
            // 
            // panelProducts
            // 
            this.panelProducts.BackColor = System.Drawing.Color.DodgerBlue;
            this.panelProducts.Controls.Add(this.label1);
            this.panelProducts.Controls.Add(this.lblProductsCount);
            this.panelProducts.Location = new System.Drawing.Point(34, 318);
            this.panelProducts.Name = "panelProducts";
            this.panelProducts.Size = new System.Drawing.Size(200, 131);
            this.panelProducts.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(12, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(173, 25);
            this.label1.TabIndex = 6;
            this.label1.Text = "Total Delivery Fees";
            // 
            // lblProductsCount
            // 
            this.lblProductsCount.AutoSize = true;
            this.lblProductsCount.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductsCount.ForeColor = System.Drawing.Color.White;
            this.lblProductsCount.Location = new System.Drawing.Point(21, 56);
            this.lblProductsCount.Name = "lblProductsCount";
            this.lblProductsCount.Size = new System.Drawing.Size(65, 32);
            this.lblProductsCount.TabIndex = 0;
            this.lblProductsCount.Text = "0 DF";
            // 
            // panelStock
            // 
            this.panelStock.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.panelStock.Controls.Add(this.label2);
            this.panelStock.Controls.Add(this.lblTotalStock);
            this.panelStock.Location = new System.Drawing.Point(34, 44);
            this.panelStock.Name = "panelStock";
            this.panelStock.Size = new System.Drawing.Size(200, 131);
            this.panelStock.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(17, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 25);
            this.label2.TabIndex = 7;
            this.label2.Text = "Stocks";
            // 
            // lblTotalStock
            // 
            this.lblTotalStock.AutoSize = true;
            this.lblTotalStock.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalStock.ForeColor = System.Drawing.Color.White;
            this.lblTotalStock.Location = new System.Drawing.Point(17, 56);
            this.lblTotalStock.Name = "lblTotalStock";
            this.lblTotalStock.Size = new System.Drawing.Size(125, 32);
            this.lblTotalStock.TabIndex = 0;
            this.lblTotalStock.Text = "0 in Stock";
            // 
            // panelSales
            // 
            this.panelSales.BackColor = System.Drawing.Color.Orange;
            this.panelSales.Controls.Add(this.label4);
            this.panelSales.Controls.Add(this.lblSales);
            this.panelSales.Location = new System.Drawing.Point(34, 455);
            this.panelSales.Name = "panelSales";
            this.panelSales.Size = new System.Drawing.Size(200, 131);
            this.panelSales.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(20, 10);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(101, 25);
            this.label4.TabIndex = 7;
            this.label4.Text = "Total Sales";
            // 
            // lblSales
            // 
            this.lblSales.AutoSize = true;
            this.lblSales.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSales.ForeColor = System.Drawing.Color.White;
            this.lblSales.Location = new System.Drawing.Point(20, 56);
            this.lblSales.Name = "lblSales";
            this.lblSales.Size = new System.Drawing.Size(78, 32);
            this.lblSales.TabIndex = 0;
            this.lblSales.Text = "₱0.00";
            // 
            // panelSold
            // 
            this.panelSold.BackColor = System.Drawing.Color.Crimson;
            this.panelSold.Controls.Add(this.label3);
            this.panelSold.Controls.Add(this.lblSold);
            this.panelSold.Location = new System.Drawing.Point(34, 181);
            this.panelSold.Name = "panelSold";
            this.panelSold.Size = new System.Drawing.Size(200, 131);
            this.panelSold.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(20, 10);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 25);
            this.label3.TabIndex = 7;
            this.label3.Text = "Item Sold";
            // 
            // lblSold
            // 
            this.lblSold.AutoSize = true;
            this.lblSold.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSold.ForeColor = System.Drawing.Color.White;
            this.lblSold.Location = new System.Drawing.Point(20, 56);
            this.lblSold.Name = "lblSold";
            this.lblSold.Size = new System.Drawing.Size(85, 32);
            this.lblSold.TabIndex = 0;
            this.lblSold.Text = "0 Sold";
            // 
            // chartMonthlySales
            // 
            this.chartMonthlySales.Location = new System.Drawing.Point(252, 353);
            this.chartMonthlySales.Name = "chartMonthlySales";
            this.chartMonthlySales.Size = new System.Drawing.Size(735, 233);
            this.chartMonthlySales.TabIndex = 4;
            // 
            // chartTopProducts
            // 
            this.chartTopProducts.Location = new System.Drawing.Point(252, 44);
            this.chartTopProducts.Name = "chartTopProducts";
            this.chartTopProducts.Size = new System.Drawing.Size(735, 303);
            this.chartTopProducts.TabIndex = 5;
            // 
            // DASH
            // 
            this.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.ClientSize = new System.Drawing.Size(1033, 623);
            this.Controls.Add(this.panelProducts);
            this.Controls.Add(this.panelStock);
            this.Controls.Add(this.panelSales);
            this.Controls.Add(this.panelSold);
            this.Controls.Add(this.chartMonthlySales);
            this.Controls.Add(this.chartTopProducts);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "DASH";
            this.Text = "Dashboard";
            this.Load += new System.EventHandler(this.DASH_Load);
            this.panelProducts.ResumeLayout(false);
            this.panelProducts.PerformLayout();
            this.panelStock.ResumeLayout(false);
            this.panelStock.PerformLayout();
            this.panelSales.ResumeLayout(false);
            this.panelSales.PerformLayout();
            this.panelSold.ResumeLayout(false);
            this.panelSold.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartMonthlySales)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopProducts)).EndInit();
            this.ResumeLayout(false);

        }
        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
    }
}

namespace POS
{
    partial class posnewFrm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.FlowLayoutPanel flpProducts;
        private System.Windows.Forms.FlowLayoutPanel flpCart;
        private System.Windows.Forms.Panel panelSummary;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnClearCart;
        private System.Windows.Forms.Button btnPayment;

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
            this.flpProducts = new System.Windows.Forms.FlowLayoutPanel();
            this.flpCart = new System.Windows.Forms.FlowLayoutPanel();
            this.panelSummary = new System.Windows.Forms.Panel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnClearCart = new System.Windows.Forms.Button();
            this.btnPayment = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblCashier = new System.Windows.Forms.Label();
            this.panelSummary.SuspendLayout();
            this.SuspendLayout();
            // 
            // flpProducts
            // 
            this.flpProducts.AutoScroll = true;
            this.flpProducts.BackColor = System.Drawing.Color.DimGray;
            this.flpProducts.Location = new System.Drawing.Point(0, 64);
            this.flpProducts.Name = "flpProducts";
            this.flpProducts.Size = new System.Drawing.Size(698, 546);
            this.flpProducts.TabIndex = 0;
            // 
            // flpCart
            // 
            this.flpCart.AutoScroll = true;
            this.flpCart.BackColor = System.Drawing.Color.DarkGray;
            this.flpCart.Location = new System.Drawing.Point(698, 31);
            this.flpCart.Name = "flpCart";
            this.flpCart.Size = new System.Drawing.Size(344, 442);
            this.flpCart.TabIndex = 1;
            // 
            // panelSummary
            // 
            this.panelSummary.BackColor = System.Drawing.Color.Gainsboro;
            this.panelSummary.Controls.Add(this.lblTotal);
            this.panelSummary.Controls.Add(this.btnClearCart);
            this.panelSummary.Controls.Add(this.btnPayment);
            this.panelSummary.Location = new System.Drawing.Point(698, 471);
            this.panelSummary.Name = "panelSummary";
            this.panelSummary.Size = new System.Drawing.Size(344, 139);
            this.panelSummary.TabIndex = 2;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(34, 23);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(97, 21);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "Total: ₱0.00";
            // 
            // btnClearCart
            // 
            this.btnClearCart.BackColor = System.Drawing.Color.Firebrick;
            this.btnClearCart.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearCart.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnClearCart.Location = new System.Drawing.Point(31, 71);
            this.btnClearCart.Name = "btnClearCart";
            this.btnClearCart.Size = new System.Drawing.Size(100, 56);
            this.btnClearCart.TabIndex = 1;
            this.btnClearCart.Text = "CLEAR";
            this.btnClearCart.UseVisualStyleBackColor = false;
            this.btnClearCart.Click += new System.EventHandler(this.btnClearCart_Click);
            // 
            // btnPayment
            // 
            this.btnPayment.BackColor = System.Drawing.Color.DarkMagenta;
            this.btnPayment.Font = new System.Drawing.Font("Comic Sans MS", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPayment.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.btnPayment.Location = new System.Drawing.Point(137, 71);
            this.btnPayment.Name = "btnPayment";
            this.btnPayment.Size = new System.Drawing.Size(195, 56);
            this.btnPayment.TabIndex = 2;
            this.btnPayment.Text = "PAY";
            this.btnPayment.UseVisualStyleBackColor = false;
            this.btnPayment.Click += new System.EventHandler(this.btnPayment_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(452, 38);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(236, 20);
            this.txtSearch.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(358, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 15);
            this.label1.TabIndex = 4;
            this.label1.Text = "Search Product";
            // 
            // lblCashier
            // 
            this.lblCashier.AutoSize = true;
            this.lblCashier.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCashier.Location = new System.Drawing.Point(25, 38);
            this.lblCashier.Name = "lblCashier";
            this.lblCashier.Size = new System.Drawing.Size(85, 19);
            this.lblCashier.TabIndex = 5;
            this.lblCashier.Text = "Cashier: ---";
            // 
            // posnewFrm
            // 
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1042, 610);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.flpProducts);
            this.Controls.Add(this.flpCart);
            this.Controls.Add(this.panelSummary);
            this.Controls.Add(this.lblCashier);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "posnewFrm";
            this.Text = "POS (New)";
            this.Load += new System.EventHandler(this.posnewFrm_Load);
            this.panelSummary.ResumeLayout(false);
            this.panelSummary.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblCashier;
    }
}

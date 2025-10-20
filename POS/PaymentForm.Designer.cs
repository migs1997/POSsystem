using System.Windows.Forms;

namespace POS
{
    partial class PaymentForm
    {
        Label lblTotal;
        Label lblChange;
        Label lblEnter;
        TextBox txtTendered;
        Button btnCash;
        Button btnOnline;
        Button btnCancel;
        Button btnDelivery;

        private void InitializeComponent()
        {
            this.lblTotal = new Label();
            this.lblChange = new Label();
            this.lblEnter = new Label();
            this.txtTendered = new TextBox();
            this.btnCash = new Button();
            this.btnOnline = new Button();
            this.btnCancel = new Button();
            this.btnDelivery = new Button();

            this.SuspendLayout();
            // 
            // lblTotal
            // 
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(56, 84);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(250, 25);
            // 
            // lblChange
            // 
            this.lblChange.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblChange.Location = new System.Drawing.Point(52, 177);
            this.lblChange.Name = "lblChange";
            this.lblChange.Size = new System.Drawing.Size(250, 25);
            this.lblChange.Text = "Change: ₱0.00";
            // 
            // lblEnter
            // 
            this.lblEnter.Location = new System.Drawing.Point(53, 120);
            this.lblEnter.Name = "lblEnter";
            this.lblEnter.Size = new System.Drawing.Size(200, 20);
            this.lblEnter.Text = "Enter cash tendered:";
            // 
            // txtTendered
            // 
            this.txtTendered.Location = new System.Drawing.Point(56, 143);
            this.txtTendered.Name = "txtTendered";
            this.txtTendered.Size = new System.Drawing.Size(323, 20);
            // 
            // btnCash
            // 
            this.btnCash.Location = new System.Drawing.Point(56, 248);
            this.btnCash.Size = new System.Drawing.Size(154, 83);
            this.btnCash.Text = "Cash";
            this.btnCash.Click += new System.EventHandler(this.btnCash_Click);
            // 
            // btnOnline
            // 
            this.btnOnline.Location = new System.Drawing.Point(56, 337);
            this.btnOnline.Size = new System.Drawing.Size(154, 83);
            this.btnOnline.Text = "Online";
            this.btnOnline.Click += new System.EventHandler(this.btnOnline_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(225, 337);
            this.btnCancel.Size = new System.Drawing.Size(154, 83);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnDelivery
            // 
            this.btnDelivery.Location = new System.Drawing.Point(225, 248);
            this.btnDelivery.Size = new System.Drawing.Size(154, 83);
            this.btnDelivery.Text = "Add Delivery";
            this.btnDelivery.Click += new System.EventHandler(this.btnDelivery_Click);
            // 
            // PaymentForm
            // 
            this.BackColor = System.Drawing.Color.Tan;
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
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Payment";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

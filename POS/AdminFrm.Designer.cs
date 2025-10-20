using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace POS
{
    partial class AdminFrm
    {
        private System.ComponentModel.IContainer components = null;
        private TabControl tabControlOrders;
        private TabPage tabPending;
        private TabPage tabConfirmed;
        private TabPage tabRejected;
        private FlowLayoutPanel flowPending;
        private FlowLayoutPanel flowConfirmed;
        private FlowLayoutPanel flowRejected;
        private Button btnAddSampleOrder;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControlOrders = new System.Windows.Forms.TabControl();
            this.tabPending = new System.Windows.Forms.TabPage();
            this.flowPending = new System.Windows.Forms.FlowLayoutPanel();
            this.tabConfirmed = new System.Windows.Forms.TabPage();
            this.flowConfirmed = new System.Windows.Forms.FlowLayoutPanel();
            this.tabRejected = new System.Windows.Forms.TabPage();
            this.flowRejected = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAddSampleOrder = new System.Windows.Forms.Button();
            this.tabControlOrders.SuspendLayout();
            this.tabPending.SuspendLayout();
            this.tabConfirmed.SuspendLayout();
            this.tabRejected.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControlOrders
            // 
            this.tabControlOrders.Controls.Add(this.tabPending);
            this.tabControlOrders.Controls.Add(this.tabConfirmed);
            this.tabControlOrders.Controls.Add(this.tabRejected);
            this.tabControlOrders.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabControlOrders.Location = new System.Drawing.Point(0, 66);
            this.tabControlOrders.Name = "tabControlOrders";
            this.tabControlOrders.SelectedIndex = 0;
            this.tabControlOrders.Size = new System.Drawing.Size(950, 435);
            this.tabControlOrders.TabIndex = 0;
            // 
            // tabPending
            // 
            this.tabPending.Controls.Add(this.flowPending);
            this.tabPending.Location = new System.Drawing.Point(4, 26);
            this.tabPending.Name = "tabPending";
            this.tabPending.Size = new System.Drawing.Size(942, 405);
            this.tabPending.TabIndex = 0;
            this.tabPending.Text = "🕓 Pending";
            // 
            // flowPending
            // 
            this.flowPending.AutoScroll = true;
            this.flowPending.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowPending.Location = new System.Drawing.Point(0, 0);
            this.flowPending.Name = "flowPending";
            this.flowPending.Padding = new System.Windows.Forms.Padding(10);
            this.flowPending.Size = new System.Drawing.Size(942, 405);
            this.flowPending.TabIndex = 0;
            // 
            // tabConfirmed
            // 
            this.tabConfirmed.Controls.Add(this.flowConfirmed);
            this.tabConfirmed.Location = new System.Drawing.Point(4, 26);
            this.tabConfirmed.Name = "tabConfirmed";
            this.tabConfirmed.Size = new System.Drawing.Size(942, 520);
            this.tabConfirmed.TabIndex = 1;
            this.tabConfirmed.Text = "✅ Confirmed";
            // 
            // flowConfirmed
            // 
            this.flowConfirmed.AutoScroll = true;
            this.flowConfirmed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowConfirmed.Location = new System.Drawing.Point(0, 0);
            this.flowConfirmed.Name = "flowConfirmed";
            this.flowConfirmed.Padding = new System.Windows.Forms.Padding(10);
            this.flowConfirmed.Size = new System.Drawing.Size(942, 520);
            this.flowConfirmed.TabIndex = 0;
            // 
            // tabRejected
            // 
            this.tabRejected.Controls.Add(this.flowRejected);
            this.tabRejected.Location = new System.Drawing.Point(4, 26);
            this.tabRejected.Name = "tabRejected";
            this.tabRejected.Size = new System.Drawing.Size(942, 520);
            this.tabRejected.TabIndex = 2;
            this.tabRejected.Text = "❌ Rejected";
            // 
            // flowRejected
            // 
            this.flowRejected.AutoScroll = true;
            this.flowRejected.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowRejected.Location = new System.Drawing.Point(0, 0);
            this.flowRejected.Name = "flowRejected";
            this.flowRejected.Padding = new System.Windows.Forms.Padding(10);
            this.flowRejected.Size = new System.Drawing.Size(942, 520);
            this.flowRejected.TabIndex = 0;
            // 
            // btnAddSampleOrder
            // 
            this.btnAddSampleOrder.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddSampleOrder.Location = new System.Drawing.Point(10, 560);
            this.btnAddSampleOrder.Name = "btnAddSampleOrder";
            this.btnAddSampleOrder.Size = new System.Drawing.Size(250, 35);
            this.btnAddSampleOrder.TabIndex = 1;
            this.btnAddSampleOrder.Text = "Add Sample Delivery/Pickup";
            this.btnAddSampleOrder.Click += new System.EventHandler(this.btnAddSampleOrder_Click);
            // 
            // AdminFrm
            // 
            this.ClientSize = new System.Drawing.Size(953, 610);
            this.Controls.Add(this.tabControlOrders);
            this.Controls.Add(this.btnAddSampleOrder);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "AdminFrm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Dashboard - Orders";
            this.Load += new System.EventHandler(this.AdminFrm_Load);
            this.tabControlOrders.ResumeLayout(false);
            this.tabPending.ResumeLayout(false);
            this.tabConfirmed.ResumeLayout(false);
            this.tabRejected.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
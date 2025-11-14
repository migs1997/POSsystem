using System.Windows.Forms;
using System.Drawing;

namespace POS
{
    partial class AdminFrm
    {
        private System.ComponentModel.IContainer components = null;

        private Guna.UI2.WinForms.Guna2Panel panelTabsContainer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTabsContainer = new Guna.UI2.WinForms.Guna2Panel();
            this.tabControlOrders = new Guna.UI2.WinForms.Guna2TabControl();
            this.tabPending = new System.Windows.Forms.TabPage();
            this.flowPending = new System.Windows.Forms.FlowLayoutPanel();
            this.tabConfirmed = new System.Windows.Forms.TabPage();
            this.flowPreparing = new System.Windows.Forms.FlowLayoutPanel();
            this.tabCompleted = new System.Windows.Forms.TabPage();
            this.flowCompleted = new System.Windows.Forms.FlowLayoutPanel();
            this.tabRejected = new System.Windows.Forms.TabPage();
            this.flowRejected = new System.Windows.Forms.FlowLayoutPanel();
            this.panelTabsContainer.SuspendLayout();
            this.tabControlOrders.SuspendLayout();
            this.tabPending.SuspendLayout();
            this.tabConfirmed.SuspendLayout();
            this.tabCompleted.SuspendLayout();
            this.tabRejected.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTabsContainer
            // 
            this.panelTabsContainer.BorderRadius = 15;
            this.panelTabsContainer.Controls.Add(this.tabControlOrders);
            this.panelTabsContainer.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTabsContainer.FillColor = System.Drawing.Color.White;
            this.panelTabsContainer.Location = new System.Drawing.Point(0, 0);
            this.panelTabsContainer.Name = "panelTabsContainer";
            this.panelTabsContainer.Padding = new System.Windows.Forms.Padding(10);
            this.panelTabsContainer.Size = new System.Drawing.Size(1064, 609);
            this.panelTabsContainer.TabIndex = 1;
            // 
            // tabControlOrders
            // 
            this.tabControlOrders.Alignment = System.Windows.Forms.TabAlignment.Right;
            this.tabControlOrders.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControlOrders.Controls.Add(this.tabPending);
            this.tabControlOrders.Controls.Add(this.tabConfirmed);
            this.tabControlOrders.Controls.Add(this.tabCompleted);
            this.tabControlOrders.Controls.Add(this.tabRejected);
            this.tabControlOrders.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabControlOrders.ItemSize = new System.Drawing.Size(180, 40);
            this.tabControlOrders.Location = new System.Drawing.Point(-8, 25);
            this.tabControlOrders.Name = "tabControlOrders";
            this.tabControlOrders.SelectedIndex = 0;
            this.tabControlOrders.Size = new System.Drawing.Size(1072, 584);
            this.tabControlOrders.TabButtonHoverState.BorderColor = System.Drawing.Color.Empty;
            this.tabControlOrders.TabButtonHoverState.FillColor = System.Drawing.Color.LightSteelBlue;
            this.tabControlOrders.TabButtonHoverState.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.tabControlOrders.TabButtonHoverState.ForeColor = System.Drawing.Color.White;
            this.tabControlOrders.TabButtonHoverState.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.tabControlOrders.TabButtonIdleState.BorderColor = System.Drawing.Color.Empty;
            this.tabControlOrders.TabButtonIdleState.FillColor = System.Drawing.Color.WhiteSmoke;
            this.tabControlOrders.TabButtonIdleState.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.tabControlOrders.TabButtonIdleState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(160)))), ((int)(((byte)(167)))));
            this.tabControlOrders.TabButtonIdleState.InnerColor = System.Drawing.Color.CadetBlue;
            this.tabControlOrders.TabButtonSelectedState.BorderColor = System.Drawing.Color.Empty;
            this.tabControlOrders.TabButtonSelectedState.FillColor = System.Drawing.Color.SteelBlue;
            this.tabControlOrders.TabButtonSelectedState.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.tabControlOrders.TabButtonSelectedState.ForeColor = System.Drawing.Color.White;
            this.tabControlOrders.TabButtonSelectedState.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(132)))), ((int)(((byte)(255)))));
            this.tabControlOrders.TabButtonSize = new System.Drawing.Size(180, 40);
            this.tabControlOrders.TabIndex = 0;
            this.tabControlOrders.TabMenuBackColor = System.Drawing.Color.HotPink;
            this.tabControlOrders.TabMenuOrientation = Guna.UI2.WinForms.TabMenuOrientation.VerticalRight;
            // 
            // tabPending
            // 
            this.tabPending.Controls.Add(this.flowPending);
            this.tabPending.Location = new System.Drawing.Point(4, 4);
            this.tabPending.Name = "tabPending";
            this.tabPending.Size = new System.Drawing.Size(884, 576);
            this.tabPending.TabIndex = 0;
            this.tabPending.Text = "🕓 Pending";
            // 
            // flowPending
            // 
            this.flowPending.AutoScroll = true;
            this.flowPending.BackColor = System.Drawing.Color.Pink;
            this.flowPending.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowPending.Location = new System.Drawing.Point(0, 0);
            this.flowPending.Name = "flowPending";
            this.flowPending.Padding = new System.Windows.Forms.Padding(15);
            this.flowPending.Size = new System.Drawing.Size(884, 576);
            this.flowPending.TabIndex = 0;
            // 
            // tabConfirmed
            // 
            this.tabConfirmed.Controls.Add(this.flowPreparing);
            this.tabConfirmed.Location = new System.Drawing.Point(4, 4);
            this.tabConfirmed.Name = "tabConfirmed";
            this.tabConfirmed.Size = new System.Drawing.Size(884, 573);
            this.tabConfirmed.TabIndex = 1;
            this.tabConfirmed.Text = "✅ Preparing";
            // 
            // flowPreparing
            // 
            this.flowPreparing.AutoScroll = true;
            this.flowPreparing.BackColor = System.Drawing.Color.Pink;
            this.flowPreparing.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowPreparing.Location = new System.Drawing.Point(0, 0);
            this.flowPreparing.Name = "flowPreparing";
            this.flowPreparing.Padding = new System.Windows.Forms.Padding(15);
            this.flowPreparing.Size = new System.Drawing.Size(884, 573);
            this.flowPreparing.TabIndex = 0;
            // 
            // tabCompleted
            // 
            this.tabCompleted.Controls.Add(this.flowCompleted);
            this.tabCompleted.Location = new System.Drawing.Point(4, 4);
            this.tabCompleted.Name = "tabCompleted";
            this.tabCompleted.Size = new System.Drawing.Size(884, 573);
            this.tabCompleted.TabIndex = 4;
            this.tabCompleted.Text = "🏁 Completed";
            // 
            // flowCompleted
            // 
            this.flowCompleted.AutoScroll = true;
            this.flowCompleted.BackColor = System.Drawing.Color.Pink;
            this.flowCompleted.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowCompleted.Location = new System.Drawing.Point(0, 0);
            this.flowCompleted.Name = "flowCompleted";
            this.flowCompleted.Padding = new System.Windows.Forms.Padding(15);
            this.flowCompleted.Size = new System.Drawing.Size(884, 573);
            this.flowCompleted.TabIndex = 0;
            // 
            // tabRejected
            // 
            this.tabRejected.Controls.Add(this.flowRejected);
            this.tabRejected.Location = new System.Drawing.Point(4, 4);
            this.tabRejected.Name = "tabRejected";
            this.tabRejected.Size = new System.Drawing.Size(884, 573);
            this.tabRejected.TabIndex = 2;
            this.tabRejected.Text = "❌ Rejected";
            // 
            // flowRejected
            // 
            this.flowRejected.AutoScroll = true;
            this.flowRejected.BackColor = System.Drawing.Color.Pink;
            this.flowRejected.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowRejected.Location = new System.Drawing.Point(0, 0);
            this.flowRejected.Name = "flowRejected";
            this.flowRejected.Padding = new System.Windows.Forms.Padding(15);
            this.flowRejected.Size = new System.Drawing.Size(884, 573);
            this.flowRejected.TabIndex = 0;
            // 
            // AdminFrm
            // 
            this.ClientSize = new System.Drawing.Size(1064, 700);
            this.Controls.Add(this.panelTabsContainer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AdminFrm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Dashboard - Orders";
            this.panelTabsContainer.ResumeLayout(false);
            this.tabControlOrders.ResumeLayout(false);
            this.tabPending.ResumeLayout(false);
            this.tabConfirmed.ResumeLayout(false);
            this.tabCompleted.ResumeLayout(false);
            this.tabRejected.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private Guna.UI2.WinForms.Guna2TabControl tabControlOrders;
        private TabPage tabPending;
        private FlowLayoutPanel flowPending;
        private TabPage tabConfirmed;
        private FlowLayoutPanel flowPreparing;
        private TabPage tabCompleted;
        private FlowLayoutPanel flowCompleted;
        private TabPage tabRejected;
        private FlowLayoutPanel flowRejected;
    }
}

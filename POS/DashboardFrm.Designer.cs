namespace POS
{
    partial class DashboardFrm
    {
        private System.ComponentModel.IContainer components = null;

        private Guna.UI2.WinForms.Guna2Button btnToggleSidebar;
        private Guna.UI2.WinForms.Guna2ToggleSwitch toggleTheme;
        private Guna.UI2.WinForms.Guna2Button button5;
        private Guna.UI2.WinForms.Guna2Button btnStaff;
        private Guna.UI2.WinForms.Guna2Button button3;
        private Guna.UI2.WinForms.Guna2Button button2;
        private Guna.UI2.WinForms.Guna2Button button1;
        private Guna.UI2.WinForms.Guna2Button btnProducts;
        private Guna.UI2.WinForms.Guna2Button btnReports;
        private Guna.UI2.WinForms.Guna2Panel panel4;
        private Guna.UI2.WinForms.Guna2Panel panelMain;
        private Guna.UI2.WinForms.Guna2Panel panel1;
        private Guna.UI2.WinForms.Guna2Button button4;
        private Guna.UI2.WinForms.Guna2PictureBox pictureBox1;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblCashier;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblCashierInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashboardFrm));
            this.panel4 = new Guna.UI2.WinForms.Guna2Panel();
            this.toggleTheme = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.btnToggleSidebar = new Guna.UI2.WinForms.Guna2Button();
            this.panelMain = new Guna.UI2.WinForms.Guna2Panel();
            this.panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.button4 = new Guna.UI2.WinForms.Guna2Button();
            this.lblCashier = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblCashierInfo = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.button5 = new Guna.UI2.WinForms.Guna2Button();
            this.pictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.btnStaff = new Guna.UI2.WinForms.Guna2Button();
            this.button3 = new Guna.UI2.WinForms.Guna2Button();
            this.button2 = new Guna.UI2.WinForms.Guna2Button();
            this.button1 = new Guna.UI2.WinForms.Guna2Button();
            this.btnProducts = new Guna.UI2.WinForms.Guna2Button();
            this.btnReports = new Guna.UI2.WinForms.Guna2Button();
            this.panel4.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.HotPink;
            this.panel4.Controls.Add(this.guna2Button1);
            this.panel4.Controls.Add(this.button5);
            this.panel4.Controls.Add(this.toggleTheme);
            this.panel4.Controls.Add(this.btnToggleSidebar);
            this.panel4.Controls.Add(this.pictureBox1);
            this.panel4.Controls.Add(this.btnStaff);
            this.panel4.Controls.Add(this.button3);
            this.panel4.Controls.Add(this.button2);
            this.panel4.Controls.Add(this.button1);
            this.panel4.Controls.Add(this.btnProducts);
            this.panel4.Controls.Add(this.btnReports);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel4.Location = new System.Drawing.Point(0, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(185, 606);
            this.panel4.TabIndex = 21;
            // 
            // toggleTheme
            // 
            this.toggleTheme.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.toggleTheme.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.toggleTheme.CheckedState.InnerBorderColor = System.Drawing.Color.White;
            this.toggleTheme.CheckedState.InnerColor = System.Drawing.Color.White;
            this.toggleTheme.Location = new System.Drawing.Point(125, 8);
            this.toggleTheme.Name = "toggleTheme";
            this.toggleTheme.Size = new System.Drawing.Size(44, 34);
            this.toggleTheme.TabIndex = 1;
            this.toggleTheme.UncheckedState.BorderColor = System.Drawing.Color.Gray;
            this.toggleTheme.UncheckedState.FillColor = System.Drawing.Color.Gray;
            this.toggleTheme.UncheckedState.InnerBorderColor = System.Drawing.Color.White;
            this.toggleTheme.UncheckedState.InnerColor = System.Drawing.Color.White;
            this.toggleTheme.CheckedChanged += new System.EventHandler(this.toggleTheme_CheckedChanged);
            // 
            // btnToggleSidebar
            // 
            this.btnToggleSidebar.BackColor = System.Drawing.Color.Transparent;
            this.btnToggleSidebar.BorderRadius = 5;
            this.btnToggleSidebar.FillColor = System.Drawing.Color.DarkMagenta;
            this.btnToggleSidebar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnToggleSidebar.ForeColor = System.Drawing.Color.LavenderBlush;
            this.btnToggleSidebar.Location = new System.Drawing.Point(12, 8);
            this.btnToggleSidebar.Name = "btnToggleSidebar";
            this.btnToggleSidebar.Size = new System.Drawing.Size(44, 31);
            this.btnToggleSidebar.TabIndex = 1;
            this.btnToggleSidebar.Text = "☰";
            this.btnToggleSidebar.Click += new System.EventHandler(this.btnToggleSidebar_Click);
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.DeepPink;
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(185, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1061, 606);
            this.panelMain.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.HotPink;
            this.panel1.Controls.Add(this.button4);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(185, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1061, 31);
            this.panel1.TabIndex = 0;
            // 
            // button4
            // 
            this.button4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button4.BorderRadius = 5;
            this.button4.FillColor = System.Drawing.Color.Red;
            this.button4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.button4.ForeColor = System.Drawing.Color.White;
            this.button4.Location = new System.Drawing.Point(1018, 5);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(31, 23);
            this.button4.TabIndex = 0;
            this.button4.Text = "X";
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // lblCashier
            // 
            this.lblCashier.BackColor = System.Drawing.Color.Transparent;
            this.lblCashier.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCashier.Location = new System.Drawing.Point(20, 20);
            this.lblCashier.Name = "lblCashier";
            this.lblCashier.Size = new System.Drawing.Size(65, 19);
            this.lblCashier.TabIndex = 22;
            this.lblCashier.Text = "Role: User";
            // 
            // lblCashierInfo
            // 
            this.lblCashierInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblCashierInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCashierInfo.Location = new System.Drawing.Point(10, 10);
            this.lblCashierInfo.Name = "lblCashierInfo";
            this.lblCashierInfo.Size = new System.Drawing.Size(99, 19);
            this.lblCashierInfo.TabIndex = 23;
            this.lblCashierInfo.Text = "Cashier/Admin:";
            // 
            // guna2Button1
            // 
            this.guna2Button1.BorderRadius = 10;
            this.guna2Button1.FillColor = System.Drawing.Color.DarkMagenta;
            this.guna2Button1.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold);
            this.guna2Button1.ForeColor = System.Drawing.Color.LavenderBlush;
            this.guna2Button1.Image = ((System.Drawing.Image)(resources.GetObject("guna2Button1.Image")));
            this.guna2Button1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.guna2Button1.Location = new System.Drawing.Point(10, 481);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.Size = new System.Drawing.Size(197, 36);
            this.guna2Button1.TabIndex = 8;
            this.guna2Button1.Text = "PRINT SETTINGS";
            this.guna2Button1.Click += new System.EventHandler(this.guna2Button1_Click);
            // 
            // button5
            // 
            this.button5.BorderRadius = 10;
            this.button5.FillColor = System.Drawing.Color.DarkMagenta;
            this.button5.Font = new System.Drawing.Font("Trebuchet MS", 10.2F, System.Drawing.FontStyle.Bold);
            this.button5.ForeColor = System.Drawing.Color.LavenderBlush;
            this.button5.Image = ((System.Drawing.Image)(resources.GetObject("button5.Image")));
            this.button5.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.button5.ImageSize = new System.Drawing.Size(24, 24);
            this.button5.Location = new System.Drawing.Point(11, 224);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(197, 37);
            this.button5.TabIndex = 0;
            this.button5.Text = "POS";
            this.button5.Click += new System.EventHandler(this.button5_Click_1);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.ImageRotate = 0F;
            this.pictureBox1.Location = new System.Drawing.Point(44, 45);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(107, 110);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // btnStaff
            // 
            this.btnStaff.BorderRadius = 10;
            this.btnStaff.FillColor = System.Drawing.Color.DarkMagenta;
            this.btnStaff.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold);
            this.btnStaff.ForeColor = System.Drawing.Color.LavenderBlush;
            this.btnStaff.Image = ((System.Drawing.Image)(resources.GetObject("btnStaff.Image")));
            this.btnStaff.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnStaff.Location = new System.Drawing.Point(12, 429);
            this.btnStaff.Name = "btnStaff";
            this.btnStaff.Size = new System.Drawing.Size(197, 36);
            this.btnStaff.TabIndex = 2;
            this.btnStaff.Text = "STAFFS";
            this.btnStaff.Click += new System.EventHandler(this.btnStaff_Click_1);
            // 
            // button3
            // 
            this.button3.BorderRadius = 10;
            this.button3.FillColor = System.Drawing.Color.DarkMagenta;
            this.button3.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold);
            this.button3.ForeColor = System.Drawing.Color.LavenderBlush;
            this.button3.Image = ((System.Drawing.Image)(resources.GetObject("button3.Image")));
            this.button3.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.button3.Location = new System.Drawing.Point(12, 275);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(197, 36);
            this.button3.TabIndex = 3;
            this.button3.Text = "MOBILE APP";
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.BorderRadius = 10;
            this.button2.FillColor = System.Drawing.Color.DarkMagenta;
            this.button2.Font = new System.Drawing.Font("Trebuchet MS", 10.2F, System.Drawing.FontStyle.Bold);
            this.button2.ForeColor = System.Drawing.Color.LavenderBlush;
            this.button2.Image = ((System.Drawing.Image)(resources.GetObject("button2.Image")));
            this.button2.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.button2.Location = new System.Drawing.Point(12, 172);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(197, 37);
            this.button2.TabIndex = 4;
            this.button2.Text = "DASHBOARD";
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.BorderRadius = 10;
            this.button1.FillColor = System.Drawing.Color.DarkMagenta;
            this.button1.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.LavenderBlush;
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.button1.Location = new System.Drawing.Point(11, 548);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(197, 36);
            this.button1.TabIndex = 5;
            this.button1.Text = "LOGOUT";
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnProducts
            // 
            this.btnProducts.BorderRadius = 10;
            this.btnProducts.FillColor = System.Drawing.Color.DarkMagenta;
            this.btnProducts.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold);
            this.btnProducts.ForeColor = System.Drawing.Color.LavenderBlush;
            this.btnProducts.Image = ((System.Drawing.Image)(resources.GetObject("btnProducts.Image")));
            this.btnProducts.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnProducts.Location = new System.Drawing.Point(11, 327);
            this.btnProducts.Name = "btnProducts";
            this.btnProducts.Size = new System.Drawing.Size(197, 36);
            this.btnProducts.TabIndex = 6;
            this.btnProducts.Text = "ITEMS";
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click_1);
            // 
            // btnReports
            // 
            this.btnReports.BorderRadius = 10;
            this.btnReports.FillColor = System.Drawing.Color.DarkMagenta;
            this.btnReports.Font = new System.Drawing.Font("Trebuchet MS", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnReports.ForeColor = System.Drawing.Color.LavenderBlush;
            this.btnReports.Image = ((System.Drawing.Image)(resources.GetObject("btnReports.Image")));
            this.btnReports.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnReports.Location = new System.Drawing.Point(11, 376);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(197, 37);
            this.btnReports.TabIndex = 7;
            this.btnReports.Text = "REPORTS";
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // DashboardFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1246, 606);
            this.ControlBox = false;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.lblCashier);
            this.Controls.Add(this.lblCashierInfo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "DashboardFrm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.DashboardFrm_Load);
            this.panel4.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Button guna2Button1;
    }
}

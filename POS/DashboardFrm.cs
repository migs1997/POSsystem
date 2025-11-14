using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace POS
{
    public partial class DashboardFrm : Form
    {
        private IMongoClient mongoClient;
        private IMongoDatabase database;

        private string currentUser;
        private string currentRole;

        private bool sidebarExpanded = true;
        private int sidebarWidthExpanded;
        private int sidebarWidthCollapsed = 60;
        private int sidebarStep = 10;
        private Timer sidebarTimer = new Timer();
        private int targetWidth;

        private Dictionary<Guna2Button, string> buttonTexts = new Dictionary<Guna2Button, string>();
        private Dictionary<Guna2Button, int> buttonOriginalWidths = new Dictionary<Guna2Button, int>();

        private Color originalFormBackColor;
        private Color originalPanel1BackColor;
        private Color originalPanel4BackColor;
        private Color originalPanelMainBackColor;
        private Dictionary<Guna2Button, Color> originalButtonColors = new Dictionary<Guna2Button, Color>();
        private Color originalLblCashierColor;
        private Color originalLblCashierInfoColor;

        private Guna2Button activeButton = null;

        // -------------------- LIGHT MODE COLORS --------------------
        private Color Light_BackColor => originalFormBackColor;
        private Color Light_PanelBackColor => originalPanel4BackColor;
        private Color Light_ActiveButton => Color.Pink; // active button highlight
        private Color Light_ButtonText => Color.LavenderBlush;
        // -------------------- DARK MODE COLORS --------------------
        private Color Dark_BackColor => Color.FromArgb(30, 30, 30);
        private Color Dark_PanelBackColor => Color.FromArgb(45, 45, 48);
        private Color Dark_ActiveButton => Color.DimGray; // active button highlight
        private Color Dark_InactiveButton => Color.FromArgb(70, 70, 70); // inactive button color
        private Color Dark_ButtonText => Color.White;

        // Sidebar Toggle Button Colors
        private Color Light_ToggleButton => Color.DarkMagenta; // light mode color
        private Color Dark_ToggleButton => Color.FromArgb(60, 60, 60); // dark mode color


        public DashboardFrm()
        {
            InitializeComponent();
            currentUser = "Guest";
            currentRole = "Administrator";
        }

        public DashboardFrm(string username, string role)
        {
            InitializeComponent();
            currentUser = username;
            currentRole = role;
        }

        private void DashboardFrm_Load(object sender, EventArgs e)
        {
            // ---------- Connect to MongoDB ----------
            try
            {
                mongoClient = new MongoClient("mongodb+srv://MobApp:admin123@cluster0.k28aler.mongodb.net/dbpos?retryWrites=true&w=majority&appName=Cluster0");
                database = mongoClient.GetDatabase("dbpos");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error connecting to MongoDB: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ---------- Role-based button enable/disable ----------
            if (currentRole == "Cashier")
            {
                LoadForm(new posnewFrm(currentUser, currentRole));
                btnStaff.Enabled = false;
                btnProducts.Enabled = false;
                btnReports.Enabled = false;
                button3.Enabled = false;
                button2.Enabled = false;
            }
            else if (currentRole == "Administrator")
            {
                btnStaff.Enabled = true;
                btnProducts.Enabled = true;
                button3.Enabled = true;
                btnReports.Enabled = true;
                LoadForm(new DASH());
            }

            lblCashier.Text = currentRole + ": " + currentUser;

            // ---------- Store original button texts and widths ----------
            foreach (var btn in panel4.Controls.OfType<Guna2Button>())
            {
                if (btn != btnToggleSidebar)
                {
                    buttonTexts[btn] = btn.Text;
                    buttonOriginalWidths[btn] = btn.Width;
                }
            }

            sidebarTimer.Interval = 15;
            sidebarTimer.Tick += SidebarTimer_Tick;
            StoreOriginalColors();
            sidebarWidthExpanded = panel4.Width;
            SetFormRoundedCorners(20);

            // ---------- Highlight default dashboard button ----------
            activeButton = button2;
            HighlightButton(activeButton);
        }

        private void StoreOriginalColors()
        {
            originalFormBackColor = this.BackColor;
            originalPanel1BackColor = panel1.BackColor;
            originalPanel4BackColor = panel4.BackColor;
            originalPanelMainBackColor = panelMain.BackColor;
            originalLblCashierColor = lblCashier.ForeColor;
            originalLblCashierInfoColor = lblCashierInfo.ForeColor;

            foreach (var btn in panel4.Controls.OfType<Guna2Button>())
            {
                originalButtonColors[btn] = btn.FillColor;
            }
        }

        private void SetFormRoundedCorners(int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddArc(new Rectangle(0, 0, radius, radius), 180, 90);
            path.AddArc(new Rectangle(this.Width - radius, 0, radius, radius), 270, 90);
            path.AddArc(new Rectangle(this.Width - radius, this.Height - radius, radius, radius), 0, 90);
            path.AddArc(new Rectangle(0, this.Height - radius, radius, radius), 90, 90);
            path.CloseFigure();
            this.Region = new Region(path);
        }

        // ---------- Sidebar Toggle ----------
        private void btnToggleSidebar_Click(object sender, EventArgs e)
        {
            targetWidth = sidebarExpanded ? sidebarWidthCollapsed : sidebarWidthExpanded;
            sidebarTimer.Start();
            sidebarExpanded = !sidebarExpanded;
        }

        private void SidebarTimer_Tick(object sender, EventArgs e)
        {
            if (panel4.Width < targetWidth)
                panel4.Width = Math.Min(panel4.Width + sidebarStep, targetWidth);
            else
                panel4.Width = Math.Max(panel4.Width - sidebarStep, targetWidth);

            foreach (var btn in panel4.Controls.OfType<Guna2Button>())
            {
                if (btn == btnToggleSidebar) continue;

                int minBtnWidth = sidebarWidthCollapsed - 4;
                int maxBtnWidth = buttonOriginalWidths[btn];
                double t = (double)(panel4.Width - sidebarWidthCollapsed) / (sidebarWidthExpanded - sidebarWidthCollapsed);
                btn.Width = (int)(minBtnWidth + t * (maxBtnWidth - minBtnWidth));

                if (panel4.Width <= sidebarWidthCollapsed + 1)
                {
                    btn.Text = "";
                    btn.ImageAlign = HorizontalAlignment.Center;
                    int leftMargin = (panel4.Width - btn.Width) / 2;
                    btn.Margin = new Padding(leftMargin, btn.Margin.Top, 0, btn.Margin.Bottom);
                }
                else
                {
                    btn.Text = buttonTexts[btn];
                    btn.ImageAlign = HorizontalAlignment.Left;
                }

                // Keep active button highlighted
                if (btn == activeButton)
                    btn.FillColor = toggleTheme.Checked ? Dark_ActiveButton : Light_ActiveButton;
                else
                    btn.FillColor = toggleTheme.Checked ? Dark_InactiveButton : originalButtonColors[btn];

                btn.ForeColor = toggleTheme.Checked ? Dark_ButtonText : Light_ButtonText;
            }

            pictureBox1.Visible = panel4.Width > sidebarWidthCollapsed + 1;

            if (panel4.Width == targetWidth)
                sidebarTimer.Stop();

            // Make sure toggle button also matches theme during animation
            btnToggleSidebar.FillColor = toggleTheme.Checked ? Dark_ToggleButton : Light_ToggleButton;
            btnToggleSidebar.ForeColor = toggleTheme.Checked ? Dark_ButtonText : Light_ButtonText;

        }

        // ---------- Theme Toggle ----------
        private void toggleTheme_CheckedChanged(object sender, EventArgs e)
        {
            bool darkMode = toggleTheme.Checked;

            this.BackColor = darkMode ? Dark_BackColor : Light_BackColor;
            panel1.BackColor = darkMode ? Dark_PanelBackColor : originalPanel1BackColor;
            panel4.BackColor = darkMode ? Dark_PanelBackColor : Light_PanelBackColor;
            panelMain.BackColor = darkMode ? Dark_BackColor : originalPanelMainBackColor;
            lblCashier.ForeColor = darkMode ? Dark_ButtonText : originalLblCashierColor;
            lblCashierInfo.ForeColor = darkMode ? Dark_ButtonText : originalLblCashierInfoColor;

            foreach (var btn in panel4.Controls.OfType<Guna2Button>())
            {
                if (btn == btnToggleSidebar) continue;

                if (btn == activeButton)
                    btn.FillColor = darkMode ? Dark_ActiveButton : Light_ActiveButton;
                else
                    btn.FillColor = darkMode ? Dark_InactiveButton : originalButtonColors[btn];

                btn.ForeColor = darkMode ? Dark_ButtonText : Light_ButtonText;
            }
            // Update toggle button color
            btnToggleSidebar.FillColor = toggleTheme.Checked ? Dark_ToggleButton : Light_ToggleButton;
            btnToggleSidebar.ForeColor = toggleTheme.Checked ? Dark_ButtonText : Light_ButtonText;

        }

        // ---------- Button Highlight ----------
        private void HighlightButton(Guna2Button btn)
        {
            activeButton = btn;
            bool darkMode = toggleTheme.Checked;

            foreach (var b in panel4.Controls.OfType<Guna2Button>())
            {
                if (b == btnToggleSidebar) continue; // toggle button is skipped

                if (b == activeButton)
                {
                    b.FillColor = darkMode ? Dark_ActiveButton : Light_ActiveButton;
                    b.ForeColor = Color.White;
                }
                else
                {
                    b.FillColor = darkMode ? Dark_InactiveButton : originalButtonColors[b];
                    b.ForeColor = darkMode ? Dark_ButtonText : Light_ButtonText;
                }
            }

            // Update toggle button separately
            btnToggleSidebar.FillColor = darkMode ? Dark_ToggleButton : Light_ToggleButton;
            btnToggleSidebar.ForeColor = darkMode ? Dark_ButtonText : Light_ButtonText;
        }


        // ---------- Button Click Events ----------
        private void btnStaff_Click_1(object sender, EventArgs e) { HighlightButton(btnStaff); LoadForm(new EmployeesFrm()); }
        private void btnProducts_Click_1(object sender, EventArgs e) { HighlightButton(btnProducts); LoadForm(new ITEMSS(this)); }
        private void button3_Click(object sender, EventArgs e) { HighlightButton(button3); LoadForm(new AdminFrm()); }
        private void button2_Click(object sender, EventArgs e) { HighlightButton(button2); LoadForm(new DASH()); }
        private void btnReports_Click(object sender, EventArgs e) { HighlightButton(btnReports); LoadForm(new ReportsForm()); }
        private void button5_Click_1(object sender, EventArgs e) { HighlightButton(button5); LoadForm(new posnewFrm(currentUser, currentRole)); }

        private void button1_Click(object sender, EventArgs e)
        {
            activeButton = null;
            foreach (var b in panel4.Controls.OfType<Guna2Button>())
                b.FillColor = originalButtonColors[b];

            this.Hide();
            LogInFrm loginFrm = new LogInFrm();
            loginFrm.Show();
        }

        public void LoadForm(Form frm)
        {
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            panelMain.Controls.Clear();
            panelMain.Controls.Add(frm);
            frm.Show();
        }

        private void button4_Click(object sender, EventArgs e) { Application.Exit(); }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            HighlightButton(guna2Button1); LoadForm(new PrintSettings_SingleFile());
        }
    }
}

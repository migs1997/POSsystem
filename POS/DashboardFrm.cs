using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POS
{
    public partial class DashboardFrm : Form
    {
        MySqlConnection conn = new MySqlConnection(@"datasource=localhost;port=3306;username=root;password=");
        MySqlCommand cmd = new MySqlCommand();

        private string currentUser;
        private string currentRole;

        // ✅ Default constructor (for old calls like new DashboardFrm())
        public DashboardFrm()
        {
            InitializeComponent();
            currentUser = "Guest";       // default
            currentRole = "Administrator"; // default
        }

        // ✅ Constructor for login
        public DashboardFrm(string username, string role)
        {
            InitializeComponent();
            currentUser = username;
            currentRole = role;
        }

        private void DashboardFrm_Load(object sender, EventArgs e)
        {
            if (currentRole == "Cashier")
            {
                // Load POS directly
                LoadForm(new posnewFrm(currentUser, currentRole));

                // Disable/hide other buttons
                btnStaff.Enabled = false;
                btnProducts.Enabled = false;
                btnReports.Enabled = false;
                button3.Enabled = false; // stock
                button2.Enabled = false;
            }
            else if (currentRole == "Administrator")
            {
                // Admin sees everything
                btnStaff.Enabled = true;
                btnProducts.Enabled = true;
                button3.Enabled = true; // stock
                btnReports.Enabled = true;

                LoadForm(new DASH());
            }

            // ✅ Show logged-in user
            lblCashier.Text = currentRole + ": " + currentUser;
        }





        private void btnStaff_Click(object sender, EventArgs e)
        {
            this.Hide();
            EmployeesFrm empFrm = new EmployeesFrm();
            empFrm.Show();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            this.Hide();
            ProductsFrm prodFrm = new ProductsFrm();
            prodFrm.Show();
        }

        private void btnCategory_Click(object sender, EventArgs e)
        {
            this.Hide();
            CategoryFrm catFrm = new CategoryFrm();
            catFrm.Show();
        }

        private void btnStock_Click(object sender, EventArgs e)
        {
            this.Hide();
            StockFrm stcksFrm = new StockFrm();
            stcksFrm.Show();
        }



        




        private void btnReports_Click(object sender, EventArgs e)
        {
            LoadForm(new ReportsForm());
        }

        

        

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            LogInFrm loginFrm = new LogInFrm();
            loginFrm.Show();
        }

        private void btnProducts_Click_1(object sender, EventArgs e)
        {
            LoadForm(new ITEMSS(this));
        }

        private void btnStaff_Click_1(object sender, EventArgs e)
        {
            LoadForm(new EmployeesFrm());
        }

        

        private void button3_Click(object sender, EventArgs e)
        {
            LoadForm(new AdminFrm());
        }

        

        private void button2_Click(object sender, EventArgs e)
        {
            LoadForm(new DASH());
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

        

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblUser_Click(object sender, EventArgs e)
        {

        }


        private void button5_Click_1(object sender, EventArgs e)
        {
            LoadForm(new posnewFrm(currentUser, currentRole));
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

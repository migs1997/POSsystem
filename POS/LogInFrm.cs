using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace POS
{
    public partial class LogInFrm : Form
    {
        MySqlConnection conn = new MySqlConnection(@"datasource=localhost;port=3306;username=root;password=;");
        MySqlCommand cmd = new MySqlCommand();


        public LogInFrm()
        {
            InitializeComponent();
        }

        private void LogInFrm_Load(object sender, EventArgs e)
        {
            cmd.Connection = conn;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Username and password cannot be empty!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "SELECT user_level FROM dbpos.users WHERE username=@username AND password=@password LIMIT 1";

            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@password", txtPassword.Text);

                conn.Open();
                object result = cmd.ExecuteScalar();
                conn.Close();

                if (result != null)
                {
                    string userLevel = result.ToString();

                    // Update status for logged in user
                    conn.Open();
                    MySqlCommand updateCmd = new MySqlCommand(
                        "UPDATE dbpos.users SET status='1' WHERE username=@username", conn);
                    updateCmd.Parameters.AddWithValue("@username", txtUsername.Text);
                    updateCmd.ExecuteNonQuery();
                    conn.Close();

                    // Pass username + role
                    DashboardFrm dshbrd = new DashboardFrm(txtUsername.Text, userLevel);
                    dshbrd.Show();
                    this.Hide();
                }

                else
                {
                    MessageBox.Show("Invalid username or password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }





        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

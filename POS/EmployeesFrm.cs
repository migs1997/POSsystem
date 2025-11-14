using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;


namespace POS
{
    public partial class EmployeesFrm : Form
    {
        private MongoClient client;
        private IMongoDatabase database;
        private IMongoCollection<BsonDocument> usersCollection;
        private BindingSource bsource = new BindingSource();
        private DataTable dtset;

        


        public EmployeesFrm()
        {
            InitializeComponent();
            InitializeMongo();
            SetupDGV();
            GetStaff();
            disableTextBox(); // disable inputs on load
            this.Load += EmployeesFrm_Load;


            

            



        }





        private void InitializeMongo()
        {
            client = new MongoClient("mongodb+srv://MobApp:admin123@cluster0.k28aler.mongodb.net/dbpos?retryWrites=true&w=majority&appName=Cluster0");
            database = client.GetDatabase("mobapp");
            usersCollection = database.GetCollection<BsonDocument>("desusers");
        }

        private void EmployeesFrm_Load(object sender, EventArgs e)
        {
            GetStaff();
            SetupDGV();
        }

        private void SetupDGV()
        {
            DGVStaff.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Default;
            DGVStaff.EnableHeadersVisualStyles = false;
            DGVStaff.GridColor = Color.FromArgb(230, 230, 230);
            DGVStaff.RowHeadersVisible = false;
            DGVStaff.BorderStyle = BorderStyle.None;
            DGVStaff.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DGVStaff.MultiSelect = false;
            DGVStaff.AllowUserToResizeRows = false;

            // Header style
            DGVStaff.ColumnHeadersDefaultCellStyle.BackColor = Color.HotPink;
            DGVStaff.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            DGVStaff.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            DGVStaff.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DGVStaff.ColumnHeadersHeight = 50;
            DGVStaff.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Row style
            DGVStaff.DefaultCellStyle.BackColor = Color.White;
            DGVStaff.DefaultCellStyle.ForeColor = Color.Black;
            DGVStaff.DefaultCellStyle.Font = new Font("Segoe UI", 11F);
            DGVStaff.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 230, 255);
            DGVStaff.DefaultCellStyle.SelectionForeColor = Color.Black;
            DGVStaff.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DGVStaff.RowTemplate.Height = 50;
            DGVStaff.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            DGVStaff.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            DGVStaff.CellBorderStyle = DataGridViewCellBorderStyle.None;
            DGVStaff.DefaultCellStyle.Padding = new Padding(5);
            DGVStaff.ReadOnly = true;


            DGVStaff.CellClick += DGVStaff_CellClick;

            DGVStaff.ColumnHeadersDefaultCellStyle.SelectionBackColor = DGVStaff.ColumnHeadersDefaultCellStyle.BackColor;
            DGVStaff.ColumnHeadersDefaultCellStyle.SelectionForeColor = DGVStaff.ColumnHeadersDefaultCellStyle.ForeColor;

        }




        private void HideUnwantedColumns()
        {
            string[] hidden = { "id", "password", "status", "user_level" };
            foreach (var name in hidden)
            {
                if (DGVStaff.Columns.Contains(name))
                    DGVStaff.Columns[name].Visible = false;
            }

            // Rename headers
            if (DGVStaff.Columns.Contains("username")) DGVStaff.Columns["username"].HeaderText = "User Name";
            if (DGVStaff.Columns.Contains("first_name")) DGVStaff.Columns["first_name"].HeaderText = "First Name";
            if (DGVStaff.Columns.Contains("last_name")) DGVStaff.Columns["last_name"].HeaderText = "Last Name";
            if (DGVStaff.Columns.Contains("middle_name")) DGVStaff.Columns["middle_name"].HeaderText = "Middle Name";
            if (DGVStaff.Columns.Contains("contact_no")) DGVStaff.Columns["contact_no"].HeaderText = "Contact #";
            if (DGVStaff.Columns.Contains("birthdate")) DGVStaff.Columns["birthdate"].HeaderText = "Birth Date";
            if (DGVStaff.Columns.Contains("address")) DGVStaff.Columns["address"].HeaderText = "Address";
            if (DGVStaff.Columns.Contains("age")) DGVStaff.Columns["age"].HeaderText = "Age";
        }




        private void GetStaff()
        {
            var documents = usersCollection.Find(new BsonDocument()).ToList();
            dtset = new DataTable();
            dtset.Columns.Add("id");
            dtset.Columns.Add("username");
            dtset.Columns.Add("password");
            dtset.Columns.Add("last_name");
            dtset.Columns.Add("first_name");
            dtset.Columns.Add("middle_name");
            dtset.Columns.Add("birthdate");
            dtset.Columns.Add("address");
            dtset.Columns.Add("age");
            dtset.Columns.Add("contact_no");
            dtset.Columns.Add("status");
            dtset.Columns.Add("user_level");

            foreach (var doc in documents)
            {
                dtset.Rows.Add(
                    doc.GetValue("_id").ToString(),
                    doc.Contains("username") ? doc["username"].ToString() : "",
                    doc.Contains("password") ? doc["password"].ToString() : "",
                    doc.Contains("last_name") ? doc["last_name"].ToString() : "",
                    doc.Contains("first_name") ? doc["first_name"].ToString() : "",
                    doc.Contains("middle_name") ? doc["middle_name"].ToString() : "",
                    doc.Contains("birthdate") ? doc["birthdate"].ToString() : "",
                    doc.Contains("address") ? doc["address"].ToString() : "",
                    doc.Contains("age") ? doc["age"].ToString() : "",
                    doc.Contains("contact_no") ? doc["contact_no"].ToString() : "",
                    doc.Contains("status") ? doc["status"].ToString() : "0",
                    doc.Contains("user_level") ? doc["user_level"].ToString() : ""
                );
            }

            bsource.DataSource = dtset;
            DGVStaff.DataSource = bsource;
            HideUnwantedColumns();
        }


        private void DGVStaff_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = DGVStaff.Rows[e.RowIndex];
            txtID.Text = row.Cells["id"].Value.ToString();
            txtUsername.Text = row.Cells["username"].Value.ToString();
            txtPassword.Text = row.Cells["password"].Value.ToString();
            txtLastName.Text = row.Cells["last_name"].Value.ToString();
            txtFirstName.Text = row.Cells["first_name"].Value.ToString();
            txtMiddleName.Text = row.Cells["middle_name"].Value.ToString();
            DTPBirthDate.Text = row.Cells["birthdate"].Value.ToString();
            txtAddress.Text = row.Cells["address"].Value.ToString();
            txtAge.Text = row.Cells["age"].Value.ToString();
            txtContactNo.Text = row.Cells["contact_no"].Value.ToString();
            txtStatus.Text = row.Cells["status"].Value.ToString();
            cmbUserLevel.SelectedItem = row.Cells["user_level"].Value.ToString();

            // Enable buttons
            btnEdit.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            clearTextBox();
            enableTextBox();
            btnAdd.Visible = false;
            btnSave.Visible = true;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            var row = DGVStaff.SelectedRows[0];
            var newUser = new BsonDocument
            {
                { "username", txtUsername.Text },
                { "password", txtPassword.Text },
                { "last_name", txtLastName.Text },
                { "first_name", txtFirstName.Text },
                { "middle_name", txtMiddleName.Text },
                { "contact_no", txtContactNo.Text },
                { "birthdate", DTPBirthDate.Value.ToString("yyyy-MM-dd") },
                { "address", txtAddress.Text },
                { "age", txtAge.Text },
                { "status", "0" },
                { "user_level", cmbUserLevel.SelectedItem?.ToString() ?? "Cashier" }

            };

            usersCollection.InsertOne(newUser);
            MessageBox.Show("Employee record successfully added!");
            GetStaff();
            btnSave.Visible = false;
            btnAdd.Visible = true;
            btnEdit.Enabled = true;
            btnDelete.Enabled = true;
            clearTextBox();
            disableTextBox();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (DGVStaff.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row first!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Get the selected row
            var row = DGVStaff.SelectedRows[0];

            // Example: populate the textboxes
            txtID.Text = row.Cells["ID"].Value.ToString();
            txtUsername.Text = row.Cells["Username"].Value.ToString();
            txtFirstName.Text = row.Cells["First_Name"].Value.ToString();
            txtLastName.Text = row.Cells["Last_Name"].Value.ToString();
            txtMiddleName.Text = row.Cells["Middle_Name"].Value.ToString();
            txtContactNo.Text = row.Cells["Contact_No"].Value.ToString();
            txtAddress.Text = row.Cells["Address"].Value.ToString();
            txtAge.Text = row.Cells["Age"].Value.ToString();
            cmbUserLevel.SelectedItem = row.Cells["User_Level"].Value.ToString();
            DTPBirthDate.Value = Convert.ToDateTime(row.Cells["BirthDate"].Value);

            enableTextBox();
            btnEdit.Visible = false;
            btnUpdate.Visible = true;
            btnAdd.Enabled = false;
            btnDelete.Enabled = false;
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(txtID.Text));
            var update = Builders<BsonDocument>.Update
                .Set("username", txtUsername.Text)
                .Set("password", txtPassword.Text)
                .Set("last_name", txtLastName.Text)
                .Set("first_name", txtFirstName.Text)
                .Set("middle_name", txtMiddleName.Text)
                .Set("contact_no", txtContactNo.Text)
                .Set("birthdate", DTPBirthDate.Value.ToString("yyyy-MM-dd"))
                .Set("age", txtAge.Text)
                .Set("address", txtAddress.Text)
                .Set("user_level", cmbUserLevel.SelectedItem?.ToString() ?? "Cashier");


            usersCollection.UpdateOne(filter, update);
            MessageBox.Show("Employee record successfully updated!");
            GetStaff();
            btnUpdate.Visible = false;
            btnEdit.Visible = true;
            btnAdd.Enabled = true;
            btnDelete.Enabled = true;
            clearTextBox();
            disableTextBox();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (DGVStaff.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an employee to delete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = DGVStaff.SelectedRows[0];
            string id = row.Cells["id"].Value.ToString();

            var confirm = MessageBox.Show("Are you sure you want to delete this employee?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(id));
            var result = usersCollection.DeleteOne(filter);

            if (result.DeletedCount > 0)
                MessageBox.Show("Employee record successfully deleted!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Employee not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            GetStaff();
            clearTextBox();
        }



        private void btnClear_Click(object sender, EventArgs e)
        {
            clearTextBox();
            disableTextBox();
            btnAdd.Visible = true;
            btnSave.Visible = false;
            btnEdit.Visible = true;
            btnUpdate.Visible = false;
            btnEdit.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
                bsource.RemoveFilter();
            else
                bsource.Filter = $"last_name LIKE '%{txtSearch.Text}%' OR first_name LIKE '%{txtSearch.Text}%'";
        }

        private void enableTextBox()
        {
            txtUsername.Enabled = true;
            txtPassword.Enabled = true;
            txtLastName.Enabled = true;
            txtFirstName.Enabled = true;
            txtMiddleName.Enabled = true;
            txtContactNo.Enabled = true;
            txtAge.Enabled = true;
            txtAddress.Enabled = true;
            cmbUserLevel.Enabled = true; // enableTextBox
            

            DTPBirthDate.Enabled = true;
        }

        private void disableTextBox()
        {
            txtUsername.Enabled = false;
            txtPassword.Enabled = false;
            txtLastName.Enabled = false;
            txtFirstName.Enabled = false;
            txtMiddleName.Enabled = false;
            txtContactNo.Enabled = false;
            txtAge.Enabled = false;
            txtAddress.Enabled = false;
            cmbUserLevel.Enabled = false; // disableTextBox
            DTPBirthDate.Enabled = false;
        }

        private void clearTextBox()
        {
            txtID.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtLastName.Text = "";
            txtFirstName.Text = "";
            txtMiddleName.Text = "";
            txtAddress.Text = "";
            txtAge.Text = "";
            txtContactNo.Text = "";
            txtStatus.Text = "";
            cmbUserLevel.Text = "";
            DTPBirthDate.Value = DateTime.Now;
        }
    }
}

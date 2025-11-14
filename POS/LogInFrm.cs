using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Windows.Forms;

namespace POS
{
    public partial class LogInFrm : Form
    {
        private IMongoDatabase database;
        private System.Windows.Forms.Timer fadeTimer; // Declared here

        public LogInFrm()
        {
            InitializeComponent();
            // 🛑 FIX 1: Initialize the fadeTimer object here to prevent NullReferenceException
            fadeTimer = new System.Windows.Forms.Timer();
            fadeTimer.Interval = 50; // Set a suitable interval (e.g., 50ms)
            fadeTimer.Tick += fadeTimer_Tick; // Ensure the Tick event is hooked up
        }

        private void LogInFrm_Load(object sender, EventArgs e)
        {
            // ConnectToMongo should ideally be awaited in a real-world app, but for simplicity, 
            // we keep it here and rely on the null check in btnLogin_Click.
            ConnectToMongo();
            this.Opacity = 0; // Form starts fully transparent
            fadeTimer.Start();
        }

        private void ConnectToMongo()
        {
            try
            {
                // NOTE: Your connection string specifies /dbpos in the path. 
                // We will use "dbpos" here to be consistent with the URI.
                var client = new MongoClient("mongodb+srv://MobApp:admin123@cluster0.k28aler.mongodb.net/mobapp?retryWrites=true&w=majority&appName=Cluster0");

                // 🛑 FIX 2: Use the database name specified in the connection string URI ('dbpos')
                database = client.GetDatabase("mobapp");

                // Test connection by fetching a name (optional but good practice)
                var test = database.RunCommand((Command<BsonDocument>)"{ping:1}");

                // If no exception was thrown and we reached here, the connection is good.
                Console.WriteLine("✅ Connected to MongoDB successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error connecting to MongoDB: " + ex.Message,
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // IMPORTANT: Since the connection failed, the 'database' object remains null.
                database = null;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Username and password cannot be empty!", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🛑 FIX 3: CRITICAL NULL CHECK
            if (database == null)
            {
                MessageBox.Show("Cannot log in. MongoDB connection failed during startup.", "Connection Unavailable",
                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // MongoDB collection for users
                var usersCollection = database.GetCollection<BsonDocument>("desusers");

                // Build filter for username and password
                var filter = Builders<BsonDocument>.Filter.And(
                    Builders<BsonDocument>.Filter.Eq("username", txtUsername.Text),
                    Builders<BsonDocument>.Filter.Eq("password", txtPassword.Text)
                );

                // Find matching user
                var user = usersCollection.Find(filter).FirstOrDefault();

                if (user != null)
                {
                    // Update user's status as integer (works with existing schema)
                    var update = Builders<BsonDocument>.Update.Set("status", 1);
                    usersCollection.UpdateOne(filter, update);

                    // Fetch user_level safely
                    string userLevel = "staff"; // default
                    if (user.Contains("user_level"))
                    {
                        var levelValue = user["user_level"];
                        if (levelValue.IsString)
                        {
                            userLevel = levelValue.AsString;
                        }
                        else if (levelValue.IsInt32)
                        {
                            int lvl = levelValue.AsInt32;
                            if (lvl == 1)
                                userLevel = "admin";
                            else if (lvl == 2)
                                userLevel = "staff";
                            else
                                userLevel = "staff"; // fallback
                        }
                        else
                        {
                            userLevel = levelValue.ToString();
                        }
                    }

                    // Open Dashboard
                    DashboardFrm dshbrd = new DashboardFrm(txtUsername.Text, userLevel);
                    dshbrd.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password!", "Login Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error: " + ex.Message,
                    "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void fadeTimer_Tick(object sender, EventArgs e)
        {
            if (this.Opacity < 1)
            {
                this.Opacity += 0.05; // Increase opacity gradually
            }
            else
            {
                fadeTimer.Stop(); // Stop timer once fully visible
            }
        }

    }
}
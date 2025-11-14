using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.IO;
using System.Media;

namespace POS
{
    public partial class NotificationFrm : Form
    {
        private string soundPath;
        private int durationMs;
        private Label lblMessage;

        /// <summary>
        /// Constructor for NotificationFrm with message, WAV file, and duration
        /// </summary>
        /// <param name="message">Message to display</param>
        /// <param name="wavFilePath">Full path to WAV file</param>
        /// <param name="displayDuration">Display duration in milliseconds</param>
        public NotificationFrm(string message, string wavFilePath, int displayDuration = 2000)
        {
            InitializeComponent(); // Keep Designer initialization

            this.soundPath = wavFilePath;
            this.durationMs = displayDuration;

            // Create message label dynamically
            lblMessage = new Label
            {
                Name = "lblMessage",
                Text = message,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.Black
            };
            this.Controls.Add(lblMessage);

            // Optional form styling
            this.FormBorderStyle = FormBorderStyle.None;
            this.TopMost = true;
            this.BackColor = Color.LightGreen;
            this.Size = new Size(300, 60);
            this.Opacity = 0;
            this.StartPosition = FormStartPosition.Manual;

            // Ensure the WAV file exists
            if (!File.Exists(soundPath))
            {
                string defaultSound = @"C:\xampp\htdocs\POS\POS\notify.wav";
                if (File.Exists(defaultSound))
                {
                    try
                    {
                        File.Copy(defaultSound, soundPath, true);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Failed to copy notify.wav: " + ex.Message);
                    }
                }
            }
        }

        /// <summary>
        /// Show notification with slide/fade animation
        /// </summary>
        public async void ShowNotification()
        {
            PlaySound();

            int targetX = Screen.PrimaryScreen.WorkingArea.Width - this.Width - 20;
            int targetY = Screen.PrimaryScreen.WorkingArea.Height - this.Height - 20;

            // Start off-screen
            this.Location = new Point(targetX, Screen.PrimaryScreen.WorkingArea.Height);
            this.Show();

            // Slide in and fade in
            while (this.Location.Y > targetY)
            {
                this.Location = new Point(targetX, this.Location.Y - 5);
                if (this.Opacity < 1) this.Opacity += 0.05;
                await Task.Delay(10);
            }
            this.Opacity = 1;

            await Task.Delay(durationMs);

            // Fade out and slide down
            while (this.Opacity > 0)
            {
                this.Opacity -= 0.05;
                this.Location = new Point(targetX, this.Location.Y + 5);
                await Task.Delay(10);
            }

            this.Close();
        }

        /// <summary>
        /// Play the WAV sound
        /// </summary>
        private void PlaySound()
        {
            if (File.Exists(soundPath))
            {
                try
                {
                    SoundPlayer player = new SoundPlayer(soundPath);
                    player.Play(); // async playback
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error playing sound: " + ex.Message);
                }
            }
            else
            {
                Console.WriteLine("Sound file not found: " + soundPath);
            }
        }
    }
}

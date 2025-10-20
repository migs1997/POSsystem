using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Media;
using System.IO;

namespace POS
{
    public partial class NotificationFrm : Form
    {
        private string soundPath;
        private int durationMs;

        public NotificationFrm(string message, string wavFilePath, int displayDuration = 2000)
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.Manual;
            this.BackColor = Color.LightGreen;
            this.Size = new Size(300, 60);
            this.TopMost = true;
            this.Opacity = 0; // Start invisible

            this.soundPath = wavFilePath;
            this.durationMs = displayDuration;

            Label lblMessage = new Label
            {
                Text = message,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.Black
            };

            this.Controls.Add(lblMessage);
        }

        public async void ShowNotification()
        {
            // Play custom WAV sound
            try
            {
                if (File.Exists(soundPath))
                {
                    SoundPlayer player = new SoundPlayer(soundPath);
                    player.Play(); // async playback
                }
                else
                {
                    SystemSounds.Beep.Play(); // fallback
                }
            }
            catch
            {
                SystemSounds.Beep.Play(); // fallback
            }

            // Target position (bottom-right of screen)
            int targetX = Screen.PrimaryScreen.WorkingArea.Width - this.Width - 20;
            int targetY = Screen.PrimaryScreen.WorkingArea.Height - this.Height - 20;

            // Start off-screen
            this.Location = new Point(targetX, Screen.PrimaryScreen.WorkingArea.Height);
            this.Show();

            // Slide in & fade in
            while (this.Location.Y > targetY)
            {
                this.Location = new Point(targetX, this.Location.Y - 5);
                if (this.Opacity < 1) this.Opacity += 0.05;
                await Task.Delay(10);
            }
            this.Opacity = 1; // fully visible

            // Wait for duration
            await Task.Delay(durationMs);

            // Fade out & slide down
            while (this.Opacity > 0)
            {
                this.Opacity -= 0.05;
                this.Location = new Point(targetX, this.Location.Y + 5);
                await Task.Delay(10);
            }

            this.Close();
        }
    }
}

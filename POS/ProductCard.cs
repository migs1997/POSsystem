using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace POS
{
    public partial class ProductCard : UserControl
    {
        public new string ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public Image ProductImage { get; set; }

        public event EventHandler AddToCartClicked;

        private Color originalBackColor;




        private void SetRoundedCorners(int radius)
        {
            var path = new GraphicsPath();
            path.StartFigure();

            // Top left corner
            path.AddArc(new Rectangle(0, 0, radius, radius), 180, 90);
            // Top edge
            path.AddLine(radius, 0, this.Width - radius, 0);
            // Top right corner
            path.AddArc(new Rectangle(this.Width - radius, 0, radius, radius), 270, 90);
            // Right edge
            path.AddLine(this.Width, radius, this.Width, this.Height - radius);
            // Bottom right corner
            path.AddArc(new Rectangle(this.Width - radius, this.Height - radius, radius, radius), 0, 90);
            // Bottom edge
            path.AddLine(this.Width - radius, this.Height, radius, this.Height);
            // Bottom left corner
            path.AddArc(new Rectangle(0, this.Height - radius, radius, radius), 90, 90);
            path.CloseFigure();

            this.Region = new Region(path);
        }


        public ProductCard()
        {
            InitializeComponent();

            originalBackColor = this.BackColor;

            // Make the whole card clickable (including inner controls)
            this.Click += ProductCard_Click;
            foreach (Control ctrl in this.Controls)
            {
                ctrl.Click += ProductCard_Click;
            }

            this.Cursor = Cursors.Hand;
        }

        public ProductCard(string name, decimal price, Image img) : this()
        {
            ProductName = name;
            ProductPrice = price;
            ProductImage = img;

            lblName.Text = ProductName;
            lblPrice.Text = "₱" + ProductPrice.ToString("N2");
            pic.Image = ProductImage;

            this.Resize += (s, e) => SetRoundedCorners(25);
            this.Load += (s, e) => SetRoundedCorners(25);
        }

        private async void ProductCard_Click(object sender, EventArgs e)
        {
            AddToCartClicked?.Invoke(this, EventArgs.Empty);

            ShowPlusOneAnimation();

            try
            {
                var flashColor = Color.FromArgb(200, 255, 200); // light green
                this.BackColor = flashColor;
                await Task.Delay(200);
            }
            finally
            {
                if (!this.IsDisposed && this.Created)
                    this.BackColor = originalBackColor;
            }
        }

        private async void ShowPlusOneAnimation()
        {
            Label plusOne = new Label
            {
                Text = "+1",
                ForeColor = Color.Red,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(this.Width / 2 - 10, this.pic.Top + 10),
                Parent = this
            };

            this.Controls.Add(plusOne);
            plusOne.BringToFront();

            int steps = 15;
            for (int i = 0; i < steps; i++)
            {
                if (plusOne.IsDisposed) return;
                plusOne.Top -= 2;
                plusOne.ForeColor = Color.FromArgb(Math.Max(0, 255 - i * 15), 0, 0);
                await Task.Delay(30);
            }

            if (!plusOne.IsDisposed)
                this.Controls.Remove(plusOne);
        }

        private void ProductCard_MouseEnter(object sender, EventArgs e)
        {
            if (!this.IsDisposed && this.Created)
                this.BackColor = Color.LightGray;
        }

        private void ProductCard_MouseLeave(object sender, EventArgs e)
        {
            if (!this.IsDisposed && this.Created)
                this.BackColor = originalBackColor;
        }
    }
}

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;


namespace POS
{
    public partial class CartItemControl : UserControl
    {
        public string Desc { get; set; }
        public decimal Price { get; set; }

        public event EventHandler QuantityChanged;
        public event EventHandler Removed;

        public CartItemControl()
        {
            InitializeComponent();

            this.Load += (s, e) => SetRoundedCorners(20); // Adjust radius as you like
            this.Resize += (s, e) => SetRoundedCorners(20);

        }

        private void SetRoundedCorners(int radius)
        {
            var path = new GraphicsPath();
            path.StartFigure();

            path.AddArc(new Rectangle(0, 0, radius, radius), 180, 90);
            path.AddLine(radius, 0, this.Width - radius, 0);
            path.AddArc(new Rectangle(this.Width - radius, 0, radius, radius), 270, 90);
            path.AddLine(this.Width, radius, this.Width, this.Height - radius);
            path.AddArc(new Rectangle(this.Width - radius, this.Height - radius, radius, radius), 0, 90);
            path.AddLine(this.Width - radius, this.Height, radius, this.Height);
            path.AddArc(new Rectangle(0, this.Height - radius, radius, radius), 90, 90);

            path.CloseFigure();
            this.Region = new Region(path);
        }


        // Constructor to set values
        public CartItemControl(string desc, decimal price, System.Drawing.Image img) : this()
        {
            Desc = desc;
            Price = price;

            lblName.Text = Desc;
            lblPrice.Text = "₱ " + Price.ToString("N2");
            pic.Image = img;

            txtQuantity.Text = "1";
        }

        public int Quantity
        {
            get
            {
                if (int.TryParse(txtQuantity.Text, out int qty))
                    return qty;
                return 1;
            }
            set
            {
                txtQuantity.Text = value.ToString();
            }
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            Quantity++;
            QuantityChanged?.Invoke(this, EventArgs.Empty);
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            Quantity--;
            if (Quantity <= 0)
                Removed?.Invoke(this, EventArgs.Empty);
            else
                QuantityChanged?.Invoke(this, EventArgs.Empty);
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            Removed?.Invoke(this, EventArgs.Empty);
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
                txtQuantity.Text = "1";

            QuantityChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}

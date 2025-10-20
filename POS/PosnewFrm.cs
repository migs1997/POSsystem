using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Menu;

namespace POS
{
    public partial class posnewFrm : Form
    {
        private string connString = "server=localhost;port=3306;user id=root;password=;database=dbpos;";
        private List<CartItem> cartItems = new List<CartItem>();
        private decimal cartTotal = 0;


        private string cashierName;
        private string cashierRole;

        private Panel flpBottomSpacer;
        private int bottomSpacerHeight = 30; // change this to whatever space you want


        // default constructor
        public posnewFrm()
        {
            InitializeComponent();

            // in your form constructor after InitializeComponent()
            this.Resize += (s, e) => { if (flpBottomSpacer != null) EnsureFlowBottomSpacer(); };
            flpProducts.SizeChanged += (s, e) => { if (flpBottomSpacer != null) EnsureFlowBottomSpacer(); };

        }

        // constructor with login info
        public posnewFrm(string username, string role)
        {
            InitializeComponent();
            txtSearch.TextChanged += TxtSearch_TextChanged;

            cashierName = username;
            cashierRole = role;

            // update label when form loads
            if (!string.IsNullOrEmpty(cashierName) && !string.IsNullOrEmpty(cashierRole))
                lblCashier.Text = cashierRole + ": " + cashierName;
            else
                lblCashier.Text = "Cashier/Admin: ---";
        }




        public class CartItem
        {
            public string Desc { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }
            public Panel Panel { get; set; }
            public Label QtyLabel { get; set; }
            public PictureBox Pic { get; set; }
        }





        private void EnsureFlowBottomSpacer()
        {
            if (flpBottomSpacer == null)
            {
                flpBottomSpacer = new Panel
                {
                    BackColor = Color.Transparent,
                    Enabled = false,
                    Margin = new Padding(0),
                    Height = bottomSpacerHeight
                };
                flpProducts.Controls.Add(flpBottomSpacer);
            }

            // Make it fill the width and push content down
            flpBottomSpacer.Width = flpProducts.ClientSize.Width;
            flpProducts.SetFlowBreak(flpBottomSpacer, true); // ✅ correct way
        }



        private void posnewFrm_Load(object sender, EventArgs e)
        {
            LoadProducts();
            lblTotal.Text = "Total: ₱0.00";
            // Show the cashier’s name from Session
            lblCashier.Text = cashierRole + ": " + cashierName;



            
        }

        private void LoadProducts(string filter = "")
        {
            flpProducts.Controls.Clear();
            flpProducts.FlowDirection = FlowDirection.LeftToRight;
            flpProducts.WrapContents = true;
            flpProducts.AutoScroll = true;
            flpProducts.Padding = new Padding(10);
            




            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                string query = "SELECT prod_id, prod_desc, prod_unit_price, product_image, prod_code FROM tbl_products";

                if (!string.IsNullOrWhiteSpace(filter))
                    query += " WHERE prod_desc LIKE @filter OR prod_code LIKE @filter";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    if (!string.IsNullOrWhiteSpace(filter))
                        cmd.Parameters.AddWithValue("@filter", "%" + filter + "%");

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string desc = reader["prod_desc"].ToString();
                            decimal price = reader.GetDecimal("prod_unit_price");

                            Image img = null;
                            if (!reader.IsDBNull(reader.GetOrdinal("product_image")))
                            {
                                byte[] bytes = (byte[])reader["product_image"];
                                using (MemoryStream ms = new MemoryStream(bytes))
                                    img = Image.FromStream(ms);
                            }

                            var card = new ProductCard(desc, price, img);
                            card.Margin = new Padding(3); // spacing between cards
                            card.AddToCartClicked += (s, e) => AddToCart(desc, price, img);

                            flpProducts.Controls.Add(card);

                            
                        }
                    }
                }
            }
            // after adding all cards
            EnsureFlowBottomSpacer();
        }


        private void AddToCart(string desc, decimal price, Image img)
        {
            var existing = flpCart.Controls
                .OfType<CartItemControl>()
                .FirstOrDefault(c => c.Desc == desc);

            if (existing != null)
            {
                existing.Quantity++; // Do NOT call QuantityChanged here
            }
            else
            {
                var item = new CartItemControl(desc, price, img);
                item.QuantityChanged += CartItem_QuantityChanged;
                item.Removed += CartItem_Removed;

                flpCart.Controls.Add(item);
            }

            UpdateCartTotal();
        }

        private void CartItem_QuantityChanged(object sender, EventArgs e)
        {
            UpdateCartTotal();
        }

        private void CartItem_Removed(object sender, EventArgs e)
        {
            var item = sender as CartItemControl;
            flpCart.Controls.Remove(item);
            UpdateCartTotal();
        }

        private void UpdateCartTotal()
        {
            cartTotal = flpCart.Controls.OfType<CartItemControl>().Sum(c => c.Price * c.Quantity);
            lblTotal.Text = "Total: ₱" + cartTotal.ToString("N2");
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadProducts(txtSearch.Text.Trim());
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            flpCart.Controls.Clear();
            cartTotal = 0;
            lblTotal.Text = "Total: ₱0.00";
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            if (flpCart.Controls.Count == 0)
            {
                MessageBox.Show("Cart is empty!", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string currentCashier = cashierName;
            var itemsToPay = flpCart.Controls.OfType<CartItemControl>().ToList();

            // Step 1️⃣: Check stock availability BEFORE payment
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();

                foreach (var item in itemsToPay)
                {
                    string checkQuery = "SELECT prod_qty FROM tbl_products WHERE prod_desc = @desc";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@desc", item.Desc);

                        object result = checkCmd.ExecuteScalar();
                        if (result == null)
                        {
                            MessageBox.Show($"Product '{item.Desc}' not found in database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        int stock = Convert.ToInt32(result);

                        if (stock <= 0)
                        {
                            MessageBox.Show($"Product '{item.Desc}' is out of stock.", "Out of Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        if (stock < item.Quantity)
                        {
                            MessageBox.Show($"Not enough stock for '{item.Desc}'. Available: {stock}, Needed: {item.Quantity}.",
                                            "Insufficient Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }
            }

            // Step 2️⃣: Proceed with payment form if all items are in stock
            using (PaymentForm paymentForm = new PaymentForm(cartTotal, itemsToPay, currentCashier))
            {
                var result = paymentForm.ShowDialog();

                if (result == DialogResult.OK)
                {
                    try
                    {
                        using (MySqlConnection conn = new MySqlConnection(connString))
                        {
                            conn.Open();

                            foreach (var item in itemsToPay)
                            {
                                string updateQuery = @"
                            UPDATE tbl_products 
                            SET prod_qty = prod_qty - @qty 
                            WHERE prod_desc = @desc";

                                using (MySqlCommand cmd = new MySqlCommand(updateQuery, conn))
                                {
                                    cmd.Parameters.AddWithValue("@qty", item.Quantity);
                                    cmd.Parameters.AddWithValue("@desc", item.Desc);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }

                        // Refresh product list after stock deduction
                        LoadProducts();

                        // Clear the cart
                        flpCart.Controls.Clear();
                        cartTotal = 0;
                        lblTotal.Text = "Total: ₱0.00";

                        
                    }
                    catch (Exception ex)
                    {
                        
                    }
                }
            }
        }











    }
}


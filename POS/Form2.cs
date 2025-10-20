using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POS
{
    public partial class ITEMSS : Form
    {
        private DashboardFrm dashboard;   // reference to DashboardFrm

        // constructor that accepts DashboardFrm
        public ITEMSS(DashboardFrm dash)
        {
            InitializeComponent();
            this.dashboard = dash;
        }



        private void btnCategory_Click(object sender, EventArgs e)
        {
            dashboard.LoadForm(new CategoryFrm()); ;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dashboard.LoadForm(new ProductsFrm());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            dashboard.LoadForm(new StockFrm());
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.Purchase
{
    public partial class Product_Price : Form
    {
        public Product_Price()
        {
            InitializeComponent();
        }

        public int prodid = 0;
        private void Product_Price_Load(object sender, EventArgs e)
        {
            dbfunction.DGVStyle(dataGridView1, "2", "");
            DataTable dt = dbfunction.getTable("pr_fetch_product_price '" + prodid.ToString() + "'");
            dataGridView1.DataSource = dt;
        }
    }
}

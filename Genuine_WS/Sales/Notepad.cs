using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.Sales
{
    public partial class Notepad : Form
    {
        public Notepad()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public string product = "";
        public string remarks = "";
        public string id = "";
        public string type = "";
        private void Notepad_Load(object sender, EventArgs e)
        {
            try
            {
                sal_product.Text = product.ToString();
                sal_remarks.Text = remarks.ToString();
            }
            catch { }
        }

        private void btn_submit_Click(object sender, EventArgs e)
        {
            try
            {
                if (type == "quotation")
                {
                    dbfunction.getTable("update sales_quotation set sal_remarks='" + sal_remarks.Text + "' where sal_recid='" + id.ToString() + "'");
                }
                else
                {
                    dbfunction.getTable("update sales set sal_remarks='" + sal_remarks.Text + "' where sal_recid='" + id.ToString() + "'");
                }
                this.Close();
            }
            catch { }
        }
    }
}

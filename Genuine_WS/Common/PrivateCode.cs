using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
//using dbfunction;

namespace Genuine_WS.Sales
{
    public partial class PrivateCode : Form
    {

        
        public PrivateCode()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            fetch_code();
        }
        public void fetch_code()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from user_mst where useriid='" + dbfunction.userid + "' and AC_Password='" + password.Text + "'");
                if (dt.Rows.Count > 0)
                {
                    //DataTable dt1 = dbFunction.getTable("pr_delete_feescollection " + dbFunction.feetype.ToString() + "," + dbFunction.receipt.ToString() + ",'" + dbFunction.remark.ToString() + "','" + dbfunction.dbFunction.user + "'");
                    if (dbfunction.DC_sales == "Yes")
                    {
                        dbfunction.DC_sales = "No";
                    }
                    else
                    {
                        dbfunction.DC_sales = "Yes";
                    }
                    this.Close();
                }
                else
                    button1.Text = "Retry";
            }
            catch { }
        }

        private void password_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void PrivateCode_Load(object sender, EventArgs e)
        {

        }

        private void password_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                fetch_code();
            }
        }
    }
}

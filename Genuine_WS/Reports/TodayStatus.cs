using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.Reports
{
    public partial class TodayStatus : Form
    {
        public TodayStatus()
        {
            InitializeComponent();
        }

        private void TodayStatus_Load(object sender, EventArgs e)
        {
            dbfunction.DGVStyle(Sales_grid, "", "");
            dbfunction.DGVStyle(payment_grid, "", "");
            dbfunction.DGVStyle(trans_grid, "", "");
            dbfunction.DGVStyle(profit_grid, "", "");
            fetch_Branch();
            load = true;
            load_grid();
        }
        public bool load;

        public void fetch_Branch()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_branch '" + dbfunction.user_rights + "','" + dbfunction.Branch + "'");
                cmb_Branch.DataSource = dbfunction.dt_branch;
                cmb_Branch.DisplayMember = "Branch_Code";
                cmb_Branch.ValueMember = "Branch_id";
                cmb_Branch.SelectedIndex = 0;
            }
            catch { }
        }

        private void button27_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            load_grid();
        }

        public void load_grid()
        {
            if (load == true)
            {
                grid1();
                grid2();
            }
        }

        public void grid1()
        {
            try
            {
                string query = "";
                string condt = "";
                if (cmb_Branch.Text != "ALL")
                {
                    condt = " and sal_branch='" + cmb_Branch.SelectedValue.ToString() + "'";
                }
                condt += " group by sal_billno,sal_netamt,sal_uniqID,sal_accid order by sal_accid,sal_uniqid,sal_billno asc";
                query = "select sal_billno as BillNo,Sal_Netamt as Total from Sales where convert(varchar,sal_date,112)='" + inc_date.Value.ToString("yyyyMMdd") + "'" + condt;
                decimal tot = 0m;
                DataTable dt = dbfunction.getTable(query);
                Sales_grid.DataSource = dt;
            }
            catch { }
        }

        public void grid2()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_Margin_report '" + inc_date.Value.ToString("yyyyMMdd") + "','" + inc_date.Value.ToString("yyyyMMdd") 
                    + "','B','"+cmb_Branch.Text+"','',''");
                profit_grid.DataSource = dt;
            }
            catch { }
        }

        private void cmb_Branch_SelectedIndexChanged(object sender, EventArgs e)
        {
            load_grid();
        }
    }
}

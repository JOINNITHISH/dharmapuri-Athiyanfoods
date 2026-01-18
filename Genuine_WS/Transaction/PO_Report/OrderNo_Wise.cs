using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.Transaction.PO_Report
{
    public partial class OrderNo_Wise : Form
    {
        public OrderNo_Wise()
        {
            InitializeComponent();
        }

        private void UniqueRep_Load(object sender, EventArgs e)
        {
            dbfunction.DGVStyle(Reports_Grid, "", "");
            try
            {
                branch_rpt.DataSource = dbfunction.dt_subbranch;
                branch_rpt.DisplayMember = "Branch_Code";
                branch_rpt.ValueMember = "Branch_id";
                branch_rpt.SelectedIndex = 0;
            }
            catch { }
            load = true;
            fetch_report();
        }
        public bool load;

        private void button5_Click(object sender, EventArgs e)
        {
            fetch_report();
        }

        public void fetch_report()
        {
            try
            {
                try
                {
                    string condi = "";

                    if (!branch_rpt.Text.ToLower().Equals("all"))
                    {
                        condi += " and so_company='" + branch_rpt.SelectedValue.ToString() + "'";
                    }

                    //if (!cmb_user_rpt.Text.ToLower().Equals("all"))
                    //{
                    //    condi += " and so_salesid='" + cmb_user_rpt.SelectedValue.ToString() + "'";
                    //}

                     condi += " group by so_salesperson,so_uniqno,so_orderno,dbo.Date_(so_date),so_cus_name,dbo.Date_(so_vdate),so_status ";
                    condi += " Order by so_uniqno asc ";
                    string Query = " select so_uniqno as UniqeNo,so_orderno as OrderNo,dbo.Date_(so_date) as [Date],so_cus_name as Party,sum(so_qty) as Qty,isnull(sum(so_purqty),0) as [Pur.Qty],sum(so_net_amt) as NetAmt,so_salesperson as [User],Case when sum(so_qty)<=isnull(sum(so_purqty),0) then 'Moved' else 'Pending' end as Status,dbo.Date_(so_vdate) as SalesDate from Purchase_Order where convert(varchar(15),so_date,112)>= '" + Fromdate.Value.ToString("yyyyMMdd") + "' and convert(varchar(15),so_date,112)<='" + Todate.Value.ToString("yyyyMMdd") + "' and so_status!='D' " + condi;
                    DataTable dt = dbfunction.getTable(Query);
                    Reports_Grid.DataSource = dt;
                    Reports_Grid.RowHeadersVisible = false;
                    Reports_Grid.Columns["Party"].Width = 200;
                    Reports_Grid.Columns["User"].Width = 150;
                }
                catch { }
                calc_report();
            }
            catch { }
        }

        public void calc_report()
        {
            try
            {
                decimal tot = 0m;
                decimal tot_qty = 0m;

                for (int i = 0; i < Reports_Grid.Rows.Count; i++)
                {
                    tot_qty += decimal.Parse(Reports_Grid.Rows[i].Cells["Qty"].Value.ToString());
                    tot += decimal.Parse(Reports_Grid.Rows[i].Cells["NetAmt"].Value.ToString());
                }
                tot_count.Text = Reports_Grid.Rows.Count.ToString();
                txt_qty.Text = tot_qty.ToString("0.00");
                txt_NetAmt.Text = tot.ToString("0.00");
            }
            catch { }
        }

        private void branch_rpt_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_report();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            dbfunction.ExportExcel(Reports_Grid, "OrderNoWise");
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            fetch_report();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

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
    public partial class Status_Report : Form
    {
        public Status_Report()
        {
            InitializeComponent();
        }

        private void UniqueRep_Load(object sender, EventArgs e)
        {
            cmb_status.Text = "All";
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
                    if (cmb_status.Text != "All")
                    {
                        condi += " and (Case when (so_qty)<=isnull((so_purqty),0) then 'Completed' when isnull((so_purqty),0)=0 then 'Active' else 'Pending' end)='" + cmb_status.Text + "'";
                    }//if (!cmb_user_rpt.Text.ToLower().Equals("all"))
                    //{
                    //    condi += " and so_salesid='" + cmb_user_rpt.SelectedValue.ToString() + "'";
                    //}

                    condi += ") as x ";
                    //condi += " Order by UniqueNo asc ";
                    string Query = "select (case when SNo=1 then UniqueNo else '' end) as UniqueNo,(case when SNo=1 then OrderNo else '' end) as OrderNo,(case when SNo=1 then Date else '' end) as Date,(case when SNo=1 then convert(varchar,DiffDays) else '' end) as DiffDays,(case when SNo=1 then Party else '' end) as Party,Product,Qty as [Ordered Qty],[Pur.Qty] as [Qty InWard],(Qty-[Pur.Qty]) as [Qty Pending],NetAmt,[User],Status from (";
                    Query += " select ROW_NUMBER() over(partition by so_uniqno order by SO_Prod_name asc) as SNo,so_uniqno as UniqueNo,so_orderno as OrderNo,dbo.Date_(so_date) as [Date],(datediff(day,so_date,getdate())) as DiffDays,so_cus_name as Party,SO_Prod_name as Product,(so_qty) as Qty,isnull((so_purqty),0) as [Pur.Qty],(so_net_amt) as NetAmt," +
                            "so_salesperson as [User],Case when (so_qty)<=isnull((so_purqty),0) then 'Completed' when isnull((so_purqty),0)=0 then 'Active' else 'Pending' end as Status from Purchase_Order where so_status!='D' " + condi;
                    DataTable dt = dbfunction.getTable(Query);
                    Reports_Grid.DataSource = dt;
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
                decimal qty_INWARD = 0m;

                for (int i = 0; i < Reports_Grid.Rows.Count; i++)
                {
                    tot_qty += decimal.Parse(Reports_Grid.Rows[i].Cells["Qty Pending"].Value.ToString());
                    tot += decimal.Parse(Reports_Grid.Rows[i].Cells["Ordered Qty"].Value.ToString());
                    qty_INWARD += decimal.Parse(Reports_Grid.Rows[i].Cells["Qty InWard"].Value.ToString());
                }
                tot_count.Text = tot.ToString("0.00");
                txt_qty.Text = qty_INWARD.ToString("0.00");
                txt_NetAmt.Text = tot_qty.ToString("0.00");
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

        private void cmb_status_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                fetch_report();
                //string query = "";
                //if (cmb_status.Text != "All")
                //{
                //    query = "Status like '" + cmb_status.Text + "'";
                //}
                //(Reports_Grid.DataSource as DataTable).DefaultView.RowFilter = query;
                //calc_report();
            }
            catch { }
        }
    }
}

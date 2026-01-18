using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.Payment.Payment_Report
{
    public partial class Collection_Report : Form
    {
        public Collection_Report()
        {
            InitializeComponent();
        }

        private void UniqueRep_Load(object sender, EventArgs e)
        {
            cmb_paymode.Text = "PAYMENT IN";
            dbfunction.DGVStyle(Reports_Grid, "", "");
            dbfunction.DGVStyle(dataGridView1, "", "");
            try
            {
                branch_rpt.DataSource = dbfunction.dt_branch;
                branch_rpt.DisplayMember = "Branch_Code";
                branch_rpt.ValueMember = "Branch_id";
                branch_rpt.SelectedIndex = 0;
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.dt_Ref.Select("Group='Party Type'").CopyToDataTable();//.getTable("select * from state_master");
                cmb_type.DataSource = dt;
                cmb_type.DisplayMember = "Name";
                cmb_type.ValueMember = "Code";
                cmb_type.SelectedIndex = 0;
            }
            catch { }
            load = true;
            fetch_report();
            getbackcolor();
        }
        private void getbackcolor()
        {
            try
            {
                this.BackColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["BG_Color"].ToString());
            }
            catch { }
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
                if (load)
                {
                    string paym_mode = "cb_amountin";
                    if (cmb_paymode.Text == "PAYMENT OUT")
                    {
                        paym_mode = "cb_amountout";
                    }
                    string query = "";
                    string query_tot = "";
                    query = "DECLARE @cols AS NVARCHAR(MAX),@query  AS NVARCHAR(MAX) ";
                    query += "select @cols = STUFF((SELECT  ',' +  QUOTENAME(RGV_vDesciption) from ReferenceGroup_Value where RGV_iRG_ID=6 and RGV_vDesciption!='CREDIT' FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)') ,1,1,'')";

                    query_tot = query;

                    query += "set @query = 'SELECT cus_name as Customer,Date,' + @cols + ' from (select cb_ptype,cus_name,convert(varchar,cb_Date,104) as Date,isnull((" + paym_mode.ToString() + "),0) as Qty from balance left outer join customer_master on cus_id=cb_cusid " +
                        "where convert(varchar,cb_date,112) between ''" + Fromdate.Value.ToString("yyyyMMdd") + "'' and ''" + Todate.Value.ToString("yyyyMMdd") + "'' and (cb_branch = ''" + branch_rpt.SelectedValue.ToString()
                        + "'')  and (cus_pstatus = ''" + cmb_type.SelectedValue.ToString() + "'') and " + paym_mode.ToString() + ">0) x pivot (sum(Qty)for cb_ptype in (' + @cols + ')) p'";
                    query += " execute(@query);  ";
                    DataTable dt = dbfunction.getTable(query);
                    Reports_Grid.DataSource = dt;

                    query_tot += "set @query = 'SELECT ''Total Amount'' as Customer,Date,' + @cols + ' from (select cb_ptype,null as cus_name,null as Date,isnull(sum(" + paym_mode.ToString() + "),0) as Qty from balance left outer join customer_master on cus_id=cb_cusid " +
                        "where convert(varchar,cb_date,112) between ''" + Fromdate.Value.ToString("yyyyMMdd") + "'' and ''" + Todate.Value.ToString("yyyyMMdd") + "'' and (cb_branch = ''" + branch_rpt.SelectedValue.ToString()
                        + "'')  and (cus_pstatus = ''" + cmb_type.SelectedValue.ToString() + "'') and " + paym_mode.ToString() + ">0 group by cb_ptype) x pivot (sum(Qty) for cb_ptype in (' + @cols + ')) p'";
                    query_tot += " execute(@query);  ";
                    dt = dbfunction.getTable(query_tot);
                    dataGridView1.DataSource = dt;
                    //try
                    //{
                    //    //DataTable dt = dbfunction.getTable("pr_fetch_collection_report '" + Fromdate.Value.ToString("yyyyMMdd") + "','" + Todate.Value.ToString("yyyyMMdd")
                    //    //    + "','" + branch_rpt.SelectedValue.ToString() + "','" + cmb_type.SelectedValue.ToString() + "','" + cmb_paymode.Text + "'");
                    //    Reports_Grid.DataSource = dt;
                    //    //Reports_Grid.Columns["Customer Name"].Width = 200;
                    //    //Reports_Grid.Columns["User"].Width = 150;
                    //}
                    //catch { }
                    //try
                    //{
                    //    DataTable dt = dbfunction.getTable("pr_fetch_collection_report_total '" + Fromdate.Value.ToString("yyyyMMdd") + "','" + Todate.Value.ToString("yyyyMMdd")
                    //        + "','" + branch_rpt.SelectedValue.ToString() + "','"+cmb_type.SelectedValue.ToString()+"','" + cmb_paymode.Text + "'");
                    //    dataGridView1.DataSource = dt;
                    //}
                    //catch { }
                    //calc_report();
                }
            }
            catch { }
        }

        public void calc_report()
        {
            //try
            //{
            //    decimal tot_in = 0m;
            //    decimal tot_out = 0m;
            //    decimal tot_bal = 0m;
            //    decimal tot_adv = 0m;

            //    for (int i = 0; i < Reports_Grid.Rows.Count; i++)
            //    {
            //        tot_in += decimal.Parse(Reports_Grid.Rows[i].Cells["Amount IN"].Value.ToString());
            //        tot_out += decimal.Parse(Reports_Grid.Rows[i].Cells["Amount OUT"].Value.ToString());
            //        tot_bal += decimal.Parse(Reports_Grid.Rows[i].Cells["Balance"].Value.ToString());
            //        tot_adv += decimal.Parse(Reports_Grid.Rows[i].Cells["Advance"].Value.ToString());
            //    }
            //    tot_AmountIN.Text = tot_in.ToString("0.00");
            //    txt_AmountOUT.Text = tot_out.ToString("0.00");
            //    txt_Balance.Text = tot_bal.ToString("0.00");
            //    txt_Advance.Text = tot_adv.ToString("0.00");
            //}
            //catch { }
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
            dbfunction.ExportExcel(Reports_Grid, "General Ledger");
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            fetch_report();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    string query = "";
            //    if (txt_Search.Text != "")
            //    {
            //        query = "[Customer Name} like '" + txt_Search.Text + "%'";
            //    }
            //    (Reports_Grid.DataSource as DataTable).DefaultView.RowFilter = query.ToString();
            //    calc_report();
            //}
            //catch { }
        }

        private void cmb_type_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_report();
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void cmb_paymode_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_report();
        }
    }
}

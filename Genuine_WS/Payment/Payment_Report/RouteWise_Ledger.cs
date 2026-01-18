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
    public partial class RouteWise_Ledger : Form
    {
        public RouteWise_Ledger()
        {
            InitializeComponent();
        }

        private void UniqueRep_Load(object sender, EventArgs e)
        {
            dbfunction.DGVStyle(Reports_Grid, "", "");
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
                cmb_type.SelectedIndex = -1;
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
                    try
                    {
                        string condi = "";

                        if (!branch_rpt.Text.ToLower().Equals("all"))
                        {
                            condi += " and cb_branch='" + branch_rpt.SelectedValue.ToString() + "'";
                        }
                        condi += " and Cus_PStatus= '" + cmb_type.SelectedValue.ToString() + "' and cb_rcdstatus='B' ";

                        //if (!cmb_user_rpt.Text.ToLower().Equals("all"))
                        //{
                        //    condi += " and so_salesid='" + cmb_user_rpt.SelectedValue.ToString() + "'";
                        //}

                        condi += " group by cus_name,Cus_City,Cus_ContactNo,Cus_Route ";
                        condi += " order by Cus_Route,cus_name,Cus_City,Cus_ContactNo asc ";
                        string Query = " select row_number() over(order by cus_name asc) as [S.No],cus_name as [Customer Name],Cus_City as City,Cus_Route as Route,Cus_ContactNo as ContactNo," +
                            "isnull(sum((case when convert(varchar,cb_date,112)<'" + Fromdate.Value.ToString("yyyyMMdd") + "' then cb_amountin-cb_amountout else 0 end)),0) as Opening," +
                            "isnull(sum((case when convert(varchar,cb_date,112) between '" + Fromdate.Value.ToString("yyyyMMdd") + "' and '" + Todate.Value.ToString("yyyyMMdd") + "' then cb_amountin else 0 end)),0) as [Amount IN]," +
                            "isnull(sum((case when convert(varchar,cb_date,112) between '" + Fromdate.Value.ToString("yyyyMMdd") + "' and '" + Todate.Value.ToString("yyyyMMdd") + "' then cb_amountout else 0 end)),0) as [Amount OUT]," +
                            "isnull(sum((case when convert(varchar,cb_date,112) between '" + Fromdate.Value.ToString("yyyyMMdd") + "' and '" + Todate.Value.ToString("yyyyMMdd") + "' then cb_disc else 0 end)),0) as [Disc]," +
                            "(case when isnull(sum(cb_amountin-cb_amountout-cb_disc),0)>0 then isnull(sum(cb_amountin-cb_amountout-cb_disc),0) else 0 end) as Balance,(case when isnull(sum(cb_amountin-cb_amountout-cb_disc),0)>0 then 0 else isnull(sum(cb_amountin-cb_amountout-cb_disc),0) end) as Advance " +
                            "from Balance left outer join Customer_Master on Cus_ID=CB_Cusid where convert(varchar(15),cb_date,112)<='" + Todate.Value.ToString("yyyyMMdd") + "' " + condi;
                        DataTable dt = dbfunction.getTable(Query);
                        Reports_Grid.DataSource = dt;
                        Reports_Grid.RowHeadersVisible = false;
                        //Reports_Grid.Columns["Customer Name"].Width = 200;
                        //Reports_Grid.Columns["User"].Width = 150;
                    }
                    catch { }
                    calc_report();
                }
            }
            catch { }
        }

        public void calc_report()
        {
            try
            {
                decimal tot_in = 0m;
                decimal tot_out = 0m;
                decimal tot_bal = 0m;
                decimal tot_adv = 0m;

                for (int i = 0; i < Reports_Grid.Rows.Count; i++)
                {
                    tot_in += decimal.Parse(Reports_Grid.Rows[i].Cells["Amount IN"].Value.ToString());
                    tot_out += decimal.Parse(Reports_Grid.Rows[i].Cells["Amount OUT"].Value.ToString());
                    tot_bal += decimal.Parse(Reports_Grid.Rows[i].Cells["Balance"].Value.ToString());
                    tot_adv += decimal.Parse(Reports_Grid.Rows[i].Cells["Advance"].Value.ToString());
                }
                tot_AmountIN.Text = tot_in.ToString("0.00");
                txt_AmountOUT.Text = tot_out.ToString("0.00");
                txt_Balance.Text = tot_bal.ToString("0.00");
                txt_Advance.Text = tot_adv.ToString("0.00");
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
            try
            {
                DataTable dt = dbfunction.SelectDistinct(dbfunction.dt_fetchparty.Select("Cus_PStatus='" + cmb_type.SelectedValue.ToString() + "'").CopyToDataTable(), "Cus_Route");
                cmb_name.DataSource = dt;// dbfunction.dt_fetchparty.Select("Cus_PStatus='" + cmb_type.SelectedValue.ToString() + "'").CopyToDataTable();
                cmb_name.DisplayMember = "Cus_Route";
                cmb_name.ValueMember = "Cus_Route";
                cmb_name.SelectedIndex = 0;
            }
            catch { }
            fetch_report();
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void cmb_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string query = "";
                if (cmb_name.Text != "")
                {
                    query = "Route like '" + cmb_name.Text + "'";
                }
                (Reports_Grid.DataSource as DataTable).DefaultView.RowFilter = query.ToString();
                calc_report();
            }
            catch { }
            //fetch_report();
        }


    }
}

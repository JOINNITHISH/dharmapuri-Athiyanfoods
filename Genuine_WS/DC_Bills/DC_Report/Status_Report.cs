using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.DC_Bills.DC_Report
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
            dbfunction.DGVStyle(dataGridView2, "", "");
            try
            {
                dc_branchfm.DataSource = dbfunction.dt_subbranch.Select("Branch_Status='A'").CopyToDataTable(); ;
                dc_branchfm.DisplayMember = "Branch_Code";
                dc_branchfm.ValueMember = "Branch_id";
                dc_branchfm.SelectedIndex = 0;
            }
            catch { }
            try
            {
                dc_branchto.DataSource = dbfunction.dt_allbranch.Select("Branch_Status='A'").CopyToDataTable(); ;
                dc_branchto.DisplayMember = "Branch_Code";
                dc_branchto.ValueMember = "Branch_id";
                dc_branchto.SelectedIndex = 0;
            }
            catch { }
            try
            {
                dc_storefm.DataSource = dbfunction.dt_godown.Select("Status='A'").CopyToDataTable();
                dc_storefm.DisplayMember = "Name";
                dc_storefm.ValueMember = "ID";
                dc_storefm.SelectedIndex = 0;
            }
            catch { }
            try
            {
                dc_storeto.DataSource = dbfunction.dt_godown.Select("Status='A'").CopyToDataTable();
                dc_storeto.DisplayMember = "Name";
                dc_storeto.ValueMember = "ID";
                dc_storeto.SelectedIndex = 0;
            }
            catch { }
            load = true;
            FETCH_REPORT();
        }
        public bool load;

        private void button5_Click(object sender, EventArgs e)
        {
            FETCH_REPORT();
        }

        public void FETCH_REPORT()
        {
            if (load == true)
            {
                try
                {
                    DataTable dt = dbfunction.getTable("select branch_code as [Branch From],dc_storefm as [Store From],dc_tbranch as [Branch To],dc_storeto as [To Store],dc_uniqueno as [Bill No],convert(varchar,dc_date,104) as Date," +
                        "dc_product as Product,dc_qty as [Qty Transferred],dc_recqty as [Received Qty],dc_qty-dc_recqty as [Pending Qty]," +
                        "(CASE when dc_qty-dc_recqty>0 then 'Pending' when dc_recqty=0 then 'Active' else 'Completed' end) as Status from delivery_challan left outer join Branch_Master on branch_id=dc_branchfm " +
                        " where dc_branchfm='" + dc_branchfm.SelectedValue.ToString() + "' and dc_branchto='" + dc_branchto.SelectedValue.ToString()
                        + "' and dc_fstoreid='" + dc_storefm.SelectedValue.ToString() + "' and dc_tstoreid='" + dc_storeto.SelectedValue.ToString()
                        + "' order by convert(varchar,dc_date,112),dc_uniqueno asc");
                    dataGridView2.DataSource = dt;
                    calc_rep();
                }
                catch { }
            }
        }

        public void calc_rep()
        {
            try
            {
                decimal tot = 0m;
                decimal tot_qty = 0m;
                decimal tF_qty = 0m;
                for (int i = 0; i < dataGridView2.Rows.Count; i++)
                {
                    tot += decimal.Parse(dataGridView2.Rows[i].Cells["Pending Qty"].Value.ToString());
                    tot_qty += decimal.Parse(dataGridView2.Rows[i].Cells["Received Qty"].Value.ToString());
                    tF_qty += decimal.Parse(dataGridView2.Rows[i].Cells["Qty Transferred"].Value.ToString());
                }
                gitTextBox1.Text = tot.ToString("0.00");
                gitTextBox2.Text = tF_qty.ToString("0.00");
                gitTextBox3.Text = tot_qty.ToString("0.00");
            }
            catch { }
        }

        private void branch_rpt_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (load == true)
            
        }
        public void search()
        {
            try
            {
                string query = "";
                
            }
            catch { }
        }

        private void txt_Search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string query = "";
                if (txt_Search.Text != "")
                {
                    query = "Product like '" + txt_Search.Text + "%'";
                }
                (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = query;
                calc_rep();
            }
            catch { }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            dbfunction.ExportExcel(dataGridView2, "Overall Report");
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            FETCH_REPORT();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                FETCH_REPORT();
            }
            catch { }
        }

        private void cmb_status_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string query = "";
                if (cmb_status.Text != "All")
                {
                    query = "Status like '" + cmb_status.Text + "'";
                }
                (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = query;
                calc_rep();
            }
            catch { }
        }

        private void dc_branchfm_SelectedValueChanged(object sender, EventArgs e)
        {
            //{
            //    try
            //    {
            //        int branchid = int.Parse(dc_branchfm.SelectedValue.ToString());
            //        DataTable dt = dbfunction.getTable("select * from Branch_Master where Branch_Status='A' and Branch_Subid='" + dbfunction.Branch
            //            + "' and branch_id!='" + branchid.ToString() + "'");
            //        if (dt.Rows.Count > 0)
            //        {
            //            dc_branchto.DataSource = dt;
            //            dc_branchto.DisplayMember = "Branch_Code";
            //            dc_branchto.ValueMember = "Branch_id";
            //            dc_branchto.SelectedIndex = 0;
            //        }
            //    }
            //    catch { }//
            //    //FETCH_REPORT();
            //}
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dc_storefm_SelectedValueChanged(object sender, EventArgs e)
        {

            FETCH_REPORT();
        }
    }
}

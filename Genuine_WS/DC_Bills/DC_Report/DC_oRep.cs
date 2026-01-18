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
    public partial class DC_oRep : Form
    {
        public DC_oRep()
        {
            InitializeComponent();
        }

        private void UniqueRep_Load(object sender, EventArgs e)
        {
            dbfunction.DGVStyle(dataGridView2, "", "");
            try
            {
                branch_rpt.DataSource = dbfunction.dt_subbranch;
                branch_rpt.DisplayMember = "Branch_Code";
                branch_rpt.ValueMember = "Branch_id";
                branch_rpt.SelectedIndex = 0;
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
                    DataTable dt = dbfunction.getTable("select (case when SNo=1 then [DC To] else '' end) as [DC To],(case when SNo=1 then UniqueNo else '' end) as UniqueNo,(case when SNo=1 then Date else '' end) as Date,Product,Qty,Total from " +
                        "(select convert(varchar,dc_date,112) as odt,row_number() over(partition by dc_uniqueno order by dc_product asc) as SNo,dc_tbranch as [DC To],dc_uniqueno as UniqueNo,"+
                        "convert(varchar,dc_date,104) as Date,dc_product as Product,dc_qty as Qty,dc_total as Total from delivery_challan where dc_branchfm='" + branch_rpt.SelectedValue.ToString()
                        + "' and convert(varchar,dc_date,112) between '" + dateTimePicker1.Value.ToString("yyyyMMdd") + "' and '" + dateTimePicker2.Value.ToString("yyyyMMdd") + "') as x " +
                        "order by odt asc");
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
                for (int i = 0; i < dataGridView2.Rows.Count; i++)
                {
                    tot += decimal.Parse(dataGridView2.Rows[i].Cells["Total"].Value.ToString());
                    tot_qty += decimal.Parse(dataGridView2.Rows[i].Cells["Qty"].Value.ToString());
                }
                gitTextBox1.Text = tot.ToString("0.00");
                gitTextBox2.Text = tot_qty.ToString("0");
            }
            catch { }
        }

        private void branch_rpt_SelectedIndexChanged(object sender, EventArgs e)
        {
            FETCH_REPORT();
        }

        private void txt_Search_TextChanged(object sender, EventArgs e)
        {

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
    }
}

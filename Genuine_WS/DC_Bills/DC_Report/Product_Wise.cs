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
    public partial class Product_Wise : Form
    {
        public Product_Wise()
        {
            InitializeComponent();
        }

        private void UniqueRep_Load(object sender, EventArgs e)
        {
            dbfunction.DGVStyle(dataGridView2, "", "");
            dbfunction.DGVStyle(dataGridView1, "", "");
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
                    DataTable dt = dbfunction.getTable("select dc_prodid as ID,dc_product as Product,SUM(dc_qty) as Qty,sum(dc_total) as Total from delivery_challan where dc_branchfm='" + branch_rpt.SelectedValue.ToString()
                        + "' and convert(varchar,dc_date,112) between '" + dateTimePicker1.Value.ToString("yyyyMMdd") + "' and '" + dateTimePicker2.Value.ToString("yyyyMMdd")
                        + "' group by dc_product,dc_prodid order by dc_product asc");
                    dataGridView2.DataSource = dt;
                    dataGridView2.Columns["ID"].Visible = false;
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string query = "";
                if (txt_Search.Text != "")
                {
                    query = "Product like '" + txt_Search.Text + "%'";
                }
                (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = query.ToString();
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
            dbfunction.ExportExcel(dataGridView2, "Product-Wise DC");
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            FETCH_REPORT();
        }

        private void dataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string query = "select convert(varchar,dc_date,104) as Date,dc_uniqueno as UniqueNo,dc_storefm as [Store From],dc_storeto as [Store To],dc_qty as Qty from delivery_challan where dc_prodid='"+
                    dataGridView2.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "' and convert(varchar,dc_date,112) between '" + dateTimePicker1.Value.ToString("yyyyMMdd")
                    + "' and '" + dateTimePicker2.Value.ToString("yyyyMMdd") + "' order by convert(varchar,dc_date,112) asc";
                DataTable dt = dbfunction.getTable(query);
                dataGridView1.DataSource = dt;
            }
            catch { }
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }
    }
}

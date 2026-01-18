using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.Other_Transaction.Reports
{
    public partial class DB_2 : Form
    {
        public DB_2()
        {
            InitializeComponent();
            tabControl1.Appearance = TabAppearance.FlatButtons;
            tabControl1.ItemSize = new Size(0, 1);
            tabControl1.SizeMode = TabSizeMode.Fixed;
            dbfunction.DGVStyle(dataGridView1, "", "");
            dbfunction.DGVStyle(dataGridView2, "", "");
            dbfunction.DGVStyle(dataGridView3, "", "");
            dataGridView3.ReadOnly = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string query = "";
            for (int i = 0; i < dataGridView3.Rows.Count; i++)
            {
                try
                {
                    if (int.Parse(dataGridView3.Rows[i].Cells["Select"].Value.ToString()) == 1)
                    {
                        if (query != "")
                        {
                            query += " or ";
                        }
                        query += "Particulars like '" + dataGridView3.Rows[i].Cells["Particulars"].Value.ToString() + "' ";
                    }
                }
                catch { }
            }
            (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = query;
            //fetch_report();
        }

        public bool load_combo;
        public void fetch_report()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_daybook_Details '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "'");
                dataGridView1.DataSource = dt;
                if (load_combo == true)
                {
                    DataTable dcombo = dbfunction.SelectDistinct(dt, "Particulars");
                    dataGridView3.DataSource = dcombo;
                    dataGridView3.Columns[0].Width = 50;
                    load_combo = false;
                    checkBox1.Checked = true;
                    for (int i = 0; i < dataGridView3.Rows.Count; i++)
                    {
                        dataGridView3.Rows[i].Cells["Select"].Value = "1";
                    }
                }
            }
            catch { }
        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }

        private void DB_2_Load(object sender, EventArgs e)
        {
            load_combo = true;
            fetch_report();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string vouchtype = dataGridView1.Rows[e.RowIndex].Cells["Vuch Type"].Value.ToString();
                if (vouchtype.ToString() == "Sales" || vouchtype.ToString() == "Purchase")
                {
                    tabControl1.SelectedIndex = 1;
                    label3.Text = vouchtype + " Bill";
                    label5.Text = "Voucher No : " + dataGridView1.Rows[e.RowIndex].Cells["VoucNo"].Value.ToString();
                    label4.Text = "Party : " + dataGridView1.Rows[e.RowIndex].Cells["Particulars"].Value.ToString();
                    if (vouchtype.ToString() == "Sales")
                    {
                        label6.Text = dataGridView1.Rows[e.RowIndex].Cells["Debit Amount"].Value.ToString();
                        DataTable dt = dbfunction.getTable("Pr_fetch_Sales_details '" + dataGridView1.Rows[e.RowIndex].Cells["UniqueNo"].Value.ToString() + "',''");
                        dataGridView2.DataSource = dt;
                        dataGridView2.Columns["Product Name"].Width = 250;
                        dataGridView2.Columns["ID"].Visible = false;
                        dataGridView2.Columns["Purrate"].Visible = false;
                        dataGridView2.Columns["RateType"].Visible = false;
                        dataGridView2.Columns["Disc"].Visible = false;
                        dataGridView2.Columns["Weight"].Visible = false;
                        dataGridView2.Columns["Cess"].Visible = false;
                        dataGridView2.Columns["Crate"].Visible = false;
                        dataGridView2.Columns["GenNo"].Visible = false;
                        dataGridView2.Columns["sal_prodid"].Visible = false;
                        dataGridView2.Columns["Sal_GoDown"].Visible = false;
                        dataGridView2.Columns["Sal_PCQty"].Visible = false;
                        dataGridView2.Columns["GoDown"].Visible = false;

                        dt = dbfunction.getTable("pr_get_Sales_records '" + dataGridView1.Rows[e.RowIndex].Cells["UniqueNo"].Value.ToString()
                            + "','" + DateTime.Now.ToString("yyyyMMdd") + "'");
                        txt_freight.Text = dt.Rows[0]["Freight"].ToString();
                        txt_disc.Text = dt.Rows[0]["Discper"].ToString();
                        txt_Insurance.Text = "0.00";
                    }
                    else
                    {
                        label6.Text = dataGridView1.Rows[e.RowIndex].Cells["Credit Amount"].Value.ToString();
                        DataTable dt = dbfunction.getTable("select pm_name as Product,pur_qty as Qty,pur_size as UOM,convert(decimal(18,2),pur_rate) as Rate,pur_taxable as Taxable,convert(decimal(18,2),pur_taxable*pur_gst/100) as GST,pur_total as Total from Purchase left outer join Product_Master on PM_id=pur_prodid where pur_uniqueNo= '" + 
                            dataGridView1.Rows[e.RowIndex].Cells["UniqueNo"].Value.ToString() + "'");
                        dataGridView2.DataSource = dt;
                        dataGridView2.Columns["Product"].Width = 250;
                        dt = dbfunction.getTable("select convert(varchar,pur_date,112) as odt,* from purchase_records where Pur_UniqueNo='" +
                            dataGridView1.Rows[e.RowIndex].Cells["UniqueNo"].Value.ToString() + "'");
                        txt_freight.Text = dt.Rows[0]["pur_bfreight"].ToString();
                        txt_disc.Text = dt.Rows[0]["pur_disper"].ToString();
                        txt_Insurance.Text = dt.Rows[0]["pur_binsurance"].ToString();
                    }
                }
            }
            catch { }
        }

        private void FDate_ValueChanged(object sender, EventArgs e)
        {
            load_combo = true;
            fetch_report();
        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < dataGridView3.Rows.Count; i++)
                {
                    if (checkBox1.Checked == true)
                    {
                        dataGridView3.Rows[i].Cells["Select"].Value = "1";
                    }
                    else
                    {
                        dataGridView3.Rows[i].Cells["Select"].Value = "0";
                    }
                }
            }
            catch { }
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            fetch_report();
        }
    }
}

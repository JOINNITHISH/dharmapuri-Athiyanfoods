using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.Sales
{
    public partial class QT2Bill : Form
    {
        public QT2Bill()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public string qt_no = "";
        public string qt_date = "";
        public string qt_branch = "";
        private void QT2Bill_Load(object sender, EventArgs e)
        {
            try
            {
                txt_InvoiceNo.Text = qt_no.ToString();
                inc_date.Value = DateTime.Parse(qt_date);
                try
                {
                    cmb_BillType.DataSource = dbfunction.dt_Ref.Select("Group='Bill Type'").CopyToDataTable();
                    cmb_BillType.DisplayMember = "Name";
                    cmb_BillType.ValueMember = "Code";
                    cmb_BillType.SelectedIndex = 0;
                }
                catch { }
                fetch_rec();
                uniqno();
                fetch_bno();
                checkBox1.Checked = true;

                DataTable dt = dbfunction.dt_subbranch.Select("branch_id='" + qt_branch.ToString() + "'").CopyToDataTable();
                branch_scode = dt.Rows[0]["branch_statecode"].ToString();
                cus_scode = branch_scode;
            }
            catch { }
        }

        string branch_scode = "";
        string cus_scode = "";

        public void fetch_rec()
        {
            try
            {
                dbfunction.DGVStyle(dataGridView1, "2", "");
                DataTable dt = dbfunction.getTable("Pr_fetch_Quotation_details  '" + txt_InvoiceNo.Text + "','" + qt_branch.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "','1'");
                dbfunction.Query_Label = "Pr_fetch_Quotation_details";
                dataGridView1.DataSource = dt;
                dataGridView1.Columns[0].Width = 50;
                dataGridView1.Columns["Product Name"].Width = 200;
                dataGridView1.Columns["ID"].Visible = false;
                dataGridView1.Columns["Purrate"].Visible = false;
                dataGridView1.Columns["RateType"].Visible = false;
                dataGridView1.Columns["Disc"].Visible = false;
                dataGridView1.Columns["Cess"].Visible = false;
                dataGridView1.Columns["Crate"].Visible = false;
                dataGridView1.Columns["GenNo"].Visible = false;
                txt_Amount.Text = dt.Compute("Sum(Net)", "").ToString();//tot.ToString("0.00");
             }
            catch { }
        }

        private void button1_Click(object sender, EventArgs e)
        {
             DialogResult result = MessageBox.Show("Do You Want to Update Quotation to Sales bill Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
             if (result == DialogResult.Yes)
             {
                 try
                 {
                     string query = "";
                     string stk_query = "";
                     DataTable dt = dbfunction.getTable("select isnull(max(Sal_id),0)+1 as salid,isnull(max(Sal_recid),0)+1 as Sal_recid from sales");
                     int sal_id = int.Parse(dt.Rows[0][0].ToString());
                     int Sal_recid = int.Parse(dt.Rows[0][1].ToString());
                     for (int i = 0; i < dataGridView1.Rows.Count; i++)
                     {
                         try
                         {
                             if (int.Parse(dataGridView1.Rows[i].Cells["Select"].Value.ToString()) == 1)
                             {
                                 query += "insert into sales select '" + sal_id.ToString() + "','" + Sal_recid.ToString() + "',Sal_id,'" +
                                     billno_to.Text+"','"+bill_date.Value.ToString("yyyyMMdd")+"',[Sal_prodid],[Sal_cusid],[Sal_Cusname]," +
                                     "[Sal_qty],[Sal_rate],[Sal_barcode],[Sal_Qlty],[Sal_size],[Sal_mrp],[Sal_Gst],[Sal_Branch],[Sal_freight],[Sal_type],[Sal_cess],[Sal_DiscPer]," +
                                     "[Sal_DiscAmt],[Sal_ODiscAmt],[Sal_ODiscPer],[Sal_TDisc],[Sal_Transport],[Sal_bundle],[Sal_Paid],[Sal_PaidDisc],[Sal_RecDt],[Sal_Odt]," +
                                     "[Sal_Vehicle],[Sal_Agent],[Sal_bankid],[Sal_User],[Sal_Purid],[Sal_Purrate],[Sal_AGCom],[Sal_GSTIN],[Sal_DupBillno],[Sal_Paidstatus],[Sal_PaidAmt]" +
                                     ",[Sal_Counter],[Sal_cash],[Sal_Card],[Sal_RetCrate],[Sal_Crate],[Sal_Netamt],[Sal_GoDown],[Sal_Route],[Sal_PDiscper],[Sal_CellNo],[Sal_accid],[Sal_Consignee]," +
                                     "[Sal_Status],'" + txt_UniqNo.Text + "',isnull(Cus_SCode,'" + branch_scode.ToString() + "'),'" + branch_scode.ToString() + "','Incl.Tax',0,1,0,'',1,'','QT-'+'" + txt_InvoiceNo.Text
                                     + "' from quotation left outer join customer_master on cus_id=sal_cusid where sal_recid='" + dataGridView1.Rows[i].Cells["ID"].Value.ToString()
                                     + "' update quotation set sal_status='B',sal_barcode='" + txt_UniqNo.Text + "',sal_genbillno='" + sal_id.ToString() + "' where sal_recid='" +
                                     dataGridView1.Rows[i].Cells["ID"].Value.ToString() + "'";
                                 stk_query += "exec pr_update_sales_stock_table '" + Sal_recid.ToString() + "','S','" + i.ToString() + "' ";
                                 //dbfunction.getTable("pr_update_sales_stock_table '" + dataGridView1.Rows[i].Cells["ID"].Value.ToString() + "','S','" + i.ToString() + "'");
                                 sal_id += 1;
                                 Sal_recid += 1;
                             }
                         }
                         catch { }
                     }
                     dbfunction.getTable(query);
                     dbfunction.getTable(stk_query);
                     MessageBox.Show("Bill Moved Successfully", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                     this.Close();
                 }
                 catch { }
             }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    dataGridView1.Rows[i].Cells["Select"].Value = 1;
                }
            }
            else 
            {
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    dataGridView1.Rows[i].Cells["Select"].Value = 0;
                }
            }
        }

        private void cmb_BillType_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_bno();
        }

        public void fetch_bno()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetchbillno  '" + qt_branch.ToString() + "','" + cmb_BillType.SelectedValue.ToString() + "','" +
                    bill_date.Value.ToString("yyyyMMdd") + "'");
                billno_to.Text = dt.Rows[0][0].ToString();
            }
            catch { }
        }

        public void uniqno()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_uniqueno 'S','" + inc_date.Value.ToString("yyyyMMdd") + "'");
                txt_UniqNo.Text = dt.Rows[0][0].ToString();
            }
            catch { }
        }
    }
}

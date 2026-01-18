using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.Production_Entry
{
    public partial class PE__ : Form
    {
        public PE__()
        {
            InitializeComponent();
            tabControl1.Appearance = TabAppearance.FlatButtons;
            tabControl1.ItemSize = new Size(0, 1);
            tabControl1.SizeMode = TabSizeMode.Fixed;

            dbfunction.DGVStyle(dataGridView2, "", "");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                add_row();
            }
            catch { }
        }

        public void add_row()
        {
            try
            {
                if (pd_qty.Text == "")
                {
                    pd_qty.Focus();
                    MessageBox.Show("Please Enter Valid Quantity", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (pd_freight.Text == "")
                {
                    pd_freight.Text = "0";
                }
                decimal qty = decimal.Parse(pd_qty.Text);
                decimal rate = decimal.Parse(pd_rate.Text);
                decimal gstper=decimal.Parse(pd_gst.Text);
                if (cmb_taxtype.Text == "Inclusive Tax")
                {
                    rate = ((rate * (100 / (100 + gstper))));
                }
                decimal taxable = (rate * qty);
                decimal gstrs = ((taxable*gstper)/100);
                decimal freight = decimal.Parse(pd_freight.Text);
                dataGridView1.Rows.Add();
                dataGridView1["SNo", str].Value = str + 1;
                dataGridView1["pe_rawid", str].Value = pd_product.SelectedValue.ToString();
                dataGridView1["pe_prod", str].Value = pd_product.Text;
                dataGridView1["pe_qty", str].Value = qty.ToString("0.00");
                dataGridView1["pe_rate", str].Value = rate;
                dataGridView1["Total", str].Value = taxable.ToString("0.00");
                dataGridView1["pe_uom", str].Value =  dc_size.Text;
                dataGridView1["pe_gst", str].Value = pd_gst.Text; //gstrs.ToString("0.00");
                dataGridView1["pe_freight", str].Value = freight.ToString("0.00");
                dataGridView1["pe_netamt", str].Value = (taxable+gstrs+freight).ToString("0.00");
                int pcs = 1;
                try
                {
                    pcs = int.Parse(dc_size.SelectedValue.ToString());
                }
                catch { }
                dataGridView1["pe_pcs", str].Value = pcs.ToString();//(taxable + gstrs).ToString("0.00");
                //dataGridView1["dc_barcode", str].Value = serialno.ToString();
                str = str + 1;
                calc();
                clear();
            }
            catch { }
        }
        int str = 0;

        public void clear()
        {
            pd_product.Text = "";
            pd_qty.Text = "";
            pd_rate.Text = "";
            pd_gst.Text = "";
            pd_freight.Text = "";
            freight_perqty.Text = "";
            pd_product.Focus();
        }

        decimal tot_amt = 0m;
        public void calc()
        {
            try
            {
                tot_amt = 0;
                decimal tot_qty = 0m;
                decimal tot_taxable = 0m;
                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                    tot_amt += decimal.Parse(dataGridView1.Rows[i].Cells["pe_netamt"].Value.ToString());
                    tot_qty += decimal.Parse(dataGridView1.Rows[i].Cells["pe_qty"].Value.ToString());
                    tot_taxable += decimal.Parse(dataGridView1.Rows[i].Cells["Total"].Value.ToString());
                }
                gitLabel4.Text = "Taxable Val : " + tot_taxable.ToString("0.00");
                gitLabel5.Text = "Quantity : " + tot_qty.ToString("0.00");
                tot_calc();
            }
            catch { }
        }

        private void PE___Load(object sender, EventArgs e)
        {
            cmb_taxtype.Text = "Inclusive Tax";
            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_Branch_subid '" + dbfunction.Branch + "'");
                cmb_branch_rpt.DataSource = dbfunction.dt_subbranch;
                cmb_branch_rpt.DisplayMember = "Branch_Code";
                cmb_branch_rpt.ValueMember = "Branch_ID";
                cmb_branch_rpt.SelectedIndex = 0;
            }
            catch { }
            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_Branch_subid '" + dbfunction.Branch + "'");
                pe_branch.DataSource = dbfunction.dt_subbranch;
                pe_branch.DisplayMember = "Branch_Code";
                pe_branch.ValueMember = "Branch_ID";
                pe_branch.SelectedIndex = 0;
            }
            catch { }
            try
            {
                cmb_Sup_Rpt.DataSource = dbfunction.dt_godown.Select("Status='A'").CopyToDataTable();
                cmb_Sup_Rpt.DisplayMember = "Name";
                cmb_Sup_Rpt.ValueMember = "ID";
                cmb_Sup_Rpt.SelectedIndex = 0;
            }
            catch { }
            try
            {
                pe_godown.DataSource = dbfunction.dt_godown.Select("Status='A'").CopyToDataTable();
                pe_godown.DisplayMember = "Name";
                pe_godown.ValueMember = "ID";
                pe_godown.SelectedIndex = 0;
            }
            catch { }
            try
            {
                product_name.DataSource = dbfunction.dt_product.Select("pm_type not like 'PRODUCT' and pm_type not like 'RAW MATERIAL'").CopyToDataTable();
                product_name.DisplayMember = "pm_name";
                product_name.ValueMember = "pm_id";
                product_name.SelectedIndex = -1;
            }
            catch { }
            try
            {
                pd_product.DataSource = dbfunction.dt_product.Select("pm_type='RAW MATERIAL'").CopyToDataTable();
                pd_product.DisplayMember = "pm_name";
                pd_product.ValueMember = "pm_id";
                pd_product.SelectedIndex = -1;
            }
            catch { }
            fetch_barcode();
            fetch_report();
        }

        public void fetch_barcode()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select isnull(max(convert(int,pe_uniqueno)),999)+1 from Production_Entry where PE_status='R'");
                pd_uniqueno.Text = dt.Rows[0][0].ToString();
            }
            catch { }
        }

        private void pd_product_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                dc_size.DataSource = dbfunction.dt_fetchpieces.Select("id='" + pd_product.SelectedValue.ToString() + "'").CopyToDataTable();
                dc_size.DisplayMember = "uom";
                dc_size.ValueMember = "pcs";
                dc_size.SelectedIndex = 0;

                DataTable dt = dbfunction.dt_product.Select("pm_id='" + pd_product.SelectedValue.ToString() + "'").CopyToDataTable();
                pd_gst.Text = (dt.Rows[0]["pm_gst"].ToString());
                if (cmb_taxtype.Text == "Inclusive Tax")
                {
                    pd_rate.Text = (decimal.Parse(dt.Rows[0]["pm_purprice"].ToString()) * ((100 + decimal.Parse(dt.Rows[0]["pm_gst"].ToString())) / 100)).ToString("0.00");
                }
                else
                {
                    pd_rate.Text = (dt.Rows[0]["pm_purprice"].ToString());
                }
            }
            catch { } 
        }

        private void button8_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
            //this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;
        }

        private void PE___KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void pd_qty_Enter(object sender, EventArgs e)
        {
            try
            {
                if (int.Parse(pd_product.SelectedValue.ToString()) == 0)
                {
                    pd_product.Focus();
                }
            }
            catch { pd_product.Focus(); }
        }

        public void fetch_report()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select pe_uniqueno as UniqueNo,pe_recid as ReceiptNo,convert(varchar,pe_date,104) as Date,pe_barcode as BlockNo,pe_quality as BlockName,isnull(sum(pe_rawqty),0) as [RM.Qty],pe_value as [Pur.Value] from Production_Entry  where PE_status='R' and convert(varchar,pe_date,112) between '" +
                    Fdate.Value.ToString("yyyyMMdd") + "' and '" + Tdate.Value.ToString("yyyyMMdd") + "' and pe_branch='" + cmb_branch_rpt.SelectedValue.ToString() + "' and pe_godown='" + cmb_Sup_Rpt.SelectedValue.ToString()
                    + "' group by pe_recid,convert(varchar,pe_date,104),pe_quality,pe_barcode,pe_value,pe_uniqueno");
                dataGridView2.DataSource = dt;
                dataGridView2.Columns[0].Width = 80;
                dataGridView2.Columns[1].Width = 80;
                dataGridView2.Columns["UniqueNo"].Visible = false;
                calc_tot();
            }
            catch { }
        }

        public void calc_tot()
        {
            try 
            {
                decimal tot_qty = 0m;
                decimal rm_qty = 0m;
                for (int i = 0; i < dataGridView2.Rows.Count ; i++)
                {
                    rm_qty += decimal.Parse(dataGridView2.Rows[i].Cells["Pur.Value"].Value.ToString());
                    tot_qty += decimal.Parse(dataGridView2.Rows[i].Cells["RM.Qty"].Value.ToString());
                }
                gitLabel1.Text = "Value : " + rm_qty.ToString("0.00");
                gitLabel2.Text = "Qty : " + tot_qty.ToString("0.00");
            }
            catch { }
        }

        public void new_bill()
        {
            try
            {
                recid = 0;
                str = 0;
                pe_date.Value = DateTime.Parse(DateTime.Now.ToString());
                product_name.Text = "";
                txt_Qty.Text = "";
                pe_eb.Text = "";
                pe_labour.Text = "";
                dataGridView1.Rows.Clear();
                fetch_barcode();
                tabControl1.SelectedIndex = 0;
                fetch_report();
            }
            catch { }
        }

        int recid = 0;
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                int prodid = 0;
                try
                {
                    prodid = int.Parse(product_name.SelectedValue.ToString());
                }
                catch { }
                if (prodid == 0)
                {
                    MessageBox.Show("Enter Valid Block Name and Continue", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    product_name.Focus();
                    return;
                }
                if (txt_Qty.Text == "")
                {
                    txt_Qty.Text = "0";
                }
                if (pe_eb.Text == "")
                {
                    pe_eb.Text = "0";
                }
                if (pe_labour.Text == "")
                {
                    pe_labour.Text = "0";
                }
                decimal qty=0m;
                try
                {
                    qty=decimal.Parse(txt_Qty.Text);
                }
                catch{}
                //if (qty==0) 
                //{
                //    MessageBox.Show("Enter Valid Quantity Manufactured and Continue", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //    txt_Qty.Focus();
                //    return;
                //}
                if (pd_uniqueno.Text == "")
                {
                    fetch_barcode();
                }
                int id = 0;
                if (dataGridView1.Rows.Count > 1)
                {
                    DataTable drec = dbfunction.getTable("select isnull(max(pe_id),0)+1 as id,isnull(max(pe_recid),0)+1 as recid from Production_Entry");
                    id = int.Parse(drec.Rows[0]["id"].ToString());
                    if (recid == 0)
                    {
                        recid = int.Parse(drec.Rows[0]["recid"].ToString());
                    }
                    string query = "delete from Production_Entry where pe_status='R' and pe_uniqueno='" + pd_uniqueno.Text + "' ";
                    query += "delete from stock_table where stk_uniqid='" + pd_uniqueno.Text + "' ";

                    query += "insert into Production_Entry values('" + id + "','" + recid + "','" + prodid.ToString() + "','" + txt_Qty.Text
                    + "','" + pe_date.Value.ToString("yyyyMMdd") + "','R','" + pe_branch.SelectedValue.ToString() + "',1,0,0,'" + dbfunction.userid + "',0,'" + pd_uniqueno.Text
                    + "','" + product_name.Text + "','','',0,'" + recid.ToString() + "','',getdate(),0,'" + pe_godown.SelectedValue.ToString() + "','" + pd_uniqueno.Text
                    + "','" + pe_eb.Text + "','" + pe_labour.Text + "','" + netamt.ToString() + "',0,0,0,null,null) ";
                    for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                    {
                        query += "insert into Production_Entry values('" + id + "','" + recid + "',0,0,'" + pe_date.Value.ToString("yyyyMMdd") + "','R','" +
                            pe_branch.SelectedValue.ToString() + "','" + dataGridView1.Rows[i].Cells["pe_pcs"].Value.ToString() + "','" + dataGridView1.Rows[i].Cells["pe_rawid"].Value.ToString() + "','" +
                            dataGridView1.Rows[i].Cells["pe_qty"].Value.ToString() + "','" + dbfunction.userid + "',0,'" + pd_uniqueno.Text
                            + "','" + product_name.Text + "','" + dataGridView1.Rows[i].Cells["pe_uom"].Value.ToString() + "','',0,'"+recid.ToString()
                            +"','',getdate(),'" + dataGridView1.Rows[i].Cells["pe_rate"].Value.ToString() + "','" + pe_godown.SelectedValue.ToString() + "','" + pd_uniqueno.Text
                            + "','" + pe_eb.Text + "','" + pe_labour.Text + "','" + netamt.ToString() + "','" + dataGridView1.Rows[i].Cells["pe_gst"].Value.ToString()
                            + "','" + dataGridView1.Rows[i].Cells["pe_freight"].Value.ToString() + "','" + dataGridView1.Rows[i].Cells["pe_rate"].Value.ToString() + "',null,null) ";
                        id += 1;
                    }
                    query += "select * from production_entry where pe_recid='" + recid.ToString() + "' ";
                    DataTable dt= dbfunction.getTable(query);

                    try
                    {
                        Common.stock_table.ins_stock(dt.Rows[0]["pe_prodid"].ToString(), "M", dt.Rows[0]["pe_qty"].ToString(), "1", pe_date.Value.ToString("yyyyMMdd"),
                            pe_godown.SelectedValue.ToString(), "1", pe_branch.SelectedValue.ToString(), "0", dt.Rows[0]["pe_uniqueno"].ToString(), dt.Rows[0]["pe_uniqueno"].ToString(),
                            "", dt.Rows[0]["pe_uniqueno"].ToString(), dt.Rows[0]["pe_recid"].ToString());

                        for (int i = 1; i < dt.Rows.Count; i++)
                        {
                            Common.stock_table.ins_dc(int.Parse(pe_branch.SelectedValue.ToString()), int.Parse(dt.Rows[i]["pe_rawid"].ToString()),
                                                    decimal.Parse(dt.Rows[i]["pe_rawqty"].ToString()), pe_date.Value.ToString("yyyyMMdd"),
                                                    dt.Rows[i]["pe_uniqueno"].ToString(), 0, "M", dt.Rows[i]["pe_recid"].ToString(), 0, int.Parse(pe_godown.SelectedValue.ToString()), 0,
                                                    1, dt.Rows[i]["pe_uniqueno"].ToString(), "", "", 0, "");

                        }
                    }
                    catch { }

                    new_bill();
                }
                else
                {
                    MessageBox.Show("Enter Valid Raw-Material Name and Continue", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    pd_product.Focus();
                    return;
                }
            }
            catch { }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    pe_branch.Text = cmb_branch_rpt.Text;
                    recid = int.Parse(dataGridView2.Rows[e.RowIndex].Cells["ReceiptNo"].Value.ToString());
                    DataTable dold_detail = dbfunction.getTable("select * from production_entry left outer join product_master on pm_id=pe_rawid where pe_recid='" + recid.ToString() + "'");
                    if (dold_detail.Rows.Count > 0)
                    {
                        product_name.Text = dold_detail.Rows[0]["pe_quality"].ToString();
                        txt_Qty.Text = dold_detail.Rows[0]["pe_qty"].ToString();
                        pd_uniqueno.Text = dold_detail.Rows[0]["pe_uniqueno"].ToString();
                        pe_date.Value = DateTime.Parse(dold_detail.Rows[0]["pe_date"].ToString());
                        pe_eb.Text = dold_detail.Rows[0]["pe_eb"].ToString();
                        pe_labour.Text = dold_detail.Rows[0]["pe_labour"].ToString();
                        pe_godown.Text = cmb_Sup_Rpt.Text;
                        try
                        {
                            dataGridView1.Rows.Clear();
                            str = 0;
                            for (int i = 0; i < dold_detail.Rows.Count; i++)
                            {
                                if (decimal.Parse(dold_detail.Rows[i]["pe_rawqty"].ToString()) > 0)
                                {
                                    decimal rate = decimal.Parse(dold_detail.Rows[i]["pe_rate"].ToString());
                                    decimal qty = decimal.Parse(dold_detail.Rows[i]["pe_rawqty"].ToString());
                                    decimal gst = decimal.Parse(dold_detail.Rows[i]["pe_gstper"].ToString());
                                    decimal taxable = (rate * qty);
                                    decimal gstrs = (taxable*((100+gst) / 100)) + decimal.Parse(dold_detail.Rows[i]["pe_freight"].ToString());
                                    dataGridView1.Rows.Add();
                                    dataGridView1["SNo", str].Value = str + 1;
                                    dataGridView1["pe_rawid", str].Value = dold_detail.Rows[i]["pe_rawid"].ToString();
                                    dataGridView1["pe_prod", str].Value = dold_detail.Rows[i]["pm_name"].ToString();
                                    dataGridView1["pe_qty", str].Value = qty.ToString("0.00");
                                    dataGridView1["pe_rate", str].Value = rate;
                                    dataGridView1["Total", str].Value = taxable.ToString("0.00");
                                    dataGridView1["pe_uom", str].Value = dold_detail.Rows[i]["pe_size"].ToString();
                                    dataGridView1["pe_pcs", str].Value = dold_detail.Rows[i]["pe_empid"].ToString();
                                    dataGridView1["pe_gst", str].Value = dold_detail.Rows[i]["pe_gstper"].ToString();
                                    dataGridView1["pe_freight", str].Value = dold_detail.Rows[i]["pe_freight"].ToString();
                                    dataGridView1["pe_netamt", str].Value = gstrs.ToString("0.00");
                                    //dataGridView1["pe_rate", str].Value = dold_detail.Rows[i]["pe_rate"].ToString();
                                    str = str + 1;
                                }
                            }
                            calc();
                        }
                        catch { }
                        tabControl1.SelectedIndex = 1;
                    }
                }
                if (e.ColumnIndex == 1)
                {
                    DialogResult Dr = MessageBox.Show("Are you sure want to Delete ", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                    if (Dr == DialogResult.OK)
                    {
                        string query = "delete from Production_Entry where pe_status='R' and pe_uniqueno='" + dataGridView2.Rows[e.RowIndex].Cells["UniqueNo"].Value.ToString() + "' ";
                        query += "delete from stock_table where stk_uniqid='" + dataGridView2.Rows[e.RowIndex].Cells["UniqueNo"].Value.ToString() + "' ";
                        dbfunction.getTable(query);
                        fetch_report();
                    }
                }
            }
            catch { }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            fetch_report();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                try
                {
                    DialogResult Dr = MessageBox.Show("Are you sure want to Delete ", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                    if (Dr == DialogResult.OK)
                    {
                        for (int i = 0; i < dataGridView1.SelectedRows.Count; i++)
                        {
                            dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[i].Index);
                            str -= 1;
                        }
                        pd_product.Focus();
                    }
                    calc();
                }
                catch { }
            }
        }

        private void pe_eb_TextChanged(object sender, EventArgs e)
        {
            tot_calc();
        }

        public void tot_calc()
        {
            try
            {
   
                decimal eb = 0m;
                try
                {
                    eb = decimal.Parse(pe_eb.Text);
                }
                catch { }
                decimal labor = 0m;
                try
                {
                    labor = decimal.Parse(pe_labour.Text);
                }
                catch { }
                netamt = (tot_amt + eb + labor);
                vinLabel5.Text = "Bill Value : " + netamt.ToString("0.00");
            }
            catch { }
        }
        decimal netamt = 0m;

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void freight_perqty_TextChanged(object sender, EventArgs e)
        {
            try
            {
                decimal freight = 0m;
                decimal qty = 0m;
                try
                {
                    qty = decimal.Parse(pd_qty.Text);
                }
                catch { }
                try
                {
                    freight = decimal.Parse(freight_perqty.Text);
                }
                catch { }
                pd_freight.Text = (qty * freight).ToString("0.00");
            }
            catch { }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            clear();
        }
    }
}

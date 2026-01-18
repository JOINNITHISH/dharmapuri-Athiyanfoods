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
    public partial class PE_2 : Form
    {
        public PE_2()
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
                //decimal rate = 0m;
                //try
                //{
                //    DataTable dt = dbfunction.dt_product.Select("pm_id='" + pd_product.SelectedValue.ToString() + "'").CopyToDataTable();
                //    rate = decimal.Parse(dt.Rows[0]["pm_purprice"].ToString()) * ((100 + decimal.Parse(dt.Rows[0]["pm_gst"].ToString()))/100);
                //}
                //catch
                //{

                //}
                if (pd_freight.Text == "")
                {
                    pd_freight.Text = "0";
                }
                decimal qty = decimal.Parse(pd_qty.Text);
                decimal gstper = decimal.Parse(pd_gst.Text);
               decimal rate = decimal.Parse(pd_rate.Text);
                if (cmb_taxtype.Text == "Inclusive Tax")
                {
                    rate = ((rate * (100 / (100 + gstper))));
                }
                decimal taxable = (rate * qty);
                //decimal gstper = decimal.Parse(pd_gst.Text);
                decimal freight = decimal.Parse(pd_freight.Text);
                decimal gstrs = ((taxable * gstper) / 100);
                dataGridView1.Rows.Add();
                dataGridView1["SNo", str].Value = str + 1;
                dataGridView1["pe_rawid", str].Value = pd_product.SelectedValue.ToString();
                dataGridView1["pe_prod", str].Value = pd_product.Text;
                dataGridView1["pe_qty", str].Value = qty.ToString("0.00");
                dataGridView1["pe_rate", str].Value = rate.ToString("0.00");
                dataGridView1["Total", str].Value = (rate * qty).ToString("0.00");
                dataGridView1["pe_uom", str].Value =  dc_size.Text;//(taxable + gstrs).ToString("0.00");
                int pcs = 1;
                try
                {
                    pcs = int.Parse(dc_size.SelectedValue.ToString());
                }
                catch { }
                dataGridView1["pe_pcs", str].Value = pcs.ToString();//(taxable + gstrs).ToString("0.00");
                dataGridView1["pe_gst", str].Value = pd_gst.Text; //gstrs.ToString("0.00");
                dataGridView1["pe_freight", str].Value = freight.ToString("0.00");
                dataGridView1["pe_netamt", str].Value = (taxable + gstrs + freight).ToString("0.00");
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
                pd_product.DataSource = dbfunction.dt_product.Select("pm_type='PRODUCT'").CopyToDataTable();
                pd_product.DisplayMember = "pm_name";
                pd_product.ValueMember = "pm_id";
                pd_product.SelectedIndex = -1;
            }
            catch { }
            fetch_barcode();
            fetch_report();
            fetch_block();
        }

        DataTable dblock = new DataTable();
        public void fetch_block()
        {
            try
            {
                string query = "select * from (select pm_name as prod,PE_Supplier,ISNULL(SUM(pe_qty-pe_rawqty),0) as Qty,pm_name+'('+pe_barcode+')' as pm_name,PM_id,pe_barcode as Barcode,pe_value as Value from Production_Entry left outer join Product_Master on pm_id=(PE_prodid+PE_rawid) where pm_type!='RAW MATERIAL' and pm_type!='PRODUCT' and pe_status='R' and isnull(pe_updateby,'@')='@' group by PE_Supplier,pm_name,pe_barcode,PM_id,pe_value) as x ";
                dblock = dbfunction.getTable(query);
                product_name.DataSource = dblock;
                product_name.DisplayMember = "pm_name";
                product_name.ValueMember = "PE_Supplier";
                product_name.SelectedIndex = -1;
            }
            catch { }

        }

        public void fetch_barcode()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select 'FG'+convert(varchar,getdate(),112)+convert(varchar,isnull(max(convert(int,substring(pe_uniqueno,11,100))),0)+1) from Production_Entry where PE_status='F'");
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
                DataTable dt = dbfunction.getTable("select pe_recid as ReceiptNo,convert(varchar,pe_date,104) as Date,pe_barcode as BlockNo,pe_quality as BlockName,isnull(sum(pe_rawqty),0) as [Block Qty],isnull(sum(pe_qty),0) as [FG.Qty] from Production_Entry  where PE_status='F' and convert(varchar,pe_date,112) between '" +
                    Fdate.Value.ToString("yyyyMMdd") + "' and '" + Tdate.Value.ToString("yyyyMMdd") + "' and pe_branch='" + cmb_branch_rpt.SelectedValue.ToString() + "' and pe_godown='" + cmb_Sup_Rpt.SelectedValue.ToString()
                    +"' group by pe_recid,convert(varchar,pe_date,104),pe_quality,pe_barcode");
                dataGridView2.DataSource = dt;
                dataGridView2.Columns[0].Width = 80;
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
                    tot_qty += decimal.Parse(dataGridView2.Rows[i].Cells["Block Qty"].Value.ToString());
                    rm_qty += decimal.Parse(dataGridView2.Rows[i].Cells["FG.Qty"].Value.ToString());
                }
                gitLabel1.Text = "FG Qty : " + rm_qty.ToString("0.00");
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
                fetch_block();
            }
            catch { }
        }

        int recid = 0;
        int prodid = 0;
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (prodid == 0)
                {
                    MessageBox.Show("Enter Valid Block Name and Continue", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    product_name.Focus();
                    return;
                }
                decimal qty=0m;
                try
                {
                    qty=decimal.Parse(txt_Qty.Text);
                }
                catch{}
                if (qty==0) 
                {
                    MessageBox.Show("Enter Valid Quantity Manufactured and Continue", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_Qty.Focus();
                    return;
                }
                if (pe_eb.Text == "")
                {
                    pe_eb.Text = "0";
                }
                if (pe_labour.Text == "")
                {
                    pe_labour.Text = "0";
                }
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
                    string query = "delete from Production_Entry where pe_status='F' and pe_uniqueno='" + pd_uniqueno.Text + "' ";
                    query += "delete from stock_table where stk_uniqid='" + pd_uniqueno.Text + "' ";
                    query += "insert into Production_Entry values('" + id + "','" + recid + "','0',0,'" + pe_date.Value.ToString("yyyyMMdd") + "','F','" + pe_branch.SelectedValue.ToString()
                        + "',1,'" + prodid.ToString() + "','" + txt_Qty.Text + "','" + dbfunction.userid + "','"+stk_qty.Text+"','" + barcode
                        + "','" + product.ToString() + "','','',0,'" + product_name.SelectedValue.ToString() + "','',getdate(),0,'" + pe_godown.SelectedValue.ToString() + "','" + pd_uniqueno.Text
                        + "','" + pe_eb.Text + "','" + pe_labour.Text + "','" + netamt.ToString() + "',0,0,0,null,null) ";
                    for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                    {
                        id += 1;
                        query += "insert into Production_Entry values('" + id + "','" + recid + "','" + dataGridView1.Rows[i].Cells["pe_rawid"].Value.ToString() + "','" +
                            dataGridView1.Rows[i].Cells["pe_qty"].Value.ToString() + "','" + pe_date.Value.ToString("yyyyMMdd") + "','F','" +
                            pe_branch.SelectedValue.ToString() + "','" + dataGridView1.Rows[i].Cells["pe_pcs"].Value.ToString() + "',0,0,'" + dbfunction.userid + "','" + stk_qty.Text + "','" + barcode
                            + "','" + product.ToString() + "','" + dataGridView1.Rows[i].Cells["pe_uom"].Value.ToString() + "','',0,'" + product_name.SelectedValue.ToString()
                            + "','',getdate(),'" + dataGridView1.Rows[i].Cells["pe_rate"].Value.ToString() + "','" + pe_godown.SelectedValue.ToString() + "','" + pd_uniqueno.Text
                             + "','" + pe_eb.Text + "','" + pe_labour.Text + "','" + netamt.ToString() + "','" + dataGridView1.Rows[i].Cells["pe_gst"].Value.ToString()
                            + "','" + dataGridView1.Rows[i].Cells["pe_freight"].Value.ToString() + "','" + dataGridView1.Rows[i].Cells["pe_rate"].Value.ToString() + "',null,null) ";
                    }
                    query += "update production_entry set pe_updatedt=getdate(),pe_updateby='" + dbfunction.username + "' where pe_status='R' and pe_supplier='" + product_name.SelectedValue.ToString() + "' ";
                    query += "select * from production_entry where pe_recid='" + recid.ToString() + "' order by pe_rawqty desc";
                    DataTable dt= dbfunction.getTable(query);

                    try
                    {
                        Common.stock_table.ins_dc(int.Parse(pe_branch.SelectedValue.ToString()), int.Parse(dt.Rows[0]["pe_rawid"].ToString()),
                                                    decimal.Parse(dt.Rows[0]["pe_rawqty"].ToString()), pe_date.Value.ToString("yyyyMMdd"),
                                                    dt.Rows[0]["pe_uniqueno"].ToString(), 0, "M", dt.Rows[0]["pe_recid"].ToString(), 0, int.Parse(pe_godown.SelectedValue.ToString()), 0,
                                                    1, dt.Rows[0]["pe_uniqueno"].ToString(), "", "", 0, "");
                        for (int i = 1; i < dt.Rows.Count; i++)
                        {
                            Common.stock_table.ins_stock(dt.Rows[i]["pe_prodid"].ToString(), "M", dt.Rows[i]["pe_qty"].ToString(), "1", pe_date.Value.ToString("yyyyMMdd"),
                                                       pe_godown.SelectedValue.ToString(), "1", pe_branch.SelectedValue.ToString(), "0", dt.Rows[i]["pe_uniqueno"].ToString(), dt.Rows[i]["pe_uniqueno"].ToString(),
                                                       "", dt.Rows[i]["pe_uniqueno"].ToString(), dt.Rows[i]["pe_recid"].ToString());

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
                    DataTable dold_detail = dbfunction.getTable("select *,pe_quality+'('+pe_barcode+')' as Barcode from production_entry left outer join product_master on pm_id=pe_prodid where pe_recid='" + recid.ToString() + "'");
                    if (dold_detail.Rows.Count > 0)
                    {
                        product_name.Text = dold_detail.Rows[0]["Barcode"].ToString();
                        txt_Qty.Text = dold_detail.Rows[0]["pe_rawqty"].ToString();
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
                                if (decimal.Parse(dold_detail.Rows[i]["pe_qty"].ToString()) > 0)
                                {
                                    decimal rate = decimal.Parse(dold_detail.Rows[i]["pe_mrp"].ToString());
                                    decimal qty = decimal.Parse(dold_detail.Rows[i]["pe_qty"].ToString());
                                    decimal gst = decimal.Parse(dold_detail.Rows[i]["pe_gstper"].ToString());
                                    decimal taxable = (rate * qty);
                                    decimal gstrs = (taxable * ((100 + gst) / 100)) + decimal.Parse(dold_detail.Rows[i]["pe_freight"].ToString());
                                    dataGridView1.Rows.Add();
                                    dataGridView1["SNo", str].Value = str + 1;
                                    dataGridView1["pe_rawid", str].Value = dold_detail.Rows[i]["pe_prodid"].ToString();
                                    dataGridView1["pe_prod", str].Value = dold_detail.Rows[i]["pm_name"].ToString();
                                    dataGridView1["pe_qty", str].Value = qty.ToString("0.00");
                                    dataGridView1["pe_rate", str].Value = rate.ToString("0.00");
                                    dataGridView1["Total", str].Value = taxable.ToString("0.00");
                                    dataGridView1["pe_uom", str].Value = dold_detail.Rows[i]["pe_size"].ToString();
                                    dataGridView1["pe_pcs", str].Value = dold_detail.Rows[i]["pe_empid"].ToString();
                                    dataGridView1["pe_gst", str].Value = dold_detail.Rows[i]["pe_gstper"].ToString();
                                    dataGridView1["pe_freight", str].Value = dold_detail.Rows[i]["pe_freight"].ToString();
                                    dataGridView1["pe_netamt", str].Value = gstrs.ToString("0.00");
                                    str = str + 1;
                                }
                            }
                            calc();
                        }
                        catch { }
                        tabControl1.SelectedIndex = 1;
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

        string barcode = "";
        string product = "";
        private void product_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataTable dt=dblock.Select("pe_supplier='" + product_name.SelectedValue.ToString() + "'").CopyToDataTable();
                stk_qty.Text = dt.Rows[0]["Value"].ToString();
                prodid = int.Parse(dt.Rows[0]["pm_id"].ToString());
                barcode = dt.Rows[0]["Barcode"].ToString();
                product = dt.Rows[0]["Prod"].ToString();
            }
            catch { }
        }

        private void txt_Qty_TextChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    decimal qty = 0m;
            //    decimal stk = 0m;
            //    try
            //    {
            //        qty = decimal.Parse(txt_Qty.Text);
            //    }
            //    catch { }
            //    stk = decimal.Parse(stk_qty.Text);
            //    if (qty > stk)
            //    {
            //        MessageBox.Show("Please Enter Valid Qty", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //        txt_Qty.Text = "";
            //    }
            //}
            //catch { }
        }

        private void pe_eb_TextChanged(object sender, EventArgs e)
        {
            tot_calc();
        }

        decimal netamt = 0m;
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
    }
}

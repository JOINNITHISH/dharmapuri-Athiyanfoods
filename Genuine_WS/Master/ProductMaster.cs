using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using Shasun_Printing_Toll.Masters;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.Drawing.Printing;

namespace Genuine_WS.Master
{
    public partial class ProductMaster : Form
    {
        public ProductMaster()
        {
            InitializeComponent();
        }

        private void ProductMaster_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void ProductMaster_Load(object sender, EventArgs e)
        {
            cmb_Category.Text = "PRODUCT-STOCK";
            fetch_brand();
            fetch_group();
            prod_type = dbfunction.Product_Type;
            label27.Text = dbfunction.Head_Label;
            if (prod_type == "RAW MATERIAL")
            {
                button8.Text = "Add Raw-Material";
            }
            dbfunction.DGVStyle(dataGridView1, "2", "");
            dataGridView1.ReadOnly = false;
            fetch_combo();
            status = "N";
            fetch_branch();
            //fetch_record();
            radioButton1.Checked = true;
            //fetch_record();
            getbackcolor();
            fetch_printer();
            fetch_sticker();
            try
            {
                DataTable dt = dbfunction.dt_Ref.Select("Group='Production_Type'").CopyToDataTable();//.getTable("select * from state_master");
                cmb_prodtype.DataSource = dt;
                cmb_prodtype.DisplayMember = "Name";
                cmb_prodtype.ValueMember = "Code";
                cmb_prodtype.SelectedIndex = 0;
                if (dt.Rows.Count == 1)
                {
                    label16.Visible = false;
                    label30.Visible = false;
                    cmb_prodtype.Visible = false;
                }
            }
            catch { }
        }

        public void fetch_printer()
        {
            try
            {
                PrintDocument prtdoc = new PrintDocument();
                string strDefaultPrinter = prtdoc.PrinterSettings.PrinterName;

                foreach (String strPrinter in PrinterSettings.InstalledPrinters)
                {
                    cmbPrinter.Items.Add(strPrinter);
                    if (strPrinter == strDefaultPrinter)
                    {
                        cmbPrinter.SelectedIndex = cmbPrinter.Items.IndexOf(strPrinter);
                    }
                }
                cmbPrinter.Text = dbfunction.Barcode_Printer;
            }
            catch { }
            //dataClass.printerName = cmbPrinter.Text;
        }

        DataTable dsticker = new DataTable();
        public void fetch_sticker()
        {
            try
            {
                dsticker = dbfunction.getTable("select * from sticker_master where ST_STatus='A'");
                cmb_Sticker.DataSource = dsticker;
                cmb_Sticker.DisplayMember = "ST_Name";
                cmb_Sticker.ValueMember = "ST_ID";
                cmb_Sticker.SelectedIndex = 0;
                cmb_Sticker.Text = dbfunction.Barcode_Label;
            }
            catch { }
        }

        private void getbackcolor()
        {
            try
            {
                this.BackColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["BG_Color"].ToString());
            }
            catch { }
        }
        public void fetch_branch()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_Master_For_Branch '" + dbfunction.Branch + "'");
                cmb_Branch.DataSource = dbfunction.dt_branch;
                cmb_Branch.DisplayMember = "Branch_Code";
                cmb_Branch.ValueMember = "Branch_id";
                cmb_Branch.SelectedIndex = 0;

                //if (dbfunction.dt_branch.Rows.Count <= 2)
                //{
                //    lbl_Branch.Visible = false;
                //    cmb_Branch.Visible = false;
                //    dataGridView1.Columns["Branch"].Visible = false;
                //}
            }
            catch { }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            insert();
        }

        int id = 0;
        string prod_type = "";
        public static String connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
        public void insert()
        {
            try
            {
                try
                {
                    if (cmb_Category.Text == "")
                    {
                        cmb_Category.Focus();
                        MessageBox.Show("Enter Valid Category Name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (txt_OStock.Text == "")
                    {
                        txt_OStock.Text = "0";
                    }
                    if (txt_GST.Text == "")
                    {
                        txt_GST.Text = "0";
                    }
                    if (txt_Cess.Text == "")
                    {
                        txt_Cess.Text = "0";
                    }
                    if (txt_EmpCom.Text == "")
                    {
                        txt_EmpCom.Text = "0";
                    }
                    if (txt_AGCom.Text == "")
                    {
                        txt_AGCom.Text = "0";
                    }
                    if (txt_PCS.Text == "" || txt_PCS.Text == "1")
                    {
                        txt_PCS.Text = "1";
                    }
                    if (txt_ProdID.Text == "")
                    {
                        txt_ProdID.Text = "0";
                    }
                    if (cmb_brand.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid Brand Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        cmb_brand.Focus();
                        return;
                    }
                    if (txt_name.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid Product Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txt_name.Focus();
                        return;
                    }
                    if (txt_MRP.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid MRP Price", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txt_MRP.Focus();
                        return;
                    }
                    if (txt_Purrate.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid Purchase Price", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txt_Purrate.Focus();
                        return;
                    }
                    else
                    {
                        if (txt_Rate.Text == "")
                        {
                            txt_Rate.Text = "0";
                        }
                        if (txt_ARate.Text == "")
                        {
                            txt_ARate.Text = txt_Rate.Text;
                        }
                        if (txt_BRate.Text == "")
                        {
                            txt_BRate.Text = txt_Rate.Text;
                        }
                        if (txt_CRate.Text == "")
                        {
                            txt_CRate.Text = txt_Rate.Text;
                        }
                        if (txt_DRate.Text == "")
                        {
                            txt_DRate.Text = txt_Rate.Text;
                        }
                        SqlConnection con = new SqlConnection(connectionstring);
                        try
                        {
                            con.Open();
                            SqlCommand cmd = new SqlCommand();
                            //cmd.Connection = dbfunction.db_con;//con;
                            cmd.Connection = con;
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.CommandText = "pr_insert_product_master";
                            dbfunction.Query_Label = "pr_insert_product_master";
                            cmd.Parameters.Add("@pm_id", SqlDbType.Int).Value = id;
                            cmd.Parameters.Add("@pm_name", SqlDbType.VarChar).Value = txt_name.Text;
                            cmd.Parameters.Add("@pm_tname", SqlDbType.NVarChar).Value = txt_TName.Text;
                            cmd.Parameters.Add("@pm_brand", SqlDbType.VarChar).Value = cmb_brand.Text;
                            cmd.Parameters.Add("@pm_UOM", SqlDbType.VarChar).Value = cmb_UOM.Text;
                            cmd.Parameters.Add("@pm_hsncode", SqlDbType.VarChar).Value = cmb_HSN.Text;
                            cmd.Parameters.Add("@pm_nqty", SqlDbType.Decimal).Value = txt_PCS.Text;
                            cmd.Parameters.Add("@pm_purprice", SqlDbType.Decimal).Value = txt_Purrate.Text;
                            cmd.Parameters.Add("@pm_mrpprice", SqlDbType.Decimal).Value = txt_MRP.Text;
                            cmd.Parameters.Add("@pm_ARate", SqlDbType.Decimal).Value = txt_ARate.Text;
                            cmd.Parameters.Add("@pm_AMargin", SqlDbType.Decimal).Value = amargin.ToString();
                            cmd.Parameters.Add("@pm_AMarginrs", SqlDbType.Decimal).Value = amarginrs.ToString();
                            cmd.Parameters.Add("@pm_bRate", SqlDbType.Decimal).Value = txt_BRate.Text;
                            cmd.Parameters.Add("@pm_BMargin", SqlDbType.Decimal).Value = bmargin.ToString();
                            cmd.Parameters.Add("@pm_BMarginrs", SqlDbType.Decimal).Value = bmarginrs.ToString();
                            cmd.Parameters.Add("@pm_CRate", SqlDbType.Decimal).Value = txt_CRate.Text;
                            cmd.Parameters.Add("@pm_CMargin", SqlDbType.Decimal).Value = cmargin.ToString();
                            cmd.Parameters.Add("@pm_CMarginrs", SqlDbType.Decimal).Value = cmarginrs.ToString();
                            cmd.Parameters.Add("@pm_DRate", SqlDbType.Decimal).Value = txt_DRate.Text;
                            cmd.Parameters.Add("@pm_DMargin", SqlDbType.Decimal).Value = dmargin.ToString();
                            cmd.Parameters.Add("@pm_DMarginrs", SqlDbType.Decimal).Value = dmarginrs.ToString();
                            cmd.Parameters.Add("@pm_GST", SqlDbType.Decimal).Value = txt_GST.Text;
                            cmd.Parameters.Add("@pm_Cess", SqlDbType.Decimal).Value = txt_Cess.Text;
                            cmd.Parameters.Add("@pm_EmpCom", SqlDbType.Decimal).Value = txt_EmpCom.Text;
                            cmd.Parameters.Add("@pm_AGCom", SqlDbType.Decimal).Value = txt_AGCom.Text;
                            cmd.Parameters.Add("@pm_type", SqlDbType.VarChar).Value = prod_type.ToString();
                            cmd.Parameters.Add("@pm_branch", SqlDbType.Decimal).Value = dbfunction.Branch;
                            cmd.Parameters.Add("@pm_OB", SqlDbType.Decimal).Value = txt_OStock.Text;
                            cmd.Parameters.Add("@pm_Code", SqlDbType.VarChar).Value = txt_Code.Text;
                            cmd.Parameters.Add("@pm_ratetype", SqlDbType.VarChar).Value =cmb_Category.Text;
                            cmd.Parameters.Add("@pm_GroupID", SqlDbType.Int).Value = txt_ProdID.Text;
                            cmd.Parameters.Add("@pm_rate", SqlDbType.Decimal).Value = txt_Rate.Text;
                            cmd.Parameters.Add("@pm_minqty", SqlDbType.Decimal).Value = txt_EmpCom.Text;
                            cmd.Parameters.Add("@pm_barcode", SqlDbType.VarChar).Value = txt_Barcode.Text;
                            cmd.Parameters.Add("@pm_category", SqlDbType.VarChar).Value = cmb_Group.Text;
                            cmd.Parameters.Add("@pm_pcuom", SqlDbType.VarChar).Value = cmb_pcuom.Text;
                            cmd.ExecuteNonQuery();
                            cmd.Connection.Close();
                            if (id == 0)
                            {
                                MessageBox.Show(txt_name.Text + " Details Saved Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            //Common.stock_table()
                            }
                            else
                            {
                                MessageBox.Show(txt_name.Text + " Details Updated Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            fetch_record();
                            string query = "";
                           // if (decimal.Parse(txt_OStock.Text) > 0)
                           // {
                           //     query += "insert into stock_table values((select isnull(max(stk_id),0)+1 from stock_table),'" + Dgv1.Rows[i].Cells["pur_prodid"].Value.ToString() + "','" + purid.ToString() + "','" +
                           //purid.ToString() + "',0,'P','" + Dgv1.Rows[i].Cells["pur_qty"].Value.ToString() + "','" + Dgv1.Rows[i].Cells["pur_pcqty"].Value.ToString() + "',0,1,'A','" + inc_date.Value.ToString("yyyyMMdd")
                           // + "',getdate(),1,'" + Dgv1.Rows[i].Cells["pur_srate"].Value.ToString() + "','" + dbfunction.userid + "',null,null,'" + Dgv1.Rows[i].Cells["pur_rate"].Value.ToString() + "','" +
                           // Dgv1.Rows[i].Cells["pur_gst"].Value.ToString() + "','" + Dgv1.Rows[i].Cells["pur_pcqty"].Value.ToString() + "','" + cmb_BillType.SelectedValue.ToString() + "','" + cmb_Branch.SelectedValue.ToString()
                           // + "','" + supid.ToString() + "','" + txt_InvoiceNo.Text + "','" + Dgv1.Rows[i].Cells["pur_mrp"].Value.ToString() + "','" + txt_UniqNo.Text + "','" + Dgv1.Rows[i].Cells["pur_srate"].Value.ToString()
                           // + "','" + Dgv1.Rows[i].Cells["pur_code"].Value.ToString() + "','" + Dgv1.Rows[i].Cells["pur_serialno"].Value.ToString() + "','" + pur_barcode.ToString() + "','" + Dgv1.Rows[i].Cells["pur_size"].Value.ToString() + "') ";

                           // }
                            clear();
                            dbfunction.load_purprod(dbfunction.Branch, "", "1");
                            dbfunction.load_pieceproduct();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error : " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch { }
            }
            catch { }
        }

        public void clear()
        {
            id = 0;
            txt_Rate.Text = "";
            txt_ProdID.Text = "";
            textBox3.Text = "";
            txt_Code.Text = "";
            txt_AGCom.Text = "";
            txt_AMargin.Text = "";
            txt_AMarginrs.Text = "";
            txt_ARate.Text = "";
            txt_BMargin.Text = "";
            txt_BMarginrs.Text = "";
            txt_BRate.Text = "";
            txt_CMargin.Text = "";
            txt_CMarginrs.Text = "";
            txt_CRate.Text = "";
            txt_DMargin.Text = "";
            txt_DMarginrs.Text = "";
            txt_DRate.Text = "";
            txt_Cess.Text = "";
            txt_GST.Text = "";
            txt_MRP.Text = "";
            txt_name.Text = "";
            txt_OStock.Text = "";
            txt_PCS.Text = "";
            txt_Purrate.Text = "";
            txt_TName.Text = "";
            textBox3.Text = "";
            fetch_brand();
            fetch_group();
            txt_Barcode.Text = "";
            //fetch_combo();
            cmb_brand.Focus();
        }

        public void fetch_combo()
        {
            try
            {
                DataTable dt = dbfunction.dt_Ref.Select("Group='Measurement'").CopyToDataTable();//.getTable("select * from state_master");
                cmb_UOM.DataSource = dt;
                cmb_UOM.DisplayMember = "Name";
                cmb_UOM.ValueMember = "Code";
                cmb_UOM.SelectedIndex = -1;
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.dt_Ref.Select("Group='Measurement'").CopyToDataTable();//.getTable("select * from state_master");
                cmb_pcuom.DataSource = dt;
                cmb_pcuom.DisplayMember = "Name";
                cmb_pcuom.ValueMember = "Code";
                cmb_pcuom.SelectedIndex = 0;
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.dt_Ref.Select("ID=3").CopyToDataTable();//.getTable("select * from state_master");
                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "Name";
                comboBox1.ValueMember = "Code";
                comboBox1.SelectedIndex = 0;

                //if (dt.Rows.Count > 0)
                //{
                //    DataTable dval = dt.Select("Format='A'").CopyToDataTable();
                //    if (dval.Rows.Count > 0)
                //    {
                //        label4.Text = dval.Rows[0]["Name"].ToString() + " %";
                //        label15.Text = dval.Rows[0]["Name"].ToString() + "(Rs)";
                //        label4.Visible = true;
                //        label15.Visible = true;
                //        txt_AMargin.Visible = true;
                //        txt_ARate.Visible = true;
                //        label42.Visible = true;
                //        label46.Visible = true;
                //    }

                //    dval = dt.Select("Format='B'").CopyToDataTable();
                //    if (dval.Rows.Count > 0)
                //    {
                //        label5.Text = dval.Rows[0]["Name"].ToString() + " %";
                //        label20.Text = dval.Rows[0]["Name"].ToString() + "(Rs)";
                //        label5.Visible = true;
                //        label20.Visible = true;
                //        txt_BMargin.Visible = true;
                //        txt_BRate.Visible = true;
                //        label43.Visible = true;
                //        label47.Visible = true;
                //    }

                //    dval = dt.Select("Format='C'").CopyToDataTable();
                //    if (dval.Rows.Count > 0)
                //    {
                //        label7.Text = dval.Rows[0]["Name"].ToString() + " %";
                //        label21.Text = dval.Rows[0]["Name"].ToString() + "(Rs)";
                //        label7.Visible = true;
                //        label21.Visible = true;
                //        txt_CMargin.Visible = true;
                //        txt_CRate.Visible = true;
                //        label44.Visible = true;
                //        label48.Visible = true;
                //    }

                //    dval = dt.Select("Format='D'").CopyToDataTable();
                //    if (dval.Rows.Count > 0)
                //    {
                //        label8.Text = dval.Rows[0]["Name"].ToString() + " %";
                //        label22.Text = dval.Rows[0]["Name"].ToString() + "(Rs)";
                //        label8.Visible = true;
                //        label22.Visible = true;
                //        txt_DMargin.Visible = true;
                //        txt_DRate.Visible = true;
                //        label45.Visible = true;
                //        label49.Visible = true;
                //    }
                //}
            }
            catch { }
            //try
            //{
            ////    //DataTable dt = dbfunction.getTable("select distinct pm_brand from product_master where pm_status='A' and pm_type='" + prod_type.ToString() + "'");
            ////    //ComboboxItem item = new ComboboxItem();
            ////    //item.Text = dt.Rows["pm_brand"].ToString();
            ////    //item.Value = dt.Rows["pm_brand"].ToString();

            ////    //cmb_brand.Items.Add(item);

            ////    //cmb_brand.SelectedIndex = 0;

            //    DataTable dt = dbfunction.getTable("select distinct pm_brand from product_master where pm_status='A' and pm_type='" + prod_type.ToString() + "'");
            //    cmb_brand.DataSource = dt;
            //    cmb_brand.DisplayMember = "pm_brand";
            //    cmb_brand.ValueMember = "pm_brand";
            //    cmb_brand.SelectedIndex = -1;
            //}
            //catch { }
            //try
            //{
            //    DataTable dt = dbfunction.getTable("select distinct pm_hsncode from product_master where pm_status='A' and pm_type='" + prod_type.ToString() + "'");
            //    cmb_HSN.DataSource = dt;
            //    cmb_HSN.DisplayMember = "pm_hsncode";
            //    cmb_HSN.ValueMember = "pm_hsncode";
            //    cmb_HSN.SelectedIndex = -1;
            //}
            //catch { }
            //try
            //{
            //    DataTable dt = dbfunction.getTable("select distinct pm_UOM from product_master where pm_status='A' and pm_type='" + prod_type.ToString() + "'");
            //    cmb_UOM.DataSource = dt;
            //    cmb_UOM.DisplayMember = "pm_UOM";
            //    cmb_UOM.ValueMember = "pm_UOM";
            //    cmb_UOM.SelectedIndex = -1;
            //}
            //catch { }
            //try
            //{
            //    DataTable dt = dbfunction.getTable("select distinct pm_tname from product_master where pm_status='A' and pm_type='" + prod_type.ToString() + "'");
            //    cmb_Group.DataSource = dt;
            //    cmb_Group.DisplayMember = "pm_tname";
            //    cmb_Group.ValueMember = "pm_tname";
            //    cmb_Group.SelectedIndex = -1;
            //}
            //catch { }
        }

        string status = "";
        public string griddesign = "D";
        public void fetch_record()
        {
            try
            {

                dbfunction.Query_Label = "pr_fetch_product_master";
                DataTable dt = dbfunction.getTable("pr_fetch_product_master  '" + status.ToString() + "','" + cmb_prodtype.Text + "','" + dbfunction.Branch + "'");
                dataGridView1.DataSource = dt;
                try
                {
                    dataGridView1.Columns["Product"].Width = 250;
                    dataGridView1.Columns["ID"].Visible = false;
                    dataGridView1.Columns["GroupID"].Visible = false;
                    dataGridView1.Columns["Qty"].Visible = false;
                    dataGridView1.Columns["RateType"].Visible = false;
                    dataGridView1.Columns["UOM"].Visible = false;
                    dataGridView1.Columns["Cess%"].Visible = false;
                    dataGridView1.Columns["CRate"].Visible = false;
                    dataGridView1.Columns["DRate"].Visible = false;
                    //dataGridView1.Columns["Code"].Visible = false;
                    dataGridView1.Columns["Barcode"].Visible = false;
                    dataGridView1.Columns["Date"].Visible = false;
                    dataGridView1.Columns["Rate"].Visible = false;
                    dataGridView1.Columns[0].Width = 80;
                    dataGridView1.Columns[1].Width = 80;
                    dataGridView1.Columns[2].Width = 80;
                    dataGridView1.Columns["Product"].Width = 150;
                    dataGridView1.Columns["EmpCom"].Visible = false;
                    dataGridView1.Columns["Prod"].Visible = false;
                    dataGridView1.Columns["Pro.Disc%"].Visible = false;
                    dataGridView1.Columns[1].Frozen = true;
                    dataGridView1.Columns[0].Frozen = true;
                    dataGridView1.Columns["Product"].Frozen = true;
                    dataGridView1.Columns["Brand"].Frozen = true;
                    dataGridView1.Columns["barcode_prod"].Frozen = true;
                }
                catch { }
                try
                {
                    DataTable drec = dbfunction.dt_Ref.Select("ID=3").CopyToDataTable();//.getTable("select * from state_master");
                    dataGridView1.Columns["ARate"].HeaderText = drec.Rows[0]["Name"].ToString();
                    dataGridView1.Columns["ARate"].Visible = true;
                    dataGridView1.Columns["BRate"].HeaderText = drec.Rows[1]["Name"].ToString();
                    dataGridView1.Columns["BRate"].Visible = true;
                    dataGridView1.Columns["CRate"].HeaderText = drec.Rows[2]["Name"].ToString();
                    dataGridView1.Columns["CRate"].Visible = true;
                    dataGridView1.Columns["DRate"].HeaderText = drec.Rows[3]["Name"].ToString();
                    dataGridView1.Columns["DRate"].Visible = true;
                }
                catch { }
                if (radioButton1.Checked == true)
                {
                    dataGridView1.Columns[0].Visible = true;
                    dataGridView1.Columns[1].Visible = true;
                    dataGridView1.Columns[2].Visible = false;
                }
                if (radioButton2.Checked == true)
                {
                    dataGridView1.Columns[0].Visible = false;
                    dataGridView1.Columns[1].Visible = false;
                    dataGridView1.Columns[2].Visible = true;
                }
                

                //DataTable distinctDT = dbfunction.SelectDistinct(dt, "Brand");
                //cmb_brand.DataSource = dbfunction.SelectDistinct(dt, "Brand"); ;
                //cmb_brand.DisplayMember = "Brand";
                //cmb_brand.ValueMember = "Brand";
                //cmb_brand.SelectedIndex = -1;

                //cmb_Group.DataSource = dbfunction.SelectDistinct(dt, "Group"); ;
                //cmb_Group.DisplayMember = "Group";
                //cmb_Group.ValueMember = "Group";
                //cmb_Group.SelectedIndex = -1;

                cmb_HSN.DataSource = dbfunction.SelectDistinct(dt, "HSN"); ;
                cmb_HSN.DisplayMember = "HSN";
                cmb_HSN.ValueMember = "HSN";
                cmb_HSN.SelectedIndex = -1;

                //cmb_UOM.DataSource = dbfunction.SelectDistinct(dt, "UOM"); ;
                //cmb_UOM.DisplayMember = "UOM";
                //cmb_UOM.ValueMember = "UOM";
                //cmb_UOM.SelectedIndex = -1;
            }
            catch { }
        }

        private DataTable SelectDistinct(Tables tables, string p)
        {
            throw new NotImplementedException();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
            {
                status = "A";
            }
            if (radioButton2.Checked == true)
            {
                status = "D";
            }
            fetch_record();
        }

        int edit_id = 0;
        private void txt_AMargin_TextChanged(object sender, EventArgs e)
        {
            calc_Price();
        }

        decimal amargin = 0m;
        decimal amarginrs = 0m;
        decimal bmargin = 0m;
        decimal bmarginrs = 0m;
        decimal cmargin = 0m;
        decimal cmarginrs = 0m;
        decimal dmargin = 0m;
        decimal dmarginrs = 0m;
        decimal mrp = 0m;
        decimal pur = 0m;
        public void calc_Price()
        {
            try
            {
                if (txt_AMargin.Text == "")
                {
                    amargin = 0;
                }
                else
                {
                    amargin = decimal.Parse(txt_AMargin.Text);
                }
                if (txt_BMargin.Text == "")
                {
                    bmargin = 0;
                }
                else
                {
                    bmargin = decimal.Parse(txt_BMargin.Text);
                }
                if (txt_CMargin.Text == "")
                {
                    cmargin = 0;
                }
                else
                {
                    cmargin = decimal.Parse(txt_CMargin.Text);
                }
                if (txt_DMargin.Text == "")
                {
                    dmargin = 0;
                }
                else
                {
                    dmargin = decimal.Parse(txt_DMargin.Text);
                }

                if (txt_AMarginrs.Text == "")
                {
                    amarginrs = 0;
                }
                else
                {
                    amarginrs = decimal.Parse(txt_AMarginrs.Text);
                }
                if (txt_BMarginrs.Text == "")
                {
                    bmarginrs = 0;
                }
                else
                {
                    bmarginrs = decimal.Parse(txt_BMarginrs.Text);
                }
                if (txt_CMarginrs.Text == "")
                {
                    cmarginrs = 0;
                }
                else
                {
                    cmarginrs = decimal.Parse(txt_CMarginrs.Text);
                }
                if (txt_DMarginrs.Text == "")
                {
                    dmarginrs = 0;
                }
                else
                {
                    dmarginrs = decimal.Parse(txt_DMarginrs.Text);
                }
                DataTable dt = dbfunction.getTable("select * from settings_menu");
                if (dt.Rows[0]["SM_ProdMargin"].ToString() == "MRP")
                {
                    if (txt_MRP.Text == "")
                    {
                        mrp = 0;
                    }
                    else
                    {
                        mrp = decimal.Parse(txt_MRP.Text);
                    }
                    txt_ARate.Text = ((mrp * ((100 - amargin) / 100)) + amarginrs).ToString("0.00");
                    txt_BRate.Text = ((mrp * ((100 - bmargin) / 100)) + bmarginrs).ToString("0.00");
                    txt_CRate.Text = ((mrp * ((100 - cmargin) / 100)) + cmarginrs).ToString("0.00");
                    txt_DRate.Text = ((mrp * ((100 - dmargin) / 100)) + dmarginrs).ToString("0.00");
                }
                if (dt.Rows[0]["SM_ProdMargin"].ToString() == "PUR")
                {

                    if (txt_Purrate.Text == "")
                    {
                        pur = 0;
                    }
                    else
                    {
                        pur = decimal.Parse(txt_Purrate.Text);
                    }
                    decimal pdisc = 0m;
                    if (txt_AGCom.Text == "")
                    {
                        pdisc = 0;
                    }
                    else
                    {
                        pdisc = decimal.Parse(txt_AGCom.Text);
                    }
                    decimal pgst = 0m;
                    if (txt_GST.Text == "")
                    {
                        pgst = 0;
                    }
                    else
                    {
                        pgst = decimal.Parse(txt_GST.Text);
                    }
                    pur = (pur - ((pdisc * pur) / 100));
                    label30.Text = (pur + ((pur * pgst) / 100)).ToString("0.00");
                    //pur = decimal.Parse(label30.Text);
                    pur = decimal.Parse(txt_Rate.Text);
                    //if (edit_id == 0)
                    //{
                    txt_ARate.Text = ((pur * ((100 + amargin) / 100)) + amarginrs).ToString("0.00");
                    //pur = decimal.Parse(txt_ARate.Text);
                    //txt_BMarginrs.Text = "";
                    txt_BRate.Text = ((pur * ((100 + decimal.Parse(txt_BMargin.Text)) / 100)) + bmarginrs).ToString("0.00");
                    //pur = decimal.Parse(txt_BRate.Text);
                    txt_CRate.Text = ((pur * ((100 + decimal.Parse(txt_CMargin.Text)) / 100)) + cmarginrs).ToString("0.00");
                    //pur = decimal.Parse(txt_CRate.Text);
                    txt_DRate.Text = ((pur * ((100 + decimal.Parse(txt_DMargin.Text)) / 100)) + dmarginrs).ToString("0.00");
                    // }
                    //else
                    //{
                    //    txt_AMarginrs.Text = (decimal.Parse(txt_ARate.Text)-(pur * ((100 + amargin) / 100))).ToString("0.00");
                    //    pur = decimal.Parse(txt_ARate.Text);
                    //    txt_BMarginrs.Text = (decimal.Parse(txt_BRate.Text) - (pur * ((100 + decimal.Parse(txt_BMargin.Text)) / 100))).ToString("0.00");
                    //    pur = decimal.Parse(txt_BRate.Text);
                    //    txt_CMarginrs.Text = (decimal.Parse(txt_CRate.Text) - (pur * ((100 + decimal.Parse(txt_CMargin.Text)) / 100))).ToString("0.00");
                    //    pur = decimal.Parse(txt_CRate.Text);
                    //    txt_DMarginrs.Text = (decimal.Parse(txt_DRate.Text) - (pur * ((100 + decimal.Parse(txt_DMargin.Text)) / 100))).ToString("0.00");
                    //}
                    //pur = decimal.Parse(txt_DRate.Text);
                }
            }
            catch { }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    int pp_id = 0;
                    Master.Product_Addition obj = new Product_Addition();
                    obj.id = int.Parse(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString());
                    pp_id = e.RowIndex;
                    //obj.cus_loadtype = Cus_Type.Text;
                    obj.ShowDialog();
                    fetch_record();
                    dataGridView1.Rows[pp_id].Selected = true;
                    dataGridView1.FirstDisplayedScrollingRowIndex = pp_id;
                    //id = int.Parse(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString());
                    //DataTable dt = dbfunction.getTable("select *,convert(int,pm_AGCom) as AGCom from product_master left outer join Branch_Master on Branch_id=pm_branch where pm_id='" + id.ToString() + "' and pm_type='" + prod_type.ToString() + "'");
                    //if (dt.Rows.Count > 0)
                    //{
                    //    txt_AMargin.Text = "";
                    //    txt_BMargin.Text = "";
                    //    txt_CMargin.Text = "";
                    //    txt_DMargin.Text = "";
                    //    if (dbfunction.Branch != "0")
                    //    {
                    //        cmb_Branch.Text = dt.Rows[0]["Branch_Code"].ToString();
                    //    }
                    //    cmb_brand.Text = dt.Rows[0]["pm_brand"].ToString();
                    //    txt_Code.Text = dt.Rows[0]["pm_Code"].ToString();
                    //    txt_AGCom.Text = dt.Rows[0]["AGCom"].ToString();
                    //    txt_EmpCom.Text = dt.Rows[0]["pm_EmpCom"].ToString();
                    //    //txt_AMargin.Text = dt.Rows[0]["pm_AMargin"].ToString();
                    //    //txt_AMarginrs.Text = dt.Rows[0]["pm_AMarginrs"].ToString();
                    //    //txt_BMargin.Text = dt.Rows[0]["pm_BMargin"].ToString();
                    //    //txt_BMarginrs.Text = dt.Rows[0]["pm_BMarginrs"].ToString();
                    //    //txt_CMargin.Text = dt.Rows[0]["pm_CMargin"].ToString();
                    //    //txt_CMarginrs.Text = dt.Rows[0]["pm_CMarginrs"].ToString();
                    //    //txt_DMargin.Text = dt.Rows[0]["pm_DMargin"].ToString();
                    //    //txt_DMarginrs.Text = dt.Rows[0]["pm_DMarginrs"].ToString();
                    //    cmb_HSN.Text = dt.Rows[0]["pm_HSNcode"].ToString();
                    //    cmb_UOM.Text = dt.Rows[0]["pm_UOM"].ToString();
                    //    txt_PCS.Text = dt.Rows[0]["pm_nqty"].ToString();
                    //    txt_MRP.Text = dt.Rows[0]["pm_mrpprice"].ToString();
                    //    txt_GST.Text = dt.Rows[0]["pm_GST"].ToString();
                    //    txt_Cess.Text = dt.Rows[0]["pm_Cess"].ToString();
                    //    txt_Purrate.Text = dt.Rows[0]["pm_purprice"].ToString();
                    //    txt_Rate.Text = dt.Rows[0]["pm_rate"].ToString();
                    //    txt_ARate.Text = dt.Rows[0]["pm_ARate"].ToString();
                    //    txt_BRate.Text = dt.Rows[0]["pm_BRate"].ToString();
                    //    txt_CRate.Text = dt.Rows[0]["pm_CRate"].ToString();
                    //    txt_DRate.Text = dt.Rows[0]["pm_DRate"].ToString();
                    //    cmb_Category.Text = dt.Rows[0]["pm_ratetype"].ToString();
                    //    cmb_pcuom.Text = dt.Rows[0]["pm_pcuom"].ToString();
                    //    txt_ProdID.Text = dt.Rows[0]["pm_GROUPID"].ToString();
                    //    try
                    //    {
                    //        decimal tot = 0m;
                    //        decimal rmargin = 0m;
                    //        decimal wmargin = 0m;
                    //        decimal pmargin = 0m;

                    //        tot = (decimal.Parse(txt_Purrate.Text));
                    //        pmargin = decimal.Parse((((100 * (decimal.Parse(txt_MRP.Text) - tot)) / (decimal.Parse(txt_MRP.Text))).ToString()));
                    //        textBox3.Text = pmargin.ToString();
                    //        calc_amargin();
                    //        calc_bmargin();
                    //        calc_cmargin();
                    //        calc_dmargin();
                    //    }
                    //    catch
                    //    {
                    //         textBox3.Text = "0.00";
                    //    }
                    //    txt_OStock.Text = dt.Rows[0]["pm_ob"].ToString();
                    //    txt_TName.Text = dt.Rows[0]["pm_tname"].ToString();
                    //    txt_Barcode.Text = dt.Rows[0]["pm_barcode"].ToString();
                    //    cmb_Group.Text = dt.Rows[0]["pm_category"].ToString();
                    //    txt_name.Text = dt.Rows[0]["pm_name"].ToString();
                    //    //calc_Price();
                    //}
                    //else
                    //{
                    //    id = 0;
                    //}
                }
                if (e.ColumnIndex == 1)
                {
                    //DataTable dt = dbfunction.getTable("select convert(decimal(18,2),isnull(sum((STK_QtyIN/STK_PQtyIN)-(STK_QtyOUT/STK_PQtyOut)),0)) from Stock_Table where STK_Prodid='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                    //if (decimal.Parse(dt.Rows[0][0].ToString()) > 0)
                    //{
                    //    MessageBox.Show("Sorry Product Have Stock Balance Qty " + dt.Rows[0][0].ToString(), "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //    return;
                    //}
                    //DialogResult result = MessageBox.Show("Do You Want to Delete Product Details Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    //if (result == DialogResult.Yes)
                    //{
                    //    dbfunction.getTable("update product_master set pm_Status='D' where pm_ID='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                    //    fetch_record();
                    //    search();
                    //}
                }
                if (e.ColumnIndex == 2)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Re-Active Product User Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("update product_master set pm_Status='A' where pm_ID='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        fetch_record();
                        search(); 
                    }
                }
            }
            catch { }
        }

        private void txt_PCS_KeyPress(object sender, KeyPressEventArgs e)
        {
            //e.Handled = Numeric_DecimalOnly(e.KeyChar, sender as TextBox);
        }

        private bool Numeric_DecimalOnly(char KeyChar, TextBox textBox)
        {

            bool IsHandled = false;
            if (!char.IsControl(KeyChar) && !char.IsDigit(KeyChar) && KeyChar != '.')
            {
                IsHandled = true;
            }

            // only allow one decimal point
            if (KeyChar == '.'
                && textBox.Text.IndexOf('.') > -1)
            {
                IsHandled = true;
            }
            return IsHandled;


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            search();
        }
        public void search()
        {
            try
            {
                if (textBox1.Text == "")
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                else
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "Product like '%" + textBox1.Text + "%' or Prod like '%" + textBox1.Text + "%'";
                }
            }
            catch { }
        }

        private void txt_name_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (id == 0)
                {
                    if (txt_name.Text == "")
                    {
                        (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "";
                    }
                    else
                    {
                        (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "Product like '%" + txt_name.Text + "%'";
                    }
                }
            }
            catch { }
        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    if (textBox9.Text == "")
            //    {
            //        textBox2.Text = "";
            //    }
            //    else
            //    {
            //        textBox2.Text = Math.Ceiling(decimal.Parse(textBox9.Text) / decimal.Parse(dbfunction.Barcode_Count)).ToString("0");
            //    }
            //}
            //catch { }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show("Do you want to Print Label 1", " Press Yes", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (rs == DialogResult.Yes)
            {
                if (textBox2.Text == "")
                {
                    textBox2.Text = "1";
                }
                fetch_barcodeprn();
                textBox2.Text = "";
                textBox9.Text = "";
            }
        }

        string counts = "";
        string NOs = "";

        public void fetch_barcodeprn()
        {
            try
            {
                if (dataGridView1.Rows.Count > 0)
                {
                    DataTable dt = dsticker.Select("ST_ID='" + cmb_Sticker.SelectedValue.ToString() + "'").CopyToDataTable();
                    dbfunction.Barcode_Count = dt.Rows[0]["ST_Counts"].ToString();
                    string text = System.IO.File.ReadAllText(@"" + dt.Rows[0]["ST_Location"].ToString());
                    string rate = dataGridView1.SelectedRows[0].Cells["Rate"].Value.ToString();
                    try
                    {
                        if (comboBox1.SelectedIndex.ToString() == "0")
                        {
                            rate = dataGridView1.SelectedRows[0].Cells["ARate"].Value.ToString();
                        }
                        else if (comboBox1.SelectedIndex.ToString() == "1")
                        {
                            rate = dataGridView1.SelectedRows[0].Cells["BRate"].Value.ToString();
                        }
                        else if (comboBox1.SelectedIndex.ToString() == "2")
                        {
                            rate = dataGridView1.SelectedRows[0].Cells["CRate"].Value.ToString();
                        }
                        else if (comboBox1.SelectedIndex.ToString() == "3")
                        {
                            rate = dataGridView1.SelectedRows[0].Cells["DRate"].Value.ToString();
                        }
                    }
                    catch { }
                    int counts = 1;
                    try
                    {
                        counts = int.Parse(Math.Ceiling((decimal.Parse(textBox9.Text))).ToString("0"));
                    }
                    catch { }
                    DataTable dbarcode = new DataTable();
                    dbarcode.Columns.Add("Product");
                    dbarcode.Columns.Add("Barcode");
                    dbarcode.Columns.Add("Rate");
                    dbarcode.Columns.Add("MRP");
                    dbarcode.Columns.Add("sno");
                    DataRow dr = null;

                    for (int i = 0; i < counts; i++)
                    {
                        dr = dbarcode.NewRow(); // have new row on each iteration
                        dr["Product"] = dataGridView1.SelectedRows[0].Cells["barcode_prod"].Value.ToString();
                        dr["Barcode"] = dataGridView1.SelectedRows[0].Cells["Code"].Value.ToString();
                        dr["Rate"] = rate.ToString();
                        dr["MRP"] = dataGridView1.SelectedRows[0].Cells["MRP"].Value.ToString();
                        dr["sno"] = (i+1).ToString();
                        dbarcode.Rows.Add(dr);
                    }
                    try
                    {
                        counts = int.Parse(Math.Ceiling((decimal.Parse(textBox9.Text))/decimal.Parse(dbfunction.Barcode_Count)).ToString("0"));
                    }
                    catch { }

                    {
                        for (int i = 0; i < dbarcode.Rows.Count; )
                        {
                            string FinalText = "";

                            FinalText = text;
                            for (int j = 0; j < int.Parse(dbfunction.Barcode_Count); j++)
                            {
                                try
                                {
                                    FinalText = FinalText.Replace("@barcode@" + (j + 1).ToString(), dbarcode.Rows[i]["Barcode"].ToString());
                                    string ReplaceText2 = FinalText.Replace("@product@" + (j + 1).ToString(), dbarcode.Rows[i]["Product"].ToString());
                                    string ReplaceText3 = ReplaceText2.Replace("@rate@" + (j + 1).ToString(), "Rs." + dbarcode.Rows[i]["Rate"].ToString()); ;
                                    FinalText = ReplaceText3.Replace("@mrp@" + (j + 1).ToString(), "MRP." + dbarcode.Rows[i]["MRP"].ToString());
                                    FinalText = FinalText.Replace("@sno@" + (j + 1).ToString(), dbarcode.Rows[i]["sno"].ToString());
                                    i += 1;
                                }
                                catch
                                {
                                    FinalText = FinalText.Replace("@barcode@" + (j + 1).ToString(), "");
                                    string ReplaceText2 = FinalText.Replace("@product@" + (j + 1).ToString(), "");
                                    string ReplaceText3 = ReplaceText2.Replace("@rate@" + (j + 1).ToString(), ""); ;
                                    FinalText = ReplaceText3.Replace("@mrp@" + (j + 1).ToString(), "");
                                    FinalText = FinalText.Replace("@sno@" + (j + 1).ToString(), "");
                                    i += 1;
                                }
                            }

                            RawPrinterHelper.SendStringToPrinter(cmbPrinter.Text, FinalText);
                        }
                    }
                    //string ReplaceText1 = text.Replace("SA654321", dataGridView1.SelectedRows[0].Cells["Code"].Value.ToString());
                    //string ReplaceText2 = ReplaceText1.Replace("PRODUCT", dataGridView1.SelectedRows[0].Cells["barcode_prod"].Value.ToString());
                    //string ReplaceText3 = ReplaceText2.Replace("Rs.5000.00", "Rs." + rate.ToString()); ;
                    //FinalText = ReplaceText3.Replace("MRP.", "MRP." + dataGridView1.SelectedRows[0].Cells["MRP"].Value.ToString());
                    //FinalText = FinalText.Replace("sno" + (j + 1).ToString(), ((j + 1) + (i * int.Parse(dbfunction.Barcode_Count))).ToString());
                }
            }
            catch { }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void txt_AGCom_TextChanged(object sender, EventArgs e)
        {
            calc_Price();
        }

        private void txt_GST_TextChanged(object sender, EventArgs e)
        {
            calc_Price();
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            using (SolidBrush b = new SolidBrush(dataGridView1.RowHeadersDefaultCellStyle.ForeColor))
            {
                //e.Graphics.DrawString((e.RowIndex + 1).ToString(), e.InheritedRowStyle.Font, b, e.RowBounds.Location.X + 10, e.RowBounds.Location.Y + 4);
                e.Graphics.DrawString((dataGridView1.Rows.Count - e.RowIndex).ToString(), e.InheritedRowStyle.Font, b, e.RowBounds.Location.X + 10, e.RowBounds.Location.Y + 4);
            }
        }

        private void txt_ARate_TextChanged(object sender, EventArgs e)
        {
           
            //calc_Price();
        }

        private void txt_ARate_Enter(object sender, EventArgs e)
        {
            edit_id = 1;
           
        }

        private void txt_AMargin_Enter(object sender, EventArgs e)
        {
            if (id == 0)
            {
                edit_id = 0;
                txt_AMarginrs.Text = "";
            }
        }

        private void txt_BMargin_Enter(object sender, EventArgs e)
        {
            if (id == 0)
            {
                edit_id = 0;
                txt_BMarginrs.Text = "";
            }
        }

        private void txt_CMargin_Enter(object sender, EventArgs e)
        {
            if (id == 0)
            {
                edit_id = 0;
                txt_CMarginrs.Text = "";
            }
        }

        private void txt_DMargin_Enter(object sender, EventArgs e)
        {
            if (id == 0)
            {
                edit_id = 0;
                txt_DMarginrs.Text = "";
            }
        }

        private void txt_MRP_TextChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    decimal mrp = 0m;
            //    decimal percent = 0m;
            //    if (txt_MRP.Text == "")
            //    {
            //        mrp = 0;
            //    }
            //    else
            //    {
            //        mrp = decimal.Parse(txt_MRP.Text);
            //    }
            //    if (textBox3.Text == "")
            //    {
            //        percent = 0;
            //    }
            //    else
            //    {
            //        percent = decimal.Parse(textBox3.Text);
            //    }

            //    txt_Purrate.Text = (mrp - ((mrp * percent) / 100)).ToString("0.00");
            //}
            //catch { }
        }

        private void ProductMaster_Paint(object sender, PaintEventArgs e)
        {
            ////e.Graphics.DrawRectangle(new Pen(Color.DarkGreen, 5), this.DisplayRectangle);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
            Purchase.Purchase obj = new Genuine_WS.Purchase.Purchase();
            obj.fetch_product();
        }

        private void txt_ARate_Leave(object sender, EventArgs e)
        {
            calc_amargin();
        }
        public void calc_amargin()
        {
            try
            {
                txt_AMargin.Text = (decimal.Parse((((100 * (decimal.Parse(txt_ARate.Text) - decimal.Parse(txt_Rate.Text))) / (decimal.Parse(txt_Rate.Text))).ToString()))).ToString();
            }
            catch { }
        }

        private void txt_BRate_Leave(object sender, EventArgs e)
        {
            calc_bmargin();
        }
        public void calc_bmargin()
        {
            try
            {
                txt_BMargin.Text = (decimal.Parse((((100 * (decimal.Parse(txt_BRate.Text) - decimal.Parse(txt_Rate.Text))) / (decimal.Parse(txt_Rate.Text))).ToString()))).ToString();
            }
            catch { }
        }

        private void txt_CRate_Leave(object sender, EventArgs e)
        {
            calc_cmargin();
        }
        public void calc_cmargin()
        {
            try
            {
                txt_CMargin.Text = (decimal.Parse((((100 * (decimal.Parse(txt_CRate.Text) - decimal.Parse(txt_Rate.Text))) / (decimal.Parse(txt_Rate.Text))).ToString()))).ToString();
            }
            catch { }
        }

        private void txt_DRate_Leave(object sender, EventArgs e)
        {
            calc_dmargin();
            insert();
        }
        public void calc_dmargin()
        {
            try
            {
                txt_DMargin.Text = (decimal.Parse((((100 * (decimal.Parse(txt_DRate.Text) - decimal.Parse(txt_Rate.Text))) / (decimal.Parse(txt_Rate.Text))).ToString()))).ToString();
            }
            catch { }
        }

        private void txt_AMarginrs_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                ReportData = dbfunction.getTable("pr_fetch_price '" + comboBox1.SelectedValue.ToString() + "'");
                oRpt = new Master.PriceList();

                try
                {
                    ExportOptions exportOpts = new ExportOptions();
                    DiskFileDestinationOptions diskOpts = new DiskFileDestinationOptions();

                    oRpt.Database.Tables[0].SetDataSource(ReportData);
                    ExportOptions CrExportOptions = default(ExportOptions);
                    DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
                    PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
                    CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(System.Configuration.ConfigurationSettings.AppSettings["FileSavePath_Print"].ToString(), "PriceList.pdf");
                    CrExportOptions = oRpt.ExportOptions;
                    var _with1 = CrExportOptions;
                    _with1.ExportDestinationType = ExportDestinationType.DiskFile;
                    _with1.ExportFormatType = ExportFormatType.PortableDocFormat;
                    _with1.DestinationOptions = CrDiskFileDestinationOptions;
                    _with1.FormatOptions = CrFormatTypeOptions;
                    oRpt.Export();
                    DialogResult result = MessageBox.Show("PDF Create and Save, If You Want Open Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(CrDiskFileDestinationOptions.DiskFileName);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error in Bill Creation, Contact Admin");
                }
            }
            catch { }
        }

        private void txt_GST_KeyPress(object sender, KeyPressEventArgs e)
        {
            //e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void cmb_Branch_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_record();
        }

        private void cmb_Category_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (cmb_Category.Text == "PURCHASE-PRICE")
            //{
                //groupBox1.Visible = false;
            //}
            //else
            //{
            //    groupBox1.Visible = true;
            //}
        }

        private void txt_Rate_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_Purrate_Leave(object sender, EventArgs e)
        {
            //groupBox1.Focus();
            //txt_Rate.Focus();
        }

        private void txt_Rate_Leave(object sender, EventArgs e)
        {
            txt_AMargin.Focus();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                string prod=dataGridView1.SelectedRows[0].Cells["Product"].Value.ToString();
                DialogResult rs = MessageBox.Show("Do you want to Create Group for Product-"+
                    prod.ToString(), " Press Yes", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (rs == DialogResult.Yes)
                {
                    if (dbfunction.pcproducts == null || dbfunction.pcproducts.IsDisposed == true)
                    {
                        dbfunction.pcproducts = new Piece_Products();
                    }
                    dbfunction.pcproducts.lbl_Product.Text = prod.ToString();
                    dbfunction.pcproducts.prodid = int.Parse(dataGridView1.SelectedRows[0].Cells["ID"].Value.ToString());
                    dbfunction.pcproducts.ShowDialog();
                    fetch_record();
                }
            }
            catch { }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            Master.Brand_Master obj = new Brand_Master();
            obj.ShowDialog();
            fetch_brand();
        }

        public void fetch_brand()
        {
            try
            {
                cmb_brand.DataSource = dbfunction.dt_brand;
                cmb_brand.DisplayMember = "Brand";
                cmb_brand.ValueMember = "Code";
                cmb_brand.SelectedValue = 0;
            }
            catch { }
        }

        public void fetch_group()
        {
            try
            {
                cmb_Group.DataSource = dbfunction.dt_group;
                cmb_Group.DisplayMember = "GroupName";
                cmb_Group.ValueMember = "Code";
                cmb_Group.SelectedValue = 0;
            }
            catch { }
        }

        private void cmb_brand_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (id == 0)
                {
                    DataTable dt = dbfunction.dt_brand.Select("Brand='" + cmb_brand.Text + "'").CopyToDataTable();
                    dt = dbfunction.getTable("select '" + dt.Rows[0]["Code"].ToString() + "'+right('0'+convert(varchar,isnull(max(convert(int,substring(pm_Code,3,100))),0)+1),2) from Product_Master where pm_brand='" + cmb_brand.Text
                        + "' and pm_branch='" + dbfunction.Branch + "'");
                    txt_Code.Text = dt.Rows[0][0].ToString();
                }
            }
            catch { }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Master.Group_Master obj = new Group_Master();
            obj.ShowDialog();
            fetch_group();
        }

        private void cmb_Group_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            dbfunction.ExportExcel(dataGridView1, "Product Details");
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            fetch_record();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Master.Product_Addition obj = new Product_Addition();
            obj.id = 0;
            //obj.cus_loadtype = Cus_Type.Text;
            obj.ShowDialog();
            fetch_record();
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                DialogResult result = MessageBox.Show("Do You Want to Delete Product Details Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (result == DialogResult.Yes)
                {
                    dbfunction.getTable("update product_master set pm_Status='D' where pm_ID='" + dataGridView1.SelectedRows[0].Cells["ID"].Value.ToString() + "'");
                    fetch_record();
                    search();
                }
            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            try
            {
                //DataTable dt = dbfunction.getTable("select convert(decimal(18,2),isnull(sum((STK_QtyIN/STK_PQtyIN)-(STK_QtyOUT/STK_PQtyOut)),0)) from Stock_Table where STK_Prodid='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                //if (decimal.Parse(dt.Rows[0][0].ToString()) > 0)
                //{
                //    MessageBox.Show("Sorry Product Have Stock Balance Qty " + dt.Rows[0][0].ToString(), "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //    return;
                //}
                DialogResult result = MessageBox.Show("Do You Want to Delete Product Details Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (result == DialogResult.Yes)
                {
                    string query = "";
                    for (int i = 0; i < dataGridView1.Rows.Count; i++)
                    {
                        try
                        {
                            if (int.Parse(dataGridView1.Rows[i].Cells["Delete"].Value.ToString()) == 1)
                            {
                                query += "update product_master set pm_Status='D' where pm_ID='" + dataGridView1.Rows[i].Cells["ID"].Value.ToString() + "' ";
                            }
                        }
                        catch { }
                    }
                    dbfunction.getTable(query);
                        //dbfunction.getTable("update product_master set pm_Status='D' where pm_ID='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                    fetch_record();
                    search();
                }
            }
            catch { }
        }

        private void cmb_Sticker_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            { 
            
            }
            catch { }
        }

        private void cmb_prodtype_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_record();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using Newtonsoft.Json.Linq;
using CrystalDecisions.CrystalReports.Engine;

namespace Genuine_WS.DC_Bills
{
    public partial class DC_Bills : Form
    {
        public DC_Bills()
        {
            InitializeComponent();
            tabControl1.Appearance = TabAppearance.FlatButtons;
            tabControl1.ItemSize = new Size(0, 1);
            tabControl1.SizeMode = TabSizeMode.Fixed;
            tabControl2.Appearance = TabAppearance.FlatButtons;
            tabControl2.ItemSize = new Size(0, 1);
            tabControl2.SizeMode = TabSizeMode.Fixed;
        }

        private void DC_Bills_Load(object sender, EventArgs e)
        {
            radioButton1.Checked = true;
            radioButton3.Checked = true;
            
            checkBox2.Checked = true;
            //dc_type.Text = "TO BRANCH";
            cmb_taxtype.Text = "Exclusive";
            dbfunction.DGVStyle(dataGridView5, "", "");
            dbfunction.DGVStyle(dataGridView1, "", "");
            dbfunction.DGVStyle(dgvproducts, "", "");
            dbfunction.DGVStyle(dataGridView2, "", "");
            dbfunction.DGVStyle(dataGridView3, "", "");
            dbfunction.DGVStyle(dataGridView4, "", "");
            dataGridView1.Columns[0].Width = 50;
            try
            {
                dc_billtype.DataSource = dbfunction.dt_Ref.Select("Group='Bill Type'").CopyToDataTable();
                dc_billtype.DisplayMember = "Name";
                dc_billtype.ValueMember = "Code";
                dc_billtype.SelectedIndex = 0;
            }
            catch { }
            try
            {
                rt_branch.DataSource = dbfunction.dt_subbranch.Select("Branch_Status='A'").CopyToDataTable();
                rt_branch.DisplayMember = "Branch_Code";
                rt_branch.ValueMember = "Branch_id";
                rt_branch.SelectedIndex = -1;
            }
            catch { }
            try
            {
                branch_rpt.DataSource = dbfunction.dt_subbranch.Select("Branch_Status='A'").CopyToDataTable();
                branch_rpt.DisplayMember = "Branch_Code";
                branch_rpt.ValueMember = "Branch_id";
                branch_rpt.SelectedIndex = 0;
            }
            catch { }
            load = true;
            try
            {
                dc_branchfm.DataSource = dbfunction.dt_subbranch.Select("Branch_Status='A'").CopyToDataTable();
                dc_branchfm.DisplayMember = "Branch_Code";
                dc_branchfm.ValueMember = "Branch_id";
                dc_branchfm.SelectedIndex = 0;
            }
            catch { }
            try
            {
                dc_branchto.DataSource = dbfunction.dt_allbranch.Select("Branch_Status='A'").CopyToDataTable();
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
            try
            {
                godown_rpt.DataSource = dbfunction.dt_godown.Select("Status='A'").CopyToDataTable();
                godown_rpt.DisplayMember = "Name";
                godown_rpt.ValueMember = "ID";
                godown_rpt.SelectedIndex = 0;
            }
            catch { }
            try
            {
                //rt_branchto.DataSource = dbfunction.dt_subbranch;
                //rt_branchto.DisplayMember = "Branch_Code";
                //rt_branchto.ValueMember = "Branch_id";
                //rt_branchto.SelectedIndex = -1;
            }
            catch { }
            FETCH_REPORT();
          
            fetch_uniqno();

            try
            {
                dt_dc = dbfunction.getTable("SELECT * FROM information_schema.columns where table_name='delivery_challan'");
                ins_query += "insert into delivery_challan (";
                for (int i = 0; i < dt_dc.Rows.Count - 1; i++)
                {
                    ins_query += dt_dc.Rows[i]["Column_Name"].ToString() + ",";
                }
                ins_query += dt_dc.Rows[dt_dc.Rows.Count - 1]["Column_Name"].ToString() + "";
                ins_query += ") Values ( ";

                for (int i = 0; i < dt_dc.Rows.Count - 1; i++)
                {
                    ins_query += "@" + dt_dc.Rows[i]["Column_Name"].ToString() + ",";
                }
                ins_query += "@" + dt_dc.Rows[dt_dc.Rows.Count - 1]["Column_Name"].ToString() + "";
                ins_query += " )";
            }
            catch { }
        }

        public void fetch_uniqno()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select 'DC'+convert(varchar,'" + dc_branchfm.SelectedValue.ToString() + "')+right('00'+convert(varchar,'" + 
                    dbfunction.userid + "'),2)+'/'+convert(varchar,isnull(max(convert(int,substring(dc_uniqueno,7,100))),0)+1) from delivery_challan where dc_branchfm='" + 
                    dc_branchfm.SelectedValue.ToString() + "'");
                dc_uniqueno.Text = dt.Rows[0][0].ToString();
            }
            catch { }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
            FETCH_REPORT();
            //this.Close();
        }

        private void dc_branchfm_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            add_row();
        }

        public void clear()
        {
            prod_id = 0;
            txt_Product.Text = "";
            txt_Rate.Text = "";
            txt_qty.Text = "";
            txt_Product.Focus();
        }

        public void add_row()
        {
            try
            {
                if (txt_qty.Text == "")
                {
                    txt_qty.Focus();
                    MessageBox.Show("Please Enter Valid Quantity", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                decimal rate = 0m;
                try
                {
                    rate = decimal.Parse(txt_Rate.Text);
                    if (cmb_taxtype.Text == "Inclusive")
                    {
                        rate = (rate * ((100) / (100 + gst + cess)));
                    }
                }
                catch
                {
                    MessageBox.Show("Please Enter Valid Rate Value", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txt_Rate.Focus();
                    return;
                }
                decimal qty = decimal.Parse(txt_qty.Text);
                decimal taxable = (rate*qty);
                decimal gstrs = (taxable*gst)/100;
                dataGridView1.Rows.Add();
                dataGridView1["SNo", str].Value = str + 1;
                dataGridView1["dc_prodid", str].Value = prod_id;
                dataGridView1["dc_product", str].Value = txt_Product.Text;
                dataGridView1["dc_qty", str].Value = qty.ToString("0.00");
                dataGridView1["dc_rate", str].Value = rate.ToString("0.00");
                dataGridView1["dc_taxable", str].Value = taxable.ToString("0.00");
                dataGridView1["dc_gst", str].Value = gst.ToString("0.00");
                dataGridView1["dc_gstrs", str].Value = gstrs.ToString("0.00");
                dataGridView1["dc_total", str].Value = (taxable+gstrs).ToString("0.00");
                dataGridView1["dc_uom", str].Value = dc_size.Text;//(taxable + gstrs).ToString("0.00");
                decimal pcs = 1;
                try
                {
                    pcs = decimal.Parse(dc_size.SelectedValue.ToString());
                }
                catch { }
                dataGridView1["dc_pcs", str].Value = pcs.ToString("0");//(taxable + gstrs).ToString("0.00");
                dataGridView1["dc_barcode", str].Value = serialno.ToString();
                str = str + 1;
                calc();
                clear();
            }
            catch { }
            load_product = false;
        }
        int str = 0;

        public void calc()
        {
            decimal tot = 0m;
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                tot += decimal.Parse(dataGridView1.Rows[i].Cells["dc_total"].Value.ToString());
            }
            vinLabel5.Text ="Bill Value : "+ tot.ToString("0.00");
        }

        public void fetch_product()
        {
            try
            {
                dgvproducts.DataSource = dbfunction.dt_salproduct;
                dgvproducts.Columns["ID"].Visible = false;
                dgvproducts.Columns["RateType"].Visible = false;
                dgvproducts.Columns["Product"].Width = 250;
                dgvproducts.Columns["Prod"].Visible = false;
                dgvproducts.Columns["PRate"].Visible = false;
                dgvproducts.Columns["pm_TName"].Visible = false;
                dgvproducts.Columns["GID"].Visible = false;
                dgvproducts.Columns["GDID"].Visible = false;
                dgvproducts.Columns["PC Stock"].Visible = false;
                dgvproducts.Columns["GoDown"].Visible = false;
                dgvproducts.Columns["GST%"].Visible = false;
                dgvproducts.Columns["PCS"].Visible = false;
            }
            catch { }
        }

        private void dc_product_TextChanged(object sender, EventArgs e)
        {
            try
            {
                //fetch_product();
                if (txt_Product.Text == "" || txt_Product.Text == "+" || txt_Product.Text == "-")
                {
                    //panel4.Visible = true;
                    (dgvproducts.DataSource as DataTable).DefaultView.RowFilter = "Product like '@'";
                    dgvproducts.Visible = false;
                }
                else
                {
                    dgvproducts.Visible = true;
                    dgvproducts.BringToFront();
                    (dgvproducts.DataSource as DataTable).DefaultView.RowFilter = "Product like '%" + txt_Product.Text + "%' or Code like '" + txt_Product.Text + "' or SerialNo like '" + txt_Product.Text + "%'";
                }
            }
            catch { }
        }

        private void DC_Bills_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
        }

        string uom = "";
        string serialno = "";
        public void Get_prod()
        {
            try
            {
                prod_id = int.Parse(dgvproducts.SelectedRows[0].Cells["pm_id"].Value.ToString());
                txt_Rate.Text = dgvproducts.SelectedRows[0].Cells["Price"].Value.ToString();
                gst = decimal.Parse(dgvproducts.SelectedRows[0].Cells["GST%"].Value.ToString());
                stock = decimal.Parse(dgvproducts.SelectedRows[0].Cells["Stock"].Value.ToString());
                pcstock = decimal.Parse(dgvproducts.SelectedRows[0].Cells["PC Stock"].Value.ToString());
                stock_status = dgvproducts.SelectedRows[0].Cells["Status"].Value.ToString();
                serialno = dgvproducts.SelectedRows[0].Cells["SerialNo"].Value.ToString();
                //uom = dgvproducts.SelectedRows[0].Cells["Size"].Value.ToString();
                try
                {
                    dc_size.DataSource = dbfunction.dt_fetchpieces.Select("id='" + prod_id.ToString() + "'").CopyToDataTable();
                    dc_size.DisplayMember = "uom";
                    dc_size.ValueMember = "pcs";
                    dc_size.SelectedIndex = 0;
                }
                catch { } 
                txt_Product.Text = dgvproducts.SelectedRows[0].Cells["Product"].Value.ToString();    
            }
            catch { }
        }
        decimal gst = 0m;
        decimal cess = 0m;

        int enterid = 0;
        int prod_id = 0;
        string barcode = "";
        private void dc_product_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    if (txt_Product.Text != "")
                    {
                        enterid = 0;
                        if ((dgvproducts.Rows.Count) > 0)
                        {
                            Get_prod();
                        }
                        else
                        {
                            barcode = txt_Product.Text;
                            txt_Product.Text = "";
                            (dgvproducts.DataSource as DataTable).DefaultView.RowFilter = "Code like '" + barcode.ToString() + "'";
                            if ((dgvproducts.Rows.Count) == 1)
                            {
                                Get_prod();
                            }
                            else
                            {
                                MessageBox.Show("Wrong Code or Product Name, Please Enter Product Name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                txt_Product.Focus();
                            }
                        }
                        dgvproducts.Visible = false;
                    }
                    else
                    {
                        if (enterid >= 2)
                        {
                            enterid = 0;
                        }
                        enterid += 1;
                        if (enterid == 2)
                        {
                            dc_vehicleno.Focus();
                        }
                    }
                }
                catch (Exception xe)
                {
                    Get_prod();
                }
            }
            if (e.KeyCode == Keys.Down)
            {
                try
                {
                    if (dgvproducts.Rows.Count >= 1)
                    {
                        dgvproducts.CurrentCell = dgvproducts.Rows[dgvproducts.SelectedRows[0].Index + 1].Cells[3];
                    }
                }
                catch (Exception ex)
                { }
            }
            if (e.KeyCode == Keys.Up)
            {
                try
                {
                    if (dgvproducts.Rows.Count >= 1)
                    {
                        dgvproducts.CurrentCell = dgvproducts.Rows[dgvproducts.SelectedRows[0].Index - 1].Cells[3];
                    }
                }
                catch (Exception ex)
                { }
            }
        }

        public bool load;
        private void dc_branchfm_SelectedValueChanged(object sender, EventArgs e)
        {
            if (load == true)
            {
                try
                {
                    dbfunction.load_salprod("", dc_branchfm.SelectedValue.ToString(), dc_date.Value.ToString("yyyyMMdd"), dc_billtype.SelectedValue.ToString());
                }
                catch { }
            }
        }

        private void txt_Rate_Enter(object sender, EventArgs e)
        {
            if (prod_id == 0)
            {
                txt_Product.Focus();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (dc_storeto.Text == dc_storefm.Text && dc_branchfm.Text == dc_branchto.Text)
                {
                    MessageBox.Show("Please Choose Alter Branch or GoDown Name and Continue", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string query = "";
                dbfunction.getTable("delete from delivery_challan where dc_uniqueno='" + dc_uniqueno.Text + "'");
                DataTable dt = dbfunction.getTable("select isnull(max(dc_id),0)+1 from delivery_challan");

                if (dc_no.Text == "")
                {
                    dc_no.Text = dc_uniqueno.Text.Substring(6, dc_uniqueno.Text.Length - 6);
                }
                int id = int.Parse(dt.Rows[0][0].ToString());
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    Cursor.Current = Cursors.WaitCursor;
                    JObject ob = new JObject();
                    ob["dc_id"] = id.ToString();
                    ob["dc_branchfm"] = dc_branchfm.SelectedValue.ToString();
                    ob["dc_branchto"] = dc_branchto.SelectedValue.ToString();
                    ob["dc_billtype"] = dc_billtype.SelectedValue.ToString();
                    ob["dc_no"] = dc_no.Text;
                    ob["dc_uniqueno"] = dc_uniqueno.Text;
                    ob["dc_date"] = dc_date.Value.ToString("dd-MMM-yyyy");
                    ob["dc_product"] = dataGridView1.Rows[i].Cells["dc_product"].Value.ToString();
                    ob["dc_prodid"] = dataGridView1.Rows[i].Cells["dc_prodid"].Value.ToString();
                    ob["dc_qty"] = dataGridView1.Rows[i].Cells["dc_qty"].Value.ToString();
                    ob["dc_rate"] = dataGridView1.Rows[i].Cells["dc_rate"].Value.ToString();
                    ob["dc_taxable"] = dataGridView1.Rows[i].Cells["dc_taxable"].Value.ToString();
                    ob["dc_gst"] = dataGridView1.Rows[i].Cells["dc_gst"].Value.ToString();
                    ob["dc_gstrs"] = dataGridView1.Rows[i].Cells["dc_gstrs"].Value.ToString();
                    ob["dc_total"] = dataGridView1.Rows[i].Cells["dc_total"].Value.ToString();
                    ob["dc_vehicleno"] = dc_vehicleno.Text;
                    ob["dc_transport"] = dc_transport.Text;
                    ob["dc_createdate"] = GITCONTROL.GitClass.getdate();
                    ob["dc_user"] = dbfunction.userid;
                    ob["dc_tbranch"] = dc_branchto.Text;
                    ob["dc_billmode"] = dc_billtype.Text;
                    ob["dc_status"] = "A";
                    //ob["dc_type"] = dc_type.Text;
                    ob["dc_fbranch"] = dc_branchfm.Text;
                    ob["dc_storefm"] = dc_storefm.Text;
                    ob["dc_storeto"] = dc_storeto.Text;
                    ob["dc_fstoreid"] = dc_storefm.SelectedValue.ToString();
                    ob["dc_tstoreid"] = dc_storeto.SelectedValue.ToString();
                    ob["dc_uom"] = dataGridView1.Rows[i].Cells["dc_uom"].Value.ToString();
                    ob["dc_pcs"] = (dataGridView1.Rows[i].Cells["dc_pcs"].Value.ToString());
                    try
                    {
                        ob["dc_barcode"] = (dataGridView1.Rows[i].Cells["dc_barcode"].Value.ToString());
                    }
                    catch { }
                    if (checkBox2.Checked == true)
                    {
                        ob["dc_recqty"] = dataGridView1.Rows[i].Cells["dc_qty"].Value.ToString();
                        ob["dc_updateby"] = "OWN UPDATE";
                        ob["dc_updatedt"] = GITCONTROL.GitClass.getdate();

                        Common.stock_table.ins_dc(int.Parse(dc_branchfm.SelectedValue.ToString()), int.Parse(dataGridView1.Rows[i].Cells["dc_prodid"].Value.ToString()),
                             decimal.Parse(dataGridView1.Rows[i].Cells["dc_qty"].Value.ToString()), dc_date.Value.ToString("yyyyMMdd"), dc_uniqueno.Text, 0, "D",
                             id.ToString(), int.Parse(dc_branchto.SelectedValue.ToString()), int.Parse(dc_storefm.SelectedValue.ToString()), int.Parse(dc_storeto.SelectedValue.ToString()),
                             int.Parse(dataGridView1.Rows[i].Cells["dc_pcs"].Value.ToString()), dc_uniqueno.Text, dataGridView1.Rows[i].Cells["dc_uom"].Value.ToString(), dataGridView1.Rows[i].Cells["dc_barcode"].Value.ToString(), 0, "");
                    }
                    Post_ins(ob);
                    id += 1;
                }
                str = 0;
                MessageBox.Show("Delivery Challan Generated Successfully", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                print_pdf();
                new_bill();
                tabControl1.SelectedIndex = 0;
                FETCH_REPORT();
            }
            catch { }
        }

        public void print_pdf()
        {
            try
            {
                string s = "Pr_fetch_billprint_DC 0,'" + dc_uniqueno.Text + "',1,'A','',1";//"select dc_product as Product,dc_qty as Qty,dc_uniqueno as Invoice,convert(varchar,dc_date,104) as Date,dc_tbranch as Customer from delivery_challan where dc_uniqueno='" + dc_uniqueno.Text + "'";
                ReportDocument oRpt = new ReportDocument();
                //orpt = new DC_Print();
                oRpt = new DC_BillFormat_1();
                try
                {
                    DataTable ReportData = dbfunction.dt_subbranch.Select("Branch_id='" + dc_branchfm.SelectedValue.ToString() + "'").CopyToDataTable();
                    //int amount = int.Parse(decimal.Parse(txt_NetAmt.Text).ToString("0"));
                    //oRpt.DataDefinition.FormulaFields["amount_words"].Text = "'" + NumbersToWords(amount) + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Name"].Text = "'" + ReportData.Rows[0]["Branch_Name"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Phone"].Text = "'" + ReportData.Rows[0]["Branch_Phone1"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + ReportData.Rows[0]["Branch_Address1"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Addr2"].Text = "'" + ReportData.Rows[0]["Branch_Address2"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_GSTIN"].Text = "'" + ReportData.Rows[0]["Branch_GSTNo"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Email"].Text = "'" + ReportData.Rows[0]["Branch_Email"].ToString() + "'";
                    //oRpt.DataDefinition.FormulaFields["Branch_License"].Text = "'" + ReportData.Rows[0]["BTerms2"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["bank"].Text = "'" + ReportData.Rows[0]["Branch_Bank"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["accno"].Text = "'" + ReportData.Rows[0]["Branch_AccNo"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["ifsc"].Text = "'" + ReportData.Rows[0]["Branch_IFSC"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch"].Text = "'" + ReportData.Rows[0]["Branch_bBranch"].ToString() + "'";
                }
                catch { }
                //orpt.DataDefinition.FormulaFields["Name"].Text = '"' + dc_branchfm.Text + '"';
                dbfunction.BillCopies(dc_uniqueno.Text, s, oRpt, dbfunction.FilePath_Print, "V");
            }
            catch { }
        }

        public void new_bill()
        {
            try
            {
                load_product = true;
                str = 0;
                dc_date.Value = DateTime.Parse(DateTime.Now.ToString());
                dc_vehicleno.Text = "";
                dc_transport.Text = "";
                dc_no.Text = "";
                dc_branchfm.Focus();
                dataGridView1.Rows.Clear();
                fetch_uniqno();
            }
            catch { }
        }

        public DataTable dt_dc = new DataTable();
        string ins_query = "";

        public string Post_ins(JObject jsonData)
        {
            var json = jsonData;
            string ID = isnull((string)json["ID"], "0");
            string pur_id = isnull((string)json["ID"], "0");
            string pur_date = isnull((string)json["pur_date"], "");
            string pur_recdate = isnull((string)json["pur_recdate"], "");

            //DataTable dt = dbfunction.getTable("SELECT * FROM information_schema.columns where table_name='delivery_challan'");
            string Query = "";

           
            SqlConnection con = new SqlConnection(dbfunction.connection);
            try
            {
                con.Open();
                SqlCommand com = new SqlCommand();
                com.Connection = con;
                com.CommandType = CommandType.Text;
                com.CommandText = ins_query;

                for (int i = 0; i < dt_dc.Rows.Count; i++)
                {
                    string DF_value = "";
                    if (dt_dc.Rows[i]["Data_Type"].ToString().ToUpper().Equals("VARCHAR") || dt_dc.Rows[i]["Data_Type"].ToString().ToUpper().Equals("NVARCHAR") || dt_dc.Rows[i]["Data_Type"].ToString().ToUpper().Equals("CHAR") || dt_dc.Rows[i]["Data_Type"].ToString().ToUpper().Equals("NCHAR"))
                    {
                        DF_value = "";
                    }
                    else if (dt_dc.Rows[i]["Data_Type"].ToString().ToUpper().Equals("DECIMAL") || dt_dc.Rows[i]["Data_Type"].ToString().ToUpper().Equals("FLOAT") || dt_dc.Rows[i]["Data_Type"].ToString().ToUpper().Equals("NUMERIC"))
                    {
                        DF_value = "0";
                    }
                    else
                        DF_value = "";

                    string Column = dt_dc.Rows[i]["Column_Name"].ToString().ToLower();

                    com.Parameters.Add("@" + dt_dc.Rows[i]["Column_Name"].ToString(), SqlDbType.VarChar).Value = isnull((string)json[Column], DF_value);//isnull(json[dt.Rows[i]["Column_Name"].ToString()], DF_value);
                }

                com.ExecuteNonQuery();
                com.Connection.Close(); 
                return "True";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message);
                return ex.Message;
                
            }
        }
        string error = "";

        public static string isnull(object data, string d1)
        {
            if (data == null)
            {
                return d1;
            }
            else
            {
                return data.ToString();
            }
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
                        txt_Product.Focus();
                    }
                    calc();
                }
                catch { }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FETCH_REPORT();
            tabControl1.SelectedIndex = 0;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;
            load_product = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            FETCH_REPORT();
        }

        public void FETCH_REPORT()
        {
            if (load)
            {
                string condt = " and dc_recqty=dc_qty";
                if (radioButton3.Checked == true)
                {
                    condt = " and dc_recqty!=dc_qty";
                }
                try
                {
                    DataTable dt = dbfunction.getTable("select dc_uniqueno as [Unique No],convert(varchar,dc_date,104) as Date,dc_tbranch as [To Branch],dc_storeto as [Store],dc_billmode as BillMode," +
                        "isnull(sum(dc_qty),0) as Qty,isnull(sum(dc_recqty),0) as [Qty Moved],isnull(sum(dc_taxable),0) as [Taxable Val],isnull(sum(dc_gst),0) as GST,isnull(sum(dc_total),0) as Total from delivery_challan " +
                        "where dc_branchfm='" + branch_rpt.SelectedValue.ToString() + "' and dc_fstoreid='" + godown_rpt.SelectedValue.ToString() + "' and convert(varchar,dc_date,112) between '" + dateTimePicker1.Value.ToString("yyyyMMdd") + "' and '" +
                        dateTimePicker2.Value.ToString("yyyyMMdd") + "' " + condt + " group by dc_uniqueno,convert(varchar,dc_date,104),convert(varchar,dc_date,112),dc_storeto,dc_tbranch,dc_billmode order by convert(varchar,dc_date,112),dc_uniqueno");
                    dataGridView2.DataSource = dt;
                    dataGridView2.Columns["BillMode"].Visible = false;
                    dataGridView2.Columns["GST"].Visible = false;
                    dataGridView2.Columns["Taxable Val"].Visible = false;
                    dataGridView2.Columns[0].Width = 50;
                }
                catch { }
                try
                {
                    DataTable dt = dbfunction.getTable("select dc_uniqueno as [Unique No],convert(varchar,dc_date,104) as Date,dc_fbranch as [From Branch],dc_storefm as [Store From],DCQty,[Qty Moved],[Pending Qty] from (" +
                        "select dc_uniqueno,dc_date,dc_fbranch,isnull(sum(dc_qty),0) as DCQty,isnull(sum(dc_recqty),0) as [Qty Moved],isnull(sum(dc_qty),0)-isnull(sum(dc_recqty),0) as [Pending Qty],dc_storefm from delivery_challan " +
                        "where dc_branchto='" + branch_rpt.SelectedValue.ToString() + "' and dc_tstoreid='" + godown_rpt.SelectedValue.ToString() + "' " + condt + " group by dc_uniqueno,dc_date,dc_fbranch,dc_storefm) as x order by convert(varchar,dc_date,112),dc_uniqueno");
                    dataGridView5.DataSource = dt;
                    dataGridView5.Columns[0].Width = 50; 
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
            try
            {
                decimal tot_qty = 0m;
                for (int i = 0; i < dataGridView5.Rows.Count; i++)
                {
                    tot_qty += decimal.Parse(dataGridView5.Rows[i].Cells["Pending Qty"].Value.ToString());
                }
                gitTextBox3.Text = tot_qty.ToString("0.00");              
            }
            catch { }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                try
                {
                    if (decimal.Parse(dataGridView2.Rows[e.RowIndex].Cells["Qty Moved"].Value.ToString()) > 0)
                    {
                         DialogResult Dr = MessageBox.Show("Do you sure want to Cancel Transferred Items and Edit Bill, Press Yes", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                         if (Dr == DialogResult.Yes)
                         {
                             dbfunction.getTable("delete from stock_table where stk_tstatus='D' and stk_invno='" + dataGridView2.Rows[e.RowIndex].Cells["Unique No"].Value.ToString() + "'");
                             dbfunction.getTable("update delivery_challan set dc_recqty=0 where dc_uniqueno='" + dataGridView2.Rows[e.RowIndex].Cells["Unique No"].Value.ToString() + "'");
                         }
                         else
                         {
                             return;
                         }
                        //MessageBox.Show("Sorry Already DC Stock Moved to the Store", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    //else
                    {
                        dc_branchfm.Text = branch_rpt.Text;
                        dc_uniqueno.Text = dataGridView2.Rows[e.RowIndex].Cells["Unique No"].Value.ToString();
                        dold_detail = dbfunction.getTable("select * from delivery_challan where dc_uniqueno='" + dc_uniqueno.Text + "'");
                        dc_no.Text = dold_detail.Rows[0]["dc_no"].ToString();
                        dc_branchto.SelectedValue = int.Parse(dold_detail.Rows[0]["dc_branchto"].ToString());
                        dc_billtype.Text = dold_detail.Rows[0]["dc_billmode"].ToString();
                        dc_date.Value = DateTime.Parse(dold_detail.Rows[0]["dc_date"].ToString());
                        dc_vehicleno.Text = dold_detail.Rows[0]["dc_vehicleno"].ToString();
                        dc_transport.Text = dold_detail.Rows[0]["dc_transport"].ToString();
                        dc_storefm.Text = dold_detail.Rows[0]["dc_storefm"].ToString();
                        dc_storeto.Text = dold_detail.Rows[0]["dc_storeto"].ToString();
                        //dc_type.Text = dold_detail.Rows[0]["dc_type"].ToString();
                        try
                        {
                            dataGridView1.Rows.Clear();
                            str = 0;
                            for (int i = 0; i < dold_detail.Rows.Count; i++)
                            {
                                decimal rate = decimal.Parse(dold_detail.Rows[i]["dc_rate"].ToString());
                                decimal qty = decimal.Parse(dold_detail.Rows[i]["dc_qty"].ToString());
                                gst = decimal.Parse(dold_detail.Rows[i]["dc_gst"].ToString());
                                decimal taxable = (rate * qty);
                                decimal gstrs = (taxable * gst) / 100;
                                dataGridView1.Rows.Add();
                                dataGridView1["SNo", str].Value = str + 1;
                                dataGridView1["dc_prodid", str].Value = dold_detail.Rows[i]["dc_prodid"].ToString();
                                dataGridView1["dc_product", str].Value = dold_detail.Rows[i]["dc_product"].ToString();
                                dataGridView1["dc_qty", str].Value = qty.ToString("0.00");
                                dataGridView1["dc_rate", str].Value = rate.ToString("0.00");
                                dataGridView1["dc_taxable", str].Value = taxable.ToString("0.00");
                                dataGridView1["dc_gst", str].Value = gst.ToString("0.00");
                                dataGridView1["dc_gstrs", str].Value = gstrs.ToString("0.00");
                                dataGridView1["dc_total", str].Value = (taxable + gstrs).ToString("0.00");
                                dataGridView1["dc_uom", str].Value = dold_detail.Rows[i]["dc_uom"].ToString();
                                dataGridView1["dc_pcs", str].Value = dold_detail.Rows[i]["dc_pcs"].ToString();
                                dataGridView1["dc_barcode", str].Value = dold_detail.Rows[i]["dc_barcode"].ToString();
                                str = str + 1;
                            }
                            calc();
                        }
                        catch { }
                        tabControl1.SelectedIndex = 1;
                    }
                }
                catch { }
            }
        }

        public DataTable dold_detail = new DataTable();

        private void cmb_branch_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (load == true)
            {
                FETCH_REPORT();
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
            //tabControl1.SelectedIndex = 0;
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            FETCH_REPORT();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            dbfunction.ExportExcel(dataGridView2, "DC Report");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            GITCONTROL.GitClass1.Title = "DC REPORT";
            //GITCONTROL.GitClass1._Print_landscape = true;
            GITCONTROL.GitClass.PDF_Page_Orentation = "portrait";
            GITCONTROL.GitClass.Total_Row = "Total Rows : " + (dataGridView1.Rows.Count).ToString();
            GITCONTROL.GitClass1.ExportPDF(dataGridView1, "DC_Report.pdf");
        }

        private void button9_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 2;
        }

        private void rt_uniqueno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                fetch_dcrpt();
            }
        }

        int branchto = 0;
        public void fetch_dcrpt()
        {
            try
            {
                load = false;
                DataTable dt = dbfunction.getTable("select dc_tbranch,branch_code,dc_branchfm,dc_branchto,dc_prodid,dc_id as ID,dc_product as Product,dc_qty as [DC Qty],dc_uom as UOM,dc_pcs,isnull(dc_recqty,0) as RecQty,(dc_qty-isnull(dc_recqty,0)) as Balance,'' as [Rec Qty], " +
                    "dc_fstoreid,dc_tstoreid,dc_barcode as Barcode from delivery_challan left outer join branch_master on branch_id=dc_branchfm where dc_uniqueno='" + rt_uniqueno.Text + "' order by dc_id asc");
                dataGridView3.DataSource = dt;
                dataGridView3.Columns["ID"].Visible = false;
                dataGridView3.Columns["dc_branchfm"].Visible = false;
                dataGridView3.Columns["dc_pcs"].Visible = false;
                dataGridView3.Columns["dc_tbranch"].Visible = false;
                dataGridView3.Columns["dc_prodid"].Visible = false;
                dataGridView3.Columns["dc_branchto"].Visible = false;
                dataGridView3.Columns["dc_fstoreid"].Visible = false;
                dataGridView3.Columns["dc_tstoreid"].Visible = false;
                rt_branchto.Text = dt.Rows[0]["dc_tbranch"].ToString();
                rt_branch.Text = dt.Rows[0]["branch_code"].ToString();
                branchto = int.Parse(dt.Rows[0]["dc_branchto"].ToString());
                rt_totqty.Text = dt.Compute("Sum([DC Qty])", "").ToString();
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.getTable("select dc_id as ID,dc_product as Product,isnull(dc_recqty,0) as Qty from delivery_challan where dc_uniqueno='" +
                    rt_uniqueno.Text + "' and isnull(dc_recqty,0)>0 order by dc_id asc");
                dataGridView4.DataSource = dt;
                dataGridView4.Columns[0].Width = 50;
                dataGridView4.Columns["ID"].Visible = false;
                rt_recqty.Text = dt.Compute("Sum(Qty)", "").ToString();
                rt_balqty.Text = (decimal.Parse(rt_totqty.Text) - decimal.Parse(rt_recqty.Text)).ToString("0.00");
            }
            catch { }
            load = true;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < dataGridView3.Rows.Count; i++)
                {
                    if (checkBox1.Checked == true)
                    {
                        dataGridView3.Rows[i].Cells["Select"].Value = 1;
                        dataGridView3.Rows[i].Cells["Rec Qty"].Value = dataGridView3.Rows[i].Cells["Balance"].Value.ToString();
                    }
                    else
                    {
                        dataGridView3.Rows[i].Cells["Select"].Value = 0;
                        dataGridView3.Rows[i].Cells["Rec Qty"].Value = "";
                    }
                }
            }
            catch { }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
            FETCH_REPORT();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            dbfunction.ExportExcel(dataGridView4, "DC Collected");
        }

        private void button14_Click(object sender, EventArgs e)
        {

        }

        private void button16_Click(object sender, EventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "";
                for (int i = 0; i < dataGridView3.Rows.Count; i++)
                {
                    try
                    {
                        if (int.Parse(dataGridView3.Rows[i].Cells["Select"].Value.ToString()) == 1)
                        {
                            query += "update delivery_challan set dc_recqty+='" + dataGridView3.Rows[i].Cells["Rec Qty"].Value.ToString() + "' where dc_id='" + dataGridView3.Rows[i].Cells["ID"].Value.ToString() + "'";
                            Common.stock_table.ins_dc(int.Parse(rt_branch.SelectedValue.ToString()), int.Parse(dataGridView3.Rows[i].Cells["dc_prodid"].Value.ToString()),
                                decimal.Parse(dataGridView3.Rows[i].Cells["Rec Qty"].Value.ToString()), rt_date.Value.ToString("yyyyMMdd"), rt_uniqueno.Text, 0, "D",
                                dataGridView3.Rows[i].Cells["ID"].Value.ToString(), branchto, int.Parse(dataGridView3.Rows[i].Cells["dc_fstoreid"].Value.ToString()),
                                int.Parse(dataGridView3.Rows[i].Cells["dc_tstoreid"].Value.ToString()), 1, rt_uniqueno.Text, dataGridView3.Rows[i].Cells["UOM"].Value.ToString(), dataGridView3.Rows[i].Cells["Barcode"].Value.ToString(), 0,"");
                        }
                    }
                    catch(Exception xe) { }
                }
                dbfunction.getTable(query);
                fetch_dcrpt();
                checkBox1.Checked = true;
            }
            catch { }
        }

        private void dataGridView3_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (decimal.Parse(dataGridView3.Rows[e.RowIndex].Cells["Balance"].Value.ToString()) < decimal.Parse(dataGridView3.Rows[e.RowIndex].Cells["Rec Qty"].Value.ToString()))
                {
                    MessageBox.Show("Please Enter Valid Received Qty from Main Branch", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dataGridView3.Rows[e.RowIndex].Cells["Rec Qty"].Value = "";
                }
            }
            catch { }
        }

        private void dataGridView4_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
             DialogResult Dr = MessageBox.Show("Are you sure want to Delete ", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
             if (Dr == DialogResult.OK)
             {
                 try
                 {
                     dbfunction.getTable("update delivery_challan set dc_recqty=0 where dc_id='" + dataGridView4.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                     //dbfunction.getTable("delete from stock_table where stk_tstatus='D' and stk_tid='" + dataGridView4.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                     Common.stock_table.del_stk("D", dataGridView4.Rows[e.RowIndex].Cells["ID"].Value.ToString());
                     fetch_dcrpt();
                 }
                 catch { }
             }
        }

        private void rt_branch_SelectedIndexChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    DataTable dt = dbfunction.getTable("select * from Branch_Master where Branch_Status='A' and Branch_Subid='" + dbfunction.Branch
            //        + "' and branch_id!='" + rt_branch.SelectedValue.ToString() + "'");
            //    rt_branchto.DataSource = dt;
            //    rt_branchto.DisplayMember = "Branch_Code";
            //    rt_branchto.ValueMember = "Branch_id";
            //    rt_branchto.SelectedIndex = 0;
            //}
            //catch { }
        }

        private void rt_uniqueno_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void rt_branchto_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void panel15_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView5_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                rt_uniqueno.Text = dataGridView5.Rows[e.RowIndex].Cells["Unique No"].Value.ToString();
                tabControl1.SelectedIndex = 2;
                fetch_dcrpt();
            }
        }

        private void dc_btype_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_branchto();
        }

        public void fetch_branchto()
        {
            try
            {
                //DataTable dt = new DataTable();
                //if (dc_type.Text == "TO BRANCH")
                //{
                //    dt = dbfunction.getTable("select * from Branch_Master where Branch_Status='A' and Branch_Subid='" + dbfunction.Branch
                //            + "' and branch_id!='" + dc_branchfm.SelectedValue.ToString() + "'");
                //    dc_branchto.DataSource = dt;
                //    dc_branchto.DisplayMember = "Branch_Code";
                //    dc_branchto.ValueMember = "Branch_id";
                //    dc_branchto.SelectedIndex = -1;
                //}
                //else
                //{
                //    dt = dbfunction.dt_godown.Select("Status='A'").CopyToDataTable();
                //    dc_branchto.DataSource = dt;
                //    dc_branchto.DisplayMember = "Name";
                //    dc_branchto.ValueMember = "ID";
                //    dc_branchto.SelectedIndex = -1;

                //}
                //load = true;
                fetch_uniqno();

            }
            catch { }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        decimal stock = 0m;
        decimal pcstock = 0m;
        string stock_status = "";
        private void txt_Product_Enter(object sender, EventArgs e)
        {
            try
            {
                if (load_product)
                {
                    DataTable dt = dbfunction.getTable("pr_fetch_stockproduct 'O','" + dbfunction.Branch + "','" + dc_branchfm.SelectedValue.ToString() + "','" +
                                  dc_billtype.SelectedValue.ToString() + "','" + dc_storefm.SelectedValue.ToString() + "'");
                    dgvproducts.DataSource = dt;
                    dgvproducts.Columns["pm_id"].Visible = false;
                    dgvproducts.Columns["pcs"].Visible = false;
                    dgvproducts.Columns["Price"].Visible = false;
                    dgvproducts.Columns["GST%"].Visible = false;
                    dgvproducts.Columns["Stock"].Visible = false;
                    dgvproducts.Columns["PC Stock"].Visible = false;
                    dgvproducts.Columns["Status"].Visible = false;
                    dgvproducts.Columns["Product"].Width = 200;
                    this.dgvproducts.Columns["Box Stock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    this.dgvproducts.Columns["PCS Stock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
            catch { }
        }

        decimal sal_pcqty = 1;
        private void txt_qty_TextChanged(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    if (stock_status == "STOCK")
                    {
                        if (sal_pcqty == 1)
                        {
                            if (decimal.Parse(txt_qty.Text) > stock)
                            {
                                MessageBox.Show("Enter Minimum Qty then Stock Qty", "Stock Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                txt_qty.Text = "";
                            }
                        }
                        else
                        {
                            if (decimal.Parse(txt_qty.Text) > (sal_pcqty * stock) + pcstock)
                            {
                                MessageBox.Show("Enter Minimum Qty then Stock Qty", "Stock Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                txt_qty.Text = "";
                            }
                        }
                    }
                }
                catch { }
            }
            catch { }
        }

        private void dc_size_Leave(object sender, EventArgs e)
        {
            try
            {
                sal_pcqty = 1;
                try
                {
                    sal_pcqty = decimal.Parse(dc_size.SelectedValue.ToString());
                }
                catch { }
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
                //query=""
                }
                (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = query.ToString();
                (dataGridView5.DataSource as DataTable).DefaultView.RowFilter = query.ToString();
                calc_rep();
            }
            catch { }
        }

        private void godown_rpt_SelectedIndexChanged(object sender, EventArgs e)
        {
            FETCH_REPORT();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
            {
                tabControl2.SelectedIndex = 0;
            }
            if (radioButton2.Checked == true)
            {
                tabControl2.SelectedIndex = 1;
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            FETCH_REPORT();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tabControl2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        public bool load_product;
        private void dc_storeto_SelectedIndexChanged(object sender, EventArgs e)
        {
            load_product = true;
        }
    }
}

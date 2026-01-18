using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
using System.Data.SqlClient;

namespace Genuine_WS.Issue_Entry
{
    public partial class Issue_Entry : Form
    {
        public Issue_Entry()
        {
            InitializeComponent();
            tabControl1.Appearance = TabAppearance.FlatButtons;
            tabControl1.ItemSize = new Size(0, 1);
            tabControl1.SizeMode = TabSizeMode.Fixed;
            tabControl2.Appearance = TabAppearance.FlatButtons;
            tabControl2.ItemSize = new Size(0, 1);
            tabControl2.SizeMode = TabSizeMode.Fixed;
            dbfunction.DGVStyle(dataGridView1, "", "");
            dbfunction.DGVStyle(dataGridView2, "", "");
            dbfunction.DGVStyle(dgvproducts, "", "");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            fetch_report();
        }

        public bool load;
        private void Issue_Entry_Load(object sender, EventArgs e)
        {
            try
            {
                branch_rpt.DataSource = dbfunction.dt_subbranch.Select("Branch_Status='A'").CopyToDataTable();
                branch_rpt.DisplayMember = "Branch_Code";
                branch_rpt.ValueMember = "Branch_id";
                branch_rpt.SelectedIndex = 0;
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
                ie_billtype.DataSource = dbfunction.dt_Ref.Select("Group='Bill Type'").CopyToDataTable();
                ie_billtype.DisplayMember = "Name";
                ie_billtype.ValueMember = "Code";
                ie_billtype.SelectedIndex = 0;
            }
            catch { }
            try
            {
                ie_branch.DataSource = dbfunction.dt_subbranch.Select("Branch_Status='A'").CopyToDataTable();
                ie_branch.DisplayMember = "Branch_Code";
                ie_branch.ValueMember = "Branch_id";
                ie_branch.SelectedIndex = 0;
            }
            catch { }
            try
            {
                ie_godown.DataSource = dbfunction.dt_godown.Select("Status='A'").CopyToDataTable();
                ie_godown.DisplayMember = "Name";
                ie_godown.ValueMember = "ID";
                ie_godown.SelectedIndex = 0;
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.getTable("select distinct ie_receiveby from issue_entry where ie_status='"+ie_status.ToString()+"'");
                ie_receiveby.DataSource = dt;
                ie_receiveby.DisplayMember = "ie_receiveby";
                ie_receiveby.ValueMember = "ie_receiveby";
                ie_receiveby.SelectedIndex = 0;
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.getTable("select distinct ie_distributeby from issue_entry where ie_status='" + ie_status.ToString() + "'");
                ie_distributeby.DataSource = dt;
                ie_distributeby.DisplayMember = "ie_distributeby";
                ie_distributeby.ValueMember = "ie_distributeby";
                ie_distributeby.SelectedIndex = 0;
            }
            catch { }
            load = true;
            fetch_report();
            fetch_uniqno();
            try
            {
                dt_dc = dbfunction.getTable("SELECT * FROM information_schema.columns where table_name='issue_entry'");
                ins_query += "insert into issue_entry (";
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
                DataTable dt = dbfunction.getTable("select '" + ie_status.ToString() + "'+convert(varchar,'" + ie_branch.SelectedValue.ToString() + "')+right('00'+convert(varchar,'" +
                    dbfunction.userid + "'),2)+'/'+convert(varchar,isnull(max(convert(int,substring(ie_uniqueno,7,100))),0)+1) from issue_entry where ie_branch='" +
                    ie_branch.SelectedValue.ToString() + "' and ie_status='" + ie_status.ToString() + "'");
                ie_uniqueno.Text = dt.Rows[0][0].ToString();
            }
            catch { }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;
        }

        public string ie_status = "IE";
        public void fetch_report()
        {
            try
            {
                if (load == true)
                {
                    string query = "select ie_uniqueno as UniqueNo,convert(varchar,ie_date,104) as Date,isnull(sum(ie_qty),0) as Qty,convert(decimal(18,2),isnull(sum(ie_qty*ie_rate),0)) as Value,ie_receiveby as ReceiveBy,ie_distributeby as DistributeBy,ie_createby as CreateBy from issue_entry";
                    query += " where ie_status='" + ie_status.ToString() + "' and convert(varchar,ie_date,112) between '" + dateTimePicker1.Value.ToString("yyyyMMdd") + "' and '" + dateTimePicker1.Value.ToString("yyyyMMdd") + "'";
                    query += " and ie_branch='" + branch_rpt.SelectedValue.ToString() + "' and ie_godown ='" + godown_rpt.SelectedValue.ToString() + "'";
                    query += " group by convert(varchar,ie_date,112),convert(varchar,ie_date,104),ie_uniqueno,ie_receiveby,ie_distributeby,ie_createby";
                    query += " order by convert(varchar,ie_date,112),ie_uniqueno asc";
                    DataTable dt = dbfunction.getTable(query);
                    dataGridView2.DataSource = dt;
                    dataGridView2.Columns[0].Width = 50;
                    decimal tot = 0m;
                    decimal tot_qty = 0m;
                    for (int i = 0; i < dataGridView2.Rows.Count; i++)
                    {
                        tot += decimal.Parse(dataGridView2.Rows[i].Cells["Value"].Value.ToString());
                        tot_qty += decimal.Parse(dataGridView2.Rows[i].Cells["Qty"].Value.ToString());
                    }
                    gitTextBox1.Text = tot.ToString("0.00");
                    gitTextBox2.Text = tot_qty.ToString("0.00");
                }
            }
            catch { }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }

        private void txt_Product_TextChanged(object sender, EventArgs e)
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

        private void txt_Product_Enter(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_stockproduct 'O','" + dbfunction.Branch + "','" + ie_branch.SelectedValue.ToString() + "','" +
                              ie_billtype.SelectedValue.ToString() + "','" + ie_godown.SelectedValue.ToString() + "'");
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
            catch { }
        }

        private void txt_Product_KeyDown(object sender, KeyEventArgs e)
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
        decimal stock = 0m;
        decimal pcstock = 0m;
        string stock_status = "";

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
                }
                catch
                {
                    MessageBox.Show("Please Enter Valid Rate Value", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txt_Rate.Focus();
                    return;
                }
                decimal qty = decimal.Parse(txt_qty.Text);
                decimal taxable = (rate * qty);
                decimal gstrs = (taxable * gst) / 100;
                dataGridView1.Rows.Add();
                dataGridView1["SNo", str].Value = str + 1;
                dataGridView1["ie_prodid", str].Value = prod_id;
                dataGridView1["ie_product", str].Value = txt_Product.Text;
                dataGridView1["ie_qty", str].Value = qty.ToString("0.00");
                dataGridView1["ie_rate", str].Value = rate.ToString("0.00");
                dataGridView1["ie_total", str].Value = (qty * rate).ToString("0.00");
                dataGridView1["ie_uom", str].Value = dc_size.Text;//(taxable + gstrs).ToString("0.00");
                int pcs = 1;
                try
                {
                    pcs = int.Parse(dc_size.SelectedValue.ToString());
                }
                catch { }
                dataGridView1["ie_pcs", str].Value = pcs.ToString();//(taxable + gstrs).ToString("0.00");
                dataGridView1["ie_barcode", str].Value = serialno.ToString();
                str = str + 1;
                calc();
                clear();
            }
            catch { }
        }
        int str = 0;

        public void calc()
        {
            decimal tot = 0m;
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                tot += decimal.Parse(dataGridView1.Rows[i].Cells["ie_total"].Value.ToString());
            }
            vinLabel5.Text = "Value : " + tot.ToString("0.00");
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Issue_Entry_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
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

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string query = " delete from issue_entry where ie_uniqueno='" + ie_uniqueno.Text + "' ";
                query += " delete from stock_table where stk_uniqid='" + ie_uniqueno.Text + "' and stk_tstatus='" + ie_status.Substring(1, 1) + "'";
                query += " select isnull(max(ie_id),0)+1 from issue_entry";
                //dbfunction.getTable(query);
                DataTable dt = dbfunction.getTable(query);
                int id = int.Parse(dt.Rows[0][0].ToString());
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    Cursor.Current = Cursors.WaitCursor;
                    JObject ob = new JObject();
                    ob["ie_id"] = id.ToString();
                    //ob["ie_branchfm"] = dc_branchfm.SelectedValue.ToString();
                    //ob["ie_billtype"] = dc_billtype.SelectedValue.ToString();
                    ob["ie_no"] = dc_no.Text;
                    ob["ie_uniqueno"] = ie_uniqueno.Text;
                    ob["ie_date"] = ie_date.Value.ToString("dd-MMM-yyyy");
                    ob["ie_product"] = dataGridView1.Rows[i].Cells["ie_product"].Value.ToString();
                    ob["ie_prodid"] = dataGridView1.Rows[i].Cells["ie_prodid"].Value.ToString();
                    ob["ie_qty"] = dataGridView1.Rows[i].Cells["ie_qty"].Value.ToString();
                    ob["ie_rate"] = dataGridView1.Rows[i].Cells["ie_rate"].Value.ToString();
                    ob["ie_total"] = dataGridView1.Rows[i].Cells["ie_total"].Value.ToString();
                    ob["ie_createby"] = dbfunction.username;
                    ob["ie_createdt"] = GITCONTROL.GitClass.getdate();
                    ob["ie_user"] = dbfunction.userid;
                    ob["ie_billmode"] = ie_billtype.Text;
                    ob["ie_status"] = ie_status.ToString();
                    //ob["dc_type"] = dc_type.Text;
                    ob["ie_branch"] = ie_branch.SelectedValue.ToString();
                    ob["ie_godown"] = ie_godown.SelectedValue.ToString();
                    ob["ie_uom"] = dataGridView1.Rows[i].Cells["ie_uom"].Value.ToString();
                    ob["ie_pcs"] = (dataGridView1.Rows[i].Cells["ie_pcs"].Value.ToString());
                    ob["ie_receiveby"] = ie_receiveby.Text;
                    ob["ie_distributeby"] = ie_distributeby.Text;
                    ob["ie_billtype"] = ie_billtype.Text;
                  
                    try
                    {
                        ob["ie_barcode"] = (dataGridView1.Rows[i].Cells["ie_barcode"].Value.ToString());
                    }
                    catch { }
                    ob["ie_updateby"] = "OWN UPDATE";
                    ob["ie_updatedt"] = GITCONTROL.GitClass.getdate();

                    Common.stock_table.ins_dc(int.Parse(ie_branch.SelectedValue.ToString()), int.Parse(dataGridView1.Rows[i].Cells["ie_prodid"].Value.ToString()),
                          decimal.Parse(dataGridView1.Rows[i].Cells["ie_qty"].Value.ToString()), ie_date.Value.ToString("yyyyMMdd"), ie_uniqueno.Text, 0, ie_status.Substring(1,1),
                          id.ToString(), 0, int.Parse(ie_godown.SelectedValue.ToString()), 0,
                          1, ie_uniqueno.Text, dataGridView1.Rows[i].Cells["ie_uom"].Value.ToString(), dataGridView1.Rows[i].Cells["ie_barcode"].Value.ToString(), 0, "");
                    
                    Post_ins(ob);
                    id += 1;
                }
                str = 0;
                MessageBox.Show("Issue Entry Generated Successfully", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //print_pdf();
                new_bill();
                tabControl1.SelectedIndex = 0;
                fetch_report();
            }
            catch { }
        }

        public void new_bill()
        {
            try
            {
                str = 0;
                ie_date.Value = DateTime.Parse(DateTime.Now.ToString());
                //ie_branchfm.Focus();
                ie_receiveby.Text = "";
                ie_distributeby.Text = "";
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
            string ID = dbfunction.isnull((string)json["ID"], "0");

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

                    com.Parameters.Add("@" + dt_dc.Rows[i]["Column_Name"].ToString(), SqlDbType.VarChar).Value = dbfunction.isnull((string)json[Column], DF_value);//isnull(json[dt.Rows[i]["Column_Name"].ToString()], DF_value);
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

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    {
                        ie_branch.Text = branch_rpt.Text;
                        ie_uniqueno.Text = dataGridView2.Rows[e.RowIndex].Cells["UniqueNo"].Value.ToString();
                        DataTable dold_detail = dbfunction.getTable("select * from issue_entry where ie_uniqueno='" + ie_uniqueno.Text + "'");
                        ie_billtype.Text = dold_detail.Rows[0]["ie_billtype"].ToString();
                        ie_date.Value = DateTime.Parse(dold_detail.Rows[0]["ie_date"].ToString());
                        ie_godown.Text = dold_detail.Rows[0]["ie_godown"].ToString();
                        try
                        {
                            dataGridView1.Rows.Clear();
                            str = 0;
                            for (int i = 0; i < dold_detail.Rows.Count; i++)
                            {
                                decimal rate = decimal.Parse(dold_detail.Rows[i]["ie_rate"].ToString());
                                decimal qty = decimal.Parse(dold_detail.Rows[i]["ie_qty"].ToString());
                                dataGridView1.Rows.Add();
                                dataGridView1["SNo", str].Value = str + 1;
                                dataGridView1["ie_prodid", str].Value = dold_detail.Rows[i]["ie_prodid"].ToString();
                                dataGridView1["ie_product", str].Value = dold_detail.Rows[i]["ie_product"].ToString();
                                dataGridView1["ie_qty", str].Value = qty.ToString("0.00");
                                dataGridView1["ie_rate", str].Value = rate.ToString("0.00");
                                dataGridView1["ie_total", str].Value = dold_detail.Rows[i]["ie_total"].ToString();
                                dataGridView1["ie_uom", str].Value = dold_detail.Rows[i]["ie_uom"].ToString();
                                dataGridView1["ie_pcs", str].Value = dold_detail.Rows[i]["ie_pcs"].ToString();
                                dataGridView1["ie_barcode", str].Value = dold_detail.Rows[i]["ie_barcode"].ToString();
                                str = str + 1;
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
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;
using System.Drawing.Imaging;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace Genuine_WS.Transaction
{
    public partial class Sales_Return : Form
    {
        public Sales_Return()
        {
            InitializeComponent();
            tabControl1.Appearance = TabAppearance.FlatButtons;
            tabControl1.ItemSize = new Size(0, 1);
            tabControl1.SizeMode = TabSizeMode.Fixed;
        }

        public void fetch_billno()
        {
            try
            {
                DataTable dt=new DataTable();
                SqlConnection con = new SqlConnection(connectionstring);
                SqlCommand cmd = new SqlCommand("pr_fetchbillno_SR  '" + cmb_Branch.SelectedValue.ToString() + "','" + accid.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "'", con);
                dbfunction.Query_Label = "pr_fetchbillno_SR";
                cmd.Connection.Open();
                SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                sqlDA.Fill(dt);
                cmd.Connection.Close();
                
                txt_InvoiceNo.Text = dt.Rows[0][0].ToString();
            }
            catch { }
        }

        
        int cusid = 0;
        int id = 0;
        int accid = 1;
        public static String connectionstring = "";
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    if (cmb_name.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid Customer Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        cmb_name.Focus();
                        return;
                    }
                    if (txt_InvoiceNo.Text == "")
                    {
                        fetch_billno();
                        //MessageBox.Show("Please Enter Valid InvoiceNo", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        //txt_InvoiceNo.Focus();
                        //return;
                    }
                    if (prod_id == 0)
                    {
                        MessageBox.Show("Please Enter Valid Product Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txt_Product.Focus();
                        return;
                    }
                    if (txt_Qty.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid Qty", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txt_Qty.Focus();
                        return;
                    }
                    if (txt_Rate.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid Rate Value", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txt_Rate.Focus();
                        return;
                    }
                    else
                    {
                        if(txt_Disc.Text=="")
                        {
                            txt_Disc.Text = "0";
                        }
                        SqlConnection con = new SqlConnection(connectionstring);
                        try
                        {
                            con.Open();
                            SqlCommand cmd = new SqlCommand();
                            cmd.Connection = con;
                            cmd.CommandType = CommandType.StoredProcedure;
                            dbfunction.Query_Label = "pr_insert_Sales_return";
                            cmd.CommandText = "pr_insert_Sales_return";
                            cmd.Parameters.Add("@SR_Billno", SqlDbType.VarChar).Value = txt_InvoiceNo.Text;
                            cmd.Parameters.Add("@SR_date", SqlDbType.VarChar).Value = inc_date.Value.ToString("yyyyMMdd");
                            cmd.Parameters.Add("@SR_prodid", SqlDbType.Int).Value = prod_id.ToString();
                            cmd.Parameters.Add("@SR_cusid", SqlDbType.Int).Value = cusid.ToString();
                            cmd.Parameters.Add("@SR_cusname", SqlDbType.VarChar).Value = cmb_name.Text;
                            cmd.Parameters.Add("@SR_qty", SqlDbType.Decimal).Value = txt_Qty.Text;
                            cmd.Parameters.Add("@SR_rate", SqlDbType.Decimal).Value = txt_Rate.Text;
                            cmd.Parameters.Add("@SR_Dis", SqlDbType.Decimal).Value = txt_Disc.Text;
                            cmd.Parameters.Add("@SR_Branch", SqlDbType.Int).Value = cmb_Branch.SelectedValue.ToString();
                            cmd.Parameters.Add("@SR_qlty", SqlDbType.VarChar).Value = "";
                            cmd.Parameters.Add("@SR_size", SqlDbType.VarChar).Value = cmb_size.Text;
                            //cmd.Parameters.Add("@SR_mrp", SqlDbType.Decimal).Value = txt_Disc.Text;
                            cmd.Parameters.Add("@SR_Recdt", SqlDbType.VarChar).Value = dateTimePicker1.Value.ToString("yyyyMMdd");
                            cmd.Parameters.Add("@SR_acc", SqlDbType.Int).Value = accid.ToString();
                            cmd.Parameters.Add("@SR_user", SqlDbType.Int).Value = dbfunction.userid;
                            DataTable dt = dbfunction.getTable("select * from product_master where pm_id='" + prod_id.ToString() + "'");
                            cmd.Parameters.Add("@SR_AGCom", SqlDbType.Decimal).Value = dt.Rows[0]["pm_AGCom"].ToString();
                            cmd.Parameters.Add("@sr_mrp", SqlDbType.Decimal).Value = dt.Rows[0]["pm_MRPPrice"].ToString();
                            cmd.Parameters.Add("@sr_gst", SqlDbType.Decimal).Value = dt.Rows[0]["pm_GST"].ToString();
                            cmd.Parameters.Add("@cess", SqlDbType.Decimal).Value = dt.Rows[0]["pm_Cess"].ToString();
                            string gstin = "";
                            string scode = "";
                            try
                            {
                                dt = dbfunction.dt_fetchparty.Select("cus_id='" + cusid.ToString() + "'").CopyToDataTable();//dbfunction.getTable("select * from customer_master where cus_id='" + cusid.ToString() + "'");
                                gstin = dt.Rows[0]["Cus_GSTIN"].ToString();
                                scode = dt.Rows[0]["cus_scode"].ToString();
                            }
                            catch { }
                            cmd.Parameters.Add("@sr_gstin", SqlDbType.VarChar).Value = gstin.ToString();
                            cmd.Parameters.Add("@sal_bno", SqlDbType.VarChar).Value = bno.ToString();
                            cmd.Parameters.Add("@SR_GoDown", SqlDbType.VarChar).Value = gdid.ToString();
                            cmd.Parameters.Add("@rate", SqlDbType.VarChar).Value = prate.ToString();
                            //decimal pcqty = 0m;
                            //if (pcs != decimal.Parse(txt_PCS.Text))
                            //{
                            //    pcqty = decimal.Parse(txt_PCS.Text);
                            //}
                            cmd.Parameters.Add("@SR_PCS", SqlDbType.Decimal).Value = pcqty.ToString();
                            cmd.Parameters.Add("@salid", SqlDbType.Decimal).Value = salid.ToString();
                            cmd.Parameters.Add("@srate", SqlDbType.Decimal).Value = srate.ToString();
                            cmd.Parameters.Add("@SR_Uniqno", SqlDbType.VarChar).Value = txt_InvoiceNo.Text;
                            string taxval = "";
                            if (radio_Incl.Checked == true)
                            {
                                taxval = "Incl.Tax";
                            }
                            if (radio_Excl.Checked == true)
                            {
                                taxval = "Excl.Tax";
                            }
                            cmd.Parameters.Add("@SR_Taxtype", SqlDbType.VarChar).Value = taxval.ToString();
                            cmd.Parameters.Add("@SR_SCode", SqlDbType.VarChar).Value = scode.ToString();
                            dt = dbfunction.dt_subbranch.Select("branch_id='" + cmb_Branch.SelectedValue.ToString() + "'").CopyToDataTable();//dbfunction.getTable("select * from customer_master where cus_id='" + cusid.ToString() + "'");
                            cmd.Parameters.Add("@SR_BCode", SqlDbType.VarChar).Value = dt.Rows[0]["branch_statecode"].ToString();
                            cmd.Parameters.Add("@SR_salbillno", SqlDbType.VarChar).Value = cmb_SInvNo.Text;
                            cmd.Parameters.Add("@SR_PCQty", SqlDbType.Decimal).Value = pcqty.ToString();
                            cmd.Parameters.Add("@SR_Barcode", SqlDbType.VarChar).Value = SR_Barcode.ToString();
                            cmd.Parameters.Add("@SR_Accounts", SqlDbType.VarChar).Value = cmb_accounts.SelectedValue.ToString();
                            cmd.ExecuteNonQuery();
                            cmd.Connection.Close();
                            MessageBox.Show(txt_Product.Text + " Details Saved Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            fetch_record();
                            clear();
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

        int GenNo = 0;
        public void fetch_record()
        {
            try
            {
                tot = 0m;
                DataTable dt = new DataTable();
                try
                {

                    SqlConnection con = new SqlConnection(connectionstring);
                    SqlCommand cmd = new SqlCommand("Pr_fetch_Sales_return_details  '" + txt_InvoiceNo.Text + "','" + cmb_Branch.SelectedValue.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "'", con);
                    dbfunction.Query_Label = "Pr_fetch_Sales_return_details";
                    cmd.Connection.Open();
                    SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                    sqlDA.Fill(dt);
                    cmd.Connection.Close();

                    dataGridView1.DataSource = dt;
                    dataGridView1.Columns[0].Width = 50;
                    dataGridView1.Columns["Product Name"].Width = 200;
                    dataGridView1.Columns["ID"].Visible = false;
                    dataGridView1.Columns["Purrate"].Visible = false;
                    dataGridView1.Columns["Disc"].Visible = false;
                    dataGridView1.Columns["Cess"].Visible = false;
                    try
                    {
                        dataGridView1.Columns["GenNo"].Visible = false;
                        GenNo = int.Parse(dataGridView1.Rows[0].Cells["GenNo"].Value.ToString());
                    }
                    catch { }
                    if (dt.Rows.Count > 0)
                    {
                        cmb_Branch.Enabled = false;
                        txt_InvoiceNo.ReadOnly = true;
                        inc_date.Enabled = false;
                        cmb_name.Enabled = false;
                        dateTimePicker1.Enabled = false;
                        txt_InvoiceNo.Enabled = false;
                    }
                    else
                    {
                        cmb_Branch.Enabled = true;
                        txt_InvoiceNo.ReadOnly = false;
                        inc_date.Enabled = true;
                        cmb_name.Enabled = true;
                        dateTimePicker1.Enabled = true;
                        txt_InvoiceNo.Enabled = true;
                    }
                    decimal tot_qty = 0m;
                    decimal tot_GST = 0m;
                    decimal tot_taxable = 0m;
                    decimal tot_disc = 0m;
                    decimal tot_cess = 0m;
                    decimal tot_pur = 0m;
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        tot += decimal.Parse(dt.Rows[i]["Net"].ToString());
                        tot_qty += decimal.Parse(dt.Rows[i]["Qty"].ToString());
                        tot_GST += decimal.Parse(dt.Rows[i]["GST"].ToString());
                        tot_taxable += decimal.Parse(dt.Rows[i]["Taxable"].ToString());
                        tot_disc += decimal.Parse(dt.Rows[i]["Disc"].ToString());
                        tot_cess += decimal.Parse(dt.Rows[i]["Cess"].ToString());
                        tot_pur += decimal.Parse(dt.Rows[i]["PurRate"].ToString());

                        if (decimal.Parse(dataGridView1.Rows[i].Cells["Net"].Value.ToString()) <= decimal.Parse(dataGridView1.Rows[i].Cells["PurRate"].Value.ToString()))
                        {
                            dataGridView1.Rows[i].DefaultCellStyle.ForeColor = Color.DarkRed;
                        }
                    }
                    lbl_Items.Text = "Total Qty (" + dt.Rows.Count.ToString() + ")";
                    lbl_Qty.Text = tot_qty.ToString("0.00");
                    lbl_Disc.Text = tot_disc.ToString("0.00");
                    lbl_SubTot.Text = tot_taxable.ToString("0.00");
                    lbl_PurVal.Text = tot_pur.ToString("0.00");
                    if ((tot - tot_pur) > 0)
                    {
                        label36.Text = "PROFIT";
                        lbl_Profit.Text = (tot - tot_pur).ToString("0.00");
                    }
                    else
                    {
                        label36.Text = "LOSS";
                        lbl_Profit.Text = (tot_pur-tot).ToString("0.00");
                    }
                    GSTAmt.Text = tot_GST.ToString("0.00");
                    //CessAmt.Text = tot_cess.ToString("0.00");
                    //lbl_Roundoff.Text = (decimal.Parse(Math.Round(tot).ToString("0.00")) - tot).ToString("0.00");
                    txt_NetAmt.Text = (decimal.Parse(Math.Round(tot).ToString("0"))).ToString("0.00");
                    txt_Paid.Text = (decimal.Parse(Math.Round(tot).ToString("0"))).ToString("0.00");
                    //update_Balance();

                }
                catch (Exception ex)
                {

                }
            
                //DataTable dt = dbfunction.getTable("Pr_fetch_Purchase_details '" + cmb_name.SelectedValue.ToString() + "','" + txt_InvoiceNo.Text + "','" + cmb_Branch.SelectedValue.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "'");
            }
            catch { }
        }

        public void update_Balance()
        {
            try
            {

                decimal amtin = 0m;
                decimal amtout = 0m;
                int credittype = 1;
                DataTable dt = dbfunction.dt_fetchparty.Select("Cus_ID='" + cusid.ToString() + "'").CopyToDataTable();
                if (dt.Rows[0]["cus_pstatus"].ToString() == "B")
                {
                    amtout = 0;
                    amtin = decimal.Parse(txt_NetAmt.Text);
                    credittype = -1;
                }
                else
                {
                    amtin = 0;
                    amtout = decimal.Parse(txt_NetAmt.Text);
                    credittype = 1;
                }

                dbfunction.getTable("pr_insert_Balance '" + cusid.ToString() + "','','" + inc_date.Value.ToString("yyyyMMdd") + "','" + cmb_Branch.SelectedValue.ToString() + "','SALES-RETURN','" +
                        inc_date.Value.ToString("yyyyMMdd") + "','" + amtin + "','" + amtout + "',0,'S','" + cmb_Payment.Text
                        + "','" + txt_InvoiceNo.Text + "','SALES-RETURN BILL','','" + dbfunction.userid + "','B',0,'" + txt_InvoiceNo.Text + "','" + dbfunction.Acc_ID + "','" +
                        txt_InvoiceNo.Text + "','0','" + credittype.ToString() + "','" + cmb_accounts.SelectedValue.ToString() + "'");
            }
            catch { }
        }

        decimal tot = 0m;
        public void update_Freight_Disc()
        {
            try
            {
            int bank = 0;
            try
            {
                bank = int.Parse(cmb_Bank.SelectedValue.ToString());
            }
            catch { }
            int AG = 0;
                try
                {
                    AG = int.Parse(cmb_Agent.SelectedValue.ToString());
                }
                catch { }
                DataTable dt = new DataTable();
                SqlConnection con = new SqlConnection(connectionstring);
                SqlCommand cmd = new SqlCommand("pr_update_Sales_return_bill '" + txt_InvoiceNo.Text + "','" + inc_date.Value.ToString("yyyyMMdd")
                    + "','" + txt_Freight.Text + "','" + txt_TDisc.Text + "','" + txt_ODiscper.Text + "','" + txt_oDisc.Text + "','" + cmb_Branch.SelectedValue.ToString()
                    + "','" + txt_Bundle.Text + "','" + cmb_Transport.Text + "','" + cmb_Payment.Text + "','" + cmb_vehicle.Text + "','" + AG.ToString() + "','" +
                    bank.ToString() + "','" + cmb_name.Text + "','" + cusid.ToString() + "','" + txt_Paid.Text + "','" + cmb_accounts.SelectedValue.ToString() + "'", con);
                dbfunction.Query_Label = "pr_update_Sales_return_bill";
                cmd.Connection.Open();
                SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                sqlDA.Fill(dt);
                cmd.Connection.Close();
                   
                //dbfunction.getTable("pr_update_freight_disc '" + cmb_name.SelectedValue.ToString() + "','" + txt_InvoiceNo.Text + "','"+inc_date.Value.ToString("yyyyMMdd")+"','" + txt_Freight.Text + "','" + txt_TDisc.Text + "','" + txt_Discper.Text + "','" + txt_Disc.Text + "','" + cmb_Branch.SelectedValue.ToString() + "','" + txt_Bundle.Text + "','" + cmb_Transport.Text + "','" + cmb_Payment.Text + "'");
            }
            catch { }
        }

        private void getbackcolor()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from colors");
                if (dt.Rows.Count > 0)
                {
                    try
                    {
                        this.BackColor = Color.FromArgb(Convert.ToInt32(dt.Rows[0]["BG_Color"].ToString(), 16));
                    }
                    catch
                    {
                        this.BackColor = Color.FromName(dt.Rows[0]["BG_Color"].ToString());
                    }
                    try
                    {
                        dataGridView1.BackgroundColor = Color.FromArgb(Convert.ToInt32(dt.Rows[0]["Grid_color"].ToString(), 16));
                    }
                    catch
                    {
                        dataGridView1.BackgroundColor = Color.FromName(dt.Rows[0]["Grid_color"].ToString());
                    }
                }
            }
            catch { }
        }

        public void clear()
        {
            bno = "";
            id = 0;
            prod_id = 0;
            txt_Rate.Text = "";
            txt_Qty.Text = "";
            txt_Product.Text = "";
            txt_PCS.Text = "";
            txt_PCS.ReadOnly = true;
            txt_Qty.Text = "1";
            txt_Qty.ReadOnly = false;
            txt_Product.Focus();
            //cmb_qlty.Text = "";
            //cmb_size.Text = "";
            //fetch_combo();
            //txt_InvoiceNo.Text = "";
           //cmb_name.Focus();
        }


        private void CustomerMaster_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void CustomerMaster_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
            if (e.KeyCode == Keys.F5)
            {
                DialogResult result = MessageBox.Show("Do You Want to Split Product Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (result == DialogResult.Yes)
                {
                    txt_PCS.ReadOnly = false;
                    txt_Qty.Text = "1";
                    txt_Qty.ReadOnly = true;
                    txt_PCS.Focus();
                }
            }
        }

        private void CustomerMaster_Load(object sender, EventArgs e)
        {
            dbfunction.DGVStyle(DGV_Customer, "2", "");
            dbfunction.DGVStyle(dgvproducts, "2", "");
            dbfunction.DGVStyle(dataGridView1, "2", "");
            dbfunction.DGVStyle(dataGridView2, "2", "");
            radio_Incl.Checked = true;
            //if (dbfunction.Acc_ID == "1")
            {
                connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
                accid = 1;
            }
            //else
            //{
            //    connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr1"];
            //    accid = 2;
            //}
            fetch_branch();
            fetch_customer();
            //fetch_product();
            fetch_combo();
            fetch_record();
            cmb_Payment.Text = "CREDIT";
            fetch_paytype();
            fetch_owner();
        }

        public void fetch_owner()
        {
            try
            {
                cmb_accounts.DataSource = dbfunction.dt_getowner.Select("Status='A'").CopyToDataTable();
                cmb_accounts.DisplayMember = "Name";
                cmb_accounts.ValueMember = "ID";
                cmb_accounts.SelectedIndex = 0;
            }
            catch { }
        }

        public void fetch_paytype()
        {
            try
            {
                cmb_type.DataSource = dbfunction.dt_Ref.Select("Group='Margin Type'").CopyToDataTable();
                cmb_type.DisplayMember = "Name";
                cmb_type.ValueMember = "Format";
                cmb_type.SelectedIndex = 0;
            }
            catch { }
            try
            {
                cmb_Payment.DataSource = dbfunction.dt_Ref.Select("Group='Payment Type'").CopyToDataTable();
                cmb_Payment.DisplayMember = "Name";
                cmb_Payment.ValueMember = "Code";
                cmb_Payment.SelectedIndex = 0;
            }
            catch { }
        }

        public void fetch_product()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("pr_search_product_salreturn '" + cmb_type.Text + "','" + cusid.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "'");
                //dgvproducts.DataSource = dt;
                //dgvproducts.Columns["ID"].Visible = false;
                //dgvproducts.Columns["SalID"].Visible = false;
                //dgvproducts.Columns["GST%"].Visible = false;
                //dgvproducts.Columns["MRP"].Visible = false;
                //dgvproducts.Columns["Product"].Width = 100;
                DataTable dt = new DataTable();
                try
                {
                    dt = dbfunction.getTable("pr_search_product_salret '" + cmb_type.SelectedValue.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "','"+cusid.ToString()+"','"+cmb_SInvNo.Text+"','" + accid.ToString() + "'");
                }
                catch
                {
                }
                dgvproducts.DataSource = dt;
                dbfunction.DGVStyle(dgvproducts, "2", "");
                dgvproducts.Columns["ID"].Visible = false;
                dgvproducts.Columns["RateType"].Visible = false;
                dgvproducts.Columns["Product"].Width = 250;
                //dgvproducts.Columns["S.No"].Visible = false;
                dgvproducts.Columns["Prod"].Visible = false;
                dgvproducts.Columns["Code"].Visible = false;
                dgvproducts.Columns["PRate"].Visible = false;
                dgvproducts.Columns["Barcode"].Visible = false;
                dgvproducts.Columns["pm_TName"].Visible = false;
                dgvproducts.Columns["GID"].Visible = false;
                dgvproducts.Columns["GDID"].Visible = false;
                dgvproducts.Columns["SRate"].Visible = false;
                dgvproducts.Columns["salid"].Visible = false;
            }
            catch { }
        }

        public void fetch_branch()
        {

            try
            {
                DataTable dt = dbfunction.getTable("select Branch_id as ID,Branch_Name as Name from Branch_master where Branch_status='A' order by branch_id asc");
                cmb_Branch.DataSource = dt;
                cmb_Branch.DisplayMember = "Name";
                cmb_Branch.ValueMember = "ID";
                cmb_Branch.SelectedIndex = 0;
            }
            catch { }

            try
            {
                DataTable dt = dbfunction.getTable("select Branch_id as ID,Branch_Name as Name from Branch_master where Branch_status='A' order by branch_id asc");
                cmb_branch_rpt.DataSource = dt;
                cmb_branch_rpt.DisplayMember = "Name";
                cmb_branch_rpt.ValueMember = "ID";
                cmb_branch_rpt.SelectedIndex = 0;
            }
            catch { }

        }

        public void fetch_combo()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("select cus_id as ID,cus_name as Name from customer_master where cus_status='A'");
                //cmb_name.DataSource = dt;
                //cmb_name.DisplayMember = "Name";
                //cmb_name.ValueMember = "ID";
                //cmb_name.SelectedIndex = -1;
            }
            catch { }

            try
            {
                DataTable dt = dbfunction.getTable("select cus_id as ID,cus_name as Name from customer_master where cus_status='A'");
                cmb_Sup_Rpt.DataSource = dt;
                cmb_Sup_Rpt.DisplayMember = "Name";
                cmb_Sup_Rpt.ValueMember = "ID";
                cmb_Sup_Rpt.SelectedIndex = -1;
            }
            catch { }

            try
            {
                DataTable dt = dbfunction.getTable("select Bank_id as ID,Bank_code as Name from Bank_master where Bank_status='A'");
                cmb_Bank.DataSource = dt;
                cmb_Bank.DisplayMember = "Name";
                cmb_Bank.ValueMember = "ID";
                cmb_Bank.SelectedIndex = -1;
            }
            catch { }

            try
            {
                DataTable dt = dbfunction.getTable("select AG_id as ID,AG_name as Name from Agent_Master where AG_status='A'");
                cmb_Agent.DataSource = dt;
                cmb_Agent.DisplayMember = "Name";
                cmb_Agent.ValueMember = "ID";
                cmb_Agent.SelectedIndex = -1;
            }
            catch { }

            try
            {
                DataTable dt = new DataTable();
                SqlConnection con = new SqlConnection(connectionstring);
                SqlCommand cmd = new SqlCommand("SELECT DISTInct sr_transport FROM Sales_Return where SR_transport!=''", con);
                cmd.Connection.Open();
                SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                sqlDA.Fill(dt);
                cmd.Connection.Close();

                cmb_Transport.DataSource = dt;
                cmb_Transport.DisplayMember = "sr_transport";
                cmb_Transport.ValueMember = "sr_transport";
                cmb_Transport.SelectedIndex = -1;
            }
            catch { }

            try
            {
                DataTable dt = new DataTable();
                SqlConnection con = new SqlConnection(connectionstring);
                SqlCommand cmd = new SqlCommand("SELECT DISTInct sr_vehicle FROM Sales_Return where sr_transport!=''", con);
                cmd.Connection.Open();
                SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                sqlDA.Fill(dt);
                cmd.Connection.Close();

                cmb_vehicle.DataSource = dt;
                cmb_vehicle.DisplayMember = "sr_vehicle";
                cmb_vehicle.ValueMember = "sr_vehicle";
                cmb_vehicle.SelectedIndex = -1;
            }
            catch { }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            fetch_record();
        }

        private void button2_Click(object sender, EventArgs e)
        {//ExportToPdf();
            clear();
        }
       
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                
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
                    (dgvproducts.DataSource as DataTable).DefaultView.RowFilter = "Product like '%" + txt_Product.Text + "%' or Brand  like '%" + txt_Product.Text + "%' or Code  like '%" + txt_Product.Text + "%' or Barcode  like '" + txt_Product.Text + "' or Prod  like '%" + txt_Product.Text + "%'";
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
                    DialogResult result = MessageBox.Show("Do You Want to Delete Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        DataTable dt = new DataTable();
                        SqlConnection con = new SqlConnection(connectionstring);
                        SqlCommand cmd = new SqlCommand("pr_delete_Sales_return_id '" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "','" + dbfunction.userid + "'", con);
                        dbfunction.Query_Label = "pr_delete_Sales_return_id";
                        cmd.Connection.Open();
                        SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                        sqlDA.Fill(dt);
                        cmd.Connection.Close();

                        fetch_record();
                        fetch_product();
                    }
                }
            }
            catch { }
        }

        string bno = "";
        decimal pcs = 0m;
        int gdid = 0;
        string ratetype = "";
        decimal prate = 0m;
        decimal srate = 0m;
        int salid = 0;
        string SR_Barcode = "";
        public void Get_prod()
        {
            try
            {
                //prod_id = int.Parse(dgvproducts.SelectedRows[0].Cells["ID"].Value.ToString());
                //txt_Rate.Text = (decimal.Parse(dgvproducts.SelectedRows[0].Cells["Price"].Value.ToString())).ToString();
                //stock = decimal.Parse(dgvproducts.SelectedRows[0].Cells["Stock"].Value.ToString());
                //bno = dgvproducts.SelectedRows[0].Cells["BillNo"].Value.ToString();
                //txt_Product.Text = dgvproducts.SelectedRows[0].Cells["Product"].Value.ToString();
                prod_id = int.Parse(dgvproducts.SelectedRows[0].Cells["ID"].Value.ToString());
                txt_Rate.Text = (decimal.Parse(dgvproducts.SelectedRows[0].Cells["Price"].Value.ToString())).ToString();
                //stock = decimal.Parse(dgvproducts.SelectedRows[0].Cells["Stock"].Value.ToString());
                gdid = int.Parse(dgvproducts.SelectedRows[0].Cells["GDID"].Value.ToString());
                pcs = decimal.Parse(dgvproducts.SelectedRows[0].Cells["PCS"].Value.ToString());
                txt_PCS.Text = (dgvproducts.SelectedRows[0].Cells["PCS"].Value.ToString());
                ratetype = (dgvproducts.SelectedRows[0].Cells["RateType"].Value.ToString());
                SR_Barcode = (dgvproducts.SelectedRows[0].Cells["Barcode"].Value.ToString());
                prate = decimal.Parse(dgvproducts.SelectedRows[0].Cells["PRate"].Value.ToString());
                srate = decimal.Parse(dgvproducts.SelectedRows[0].Cells["Price"].Value.ToString());
                salid = int.Parse(dgvproducts.SelectedRows[0].Cells["GID"].Value.ToString());
                try
                {
                    cmb_size.DataSource = dbfunction.dt_fetchpieces.Select("id='" + prod_id.ToString() + "'").CopyToDataTable();
                    cmb_size.DisplayMember = "uom";
                    cmb_size.ValueMember = "pcs";
                    cmb_size.SelectedIndex = 0;
                }
                catch { }
                txt_Product.Text = dgvproducts.SelectedRows[0].Cells["Product"].Value.ToString();
                fetch_rate();
                //txt_Qty.Focus();
            }
            catch (Exception ex)
            {
                // txtproduct.Focus();
            }
        }

        public void fetch_rate()
        {
            //try
            //{
            //    DataTable dt = new DataTable();
            //    SqlConnection con = new SqlConnection(connectionstring);
            //    SqlCommand cmd = new SqlCommand("pr_fetch_prev_salrate '" + prod_id.ToString() + "','" + cusid.ToString() + "','" + dbfunction.Acc_status + "'", con);
            //    dbfunction.Query_Label = "pr_fetch_prev_salrate";
            //    cmd.Connection.Open();
            //    SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
            //    sqlDA.Fill(dt);
            //    cmd.Connection.Close();

            //    DGV_Rate.DataSource = dt;
            //    DGV_Rate.Columns["odt"].Visible = false;
            //}
            //catch
            //{
            //}
        }

        int prod_id = 0;
        decimal stock = 0m;
        string barcode = "";
        private void txt_Product_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    if (txt_Product.Text != "")
                    {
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
                        dgvproducts.CurrentCell = dgvproducts.Rows[dgvproducts.SelectedRows[0].Index + 1].Cells[2];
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
                        dgvproducts.CurrentCell = dgvproducts.Rows[dgvproducts.SelectedRows[0].Index - 1].Cells[2];
                    }
                }
                catch (Exception ex)
                { }
            }
            if (e.KeyCode == Keys.End)
            {
                //txt_received.Focus();
            }
            if (e.KeyCode == Keys.Subtract)
            {
                //dgvsales.Focus();
            }
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void txt_Qty_Enter(object sender, EventArgs e)
        {
            if (prod_id == 0)
            {
                txt_Product.Focus();
            }
        }

        private void cmb_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from customer_master where cus_id='" + cusid.ToString() + "'");
                //LBL_State.Text = "State : " + dt.Rows[0]["cus_state"].ToString();
                cmb_type.Text = dt.Rows[0]["Cus_Type"].ToString();
            }
            catch { }
            fetch_product();
            try
            { 
                
            }
            catch { }
        }

        private void txt_InvoiceNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                fetch_oldrecord();
                fetch_record();
                txt_Product.Focus();
                
            }
        }

        public void fetch_oldrecord()
        {
            try
            {
                DataTable dt = new DataTable();
                SqlConnection con = new SqlConnection(connectionstring);
                SqlCommand cmd = new SqlCommand("pr_get_Sales_return_records '" + txt_InvoiceNo.Text + "','" + cmb_Branch.SelectedValue.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "'", con);
                dbfunction.Query_Label = "pr_get_Sales_return_records";
                cmd.Connection.Open();
                SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                sqlDA.Fill(dt);
                cmd.Connection.Close();
            
                //dateTimePicker1.Value = DateTime.Parse(dt.Rows[0]["Sal_Recdt"].ToString());
                inc_date.Value = DateTime.Parse(dt.Rows[0]["SR_date"].ToString());
                cmb_Payment.Text = dt.Rows[0]["Payment"].ToString();
                cmb_Transport.Text = dt.Rows[0]["Transport"].ToString();
                cmb_vehicle.Text = dt.Rows[0]["Vehicle"].ToString();
                cmb_name.Text = dt.Rows[0]["Customer"].ToString();
                cmb_type.SelectedValue = dt.Rows[0]["PType"].ToString();
                txt_Paid.Text = dt.Rows[0]["PaidAmt"].ToString();
                cusid = int.Parse(dt.Rows[0]["Cusid"].ToString());
                DGV_Customer.Visible = false;
                try
                {
                    cmb_Bank.SelectedValue = int.Parse(dt.Rows[0]["Bankid"].ToString());
                    cmb_Agent.SelectedValue = int.Parse(dt.Rows[0]["Agent"].ToString());
                }
                catch { }
                txt_oDisc.Text = dt.Rows[0]["Disc"].ToString();
                txt_ODiscper.Text = dt.Rows[0]["Discper"].ToString();
                txt_Freight.Text = dt.Rows[0]["Freight"].ToString();
                txt_TDisc.Text = dt.Rows[0]["TDisc"].ToString();
                fetch_Balance();
                checkBox1.Checked = false;
                fetch_product();
                fetch_invno();
            }
            catch { }
        }

        private void txt_Disc_TextChanged(object sender, EventArgs e)
        {
            update_Freight_Disc();
            fetch_record();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            save("V");
        }
        public void save(string printstatus)
        {
            try
            {
                //if(cmb_Transport.Text=="")
                //{
                //    MessageBox.Show("Please, Enter Valid Transport Name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                //    cmb_Transport.Focus();
                //    return;
                //}
                //if (cmb_vehicle.Text == "")
                //{
                //    MessageBox.Show("Please, Enter Valid Vehicle No", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                //    cmb_vehicle.Focus();
                //    return;
                //}
                //if (cmb_Bank.Text == "")
                //{
                //    MessageBox.Show("Please, Enter Valid Bank Name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                //    cmb_Bank.Focus();
                //    return;
                //}
                //if (cmb_Agent.Text == "")
                //{
                //    MessageBox.Show("Please, Enter Valid Agent Name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                //    cmb_Agent.Focus();
                //    return;
                //}
                if (txt_oDisc.Text == "")
                {
                    txt_oDisc.Text = "0";
                }
                if (txt_Freight.Text == "")
                {
                    txt_Freight.Text = "0";
                }
                if (txt_Bundle.Text == "")
                {
                    txt_Bundle.Text = "0";
                }
                if (txt_ODiscper.Text == "")
                {
                    txt_ODiscper.Text = "0";
                }
                if (txt_TDisc.Text == "")
                {
                    txt_TDisc.Text = "0";
                }
                if (txt_Balance.Text == "")
                {
                    txt_Balance.Text = "0";
                }
                if (txt_Paid.Text == "")
                {
                    txt_Paid.Text = "0";
                }
                if (dbfunction.Default_Credit == "Yes" && cusid > 0)
                {
                    cmb_Payment.Text = "CREDIT";
                }

                update_Freight_Disc();
                update_payment();
                update_Balance();
                if (printstatus == "V")
                {
                    print_PDF_Format1(txt_InvoiceNo.Text);
                }
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    dbfunction.getTable("pr_update_sales_stock_table '" + dataGridView1.Rows[i].Cells["ID"].Value.ToString() + "','C','" + i.ToString() + "'");
                }
                new_bill();
            }
            catch { }
        }

        public void update_payment()
        {
            try
            { 
                int bank = 0;
                try
                {
                    bank = int.Parse(cmb_Bank.SelectedValue.ToString());
                }
                catch { }

                dbfunction.getTable("pr_update_payment '" + txt_InvoiceNo.Text + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + cusid.ToString() + "','" + cmb_Payment.Text + "','" + txt_Paid.Text + "','SalesReturn','SALRET','S','" + bank.ToString() + "','" + dbfunction.userid + "','" + dbfunction.Acc_status + "','" + cmb_Branch.SelectedValue.ToString() + "'");
            }
            catch { }
        }

         public void print_PDF_Format1(string bno)
        {
            try
            {

                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                try
                {
                    ReportData = dbfunction.getTable("Pr_fetch_billprint_SR '" + cusid.ToString() + "','" + bno.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "','','" + inc_date.Value.ToString("yyyyMMdd") + "',1");//,'" + a.ToString() + "'");
                }
                catch 
                {
                    //ReportData = dbfunction.getTable("Pr_fetch_billprint_SR '0','" + txt_InvoiceNo.Text + "','" + cmb_Branch.SelectedValue.ToString() + "'");//,'" + a.ToString() + "'");
                }
                //DataTable dt = dbfunction.getTable("select * from settings_menu where SM_Branch='" + cmb_Branch.SelectedValue.ToString() + "'");
                if(cmb_PrintType.Text=="A4")
                {
                    //if (dt.Rows[0]["SM_BillFormat"].ToString() == "1")
                    //{
                    //    if (accid.ToString() == "1")
                    //    {
                    //        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4_1();
                    //    }
                    //    if (accid.ToString() == "2")
                    //    {
                    //        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4_1();
                    //    }
                    //}
                    //else
                    {
                        //oRpt = new Transaction.SalRet_GSTBill();
                        oRpt = new Transaction.SalRet_BillFormat_A4_1();
                    }
                }
                decimal total = 0m;
                for (int i = 0; i < ReportData.Rows.Count; i++)
                {
                    total = total + decimal.Parse(ReportData.Rows[i]["tot"].ToString()) + decimal.Parse(ReportData.Rows[i]["Freight"].ToString());
                }
                int amount = int.Parse(decimal.Parse(total.ToString()).ToString("0"));
                oRpt.DataDefinition.FormulaFields["amount_words"].Text = "'" + NumbersToWords(amount) + "'";
                try
                {
                    DataTable dt = dbfunction.getTable("select * from branch_master where branch_id='" + cmb_Branch.SelectedValue.ToString() + "'");
                    oRpt.DataDefinition.FormulaFields["Branch_Name"].Text = "'" + dt.Rows[0]["Branch_Name"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + dt.Rows[0]["Branch_Address1"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Addr2"].Text = "'" + dt.Rows[0]["Branch_Address2"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Phone"].Text = "'" + dt.Rows[0]["Branch_Phone1"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_GSTIN"].Text = "'" + dt.Rows[0]["Branch_GSTNo"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Email"].Text = "'" + dt.Rows[0]["Branch_Email"].ToString() + "'";
                    dt = dbfunction.getTable("select * from bank_master where bank_id='" + cmb_Bank.SelectedValue.ToString() + "'");
                    oRpt.DataDefinition.FormulaFields["bank"].Text = "'" + dt.Rows[0]["bank_name"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["accno"].Text = "'" + dt.Rows[0]["Bank_accno"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["ifsc"].Text = "'" + dt.Rows[0]["Bank_ifsc"].ToString() + "'";
                }
                catch { }
                try
                {
                    //oRpt.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperA4;
                    //oRpt.PrintOptions.ApplyPageMargins(new CrystalDecisions.Shared.PageMargins(10,1,0,0));
                    ExportOptions exportOpts = new ExportOptions();
                    DiskFileDestinationOptions diskOpts = new DiskFileDestinationOptions();

                    oRpt.Database.Tables[0].SetDataSource(ReportData);
                    ExportOptions CrExportOptions = default(ExportOptions);
                    DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
                    PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
                    //CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(System.Configuration.ConfigurationSettings.AppSettings["Filepath"].ToString(), "'" + txt_InvoiceNo.Text + "'.pdf");
                    DataTable drpl = dbfunction.getTable("select replace('" + txt_InvoiceNo.Text + "','/','-')");
                    CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(dbfunction.FilePath_Print, "'" + drpl.Rows[0][0].ToString() + "'.pdf");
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
                    MessageBox.Show("Error 1 : " + ex.Message);
                }
            }
                catch (Exception ex)
                {
                    MessageBox.Show("Error 2 : "+ex.Message);
                }
            
        }

        public string NumbersToWords(int inputNumber)
        {
            int inputNo = inputNumber;

            if (inputNo == 0)
                label9.Text = "Zero";

            int[] numbers = new int[4];
            int first = 0;
            int u, h, t;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            if (inputNo < 0)
            {
                sb.Append("Minus ");
                inputNo = -inputNo;
            }

            string[] words0 = {"" ,"One ", "Two ", "Three ", "Four ",
            "Five " ,"Six ", "Seven ", "Eight ", "Nine "};
            string[] words1 = {"Ten ", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ",
            "Fifteen ","Sixteen ","Seventeen ","Eighteen ", "Nineteen "};
            string[] words2 = {"Twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ",
            "Seventy ","Eighty ", "Ninety "};
            string[] words3 = { "Thousand ", "Lakh ", "Crore " };

            numbers[0] = inputNo % 1000; // units
            numbers[1] = inputNo / 1000;
            numbers[2] = inputNo / 100000;
            numbers[1] = numbers[1] - 100 * numbers[2]; // thousands
            numbers[3] = inputNo / 10000000; // crores
            numbers[2] = numbers[2] - 100 * numbers[3]; // lakhs

            for (int i = 3; i > 0; i--)
            {
                if (numbers[i] != 0)
                {
                    first = i;
                    break;
                }
            }
            for (int i = first; i >= 0; i--)
            {
                if (numbers[i] == 0) continue;
                u = numbers[i] % 10; // ones
                t = numbers[i] / 10;
                h = numbers[i] / 100; // hundreds
                t = t - 10 * h; // tens
                if (h > 0) sb.Append(words0[h] + "Hundred ");
                if (u > 0 || t > 0)
                {
                    if (h > 0 || i == 0) sb.Append("and ");
                    if (t == 0)
                        sb.Append(words0[u]);
                    else if (t == 1)
                        sb.Append(words1[u]);
                    else
                        sb.Append(words2[t - 2] + words0[u]);
                }
                if (i != 0) sb.Append(words3[i - 1]);
            }

            return sb.ToString().TrimEnd() + " Only";
        }


        public void new_bill()
        {
            try
            {
                label9.Text = "BANK";
                inc_date.Value = DateTime.Parse(DateTime.Now.ToString());
                cmb_name.Text = "";
                txt_InvoiceNo.Text = "";
                fetch_oldrecord();
                fetch_record();
                fetch_combo();
                //cmb_name.Focus();
                cmb_Branch.Focus();
                txt_Freight.Text = "";
                txt_ODiscper.Text = "";
                txt_oDisc.Text = "";
                txt_Bundle.Text = "";
                cmb_Payment.Text = "";
                cmb_Transport.Text = "";
                txt_Balance.Text = "";
                txt_Paid.Text = "";
                cusid = 0;
                fetch_Balance();
                cmb_Payment.Text = "Credit";
            }
            catch { }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            cmb_branch_rpt.Text = cmb_Branch.Text;
            fetch_report();
            tabControl1.SelectedIndex = 1;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            fetch_report();
        }

        public void fetch_report()
        {
            try
            {
                DataTable dt = new DataTable();
                SqlConnection con = new SqlConnection(connectionstring);
                //SqlCommand cmd = new SqlCommand("Pr_fetch_Sales_return_Invoicewise '" + Fdate.Value.ToString("yyyyMMdd") + "','" + Tdate.Value.ToString("yyyyMMdd") + "','" + cmb_branch_rpt.Text + "','','','" + dbfunction.Acc_status + "'", con);
                SqlCommand cmd = new SqlCommand("Pr_fetch_Sales_return_Invoicewise '" + Fdate.Value.ToString("yyyyMMdd") + "','" + Tdate.Value.ToString("yyyyMMdd") + "','" + cmb_branch_rpt.Text + "','','','S'", con);
                dbfunction.Query_Label = "Pr_fetch_Sales_return_Invoicewise";
                cmd.Connection.Open();
                SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                sqlDA.Fill(dt);
                cmd.Connection.Close();
            
                dataGridView2.DataSource = dt;
                dataGridView2.Columns["odt"].Visible = false;
                dataGridView2.Columns["Freight"].Visible = false;
                dataGridView2.Columns["ODisc"].Visible = false;
                dataGridView2.Columns["CessAmount"].Visible = false;
                dataGridView2.Columns["Qty"].Visible = false;
                dataGridView2.Columns["Dis"].Visible = false;
                dataGridView2.Columns[0].Width = 50;
                dataGridView2.Columns[1].Width = 50;
                calc_report();
            }
            catch { }
        }

        public void calc_report()
        {
            try
            {
                decimal tot = 0m;
                decimal tot_qty = 0m;
                decimal tot_Disc = 0m;
                decimal tot_Taxable = 0m;
                decimal tot_GST = 0m;
                
                for (int i = 0; i < dataGridView2.Rows.Count; i++)
                {
                    tot += decimal.Parse(dataGridView2.Rows[i].Cells["Net"].Value.ToString());
                    tot_qty += decimal.Parse(dataGridView2.Rows[i].Cells["Qty"].Value.ToString());
                    tot_Disc += decimal.Parse(dataGridView2.Rows[i].Cells["Dis"].Value.ToString());
                    tot_Taxable += decimal.Parse(dataGridView2.Rows[i].Cells["Amount"].Value.ToString());
                    tot_GST += decimal.Parse(dataGridView2.Rows[i].Cells["CGST"].Value.ToString()) + decimal.Parse(dataGridView2.Rows[i].Cells["CGST"].Value.ToString()) + decimal.Parse(dataGridView2.Rows[i].Cells["IGST"].Value.ToString());
                }
                txt_totAmt.Text = tot.ToString("0.00");
                txt_totDisc.Text = tot_Disc.ToString("0.00");
                txt_totQty.Text = tot_qty.ToString("0.00");
                txt_totTaxable.Text = tot_Taxable.ToString("0.00");
                txt_totGST.Text = tot_GST.ToString("0.00");
                txt_totBills.Text = (dataGridView2.Rows.Count - 1).ToString("0");
            }
            catch { }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    cmb_Branch.Text = cmb_branch_rpt.Text;
                    inc_date.Value = DateTime.Parse(dataGridView2.Rows[e.RowIndex].Cells["Date"].Value.ToString());
                    txt_InvoiceNo.Text = dataGridView2.Rows[e.RowIndex].Cells["BillNo"].Value.ToString();
                    //cusid = int.Parse(dataGridView2.Rows[e.RowIndex].Cells["Supid"].Value.ToString());
                    fetch_oldrecord();
                    fetch_record();
                    tabControl1.SelectedIndex = 0;
                }
                if (e.ColumnIndex == 1)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Delete Sales Return bill Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                    }
                }
                if (e.ColumnIndex == 2)
                {
                   print_PDF_Format1(dataGridView2.Rows[e.RowIndex].Cells["BillNo"].Value.ToString());
                }
            }
            catch { }
        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            { 
                DataTable dt = new DataTable();
                SqlConnection con = new SqlConnection(connectionstring);
                SqlCommand cmd = new SqlCommand("pr_update_Sales_return '" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "','" + dataGridView1.Rows[e.RowIndex].Cells["Qty"].Value.ToString() + "','" + dataGridView1.Rows[e.RowIndex].Cells["Rate"].Value.ToString() + "'", con);
                dbfunction.Query_Label = "pr_update_Sales_return";
                cmd.Connection.Open();
                SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                sqlDA.Fill(dt);
                cmd.Connection.Close();

                fetch_record();
            }
            catch { }
        }

        private void cmb_Sup_Rpt_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmb_Sup_Rpt.Text == "")
                {
                    (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                else
                {
                    (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = "Customer Like '" + cmb_Sup_Rpt.Text + "%'";
                }
                calc_report();
            }
            catch { }
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            if (txt_Search.Text == "")
            {
                (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = "";
            }
            else
            {
                (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = "Customer Like '" + txt_Search.Text + "%' OR BillNo  Like '" + txt_Search.Text + "%'";
            }
            calc_report();
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void txt_Disc_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void txt_Qty_TextChanged(object sender, EventArgs e)
        {
            try
            {
                //DataTable dt = dbfunction.getTable("select SM_SalConcept from settings_menu where SM_Branch='" + dbfunction.Branch + "'");
                //if (dt.Rows[0]["SM_SalConcept"].ToString() == "PUR")
                //{
                //    if (decimal.Parse(txt_Qty.Text) > stock)
                //    {
                //        MessageBox.Show("Enter Minimum Qty then Stock Qty", "Stock Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //        txt_Qty.Text = "";
                //    }
                //}
            }
            catch { }
        }

        private void cmb_type_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_product();
        }

        private void cmb_name_TextChanged(object sender, EventArgs e)
        {
            try
            {
                fetch_customer();
                if (cmb_name.Text == "" || cmb_name.Text == "+" || cmb_name.Text == "-")
                {
                    //panel4.Visible = true;
                    (DGV_Customer.DataSource as DataTable).DefaultView.RowFilter = "Party like '@'";
                    DGV_Customer.Visible = false;
                }
                else if (cmb_name.Text == " ")
                {
                    DGV_Customer.Visible = true;
                    DGV_Customer.BringToFront();
                    (DGV_Customer.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                else
                {
                    DGV_Customer.Visible = true;
                    DGV_Customer.BringToFront();
                    (DGV_Customer.DataSource as DataTable).DefaultView.RowFilter = "Party like '" + cmb_name.Text + "%' or ContactNo like '" + cmb_name.Text + "%'";
                }
                if (DGV_Customer.Rows.Count == 0)
                {
                    DGV_Customer.Visible = true;
                }
            }
            catch { }
        }

        public void fetch_customer()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_partyname_sales_combo 'P','" + dbfunction.cusBranch + "',''");
                DataTable dt = dbfunction.dt_party.Select("payStatus='S' or payStatus='B'").CopyToDataTable();
                DGV_Customer.DataSource = dt;
                DGV_Customer.Columns["ID"].Visible = false;
                DGV_Customer.Columns["Disc"].Visible = false;
                DGV_Customer.Columns["PType"].Visible = false;
                DGV_Customer.Columns["State"].Visible = false;
                DGV_Customer.Columns["PayStatus"].Visible = false;
                DGV_Customer.Columns["LedgerCode"].Visible = false;
                DGV_Customer.Columns["Status"].Visible = false;
                //DGV_Customer.Columns["OB"].Visible = false;
                DGV_Customer.Columns["Addr.Line1"].Visible = false;
                DGV_Customer.Columns["Addr.Line2"].Visible = false;
                DGV_Customer.Columns["GSTIN"].Visible = false;
                DGV_Customer.Columns["RouteName"].Visible = false;
                DGV_Customer.Columns["Pincode"].Visible = false;
            }
            catch { }
        }

        public void Get_Cust()
        {
            try
            {
                cusid = int.Parse(DGV_Customer.SelectedRows[0].Cells["ID"].Value.ToString());
                cmb_type.SelectedValue = DGV_Customer.SelectedRows[0].Cells["PType"].Value.ToString();
                cmb_name.Text = DGV_Customer.SelectedRows[0].Cells["Party"].Value.ToString();
                fetch_Balance();
                fetch_invno();
            }
            catch { }
        }

        public void fetch_invno()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select distinct sal_billno from sales where sal_cusid='" + cusid.ToString() + "'");
                cmb_SInvNo.DataSource = dt;
                cmb_SInvNo.DisplayMember = "sal_billno";
                cmb_SInvNo.ValueMember = "sal_billno";
                cmb_SInvNo.SelectedIndex = -1;
            }
            catch { }
        }

        public void fetch_Balance()
        {
            //try
            //{
            //    decimal tot_bal = 0m;
            //    DataTable dt = new DataTable();
            //    try
            //    {
            //        SqlConnection con = new SqlConnection(connectionstring);
            //        SqlCommand cmd = new SqlCommand("pr_fetch_balance_ledger '" + cusid.ToString() + "','S','A','P'", con);
            //        dbfunction.Query_Label = "pr_fetch_balance_ledger";
            //        cmd.Connection.Open();
            //        SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
            //        sqlDA.Fill(dt);
            //        cmd.Connection.Close();
            //    }
            //    catch
            //    {
            //        SqlConnection con = new SqlConnection(connectionstring);
            //        SqlCommand cmd = new SqlCommand("pr_fetch_balance_ledger '" + cusid.ToString() + "','S','S','P'", con);
            //        dbfunction.Query_Label = "pr_fetch_balance_ledger";
            //        cmd.Connection.Open();
            //        SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
            //        sqlDA.Fill(dt);
            //        cmd.Connection.Close();
            //    }
            //    //dgv_Paid.DataSource = dt;
            //    //dgv_Paid.Columns["AccID"].Visible = false;
            //    //for (int i = 0; i < dgv_Paid.Rows.Count - 1; i++)
            //    //{
            //    //    tot_bal += decimal.Parse(dgv_Paid.Rows[i].Cells["Balance"].Value.ToString());
            //    //}
            //    //txt_Balance.Text = tot_bal.ToString("0.00");
            //}
            //catch { }
        }

        private void cmb_name_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    if (cmb_name.Text != "")
                    {
                        cusid = 0;
                        if ((DGV_Customer.Rows.Count) > 0)
                        {
                            Get_Cust();
                        }
                        else
                        {
                            if ((DGV_Customer.Rows.Count) == 1)
                            {
                                Get_Cust();
                            }
                            else
                            {
                                //MessageBox.Show("Wrong Code or Customer Name, Please Enter Valid Customer Name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                //cmb_name.Focus();
                            }
                        }
                        DGV_Customer.Visible = false;
                    }
                    else
                    {
                        cmb_name.Text = "CASH RETURN";
                        DGV_Customer.Visible = false;
                        //MessageBox.Show("Wrong Code or Customer Name, Please Enter Valid Customer Name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        //cmb_name.Focus();
                    }
                }
                catch (Exception xe)
                {
                    Get_Cust();
                }
            }
            if (e.KeyCode == Keys.Down)
            {
                try
                {
                    if (DGV_Customer.Rows.Count >= 1)
                    {
                        DGV_Customer.CurrentCell = DGV_Customer.Rows[DGV_Customer.SelectedRows[0].Index + 1].Cells[1];
                    }
                }
                catch (Exception ex)
                { }
            }
            if (e.KeyCode == Keys.Up)
            {
                try
                {
                    if (DGV_Customer.Rows.Count >= 1)
                    {
                        DGV_Customer.CurrentCell = DGV_Customer.Rows[DGV_Customer.SelectedRows[0].Index - 1].Cells[1];
                    }
                }
                catch (Exception ex)
                { }
            }
            if (e.KeyCode == Keys.End)
            {
                //txt_received.Focus();
            }
            if (e.KeyCode == Keys.Subtract)
            {
                //dgvsales.Focus();
            }
        }

        private void cmb_name_Leave(object sender, EventArgs e)
        {
            fetch_product();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (checkBox1.Checked == false)
                {
                    txt_InvoiceNo.ReadOnly = true;
                    inc_date.Enabled = false;
                    cmb_name.Enabled = false;
                    dateTimePicker1.Enabled = false;
                    txt_InvoiceNo.Enabled = false;
                }
                else
                {
                    txt_InvoiceNo.ReadOnly = false;
                    inc_date.Enabled = true;
                    cmb_name.Enabled = true;
                    dateTimePicker1.Enabled = true;
                    txt_InvoiceNo.Enabled = true;
                }
            }
            catch { }
        }

        private void cmb_branch_rpt_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_report();
        }

        int branchid = 0;
        private void cmb_Branch_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (dbfunction.Branch != "0")
                {
                    branchid = int.Parse(cmb_Branch.SelectedValue.ToString());
                }
            }
            catch { }
        }

        private void txt_PCS_Leave(object sender, EventArgs e)
        {
            try
            {
                if (pcs != decimal.Parse(txt_PCS.Text))
                {
                    txt_Rate.Text = (prate / pcs).ToString("0.00");
                }
            }
            catch { }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }

        decimal pcqty = 1;
        private void txt_Product_Leave(object sender, EventArgs e)
        {
            pcqty = 1; 
            dgvproducts.Visible = false;
        }

        private void cmb_SInvNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void cmb_SInvNo_Leave(object sender, EventArgs e)
        {
            fetch_product();
        }

        private void cmb_size_Leave(object sender, EventArgs e)
        {
            try
            {
                pcqty = 1;
                try
                {
                    pcqty = decimal.Parse(cmb_size.SelectedValue.ToString());
                }
                catch { }
                if (pcqty > 1)
                {
                    DataTable dt = dbfunction.dt_fetchpieces.Select("id='" + prod_id.ToString() + "' and uom='" + cmb_size.Text + "'").CopyToDataTable();
                    if (decimal.Parse(dt.Rows[0]["price"].ToString()) > 0)
                    {
                        txt_Rate.Text = dt.Rows[0]["price"].ToString();
                    }
                    else
                    {
                        txt_Rate.Text = (srate / pcqty).ToString("0.00");
                    }
                }
            }
            catch { }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            save("S");
            System.Diagnostics.Process.Start(@"" + dbfunction.einvoice_loc);
        }
    }
}

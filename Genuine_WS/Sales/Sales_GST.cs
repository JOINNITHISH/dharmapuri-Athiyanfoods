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
using System.Diagnostics;

namespace Genuine_WS.Sales
{
    public partial class Sales_GST : Form
    {
        public Sales_GST()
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
                //DataTable dt=new DataTable();
                //if (accid.ToString() == "1")
                //{
                //    connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
                //}
                //if (accid.ToString() == "2")
                //{
                //    connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr1"];
                //}
                //SqlConnection con = new SqlConnection(connectionstring);
                //SqlCommand cmd = new SqlCommand("pr_fetchbillno  '" + cmb_Branch.SelectedValue.ToString() + "','" + accid.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "'", con);
                //dbfunction.Query_Label = "pr_fetchbillno";
                //cmd.Connection.Open();
                //SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                //sqlDA.Fill(dt);
                //cmd.Connection.Close();

                DataTable dt = dbfunction.getTable("pr_fetch_GSTbillno  '" + cmb_Branch.SelectedValue.ToString() + "','" + accid.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "'");
                txt_InvoiceNo.Text = dt.Rows[0][0].ToString();
            }
            catch { }
        }

        int consigneeid = 0;
        int cusid = 0;
        int id = 0;
        int accid = 1;
        public static String connectionstring = "";
        private void button1_Click(object sender, EventArgs e)
        {
            insert();
        }

        int godown = 0;
        public void insert()
        {
            try
            {
                try
                {
                    //if (cmb_name.Text == "")
                    //{
                    //    MessageBox.Show("Please Enter Valid Customer Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    //    cmb_name.Focus();
                    //    return;
                    //}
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
                        if (Txt_PDisc.Text == "")
                        {
                            Txt_PDisc.Text = "0";
                        }
                        //connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
                        //if (accid.ToString() == "1")
                        //{
                        //    dbfunction.Query_Label = "pr_insert_sales";
                        //}
                        //if (accid.ToString() == "2")
                        //{
                        //    dbfunction.Query_Label = "pr_insert_sales_Est";
                        //}
                        SqlConnection con = new SqlConnection(connectionstring);
                        try
                        {
                            con.Open();
                            SqlCommand cmd = new SqlCommand();
                            cmd.Connection = con;
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.CommandText = "pr_insert_GST_Sales";
                            cmd.Parameters.Add("@Sal_Billno", SqlDbType.VarChar).Value = txt_InvoiceNo.Text;
                            cmd.Parameters.Add("@Sal_date", SqlDbType.VarChar).Value = inc_date.Value.ToString("yyyyMMdd");
                            cmd.Parameters.Add("@Sal_prodid", SqlDbType.Int).Value = prod_id.ToString();
                            cmd.Parameters.Add("@Sal_cusid", SqlDbType.Int).Value = cusid.ToString();
                            cmd.Parameters.Add("@Sal_cusname", SqlDbType.VarChar).Value = cmb_name.Text;
                            cmd.Parameters.Add("@Sal_qty", SqlDbType.Decimal).Value = txt_Qty.Text;
                            cmd.Parameters.Add("@Sal_rate", SqlDbType.Decimal).Value = txt_Rate.Text;
                            cmd.Parameters.Add("@Sal_Dis", SqlDbType.Decimal).Value = txt_Disc.Text;
                            cmd.Parameters.Add("@Sal_Branch", SqlDbType.Int).Value = cmb_Branch.SelectedValue.ToString();
                            cmd.Parameters.Add("@Sal_qlty", SqlDbType.VarChar).Value = "";
                            cmd.Parameters.Add("@Sal_size", SqlDbType.VarChar).Value = "";
                            //cmd.Parameters.Add("@Sal_mrp", SqlDbType.Decimal).Value = txt_Disc.Text;
                            cmd.Parameters.Add("@Sal_Recdt", SqlDbType.VarChar).Value = dateTimePicker1.Value.ToString("yyyyMMdd");
                            cmd.Parameters.Add("@Sal_acc", SqlDbType.Int).Value = accid.ToString();
                            cmd.Parameters.Add("@Sal_user", SqlDbType.Int).Value = dbfunction.userid;
                            DataTable dt = dbfunction.getTable("select * from product_master where pm_id='" + prod_id.ToString() + "'");
                            cmd.Parameters.Add("@Sal_AGCom", SqlDbType.Decimal).Value = dt.Rows[0]["pm_AGCom"].ToString();
                            cmd.Parameters.Add("@sal_mrp", SqlDbType.Decimal).Value = dt.Rows[0]["pm_MRPPrice"].ToString();
                            if (check_GST.Checked == true)
                            {
                                cmd.Parameters.Add("@sal_gst", SqlDbType.Decimal).Value = "0";
                            }
                            else
                            {
                                cmd.Parameters.Add("@sal_gst", SqlDbType.Decimal).Value = dt.Rows[0]["pm_GST"].ToString();
                            }
                            cmd.Parameters.Add("@cess", SqlDbType.Decimal).Value = dt.Rows[0]["pm_Cess"].ToString();
                            dt = dbfunction.getTable("select * from customer_master where cus_id='" + cusid.ToString() + "'");
                            if (dt.Rows.Count > 0)
                            {
                                cmd.Parameters.Add("@sal_gstin", SqlDbType.VarChar).Value = dt.Rows[0]["Cus_GSTIN"].ToString();
                            }
                            else
                            {
                                cmd.Parameters.Add("@sal_gstin", SqlDbType.VarChar).Value = "";
                            }
                            cmd.Parameters.Add("@sal_Godown", SqlDbType.Int).Value = gdid.ToString();
                            cmd.Parameters.Add("@sal_Route", SqlDbType.VarChar).Value = Route_Name.Text;
                            cmd.Parameters.Add("@sal_pdiscper", SqlDbType.Decimal).Value = Txt_PDisc.Text;
                            cmd.Parameters.Add("@sal_accid", SqlDbType.VarChar).Value = accid.ToString();//txt_SerialNo.Text;
                            cmd.Parameters.Add("@sal_consignee", SqlDbType.VarChar).Value = consigneeid.ToString();//txt_SerialNo.Text;
                            string taxval = "";
                            if (radio_Incl.Checked == true)
                            {
                                taxval = "Incl.Tax";
                            }
                            if (radio_Excl.Checked == true)
                            {
                                taxval = "Excl.Tax";
                            }
                            cmd.Parameters.Add("@sal_taxtype", SqlDbType.VarChar).Value = taxval.ToString();//txt_SerialNo.Text;
                            cmd.Parameters.Add("@rate", SqlDbType.VarChar).Value = prate.ToString();//txt_SerialNo.Text;
                            cmd.Parameters.Add("@srate", SqlDbType.VarChar).Value = srate.ToString();//txt_SerialNo.Text;
                            cmd.ExecuteNonQuery();
                            cmd.Connection.Close();
                            //MessageBox.Show(txt_Product.Text + " Details Saved Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            update_Freight_Disc();
                            fetch_record();
                            clear();
                            dataGridView1.FirstDisplayedScrollingRowIndex = dataGridView1.Rows.Count - 1;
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

        public void fetch_record()
        {
            try
            {
                tot = 0m;
                //DataTable dt = new DataTable();
                try
                {

                    //SqlConnection con = new SqlConnection(connectionstring);
                    //SqlCommand cmd = new SqlCommand("Pr_fetch_Sales_details  '" + txt_InvoiceNo.Text + "','" + cmb_Branch.SelectedValue.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "'", con);
                    //dbfunction.Query_Label = "Pr_fetch_Sales_details";
                    //cmd.Connection.Open();
                    //SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                    //sqlDA.Fill(dt);
                    //cmd.Connection.Close();
                    DataTable dt = dbfunction.getTable("Pr_fetch_GST_Sales_details  '" + txt_InvoiceNo.Text + "','" + cmb_Branch.SelectedValue.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + accid.ToString() + "'");
                    dbfunction.Query_Label = "Pr_fetch_GST_Sales_details";
                    dataGridView1.DataSource = dt;
                    dbfunction.DGVStyle(dataGridView1, "2", "");
                    dataGridView1.Columns[0].Width = 50;
                    dataGridView1.Columns["Product Name"].Width = 350;
                    dataGridView1.Columns["ID"].Visible = false;
                    dataGridView1.Columns["Purrate"].Visible = false;
                    dataGridView1.Columns["RateType"].Visible = false;
                    dataGridView1.Columns["Disc"].Visible = false;
                    dataGridView1.Columns["Cess"].Visible = false;
                    dataGridView1.Columns["Crate"].Visible = false;
                    dataGridView1.Columns["GenNo"].Visible = false;
                    try
                    {
                        GenNo = dataGridView1.Rows[0].Cells["GenNo"].Value.ToString();
                    }
                    catch { }
                    if (dt.Rows.Count > 0)
                    {
                        cmb_Branch.Enabled = false;
                        txt_InvoiceNo.ReadOnly = true;
                        inc_date.Enabled = false;
                        //cmb_name.Enabled = false;
                        dateTimePicker1.Enabled = false;
                        txt_InvoiceNo.Enabled = false;
                        //txt_Consignee.Enabled = false;
                    }
                    else
                    {
                        cmb_Branch.Enabled = true;
                        txt_InvoiceNo.ReadOnly = false;
                        inc_date.Enabled = true;
                        //cmb_name.Enabled = true;
                        dateTimePicker1.Enabled = true;
                        txt_InvoiceNo.Enabled = true;
                        //txt_Consignee.Enabled = true;
                        //txt_InvoiceNo.Text = "";
                        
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

                        //if (decimal.Parse(dataGridView1.Rows[i].Cells["Net"].Value.ToString()) <= decimal.Parse(dataGridView1.Rows[i].Cells["PurRate"].Value.ToString()))
                        //{
                        //    dataGridView1.Rows[i].DefaultCellStyle.ForeColor = Color.DarkRed;
                        //}
                    }
                    lbl_SubTot.Text = (tot_taxable + tot_disc).ToString("0.00");
                    lbl_Items.Text = "Total Qty (" + dt.Rows.Count.ToString() + ")";
                    lbl_Qty.Text = tot_qty.ToString("0.00");
                    lbl_Disc.Text = tot_disc.ToString("0.00");
                    lbl_Taxableval.Text = tot_taxable.ToString("0.00");
                    //lbl_PurVal.Text = tot_pur.ToString("0.00");
                    string prodfit="";
                    if ((tot - tot_pur) > 0)
                    {
                        prodfit = "PROFIT - "+(tot - tot_pur).ToString("0.00");
                    }
                    else
                    {
                        prodfit = "LOSS - "+(tot_pur-tot).ToString("0.00");
                    }
                    lbl_Profit.Text = "Purchase(Rs) - "+tot_pur.ToString("0.00")+" " + prodfit.ToString();
                    GSTAmt.Text = tot_GST.ToString("0.00");
                    //CessAmt.Text = tot_cess.ToString("0.00");
                    //lbl_Roundoff.Text = (decimal.Parse(Math.Round(tot).ToString("0.00")) - tot).ToString("0.00");
                    txt_NetAmt.Text = decimal.Parse(Math.Round(tot).ToString("0")).ToString("0.00");
                    textBox5.Text = txt_NetAmt.Text;
                    calc_bal();
                    update_Balance();
                }
                catch (Exception ex)
                {

                }
                //DataTable dt = dbfunction.getTable("Pr_fetch_Purchase_details '" + cmb_name.SelectedValue.ToString() + "','" + txt_InvoiceNo.Text + "','" + cmb_Branch.SelectedValue.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "'");
            }
            catch { }
        }

        string GenNo = "";
        public void update_Balance()
        {
            //try
            //{
            //    decimal paid = 0m;
            //    //if (cmb_Payment.Text != "CREDIT")
            //    //{
            //    //    paid = decimal.Parse(txt_NetAmt.Text);
            //    //}
            //    //else
            //    {
            //        paid = decimal.Parse(txt_Paid.Text);
            //    }
            //    dbfunction.getTable("pr_insert_Balance '" + cusid.ToString() + "','" + txt_InvoiceNo.Text + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + 
            //        cmb_Branch.SelectedValue.ToString() + "','SALES','" + inc_date.Value.ToString("yyyyMMdd") + "','" + txt_NetAmt.Text + "','" +
            //        paid.ToString() + "',0,'S','" + cmb_Payment.Text + "','" + txt_InvoiceNo.Text + "','SALES BILL','','" + dbfunction.userid + "','B',0,'" + 
            //        txt_InvoiceNo.Text + "','" + dbfunction.Acc_ID + "','" + GenNo.ToString() + "'");
            //}
            //catch { }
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
                decimal freight = 0m;
                try
                {
                    freight = decimal.Parse(txt_Freight.Text);
                }
                catch { }
                decimal odisc = 0m;
                try
                {
                    odisc = decimal.Parse(txt_oDisc.Text);
                }
                catch { }
                decimal interest = 0m;
                try
                {
                    interest = decimal.Parse(txt_Interest.Text);
                }
                catch { }
                decimal months = 0m;
                try
                {
                    months = decimal.Parse(txt_Months.Text);
                }
                catch { }
                decimal odisper = 0m;
                try
                {
                    odisper = decimal.Parse(txt_ODiscper.Text);
                }
                catch { }
                decimal tdis = 0m;
                try
                {
                    tdis = decimal.Parse(txt_TDisc.Text);
                }
                catch { }
                dbfunction.getTable("pr_update_GST_Sales_bill '" + txt_InvoiceNo.Text + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" +
                  freight.ToString() + "','" + tdis.ToString() + "','" + odisper.ToString() + "','" + odisc.ToString() + "','" +
                  cmb_Branch.SelectedValue.ToString() + "','" + txt_Bundle.Text + "','" + cmb_Transport.Text + "','" +
                  cmb_Payment.Text + "','" + cmb_vehicle.Text + "','" + AG.ToString() + "','" + bank.ToString() + "','" +
                  lbl_cus.Text + "','" + cusid.ToString() + "','" + txt_Paid.Text + "','" + txt_Cash.Text + "','" + txt_Card.Text + "','" +
                  months.ToString() + "','" + interest.ToString() + "','" + cmb_name.Text + "','" + Route_Name.Text + "','" + accid.ToString() + "','" + consigneeid.ToString() + "'");
                dbfunction.Query_Label = "pr_update_GST_Sales_bill";
                //cmd.Connection.Open();
                //SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                //sqlDA.Fill(dt);
                //cmd.Connection.Close();
                   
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
            label10.Text = "PRODUCT";
            id = 0;
            prod_id = 0;
            txt_Rate.Text = "";
            txt_Qty.Text = "1";
            Txt_PDisc.Text = "";
            txt_Disc.Text = "";
            txt_Product.Text = "";
            txt_Product.Focus();
            //fetch_product();
            txt_SerialNo.Enabled = false;
            txt_SerialNo.Text = "";
            FETCH_group();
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
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    SendKeys.Send("{TAB}");
                }
                if (e.KeyCode == Keys.Escape)
                {
                    this.Close();
                }
                if (e.KeyCode == Keys.F11)
                {
                    txt_ODiscper.Focus();
                }
                if (e.KeyCode == Keys.F9)
                {
                    //txt_ODiscper.Focus();
                    try
                    {
                        if (lbl_Profit.Visible == true)
                        {
                            lbl_Profit.Visible = false;
                            //return;
                        }
                        else if (lbl_Profit.Visible == false)
                        {
                            lbl_Profit.Visible = true;
                        }
                    }
                    catch { }
                    try
                    {
                        if (groupBox3.Visible == true)
                        {
                            groupBox3.Visible = false;
                            //return;
                        }
                        else if (groupBox3.Visible == false)
                        {
                            groupBox3.Visible = true;
                        }
                    }
                    catch { }
                }
                if (e.KeyCode == Keys.F10)
                {
                    Master.ProductMaster obj = new Genuine_WS.Master.ProductMaster();
                    obj.Size = new System.Drawing.Size(this.Width - 50, this.Height - 90);
                    obj.Location = new Point(50, 120);
                    obj.Show();
                    obj.BringToFront();
                }
                if (e.KeyCode == Keys.F12)
                {
                    tabControl1.SelectedIndex = 2;
                }
                if (e.KeyCode == Keys.F6)
                {
                    billstatus = "P"; 
                    if (accid == 1)
                    {
                        printcounts = 3;
                    }
                    else
                    {
                        printcounts = 1;
                    }
                    SAVE();
                }
                if (e.KeyCode == Keys.F7)
                {
                    try
                    {
                        if (txt_InvoiceNo.Text == "")
                        {
                            bstatus = "E";
                        }
                        else
                        {
                            bstatus = "N";
                        }
                        fetch_bills();
                    }
                    catch { }
                }
            }
            catch { }
        }

        public void fetch_state()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from state_master");
                cmb_Nstate.DataSource = dt;
                cmb_Nstate.DisplayMember = "State_Name";
                cmb_Nstate.ValueMember = "State_ID";
                cmb_Nstate.SelectedIndex = -1;
            }
            catch { }
        
            try
            {
                DataTable dt = dbfunction.getTable("select distinct cus_city from customer_master where cus_status='A'");
                cmb_Ncity.DataSource = dt;
                cmb_Ncity.DisplayMember = "cus_city";
                cmb_Ncity.ValueMember = "cus_city";
                cmb_Ncity.SelectedIndex = -1;
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.getTable("select distinct cus_name from customer_master where cus_status='A'");
                cmb_NCustomer.DataSource = dt;
                cmb_NCustomer.DisplayMember = "cus_name";
                cmb_NCustomer.ValueMember = "cus_name";
                cmb_NCustomer.SelectedIndex = -1;
            }
            catch { }
        }

        private void CustomerMaster_Load(object sender, EventArgs e)
        {
            try
            {
                connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
                accid = int.Parse(dbfunction.Acc_ID);
                if (dbfunction.Acc_ID == "1")
                {
                    //connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
                    check_GST.Visible = false;
                    this.Text = "SALES";
                }
                else
                {
                    //connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr1"];
                    //accid = 2;
                    check_GST.Visible = true;
                    groupBox2.Visible = true;
                    this.Text = "SALES-ESTIMATION";
                }
                radioButton1.Checked = true;
                fetch_cuslist();
                fetch_state();
                //cmb_Payment.Text = "CREDIT";
                fetch_customer("S");
                fetch_combo();
                fetch_branch();
                DataTable dt = dbfunction.getTable("select * from branch_master where branch_id='" + cmb_Branch.SelectedValue.ToString() + "'");
                if (dt.Rows[0]["Branch_SalGST"].ToString() == "Incl.Tax")
                {
                    radio_Incl.Checked = true;
                }
                //if (dt.Rows[0]["Branch_PurVal"].ToString() == "Excl.Tax")
                else
                {
                    radio_Excl.Checked = true;
                }

                fetch_Route();
                //fetch_product();
                fetch_Route1();
                fetch_record();
                fetch_default();
                FETCH_group();
                fetch_Paytype();

                dgvproducts.Columns["Brand"].Width = 60;
                dgvproducts.Columns["Code"].Width = 60;
                dgvproducts.Columns["Price"].Width = 60;
                dgvproducts.Columns["MRP"].Width = 60;
                dgvproducts.Columns["GST%"].Width = 50;
                dgvproducts.Columns["Stock"].Width = 80;
                dgvproducts.Columns["Product"].Width = 330;
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.getTable("select * from Rights_assign where RA_Menuid=38");
                if (dt.Rows.Count > 0)
                {
                    //Sales_Check.Visible = false;
                }
            }
            catch { }
        }

        public void fetch_Paytype()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select Pay_id,pay_AccName from payment_type where Pay_status='A'");
                cmb_Payment.DataSource = dt;
                cmb_Payment.DisplayMember = "pay_AccName";
                cmb_Payment.ValueMember = "Pay_id";
                cmb_Payment.SelectedIndex = 0;
            }
            catch { }
        }

        public void FETCH_group()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select distinct pm_tname from product_master where pm_status='A'");
                cmb_Group.DataSource = dt;
                cmb_Group.DisplayMember = "pm_tname";
                cmb_Group.ValueMember = "pm_tname";
                cmb_Group.SelectedIndex = -1;
            }
            catch { }
        }
       
        public void fetch_default()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from Branch_Master where Branch_id='" + cmb_Branch.SelectedValue.ToString() + "'");
                cmb_PrintType.Text = dt.Rows[0]["Branch_SalBill"].ToString();
            }
            catch { }
        }

        public void fetch_product()
        {
            try
            {
                DataTable dt = new DataTable();
                try
                {
                    dt = dbfunction.getTable("pr_search_product_GSTSales '" + cmb_type.Text + "','" + branchid.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + accid.ToString() + "'");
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
                dgvproducts.Columns["Barcode"].Visible = false;
                dgvproducts.Columns["pm_TName"].Visible = false;
                dgvproducts.Columns["GoDown"].Visible = false;
                dgvproducts.Columns["GID"].Visible = false;
                dgvproducts.Columns["GDID"].Visible = false;
            }
            catch { }
        }

        public void fetch_branch()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_Branch_subid '" + dbfunction.Branch + "'");
                cmb_Branch.DataSource = dt;
                cmb_Branch.DisplayMember = "Branch_Code";
                cmb_Branch.ValueMember = "Branch_ID";
                cmb_Branch.SelectedIndex = 0;
                fetch_bank();
            }
            catch { }

            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_Branch_subid '" + dbfunction.Branch + "'");
                cmb_branch_rpt.DataSource = dt;
                cmb_branch_rpt.DisplayMember = "Branch_Code";
                cmb_branch_rpt.ValueMember = "Branch_ID";
                cmb_branch_rpt.SelectedIndex = 0;
            }
            catch { }

        }

        public void fetch_bank()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select Bank_id as ID,Bank_code as Name from Bank_master where Bank_status='A' and bank_branchid='" + cmb_Branch.SelectedValue.ToString() + "'");
                cmb_Bank.DataSource = dt;
                cmb_Bank.DisplayMember = "Name";
                cmb_Bank.ValueMember = "ID";
                cmb_Bank.SelectedIndex = 0;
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
                DataTable dt = dbfunction.getTable("select AG_id as ID,AG_name as Name from Agent_Master where AG_status='A'");
                cmb_Agent.DataSource = dt;
                cmb_Agent.DisplayMember = "Name";
                cmb_Agent.ValueMember = "ID";
                cmb_Agent.SelectedIndex = -1;
            }
            catch { }

            try
            {
                //DataTable dt = new DataTable();
                //if (accid.ToString() == "1")
                //{
                //    connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
                //}
                //if (accid.ToString() == "2")
                //{
                //    connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr1"];
                //}
                //SqlConnection con = new SqlConnection(connectionstring);
                //SqlCommand cmd = new SqlCommand("SELECT DISTInct sal_transport FROM Sales where sal_transport!=''", con);
                //cmd.Connection.Open();
                //SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                //sqlDA.Fill(dt);
                //cmd.Connection.Close();

                DataTable dt = dbfunction.getTable("SELECT DISTInct sal_transport FROM GST_Sales where sal_transport!=''");
                cmb_Transport.DataSource = dt;
                cmb_Transport.DisplayMember = "sal_transport";
                cmb_Transport.ValueMember = "sal_transport";
                cmb_Transport.SelectedIndex = -1;
            }
            catch { }

            try
            {
                //DataTable dt = new DataTable();
                //if (accid.ToString() == "1")
                //{
                //    connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
                //}
                //if (accid.ToString() == "2")
                //{
                //    connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr1"];
                //}
                //SqlConnection con = new SqlConnection(connectionstring);
                //SqlCommand cmd = new SqlCommand("SELECT DISTInct sal_vehicle FROM Sales where sal_transport!=''", con);
                //cmd.Connection.Open();
                //SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                //sqlDA.Fill(dt);
                //cmd.Connection.Close();

                DataTable dt = dbfunction.getTable("SELECT DISTInct sal_vehicle FROM GST_Sales where sal_transport!=''");
                cmb_vehicle.DataSource = dt;
                cmb_vehicle.DisplayMember = "sal_vehicle";
                cmb_vehicle.ValueMember = "sal_vehicle";
                cmb_vehicle.SelectedIndex = -1;
            }
            catch { }
        }
       
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                fetch_product();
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
                        //DataTable dt = new DataTable();
                        //if (accid.ToString() == "1")
                        //{
                        //    connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
                        //}
                        //if (accid.ToString() == "2")
                        //{
                        //    connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr1"];
                        //} 
                        //SqlConnection con = new SqlConnection(connectionstring);
                        //SqlCommand cmd = new SqlCommand("pr_delete_sales_id '" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "','" + dbfunction.userid + "'", con);
                        //dbfunction.Query_Label = "pr_delete_sales_id";
                        //cmd.Connection.Open();
                        //SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                        //sqlDA.Fill(dt);
                        //cmd.Connection.Close();

                        dbfunction.getTable("pr_delete_GST_Sales_id '" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "','" + dbfunction.userid + "'");
                        dbfunction.Query_Label = "pr_delete_GST_Sales_id";
                        fetch_record();
                        //fetch_product();
                    }
                }
            }
            catch { }
        }

        string save_type = "";
        int gdid = 0;
        public void Get_prod()
        {
            try
            {
                prod_id = int.Parse(dgvproducts.SelectedRows[0].Cells["ID"].Value.ToString());
                txt_Rate.Text = (decimal.Parse(dgvproducts.SelectedRows[0].Cells["Price"].Value.ToString())).ToString();
                stock = decimal.Parse(dgvproducts.SelectedRows[0].Cells["Box Stock"].Value.ToString());
                gdid = int.Parse(dgvproducts.SelectedRows[0].Cells["GDID"].Value.ToString());
                save_type = (dgvproducts.SelectedRows[0].Cells["RateType"].Value.ToString());
                srate = decimal.Parse(dgvproducts.SelectedRows[0].Cells["Price"].Value.ToString());
                prate = decimal.Parse(dgvproducts.SelectedRows[0].Cells["PRate"].Value.ToString());
                if (stock <= 0)
                {
                    label10.Text = "PRODUCT - NO STOCK";
                }
                else
                {
                    label10.Text = "PRODUCT - STOCK : " + stock.ToString();
                }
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
            //    if (accid.ToString() == "1")
            //    {
            //        connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
            //    }
            //    if (accid.ToString() == "2")
            //    {
            //        connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr1"];
            //    }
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
        string tyre = "";
        decimal prate = 0m;
        decimal srate = 0m;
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
            //fetch_product();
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
                paid();
            }
        }

        public void fetch_oldrecord()
        {
            try
            {
                //DataTable dt = new DataTable();
                //if (accid.ToString() == "1")
                //{
                //    connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
                //}
                //if (accid.ToString() == "2")
                //{
                //    connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr1"];
                //}
                //SqlConnection con = new SqlConnection(connectionstring);
                //SqlCommand cmd = new SqlCommand("pr_get_Sales_records '" + txt_InvoiceNo.Text + "','" + cmb_Branch.SelectedValue.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + accid.ToString() + "'", con);
                //dbfunction.Query_Label = "pr_get_Sales_records";
                //cmd.Connection.Open();
                //SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                //sqlDA.Fill(dt);
                //cmd.Connection.Close();

                DataTable dt = dbfunction.getTable("pr_get_GST_Sales_records '" + txt_InvoiceNo.Text + "','" + cmb_Branch.SelectedValue.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + accid.ToString() + "'");
                dbfunction.Query_Label = "pr_get_GST_Sales_records";
                //dateTimePicker1.Value = DateTime.Parse(dt.Rows[0]["Sal_Recdt"].ToString());
                inc_date.Value = DateTime.Parse(dt.Rows[0]["Sal_date"].ToString());
                txt_Cash.Text = dt.Rows[0]["Cash"].ToString();
                txt_Card.Text = dt.Rows[0]["Card"].ToString();
                cmb_Payment.Text = dt.Rows[0]["Payment"].ToString();
                cmb_Transport.Text = dt.Rows[0]["Transport"].ToString();
                cmb_vehicle.Text = dt.Rows[0]["Vehicle"].ToString();
                lbl_cus.Text = dt.Rows[0]["Customer"].ToString();
                cmb_name.Text = dt.Rows[0]["CellNo"].ToString();
                txt_Consignee.Text = dt.Rows[0]["Consigneename"].ToString();
                cmb_type.Text = dt.Rows[0]["PType"].ToString();
                Route_Name.Text = dt.Rows[0]["RouteName"].ToString();
                cmb_CellNo.Text = dt.Rows[0]["CellNo"].ToString();
                //txt_Paid.Text = dt.Rows[0]["PaidAmt"].ToString();
                cusid = int.Parse(dt.Rows[0]["Cusid"].ToString());
                consigneeid = int.Parse(dt.Rows[0]["Consignee"].ToString());
                panel_NCustomer.Visible = false;
                DGV_Customer.Visible = false;
                try
                {
                    cmb_Bank.SelectedValue = int.Parse(dt.Rows[0]["Bankid"].ToString());
                    cmb_Agent.SelectedValue = int.Parse(dt.Rows[0]["Agent"].ToString());
                }
                catch { }
                txt_Bundle.Text = dt.Rows[0]["Bundle"].ToString();
                txt_oDisc.Text = dt.Rows[0]["Disc"].ToString();
                txt_ODiscper.Text = dt.Rows[0]["Discper"].ToString();
                txt_Freight.Text = dt.Rows[0]["Freight"].ToString();
                txt_TDisc.Text = dt.Rows[0]["TDisc"].ToString();
                fetch_Balance();
                Sales_Check.Checked = false;
                fetch_ob();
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
            billstatus = "P";
            if (accid == 1)
            {
                printcounts = 3;
            }
            else
            {
                printcounts = 1;
            }
            SAVE();
        }

        string copy_type = "";
        int printcounts = 0;
        public void SAVE()
        {
            try
            {
                //if (cusid == 0)
                //{
                //    cmb_Payment.Text = "Cash";
                //}
               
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
                if (txt_Cash.Text == "")
                {
                    txt_Cash.Text = "0";
                }
                if (txt_Card.Text == "")
                {
                    txt_Card.Text = "0";
                }
                if (cmb_Payment.Text == "Cash")
                {
                    try
                    {
                        if (decimal.Parse(txt_Paid.Text) == 0)
                        {
                            txt_Cash.Text = txt_NetAmt.Text;
                        }
                    }
                    catch 
                    {
                        txt_Cash.Text = txt_NetAmt.Text;
                    }
                }
                 if (txt_oDisc.Text == "")
                {
                    txt_oDisc.Text = "0";
                }
                if (txt_Freight.Text == "")
                {
                    txt_Freight.Text = "0";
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

                update_Freight_Disc();
                update_payment();
                update_Balance();
                dbfunction.getTable("update Branch_Master set Branch_salbill='" + cmb_PrintType.Text + "' where Branch_id='" + cmb_Branch.SelectedValue.ToString() + "'");
                if (billstatus!="S")
                {
                    //DialogResult result = MessageBox.Show("Do You Want to Print PDF, Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    //if (result == DialogResult.Yes)
                    if (cmb_PrintType.Text == "DOC")
                    {
                        cmb_Copies.Text = "1";
                        print_3inch.PrinterSettings.Copies = 1;
                        print_3inch.PrinterSettings.PrinterName = dbfunction.Doc_Printer;
                        print_3inch.Print();
                    }
                    else
                    {
                       print_PDF_Format1();
                    }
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

                //dbfunction.getTable("pr_update_payment '" + txt_InvoiceNo.Text + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + cusid.ToString() + "','" + cmb_Payment.Text + "','" + txt_Paid.Text + "','Sales','SAL','S','" + bank.ToString() + "','" + dbfunction.userid + "','" + dbfunction.Acc_status + "','"+cmb_Branch.SelectedValue.ToString()+"'");
            }
            catch { }
        }

        public void print_PDF_Format1()
        {
            try
            {

                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                try
                {
                    ReportData = dbfunction.getTable("pr_fetch_GST_BillPrint '" + cusid.ToString() + "','" + txt_InvoiceNo.Text + "','" + cmb_Branch.SelectedValue.ToString() + "','" +
                        accid.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + cmb_Copies.Text + "'");
                }
                catch
                {
                }

                try
                {
                    //SetDefaultPrinter(dbFunctions.Printer_Default);
                    SetDefaultPrinter(dbfunction.Print_Default);
                }
                catch { }
                if (check_GST.Checked == false)
                {
                    if (cmb_PrintType.Text == "L-1")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4L_1Landsc();
                    }
                    if (cmb_PrintType.Text == "L-2")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4L_2Landsc();
                    }
                    if (cmb_PrintType.Text == "A4-1")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4_1();
                    }
                    if (cmb_PrintType.Text == "A4-2")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4_2();
                    }
                    if (cmb_PrintType.Text == "A4-3")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4_3();
                    }
                     if (cmb_PrintType.Text == "A5-1")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A5_1();
                    }
                     if (cmb_PrintType.Text == "A5-2")
                     {
                         oRpt = new Genuine_WS.Sales.GST_BillFormat_A5_2();
                     }
                }
                else
                {
                    if (cmb_PrintType.Text == "A4-3")
                    {
                        oRpt = new Genuine_WS.Sales.EST_BillFormat_A4_3();
                    }
                    else
                    {
                        oRpt = new Genuine_WS.Sales.Est_BillFormat_A4_2();
                    }
                }
                try
                {
                    int amount = int.Parse(decimal.Parse(txt_NetAmt.Text).ToString("0"));
                    oRpt.DataDefinition.FormulaFields["amount_words"].Text = "'" + NumbersToWords(amount) + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Name"].Text = "'" + ReportData.Rows[0]["BranchName"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Phone"].Text = "'" + ReportData.Rows[0]["BPhone1"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + ReportData.Rows[0]["BAddress1"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Addr2"].Text = "'" + ReportData.Rows[0]["BAddress2"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_GSTIN"].Text = "'" + ReportData.Rows[0]["BGSTNo"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Email"].Text = "'" + ReportData.Rows[0]["BEmail"].ToString() + "'";
                    //oRpt.DataDefinition.FormulaFields["Branch_License"].Text = "'" + ReportData.Rows[0]["BTerms2"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["bank"].Text = "'" + ReportData.Rows[0]["BBank"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["accno"].Text = "'" + ReportData.Rows[0]["BAccNo"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["ifsc"].Text = "'" + ReportData.Rows[0]["BIFSC"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch"].Text = "'" + ReportData.Rows[0]["BBranch"].ToString() + "'";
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
                    if (accid == 1)
                    {
                        CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(System.Configuration.ConfigurationSettings.AppSettings["FileSavePath_GST"].ToString(), "'" + drpl.Rows[0][0].ToString() + "'.pdf");
                    }
                    else
                    {
                        CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(System.Configuration.ConfigurationSettings.AppSettings["FileSavePath_EST"].ToString(), "'" + drpl.Rows[0][0].ToString() + "'.pdf");
                    }
                    CrExportOptions = oRpt.ExportOptions;
                    var _with1 = CrExportOptions;
                    _with1.ExportDestinationType = ExportDestinationType.DiskFile;
                    _with1.ExportFormatType = ExportFormatType.PortableDocFormat;
                    _with1.DestinationOptions = CrDiskFileDestinationOptions;
                    _with1.FormatOptions = CrFormatTypeOptions;
                    oRpt.Export();
                    {

                        {
                        }
                        if (billstatus == "V")
                        {
                            System.Diagnostics.Process.Start(CrDiskFileDestinationOptions.DiskFileName);
                        }
                        if (billstatus == "P")
                        {
                            //DialogResult result = MessageBox.Show("Do You Want to Print-" + copy_type.ToString() + ", Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                            //if (result == DialogResult.Yes)
                            {
                                PrintPDFs(CrDiskFileDestinationOptions.DiskFileName);
                            }
                            //oRpt.PrintToPrinter(1, false, 0, 0);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error 1 : " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error 2 : " + ex.Message);
            }

        }

        public static void SetDefaultPrinter(string printername)
        {
            var type = Type.GetTypeFromProgID("WScript.Network");
            var instance = Activator.CreateInstance(type);
            type.InvokeMember("SetDefaultPrinter", System.Reflection.BindingFlags.InvokeMethod, null, instance, new object[] { printername });
        }

         public static string Acropat = System.Configuration.ConfigurationSettings.AppSettings["Acropat_Reader_Path"];
         public static Boolean PrintPDFs(string pdfFileName)
         {
             try
             {
                 Process proc = new Process();
                 proc.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
                 proc.StartInfo.Verb = "print";

                 //Define location of adobe reader/command line
                 //switches to launch adobe in "print" mode
                 proc.StartInfo.FileName = Acropat;//@"C:\Program Files\Adobe\Reader 9.0\Reader\AcroRd32.exe";
                 proc.StartInfo.Arguments = String.Format(@"/p /h {0}", pdfFileName);
                 proc.StartInfo.UseShellExecute = false;
                 proc.StartInfo.CreateNoWindow = true;


                 proc.Start();
                 proc.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
                 if (proc.HasExited == false)
                 {
                     proc.WaitForExit(10000);
                 }

                 proc.EnableRaisingEvents = true;

                 proc.Close();
                 KillAdobe("AcroRd32");
                 return true;
             }
             catch (Exception xe)
             {
                 return false;
             }
         }

         //For whatever reason, sometimes adobe likes to be a stage 5 clinger.
         //So here we kill it with fire.
         private static bool KillAdobe(string name)
         {
             foreach (Process clsProcess in Process.GetProcesses().Where(
                 clsProcess => clsProcess.ProcessName.StartsWith(name)))
             {
                 clsProcess.Kill();
                 return true;
             }
             return false;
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
                //cmb_Branch.Focus();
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
                //cmb_Payment.Text = "CREDIT";
                check_GST.Checked = false;
                txt_Card.Text = "0.00";
                txt_Cash.Text = "0.00";
                txt_Consignee.Text = "";
                txt_TDisc.Text = "0.00";
                txt_OB.Text = "0.00";
                txt_BillOb.Text = "0.00";
                txt_oBalance.Text = "0.00";
                lbl_cus.Text = "--";
                txt_Product.Focus();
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
                //DataTable dt = new DataTable();
                ////if (accid.ToString() == "1")
                //{
                //    connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
                //}
                ////if (accid.ToString() == "2")
                ////{
                ////    connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr1"];
                ////} 
                //SqlConnection con = new SqlConnection(connectionstring);
                //SqlCommand cmd = new SqlCommand("Pr_fetch_Sales_InvoiceWise '" + Fdate.Value.ToString("yyyyMMdd") + "','" + Tdate.Value.ToString("yyyyMMdd") + "','" + cmb_branch_rpt.Text + "','','','" + accid.ToString() + "'", con);
                //dbfunction.Query_Label = "Pr_fetch_Sales_InvoiceWise";
                //cmd.Connection.Open();
                //SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                //sqlDA.Fill(dt);
                //cmd.Connection.Close();

                DataTable dt = dbfunction.getTable("Pr_fetch_GST_Sales_Invoicewise '" + Fdate.Value.ToString("yyyyMMdd") + "','" + Tdate.Value.ToString("yyyyMMdd") + "','" + cmb_branch_rpt.Text + "','','','" + accid.ToString() + "'");
                dbfunction.Query_Label = "Pr_fetch_GST_Sales_Invoicewise";
                dataGridView2.DataSource = dt;
                dbfunction.DGVStyle(dataGridView2, "1", "");
                dataGridView2.Columns["odt"].Visible = false;
                dataGridView2.Columns["Freight"].Visible = false;
                dataGridView2.Columns["ODisc"].Visible = false;
                dataGridView2.Columns["CessAmount"].Visible = false;
                dataGridView2.Columns["Qty"].Visible = false;
                dataGridView2.Columns["Dis"].Visible = false;
                dataGridView2.Columns["PurRate"].Visible = false;

                dataGridView2.Columns["Total"].Visible = false;
                dataGridView2.Columns["Customer"].Width = 200;
                dataGridView2.Columns[0].Width = 50;
                dataGridView2.Columns[1].Width = 50;
                dataGridView2.Columns[2].Width = 50;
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
                decimal tot_Pur = 0m;
                
                for (int i = 0; i < dataGridView2.Rows.Count; i++)
                {
                    tot_Pur += decimal.Parse(dataGridView2.Rows[i].Cells["PurRate"].Value.ToString());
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
                lbl_RptPur.Text = tot_Pur.ToString("0.00");
                lbl_RptProfit.Text = (tot-tot_Pur).ToString("0.00");
            }
            catch { }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    txt_InvoiceNo.Text = dataGridView2.Rows[e.RowIndex].Cells["BillNo"].Value.ToString();
                    inc_date.Value = DateTime.Parse(dataGridView2.Rows[e.RowIndex].Cells["Date"].Value.ToString());
                    //cusid = int.Parse(dataGridView2.Rows[e.RowIndex].Cells["Supid"].Value.ToString());
                    cmb_Branch.Text = cmb_branch_rpt.Text;

                    fetch_oldrecord();
                    fetch_record();
                    tabControl1.SelectedIndex = 0;
                    paid();
                    txt_Product.Focus();
                }
                if (e.ColumnIndex == 1)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Delete Sales bill Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("pr_delete_GST_Sales_bill '" + dataGridView2.Rows[e.RowIndex].Cells["BillNo"].Value.ToString() + "','" + dbfunction.userid + "'");
                        fetch_report();
                    }
                }
                if (e.ColumnIndex == 2)
                {
                    txt_InvoiceNo.Text = dataGridView2.Rows[e.RowIndex].Cells["BillNo"].Value.ToString();
                    inc_date.Value = DateTime.Parse(dataGridView2.Rows[e.RowIndex].Cells["Date"].Value.ToString());
                    //cusid = int.Parse(dataGridView2.Rows[e.RowIndex].Cells["Supid"].Value.ToString());
                    cmb_Branch.Text = cmb_branch_rpt.Text;
                    billstatus = "V";
                    print_PDF_Format1();
                    new_bill();
                }
            }
            catch { }
        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            { 
                //DataTable dt = new DataTable();
                //if (accid.ToString() == "1")
                //{
                //    connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
                //}
                //if (accid.ToString() == "2")
                //{
                //    connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr1"];
                //}
                //SqlConnection con = new SqlConnection(connectionstring);
                //SqlCommand cmd = new SqlCommand("pr_update_sales '" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "','" + dataGridView1.Rows[e.RowIndex].Cells["Qty"].Value.ToString() + "','" + dataGridView1.Rows[e.RowIndex].Cells["Rate"].Value.ToString() + "','" + dataGridView1.Rows[e.RowIndex].Cells["Disc%"].Value.ToString() + "'", con);
                //dbfunction.Query_Label = "pr_update_sales";
                //cmd.Connection.Open();
                //SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                //sqlDA.Fill(dt);
                //cmd.Connection.Close();

                DataTable dt = dbfunction.getTable("pr_update_GST_Sales '" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "','" + dataGridView1.Rows[e.RowIndex].Cells["Qty"].Value.ToString() + "','" + dataGridView1.Rows[e.RowIndex].Cells["Rate"].Value.ToString() + "','" + dataGridView1.Rows[e.RowIndex].Cells["Disc%"].Value.ToString() + "'");
                dbfunction.Query_Label = "pr_update_GST_Sales";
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
                //DataTable dt = dbfunction.getTable("select SM_SalConcept from settings_menu where SM_Branch='" + cmb_Branch.SelectedValue.ToString() + "'");
                //if (dt.Rows[0]["SM_SalConcept"].ToString() == "PUR")
                if(save_type=="PURCHASE")
                {
                    if (decimal.Parse(txt_Qty.Text) > stock)
                    {
                        MessageBox.Show("Enter Minimum Qty then Stock Qty", "Stock Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txt_Qty.Text = "";
                    }
                }
            }
            catch { }
        }

        private void cmb_type_SelectedIndexChanged(object sender, EventArgs e)
        {
            //fetch_product();
        }

        private void cmb_name_TextChanged(object sender, EventArgs e)
        {
            try
            {
                fetch_customer("S");
                cus_search(cmb_name.Text);
            }
            catch { }
        }

        public void cus_search(string search)
        {
            try
            {
                if (search.ToString() == "" || search.ToString() == "+" || search.ToString() == "-")
                {
                    //panel4.Visible = true;
                    (DGV_Customer.DataSource as DataTable).DefaultView.RowFilter = "Party like '@'";
                    DGV_Customer.Visible = false;
                    panel_NCustomer.Visible = false;
                }
                else if (search.ToString() == " ")
                {
                    DGV_Customer.Visible = true;
                    DGV_Customer.BringToFront();
                    (DGV_Customer.DataSource as DataTable).DefaultView.RowFilter = "";
                    panel_NCustomer.Visible = false;
                }
                else
                {
                    DGV_Customer.Visible = true;
                    DGV_Customer.BringToFront();
                    (DGV_Customer.DataSource as DataTable).DefaultView.RowFilter = "Party like '" + search.ToString() + "%' or ContactNo like '" + search.ToString() + "%'";
                    
                    if (DGV_Customer.Rows.Count == 1)
                    {
                        panel_NCustomer.Visible = true;
                        panel_NCustomer.BringToFront();
                        DGV_Customer.Visible = false;
                    }
                    else
                    {
                        panel_NCustomer.Visible = false;
                        DGV_Customer.Visible = true;
                    }
                }
            }
            catch { }
        }


        public void fetch_customer(string Status)
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_partyname_sales_combo '" + Status.ToString() + "','" + dbfunction.cusBranch + "','" + cmb_Route.Text + "'");
                DGV_Customer.DataSource = dt;
                //dbfunction.DGVStyle(DGV_Customer, "2");
                DGV_Customer.Columns["ID"].Visible = false;
                DGV_Customer.Columns["Disc"].Visible = false;
                DGV_Customer.Columns["PType"].Visible = false;
                DGV_Customer.Columns["State"].Visible = false;
                DGV_Customer.Columns["OB"].Visible = false;
                DGV_Customer.Columns["Address"].Visible = false;
                DGV_Customer.Columns["GSTIN"].Visible = false;
                DGV_Customer.Columns["RouteName"].Visible = false;
                //DGV_Customer.Columns["Party"].Width = 300;
                
            }
            catch { }
        }

        public void Get_Cust()
        {
            try
            {
                cusid = int.Parse(DGV_Customer.SelectedRows[0].Cells["ID"].Value.ToString());
                cmb_type.Text = DGV_Customer.SelectedRows[0].Cells["PType"].Value.ToString();
                txt_ODiscper.Text = DGV_Customer.SelectedRows[0].Cells["Disc"].Value.ToString();
                Route_Name.Text = DGV_Customer.SelectedRows[0].Cells["RouteName"].Value.ToString();
                lbl_cus.Text = DGV_Customer.SelectedRows[0].Cells["Party"].Value.ToString();
                cmb_name.Text = DGV_Customer.SelectedRows[0].Cells["ContactNo"].Value.ToString();
                fetch_ob();
                fetch_Balance();
                //cmb_Route.Focus();
                //Route_Name.Focus();
                //txt_Product.Focus();
                //cmb_Payment.Focus();
            }
            catch { }
        }

        public void fetch_Balance()
        {
            try
            {
                decimal tot_bal = 0m;
                //DataTable dt = dbfunction.getTable("pr_fetch_balance_ledger '" + cusid.ToString() + "','S','A','P'");
                //    dbfunction.Query_Label = "pr_fetch_balance_ledger";
                //try
                //{
                //    SqlConnection con = new SqlConnection(connectionstring);
                //    SqlCommand cmd = new SqlCommand("pr_fetch_balance_ledger '" + cusid.ToString() + "','S','A','P'", con);
                //    dbfunction.Query_Label = "pr_fetch_balance_ledger";
                //    cmd.Connection.Open();
                //    SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                //    sqlDA.Fill(dt);
                //    cmd.Connection.Close();
                //}
                //catch
                //{
                //    //SqlConnection con = new SqlConnection(connectionstring);
                //    //SqlCommand cmd = new SqlCommand("pr_fetch_balance_ledger '" + cusid.ToString() + "','S','S','P'", con);
                //    //dbfunction.Query_Label = "pr_fetch_balance_ledger";
                //    //cmd.Connection.Open();
                //    //SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                //    //sqlDA.Fill(dt);
                //    //cmd.Connection.Close();
                //}
                //dgv_Paid.DataSource = dt;
                //dgv_Paid.Columns["AccID"].Visible = false;
                //for (int i = 0; i < dgv_Paid.Rows.Count - 1; i++)
                //{
                //    tot_bal += decimal.Parse(dgv_Paid.Rows[i].Cells["Balance"].Value.ToString());
                //}
                //txt_Balance.Text = tot_bal.ToString("0.00");
            }
            catch { }
        }

        public void fetch_Route()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from Route_master where RM_status='A'");
                Route_Name.DataSource = dt;
                Route_Name.DisplayMember = "RM_name";
                Route_Name.ValueMember = "RM_name";
                Route_Name.SelectedIndex = -1;
            }
            catch { }

        }

        public void fetch_Route1()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from Route_master where RM_status='A'");
                cmb_Route.DataSource = dt;
                cmb_Route.DisplayMember = "RM_name";
                cmb_Route.ValueMember = "RM_name";
                cmb_Route.SelectedIndex = -1;
            }
            catch { }

            try
            {
                DataTable dt = dbfunction.getTable("select * from Route_master where RM_status='A'");
                cmb_Route1.DataSource = dt;
                cmb_Route1.DisplayMember = "RM_name";
                cmb_Route1.ValueMember = "RM_name";
                cmb_Route1.SelectedIndex = -1;
            }
            catch { }
        }

        private void cmb_name_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    if (cmb_name.Text != "")
                    {
                        if ((DGV_Customer.Rows.Count ) > 1)
                        {
                            Get_Cust();
                        }
                        else
                        {
                            //if ((DGV_Customer.Rows.Count ) == 1)
                            //{
                            //    Get_Cust();
                            //}
                            //else
                            {
                                DialogResult result = MessageBox.Show("Do You want to Add new Customer Press Yes", "Validation", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
                                if (result == DialogResult.Yes)
                                {
                                    panel_NCustomer.Visible = true;
                                    panel_NCustomer.Focus();
                                    cus_name.Focus();
                                }
                                else
                                {
                                    panel_NCustomer.Visible = false;
                                    lbl_cus.Text = cus_name.Text;
                                    txt_Consignee.Focus();
                                }
                               //DialogResult result = MessageBox.Show("Do You Want to Add New Customer Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                               //if (result == DialogResult.Yes)
                               //{
                               //    tabControl1.SelectedIndex = 2;
                               //}
                               //if (result == DialogResult.No)
                               //{
                               //    fetch_Route();
                               //    //Route_Name.Focus();
                               //    //txt_Product.Focus();
                               //    cmb_Payment.Text = "Cash";
                               //}
                                //txt_ODiscper.Text = "0.00";

                            }
                        }
                        DGV_Customer.Visible = false;
                    }
                }
                catch (Exception xe)
                {
                    //Get_Cust();
                }
            }
            if (e.KeyCode == Keys.Down)
            {
                try
                {
                    if (DGV_Customer.Rows.Count >= 1)
                    {
                        DGV_Customer.CurrentCell = DGV_Customer.Rows[DGV_Customer.SelectedRows[0].Index + 1].Cells[3];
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
                        DGV_Customer.CurrentCell = DGV_Customer.Rows[DGV_Customer.SelectedRows[0].Index - 1].Cells[3];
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
            //fetch_product();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (Sales_Check.Checked == false)
                {
                    txt_InvoiceNo.ReadOnly = true;
                    inc_date.Enabled = false;
                    cmb_name.Enabled = false;
                    dateTimePicker1.Enabled = false;
                    txt_InvoiceNo.Enabled = false;
                    txt_Consignee.Enabled = false;
                }
                else
                {
                    txt_InvoiceNo.ReadOnly = false;
                    inc_date.Enabled = true;
                    cmb_name.Enabled = true;
                    dateTimePicker1.Enabled = true;
                    txt_InvoiceNo.Enabled = true;
                    txt_Consignee.Enabled = true;
                }
            }
            catch { }
        }

        private void cmb_branch_rpt_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_report();
        }

        private void txt_Qty_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //txt_Rate.Focus();
                //insert();
            }
        }

        private void txt_Product_Enter(object sender, EventArgs e)
        {
            //fetch_product();
            //txt_Product.DeselectAll();
            //txt_Product.SelectionLength = 0;
            prod_id = 0;
            txt_Product.Text = "";
            //txt_Product.Select(txt_Product.MaxLength, 0);
        }

        private void cmb_Branch_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                fetch_bank();
                
            }
            catch { }
        }

        private void check_GST_CheckedChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    string update_status = "";
            //    if (check_GST.Checked == true)
            //    {
            //        update_status = "W";
            //    }
            //    if (check_GST.Checked == false)
            //    {
            //        update_status = "G";
            //    }

            //    string tax_status = "";
            //    if (radio_Incl.Checked == true)
            //    {
            //        tax_status = "I";
            //    }
            //    else
            //    {
            //        tax_status = "E";
            //    }
            //    //DataTable dt = new DataTable();
            //    //if (accid.ToString() == "1")
            //    //{
            //    //    connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
            //    //}
            //    //if (accid.ToString() == "2")
            //    //{
            //    //    connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr1"];
            //    //}
            //    //SqlConnection con = new SqlConnection(connectionstring);
            //    //SqlCommand cmd = new SqlCommand("pr_update_gst_per '" + txt_InvoiceNo.Text + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + update_status.ToString() + "','"+accid.ToString()+"'", con);
            //    //dbfunction.Query_Label = "pr_update_gst_per";
            //    //cmd.Connection.Open();
            //    //SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
            //    //sqlDA.Fill(dt);
            //    //cmd.Connection.Close();
            //    dbfunction.getTable("pr_update_gst_per '" + txt_InvoiceNo.Text + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + update_status.ToString() + "','" + accid.ToString() + "','" + tax_status + "'");
            //    dbfunction.Query_Label = "pr_update_gst_per";
            //    fetch_record();
            //}
            //catch { }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
            //tabControl1.SelectedIndex=
        }

        private void button7_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }

        private void txt_Bundle_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_Rate_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Enter)
            //{
            //   {
            //        insert();
            //    }
            //}
        }

        private void txt_SerialNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                insert();
            }
        }

        public void fetch_cuslist()
        {
            try
            {
                string status = "";
                if (radioButton1.Checked == true)
                {
                    status = "A";
                }
                if (radioButton2.Checked == true)
                {
                    status = "D";
                }
                DataTable dt = dbfunction.getTable("pr_fetch_partyname 'S','" + dbfunction.Branch + "'");
                dbfunction.Query_Label = "pr_fetch_partyname";
                dataGridView3.DataSource = dt;
                dataGridView3.Columns[0].Width = 80;
                dataGridView3.Columns[1].Width = 80;
                dataGridView3.Columns[2].Width = 80;
                dataGridView3.Columns["ID"].Visible = false;
                dataGridView3.Columns[0].Visible = false;
                dataGridView3.Columns[1].Visible = false;
                
                //if (radioButton1.Checked == true)
                //{
                //    dataGridView3.Columns[0].Visible = true;
                //    dataGridView3.Columns[1].Visible = true;
                //    dataGridView3.Columns[2].Visible = false;
                //}
                if (radioButton2.Checked == true)
                {
                    dataGridView3.Columns[2].Visible = true;
                }
            }
            catch { }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    if (cmb_NCustomer.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid Customer Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        cmb_NCustomer.Focus();
                        return;
                    }
                    //if (txt_ContactNo.Text == "")
                    //{
                    //    MessageBox.Show("Please Enter Valid ContactNo", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    //    txt_ContactNo.Focus();
                    //    return;
                    //}

                    if (cmb_NType.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid Payment Type", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        cmb_NType.Focus();
                        return;
                    }
                    else
                    {
                        if (txt_Nob.Text == "")
                        {
                            txt_Nob.Text = "0";
                        }
                        if (txt_NDisc.Text == "")
                        {
                            txt_NDisc.Text = "0";
                        }
                        SqlConnection con = new SqlConnection(connectionstring);
                        try
                        {
                            con.Open();
                            SqlCommand cmd = new SqlCommand();
                            cmd.Connection = con;
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.CommandText = "pr_insert_customer_master";
                            dbfunction.Query_Label = "pr_insert_customer_master";
                            cmd.Parameters.Add("@Cus_ID", SqlDbType.Int).Value = id;
                            cmd.Parameters.Add("@Cus_Name", SqlDbType.VarChar).Value = cmb_NCustomer.Text;
                            cmd.Parameters.Add("@Cus_Address", SqlDbType.VarChar).Value = txt_Naddress.Text;
                            cmd.Parameters.Add("@Cus_City", SqlDbType.VarChar).Value = cmb_Ncity.Text;
                            cmd.Parameters.Add("@Cus_contactNo", SqlDbType.VarChar).Value = txt_NContactNo.Text;
                            cmd.Parameters.Add("@Cus_GSTIN", SqlDbType.VarChar).Value = txt_NGSTIN.Text;
                            cmd.Parameters.Add("@Cus_State", SqlDbType.VarChar).Value = cmb_Nstate.Text;
                            cmd.Parameters.Add("@Cus_SCode", SqlDbType.VarChar).Value = txt_StateCode.Text;
                            cmd.Parameters.Add("@Cus_OB", SqlDbType.Decimal).Value = txt_Nob.Text;
                            cmd.Parameters.Add("@Cus_Branch", SqlDbType.Int).Value = dbfunction.Branch;
                            cmd.Parameters.Add("@Cus_type", SqlDbType.VarChar).Value = cmb_NType.Text;
                            cmd.Parameters.Add("@Cus_code", SqlDbType.VarChar).Value = txt_NCode.Text;
                            cmd.Parameters.Add("@Cus_disc", SqlDbType.Decimal).Value = txt_NDisc.Text;
                            cmd.Parameters.Add("@cus_Route", SqlDbType.VarChar).Value = cmb_Route.Text;
                            cmd.Parameters.Add("@cus_SL", SqlDbType.VarChar).Value = "";
                            cmd.Parameters.Add("@cus_PL", SqlDbType.VarChar).Value = "";
                            cmd.Parameters.Add("@cus_FL", SqlDbType.VarChar).Value = "";
                            cmd.Parameters.Add("@cus_PStatus", SqlDbType.VarChar).Value = "S";
                            cmd.Parameters.Add("@cus_addr2", SqlDbType.VarChar).Value = txt_Addr2.Text;
                            cmd.ExecuteNonQuery();
                            cmd.Connection.Close();
                            if (id == 0)
                            {
                                MessageBox.Show(cmb_name.Text + " Details Saved Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show(cmb_name.Text + " Details Updated Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            fetch_cuslist();

                            id = 0;
                          DataTable dt = dbfunction.getTable("select isnull(max(cus_id),0) from customer_master");
                            cusid = int.Parse(dt.Rows[0][0].ToString());
                            cmb_type.Text = cmb_NType.Text;
                            txt_ODiscper.Text = txt_NDisc.Text;
                            cmb_name.Text = cmb_NCustomer.Text;
                            Route_Name.Text = cmb_Route.Text;
                            fetch_Balance();
                            tabControl1.SelectedIndex = 0;
                            txt_NContactNo.Text = "";
                            txt_Naddress.Text = "";
                            cmb_Ncity.Text = "";
                            txt_Nob.Text = "";
                            txt_NGSTIN.Text = "";
                            txt_StateCode.Text = "";
                            txt_NCode.Text = "";
                            txt_NDisc.Text = "";
                            cmb_NCustomer.Text = "";
                            txt_Product.Focus();
                            DGV_Customer.Visible = false;
                            //fetch_product();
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

        private void button8_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 2;
        }

        private void cmb_Nstate_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from state_master where State_id='" + cmb_Nstate.SelectedValue.ToString() + "'");
                txt_StateCode.Text = dt.Rows[0]["State_code"].ToString();
            }
            catch { }
        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click_1(object sender, EventArgs e)
        {
            fetch_customer("S");
            tabControl1.SelectedIndex = 0;
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            paid();
            calc_bal();
        }
        public void paid()
        {
            try
            {
                decimal cash = 0m;
                decimal card = 0m;
                if (txt_Cash.Text == "")
                {
                    cash = 0;
                }
                else
                {
                    cash = decimal.Parse(txt_Cash.Text);
                }
                if (txt_Card.Text == "")
                {
                    card = 0;
                }
                else
                {
                    card = decimal.Parse(txt_Card.Text);
                }
                txt_Bal.Text = (decimal.Parse(txt_NetAmt.Text) - (cash + card)).ToString("0.00");
                txt_Paid.Text = ((cash + card)).ToString("0.00");
            }
            catch { }
        }


        public void fetch_ob()
        {
            //try
            //{
            //    DataTable dt = dbfunction.getTable("pr_fetch_party_ob '" + cusid.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "'");
            //    txt_OB.Text = dt.Rows[0][0].ToString();
            //    calc_bal();
            //}
            //catch { }
        }

        public void calc_bal()
        {
            try
            {
                decimal bill = 0m;
                try
                {
                    bill = decimal.Parse(txt_NetAmt.Text);
                }
                catch { }
                decimal ob = 0m;
                try
                {
                    ob = decimal.Parse(txt_OB.Text);
                }
                catch { }
                txt_BillOb.Text = (bill + ob).ToString("0.00");
                decimal paid = 0m;
                try
                {
                    paid = decimal.Parse(txt_Paid.Text);
                }
                catch { }
                txt_oBalance.Text = (decimal.Parse(txt_BillOb.Text) - paid).ToString();
            }
            catch { }
        }

       
        private void txt_Card_TextChanged(object sender, EventArgs e)
        {
            paid();
        }

        private void txt_Paid_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmb_Payment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_Payment.Text == "EMI")
            {
                txt_Months.Enabled = true;
                txt_Interest.Enabled = true;
            }
            else
            {
                txt_Months.Enabled = false;
                txt_Interest.Enabled = false;
                txt_Months.Text = "0";
                txt_Interest.Text = "0";
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            fetch_cuslist();
        }

        private void Txt_PDisc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                {
                    insert();
                }
            }
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            using (SolidBrush b = new SolidBrush(dataGridView1.RowHeadersDefaultCellStyle.ForeColor))
            {
                e.Graphics.DrawString((e.RowIndex + 1).ToString(), e.InheritedRowStyle.Font, b, e.RowBounds.Location.X + 10, e.RowBounds.Location.Y + 4);
            }
        }

        private void dgvproducts_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            using (SolidBrush b = new SolidBrush(dgvproducts.RowHeadersDefaultCellStyle.ForeColor))
            {
                e.Graphics.DrawString((e.RowIndex + 1).ToString(), e.InheritedRowStyle.Font, b, e.RowBounds.Location.X + 10, e.RowBounds.Location.Y + 4);
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            try
            {
                if (txt_InvoiceNo.Text == "")
                {
                    bstatus = "E";
                }
                else
                {
                    bstatus = "P";
                }
                fetch_bills();
            }
            catch { }
        }

        string bstatus = "";
        private void button12_Click(object sender, EventArgs e)
        {
            try
            {
                if (txt_InvoiceNo.Text == "")
                {
                    bstatus = "E";
                }
                else
                {
                    bstatus = "N";
                }
                fetch_bills();
            }
            catch { }
        }

        public void fetch_bills()
        {
            try
            {
                DataTable dt = new DataTable();
                dt = dbfunction.getTable("pr_fetchbills_GST_Sales '" + txt_InvoiceNo.Text + "','" + bstatus.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + cmb_Branch.SelectedValue.ToString() + "','" + accid.ToString() + "'");
                dt = dbfunction.getTable("select * from GST_sales where sal_billno='" + dt.Rows[0][0].ToString() + "'");
                if (dt.Rows.Count > 0)
                {
                    txt_InvoiceNo.Text = dt.Rows[0]["sal_billno"].ToString();
                    fetch_oldrecord();
                    fetch_record();
                    txt_Product.Focus();
                    paid();
                }
                else
                {
                    new_bill();
                }
            }
            catch { }
        }

        string billstatus = "";
        private void button13_Click(object sender, EventArgs e)
        {
            billstatus = "S";
            SAVE();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            billstatus = "V";
            SAVE();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_newbill();
        }

        public void fetch_newbill()
        {
            //try
            //{
            //    DataTable dt = new DataTable();
            //    if (comboBox1.Text == "GST BILL")
            //    {
            //        dt=dbfunction.getTable("pr_fetchbillno  '" + cmb_branch_rpt.SelectedValue.ToString() + "','" + accid.ToString() + "','" + dateTimePicker2.Value.ToString("yyyyMMdd") + "'");
            //    }
            //    if (comboBox1.Text == "QUOTATION")
            //    {
            //        dt = dbfunction.getTable("pr_fetchbillno_QT  '" + cmb_branch_rpt.SelectedValue.ToString() + "','" + accid.ToString() + "','" + dateTimePicker2.Value.ToString("yyyyMMdd") + "'");
            //    }
            //    lbl_GSTBIll.Text = dt.Rows[0][0].ToString();
            //}
            //catch { }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    dbfunction.getTable("pr_update_bill '" + lbl_Bill.Text + "','" + lbl_GSTBIll.Text + "','" + comboBox1.Text + "','"+accid.ToString()+"'");
            //    fetch_report();
            //    MessageBox.Show("Bill Updated Successfully", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}
            //catch { }
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                lbl_Bill.Text = dataGridView2.Rows[e.RowIndex].Cells["BillNo"].Value.ToString();
                fetch_newbill();
            }
            catch { }
        }

        private void txt_Months_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void txt_Disc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                {
                    insert();
                }
            }
        }

        private void dgv_Paid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txt_NetAmt_TextChanged(object sender, EventArgs e)
        {

        }

        private void label61_Click(object sender, EventArgs e)
        {

        }

        int branchid = 0;
        private void cmb_Branch_SelectedValueChanged(object sender, EventArgs e)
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

        private void textBox1_TextChanged_2(object sender, EventArgs e)
        {
            //try
            //{
            //    fetch_customer();
            //    if (txt_Consignee.Text == "" || txt_Consignee.Text == "+" || txt_Consignee.Text == "-")
            //    {
            //        //panel4.Visible = true;
            //        (DGV_Customer.DataSource as DataTable).DefaultView.RowFilter = "Party like '@'";
            //        DGV_Customer.Visible = false;
            //    }
            //    else
            //    {
            //        DGV_Customer.Visible = true;
            //        DGV_Customer.BringToFront();
            //        (DGV_Customer.DataSource as DataTable).DefaultView.RowFilter = "Party like '" + txt_Consignee.Text + "%' or ContactNo like '" + txt_Consignee.Text + "%'";
            //    }
            //}
            //catch { }
            try
            {
                fetch_customer("C");
                cus_search(txt_Consignee.Text);
            }
            catch { }
        }

        private void txt_Consignee_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    if (txt_Consignee.Text != "")
                    {
                        if ((DGV_Customer.Rows.Count) > 0)
                        {
                            //consigneeid
                            consigneeid = int.Parse(DGV_Customer.SelectedRows[0].Cells["ID"].Value.ToString());
                            txt_Consignee.Text = DGV_Customer.SelectedRows[0].Cells["Party"].Value.ToString();
                        }
                        DGV_Customer.Visible = false;
                    }
                }
                catch (Exception xe)
                {
                }
            }
            if (e.KeyCode == Keys.Down)
            {
                try
                {
                    if (DGV_Customer.Rows.Count >= 1)
                    {
                        DGV_Customer.CurrentCell = DGV_Customer.Rows[DGV_Customer.SelectedRows[0].Index + 1].Cells[3];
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
                        DGV_Customer.CurrentCell = DGV_Customer.Rows[DGV_Customer.SelectedRows[0].Index - 1].Cells[3];
                    }
                }
                catch (Exception ex)
                { }
            }
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void button17_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }

        private void button16_Click(object sender, EventArgs e)
        {
            fetch_delivery();
        }

        public void fetch_delivery()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_sales_delivery_report  '" + dateTimePicker4.Value.ToString("yyyyMMdd") + "','" + dateTimePicker3.Value.ToString("yyyyMMdd") + "','All','','','" + accid.ToString() + "'");
                dataGridView4.DataSource = dt;
                decimal tot = 0m;
                for (int i = 0; i < dataGridView4.Rows.Count-1; i++)
                {
                    tot += decimal.Parse(dataGridView4.Rows[i].Cells["Net"].Value.ToString());
                }
                textBox3.Text = tot.ToString("0.00");
            }
            catch { }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < dataGridView4.Rows.Count - 1; i++)
                {
                    if (checkBox2.Checked == true)
                    {
                        dataGridView4.Rows[i].Cells["Select"].Value = 1;
                    }
                    else
                    {
                        dataGridView4.Rows[i].Cells["Select"].Value = 0;
                    }
                }
            }
            catch { }
        }

        private void button18_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 3;
            fetch_delivery();
        }

        private void button19_Click(object sender, EventArgs e)
        {
            print_rep("P");
        }

        public void print_rep(string deltype)
        {
            try
            {
                dbfunction.getTable("truncate table selection_table");
                for (int i = 0; i < dataGridView4.Rows.Count - 1; i++)
                {
                    try
                    {
                        if (int.Parse(dataGridView4.Rows[i].Cells["Select"].Value.ToString()) == 1)
                        {
                            dbfunction.getTable("pr_insert_selection_table '" + dataGridView4.Rows[i].Cells["BillNo"].Value.ToString() + "'");
                        }
                    }
                    catch { }
                }

            }
            catch { }
            try
            {

                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                if (deltype == "P")
                {
                    ReportData = dbfunction.getTable("pr_fetch_product_delivery");
                    oRpt = new Genuine_WS.Sales.Delivery_Prodwise();
                }
                if (deltype == "C")
                {
                    ReportData = dbfunction.getTable("pr_fetch_Customer_delivery");
                    oRpt = new Genuine_WS.Sales.Cus_Delivery1();
                }
                if (deltype == "B")
                {
                    ReportData = dbfunction.getTable("Pr_fetch_sales_Amount_Delivery");
                    oRpt = new Genuine_WS.Sales.Delivery_cus();
                }
                try
                {
                    //int amount = int.Parse(decimal.Parse(txt_NetAmt.Text).ToString("0"));
                    oRpt.DataDefinition.FormulaFields["Area"].Text = "'" + textBox4.Text + "'";
                    oRpt.DataDefinition.FormulaFields["Date"].Text = "'Period From " + dateTimePicker4.Value.ToString("dd/MM/yyyy") + " - " + dateTimePicker3.Value.ToString("dd/MM/yyyy") + "'";
                }
                catch { }
                try
                {
                    //SetDefaultPrinter(dbFunctions.Printer_Default);
                    SetDefaultPrinter(dbfunction.Print_Report);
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
                    //DataTable drpl = dbfunction.getTable("select replace('" + txt_InvoiceNo.Text + "','/','-')");
                    CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(ReportData.Rows[0]["Branch_Filepath"].ToString(), "'" + ReportData.Rows[0]["Head"].ToString() + "'.pdf");
                    CrExportOptions = oRpt.ExportOptions;
                    var _with1 = CrExportOptions;
                    _with1.ExportDestinationType = ExportDestinationType.DiskFile;
                    _with1.ExportFormatType = ExportFormatType.PortableDocFormat;
                    _with1.DestinationOptions = CrDiskFileDestinationOptions;
                    _with1.FormatOptions = CrFormatTypeOptions;
                    oRpt.Export();
                    {
                        {
                        }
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
                MessageBox.Show("Error 2 : " + ex.Message);
            }

        }

        private void button20_Click(object sender, EventArgs e)
        {
            print_rep("C");
        }

        private void cmb_Route1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmb_Route1.Text == "")
                {
                    (dataGridView4.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                else
                {
                    (dataGridView4.DataSource as DataTable).DefaultView.RowFilter = "Route like '" + cmb_Route1.Text + "'";
                }
                decimal tot = 0m;
                for (int i = 0; i < dataGridView4.Rows.Count-1; i++)
                {
                    tot += decimal.Parse(dataGridView4.Rows[i].Cells["Net"].Value.ToString());
                }
                textBox3.Text = tot.ToString("0.00");
            }
            catch { }
        }

        private void Route_Name_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button21_Click(object sender, EventArgs e)
        {
            print_rep("B");
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            int Yaxix = -24;
            int Yadd = 24;
            var format = new StringFormat() { Alignment = StringAlignment.Far };
            var format1 = new StringFormat() { Alignment = StringAlignment.Center };
            using (Graphics g = e.Graphics)
            {
                using (Font fnt = new Font("Cambria", 7))
                {
                    Font fnthdr = new Font("Bookman Old Style", 8, FontStyle.Bold);
                    Font fnthdr_mrp = new Font("Century Gothic", 9, FontStyle.Bold);
                    Font fnthdr_Head = new Font("Segoe ui", 9, FontStyle.Bold);
                    Font fnthdr_small = new Font("Arial", 8, FontStyle.Bold);
                    Font fnthdr_tamil = new Font("Arial Unicode ms", 10, FontStyle.Bold);

                    Font fnthdr_x = new Font("segoe ui", 10, FontStyle.Bold);
                    Font fnthdr_cash = new Font("segoe ui", 8, FontStyle.Bold);
                    Font fnthdr_y = new Font("Bauhaus 93", 13, FontStyle.Bold);
                    Font fnthdr_Z = new Font("CONSTANTIA", 10, FontStyle.Bold);
                    Font fnthdr_V = new Font("segoe ui", 8, FontStyle.Regular);
                    Font Smallfnt = new Font("Cambria", 8, FontStyle.Regular);
                    Font Smallfnt1 = new Font("Cambria", 10, FontStyle.Regular);
                    Font Sf = new Font("Arial Unicode ms", 8, FontStyle.Bold);
                    Pen pen = new Pen(Brushes.Black);
                    Font fnt1 = new Font("Cambria", 6);
                    Rectangle rect = new Rectangle(4, 2, 380, 220);
                    Rectangle rect1 = new Rectangle(110, 19, 80, 30);
                    string caption = "";
                    DataTable dt = dbfunction.getTable("pr_fetch_BillPrint_GSTSales '" + cusid.ToString() + "','" + txt_InvoiceNo.Text + "','" + cmb_Branch.SelectedValue.ToString() + "','" +
                            accid.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + cmb_Copies.Text + "'");

                    g.DrawString("***********************************************************************************", fnt, System.Drawing.Brushes.Black, 10, Yaxix + 25);
                    Yaxix += Yadd - 10;

                    caption = dt.Rows[0]["BranchName"].ToString();//"SARAVANA STORES";
                    g.DrawString(caption, fnthdr_y, System.Drawing.Brushes.Black, 140, Yaxix + Yadd, format1);
                    Yaxix += Yadd - 3;


                    caption = dt.Rows[0]["BAddress1"].ToString(); //"Bus Stand,Hosur Main Road";
                    g.DrawString(caption, fnthdr, System.Drawing.Brushes.Black, 140, Yaxix + Yadd, format1);
                    Yaxix += Yadd - 8;

                    caption = dt.Rows[0]["BAddress2"].ToString(); //"RAYAKOTTAI - 635 116";
                    g.DrawString(caption, fnthdr, System.Drawing.Brushes.Black, 140, Yaxix + Yadd, format1);
                    Yaxix += Yadd - 8;
                    if (dt.Rows[0]["BPhone1"].ToString() != "")
                    {
                        caption = dt.Rows[0]["BPhone1"].ToString();//"PHONE : 9159465577";
                        g.DrawString(caption, fnthdr, System.Drawing.Brushes.Black, 140, Yaxix + Yadd, format1);
                        Yaxix += Yadd - 8;
                    }

                    if (dt.Rows[0]["BGSTNo"].ToString() != "")
                    {
                        caption = dt.Rows[0]["BGSTNo"].ToString();//"PHONE : 9159465577";
                        g.DrawString(caption, fnthdr, System.Drawing.Brushes.Black, 140, Yaxix + Yadd, format1);
                        Yaxix += Yadd - 8;
                    }
                    g.DrawString("*** WHOLESALE ***", fnthdr_y, System.Drawing.Brushes.Black, 140, Yaxix + Yadd, format1);
                    Yaxix += Yadd - 0;

                    g.DrawString("B.No:" + txt_InvoiceNo.Text, fnthdr, System.Drawing.Brushes.Black, 10, Yaxix + Yadd);
                    g.DrawString("DATE:" + inc_date.Value.ToString("dd.MM.yyyy"), fnthdr, System.Drawing.Brushes.Black, 280, Yaxix + Yadd, format);
                    Yaxix += Yadd - 8;
                    if (cmb_name.Text != "")
                    {
                        g.DrawString("NAME:" + cmb_name.Text, fnthdr, System.Drawing.Brushes.Black, 10, Yaxix + Yadd);
                        Yaxix += Yadd - 8;
                    }
                    g.DrawString("ITEM", fnthdr_small, System.Drawing.Brushes.Black, 10, Yaxix + Yadd);
                    //g.DrawString("MRP", fnthdr_small, System.Drawing.Brushes.Black, 160, Yaxix + Yadd, format);
                    g.DrawString("QTY", fnthdr_small, System.Drawing.Brushes.Black, 193, Yaxix + Yadd, format);
                    g.DrawString("RATE", fnthdr_small, System.Drawing.Brushes.Black, 230, Yaxix + Yadd, format);
                    g.DrawString("AMT", fnthdr_small, System.Drawing.Brushes.Black, 280, Yaxix + Yadd, format);
                    Yaxix += Yadd - 8;

                    g.DrawString("***********************************************************************************", fnt, System.Drawing.Brushes.Black, 10, Yaxix + 25);
                    Yaxix += Yadd - 15;
                    decimal tot_bdisc = 0m;
                    decimal tot = 0m;
                    decimal gst5 = 0m;
                    decimal gst12 = 0m;
                    decimal gst18 = 0m;
                    decimal gst28 = 0m;
                    decimal taxv5 = 0m;
                    decimal taxv12 = 0m;
                    decimal taxv18 = 0m;
                    decimal taxv28 = 0m;

                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            g.DrawString(dt.Rows[i]["Product"].ToString(), fnthdr_V, System.Drawing.Brushes.Black, 10, Yaxix + Yadd);
                            //g.DrawString(dt.Rows[i]["MRP"].ToString(), fnthdr_V, System.Drawing.Brushes.Black, 160, Yaxix + Yadd, format);
                            g.DrawString(dt.Rows[i]["Qty"].ToString(), fnthdr_V, System.Drawing.Brushes.Black, 185, Yaxix + Yadd, format);
                            g.DrawString(dt.Rows[i]["Price With Tax"].ToString(), fnthdr_V, System.Drawing.Brushes.Black, 230, Yaxix + Yadd, format);
                            g.DrawString(dt.Rows[i]["bdisc"].ToString(), fnthdr_V, System.Drawing.Brushes.Black, 280, Yaxix + Yadd, format);

                            tot_bdisc += decimal.Parse(dt.Rows[i]["bdisc"].ToString());
                            tot += decimal.Parse(dt.Rows[i]["tot"].ToString());
                            taxv5 += decimal.Parse(dt.Rows[i]["taxv5"].ToString());
                            taxv12 += decimal.Parse(dt.Rows[i]["taxv12"].ToString());
                            taxv18 += decimal.Parse(dt.Rows[i]["taxv18"].ToString());
                            taxv28 += decimal.Parse(dt.Rows[i]["taxv28"].ToString());
                           
                            gst5 += decimal.Parse(dt.Rows[i]["vat5"].ToString());
                            gst12 += decimal.Parse(dt.Rows[i]["vat6"].ToString());
                            gst18 += decimal.Parse(dt.Rows[i]["vat9"].ToString());
                            gst28 += decimal.Parse(dt.Rows[i]["vat14"].ToString());
                         
                            Yaxix += Yadd - 15;
                            g.DrawString("---------------------------------------------------------------------------------------", fnt, System.Drawing.Brushes.Black, 10, Yaxix + 25);
                            Yaxix += Yadd - 15;
                        }
                    }
                    g.DrawString("ITEMS: " + (dataGridView1.Rows.Count - 1).ToString("0"), fnthdr_x, System.Drawing.Brushes.Black, 10, Yaxix + Yadd);
                    //tot_bdisc = 1;
                    if (tot_bdisc != tot)
                    {
                        g.DrawString("TOT AMOUNT : ", fnthdr_x, System.Drawing.Brushes.Black, 110, Yaxix + Yadd);
                        g.DrawString(tot_bdisc.ToString("0.00"), fnthdr_V, System.Drawing.Brushes.Black, 280, Yaxix + Yadd, format);
                        Yaxix += Yadd -10;

                        g.DrawString("DIS (" + decimal.Parse(txt_ODiscper.Text).ToString("0.00") + "%): ", fnthdr_x, System.Drawing.Brushes.Black, 110, Yaxix + Yadd);
                        g.DrawString((tot - tot_bdisc).ToString("0.00"), fnthdr_V, System.Drawing.Brushes.Black, 280, Yaxix + Yadd, format);
                        Yaxix += Yadd - 10;
                        g.DrawString("-------------------------------------------------------", fnt, System.Drawing.Brushes.Black, 110, Yaxix + 25);
                        Yaxix += Yadd - 15;
                    }

                    g.DrawString("NET AMOUNT : ", fnthdr_x, System.Drawing.Brushes.Black, 110, Yaxix + Yadd);
                    g.DrawString(txt_NetAmt.Text, fnthdr_x, System.Drawing.Brushes.Black, 280, Yaxix + Yadd, format);
                    Yaxix += Yadd + 0;

                    g.DrawString("GST %", fnthdr_V, System.Drawing.Brushes.Black, 10, Yaxix + Yadd);
                    g.DrawString("TaxableValue", fnthdr_V, System.Drawing.Brushes.Black, 90, Yaxix + Yadd, format1);
                    g.DrawString("GST(Rs)", fnthdr_V, System.Drawing.Brushes.Black, 140, Yaxix + Yadd);
                    Yaxix += Yadd - 15;
                    g.DrawString("-------------------------------------------------------", fnt, System.Drawing.Brushes.Black, 10, Yaxix + 25);
                    Yaxix += Yadd - 15;

                    if (taxv5 > 0)
                    {
                        g.DrawString("5.00", fnthdr_V, System.Drawing.Brushes.Black, 25, Yaxix + Yadd, format1);
                        g.DrawString(taxv5.ToString(), fnthdr_V, System.Drawing.Brushes.Black, 105, Yaxix + Yadd, format);
                        g.DrawString(gst5.ToString(), fnthdr_V, System.Drawing.Brushes.Black, 175, Yaxix + Yadd, format);
                        Yaxix += Yadd - 8;
                    }
                    if (taxv12 > 0)
                    {
                        g.DrawString("12.00", fnthdr_V, System.Drawing.Brushes.Black, 25, Yaxix + Yadd, format1);
                        g.DrawString(taxv12.ToString(), fnthdr_V, System.Drawing.Brushes.Black, 105, Yaxix + Yadd, format);
                        g.DrawString(gst12.ToString(), fnthdr_V, System.Drawing.Brushes.Black, 175, Yaxix + Yadd, format);
                        Yaxix += Yadd - 8;
                    }
                    if (taxv18 > 0)
                    {
                        g.DrawString("18.00", fnthdr_V, System.Drawing.Brushes.Black, 25, Yaxix + Yadd, format1);
                        g.DrawString(taxv18.ToString(), fnthdr_V, System.Drawing.Brushes.Black, 105, Yaxix + Yadd, format);
                        g.DrawString(gst18.ToString(), fnthdr_V, System.Drawing.Brushes.Black, 175, Yaxix + Yadd, format);
                        Yaxix += Yadd - 8;
                    }
                    if (taxv28 > 0)
                    {
                        g.DrawString("28.00", fnthdr_V, System.Drawing.Brushes.Black, 25, Yaxix + Yadd, format1);
                        g.DrawString(taxv28.ToString(), fnthdr_V, System.Drawing.Brushes.Black, 105, Yaxix + Yadd, format);
                        g.DrawString(gst28.ToString(), fnthdr_V, System.Drawing.Brushes.Black, 175, Yaxix + Yadd, format);
                        Yaxix += Yadd - 15;
                    }
                    g.DrawString("-------------------------------------------------------", fnt, System.Drawing.Brushes.Black, 10, Yaxix + 25);
                    Yaxix += Yadd - 15;
                    g.DrawString("THANK YOU VISIT AGAIN", fnthdr_Z, System.Drawing.Brushes.Black, 140, Yaxix + Yadd, format1);
                }

            }
        }

        private void txt_Product_Leave(object sender, EventArgs e)
        {
            dgvproducts.Visible = false;
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            try
            {

                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                try
                {
                    ReportData = dbfunction.getTable("pr_fetch_GSTSales_Print_All '" + cmb_Branch.SelectedValue.ToString() + "','" +
                        accid.ToString() + "','" + Fdate.Value.ToString("yyyyMMdd") + "','" + Tdate.Value.ToString("yyyyMMdd") + "','1'");
                }
                catch
                {
                }

                try
                {
                    //SetDefaultPrinter(dbFunctions.Printer_Default);
                    SetDefaultPrinter(dbfunction.Print_Default);
                }
                catch { }
                if (check_GST.Checked == false)
                {
                    if (cmb_PrintType.Text == "L-1")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4L_1Landsc();
                    }
                    if (cmb_PrintType.Text == "L-2")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4L_2Landsc();
                    }
                    if (cmb_PrintType.Text == "A4-1")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4_1();
                    }
                    if (cmb_PrintType.Text == "A4-2")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4_2();
                    }
                    if (cmb_PrintType.Text == "A4-3")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4_3();
                    }
                    if (cmb_PrintType.Text == "A5-1")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A5_1();
                    }
                    if (cmb_PrintType.Text == "A5-2")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A5_2();
                    }
                }
                else
                {
                    if (cmb_PrintType.Text == "A4-3")
                    {
                        oRpt = new Genuine_WS.Sales.EST_BillFormat_A4_3();
                    }
                    else
                    {
                        oRpt = new Genuine_WS.Sales.Est_BillFormat_A4_2();
                    }
                }
                try
                {
                    //int amount = int.Parse(decimal.Parse(txt_NetAmt.Text).ToString("0"));
                    //oRpt.DataDefinition.FormulaFields["amount_words"].Text = "'" + NumbersToWords(amount) + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Name"].Text = "'" + ReportData.Rows[0]["BranchName"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Phone"].Text = "'" + ReportData.Rows[0]["BPhone1"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + ReportData.Rows[0]["BAddress1"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Addr2"].Text = "'" + ReportData.Rows[0]["BAddress2"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_GSTIN"].Text = "'" + ReportData.Rows[0]["BGSTNo"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Email"].Text = "'" + ReportData.Rows[0]["BEmail"].ToString() + "'";
                    //oRpt.DataDefinition.FormulaFields["Branch_License"].Text = "'" + ReportData.Rows[0]["BTerms2"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["bank"].Text = "'" + ReportData.Rows[0]["BBank"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["accno"].Text = "'" + ReportData.Rows[0]["BAccNo"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["ifsc"].Text = "'" + ReportData.Rows[0]["BIFSC"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch"].Text = "'" + ReportData.Rows[0]["BBranch"].ToString() + "'";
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
                    //DataTable drpl = dbfunction.getTable("select replace('" + txt_InvoiceNo.Text + "','/','-')");
                    if (accid == 1)
                    {
                        CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(System.Configuration.ConfigurationSettings.AppSettings["FileSavePath_GST"].ToString(), "BillCopies.pdf");
                    }
                    else
                    {
                        CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(System.Configuration.ConfigurationSettings.AppSettings["FileSavePath_EST"].ToString(), "BillCopies.pdf");
                    }
                    CrExportOptions = oRpt.ExportOptions;
                    var _with1 = CrExportOptions;
                    _with1.ExportDestinationType = ExportDestinationType.DiskFile;
                    _with1.ExportFormatType = ExportFormatType.PortableDocFormat;
                    _with1.DestinationOptions = CrDiskFileDestinationOptions;
                    _with1.FormatOptions = CrFormatTypeOptions;
                    oRpt.Export();
                    {

                        //{
                        //}
                        //if (billstatus == "V")
                        //{
                            System.Diagnostics.Process.Start(CrDiskFileDestinationOptions.DiskFileName);
                        //}
                        //if (billstatus == "P")
                        //{
                        //    PrintPDFs(CrDiskFileDestinationOptions.DiskFileName);
                        //}
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error 1 : " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error 2 : " + ex.Message);
            }
        }

        private void txt_OB_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_BillOb_TextChanged(object sender, EventArgs e)
        {

        }

        private void label89_Click(object sender, EventArgs e)
        {

        }

        private void label88_Click(object sender, EventArgs e)
        {

        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                txt_Consignee.ReadOnly = false;
            }
            else
            {
                txt_Consignee.ReadOnly = true;
            }
        }

        private void textBox6_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (cus_name.Text == "")
                    {
                        cus_name.Focus();
                        MessageBox.Show("Enter Valid Customer Name", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    dbfunction.getTable("pr_insert_customer_master '0','" + cus_name.Text + "','" + Cus_Addr.Text + "','" + cus_city.Text + "','" +
                        cmb_name.Text + "','','Tamil Nadu','33',0,0,'" + cus_Paytype.Text + "','" + cus_code.Text + "',0,'" + cus_route.Text + "','','','','S','"+
                        cus_addr2.Text+"',0");
                    panel_NCustomer.Visible = false;
                    lbl_cus.Text = cus_name.Text;
                    cus_name.Text = "";
                    cus_route.Text = "";
                    cus_code.Text = "";
                    cus_city.Text = "";
                    cus_addr2.Text = "";
                    Cus_Addr.Text = "";

                }
            }
            catch { }
        }

        private void Cus_Addr_Enter(object sender, EventArgs e)
        {
            if (cus_name.Text == "")
            {
                cus_name.Focus();
            }
        }

    }
}

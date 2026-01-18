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
using Newtonsoft.Json.Linq;
using System.Net;
using System.Threading;

namespace Genuine_WS.Sales
{
    public partial class Sales : Form
    {
        public Sales()
        {
            InitializeComponent();
            tabControl1.Appearance = TabAppearance.FlatButtons;
            tabControl1.ItemSize = new Size(0, 1);
            tabControl1.SizeMode = TabSizeMode.Fixed;

            dgvproducts.VirtualMode = true;
            //dgvproducts.CellValueNeeded += dgvproducts_CellValueNeeded;
            dgvproducts.CellValueNeeded += (sender, e) =>
            {
                e.Value = dbfunction.dt_product.Rows[e.RowIndex][e.ColumnIndex];
            };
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

                DataTable dt = dbfunction.getTable("pr_fetchbillno  '" + cmb_Branch.SelectedValue.ToString() + "','" + accid.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "'");
                txt_InvoiceNo.Text = dt.Rows[0][0].ToString();
                copy_invno = dt.Rows[0][0].ToString();

            }
            catch { }
        }

        string copy_invno = "";

        int consigneeid = 0;
        int cusid = 0;
        int id = 0;
        public int accid = int.Parse(dbfunction.Acc_ID);
        public static String connectionstring = "";
        private void button1_Click(object sender, EventArgs e)
        {
            insert();
        }

        public void fetch_uniqID()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_uniqueno 'S','" + inc_date.Value.ToString("yyyyMMdd") + "'");
                DataTable dt = dbfunction.getTable("select 'SAL'+convert(varchar,'" + cmb_Branch.SelectedValue.ToString() + "')+convert(varchar,'" + accid.ToString() + "')+right('00'+convert(varchar,'" + dbfunction.userid + "'),2)+'/'+convert(varchar,isnull(max(convert(int,substring(sal_UniqID,9,100))),0)+1) from sales " +
                    "where left(sal_UniqID,5)='SAL'+convert(varchar,'" + cmb_Branch.SelectedValue.ToString() + "')+convert(varchar,'" + accid.ToString() + "')");
                txt_UniqNo.Text = dt.Rows[0][0].ToString();
            }
            catch { }
        }

        int godown = 0;
        public void insert()
        {
            try
            {
                try
                {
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
                    decimal gstper = 0m;
                    //DataTable dt = dbfunction.getTable("select * from product_master where pm_id='" + prod_id.ToString() + "'");
                    DataTable dt = new DataTable();
                    try
                    {
                        dt = dbfunction.dt_product.Select("pm_id='" + prod_id.ToString() + "'").CopyToDataTable();//dbfunction.getTable("select * from product_master where pm_id='" + prod_id.ToString() + "'");
                    }
                    catch
                    {
                        dbfunction.load_product();
                        dt = dbfunction.dt_product.Select("pm_id='" + prod_id.ToString() + "'").CopyToDataTable();//dbfunction.getTable("select * from product_master where pm_id='" + prod_id.ToString() + "'");
                    }
                    if (taxtype == "STOCK WITH NO-GST" || taxtype == "NON-STOCK WITH NO-GST")
                    {
                        gstper = 0;
                    }
                    else
                    {
                        gstper = decimal.Parse(dt.Rows[0]["pm_GST"].ToString());
                    }
                    decimal selling_rate = decimal.Parse(txt_Rate.Text);
                    if (radio_Excl.Checked == true)
                    {
                        selling_rate = (selling_rate * ((100 + gstper) / 100));
                    }

                    if ((prate/sal_pcqty) >= selling_rate)
                    { 
                     DialogResult result = MessageBox.Show("Purchase Rate is greater then Selling Rate, Do You Want to Continue Press YES \n else Press No", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                     if (result == DialogResult.No)
                     {
                         return;
                     }
                    }
                    if (txt_UniqNo.Text == "")
                    {
                        fetch_uniqID();
                        if (txt_UniqNo.Text == "")
                        {
                            MessageBox.Show("Sorry Invoice No Generation Failure, Please Check it or Contact us", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        fetch_billno();
                        if (txt_InvoiceNo.Text == "")
                        {
                            MessageBox.Show("Sorry Invoice No Generation Failure, Please Check it or Contact us", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        if (cusid > 0)
                        {
                            if (dataGridView6.Rows.Count > 0)
                            {
                                if (decimal.Parse(dataGridView6.Rows[0].Cells["DiffDays"].Value.ToString()) > 30)
                                {
                                    DialogResult result = MessageBox.Show("Customer Credit Limit Have Exceeded, Do you Want to Continue Press Yes, \nElse Press No", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                                    if (result == DialogResult.No)
                                    {
                                        return;
                                    }
                                }
                            }
                        }
                    }
                    //else
                    {
                        if(txt_Disc.Text=="")
                        {
                            txt_Disc.Text = "0";
                        }
                        if (Txt_PDisc.Text == "")
                        {
                            Txt_PDisc.Text = "0";
                        }
                        if (dbfunction.Default_Credit == "Yes" && cusid > 0)
                        {
                            cmb_Payment.Text = "CREDIT";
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
                            cmd.CommandText = "pr_insert_sales";
                            cmd.Parameters.Add("@Sal_Billno", SqlDbType.VarChar).Value = txt_InvoiceNo.Text;
                            cmd.Parameters.Add("@Sal_date", SqlDbType.VarChar).Value = inc_date.Value.ToString("yyyyMMdd");
                            cmd.Parameters.Add("@Sal_prodid", SqlDbType.Int).Value = prod_id.ToString();
                            cmd.Parameters.Add("@Sal_cusid", SqlDbType.Int).Value = cusid.ToString();
                            cmd.Parameters.Add("@Sal_cusname", SqlDbType.VarChar).Value = cus_name.Text;
                            cmd.Parameters.Add("@Sal_qty", SqlDbType.Decimal).Value = txt_Qty.Text;
                            cmd.Parameters.Add("@Sal_rate", SqlDbType.Decimal).Value = txt_Rate.Text;
                            cmd.Parameters.Add("@Sal_Dis", SqlDbType.Decimal).Value = txt_Disc.Text;
                            cmd.Parameters.Add("@Sal_Branch", SqlDbType.Int).Value = cmb_Branch.SelectedValue.ToString();
                            cmd.Parameters.Add("@Sal_qlty", SqlDbType.VarChar).Value = txt_code.Text;
                            cmd.Parameters.Add("@Sal_size", SqlDbType.VarChar).Value = cmb_size.Text;//item_size.ToString();
                            //cmd.Parameters.Add("@Sal_mrp", SqlDbType.Decimal).Value = txt_Disc.Text;
                            cmd.Parameters.Add("@Sal_Recdt", SqlDbType.VarChar).Value = dateTimePicker1.Value.ToString("yyyyMMdd");
                            cmd.Parameters.Add("@Sal_acc", SqlDbType.Int).Value = accid.ToString();
                            cmd.Parameters.Add("@Sal_user", SqlDbType.Int).Value = dbfunction.userid;
                            cmd.Parameters.Add("@Sal_AGCom", SqlDbType.Decimal).Value = dt.Rows[0]["pm_AGCom"].ToString();
                            cmd.Parameters.Add("@sal_mrp", SqlDbType.Decimal).Value = dt.Rows[0]["pm_MRPPrice"].ToString();
                            //if (check_GST.Checked == true)
                            cmd.Parameters.Add("@sal_gst", SqlDbType.Decimal).Value = gstper.ToString();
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
                            cmd.Parameters.Add("@sal_uniqID", SqlDbType.VarChar).Value = txt_UniqNo.Text;
                            cmd.Parameters.Add("@sal_weight", SqlDbType.VarChar).Value = txt_Qty.Text;
                            cmd.Parameters.Add("@Sal_Despatch", SqlDbType.VarChar).Value = dispatchid.ToString();
                            cmd.Parameters.Add("@Sal_Purid ", SqlDbType.VarChar).Value = purid.ToString();
                            cmd.Parameters.Add("@sal_pcqty", SqlDbType.Decimal).Value = sal_pcqty.ToString();
                            int counterid = 0;
                            try 
                            {
                                counterid = int.Parse(dbfunction.Counter);
                            }
                            catch { }
                            cmd.Parameters.Add("@sal_counter", SqlDbType.VarChar).Value = counterid;
                            cmd.Parameters.Add("@sal_pcname", SqlDbType.VarChar).Value = System.Environment.MachineName;
                            cmd.Parameters.Add("@sal_suptyp", SqlDbType.VarChar).Value = sal_suptyp.SelectedValue.ToString();
                            try
                            {
                                sal_accounts = int.Parse(cmb_accounts.SelectedValue.ToString());
                            }
                            catch { }
                            cmd.Parameters.Add("@sal_accounts", SqlDbType.VarChar).Value = sal_accounts.ToString();
                            cmd.ExecuteNonQuery();
                            cmd.Connection.Close();
                            //MessageBox.Show(txt_Product.Text + " Details Saved Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            DataTable did = dbfunction.getTable("select isnull(max(sal_recid),0) from sales");
                            //Common.stock_table.ins_dc(int.Parse(cmb_Branch.SelectedValue.ToString()), prod_id, 1, inc_date.Value.ToString("yyyyMMdd"), txt_UniqNo.Text, 0, "S",
                            //                          did.Rows[0][0].ToString(), 0, gdid, 0,int.Parse(sal_pcqty.ToString()), txt_InvoiceNo.Text);

                            Common.stock_table.ins_dc(int.Parse(cmb_Branch.SelectedValue.ToString()), prod_id, decimal.Parse(txt_Qty.Text), inc_date.Value.ToString("yyyyMMdd"), txt_UniqNo.Text, selling_rate, "S",
                                                        did.Rows[0][0].ToString(), 0, gdid, 0, sal_pcqty, txt_InvoiceNo.Text, cmb_size.Text, barcode, purid, Purcode);
          
                            update_Freight_Disc();
                            fetch_record();
                            decimal sal_qty = (decimal.Parse(txt_Qty.Text) / sal_pcqty);
                            UpdateStock(row_indexs, sal_qty);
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

        public static void UpdateStock(int sno, decimal quantityToReduce)
        {
            // Find the row where ID is the productId
            int row_data = 0;
            //row_data = int.Parse(row_indexs);
            foreach (DataRow row in dbfunction.dt_salproduct.Rows)
            {
                try
                {
                    if (row["SNo"].ToString() == sno.ToString())
                        {
                            decimal currentStock = (decimal)row["ostock"];
                            // Reduce the stock if there is enough stock
                            if (currentStock >= quantityToReduce)
                            {
                                row["ostock"] = (currentStock - quantityToReduce).ToString("0.00");
                                row["Stock"] = Math.Floor(currentStock - quantityToReduce).ToString("0");
                                row["Box Stock"] = row["Stock"] + " " + row["pm_UOM"];
                                row["PC Stock"] = Math.Round(((currentStock - quantityToReduce) % 1) * decimal.Parse(row["PCS"].ToString())).ToString("0");
                                row["PCS Stock"] = row["PC Stock"] + " " + row["pm_pcuom"];
                            }
                            else
                            {

                                //Console.WriteLine("Not enough stock to reduce.");
                            }
                            break; // Exit the loop once the row is found and updated
                        }
                     //MessageBox.Show(row["SNo"].ToString());
                }
                catch { }
            }
        }

        int sal_accounts = 0;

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
                    DataTable dt = dbfunction.getTable("Pr_fetch_Sales_details  '"+txt_UniqNo.Text+"','"+inc_date.Value.ToString("yyyyMMdd")+"'");//'" + txt_InvoiceNo.Text + "','" + cmb_Branch.SelectedValue.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + accid.ToString() + "'");
                    dbfunction.Query_Label = "Pr_fetch_Sales_details";
                    dataGridView1.DataSource = dt;
                    dataGridView1.Columns[0].Width = 50;
                    dataGridView1.Columns["Product Name"].Width = 250;
                    dataGridView1.Columns["ID"].Visible = false;
                    dataGridView1.Columns["Purrate"].Visible = false;
                    dataGridView1.Columns["RateType"].Visible = false;
                    dataGridView1.Columns["Disc"].Visible = false;
                    //dataGridView1.Columns["UOM"].Visible = false;
                    dataGridView1.Columns["Weight"].Visible = false;
                    dataGridView1.Columns["Cess"].Visible = false;
                    dataGridView1.Columns["Crate"].Visible = false;
                    dataGridView1.Columns["GenNo"].Visible = false;
                    dataGridView1.Columns["sal_prodid"].Visible = false;
                    dataGridView1.Columns["Sal_GoDown"].Visible = false;
                    dataGridView1.Columns["Sal_PCQty"].Visible = false;
                    dataGridView1.Columns["GoDown"].Visible = false;
                    try
                    {
                        dataGridView1.Columns["Barcode"].Visible = false;
                        GenNo = dataGridView1.Rows[0].Cells["GenNo"].Value.ToString();
                    }
                    catch { }
                    try
                    {
                        string gdid = "";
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
                            if (dt.Rows[i]["GoDown"].ToString() != "")
                            {
                                gdid = "GODOWN";
                            }
                            //if (decimal.Parse(dataGridView1.Rows[i].Cells["Net"].Value.ToString()) <= decimal.Parse(dataGridView1.Rows[i].Cells["PurRate"].Value.ToString()))
                            //{
                            //    dataGridView1.Rows[i].DefaultCellStyle.ForeColor = Color.DarkRed;
                            //}
                        }
                        if (gdid != "")
                        {
                            dataGridView1.Columns["GoDown"].Visible = true;
                        }
                        lbl_SubTot.Text = (tot_taxable + tot_disc).ToString("0.00") + " - " + tot_disc.ToString("0.00");
                        lbl_Items.Text = "Total Qty (" + dt.Rows.Count.ToString() + ")";
                        lbl_Qty.Text = tot_qty.ToString("0.00");
                        //lbl_Disc.Text = tot_disc.ToString("0.00");
                        lbl_Taxableval.Text = tot_taxable.ToString("0.00") + " + " + tot_GST.ToString("0.00");
                        //lbl_PurVal.Text = tot_pur.ToString("0.00");
                        string prodfit = "";
                        if ((tot - tot_pur) > 0)
                        {
                            prodfit = "PROFIT - " + (tot - tot_pur).ToString("0.00");
                        }
                        else
                        {
                            prodfit = "LOSS - " + (tot_pur - tot).ToString("0.00");
                        }
                        lbl_Profit.Text = "Purchase(Rs) - " + tot_pur.ToString("0.00") + " " + prodfit.ToString();
                        //GSTAmt.Text = tot_GST.ToString("0.00");
                        //CessAmt.Text = tot_cess.ToString("0.00");
                        //lbl_Roundoff.Text = (decimal.Parse(Math.Round(tot).ToString("0.00")) - tot).ToString("0.00");
                        txt_NetAmt.Text = decimal.Parse(Math.Round(tot).ToString("0")).ToString("0.00");
                        vinLabel5.Text = "Bill Value. " + txt_NetAmt.Text;
                        calc_bal();
                        update_Balance();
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
                        cmb_BillType.Enabled = false;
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
                        cmb_BillType.Enabled = true;
                        txt_UniqNo.Text = "";
                    }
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
            try
            {
                decimal paid = 0m;
                try
                {
                    paid = decimal.Parse(txt_Card.Text);
                }
                catch { }
                decimal cpaid = 0m;
                try
                {
                    cpaid = decimal.Parse(txt_Cash.Text);
                }
                catch { }
                paid = (paid + cpaid);
                decimal amtin = 0m;
                decimal amtout = 0m;
                int credittype = 1;
                DataTable dt = dbfunction.dt_fetchparty.Select("Cus_ID='" + cusid.ToString() + "'").CopyToDataTable();
                if (dt.Rows[0]["cus_pstatus"].ToString() == "B")
                {
                    amtout = decimal.Parse(txt_NetAmt.Text);
                    amtin = paid;
                    credittype = -1;
                }
                else
                {
                    amtin = decimal.Parse(txt_NetAmt.Text);
                    amtout = paid;
                    credittype = 1;
                }
                if (decimal.Parse(txt_NetAmt.Text) == 0)
                {
                    amtin = 0;
                    amtout = 0;
                    cpaid = 0;
                }

                dbfunction.getTable("pr_insert_Balance '" + cusid.ToString() + "','" + txt_InvoiceNo.Text + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" +
                    cmb_Branch.SelectedValue.ToString() + "','SALES','" + inc_date.Value.ToString("yyyyMMdd") + "','" + amtin.ToString() + "','" +
                    amtout.ToString() + "',0,'S','" + cmb_Payment.Text + "','" + txt_InvoiceNo.Text + "','SALES BILL','','" + dbfunction.userid + "','B',0,'" +
                    txt_InvoiceNo.Text + "','" + dbfunction.Acc_ID + "','" + txt_UniqNo.Text + "','" + cpaid.ToString() + "','" + credittype.ToString() + "','"+
                    sal_accounts.ToString()+"'");
            }
            catch 
            {
                dbfunction.getTable("delete from balance where CB_UniqueNo='" + txt_UniqNo.Text + "' and CB_TType='SALES'");
            }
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
                decimal rent = 0m;
                try
                {
                    rent = decimal.Parse(sal_rent.Text);
                }
                catch { }
                decimal labour = 0m;
                try
                {
                    labour = decimal.Parse(sal_labour.Text);
                }
                catch { }
                if (cus_name.Text == "")
                {
                    cus_cellno.Text = cus_name.Text;
                }
                try
                {
                    sal_accounts = int.Parse(cmb_accounts.SelectedValue.ToString());
                }
                catch { }
                if (txt_Paid.Text == "")
                {
                    txt_Paid.Text = "0";
                }
                dbfunction.getTable("pr_update_sales_bill '" + txt_InvoiceNo.Text + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" +
                  freight.ToString() + "','" + tdis.ToString() + "','" + odisper.ToString() + "','" + odisc.ToString() + "','" +
                  cmb_Branch.SelectedValue.ToString() + "','" + txt_Bundle.Text + "','" + cmb_Transport.Text + "','" +
                  cmb_Payment.Text + "','" + cmb_vehicle.Text + "','" + AG.ToString() + "','" + bank.ToString() + "','" +
                  cus_name.Text + "','" + cusid.ToString() + "','" + txt_Paid.Text + "','" + txt_Cash.Text + "','" + txt_Card.Text + "','" +
                  months.ToString() + "','" + interest.ToString() + "','" + cus_cellno.Text + "','" + Route_Name.Text + "','" + accid.ToString() + "','" +
                  consigneeid.ToString() + "',0,'" + dispatchid.ToString() + "','" + cmb_referrer.Text + "','" + txt_UniqNo.Text + "','" +
                  sal_suptyp.SelectedValue.ToString() + "','" + rent.ToString() + "','" + labour.ToString() + "','" + sal_accounts.ToString() + "'");
                dbfunction.Query_Label = "pr_update_sales_bill";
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
            //label10.Text = "PRODUCT";
            id = 0;
            prod_id = 0;
            txt_code.Text = "";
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
                if (e.KeyCode == Keys.F10)
                {
                    billstatus = "P";
                    SAVE();
                }
                if (e.KeyCode == Keys.F11)
                {
                    billstatus = "V";
                    SAVE();
                }
                if (e.KeyCode == Keys.F12)
                {
                    billstatus = "S";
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
                if (e.KeyCode == Keys.F5)
                {
                    insert();
                    //txt_Product.Focus();
                }
                if (e.KeyCode == Keys.Escape)
                {
                    if (DGV_Customer.Visible == true)
                    {
                        DGV_Customer.Visible = false;
                        return;
                    }
                    if (dgvproducts.Visible == true)
                    {
                        dgvproducts.Visible = false;
                        return;
                    }
                    if (tabControl1.SelectedIndex == 1)
                    {
                        tabControl1.SelectedIndex = 0;

                        fetch_report(); 
                        return;
                    }
                    this.Close();
                    //if (dataGridView1.Rows.Count > 0)
                    //{
                    //    //submit();
                    //    billstatus = "S";
                    //    SAVE();
                    //    //MessageBox.Show("Bill Saved Successfully", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //}
                    //new_bill();
                    ////this.Close();
                }
                //if (e.KeyCode == Keys.F11)
                //{
                //    txt_ODiscper.Focus();
                //}
                //if (e.KeyCode == Keys.F9)
                //{
                //    //txt_ODiscper.Focus();
                //    try
                //    {
                //        if (lbl_Profit.Visible == true)
                //        {
                //            lbl_Profit.Visible = false;
                //            //return;
                //        }
                //        else if (lbl_Profit.Visible == false)
                //        {
                //            lbl_Profit.Visible = true;
                //        }
                //    }
                //    catch { }
                //    try
                //    {
                //        if (groupBox3.Visible == true)
                //        {
                //            groupBox3.Visible = false;
                //            //return;
                //        }
                //        else if (groupBox3.Visible == false)
                //        {
                //            groupBox3.Visible = true;
                //        }
                //    }
                //    catch { }
                //}

                //if (e.Modifiers == Keys.Alt & e.KeyCode == Keys.U)
                //{
                //    //if (label21.Visible == true)
                //    //{
                //    //    label21.Visible = false;
                //    //    txt_UniqNo.Visible = false;
                //    //}
                //    //else
                //    //{
                //    //    label21.Visible = true;
                //    //    txt_UniqNo.Visible = true;
                //    //}
                //}

                //if (e.KeyCode == Keys.F10)
                //{
                //    Master.ProductMaster obj = new Genuine_WS.Master.ProductMaster();
                //    obj.Size = new System.Drawing.Size(this.Width - 50, this.Height - 90);
                //    obj.Location = new Point(50, 120);
                //    obj.Show();
                //    obj.BringToFront();
                //}

                //if (e.KeyCode == Keys.F12)
                //{
                //    tabControl1.SelectedIndex = 2;
                //}
                //if (e.Modifiers == Keys.Shift & e.KeyCode == Keys.F5)
                //{
                //    if (prod_id > 0)
                //    {
                //        Genuine_WS.Sales.Split_Screen obj = new Split_Screen();
                //        obj.prodid = prod_id;
                //        obj.sp_product.Text = txt_Product.Text;
                //        obj.ShowDialog();
                //        //submit();
                //    }
                //    else
                //    {
                //        MessageBox.Show("Enter Valid Product Name and Continue", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //    }
                //}
            }
            catch { }
        }

        public void fetch_state()
        {
            //try
            //{
            //    DataTable dt = dbfunction.getTable("select * from state_master");
            //    cmb_Nstate.DataSource = dt;
            //    cmb_Nstate.DisplayMember = "State_Name";
            //    cmb_Nstate.ValueMember = "State_ID";
            //    cmb_Nstate.SelectedIndex = -1;
            //}
            //catch { }
        
            //try
            //{
            //    DataTable dt = dbfunction.getTable("select distinct cus_city from customer_master where cus_status='A'");
            //    cmb_Ncity.DataSource = dt;
            //    cmb_Ncity.DisplayMember = "cus_city";
            //    cmb_Ncity.ValueMember = "cus_city";
            //    cmb_Ncity.SelectedIndex = -1;
            //}
            //catch { }
            //try
            //{
            //    DataTable dt = dbfunction.getTable("select distinct cus_name from customer_master where cus_status='A'");
            //    cmb_NCustomer.DataSource = dt;
            //    cmb_NCustomer.DisplayMember = "cus_name";
            //    cmb_NCustomer.ValueMember = "cus_name";
            //    cmb_NCustomer.SelectedIndex = -1;
            //}
            //catch { }
        }

        public void fetch_color()
        {
            try
            {
                cus_cellno.BackColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["txt_backcolor"].ToString());
                cus_name.BackColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["txt_backcolor"].ToString());
                cus_cellno.ForeColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["txt_forecolor"].ToString());
                cus_name.ForeColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["txt_forecolor"].ToString());
            }
            catch { }
        }

        private void CustomerMaster_Load(object sender, EventArgs e)
        {
            fetch_color();
            try
            {
                if (dbfunction.sales_disc == "No")
                {
                    txt_oDisc.Visible = false;
                    txt_ODiscper.Visible = false;
                    txt_Freight.Visible = false;
                    txt_TDisc.Visible = false;
                    sal_rent.Visible = false;
                    sal_labour.Visible = false;
                    label16.Visible = false;
                    label18.Visible = false;
                    label19.Visible = false;
                    label8.Visible = false;
                    label9.Visible = false;
                    label50.Visible = false;
                }
            }
            catch { }
            //accid
            try
            {
                fetch_arrow("Up");
                dbfunction.DGVStyle(DGV_Customer, "2", "");
                dbfunction.DGVStyle(dgvproducts, "2", "");
                dbfunction.DGVStyle_salgrid(dataGridView1, "2", "");
                dbfunction.DGVStyle_salgrid(dataGridView6, "2", "");
                dbfunction.DGVStyle_salgrid(dataGridView7, "2", "");
                dbfunction.DGVStyle_salgrid(dataGridView4, "2", "");
                dbfunction.DGVStyle_salgrid(dataGridView2, "1", "Resize");
                dataGridView1.ReadOnly = false;
                dataGridView2.ReadOnly = false;
                connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
                if (dbfunction.einvoice_loc == "")
                {
                    btn_ewaybill.Visible = false;
                }
                //radioButton1.Checked = true;
                //fetch_cuslist();
                //fetch_state();
                ////cmb_Payment.Text = "CREDIT";
                //fetch_customer("S");
                fetch_combo();
                fetch_branch();
                //DataTable dt = dbfunction.getTable("select * from branch_master where branch_id='" + cmb_Branch.SelectedValue.ToString() + "'");
                if (dbfunction.dt_subbranch.Rows[0]["Branch_SalGST"].ToString() == "Incl.Tax")
                {
                    radio_Incl.Checked = true;
                }
                //if (dt.Rows[0]["Branch_PurVal"].ToString() == "Excl.Tax")
                else
                {
                    radio_Excl.Checked = true;
                }
                fetch_margintype();
                //fetch_Route();
                //fetch_product();
                //fetch_Route1();
                fetch_record();
                fetch_default();
                //FETCH_group();
                fetch_Paytype();
                fetch_billtype();
                checkBox4.Checked = true;
                 //dgvproducts.Columns["Brand"].Width = 60;
                //dgvproducts.Columns["Code"].Width = 60;
                //dgvproducts.Columns["Price"].Width = 60;
                //dgvproducts.Columns["MRP"].Width = 60;
                //dgvproducts.Columns["GST%"].Width = 50;
                //dgvproducts.Columns["Stock"].Width = 80;
                //dgvproducts.Columns["Product"].Width = 330;
            }
            catch { }
            try
            {
                //DataTable dt = dbfunction.getTable("select * from Rights_assign left outer join MenuMaster on RA_MenuID=Id where Menu_Status='B' and RA_Rights='" + dbfunction.rights + "'");
                if (dbfunction.dt_rightsassign.Rows.Count > 0)
                {
                    for (int i = 0; i < dbfunction.dt_rightsassign.Rows.Count; i++)
                    {
                        if (dbfunction.dt_rightsassign.Rows[i]["Menu"].ToString() == "Sales_Balance")
                        {
                            vinLabel1.Visible = false;
                            vinLabel2.Visible = false;
                            vinLabel3.Visible = false;
                            //vinLabel21.Visible = false;
                            //txt_oBalance.Visible = false;
                            txt_OB.Visible = false;
                            txt_NetAmt.Visible = false;
                            txt_BillOb.Visible = false;
                        }
                        if (dbfunction.dt_rightsassign.Rows[i]["Menu"].ToString() == "Default_Credit")
                        {
                            dbfunction.Default_Credit = "Yes";
                        }
                        if (dbfunction.dt_rightsassign.Rows[i]["Menu"].ToString() == "Sales_ReBill")
                        {
                            Sales_ReBill.Visible = false;
                        }
                        if (dbfunction.dt_rightsassign.Rows[i]["Menu"].ToString() == "Sales_Edit")
                        {
                            dataGridView2.Columns[0].Visible = false;
                        }
                        if (dbfunction.dt_rightsassign.Rows[i]["Menu"].ToString() == "Sales_Delete")
                        {
                            dataGridView2.Columns[1].Visible = false;
                        }
                        if (dbfunction.dt_rightsassign.Rows[i]["Menu"].ToString() == "Previous_Report Edit")
                        {
                            prev_editstatus = "Dont Edit";
                        }
                        if (dbfunction.dt_rightsassign.Rows[i]["Menu"].ToString() == "Previous_Report Delete")
                        {
                            prev_Delstatus = "Dont Delete";
                        }
                        try
                        {
                            Control[] ctrl1 = this.Controls.Find(dbfunction.dt_rightsassign.Rows[i]["Menu"].ToString(), true);
                            foreach (Button box in ctrl1)
                            {
                                box.Visible = false;
                                //MessageBox.Show("" + box.ToString());
                            }
                        }
                        catch { }
                    }
                }
            }
            catch { }
            load = true;
            fetch_report();
            //load_product();
            load_cusdetails();
            cus_cellno.Focus();

            sal_suptyp.Text = "Business To Consumer";

            try
            {
                if (dbfunction.Mail == "Yes")
                {
                    Sales_Mail.Visible = true;
                }
                if (dbfunction.Whatsapp_message == "Yes")
                {
                    Sales_Whatsapp.Visible = true;
                }
            }
            catch { }
            fetch_owner();
            if (qt_bill != "")
            {
                tabControl1.SelectedIndex = 1;
                txt_UniqNo.Text = qt_bill.ToString();
                cmb_Branch.Text = cmb_branch_rpt.Text;

                fetch_oldrecord();
                fetch_record();
                tabControl1.SelectedIndex = 1;
                paid();
                txt_Product.Focus();
            }
        }

        public string qt_bill = "";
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

        string prev_editstatus = "Edit";
        string prev_Delstatus = "Delete";

        public void load_cusdetails()
        {
            try
            {
                cus_city.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cus_city.AutoCompleteSource = AutoCompleteSource.CustomSource;
                AutoCompleteStringCollection col1 = new AutoCompleteStringCollection();

                DataTable dtType1 = dbfunction.dt_party.Select("payStatus='S'").CopyToDataTable();
                dtType1 = dbfunction.SelectDistinct(dtType1, "City");
                for (int i = 0; i < dtType1.Rows.Count; i++)
                {
                    col1.Add(dtType1.Rows[i]["City"].ToString());
                }

                cus_city.AutoCompleteCustomSource = col1;
            }
            catch { }
            try
            {
                cus_pincode.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cus_pincode.AutoCompleteSource = AutoCompleteSource.CustomSource;
                AutoCompleteStringCollection col1 = new AutoCompleteStringCollection();

                DataTable dtType1 = dbfunction.dt_party.Select("payStatus='S'").CopyToDataTable();
                dtType1 = dbfunction.SelectDistinct(dtType1, "Pincode");
                for (int i = 0; i < dtType1.Rows.Count; i++)
                {
                    col1.Add(dtType1.Rows[i]["Pincode"].ToString());
                }

                cus_pincode.AutoCompleteCustomSource = col1;
            }
            catch { }
            try
            {
                cus_state.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cus_state.AutoCompleteSource = AutoCompleteSource.CustomSource;
                AutoCompleteStringCollection col1 = new AutoCompleteStringCollection();

                DataTable dtType1 = dbfunction.dt_Ref.Select("Group='State'").CopyToDataTable(); 
                for (int i = 0; i < dtType1.Rows.Count; i++)
                {
                    col1.Add(dtType1.Rows[i]["Name"].ToString());
                }

                cus_state.AutoCompleteCustomSource = col1;
            }
            catch { }
            try
            {
                ship_city.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                ship_city.AutoCompleteSource = AutoCompleteSource.CustomSource;
                AutoCompleteStringCollection col1 = new AutoCompleteStringCollection();

                DataTable dtType1 = dbfunction.dt_party.Select("payStatus='C'").CopyToDataTable();
                dtType1 = dbfunction.SelectDistinct(dtType1, "City");
                for (int i = 0; i < dtType1.Rows.Count; i++)
                {
                    col1.Add(dtType1.Rows[i]["City"].ToString());
                }

                ship_city.AutoCompleteCustomSource = col1;
            }
            catch { }
            try
            {
                ship_pincode.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                ship_pincode.AutoCompleteSource = AutoCompleteSource.CustomSource;
                AutoCompleteStringCollection col1 = new AutoCompleteStringCollection();

                DataTable dtType1 = dbfunction.dt_party.Select("payStatus='C'").CopyToDataTable();
                dtType1 = dbfunction.SelectDistinct(dtType1, "Pincode");
                for (int i = 0; i < dtType1.Rows.Count; i++)
                {
                    col1.Add(dtType1.Rows[i]["Pincode"].ToString());
                }

                ship_pincode.AutoCompleteCustomSource = col1;
            }
            catch { }
            try
            {
                ship_state.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                ship_state.AutoCompleteSource = AutoCompleteSource.CustomSource;
                AutoCompleteStringCollection col1 = new AutoCompleteStringCollection();

                DataTable dtType1 = dbfunction.dt_Ref.Select("Group='State'").CopyToDataTable();
                for (int i = 0; i < dtType1.Rows.Count; i++)
                {
                    col1.Add(dtType1.Rows[i]["Name"].ToString());
                }

                ship_state.AutoCompleteCustomSource = col1;
            }
            catch { }

            try
            {
                dis_state.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                dis_state.AutoCompleteSource = AutoCompleteSource.CustomSource;
                AutoCompleteStringCollection col1 = new AutoCompleteStringCollection();

                DataTable dtType1 = dbfunction.dt_Ref.Select("Group='State'").CopyToDataTable();
                for (int i = 0; i < dtType1.Rows.Count; i++)
                {
                    col1.Add(dtType1.Rows[i]["Name"].ToString());
                }

                dis_state.AutoCompleteCustomSource = col1;
            }
            catch { }
        }

        public string griddesign = "D";
        public void load_product()
        {
            string type = "";
            try
            {
                type = cmb_type.SelectedValue.ToString();
            }
            catch { }
            dbfunction.load_salprod(type.ToString(), cmb_Branch.SelectedValue.ToString(), inc_date.Value.ToString("yyyyMMdd"), accid.ToString());
            //fetch_product();
        }

        public void fetch_Paytype()
        {
            try
            {
                cmb_Payment.DataSource = dbfunction.dt_Ref.Select("Group='Payment Type'").CopyToDataTable();
                cmb_Payment.DisplayMember = "Name";
                cmb_Payment.ValueMember = "Code";
                cmb_Payment.SelectedIndex = 0;
            }
            catch { }
        }
        public void fetch_billtype()
        {
            try
            {
                cmb_BillType.DataSource = dbfunction.dt_Ref.Select("Group='Bill Type'").CopyToDataTable();
                cmb_BillType.DisplayMember = "Name";
                cmb_BillType.ValueMember = "Code";
                cmb_BillType.SelectedIndex = accid - 1;
            }
            catch { }

            try
            {
                sal_suptyp.DataSource = dbfunction.dt_Ref.Select("Group='Supplier Type'").CopyToDataTable();
                sal_suptyp.DisplayMember = "Name";
                sal_suptyp.ValueMember = "Code";
                sal_suptyp.SelectedIndex = 0;
            }
            catch { }

            try
            {
                bill_type.DataSource = dbfunction.dt_billmode.Select("GroupName='Bill Type' or GroupName=''").CopyToDataTable();
                bill_type.DisplayMember = "Name";
                bill_type.ValueMember = "Code";
                bill_type.SelectedIndex = 0;
            }
            catch { }
        }

        public void fetch_margintype()
        {

            try
            {
                cmb_type.DataSource = dbfunction.dt_Ref.Select("Group='Margin Type'").CopyToDataTable();
                cmb_type.DisplayMember = "Name";
                cmb_type.ValueMember = "Format";
                cmb_type.SelectedIndex = 0;
            }
            catch { }
        }

        public void FETCH_group()
        {
            //try
            //{
            //    DataTable dt = dbfunction.getTable("select distinct pm_tname from product_master where pm_status='A'");
            //    cmb_Group.DataSource = dt;
            //    cmb_Group.DisplayMember = "pm_tname";
            //    cmb_Group.ValueMember = "pm_tname";
            //    cmb_Group.SelectedIndex = -1;
            //}
            //catch { }
        }
       
        public void fetch_default()
        {
            try
            {
                //DataTable dt = dbfunction.dt_subbranch.Select("Group='Bill Type'").CopyToDataTable();//dbfunction.getTable("select * from Branch_Master where Branch_id='" + cmb_Branch.SelectedValue.ToString() + "'");
                DataTable dt = dbfunction.dt_subbranch;
                DataRow[] dr = dt.Select("Branch_id='" + cmb_Branch.SelectedValue.ToString() + "'"); 
                cmb_PrintType.Text = dt.Rows[0]["Branch_SalBill"].ToString();
            }
            catch { }
        }

        int searchid = 0;
        public void fetch_product()
        {
            try
            {
                if (dbfunction.dt_salproduct == null)
                {
                    load_product();
                }
                DataTable dt = dbfunction.dt_salproduct.Select("Product like '%" + txt_Product.Text + "%' or Brand  like '%" + txt_Product.Text + "%' or Code  like '%" + 
                    txt_Product.Text + "%' or Barcode  like '" + txt_Product.Text + "%' or Prod  like '%" + txt_Product.Text + "%'").CopyToDataTable();
                dgvproducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                BindingSource bindingSource = new BindingSource();
                bindingSource.DataSource = dt;// dbfunction.dt_salproduct;
                dgvproducts.DataSource = bindingSource;
                dgvproducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
                //dgvproducts.DataSource = dbfunction.dt_salproduct;
                dgvproducts.Columns["ID"].Visible = false;
                dgvproducts.Columns["ostock"].Visible = false;
                dgvproducts.Columns["SNo"].Visible = false;
                dgvproducts.Columns["pm_UOM"].Visible = false;
                dgvproducts.Columns["pm_pcuom"].Visible = false;
                dgvproducts.Columns["RateType"].Visible = false;
                dgvproducts.Columns["Product"].Width = 250;
                dgvproducts.Columns["Prod"].Visible = false;
                dgvproducts.Columns["PRate"].Visible = false;
                dgvproducts.Columns["pm_TName"].Visible = false;
                dgvproducts.Columns["GID"].Visible = false;
                dgvproducts.Columns["GDID"].Visible = false;
                dgvproducts.Columns["Brand"].Visible = false;
                dgvproducts.Columns["Purcode"].Visible = false;
                dgvproducts.Columns["Stock"].Visible = false;
                dgvproducts.Columns["PC Stock"].Visible = false;
                dgvproducts.Columns["Status"].Visible = false;
                this.dgvproducts.Columns["Box Stock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                this.dgvproducts.Columns["PCS Stock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                //dgvproducts.Columns["PC Stock"].Visible = false;
                //dgvproducts.Columns["GoDown"].Visible = false;
                dgvproducts.Columns["GST%"].Visible = false;
                dgvproducts.Columns["PCS"].Visible = false;
            }
            catch 
            {
                dgvproducts.Visible = false;
                dgvproducts.DataSource = "";
            }
        }

        public void fetch_branch()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_Branch_subid '" + dbfunction.Branch + "'");
                cmb_Branch.DataSource = dbfunction.dt_subbranch;
                cmb_Branch.DisplayMember = "Branch_Code";
                cmb_Branch.ValueMember = "Branch_ID";
                cmb_Branch.SelectedIndex = 0;
                fetch_bank();
            }
            catch { }

            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_Branch_subid '" + dbfunction.Branch + "'");
                cmb_branch_rpt.DataSource = dbfunction.dt_subbranch;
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
                DataTable dt = dbfunction.getTable("SELECT DISTInct sal_referrer FROM Sales where sal_referrer!=''");
                cmb_referrer.DataSource = dt;
                cmb_referrer.DisplayMember = "sal_referrer";
                cmb_referrer.ValueMember = "sal_referrer";
                cmb_referrer.SelectedIndex = -1;
            }
            catch { }

            try
            {
                DataTable dt = dbfunction.dt_party.Select("payStatus='S'").CopyToDataTable();
                cmb_Sup_Rpt.DataSource = dt;
                cmb_Sup_Rpt.DisplayMember = "Party";
                cmb_Sup_Rpt.ValueMember = "ID";
                cmb_Sup_Rpt.SelectedIndex = -1;
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.dt_party.Select("payStatus='S'").CopyToDataTable();
                comboBox3.DataSource = dt;
                comboBox3.DisplayMember = "Party";
                comboBox3.ValueMember = "ID";
                comboBox3.SelectedIndex = -1;
            }
            catch { }
            //try
            //{
            //    DataTable dt = dbfunction.getTable("select AG_id as ID,AG_name as Name from Agent_Master where AG_status='A'");
            //    cmb_Agent.DataSource = dt;
            //    cmb_Agent.DisplayMember = "Name";
            //    cmb_Agent.ValueMember = "ID";
            //    cmb_Agent.SelectedIndex = -1;
            //}
            //catch { }

            try
            {
                DataTable dt = dbfunction.getTable("SELECT DISTInct sal_transport FROM Sales where sal_transport!=''");
                cmb_Transport.DataSource = dt;
                cmb_Transport.DisplayMember = "sal_transport";
                cmb_Transport.ValueMember = "sal_transport";
                cmb_Transport.SelectedIndex = -1;
            }
            catch { }

            try
            {
                DataTable dt = dbfunction.getTable("SELECT DISTInct sal_vehicle FROM Sales where sal_vehicle!=''");
                cmb_vehicle.DataSource = dt;
                cmb_vehicle.DisplayMember = "sal_vehicle";
                cmb_vehicle.ValueMember = "sal_vehicle";
                cmb_vehicle.SelectedIndex = -1;
            }
            catch { }
        }

        public static bool search = true;
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                //fetch_product();
                if (txt_Product.Text == "" || txt_Product.Text == "+" || txt_Product.Text == "-")
                {
                    //panel4.Visible = true;
                    //(dgvproducts.DataSource as DataTable).DefaultView.RowFilter = "Product like '@'";
                    dgvproducts.Visible = false;
                }
                else
                {
                    dgvproducts.Visible = true;
                    dgvproducts.BringToFront();
                    fetch_product();
                    //(dgvproducts.DataSource as DataTable).DefaultView.RowFilter = "Product like '%" + txt_Product.Text + "%' or Brand  like '%" + txt_Product.Text + "%' or Code  like '%" + txt_Product.Text + "%' or Barcode  like '" + txt_Product.Text + "%' or Prod  like '%" + txt_Product.Text + "%'";
                    //(dgvproducts.DataSource as DataTable).DefaultView.RowFilter = "Product like '%" + txt_Product.Text + "%'";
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

                        dbfunction.getTable("pr_delete_sales_id '" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "','" + dbfunction.userid + "'");
                        dbfunction.Query_Label = "pr_delete_sales_id";
                        fetch_record();
                        load_product(); 
                        //fetch_product();
                    }
                }
                if (e.ColumnIndex == 2)
                {
                    Genuine_WS.Sales.Notepad obj = new Notepad();
                    obj.product = dataGridView1.Rows[e.RowIndex].Cells["Product Name"].Value.ToString();
                    obj.id = dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString();
                    obj.remarks = dataGridView1.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                    obj.type = "sales";
                    obj.ShowDialog();
                    fetch_record();
                }
            }
            catch { }
        }

        string save_type = "";
        int gdid = 0;
        int purid = 0;
        decimal pc_stock = 0m;
        string item_size = "";
        string stock_validate = "";
        string Purcode = "";
        //string barcode = "";
        public void Get_prod()
        {
            try
            {
                //rowindex=int.Parse(dgvproducts.Rows[])
                try
                {
                    row_indexs = int.Parse(dgvproducts.SelectedRows[0].Cells["SNo"].Value.ToString());//dgvproducts.SelectedRows[0].Index;
                }
                catch { }
                prod_id = int.Parse(dgvproducts.SelectedRows[0].Cells["ID"].Value.ToString());
                txt_Rate.Text = (decimal.Parse(dgvproducts.SelectedRows[0].Cells["Price"].Value.ToString())).ToString();
                stock = decimal.Parse(dgvproducts.SelectedRows[0].Cells["Stock"].Value.ToString());
                pc_stock = decimal.Parse(dgvproducts.SelectedRows[0].Cells["PC Stock"].Value.ToString());
                stock_validate = (dgvproducts.SelectedRows[0].Cells["Status"].Value.ToString());
                gdid = int.Parse(dgvproducts.SelectedRows[0].Cells["GDID"].Value.ToString());
                purid = int.Parse(dgvproducts.SelectedRows[0].Cells["GID"].Value.ToString());
                save_type = (dgvproducts.SelectedRows[0].Cells["RateType"].Value.ToString());
                srate = decimal.Parse(dgvproducts.SelectedRows[0].Cells["Price"].Value.ToString());
                prate = decimal.Parse(dgvproducts.SelectedRows[0].Cells["PRate"].Value.ToString());
                txt_code.Text = dgvproducts.SelectedRows[0].Cells["Barcode"].Value.ToString();
                barcode = dgvproducts.SelectedRows[0].Cells["Barcode"].Value.ToString();
                Purcode = dgvproducts.SelectedRows[0].Cells["Purcode"].Value.ToString();
                //item_size = dgvproducts.SelectedRows[0].Cells["Size"].Value.ToString();
                //if (stock <= 0)
                //{
                //    label10.Text = "PRODUCT : NO STOCK";
                //}
                //else
                {
                    //label10.Text = "PRODUCT (STOCK : " + stock.ToString()+")";
                }
                txt_Product.Text = dgvproducts.SelectedRows[0].Cells["Product"].Value.ToString();
                try
                {
                    DataTable dpcs = dbfunction.dt_fetchpieces.Select("id='" + prod_id.ToString() + "'").CopyToDataTable();
                    cmb_size.DataSource = dpcs;
                    cmb_size.DisplayMember = "uom";
                    cmb_size.ValueMember = "pcs";
                    cmb_size.SelectedIndex = 0;
                    if (dpcs.Rows.Count <= 1)
                    {
                        cmb_size.Focus();
                    }
                }
                catch { }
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
        int enterid = 0;
        int row_indexs = 0;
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
                            //barcode = txt_Product.Text;
                            //txt_Product.Text = "";
                            //(dgvproducts.DataSource as DataTable).DefaultView.RowFilter = "Code like '" + barcode.ToString() + "'";
                            //if ((dgvproducts.Rows.Count) == 1)
                            //{
                            //    Get_prod();
                            //}
                            //else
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
                            button11.Focus();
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
                DataTable dt = dbfunction.getTable("Pr_fetch_Sales_UniqueNo '" + txt_InvoiceNo.Text + "','" + cmb_Branch.SelectedValue.ToString()
                    + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + accid.ToString() + "'");
                if (dt.Rows.Count > 0)
                {
                    if (Sales_ReBill.Visible == true)
                    {
                        txt_UniqNo.Text = dt.Rows[0]["sal_uniqID"].ToString();
                        fetch_oldrecord();
                        fetch_record();
                        txt_Product.Focus();
                        paid();
                    }
                    else
                    {
                        MessageBox.Show("Sorry You Dont Have Rights to Edit Old Bill", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        new_bill();
                        fetch_uniqID();
                    }
                }
                else
                {
                    string bill = txt_InvoiceNo.Text;
                    new_bill();
                    fetch_uniqID();
                    txt_InvoiceNo.Text = bill.ToString();
                    txt_Product.Focus();
                }
            }
        }

        public void fetch_oldrecord()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_get_Sales_records '"+txt_UniqNo.Text+"','"+inc_date.Value.ToString("yyyyMMdd")+"'");//'" + txt_InvoiceNo.Text + "','" + cmb_Branch.SelectedValue.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + accid.ToString() + "'");
                dbfunction.Query_Label = "pr_get_Sales_records";
                //dateTimePicker1.Value = DateTime.Parse(dt.Rows[0]["Sal_Recdt"].ToString());
                try
                {
                    accid = int.Parse(dt.Rows[0]["sal_accid"].ToString());
                    DataTable dbilltype = dbfunction.dt_Ref.Select("Group='Bill Type' and Code='"+accid.ToString()+"'").CopyToDataTable();
                    cmb_BillType.Text = dbilltype.Rows[0]["Name"].ToString();
                    //cmb_BillType.SelectedValue = int.Parse(dt.Rows[0]["sal_accid"].ToString());
                }
                catch { }
                try
                {
                    cmb_accounts.SelectedValue = int.Parse(dt.Rows[0]["sal_accounts"].ToString());
                    sal_accounts = int.Parse(dt.Rows[0]["sal_accounts"].ToString());
                }
                catch { }
                txt_InvoiceNo.Text = dt.Rows[0]["BillNo"].ToString();
                inc_date.Value = DateTime.Parse(dt.Rows[0]["Sal_date"].ToString());
                txt_Cash.Text = dt.Rows[0]["Cash"].ToString();
                txt_Card.Text = dt.Rows[0]["Card"].ToString();
                cmb_Transport.Text = dt.Rows[0]["Transport"].ToString();
                cmb_vehicle.Text = dt.Rows[0]["Vehicle"].ToString();
                //lbl_cus.Text = dt.Rows[0]["Customer"].ToString();
                cus_cellno.Text = dt.Rows[0]["CellNo"].ToString();
                cus_name.Text = dt.Rows[0]["Customer"].ToString();
                //ship_cellno.Text = dt.Rows[0]["Consigneename"].ToString();
                cmb_type.Text = dt.Rows[0]["PType"].ToString();
                Route_Name.Text = dt.Rows[0]["RouteName"].ToString();
                //cmb_CellNo.Text = dt.Rows[0]["CellNo"].ToString();
                //txt_Paid.Text = dt.Rows[0]["PaidAmt"].ToString();
                cusid = int.Parse(dt.Rows[0]["Cusid"].ToString());
                if (cusid > 0)
                {
                    checkBox1.Checked = false;
                    consigneeid = int.Parse(dt.Rows[0]["Consignee"].ToString());
                    Get_Cust();
                    if (cusid == consigneeid)
                    {
                        checkBox1.Checked = true;
                    }
                    else
                    {
                        fetch_consignee();
                    }
                    checkBox4.Checked = false;
                    dispatchid = int.Parse(dt.Rows[0]["Sal_Despatch"].ToString());
                    if (dispatchid == 0)
                    {
                        checkBox4.Checked = true;
                    }
                    else
                    {
                        fetch_despatch();
                    }
                }
                else
                {
                    consigneeid = 0;
                    ship_cellno.ReadOnly = false;
                    ship_addr2.Text = "";
                    ship_addr.Text = "";
                    ship_city.Text = "";
                    ship_gstno.Text = "";
                    ship_name.Text = "";
                    ship_pincode.Text = "";
                    ship_scode.Text = "";
                    ship_state.Text = "";
                    ship_cellno.Text = "";
                    ship_distance.Text = "";
                }
                //panel_NCustomer.Visible = false;
                DGV_Customer.Visible = false;
                try
                {
                    cmb_referrer.Text = dt.Rows[0]["Sal_Referrer"].ToString();
                    cmb_Payment.Text = dt.Rows[0]["Payment"].ToString();
                    cmb_Bank.SelectedValue = int.Parse(dt.Rows[0]["Bankid"].ToString());
                    cmb_Agent.SelectedValue = int.Parse(dt.Rows[0]["Agent"].ToString());
                }
                catch { }
                txt_Bundle.Text = dt.Rows[0]["Bundle"].ToString();
                txt_oDisc.Text = dt.Rows[0]["Disc"].ToString();
                txt_ODiscper.Text = dt.Rows[0]["Discper"].ToString();
                txt_Freight.Text = dt.Rows[0]["Freight"].ToString();
                txt_TDisc.Text = dt.Rows[0]["TDisc"].ToString();
                sal_rent.Text = dt.Rows[0]["sal_rent"].ToString();
                sal_labour.Text = dt.Rows[0]["sal_labour"].ToString();
                //fetch_Balance();
                Sales_ReBill.Checked = false;
                //fetch_ob();
            }
            catch {
                //new_bill();
            }
        }

        private void txt_Disc_TextChanged(object sender, EventArgs e)
        {
            update_Freight_Disc();
            fetch_record();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            billstatus = "P";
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

                if (dbfunction.Default_Credit == "Yes" && cusid > 0)
                {
                    cmb_Payment.Text = "CREDIT";
                }

                update_Freight_Disc();
                submit();
                //update_payment();
                update_Balance();
                ins_irn();
                //dbfunction.getTable("update Branch_Master set Branch_salbill='" + cmb_PrintType.Text + "' where Branch_id='" + cmb_Branch.SelectedValue.ToString() + "'");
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
                       print_PDF_Format1(txt_UniqNo.Text);
                    }
                }
                //MessageBox.Show("Bill Saved Successfully", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                new_bill();
            }
            catch { }
        }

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

        public void ins_irn()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("Pr_fetch_Invoice_Details '"+txt_UniqNo.Text+"',''");

                //JObject ob = new JObject();
                //string s = GITCONTROL.GitClass.GetJSONString(dt).Replace("{\"record\" : ", "").Replace("]}", "]");
                //ob["items"] = JArray.Parse(s);
                
                //ob["id"] = dt.Rows[0]["id"].ToString();
                //ob["supplytype"] = dt.Rows[0]["supplytype"].ToString();
                //ob["subsupplytype"] = dt.Rows[0]["subsupplytype"].ToString();
                //ob["doctype"] = dt.Rows[0]["doctype"].ToString();
                //ob["uniqno"] = dt.Rows[0]["uniqno"].ToString();
                //ob["docno"] = dt.Rows[0]["docno"].ToString();
                //ob["docdate"] = dt.Rows[0]["docdate"].ToString();
                //ob["docstatus"] = dt.Rows[0]["docstatus"].ToString();
                //ob["cmp_legal"] = dt.Rows[0]["cmp_legal"].ToString();
                //ob["cmp_trade"] = dt.Rows[0]["cmp_trade"].ToString();
                //ob["cmp_addr"] = dt.Rows[0]["cmp_addr"].ToString();
                //ob["cmp_addr2"] = dt.Rows[0]["cmp_addr2"].ToString();
                //ob["cmp_loc"] = dt.Rows[0]["cmp_loc"].ToString();
                //ob["cmp_pin"] = dt.Rows[0]["cmp_pin"].ToString();
                //ob["cmp_scode"] = dt.Rows[0]["cmp_scode"].ToString();
                //ob["cmp_actscode"] = dt.Rows[0]["cmp_actscode"].ToString();
                //ob["cmp_phone"] = dt.Rows[0]["cmp_phone"].ToString();
                //ob["cmp_gstno"] = dt.Rows[0]["cmp_gstno"].ToString();
                //ob["cmp_email"] = dt.Rows[0]["cmp_email"].ToString();
                //ob["cus_gstno"] = dt.Rows[0]["cus_gstno"].ToString();
                //ob["cus_name"] = dt.Rows[0]["cus_name"].ToString();
                //ob["cus_trname"] = dt.Rows[0]["cus_trname"].ToString();
                //ob["cus_addr"] = dt.Rows[0]["cus_addr"].ToString();
                //ob["cus_addr2"] = dt.Rows[0]["cus_addr2"].ToString();
                //ob["cus_city"] = dt.Rows[0]["cus_city"].ToString();
                //ob["cus_pincode"] = dt.Rows[0]["cus_pincode"].ToString();
                //ob["cus_scode"] = dt.Rows[0]["cus_scode"].ToString();
                //ob["cus_actscode"] = dt.Rows[0]["cus_actscode"].ToString();
                //ob["cus_pos"] = dt.Rows[0]["cus_pos"].ToString();
                //ob["cus_phone"] = dt.Rows[0]["cus_phone"].ToString();
                //ob["cus_email"] = dt.Rows[0]["cus_email"].ToString();
                //ob["dis_gstin"] = dt.Rows[0]["dis_gstin"].ToString();
                //ob["dis_name"] = dt.Rows[0]["dis_name"].ToString();
                //ob["dis_addr"] = dt.Rows[0]["dis_addr"].ToString();
                //ob["dis_addr2"] = dt.Rows[0]["dis_addr2"].ToString();
                //ob["dis_city"] = dt.Rows[0]["dis_city"].ToString();
                //ob["dis_pincode"] = dt.Rows[0]["dis_pincode"].ToString();
                //ob["dis_scode"] = dt.Rows[0]["dis_scode"].ToString();
                //ob["ship_name"] = dt.Rows[0]["ship_name"].ToString();
                //ob["ship_trname"] = dt.Rows[0]["ship_trname"].ToString();
                //ob["ship_gstno"] = dt.Rows[0]["ship_gstno"].ToString();
                //ob["ship_addr"] = dt.Rows[0]["ship_addr"].ToString();
                //ob["ship_addr2"] = dt.Rows[0]["ship_addr2"].ToString();
                //ob["ship_city"] = dt.Rows[0]["ship_city"].ToString();
                //ob["ship_pincode"] = dt.Rows[0]["ship_pincode"].ToString();
                //ob["ship_scode"] = dt.Rows[0]["ship_scode"].ToString();
                //ob["sub_total"] = dt.Rows[0]["sub_total"].ToString();
                //ob["gross_amt"] = dt.Rows[0]["gross_amt"].ToString();
                //ob["cgstval"] = dt.Rows[0]["cgstval"].ToString();
                //ob["sgstval"] = dt.Rows[0]["sgstval"].ToString();
                //ob["igstval"] = dt.Rows[0]["igstval"].ToString();
                //ob["cessval"] = dt.Rows[0]["cessval"].ToString();
                //ob["stcesval"] = dt.Rows[0]["stcesval"].ToString();
                //ob["discount"] = dt.Rows[0]["discount"].ToString();
                //ob["othchrg"] = dt.Rows[0]["othchrg"].ToString();
                //ob["rndoffamt"] = dt.Rows[0]["rndoffamt"].ToString();
                //ob["totinvval"] = dt.Rows[0]["totinvval"].ToString();
                //ob["totinvvalfc"] = dt.Rows[0]["totinvvalfc"].ToString();
                //ob["transid"] = dt.Rows[0]["transid"].ToString();
                //ob["transname"] = dt.Rows[0]["transname"].ToString();
                //ob["transdistance"] = dt.Rows[0]["transdistance"].ToString();
                //ob["transdocno"] = dt.Rows[0]["transdocno"].ToString();
                //ob["transdocdate"] = dt.Rows[0]["transdocdate"].ToString();
                //ob["vehicleno"] = dt.Rows[0]["vehicleno"].ToString();
                //ob["vehicletype"] = dt.Rows[0]["vehicletype"].ToString();
                //ob["transmode"] = dt.Rows[0]["transmode"].ToString();
                //ob["company"] = dt.Rows[0]["company"].ToString();
                //ob["created_by"] = dt.Rows[0]["created_by"].ToString();
                //ob["created_date"] = dt.Rows[0]["created_date"].ToString();
                //ob["status"] = dt.Rows[0]["status"].ToString();
                ////ob["ackno"] = dt.Rows[0]["ackno"].ToString();
                ////ob["ackdt"] = dt.Rows[0]["ackdt"].ToString();
                ////ob["irn"] = dt.Rows[0]["irn"].ToString();
                ////ob["signedinvoice"] = dt.Rows[0]["signedinvoice"].ToString();
                ////ob["qrcode"] = dt.Rows[0]["qrcode"].ToString();
                ////ob["ewaybillno"] = dt.Rows[0]["ewaybillno"].ToString();
                ////ob["ewaybilldate"] = dt.Rows[0]["ewaybilldate"].ToString();
                ////ob["vaildupto"] = dt.Rows[0]["vaildupto"].ToString();
                ////ob["remarks"] = dt.Rows[0]["remarks"].ToString();
                ////ob["canceldate"] = dt.Rows[0]["canceldate"].ToString();
                ////ob["cancelby"] = dt.Rows[0]["cancelby"].ToString();
                ////ob["cancelrsncode"] = dt.Rows[0]["cancelrsncode"].ToString();
                ////ob["cancelrmrk"] = dt.Rows[0]["cancelrmrk"].ToString();
                ////ob["upvehdate"] = dt.Rows[0]["upvehdate"].ToString();
                ////ob["upvehby"] = dt.Rows[0]["upvehby"].ToString();
                ////ob["updatevehno"] = dt.Rows[0]["updatevehno"].ToString();
                ////ob["reasoncode"] = dt.Rows[0]["reasoncode"].ToString();
                ////ob["reasonrem"] = dt.Rows[0]["reasonrem"].ToString();
                ////ob["ewbrejecteddate"] = dt.Rows[0]["ewbrejecteddate"].ToString();
                ////ob["rejby"] = dt.Rows[0]["rejby"].ToString();
                ////ob["extvaliddate"] = dt.Rows[0]["extvaliddate"].ToString();
                ////ob["extvalidby"] = dt.Rows[0]["extvalidby"].ToString();
                ////ob["remainingdistance"] = dt.Rows[0]["remainingdistance"].ToString();
                ////ob["extnremarks"] = dt.Rows[0]["extnremarks"].ToString();
                ////ob["extnrsncode"] = dt.Rows[0]["extnrsncode"].ToString();
                ////ob["consignmentstatus"] = dt.Rows[0]["consignmentstatus"].ToString();
                ////ob["transittype"] = dt.Rows[0]["transittype"].ToString();
                ////ob["addressline1"] = dt.Rows[0]["addressline1"].ToString();
                ////ob["addressline2"] = dt.Rows[0]["addressline2"].ToString();
                ////ob["addressline3"] = dt.Rows[0]["addressline3"].ToString();
                ////ob["updateddate"] = dt.Rows[0]["updateddate"].ToString();
                ////ob["extvalidupto"] = dt.Rows[0]["extvalidupto"].ToString();
                //ob["transtype"] = dt.Rows[0]["transtype"].ToString();
                //ob["Table_Name"] = "invoice_details";
                //ob["Created_by"] = dbfunction.userid;
                //Post_Data(ob);
                ////
               
                //ob["uniqno"] = txt_UniqNo.Text;
                //ob["docno"] = txt_InvoiceNo.Text;
                //ob["docdate"] = inc_date.Value.ToString("yyyyMMdd");
                ////DataTable dt = dbfunction.getTable("select * from EInvoice_Setting where ID='" + cmb_Branch.SelectedValue.ToString() + "'");

                ////Company
                //ob["cmp_legal"] = dt.Rows[0]["LglNm"].ToString();
                //ob["cmp_trade"] = dt.Rows[0]["TrdNm"].ToString();
                //ob["cmp_addr"] = dt.Rows[0]["Addr1"].ToString();
                //ob["cmp_addr2"] = dt.Rows[0]["Addr2"].ToString();
                //ob["cmp_loc"] = dt.Rows[0]["Loc"].ToString();
                //ob["cmp_pin"] = dt.Rows[0]["Pin"].ToString();
                //ob["cmp_scode"] = dt.Rows[0]["stcd"].ToString();
                //ob["cmp_gstno"] = dt.Rows[0]["GST"].ToString();
                //ob["cmp_phone"] = dt.Rows[0]["ph"].ToString();
                //ob["cmp_email"] = dt.Rows[0]["Em"].ToString();
                //string Cusscode = (dt.Rows[0]["stcd"].ToString());

                ////Dispatch
                //ob["dis_name"] = dt.Rows[0]["LglNm"].ToString();
                //ob["dis_addr"] = dt.Rows[0]["Addr1"].ToString();
                //ob["dis_addr2"] = dt.Rows[0]["Addr2"].ToString();
                //ob["dis_city"] = dt.Rows[0]["Loc"].ToString();
                //ob["dis_pincode"] = dt.Rows[0]["Pin"].ToString();
                //ob["dis_scode"] = dt.Rows[0]["stcd"].ToString();

                //if (cus_scode.Text == "")
                //{
                //    cus_scode.Text = Cusscode.ToString();
                //}
                ////Customer
                ////dt = dbfunction.getTable("SELECT  * FROM customer_master where cus_id='" + cusid.ToString() + "'");
                //ob["cus_gstno"] = cus_gstin.Text;
                //ob["cus_name"] = cus_name.Text;
                //ob["cus_trname"] = cus_name.Text;
                //ob["cus_addr"] = cus_addr.Text;
                //ob["cus_addr2"] = cus_addr2.Text;
                //ob["cus_city"] = cus_city.Text;
                //ob["cus_pincode"] = cus_pincode.Text;
                //ob["cus_scode"] = cus_scode.Text;
                //ob["cus_pos"] = cus_scode.Text;
                //ob["cus_phone"] = cus_cellno.Text;
                //ob["cus_email"] = "";
                //string Cmpscode = (cus_scode.Text);

                ////if (consigneeid > 0)
                ////{
                ////    dt = dbfunction.getTable("SELECT  * FROM customer_master where cus_id='" + consigneeid.ToString() + "'");
                ////}
                //ob["ship_name"] = ship_name.Text;
                //ob["ship_trname"] = ship_name.Text;
                //ob["ship_addr"] = ship_addr.Text;
                //ob["ship_addr2"] = ship_addr2.Text;
                //ob["ship_gstno"] = ship_gstno.Text;
                //ob["ship_city"] = ship_city.Text;
                //ob["ship_pincode"] = ship_pincode.Text;
                //ob["ship_scode"] = ship_scode.Text;

                ////Value Addition
                //ob["sub_total"] = lbl_SubTot.Text;
                //ob["gross_amt"] = lbl_Taxableval.Text;
                ////int Cusscode = int.Parse(ob["cus_scode"]);
                ////int Cmpscode = int.Parse(ob["cus_scode"]);
                //if (Cusscode.ToString() == Cmpscode.ToString())
                //{
                //    ob["cgst_amt"] = (decimal.Parse(GSTAmt.Text) / 2).ToString("0.00");
                //    ob["sgst_amt"] = (decimal.Parse(GSTAmt.Text) / 2).ToString("0.00");
                //    ob["igst_amt"] = "0.00";
                //}
                //else
                //{
                //    ob["cgst_amt"] = "0.00";
                //    ob["sgst_amt"] = "0.00";
                //    ob["igst_amt"] = GSTAmt.Text;
                //}
                //ob["other_amt"] = txt_TDisc.Text;
                //ob["freight_amt"] = txt_Freight.Text;
                //ob["net_amt"] = txt_NetAmt.Text;
                //ob["tcs_amt"] = "0.00";
                //ob["createdby"] = dbfunction.userid;
                //ob["branch"] = cmb_Branch.SelectedValue.ToString();
                //ob["status"] = "A";
                //ob["distance"] = txt_Bundle.Text;
                //ob["transport"] = cmb_Transport.Text;
                //ob["vehicle_no"] = cmb_vehicle.Text;
                //ob["createddate"] = GITCONTROL.GitClass.getdate();
                //ob["Table_Name"] = "invoice_details";
                //ob["Created_by"] = dbfunction.userid;
                //  dt = dbfunction.getTable("select * from invoice_details where uniqno='" + txt_UniqNo.Text + "'");
                //if (dt.Rows.Count > 0)
                //{
                //    ob["ID"] = dt.Rows[0]["ID"].ToString();
                //}
                //ob["supplytype"] = dbfunction.userid;
        
            }
            catch { }
        }

        public string Post_Data(JObject jsonData)
        {
            var json = jsonData;
            //string s1 = json["ID"].ToString();
            string Company = isnull((string)json["Company"], "");
            string Table_Name = isnull((string)json["Table_Name"], "");
            string ID = isnull((string)json["id"], "0");
            string User = isnull((string)json["Created_by"], "");
            string ColumnPerfix = isnull((string)json["ColumnPerfix"], "");
            string Query = "";
            Boolean isIDn = false;

            DataTable dt = dbfunction.getTable("SELECT  * FROM  information_schema.columns where table_name='" + Table_Name + "'");
            DataTable dc = dbfunction.getTable("SELECT * FROM sys.identity_columns WHERE OBJECT_NAME(object_id) = '" + Table_Name + "'");
            int l = 0;
            if (dc.Rows.Count > 0)
            {
                isIDn = true;
                l = 1;
            }

            int auto = 0;
            SqlConnection con = new SqlConnection(dbfunction.connection);

            try
            {
                con.Open();
                SqlCommand com = new SqlCommand();
                com.Connection = con;
                com.CommandType = CommandType.Text;
                if (ID == "0")
                {

                    auto = 0;

                    //if (isIDn == false)
                    //{
                    string s = "select isnull(max(" + dt.Rows[0]["Column_Name"].ToString() + "),0)+1 from " + Table_Name;
                    DataTable dd = dbfunction.getTable(s);
                    if (dd.Rows.Count > 0)
                    {
                        json[dt.Rows[0]["Column_Name"].ToString()] = dd.Rows[0][0].ToString();
                        ID = dd.Rows[0][0].ToString();
                    }
                    //}

                    Query += "insert into " + Table_Name + " (";

                    for (int i = l; i < dt.Rows.Count - 1; i++)
                    {

                        Query += dt.Rows[i]["Column_Name"].ToString() + ",";
                        if (i == 70)
                        {
                            break;
                        }
                    }
                    Query += dt.Rows[dt.Rows.Count - 1]["Column_Name"].ToString() + "";

                    Query += ") Values ( ";


                    for (int i = l; i < dt.Rows.Count - 1; i++)
                    {

                        Query += "@" + dt.Rows[i]["Column_Name"].ToString() + ",";
                        if (i == 70)
                        {
                            break;
                        }
                    }
                    Query += "@" + dt.Rows[dt.Rows.Count - 1]["Column_Name"].ToString() + "";

                    Query += " )";


                    com.CommandText = Query;


                }
                else
                {
                    auto = 1;
                    Query = "";
                    Query += "update  " + Table_Name + " Set ";

                    for (int i = l; i < dt.Rows.Count - 1; i++)
                    {
                        string col = dt.Rows[i]["Column_Name"].ToString();
                        if (col.ToLower().Equals(ColumnPerfix + "createdate"))
                        { }
                        else if (col.ToLower().Equals(ColumnPerfix + "created_by"))
                        { }
                        else
                        {
                            Query += dt.Rows[i]["Column_Name"].ToString() + "=@" + dt.Rows[i]["Column_Name"].ToString() + ", ";
                        }
                        if (i == 70)
                        {
                            break;
                        }
                    }


                    Query += dt.Rows[dt.Rows.Count - 1]["Column_Name"].ToString() + "=@" + dt.Rows[dt.Rows.Count - 1]["Column_Name"].ToString() + " ";

                    Query += "where  " + dt.Rows[0]["Column_Name"].ToString() + "=@" + dt.Rows[0]["Column_Name"].ToString() + " ";


                    com.CommandText = Query;
                    if (l == 1)
                    {
                        com.Parameters.Add("@" + dt.Rows[0]["Column_Name"].ToString(), SqlDbType.VarChar).Value = isnull((string)json[dt.Rows[0]["Column_Name"].ToString()], "0");
                    }
                }


                Query = "";
                for (int i = l; i < dt.Rows.Count; i++)
                {

                    string DF_value = "";
                    string Column_Type = dt.Rows[i]["Data_Type"].ToString().ToUpper();
                    string TB_DF_value = dt.Rows[i]["Column_Default"].ToString().ToUpper();
                    TB_DF_value = TB_DF_value.Replace("'", "").Replace("(", "").Replace(")", "");
                    if (Column_Type.Equals("VARCHAR") || Column_Type.Equals("NVARCHAR") || Column_Type.Equals("CHAR") || Column_Type.Equals("NCHAR"))
                    {
                        DF_value = "";

                    }

                    else if (Column_Type.Equals("DECIMAL") || Column_Type.Equals("FLOAT") || Column_Type.Equals("NUMERIC"))
                    {
                        DF_value = "0";

                    }
                    else
                        DF_value = "";

                    if (TB_DF_value != "")
                        DF_value = TB_DF_value;


                    string Column = dt.Rows[i]["Column_Name"].ToString();
                    string TempQ = "";
                    if (Column.ToLower().Equals(ColumnPerfix + "id"))
                    {
                        com.Parameters.Add("@" + Column, SqlDbType.VarChar).Value = ID;
                    }
                    else if (Column.ToLower().Equals(ColumnPerfix + "createdate") && auto == 0)
                    {
                        com.Parameters.Add("@" + Column, SqlDbType.VarChar).Value = GITCONTROL.GitClass.getdate();
                    }
                    else if (Column.ToLower().Equals(ColumnPerfix + "status"))
                    {
                        com.Parameters.Add("@" + Column, SqlDbType.VarChar).Value = "A";
                    }

                    else if (Column.ToLower().Equals(ColumnPerfix + "created_by"))
                    {
                        com.Parameters.Add("@" + Column, SqlDbType.VarChar).Value = User;
                    }
                    else if (Column.ToLower().Equals(ColumnPerfix + "branchid"))
                    {
                        com.Parameters.Add("@" + Column, SqlDbType.VarChar).Value = Company.Replace("_", "");
                    }
                    else if (Column.ToLower().Equals(ColumnPerfix + "delby") && auto == 1)
                    {
                        com.Parameters.Add("@" + Column, SqlDbType.VarChar).Value = User;
                    }
                    else if (Column.ToLower().Equals(ColumnPerfix + "deldate") && auto == 1)
                    {
                        com.Parameters.Add("@" + Column, SqlDbType.VarChar).Value = GITCONTROL.GitClass.getdate();
                    }
                    else
                    {
                        if (Column_Type.Equals("NVARCHAR"))
                        {
                            com.Parameters.Add("@" + Column, SqlDbType.NVarChar).Value = isnull((string)json[Column], DF_value);
                        }
                        else
                        {
                            com.Parameters.Add("@" + Column, SqlDbType.VarChar).Value = isnull((string)json[Column], DF_value);
                        }
                    }


                }
                com.ExecuteNonQuery();
                com.Connection.Close();

                return "True";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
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

        public void print_PDF_Format1(string uniqno)
        {
            try
            {

                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                try
                {
                    ReportData = dbfunction.getTable("pr_fetch_BillPrint '" + cusid.ToString() + "','" + uniqno.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "','" +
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
                    if (cmb_PrintType.Text == "A4-4")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4_4();
                    }
                    if (cmb_PrintType.Text == "A4-5")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4_5();
                    }
                    if (cmb_PrintType.Text == "A4-6")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4_6();
                    }
                    if (cmb_PrintType.Text == "A4-7")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4_7();
                    }
                    if (cmb_PrintType.Text == "A4-8")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4_8();
                    }
                    if (cmb_PrintType.Text == "A4-9")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4_9();
                    }
                    if (cmb_PrintType.Text == "A4-10")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4_10();
                    }
                    if (cmb_PrintType.Text == "A5-1")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A5_1();
                    }
                     if (cmb_PrintType.Text == "A5-2")
                     {
                         oRpt = new Genuine_WS.Sales.GST_BillFormat_A5_2();
                     }
                     if (cmb_PrintType.Text == "A5-3")
                     {
                         oRpt = new Genuine_WS.Sales.EST_BillFormat_A5_3();
                     }
                     if (cmb_PrintType.Text == "A5-4")
                     {
                         oRpt = new Genuine_WS.Sales.GST_BillFormat_A5_4();
                     }
                     if (cmb_PrintType.Text == "DC")
                     {
                         oRpt = new Genuine_WS.Sales.DC_Bill();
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
                if (cmb_PrintType.Text == "A5/2")
                {
                    oRpt = new Genuine_WS.Sales.BillFormat_A5_2();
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
                    string dir = "";
                    //oRpt.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperA4;
                    //oRpt.PrintOptions.ApplyPageMargins(new CrystalDecisions.Shared.PageMargins(10,1,0,0));
                    ExportOptions exportOpts = new ExportOptions();
                    DiskFileDestinationOptions diskOpts = new DiskFileDestinationOptions();

                    oRpt.Database.Tables[0].SetDataSource(ReportData);
                    ExportOptions CrExportOptions = default(ExportOptions);
                    DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
                    PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
                    //CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(System.Configuration.ConfigurationSettings.AppSettings["Filepath"].ToString(), "'" + txt_InvoiceNo.Text + "'.pdf");
                    DataTable drpl = dbfunction.getTable("select replace('" + ReportData.Rows[0]["BillName"].ToString() + "','/','-')");
                    if (accid == 1)
                    {
                        dir = @"" + System.Configuration.ConfigurationSettings.AppSettings["FileSavePath_GST"].ToString() + dateTimePicker1.Value.ToString("yyyy.MM")+@"\";
                        // If directory does not exist, create it
                        if (!Directory.Exists(dir))
                        {
                            Directory.CreateDirectory(dir);
                        }
                        CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(dir, "" + drpl.Rows[0][0].ToString() + ".pdf");
                        bill_loc = dir + "" + drpl.Rows[0][0].ToString() + ".pdf";
                    }
                    else
                    {
                        CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(System.Configuration.ConfigurationSettings.AppSettings["FileSavePath_EST"].ToString(), "" + drpl.Rows[0][0].ToString() + ".pdf");
                        bill_loc = System.Configuration.ConfigurationSettings.AppSettings["FileSavePath_EST"].ToString() + "" + drpl.Rows[0][0].ToString() + ".pdf";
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

        string bill_loc = "";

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
                label64.Text = "Zero";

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
                checkBox1.Checked = false;
                //label9.Text = "BANK";
                inc_date.Value = DateTime.Parse(DateTime.Now.ToString());
                cus_cellno.Text = "";
                txt_InvoiceNo.Text = "";
                txt_UniqNo.Text = "";
                ship_distance.Text = "";
                cus_distance.Text = "";
                fetch_oldrecord();
                fetch_record();
                fetch_combo();
                //cmb_Branch.Focus();
                txt_Freight.Text = "0.00";
                txt_ODiscper.Text = "0.00";
                txt_oDisc.Text = "0.00";
                sal_labour.Text = "0.00";
                sal_rent.Text = "0.00";
                txt_Bundle.Text = "";
                //cmb_Payment.Text = "";
                cmb_Transport.Text = "";
                txt_Balance.Text = "";
                txt_Paid.Text = "";
                cusid = 0;
                consigneeid = 0;
                fetch_Balance();
                //cmb_Payment.Text = "CREDIT";
                check_GST.Checked = false;
                txt_Card.Text = "0.00";
                txt_Cash.Text = "0.00";
                ship_cellno.Text = "";
                txt_TDisc.Text = "0.00";
                txt_OB.Text = "0.00";
                txt_BillOb.Text = "0.00";
                txt_oBalance.Text = "0.00";
                cus_name.Text = "";
                cus_pincode.Text = "";
                cus_scode.Text = "";
                cus_state.Text = "";
                cus_gstin.Text = "";
                cus_city.Text = "";
                cus_cellno.Text = "";
                cus_addr2.Text = "";
                cus_addr.Text = "";
                ship_name.Text = "";
                ship_gstno.Text = "";
                ship_city.Text = "";
                ship_cellno.Text = "";
                ship_addr2.Text = "";
                ship_addr.Text = "";
                ship_scode.Text = "";
                ship_state.Text = "";
                ship_pincode.Text = "";
                button26.Text = "Add";
                button25.Text = "Add";
                //lbl_cus.Text = "--";
                txt_Product.Focus();
                load_product();
                cus_cellno.Focus();
                checkBox4.Checked = true;
                button2.Text = "Add";
                button25.Text = "Add";
                button26.Text = "Add";
                cus_name.Text = "Cash Sales";
                //cmb_Payment.Text = "CASH";
                fetch_Paytype();
                fetch_margintype();
                if (dbfunction.branchbill_updation == "Yes")
                {
                    dbfunction.getTable("update Branch_Master set Branch_salbill='" + cmb_PrintType.Text + "' where Branch_id='" + cmb_Branch.SelectedValue.ToString() + "'");
                }
                else
                {
                    fetch_default();
                }
            }
            catch { }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (cus_email.Text != "")
                {
                    if (dbfunction.dt_mail == null)
                    {
                        dbfunction.load_mail();
                    }
                    billstatus = "M";
                    print_PDF_Format1(txt_UniqNo.Text);
                    dbfunction.send_MailG(dbfunction.dt_mail.Rows[0]["SMTP_Host"].ToString(), dbfunction.dt_mail.Rows[0]["SMTP_port"].ToString(),
                        dbfunction.dt_mail.Rows[0]["Email_From"].ToString(), dbfunction.dt_mail.Rows[0]["SMTP_password"].ToString(), cus_email.Text,
                        cmb_Branch.Text + " Sales Bill", txt_InvoiceNo.Text + "(" + inc_date.Value.ToString("dd.MM.yyyy") + ")", bill_loc, dbfunction.userid);
                    
                }
            }
            catch { }
        }

        public bool load;
        private void button4_Click(object sender, EventArgs e)
        {
            fetch_report();
        }

        DataTable drep = new DataTable();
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

                if (load)
                {
                    drep = dbfunction.getTable("Pr_fetch_sales_billwise '" + Fdate.Value.ToString("yyyyMMdd") + "','" + Tdate.Value.ToString("yyyyMMdd") + "','" + cmb_branch_rpt.Text + "','','','" + bill_type.SelectedValue.ToString() + "'");
                    dbfunction.Query_Label = "Pr_fetch_sales_billwise";
                    dataGridView2.DataSource = drep;
                    dataGridView2.Columns[0].Frozen = true;
                    dataGridView2.Columns[1].Frozen = true;
                    dataGridView2.Columns[5].Frozen = true;
                    dataGridView2.Columns[6].Frozen = true;
                    dataGridView2.Columns[4].Frozen = true;

                    dataGridView2.Columns["UniqID"].Visible = false;
                    dataGridView2.Columns["odt"].Visible = false;
                    dataGridView2.Columns["Freight"].Visible = false;
                    dataGridView2.Columns["ODisc"].Visible = false;
                    dataGridView2.Columns["CessAmount"].Visible = false;
                    //dataGridView2.Columns["Qty"].Visible = false;
                    dataGridView2.Columns["Dis"].Visible = false;
                    dataGridView2.Columns["PurRate"].Visible = false;
                    dataGridView2.Columns["Status"].Visible = false;

                    dataGridView2.Columns["Total"].Visible = false;
                    dataGridView2.Columns["Customer"].Width = 200;
                    dataGridView2.Columns["BillNo"].Width = 150;
                    dataGridView2.Columns["Date"].Width = 100;
                    //dataGridView2.Columns[0].Width = 50;
                    //dataGridView2.Columns[1].Width = 50;
                    //dataGridView2.Columns[2].Width = 50;
                    //calc_report();
                    filter();
                }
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
                
                for (int i = 0; i < dataGridView2.Rows.Count-1; i++)
                {
                    if (dataGridView2.Rows[i].Cells["Billstatus"].Value.ToString() == "Deleted Bill")
                    {
                        //dgv.RowsDefaultCellStyle.BackColor = Color.Maroon;
                        dataGridView2.Rows[i].DefaultCellStyle.ForeColor = Color.DarkGray;
                        //dgv.DefaultCellStyle.SelectionBackColor = System.Drawing.ColorTranslator.FromHtml(dt_color.Rows[0]["grid_sbackcolor"].ToString()); //Color.Wheat;//Color.FromArgb(183, 219, 255);// Color.FromArgb(251, 228, 141);
                        //dgv.DefaultCellStyle.SelectionForeColor = System.Drawing.ColorTranslator.FromHtml(dt_color.Rows[0]["grid_sforecolor"].ToString()); //Color.Black; //
                    }
                    else
                    {
                        tot_Pur += decimal.Parse(dataGridView2.Rows[i].Cells["PurRate"].Value.ToString());
                        tot += decimal.Parse(dataGridView2.Rows[i].Cells["Net"].Value.ToString());
                        tot_qty += decimal.Parse(dataGridView2.Rows[i].Cells["Qty"].Value.ToString());
                        tot_Disc += decimal.Parse(dataGridView2.Rows[i].Cells["Dis"].Value.ToString());
                        tot_Taxable += decimal.Parse(dataGridView2.Rows[i].Cells["Amount"].Value.ToString());
                        tot_GST += decimal.Parse(dataGridView2.Rows[i].Cells["GST"].Value.ToString());
                    }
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

        public bool validate_ewaybill()
        {
            if (eway_status != "")
            {
                DialogResult result = MessageBox.Show("E-Invoice or E-Way Bill Generated, Do you want to Edit Bill Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (result == DialogResult.No)
                {
                    return false;
                }
            }
            return true;
        }

        string eway_status = "";
        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    if (dataGridView2.Rows[e.RowIndex].Cells["Billstatus"].Value.ToString() == "Deleted Bill")
                    {
                        MessageBox.Show("Sorry the Bill Already Deleted", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }

                    if (prev_editstatus!="Edit")
                    {
                        if ((DateTime.Now.ToString("yyyyMMdd")) != DateTime.Parse(dataGridView2.Rows[e.RowIndex].Cells["Date"].Value.ToString()).ToString("yyyyMMdd"))
                        {
                            MessageBox.Show("Sorry you dont Have Permission to Edit Previous Bills", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            return;
                        }
                    }
                    eway_status = dataGridView2.Rows[e.RowIndex].Cells["BillStatus"].Value.ToString();
                    if (validate_ewaybill())
                    {
                        txt_UniqNo.Text = dataGridView2.Rows[e.RowIndex].Cells["UniqID"].Value.ToString();
                        //txt_InvoiceNo.Text = dataGridView2.Rows[e.RowIndex].Cells["BillNo"].Value.ToString();
                        //inc_date.Value = DateTime.Parse(dataGridView2.Rows[e.RowIndex].Cells["Date"].Value.ToString());
                        //cusid = int.Parse(dataGridView2.Rows[e.RowIndex].Cells["Supid"].Value.ToString());
                        cmb_Branch.Text = cmb_branch_rpt.Text;

                        fetch_oldrecord();
                        fetch_record();
                        tabControl1.SelectedIndex = 1;
                        paid();
                        txt_Product.Focus();
                    }
                }
                if (e.ColumnIndex == 1)
                {
                    if (dataGridView2.Rows[e.RowIndex].Cells["Billstatus"].Value.ToString() == "Deleted Bill")
                    {
                        MessageBox.Show("Sorry the Bill Already Deleted", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }

                    if (prev_Delstatus != "Delete")
                    {
                        if ((DateTime.Now.ToString("yyyyMMdd")) != DateTime.Parse(dataGridView2.Rows[e.RowIndex].Cells["Date"].Value.ToString()).ToString("yyyyMMdd"))
                        {
                            MessageBox.Show("Sorry you dont Have Permission to Edit Previous Bills", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            return;
                        }
                    } 
                    
                    eway_status = dataGridView2.Rows[e.RowIndex].Cells["BillStatus"].Value.ToString();
                    if (validate_ewaybill())
                    {
                        DialogResult result = MessageBox.Show("Do You Want to Delete Sales bill Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                        if (result == DialogResult.Yes)
                        {
                            dbfunction.getTable("pr_delete_sales_bill '" + dataGridView2.Rows[e.RowIndex].Cells["UniqID"].Value.ToString() + "','" + dbfunction.userid + "'");
                            fetch_report();
                        }
                    }
                }
                if (e.ColumnIndex == 2)
                {
                    //txt_UniqNo.Text = dataGridView2.Rows[e.RowIndex].Cells["UniqID"].Value.ToString();
                    ////txt_InvoiceNo.Text = dataGridView2.Rows[e.RowIndex].Cells["BillNo"].Value.ToString();
                    ////inc_date.Value = DateTime.Parse(dataGridView2.Rows[e.RowIndex].Cells["Date"].Value.ToString());
                    ////cusid = int.Parse(dataGridView2.Rows[e.RowIndex].Cells["Supid"].Value.ToString());
                    //cmb_Branch.Text = cmb_branch_rpt.Text;
                    //print_PDF_Format1();
                    //new_bill();
                    billstatus = "V";
                    print_PDF_Format1(dataGridView2.Rows[e.RowIndex].Cells["UniqID"].Value.ToString());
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

                //DataTable dt = dbfunction.getTable("pr_update_sales '" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "','" + dataGridView1.Rows[e.RowIndex].Cells["Qty"].Value.ToString() + "','" + dataGridView1.Rows[e.RowIndex].Cells["Rate"].Value.ToString() + "','" + dataGridView1.Rows[e.RowIndex].Cells["Disc%"].Value.ToString() + "'");
                //dbfunction.Query_Label = "pr_update_sales";
                string sal_barcode = dataGridView1.Rows[e.RowIndex].Cells["Barcode"].Value.ToString();
                string query = "update Sales set sal_status='U',Sal_rate='" + dataGridView1.Rows[e.RowIndex].Cells["Rate"].Value.ToString() + "',";
                if (sal_barcode.ToString() == "")
                {
                    query += "Sal_qty='" + dataGridView1.Rows[e.RowIndex].Cells["Qty"].Value.ToString() + "',";
                }
                query += "sal_discper='" + dataGridView1.Rows[e.RowIndex].Cells["Disc%"].Value.ToString() + "' where Sal_recid='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "' ";
                if (sal_barcode.ToString() == "")
                {
                    query += "delete from stock_table where STK_TStatus='S' and stk_tid='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "' and stk_uniqid='" + txt_UniqNo.Text + "'";
                    dbfunction.getTable(query);
                    Common.stock_table.ins_dc(int.Parse(cmb_Branch.SelectedValue.ToString()), int.Parse(dataGridView1.Rows[e.RowIndex].Cells["Sal_prodid"].Value.ToString()),
                        decimal.Parse(dataGridView1.Rows[e.RowIndex].Cells["Qty"].Value.ToString()), inc_date.Value.ToString("yyyyMMdd"), txt_UniqNo.Text, decimal.Parse(dataGridView1.Rows[e.RowIndex].Cells["Rate"].Value.ToString()),
                        "S", dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString(), 0, int.Parse(dataGridView1.Rows[e.RowIndex].Cells["Sal_GoDown"].Value.ToString()), 0,
                        decimal.Parse(dataGridView1.Rows[e.RowIndex].Cells["sal_pcqty"].Value.ToString()), txt_InvoiceNo.Text, dataGridView1.Rows[e.RowIndex].Cells["Size"].Value.ToString(),
                        dataGridView1.Rows[e.RowIndex].Cells["Barcode"].Value.ToString(), 0, "");

                }
                else
                {
                    dbfunction.getTable(query);
                }

                fetch_record();
                load_product();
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
            filter();
        }
        public void filter()
        {
            if (txt_Search.Text == "")
            {
                (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = "";
            }
            else
            {
                (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = "Customer Like '" + txt_Search.Text + "%' or BillNo  Like '" + txt_Search.Text + "%'";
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
                if (stock_validate == "STOCK")
                {
                    if (sal_pcqty == 1)
                    {
                        if (decimal.Parse(txt_Qty.Text) > stock)
                        {
                            MessageBox.Show("Enter Minimum Qty then Stock Qty", "Stock Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txt_Qty.Text = "";
                        }
                    }
                    else
                    {
                        if (decimal.Parse(txt_Qty.Text) > (sal_pcqty*stock)+pc_stock)
                        {
                            MessageBox.Show("Enter Minimum Qty then Stock Qty", "Stock Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txt_Qty.Text = "";
                        }
                    }
                }
            }
            catch { }
        }

        private void cmb_type_SelectedIndexChanged(object sender, EventArgs e)
        {
            load_product();
        }

        public static bool search_cus;
        private void cmb_name_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (search_cus == true)
                {
                    fetch_customer("payStatus='S' or paystatus='B'");
                    cus_search(cus_cellno.Text);
                }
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
                    //panel_NCustomer.Visible = false;
                }
                else if (search.ToString() == " ")
                {
                    DGV_Customer.Visible = true;
                    DGV_Customer.BringToFront();
                    (DGV_Customer.DataSource as DataTable).DefaultView.RowFilter = "";
                    //panel_NCustomer.Visible = false;
                }
                else
                {
                    DGV_Customer.Visible = true;
                    DGV_Customer.BringToFront();
                    (DGV_Customer.DataSource as DataTable).DefaultView.RowFilter = "Party like '%" + search.ToString() + "%' or ContactNo like '" + search.ToString() + "%'";
                    
                    if (DGV_Customer.Rows.Count == 0)
                    {
                        //panel_NCustomer.Visible = true;
                        //panel_NCustomer.BringToFront();
                        DGV_Customer.Visible = false;
                    }
                    else
                    {
                        //panel_NCustomer.Visible = false;
                        DGV_Customer.Visible = true;
                    }
                }
            }
            catch {
                DGV_Customer.Visible = false;
            }
        }


        public void fetch_customer(string Status)
        {
            try
            {
                DataTable dt = new DataTable();
                try
                {
                    //if (Status == "D")
                    //{
                    //    dt = dbfunction.dt_party;
                    //}
                    //else
                    //{
                        dt = dbfunction.dt_party.Select(Status).CopyToDataTable(); //dbfunction.getTable("pr_fetch_partyname_sales_combo '" + Status.ToString() + "','" + dbfunction.cusBranch + "','" + cmb_Route.Text + "'");
                    //}
                }
                catch { }
                    DGV_Customer.DataSource = dt;
                //dbfunction.DGVStyle(DGV_Customer, "2");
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
                DGV_Customer.Columns["S.Code"].Visible = false;
                DGV_Customer.Columns["GSTIN"].Visible = false;
                DGV_Customer.Columns["RouteName"].Visible = false;
                DGV_Customer.Columns["Pincode"].Visible = false;
                //DGV_Customer.Columns["Party"].Width = 300;
                
            }
            catch { }
        }

        public void Get_Cust()
        {
            try
            {
                DataTable dt = dbfunction.dt_fetchparty.Select("Cus_ID='" + cusid.ToString() + "'").CopyToDataTable();//dbfunction.getTable("select * from customer_master where cus_id='" + cusid.ToString() + "'");
                if (dt.Rows.Count > 0)
                {
                    search_cus = false;
                    try
                    {
                        cmb_type.SelectedValue = dt.Rows[0]["cus_type"].ToString();
                    }
                    catch { }
                    cus_name.Text = dt.Rows[0]["cus_name"].ToString();
                    cus_addr.Text = dt.Rows[0]["cus_address"].ToString();
                    cus_addr2.Text = dt.Rows[0]["cus_addr2"].ToString();
                    cus_city.Text = dt.Rows[0]["cus_city"].ToString();
                    cus_pincode.Text = dt.Rows[0]["cus_pincode"].ToString();
                    cus_state.Text = dt.Rows[0]["cus_state"].ToString();
                    cus_scode.Text = dt.Rows[0]["cus_scode"].ToString();
                    cus_gstin.Text = dt.Rows[0]["cus_gstin"].ToString();
                    cus_distance.Text = dt.Rows[0]["cus_distance"].ToString();
                    cus_email.Text = dt.Rows[0]["cus_email"].ToString();
                    cus_cellno.Text = dt.Rows[0]["cus_contactno"].ToString();
                    cusstatus = dt.Rows[0]["Cus_Pstatus"].ToString();
                    if (cus_gstin.Text.Trim().ToLower().Equals("urp"))
                    {
                        sal_suptyp.Text = "Business To Consumer";
                        sal_suptyp.Enabled = true;
                    }
                    else
                    {
                        sal_suptyp.Text = "Business to Business";
                        sal_suptyp.Enabled = false;
                    }
                    button25.Text = "Update";
                    if (consigneeid == 0 || checkBox1.Checked == true)
                    {
                        checkBox1.Checked = false;
                        checkBox1.Checked = true;
                    }
                    DGV_Customer.Visible = false;
                    cmb_Branch.Focus();
                }
                fetch_ob();
                //fetch_ledger();
                fetch_Balance();
            }
            catch { }
        }

        public void fetch_Balance()
        {
            try
            {
                 try
            {
                DataTable drep = dbfunction.getTable("pr_fetch_billwise_balance '" + cusid.ToString() + "','" + DateTime.Now.ToString("yyyyMMdd") + "','" + cusstatus.ToString() + "','P','" + cmb_Branch.SelectedValue.ToString() + "'");
                dataGridView6.DataSource = drep;
                try
                {
                    dataGridView6.Columns["AccID"].Visible = false;
                    dataGridView6.Columns["Party"].Visible = false;
                    dataGridView6.Columns["City"].Visible = false;
                    dataGridView6.Columns["CellNo"].Visible = false;
                    dataGridView6.Columns["InvoiceNo"].Width = 150;
                }
                catch { }
            }
            catch { }
                //decimal tot_bal = 0m;
                //DataTable dt = dbfunction.getTable("pr_fetch_balance_ledger '" + cusid.ToString() + "','S','A','P'");
                //    dbfunction.Query_Label = "pr_fetch_balance_ledger";
                ////try
                ////{
                ////    SqlConnection con = new SqlConnection(connectionstring);
                ////    SqlCommand cmd = new SqlCommand("pr_fetch_balance_ledger '" + cusid.ToString() + "','S','A','P'", con);
                ////    dbfunction.Query_Label = "pr_fetch_balance_ledger";
                ////    cmd.Connection.Open();
                ////    SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                ////    sqlDA.Fill(dt);
                ////    cmd.Connection.Close();
                ////}
                ////catch
                ////{
                ////    //SqlConnection con = new SqlConnection(connectionstring);
                ////    //SqlCommand cmd = new SqlCommand("pr_fetch_balance_ledger '" + cusid.ToString() + "','S','S','P'", con);
                ////    //dbfunction.Query_Label = "pr_fetch_balance_ledger";
                ////    //cmd.Connection.Open();
                ////    //SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                ////    //sqlDA.Fill(dt);
                ////    //cmd.Connection.Close();
                ////}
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
                    fetch_arrow("Up");
                    if (cus_cellno.Text != "")
                    {
                        if ((DGV_Customer.Rows.Count) > 0)
                        {
                            cusid = int.Parse(DGV_Customer.SelectedRows[0].Cells["ID"].Value.ToString());
                            Get_Cust();
                            cmb_Payment.Text = "CREDIT";
                        }
                        else
                        {
                            {
                                //DialogResult result = MessageBox.Show("Do You want to Add new Customer Press Yes", "Validation", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
                                //if (result == DialogResult.Yes)
                                //{
                                //    cusid = 0;
                                //    add_new();
                                //    //button25.Text = "ADD";
                                //    //fetch_arrow("Down");
                                //}
                                //else
                                //{
                                //    cusid = -1;
                                //    //txt_Product.Focus();
                                //}
                                cus_name.Focus();
                                cmb_Payment.Text = "CASH";
                            }
                        }
                        DGV_Customer.Visible = false;
                    }
                    else
                    {
                        cus_name.Text = "Cash Sales";
                        cusid = 0;
                        cmb_Payment.Text = "CASH";
                        txt_Product.Focus();
                    }
                }
                catch (Exception xe)
                {
                    //Get_Cust();
                }
            }
            if (e.KeyCode == Keys.Down)
            {
                key_down();
            }
            if (e.KeyCode == Keys.Up)
            {
                key_up();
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
                if (Sales_ReBill.Checked == false)
                {
                    txt_InvoiceNo.ReadOnly = true;
                    inc_date.Enabled = false;
                    //cmb_name.Enabled = false;
                    dateTimePicker1.Enabled = false;
                    txt_InvoiceNo.Enabled = false;
                    ship_cellno.Enabled = false;
                }
                else
                {
                    txt_InvoiceNo.ReadOnly = false;
                    inc_date.Enabled = true;
                    cus_cellno.Enabled = true;
                    dateTimePicker1.Enabled = true;
                    txt_InvoiceNo.Enabled = true;
                    ship_cellno.Enabled = true;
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
            //load_product();
            //fetch_product();
            //txt_Product.DeselectAll();
            //txt_Product.SelectionLength = 0;
            fetch_arrow("Up");
            prod_id = 0;
            //txt_Product.Select(txt_Product.MaxLength, 0);
        }


        private void cmb_Branch_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (branchid > 0)
                {
                    fetch_bank();
                }
                if (checkBox4.Checked == true)
                {
                    checkBox4.Checked = false;
                    checkBox4.Checked = true;
                }
            }
            catch { }
        }

        private void check_GST_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                string update_status = "";
                if (check_GST.Checked == true)
                {
                    update_status = "W";
                }
                if (check_GST.Checked == false)
                {
                    update_status = "G";
                }

                string tax_status = "";
                if (radio_Incl.Checked == true)
                {
                    tax_status = "I";
                }
                else
                {
                    tax_status = "E";
                }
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
                //SqlCommand cmd = new SqlCommand("pr_update_gst_per '" + txt_InvoiceNo.Text + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + update_status.ToString() + "','"+accid.ToString()+"'", con);
                //dbfunction.Query_Label = "pr_update_gst_per";
                //cmd.Connection.Open();
                //SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                //sqlDA.Fill(dt);
                //cmd.Connection.Close();
                dbfunction.getTable("pr_update_gst_per '" + txt_InvoiceNo.Text + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + update_status.ToString() + "','" + accid.ToString() + "','" + tax_status + "'");
                dbfunction.Query_Label = "pr_update_gst_per";
                fetch_record();
            }
            catch { }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
            fetch_report();
            //this.Close();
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
                //string status = "";
                //if (radioButton1.Checked == true)
                //{
                //    status = "A";
                //}
                //if (radioButton2.Checked == true)
                //{
                //    status = "D";
                //}
                //DataTable dt = dbfunction.getTable("pr_fetch_partyname 'S','" + dbfunction.Branch + "'");
                //dbfunction.Query_Label = "pr_fetch_partyname";
                //dataGridView3.DataSource = dt;
                //dataGridView3.Columns[0].Width = 80;
                //dataGridView3.Columns[1].Width = 80;
                //dataGridView3.Columns[2].Width = 80;
                //dataGridView3.Columns["ID"].Visible = false;
                //dataGridView3.Columns[0].Visible = false;
                //dataGridView3.Columns[1].Visible = false;
                
                ////if (radioButton1.Checked == true)
                ////{
                ////    dataGridView3.Columns[0].Visible = true;
                ////    dataGridView3.Columns[1].Visible = true;
                ////    dataGridView3.Columns[2].Visible = false;
                ////}
                //if (radioButton2.Checked == true)
                //{
                //    dataGridView3.Columns[2].Visible = true;
                //}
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
                                MessageBox.Show(cus_cellno.Text + " Details Saved Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show(cus_cellno.Text + " Details Updated Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            fetch_cuslist();

                            id = 0;
                          DataTable dt = dbfunction.getTable("select isnull(max(cus_id),0) from customer_master");
                            cusid = int.Parse(dt.Rows[0][0].ToString());
                            cmb_type.Text = cmb_NType.Text;
                            txt_ODiscper.Text = txt_NDisc.Text;
                            cus_cellno.Text = cmb_NCustomer.Text;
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

        string cusstatus = "";
        public void fetch_ob()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_party_ob '" + cusid.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "','"++"'");
                string query = "select isnull(sum(CB_AmountIN-CB_AmountOUT-CB_Disc),0) from Balance where CB_Cusid=@ID and CB_RcdStatus='B'";
                if (txt_UniqNo.Text != "")
                {
                    query = " and CB_UniqueNo!='" + txt_UniqNo.Text + "'";
                }
                DataTable dt = dbfunction.getTable(query);
                txt_OB.Text = dt.Rows[0][0].ToString();
                calc_bal();
            }
            catch { }
        }

        public void fetch_ledger()
        {
            try
            {
                DataTable drep = dbfunction.getTable("pr_fetch_billwise_balance '" + cusid.ToString() + "','" + DateTime.Now.ToString("yyyyMMdd") + "','" + cusstatus.ToString() + "','P','" + cmb_Branch.SelectedValue.ToString() + "'");
                dataGridView6.DataSource = drep;
                try
                {
                    dataGridView6.Columns["AccID"].Visible = false;
                    dataGridView6.Columns["Party"].Visible = false;
                    dataGridView6.Columns["City"].Visible = false;
                    dataGridView6.Columns["CellNo"].Visible = false;
                    dataGridView6.Columns["InvoiceNo"].Width = 150;
                }
                catch { }
            }
            catch { }
            try
            {

                DataTable dt = dbfunction.getTable("pr_fetch_party_wise_ledger '" + DateTime.Now.ToString("yyyyMMdd") + "','" + DateTime.Now.ToString("yyyyMMdd")
                    + "','" + cusid.ToString() + "','','" + branchid.ToString() + "'");
                dataGridView7.DataSource = dt;
                dataGridView7.Columns["od"].Visible = false;
                dataGridView7.Columns["cus"].Visible = false;
            }
            catch { }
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
                
                decimal paid = 0m;
                try
                {
                    paid = decimal.Parse(txt_Paid.Text);
                }
                catch { }
                if (vinLabel3.Visible == false)
                {
                    txt_oBalance.Text = (paid - bill).ToString("0.00");
                }
                else
                {
                    
                    decimal ob = 0m;
                    try
                    {
                        ob = decimal.Parse(txt_OB.Text);
                    }
                    catch { }
                    txt_BillOb.Text = (bill + ob).ToString("0.00");
                    txt_oBalance.Text = (decimal.Parse(txt_BillOb.Text) - paid).ToString();
                }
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
            //fetch_cuslist();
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
                if (txt_UniqNo.Text == "")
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
                if (txt_UniqNo.Text == "")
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
                //dt = dbfunction.getTable("pr_fetchbills '" + txt_InvoiceNo.Text + "','" + bstatus.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + cmb_Branch.SelectedValue.ToString() + "','" + accid.ToString() + "'");
                //dt = dbfunction.getTable("select * from sales where sal_billno='" + dt.Rows[0][0].ToString() + "'");
                string obill = "";
                try
                {
                    obill = txt_UniqNo.Text.Substring(8, (txt_UniqNo.Text.Length - 8));
                }
                catch { }
                dt = dbfunction.getTable("pr_fetch_uniquebills '" + cmb_Branch.SelectedValue.ToString() + "','" + cmb_BillType.SelectedValue.ToString() + "','" +
                    bstatus.ToString() + "','" + obill.ToString() + "'");
                if (dt.Rows.Count > 0)
                {
                    txt_UniqNo.Text = dt.Rows[0][0].ToString();
                    fetch_oldrecord();
                    fetch_record();
                    txt_Product.Focus();
                    paid();
                }
                if(txt_UniqNo.Text=="")
                {
                    new_bill();
                }
            }
            catch { }
        }

        string billstatus = "";
        private void button13_Click(object sender, EventArgs e)
        {
            submit();
        }
        public void submit()
        {
            //try
            //{
            //    //DialogResult result = MessageBox.Show("Do You Want to Submit Bill, Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            //    //if (result == DialogResult.Yes)
            //    {
            //        dbfunction.getTable("delete from stock_table where stk_tstatus='S' and stk_uniqid='" + txt_UniqNo.Text + "' and stk_invno='" + txt_InvoiceNo.Text + "' ");
            //        for (int i = 0; i < dataGridView1.Rows.Count; i++)
            //        {
            //            //dbfunction.getTable("pr_update_sales_stock_table '" + dataGridView1.Rows[i].Cells["ID"].Value.ToString() + "','S','" + i.ToString() + "'");
            //            Common.stock_table.ins_dc(int.Parse(cmb_Branch.SelectedValue.ToString()), int.Parse(dataGridView1.Rows[i].Cells["sal_prodid"].Value.ToString()),
            //                    decimal.Parse(dataGridView1.Rows[i].Cells["Qty"].Value.ToString()), inc_date.Value.ToString("yyyyMMdd"), txt_UniqNo.Text, 0, "S",
            //                    dataGridView1.Rows[i].Cells["ID"].Value.ToString(), 0, int.Parse(dataGridView1.Rows[i].Cells["Sal_GoDown"].Value.ToString()), 0,
            //                    int.Parse(dataGridView1.Rows[i].Cells["Sal_PCQty"].Value.ToString()), txt_InvoiceNo.Text);
            //        }
            //        //MessageBox.Show("Bill Saved Successfully", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    }
            //}
            //catch { }
            ////SAVE();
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
            try
            {
                DataTable dt = new DataTable();
                if (comboBox1.Text == "GST BILL")
                {
                    dt=dbfunction.getTable("pr_fetchbillno  '" + cmb_branch_rpt.SelectedValue.ToString() + "','" + accid.ToString() + "','" + dateTimePicker2.Value.ToString("yyyyMMdd") + "'");
                }
                if (comboBox1.Text == "QUOTATION")
                {
                    dt = dbfunction.getTable("pr_fetchbillno_QT  '" + cmb_branch_rpt.SelectedValue.ToString() + "','" + accid.ToString() + "','" + dateTimePicker2.Value.ToString("yyyyMMdd") + "'");
                }
                lbl_GSTBIll.Text = dt.Rows[0][0].ToString();
            }
            catch { }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < dataGridView2.Rows.Count; i++)
                {
                    try
                    {
                        if (int.Parse(dataGridView2.Rows[i].Cells["Selec"].Value.ToString()) == 1)
                        {
                            DataTable dt = dbfunction.getTable("pr_fetchbillno  '" + cmb_Branch.SelectedValue.ToString() + "','1','" + inc_date.Value.ToString("yyyyMMdd") + "'");
                            dbfunction.getTable("pr_update_bill '" + dataGridView2.Rows[i].Cells["BillNo"].Value.ToString() + "','" + dt.Rows[0][0].ToString() + "'");
                        }
                    }
                    catch { }
                } //dbfunction.getTable("pr_update_bill '" + lbl_Bill.Text + "','" + lbl_GSTBIll.Text + "','" + comboBox1.Text + "','" + accid.ToString() + "'");
                //fetch_report();
                MessageBox.Show("Bill Copied Successfully", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                fetch_report();
            }
            catch { }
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


        public static bool search_shp;
        private void textBox1_TextChanged_2(object sender, EventArgs e)
        {
            try
            {
                if (search_shp == true)
                {
                    fetch_customer("payStatus='C' and Shipto='" + cusid.ToString() + "'");
                    cus_search(ship_cellno.Text);
                }
            }
            catch { }
        }

        public void fetch_consignee()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from customer_master where cus_id='" + consigneeid.ToString() + "'");
                if (dt.Rows.Count > 0)
                {
                    search_shp = false;
                    ship_name.Text = dt.Rows[0]["cus_name"].ToString();
                    ship_addr.Text = dt.Rows[0]["cus_address"].ToString();
                    ship_addr2.Text = dt.Rows[0]["cus_addr2"].ToString();
                    ship_city.Text = dt.Rows[0]["cus_city"].ToString();
                    ship_pincode.Text = dt.Rows[0]["cus_pincode"].ToString();
                    ship_state.Text = dt.Rows[0]["cus_state"].ToString();
                    ship_scode.Text = dt.Rows[0]["cus_scode"].ToString();
                    ship_gstno.Text = dt.Rows[0]["cus_gstin"].ToString();
                    ship_distance.Text = dt.Rows[0]["cus_distance"].ToString();
                    ship_cellno.Text = dt.Rows[0]["cus_contactno"].ToString();
                    button26.Text = "Update";
                }
            }
            catch { }
        }
        public void fetch_despatch()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from customer_master where cus_id='" + dispatchid.ToString() + "'");
                if (dt.Rows.Count > 0)
                {
                    dis_name.Text = dt.Rows[0]["cus_name"].ToString();
                    dis_addr.Text = dt.Rows[0]["cus_address"].ToString();
                    dis_addr2.Text = dt.Rows[0]["cus_addr2"].ToString();
                    dis_city.Text = dt.Rows[0]["cus_city"].ToString();
                    dis_pincode.Text = dt.Rows[0]["cus_pincode"].ToString();
                    dis_state.Text = dt.Rows[0]["cus_state"].ToString();
                    dis_scode.Text = dt.Rows[0]["cus_scode"].ToString();
                    dis_gstno.Text = dt.Rows[0]["cus_gstin"].ToString();
                    //dis_distance.Text = dt.Rows[0]["cus_distance"].ToString();
                    dis_cellno.Text = dt.Rows[0]["cus_contactno"].ToString();
                    button2.Text = "Update";
                }
            }
            catch { }
        }

        private void txt_Consignee_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    fetch_arrow("Up"); 
                    if (ship_cellno.Text != "")
                    {
                        if (checkBox1.Checked == false)
                        {
                            if ((DGV_Customer.Rows.Count) > 0)
                            {
                                //consigneeid
                                consigneeid = int.Parse(DGV_Customer.SelectedRows[0].Cells["ID"].Value.ToString());
                                fetch_consignee();  //ship_cellno.Text = DGV_Customer.SelectedRows[0].Cells["Party"].Value.ToString();

                                txt_Product.Focus();
                            }
                            else
                            {
                                //{
                                //    DialogResult result = MessageBox.Show("Do You want to Add new Consignee Details Press Yes", "Validation", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
                                //    if (result == DialogResult.Yes)
                                //    {
                                //        consigneeid = 0;
                                //        ship_name.Focus();
                                //        ship_name.Text = cus_name.Text;
                                //        ship_gstno.Text = cus_gstin.Text;
                                //        ship_distance.Text = "";
                                //        ship_city.Text = "";
                                //        ship_addr2.Text = "";
                                //        ship_addr.Text = "";
                                //        ship_pincode.Text = "";
                                //        ship_scode.Text = cus_scode.Text;
                                //        ship_state.Text = cus_state.Text;
                                //        //fetch_arrow("Down");
                                //        button26.Text = "ADD";
                                //    }
                                //    else
                                //    {
                                //        consigneeid = 0;
                                //        txt_Product.Focus();
                                //    }
                                //}
                                txt_Product.Focus();
                            }
                        }
                        else
                        {
                            txt_Product.Focus();
                        }
                        DGV_Customer.Visible = false;
                    }
                    else
                    {
                        txt_Product.Focus();
                    }
                }
                catch (Exception xe)
                {
                }
            }
            if (e.KeyCode == Keys.Down)
            {
                key_down();
            }
            if (e.KeyCode == Keys.Up)
            {
                key_up();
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
                DataTable dt = dbfunction.getTable("pr_fetch_sales_delivery_report  '" + dateTimePicker4.Value.ToString("yyyyMMdd") + "','" + dateTimePicker3.Value.ToString("yyyyMMdd") + "','All','','"+comboBox3.Text+"','" + accid.ToString() + "'");
                dataGridView4.DataSource = dt;
                dataGridView4.Columns["Sal_UniqID"].Visible = false;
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
            try
            {
                if (dbfunction.Whatsapp_doc == "Yes")
                {
                    DialogResult result = MessageBox.Show("Do You Want to Send Whatsapp Document, Press YES \r\n For Short SMS, Press No", "Alcove", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        whatsapp("Bill");
                    } 
                    if (result == DialogResult.No)
                    {
                        whatsapp("SMS");
                    }
                }
            }
            catch { }
        }
        public void whatsapp(string sms)
        {
            try
            {
                if (cus_cellno.Text != "")
                {
                    billstatus = "W";
                    //SAVE();

                    string message = "";
                    if (sms == "SMS")
                    {
                        message = cmb_Branch.Text+" Invoice No: " + txt_InvoiceNo.Text + " %0aDt : " + inc_date.Value.ToString("dd.MM.yyyy") + "  %0aAmount Rs." +
                            txt_NetAmt.Text + "&phone=+91" + cus_cellno.Text;
                    }
                    else
                    {
                        print_PDF_Format1(txt_UniqNo.Text);
                        //WebClient client = new WebClient();
                        //client.Credentials = new NetworkCredential(dbfunction.F_User_ID, dbfunction.F_Password);
                        //string filename = dbfunction.RemoveSpecialCharacters(txt_InvoiceNo.Text) + ".pdf";
                        //client.UploadFile(dbfunction.F_Ftp_URL + filename.ToString(), @"" + bill_loc);//dbfunction.RemoveSpecialCharacters(Bill_No.Text) 
                        //string Link = dbfunction.F_Http_URL + dbfunction.RemoveSpecialCharacters(txt_InvoiceNo.Text) + ".pdf";
                        ////string Contact_No = "6381168345";
                        //message = cmb_Branch.Text + " \n Your invoice no: " + txt_InvoiceNo.Text + " for INR " + txt_NetAmt.Text + " has been created with " + cus_name.Text
                        //     + "(" + cus_cellno.Text + ") See the invoice: \n" + Link + "&phone=+91" + cus_cellno.Text;

                        try
                        {
                            WebClient client = new WebClient();
                            client.Credentials = new NetworkCredential(dbfunction.F_User_ID, dbfunction.F_Password);
                            string filename = dbfunction.RemoveSpecialCharacters(txt_InvoiceNo.Text) + ".pdf";

                            client.UploadFile(dbfunction.F_Ftp_URL + filename, bill_loc);

                            string link = dbfunction.F_Http_URL + filename;
                            message = cmb_Branch.Text + " \n Your invoice no: " + txt_InvoiceNo.Text + " for INR " + txt_NetAmt.Text
                                      + " has been created with " + cus_name.Text + " (" + cus_cellno.Text + ") See the invoice: \n" + link + "&phone=+91" + cus_cellno.Text;
                        }
                        catch (WebException ex)
                        {
                            Console.WriteLine("Upload failed: " + ex.Message);
                            if (ex.Response != null)
                            {
                                using (var responseStream = ex.Response.GetResponseStream())
                                using (var reader = new StreamReader(responseStream))
                                {
                                    string errorDetails = reader.ReadToEnd();
                                    Console.WriteLine("Server Response: " + errorDetails);
                                }
                            }
                        }
                    }
                    System.Diagnostics.Process.Start("https://api.whatsapp.com/send?text=" + message.ToString());
                }
                else
                {
                    MessageBox.Show("Enter Valid Customer CellNo and Continue", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch { }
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
                    CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(System.Configuration.ConfigurationSettings.AppSettings["FileSavePath"].ToString(), "'" + ReportData.Rows[0]["Head"].ToString() + "'.pdf");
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
                    Font fnthdr_small = new Font("Arial", 8, FontStyle.Regular);
                    Font fnthdr_tamil = new Font("Arial Unicode ms", 10, FontStyle.Bold);

                    Font fnthdr_x = new Font("segoe ui", 10, FontStyle.Regular);
                    Font fnthdr_cash = new Font("segoe ui", 8, FontStyle.Bold);
                    Font fnthdr_y = new Font("Bookman Old Style", 11, FontStyle.Bold);
                    Font fnthdr_Z = new Font("CONSTANTIA", 10, FontStyle.Bold);
                    Font fnthdr_V = new Font("Arial", 9, FontStyle.Bold);
                    Font Smallfnt = new Font("segoe ui", 8, FontStyle.Regular);
                    Font Smallfnt1 = new Font("Cambria", 10, FontStyle.Regular);
                    Font Sf = new Font("Arial Unicode ms", 8, FontStyle.Bold);
                    Pen pen = new Pen(Brushes.Black);
                    Font fnt1 = new Font("Cambria", 6);
                    Rectangle rect = new Rectangle(4, 2, 380, 220);
                    Rectangle rect1 = new Rectangle(110, 19, 80, 30);
                    string caption = "";
                    DataTable dt = dbfunction.getTable("pr_fetch_BillPrint '" + cusid.ToString() + "','" + txt_UniqNo.Text + "','" + cmb_Branch.SelectedValue.ToString() + "','" +
                        accid.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + cmb_Copies.Text + "'");

                    g.DrawString("***********************************************************************************", fnt, System.Drawing.Brushes.Black, 10, Yaxix + 25);
                    Yaxix += Yadd - 10;

                    caption = dt.Rows[0]["BranchName"].ToString();//"SARAVANA STORES";
                    g.DrawString(caption, fnthdr_y, System.Drawing.Brushes.Black, 140, Yaxix + Yadd, format1);
                    Yaxix += Yadd - 5;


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
                    g.DrawString("*** " + cmb_BillType.Text + " ***", fnthdr_y, System.Drawing.Brushes.Black, 140, Yaxix + Yadd, format1);
                    Yaxix += Yadd - 0;

                    g.DrawString("B.No: " + txt_InvoiceNo.Text, fnthdr, System.Drawing.Brushes.Black, 10, Yaxix + Yadd);
                    g.DrawString("DATE: " + inc_date.Value.ToString("dd.MM.yyyy"), fnthdr, System.Drawing.Brushes.Black, 280, Yaxix + Yadd, format);
                    Yaxix += Yadd - 8;
                    if (cusid>0)
                    {
                        g.DrawString("NAME :" + cus_name.Text+" "+cus_cellno.Text, fnthdr, System.Drawing.Brushes.Black, 10, Yaxix + Yadd);
                        Yaxix += Yadd - 8;

                        if (cus_gstin.Text != "")
                        {
                            g.DrawString("GST No : " + cus_gstin.Text, fnthdr, System.Drawing.Brushes.Black, 10, Yaxix + Yadd);
                            Yaxix += Yadd - 8;
                        }
                    }
                    g.DrawString("***********************************************************************************", fnt, System.Drawing.Brushes.Black, 10, Yaxix + 25);
                    Yaxix += Yadd - 15;
                    g.DrawString("ITEM", fnthdr_small, System.Drawing.Brushes.Black, 10, Yaxix + Yadd);
                    //g.DrawString("MRP", fnthdr_small, System.Drawing.Brushes.Black, 160, Yaxix + Yadd, format);
                    g.DrawString("QTY", fnthdr_small, System.Drawing.Brushes.Black, 188, Yaxix + Yadd, format);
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
                            string product=dt.Rows[i]["Product"].ToString();

                            g.DrawString(dt.Rows[i]["Product"].ToString(), fnthdr_V, System.Drawing.Brushes.Black, 10, Yaxix + Yadd);
                            //g.DrawString(dt.Rows[i]["MRP"].ToString(), fnthdr_V, System.Drawing.Brushes.Black, 160, Yaxix + Yadd, format);
                            if (product.Length>17)
                            {
                                Yaxix += Yadd - 12;
                            }
                            g.DrawString(dt.Rows[i]["Qty"].ToString(), Smallfnt, System.Drawing.Brushes.Black, 165, Yaxix + Yadd, format);
                            g.DrawString(dt.Rows[i]["PUOM"].ToString(), Smallfnt, System.Drawing.Brushes.Black, 165, Yaxix + Yadd);
                            g.DrawString(dt.Rows[i]["Price With Tax"].ToString(), Smallfnt, System.Drawing.Brushes.Black, 230, Yaxix + Yadd, format);
                            g.DrawString(dt.Rows[i]["bdisc"].ToString(), Smallfnt, System.Drawing.Brushes.Black, 280, Yaxix + Yadd, format);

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
                    g.DrawString("ITEMS: " + (dt.Rows.Count).ToString("0"), fnthdr_x, System.Drawing.Brushes.Black, 10, Yaxix + Yadd);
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

                    if (taxv12 > 0 && taxv18 > 0 && taxv28 > 0 && taxv5 > 0)
                    {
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
                    }
                    g.DrawString("THANK YOU VISIT AGAIN", fnthdr_Z, System.Drawing.Brushes.Black, 140, Yaxix + Yadd, format1);
                }

            }
        }

        private void txt_Product_Leave(object sender, EventArgs e)
        {
            sal_pcqty = 1;
            search = true;
            //dgvproducts.Visible = false;
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    dbfunction.getTable("truncate table selection_table");
                    for (int i = 0; i < dataGridView2.Rows.Count; i++)
                    {
                        try
                        {
                            if (int.Parse(dataGridView2.Rows[i].Cells["Selec"].Value.ToString()) == 1)
                            {
                                dbfunction.getTable("pr_insert_selection_table '" + dataGridView2.Rows[i].Cells["BillNo"].Value.ToString() + "'");
                            }
                        }
                        catch { }
                    }

                }
                catch { }
                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                try
                {
                    ReportData = dbfunction.getTable("pr_fetch_BillPrint_All '" + cmb_Branch.SelectedValue.ToString() + "','" +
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
                    if (cmb_PrintType.Text == "A4-4")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4_4();
                    }
                    if (cmb_PrintType.Text == "A4-5")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4_5();
                    }
                    if (cmb_PrintType.Text == "A4-6")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4_6();
                    }
                    if (cmb_PrintType.Text == "A4-7")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4_7();
                    }
                    if (cmb_PrintType.Text == "A4-8")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4_8();
                    }
                    if (cmb_PrintType.Text == "A4-9")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4_9();
                    }
                    if (cmb_PrintType.Text == "A4-10")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A4_10();
                    }
                    if (cmb_PrintType.Text == "A5-1")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A5_1();
                    }
                    if (cmb_PrintType.Text == "A5-2")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A5_2();
                    }
                    if (cmb_PrintType.Text == "A5-3")
                    {
                        oRpt = new Genuine_WS.Sales.EST_BillFormat_A5_3();
                    }
                    if (cmb_PrintType.Text == "A5-4")
                    {
                        oRpt = new Genuine_WS.Sales.GST_BillFormat_A5_4();
                    }
                    if (cmb_PrintType.Text == "DC")
                    {
                        oRpt = new Genuine_WS.Sales.DC_Bill();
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
                //ship_cellno.ReadOnly = true;
                consigneeid = cusid;
                ship_addr2.Text = cus_addr2.Text;
                ship_addr.Text = cus_addr.Text;
                ship_city.Text = cus_city.Text;
                ship_gstno.Text = cus_gstin.Text;
                ship_name.Text = cus_name.Text;
                ship_pincode.Text = cus_pincode.Text;
                ship_scode.Text = cus_scode.Text;
                ship_state.Text = cus_state.Text;
                ship_distance.Text = cus_distance.Text;
                ship_cellno.Text = cus_cellno.Text;
                DGV_Customer.Visible = false;
            }
            else
            {
                consigneeid = 0;
                ship_cellno.ReadOnly = false;
                ship_addr2.Text = "";
                ship_addr.Text = "";
                ship_city.Text = "";
                //ship_gstno.Text = "";
                //ship_name.Text = "";
                ship_pincode.Text = "";
                //ship_scode.Text = "";
                //ship_state.Text = "";
                //ship_cellno.Text = "";
                ship_distance.Text = "";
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
                    //DataTable dt = dbfunction.getTable("pr_insert_customer_master '0','" + cus_name.Text + "','" + Cus_Addr.Text + "','" + cus_city.Text + "','" +
                    //    cus_cellno.Text + "','','Tamil Nadu','33',0,0,'" + cus_Paytype.Text + "','" + cus_code.Text + "',0,'" + cus_route.Text + "','','','','S','"+
                    //    cus_addr2.Text+"',0");
                    //DataTable dt = dbfunction.getTable("select isnull(max(cus_id),0) from customer_master");
                    //cusid = int.Parse(dt.Rows[0][0].ToString());
                    //panel_NCustomer.Visible = false;
                    //lbl_cus.Text = cus_name.Text;
                    cus_name.Text = "";
                    //cus_route.Text = "";
                    //cus_code.Text = "";
                    cus_city.Text = "";
                    cus_addr2.Text = "";
                    //Cus_Addr.Text = "";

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

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < dataGridView2.Rows.Count; i++)
                {
                    if (checkBox3.Checked == true)
                    {
                        dataGridView2.Rows[i].Cells["Selec"].Value = 1;
                    }
                    else
                    {
                        dataGridView2.Rows[i].Cells["Selec"].Value = 0;
                    }
                }
            }
            catch { }
        }

        private void button11_Click_1(object sender, EventArgs e)
        {
            fetch_tripsheet();
            tabControl1.SelectedIndex = 4;
        }

        private void button12_Click_1(object sender, EventArgs e)
        {
            try
            {
                dbfunction.getTable("pr_insert_Trip_Sheet 0,'" + TS_Inv.Text + "','" + dateTimePicker5.Value.ToString("yyyyMMdd") + "','" + TS_Customer.Text + "','" +
                    TS_Address.Text + "','" + TS_Address2.Text + "','" + TS_Description.Text + "','" + TS_Vehicle.Text + "','" + TS_Freight.Text + "','"+TS_Upto.Text+"','" + TS_Advance.Text + "','" +
                    TS_Balance.Text + "','" + TS_Owner.Text + "','" + TS_Driver.Text + "'");
                MessageBox.Show("Trip Sheet Details Saved Successfully");
                print_tripsheet(TS_Inv.Text);
                fetch_tripsheet();
                ts_clear();
            }
            catch { }
        }

        public void print_tripsheet(string bno)
        {

            try
            {
                billstatus = "V";
                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                ReportData = dbfunction.getTable("pr_fetch_trip_sheet_billprint '" + bno.ToString() + "','" + dateTimePicker5.Value.ToString("yyyyMMdd") + "'");
                oRpt = new Genuine_WS.Sales.TripSheet();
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

        public void ts_clear()
        {
            TS_Address.Text = "";
            TS_Customer.Text = "";
            TS_Description.Text = "";
            TS_Address2.Text = "";
            TS_Driver.Text = "";
            TS_Freight.Text = "";
            TS_Advance.Text = "";
            TS_Balance.Text = "";
            TS_Owner.Text = "";
            TS_Vehicle.Text = "";
            TS_Driver.Text = "";
            TS_Inv.Focus();
        }

        public void fetch_tripsheet()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_trip_sheet '" + dateTimePicker5.Value.ToString("yyyyMMdd") + "'");
                dataGridView5.DataSource = dt;
                dbfunction.DGVStyle(dataGridView5, "2", "");
                dataGridView5.Columns[0].Width = 50;
                dataGridView5.Columns[1].Width = 50;
                dataGridView5.Columns[2].Width = 50;
                dataGridView5.Columns["ID"].Visible = false;
            }
            catch { }
        }

        private void dataGridView5_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 2)
            {
                print_tripsheet(dataGridView5.Rows[e.RowIndex].Cells["InvNo"].Value.ToString());
            }
            if (e.ColumnIndex == 1)
            {
                DialogResult result = MessageBox.Show("Do You Want to Delete Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (result == DialogResult.Yes)
                {
                    dbfunction.getTable("delete from trip_sheet where TS_ID='" + dataGridView5.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                    fetch_tripsheet();
                }
            }
            if (e.ColumnIndex == 0)
            {
                DataTable dt = dbfunction.getTable("select * from Trip_Sheet where TS_ID='" + dataGridView5.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                TS_Inv.Text = dt.Rows[0]["TS_Invno"].ToString();
                TS_Address.Text = dt.Rows[0]["TS_Address"].ToString();
                TS_Address2.Text = dt.Rows[0]["TS_ContactNo"].ToString();
                TS_Advance.Text = dt.Rows[0]["TS_Advance"].ToString();
                TS_Balance.Text = dt.Rows[0]["TS_Balance"].ToString();
                TS_Customer.Text = dt.Rows[0]["TS_Customer"].ToString();
                TS_Description.Text = dt.Rows[0]["TS_Product"].ToString();
                TS_Driver.Text = dt.Rows[0]["TS_Driver"].ToString();
                TS_Freight.Text = dt.Rows[0]["TS_Freight"].ToString();
                TS_Owner.Text = dt.Rows[0]["TS_Owner"].ToString();
                TS_Upto.Text = dt.Rows[0]["TS_City"].ToString();
                TS_Vehicle.Text = dt.Rows[0]["TS_Vehicle"].ToString();
                dateTimePicker5.Value = DateTime.Parse(dt.Rows[0]["TS_Date"].ToString());
            }
        }

        private void button18_Click_1(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }

        private void cmb_BillType_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                //accid = int.Parse(cmb_BillType.SelectedValue.ToString());
                DataTable dt = dbfunction.dt_Ref.Select("Group='Bill Type'").CopyToDataTable();
                DataRow[] dr = dt.Select("Name='" + cmb_BillType.Text + "'");
                taxtype = dr[0]["Remarks"].ToString();
            }
            catch { }
        }
        string taxtype = "";

        private void txt_Cash_TextChanged(object sender, EventArgs e)
        {
            paid();
            calc_bal();
        }

        private void button24_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.Rows.Count > 0)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Delete Sales bill Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("pr_delete_sales_bill '" + txt_UniqNo.Text + "','" + dbfunction.userid + "'");
                        new_bill();
                    }
                }
                else
                {
                    MessageBox.Show("Choose Valid Sales Invoice No and Proceed", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch { }
        }

        private void button23_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                billstatus = "S";
                SAVE();
            }
            new_bill();
        }

        private void Sales_Leave(object sender, EventArgs e)
        {

        }

        private void ship_name_Enter(object sender, EventArgs e)
        {
            if (ship_cellno.Text == "")
            {
                ship_cellno.Focus();
            }
        }

        private void cus_state_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void cus_state_Leave(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = dbfunction.dt_Ref.Select("Group='State'").CopyToDataTable();
                DataRow[] dr = dt.Select("Name='"+cus_state.Text+"'");
                //dt = dbfunction.dt.Select("Name='State'").CopyToDataTable();
                cus_scode.Text = dr[0]["Code"].ToString();
            }
            catch { }
        }

        private void ship_state_Leave(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = dbfunction.dt_Ref.Select("Group='State'").CopyToDataTable();
                DataRow[] dr = dt.Select("Name='" + ship_state.Text + "'");
                ship_scode.Text = dr[0]["Code"].ToString();
            }
            catch { }
        }

        private void cus_pincode_TextChanged(object sender, EventArgs e)
        {

        }

        private void ship_pincode_TextChanged(object sender, EventArgs e)
        {

        }

        private void cus_gstin_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                }
            }
            catch { }
        }

        private void button26_Click(object sender, EventArgs e)
        {
            try
            {
                if (checkBox1.Checked == true)
                {
                    MessageBox.Show("Sorry you dont have permission to Edit or Add Shipping Address", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    DialogResult result = MessageBox.Show("Do You Want to Add/Update Shipping Details, Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        if (ship_gstno.Text != "")
                        {
                            if (ship_addr.Text == "")
                            {
                                MessageBox.Show("Please Enter Valid Address", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                ship_addr.Focus();
                                return;
                            }
                            if (ship_addr2.Text == "")
                            {
                                MessageBox.Show("Please Enter Valid Address-2", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                ship_addr2.Focus();
                                return;
                            }
                            if (ship_city.Text == "")
                            {
                                MessageBox.Show("Please Enter Valid City", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                ship_city.Focus();
                                return;
                            }
                            if (ship_pincode.Text == "")
                            {
                                MessageBox.Show("Please Enter Valid PinCode", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                ship_pincode.Focus();
                                return;
                            }
                            if (ship_state.Text == "")
                            {
                                MessageBox.Show("Please Enter Valid State", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                ship_state.Focus();
                                return;
                            }
                        }
                        else
                        {
                            ship_gstno.Text = "URP";
                        }
                        DataTable dt = dbfunction.dt_eInvoice.Select("ID='" + cmb_Branch.SelectedValue.ToString() + "'").CopyToDataTable();
                        if (ship_distance.Text == "")
                        {
                            ship_distance.Text = "0";
                            if (dt.Rows[0]["Pin"].ToString() == ship_pincode.Text)
                            {
                                ship_distance.Text = "10";
                            }
                        }
                        string updte = "update  Customer_Master Set Cus_Name='" + ship_name.Text + "', Cus_Address='" + ship_addr.Text + "', Cus_City='" + ship_city.Text + "', Cus_ContactNo='" + ship_cellno.Text + "', Cus_GSTIN='" + ship_gstno.Text + "', Cus_State='" + ship_state.Text + "', Cus_SCode='" + ship_scode.Text + "', Cus_Addr2='" + ship_addr2.Text + "',  cus_pincode='" + ship_pincode.Text + "', cus_distance='" + ship_distance.Text + "' where  Cus_ID='" + consigneeid.ToString() + "' ";
                        dbfunction.getTable(updte);
                        //dt = dbfunction.getTable("pr_insert_customer_master '" + consigneeid.ToString() + "','" + ship_name.Text + "','" + ship_addr.Text + "','" + ship_city.Text
                        //    + "','" + ship_cellno.Text + "','" + ship_gstno.Text + "','" + ship_state.Text + "','" + ship_scode.Text + "',0,'" + dbfunction.Branch + "','','',0,'" +
                        //    ship_city.Text + "','','','','C','" + ship_addr2.Text + "',0,'" + ship_pincode.Text + "','" + ship_distance.Text + "','" + cus_email.Text + "'");
                        //DataTable dt = dbfunction.getTable("select isnull(max(cus_id),0) from customer_master");
                        //consigneeid = int.Parse(dt.Rows[0][0].ToString());
                        dbfunction.load_party("A", dbfunction.Branch);
                        button26.Text = "Update";
                        fetch_arrow("Up");
                    }
                }
            }
            catch { }
        }

        private void button25_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Do You Want to Add/Update Customer Details, Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (result == DialogResult.Yes)
                {
                    if (cus_state.Text == "")
                    {
                        DataTable dbranch = dbfunction.dt_allbranch.Select("branch_id='" + cmb_Branch.SelectedValue.ToString() + "'").CopyToDataTable();
                        cus_state.Text = dbranch.Rows[0]["branch_state"].ToString();
                        cus_scode.Text = dbranch.Rows[0]["branch_statecode"].ToString();
                    }
                    if (cus_gstin.Text != "")
                    {
                        if (cus_addr.Text == "")
                        {
                            MessageBox.Show("Please Enter Valid Address", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            cus_addr.Focus();
                            return;
                        }
                        if (cus_addr2.Text == "")
                        {
                            MessageBox.Show("Please Enter Valid Address-2", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            cus_addr2.Focus();
                            return;
                        }
                        if (cus_city.Text == "")
                        {
                            MessageBox.Show("Please Enter Valid City", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            cus_city.Focus();
                            return;
                        }
                        if (cus_pincode.Text == "")
                        {
                            MessageBox.Show("Please Enter Valid PinCode", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            cus_pincode.Focus();
                            return;
                        }
                        if (cus_state.Text == "")
                        {
                            MessageBox.Show("Please Enter Valid State", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            cus_state.Focus();
                            return;
                        }
                    }
                    else
                    {
                        cus_gstin.Text = "URP";
                    }
                    DataTable dt = dbfunction.dt_eInvoice.Select("ID='" + cmb_Branch.SelectedValue.ToString() + "'").CopyToDataTable();
                    if (cus_distance.Text == "")
                    {
                        cus_distance.Text = "0";
                        if (dt.Rows[0]["Pin"].ToString() == cus_pincode.Text)
                        {
                            cus_distance.Text = "10";
                        }
                    }
                    dt= dbfunction.getTable("pr_insert_customer_master '" + cusid.ToString() + "','" + cus_name.Text + "','" + cus_addr.Text + "','" + cus_city.Text
                        + "','" + cus_cellno.Text + "','" + cus_gstin.Text + "','" + cus_state.Text + "','" + cus_scode.Text + "',0,'" + dbfunction.Branch + "','','',0,'" +
                        cus_city.Text + "','','','','S','" + cus_addr2.Text + "',0,'" + cus_pincode.Text + "','" + cus_distance.Text + "','" + cus_email.Text + "'");
                    cusid = int.Parse(dt.Rows[0][0].ToString());
                    dbfunction.load_party("A", dbfunction.Branch);
                    if (consigneeid == 0)
                    {
                        checkBox1.Checked = true;
                    }
                    txt_Product.Focus();
                    button25.Text = "Update";
                    fetch_arrow("Up");
                }
            }
            catch { }
        }

        private void button27_Click(object sender, EventArgs e)
        {
            billstatus = "S";
            SAVE(); 
            ins_irn();
            new_bill();
            System.Diagnostics.Process.Start(@""+dbfunction.einvoice_loc);
        }

        private void button28_Click(object sender, EventArgs e)
        {

        }

        private void cmb_BillType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = dbfunction.dt_billmode.Select("Code='" + cmb_BillType.SelectedValue.ToString() + "' and ID=5").CopyToDataTable();
                dbfunction.Head_Label = dt.Rows[0]["Head"].ToString();
                gitLabel17.Text = dt.Rows[0]["Head"].ToString() + " BILL";
                label1.Text = dt.Rows[0]["Head"].ToString() + " DETAILS";
                label5.Text = dt.Rows[0]["Head"].ToString() + " REPORT";
                button7.Text = "Create " + dt.Rows[0]["Head"].ToString() + " Bill";
            }
            catch { }
            try
            {
                accid = int.Parse(cmb_BillType.SelectedValue.ToString());
            }
            catch { }
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (checkBox4.Checked == true)
                {
                    DataTable dt = dbfunction.dt_eInvoice.Select("ID='" + cmb_Branch.SelectedValue.ToString() + "'").CopyToDataTable();
                    dis_addr.Text = dt.Rows[0]["Addr1"].ToString();
                    dis_addr2.Text = dt.Rows[0]["Addr2"].ToString();
                    dis_name.Text = dt.Rows[0]["LglNm"].ToString();
                    dis_city.Text = dt.Rows[0]["loc"].ToString();
                    dis_pincode.Text = dt.Rows[0]["Pin"].ToString();
                    dis_state.Text = dt.Rows[0]["stname"].ToString();
                    dis_scode.Text = dt.Rows[0]["stcd"].ToString();
                    dis_gstno.Text = dt.Rows[0]["gst"].ToString();
                    dis_cellno.Text = dt.Rows[0]["Ph"].ToString();
                    dispatchid = 0;
                    //dis_cellno.Text=dbfunction.dt_branch
                }
                else
                {
                    dis_addr.Text = "";
                    dis_addr2.Text = "";
                    dis_name.Text = "";
                    dis_city.Text = "";
                    dis_pincode.Text = "";
                    dis_state.Text = "";
                    dis_scode.Text = "";
                    dis_gstno.Text = "";
                    dis_cellno.Text = "";
                    dispatchid = 0;
                }
            }
            catch { }
        }
        int dispatchid = 0;
        public static bool search_dis;
        private void dis_cellno_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (checkBox4.Checked == false)
                {
                    if (search_dis == true)
                    {
                        fetch_customer("payStatus='D'");
                        cus_search(dis_cellno.Text);
                    }
                }
            }
            catch { }
        }

        private void txt_Qty_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void dis_state_Leave(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = dbfunction.dt_Ref.Select("Group='State'").CopyToDataTable();
                DataRow[] dr = dt.Select("Name='" + dis_state.Text + "'");
                dis_scode.Text = dr[0]["Code"].ToString();
            }
            catch { }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (checkBox4.Checked == true)
                {
                    MessageBox.Show("Sorry you dont have permission to Edit or Add Despatch Address", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    DialogResult result = MessageBox.Show("Do You Want to Add/Update Despatch Details, Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        if (dis_gstno.Text != "")
                        {
                            if (dis_addr.Text == "")
                            {
                                MessageBox.Show("Please Enter Valid Address", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                dis_addr.Focus();
                                return;
                            }
                            if (dis_addr2.Text == "")
                            {
                                MessageBox.Show("Please Enter Valid Address-2", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                dis_addr2.Focus();
                                return;
                            }
                            if (dis_city.Text == "")
                            {
                                MessageBox.Show("Please Enter Valid City", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                dis_city.Focus();
                                return;
                            }
                            if (dis_pincode.Text == "")
                            {
                                MessageBox.Show("Please Enter Valid PinCode", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                dis_pincode.Focus();
                                return;
                            }
                            if (dis_state.Text == "")
                            {
                                MessageBox.Show("Please Enter Valid State", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                dis_state.Focus();
                                return;
                            }
                        }
                        string updte = "update  Customer_Master Set Cus_Name='" + dis_name.Text + "', Cus_Address='" + dis_addr.Text + "', Cus_City='" + dis_city.Text + "', Cus_ContactNo='" + dis_cellno.Text + "', Cus_GSTIN='" + dis_gstno.Text + "', Cus_State='" + dis_state.Text + "', Cus_SCode='" + dis_scode.Text + "', Cus_Addr2='" + dis_addr2.Text + "',  cus_pincode='" + dis_pincode.Text + "' where  Cus_ID='" + dispatchid.ToString() + "' ";
                        dbfunction.getTable(updte);
                        //DataTable dt = dbfunction.getTable("pr_insert_customer_master '" + dispatchid.ToString() + "','" + dis_name.Text + "','" + dis_addr.Text + "','" + dis_city.Text
                        //    + "','" + dis_cellno.Text + "','" + dis_gstno.Text + "','" + dis_state.Text + "','" + dis_scode.Text + "',0,'" + dbfunction.Branch + "','','',0,'" +
                        //    dis_city.Text + "','','','','C','" + dis_addr2.Text + "',0,'" + dis_pincode.Text + "','0',''");
                        //DataTable dt = dbfunction.getTable("select isnull(max(cus_id),0) from customer_master");
                        //dispatchid = int.Parse(dt.Rows[0][0].ToString());
                        dbfunction.load_party("A", dbfunction.Branch);
                        button2.Text = "Update";
                        fetch_arrow("Up");
                    }
                }
            }
            catch { }
        }

        private void dis_cellno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    fetch_arrow("Up");
                    if (dis_cellno.Text != "")
                    {
                        if ((DGV_Customer.Rows.Count) > 1)
                        {
                            //consigneeid
                            if (checkBox4.Checked == false)
                            {
                                dispatchid = int.Parse(DGV_Customer.SelectedRows[0].Cells["ID"].Value.ToString());
                                fetch_despatch();
                                button2.Text = "Update";
                                //ship_cellno.Text = DGV_Customer.SelectedRows[0].Cells["Party"].Value.ToString();
                            }
                            txt_Product.Focus();
                        }
                        else
                        {
                            //{
                            //    DialogResult result = MessageBox.Show("Do You want to Add new Despatch Details Press Yes", "Validation", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
                            //    if (result == DialogResult.Yes)
                            //    {
                            //        button2.Text = "Add";
                            //        dispatchid = 0;
                            //        dis_name.Focus();
                            //        dis_name.Text = "";// cus_name.Text;
                            //        dis_gstno.Text = "";// cus_gstin.Text;
                            //        //dis_distance.Text = "";
                            //        dis_city.Text = "";
                            //        dis_addr2.Text = "";
                            //        dis_addr.Text = "";
                            //        dis_pincode.Text = "";
                            //        dis_scode.Text = "";// cus_scode.Text;
                            //        dis_state.Text = "";// cus_state.Text;
                            //        fetch_arrow("Down");
                            //    }
                            //    else
                            //    {
                            //        dispatchid = 0;
                            //        txt_Product.Focus();
                            //    }
                            //}
                            txt_Product.Focus();
                        }
                        DGV_Customer.Visible = false;
                    }
                    else
                    {
                        txt_Product.Focus();
                    }
                }
                catch (Exception xe)
                {
                }
            }
            if (e.KeyCode == Keys.Down)
            {
                key_down();
            }
            if (e.KeyCode == Keys.Up)
            {
                key_up();
            }
        }

        public void key_down()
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

        public void key_up()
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

        private void cus_cellno_Enter(object sender, EventArgs e)
        {
            search_cus = true;
        }

        private void cus_cellno_Leave(object sender, EventArgs e)
        {
            search_cus = false;
            fetch_color();
        }

        public string arrow = "Up";
        public int Distance = 165;
        private void button14_Click_1(object sender, EventArgs e)
        {
            fetch_arrow(arrow);
        }

        public void fetch_arrow(string status)
        {
            if (status.ToString().Equals("Up"))
            {
                splitContainer1.SplitterDistance = splitContainer1.Panel1.MinimumSize.Height;
                arrow = "Down";
                button14.Image = Genuine_WS.Properties.Resources.Down;
            }
            else
            {
                splitContainer1.SplitterDistance = Distance;
                arrow = "Up";
                button14.Image = Genuine_WS.Properties.Resources.Up;
            }
        }

        private void radio_Incl_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cus_name_Leave(object sender, EventArgs e)
        {
            try
            {
                if (cusid == -1)
                {
                    txt_Product.Focus();
                    cusid = 0;
                    fetch_color();
                }
            }
            catch { }
        }

        private void ship_name_FontChanged(object sender, EventArgs e)
        {

        }

        decimal sal_pcqty = 1;
        private void cmb_size_Leave(object sender, EventArgs e)
        {
            try
            {
                sal_pcqty = 1;
                try
                {
                    sal_pcqty = decimal.Parse(cmb_size.SelectedValue.ToString());
                }
                catch { }
                if (sal_pcqty == 0)
                {
                    sal_pcqty = 1;
                }
                if (sal_pcqty > 1)
                {
                    DataTable dt = dbfunction.dt_fetchpieces.Select("id='" + prod_id.ToString() + "' and uom='" + cmb_size.Text + "'").CopyToDataTable();
                    if (decimal.Parse(dt.Rows[0]["price"].ToString()) > 0)
                    {
                        txt_Rate.Text = dt.Rows[0]["price"].ToString();
                    }
                    else
                    {
                        txt_Rate.Text = (srate / sal_pcqty).ToString("0.00");
                    }
                }
            }
            catch { }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 2)
            { 
            
            }
        }

        private void button23_Click_1(object sender, EventArgs e)
        {

        }

        private void txt_Product_ImeModeChanged(object sender, EventArgs e)
        {

        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;
        }

        private void button30_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 3;
            fetch_delivery();
        }

        private void button27_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label113_Click(object sender, EventArgs e)
        {

        }

        private void button28_Click_1(object sender, EventArgs e)
        {
            GITCONTROL.GitClass.ExportExcel(dataGridView2, "SALES REPORT");
            //dbfunction.ExportExcel(dataGridView2, "Sales Report");
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            fetch_report();
        }

        private void button29_Click(object sender, EventArgs e)
        {
            ReportDocument oRpt = new ReportDocument();
            oRpt = new Genuine_WS.Sales.Bill_Report();
            oRpt.DataDefinition.FormulaFields["dt"].Text = "'Period Between :(" + Fdate.Value.ToString("dd/MMM/yyyy") + " - " + Tdate.Value.ToString("dd/MMM/yyyy") + ")'";
            oRpt.DataDefinition.FormulaFields["Branch"].Text = "'" + cmb_branch_rpt.Text + "'";
            oRpt.DataDefinition.FormulaFields["head"].Text = "'" + gitLabel17.Text + "'";
            dbfunction.pdf_rpt("Bill Report", drep, oRpt, dbfunction.FilePath_Print, "V");
        }

        private void DGV_Customer_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            cusid = int.Parse(DGV_Customer.SelectedRows[0].Cells["ID"].Value.ToString());
            Get_Cust();
        }

        private void DGV_Customer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cusid = int.Parse(DGV_Customer.SelectedRows[0].Cells["ID"].Value.ToString());
                Get_Cust();
            }
        }

        private void dgvproducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Get_prod();
            dgvproducts.Visible = false;
        }

        private void dgvproducts_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Get_prod();
                dgvproducts.Visible = false;
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button24_Click_1(object sender, EventArgs e)
        {
            WebClient client = new WebClient();
            client.Credentials = new NetworkCredential(dbfunction.F_User_ID, dbfunction.F_Password);
            //string from = System.IO.Path.Combine(dbFunctions.path, dbFunctions.RemoveSpecialCharacters(Bill_No.Text) + ".pdf");


            client.UploadFile(dbfunction.F_Ftp_URL + "Report.pdf", @"D:\4.pdf");//dbfunction.RemoveSpecialCharacters(Bill_No.Text) 
                
            //pictureBox1.Visible = false;
            string Link = dbfunction.F_Http_URL + "Report.pdf";

            //System.Diagnostics.Process.Start("e/+91" + Contact_No.Text + "/?text=Hi Sir/Madam  %0aPlease Find Invoice %0a"+ Link);
            string Contact_No = "6381168345";
            System.Diagnostics.Process.Start("https://api.whatsapp.com/send?text=Hi Sir/Madam  %0aPlease Find Invoice %0a" + Link + "&phone=+91" + Contact_No.ToString());
          Thread.Sleep(3000);
            System.Diagnostics.Process.Start("https://api.whatsapp.com/send?text=Hi Sir/Madam  %0aPlease Find Invoice %0a" + Link + "&phone=+91" + Contact_No.ToString());
        
        }

        private void bill_type_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_report();
        }

        private void button30_Click_1(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;
        }

        private void button31_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 5;
        }

        private void button32_Click(object sender, EventArgs e)
        {
            fetch_ledger();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button33_Click(object sender, EventArgs e)
        {
            add_new();
        }

        public void add_new()
        {
            try
            {
                dbfunction.cus_saveid = "0";
                dbfunction.Product_Type = "S";
                dbfunction.Head_Label = "CUSTOMER MASTER";
                Master.Customer_Addition obj_cus = new Genuine_WS.Master.Customer_Addition();
                obj_cus.save_fm = 1;
                obj_cus.cus_loadtype = "CUSTOMER";
                obj_cus.ShowDialog();
                if (int.Parse(dbfunction.cus_saveid) > 0)
                {
                    cusid = int.Parse(dbfunction.cus_saveid);
                    Get_Cust();
                    dbfunction.cus_saveid = "0";
                }
            }
            catch { }
        }

        private void button34_Click(object sender, EventArgs e)
        {
            try
            {
                if (cusid > 0)
                {
                    checkBox1.Checked = false;
                    dbfunction.cus_saveid = "0";
                    dbfunction.Product_Type = "C";
                    dbfunction.Head_Label = "SHIPPING MASTER";
                    Master.Customer_Addition obj_cus = new Genuine_WS.Master.Customer_Addition();
                    obj_cus.save_fm = 1;
                    obj_cus.cus_loadtype = "SHIPPING";
                    obj_cus.shipto = cusid;
                    obj_cus.ShowDialog();
                    if (int.Parse(dbfunction.cus_saveid) > 0)
                    {
                        consigneeid = int.Parse(dbfunction.cus_saveid);
                        fetch_consignee();
                        dbfunction.cus_saveid = "0";
                    }
                    else
                    {
                        checkBox1.Checked = true;
                    }
                }
                else
                {
                    MessageBox.Show("Please Choose Valid Customer Name and Continue", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch { }
        }

        private void cus_cellno_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void ship_cellno_Enter(object sender, EventArgs e)
        {
            search_shp = true;
        }

        private void ship_cellno_Leave(object sender, EventArgs e)
        {

            search_shp = false;
        }

        private void dis_cellno_Enter(object sender, EventArgs e)
        {
            search_dis = true;
        }

        private void dis_cellno_Leave(object sender, EventArgs e)
        {
            search_dis = false;
        }

        private void button35_Click(object sender, EventArgs e)
        {
            try
            {

                    checkBox4.Checked = false;
                    dbfunction.cus_saveid = "0";
                    dbfunction.Product_Type = "D";
                    dbfunction.Head_Label = "DESPATCH MASTER";
                    Master.Customer_Addition obj_cus = new Genuine_WS.Master.Customer_Addition();
                    obj_cus.save_fm = 1;
                    obj_cus.cus_loadtype = "DESPATCH";
                    obj_cus.shipto = 0;
                    obj_cus.ShowDialog();
                    if (int.Parse(dbfunction.cus_saveid) > 0)
                    {
                        dispatchid = int.Parse(dbfunction.cus_saveid);
                        fetch_despatch();
                        dbfunction.cus_saveid = "0";
                    }
                    else
                    {
                        checkBox4.Checked = true;
                    }
                
            }
            catch { }
        }

        private void cmb_size_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void vinLabel9_Click(object sender, EventArgs e)
        {

        }

        private void button36_Click(object sender, EventArgs e)
        {
            cusid = 0;
            cus_name.Text = "CASH SALES";
            cus_scode.Text = "";
            cus_state.Text = "";
            cus_gstin.Text = "";
            cus_city.Text = "";
            cus_cellno.Text = "";
            cus_addr2.Text = "";
            cus_addr.Text = "";
            cus_email.Text = "";
            checkBox1.Checked = false;
            ship_name.Text = "";
            ship_cellno.Text = "";
            consigneeid = 0;
            cus_cellno.Focus();
        }

        private void Sales_Activated(object sender, EventArgs e)
        {
            load_product();
        }

        private void button37_Click(object sender, EventArgs e)
        {
            load_product();
        }

        private void button38_Click(object sender, EventArgs e)
        {
            try
            {
                if (dbfunction.rights == "1")
                {
                    DialogResult result = MessageBox.Show("Do You Want to Re-Arrange Sales bill between the Period Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        string query = "";
                        for (int i = 0; i < dataGridView4.Rows.Count; i++)
                        {
                            query += " update sales set sal_billno='" + dataGridView4.Rows[i].Cells["New BillNo"].Value.ToString() + "' where Sal_UniqID='" +
                                dataGridView4.Rows[i].Cells["Sal_UniqID"].Value.ToString() + "'";
                        }
                        dbfunction.getTable(query);
                        fetch_delivery();
                    }
                }
            }
            catch { }
        }

        private void button39_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }

        private void button17_Click_1(object sender, EventArgs e)
        {
            Genuine_WS.Sales.sales_autobill obj = new sales_autobill();
            obj.ShowDialog();
            //try
            //{
            //    if (dbfunction.rights == "1")
            //    {
            //        if (comboBox3.Text == "")
            //        {
            //            MessageBox.Show("Enter Valid Customer Name and Continue", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //            comboBox3.Focus();
            //            return;
            //        }
            //        if (textBox5.Text == "")
            //        {
            //            MessageBox.Show("Enter Valid Amount and Continue", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //            textBox5.Focus();
            //            return;
            //        }
            //        DialogResult result = MessageBox.Show("Do You Want to Generate bill for Customer Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            //        if (result == DialogResult.Yes)
            //        {
            //            string query = "pr_generate_autobills '" + dateTimePicker6.Value.ToString("yyyyMMdd") + "','" + cmb_branch_rpt.SelectedValue.ToString() + "','" +
            //                comboBox3.SelectedValue.ToString() + "','" + textBox5.Text + "'";
            //            dbfunction.getTable(query);
            //            MessageBox.Show("Bill Generated Successfully", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //            textBox5.Text = "";
            //            fetch_delivery();
            //        }
            //    }
            //}
            //catch { }
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_delivery();
        }
    }
}

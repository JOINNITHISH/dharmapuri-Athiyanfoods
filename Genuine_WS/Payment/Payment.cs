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
using System.Net;

namespace Genuine_WS.Payment
{
    public partial class Payment : Form
    {
        public Payment()
        {
            InitializeComponent();
        }

        int id = 0;
        int cusid = 0;
        public static String connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
        public static String connectionstring1 = System.Configuration.ConfigurationSettings.AppSettings["ConStr1"];
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                decimal selected_balance = 0m;
                decimal paid_amount = 0m;
                try
                {
                    
                    if (cus_name.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid Party Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        cus_name.Focus();
                        return;
                    }
                    if (txt_Amount.Text=="")
                    {
                        MessageBox.Show("Please Enter Valid Amount", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txt_Amount.Focus();
                        return;
                    }
                    else
                    {
                        try
                        {
                            for (int i = 0; i < DGV_Customer.Rows.Count; i++)
                            {
                                try
                                {
                                    if (int.Parse(DGV_Customer.Rows[i].Cells["Select"].Value.ToString()) == 1)
                                    {
                                        selected_balance += decimal.Parse(DGV_Customer.Rows[i].Cells["Balance"].Value.ToString());
                                    }
                                }
                                catch { }
                            }
                            if (selected_balance != 0 & selected_balance < decimal.Parse(txt_Amount.Text))
                            {
                                MessageBox.Show("Please Enter Valid Balance Amount, \nSelected Balance is " + selected_balance, "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                cus_name.Focus();
                                return;
                            }
                        }
                        catch { }

                        if (txt_Disc.Text == "")
                        {
                            txt_Disc.Text = "0";
                        }
                        decimal amtin = 0m;
                        decimal amtout = 0m;
                        try
                        {
                            amtin = 0;
                            amtout = decimal.Parse(txt_Amount.Text);
                            if (cusstatus == "B" && payid==1)
                            {
                                amtin = decimal.Parse(txt_Amount.Text);
                                amtout = 0;
                            }
                        }
                        catch { }
                        int bankid = 0;

                        string query = "";
                         //decimal paidrs = decimal.Parse(txt_Amount.Text);
                          string acc = "1";
                          try
                          {
                              bankid = int.Parse(cmb_Bank.SelectedValue.ToString());
                          }
                          catch { }
                          decimal paid_amt = 0m;
                          decimal tally_amtin = 0m;
                          decimal tally_amt = 0m;
                          decimal tally_amtout = 0m;
                          decimal bal_amt = 0m;
                          if (txt_Disc.Text == "")
                          {
                              txt_Disc.Text = "0";
                          }

                          if (selected_balance > 0)
                          {
                              paid_amt = amtin + amtout;
                              for (int i = 0; i < DGV_Customer.Rows.Count; i++)
                              {
                                  try
                                  {
                                      if (int.Parse(DGV_Customer.Rows[i].Cells["Select"].Value.ToString()) == 1)
                                      {
                                          tally_amtin = 0;
                                          tally_amtout = 0;
                                          bal_amt = decimal.Parse(DGV_Customer.Rows[i].Cells["Balance"].Value.ToString());
                                          dateTimePicker2.Value = DateTime.Parse(DGV_Customer.Rows[i].Cells["Date"].Value.ToString());
                                          if (bal_amt >= paid_amt)
                                          {
                                              tally_amt = paid_amt;
                                          }
                                          else
                                          {
                                              tally_amt = bal_amt;
                                          }

                                          if (amtin > 0)
                                          {
                                              tally_amtin = tally_amt;
                                          }
                                          else
                                          {
                                              tally_amtout = tally_amt;
                                          }
                                          dbfunction.getTable("pr_insert_Balance '" + cusid.ToString() + "','" + DGV_Customer.Rows[i].Cells["InvoiceNo"].Value.ToString() + "','" + dateTimePicker2.Value.ToString("yyyyMMdd") +
                                              "','" + cmb_Branch.SelectedValue.ToString() + "','PAYMENT','" + inc_date.Value.ToString("yyyyMMdd") + "','" + tally_amtin.ToString() + "','" + tally_amtout.ToString() + "','"+txt_Disc.Text+"','" +
                                             status.ToString() + "','" + cmb_ptype.Text + "','" + txt_RefNo.Text + "','" + txt_RecNo.Text + "','" + dateTimePicker1.Value.ToString("yyyyMMdd") + "','" + dbfunction.userid + "','P','" + bankid.ToString()
                                             + "','" + txt_Voucher.Text + "','" + DGV_Customer.Rows[i].Cells["AccID"].Value.ToString() + "','" + txt_Voucher.Text + "',0,'" + payid.ToString() + "','"+cmb_accounts.SelectedValue.ToString()+"' ");
                                          paid_amt -= tally_amt;
                                          if (paid_amt <= 0)
                                          {
                                              break;
                                          }
                                      }
                                  }
                                  catch { }
                              }
                          }
                          else
                          {
                              dbfunction.getTable("pr_insert_Balance '" + cusid.ToString() + "','','" + dateTimePicker2.Value.ToString("yyyyMMdd") +
                                       "','" + cmb_Branch.SelectedValue.ToString() + "','PAYMENT','" + inc_date.Value.ToString("yyyyMMdd") + "','" + amtin.ToString() + "','" + amtout.ToString() + "','" + txt_Disc.Text + "','" +
                                      status.ToString() + "','" + cmb_ptype.Text + "','" + txt_RefNo.Text + "','" + txt_RecNo.Text + "','" + dateTimePicker1.Value.ToString("yyyyMMdd") + "','" + dbfunction.userid + "','P','" + bankid.ToString()
                                      + "','" + txt_Voucher.Text + "','" + acc.ToString() + "','" + txt_Voucher.Text + "',0,'" + payid.ToString() + "','" + cmb_accounts.SelectedValue.ToString() + "' ");
                          }
                        
                        try
                        {
                           // SqlConnection con = new SqlConnection(connectionstring);
                           // con.Open();
                           // SqlCommand cmd = new SqlCommand();
                           // cmd.Connection = con;
                           // cmd.CommandType = CommandType.StoredProcedure;
                           // cmd.CommandText = "pr_insert_Balance";
                           // cmd.Parameters.Add("@CB_Cusid", SqlDbType.Int).Value = cusid.ToString();
                           // cmd.Parameters.Add("@CB_Billno", SqlDbType.VarChar).Value = cmb_billno.Text;
                           //dateTimePicker2.Value = DateTime.Parse(DateTime.Now.ToString());

                           // string bill_nos = "";
                           // string billdt = "";
                           // try
                           // {
                           //     if (checkBox1.Checked == true)
                           //     {
                           //         acc = DGV_Customer.SelectedRows[0].Cells["AccID"].Value.ToString();
                           //         billdt = DGV_Customer.SelectedRows[0].Cells["Date"].Value.ToString();
                           //         dateTimePicker2.Value = DateTime.Parse(DGV_Customer.SelectedRows[0].Cells["Date"].Value.ToString());
                           //     }
                           //     else
                           //     {

                           //     }
                           // }
                           // catch { }
                           // cmd.Parameters.Add("@CB_BillDate", SqlDbType.VarChar).Value = dateTimePicker2.Value.ToString("yyyyMMdd");//billdt.ToString();// dataGridView2.SelectedRows[0].Cells["AccID"].Value.ToString();
                           // cmd.Parameters.Add("@CB_Branch", SqlDbType.Int).Value = cmb_Branch.SelectedValue.ToString();
                           // cmd.Parameters.Add("@CB_TType", SqlDbType.VarChar).Value = "PAYMENT";
                           // cmd.Parameters.Add("@CB_Date", SqlDbType.DateTime).Value = inc_date.Value;
                           // cmd.Parameters.Add("@CB_AmountIN", SqlDbType.Decimal).Value = amtin.ToString();
                           // cmd.Parameters.Add("@CB_AmountOUT", SqlDbType.Decimal).Value = amtout.ToString();
                           // cmd.Parameters.Add("@CB_Disc", SqlDbType.Decimal).Value = txt_Disc.Text;
                           // cmd.Parameters.Add("@CB_Status", SqlDbType.VarChar).Value = status.ToString();
                           // cmd.Parameters.Add("@CB_PType", SqlDbType.VarChar).Value = cmb_ptype.Text.ToString();
                           // cmd.Parameters.Add("@CB_RefNo", SqlDbType.VarChar).Value = txt_RefNo.Text;
                           // cmd.Parameters.Add("@CB_Remarks", SqlDbType.VarChar).Value = txt_RecNo.Text;
                           // cmd.Parameters.Add("@CB_CDate", SqlDbType.DateTime).Value = dateTimePicker1.Value;
                           // cmd.Parameters.Add("@CB_User", SqlDbType.Int).Value = dbfunction.userid;
                           // cmd.Parameters.Add("@CB_RcdStatus", SqlDbType.VarChar).Value = "P";
                           // cmd.Parameters.Add("@CB_Bankid", SqlDbType.Int).Value = bankid.ToString();
                           // cmd.Parameters.Add("@CB_Voucher", SqlDbType.VarChar).Value = txt_Voucher.Text;
                           // cmd.Parameters.Add("@CB_ACc", SqlDbType.Int).Value = acc.ToString();
                           // cmd.Parameters.Add("@CB_UniqueNo", SqlDbType.VarChar).Value = txt_Voucher.Text;
                           // cmd.Parameters.Add("@CB_PCash", SqlDbType.VarChar).Value = "0";
                           // cmd.Parameters.Add("@CB_credittype", SqlDbType.VarChar).Value = payid.ToString();
                           // cmd.ExecuteNonQuery();
                           // cmd.Connection.Close();
//                            dbfunction.getTable(query);
                            if (id == 0)
                            {
                                MessageBox.Show(cus_name.Text + " Details Saved Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show(cus_name.Text + " Details Updated Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            vno = txt_Voucher.Text;
                            amt = decimal.Parse(txt_Amount.Text).ToString("0");
                            print_voucher();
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

        public string NumbersToWords(int inputNumber)
        {
            int inputNo = inputNumber;

            if (inputNo == 0)
                label3.Text = "Zero";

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

        string vno = "";
        string amt = "";
        public void print_voucher()
        {
            try
            {
                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                ReportData = dbfunction.getTable("pr_fetch_voucher '" + vno.ToString() + "','" + status.ToString() + "','1'");
                oRpt = new Genuine_WS.Payment.Voucher();
                //int amount = int.Parse(amt.ToString());
                //oRpt.DataDefinition.FormulaFields["amount_words"].Text = "'Indian Rupees " + NumbersToWords(amount) + "'";

                try
                {
                    ExportOptions exportOpts = new ExportOptions();
                    DiskFileDestinationOptions diskOpts = new DiskFileDestinationOptions();

                    oRpt.Database.Tables[0].SetDataSource(ReportData);
                    ExportOptions CrExportOptions = default(ExportOptions);
                    DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
                    PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
                    CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(System.Configuration.ConfigurationSettings.AppSettings["FileSavePath_Print"].ToString(), "Voucher.pdf");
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
                    MessageBox.Show("Error : " + ex.Message);
                }
            }
            catch { }
        }

        DataTable drep = new DataTable();
        public void fetch_record()
        {
            if (load == true && cusid>0)
            {
                try
                {
                    string Paidstatus = "";
                    if (radioPending.Checked == true)
                    {
                        Paidstatus = "P";
                    }
                    if (radioClosed.Checked == true)
                    {
                        Paidstatus = "C";
                    }
                    //try
                    //{
                    //    SqlConnection con = new SqlConnection(connectionstring);
                    //    //SqlCommand cmd = new SqlCommand("pr_fetch_balance_ledger '" + cmb_name.SelectedValue.ToString() + "','"+status.ToString()+"','A','"+Paidstatus.ToString()+"'", con);
                    //    SqlCommand cmd = new SqlCommand("pr_fetch_billwise_balance '" + cusid.ToString() + "','" + DateTime.Now.ToString("yyyyMMdd") + "','" + cusstatus.ToString() + "','" + Paidstatus.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "'", con);
                    //    dbfunction.Query_Label = "pr_fetch_billwise_balance";
                    //    cmd.Connection.Open();
                    //    SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                    //    sqlDA.Fill(drep);
                    //    cmd.Connection.Close();
                    //}
                    //catch
                    //{
                    //}
                    drep = dbfunction.getTable("pr_fetch_billwise_balance '" + cusid.ToString() + "','" + DateTime.Now.ToString("yyyyMMdd") + "','" +
                        cusstatus.ToString() + "','" + Paidstatus.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "','" + payid.ToString() + "'");
                    load_griddata();
                    if (bal == 0)
                    {
                        DataTable dt = dbfunction.getTable("select isnull(sum(CB_AmountOUT-CB_AmountIN),0) from balance where CB_Branch='" + cmb_Branch.SelectedValue.ToString()
                            + "' and CB_Cusid='" + cusid.ToString() + "'");
                        if (decimal.Parse(dt.Rows[0][0].ToString()) > 0)
                        {
                            label4.Text = "Advance : " + dt.Rows[0][0].ToString();
                            //label4.ForeColor = Color.Maroon;
                            //label2.Visible = true;
                        }
                    }
                }
                catch { }
                fetch_paid();
                fetch_Vno();
            }
        }

        decimal bal = 0m;
        public void load_griddata()
        {
            try
            {
                DGV_Customer.DataSource = drep;
                try
                {
                    DGV_Customer.Columns[0].Visible = true;
                    DGV_Customer.Columns["AccID"].Visible = false;
                    DGV_Customer.Columns["Party"].Visible = false;
                    DGV_Customer.Columns["City"].Visible = false;
                    DGV_Customer.Columns["CellNo"].Visible = false;
                    DGV_Customer.Columns["InvoiceNo"].Width = 150;
                }
                catch { }
                //if (checkBox1.Checked == true)
                //{
                //    cmb_billno.DataSource = drep;
                //    cmb_billno.DisplayMember = "InvoiceNo";
                //    cmb_billno.ValueMember = "InvoiceNo";
                //    cmb_billno.SelectedIndex = 0;
                //}
                bal = 0m;
                for (int i = 0; i < DGV_Customer.Rows.Count; i++)
                {
                    DGV_Customer.Rows[i].Cells["Balance"].ReadOnly = true;
                    DGV_Customer.Rows[i].Cells["Amount"].ReadOnly = true;
                    DGV_Customer.Rows[i].Cells["PaidAmt"].ReadOnly = true;
                    DGV_Customer.Rows[i].Cells["Date"].ReadOnly = true;
                    DGV_Customer.Rows[i].Cells["InvoiceNo"].ReadOnly = true;
                    DGV_Customer.Rows[i].Cells["DiffDays"].ReadOnly = true;
                    bal += decimal.Parse(DGV_Customer.Rows[i].Cells["Balance"].Value.ToString());
                }
                label2.Visible = false;
                label4.Text = "BALANCE : " + bal.ToString();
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
            id = 0;
            fetch_Vno();
            //fetch_combo();
            //cmb_city.Text = "";
            //cmb_name.Text = "";
            checkBox1.Checked = false;
            txt_RefNo.Text = "";
            txt_RecNo.Text = "";
            cmb_Bank.Text = "";
            cmb_billno.Text = "";
            cmb_ptype.Text = "";
            dateTimePicker1.Value = DateTime.Parse(DateTime.Now.ToString());
            //inc_date.Value = DateTime.Parse(DateTime.Now.ToString());
            txt_Amount.Text = "";
            txt_Disc.Text = "";
            cus_name.Focus();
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
        }

        public int payid=1;
        public string status = "";
        public string paymode = "";
        public bool load;
        private void CustomerMaster_Load(object sender, EventArgs e)
        {
            try
            {
                if (dbfunction.Whatsapp_doc == "Yes")
                {
                    comboBox1.Visible = true;
                    button12.Visible = true;
                }
                dbfunction.DGVStyle(DGV_Customer, "", "");
                dbfunction.DGVStyle(dataGridView1, "", "");
                DGV_Customer.ReadOnly = false;
                //radioSales.Checked = true;
                radioPending.Checked = true;
                fetch_combo();
                fetch_Vno();
                load = true;
                try
                {
                    DataTable dt = dbfunction.dt_rightsassign.Select("Menu='Payment_Rights'").CopyToDataTable();
                    if (dt.Rows.Count > 0)
                    {
                        checkBox1.Checked = true;
                        inc_date.Enabled = false;
                    }
                }
                catch { }
                for (int i = 0; i < dbfunction.dt_rightsassign.Rows.Count; i++)
                {
                    if (dbfunction.dt_rightsassign.Rows[i]["Menu"].ToString() == "Previous_Report Delete")
                    {
                        prev_delstatus = "Dont Delete";
                    }
                }
            }
            catch { }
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

        public void fetch_Vno()
        {
            try
            {
                int branch = int.Parse(cmb_Branch.SelectedValue.ToString());
                DataTable dt = dbfunction.getTable("pr_fetch_VNo '" + status.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "'");
                txt_Voucher.Text = dt.Rows[0][0].ToString();
            }
            catch { }
        }

        public void fetch_combo()
        {
            //try
            //{
            //    if (radioSales.Checked == true)
            //    {
            //        DataTable dt = dbfunction.getTable("select distinct cus_city from customer_master where cus_status='A'");
            //        cmb_city.DataSource = dt;
            //        cmb_city.DisplayMember = "cus_city";
            //        cmb_city.ValueMember = "cus_city";
            //        cmb_city.SelectedIndex = -1;
            //    }
            //    if (radioPurchase.Checked == true)
            //    {
            //        DataTable dt = dbfunction.getTable("select distinct sup_city from supplier_master where sup_status='A'");
            //        cmb_city.DataSource = dt;
            //        cmb_city.DisplayMember = "sup_city";
            //        cmb_city.ValueMember = "sup_city";
            //        cmb_city.SelectedIndex = -1;
            //    }
            //}
            //catch { }

            try
            {
                DataTable dt = dbfunction.getTable("select * from Bank_master where Bank_status='A'");
                cmb_Bank.DataSource = dt;
                cmb_Bank.DisplayMember = "Bank_Name";
                cmb_Bank.ValueMember = "Bank_ID";
                cmb_Bank.SelectedIndex = -1;
            }
            catch { }

            try
            {
                //DataTable dt = dbfunction.getTable("select DISTINCT Branch_subid,Branch_Name from Branch_master");//pr_fetch_combo_branch '" + dbfunction.rights + "','" + dbfunction.Branch + "'");
                cmb_Branch.DataSource = dbfunction.dt_subbranch;
                cmb_Branch.DisplayMember = "branch_code";
                cmb_Branch.ValueMember = "Branch_id";
                cmb_Branch.SelectedIndex = 0;
            }
            catch { }
            try
            {
                //DataTable dt = dbfunction.getTable("select * from payment_type where Pay_Status='A'");
                cmb_ptype.DataSource = dbfunction.dt_paymode.Select("Group='Payment Type'").CopyToDataTable(); ;
                cmb_ptype.DisplayMember = "Name";
                cmb_ptype.ValueMember = "Code";
                cmb_ptype.SelectedIndex = 0;
            }
            catch { }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            //if (radioSales.Checked == true)
            //{
            //    status = "S";
            //}
            //if (radioPurchase.Checked == true)
            //{
            //    status = "P";
            //}

            //fetch_combo();
            //fetch_customer();
            //fetch_Vno();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            checkBox1.Checked = false;
            //ExportToPdf();
            clear();
        }

        private void cmb_state_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //if (cmb_ptype.Text == "CASH")
                //{
                //    txt_RefNo.Enabled = false;
                //    cmb_Bank.Enabled = false;
                //}
                //else
                //{
                //    cmb_Bank.Enabled = true;
                //    txt_RefNo.Enabled = true;
                //}
                //dateTimePicker1.Enabled = false;
                //if (cmb_ptype.Text == "CHEQUE")
                {
                    dateTimePicker1.Enabled = true;
                }
            
            }
            catch (Exception xe) { }
        }

        string prev_delstatus = "Del";
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    if (prev_delstatus != "Del")
                    {
                        if ((DateTime.Now.ToString("yyyyMMdd")) != DateTime.Parse(dataGridView1.Rows[e.RowIndex].Cells["Date"].Value.ToString()).ToString("yyyyMMdd"))
                        {
                            MessageBox.Show("Sorry you dont Have Permission to Delete Previous Payments/Receipts", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            return;
                        }
                    }
                    DialogResult result = MessageBox.Show("Do You Want to Delete Payment Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("insert into Balance_Delete select '" + dbfunction.userid + "',getdate(),* from Balance where cb_id='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "' " +
                            "delete from balance where cb_id='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        //if (dataGridView1.Rows[e.RowIndex].Cells["Status"].Value.ToString() == "1")
                        //{
                            //DataTable dt = new DataTable();
                            //SqlConnection con = new SqlConnection(connectionstring);
                            //SqlCommand cmd = new SqlCommand("pr_delete_payment '" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "','" + dbfunction.userid + "','" + dbfunction.Acc_status + "','" + status.ToString() + "'", con);
                            //dbfunction.Query_Label = "pr_delete_payment";
                            //cmd.Connection.Open();
                            //SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                            //sqlDA.Fill(dt);
                            //cmd.Connection.Close();
                        //}
                        //if (dataGridView1.Rows[e.RowIndex].Cells["Status"].Value.ToString() == "2")
                        //{
                        //    DataTable dt = new DataTable();
                        //    SqlConnection con = new SqlConnection(connectionstring1);
                        //    SqlCommand cmd = new SqlCommand("pr_delete_payment '" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "','" + dbfunction.userid + "','" + dbfunction.Acc_status + "','" + status.ToString() + "'", con);
                        //    dbfunction.Query_Label = "pr_delete_payment";
                        //    cmd.Connection.Open();
                        //    SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                        //    sqlDA.Fill(dt);
                        //    cmd.Connection.Close();
                        //}

                        fetch_record();
                        fetch_paid();
                    }
                }
                if (e.ColumnIndex == 1)
                {
                    vno = dataGridView1.Rows[e.RowIndex].Cells["Voucher"].Value.ToString();
                    amt = decimal.Parse(dataGridView1.Rows[e.RowIndex].Cells["Amount"].Value.ToString()).ToString("0");
                    print_voucher();
                }
            }
            catch { }
        }

        private void cmb_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_record();
        }

        private void cmb_name_Enter(object sender, EventArgs e)
        {
            //fetch_customer();
        }

        //string status = "";
        public void fetch_customer()
        {
            try
            {
                //string Paidstatus = "";
                //DataTable dt = dbfunction.getTable("pr_fetch_payment_partyname '" + cmb_city.Text + "','" + status.ToString() + "','" + dbfunction.cusBranch + "'");
                //cus_name.DataSource = dt;
                //cus_name.DisplayMember = "Party";
                //cus_name.ValueMember = "ID";
                //cus_name.SelectedIndex = -1;

                //cus_name.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                //cus_name.AutoCompleteSource = AutoCompleteSource.CustomSource;
                //AutoCompleteStringCollection col = new AutoCompleteStringCollection();

                //for (int i = 0; i < dt.Rows.Count; i++)
                //{
                //    col.Add(dt.Rows[i]["Party"].ToString());
                //}
                //cus_name.AutoCompleteCustomSource = col;
            }
            catch { }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                //load_griddata();
                for (int i = 0; i < DGV_Customer.Rows.Count; i++)
                {
                    if (checkBox1.Checked == true)
                    {
                        DGV_Customer.Rows[i].Cells["Select"].Value = 1;
                    }
                    else
                    {
                        DGV_Customer.Rows[i].Cells["Select"].Value = 0;
                    }
                }
                //cmb_billno.Text = "";
                //if (checkBox1.Checked == true)
                //{
                //  //fetch_record();
                //    cmb_billno.DataSource = drep;
                //    cmb_billno.DisplayMember = "InvoiceNo";
                //    cmb_billno.ValueMember = "InvoiceNo";
                //    cmb_billno.SelectedIndex = 0;
                //}
                //else
                //{
                //    DataTable dt = dbfunction.getTable("select '' as cmb");
                //    cmb_billno.DataSource = dt;
                //    cmb_billno.DisplayMember = "cmb";
                //    cmb_billno.ValueMember = "cmb";
                //    cmb_billno.SelectedIndex = -1;

                    
                //}
            }
            catch { }
        }

        private void cmb_city_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_customer();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            fetch_paid();
        }

        public void fetch_paid()
        {
            try
            {
                int cusid = 0;
                DataTable dt = new DataTable();
                try
                {
                    cusid = int.Parse(cusid.ToString());
                }
                catch { }
                dt = dbfunction.getTable("pr_fetch_paid_report '" + cusid.ToString() + "','" + status.ToString() + "','" + fdt.Value.ToString("yyyyMMdd") + "','" + tdt.Value.ToString("yyyyMMdd") + "','','" + cmb_Branch.SelectedValue.ToString() + "'");
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["ID"].Visible = false;
                dataGridView1.Columns["Status"].Visible = false;
                dataGridView1.Columns[0].Width = 50;
                dataGridView1.Columns[1].Width = 50;
                dataGridView1.Columns["Party"].Width = 250;
                //dataGridView1.Columns["Branch"].Width = 250;
                decimal tot = 0m;
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    tot += decimal.Parse(dataGridView1.Rows[i].Cells["Amount"].Value.ToString());
                }
                label14.Text = "PAID AMOUNT : " + tot.ToString();
            }
            catch { }


            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_paid_report_datewise '" + cusid.ToString() + "','" + status.ToString() + "','" + fdt.Value.ToString("yyyyMMdd") + "','" + tdt.Value.ToString("yyyyMMdd") + "','" + dbfunction.Acc_status + "'");
                dataGridView3.DataSource = dt;
                dataGridView3.Columns["ID"].Visible = false;
                dataGridView3.Columns["Status"].Visible = false;
                decimal tot = 0m;
                for (int i = 0; i < dataGridView3.Rows.Count - 1; i++)
                {
                    tot += decimal.Parse(dataGridView3.Rows[i].Cells["Amount"].Value.ToString());
                }
                label21.Text = "PAID AMOUNT : " + tot.ToString();
            }
            catch { }
        }

        private void radioPending_CheckedChanged(object sender, EventArgs e)
        {
            fetch_record();
        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Delete Payment Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        if (dataGridView3.Rows[e.RowIndex].Cells["Status"].Value.ToString() == "1")
                        {
                            DataTable dt = new DataTable();
                            SqlConnection con = new SqlConnection(connectionstring);
                            SqlCommand cmd = new SqlCommand("pr_delete_payment_id '" + dataGridView3.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "','" + dbfunction.userid + "','" + dbfunction.Acc_status + "','" + status.ToString() + "'", con);
                            dbfunction.Query_Label = "pr_delete_payment_id";
                            cmd.Connection.Open();
                            SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                            sqlDA.Fill(dt);
                            cmd.Connection.Close();
                        }
                        if (dataGridView3.Rows[e.RowIndex].Cells["Status"].Value.ToString() == "2")
                        {
                            DataTable dt = new DataTable();
                            SqlConnection con = new SqlConnection(connectionstring1);
                            SqlCommand cmd = new SqlCommand("pr_delete_payment_id '" + dataGridView3.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "','" + dbfunction.userid + "','" + dbfunction.Acc_status + "','" + status.ToString() + "'", con);
                            dbfunction.Query_Label = "pr_delete_payment_id";
                            cmd.Connection.Open();
                            SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                            sqlDA.Fill(dt);
                            cmd.Connection.Close();
                        }

                        fetch_record();
                        fetch_paid();
                    }
                }
            }
            catch { }
        }

        private void dataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                try
                {
                    DataTable dt = dbfunction.getTable("pr_fetch_paid_report_billwise '" + cusid.ToString() + "','" + status.ToString() + "','" + DGV_Customer.Rows[e.RowIndex].Cells["InvoiceNo"].Value.ToString() + "','" + dbfunction.Acc_status + "'");
                    dataGridView3.DataSource = dt;
                    dataGridView3.Columns["ID"].Visible = false;
                    dataGridView3.Columns["Status"].Visible = false;
                    decimal tot = 0m;
                    for (int i = 0; i < dataGridView3.Rows.Count - 1; i++)
                    {
                        tot += decimal.Parse(dataGridView3.Rows[i].Cells["Amount"].Value.ToString());
                    }
                    label21.Text = "PAID AMOUNT : " + tot.ToString();
                }
                catch { }
            }
            catch { }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_paid_report_Recidwise '" + cusid.ToString() + "','" + status.ToString() + "','" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "','" + dbfunction.Acc_status + "'");
                dataGridView3.DataSource = dt;
                dataGridView3.Columns["ID"].Visible = false;
                dataGridView3.Columns["Status"].Visible = false;
                decimal tot = 0m;
                for (int i = 0; i < dataGridView3.Rows.Count - 1; i++)
                {
                    tot += decimal.Parse(dataGridView3.Rows[i].Cells["Amount"].Value.ToString());
                }
                label21.Text = "PAID AMOUNT : " + tot.ToString();
            }
            catch { }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                int branchid = 1;
                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                ReportData = dbfunction.getTable("pr_fetch_citywise_ledger '" + DateTime.Now.ToString("yyyyMMdd") + "','" + cmb_city.Text + "','" + status.ToString() + "','" + dbfunction.Acc_status + "','P','" + cus_name.Text + "'");
                oRpt = new Genuine_WS.Payment.Ledger_Report.City_Ledger_Balance_rpt();
                //oRpt.DataDefinition.FormulaFields["date"].Text = "'BALANCE LEDGER ON " + Tdate.Value.ToString("dd/MM/yyyy") + "'";
                DataTable dt = dbfunction.getTable("select * from Branch_master where Branch_id='" + branchid.ToString() + "'");
                oRpt.DataDefinition.FormulaFields["Branchname"].Text = "'" + dt.Rows[0]["branch_name"].ToString() + "'";
                //string cus = label3.Text + " " + cmb_name.Text;
                //oRpt.DataDefinition.FormulaFields["PartyName"].Text = "'" + cus.ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + dt.Rows[0]["branch_address1"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_City"].Text = "'" + dt.Rows[0]["branch_address2"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_GSTNo"].Text = "'" + dt.Rows[0]["branch_GSTNo"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_PhoneNo"].Text = "'" + dt.Rows[0]["branch_Phone2"].ToString() + "'";
                try
                {
                    ExportOptions exportOpts = new ExportOptions();
                    DiskFileDestinationOptions diskOpts = new DiskFileDestinationOptions();
                    oRpt.Database.Tables[0].SetDataSource(ReportData);
                    ExportOptions CrExportOptions = default(ExportOptions);
                    DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
                    PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
                    CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(dbfunction.FilePath_Print, "CityLedger.pdf");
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
                    MessageBox.Show("Error1 : " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error2 : " + ex.Message);
            }
        }

        string viewstatus = "";
        private void button5_Click(object sender, EventArgs e)
        {
            viewstatus = "V";
            fetch_partyledger();
        }
        public void fetch_partyledger()
        {
            try
            {
                int branchid = 1;
                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                //DialogResult result = MessageBox.Show("PDF Create and Save, If You Want Open Press YES", "Alcove", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
                //if (result == DialogResult.Yes)
                //{
                    ReportData = dbfunction.getTable("pr_fetch_party_wise_ledger '" + fdt.Value.ToString("yyyyMMdd") + "','" + tdt.Value.ToString("yyyyMMdd") + "','" + cusid.ToString() + "','" + status.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "'");
                //}
                //if (result == DialogResult.No)
                //{
                //    ReportData = dbfunction.getTable("pr_fetch_party_wise_ledger '" + fdt.Value.ToString("yyyyMMdd") + "','" + tdt.Value.ToString("yyyyMMdd") + "','" + cusid.ToString() + "','" + status.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "'");
                //}
                //if (result == DialogResult.Cancel)
                //{
                //    return;
                //}
                oRpt = new Genuine_WS.Payment.Ledger_Report.Partywise_Ledger_rpt();
                
                oRpt.DataDefinition.FormulaFields["Date"].Text = "'Period Between :(" + fdt.Value.ToString("dd/MM/yyyy") + " - " + tdt.Value.ToString("dd/MM/yyyy") + ")'";

                DataTable dt = dbfunction.getTable("select * from Branch_master where Branch_id='" + cmb_Branch.SelectedValue.ToString() + "'");
                //DataTable dt = dbfunction.getTable("pr_fetch_ledger_bal_branch '" + status.ToString() + "','" + cmb_name.SelectedValue.ToString() + "'");

                oRpt.DataDefinition.FormulaFields["Branch_Name"].Text = "'" + dt.Rows[0]["branch_Code"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_Phone"].Text = "'" + dt.Rows[0]["Branch_Phone1"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + dt.Rows[0]["Branch_Address1"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_Addr2"].Text = "'" + dt.Rows[0]["Branch_Address2"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_GSTIN"].Text = "'" + dt.Rows[0]["Branch_GSTNo"].ToString() + "'";
                string cus = cus_name.Text;
                oRpt.DataDefinition.FormulaFields["PartyName"].Text = "'" + ReportData.Rows[0]["Cus"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + dt.Rows[0]["branch_address1"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_City"].Text = "'" + dt.Rows[0]["branch_address2"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_GSTNo"].Text = "'" + dt.Rows[0]["branch_GSTNo"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_PhoneNo"].Text = "'" + dt.Rows[0]["branch_Phone2"].ToString() + "'";
                try
                {
                    ExportOptions exportOpts = new ExportOptions();
                    DiskFileDestinationOptions diskOpts = new DiskFileDestinationOptions();
                    oRpt.Database.Tables[0].SetDataSource(ReportData);
                    ExportOptions CrExportOptions = default(ExportOptions);
                    DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
                    PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
                    CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(dbfunction.FilePath_Print, "PartyLedger.pdf");
                    bill_loc=dbfunction.FilePath_Print+"PartyLedger.pdf";
                    CrExportOptions = oRpt.ExportOptions;
                    var _with1 = CrExportOptions;
                    _with1.ExportDestinationType = ExportDestinationType.DiskFile;
                    _with1.ExportFormatType = ExportFormatType.PortableDocFormat;
                    _with1.DestinationOptions = CrDiskFileDestinationOptions;
                    _with1.FormatOptions = CrFormatTypeOptions;
                    oRpt.Export();
                    {
                        if(viewstatus=="V")
                        {
                        System.Diagnostics.Process.Start(CrDiskFileDestinationOptions.DiskFileName);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error1 : " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error2 : " + ex.Message);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                int branchid = 1;
                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                ReportData = dbfunction.getTable("pay_cus_ledger_pdf '" + inc_date.Value.ToString("yyyyMMdd") + "','" + status.ToString() + "','P','" + cmb_Branch.SelectedValue.ToString() + "'");
                oRpt = new Genuine_WS.Payment.Ledger_Report.DayWise_Balance();
                //oRpt.DataDefinition.FormulaFields["date"].Text = "'BALANCE LEDGER ON " + Tdate.Value.ToString("dd/MM/yyyy") + "'";
                DataTable dt = dbfunction.getTable("select * from Branch_master where Branch_id='" + branchid.ToString() + "'");
                //oRpt.DataDefinition.FormulaFields["Branchname"].Text = "'" + dt.Rows[0]["branch_name"].ToString() + "'";
                //string cus = label3.Text + " " + cmb_name.Text;
                //oRpt.DataDefinition.FormulaFields["PartyName"].Text = "'" + cus.ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + dt.Rows[0]["branch_address1"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_City"].Text = "'" + dt.Rows[0]["branch_address2"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_GSTNo"].Text = "'" + dt.Rows[0]["branch_GSTNo"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_PhoneNo"].Text = "'" + dt.Rows[0]["branch_Phone2"].ToString() + "'";
                try
                {
                    ExportOptions exportOpts = new ExportOptions();
                    DiskFileDestinationOptions diskOpts = new DiskFileDestinationOptions();
                    oRpt.Database.Tables[0].SetDataSource(ReportData);
                    ExportOptions CrExportOptions = default(ExportOptions);
                    DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
                    PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
                    CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(dbfunction.FilePath_Print, "DayWiseLedger.pdf");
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
                    MessageBox.Show("Error1 : " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error2 : " + ex.Message);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            
        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void cmb_billno_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void cmb_Branch_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cusid > 0)
            {
                fetch_record();
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            viewstatus = "V";
            register_report();
        }
        public void register_report()
        {
            try
            {
                int branchid = 1;
                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                ReportData = dbfunction.getTable("pr_fetch_sales_register_report '" + fdt.Value.ToString("yyyyMMdd") + "','" + tdt.Value.ToString("yyyyMMdd") + "','" + cusid.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "'");
                oRpt = new Genuine_WS.Payment.Register();
                //DataTable dt = dbfunction.getTable("pr_fetch_sales_bill '" + FDate.Value.ToString("yyyyMMdd") + "'");
                //oRpt.Subreports[0].SetDataSource(dt);
                oRpt.DataDefinition.FormulaFields["date"].Text = "'Period Between :(" + fdt.Value.ToString("dd/MM/yyyy") + " - " + tdt.Value.ToString("dd/MM/yyyy") + ")'";
                //DataTable dt = dbfunction.getTable("select * from Branch_master where Branch_id='" + branchid.ToString() + "'");
                //oRpt.DataDefinition.FormulaFields["Branch_name"].Text = "'" + dt.Rows[0]["branch_name"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + dt.Rows[0]["branch_address1"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_City"].Text = "'" + dt.Rows[0]["branch_address2"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_GSTNo"].Text = "'" + dt.Rows[0]["branch_GSTNo"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_PhoneNo"].Text = "'" + dt.Rows[0]["branch_Phone2"].ToString() + "'";
                try
                {
                    ExportOptions exportOpts = new ExportOptions();
                    DiskFileDestinationOptions diskOpts = new DiskFileDestinationOptions();
                    oRpt.Database.Tables[0].SetDataSource(ReportData);
                    ExportOptions CrExportOptions = default(ExportOptions);
                    DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
                    PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
                    CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(dbfunction.FilePath_Print, "Register_Report.pdf");
                     bill_loc=dbfunction.FilePath_Print+"Register_Report.pdf";
                    CrExportOptions = oRpt.ExportOptions;
                    var _with1 = CrExportOptions;
                    _with1.ExportDestinationType = ExportDestinationType.DiskFile;
                    _with1.ExportFormatType = ExportFormatType.PortableDocFormat;
                    _with1.DestinationOptions = CrDiskFileDestinationOptions;
                    _with1.FormatOptions = CrFormatTypeOptions;
                    oRpt.Export();
                    if(viewstatus=="V")
                    {
                    DialogResult result = MessageBox.Show("PDF Create and Save, If You Want Open Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(CrDiskFileDestinationOptions.DiskFileName);
                    }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error1 : " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error2 : " + ex.Message);
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cus_name_TextChanged(object sender, EventArgs e)
        {
            try
            {
                fetch_customer(status);
                if (cus_name.Text == "" || cus_name.Text == "+" || cus_name.Text == "-")
                {
                    //panel4.Visible = true;
                    (DGV_Customer.DataSource as DataTable).DefaultView.RowFilter = "Party like '@'";
                    //DGV_Customer.Visible = false;
                }
                else
                {
                    DGV_Customer.Visible = true;
                    DGV_Customer.BringToFront();
                    (DGV_Customer.DataSource as DataTable).DefaultView.RowFilter = "Party like '" + cus_name.Text + "%' or ContactNo like '" + cus_name.Text + "%'";
                }
            }
            catch { }
        }
        public void fetch_customer(string Status)
        {
            try
            {
                DataTable dt = new DataTable();
                if (Status == "D")
                {
                    dt = dbfunction.dt_party;
                }
                else
                {
                    dt = dbfunction.dt_party.Select("payStatus='" + Status.ToString() + "' or paystatus='B'").CopyToDataTable(); //dbfunction.getTable("pr_fetch_partyname_sales_combo '" + Status.ToString() + "','" + dbfunction.cusBranch + "','" + cmb_Route.Text + "'");
                }
                DGV_Customer.DataSource = dt;
                //dbfunction.DGVStyle(DGV_Customer, "2");
                DGV_Customer.Columns["ID"].Visible = false;
                DGV_Customer.Columns[0].Visible = false;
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
                DGV_Customer.Columns["Party"].Visible = true;
                DGV_Customer.Columns["City"].Visible = true;
                DGV_Customer.Columns["CellNo"].Visible = true;
            
            }
            catch { }
        }

        private void cmb_billno_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        string party_cellno = "";
        private void cus_name_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Down)
                {
                    try
                    {
                        if (DGV_Customer.Rows.Count >= 1)
                        {
                            DGV_Customer.CurrentCell = DGV_Customer.Rows[DGV_Customer.SelectedRows[0].Index + 1].Cells[2];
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
                            DGV_Customer.CurrentCell = DGV_Customer.Rows[DGV_Customer.SelectedRows[0].Index - 1].Cells[2];
                        }
                    }
                    catch (Exception ex)
                    { }
                }
                if (e.KeyCode == Keys.Enter)
                {
                    cusid = int.Parse(DGV_Customer.SelectedRows[0].Cells["ID"].Value.ToString());
                    cusstatus = DGV_Customer.SelectedRows[0].Cells["PayStatus"].Value.ToString();
                    party_cellno = DGV_Customer.SelectedRows[0].Cells["ContactNo"].Value.ToString();
                    cus_name.Text = DGV_Customer.SelectedRows[0].Cells["Party"].Value.ToString();
                    //fetch_paid();
                    fetch_record();
                }
            }
            catch { }
        }
        string cusstatus = "";

        private void cus_name_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void button16_Click(object sender, EventArgs e)
        {
             ReportDocument oRpt = new ReportDocument();
             oRpt = new Genuine_WS.Payment.Balance_Ledger();
             //DataTable dt = dbfunction.getTable("select * from Branch_master where Branch_id='" + branchid.ToString() + "'");
             DataTable dt = dbfunction.dt_allbranch.Select("Branch_id=" + cmb_Branch.SelectedValue.ToString() + "").CopyToDataTable();
             oRpt.DataDefinition.FormulaFields["branch_name"].Text = "'" + dt.Rows[0]["branch_name"].ToString() + "'";
             oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + dt.Rows[0]["branch_address1"].ToString() + "'";
             oRpt.DataDefinition.FormulaFields["Branch_PhoneNo"].Text = "'" + dt.Rows[0]["branch_Phone2"].ToString() + "'";
             dbfunction.pdf_rpt("Balance Ledger", drep, oRpt, dbfunction.FilePath_Print, "V");
        }

        private void button11_Click(object sender, EventArgs e)
        {
            ReportDocument oRpt = new ReportDocument();
            oRpt = new Genuine_WS.Payment.Balance_Ledger_Duewise();
            //DataTable dt = dbfunction.getTable("select * from Branch_master where Branch_id='" + branchid.ToString() + "'");
            DataTable dt = dbfunction.dt_allbranch.Select("Branch_id=" + cmb_Branch.SelectedValue.ToString() + "").CopyToDataTable();
            oRpt.DataDefinition.FormulaFields["branch_name"].Text = "'" + dt.Rows[0]["branch_name"].ToString() + "'";
            oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + dt.Rows[0]["branch_address1"].ToString() + "'";
            oRpt.DataDefinition.FormulaFields["Branch_PhoneNo"].Text = "'" + dt.Rows[0]["branch_Phone2"].ToString() + "'";
            dbfunction.pdf_rpt("Due-Ledger", drep, oRpt, dbfunction.FilePath_Print, "V");
        }

        private void txt_Amount_TextChanged(object sender, EventArgs e)
        {
            try
            { 
            
            }
            catch { }
        }

        string bill_loc = "";
        private void button12_Click(object sender, EventArgs e)
        {
            try
            {
                if (party_cellno != "")
                {
                    viewstatus = "";
                    if (comboBox1.Text == "Party Ledger")
                    {
                        fetch_partyledger();
                    }
                    else
                    {
                        register_report();
                    }
                    WebClient client = new WebClient();
                    client.Credentials = new NetworkCredential(dbfunction.F_User_ID, dbfunction.F_Password);
                    string filename = dbfunction.RemoveSpecialCharacters(cus_name.Text) + ".pdf";
                    client.UploadFile(dbfunction.F_Ftp_URL + filename.ToString(), @"" + bill_loc);//dbfunction.RemoveSpecialCharacters(Bill_No.Text) 
                    string Link = dbfunction.F_Http_URL + dbfunction.RemoveSpecialCharacters(cus_name.Text) + ".pdf";
                    //string Contact_No = "6381168345";
                    string message = cmb_Branch.Text + " \n Dear Customer " + cus_name.Text + " Your Balance Report See the Report: \n" + Link
                        + "&phone=+91" + party_cellno.ToString();

                    System.Diagnostics.Process.Start("https://api.whatsapp.com/send?text=" + message.ToString());
                }
            }
            catch { }
        }
    }
}

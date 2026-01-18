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

namespace Genuine_WS.Payment
{
    public partial class Credit_Note : Form
    {
        public Credit_Note()
        {
            InitializeComponent();
        }

        int id = 0;
        public static String connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
        public static String connectionstring1 = System.Configuration.ConfigurationSettings.AppSettings["ConStr1"];
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    if (cmb_name.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid Party Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        cmb_name.Focus();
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
                        if (txt_Disc.Text == "")
                        {
                            txt_Disc.Text = "0";
                        }
                        int bankid = 0;
                        SqlConnection con = new SqlConnection(connectionstring);
                        try
                        {
                            try
                            {
                                bankid = int.Parse(cmb_Bank.SelectedValue.ToString());
                            }
                            catch { }
                            string billtype = "S";
                            if(radioSales.Checked==true)
                            {
                                billtype = "S";
                            }
                            if (radioPurchase.Checked == true)
                            {
                                billtype = "P";
                            }
                            con.Open();
                            SqlCommand cmd = new SqlCommand();
                            cmd.Connection = con;
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.CommandText = "pr_insert_Balance";
                            cmd.Parameters.Add("@CB_Cusid", SqlDbType.Int).Value = cmb_name.SelectedValue.ToString();
                            cmd.Parameters.Add("@CB_Billno", SqlDbType.VarChar).Value = cmb_billno.Text;
                            string acc = "1";
                            dateTimePicker2.Value = DateTime.Parse(DateTime.Now.ToString());
                            //if (checkBox1.Checked == true)
                            //{
                            //    acc = dataGridView2.SelectedRows[0].Cells["AccID"].Value.ToString();
                            //    dateTimePicker2.Value = DateTime.Parse(dataGridView2.SelectedRows[0].Cells["Date"].Value.ToString());
                            //}

                            string billdt = "";
                            try
                            {
                                if (checkBox1.Checked == true)
                                {
                                    acc = dataGridView2.SelectedRows[0].Cells["AccID"].Value.ToString();
                                    billdt = dataGridView2.SelectedRows[0].Cells["Date"].Value.ToString();
                                    dateTimePicker2.Value = DateTime.Parse(dataGridView2.SelectedRows[0].Cells["Date"].Value.ToString());
                                }
                                else
                                {

                                }
                            }
                            catch { }
                            cmd.Parameters.Add("@CB_BillDate", SqlDbType.VarChar).Value = dateTimePicker2.Value.ToString("yyyyMMdd");//billdt.ToString();// dataGridView2.SelectedRows[0].Cells["AccID"].Value.ToString();
                            cmd.Parameters.Add("@CB_Branch", SqlDbType.Int).Value = cmb_Branch.SelectedValue.ToString();
                            cmd.Parameters.Add("@CB_TType", SqlDbType.VarChar).Value = "PAYMENT-"+CN.ToString();
                            cmd.Parameters.Add("@CB_Date", SqlDbType.DateTime).Value = inc_date.Value;
                            cmd.Parameters.Add("@CB_AmountIN", SqlDbType.Decimal).Value = "0";
                            cmd.Parameters.Add("@CB_AmountOUT", SqlDbType.Decimal).Value = txt_Amount.Text;
                            cmd.Parameters.Add("@CB_Disc", SqlDbType.Decimal).Value = txt_Disc.Text;
                            cmd.Parameters.Add("@CB_Status", SqlDbType.VarChar).Value = billtype.ToString();
                            cmd.Parameters.Add("@CB_PType", SqlDbType.VarChar).Value = cmb_ptype.Text.ToString();
                            cmd.Parameters.Add("@CB_RefNo", SqlDbType.VarChar).Value = txt_RefNo.Text;
                            cmd.Parameters.Add("@CB_Remarks", SqlDbType.VarChar).Value = txt_RecNo.Text;
                            cmd.Parameters.Add("@CB_CDate", SqlDbType.DateTime).Value = dateTimePicker1.Value;
                            cmd.Parameters.Add("@CB_User", SqlDbType.Int).Value = dbfunction.userid;
                            cmd.Parameters.Add("@CB_RcdStatus", SqlDbType.VarChar).Value = "P";
                            cmd.Parameters.Add("@CB_Bankid", SqlDbType.Int).Value = bankid.ToString();
                            cmd.Parameters.Add("@CB_Voucher", SqlDbType.VarChar).Value = txt_Voucher.Text;
                           
                            cmd.Parameters.Add("@CB_ACc", SqlDbType.Int).Value = acc.ToString();
                            cmd.Parameters.Add("@CB_GenNo", SqlDbType.VarChar).Value = txt_Voucher.Text;
                            cmd.ExecuteNonQuery();
                            cmd.Connection.Close();

                           // cmd.Connection.Open();
                           // cmd.CommandText = "pr_insert_payment";
                           // dbfunction.Query_Label = "pr_insert_payment";
                           // cmd.Parameters.Add("@Pay_recno", SqlDbType.VarChar).Value = txt_RecNo.Text;
                           // cmd.Parameters.Add("@Pay_csid", SqlDbType.Int).Value = cmb_name.SelectedValue.ToString();
                           // cmd.Parameters.Add("@Pay_billno", SqlDbType.VarChar).Value = cmb_billno.Text;
                           // string acc = "1";
                           // dateTimePicker2.Value = DateTime.Parse(DateTime.Now.ToString());
                           // if (checkBox1.Checked == true)
                           // {
                           //     acc = dataGridView2.SelectedRows[0].Cells["AccID"].Value.ToString();
                           //     dateTimePicker2.Value = DateTime.Parse(dataGridView2.SelectedRows[0].Cells["Date"].Value.ToString());
                           // }
                           // cmd.Parameters.Add("@Pay_acc", SqlDbType.Int).Value = acc.ToString();// dataGridView2.SelectedRows[0].Cells["AccID"].Value.ToString();
                           // cmd.Parameters.Add("@Pay_amt", SqlDbType.Decimal).Value = txt_Amount.Text;
                           // cmd.Parameters.Add("@Pay_disc", SqlDbType.Decimal).Value = txt_Disc.Text;
                           // cmd.Parameters.Add("@Pay_date", SqlDbType.DateTime).Value = inc_date.Value;
                           // cmd.Parameters.Add("@Pay_type", SqlDbType.VarChar).Value = cmb_ptype.Text;
                           // cmd.Parameters.Add("@Pay_refno", SqlDbType.VarChar).Value = txt_RefNo.Text;
                           // cmd.Parameters.Add("@Pay_Btype", SqlDbType.VarChar).Value = billtype.ToString();
                           // cmd.Parameters.Add("@Pay_bankid", SqlDbType.Int).Value = bankid.ToString();
                           // cmd.Parameters.Add("@Pay_bankname", SqlDbType.VarChar).Value = cmb_Bank.Text;
                           // cmd.Parameters.Add("@Pay_user", SqlDbType.Int).Value = dbfunction.userid;
                           // cmd.Parameters.Add("@Pay_rcd_status", SqlDbType.VarChar).Value = "P";
                           // cmd.Parameters.Add("@Pay_chequrdt", SqlDbType.DateTime).Value = dateTimePicker1.Value;
                           // cmd.Parameters.Add("@status", SqlDbType.VarChar).Value = dbfunction.Acc_status;
                           // cmd.Parameters.Add("@Pay_billdate", SqlDbType.VarChar).Value = dateTimePicker2.Value.ToString("yyyyMMdd");
                           //cmd.ExecuteNonQuery();
                           // cmd.Connection.Close();
                            if (id == 0)
                            {
                                MessageBox.Show(cmb_name.Text + " Details Saved Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show(cmb_name.Text + " Details Updated Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                int amount = int.Parse(amt.ToString());
                oRpt.DataDefinition.FormulaFields["amount_words"].Text = "'Indian Rupees " + NumbersToWords(amount) + "'";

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

        public void fetch_record()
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
                DataTable dt = new DataTable();
                try
                {
                    SqlConnection con = new SqlConnection(connectionstring);
                    //SqlCommand cmd = new SqlCommand("pr_fetch_balance_ledger '" + cmb_name.SelectedValue.ToString() + "','"+status.ToString()+"','A','"+Paidstatus.ToString()+"'", con);
                    SqlCommand cmd = new SqlCommand("pr_fetch_billwise_balance '" + cmb_name.SelectedValue.ToString() + "','" + DateTime.Now.ToString("yyyyMMdd") + "','" + status.ToString() + "','" + Paidstatus.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "'", con);
                    dbfunction.Query_Label = "pr_fetch_billwise_balance";
                    cmd.Connection.Open();
                    SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                    sqlDA.Fill(dt);
                    cmd.Connection.Close();
                }
                catch 
                {
                    //SqlConnection con = new SqlConnection(connectionstring);
                    //SqlCommand cmd = new SqlCommand("pr_fetch_balance_ledger '" + cmb_name.SelectedValue.ToString() + "','" + status.ToString() + "','S','" + Paidstatus.ToString() + "'", con);
                    //dbfunction.Query_Label = "pr_fetch_balance_ledger";
                    //cmd.Connection.Open();
                    //SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                    //sqlDA.Fill(dt);
                    //cmd.Connection.Close();
                }
                dataGridView2.DataSource = dt;
                //dataGridView2.Columns["AccID"].Visible = false;
                
                if (checkBox1.Checked == true)
                {
                    cmb_billno.DataSource = dt;
                    cmb_billno.DisplayMember = "InvoiceNo";
                    cmb_billno.ValueMember = "InvoiceNo";
                    cmb_billno.SelectedIndex = 0;
                }
                decimal bal = 0m;
                for (int i = 0; i < dataGridView2.Rows.Count - 1; i++)
                {
                    bal += decimal.Parse(dataGridView2.Rows[i].Cells["Balance"].Value.ToString());
                }
                label4.Text = "BALANCE : "+bal.ToString();
            }
            catch { }
            fetch_paid();
            fetch_Vno(); 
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
            txt_RefNo.Text = "";
            txt_RecNo.Text = "";
            cmb_Bank.Text = "";
            cmb_billno.Text = "";
            checkBox1.Checked = false;
            cmb_ptype.Text = "";
            dateTimePicker1.Value = DateTime.Parse(DateTime.Now.ToString());
            //inc_date.Value = DateTime.Parse(DateTime.Now.ToString());
            txt_Amount.Text = "";
            txt_Disc.Text = "";
            cmb_name.Focus();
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

        private void CustomerMaster_Load(object sender, EventArgs e)
        {
            radioSales.Checked = true;
            radioPending.Checked = true;
            //fetch_Vno();
            fetch_combo();
        }

        public void fetch_Vno()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_VNo_Creditnote '" + CN.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "'");
                txt_Voucher.Text = dt.Rows[0][0].ToString();
            }
            catch { }
        }

        public void fetch_combo()
        {
            try
            {
                if (radioSales.Checked == true)
                {
                    DataTable dt = dbfunction.getTable("select distinct cus_city from customer_master where cus_status='A'");
                    cmb_city.DataSource = dt;
                    cmb_city.DisplayMember = "cus_city";
                    cmb_city.ValueMember = "cus_city";
                    cmb_city.SelectedIndex = -1;
                }
                if (radioPurchase.Checked == true)
                {
                    DataTable dt = dbfunction.getTable("select distinct sup_city from supplier_master where sup_status='A'");
                    cmb_city.DataSource = dt;
                    cmb_city.DisplayMember = "sup_city";
                    cmb_city.ValueMember = "sup_city";
                    cmb_city.SelectedIndex = -1;
                }
            }
            catch { }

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
                DataTable dt = dbfunction.getTable("select * from Branch_master");//pr_fetch_combo_branch '" + dbfunction.rights + "','" + dbfunction.Branch + "'");
                cmb_Branch.DataSource = dt;
                cmb_Branch.DisplayMember = "branch_name";
                cmb_Branch.ValueMember = "branch_ID";
                cmb_Branch.SelectedIndex = 0;
            }
            catch { }
        }

        string CN = "";
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioSales.Checked == true)
            {
                status = "S";
                CN = "CN";
            }
            if (radioPurchase.Checked == true)
            {
                status = "P";
                CN = "DN";
            }

            fetch_combo();
            fetch_customer();
            fetch_Vno();
            //fetch_record();
        }

        private void button2_Click(object sender, EventArgs e)
        {//ExportToPdf();
            clear();
        }

        private void cmb_state_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmb_ptype.Text == "CASH")
                {
                    txt_RefNo.Enabled = false;
                    cmb_Bank.Enabled = false;
                }
                else
                {
                    cmb_Bank.Enabled = true;
                    txt_RefNo.Enabled = true;
                }
                dateTimePicker1.Enabled = false;
                if (cmb_ptype.Text == "CHEQUE")
                {
                    dateTimePicker1.Enabled = true;
                }
            
            }
            catch (Exception xe) { }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Delete Payment Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        //if (dataGridView1.Rows[e.RowIndex].Cells["Status"].Value.ToString() == "1")
                        //{
                            DataTable dt = new DataTable();
                            SqlConnection con = new SqlConnection(connectionstring);
                            SqlCommand cmd = new SqlCommand("pr_delete_payment '" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "','" + dbfunction.userid + "','" + dbfunction.Acc_status + "','" + status.ToString() + "'", con);
                            dbfunction.Query_Label = "pr_delete_payment";
                            cmd.Connection.Open();
                            SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                            sqlDA.Fill(dt);
                            cmd.Connection.Close();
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

        string status = "";
        public void fetch_customer()
        {
            try
            {
                string Paidstatus = "";
                DataTable dt = dbfunction.getTable("pr_fetch_payment_partyname '" + cmb_city.Text + "','" + status.ToString() + "'");
                cmb_name.DataSource = dt;
                cmb_name.DisplayMember = "Party";
                cmb_name.ValueMember = "ID";
                cmb_name.SelectedIndex = -1;

                cmb_name.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cmb_name.AutoCompleteSource = AutoCompleteSource.CustomSource;
                AutoCompleteStringCollection col = new AutoCompleteStringCollection();

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    col.Add(dt.Rows[i]["Party"].ToString());
                }
                cmb_name.AutoCompleteCustomSource = col;
            }
            catch { }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                cmb_billno.Text = "";
                if (checkBox1.Checked == true)
                {
                  fetch_record();
                }
                else
                {
                    DataTable dt = dbfunction.getTable("select '' as cmb");
                    cmb_billno.DataSource = dt;
                    cmb_billno.DisplayMember = "cmb";
                    cmb_billno.ValueMember = "cmb";
                    cmb_billno.SelectedIndex = -1;

                    
                }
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
                DataTable dt = dbfunction.getTable("pr_fetch_paid_report '" + cmb_name.SelectedValue.ToString() + "','" + status.ToString() + "','" + fdt.Value.ToString("yyyyMMdd") + "','" + tdt.Value.ToString("yyyyMMdd") + "','-" + CN.ToString() + "'");
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["ID"].Visible = false;
                dataGridView1.Columns["Status"].Visible = false;
                dataGridView1.Columns[0].Width = 50;
                dataGridView1.Columns[1].Width = 50;
                dataGridView1.Columns["Party"].Width = 200;
                dataGridView1.Columns["Branch"].Width = 200;
                decimal tot = 0m;
                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                    tot += decimal.Parse(dataGridView1.Rows[i].Cells["Amount"].Value.ToString());
                }
                label14.Text = "PAID AMOUNT : " + tot.ToString();
            }
            catch { }


            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_paid_report_datewise '" + cmb_name.SelectedValue.ToString() + "','" + status.ToString() + "','" + fdt.Value.ToString("yyyyMMdd") + "','" + tdt.Value.ToString("yyyyMMdd") + "','" + dbfunction.Acc_status + "'");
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
                    DataTable dt = dbfunction.getTable("pr_fetch_paid_report_billwise '" + cmb_name.SelectedValue.ToString() + "','" + status.ToString() + "','" + dataGridView2.Rows[e.RowIndex].Cells["InvoiceNo"].Value.ToString() + "','" + dbfunction.Acc_status + "'");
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
                DataTable dt = dbfunction.getTable("pr_fetch_paid_report_Recidwise '" + cmb_name.SelectedValue.ToString() + "','" + status.ToString() + "','" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "','" + dbfunction.Acc_status + "'");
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
                ReportData = dbfunction.getTable("pr_fetch_citywise_ledger '" + DateTime.Now.ToString("yyyyMMdd") + "','" + cmb_city.Text + "','" + status.ToString() + "','" + dbfunction.Acc_status + "','P','" + cmb_name.Text + "'");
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

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                int branchid = 1;
                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                DialogResult result = MessageBox.Show("PDF Create and Save, If You Want Open Press YES", "Alcove", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
                if (result == DialogResult.Yes)
                {
                    ReportData = dbfunction.getTable("pr_fetch_party_wise_ledger '" + fdt.Value.ToString("yyyyMMdd") + "','" + tdt.Value.ToString("yyyyMMdd") + "','" + cmb_name.SelectedValue.ToString() + "','" + status.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "'");
                }
                if (result == DialogResult.No)
                {
                    ReportData = dbfunction.getTable("pr_fetch_party_wise_ledger '" + fdt.Value.ToString("yyyyMMdd") + "','" + tdt.Value.ToString("yyyyMMdd") + "','" + cmb_name.SelectedValue.ToString() + "','" + status.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "'");
                }
                if (result == DialogResult.Cancel)
                {
                    return;
                }
                oRpt = new Genuine_WS.Payment.Ledger_Report.Partywise_Ledger_rpt();
                
                oRpt.DataDefinition.FormulaFields["Date"].Text = "'Period Between :(" + fdt.Value.ToString("dd/MM/yyyy") + " - " + tdt.Value.ToString("dd/MM/yyyy") + ")'";

                DataTable dt = dbfunction.getTable("select * from Branch_master where Branch_id='" + cmb_Branch.SelectedValue.ToString() + "'");
                //DataTable dt = dbfunction.getTable("pr_fetch_ledger_bal_branch '" + status.ToString() + "','" + cmb_name.SelectedValue.ToString() + "'");

                oRpt.DataDefinition.FormulaFields["Branch_Name"].Text = "'" + dt.Rows[0]["branch_Code"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_Phone"].Text = "'" + dt.Rows[0]["Branch_Phone1"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + dt.Rows[0]["Branch_Address1"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_Addr2"].Text = "'" + dt.Rows[0]["Branch_Address2"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_GSTIN"].Text = "'" + dt.Rows[0]["Branch_GSTNo"].ToString() + "'";
                string cus = cmb_name.Text;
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
                    CrExportOptions = oRpt.ExportOptions;
                    var _with1 = CrExportOptions;
                    _with1.ExportDestinationType = ExportDestinationType.DiskFile;
                    _with1.ExportFormatType = ExportFormatType.PortableDocFormat;
                    _with1.DestinationOptions = CrDiskFileDestinationOptions;
                    _with1.FormatOptions = CrFormatTypeOptions;
                    oRpt.Export();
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
            fetch_record();
        }
    }
}

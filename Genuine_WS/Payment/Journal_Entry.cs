using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.Data.SqlClient;

namespace Genuine_WS.Payment
{
    public partial class Journal_Entry : Form
    {
        public Journal_Entry()
        {
            InitializeComponent();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            try
            {
                decimal bal = 0m;
                try
                {
                    bal = decimal.Parse(textBox2.Text);
                }
                catch { }
                if (bal > 0)
                {
                    MessageBox.Show("Please Close the Journal Entry and Continue", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                this.Close();
            }
            catch { } 
        }

        private void cus_name_TextChanged(object sender, EventArgs e)
        {
            try
            {
                fetch_customer("S");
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
                    dt = dbfunction.dt_party.Select("payStatus='"+Status.ToString()+"' or paystatus='B'").CopyToDataTable(); //dbfunction.getTable("pr_fetch_partyname_sales_combo '" + Status.ToString() + "','" + dbfunction.cusBranch + "','" + cmb_Route.Text + "'");
                }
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
                DGV_Customer.Columns["Party"].Visible = true;
                DGV_Customer.Columns["City"].Visible = true;
                DGV_Customer.Columns["CellNo"].Visible = true;

            }
            catch { }
        }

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
                if (e.KeyCode == Keys.Enter)
                {
                    cusid = int.Parse(DGV_Customer.SelectedRows[0].Cells["ID"].Value.ToString());
                    cusstatus = DGV_Customer.SelectedRows[0].Cells["PayStatus"].Value.ToString();
                    cus_name.Text = DGV_Customer.SelectedRows[0].Cells["Party"].Value.ToString();
                    //fetch_paid();
                    fetch_record(cusid);
                }
            }
            catch { }
        }
        int cusid = 0;
        string cusstatus = "";

        public void fetch_history()
        {
            try
            {
                DataTable dt = dbfunction.getTable("SELECT cb_id as ID,(case when cb_ttype='PAYMENT JOURNAL' then 'By ' else 'To ' end) +cus_name as Particulars,"+
                    "(case when cb_ttype='PAYMENT JOURNAL' then convert(varchar,CB_AmountOUT+CB_AmountIN) else '' end) as Debit," +
                    "(case when cb_ttype='PAYMENT JOURNAL' then '' else convert(varchar,CB_AmountOUT+CB_AmountIN) end) as Credit " +
                    "FROM balance left outer join Customer_Master on cus_id=CB_Cusid where CB_Voucher='" +
                    txt_Voucher.Text + "' and cb_ttype like 'PAYMENT JOURNAL%'");
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["ID"].Visible = false;
                dataGridView1.Columns[0].Width = 50;
                decimal debit = 0m;
                decimal credit = 0m;
                try
                {
                    for (int i = 0; i < dataGridView1.Rows.Count; i++)
                    {
                        try
                        {
                            debit += decimal.Parse(dataGridView1.Rows[i].Cells["Debit"].Value.ToString());
                        }
                        catch { }
                        try
                        {
                            credit += decimal.Parse(dataGridView1.Rows[i].Cells["Credit"].Value.ToString());
                        }
                        catch { }
                    }
                    txt_IN.Text = debit.ToString();
                    textBox1.Text = credit.ToString();
                    textBox2.Text = (debit-credit).ToString();
                }
                catch { }
            }
            catch { }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                if (sup_name.Text == "")
                {
                    MessageBox.Show("Please Enter Valid Party Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    sup_name.Focus();
                    return;
                }
                if (sup_amt.Text == "")
                {
                    MessageBox.Show("Please Enter Valid Amount", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    sup_amt.Focus();
                    return;
                }
                try
                {
                    amtin = 0;
                    amtout = decimal.Parse(sup_amt.Text);
                    //if (supstatus == "B")
                    //{
                    //    amtin = decimal.Parse(sup_amt.Text);
                    //    amtout = 0;
                    //}
                }
                catch { }
                ins("PAYMENT JOURNAL TO", supstatus, supid);
                supid = 0;
                sup_name.Text = "";
                sup_amt.Text = "";
            }
            else
            {
                MessageBox.Show("Sorry Enter Valid Journal Entry to Continue");
            }
        }
        DataTable drep = new DataTable();
        public void fetch_record(int cus_id)
        {
            if (load == true && cus_id > 0)
            {
                try
                {
                    string Paidstatus = "P";
                    drep = dbfunction.getTable("pr_fetch_billwise_balance '" + cus_id.ToString() + "','" + DateTime.Now.ToString("yyyyMMdd") + "','" + cusstatus.ToString() + "','" + Paidstatus.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "'");
                    DGV_Customer.DataSource = drep;
                    try
                    {
                        DGV_Customer.Columns["AccID"].Visible = false;
                        DGV_Customer.Columns["Party"].Visible = false;
                        DGV_Customer.Columns["City"].Visible = false;
                        DGV_Customer.Columns["CellNo"].Visible = false;
                        DGV_Customer.Columns["InvoiceNo"].Width = 150;
                    }
                    catch { }
                    if (checkBox1.Checked == true)
                    {
                        cmb_billno.DataSource = drep;
                        cmb_billno.DisplayMember = "InvoiceNo";
                        cmb_billno.ValueMember = "InvoiceNo";
                        cmb_billno.SelectedIndex = 0;
                    }
                    decimal bal = 0m;
                    for (int i = 0; i < DGV_Customer.Rows.Count; i++)
                    {
                        bal += decimal.Parse(DGV_Customer.Rows[i].Cells["Balance"].Value.ToString());
                    }
                    //label2.Visible = false;
                    gitLabel14.Text = "BALANCE : " + bal.ToString();
                    if (bal == 0)
                    {
                        DataTable dt = dbfunction.getTable("select isnull(sum(CB_AmountOUT-CB_AmountIN),0) from balance where CB_Branch='" + cmb_Branch.SelectedValue.ToString()
                            + "' and CB_Cusid='" + cusid.ToString() + "'");
                        if (decimal.Parse(dt.Rows[0][0].ToString()) > 0)
                        {
                            gitLabel14.Text = "Advance : " + dt.Rows[0][0].ToString();
                            //label2.Visible = true;
                        }
                    }
                }
                catch { }
                //fetch_paid();
                //fetch_Vno();
            }
        }

        public bool load;
        private void Journal_Entry_Load(object sender, EventArgs e)
        {
            try
            {
                dbfunction.DGVStyle(DGV_Customer, "", "");
                dbfunction.DGVStyle(dataGridView1, "", "");
                dbfunction.DGVStyle(dataGridView2, "", "");
                fetch_combo();
                fetch_Vno();
                load = true;
                fetch_history();
                FETCH_REPORT();
                DataTable dt = dbfunction.dt_rightsassign.Select("Menu='Payment_Rights'").CopyToDataTable();
                if (dt.Rows.Count > 0)
                {
                    checkBox1.Checked = true;
                    inc_date.Enabled = false;
                }
            }
            catch { }
        }

        public void fetch_combo()
        {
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

        public void fetch_Vno()
        {
            try
            {
                int branch = int.Parse(cmb_Branch.SelectedValue.ToString());
                DataTable dt = dbfunction.getTable("select 'J'+CONVERT(varchar,'" + cmb_Branch.SelectedValue.ToString() + "')+'/'+convert(varchar,isnull(max(convert(int,substring(CB_Voucher,4,100))),0)+1) from balance where CB_TType='PAYMENT JOURNAL' and CB_Branch='" + cmb_Branch.SelectedValue.ToString() + "'");
                txt_Voucher.Text = dt.Rows[0][0].ToString();
            }
            catch { }
        }

        private void Journal_Entry_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
        }

        string status = "S";
        public int payid = 1;
        public static String connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
        public static String connectionstring1 = System.Configuration.ConfigurationSettings.AppSettings["ConStr1"];
        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                if (cus_name.Text == "")
                {
                    MessageBox.Show("Please Enter Valid Party Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    cus_name.Focus();
                    return;
                }
                if (txt_Amount.Text == "")
                {
                    MessageBox.Show("Please Enter Valid Amount", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txt_Amount.Focus();
                    return;
                }
                try
                {
                    amtin = 0;
                    amtout = decimal.Parse(txt_Amount.Text);
                    //if (cusstatus == "B" && payid == 1)
                    //{
                    //    amtin = decimal.Parse(txt_Amount.Text);
                    //    amtout = 0;
                    //}
                }
                catch { }
                ins("PAYMENT JOURNAL", cusstatus, cusid);
            }
            else
            {
                MessageBox.Show("Sorry Enter Valid Journal Entry to Continue");
            }
        }
        decimal amtin = 0m;
        decimal amtout = 0m;
        public void ins(string type,string party_status,int partyid)
        {
            try
            {
                try
                {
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


                            con.Open();
                            SqlCommand cmd = new SqlCommand();
                            cmd.Connection = con;
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.CommandText = "pr_insert_Balance";
                            cmd.Parameters.Add("@CB_Cusid", SqlDbType.Int).Value = partyid.ToString();
                            cmd.Parameters.Add("@CB_Billno", SqlDbType.VarChar).Value = cmb_billno.Text;
                            string acc = "1";
                            dateTimePicker2.Value = DateTime.Parse(DateTime.Now.ToString());

                            string billdt = "";
                            try
                            {
                                if (checkBox1.Checked == true)
                                {
                                    acc = DGV_Customer.SelectedRows[0].Cells["AccID"].Value.ToString();
                                    billdt = DGV_Customer.SelectedRows[0].Cells["Date"].Value.ToString();
                                    dateTimePicker2.Value = DateTime.Parse(DGV_Customer.SelectedRows[0].Cells["Date"].Value.ToString());
                                }
                                else
                                {

                                }
                            }
                            catch { }
                            cmd.Parameters.Add("@CB_BillDate", SqlDbType.VarChar).Value = dateTimePicker2.Value.ToString("yyyyMMdd");//billdt.ToString();// dataGridView2.SelectedRows[0].Cells["AccID"].Value.ToString();
                            cmd.Parameters.Add("@CB_Branch", SqlDbType.Int).Value = cmb_Branch.SelectedValue.ToString();
                            cmd.Parameters.Add("@CB_TType", SqlDbType.VarChar).Value =type.ToString();
                            cmd.Parameters.Add("@CB_Date", SqlDbType.DateTime).Value = inc_date.Value;
                            cmd.Parameters.Add("@CB_AmountIN", SqlDbType.Decimal).Value = amtin.ToString();
                            cmd.Parameters.Add("@CB_AmountOUT", SqlDbType.Decimal).Value = amtout.ToString();
                            cmd.Parameters.Add("@CB_Disc", SqlDbType.Decimal).Value = txt_Disc.Text;
                            cmd.Parameters.Add("@CB_Status", SqlDbType.VarChar).Value = party_status.ToString();
                            cmd.Parameters.Add("@CB_PType", SqlDbType.VarChar).Value = cmb_ptype.Text.ToString();
                            cmd.Parameters.Add("@CB_RefNo", SqlDbType.VarChar).Value = txt_RefNo.Text;
                            cmd.Parameters.Add("@CB_Remarks", SqlDbType.VarChar).Value = txt_RecNo.Text;
                            cmd.Parameters.Add("@CB_CDate", SqlDbType.DateTime).Value = dateTimePicker1.Value;
                            cmd.Parameters.Add("@CB_User", SqlDbType.Int).Value = dbfunction.userid;
                            cmd.Parameters.Add("@CB_RcdStatus", SqlDbType.VarChar).Value = "P";
                            cmd.Parameters.Add("@CB_Bankid", SqlDbType.Int).Value = bankid.ToString();
                            cmd.Parameters.Add("@CB_Voucher", SqlDbType.VarChar).Value = txt_Voucher.Text;
                            cmd.Parameters.Add("@CB_ACc", SqlDbType.Int).Value = acc.ToString();
                            cmd.Parameters.Add("@CB_UniqueNo", SqlDbType.VarChar).Value = txt_Voucher.Text;
                            cmd.Parameters.Add("@CB_PCash", SqlDbType.VarChar).Value = "0";
                            cmd.Parameters.Add("@CB_credittype", SqlDbType.VarChar).Value = payid.ToString();
                            cmd.ExecuteNonQuery();
                            cmd.Connection.Close();
                            MessageBox.Show(cus_name.Text + " Details Saved Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            vno = txt_Voucher.Text;
                            //amt = decimal.Parse(txt_Amount.Text).ToString("0");
                            //print_voucher();
                            fetch_record(partyid);
                            fetch_history();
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

        public void clear()
        {
            txt_Amount.Text = "";
            txt_Disc.Text = "";
            sup_name.Focus();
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

        private void sup_name_TextChanged(object sender, EventArgs e)
        {
            try
            {
                fetch_customer("P");
                if (sup_name.Text == "" || sup_name.Text == "+" || sup_name.Text == "-")
                {
                    //panel4.Visible = true;
                    (DGV_Customer.DataSource as DataTable).DefaultView.RowFilter = "Party like '@'";
                    //DGV_Customer.Visible = false;
                }
                else
                {
                    DGV_Customer.Visible = true;
                    DGV_Customer.BringToFront();
                    (DGV_Customer.DataSource as DataTable).DefaultView.RowFilter = "Party like '" + sup_name.Text + "%' or ContactNo like '" + sup_name.Text + "%'";
                }
            }
            catch { }
        }

        private void sup_name_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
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
                if (e.KeyCode == Keys.Enter)
                {
                    supid = int.Parse(DGV_Customer.SelectedRows[0].Cells["ID"].Value.ToString());
                    supstatus = DGV_Customer.SelectedRows[0].Cells["PayStatus"].Value.ToString();
                    sup_name.Text = DGV_Customer.SelectedRows[0].Cells["Party"].Value.ToString();
                    //fetch_paid();
                    fetch_record(supid);
                }
            }
            catch { }
        }
        int supid = 0;
        string supstatus = "";

        private void dateTimePicker3_ValueChanged(object sender, EventArgs e)
        {
            FETCH_REPORT();
        }

        public void FETCH_REPORT()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_journal_entries '" + dateTimePicker3.Value.ToString("yyyyMMdd") + "','" + dateTimePicker4.Value.ToString("yyyyMMdd") + "'");
                dataGridView2.DataSource = dt;
                dataGridView2.Columns[0].Width = 50;
                textBox5.Text = dt.Compute("Sum(Debit)", "").ToString();
                textBox4.Text = dt.Compute("Sum(Credit)", "").ToString();
                textBox3.Text = dt.Compute("Sum(Balance)", "").ToString();

            }
            catch { }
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
                        dbfunction.getTable("insert into Balance_Delete select '" + dbfunction.userid + "',getdate(),* from Balance where cb_id='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "' " +
                            "delete from balance where cb_id='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        fetch_history();
                    }
                }
            }
            catch { }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            { 
             DialogResult result = MessageBox.Show("Do You Want to Edit Payment Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
             if (result == DialogResult.Yes)
             {
                 txt_Voucher.Text = dataGridView2.Rows[e.RowIndex].Cells["Voucher"].Value.ToString();
                 fetch_history();
             }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            fetch_Vno();
            fetch_history();
            FETCH_REPORT();
        }

        private void Journal_Entry_FormClosing(object sender, FormClosingEventArgs e)
        {
            
        }
    }
}

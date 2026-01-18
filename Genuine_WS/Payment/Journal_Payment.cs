using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using System.Data.SqlClient;

namespace Genuine_WS.Payment
{
    public partial class Journal_Payment : Form
    {
        public Journal_Payment()
        {
            InitializeComponent();
            tabControl1.Appearance = TabAppearance.FlatButtons;
            tabControl1.ItemSize = new Size(0, 1);
            tabControl1.SizeMode = TabSizeMode.Fixed;
        }


        private DataGridViewNumericTextBoxColumn SNo = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn je_id = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn je_cusid = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn je_balance = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn je_type = new DataGridViewNumericTextBoxColumn();
        private DataGridViewTextBoxColumn je_party = new DataGridViewTextBoxColumn();
        private DataGridViewTextBoxColumn je_tstatus = new DataGridViewTextBoxColumn();
        private DataGridViewNumericTextBoxColumn je_credit = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn je_debit = new DataGridViewNumericTextBoxColumn();
        private DataGridViewButtonColumn del = new DataGridViewButtonColumn();
        public void get_Grid()
        {
            Dgv1.DgvSeleDisp = new DataGridView();


            {
                var withBlock = del;
                withBlock.DataPropertyName = "del";
                withBlock.Name = "del";
                withBlock.HeaderText = "Del";
                withBlock.Width = 30;

                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            {
                var withBlock = SNo;
                withBlock.DataPropertyName = "SNo";
                withBlock.Name = "SNo";
                withBlock.HeaderText = "#";
                withBlock.Width = 30;
                withBlock.ReadOnly = false;

                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                //withBlock.ValueType = typeof(System.Double);
                //withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                //withBlock.DefaultCellStyle.Format = "#########";
                //withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }
            {
                var withBlock = je_type;
                withBlock.DataPropertyName = "je_type";
                withBlock.Name = "je_type";
                withBlock.HeaderText = "Type";
                withBlock.Width = 250;
                withBlock.ReadOnly = true;

                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }


            {
                var withBlock = je_id;
                withBlock.DataPropertyName = "je_id";
                withBlock.Name = "je_id";
                withBlock.HeaderText = "je_id";
                withBlock.Width = 40;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                //withBlock.ValueType = typeof(System.Double);
                //withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                //withBlock.DefaultCellStyle.Format = "#########";
                //withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = je_cusid;
                withBlock.DataPropertyName = "je_cusid";
                withBlock.Name = "je_cusid";
                withBlock.HeaderText = "je_cusid";
                withBlock.Width = 40;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                //withBlock.ValueType = typeof(System.Double);
                //withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                //withBlock.DefaultCellStyle.Format = "#########";
                //withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = je_party;
                withBlock.DataPropertyName = "je_party";
                withBlock.Name = "je_party";
                withBlock.HeaderText = "Party Name";
                withBlock.Width = 250;
                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }
            {
                var withBlock = je_balance;
                withBlock.DataPropertyName = "je_balance";
                withBlock.Name = "je_balance";
                withBlock.HeaderText = "Balance";
                withBlock.Width = 100;
                withBlock.ReadOnly = true;

                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            {
                var withBlock = je_credit;
                withBlock.DataPropertyName = "je_credit";
                withBlock.Name = "je_credit";
                withBlock.HeaderText = "Credit";
                withBlock.Width = 100;
                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                //withBlock.ValueType = typeof(System.Double);
                //withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                //withBlock.DefaultCellStyle.Format = "##,##,##,###";
                //withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = je_debit;
                withBlock.DataPropertyName = "je_debit";
                withBlock.Name = "je_debit";
                withBlock.HeaderText = "Debit";
                withBlock.Width = 100;
                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                //withBlock.ValueType = typeof(System.Double);
                //withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                //withBlock.DefaultCellStyle.Format = "##,##,##,###";
                //withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = je_tstatus;
                withBlock.DataPropertyName = "je_tstatus";
                withBlock.Name = "je_tstatus";
                withBlock.HeaderText = "je_tstatus";
                withBlock.Width = 100;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
            }

            {
                var withBlock = Dgv1;
                Dgv1.ColumnHeadersDefaultCellStyle.ForeColor = Color.WhiteSmoke;//System.Drawing.SystemColors.GrayText;
                Dgv1.ColumnHeadersDefaultCellStyle.BackColor = Color.RoyalBlue;
                withBlock.Rows.Clear();
                withBlock.Columns.Clear();
                withBlock.AutoGenerateColumns = false;
                //withBlock.Columns.Add(del);

                withBlock.Columns.Add(SNo);
                //withBlock.Columns.Add(je_id);
                withBlock.Columns.Add(je_cusid);
                withBlock.Columns.Add(je_type);
                withBlock.Columns.Add(je_party);
                withBlock.Columns.Add(je_balance);
                withBlock.Columns.Add(je_credit);
                withBlock.Columns.Add(je_debit);
                withBlock.Columns.Add(je_tstatus);

            }
        }

        public void fetch_Vno()
        {
            try
            {
                int branch = int.Parse(cmb_Branch.SelectedValue.ToString());
                DataTable dt = dbfunction.getTable("select 'J'+CONVERT(varchar,'" + cmb_Branch.SelectedValue.ToString() + "')+'/'+convert(varchar,isnull(max(convert(int,substring(CB_Voucher,4,100))),0)+1) from balance where CB_TType like 'PAYMENT JOURNAL%' and CB_Branch='" + cmb_Branch.SelectedValue.ToString() + "'");
                txt_Voucher.Text = dt.Rows[0][0].ToString();
            }
            catch { }
        }
        private void Journal_Payment_Load(object sender, EventArgs e)
        {
             dbfunction.DGVStyle(dataGridView2, "", "");
            get_Grid();
            fetch_combo();
            //fetch_Vno();
            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_Branch_subid '" + dbfunction.Branch + "'");
                cmb_branch_rpt.DataSource = dbfunction.dt_subbranch;
                cmb_branch_rpt.DisplayMember = "Branch_Code";
                cmb_branch_rpt.ValueMember = "Branch_ID";
                cmb_branch_rpt.SelectedIndex = 0;
            }
            catch { }
            //Dgv1.ReadOnly = false;
            //Dgv1.SelectionMode = DataGridViewSelectionMode.CellSelect;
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
                //DataTable dt = dbfunction.getTable("select * from payment_type where Pay_Status='A'");
                cmb_ptype.DataSource = dbfunction.dt_paymode.Select("Group='Payment Type'").CopyToDataTable(); ;
                cmb_ptype.DisplayMember = "Name";
                cmb_ptype.ValueMember = "Code";
                cmb_ptype.SelectedIndex = 0;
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
        }

        private void Dgv1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            //using (SolidBrush b = new SolidBrush(Dgv1.RowHeadersDefaultCellStyle.ForeColor))
            //{
            //    e.Graphics.DrawString((e.RowIndex + 1).ToString(), e.InheritedRowStyle.Font, b, e.RowBounds.Location.X + 10, e.RowBounds.Location.Y + 4);
            //}
        }

        string paystatus = "";
        DataTable dcus = new DataTable();
        private void Dgv1_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            try
            {
                if (Dgv1.CurrentCell.ColumnIndex <= 5)
                {
                    TextBox txtUserName = (TextBox)e.Control;
                    txtUserName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    txtUserName.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    AutoCompleteStringCollection col = new AutoCompleteStringCollection();
                    paystatus = "paystatus='B' or ";
                  int index = Dgv1.CurrentRow.Index;
                  if (index!=0)
                    {
                        paystatus = "paystatus='P'";
                    }
                    else
                    {
                        paystatus = "paystatus='S'";
                    }
                    dcus = dbfunction.dt_party.Select(paystatus).CopyToDataTable();
                    for (int i = 0; i < dcus.Rows.Count; i++)
                    {
                        col.Add(dcus.Rows[i]["Party"].ToString());
                    }
                    txtUserName.AutoCompleteCustomSource = col;
                }
            }
            catch { }
        }

        private void Dgv1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                calc();
            }
            catch { }
        }
        public void calc()
        {
            try
            {
                decimal credit = 0m;
                decimal debit = 0m;
                for (int i = 0; i < Dgv1.Rows.Count - 1; i++)
                {
                    Dgv1.Rows[i].Cells["SNo"].Value = (i + 1).ToString();
                    try
                    {
                        credit += decimal.Parse(Dgv1.Rows[i].Cells["je_credit"].Value.ToString());
                        if (decimal.Parse(Dgv1.Rows[i].Cells["je_credit"].Value.ToString())>0)
                        {
                            Dgv1.Rows[i].Cells["je_type"].Value = "By";
                        }
                    }
                    catch { }
                    try
                    {
                        debit += decimal.Parse(Dgv1.Rows[i].Cells["je_debit"].Value.ToString());
                        Dgv1.Rows[i].Cells["je_type"].Value = "To";
                    }
                    catch { }
                }
                txt_credit.Text = credit.ToString("0.00");
                txt_Debit.Text = debit.ToString("0.00");
                Net_Amt.Text = (credit - debit).ToString("0.00");
            }
            catch { }
            //if (e.ColumnIndex == 3)
            //{
            //    Dgv1.Rows[e.RowIndex].Cells["je_credit"].Value = "0";
            //    Dgv1.Rows[e.RowIndex].Cells["je_debit"].Value = "0";
            //    Dgv1.Rows[e.RowIndex].Cells["SNo"].Value = "1";
            //    Dgv1.Rows[e.RowIndex].Cells["je_id"].Value = "0";
            //}
        }
        int index_ = 0;
       
        private void Dgv1_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                index_ = e.RowIndex;
                if (e.ColumnIndex == 0)
                {
                    SendKeys.Send("{Tab}");
                }
                if (e.ColumnIndex == 4)
                {
                    try
                    {
                        DataTable dt = dcus.Select("Party='" + Dgv1.Rows[e.RowIndex].Cells["je_party"].Value.ToString() + "'").CopyToDataTable();
                        Dgv1.Rows[e.RowIndex].Cells["je_cusid"].Value = dt.Rows[0]["ID"].ToString();
                        Dgv1.Rows[e.RowIndex].Cells["je_tstatus"].Value = dt.Rows[0]["paystatus"].ToString();

                        dt = dbfunction.getTable("select isnull(sum(CB_AmountIN-CB_AmountOUT-CB_Disc),0) as Bal from Balance where CB_Cusid='" + dt.Rows[0]["ID"].ToString()
                            + "' and CB_RcdStatus='B'");
                        Dgv1.Rows[e.RowIndex].Cells["je_balance"].Value = dt.Rows[0]["Bal"].ToString();
                    }
                    catch
                    {
                        Dgv1.CurrentCell = Dgv1.Rows[e.RowIndex].Cells[4];
                    }
                    //Dgv1.Rows[e.RowIndex].Cells["je_credit"].Value
                }
                calc();
            }
            catch { }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            int error = 0;
            try
            {
                if (txt_Voucher.Text == "")
                {
                    fetch_Vno();
                }
                else
                {
                    dbfunction.getTable("delete from balance where CB_TType like 'PAYMENT JOURNAL%' and CB_UniqueNo='" + txt_Voucher.Text + "'");
                }
                for (int i = 0; i < Dgv1.Rows.Count - 1; i++)
                {
                    try
                    {
                        amtout = 0;
                        try
                        {
                            amtout = decimal.Parse(Dgv1.Rows[i].Cells["je_credit"].Value.ToString());
                        }
                        catch
                        {
                        }
                        if (amtout == 0)
                        {
                            amtout = decimal.Parse(Dgv1.Rows[i].Cells["je_debit"].Value.ToString());
                        }
                        ins("PAYMENT JOURNAL " + Dgv1.Rows[i].Cells["je_type"].Value.ToString(), Dgv1.Rows[i].Cells["je_tstatus"].Value.ToString(), int.Parse(Dgv1.Rows[i].Cells["je_cusid"].Value.ToString()));
                    }
                    catch 
                    { 
                        error += 1; 
                    }
                }
                if (error == 0)
                {
                    MessageBox.Show("Journal Entry Saved Successfully", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Dgv1.Rows.Clear();
                    txt_Voucher.Text = "";
                    //fetch_Vno();
                    fetch_combo();
                    calc();
                }
            }
            catch { }
        }

        decimal amtin = 0m;
        decimal amtout = 0m;
        public void ins(string type, string party_status, int partyid)
        {
            try
            {
                try
                {
                    {

                        int bankid = 0;
                        SqlConnection con = new SqlConnection(dbfunction.connection);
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
                            cmd.Parameters.Add("@CB_Billno", SqlDbType.VarChar).Value = "";
                            cmd.Parameters.Add("@CB_BillDate", SqlDbType.VarChar).Value = DateTime.Now.ToString("yyyyMMdd");//billdt.ToString();// dataGridView2.SelectedRows[0].Cells["AccID"].Value.ToString();
                            cmd.Parameters.Add("@CB_Branch", SqlDbType.Int).Value = cmb_Branch.SelectedValue.ToString();
                            cmd.Parameters.Add("@CB_TType", SqlDbType.VarChar).Value = type.ToString();
                            cmd.Parameters.Add("@CB_Date", SqlDbType.DateTime).Value = inc_date.Value;
                            cmd.Parameters.Add("@CB_AmountIN", SqlDbType.Decimal).Value = "0";
                            cmd.Parameters.Add("@CB_AmountOUT", SqlDbType.Decimal).Value = amtout.ToString();
                            cmd.Parameters.Add("@CB_Disc", SqlDbType.Decimal).Value = "0";
                            cmd.Parameters.Add("@CB_Status", SqlDbType.VarChar).Value = party_status.ToString();
                            cmd.Parameters.Add("@CB_PType", SqlDbType.VarChar).Value = cmb_ptype.Text.ToString();
                            cmd.Parameters.Add("@CB_RefNo", SqlDbType.VarChar).Value = txt_RefNo.Text;
                            cmd.Parameters.Add("@CB_Remarks", SqlDbType.VarChar).Value = "";
                            cmd.Parameters.Add("@CB_CDate", SqlDbType.DateTime).Value = DateTime.Now; 
                            cmd.Parameters.Add("@CB_User", SqlDbType.Int).Value = dbfunction.userid;
                            cmd.Parameters.Add("@CB_RcdStatus", SqlDbType.VarChar).Value = "P";
                            try
                            {
                                bankid = int.Parse(cmb_Bank.SelectedValue.ToString());
                            }
                            catch { }
                            cmd.Parameters.Add("@CB_Bankid", SqlDbType.Int).Value = bankid.ToString();
                            cmd.Parameters.Add("@CB_Voucher", SqlDbType.VarChar).Value = txt_Voucher.Text;
                            cmd.Parameters.Add("@CB_ACc", SqlDbType.Int).Value = "1";
                            cmd.Parameters.Add("@CB_UniqueNo", SqlDbType.VarChar).Value = txt_Voucher.Text;
                            cmd.Parameters.Add("@CB_PCash", SqlDbType.VarChar).Value = "0";
                            cmd.Parameters.Add("@CB_credittype", SqlDbType.VarChar).Value = 1;
                            cmd.Parameters.Add("@CB_accounts", SqlDbType.VarChar).Value = cmb_accounts.SelectedValue.ToString();
                            cmd.ExecuteNonQuery();
                            cmd.Connection.Close();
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

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (txt_Voucher.Text == "")
            { 
            
            }
        }

        int sno = 0;
        private void Dgv1_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                //if (e.KeyCode == Keys.Delete)
                //{
                //    DialogResult Dr = MessageBox.Show("Are you sure want to Delete ", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                //    if (Dr == DialogResult.OK)
                //    {
                //        for (int i = 0; i < Dgv1.SelectedRows.Count; i++)
                //        {
                //            Dgv1.Rows.RemoveAt(Dgv1.SelectedRows[i].Index);
                //            sno -= 1;
                //        }
                //    }
                //    calc();
                //}
            }
            catch { }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }

        private void button19_Click(object sender, EventArgs e)
        {
            fetch_history();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;
            fetch_history();
        }

        public void fetch_history()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_journal_entries '" + Fromdate.Value.ToString("yyyyMMdd") + "','" +
                    Todate.Value.ToString("yyyyMMdd") + "','" + cmb_branch_rpt.SelectedValue.ToString() + "'");
                dataGridView2.DataSource = dt;
                dataGridView2.Columns[0].Width = 50;
                dataGridView2.Columns[1].Width = 50;
                label6.Text = "Total Debit : " + dt.Compute("Sum(Debit)", "").ToString();
                label7.Text = "Total Credit : "+dt.Compute("Sum(Credit)", "").ToString();
                label3.Text = dt.Compute("Sum(Balance)", "").ToString();
            }
            catch { }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    DataTable dt = dbfunction.getTable("select REPLACE(CB_TType,'PAYMENT JOURNAL ','') as type,* from balance left outer join Customer_Master on cus_id=CB_Cusid where cb_voucher='" + dataGridView2.Rows[e.RowIndex].Cells["Voucher"].Value.ToString()
                        + "' and CB_TType like 'PAYMENT JOURNAL%'");
                    if (dt.Rows.Count > 0)
                    {
                        tabControl1.SelectedIndex = 0;
                        txt_Voucher.Text = dt.Rows[0]["cb_voucher"].ToString();
                        cmb_Branch.Text = cmb_branch_rpt.Text;
                        inc_date.Value = DateTime.Parse(dt.Rows[0]["cb_date"].ToString());
                        cmb_ptype.Text = dt.Rows[0]["cb_ptype"].ToString();
                        txt_RefNo.Text = dt.Rows[0]["cb_refno"].ToString();
                        try
                        {
                            cmb_Bank.SelectedValue = int.Parse(dt.Rows[0]["cb_bankid"].ToString());
                        }
                        catch { }
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            Dgv1.Rows.Add();
                            Dgv1["SNo", i].Value = i + 1;
                            Dgv1["je_cusid", i].Value = dt.Rows[i]["cb_cusid"].ToString();
                            Dgv1["je_type", i].Value = dt.Rows[i]["type"].ToString();
                            Dgv1["je_party", i].Value = dt.Rows[i]["cus_name"].ToString();
                            Dgv1["je_balance", i].Value = "";
                            if (dt.Rows[i]["type"].ToString() == "By")
                            {
                                Dgv1["je_credit", i].Value = dt.Rows[i]["cb_amountout"].ToString();
                            }
                            else
                            {
                                Dgv1["je_debit", i].Value = dt.Rows[i]["cb_amountout"].ToString();
                            }
                            Dgv1["je_tstatus", i].Value = dt.Rows[i]["cus_pstatus"].ToString();
                        }
                        calc();
                    }
                }
                if (e.ColumnIndex == 1)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Delete Journal Entry Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("delete from balance where CB_TType like 'PAYMENT JOURNAL%' and CB_Voucher='" + dataGridView2.Rows[e.RowIndex].Cells["Voucher"].Value.ToString() + "'");
                        fetch_history();
                    }
                }
            }
            catch { }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Do You Want to Delete Journal Entry Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (result == DialogResult.Yes)
                {
                    dbfunction.getTable("delete from balance where CB_TType like 'PAYMENT JOURNAL%' and CB_Voucher='" + txt_Voucher.Text + "'");
                    fetch_history();
                }
            }
            catch { }
        }
    }
}

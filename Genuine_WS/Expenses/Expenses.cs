using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
//using System.Threading.Tasks;
using System.Windows.Forms;

namespace Genuine_WS.Expenses
{
    public partial class Expenses : Form
    {
        public Expenses()
        {
            InitializeComponent();
        }

        private void Expenses_Load(object sender, EventArgs e)
        {
            dbfunction.DGVStyle(dataGridView1, "", "");
            fetch_branch();
            fetch_voucher();
            fetch_group(); 
            fetch_paymode();
            fetch_record();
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
        }

        public void fetch_bank()
        {
            try
            {
                DataTable dt = dbfunction.dt_bank.Select("Status='A' and Branchid='" + cmb_Branch.SelectedValue.ToString() + "'").CopyToDataTable();//dbfunction.getTable("select Bank_id as ID,Bank_code as Name from Bank_master where Bank_status='A' and bank_branchid='" + cmb_Branch.SelectedValue.ToString() + "'");
                cmb_bank.DataSource = dt;
                cmb_bank.DisplayMember = "BankName";
                cmb_bank.ValueMember = "ID";
                cmb_bank.SelectedIndex = -1;
            }
            catch { }
        }

        public void fetch_voucher()
        {
            try
            {
                string exptype = "";
                if (comboBox1.Text == "EXPENSES")
                {
                    exptype = "OUT";
                }
                else
                {
                    exptype = "IN";
                }
                DataTable dcode = dbfunction.dt_allbranch.Select("Branch_id='" + cmb_Branch.SelectedValue.ToString() + "'").CopyToDataTable();
                DataTable dt = dbfunction.getTable("pr_fetch_Expense_voucherNo '" + exptype.ToString() + "','"+cmb_Branch.SelectedValue.ToString()
                    +"','"+dcode.Rows[0]["Branch_billcode"].ToString()+"'");
                OC_Voucher.Text = dt.Rows[0][0].ToString();
                oc_uniqueno.Text = dt.Rows[0][1].ToString();
            }
            catch { }
        }

        public void fetch_group()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select EM_name,EM_ID from Expenses_Master where EM_Status='A'");
                Ex_Group.DataSource = dt;
                Ex_Group.DisplayMember = "EM_name";
                Ex_Group.ValueMember = "EM_ID";
                Ex_Group.SelectedIndex = -1;
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.getTable("select distinct oc_receiver from Other_Collections");
                EX_VReceiverName.DataSource = dt;
                EX_VReceiverName.DisplayMember = "oc_receiver";
                EX_VReceiverName.ValueMember = "oc_receiver";
                EX_VReceiverName.SelectedIndex = -1;
            }
            catch { }
        }

        public void fetch_paymode()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("select * from payment_type where Pay_Status='A'");
                EX_vPayMode.DataSource = dbfunction.dt_paymode.Select("Group='Payment Type'").CopyToDataTable(); ;
                EX_vPayMode.DisplayMember = "Name";
                EX_vPayMode.ValueMember = "Code";
                EX_vPayMode.SelectedIndex = 0;
            }
            catch { }

            //try
            //{
            //    DataTable dt = dbfunction.getTable("Select * from bank_master where bank_status='A'");
            //    cmb_bank.DataSource = dt;
            //    cmb_bank.DisplayMember = "Bank_Name";
            //    cmb_bank.ValueMember = "Bank_id";
            //    cmb_bank.SelectedIndex = -1;
            //}
            //catch { }
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                string exptype = "";
                if (comboBox1.Text == "EXPENSES")
                {
                    exptype = "OUT";
                }
                else
                {
                    exptype = "IN";
                }
                int bankid = 0;
                try
                {
                    bankid = int.Parse(cmb_bank.SelectedValue.ToString());
                }
                catch { }
                dbfunction.getTable("pr_insert_other_collection '" + id.ToString() + "','" + txt_Exp.Text + "','" + EX_nAmount.Text + "','" +
                    EX_dExpenseDate.Value.ToString("yyyyMMdd") + "','" + Ex_Group.Text + "','" + exptype.ToString() + "','" + EX_vPayMode.Text
                    + "','" + OC_Voucher.Text + "','" + EX_vChequeNo.Text + "','" + EX_dChequeDate.Value.ToString("yyyyMMdd") + "','" + EX_VReceiverName.Text
                    + "','" + cmb_bank.Text + "','" + bankid.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "','" + oc_uniqueno.Text + "','"+
                    cmb_accounts.SelectedValue.ToString()+"'");
                fetch_record();
                MessageBox.Show(comboBox1.Text + " Details saved successfully", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                clear();
            }
            catch { }
        }
        int id = 0;

        public void clear()
        {
            try
            {
                id = 0;
                Ex_Group.Text = "";
                txt_Exp.Text = "";
                EX_nAmount.Text = "";
                fetch_paymode();
                EX_VReceiverName.Text = "";
                EX_vChequeNo.Text = "";
                fetch_voucher();
            }
            catch { }
        }

        public void fetch_record()
        {
            try
            { 
             string exptype = "";
                if (comboBox1.Text == "EXPENSES")
                {
                    exptype = "OUT";
                }
                else
                {
                    exptype = "IN";
                }
                //DataTable dt = dbfunction.getTable("pr_fetch_other_collections '" + EX_dExpenseDate.Value.ToString("yyyyMMdd") + "','" +
                //    EX_dExpenseDate.Value.ToString("yyyyMMdd") + "','" + exptype.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "'");
                DataTable dt = dbfunction.getTable("select oc_iid as ID,oc_voucher as VoucherNo,oc_Group as [Group],oc_name as Name,oc_amount as Amount," +
                    "oc_paymode as PayMode,oc_bank as Bank,oc_receiver as Receiver from other_collections where convert(varchar,oc_date,112)='" +
                    EX_dExpenseDate.Value.ToString("yyyyMMdd") + "' and oc_type='" + exptype.ToString() + "' and oc_branch='" + cmb_Branch.SelectedValue.ToString() + "'");
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["ID"].Visible = false;
                calc();
            }
            catch { }
        }

        public void calc()
        {
            try
            {
                decimal tot = 0m;
                for(int i=0;i<dataGridView1.Rows.Count;i++)
                {
                    tot += decimal.Parse(dataGridView1.Rows[i].Cells["Amount"].Value.ToString());
                }
                vinLabel5.Text = "TOTAL AMOUNT : " + tot.ToString("0.00");
            }
            catch { }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_record();
        }

        private void EX_dExpenseDate_ValueChanged(object sender, EventArgs e)
        {
            fetch_record();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from other_collections where oc_iid='" + dataGridView1.SelectedRows[0].Cells["ID"].Value.ToString() + "'");
                if (dt.Rows.Count > 0)
                {
                    id = int.Parse(dt.Rows[0]["oc_iid"].ToString());
                    Ex_Group.Text = dt.Rows[0]["oc_Group"].ToString();
                    EX_nAmount.Text = dt.Rows[0]["oc_amount"].ToString();
                    EX_vChequeNo.Text = dt.Rows[0]["oc_chequeno"].ToString();
                    EX_vPayMode.Text = dt.Rows[0]["oc_paymode"].ToString();
                    EX_VReceiverName.Text = dt.Rows[0]["oc_Receiver"].ToString();
                    EX_dExpenseDate.Text = dt.Rows[0]["oc_date"].ToString();
                    EX_dChequeDate.Text = dt.Rows[0]["oc_chequedt"].ToString();
                    cmb_bank.Text = dt.Rows[0]["oc_bank"].ToString();
                    OC_Voucher.Text = dt.Rows[0]["oc_voucher"].ToString();
                    txt_Exp.Text = dt.Rows[0]["oc_name"].ToString();
                }
            }
            catch { }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult rs = MessageBox.Show("Do you want to Delete Expense Entry", " Press Yes", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (rs == DialogResult.Yes)
                {
                    dbfunction.getTable("delete from other_collections where oc_iid='" + dataGridView1.SelectedRows[0].Cells["ID"].Value.ToString() + "'");
                    fetch_record();
                }
            }
            catch { }
        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void EX_vPayMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (EX_vPayMode.Text == "BANK")
            { 
            
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmb_Branch_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_voucher();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string QUERY = "";
                if (textBox4.Text != "")
                {
                    QUERY = "Name like '" + textBox4.Text + "%'"; 
                }
                (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = QUERY;
                calc();
            }
            catch { }
        }

        private void Expenses_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
        }
    }
}

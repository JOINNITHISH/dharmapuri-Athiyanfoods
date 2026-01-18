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

namespace Genuine_WS.Expenses.Reports
{
    public partial class DB_Expenses : Form
    {
        public DB_Expenses()
        {
            InitializeComponent();
        }

        int id = 0;
        public static String connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                fetch_record();  
            }
            catch { }
        }

        string condt = "";
        string condt_Head = "";
        string condt_query = "";
        public void fetch_record()
        {
            try
            {
                condt = ";with runtot as (select * from Other_Collections where oc_status='A' ";
                if (cmb_Branch.Text != "ALL")
                {
                    condt += " and oc_branch='" + cmb_Branch.SelectedValue.ToString() + "' ";
                }
                condt_Head = condt+") ";
                condt_query = "(select 0 as SNo,' OB' as Particulars,'' as Name,'' as Receiver,'' as PayMode,null as Date," +
                   "isnull(sum((case when Income>0 then Income else 0 end)),0) as Income,isnull(sum((case when Income>0 then 0 else 0-Income end)),0) as Expenses from (select isnull(sum((case when oc_type='IN' then 1 else -1 end)*oc_amount),0) as Income from runtot where convert(varchar,oc_date,112)<'" +
                   FDate.Value.ToString("yyyyMMdd") + "') as x union all select row_number() over(order by convert(varchar,oc_date,112),oc_group asc) as SNo,oc_group as Particulars,oc_name as Name,oc_receiver as Receiver,oc_paymode as PayMode,convert(varchar,oc_date,104) as Date,isnull(sum((case when oc_type='IN' then oc_amount else 0 end)),0) as Income," +
                   "isnull(sum((case when oc_type='IN' then 0 else oc_amount end)),0) as Expenses from runtot where convert(varchar,oc_date,112) between '" + FDate.Value.ToString("yyyyMMdd") + "' and '" +
                   TDate.Value.ToString("yyyyMMdd") + "' group by oc_group,oc_name,oc_receiver,oc_paymode,convert(varchar,oc_date,104),convert(varchar,oc_date,112)) as x";

                condt += ") select Particulars,Income,Expenses,sum(Income-Expenses) over(order by sno asc) as Balance from (select row_number() over(order by Particulars asc)as SNo,Particulars,isnull(sum(Income),0) as Income,isnull(sum(Expenses),0) as Expenses from " + condt_query
                    + " group by Particulars) as x order by SNo,Particulars asc";
                 DataTable dt = dbfunction.getTable(condt);
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["Particulars"].Width = 200;
               calc();
            }
            catch { }
        }

        public void search()
        {
            try
            { 
            
            }
            catch { }
        }

        public void calc()
        {
            try
            {
                decimal tot_debit = 0m;
                decimal tot_credit = 0m;
                decimal tot_Disc = 0m;
                decimal tot_qty = 0m;
                decimal tot_tax = 0m;
                for (int i = 0; i < dataGridView1.Rows.Count ; i++)
                {
                    tot_debit += decimal.Parse(dataGridView1.Rows[i].Cells["Income"].Value.ToString());
                    tot_credit += decimal.Parse(dataGridView1.Rows[i].Cells["Expenses"].Value.ToString());
                }
                txt_Credit.Text = tot_credit.ToString("0.00");
                txt_NetAmt.Text = (tot_debit-tot_credit).ToString("0.00");
                txt_Debit.Text = tot_debit.ToString("0.00");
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
            dbfunction.DGVStyle(dataGridView1, "", "");
            dbfunction.DGVStyle(dataGridView2, "", "");
            radioButton1.Checked = true;
            fetch_branch();
            fetch_combo();
            fetch_customer();
            fetch_record();
        }

        public void fetch_branch()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_combo_branch '" + dbfunction.Branch + "'");
                cmb_Branch.DataSource = dbfunction.dt_branch;
                cmb_Branch.DisplayMember = "branch_code";
                cmb_Branch.ValueMember = "Branch_id";
                cmb_Branch.SelectedIndex = 0;
            }
            catch { }
        }

        public void fetch_combo()
        {
            try
            {
                if (radioButton1.Checked == true)
                {
                    DataTable dt = dbfunction.getTable("select distinct cus_city as City from customer_master where cus_status='A'");
                    cmb_City.DataSource = dt;
                    cmb_City.DisplayMember = "City";
                    cmb_City.ValueMember = "city";
                    cmb_City.SelectedIndex = -1;
                }
                if (radioButton2.Checked == true)
                {
                    DataTable dt = dbfunction.getTable("select distinct sup_city as City from supplier_master where sup_status='A'");
                    cmb_City.DataSource = dt;
                    cmb_City.DisplayMember = "City";
                    cmb_City.ValueMember = "city";
                    cmb_City.SelectedIndex = -1;
                }
            }
            catch { }
        }

        public void fetch_customer()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_payment_partyname '" + cmb_City.Text + "','" + radio.ToString() + "'");
                cmb_name.DataSource = dt;
                cmb_name.DisplayMember = "Party";
                cmb_name.ValueMember = "ID";
                cmb_name.SelectedIndex = -1;
            }
            catch { }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            fetch_record();
        }

        private void button2_Click(object sender, EventArgs e)
        {//ExportToPdf();
            
        }

        
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void cmb_City_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_customer();
            //fetch_record();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ReportDocument orpt = new ReportDocument();
            orpt = new Genuine_WS.Expenses.DB();
            string Date = "Period From : " + FDate.Value.ToString("dd.MM.yyyy") + " To : " + TDate.Value.ToString("dd.MM.yyyy");
            orpt.DataDefinition.FormulaFields["date"].Text = "'" + Date + "'";
            dbfunction.BillCopies("Accounts_DB", condt, orpt, dbfunction.FilePath_Print, "V");
        }

        private void cmb_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_record();
        }

        string radio = "";
        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
            {
                radio = "S";
                label3.Text = "CUSTOMER :";
            }
            if (radioButton2.Checked == true)
            {
                radio = "P";
                label3.Text = "SUPPLIER :";
            }
            fetch_combo();
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
           
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DataTable dt = dbfunction.getTable("select oc_voucher as Voucher,convert(varchar,oc_date,104) as Date,oc_name as Name,oc_receiver as Receiver,"+
                    "(case when oc_type='IN' then oc_amount else 0 end) as Income,(case when oc_type='IN' then 0 else oc_amount end) as Expense,oc_paymode as PayMode,oc_bank as Bank "+
                    "from Other_Collections where oc_status='A' and oc_group='" + dataGridView1.Rows[e.RowIndex].Cells["Particulars"].Value.ToString() + "' and convert(varchar,oc_date,112) between '"+
                    FDate.Value.ToString("yyyyMMdd")+"' and '"+TDate.Value.ToString("yyyyMMdd")+"' order by convert(varchar,oc_date,112) asc");
                dataGridView2.DataSource = dt;
                decimal tot_credit = 0m;
                decimal tot_debit = 0m;
                for (int i = 0; i < dataGridView2.Rows.Count; i++)
                {
                    tot_credit += decimal.Parse(dataGridView2.Rows[i].Cells["Income"].Value.ToString());
                    tot_debit += decimal.Parse(dataGridView2.Rows[i].Cells["Expense"].Value.ToString());
                }
                textBox1.Text = tot_credit.ToString("0.00");
                textBox2.Text = tot_debit.ToString("0.00");
            }
            catch { }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            dbfunction.ExportExcel(dataGridView1, "Day_Book");
        }

        string query = "";
        private void button2_Click_2(object sender, EventArgs e)
        {
            ReportDocument orpt = new ReportDocument();
            orpt = new Genuine_WS.Expenses.DB_Group();
            print_pdf(orpt,"Head,SNo");
        }
        public void print_pdf(ReportDocument orpt,string Head)
        {
            query = condt_Head + "select *,sum(Income-Expenses) over(order by " + Head + " asc) as Balance from (select SNo,Particulars as Head,Date,Name as Particulars,Receiver,PayMode,isnull(sum(Income),0) as Income,isnull(sum(Expenses),0) as Expenses from " + condt_query
                + " group by Particulars,Name,Receiver,PayMode,SNo,Date ) as x where Income>0 or Expenses>0 order by Sno asc";
            string Date = "Period From : " + FDate.Value.ToString("dd.MM.yyyy") + " To : " + TDate.Value.ToString("dd.MM.yyyy");
            orpt.DataDefinition.FormulaFields["date"].Text = "'" + Date + "'";
            dbfunction.BillCopies("Accounts_DB", query, orpt, dbfunction.FilePath_Print, "V");
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            ReportDocument orpt = new ReportDocument();
            orpt = new Genuine_WS.Expenses.DB_Date();
            print_pdf(orpt,"SNo");
        }
    }
}

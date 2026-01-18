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

namespace Genuine_WS.Other_Transaction.Reports
{
    public partial class Owner_DB : Form
    {
        public Owner_DB()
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

        public void fetch_record()
        {
            try
            {
                query = "pr_fetch_daybook_ownerwise '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','" + cmb_accounts.SelectedValue.ToString() + "'";
                DataTable dt = dbfunction.getTable(query);
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["odt"].Visible = false;
                dataGridView1.Columns["Particulars"].Visible = false;
                dataGridView1.Columns["sno"].Visible = false;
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
                    tot_debit += decimal.Parse(dataGridView1.Rows[i].Cells["AmountIN"].Value.ToString());
                    tot_credit += decimal.Parse(dataGridView1.Rows[i].Cells["AmountOUT"].Value.ToString());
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
            fetch_combo();
            fetch_customer();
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
            orpt = new Other_Transaction.Reports.DB_DayWise();
            string Date = "Period From : " + FDate.Value.ToString("dd.MM.yyyy") + " To : " + TDate.Value.ToString("dd.MM.yyyy");
            orpt.DataDefinition.FormulaFields["date"].Text = "'" + Date + "'";
            dbfunction.BillCopies("DayBook_DayWise", query, orpt, dbfunction.FilePath_Print, "V"); 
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
                DataTable dt = dbfunction.getTable("pr_fetch_db_details_accounts '" + dataGridView1.Rows[e.RowIndex].Cells["odt"].Value.ToString() + "','" +
                    dataGridView1.Rows[e.RowIndex].Cells["odt"].Value.ToString() + "','" + dataGridView1.Rows[e.RowIndex].Cells["Head"].Value.ToString()
                    + "','" + cmb_accounts.SelectedValue.ToString() + "'");
                dataGridView2.DataSource = dt;
                decimal tot_credit = 0m;
                decimal tot_debit = 0m;
                for (int i = 0; i < dataGridView2.Rows.Count; i++)
                {
                    tot_credit += decimal.Parse(dataGridView2.Rows[i].Cells["AmountIN"].Value.ToString());
                    tot_debit += decimal.Parse(dataGridView2.Rows[i].Cells["AmountOUT"].Value.ToString());
                }
                textBox1.Text = tot_credit.ToString("0.00");
                textBox2.Text = tot_debit.ToString("0.00");
            }
            catch { }
        }

        string query = "";
        private void button2_Click_2(object sender, EventArgs e)
        {
            ReportDocument orpt=new ReportDocument();
            orpt = new Other_Transaction.Reports.DB();
            string Date = "Period From : " + FDate.Value.ToString("dd.MM.yyyy") + " To : " + TDate.Value.ToString("dd.MM.yyyy");
            orpt.DataDefinition.FormulaFields["date"].Text = "'" + Date + "'";
            dbfunction.BillCopies("Day_Book", query, orpt, dbfunction.FilePath_Print, "V");
        }

        private void button15_Click(object sender, EventArgs e)
        {
            dbfunction.ExportExcel(dataGridView1, "Day_Book");
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            fetch_record();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            string query1 = "pr_fetch_daybook_ownerwise_1 '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','"+cmb_accounts.SelectedValue.ToString()+"'";
            ReportDocument orpt = new ReportDocument();
            orpt = new Other_Transaction.Reports.DB_DayWise();
            string Date = "Period From : " + FDate.Value.ToString("dd.MM.yyyy") + " To : " + TDate.Value.ToString("dd.MM.yyyy");
            orpt.DataDefinition.FormulaFields["date"].Text = "'" + Date + "'";
            dbfunction.BillCopies("Day_Book", query1, orpt, dbfunction.FilePath_Print, "V");

            //ReportDocument orpt = new ReportDocument();
            //string sql_query = "pr_fetch_daybook_ownerwise_1 '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','" + cmb_accounts.SelectedValue.ToString() + "'";
            //orpt = new Other_Transaction.Reports.DB_DayWise();
            //string Date = "Period From : " + FDate.Value.ToString("dd.MM.yyyy") + " To : " + TDate.Value.ToString("dd.MM.yyyy");
            //orpt.DataDefinition.FormulaFields["date"].Text = "'" + Date + "'";
            //dbfunction.BillCopies("DayBook_DayWise", sql_query, orpt, dbfunction.FilePath_Print, "V"); 
        }
    }
}

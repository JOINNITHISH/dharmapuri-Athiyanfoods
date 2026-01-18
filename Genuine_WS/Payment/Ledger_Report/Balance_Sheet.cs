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

namespace Genuine_WS.Payment.Ledger_Report
{
    public partial class Balance_Sheet : Form
    {
        public Balance_Sheet()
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
                DataTable dt = dbfunction.getTable("pr_fetch_balance_sheet 'S','" + radio.ToString() + "','"+cmb_Branch.SelectedValue.ToString()+"'");
                dbfunction.Query_Label = "pr_fetch_balance_sheet";
                dataGridView1.DataSource = dt;
                dataGridView1.Columns[1].Width = 250;
                dataGridView1.Columns["ID"].Visible = false;
                this.dataGridView1.Columns["Balance"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                this.dataGridView1.Columns["Advance"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                //dataGridView1.Columns["Balance"].
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_balance_sheet 'P','" + radio.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "'");
                dbfunction.Query_Label = "pr_fetch_balance_sheet";
                dataGridView2.DataSource = dt;
                dataGridView2.Columns[1].Width = 250;
                dataGridView2.Columns["ID"].Visible = false;
                this.dataGridView2.Columns["Advance"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                this.dataGridView2.Columns["Balance"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            catch { }
            calc();
        }

        public void calc()
        {
            try
            {
                decimal tot = 0m;
                decimal tot_adv = 0m;
                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                    tot += decimal.Parse(dataGridView1.Rows[i].Cells["Balance"].Value.ToString());
                    tot_adv += decimal.Parse(dataGridView1.Rows[i].Cells["Advance"].Value.ToString());
                }
                txt_NetAmt.Text = tot.ToString();
                txt_CusAdv.Text = tot_adv.ToString();
            }
            catch { }

            try
            {
                decimal tot = 0m;
                decimal tot_adv = 0m;
                for (int i = 0; i < dataGridView2.Rows.Count - 1; i++)
                {
                    tot_adv += decimal.Parse(dataGridView2.Rows[i].Cells["Advance"].Value.ToString());
                    tot += decimal.Parse(dataGridView2.Rows[i].Cells["Balance"].Value.ToString());
                }
                txt_PurchaseAmt.Text = tot.ToString();
                txt_SupAdv.Text = tot_adv.ToString();
            }
            catch { }
            txt_Balance.Text = (decimal.Parse(txt_NetAmt.Text) - decimal.Parse(txt_CusAdv.Text) - decimal.Parse(txt_PurchaseAmt.Text) + decimal.Parse(txt_SupAdv.Text)).ToString();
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
            //radioButton1.Checked = true;
            //fetch_combo();
            //fetch_record();
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_combo_branch '" + dbfunction.rights + "','" + dbfunction.Branch + "'");
                cmb_Branch.DataSource = dt;
                cmb_Branch.DisplayMember = "branch_name";
                cmb_Branch.ValueMember = "ID";
                cmb_Branch.SelectedIndex = 0;
                check=true;
            }
            catch { }
            fetch_record();
        }

        public void fetch_combo()
        {
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            fetch_record();
        }

        private void button2_Click(object sender, EventArgs e)
        {//ExportToPdf();
            //clear();
        }

        private void cmb_state_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void txt_ContactNo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txt_ContactNo.Text == "")
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "";
                    (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                else
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "Customer like '" + txt_ContactNo.Text + "%' or City like '" + txt_ContactNo.Text + "%'";
                    (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = "Supplier like '" + txt_ContactNo.Text + "%' or City like '" + txt_ContactNo.Text + "%'";
                }
                calc();
            }
            catch { }
        }

        string radio = "";
        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
            {
                radio = "0";
            }
            if (radioButton2.Checked == true)
            {
                radio = "1";
            }
            if (radioButton3.Checked == true)
            {
                radio = "2";
            }
            fetch_record();
        }

        public bool check;
        private void cmb_Branch_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (check)
            {
                fetch_record();
            }
        }
    }
}

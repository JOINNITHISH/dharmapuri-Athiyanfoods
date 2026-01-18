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
    public partial class Cheque_Collections : Form
    {
        public Cheque_Collections()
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
                DataTable dt = dbfunction.getTable("pr_fetch_Cheque_Report '" + Tdate.Value.ToString("yyyyMMdd") + "','" + radio.ToString() + "','" + radio_pend.ToString() + "'");
                dbfunction.Query_Label = "pr_fetch_Cheque_Report";
                dataGridView1.DataSource = dt;
                dataGridView1.Columns[0].Width = 80;
                dataGridView1.Columns[1].Width = 80;
                dataGridView1.Columns["PartyName"].Width = 250;
                dataGridView1.Columns["ID"].Visible = false;
                this.dataGridView1.Columns["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                if (radioButton4.Checked == true)
                {
                    dataGridView1.Columns[0].Visible = true;
                    dataGridView1.Columns[1].Visible = true;
                    dataGridView1.Columns[3].Visible = true;
                }
                else
                {
                    dataGridView1.Columns[0].Visible = false;
                    dataGridView1.Columns[1].Visible = false;
                    dataGridView1.Columns[3].Visible = false;
                }
                //dataGridView1.Columns["Balance"].
            }
            catch { }
            //try
            //{
            //    DataTable dt = dbfunction.getTable("pr_fetch_balance_sheet 'P','" + radio.ToString() + "'");
            //    dbfunction.Query_Label = "pr_fetch_balance_sheet";
            //    dataGridView2.DataSource = dt;
            //    dataGridView2.Columns[0].Width = 250;
            //    dataGridView2.Columns["ID"].Visible = false;
            //    this.dataGridView2.Columns["Balance"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            //}
            //catch { }
            calc();
        }

        public void calc()
        {
            try
            {
                decimal tot = 0m;
                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                    tot += decimal.Parse(dataGridView1.Rows[i].Cells["Amount"].Value.ToString());
                }
                txt_Amount.Text = tot.ToString();
            }
            catch { }

            //try
            //{
            //    decimal tot = 0m;
            //    for (int i = 0; i < dataGridView2.Rows.Count - 1; i++)
            //    {
            //        tot += decimal.Parse(dataGridView2.Rows[i].Cells["Balance"].Value.ToString());
            //    }
            //    txt_Amount.Text = tot.ToString();
            //}
            //catch { }
            //txt_Amount.Text = (decimal.Parse(txt_NetAmt.Text) - decimal.Parse(txt_Amount.Text)).ToString();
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
            radioButton1.Checked = true;
            radioButton4.Checked = true;
            //fetch_combo();
            //fetch_record();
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
            try
            {
                if (e.ColumnIndex == 0)
                {
                    DialogResult result = MessageBox.Show("Are You Sure, You Want to Clear Cheque Payment Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("update Balance set CB_ChequeStatus='C' where CB_id='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        MessageBox.Show("Payment Collected Successfully", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        fetch_record();
                    }
                }
                if (e.ColumnIndex == 1)
                {
                    if (dataGridView1.Rows[e.RowIndex].Cells["Penalty"].Value.ToString() == "")
                    {
                        MessageBox.Show("Please Enter Valid Penalty Amount", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        DialogResult result = MessageBox.Show("Are You Sure, You Want to Change the Bounce Payment Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                        if (result == DialogResult.Yes)
                        {

                            dbfunction.getTable("pr_update_cheque_collections '" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "','" + Tdate.Value.ToString("yyyyMMdd") + "','" + dbfunction.userid + "','" + dataGridView1.Rows[e.RowIndex].Cells["Penalty"].Value.ToString() + "'");
                            MessageBox.Show("Payment Bounce updated Successfully", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            fetch_record();
                        }
                    }
                }
            }
            catch { }
        }

        private void txt_ContactNo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txt_ContactNo.Text == "")
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "";
                    //(dataGridView2.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                else
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "PartyName like '" + txt_ContactNo.Text + "%' or City like '" + txt_ContactNo.Text + "%'";
                    //(dataGridView2.DataSource as DataTable).DefaultView.RowFilter = "Supplier like '" + txt_ContactNo.Text + "%' or City like '" + txt_ContactNo.Text + "%'";
                }
                calc();
            }
            catch { }
        }

        string radio = "";
        string radio_pend = "";
        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
            {
                radio = "S";
            }
            if (radioButton2.Checked == true)
            {
                radio = "P";
            }
            fetch_record();
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton4.Checked == true)
            {
                radio_pend = "P";
            }
            if (radioButton3.Checked == true)
            {
                radio_pend = "C";
            }
            if (radioButton5.Checked == true)
            {
                radio_pend = "B";
            }
            fetch_record();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
//using System.Linq;
using System.Text;
using System.Windows.Forms;
//using Maintanence_Printing_Tool;

namespace Genuine_WS.Expenses
{
    public partial class Expenses_Report : Form
    {
        public Expenses_Report()
        {
            InitializeComponent();
        }
        private void getbackcolor()
        {
            try
            {
                this.BackColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["BG_Color"].ToString());
            }
            catch { }
        }

        private void Other_Expenses_Report_Load(object sender, EventArgs e)
        {
            getbackcolor();
            dbfunction.DGVStyle(dataGridView1, "", "");
            dbfunction.DGVStyle(dataGridView2, "", "");
            dbfunction.DGVStyle(dataGridView3, "", "");
            dbfunction.DGVStyle(dataGridView4, "", "");
            radioButton1.Checked = true;
            fetch_branch();
            fetch_other_collections();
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

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
           
        }
        public string exptype = "IN";
        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
           
        }
        void fetch_other_collections()
        {
            try
            {
                string condt = "where convert(varchar,oc_date,112) between '" + dateTimePicker1.Value.ToString("yyyyMMdd") + "' and '" + dateTimePicker2.Value.ToString("yyyyMMdd") + "' and oc_status='A' and oc_type='" + exptype.ToString()+ "'";
                if (cmb_Branch.Text != "ALL")
                {
                    condt += " and oc_branch='" + cmb_Branch.SelectedValue.ToString() + "' ";
                }
                DataTable dt = dbfunction.getTable("select convert(varchar,oc_date,104) as [Date],sum(oc_amount) as [Amount],convert(varchar,oc_date,112) as odate from Other_Collections " + condt + " group by convert(varchar,oc_date,112),convert(varchar,oc_date,104) order by convert(varchar,oc_date,112) asc");
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["odate"].Visible = false;

               dt = dbfunction.getTable("select oc_voucher as VoucherNo,oc_Group as [Group],oc_name as Name,oc_amount as Amount," +
                    "oc_paymode as PayMode,oc_bank as Bank,oc_receiver as Receiver from other_collections "+condt);
              
                dataGridView2.DataSource = dt;
                dataGridView2.Columns[0].Width = 50;
                dataGridView2.Columns[1].Visible = false;
               decimal tot = 0m;
                for (int i = 0; i < dataGridView2.Rows.Count - 1; i++)
                {
                    tot = tot + decimal.Parse(dataGridView2.Rows[i].Cells["Amount"].Value.ToString());
                }
                label27.Text = tot.ToString("0.0");

               dt = dbfunction.getTable("select oc_group as GroupName,sum(oc_amount) as [Amount] from Other_Collections " + condt + " group by oc_group order  by oc_group asc");
                dataGridView4.DataSource = dt;

            }
            catch { }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            fetch_other_collections();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Other_Expenses_Report_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawRectangle(new Pen(Color.Maroon, 5), this.DisplayRectangle);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string condt = "";
                //DataTable dt = dbfunction.getTable("pr_fetch_daywise_exp '" + dataGridView1.Rows[e.RowIndex].Cells["odate"].Value.ToString() + "','" + exptype.ToString() + "',0,'" + dateTimePicker1.Value.ToString("yyyyMMdd") + "','" + dateTimePicker2.Value.ToString("yyyyMMdd") + "'");
                if (cmb_Branch.Text != "ALL")
                {
                    condt += " and oc_branch='" + cmb_Branch.SelectedValue.ToString() + "' ";
                }
                DataTable dt = dbfunction.getTable("select oc_group as GroupName,oc_name as Particulars,sum(oc_amount) as Amount from Other_Collections where convert(varchar,oc_date,112)='" +
                    dataGridView1.Rows[e.RowIndex].Cells["odate"].Value.ToString() + "' and oc_status='A' and oc_type='" + exptype.ToString() + "' " + condt
                    + " group by oc_group,oc_name,convert(varchar,oc_date,112),convert(varchar,oc_date,104) order by oc_group,oc_name,convert(varchar,oc_date,112) asc");
                dataGridView3.DataSource = dt;
                
            }
            catch { }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView4_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_daywise_exp '" + dataGridView4.Rows[e.RowIndex].Cells["GroupName"].Value.ToString() + "','" + exptype.ToString() + "',1,'" + dateTimePicker1.Value.ToString("yyyyMMdd") + "','" + dateTimePicker2.Value.ToString("yyyyMMdd") + "'");
                dataGridView3.DataSource = dt;

            }
            catch { }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

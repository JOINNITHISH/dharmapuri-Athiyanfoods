using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
//using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.Other_Transaction
{
    public partial class Bank_Entry : Form
    {
        public Bank_Entry()
        {
            InitializeComponent();
            dbfunction.DGVStyle(dataGridView1, "", "Resize");
        }
        int ob_id = 0;
        private void Master_Click(object sender, EventArgs e)
        {
            try
            {
                if (radioButton1.Checked == true)
                {
                    status = "I";
                }
                else
                {
                    status = "O";
                }
                dbfunction.getTable("pr_insert_ob '" + ob_id.ToString() + "','" + bank_from.SelectedValue.ToString() + "','" + Emp_phone.Text + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + status.ToString() + "','"+bank_to.Text+"'");
                fetch_password();
                clear();
            }
            catch { }
            //fetch_password();
        }

        public void clear()
        {
            ob_id = 0;
            bank_from.Text = "";
            Emp_phone.Text = "";
            bank_from.Focus();
        }

        private void Emp_phone_KeyDown(object sender, KeyEventArgs e)
        {
            fetch_password();
        }
        //Masters.Branch_Master brchmst = new Masters.Branch_Master();
        public void fetch_password()
        {
            try
            {
                decimal tot = 0m;
                if (radioButton1.Checked == true)
                {
                    status = "I";
                }
                else
                {
                    status = "O";
                }
                DataTable dt = dbfunction.getTable("pr_fetch_ob '" + status.ToString() + "','" + dateTimePicker1.Value.ToString("yyyyMMdd") + "','" + dateTimePicker2.Value.ToString("yyyyMMdd") + "'");
                dataGridView1.DataSource = dt;
                dataGridView1.Columns[0].Width = 80;
                dataGridView1.Columns[1].Width = 80;
                dataGridView1.Columns["ID"].Visible = false;
                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                    tot += decimal.Parse(dataGridView1.Rows[i].Cells["Amount"].Value.ToString());

                }
                label9.Text = tot.ToString("0.00");
            }
            catch { }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Password_Load(object sender, EventArgs e)
        {
            radioButton2.Checked = true;
            fetch_password();
            fetch_bank();
            getbackcolor();
        }

        private void getbackcolor()
        {
            try
            {
                this.BackColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["BG_Color"].ToString());
            }
            catch { }
        }

        public void fetch_bank()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("select bank_id,bank_accno+' '+bank_name as bank_name from bank_master where bank_status='A'");
                bank_from.DataSource = dbfunction.dt_bank;
                bank_from.DisplayMember = "Detail";
                bank_from.ValueMember = "ID";
                bank_from.SelectedIndex = 0;
            }
            catch { }
        }

        public void fetch_cus()
        {
            try
            {
                //if (radioButton1.Checked == true)
                //{
                //    status = "S";
                //}
                //else
                //{
                //    status = "P";
                //}
                //DataTable dt = dbFunctions.getTable("pr_vendors '" + status.ToString() + "'");
                //Cus_state.DataSource = dt;
                //Cus_state.DisplayMember = "name";
                //Cus_state.ValueMember = "ID";
                //Cus_state.SelectedIndex = -1;
            }
            catch { }
        }

        string status = "";
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            fetch_cus();
            fetch_password();
        }

        private void Opening_bal_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void Emp_phone_Enter(object sender, EventArgs e)
        {
            //try
            //{
            //    DataTable dt = dbFunctions.getTable("pr_fetch_ob_rec '" + status.ToString() + "','" + Cus_state.SelectedValue.ToString() + "'");
            //    if (dt.Rows.Count > 0)
            //    {
            //        ob_id = int.Parse(dt.Rows[0][0].ToString());
            //        Emp_phone.Text = dt.Rows[0]["ob_amt"].ToString();
            //    }
            //    else
            //    {
            //        ob_id = 0;
            //        Emp_phone.Text = "";
            //    }
            //}
            //catch { }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                DataTable dt = dbfunction.getTable("delete from ob where ob_id='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                fetch_password();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                fetch_password();
            }
            catch { }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void bank_from_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = dbfunction.dt_bank.Select("Detail not like '" + bank_from.Text + "'").CopyToDataTable();
                bank_to.DataSource = dt;
                bank_to.DisplayMember = "Detail";
                bank_to.ValueMember = "ID";
                bank_to.SelectedIndex = 0;
            }
            catch { }
        }
    }
}

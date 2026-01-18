//using Maintanence_Printing_Tool;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
//using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.Expenses
{
    public partial class Other_Collections : Form
    {
        public Other_Collections()
        {
            InitializeComponent();
        }
        int oc_id = 0;

        void fetch_other_collections()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_other_collections '" + dateTimePicker2.Value.ToString("yyyyMMdd") + "','" + dateTimePicker2.Value.ToString("yyyyMMdd") + "','" + exptype.ToString() + "'");
                dataGridView1.DataSource = dt;
                //dataGridView4.DataSource = dt;
                dataGridView1.Columns[0].Width = 50;
                dataGridView1.Columns[1].Visible = false;
                dataGridView1.Columns[2].Width = 400;

               // dataGridView4.Columns[0].Visible = false;
                //dataGridView4.Columns[1].Visible = false;
              //  dataGridView4.Columns[1].Width = 400;
                decimal tot = 0m;
                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                    tot = tot + decimal.Parse(dataGridView1.Rows[i].Cells["Amount"].Value.ToString());
                }
                label27.Text = tot.ToString("0.0");
            }
            catch { }
        }
        void fetch_expgroup()
        {
            //try
            //{
            //    DataTable dt = dbfunction.getTable("select distinct oc_group from Other_Collections");
            //    comboBox1.DataSource = dt;
            //    comboBox1.DisplayMember = "oc_group";
            //    comboBox1.ValueMember = "oc_group";
            //    comboBox1.SelectedIndex = -1;
            //}
            //catch { }
        }
                private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    DataTable dt = dbfunction.getTable("pr_insert_other_collection '" + oc_id + "','" + txt_particulars.Text + "','" + textBox1.Text + "','" + dateTimePicker2.Value.ToString("yyyyMMdd") + "','" + comboBox1.Text + "','" + exptype.ToString() + "','" + cmb_bank.SelectedValue.ToString() + "',0");
                }
                catch 
                
                
                {
                    DataTable dt = dbfunction.getTable("pr_insert_other_collection '" + oc_id + "','" + txt_particulars.Text + "','" + textBox1.Text + "','" + dateTimePicker2.Value.ToString("yyyyMMdd") + "','" + comboBox1.Text + "','" + exptype.ToString() + "','0',0");
                }
                MessageBox.Show("Saved Sucessfully");
                oc_id = 0;
                txt_particulars.Text = "";
                textBox1.Text = "";
                comboBox1.Focus();
                fetch_expgroup();
                fetch_other_collections();
            }
            catch { }
        }
        
        private void label3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Other_Collections_Load(object sender, EventArgs e)
        {
            fetch_expgroup();
            fetch_particulars();
            radioButton2.Checked = true;
            fetch_other_collections();
            fetch_bank();
        }

        public void fetch_particulars()
        {
            try
            {
                txt_particulars.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txt_particulars.AutoCompleteSource = AutoCompleteSource.CustomSource;
                AutoCompleteStringCollection col = new AutoCompleteStringCollection();

                DataTable dtType = dbfunction.getTable("select distinct oc_name as particular from Other_Collections");
                for (int i = 0; i < dtType.Rows.Count; i++)
                {

                    col.Add(dtType.Rows[i]["particular"].ToString());
                }

                txt_particulars.AutoCompleteCustomSource = col;
            }
            catch { }
        }
        public void fetch_bank()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select bank_id,bank_name from bank_master where bank_status='A'");
                cmb_bank.DataSource = dt;
                cmb_bank.DisplayMember = "bank_name";
                cmb_bank.ValueMember = "bank_id";
                cmb_bank.SelectedIndex = -1;
            }
            catch { }
        }
        string exptype = "";
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
            {
                exptype = "IN";
                fetch_other_collections();
            }
            else
            {
                exptype = "OUT";
                fetch_other_collections();
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked == true)
            {
                exptype = "OUT";
                fetch_other_collections();
            }
            else
            {
                exptype = "IN";
                fetch_other_collections();
            }
        }

        private void Other_Collections_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                try
                {
                    dbfunction.getTable("delete from Other_Collections where oc_iid='" + dataGridView1.Rows[e.RowIndex].Cells["S.No"].Value.ToString() + "'");
                    fetch_other_collections();
                }
                catch { }
            }

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

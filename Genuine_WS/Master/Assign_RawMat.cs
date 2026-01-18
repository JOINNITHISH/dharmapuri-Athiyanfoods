using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.Master
{
    public partial class Assign_RawMat : Form
    {
        public Assign_RawMat()
        {
            InitializeComponent();
        }

        private void Assign_RawMat_Load(object sender, EventArgs e)
        {
            fetch_Branch();
            getbackcolor();
            fetch_product();
        }
        private void getbackcolor()
        {
            try
            {
                this.BackColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["BG_Color"].ToString());
            }
            catch { }
        }

        public void fetch_Branch()
        {
            try
            {
                cmb_Branch.DataSource = dbfunction.dt_subbranch;
                cmb_Branch.DisplayMember = "Branch_Code";
                cmb_Branch.ValueMember = "Branch_ID";
                cmb_Branch.SelectedIndex = 0;

                //DataTable dt = dbfunction.getTable("pr_fetch_Master_For_Branch '" + dbfunction.Branch + "'");
                //cmb_Branch.DataSource = dt;
                //cmb_Branch.DisplayMember = "Branch_Code";
                //cmb_Branch.ValueMember = "Branch_id";
                //cmb_Branch.SelectedIndex = 0;

                //if (dbfunction.Branch == "0")
                //{
                //    lbl_Branch.Visible = false;
                //    cmb_Branch.Visible = false;
                //    //dataGridView1.Columns["Branch"].Visible = false;
                //}
            }
            catch { }
        }

        public void fetch_product()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from product_master where pm_status='A' and pm_type!='RAW MATERIAL' and pm_branch= '" + dbfunction.Branch + "'");
                cmb_name.DataSource = dt;
                cmb_name.DisplayMember = "pm_name";
                cmb_name.ValueMember = "pm_id";
                cmb_name.SelectedIndex = -1;
            }
            catch { }
        }

        public void fetch_record()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_allocated_material '" + cmb_name.SelectedValue.ToString() + "','A','" + cmb_Branch.SelectedValue.ToString() + "'");
                dataGridView2.DataSource = dt;
                dataGridView2.Columns["ID"].Visible = false;
                decimal tot = 0m;
                for (int i = 0; i < dataGridView2.Rows.Count - 1; i++)
                {
                    tot += decimal.Parse(dataGridView2.Rows[i].Cells["Qty"].Value.ToString());
                }
                textBox2.Text = tot.ToString();
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_allocated_material '" + cmb_name.SelectedValue.ToString() + "','U','" + cmb_Branch.SelectedValue.ToString() + "'");
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["ID"].Visible = false;
            }
            catch { }
        }

        private void cmb_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_record();
        }

        private void txt_ContactNo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txt_ContactNo.Text == "")
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                else
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "ProductName like '" + txt_ContactNo.Text + "%'";
                }
            }
            catch { }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text == "")
                {
                    (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                else
                {
                    (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = "ProductName like '" + textBox1.Text + "%'";
                }
            }
            catch { }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmb_name.Text == "")
                {
                    MessageBox.Show("Please Enter Valid Finished Goods Name", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {

                    if (txt_QTY.Text == "")
                    {
                        MessageBox.Show("Please Enter No Of Qty Going To Be Used", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        DataTable dt = dbfunction.getTable("pr_insert_allocation_material '" + cmb_name.SelectedValue.ToString() + "','" + dataGridView1.SelectedRows[0].Cells["ID"].Value.ToString() + "','" + txt_QTY.Text + "','" + dbfunction.Branch + "'");
                        fetch_record();
                        txt_QTY.Text = "";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error While Saving" + ex.Message, " Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Do You Want to Delete Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (result == DialogResult.Yes)
                {
                    DataTable dt = dbfunction.getTable("delete from allocation_material where am_id='" + dataGridView2.SelectedRows[0].Cells["ID"].Value.ToString() + "'");
                    fetch_record();
                }
            }
            catch { }
        }

        private void Assign_RawMat_Paint(object sender, PaintEventArgs e)
        {
            ////e.Graphics.DrawRectangle(new Pen(Color.DarkGreen, 5), this.DisplayRectangle);
        }

        private void cmb_Branch_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_product();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

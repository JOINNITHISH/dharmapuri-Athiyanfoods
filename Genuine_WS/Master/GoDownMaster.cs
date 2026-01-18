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

namespace Genuine_WS.Master
{
    public partial class GoDownMaster : Form
    {
        public GoDownMaster()
        {
            InitializeComponent();
        }

        int id = 0;
        public static String connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    if (txt_Name.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid GODOWN Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txt_Name.Focus();
                        return;
                    }
                    else
                    {
                        SqlConnection con = new SqlConnection(connectionstring);
                        try
                        {
                            con.Open();
                            SqlCommand cmd = new SqlCommand();
                            //cmd.Connection = dbfunction.db_con;//con;
                            cmd.Connection = con;
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.CommandText = "pr_insert_GoDown_master";
                            dbfunction.Query_Label = "pr_insert_GoDown_master";
                            cmd.Parameters.Add("@GM_ID", SqlDbType.Int).Value = id;
                            cmd.Parameters.Add("@GM_Name", SqlDbType.VarChar).Value = txt_Name.Text;
                            cmd.Parameters.Add("@GM_Branchid", SqlDbType.VarChar).Value = cmb_branch.SelectedValue.ToString();
                            cmd.Parameters.Add("@GM_Branch", SqlDbType.VarChar).Value = cmb_branch.Text;
                            cmd.Parameters.Add("@GM_OrderBY", SqlDbType.VarChar).Value = txt_Order.Text;
                            cmd.ExecuteNonQuery();
                            cmd.Connection.Close();
                            if (id == 0)
                            {
                                MessageBox.Show(txt_Name.Text + " Details Saved Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show(txt_Name.Text + " Details Updated Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            dbfunction.load_godown();
                            fetch_record();
                            clear();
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

        public void fetch_record()
        {
            try
            {
                string status = "";
                if (radioButton1.Checked == true)
                {
                    status = "A";
                }
                if (radioButton2.Checked == true)
                {
                    status = "D";
                }
                DataTable dt = dbfunction.dt_godown.Select("Status='" + status.ToString() + "'").CopyToDataTable();
                dbfunction.Query_Label = "pr_fetch_GoDown_Master";
                dataGridView1.DataSource = dt;
                dataGridView1.Columns[0].Width = 80;
                dataGridView1.Columns[1].Width = 80;
                dataGridView1.Columns[2].Width = 80;
                dataGridView1.Columns["ID"].Visible = false;
                if (radioButton1.Checked == true)
                {
                    dataGridView1.Columns[0].Visible = true;
                    dataGridView1.Columns[1].Visible = true;
                    dataGridView1.Columns[2].Visible = false;
                }
                if (radioButton2.Checked == true)
                {
                    dataGridView1.Columns[0].Visible = false;
                    dataGridView1.Columns[1].Visible = false;
                    dataGridView1.Columns[2].Visible = true;
                }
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

        public void clear()
        {
            id = 0;
            fetch_combo();
            txt_Name.Text = "";
            txt_Name.Focus();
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
            radioButton1.Checked = true;
            fetch_state();
            fetch_combo();
            fetch_record();
        }
        public void fetch_state()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("select * from state_master");
                cmb_branch.DataSource = dbfunction.dt_branch;
                cmb_branch.DisplayMember = "Branch_code";
                cmb_branch.ValueMember = "Branch_id";
                cmb_branch.SelectedIndex = -1;
            }
            catch { }
        }

        public void fetch_combo()
        {
            //try
            //{
            //    DataTable dt = dbfunction.getTable("select distinct cus_city from customer_master where cus_status='A'");
            //    cmb_city.DataSource = dt;
            //    cmb_city.DisplayMember = "cus_city";
            //    cmb_city.ValueMember = "cus_city";
            //    cmb_city.SelectedIndex = -1;
            //}
            //catch { }
            //try
            //{
            //    DataTable dt = dbfunction.getTable("select distinct cus_name from customer_master where cus_status='A'");
            //    cmb_name.DataSource = dt;
            //    cmb_name.DisplayMember = "cus_name";
            //    cmb_name.ValueMember = "cus_name";
            //    cmb_name.SelectedIndex = -1;
            //}
            //catch { }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            fetch_record();
        }

        private void button2_Click(object sender, EventArgs e)
        {//ExportToPdf();
            clear();
        }
        private void cmb_state_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text == "")
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                else
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "Name like '%" + textBox1.Text + "%'";
                }
            }
            catch { }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    id = int.Parse(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString());
                    DataTable dt = dbfunction.getTable("select * from GoDown_master where GM_ID='" + id.ToString() + "'");
                    if (dt.Rows.Count > 0)
                    {
                        txt_Order.Text = dt.Rows[0]["GM_OrderBy"].ToString();
                        cmb_branch.Text = dt.Rows[0]["GM_Branch"].ToString();
                        txt_Name.Text = dt.Rows[0]["GM_Name"].ToString();
                    }
                    else
                    {
                        id = 0;
                    }
                }
                if (e.ColumnIndex == 1)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Delete GoDown Name Details Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("update GoDown_master set GM_Status='D' where GM_ID='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        dbfunction.load_godown();
                        fetch_record();
                    }
                }
                if (e.ColumnIndex == 2)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Re-Active GoDown Name User Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("update GoDown_master set GM_Status='A' where GM_ID='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        dbfunction.load_godown();
                        fetch_record();
                    }
                }
            }
            catch { }
        }

        private void GoDownMaster_Paint(object sender, PaintEventArgs e)
        {
            //e.Graphics.DrawRectangle(new Pen(Color.DarkGreen, 5), this.DisplayRectangle);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

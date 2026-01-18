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
    public partial class CustomerSubmaster : Form
    {
        public CustomerSubmaster()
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
                        MessageBox.Show("Please Enter Valid Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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
                            cmd.CommandText = "pr_insertcustomersub";
                            dbfunction.Query_Label = "pr_insertcustomersub";
                            cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                            cmd.Parameters.Add("@cus_id", SqlDbType.Int).Value = cmb_branch.SelectedValue.ToString(); ;
                            cmd.Parameters.Add("@sub_name", SqlDbType.VarChar).Value = txt_Name.Text;
                            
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
                            //dbfunction.load_godown();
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
                string condt = "";
                if (cmb_branch.Text != "")
                {
                    condt = " and cus_hid='" + cmb_branch.SelectedValue.ToString() + "'";
                }
                DataTable dt = dbfunction.getTable("select cus_subname as Name,cussub_id as ID,Cus_Name as HeadName from customermaster_sub left outer join Customer_Master on Cus_ID=cus_hid WHERE 0=0 "+condt);
                dbfunction.Query_Label = "pr_fetch_GoDown_Master";
                dataGridView1.DataSource = dt;
               
                dataGridView1.Columns["ID"].Visible = false;
                dataGridView1.Columns[0].Width = 50;
                dataGridView1.Columns[1].Width = 50;
              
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
                cmb_branch.DataSource = dbfunction.getTable("select Cus_ID as ID,Cus_Name as Name from Customer_Master where Cus_Status='A' and cus_pstatus='S'");
                cmb_branch.DisplayMember = "Name";
                cmb_branch.ValueMember = "ID";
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
                    DataTable dt = dbfunction.getTable("select cus_subname as Name,Cus_Name as HeadName from customermaster_sub left outer join Customer_Master on Cus_ID=cus_hid where cussub_id='" + id.ToString() + "'");
                    if (dt.Rows.Count > 0)
                    {
                       
                        cmb_branch.Text = dt.Rows[0]["HeadName"].ToString();
                        txt_Name.Text = dt.Rows[0]["Name"].ToString();
                    }
                    else
                    {
                        id = 0;
                    }
                }
                if (e.ColumnIndex == 1)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Delete Name Details Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("delete from customermaster_sub where cussub_id='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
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

        private void cmb_branch_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                fetch_record();
            }
            catch { }
        }
    }
}

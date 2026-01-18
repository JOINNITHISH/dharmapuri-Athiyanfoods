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
    public partial class Agent_Master : Form
    {
        public Agent_Master()
        {
            InitializeComponent();
        }

        int id = 0;
        public static String connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
        private void button1_Click(object sender, EventArgs e)
        {
            insert();
        }

        public void insert()
        {
            try
            {
                if (cmb_name.Text == "")
                {
                    MessageBox.Show("Please Enter Valid Agent Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    cmb_name.Focus();
                    return;
                }
                else
                {
                    if (txt_COM.Text == "")
                    {
                        txt_COM.Text = "0";
                    }
                    SqlConnection con = new SqlConnection(connectionstring);
                    try
                    {
                        con.Open();
                        SqlCommand cmd = new SqlCommand();
                        cmd.Connection = con;
                        //SqlCommand cmd = new SqlCommand(sqlQuery, db_con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "pr_insert_Agent_master";
                        dbfunction.Query_Label = "pr_insert_Agent_master";
                        cmd.Parameters.Add("@AG_id", SqlDbType.Int).Value = id;
                        cmd.Parameters.Add("@AG_name", SqlDbType.VarChar).Value = cmb_name.Text;
                        cmd.Parameters.Add("@AG_address", SqlDbType.VarChar).Value = cmb_city.Text;
                        cmd.Parameters.Add("@AG_phone", SqlDbType.VarChar).Value = txt_ContactNo.Text;
                        cmd.Parameters.Add("@AG_code", SqlDbType.VarChar).Value = txt_EmpCode.Text;
                        cmd.Parameters.Add("@AG_commission", SqlDbType.Decimal).Value = txt_COM.Text;
                        cmd.Parameters.Add("@AG_branch", SqlDbType.Int).Value = cmb_Branch.SelectedValue.ToString();
                        cmd.ExecuteNonQuery();
                        cmd.Connection.Close();
                        if (id == 0)
                        {
                            MessageBox.Show(cmb_name.Text + " Details Saved Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show(cmb_name.Text + " Details Updated Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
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
                DataTable dt = dbfunction.getTable("pr_fetch_Agent_master '" + status.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "'");
                dbfunction.Query_Label = "pr_fetch_Agent_master";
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
                this.BackColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["BG_Color"].ToString());
            }
            catch { }
        }

        public void clear()
        {
            id = 0;
            fetch_combo();
            txt_ContactNo.Text = "";
            cmb_city.Text = "";
            cmb_name.Text = "";
            txt_COM.Text = "";
            txt_EmpCode.Text = "";
            cmb_name.Focus();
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
            getbackcolor();
            radioButton1.Checked = true;
            fetch_combo();
            fetch_branch();
            fetch_record();
            
        }
        public void fetch_state()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("select * from state_master");
                //cmb_state.DataSource = dt;
                //cmb_state.DisplayMember = "State_Name";
                //cmb_state.ValueMember = "State_ID";
                //cmb_state.SelectedIndex = -1;
            }
            catch { }
        }

        public void fetch_combo()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select distinct AG_city from Agent_master where AG_status='A'");
                cmb_city.DataSource = dt;
                cmb_city.DisplayMember = "cus_city";
                cmb_city.ValueMember = "cus_city";
                cmb_city.SelectedIndex = -1;
            }
            catch { }
        }
        public void fetch_branch()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_Master_For_Branch '" + dbfunction.Branch + "'");
                cmb_Branch.DataSource = dt;
                cmb_Branch.DisplayMember = "Branch_Code";
                cmb_Branch.ValueMember = "Branch_id";
                cmb_Branch.SelectedIndex = 0;

                if (dbfunction.Branch == "0")
                {
                    lbl_Branch.Visible = false;
                    cmb_Branch.Visible = false;
                    dataGridView1.Columns["Branch"].Visible = false;
                }
            }
            catch { }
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
            try
            {
                
            }
            catch { }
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
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "Agent like '%" + textBox1.Text + "%'";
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
                    DataTable dt = dbfunction.getTable("select * from Agent_master where AG_ID='" + id.ToString() + "'");
                    if (dt.Rows.Count > 0)
                    {
                        if (dbfunction.Branch != "0")
                        {
                            cmb_Branch.Text = dataGridView1.Rows[e.RowIndex].Cells["Branch"].Value.ToString();
                        }
                        txt_ContactNo.Text = dt.Rows[0]["AG_phone"].ToString();
                        cmb_city.Text = dt.Rows[0]["AG_address"].ToString();
                        cmb_name.Text = dt.Rows[0]["AG_name"].ToString();
                        txt_EmpCode.Text = dt.Rows[0]["AG_code"].ToString();
                        txt_COM.Text = dt.Rows[0]["AG_commission"].ToString();
                    }
                    else
                    {
                        id = 0;
                    }
                }
                if (e.ColumnIndex == 1)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Delete Agent Details Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("update Agent_master set AG_Status='D' where AG_ID='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        fetch_record();
                    }
                }
                if (e.ColumnIndex == 2)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Re-Active Agent User Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("update Agent_master set AG_Status='A' where AG_ID='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        fetch_record();
                    }
                }
            }
            catch { }
        }

        private void Agent_Master_Paint(object sender, PaintEventArgs e)
        {
            ////e.Graphics.DrawRectangle(new Pen(Color.DarkGreen, 5), this.DisplayRectangle);
        }

        private void txt_COM_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void cmb_Branch_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (id == 0)
            {
                fetch_record();
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

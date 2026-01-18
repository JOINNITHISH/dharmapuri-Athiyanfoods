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
    public partial class BankMaster : Form
    {
        public BankMaster()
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
                    if (cmb_AccName.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid Bank Account Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        cmb_AccName.Focus();
                        return;
                    }
                    if (txt_Code.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid Bank Code", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txt_Code.Focus();
                        return;
                    }
                    if (cmb_name.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid Bank Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        cmb_name.Focus();
                        return;
                    }
                    if (txt_AccNo.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid Bank Account No", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txt_AccNo.Focus();
                        return;
                    }
                    if (txt_IFSC.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid IFSC Code", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txt_IFSC.Focus();
                        return;
                    }
                    if (cmb_branch.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid Bank Branch Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        cmb_branch.Focus();
                        return;
                    }
                   
                    else
                    {
                        if (txt_ob.Text == "")
                        {
                            txt_ob.Text = "0";
                        }
                        SqlConnection con = new SqlConnection(connectionstring);
                        try
                        {
                            con.Open();
                            SqlCommand cmd = new SqlCommand();
                            //cmd.Connection = dbfunction.db_con;//con;
                            cmd.Connection = con;
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.CommandText = "pr_insert_bank_master";
                            dbfunction.Query_Label = "pr_insert_bank_master";
                            cmd.Parameters.Add("@Bank_ID", SqlDbType.Int).Value = id;
                            cmd.Parameters.Add("@Bank_AccName", SqlDbType.VarChar).Value = cmb_AccName.Text;
                            cmd.Parameters.Add("@Bank_Code", SqlDbType.VarChar).Value =txt_Code.Text;
                            cmd.Parameters.Add("@Bank_Name", SqlDbType.VarChar).Value = cmb_name.Text;
                            cmd.Parameters.Add("@Bank_branch", SqlDbType.VarChar).Value = cmb_branch.Text;
                            cmd.Parameters.Add("@Bank_ifsc", SqlDbType.VarChar).Value = txt_IFSC.Text;
                            cmd.Parameters.Add("@Bank_accNo", SqlDbType.VarChar).Value =txt_AccNo.Text;
                            cmd.Parameters.Add("@Bank_Balance", SqlDbType.Decimal).Value = txt_ob.Text;
                            cmd.Parameters.Add("@Bank_Branchid", SqlDbType.Int).Value = cmb_AccName.SelectedValue.ToString();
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
                            dbfunction.load_bank();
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
                string condt = "Status='" + status.ToString() + "'";
                if (dbfunction.Branch != "0")
                {
                    condt += " and Branchid='" + dbfunction.Branch + "'";
                }
                DataTable dt = dbfunction.dt_bank.Select(condt).CopyToDataTable();//dbfunction.getTable("pr_fetch_Bank_Master '" + status.ToString() + "','" + dbfunction.Branch + "'");
                //dbfunction.Query_Label = "pr_fetch_Bank_Master";
                dataGridView1.DataSource = dt;
                dataGridView1.Columns[0].Width = 80;
                dataGridView1.Columns[1].Width = 80;
                dataGridView1.Columns[2].Width = 80;
                dataGridView1.Columns["ID"].Visible = false;
                dataGridView1.Columns["Status"].Visible = false;
                dataGridView1.Columns["Branchid"].Visible = false;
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
                try
                {
                    this.BackColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["BG_Color"].ToString());
                }
                catch { }
            }
            catch { }
        }

        public void clear()
        {
            id = 0;
            fetch_combo();
            txt_IFSC.Text = "";
            cmb_branch.Text = "";
            cmb_name.Text = "";
            txt_ob.Text = "";
            txt_AccNo.Text = "";
            cmb_AccName.Text = "";
            txt_Code.Text = "";
            cmb_AccName.Focus();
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
            dbfunction.DGVStyle(dataGridView1, "1", "");
            radioButton1.Checked = true;
            fetch_state();
            fetch_combo();
            fetch_record();
            getbackcolor();
        }
        public void fetch_state()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select distinct Branch_Name,Branch_SubID from Branch_master");
                cmb_AccName.DataSource = dt;
                cmb_AccName.DisplayMember = "Branch_Name";
                cmb_AccName.ValueMember = "Branch_SubID";
                cmb_AccName.SelectedIndex = -1;
            }
            catch { }
        }

        public void fetch_combo()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select distinct Bank_branch from Bank_master where Bank_status='A'");
                cmb_branch.DataSource = dt;
                cmb_branch.DisplayMember = "Bank_branch";
                cmb_branch.ValueMember = "Bank_branch";
                cmb_branch.SelectedIndex = -1;
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.getTable("select distinct Bank_name from Bank_master where Bank_status='A'");
                cmb_name.DataSource = dt;
                cmb_name.DisplayMember = "Bank_name";
                cmb_name.ValueMember = "Bank_name";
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
            clear();
        }

        private void cmb_state_SelectedIndexChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    DataTable dt = dbfunction.getTable("select * from state_master where State_id='" + cmb_AccName.SelectedValue.ToString() + "'");
            //    txt_StateCode.Text = dt.Rows[0]["State_code"].ToString();
            //}
            //catch { }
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
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "Customer like '%" + textBox1.Text + "%'";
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
                    DataTable dt = dbfunction.getTable("select * from Bank_master where Bank_ID='" + id.ToString() + "'");
                    if (dt.Rows.Count > 0)
                    {
                        txt_IFSC.Text = dt.Rows[0]["Bank_IFSC"].ToString();
                        cmb_branch.Text = dt.Rows[0]["Bank_branch"].ToString();
                        cmb_name.Text = dt.Rows[0]["Bank_Name"].ToString();
                        txt_AccNo.Text = dt.Rows[0]["Bank_accno"].ToString();
                        txt_ob.Text = dt.Rows[0]["Bank_Balance"].ToString();
                        cmb_AccName.Text = dt.Rows[0]["Bank_AccName"].ToString();
                        txt_Code.Text = dt.Rows[0]["Bank_Code"].ToString();
                    }
                    else
                    {
                        id = 0;
                    }
                }
                if (e.ColumnIndex == 1)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Delete Bank Details Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("update Bank_master set Bank_Status='D' where Bank_ID='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        fetch_record();
                    }
                }
                if (e.ColumnIndex == 2)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Re-Active Bank User Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("update Bank_master set Bank_Status='A' where Bank_ID='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        fetch_record();
                    }
                }
            }
            catch { }
        }

        private void BankMaster_PaddingChanged(object sender, EventArgs e)
        {

        }

        private void BankMaster_Paint(object sender, PaintEventArgs e)
        {
            ////e.Graphics.DrawRectangle(new Pen(Color.DarkGreen, 5), this.DisplayRectangle);
        }

        private void txt_ob_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            fetch_record();
        }
    }
}

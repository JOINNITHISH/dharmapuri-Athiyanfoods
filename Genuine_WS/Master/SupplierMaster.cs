using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Genuine_WS.Master
{
    public partial class SupplierMaster : Form
    {
        public SupplierMaster()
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
                    if (cmb_name.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid Supplier Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        cmb_name.Focus();
                        return;
                    }
                    if (txt_ContactNo.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid ContactNo", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txt_ContactNo.Focus();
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
                            cmd.CommandText = "pr_insert_Supplier_master";
                            dbfunction.Query_Label = "pr_insert_Supplier_master";
                            cmd.Parameters.Add("@Sup_ID", SqlDbType.Int).Value = id;
                            cmd.Parameters.Add("@Sup_Name", SqlDbType.VarChar).Value = cmb_name.Text;
                            cmd.Parameters.Add("@Sup_Address", SqlDbType.VarChar).Value = txt_address.Text;
                            cmd.Parameters.Add("@Sup_City", SqlDbType.VarChar).Value = cmb_city.Text;
                            cmd.Parameters.Add("@Sup_contactNo", SqlDbType.VarChar).Value = txt_ContactNo.Text;
                            cmd.Parameters.Add("@Sup_GSTIN", SqlDbType.VarChar).Value = txt_GSTIN.Text;
                            cmd.Parameters.Add("@Sup_State", SqlDbType.VarChar).Value = cmb_state.Text;
                            cmd.Parameters.Add("@Sup_SCode", SqlDbType.VarChar).Value = txt_StateCode.Text;
                            cmd.Parameters.Add("@Sup_OB", SqlDbType.Decimal).Value = txt_ob.Text;
                            cmd.Parameters.Add("@Sup_Branch", SqlDbType.Int).Value = dbfunction.Branch;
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
                DataTable dt = dbfunction.getTable("pr_fetch_Supplier_Master '" + status.ToString() + "'");
                dbfunction.Query_Label = "pr_fetch_Supplier_Master";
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
                dbfunction.DGVStyle(dataGridView1, "1", "");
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
            txt_ContactNo.Text = "";
            txt_address.Text = "";
            cmb_city.Text = "";
            cmb_name.Text = "";
            txt_ob.Text = "";
            txt_GSTIN.Text = "";
            txt_StateCode.Text = "";
            cmb_name.Focus();
        }


        private void SupplierMaster_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void SupplierMaster_KeyDown(object sender, KeyEventArgs e)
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

        private void SupplierMaster_Load(object sender, EventArgs e)
        {
            radioButton1.Checked = true;
            fetch_state();
            fetch_combo();
            fetch_branch();
            fetch_record();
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

        public void fetch_state()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from state_master");
                cmb_state.DataSource = dt;
                cmb_state.DisplayMember = "State_Name";
                cmb_state.ValueMember = "State_ID";
                cmb_state.SelectedIndex = -1;
            }
            catch { }
        }

        public void fetch_combo()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select distinct Sup_city from Supplier_master where Sup_status='A'");
                cmb_city.DataSource = dt;
                cmb_city.DisplayMember = "Sup_city";
                cmb_city.ValueMember = "Sup_city";
                cmb_city.SelectedIndex = -1;
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.getTable("select distinct Sup_name from Supplier_master where Sup_status='A'");
                cmb_name.DataSource = dt;
                cmb_name.DisplayMember = "Sup_name";
                cmb_name.ValueMember = "Sup_name";
                cmb_name.SelectedIndex = -1;
            }
            catch { }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            fetch_record();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void cmb_state_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from state_master where State_id='" + cmb_state.SelectedValue.ToString() + "'");
                txt_StateCode.Text = dt.Rows[0]["State_code"].ToString();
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
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "Supplier like '%" + textBox1.Text + "%'";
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
                    DataTable dt = dbfunction.getTable("select * from Supplier_master where Sup_ID='" + id.ToString() + "'");
                    if (dt.Rows.Count > 0)
                    {
                        txt_address.Text = dt.Rows[0]["Sup_address"].ToString();
                        txt_ContactNo.Text = dt.Rows[0]["Sup_ContactNo"].ToString();
                        cmb_city.Text = dt.Rows[0]["Sup_City"].ToString();
                        cmb_name.Text = dt.Rows[0]["Sup_Name"].ToString();
                        txt_GSTIN.Text = dt.Rows[0]["Sup_GSTIN"].ToString();
                        txt_ob.Text = dt.Rows[0]["Sup_OB"].ToString();
                        cmb_state.Text = dt.Rows[0]["Sup_State"].ToString();
                        txt_StateCode.Text = dt.Rows[0]["Sup_SCode"].ToString();
                    }
                    else
                    {
                        id = 0;
                    }
                }
                if (e.ColumnIndex == 1)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Delete Supplier Details Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("update Supplier_master set Sup_Status='D' where Sup_ID='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        fetch_record();
                    }
                }
                if (e.ColumnIndex == 2)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Re-Active Supplier User Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("update Supplier_master set Sup_Status='A' where Sup_ID='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        fetch_record();
                    }
                }
            }
            catch { }
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            using (SolidBrush b = new SolidBrush(dataGridView1.RowHeadersDefaultCellStyle.ForeColor))
            {
                //e.Graphics.DrawString((e.RowIndex + 1).ToString(), e.InheritedRowStyle.Font, b, e.RowBounds.Location.X + 10, e.RowBounds.Location.Y + 4);
                e.Graphics.DrawString((dataGridView1.Rows.Count - e.RowIndex - 1).ToString(), e.InheritedRowStyle.Font, b, e.RowBounds.Location.X + 10, e.RowBounds.Location.Y + 4);
            }
        }

        private void SupplierMaster_Paint(object sender, PaintEventArgs e)
        {
            //e.Graphics.DrawRectangle(new Pen(Color.DarkGreen, 5), this.DisplayRectangle);
        }

        private void lbl_Branch_Click(object sender, EventArgs e)
        {

        }

        private void cmb_Branch_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_record();
        }
    }
}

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

namespace Genuine_WS.Sample_Form
{
    public partial class Sample : Form
    {
        public Sample()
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
                        MessageBox.Show("Please Enter Valid Customer Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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
                        SqlConnection con = new SqlConnection(connectionstring);
                        try
                        {
                            con.Open();
                            SqlCommand cmd = new SqlCommand();
                            cmd.Connection = con;
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.CommandText = "pr_insert_customer_master";
                            dbfunction.Query_Label = "pr_insert_customer_master";
                            cmd.Parameters.Add("@Cus_ID", SqlDbType.Int).Value = id;
                            cmd.Parameters.Add("@Cus_Name", SqlDbType.VarChar).Value = cmb_name.Text;
                            cmd.Parameters.Add("@Cus_contactNo", SqlDbType.VarChar).Value = txt_ContactNo.Text;
                    
                            cmd.Parameters.Add("@Cus_Branch", SqlDbType.Int).Value = dbfunction.Branch;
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
                DataTable dt = dbfunction.getTable("pr_fetch_Customer_Master '" + status.ToString() + "'");
                dbfunction.Query_Label = "pr_fetch_Customer_Master";
                dataGridView1.DataSource = dt;
                dataGridView1.Columns[0].Width = 80;
                dataGridView1.Columns[1].Width = 80;
                dataGridView1.Columns[2].Width = 80;
                dataGridView1.Columns["ID"].Visible = false;
                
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
            fetch_combo();
            fetch_record();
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
            clear();
        }

        private void cmb_state_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 1)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Delete Customer Details Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("update Customer_master set Cus_Status='D' where Cus_ID='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        fetch_record();
                    }
                }
            }
            catch { }
        }
    }
}

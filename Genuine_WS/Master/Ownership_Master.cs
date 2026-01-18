using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
using System.Data.SqlClient;

namespace Genuine_WS.Master
{
    public partial class Ownership_Master : Form
    {
        public Ownership_Master()
        {
            InitializeComponent();
            dbfunction.DGVStyle(dataGridView1, "1", "");
        }

        int id = 0;
        DataTable dt_dc = new DataTable();
        string ins_query = "";
        string update_query = "";
        private void Ownership_Master_Load(object sender, EventArgs e)
        {
            radioButton1.Checked = true;
            getbackcolor();
            try
            {
                dt_dc = dbfunction.getTable("SELECT * FROM information_schema.columns where table_name='Ownership_Master'");
                ins_query += "insert into Ownership_Master (";
                for (int i = 0; i < dt_dc.Rows.Count - 1; i++)
                {
                    ins_query += dt_dc.Rows[i]["Column_Name"].ToString() + ",";
                }
                ins_query += dt_dc.Rows[dt_dc.Rows.Count - 1]["Column_Name"].ToString() + "";
                ins_query += ") Values ( ";

                for (int i = 0; i < dt_dc.Rows.Count - 1; i++)
                {
                    if (dt_dc.Rows[i]["Column_Name"].ToString() == "amt_createddt" || dt_dc.Rows[i]["Column_Name"].ToString() == "cus_deldate")
                    {
                        ins_query += "getdate(),";
                    }
                    else
                    {
                        ins_query += "@" + dt_dc.Rows[i]["Column_Name"].ToString() + ",";
                    }
                }
                ins_query += "@" + dt_dc.Rows[dt_dc.Rows.Count - 1]["Column_Name"].ToString() + "";
                ins_query += " )";

                //update Query
                update_query += "update Ownership_Master Set ";
                for (int i = 1; i < dt_dc.Rows.Count - 1; i++)
                {
                    if (dt_dc.Rows[i]["Column_Name"].ToString() != "amt_createddt")
                    {
                        if (dt_dc.Rows[i]["Column_Name"].ToString() == "amt_deletedt")
                        {
                            update_query += dt_dc.Rows[i]["Column_Name"].ToString() + "=getdate(), ";
                        }
                        else
                        {
                            update_query += dt_dc.Rows[i]["Column_Name"].ToString() + "=@" + dt_dc.Rows[i]["Column_Name"].ToString() + ", ";
                        }
                    }
                }
                update_query += dt_dc.Rows[dt_dc.Rows.Count - 1]["Column_Name"].ToString() + "=@" + dt_dc.Rows[dt_dc.Rows.Count - 1]["Column_Name"].ToString() + " ";
                update_query += "where  " + dt_dc.Rows[0]["Column_Name"].ToString() + "=@" + dt_dc.Rows[0]["Column_Name"].ToString() + " ";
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

        private void Ownership_Master_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ins();
        }
        private void ins()
        {
            Cursor.Current = Cursors.WaitCursor;
            JObject ob = new JObject();
            //unoNo();
            if (id==0)
            {
                DataTable dt = dbfunction.getTable("select isnull(max(amt_id),0)+1 from Ownership_Master");
                id = Convert.ToInt32(dt.Rows[0][0].ToString());
            }
            ob["amt_id"] = id.ToString();
            //ob["Cus_name"] = stu_unique_no.Text;
            ob["amt_name"] = amt_name.Text;
            ob["amt_balance"] = amt_balance.Text;
            ob["amt_cellno"] = amt_cellno.Text;
            ob["amt_city"] = amt_city.Text;
            ob["amt_code"] = amt_code.Text;
            ob["amt_status"] = "A";
            ob["amt_createdby"] = dbfunction.username;
            ob["amt_delby"] = dbfunction.username;
            ob["amt_branch"] = "1";

            Post_ins(ob);
        }

        public string Post_ins(JObject jsonData)
        {
            var json = jsonData;

            string Query = "";
            SqlConnection con = new SqlConnection(dbfunction.connection);
            try
            {
                con.Open();
                SqlCommand com = new SqlCommand();
                com.Connection = con;
                com.CommandType = CommandType.Text;
                if (button1.Text == "Save")
                {
                    com.CommandText = ins_query;
                }
                else
                {
                    com.CommandText = update_query;
                }
                for (int i = 0; i < dt_dc.Rows.Count; i++)
                {
                    string DF_value = "";
                    if (dt_dc.Rows[i]["Data_Type"].ToString().ToUpper().Equals("VARCHAR") || dt_dc.Rows[i]["Data_Type"].ToString().ToUpper().Equals("NVARCHAR") || dt_dc.Rows[i]["Data_Type"].ToString().ToUpper().Equals("CHAR") || dt_dc.Rows[i]["Data_Type"].ToString().ToUpper().Equals("NCHAR"))
                    {
                        DF_value = "";
                    }
                    else if (dt_dc.Rows[i]["Data_Type"].ToString().ToUpper().Equals("DECIMAL") || dt_dc.Rows[i]["Data_Type"].ToString().ToUpper().Equals("FLOAT") || dt_dc.Rows[i]["Data_Type"].ToString().ToUpper().Equals("NUMERIC"))
                    {
                        DF_value = "0";
                    }
                    else

                        DF_value = "";

                    string Column = dt_dc.Rows[i]["Column_Name"].ToString().ToLower();
                    {
                        com.Parameters.Add("@" + dt_dc.Rows[i]["Column_Name"].ToString(), SqlDbType.VarChar).Value = dbfunction.isnull((string)json[Column], DF_value);
                    }
                }

                com.ExecuteNonQuery();
                com.Connection.Close();
                MessageBox.Show(amt_name.Text + " Details Saved Successfully", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                clear();
                dbfunction.load_owner();
                fetch_rec();
                return "True";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message);
                return ex.Message;

            }
        }

        public void clear()
        {
            id = 0;
            amt_code.Text = "";
            amt_city.Text = "";
            amt_cellno.Text = "";
            amt_balance.Text = "";
            amt_name.Text = "";
            amt_name.Focus();
            button1.Text = "Save";
        }

        public void fetch_rec()
        {
            try
            {
                string status = "D";
                dataGridView1.Columns[0].Visible = false;
                dataGridView1.Columns[1].Visible = false;
                dataGridView1.Columns[2].Visible = true;
                if (radioButton1.Checked == true)
                {
                    status = "A";
                    dataGridView1.Columns[0].Visible = true;
                    dataGridView1.Columns[1].Visible = true;
                    dataGridView1.Columns[2].Visible = false;
                }
                dataGridView1.DataSource = null;
                 DataTable dt = dbfunction.dt_ownership.Select("Status='" + status.ToString() + "' and ID>0").CopyToDataTable();
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["ID"].Visible = false;
                dataGridView1.Columns["Status"].Visible = false;
                dataGridView1.Columns[0].Width = 80;
                dataGridView1.Columns[1].Width = 80;
                dataGridView1.Columns[2].Width = 80;
            }
            catch { }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            fetch_rec();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    id = int.Parse(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString());
                    amt_name.Text = dataGridView1.Rows[e.RowIndex].Cells["Name"].Value.ToString();
                    amt_code.Text = dataGridView1.Rows[e.RowIndex].Cells["Code"].Value.ToString();
                    amt_city.Text = dataGridView1.Rows[e.RowIndex].Cells["City"].Value.ToString();
                    amt_cellno.Text = dataGridView1.Rows[e.RowIndex].Cells["CellNo"].Value.ToString();
                    amt_balance.Text = dataGridView1.Rows[e.RowIndex].Cells["Balance"].Value.ToString();
                    button1.Text = "Update";
                }
                if (e.ColumnIndex == 1)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Delete Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("update Ownership_master set Amt_Status='D',amt_delby='"+dbfunction.username+"',amt_deletedt=getdate() where Amt_ID='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        dbfunction.load_owner();
                        fetch_rec();
                    }
                }
            }
            catch { }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string query = "";
                if (textBox1.Text != "")
                {
                    query = "Name like '" + textBox1.Text + "%' or City like '" + textBox1.Text + "%' ";
                }
                (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = query;
            }
            catch { }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            clear();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using Newtonsoft.Json.Linq;

namespace Genuine_WS.Master
{
    public partial class Brand_Master : Form
    {
        String sqlText = string.Empty;
        public static String connection = System.Configuration.ConfigurationSettings.AppSettings["constr"];
        public Brand_Master()
        {
            InitializeComponent();
        }
        int cuspoint_id = 0;
        int id = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            if (bm_name.Text == "")
            {
                MessageBox.Show("Please Enter Valid Brand Name and continue", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                bm_name.Text = "";
                bm_name.Focus();
                return;
            }
            if (bm_code.Text == "")
            {
                MessageBox.Show("Please Enter Valid Brand Code and continue", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                bm_code.Text = "";
                bm_code.Focus();
                return;
            }
            if (bm_code.Text.Length == 1)
            {
                bm_code.Text = bm_code.Text + "0";
            }
            if (id == 0)
            {
                DataTable dt = dbfunction.getTable("select isnull(max(bm_id),0)+1 from brand_master");
                id = int.Parse(dt.Rows[0][0].ToString());
            }
            Cursor.Current = Cursors.WaitCursor;
            JObject ob = new JObject();
            ob["bm_id"] = id.ToString();
            ob["bm_name"] = bm_name.Text;
            ob["bm_code"] = bm_code.Text;
            ob["bm_date"] = GITCONTROL.GitClass.getdate();
            ob["bm_status"] = "A";
            ob["bm_branch"] = dbfunction.Branch;
            Post_ins(ob);
        }

        public DataTable dt_dc = new DataTable();
        string ins_query = "";
        string update_query = "";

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

                    com.Parameters.Add("@" + dt_dc.Rows[i]["Column_Name"].ToString(), SqlDbType.VarChar).Value = isnull((string)json[Column], DF_value);//isnull(json[dt.Rows[i]["Column_Name"].ToString()], DF_value);
                }
               
                com.ExecuteNonQuery();
                com.Connection.Close();
                dbfunction.load_brand();
                fetch_brand();
                clear();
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
            button1.Text = "Save";
            bm_name.Text = "";
            bm_code.Text = "";
            checkBox1.Checked = false;
            bm_name.Focus();
        }

        public void fetch_brand()
        {
            try
            { 
            //DataTable dt=dbfunction.getTable("select * from brand_master where ")
                dataGridView1.DataSource = dbfunction.dt_brand;
                dataGridView1.Columns["ID"].Visible = false;
            }
            catch { }
        }

        public static string isnull(object data, string d1)
        {
            if (data == null)
            {
                return d1;
            }
            else
            {
                return data.ToString();
            }
        }

       

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Customer_points_Load(object sender, EventArgs e)
        {
            dbfunction.DGVStyle(dataGridView1, "", "");
            try
            {
                //insert Query
                dt_dc = dbfunction.getTable("SELECT * FROM information_schema.columns where table_name='brand_master'");
                ins_query += "insert into brand_master (";
                for (int i = 0; i < dt_dc.Rows.Count - 1; i++)
                {
                    ins_query += dt_dc.Rows[i]["Column_Name"].ToString() + ",";
                }
                ins_query += dt_dc.Rows[dt_dc.Rows.Count - 1]["Column_Name"].ToString() + "";
                ins_query += ") Values ( ";

                for (int i = 0; i < dt_dc.Rows.Count - 1; i++)
                {
                    ins_query += "@" + dt_dc.Rows[i]["Column_Name"].ToString() + ",";
                }
                ins_query += "@" + dt_dc.Rows[dt_dc.Rows.Count - 1]["Column_Name"].ToString() + "";
                ins_query += " )";

                //update Query
                update_query += "update brand_master Set ";
                for (int i = 1; i < dt_dc.Rows.Count - 1; i++)
                {
                    update_query += dt_dc.Rows[i]["Column_Name"].ToString() + "=@" + dt_dc.Rows[i]["Column_Name"].ToString() + ", ";
                }
                update_query += dt_dc.Rows[dt_dc.Rows.Count - 1]["Column_Name"].ToString() + "=@" + dt_dc.Rows[dt_dc.Rows.Count - 1]["Column_Name"].ToString() + " ";
                update_query += "where  " + dt_dc.Rows[0]["Column_Name"].ToString() + "=@" + dt_dc.Rows[0]["Column_Name"].ToString() + " ";
            }
            catch { }
            fetch_brand();
        }
        int brandid = 0;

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

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 1)
            {
                try
                {
                     DialogResult result = MessageBox.Show("Do You Want to Delete Brand Name, Press YES", "Alcove", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
                     if (result == DialogResult.Yes)
                     {
                         dbfunction.getTable("update brand_master set bm_status='D' where bm_id='" + dataGridView1.SelectedRows[0].Cells["ID"].Value.ToString() + "'");
                         dbfunction.load_brand();
                         fetch_brand();
                     }
                }
                catch { }
            }
            if (e.ColumnIndex == 0)
            {
                id = int.Parse(dataGridView1.SelectedRows[0].Cells["ID"].Value.ToString());
                bm_code.Text = dataGridView1.SelectedRows[0].Cells["Code"].Value.ToString();
                bm_name.Text = dataGridView1.SelectedRows[0].Cells["Brand"].Value.ToString();
                button1.Text = "Update";
            }
        }

        string radio = "";
        private void radioSales_CheckedChanged(object sender, EventArgs e)
        {
            //if (radioSales.Checked == true)
            //{
            //    radio = "S";
            //    label3.Text = "CUSTOMER :";
            //}
            //if (radioPurchase.Checked == true)
            //{
            //    radio = "P";
            //    label3.Text = "SUPPLIER :";
            //}
            //fetch_customer();
        }

        public void fetch_customer(string status)
        {
            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_payment_partyname '" + radio.ToString() + "'");
                DataTable dt = dbfunction.dt_party.Select("payStatus='" + status.ToString() + "' or payStatus='B'").CopyToDataTable();
                DGV_Customer.DataSource = dt;
                DGV_Customer.Columns["ID"].Visible = false;
                DGV_Customer.Columns["Disc"].Visible = false;
                DGV_Customer.Columns["PType"].Visible = false;
                DGV_Customer.Columns["State"].Visible = false;
                DGV_Customer.Columns["PayStatus"].Visible = false;
                DGV_Customer.Columns["LedgerCode"].Visible = false;
                DGV_Customer.Columns["Status"].Visible = false;
                //DGV_Customer.Columns["OB"].Visible = false;
                DGV_Customer.Columns["Addr.Line1"].Visible = false;
                DGV_Customer.Columns["Addr.Line2"].Visible = false;
                DGV_Customer.Columns["GSTIN"].Visible = false;
                DGV_Customer.Columns["RouteName"].Visible = false;
                DGV_Customer.Columns["Pincode"].Visible = false;
            }
            catch { }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string query = "";
                if (bm_name.Text == "")
                {
                    query = "Brand like '" + bm_name.Text + "%'";
                }
                (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = query;
            }
            catch { }
        }

        private void cmb_name_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Up)
                {
                    if (DGV_Customer.Rows.Count >= 1)
                    {
                        DGV_Customer.CurrentCell = DGV_Customer.Rows[DGV_Customer.SelectedRows[0].Index - 1].Cells[1];
                    }
                }
                if (e.KeyCode == Keys.Down)
                {
                    if (DGV_Customer.Rows.Count >= 1)
                    {
                        DGV_Customer.CurrentCell = DGV_Customer.Rows[DGV_Customer.SelectedRows[0].Index + 1].Cells[1];
                    }
                }
                if (e.KeyCode == Keys.Enter)
                {
                    try
                    {
                        if (DGV_Customer.Rows.Count >= 1)
                        {

                            cusid = int.Parse(DGV_Customer.SelectedRows[0].Cells["ID"].Value.ToString());
                            bm_name.Text = DGV_Customer.SelectedRows[0].Cells["Party"].Value.ToString();
                            //cmb_city.Text = DGV_Customer.SelectedRows[0].Cells["Address"].Value.ToString();
                            DGV_Customer.Visible = false;
                            //fetch_record();
                        }
                        else
                        {
                            bm_name.Focus();
                        }
                    }
                    catch
                    {
                        bm_name.Focus();
                    }
                }
            }
            catch (Exception ex)
            { }
        }
        int cusid = 0;

        private void Balance_Entry_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmb_partytype_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void cmb_Branch_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void dm_code_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (id == 0)
                {
                    DataTable dt=dbfunction.dt_brand.Select("Code='" + bm_code.Text + "'").CopyToDataTable();
                    if (dt.Rows.Count > 0)
                    {
                        MessageBox.Show("Sorry Code Already Created for Other Brand","Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        bm_code.Text = "";
                    }
                }
            }
            catch { }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            dbfunction.ExportExcel(dataGridView1, "Brand Details");
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            fetch_brand();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (checkBox1.Checked == true)
                {
                    DataTable dt = dbfunction.getTable("pr_generate_brand_code");
                    bm_code.Text = dt.Rows[0][0].ToString();
                }
                else
                {
                    bm_code.Text = "";
                }
            }
            catch { }
        }
    }
}

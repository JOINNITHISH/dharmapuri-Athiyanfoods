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

namespace Genuine_WS.Sales
{
    public partial class Trip_Entry : Form
    {
        public Trip_Entry()
        {
            InitializeComponent();
        }

        private void cmb_Sup_Rpt_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            JObject ob = new JObject();
            ob["te_id"] = te_id.ToString();
            ob["te_date"] = te_date.Value.ToString("dd-MMM-yyyy");
            ob["te_uniqueno"] = te_uniqueno.Text;
            ob["te_vehicle"] = te_vehicle.Text;
            ob["te_driver"] = te_driver.Text;
            ob["te_loadname"] = te_loadname.Text;
            ob["te_customer"] = te_customer.Text;
            ob["te_cusid"] = te_cusid.ToString();
            ob["te_product"] = te_product.Text;
            ob["te_prodid"] = te_prodid.ToString();
            ob["te_fillcan"] = te_fillcan.Text;
            ob["te_empty"] = te_empty.Text;
            ob["te_amount"] = te_amount.Text;
            ob["te_createby"] = dbfunction.userid;
            ob["te_updateby"] = dbfunction.userid;
            ob["te_status"] = "A";
            ob["te_branch"] = dbfunction.Branch;
            Post_ins(ob);
        }

        int te_id = 0;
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
                return "True";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message);
                return ex.Message;
            }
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

        public void clear()
        {
            try
            {
                te_id = 0;
                btn_save.Text = "Save(F5)";
                fetch_drivercombo();
                //te_customer.Text = "";
                //te_cusid = 0;
                te_product.Text = "";
                te_fillcan.Text = "";
                te_empty.Text = "";
                te_amount.Text = "";
                te_customer.Focus();
            }
            catch { }
        }

        public void fetch_combo()
        {
            try
            {
                te_vehicle.DataSource = dbfunction.dt_Ref.Select("ID=11").CopyToDataTable();
                te_vehicle.DisplayMember = "Name";
                te_vehicle.ValueMember = "Name";
                te_vehicle.SelectedIndex = -1;
            }
            catch { }
            try
            {
                te_product.DataSource = dbfunction.dt_product;
                te_product.DisplayMember = "pm_name";
                te_product.ValueMember = "pm_id";
                te_product.SelectedIndex = -1;
            }
            catch { }
        }

        public void fetch_drivercombo()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select distinct te_driver from trip_entry where te_status='A'");
                te_driver.DataSource = dt;
                te_driver.DisplayMember = "te_driver";
                te_driver.ValueMember = "te_driver";
                te_driver.SelectedIndex = -1;
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.getTable("select distinct te_loadname from trip_entry where te_status='A'");
                te_loadname.DataSource = dt;
                te_loadname.DisplayMember = "te_loadname";
                te_loadname.ValueMember = "te_loadname";
                te_loadname.SelectedIndex = -1;
            }
            catch { }
        }

        private void Trip_Entry_Load(object sender, EventArgs e)
        {
            fetch_combo();
            fetch_drivercombo();
            try
            {
                dbfunction.DGVStyle(dataGridView1, "", "");
                //insert Query
                dt_dc = dbfunction.getTable("SELECT * FROM information_schema.columns where table_name='trip_entry'");
                ins_query += "insert into trip_entry (";
                for (int i = 0; i < dt_dc.Rows.Count - 1; i++)
                {
                    ins_query += dt_dc.Rows[i]["Column_Name"].ToString() + ",";
                }
                ins_query += dt_dc.Rows[dt_dc.Rows.Count - 1]["Column_Name"].ToString() + "";
                ins_query += ") Values ( ";

                for (int i = 0; i < dt_dc.Rows.Count - 1; i++)
                {
                    if (dt_dc.Rows[i]["Column_Name"].ToString() == "te_createdt" || dt_dc.Rows[i]["Column_Name"].ToString() == "te_updatedt")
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
                update_query += "update trip_entry Set ";
                for (int i = 1; i < dt_dc.Rows.Count - 1; i++)
                {
                    if (dt_dc.Rows[i]["Column_Name"].ToString() != "te_createdt" && dt_dc.Rows[i]["Column_Name"].ToString() != "te_createby")
                    {
                        if (dt_dc.Rows[i]["Column_Name"].ToString() == "te_updatedt")
                        {
                            update_query += dt_dc.Rows[i]["Column_Name"].ToString() + "=getdate(),";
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
        string update_query = "";
        string ins_query = "";
        DataTable dt_dc = new DataTable();
        int te_cusid = 0;
        int te_prodid = 0;

        private void button1_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void te_customer_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

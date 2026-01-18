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
using System.Data.OleDb;

namespace Genuine_WS.Settings
{
    public partial class Master_Merger : Form
    {
        public Master_Merger()
        {
            InitializeComponent();
        }

        int id = 0;
        public static String connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
        public static String connectionstring1 = System.Configuration.ConfigurationSettings.AppSettings["ConStr1"];
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int contentid = 0;
                {
                    try
                    {
                        contentid = int.Parse(cmb_content1.SelectedValue.ToString());
                        if (contentid > 0)
                        {
                            try
                            {
                                SqlConnection con = new SqlConnection(connectionstring);
                                try
                                {
                                    con.Open();
                                    SqlCommand cmd = new SqlCommand();
                                    cmd.Connection = con;
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.CommandText = "pr_merger_product_details";
                                    dbfunction.Query_Label = "pr_merger_product_details";
                                    cmd.Parameters.Add("@status", SqlDbType.Char).Value = status.ToString();
                                    cmd.Parameters.Add("@idfm", SqlDbType.VarChar).Value = contentid.ToString();
                                    cmd.Parameters.Add("@idto", SqlDbType.VarChar).Value = cmb_Merger.SelectedValue.ToString();

                                    cmd.ExecuteNonQuery();
                                    cmd.Connection.Close();

                                }
                                catch { }
                            }
                            catch { }

                            try
                            {
                                SqlConnection con = new SqlConnection(connectionstring1);
                                try
                                {
                                    con.Open();
                                    SqlCommand cmd = new SqlCommand();
                                    cmd.Connection = con;
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.CommandText = "pr_merger_product_details";
                                    dbfunction.Query_Label = "pr_merger_product_details";
                                    cmd.Parameters.Add("@status", SqlDbType.Char).Value = status.ToString(); ;
                                    cmd.Parameters.Add("@idfm", SqlDbType.VarChar).Value = contentid.ToString();
                                    cmd.Parameters.Add("@idto", SqlDbType.VarChar).Value = cmb_Merger.SelectedValue.ToString();

                                    cmd.ExecuteNonQuery();
                                    cmd.Connection.Close();
                                }
                                catch { }
                            }
                            catch { }
                            MessageBox.Show(cmb_Merger.Text + " Details Updated Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            cmb_Merger.Text = "";
                            cmb_content1.Text = "";
                            cmb_content1.Focus();
                        }
                        else
                        {
                            MessageBox.Show("Enter Valid Content Name", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);                        
                        }
                    }
                    catch { }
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
                }
            }
            catch { }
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
            radioCustomer.Checked = true;
        }

        string status = "";
        private void radioCustomer_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (radioCustomer.Checked == true)
                {
                    status = "C";
                }
                if (radioSupplier.Checked == true)
                {
                    status = "S";
                }
                if (radioProduct.Checked == true)
                {
                    status = "P";
                }
                if (radioRawMat.Checked == true)
                {
                    status = "R";
                }
                
                DataTable dt = dbfunction.getTable("pr_fetch_merger_product '" + status.ToString() + "','0'");
                dbfunction.Query_Label = "pr_fetch_merger_product";
                cmb_content1.DataSource = dt;
                cmb_content1.DisplayMember = "Name";
                cmb_content1.ValueMember = "ID";
                cmb_content1.SelectedIndex = -1;

            }
            catch { }
        }

        private void cmb_content1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataTable dt_merger = dbfunction.getTable("pr_fetch_merger_product '" + status.ToString() + "','" + cmb_content1.SelectedValue.ToString() + "'");
                cmb_Merger.DataSource = dt_merger;
                cmb_Merger.DisplayMember = "Name";
                cmb_Merger.ValueMember = "ID";
                cmb_Merger.SelectedIndex = -1;

                DataTable dt = dbfunction.getTable("pr_fetch_merger_product_details '" + status.ToString() + "','" + cmb_content1.SelectedValue.ToString() + "'");
                dbfunction.Query_Label = "pr_fetch_merger_product_details";
                dataGridView3.DataSource = dt;
            }
            catch { }
        }

        private void cmb_Merger_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_merger_product_details '" + status.ToString() + "','" + cmb_Merger.SelectedValue.ToString() + "'");
                dbfunction.Query_Label = "pr_fetch_merger_product_details";
                dataGridView1.DataSource = dt;
            }
            catch { }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            OpenFileDialog openfiledgl = new OpenFileDialog();
            openfiledgl.Title = "Browse excel";
            if (openfiledgl.ShowDialog() == DialogResult.OK)
            {
                textBox5.Text = openfiledgl.FileName;
            }
        }

        private DataTable getFromExcel(string ExcelPath, string query)
        {
            //try
            //{
            DataTable dt = new DataTable();

            DataColumn col = dt.Columns.Add("ID", typeof(int));
            col.AutoIncrementSeed = 1;
            col.AutoIncrement = true;

            //string cs = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + ExcelPath + ";Extended Properties=Excel 12.0;";
            string cs = @"Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + ExcelPath + @"; Extended Properties=""Excel 8.0;IMEX=0; HDR=YES""";

            OleDbConnection con = new OleDbConnection(cs);

            OleDbCommand cmd = new OleDbCommand(query, con);
            OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
            adapter.Fill(dt);

            return dt;
            //}
            //catch (Exception ex)
            //{
            // Response.Write("<script>alert('hai')</script>");
            //}
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string query;
            DataTable dt;
            string xslPath;
            int RowCount;

            try
            {
                xslPath = textBox5.Text;
                //textBox5.SaveAs(xslPath);

                // Response.Write("" + xslPath.ToString());
                //if (textBox5.HasFile)
                //{


                //query = "SELECT * from [" + "Sheet1" + "$A1:Z1200]";
                query = "SELECT * from [Sheet1$]";
                dt = getFromExcel(xslPath, query);
                RowCount = dt.Rows.Count;
                foreach (DataRow dr in dt.Rows)
                {
                    if (radioProduct.Checked == true)
                    {
                        if (dr["Product"].ToString() != "")
                        {
                            try
                            {

                                dbfunction.getTable("pr_insert_product_master '0','" + dr["Product"].ToString() + "','" + dr["Color"].ToString() + "','" +
                                    dr["Brand"].ToString() + "','" + dr["UOM"].ToString() + "','" + dr["HSN"].ToString() + "','" + dr["Qty"].ToString() + "','" +
                                    dr["Purchase"].ToString() + "','" + dr["MRP"].ToString() + "','" +
                                    dr["A-Rate"].ToString() + "','" + dr["A-Margin"].ToString() + "','" +
                                    dr["B-Rate"].ToString() + "','" + dr["B-Margin"].ToString() + "','" +
                                    dr["C-Rate"].ToString() + "','" + dr["C-Margin"].ToString() + "','" +
                                    dr["D-Rate"].ToString() + "','" + dr["D-Margin"].ToString() + "','" +
                                    dr["GST"].ToString() + "','" + dr["Cess"].ToString() + "','" + dr["EmpCom"].ToString() + "','" +
                                    dr["AGCom"].ToString() + "','" + dr["Type"].ToString() + "','" + dr["Branch"].ToString() + "','" +
                                    dr["OB"].ToString() + "','" + dr["A-MarginRs"].ToString() + "','" +
                                    dr["B-MarginRs"].ToString() + "','" + dr["C-MarginRs"].ToString() + "','" + dr["D-MarginRs"].ToString() + "','" + dr["Code"].ToString() + "'");
                            }


                            catch (Exception Ex)
                            {
                                ///Response.Write("<script>alert('" + Ex.Message + "')</script>");

                                MessageBox.Show("" + Ex.Message);
                            }
                        }
                    }
                }
                // Response.Write("<script>alert('uploaded sucessfully')</script>");
                MessageBox.Show("Uploaded Sucessfully");
            }
            catch (Exception Ex)
            {
                //Response.Write("<script>alert('error:" + Ex.Message + "')</script>");
                MessageBox.Show("" + Ex.Message);
            }
        }

    }
}

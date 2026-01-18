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

namespace Genuine_WS.Transaction
{
    public partial class Wastage : Form
    {
        public Wastage()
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
                    //if (cmb_name.Text == "")
                    //{
                    //    MessageBox.Show("Please Enter Valid Customer Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    //    cmb_name.Focus();
                    //    return;
                    //}
                    if (txt_Product.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid Product Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txt_Product.Focus();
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
                            cmd.CommandText = "pr_insert_wastage";
                            dbfunction.Query_Label = "pr_insert_wastage";
                            cmd.Parameters.Add("@WS_Prodid", SqlDbType.Int).Value = prod_id;
                            //cmd.Parameters.Add("@Cus_Name", SqlDbType.VarChar).Value = //cmb_name.Text;
                            cmd.Parameters.Add("@WS_Qty", SqlDbType.Decimal).Value = txt_Qty.Text;
                            cmd.Parameters.Add("@WS_Remarks", SqlDbType.VarChar).Value = txt_Remarks.Text;
                            cmd.Parameters.Add("@WS_Date", SqlDbType.DateTime).Value = inc_date.Value;
                            cmd.Parameters.Add("@WS_User", SqlDbType.Int).Value = dbfunction.userid;
                            cmd.Parameters.Add("@WS_Branch", SqlDbType.Int).Value = cmb_Branch.SelectedValue.ToString();
                            cmd.ExecuteNonQuery();
                            cmd.Connection.Close();
                            //if (id == 0)
                            //{
                            //    MessageBox.Show(cmb_name.Text + " Details Saved Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            //}
                            //else
                            //{
                            //    MessageBox.Show(cmb_name.Text + " Details Updated Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            //}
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
                DataTable dt = dbfunction.getTable("pr_fetch_wastage '" + inc_date.Value.ToString("yyyyMMdd") + "','" + radio.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "'");
                dbfunction.Query_Label = "pr_fetch_wastage";
                dataGridView1.DataSource = dt;
                dataGridView1.Columns[0].Width = 80;
                dataGridView1.Columns[1].Width = 80;
                //dataGridView1.Columns[2].Width = 80;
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
            //fetch_combo();
            txt_Product.Text = "";
            txt_Qty.Text = "";
            txt_Product.Focus();
            //cmb_name.Focus();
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
            radioProduct.Checked = true;
            fetch_combo();
            fetch_record();
        }

        public void fetch_combo()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select Branch_id as ID,Branch_Name as Name from Branch_master where Branch_status='A' order by branch_id asc");
                cmb_Branch.DataSource = dt;
                cmb_Branch.DisplayMember = "Name";
                cmb_Branch.ValueMember = "ID";
                cmb_Branch.SelectedIndex = 0;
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
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Delete Product Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("delete from wastage where ws_ID='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        fetch_record();
                    }
                }
            }
            catch { }
        }

        string radio = "";
        private void radioProduct_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (radioProduct.Checked == true)
                {
                    radio = "PRODUCT";
                }
                if (radioRM.Checked == true)
                {
                    radio = "RAW MATERIAL";
                }
                fetch_product();
            }
            catch { }
        }

        public void fetch_product()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_search_stock_product '"+dbfunction.Acc_status+"','" + cmb_Branch.SelectedValue.ToString() + "','" + dbfunction.Acc_ID + "','" + radio.ToString() + "'");
                dgvproducts.DataSource = dt;
                dgvproducts.Columns["ID"].Visible = false;
                //dgvproducts.Columns["Stock"].Visible = false;
                dgvproducts.Columns["Product"].Width = 250;
            }
            catch { }
        }



        private void txt_ContactNo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txt_Product.Text == "" || txt_Product.Text == "+" || txt_Product.Text == "-")
                {
                    //panel4.Visible = true;
                    (dgvproducts.DataSource as DataTable).DefaultView.RowFilter = "Product like '@'";
                    //dgvproducts.Visible = false;
                }
                else
                {
                    dgvproducts.Visible = true;
                    dgvproducts.BringToFront();
                    (dgvproducts.DataSource as DataTable).DefaultView.RowFilter = "Product like '" + txt_Product.Text + "%'";
                }
            }
            catch { }
        }

        int prod_id = 0;
        public void Get_prod()
        {
            try
            {
                prod_id = int.Parse(dgvproducts.SelectedRows[0].Cells["ID"].Value.ToString());
                txt_Product.Text = dgvproducts.SelectedRows[0].Cells["Product"].Value.ToString();
               
            }
            catch (Exception ex)
            {
                // txtproduct.Focus();
            }
        }


        string barcode = "";
        private void txt_ContactNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    if (txt_Product.Text != "")
                    {
                        if ((dgvproducts.Rows.Count - 1) > 0)
                        {
                            Get_prod();
                        }
                        else
                        {
                            barcode = txt_Product.Text;
                            txt_Product.Text = "";
                            (dgvproducts.DataSource as DataTable).DefaultView.RowFilter = "Code like '" + barcode.ToString() + "'";
                            if ((dgvproducts.Rows.Count - 1) == 1)
                            {
                                Get_prod();
                            }
                            else
                            {
                                MessageBox.Show("Wrong Code or Product Name, Please Enter Product Name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                txt_Product.Focus();
                            }
                        }
                        //dgvproducts.Visible = false;
                    }
                }
                catch (Exception xe)
                {
                    Get_prod();
                }
            }
            if (e.KeyCode == Keys.Down)
            {
                try
                {
                    if (dgvproducts.Rows.Count >= 1)
                    {
                        dgvproducts.CurrentCell = dgvproducts.Rows[dgvproducts.SelectedRows[0].Index + 1].Cells[3];
                    }
                }
                catch (Exception ex)
                { }
            }
            if (e.KeyCode == Keys.Up)
            {
                try
                {
                    if (dgvproducts.Rows.Count >= 1)
                    {
                        dgvproducts.CurrentCell = dgvproducts.Rows[dgvproducts.SelectedRows[0].Index - 1].Cells[3];
                    }
                }
                catch (Exception ex)
                { }
            }
            if (e.KeyCode == Keys.End)
            {
                //txt_received.Focus();
            }
            if (e.KeyCode == Keys.Subtract)
            {
                //dgvsales.Focus();
            }
        }

        private void cmb_Branch_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_product();
        }

        private void txt_Qty_Enter(object sender, EventArgs e)
        {
            if (prod_id.ToString() == "0")
            {
                txt_Product.Focus();
            }
        }

        
    }
}

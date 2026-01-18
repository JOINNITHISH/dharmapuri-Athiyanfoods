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
    public partial class Manual_stock : Form
    {
        public Manual_stock()
        {
            InitializeComponent();
        }

        int id = 0;
        public static String connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
        private void button1_Click(object sender, EventArgs e)
        {
            SAVE();
            //try
            //{
            //    try
            //    {
            //        if (man_user.Text == "")
            //        {
            //            MessageBox.Show("Please Enter Valid Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //            man_user.Focus();
            //            return;
            //        }
            //        else
            //        {
            //            SqlConnection con = new SqlConnection(connectionstring);
            //            try
            //            {
            //                con.Open();
            //                SqlCommand cmd = new SqlCommand();
            //                //cmd.Connection = dbfunction.db_con;//con;
            //                cmd.Connection = con;
            //                cmd.CommandType = CommandType.StoredProcedure;
            //                cmd.CommandText = "pr_insertcustomersub";
            //                dbfunction.Query_Label = "pr_insertcustomersub";
            //                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
            //                cmd.Parameters.Add("@cus_id", SqlDbType.Int).Value = man_product_name.SelectedValue.ToString(); ;
            //                cmd.Parameters.Add("@sub_name", SqlDbType.VarChar).Value = man_user.Text;
                            
            //                cmd.ExecuteNonQuery();
            //                cmd.Connection.Close();
            //                if (id == 0)
            //                {
            //                    MessageBox.Show(man_user.Text + " Details Saved Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //                }
            //                else
            //                {
            //                    MessageBox.Show(man_user.Text + " Details Updated Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //                }
            //                //dbfunction.load_godown();
            //                fetch_record();
            //                clear();
            //            }
            //            catch (Exception ex)
            //            {
            //                MessageBox.Show("Error : " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //            }
            //        }
            //    }
            //    catch { }
            //}
            //catch { }
        }
        string ID2 = "0";

        public void SAVE()
        {
            SqlConnection con = new SqlConnection(dbfunction.connectionstring);
            try
            {
                con.Open();
                SqlCommand com = new SqlCommand();
                com.Connection = con;
                com.CommandType = CommandType.Text;

                if (ID2 == "0")
                {
                    // Generate a new idl_id
                    DataTable dd = dbfunction.getTable("SELECT ISNULL(MAX(man_id), 0) + 1 FROM manual_adjust");
                    if (dd.Rows.Count > 0)
                    {
                        ID2 = dd.Rows[0][0].ToString();
                    }


                    com.CommandText = "INSERT INTO manual_adjust " +
                                      "(man_id, man_product_name, man_product_id, man_status, man_qty, man_user, man_created_user, man_ceeated_deta, man_manual_date,man_godown) " +
                                      "VALUES (@man_id, @man_product_name, @man_product_id, @man_status, @man_qty, @man_user, @man_created_user, getdate(), @man_manual_date,@man_godown)";

                }
                else
                {
                    com.CommandText = "UPDATE manual_adjust SET " +
                                      "man_product_name=@man_product_name, " +
                                      "man_product_id=@man_product_id, " +
                                      "man_status=@man_status, " +
                                      "man_qty=@man_qty, " +
                                      "man_user=@man_user, " +
                                      "man_created_user=@man_created_user, " +
                                      "man_manual_date=@man_manual_date,man_godown=@man_godown " +
                                   
                                      "WHERE man_id=@man_id";
                }

                // Add parameters
                com.Parameters.Add("@man_id", SqlDbType.VarChar).Value = ID2.ToString(); // your ID variable
                com.Parameters.Add("@man_product_name", SqlDbType.VarChar).Value = man_product_name.Text;
                com.Parameters.Add("@man_product_id", SqlDbType.VarChar).Value = man_product_name.SelectedValue.ToString();
                com.Parameters.Add("@man_godown", SqlDbType.VarChar).Value = man_godown.SelectedValue.ToString();
                com.Parameters.Add("@man_status", SqlDbType.VarChar).Value = man_status.Text;  // or selected value
                com.Parameters.Add("@man_qty", SqlDbType.VarChar).Value = man_qty.Text;
                com.Parameters.Add("@man_user", SqlDbType.VarChar).Value = man_user.Text;
                com.Parameters.Add("@man_created_user", SqlDbType.VarChar).Value = dbfunction.username;
                com.Parameters.Add("@man_manual_date", SqlDbType.DateTime).Value = man_manual_date.Value.ToString("dd/MM/yyyy h:mm tt");

        


                // Execute the query
                com.ExecuteNonQuery();
                con.Close();
                ID2 = "0";
                ins_staock();
                clear();
                Display();
                MessageBox.Show("Details Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            

            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


            //display2();
            //clear2();
        }

        private void Display()
        {
            DataTable a = dbfunction.getTable( @"select man_id as [Id],man_status as [Status], man_product_name as [Product Name], man_qty as [Qty],GM_Name as [Godwen],man_manual_date as [Date],man_user as [User] from manual_adjust
                    left outer join GoDown_Master on man_godown = GM_ID  WHERE CONVERT(VARCHAR(10), man_manual_date, 120) = CONVERT(VARCHAR(10), GETDATE(), 120)");
            dataGridView1.DataSource = a;
            dbfunction.DGVStyle(dataGridView1, "", "");
            


        }

        private void ins_staock()
        {
            using (SqlConnection con = new SqlConnection(dbfunction.connectionstring))
            {
                con.Open();

                // Generate new Stock ID
                DataTable dt = dbfunction.getTable("SELECT ISNULL(MAX(STK_id),0) + 1 FROM Stock_Table");
                int newStockId = 1;
                if (dt.Rows.Count > 0)
                    newStockId = Convert.ToInt32(dt.Rows[0][0]);

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.Text;

                cmd.CommandText = "INSERT INTO Stock_Table " +
                                  "(STK_id, STK_Prodid, STK_Purid, STK_TID, STK_Recid, STK_TStatus, " +
                                  "STK_QtyIN, STK_PQtyIN, STK_QtyOut, STK_PQtyOut, STK_Status, STK_Date, STK_ODate, " +
                                  "STK_GoDown, STK_Rate, STK_User, STK_UUser, STK_UDate, STK_PRate, STK_GST, STK_Pcs, " +
                                  "STK_Acc, STK_Branch, STK_Party, STK_Invno, STK_MRP, STK_UniqID, STK_SRate, STK_code, " +
                                  "stk_serialno, stk_barcode, stk_size) " +
                                  "VALUES (@STK_id, @STK_Prodid, @STK_Purid, @STK_TID, @STK_Recid, @STK_TStatus, " +
                                  "@STK_QtyIN, @STK_PQtyIN, @STK_QtyOut, @STK_PQtyOut, @STK_Status, @STK_Date, @STK_ODate, " +
                                  "@STK_GoDown, @STK_Rate, @STK_User, @STK_UUser, @STK_UDate, @STK_PRate, @STK_GST, @STK_Pcs, " +
                                  "@STK_Acc, @STK_Branch, @STK_Party, @STK_Invno, @STK_MRP, @STK_UniqID, @STK_SRate, @STK_code, " +
                                  "@stk_serialno, @stk_barcode, @stk_size)";

                // Parameters
                cmd.Parameters.Add("@STK_id", SqlDbType.Int).Value = newStockId;
                cmd.Parameters.Add("@STK_Prodid", SqlDbType.VarChar).Value = man_product_name.SelectedValue.ToString();
                cmd.Parameters.Add("@STK_Purid", SqlDbType.Int).Value = 0;
                cmd.Parameters.Add("@STK_TID", SqlDbType.Int).Value = 0;
                cmd.Parameters.Add("@STK_Recid", SqlDbType.Int).Value = 0;
                cmd.Parameters.Add("@STK_TStatus", SqlDbType.VarChar).Value = "p";

                //cmd.Parameters.Add("@STK_QtyIN", SqlDbType.Decimal).Value = decimal.Parse(man_qty.Text);
                //cmd.Parameters.Add("@STK_QtyOut", SqlDbType.Decimal).Value = 0;

                decimal qty = 0;
                decimal.TryParse(man_qty.Text, out qty);
                if (man_status.Text == "Increase")
                {
                    cmd.Parameters.Add("@STK_QtyIN", SqlDbType.Decimal).Value = qty;   // take qty
                    cmd.Parameters.Add("@STK_QtyOut", SqlDbType.Decimal).Value = 0;    // zero

                    cmd.Parameters.Add("@STK_PQtyIN", SqlDbType.Decimal).Value = 1.00m;
                    cmd.Parameters.Add("@STK_PQtyOut", SqlDbType.Decimal).Value = 1.00m;
                }
                else {
                    cmd.Parameters.Add("@STK_QtyIN", SqlDbType.Decimal).Value = 0;     // zero
                    cmd.Parameters.Add("@STK_QtyOut", SqlDbType.Decimal).Value = qty;

                    cmd.Parameters.Add("@STK_PQtyIN", SqlDbType.Decimal).Value = 1.00m;
                    cmd.Parameters.Add("@STK_PQtyOut", SqlDbType.Decimal).Value = 1.00m;
                
                }


                cmd.Parameters.Add("@STK_Status", SqlDbType.VarChar).Value = "A";
                cmd.Parameters.Add("@STK_Date", SqlDbType.DateTime).Value = DateTime.Now;
                cmd.Parameters.Add("@STK_ODate", SqlDbType.DateTime).Value = DateTime.Now;
                cmd.Parameters.Add("@STK_GoDown", SqlDbType.VarChar).Value = man_godown.SelectedValue.ToString();
                cmd.Parameters.Add("@STK_Rate", SqlDbType.Decimal).Value = 0.00m;
                cmd.Parameters.Add("@STK_User", SqlDbType.Int).Value = 1;

                cmd.Parameters.Add("@STK_UUser", SqlDbType.VarChar).Value = DBNull.Value;
                cmd.Parameters.Add("@STK_UDate", SqlDbType.DateTime).Value = DBNull.Value;
                cmd.Parameters.Add("@STK_PRate", SqlDbType.Decimal).Value = DBNull.Value;
                cmd.Parameters.Add("@STK_GST", SqlDbType.Decimal).Value = DBNull.Value;
                cmd.Parameters.Add("@STK_Pcs", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@STK_Acc", SqlDbType.VarChar).Value = DBNull.Value;
                cmd.Parameters.Add("@STK_Branch", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@STK_Party", SqlDbType.VarChar).Value = DBNull.Value;
                cmd.Parameters.Add("@STK_Invno", SqlDbType.VarChar).Value = DBNull.Value;
                cmd.Parameters.Add("@STK_MRP", SqlDbType.Decimal).Value = DBNull.Value;
                cmd.Parameters.Add("@STK_UniqID", SqlDbType.VarChar).Value = DBNull.Value;
                cmd.Parameters.Add("@STK_SRate", SqlDbType.Decimal).Value = DBNull.Value;
                cmd.Parameters.Add("@STK_code", SqlDbType.VarChar).Value = DBNull.Value;
                cmd.Parameters.Add("@stk_serialno", SqlDbType.VarChar).Value = DBNull.Value;
                cmd.Parameters.Add("@stk_barcode", SqlDbType.VarChar).Value = DBNull.Value;
                cmd.Parameters.Add("@stk_size", SqlDbType.VarChar).Value = DBNull.Value;

                cmd.ExecuteNonQuery();
            }
        }

        public void fetch_record()
        {
            try
            {
                string condt = "";
                if (man_product_name.Text != "")
                {
                    condt = " and cus_hid='" + man_product_name.SelectedValue.ToString() + "'";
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
            ID2 = "0";
            fetch_combo();
            man_user.Text = "";
            man_product_name.Text = "";
            man_user.Focus();
            man_status.Text = "";
            man_qty.Text = "";
            man_user.Text = "";
            man_godown.SelectedIndex = -1;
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
            fetch_godown();
        }

        private void fetch_godown()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("select * from state_master");
                man_godown.DataSource = dbfunction.getTable("select * from  GoDown_Master where GM_Status='A'");
                man_godown.DisplayMember = "GM_Name";
                man_godown.ValueMember = "GM_ID";
                man_godown.SelectedIndex = -1;
            }
            catch { }
        }
        public void fetch_state()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("select * from state_master");
                man_product_name.DataSource = dbfunction.getTable("select * from Product_Master where pm_Status='A'");
                man_product_name.DisplayMember = "pm_name";
                man_product_name.ValueMember = "PM_id";
                man_product_name.SelectedIndex = -1;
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
                       
                        man_product_name.Text = dt.Rows[0]["HeadName"].ToString();
                        man_user.Text = dt.Rows[0]["Name"].ToString();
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

        private void man_manual_date_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) 
            {
                DataTable a = dbfunction.getTable(@"select man_id as [Id],man_status as [Status], man_product_name as [Product Name], man_qty as [Qty],GM_Name as [Godwen],man_manual_date as [Date],man_user as [User] from manual_adjust
                    left outer join GoDown_Master on man_godown = GM_ID  WHERE CONVERT(VARCHAR(10), man_manual_date, 120) ='" + man_manual_date.Text + "'");
                dataGridView1.DataSource = a;
                dbfunction.DGVStyle(dataGridView1, "", "");

            
            }
        }
    }
}

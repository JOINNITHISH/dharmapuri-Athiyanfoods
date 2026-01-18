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
using Shasun_Printing_Toll.Masters;

namespace Genuine_WS.Transaction
{
    public partial class Production_Entry : Form
    {
        public Production_Entry()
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
                    //if (cmb_Employee.Text == "")
                    //{
                    //    MessageBox.Show("Please Enter Valid Employee Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    //    cmb_Employee.Focus();
                    //    return;
                    //}
                    if (txt_Qty.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid Qty", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txt_Qty.Focus();
                        return;
                    }
                    else
                    {
                        if (txt_MixQty.Text == "")
                        {
                            txt_MixQty.Text = "0";
                        }
                        if (txt_MRP.Text == "")
                        {
                            txt_MRP.Text = "0";
                        }
                        SqlConnection con = new SqlConnection(connectionstring);
                        try
                        {
                            DataTable dt = new DataTable();
                            con.Open();
                            SqlCommand cmd = new SqlCommand();
                            cmd.Connection = con;
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.CommandText = "pr_insert_production_entry";
                            dbfunction.Query_Label = "pr_insert_production_entry";
                            cmd.Parameters.Add("@PE_ID", SqlDbType.Int).Value = id;
                            cmd.Parameters.Add("@PE_prodid", SqlDbType.Int).Value = pe_Product.SelectedValue.ToString();
                            cmd.Parameters.Add("@PE_qty", SqlDbType.Decimal).Value = txt_Qty.Text;
                            cmd.Parameters.Add("@PE_date", SqlDbType.DateTime).Value = pe_date.Value;
                            cmd.Parameters.Add("@PE_Branch", SqlDbType.Int).Value = pe_branch.SelectedValue.ToString();
                            cmd.Parameters.Add("@PE_empid", SqlDbType.Int).Value = "0";//cmb_Employee.SelectedValue.ToString();
                            cmd.Parameters.Add("@PE_mixqty", SqlDbType.Decimal).Value = txt_MixQty.Text;
                            cmd.Parameters.Add("@PE_user", SqlDbType.Decimal).Value = dbfunction.userid;
                            cmd.Parameters.Add("@PE_Quality", SqlDbType.VarChar).Value = cmb_Quality.Text;
                            cmd.Parameters.Add("@PE_size", SqlDbType.VarChar).Value = cmb_Size.Text;
                            cmd.Parameters.Add("@PE_Content", SqlDbType.VarChar).Value = cmb_Content.Text;
                            cmd.Parameters.Add("@PE_Mtr", SqlDbType.Decimal).Value = txt_MixQty.Text;
                            cmd.Parameters.Add("@PE_Supplier", SqlDbType.Int).Value = "0";
                            cmd.Parameters.Add("@PE_Code", SqlDbType.VarChar).Value = "-";
                            cmd.Parameters.Add("@PE_MRP", SqlDbType.Decimal).Value = txt_MRP.Text;
                            cmd.Parameters.Add("@PE_godown", SqlDbType.Int).Value = pe_godown.SelectedValue.ToString();
                           
                            //cmd.ExecuteNonQuery();
                            SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                            sqlDA.Fill(dt);
                            cmd.Connection.Close();

                            try
                            {
                                Common.stock_table.ins_stock(dt.Rows[0]["pe_prodid"].ToString(), "M", dt.Rows[0]["pe_qty"].ToString(), "1", pe_date.Value.ToString("yyyyMMdd"),
                                    pe_godown.SelectedValue.ToString(), "1", pe_branch.SelectedValue.ToString(), "0", dt.Rows[0]["pe_uniqueno"].ToString(), dt.Rows[0]["pe_uniqueno"].ToString(),
                                    "", dt.Rows[0]["pe_uniqueno"].ToString(), dt.Rows[0]["pe_recid"].ToString());

                                for (int i = 0; i < dt.Rows.Count; i++)
                                {
                                    Common.stock_table.ins_dc(int.Parse(pe_branch.SelectedValue.ToString()), int.Parse(dt.Rows[i]["pe_rawid"].ToString()),
                                                            decimal.Parse(dt.Rows[i]["pe_rawqty"].ToString()), pe_date.Value.ToString("yyyyMMdd"),
                                                            dt.Rows[i]["pe_uniqueno"].ToString(), 0, "M", dt.Rows[i]["pe_recid"].ToString(), 0, int.Parse(pe_godown.SelectedValue.ToString()), 0,
                                                            1, dt.Rows[i]["pe_uniqueno"].ToString(), "", "", 0, "");

                                }
                            }
                            catch { }

                            if (id == 0)
                            {
                                MessageBox.Show(cmb_Employee.Text + " Details Saved Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show(cmb_Employee.Text + " Details Updated Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }

                            fetch_record();
                            fetch_stockbal();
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
                DataTable dt = dbfunction.getTable("pr_fetch_production_ENtry '0','" + pe_date.Value.ToString("yyyyMMdd") + "'");
                dbfunction.Query_Label = "pr_fetch_production_ENtry";
                dataGridView1.DataSource = dt;
                dataGridView1.Columns[0].Width = 80;
                dataGridView1.Columns[1].Width = 80;
                dataGridView1.Columns[2].Width = 80;
                dataGridView1.Columns["MRP"].Visible = false;
                dataGridView1.Columns["Quality"].Visible = false;
                dataGridView1.Columns["Content"].Visible = false;
                dataGridView1.Columns["Size"].Visible = false;
                dataGridView1.Columns["ID"].Visible = false;
                dataGridView1.Columns["RecID"].Visible = false;
                int l = 0;
                for (int i = 0; i < (dataGridView1.Rows.Count) - 1; i++)
                {
                    try
                    {
                        l = int.Parse(dataGridView1.Rows[i].Cells[0].Value.ToString());
                    }
                    catch { }
                    try
                    {
                        if (l % 2 == 0)
                        {
                            dataGridView1.Rows[i].DefaultCellStyle.BackColor = Color.Honeydew;
                        }
                        else
                        {
                            dataGridView1.Rows[i].DefaultCellStyle.BackColor = Color.WhiteSmoke;
                        }
                    }
                    catch { }
                    for (int j = i + 1; j <= (dataGridView1.Rows.Count) - 1; j++)
                    {
                        if (dataGridView1.Rows[i].Cells["RecID"].Value.Equals(dataGridView1.Rows[j].Cells["RecID"].Value))
                        {
                            dataGridView1.Rows[j].Cells["ProductName"].Value = "";
                            dataGridView1.Rows[j].Cells["Qty"].Value = "";
                            //dataGridView1.Rows[j].Cells[4].Value = "";
                            //dataGridView1.Rows[j].Cells[5].Value = "";
                        }
                    }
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
            txt_Qty.Text = "";
            cmb_Employee.Focus();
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
            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_Branch_subid '" + dbfunction.Branch + "'");
                pe_branch.DataSource = dbfunction.dt_subbranch;
                pe_branch.DisplayMember = "Branch_Code";
                pe_branch.ValueMember = "Branch_ID";
                pe_branch.SelectedIndex = 0;
            }
            catch { }
            try
            {
                pe_godown.DataSource = dbfunction.dt_godown.Select("Status='A'").CopyToDataTable();
                pe_godown.DisplayMember = "Name";
                pe_godown.ValueMember = "ID";
                pe_godown.SelectedIndex = 0;
            }
            catch { }
            
            radioProduct.Checked = true;
            fetch_employee();
            fetch_combo();
            fetch_record();
            fetch_stockbal();
        }

        public void fetch_stockbal()
        {
            //try
            //{
            //    DataTable dt = dbfunction.getTable("select pm_name as Product,convert(decimal(18,2),isnull(sum((stk_qtyin/stk_pqtyin)-(STK_QtyOut/STK_PQtyOut)),0)) as Stock from Stock_Table "+
            //        "left outer join Product_Master on PM_id=STK_Prodid where (pm_type!='PRODUCT' and pm_type!='RAW MATERIAL') AND pm_Status='A' group by pm_name,pm_id");
            //    dataGridView2.DataSource = dt;
            //}
            //catch { }
        }

        public void fetch_combo()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from product_master where pm_status='A' and pm_type!='RAW MATERIAL'");
                pe_Product.DataSource = dt;
                pe_Product.DisplayMember = "pm_name";
                pe_Product.ValueMember = "pm_id";
                pe_Product.SelectedIndex = -1;
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.getTable("select distinct PE_Content as combo from production_Entry");
                cmb_Content.DataSource = dt;
                cmb_Content.DisplayMember = "combo";
                cmb_Content.ValueMember = "combo";
                cmb_Content.SelectedIndex = -1;
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.getTable("select distinct PE_Size as combo from production_Entry");
                cmb_Size.DataSource = dt;
                cmb_Size.DisplayMember = "combo";
                cmb_Size.ValueMember = "combo";
                cmb_Size.SelectedIndex = -1;
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.getTable("select distinct PE_Quality as combo from production_Entry");
                cmb_Quality.DataSource = dt;
                cmb_Quality.DisplayMember = "combo";
                cmb_Quality.ValueMember = "combo";
                cmb_Quality.SelectedIndex = -1;
            }
            catch { }
        }

        public void fetch_employee()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from employee_master where emp_status='A'");
                cmb_Employee.DataSource = dt;
                cmb_Employee.DisplayMember = "Emp_Name";
                cmb_Employee.ValueMember = "Emp_ID";
                cmb_Employee.SelectedIndex = -1;
            }
            catch { }

            //try
            //{
            //    DataTable dt = dbfunction.getTable("select * from Customer_master where cus_status='A'");
            //    cmb_Employee.DataSource = dt;
            //    cmb_Employee.DisplayMember = "Cus_Name";
            //    cmb_Employee.ValueMember = "Cus_ID";
            //    cmb_Employee.SelectedIndex = -1;
            //}
            //catch { }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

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
                    DialogResult result = MessageBox.Show("Do You Want to Delete Entry Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        string query = "insert into production_entry_delete select '" + dbfunction.userid + "',getdate(),* from production_entry where pe_recid='" +
                            dataGridView1.Rows[e.RowIndex].Cells["RecID"].Value.ToString() + "' ";
                        query += " delete from production_entry where pe_recid='" + dataGridView1.Rows[e.RowIndex].Cells["RecID"].Value.ToString() + "'";
                        query += " delete from stock_table where stk_tid='" + dataGridView1.Rows[e.RowIndex].Cells["RecID"].Value.ToString() + "' and stk_tstatus='M'";
                            dbfunction.getTable(query);

                        //DataTable dt = new DataTable();
                        //SqlConnection con = new SqlConnection(connectionstring);
                        //SqlCommand cmd = new SqlCommand("pr_delete_prodentry_id '" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "','" + dbfunction.userid + "'", con);
                        //dbfunction.Query_Label = "pr_delete_prodentry_id";
                        //cmd.Connection.Open();
                        //SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                        //sqlDA.Fill(dt);
                        //cmd.Connection.Close();
                        
                        fetch_record();
                    }
                }
            }
            catch { }
        }

        private void cmb_Employee_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_record();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show("Do you want to Print Label", " Press Yes", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (rs == DialogResult.Yes)
            {
                fetch_barcodeprn();
            }
        }
        string counts = "";
        string NOs = "";

        public void fetch_barcodeprn()
        {
            try
            {
                if (dataGridView1.Rows.Count > 1)
                {
                    if (txt_SQty.Text == "")
                    {
                        for (int j = 0; j < dataGridView1.Rows.Count - 1; j++)
                        {
                            int s = j + 1;
                            DataTable dnos = dbfunction.getTable("select convert(varchar,'" + s + "')");//+'-'+convert(varchar,'" + dataGridView1.Rows[j].Cells["Qty"].Value.ToString() + "')");
                    
                            txt_SQty.Text = Math.Ceiling((decimal.Parse(dataGridView1.Rows[j].Cells["Qty"].Value.ToString())/decimal.Parse(dbfunction.Barcode_Count))).ToString("0");
                            for (int i = 0; i < int.Parse(txt_SQty.Text.Trim()); i++)
                            {
                                string productname = "";
                                DataTable dprod = dbfunction.getTable("select convert(varchar(17),'" + dataGridView1.Rows[j].Cells["ProductName"].Value.ToString() + "')");
                                string text = "";
                                {
                                    text = System.IO.File.ReadAllText(@"" + dbfunction.Barcode_Label);
                                }
                                string ReplaceText1 = text.Replace("123456", dataGridView1.Rows[j].Cells["Barcode"].Value.ToString());
                                string ReplaceText2 = ReplaceText1.Replace("QLTY :", "QLTY : " + dataGridView1.Rows[j].Cells["Quality"].Value.ToString());
                                string ReplaceText3 = ReplaceText2.Replace("MRP  :", "MRP  : " + dataGridView1.Rows[j].Cells["MRP"].Value.ToString());

                                string ReplaceText4 = ReplaceText3.Replace("CONT :", "CONTENT : " + dataGridView1.Rows[j].Cells["Content"].Value.ToString());
                                string ReplaceText5 = ReplaceText4.Replace("SIZE :", "SIZE : " + dataGridView1.Rows[j].Cells["Size"].Value.ToString());
                                string ReplaceText6 = ReplaceText5.Replace("QTY  :", "QTY  : 1N");
                                //string ReplaceText7 = ReplaceText6.Replace("@NOS@", dataGridView1.Rows[j].Cells["S.No"].Value.ToString());
                                //string ReplaceText6 = ReplaceText5.Replace("@TRANSPORT@", textBox8.Text.Trim());
                                //string ReplaceText8 = ReplaceText7.Replace("MRP.500.00", "MRP." + dataGridView1.Rows[j].Cells["MRP"].Value.ToString());

                                RawPrinterHelper.SendStringToPrinter(dbfunction.Barcode_Printer, ReplaceText6);
                            }
                        }
                    }
                    else
                    {
                        // DataTable dt = dbFunctions.getTable("select sup_code from supplier_master where sup_id='" + cbcustomer.SelectedValue.ToString() + "'");
                        for (int i = 0; i < int.Parse(txt_SQty.Text.Trim()); i++)
                        {
                            string productname = "";
                            DataTable dprod = dbfunction.getTable("select convert(varchar(17),'" + dataGridView1.SelectedRows[0].Cells["ProductName"].Value.ToString() + "')");
                            string text = System.IO.File.ReadAllText(@"" + dbfunction.Barcode_Label);

                            string ReplaceText1 = text.Replace("123456", dataGridView1.SelectedRows[0].Cells["Barcode"].Value.ToString());
                            string ReplaceText2 = ReplaceText1.Replace("QLTY :", "QLTY : " + dataGridView1.SelectedRows[0].Cells["Quality"].Value.ToString());
                            string ReplaceText3 = ReplaceText2.Replace("MRP  :", "MRP  : " + dataGridView1.SelectedRows[0].Cells["MRP"].Value.ToString());

                            string ReplaceText4 = ReplaceText3.Replace("CONT :", "CONTENT : " + dataGridView1.SelectedRows[0].Cells["Content"].Value.ToString());
                            string ReplaceText5 = ReplaceText4.Replace("SIZE :", "SIZE : " + dataGridView1.SelectedRows[0].Cells["Size"].Value.ToString());
                            string ReplaceText6 = ReplaceText5.Replace("QTY  :", "QTY  : 1N");

                            //string ReplaceText6 = ReplaceText5.Replace("@TRANSPORT@", textBox8.Text.Trim());

                            RawPrinterHelper.SendStringToPrinter(dbfunction.Barcode_Printer, ReplaceText6);
                        }
                    }
                }
                txt_SQty.Text = "";
            }
            catch { }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pe_date_ValueChanged(object sender, EventArgs e)
        {
            fetch_record();
        }
    }
}

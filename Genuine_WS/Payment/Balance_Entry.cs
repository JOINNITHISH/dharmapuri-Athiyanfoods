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
    public partial class Balance_Entry : Form
    {
        String sqlText = string.Empty;
        public static String connection = System.Configuration.ConfigurationSettings.AppSettings["constr"];
        public Balance_Entry()
        {
            InitializeComponent();
        }
        int cuspoint_id = 0;
        int id = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            //SqlConnection con = new SqlConnection(connection);
            try
            {
                
                //SqlConnection con = new SqlConnection(connection);
                //con.Open();
                //SqlCommand cmd = new SqlCommand();
                //cmd.Connection = con;
                //cmd.CommandType = CommandType.StoredProcedure;
                //cmd.CommandText = "pr_insert_balance";
                //cmd.Parameters.Add("@Cus_point_rs", SqlDbType.VarChar).Value = cmb_name.Text;
                //cmd.Parameters.Add("@cus_point_date", SqlDbType.DateTime).Value = cus_point_date.Value;//.ToString("yyyyMMdd");
                //cmd.Parameters.Add("@cuspoint_id", SqlDbType.Int).Value = cuspoint_id.ToString();
                //cmd.ExecuteNonQuery();
                //MessageBox.Show("Points Updated Sucessfully");
                //cuspoint_id = 0;
                fetch_vno();
                //dbfunction.getTable("pr_insert_Balance_Entry '" + radio.ToString() + "','" + FDate.Value.ToString("yyyyMMdd") + "','" + cusid.ToString() + "','" + cmb_Remarks.Text + "','" + cmb_payment.Text + "','" + txt_Amount.Text + "','" + dbfunction.Branch + "','" + dbfunction.userid + "'");
                dbfunction.getTable("pr_insert_Balance '" + cusid.ToString() + "','" + txt_Vno.Text + "','" + FDate.Value.ToString("yyyyMMdd") + "','" +
                    cmb_Branch.SelectedValue.ToString() + "','BALANCE','" + FDate.Value.ToString("yyyyMMdd") + "','" + txt_Amount.Text 
                    + "','0',0,'"+cmb_type.SelectedValue.ToString()+"','CREDIT','" + txt_Vno.Text + "','BALANCE ENTRY','','" + dbfunction.userid + "','B',0,'" +
                    txt_Vno.Text + "','1','" + txt_Vno.Text + "','0',1,0"); 
                fetch_points();
                clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("" + ex.Message);
            }
        }

        public void clear()
        {
            cusid = 0;
            txt_Amount.Text = "";
            fetch_paytype();
            cmb_name.Text = "";
            cmb_name.Focus();
            label6.Text = "--";
            fetch_vno();
            DGV_Customer.Visible = false;
        }

        void fetch_points()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select CB_ID as ID,cus_name as PartyName,Cus_City as City,CB_UniqueNo as UniqueNo,CB_AmountIN as Amount,CB_Remarks as Remarks from Balance left outer join customer_master on CB_Cusid=cus_id where CB_TType='BALANCE' and (cus_pstatus='"+cmb_type.SelectedValue.ToString()+"') and convert(varchar,CB_Date,112)='" + 
                    FDate.Value.ToString("yyyyMMdd") + "' and CB_Branch='" + cmb_Branch.SelectedValue.ToString() + "'");
                dataGridView1.DataSource = dt;
                dataGridView1.Columns[0].Width = 50;
                //dataGridView1.Columns[0].Visible = false;
                dataGridView1.Columns[1].Visible = false;
            }
            catch { }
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
                DataTable dt = dbfunction.dt_Ref.Select("Group='Party Type'").CopyToDataTable();//.getTable("select * from state_master");
                cmb_type.DataSource = dt;
                cmb_type.DisplayMember = "Name";
                cmb_type.ValueMember = "Code";
                cmb_type.SelectedIndex = 0;
                fetch_customer(cmb_type.SelectedValue.ToString());
            }
            catch { }//radioSales.Checked = true;
            getbackcolor();
            fetch_paytype();
            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_Branch_subid '" + dbfunction.Branch + "'");
                cmb_Branch.DataSource = dbfunction.dt_subbranch;
                cmb_Branch.DisplayMember = "Branch_Code";
                cmb_Branch.ValueMember = "Branch_ID";
                cmb_Branch.SelectedIndex = 0;
            }
            catch { }
            fetch_vno();
            fetch_points();
        }

        public void fetch_vno()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select 'BAL'+convert(varchar,'"+cmb_Branch.SelectedValue.ToString()+"')+convert(varchar,RIGHT('00'+'"+dbfunction.userid
                    +"',2))+'/'+convert(varchar,isnull(max(CONVERT(int,substring(CB_UniqueNo,8,100))),0)+1) from balance where CB_TType='BALANCE'");
                txt_Vno.Text = dt.Rows[0][0].ToString();
            }
            catch { }
        }

        public void fetch_paytype()
        {
            //try
            //{
            //    DataTable dt = dbfunction.getTable("pr_fetch_payment_type");
            //    cmb_payment.DataSource = dt;
            //    cmb_payment.DisplayMember = "PaymentType";
            //    cmb_payment.ValueMember = "ID";
            //    cmb_payment.SelectedIndex = 0;
            //}
            //catch { }

            try
            {
                DataTable dt = dbfunction.getTable("select distinct CB_Remarks from Balance where CB_TType='BALANCE'");
                cmb_Remarks.DataSource = dt;
                cmb_Remarks.DisplayMember = "CB_Remarks";
                cmb_Remarks.ValueMember = "CB_Remarks";
                cmb_Remarks.SelectedIndex = -1;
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

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                try
                {
                     DialogResult result = MessageBox.Show("Do You Want to Delete Entry Amount, Press YES", "Alcove", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
                     if (result == DialogResult.Yes)
                     {
                         dbfunction.getTable("delete from Balance where CB_id='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                     }
                }
                catch { }
                fetch_points();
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
                if (cmb_name.Text == "")
                {
                    (DGV_Customer.DataSource as DataTable).DefaultView.RowFilter = "";
                    DGV_Customer.Visible = false;
                }
                else
                {
                    DGV_Customer.Visible = true;
                    DGV_Customer.BringToFront();
                    (DGV_Customer.DataSource as DataTable).DefaultView.RowFilter = "ContactNo like '" + cmb_name.Text + "%' or Party like '" + cmb_name.Text + "%'";
                    if (DGV_Customer.Rows.Count > 1)
                    {
                        DGV_Customer.Visible = true;
                    }
                }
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
                            label6.Text = "ContactNo : " + DGV_Customer.SelectedRows[0].Cells["ContactNo"].Value.ToString() + ", City : " + DGV_Customer.SelectedRows[0].Cells["City"].Value.ToString();
                            cmb_name.Text = DGV_Customer.SelectedRows[0].Cells["Party"].Value.ToString();
                            //cmb_city.Text = DGV_Customer.SelectedRows[0].Cells["Address"].Value.ToString();
                            DGV_Customer.Visible = false;
                            //fetch_record();
                        }
                        else
                        {
                            cmb_name.Focus();
                        }
                    }
                    catch
                    {
                        cmb_name.Focus();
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
            fetch_customer(cmb_type.SelectedValue.ToString());
            fetch_points();
        }

        private void cmb_Branch_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_vno();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            fetch_points();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            dbfunction.ExportExcel(dataGridView1, "Balance");
        }
    }
}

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
    public partial class Reference_master : Form
    {
        public Reference_master()
        {
            InitializeComponent();
        }

        private void Reference_master_Load(object sender, EventArgs e)
        {
            dbfunction.DGVStyle(dataGridView1, "2", "");
            Load_RG_vDescription();
            display();
        }

        public void Load_RG_vDescription()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from Reference_Group where RG_vStatus='A' order by RG_vDescription asc");
                RGV_iRG_ID.DataSource = dt;
                RGV_iRG_ID.DisplayMember = "RG_vDescription";
                RGV_iRG_ID.ValueMember = "RG_iID";
                RGV_iRG_ID.SelectedIndex = -1;
            }
            catch { }
        }

        public void display()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select RGV_iID as ID, RGV_vCode as Code, RGV_vDesciption as Description, username as [Updated By],RGV_remarks as Remarks,RGV_Orderby as OrderBy from ReferenceGroup_Value left outer join user_mst on convert(varchar,useriid)=RGV_vUpdatedBy where RGV_vStatus='A' and RGV_iRG_ID=" + RGV_iRG_ID.SelectedValue.ToString());
                dataGridView1.DataSource = dt;
                dataGridView1.Columns[0].Width = 80;
                dataGridView1.Columns[1].Width = 80;
            }
            catch { }
        }


        public void Clear()
        {
            dbfunction.load_ref();
            RGV_iRG_ID.Text = "";
            RGV_vCode.Text = "";
            RGV_vDesciption.Text = "";
            txt_Order.Text = "";
           //  RGV_vUpdatedBy.Text = "";
            button1.Text = "&Save    ";
            Get_RGV_vCode();
        }
        public void Get_RGV_vCode()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select isnull(max(cast(right(RGV_vCode,3)as int)),0)+1 as vCode from ReferenceGroup_Value  where RGV_iRG_ID=" + RGV_iRG_ID.SelectedValue + "  and isnumeric(right(RGV_vCode,3))=1 ");
                RGV_vCode.Text = dt.Rows[0][0].ToString();
            }
            catch { }
        }

        string ErrorMessage = "";
        public bool Validate()
        {


            if ((string.IsNullOrEmpty(RGV_iRG_ID.Text.Trim())))
            {
                ErrorMessage = "Type Should Not be Empty";
                RGV_iRG_ID.Focus();
                return true;
            }


            if ((string.IsNullOrEmpty(RGV_vCode.Text.Trim())))
            {
                ErrorMessage = "Code Should Not be Empty";
                RGV_vCode.Focus();
                return true;
            }
            if ((string.IsNullOrEmpty(RGV_vDesciption.Text.Trim())))
            {
                ErrorMessage = "Description Should Not be Empty";
                RGV_vDesciption.Focus();
                return true;
            }
            return false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Validate())
            {
                MessageBox.Show(ErrorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (txt_Order.Text == "")
            {
                txt_Order.Text = "0";
            }
            
            if (button1.Text.ToString().Equals("&Update"))
            {
                Update();
                RGV_vDesciption.Focus();
            }
            else
            {
                if (RGV_iRG_ID.SelectedValue.ToString() == "3")
                {
                    DataTable dt = dbfunction.getTable("select * from ReferenceGroup_Value where RGV_iRG_ID=3 and RGV_vstatus='D' order by RGV_iid asc");
                    if (dt.Rows.Count > 0)
                    {
                        ID = int.Parse(dt.Rows[0]["RGV_iid"].ToString());
                        Update();
                    }
                    else
                    {
                        MessageBox.Show("Sorry Already 4 Margin Type is Created", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                    return;
                }
                insert();
                RGV_vDesciption.Focus();
            }
            dbfunction.load_ref();
            //dbFunctions.load_Reference();
        }
        public void insert()
        {
            SqlConnection con = new SqlConnection(dbfunction.connection);
            try
            {
                con.Open();
                SqlCommand com = new SqlCommand();
                com.Connection = con;
                com.CommandType = CommandType.Text;
                DataTable dd = dbfunction.getTable("select isnull(max(RGV_iID),0)+1 from ReferenceGroup_Value");
                com.CommandText = "insert into ReferenceGroup_Value ( RGV_iID, RGV_iRG_ID, RGV_vCode, RGV_Line, RGV_vDesciption, RGV_vUpdatedBy, RGV_dUpdateDate, RGV_vStatus,RGV_remarks,RGV_Orderby ) Values ( @RGV_iID, @RGV_iRG_ID, @RGV_vCode, @RGV_Line, @RGV_vDesciption, @RGV_vUpdatedBy, getdate(), 'A', @RGV_remarks,@RGV_Orderby)";
                com.Parameters.Add("@RGV_iID", SqlDbType.VarChar).Value = dd.Rows[0][0].ToString();
                com.Parameters.Add("@RGV_iRG_ID", SqlDbType.VarChar).Value = RGV_iRG_ID.SelectedValue.ToString();
                com.Parameters.Add("@RGV_vCode", SqlDbType.VarChar).Value = RGV_vCode.Text.ToString();
                com.Parameters.Add("@RGV_Line", SqlDbType.VarChar).Value = "";// RGV_Line.Text.ToString();
                com.Parameters.Add("@RGV_vDesciption", SqlDbType.VarChar).Value = RGV_vDesciption.Text.ToString();
                com.Parameters.Add("@RGV_vUpdatedBy", SqlDbType.VarChar).Value = dbfunction.userid;
                com.Parameters.Add("@RGV_remarks", SqlDbType.VarChar).Value = cmb_remarks.Text;
                com.Parameters.Add("@RGV_Orderby", SqlDbType.VarChar).Value = txt_Order.Text;
                com.ExecuteNonQuery();
                com.Connection.Close();
                MessageBox.Show("Details Saved Successfully ", "Sucess", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Clear();
                display();
            }
            catch (Exception Ex)
            {
                //dbFunctions.Logs(Ex.Message, dbFunctions.username);
                MessageBox.Show(Ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        int ID = 0;
        public void Update()
        {
            SqlConnection con = new SqlConnection(dbfunction.connection);
            try
            {
                con.Open();
                SqlCommand com = new SqlCommand();
                com.Connection = con;
                com.CommandType = CommandType.Text;
                com.CommandText = "update ReferenceGroup_Value Set RGV_vstatus='A',RGV_iID=@RGV_iID, RGV_iRG_ID=@RGV_iRG_ID, RGV_Line=@RGV_Line, RGV_vCode=@RGV_vCode, RGV_vDesciption=@RGV_vDesciption, RGV_vUpdatedBy=@RGV_vUpdatedBy,RGV_remarks=@RGV_remarks,RGV_Orderby=@RGV_Orderby where RGV_iID=@RGV_iID ";
                com.Parameters.Add("@RGV_iID", SqlDbType.VarChar).Value = ID;
                com.Parameters.Add("@RGV_iRG_ID", SqlDbType.VarChar).Value = RGV_iRG_ID.SelectedValue.ToString();
                com.Parameters.Add("@RGV_vCode", SqlDbType.VarChar).Value = RGV_vCode.Text.ToString();
                com.Parameters.Add("@RGV_Line", SqlDbType.VarChar).Value = "";//RGV_Line.Text.ToString();
                com.Parameters.Add("@RGV_vDesciption", SqlDbType.VarChar).Value = RGV_vDesciption.Text.ToString();
                com.Parameters.Add("@RGV_vUpdatedBy", SqlDbType.VarChar).Value = dbfunction.userid;
                com.Parameters.Add("@RGV_remarks", SqlDbType.VarChar).Value = cmb_remarks.Text;
                com.Parameters.Add("@RGV_Orderby", SqlDbType.VarChar).Value = txt_Order.Text;
                com.ExecuteNonQuery();
                com.Connection.Close();
                MessageBox.Show("Details Updated Successfully ", "Sucess", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Clear();
                display();
            }
            catch (Exception Ex)
            {
                //dbFunctions.Logs(Ex.Message, dbFunctions.username);
                MessageBox.Show(Ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public void Edit()
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataTable dt = dbfunction.getTable("select * from  ReferenceGroup_Value where  RGV_iID=" + dataGridView1.SelectedRows[0].Cells["ID"].Value.ToString());
                ID = int.Parse(dt.Rows[0]["RGV_iID"].ToString());
                RGV_iRG_ID.SelectedValue = dt.Rows[0]["RGV_iRG_ID"].ToString();
                //RGV_Line.Text = dt.Rows[0]["RGV_Line"].ToString();
                RGV_vCode.Text = dt.Rows[0]["RGV_vCode"].ToString();
                RGV_vDesciption.Text = dt.Rows[0]["RGV_vDesciption"].ToString();
                cmb_remarks.Text = dt.Rows[0]["RGV_remarks"].ToString();
                txt_Order.Text = dt.Rows[0]["RGV_Orderby"].ToString();
                button1.Text = "&Update";
            }
            else
            {
                MessageBox.Show("Please Select Row", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public void Delete()
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("Are You Sure Want to Delete Press YES", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (result == DialogResult.Yes)
                {
                    DataTable dt = dbfunction.getTable("update ReferenceGroup_Value Set RGV_vStatus='D' where RGV_iID= " + dataGridView1.SelectedRows[0].Cells["ID"].Value.ToString());
                    MessageBox.Show("Deleted Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    display();
                    Clear();
                }
            }
            else
            {
                MessageBox.Show("Please Select Row", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RGV_iRG_ID_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from Reference_Group where RG_ParentID='" + RGV_iRG_ID.SelectedValue.ToString() + "'");
                if(dt.Rows.Count>0)
                {
                    RGV_vCode.Enabled = false;
                    //cmb_remarks.Enabled = false;
                    string condt = "";
                    dt = dbfunction.getTable("select RGV_vDesciption as Code from ReferenceGroup_Value where RGV_iRG_ID='" + dt.Rows[0]["RG_iID"] + "'");
                    cmb_remarks.DataSource = dt;
                    cmb_remarks.DisplayMember = "Code";
                    cmb_remarks.ValueMember = "Code";
                    cmb_remarks.SelectedIndex = 0;
                    //cmb_remarks.DropDown();
                }
                else
                {
                    RGV_vCode.Enabled = true;
                    cmb_remarks.Enabled = true;
                    cmb_remarks.DataSource = dt;
                    cmb_remarks.DisplayMember = "RG_VCode";
                    cmb_remarks.ValueMember = "RG_VCode";
                    cmb_remarks.SelectedIndex = -1;
                }
                display();
                Get_RGV_vCode();
            }
            catch { }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                Edit();
            }
            if (e.ColumnIndex == 1)
            {
                Delete();
            }
        }

        private void RGV_iRG_ID_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

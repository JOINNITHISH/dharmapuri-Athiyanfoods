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
    public partial class Payment_Type : Form
    {
        String sqlText = string.Empty;
        public static String connection = System.Configuration.ConfigurationSettings.AppSettings["constr"];
        public Payment_Type()
        {
            InitializeComponent();
        }
        int cuspoint_id = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            //SqlConnection con = new SqlConnection(connection);
            try
            {
                
                SqlConnection con = new SqlConnection(connection);
                con.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "pr_insert_payment_type";
                cmd.Parameters.Add("@PAY_Type", SqlDbType.VarChar).Value = txt_TypeName.Text;
                cmd.Parameters.Add("@PAY_AccName", SqlDbType.VarChar).Value = txt_AccName.Text;//.ToString("yyyyMMdd");
                cmd.Parameters.Add("@PAY_ID", SqlDbType.Int).Value = cuspoint_id.ToString();
                cmd.ExecuteNonQuery();
                if (cuspoint_id == 0)
                {
                    MessageBox.Show("Payment Detail Saved Sucessfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Payment Detail Updated Sucessfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                cuspoint_id = 0;
                fetch_points();
                txt_AccName.Text = "";
                txt_TypeName.Text = "";
                txt_TypeName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("" + ex.Message);
            }

        }
        void fetch_points()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_payment_type");
                dataGridView1.DataSource = dt;
                dataGridView1.Columns[0].Width = 50;
                dataGridView1.Columns[1].Width = 50;
                //dataGridView1.Columns[0].Visible = false;
                dataGridView1.Columns["ID"].Visible = false;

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
            getbackcolor();
            fetch_points();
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
                        panel1.BackColor = Color.FromArgb(Convert.ToInt32(dt.Rows[0]["Panel_Color"].ToString(), 16));
                    }
                    catch
                    {
                        panel1.BackColor = Color.FromName(dt.Rows[0]["Panel_Color"].ToString());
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
                    DialogResult result = MessageBox.Show("Are You Sure You Want to Delete Type Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("UPDATE payment_type set pay_status='D' where pay_id='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                    }
                }
                catch { }
                fetch_points();
            }

            if (e.ColumnIndex == 0)
            {
                try
                {
                    cuspoint_id = int.Parse(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString());
                    txt_TypeName.Text = dataGridView1.Rows[e.RowIndex].Cells["PaymentType"].Value.ToString();
                    txt_AccName.Text = dataGridView1.Rows[e.RowIndex].Cells["AccName"].Value.ToString();
                    txt_TypeName.Focus();
                }
                catch { }
            }
        }
    }
}

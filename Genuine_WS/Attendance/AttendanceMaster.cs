using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;



namespace Genuine_WS.Atendance
{
    public partial class AttendanceMaster : Form
    {
        public static string connection = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
        public AttendanceMaster()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        int isloaded = 0;
        private void Measurement_Master_Load(object sender, EventArgs e)
        {

            FETCH_MEASURE();

            isloaded = 1;
        }
        
        private void FETCH_MEASURE()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_todayAttandance '" + dateTimePicker1.Value.ToString("yyyyMMdd") + "'");
                dataGridView1.Columns[0].Visible = false;

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (isloaded == 0)
                        dataGridView1.Rows.Add();
                    int id = int.Parse(dt.Rows[i]["Id"].ToString());
                    string name = dt.Rows[i]["Name"].ToString();
                    int present = int.Parse(dt.Rows[i]["Present"].ToString());
                    int weekhalf = int.Parse(dt.Rows[i]["WeekHalf"].ToString());
                    int leave = int.Parse(dt.Rows[i]["Leave"].ToString());
                    int Halfday = int.Parse(dt.Rows[i]["HalfDay"].ToString());
                    int OT = int.Parse(dt.Rows[i]["OT"].ToString());
                    decimal Advance = decimal.Parse(dt.Rows[i]["Advance"].ToString());
                    dataGridView1["Id", i].Value = id;
                    dataGridView1["Name", i].Value = name;
                    dataGridView1["Present", i].Value = present;
                    dataGridView1["WeekHalf", i].Value = weekhalf;
                    dataGridView1["Leave", i].Value = leave;
                    dataGridView1["HalfDay", i].Value = Halfday;
                    dataGridView1["OT", i].Value = OT;
                    dataGridView1["Advance", i].Value = Advance;
                }
            }
            catch { }
        }
        string er = "";
        bool validate()
        {
            
            return true;
        }
        private void Master_Click(object sender, EventArgs e)
        {
           
            if (!Validate())
            {
                MessageBox.Show(er);
                return;
            }
            try
            {
                for (int i = 0; i < dataGridView1.Rows.Count - 1;i++)
                {
                    DataTable dt = dbfunction.getTable("pr_insert_AttandanceMaster '" + dataGridView1["Id", i].Value.ToString() + "','" + dataGridView1["Present", i].Value.ToString() + "','" + dataGridView1["WeekHalf", i].Value.ToString() + "','" + dataGridView1["Leave", i].Value.ToString() + "','" + dateTimePicker1.Value.ToString("yyyyMMdd") + "','" + dataGridView1["HalfDay", i].Value.ToString() + "','" + dataGridView1["OT", i].Value.ToString() + "','" + dataGridView1["Advance", i].Value.ToString() + "'");

                    //SqlConnection con = new SqlConnection(connection);
                    //con.Open();
                    //SqlCommand cmm = new SqlCommand();
                    //cmm.Connection = con;
                    //cmm.CommandType = CommandType.StoredProcedure;
                    //cmm.CommandText = "pr_insert_AttandanceMaster";
                    //cmm.Parameters.Add("@At_Empid", SqlDbType.Int).Value = dataGridView1["Id", i].Value.ToString();
                    //cmm.Parameters.Add("@At_Present", SqlDbType.Int).Value = dataGridView1["Present", i].Value.ToString();
                    //cmm.Parameters.Add("@At_WeekHalf", SqlDbType.Int).Value = dataGridView1["WeekHalf", i].Value.ToString();
                    //cmm.Parameters.Add("@At_Leave", SqlDbType.Int).Value = dataGridView1["Leave", i].Value.ToString();
                    //cmm.Parameters.Add("@At_HalfDay", SqlDbType.Int).Value = dataGridView1["HalfDay", i].Value.ToString();
                    //cmm.Parameters.Add("@date", SqlDbType.DateTime).Value = DateTime.Parse(dateTimePicker1.Value.ToString("yyyy-MM-dd"));

                    //cmm.ExecuteNonQuery();
                   
                }
                MessageBox.Show("Record Saved Successfully");
                
            }
            catch (Exception ex) {
                MessageBox.Show("Error :  "+ex.Message);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.ColumnIndex == 3)
            //{
            //    int idx = int.Parse(dataGridView1.Rows[e.RowIndex].Cells["Type_id"].Value.ToString());
            //    DialogResult rs = MessageBox.Show("Do you want delete?","Delete",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);
            //    if (rs == DialogResult.Yes)
            //    {

            //        DataTable dt = dbFunctions.getTable("delete from measurement_table where Type_id='" + idx + "'");
            //        MessageBox.Show("delete successfully");
            //        FETCH_MEASURE();

            //    }
            //}
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            FETCH_MEASURE();
        }
    }
}

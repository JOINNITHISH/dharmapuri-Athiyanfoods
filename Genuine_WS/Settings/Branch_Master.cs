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

namespace Genuine_WS.Settings
{
    public partial class Branch_Master : Form
    {
        private const int cs_shadow = 0x00020000;
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= cs_shadow;
                return cp;
            }
        }
        public Branch_Master()
        {
            InitializeComponent();
        }
        int id = 0;
        void clear()
        {
            id = 0;
            //txt_password.Text = "";
            txt_name.Text = "";
            cmb_State.Text = "";
            //cmb_rights.Text = "";
            txt_name.Focus();
        }
        string status = "";
        void fetch_suppliers()
        {
            try
            {
                if (radioButton1.Checked == true)
                {
                    status = "A";
                }
                if (radioButton2.Checked == true)
                {
                    status = "D";
                }
                DataTable dt = dbfunction.getTable("pr_fetch_branchMaster");
                dataGridView1.DataSource = dt;
                dataGridView1.Columns[0].Width = 50;
                dataGridView1.Columns[1].Width = 50;
                dataGridView1.Columns[2].Width = 80;
                dataGridView1.Columns[0].Frozen = true;
                dataGridView1.Columns[1].Frozen = true;
                dataGridView1.Columns[2].Frozen = true;
                dataGridView1.Columns[3].Visible = false;
                ((DataGridViewImageColumn)dataGridView1.Columns["Image"]).ImageLayout = DataGridViewImageCellLayout.Zoom;
                //dataGridView1.Columns[3].Width = 300;
                if (radioButton1.Checked == true)
                {
                    dataGridView1.Columns[0].Visible = true;
                    dataGridView1.Columns[1].Visible = true;
                    dataGridView1.Columns[2].Visible = false;
                }
                if (radioButton2.Checked == true)
                {
                    dataGridView1.Columns[0].Visible = false;
                    dataGridView1.Columns[1].Visible = false;
                    dataGridView1.Columns[2].Visible = true;
                }
            }
            catch { }
        }

        public static String connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
        private void button1_Click(object sender, EventArgs e)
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
                    cmd.CommandText = "pr_insert_branch_Master";
                    dbfunction.Query_Label = "pr_insert_branch_Master";
                    cmd.Parameters.Add("@branch_id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@branch_name", SqlDbType.VarChar).Value = txt_name.Text;
                    cmd.Parameters.Add("@branch_address1", SqlDbType.VarChar).Value =txt_Addr.Text;
                    cmd.Parameters.Add("@branch_address2", SqlDbType.VarChar).Value = txt_Addr2.Text;
                    cmd.Parameters.Add("@branch_phone1", SqlDbType.VarChar).Value = txt_PhNo1.Text;
                    cmd.Parameters.Add("@branch_phone2", SqlDbType.VarChar).Value = txt_PhNo2.Text;
                    cmd.Parameters.Add("@branch_GSTNo", SqlDbType.VarChar).Value = txt_GSTIN.Text;
                    cmd.Parameters.Add("@branch_State", SqlDbType.VarChar).Value = cmb_State.Text;
                    cmd.Parameters.Add("@branch_statecode", SqlDbType.VarChar).Value = txt_SCode.Text;
                    cmd.Parameters.Add("@branch_bank", SqlDbType.VarChar).Value = cmb_Bank.Text;
                    cmd.Parameters.Add("@branch_Accno", SqlDbType.VarChar).Value = txt_AccNo.Text;
                    cmd.Parameters.Add("@branch_ifsc", SqlDbType.VarChar).Value = txt_IFSC.Text;
                    cmd.Parameters.Add("@branch_printer", SqlDbType.VarChar).Value = "";
                    cmd.Parameters.Add("@branch_Terms1", SqlDbType.VarChar).Value = txt_Terms1.Text;
                    cmd.Parameters.Add("@branch_Terms2", SqlDbType.VarChar).Value = txt_Terms2.Text;
                    cmd.Parameters.Add("@branch_Terms3", SqlDbType.VarChar).Value = txt_Terms3.Text;
                    cmd.Parameters.Add("@branch_Terms4", SqlDbType.VarChar).Value = txt_Terms4.Text;
                    cmd.Parameters.Add("@branch_Type", SqlDbType.VarChar).Value = cmb_Type.Text;
                    cmd.Parameters.Add("@branch_billcode", SqlDbType.VarChar).Value = txt_BillCode.Text;
                    cmd.Parameters.Add("@branch_image", SqlDbType.Image).Value = img;
                    cmd.Parameters.Add("@Branch_BGImg", SqlDbType.Image).Value = img1;
                    cmd.Parameters.Add("@branch_code", SqlDbType.VarChar).Value = txt_BCode.Text;
                    cmd.Parameters.Add("@Branch_SalBill", SqlDbType.VarChar).Value = cmb_salbill.Text;
                    cmd.ExecuteNonQuery();
                    cmd.Connection.Close();
                }
                catch (Exception ex)
                {
                    con.Close();
                    con.Open();
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "pr_insert_branch_Master_woimage";
                    dbfunction.Query_Label = "pr_insert_branch_Master_woimage";
                    cmd.Parameters.Add("@branch_id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@branch_name", SqlDbType.VarChar).Value = txt_name.Text;
                    cmd.Parameters.Add("@branch_address1", SqlDbType.VarChar).Value = txt_Addr.Text;
                    cmd.Parameters.Add("@branch_address2", SqlDbType.VarChar).Value = txt_Addr2.Text;
                    cmd.Parameters.Add("@branch_phone1", SqlDbType.VarChar).Value = txt_PhNo1.Text;
                    cmd.Parameters.Add("@branch_phone2", SqlDbType.VarChar).Value = txt_PhNo2.Text;
                    cmd.Parameters.Add("@branch_GSTNo", SqlDbType.VarChar).Value = txt_GSTIN.Text;
                    cmd.Parameters.Add("@branch_State", SqlDbType.VarChar).Value = cmb_State.Text;
                    cmd.Parameters.Add("@branch_statecode", SqlDbType.VarChar).Value = txt_SCode.Text;
                    cmd.Parameters.Add("@branch_bank", SqlDbType.VarChar).Value = cmb_Bank.Text;
                    cmd.Parameters.Add("@branch_Accno", SqlDbType.VarChar).Value = txt_AccNo.Text;
                    cmd.Parameters.Add("@branch_ifsc", SqlDbType.VarChar).Value = txt_IFSC.Text;
                    cmd.Parameters.Add("@branch_printer", SqlDbType.VarChar).Value = "";
                    cmd.Parameters.Add("@branch_Terms1", SqlDbType.VarChar).Value = txt_Terms1.Text;
                    cmd.Parameters.Add("@branch_Terms2", SqlDbType.VarChar).Value = txt_Terms2.Text;
                    cmd.Parameters.Add("@branch_Terms3", SqlDbType.VarChar).Value = txt_Terms3.Text;
                    cmd.Parameters.Add("@branch_Terms4", SqlDbType.VarChar).Value = txt_Terms4.Text;
                    cmd.Parameters.Add("@branch_Type", SqlDbType.VarChar).Value = cmb_Type.Text;
                    cmd.Parameters.Add("@branch_billcode", SqlDbType.VarChar).Value = txt_BillCode.Text;
                    cmd.Parameters.Add("@branch_code", SqlDbType.VarChar).Value = txt_BCode.Text;
                    cmd.Parameters.Add("@Branch_SalBill", SqlDbType.VarChar).Value = cmb_salbill.Text;
                    cmd.ExecuteNonQuery();
                    cmd.Connection.Close();
                    //MessageBox.Show("Error : " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                if (id == 0)
                {
                    MessageBox.Show(txt_name.Text + " Details Saved Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(txt_name.Text + " Details Updated Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                fetch_suppliers();
                //fetch_record();
                clear();
            }
            catch { }
        }

        private void Supplier_Master_Load(object sender, EventArgs e)
        {
            radioButton1.Checked = true;
            //fetch_rights();
            //fetch_Branch();
            getbackcolor();
            //fetch_suppliers();
        }

        public void fetch_Branch()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from branch_master where branch_Status='A'");
                cmb_State.DataSource = dt;
                cmb_State.DisplayMember = "branch_Name";
                cmb_State.ValueMember = "branch_ID";
                cmb_State.SelectedIndex = -1;
            }
            catch { }
        }

        public void fetch_rights()
        {
            try
            {
               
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


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                try
                {
                    id = int.Parse(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString());
                    DataTable dt = dbfunction.getTable("select * from branch_master where branch_id='" + id.ToString() + "'");
                    if (dt.Rows.Count > 0)
                    {
                        txt_name.Text = dt.Rows[0]["Branch_Name"].ToString();
                        txt_Addr.Text = dt.Rows[0]["Branch_Address1"].ToString();
                        txt_Addr2.Text = dt.Rows[0]["Branch_Address2"].ToString();
                        txt_PhNo1.Text = dt.Rows[0]["Branch_Phone1"].ToString();
                        txt_PhNo2.Text = dt.Rows[0]["Branch_Phone2"].ToString();
                        txt_Terms1.Text = dt.Rows[0]["Branch_Terms1"].ToString();
                        txt_Terms2.Text = dt.Rows[0]["Branch_Terms2"].ToString();
                        txt_Terms3.Text = dt.Rows[0]["Branch_Terms3"].ToString();
                        txt_Terms4.Text = dt.Rows[0]["Branch_Terms4"].ToString();
                        txt_GSTIN.Text = dt.Rows[0]["Branch_GSTNo"].ToString();
                        cmb_State.Text = dt.Rows[0]["Branch_State"].ToString();
                        txt_SCode.Text = dt.Rows[0]["Branch_StateCode"].ToString();
                        txt_BillCode.Text = dt.Rows[0]["Branch_BillCode"].ToString();
                        txt_BCode.Text = dt.Rows[0]["Branch_Code"].ToString();
                        txt_AccNo.Text = dt.Rows[0]["Branch_AccNo"].ToString();
                        txt_IFSC.Text = dt.Rows[0]["Branch_IFSC"].ToString();
                        cmb_Type.Text = dt.Rows[0]["Branch_Type"].ToString();
                        cmb_Bank.Text = dt.Rows[0]["Branch_Bank"].ToString();
                        cmb_salbill.Text = dt.Rows[0]["Branch_SalBill"].ToString();
                        img = (byte[])dt.Rows[0]["Branch_image"];//dgvcustomer.Rows[e.RowIndex].Cells["Photo"].Value;
                        imageData =
                            (byte[])dt.Rows[0]["Branch_image"];//dgvcustomer.Rows[e.RowIndex].Cells["Photo"].Value;
                        Image newImage1;
                        using (MemoryStream ms = new MemoryStream(imageData, 0, imageData.Length))
                        {
                            ms.Write(imageData, 0, imageData.Length);
                            newImage1 = Image.FromStream(ms, true);
                        }
                        pictureBox1.Image = newImage1;
                        pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;

                        img1 = (byte[])dt.Rows[0]["Branch_BGImg"];//dgvcustomer.Rows[e.RowIndex].Cells["Photo"].Value;
                        imageData =
                            (byte[])dt.Rows[0]["Branch_BGImg"];//dgvcustomer.Rows[e.RowIndex].Cells["Photo"].Value;
                        //Image newImage1;
                        using (MemoryStream ms = new MemoryStream(imageData, 0, imageData.Length))
                        {
                            ms.Write(imageData, 0, imageData.Length);
                            newImage1 = Image.FromStream(ms, true);
                        }
                        pictureBox2.Image = newImage1;
                        pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    else
                    {
                        id = 0;
                    }
                }
                catch { }
            }
            if (e.ColumnIndex == 1)
            {
                try
                {
                    DialogResult result = MessageBox.Show("Do You Want to Delete Branch Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("update branch_master set branch_status='D' where branch_id='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        fetch_suppliers();
                    }
                }
                catch { }
            }
            if (e.ColumnIndex == 2)
            {
                try
                {
                    DialogResult result = MessageBox.Show("Do You Want to Re-Active Branch Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("update branch_master set branch_status='A' where branch_id='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        fetch_suppliers();
                    }
                }
                catch { }
            }
        }

        byte[] imageData;
        private void label3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Supplier_Master_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawRectangle(new Pen(Color.Black, 5), this.DisplayRectangle);
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void User_Master_KeyDown(object sender, KeyEventArgs e)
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

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            fetch_suppliers();
        }

        byte[] img1;
        byte[] img;
        string Imgpath = "";
        private void button2_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                Imgpath = openFileDialog1.FileName.ToString();
                pictureBox1.Image = Image.FromFile(Imgpath.ToString());
                try
                {
                    MemoryStream ms1 = new MemoryStream();
                    Bitmap b = new Bitmap(@Imgpath.ToString());

                    //b.Save(@"C:\Extract\test.jpg");
                    pictureBox1.Image.Save(ms1, System.Drawing.Imaging.ImageFormat.Jpeg);
                    //b.Save(ms1, System.Drawing.Imaging.ImageFormat.Gif);//System.Drawing.Imaging.ImageFormat.Jpeg);
                    img = ms1.GetBuffer();
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                catch
                {


                }

                //img = (byte[])Image.FromFile(IM_PartImage.Text.ToString());
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                Imgpath = openFileDialog1.FileName.ToString();
                pictureBox2.Image = Image.FromFile(Imgpath.ToString());
                try
                {
                    MemoryStream ms1 = new MemoryStream();
                    Bitmap b = new Bitmap(@Imgpath.ToString());

                    //b.Save(@"C:\Extract\test.jpg");
                    pictureBox2.Image.Save(ms1, System.Drawing.Imaging.ImageFormat.Jpeg);
                    //b.Save(ms1, System.Drawing.Imaging.ImageFormat.Gif);//System.Drawing.Imaging.ImageFormat.Jpeg);
                    img1 = ms1.GetBuffer();
                    pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                catch
                {


                }

                //img = (byte[])Image.FromFile(IM_PartImage.Text.ToString());
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace Genuine_WS
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();

            //SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            //this.BackColor = Color.Transparent;
        }

        private void Login_Load(object sender, EventArgs e)
        {
            try
            {
                //this.BackColor = Color.DarkOrchid;
                Loginpanel.BackColor = Color.FromArgb(100, 0, 0, 0);
                panel1.BackColor = Color.FromArgb(100, 0, 0, 0);
                panel2.BackColor = Color.FromArgb(100, 0, 0, 0);
                button2.BackColor = Color.FromArgb(100, 0, 0, 0);
                label1.ForeColor = Color.FromArgb(100, 0, 0, 0);
                label2.ForeColor = Color.FromArgb(100, 0, 0, 0);
                label3.ForeColor = Color.FromArgb(100, 0, 0, 0);
                //this.TransparencyKey = Color.LimeGreen;
                fetch_Branch();
                //fetch_backimg();
             }
            catch { }
            try
            {
                DataTable dt = dbfunction.getTable("select * from Developer_Master");
                label2.Text = dt.Rows[0][1].ToString();
                label3.Text = dt.Rows[0][2].ToString();
            }
            catch { }
        }

        //  static async void CallMethod()
        //{
        //    dbfunction.dt_branch;
            
        //}
        //Task task;     
       
        public void fetch_Branch()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select distinct Branch_subid,Branch_Name from Branch_Master where Branch_Status='A' order by Branch_subID asc");
                cmb_branch.DataSource = dt;
                cmb_branch.DisplayMember = "Branch_Name";
                cmb_branch.ValueMember = "Branch_subid";
                cmb_branch.SelectedIndex = 0;
                //if (dt.Rows[0]["Branch_Setting"].ToString() == "1")
                if(dt.Rows.Count==1)
                {
                    button5.Visible = false;
                    cmb_branch.Visible = false;
                    panel3.Visible = false;
                }
            }
            catch { }
        }

        byte[] img;
        byte[] imageData;
        public void fetch_backimg()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from settings_menu where SM_Branch='" + dbfunction.Branch + "'");
                dbfunction.FilePath_Print = dt.Rows[0]["SM_FilePath"].ToString();
                img = (byte[])dt.Rows[0]["SM_BGImg"];//dgvcustomer.Rows[e.RowIndex].Cells["Photo"].Value;
                imageData =
                    (byte[])dt.Rows[0]["SM_BGImg"];//dgvcustomer.Rows[e.RowIndex].Cells["Photo"].Value;
                Image newImage1;
                using (MemoryStream ms = new MemoryStream(imageData, 0, imageData.Length))
                {
                    ms.Write(imageData, 0, imageData.Length);
                    newImage1 = Image.FromStream(ms, true);
                }
                this.BackgroundImage = newImage1;
            }
            catch { }
            Loginpanel.BackColor = Color.FromArgb(100, 0, 0, 0);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            login();
        }
        public void login()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from user_mst where username='" + txt_UserName.Text + "' and password='" + txt_Password.Text + "' and user_status='A'");
                if (dt.Rows.Count > 0)
                {
                    dbfunction.userid = dt.Rows[0]["useriid"].ToString();
                    dbfunction.rights = dt.Rows[0]["rights"].ToString();
                    dbfunction.Branch = cmb_branch.SelectedValue.ToString();
                    //dt = dbfunction.getTable("select * from Branch_Master where Branch_id='" + cmb_branch.SelectedValue.ToString() + "'");
                    //dbfunction.DC_sales = dt.Rows[0]["Branch_DC"].ToString();
                    dbfunction.cusBranch = "0";

                    //Load DB Values
                    dbfunction.load_login();

                    this.Hide();
                    MainMenu obj = new MainMenu();
                    obj.Show();
                    dbfunction.getTable("Daily_Backup");
                }
                else
                {
                    MessageBox.Show("Enter Valid UserName and Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_Password.Text = "";
                    txt_UserName.Text = "";
                    txt_UserName.Focus();
                }
            }
            catch { }
        }



        private void txt_Password_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                login();
            }
        }

        private void Login_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    SendKeys.Send("{TAB}");
                }
            }
            catch { }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Loginpanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

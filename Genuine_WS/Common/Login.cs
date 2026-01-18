using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
//using Maintanence_Printing_Tool;

using System.Threading;
using System.Net.Mail;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;
using System.Net;

namespace Genuine_WS.Common
{
    public partial class Login1 : Form
    {
        string sqlText = "";
        string UserId = "";
        string RightsId = "";
        string UserName = "";
        string YesNo = "";

        public Login1()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
            //this.Close();
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            LoginFun();
            //Login objMain = new Login();
        }

        private void LoginFun()
        {

            if (txt_UserName.Text != " " && txt_Password.Text != "")
            {
                try
                {
                    //DataTable dt = dbfunction.dt_user.Select("username='" + txt_UserName.Text + "' and password='" + txt_Password.Text + "'").CopyToDataTable();
                    DataTable dt = dbfunction.getTable("select * from user_mst where username='" + txt_UserName.Text + "' and password='" + txt_Password.Text + "' and user_status='A'");
                    if (dt.Rows.Count > 0)
                    {
                        dbfunction.username = txt_UserName.Text;
                        dbfunction.userid = dt.Rows[0]["useriid"].ToString();
                        dbfunction.rights = dt.Rows[0]["rights"].ToString();
                        dbfunction.Branch = cmb_branch.SelectedValue.ToString();
                        dbfunction.cusBranch = "0";
                        dbfunction.UserBranch = dt.Rows[0]["user_branch"].ToString();
                        if (dbfunction.UserBranch != "0" && dbfunction.UserBranch != dbfunction.Counter && dbfunction.Counter != "0")
                        {
                            MessageBox.Show("Please Enter Valid UserName and Password for Particular Branch", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        //Load DB Values
                        dbfunction.load_login();

                        this.Hide();
                        MainMenu obj = new MainMenu();
                        obj.Show();
                        dbfunction.getTable("Daily_Backup");
                    }
                }
                catch { }
            }
            else
            {
                if (txt_UserName.Text == " " && txt_Password.Text == "")
                {
                    MessageBox.Show("Login Deatails Should Not Be Empty", "Suji's Fashions", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_UserName.Focus();
                }
            }
            Login1 objMain = new Login1();
        }


        private void SendMail(string Message)
        {
            try
            {

                System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage();
                message.To.Add("xavier@genuineitsolution.in");
                message.Subject = "Messaage from MILTON ROY(I) for PO Status - " +   " - " + DateTime.Now.ToString("dd/MM/yyyy");

                string body = " - has been " + Message + "\r\n" + "\r\n" + "\r\n" + "\r\n" + "Thanks & Regards" + "\r\n" + "PURCHASE TEAM," + "\r\n" + "MILTON ROY INDIA " + "*****THIS IS AUTO GENERATED MAIL. PLEASE DO NOT REPLY TO THIS MAIL*****";
                message.Body = body;



                //message.To.Add(txtEmail_ID.Text.ToString());
                //message.Subject = "Secreate  Code .";
                message.From = new System.Net.Mail.MailAddress("info@miltonroyindia.com");
                // message.Body = "Your secreate code="+ID;
                System.Net.Mail.SmtpClient smtp = new SmtpClient("smtp.miltonroyindia.com", 25);//accudyneindustries-com.mail.protection.outlook.com
                smtp.EnableSsl = true;
                smtp.Credentials = new System.Net.NetworkCredential("info@miltonroyindia.com", "mrind-3001");//("info@genuineitsolution.in", "asdf123");//("magesh.venkatesan@accudyneindusdries.com", "M@ggisrm956");
                ServicePointManager.ServerCertificateValidationCallback = delegate(object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                smtp.Send(message);
                //MessageBox.Show("Pleace Check your Mail to get Secreate Code :");
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dbfunction.load_user();
            try
            {
                fetch_Branch();
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.getTable("select * from Developer_Master");
                label3.Text = dt.Rows[0][3].ToString();
                label4.Text = dt.Rows[0][1].ToString();
                this.Text = dt.Rows[0][1].ToString();
            }
            catch { }
       
        }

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
                //if (dt.Rows.Count == 1)
                //{
                //    button5.Visible = false;
                //    cmb_branch.Visible = false;
                //    panel3.Visible = false;
                //}
            }
            catch { }
        }


        private void label5_Click(object sender, EventArgs e)
        {
            Genuine_WS.Common.About objAbout = new About();

            if (objAbout.IsDisposed)
            {
                objAbout = new About();
            }
            objAbout.Show();
            objAbout.BringToFront();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Common.Help_Page objHelp = new Help_Page();

            if (objHelp.IsDisposed)
            {
                objHelp = new Help_Page();
            }
            objHelp.Show();
            objHelp.BringToFront();
        }

        private void txtPassword_KeyUp(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Enter)
            //{
            //    LoginFun();
            //}
           
        }

        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                txt_Password.Focus();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txt_Password_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmb_branch_Enter(object sender, EventArgs e)
        {
            //try
            //{
            //    DataTable dt = dbfunction.getTable("select * from user_mst where username='" + txt_UserName.Text + "' and password='" + txt_Password.Text + "'");
            //}
            //catch { }
        }

        private void cmb_branch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoginFun();
            }
        }

        private void txt_Password_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cmb_branch.Focus();
            }
        }
    }
}

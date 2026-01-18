using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
//using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Mail;
using System.Net;
using System.IO;
using System.IO.Compression;

namespace Genuine_WS.Common
{
    public partial class Backup : Form
    {
        public Backup()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Backup_fn();
        }

        public void Backup_fn()
        {
            try
            {
               DataTable dt= dbfunction.getTable("Backup_DB '" + txt_Location.Text + "','" + dbfunction.db + "'");
                dbname = dt.Rows[0][0].ToString();
                zipname = dt.Rows[0][1].ToString();
            }
            catch { }
        }

        string dbname = "";
        string zipname = "";

        private void button1_Click(object sender, EventArgs e)
        {
            //OpenFileDialog openfiledgl = new OpenFileDialog();
            //openfiledgl.Title = "Browse excel";
            //if (openfiledgl.ShowDialog() == DialogResult.OK)
            //{
            //    txt_Location.Text = openfiledgl.FileName;
            //}
            string fileName = String.Empty;
            saveFileDialog1.Filter = "Excel files |*.bak|All files (*.*)|*.*";
            saveFileDialog1.FilterIndex = 2;
            saveFileDialog1.RestoreDirectory = true;

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                fileName = saveFileDialog1.FileName;
                txt_Location.Text = saveFileDialog1.FileName;
                //Fixed-old code :11 para->add 1:Type.Missing
                //workbook.SaveAs(fileName, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

            }
        }

        public static string ToMail = "rmsanthosh3@gmail.com";
        public static string FromMail = "genuineit21@gmail.com";
        public static string Password = "GenuineIT@12345";
        string sZipFile = "";
        private void button4_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Enter Valid Mail Address", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                try
                {
                    DataTable dt1 = dbfunction.getTable("Backup_DB '" + dbfunction.db_Loc + "','" + dbfunction.db + "'");
                    dbname = dt1.Rows[0][0].ToString();
                    zipname = dt1.Rows[0][1].ToString();
                }
                catch { }
                ToMail = textBox1.Text;
                //DataTable dt = dbfunction.getTable("select * from cmp_mst");
                string EmailContent = "";
                EmailContent = "<html><head><title>Database Backup : " + dbfunction.dt_allbranch.Rows[0]["branch_name"].ToString() + " - " + dbfunction.dt_allbranch.Rows[0]["branch_city"].ToString() + "</head></title>";
                string backup = "";
                //EmailContent = "<body><table><tr><td><b>BILL NO</b></td> <td> <b>PRODUCT NAME </b> </td> <td>  <b>QTY</b>   </td> <td>  <b>UNIT PRICE</b> </td> <td>  <b>TOTAL</b> </td> <td> <b>PAY MODE</b> </td></tr>";
                //for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    EmailContent = EmailContent + "</td> <td>" + backup + "</td> <tr>";
                }

                //EmailContent = EmailContent + "</tr> <td>" + backup + "</tr> </td>";
                //EmailContent = EmailContent + "</tr> <td>" + backup + "</tr> </td>";
                //EmailContent = EmailContent + "</tr> <td>" + backup + "</tr> </td>";
                //EmailContent = EmailContent + "</tr> <td>" + "Service Profit Amount : " + backup + "</tr> </td>";
                //EmailContent = EmailContent + "</tr> <td>" + "Total Amount : " + backup + "</tr> </td>";
                //EmailContent = EmailContent + "</tr> <td>" + "Expense Amount : " + backup + "</tr> </td>";
                //EmailContent = EmailContent + "</tr> <td>" + "Total-Expense Amount : " + backup + "</tr> </td></table></body></html>";

                try
                {
                    string sFileToZip = @"" + dbfunction.db_Loc + dbname.ToString();
                    string sZipFile = @"" + dbfunction.db_Loc + zipname;

                    using (FileStream __fStream = File.Open(sZipFile, FileMode.Create))
                    {
                        GZipStream obj = new GZipStream(__fStream, CompressionMode.Compress);

                        byte[] bt = File.ReadAllBytes(sFileToZip);
                        obj.Write(bt, 0, bt.Length);

                        obj.Close();
                        obj.Dispose();
                    }
                }
                catch { }
                Email(EmailContent.ToString());
            }
        }

        public static void Email(string htmlString)
        {
  
            try
            {
                //DataTable dt = dbfunction.getTable("select * from cmp_mst");
                string Title = "Database Backup : " + " " + dbfunction.dt_allbranch.Rows[0]["branch_name"].ToString() + " " + DateTime.Now.ToString("dd/MM/yyyy");
                MailMessage message = new MailMessage();
                SmtpClient smtp = new SmtpClient();
                //smtp.UseDefaultCredentials = true;
                message.From = new MailAddress(FromMail);
                message.To.Add(new MailAddress(ToMail));
                message.Subject = Title;
                message.IsBodyHtml = true; //to make message body as html  
                message.Body = htmlString;

                DataTable dt = dbfunction.getTable("Backup_DBName");

                System.Net.Mail.Attachment attachment;
                attachment = new System.Net.Mail.Attachment(dbfunction.db_Loc+""+dt.Rows[0][1].ToString());
                message.Attachments.Add(attachment);

                smtp.Port = 587;
                smtp.Host = "smtp.gmail.com"; //for gmail host  
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(FromMail, Password);
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.Send(message);
                MessageBox.Show("Mail Send Successfully");
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString());
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Backup_Load(object sender, EventArgs e)
        {

        }
    }
}

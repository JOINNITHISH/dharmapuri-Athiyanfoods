using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Text.RegularExpressions;
using System.Net.Mail;
using System.Net;
using System.IO;

namespace Genuine_WS
{
    class dbfunction
    {
        public static string Cash_bill = System.Configuration.ConfigurationSettings.AppSettings["Cash_bill"];
        public static string DC_sales = System.Configuration.ConfigurationSettings.AppSettings["DC_sales"];
        public static string Print_Default = System.Configuration.ConfigurationSettings.AppSettings["Print_Default"];
        public static string Print_Report = System.Configuration.ConfigurationSettings.AppSettings["Print_Report"];
        public static string connection = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
        public static string connection_dup = System.Configuration.ConfigurationSettings.AppSettings["ConStr1"];
        public static string Login_Setup = System.Configuration.ConfigurationSettings.AppSettings["Login_Setup"];
        public static string DC_Name = System.Configuration.ConfigurationSettings.AppSettings["DC_Name"];
        public static string Theme_Name = System.Configuration.ConfigurationSettings.AppSettings["Theme_Name"];
        public static string Mail = System.Configuration.ConfigurationSettings.AppSettings["Mail"];
        public static string Whatsapp_doc = System.Configuration.ConfigurationSettings.AppSettings["Whatsapp_doc"];
        public static string Whatsapp_message = System.Configuration.ConfigurationSettings.AppSettings["Whatsapp_message"];
        public static string sales_disc = System.Configuration.ConfigurationSettings.AppSettings["sales_disc"];
        public static string tds = System.Configuration.ConfigurationSettings.AppSettings["tds"];
        public static string rights = "";
        public static string userid = "1";
        public static string username = "1";
        public static string Branch = "";
        public static string UserBranch = "";
        public static string cusBranch = "";
        public static string Branch_Name = "";
        public static string status = "";
        public static string Query_Label = "";
        public static string Product_Type = "";
        public static string Acc_ID = "1";
        public static string Acc_status = "";
        public static string FilePath_Print = System.Configuration.ConfigurationSettings.AppSettings["FileSavePath_Print"];
        public static string PDF_Name = "";
        public static string Barcode_Count = System.Configuration.ConfigurationSettings.AppSettings["Barcode_Count"];
        public static string Barcode_Label = System.Configuration.ConfigurationSettings.AppSettings["Barcode_Label"];
        public static string Barcode_Printer = System.Configuration.ConfigurationSettings.AppSettings["Barcode_Printer"];
        public static string Doc_Printer = System.Configuration.ConfigurationSettings.AppSettings["Doc_Printer"];
        public static string db = System.Configuration.ConfigurationSettings.AppSettings["db"];
        public static string db_Loc = System.Configuration.ConfigurationSettings.AppSettings["db_Loc"];
        public static string eway_loc = System.Configuration.ConfigurationSettings.AppSettings["eway_loc"];
        public static string einvoice_loc = System.Configuration.ConfigurationSettings.AppSettings["einvoice_loc"];
        public static string Counter = System.Configuration.ConfigurationSettings.AppSettings["Counter"];
        public static string Default_Credit = System.Configuration.ConfigurationSettings.AppSettings["Default_Credit"];
        public static string PurPrice_Updation = System.Configuration.ConfigurationSettings.AppSettings["PurPrice_Updation"];
        public static string branchbill_updation = System.Configuration.ConfigurationSettings.AppSettings["branchbill_updation"];
        public static string db_id = "0";
        public static string Head_Label = "";
        public static SqlConnection db_con = new SqlConnection();
        //public static string GetJSONString(DataTable Dt);

        public static DataTable dt_Items = null;
        public static string Item_Group = "";
        public static string Job_ID = "";
        public static string Job_Part_ID = "";
        public static string Item_ID = "";
        public static string Item_Name = "";
        public static string Item_Code = "";
        public static string S_Data = "";
        public static string Item_Desc = "";
        public static string Item_HSN = "";
        public static string Item_UOM = "";
        public static string Item_Rate = "0";
        public static string Item_Barcode = "0";
        public static string Item_Stock = "0";

        public static string Item_MRP = "0";
        public static string Item_Purchase_Rate = "0";
        public static string Item_Size = "";
        public static string Item_Location = "";
        public static string Stock = "";
        public static string Uni_Code = "";
        public static Genuine_ERP.Common_Data.Stock_Data SearchItem;
        public static bool dataload = true;
        public static bool dataload1 = true;
        public static int CusId = 0;
        public static string Customer = "";
        public static string BillNo = "";
        public static string BillDate = "";
        public static string Item_GST = "";
        public static string cus_saveid = "";
        public static string prod_saveid = "";
        public static Genuine_WS.Sales.Quotation obj_quotation;
        public static Genuine_WS.MainMenu obj_main;

        public static string F_Ftp_URL = "ftp://genuineitsolution.com/";
        public static string F_Http_URL = "https://genuineitsolution.com/ftpFiles/";
        public static string F_User_ID = "ftpFiles";
        public static string F_Password = "GITftp@#12345";
        public static string connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
        //public static string db_id = "0";
        //public static SqlConnection db_con = new SqlConnection();
        public static DataTable getTable(string sqlQuery)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection con = new SqlConnection(connection);
                SqlCommand cmd = new SqlCommand(sqlQuery, con);
                cmd.Connection.Open();
                cmd.CommandTimeout = 999999999;
                SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                sqlDA.Fill(dt);
                cmd.Connection.Close();
                //if (db_id == "0")
                //{
                //    SqlConnection con = new SqlConnection(connection);
                //    db_con = con;
                //}

                //SqlCommand cmd = new SqlCommand(sqlQuery, db_con);
                //if (db_id == "0")
                //{
                //    db_id = "1";
                //    cmd.Connection.Open();
                //}
                //SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                //sqlDA.Fill(dt);
            }
            catch
            {

            }
            return dt;
        }

        public static string isnull(object data, string d1)
        {
            if (data == null)
            {
                return d1;
            }
            else
            {
                return data.ToString();
            }
        }

        public static DataTable dt_column = null;
        public static void load_column()
        {
            dt_column = dbfunction.getTable("select 'Deleted Date' as Head,'sal_deldate' as column_name union all select 'Sales Date' as Head,'sal_date' as column_name");
        }

        public static DataTable dt_mail = null;
        public static void load_mail()
        {
            dt_mail = dbfunction.getTable("select * from Mail_Setting");
        }


        public static string send_MailG(string SmtpServe, string Port, string MailFrom, string SmtpPassword, string Tomail, string Subject,
            string Body, string Attachment, string User)
        {
            try
            {
                //MailMessage mail = new MailMessage();
                //SmtpClient SmtpServer = new SmtpClient(SmtpServe);
                ////SmtpClient SmtpServer = new SmtpClient();
                //mail.From = new MailAddress(MailFrom);
                //mail.To.Add(Tomail);
                //mail.Subject = Subject;
                //mail.IsBodyHtml = true;
                //mail.Body = Body; 
                ////var filename = @"D:/your file path/.pdf";
                //if (Attachment != "")
                //{
                //    //mail.Attachments.Add(new Attachment(Attachment));
                //    System.Net.Mail.Attachment attachment;
                //    attachment = new System.Net.Mail.Attachment(Attachment);
                //    mail.Attachments.Add(attachment);
                //}
                //SmtpServer.Port = int.Parse(Port);
                ////SmtpServer.UseDefaultCredentials = false;
                ////SmtpServer.Host = SmtpServe; //for gmail host  
                ////SmtpServer.Credentials = new
                ////System.Net.NetworkCredential(MailFrom, SmtpPassword);
                //if (Port == "587")
                //{
                //    SmtpServer.EnableSsl = true;
                //}
                //else
                //{
                //    SmtpServer.EnableSsl = false;
                //}
                //SmtpServer.UseDefaultCredentials = false;
                //SmtpServer.Credentials = new NetworkCredential(MailFrom, SmtpPassword);
                //SmtpServer.DeliveryMethod = SmtpDeliveryMethod.Network;

                //SmtpServer.Send(mail);
                MailMessage mail = new MailMessage();
SmtpClient SmtpServer = new SmtpClient(SmtpServe);
mail.From = new MailAddress(MailFrom);
mail.To.Add(Tomail);
mail.Subject = Subject;
mail.IsBodyHtml = true;
mail.Body = Body; 

// Check if the attachment is not an empty string
if (!string.IsNullOrEmpty(Attachment))
{
    try
    {
        if (File.Exists(Attachment))
        {
            System.Net.Mail.Attachment attachment;
            attachment = new System.Net.Mail.Attachment(Attachment);
            mail.Attachments.Add(attachment);
        }
        else
        {
            // Handle the case where the file does not exist
        }
    }
    catch (Exception ex)
    {
        // Handle exceptions related to file access or attachment issues
       
    }
}

SmtpServer.Port = int.Parse(Port);

if (Port == "587")
{
    SmtpServer.EnableSsl = true;
}
else
{
    SmtpServer.EnableSsl = false;
}

SmtpServer.UseDefaultCredentials = false;
SmtpServer.Credentials = new NetworkCredential(MailFrom, SmtpPassword);
SmtpServer.DeliveryMethod = SmtpDeliveryMethod.Network;

try
{
    SmtpServer.Send(mail);
    //Console.WriteLine("Email sent successfully.");
}
catch (Exception ex)
{
   
}

                Mail_Logs(SmtpServe, Port, MailFrom, Tomail, Subject, Body, Attachment, User);
                MessageBox.Show("Mail Sent Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return "Mail Sent";
            }
            catch (Exception ex)
            {
                //dbFunctions.Logs(ex.Message, "ADMIN");
                return ex.Message;
            }
        }

        public static void Mail_Logs(string Host, string Port, string Frommail, string Tomail, string Subject, string Body, string Attachment, string Created_by)
        {

            SqlConnection con = new SqlConnection(dbfunction.connection);
            try
            {
                con.Open();
                SqlCommand com = new SqlCommand();
                com.Connection = con;
                com.CommandType = CommandType.Text;
                com.CommandText = "insert into Mail_Logs (Date_,SMTP_Host,SMTP_Port,Email_From,Email_To,Subject,Body,Attachments,Created_by,Created_Date,Status) Values ( getdate(),@SMTP_Host,@SMTP_Port,@Email_From,@Email_To,@Subject,@Body,@Attachments,@Created_by,@Created_Date,@Status )";

                //com.Parameters.Add("@Date_", SqlDbType.VarChar).Value = DateTime.Now.ToString("yyyyMMdd");
                com.Parameters.Add("@SMTP_Host", SqlDbType.VarChar).Value = Host;
                com.Parameters.Add("@SMTP_Port", SqlDbType.VarChar).Value = Port;
                com.Parameters.Add("@Email_From", SqlDbType.VarChar).Value = Frommail;
                com.Parameters.Add("@Email_To", SqlDbType.VarChar).Value = Tomail;
                com.Parameters.Add("@Subject", SqlDbType.VarChar).Value = Subject;
                com.Parameters.Add("@Body", SqlDbType.VarChar).Value = Body;
                com.Parameters.Add("@Attachments", SqlDbType.VarChar).Value = Attachment;
                com.Parameters.Add("@Created_by", SqlDbType.VarChar).Value = Created_by;
                com.Parameters.Add("@Created_Date", SqlDbType.NVarChar).Value = DateTime.Now.ToString("yyyyMMdd");
                com.Parameters.Add("@Status", SqlDbType.VarChar).Value = "A";

                com.ExecuteNonQuery();
            }
            catch { }
        }


        public static string RemoveSpecialCharacters(string str)
        {
            return Regex.Replace(str, "[^a-zA-Z0-9_.]+", "", RegexOptions.Compiled);
        }
        public static void load_login()
        {
            load_column();
            load_eInvoice();
            load_ref();
            load_payment();
            load_color();
            load_party("A", dbfunction.Branch);
            load_subbranch();
            load_rightsassign();
            load_pieceproduct();
            load_godown();
            load_brand();
            load_group();
            load_product();
            //load_menu();
            load_bank();
            load_owner();
        }

        public static DataTable dt_subbranch = null;
        public static DataTable dt_allbranch = null;
        public static DataTable dt_branch = null;
        public static void load_subbranch()
        {
            string query = "";
            string queryall = "";
            if (UserBranch != "0")
            {
                query += " and Branch_id='" + UserBranch + "'";
            }
            else
            {
                queryall = "select 0 as Branch_id,'ALL' as Branch_Code union all ";
            }
            dt_subbranch = dbfunction.getTable("select * from Branch_Master where Branch_Status='A' and Branch_Subid='" + dbfunction.Branch + "' " + query);
            dt_branch = dbfunction.getTable(queryall +
                 "SELECT Branch_id,Branch_code FROM Branch_Master where Branch_Status='A' and Branch_Subid=" + dbfunction.Branch + "" + query);
            dt_allbranch = dbfunction.getTable("select * from Branch_Master where Branch_Status='A'");
        }

        public static DataTable dt_bank = null;
        public static void load_bank()
        {
            dt_bank = dbfunction.getTable("select Bank_id as ID,Bank_AccName as AccName,Bank_Code as Code,Bank_name as BankName,Bank_Branch as Branch,"+
                "Bank_IFSC as IFSC,Bank_accno as AccNo,Bank_branchid as Branchid,Bank_status as Status,bank_name+'('+bank_accno+')' as Detail  from Bank_Master");
        }

        public static DataTable dt_godown = null;
        public static DataTable rep_godown = null;
        public static void load_godown()
        {
            string query = "";
            string queryall = "";
            if (UserBranch != "0")
            {
                query += " and GM_BranchID='" + UserBranch + "'";
            }
            else
            {
                queryall = "select 0 as ID,'ALL' as Name,'A' as Status union all ";
            }
            dt_godown = dbfunction.getTable("select GM_ID as ID,GM_Name as Name,GM_Status as Status,GM_Branch as Branch,GM_Orderby as OrderBy from GoDown_Master where 0=0 " + 
                query + " order by gm_name asc");
            rep_godown = dbfunction.getTable(queryall +" select GM_ID as ID,GM_Name as Name,GM_Status as Status from GoDown_Master WHERE 0=0 "+query+" order by Name asc");
        }

        public static Master.Piece_Products pcproducts;// = new Form1();
        public static DataTable dt_party = null;
        public static DataTable dt_fetchparty = null;
        public static void load_party(string status, string branch)
        {
            dt_party = dbfunction.getTable("select cus_id as ID,Cus_Name as Party,cus_address as [Addr.Line1],cus_Addr2 as [Addr.Line2],cus_city as City,cus_contactno as ContactNo,cus_code as LedgerCode,cus_GSTIN as GSTIN,cus_state as State,Cus_Scode as [S.Code],cus_pstatus as PayStatus,Cus_Status as Status,Cus_Route as RouteName,cus_pincode as Pincode,cus_type as PType,cus_disc as Disc,cus_shipto as Shipto from Customer_Master where cus_status='" + 
                status.ToString() + "' and cus_branch='" + dbfunction.Branch + "'");
            dt_fetchparty = dbfunction.getTable("select * from customer_master");
        }

        public static DataTable dt_fetchpieces = null;
        public static void load_pieceproduct()
        {
            dt_fetchpieces = dbfunction.getTable("select pm_id as id,pm_UOM as uom,1 as pcs,pm_rate as Price,'Main' as Status from Product_Master where pm_status='A' "+
                " union all select pm_id as id,pm_pcuom as uom,pm_nqty as pcs,convert(decimal(18,2),pm_pcrate) as Price,'Sub' as Status from Product_Master where pm_status='A' and pm_nqty>1" +
                " union all select pp_prodid,pp_uom,pp_pcs,pp_price,'Sub' as Status from piece_products where PP_Status='A'");
        }

        public static DataTable dt_brand = null;
        public static DataTable dt_repbrand = null;
        public static void load_brand()
        {
            dt_brand = dbfunction.getTable("select bm_id as ID,bm_name as Brand,bm_code as Code from brand_master where bm_status='A' and bm_branch='" + dbfunction.Branch + "'");
            dt_repbrand = dbfunction.getTable("select 0 as ID,'All' as Brand,'' as Code union all select bm_id as ID,bm_name as Brand,bm_code as Code from brand_master where bm_status='A' and bm_branch='" + dbfunction.Branch + "'");
        }

        public static DataTable dt_product = null;
        public static void load_product()
        {
            dt_product = dbfunction.getTable("select * from product_master where pm_status='A' and pm_branch='" + dbfunction.Branch + "'");

        }

          public static DataTable dt_group = null;
          public static void load_group()
          {
              dt_group = dbfunction.getTable("select gm_id as ID,gm_name as GroupName,gm_code as Code from group_master where gm_status='A' and gm_branch='" + dbfunction.Branch + "'");
         
          }

        public static DataTable dt_color = null;
        public static void load_color()
        {
            dt_color = dbfunction.getTable("select * from colors");
        }

        public static DataTable dt_Ref = null;
        public static DataTable dt_paymode = null;
        //public static DataTable dt_paymode_report = null;
        public static DataTable dt_billmode = null;
        public static void load_ref()
        {
            try
            {
                dt_Ref = dbfunction.getTable("select RG_vCode as [Group],RGv_vcode as Code,RGV_vDesciption as Name,RG_iID as ID,RGV_remarks as Remarks,RGV_Format as Format,rgv_line AS Head from ReferenceGroup_Value left outer join Reference_Group on RGV_iRG_ID=RG_iID where RGV_vStatus='A' order by RGV_Orderby asc");
                dt_paymode = dbfunction.getTable("select RG_vCode as [Group],RGv_vcode as Code,RGV_vDesciption as Name,RG_iID as ID,RGV_remarks as Remarks,RGV_Format as Format,rgv_line AS Head from ReferenceGroup_Value left outer join Reference_Group on RGV_iRG_ID=RG_iID where RGV_vStatus='A' and RGV_vDesciption!='Credit' order by RGV_Orderby asc");
                //dt_paymode_report = dbfunction.getTable("select '0' as Code,'All' as Name,0 AS RGV_Orderby,'' as Head union all select RGv_vcode as Code,RGV_vDesciption as Name,RGV_Orderby,rgv_line AS Head from ReferenceGroup_Value left outer join Reference_Group on RGV_iRG_ID=RG_iID where RGV_vStatus='A' order by RGV_Orderby asc");
                dt_billmode = dbfunction.getTable("select '' as GroupName,'0' as Code,'All' as Name,0 AS RGV_Orderby,'' as Head,0 as ID union all select RG_vCode as [GroupName],RGv_vcode as Code,RGV_vDesciption as Name,RGV_Orderby,rgv_line AS Head,rgv_irg_id as ID from ReferenceGroup_Value left outer join Reference_Group on RGV_iRG_ID=RG_iID where RGV_vStatus='A' order by RGV_Orderby,Name asc");
            }
            catch { }
        }
        public static DataTable dt_purproduct = null;
        public static void load_purprod(string branch, string pono, string accid)
        {
            dt_purproduct = dbfunction.getTable("pr_fetch_purchase_products '" + branch.ToString() + "','" + pono.ToString() + "','" + accid.ToString() + "'");
        }
        public static DataTable dt_salproduct = null;
        public static string sal_branchid = "";
        public static string sal_margin = "";
        public static void load_salprod(string Margin,string branch, string prod, string accid)
        {
            sal_branchid = branch;
            sal_margin = Margin;
            dt_salproduct = dbfunction.getTable("pr_search_product '" + Margin.ToString() + "','" + branch.ToString() + "','" + branch.ToString() + "','','" + accid.ToString() + "'");
        }
        public static DataTable dt_payment = null;
        public static void load_payment()
        {
            dt_payment = dbfunction.getTable("select * from Payment_Type where Pay_status='A'");
        }
        public static DataTable dt_eInvoice = null;
        public static void load_eInvoice()
        {
            dt_eInvoice = dbfunction.getTable("select * from EInvoice_Setting");
        }
        public static DataTable dt_rightsassign = null;
        public static void load_rightsassign()
        {
            dt_rightsassign = dbfunction.getTable("pr_fetch_rights_assigned '" + dbfunction.rights + "'");
            load_menu();
        }
        public static DataTable dt_menus = null;
        public static void load_menu()
        {
            dt_menus = dbfunction.getTable("select isnull(RA_ID,0) as hide,* from MenuMaster left outer join Rights_assign on RA_Menuid=ID and RA_Rights='" + dbfunction.rights + "' where Status='A' order by Module,Menu_Order asc");

        }
        public static DataTable dt_user = null;
        public static void load_user()
        {
            dt_user = dbfunction.getTable("select 'All' as username,0 as useriid union all select username,useriid from user_mst where user_status='A'");
        }
        public static DataTable dt_ownership = null;
        public static DataTable dt_getowner = null;
        public static void load_owner()
        {
            dt_ownership = dbfunction.getTable("select amt_id as ID,amt_name as Name,amt_city as City,amt_cellno as CellNo,amt_code as Code,amt_balance as Balance,amt_status as Status from Ownership_Master union all "+
                " select 0 as ID,'Shop' as Name,'' as City,'' as CellNo,'' as Code,0 as Balance,'A' as Status");
            dt_getowner = dt_ownership;
            //if (dt_getowner.Rows.Count == 0)
            //{
            //    dt_getowner = dbfunction.getTable("select 0 as ID,'Shop' as Name,'A' as Status");
            //}
        }
      
        private static bool ColumnEqual(object A, object B)
        {
            // Compares two values to see if they are equal. Also compares DBNULL.Value.             
            if (A == DBNull.Value && B == DBNull.Value) //  both are DBNull.Value  
                return true;
            if (A == DBNull.Value || B == DBNull.Value) //  only one is BNull.Value  
                return false;
            return (A.Equals(B)); // value type standard comparison  
        }
        public static DataTable SelectDistinct(DataTable SourceTable, string FieldName)
        {
            // Create a Datatable – datatype same as FieldName  
            DataTable dt = new DataTable(SourceTable.TableName);
            dt.Columns.Add(FieldName, SourceTable.Columns[FieldName].DataType);
            // Loop each row & compare each value with one another  
            // Add it to datatable if the values are mismatch  
            object LastValue = null;
            foreach (DataRow dr in SourceTable.Select("", FieldName))
            {
                if (LastValue == null || !(ColumnEqual(LastValue, dr[FieldName])))
                {
                    LastValue = dr[FieldName];
                    dt.Rows.Add(new object[] { LastValue });
                }
            }
            return dt;
        } 
        public static void DGVStyle(DataGridView dgv, string Gridstyle, string resize)
        {
            try
            {
                if (Gridstyle == "1")
                {
                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    try
                    {
                        for (int i = 0; i < dgv.Rows.Count - 1; i++)
                        {
                            //dgv.Rows[i].HeaderCell.Value = (i + 1).ToString();
                            //dgv.Rows[i].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                            dgv.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                        }
                    }
                    catch { }
                }

                //dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 249, 249);
                if (resize == "")
                {
                    dgv.AllowUserToAddRows = false;
                    //dgv.AllowUserToDeleteRows = false;
                }
                dgv.ReadOnly = true;

                dgv.EnableHeadersVisualStyles = false;
                dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
                dgv.ColumnHeadersHeight = 40;
                dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;


                dgv.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.ColorTranslator.FromHtml(dt_color.Rows[0]["grid_fheader"].ToString());//Color.White;//Color.FromArgb(41, 95, 154);//System.Drawing.SystemColors.GrayText;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.ColorTranslator.FromHtml(dt_color.Rows[0]["grid_bheader"].ToString());//Color.RoyalBlue;//Color.FromArgb(0, 102, 0);
                dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Cambria", 12F, FontStyle.Bold);
                dgv.RowHeadersWidth = 40;

                dgv.GridColor = Color.FromArgb(218, 220, 221);
                dgv.BackgroundColor = System.Drawing.ColorTranslator.FromHtml(dt_color.Rows[0]["grid_background"].ToString()); //Color.White;
                dgv.RowsDefaultCellStyle.BackColor = System.Drawing.ColorTranslator.FromHtml(dt_color.Rows[0]["grid_bdetail"].ToString());
                dgv.RowsDefaultCellStyle.ForeColor = System.Drawing.ColorTranslator.FromHtml(dt_color.Rows[0]["grid_fdetail"].ToString());
                dgv.DefaultCellStyle.SelectionBackColor = System.Drawing.ColorTranslator.FromHtml(dt_color.Rows[0]["grid_sbackcolor"].ToString()); //Color.Wheat;//Color.FromArgb(183, 219, 255);// Color.FromArgb(251, 228, 141);
                dgv.DefaultCellStyle.SelectionForeColor = System.Drawing.ColorTranslator.FromHtml(dt_color.Rows[0]["grid_sforecolor"].ToString()); //Color.Black; //
                dgv.DefaultCellStyle.Font = new Font("Cambria", 12F, FontStyle.Regular);
            }
            catch { }
        }

        public static void DGVStyle_purgrid(DataGridView dgv, string Gridstyle, string resize)
        {
            try
            {
                if (Gridstyle == "1")
                {
                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    try
                    {
                        for (int i = 0; i < dgv.Rows.Count - 1; i++)
                        {
                            //dgv.Rows[i].HeaderCell.Value = (i + 1).ToString();
                            //dgv.Rows[i].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                            dgv.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                        }
                    }
                    catch { }
                }

                //dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 249, 249);
                if (resize == "")
                {
                    dgv.AllowUserToAddRows = false;
                    //dgv.AllowUserToDeleteRows = false;
                }
                dgv.ReadOnly = true;

                dgv.EnableHeadersVisualStyles = false;
                dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
                dgv.ColumnHeadersHeight = 40;
                dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;


                dgv.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.ColorTranslator.FromHtml(dt_color.Rows[0]["grid_fheader"].ToString());//Color.White;//Color.FromArgb(41, 95, 154);//System.Drawing.SystemColors.GrayText;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.ColorTranslator.FromHtml(dt_color.Rows[0]["grid_bheader"].ToString());//Color.RoyalBlue;//Color.FromArgb(0, 102, 0);
                dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Cambria", 12F, FontStyle.Bold);
                dgv.RowHeadersWidth = 40;

                dgv.GridColor = Color.FromArgb(218, 220, 221);
                dgv.BackgroundColor = System.Drawing.ColorTranslator.FromHtml(dt_color.Rows[0]["grid_purback"].ToString()); //Color.White;
                dgv.RowsDefaultCellStyle.BackColor = System.Drawing.ColorTranslator.FromHtml(dt_color.Rows[0]["grid_purback"].ToString());
                dgv.RowsDefaultCellStyle.ForeColor = System.Drawing.ColorTranslator.FromHtml(dt_color.Rows[0]["grid_purfore"].ToString());
                dgv.DefaultCellStyle.SelectionBackColor = System.Drawing.ColorTranslator.FromHtml(dt_color.Rows[0]["grid_sbackcolor"].ToString()); //Color.Wheat;//Color.FromArgb(183, 219, 255);// Color.FromArgb(251, 228, 141);
                dgv.DefaultCellStyle.SelectionForeColor = System.Drawing.ColorTranslator.FromHtml(dt_color.Rows[0]["grid_sforecolor"].ToString()); //Color.Black; //
                dgv.DefaultCellStyle.Font = new Font("Cambria", 12F, FontStyle.Regular);
            }
            catch { }
        }

        public static void DGVStyle_salgrid(DataGridView dgv, string Gridstyle, string resize)
        {
            try
            {
                if (Gridstyle == "1")
                {
                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    try
                    {
                        for (int i = 0; i < dgv.Rows.Count - 1; i++)
                        {
                            //dgv.Rows[i].HeaderCell.Value = (i + 1).ToString();
                            //dgv.Rows[i].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                            dgv.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                        }
                    }
                    catch { }
                }

                //dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 249, 249);
                if (resize == "")
                {
                    dgv.AllowUserToAddRows = false;
                    //dgv.AllowUserToDeleteRows = false;
                }
                dgv.ReadOnly = true;

                dgv.EnableHeadersVisualStyles = false;
                dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
                dgv.ColumnHeadersHeight = 40;
                dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;


                dgv.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.ColorTranslator.FromHtml(dt_color.Rows[0]["grid_fheader"].ToString());//Color.White;//Color.FromArgb(41, 95, 154);//System.Drawing.SystemColors.GrayText;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.ColorTranslator.FromHtml(dt_color.Rows[0]["grid_bheader"].ToString());//Color.RoyalBlue;//Color.FromArgb(0, 102, 0);
                dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Cambria", 12F, FontStyle.Bold);
                dgv.RowHeadersWidth = 40;

                dgv.GridColor = Color.FromArgb(218, 220, 221);
                dgv.BackgroundColor = System.Drawing.ColorTranslator.FromHtml(dt_color.Rows[0]["grid_salback"].ToString()); //Color.White;
                dgv.RowsDefaultCellStyle.BackColor = System.Drawing.ColorTranslator.FromHtml(dt_color.Rows[0]["grid_salback"].ToString());
                dgv.RowsDefaultCellStyle.ForeColor = System.Drawing.ColorTranslator.FromHtml(dt_color.Rows[0]["grid_salfore"].ToString());
                dgv.DefaultCellStyle.SelectionBackColor = System.Drawing.ColorTranslator.FromHtml(dt_color.Rows[0]["grid_sbackcolor"].ToString()); //Color.Wheat;//Color.FromArgb(183, 219, 255);// Color.FromArgb(251, 228, 141);
                dgv.DefaultCellStyle.SelectionForeColor = System.Drawing.ColorTranslator.FromHtml(dt_color.Rows[0]["grid_sforecolor"].ToString()); //Color.Black; //
                dgv.DefaultCellStyle.Font = new Font("Cambria", 12F, FontStyle.Regular);
            }
            catch { }
        }

        public static void BillCopies(string PdfFileName, string SqlQuery, ReportDocument RptFile, string Location,string viewstatus)
        {
            DataTable ReportData = new DataTable();
            ReportData = dbfunction.getTable(SqlQuery);
            pdf_rpt(PdfFileName, ReportData, RptFile, Location, viewstatus);
        }

        public static void pdf_rpt(string PdfFileName, DataTable ReportData, ReportDocument RptFile, string Location, string viewstatus)
        {
            Cursor.Current = Cursors.WaitCursor;
            //DataTable ReportData = new DataTable();
            ReportDocument oRpt = new ReportDocument();
            //ReportData = dbfunction.getTable(SqlQuery);
            oRpt = RptFile;
            int cnt = ReportData.Rows.Count;
            try
            {
                ExportOptions exportOpts = new ExportOptions();
                DiskFileDestinationOptions diskOpts = new DiskFileDestinationOptions();

                oRpt.Database.Tables[0].SetDataSource(ReportData);
                ExportOptions CrExportOptions = default(ExportOptions);
                DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
                PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
                PdfFileName = PdfFileName.Replace("/", "-");
                CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(Location, PdfFileName + ".pdf");
                CrExportOptions = oRpt.ExportOptions;
                var _with1 = CrExportOptions;
                _with1.ExportDestinationType = ExportDestinationType.DiskFile;
                _with1.ExportFormatType = ExportFormatType.PortableDocFormat;
                _with1.DestinationOptions = CrDiskFileDestinationOptions;
                _with1.FormatOptions = CrFormatTypeOptions;
                oRpt.Export();
                DialogResult result = MessageBox.Show("If You Want Print Press YES", "Genuine IT Solution", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (result == DialogResult.Yes)
                {
                    //oRpt.PrintToPrinter(1, false, 0, 0);
                    System.Diagnostics.Process.Start(CrDiskFileDestinationOptions.DiskFileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // MessageBox.Show("Error in Bill Creation, Contact Admin");
            }
            Cursor.Current = Cursors.Default;
        }

        public static void ExportExcel_1(DataGridView Left_Data, string Title)
        {
            Microsoft.Office.Interop.Excel._Application application = (Microsoft.Office.Interop.Excel._Application)new Microsoft.Office.Interop.Excel.ApplicationClass();
            Microsoft.Office.Interop.Excel._Workbook workbook = (Microsoft.Office.Interop.Excel._Workbook)application.Workbooks.Add(System.Type.Missing);
            Microsoft.Office.Interop.Excel._Worksheet worksheet = (Microsoft.Office.Interop.Excel._Worksheet)null;
            application.Visible = true;
            try
            {
                worksheet = (Microsoft.Office.Interop.Excel._Worksheet)workbook.Sheets[(object)"Sheet1"];
                Microsoft.Office.Interop.Excel._Worksheet activeSheet = (Microsoft.Office.Interop.Excel._Worksheet)workbook.ActiveSheet;
                activeSheet.Name = "MySheet1";
                activeSheet.get_Range(activeSheet.Cells[(object)1, (object)1], activeSheet.Cells[(object)1, (object)7]).Merge((object)true);
                activeSheet.get_Range(activeSheet.Cells[(object)1, (object)1], activeSheet.Cells[(object)1, (object)7]).HorizontalAlignment = (object)Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                activeSheet.Cells[(object)1, (object)1] = Title.ToString();
                activeSheet.get_Range(activeSheet.Cells[(object)1, (object)1], activeSheet.Cells[(object)1, (object)7]).Font.Color = (object)ColorTranslator.ToOle(Color.Navy);
                activeSheet.get_Range(activeSheet.Cells[(object)1, (object)1], activeSheet.Cells[(object)1, (object)7]).Font.Size = (object)12;
                activeSheet.get_Range(activeSheet.Cells[(object)1, (object)1], activeSheet.Cells[(object)1, (object)7]).Font.Bold = (object)true;
                int RowIndex1 = 2;
                //for (int index = 0; index < Left_Data.Rows.Count; ++index)
                //{
                //    activeSheet.get_Range(activeSheet.Cells[(object)RowIndex1, (object)1], activeSheet.Cells[(object)RowIndex1, (object)7]).Merge((object)true);
                //    activeSheet.Cells[(object)RowIndex1, (object)1] = (object)(Left_Data.Rows[index][0].ToString() + Left_Data.Rows[index][1].ToString());
                //    ++RowIndex1;
                //}
                int RowIndex2 = RowIndex1 + 1;
                int RowIndex3 = RowIndex2;
                int ColumnIndex1 = 1;
                for (int index = 0; index < Left_Data.Columns.Count; ++index)
                {
                    if (Left_Data.Columns[index].Visible)
                    {
                        activeSheet.Cells[(object)RowIndex2, (object)ColumnIndex1] = (object)Left_Data.Columns[index].HeaderText;
                        activeSheet.get_Range(activeSheet.Cells[(object)RowIndex2, (object)ColumnIndex1], activeSheet.Cells[(object)RowIndex2, (object)ColumnIndex1]).Font.Size = (object)12;
                        activeSheet.get_Range(activeSheet.Cells[(object)RowIndex2, (object)ColumnIndex1], activeSheet.Cells[(object)RowIndex2, (object)ColumnIndex1]).Font.Bold = (object)true;
                        activeSheet.get_Range(activeSheet.Cells[(object)RowIndex2, (object)ColumnIndex1], activeSheet.Cells[(object)RowIndex2, (object)ColumnIndex1]).EntireColumn.ColumnWidth = (object)(Left_Data.Columns[index].Width / 10);
                        ++ColumnIndex1;
                    }
                }
                int RowIndex4 = RowIndex2 + 1;
                for (int index1 = 0; index1 < Left_Data.Rows.Count; ++index1)
                {
                    int ColumnIndex2 = 1;
                    for (int index2 = 0; index2 < Left_Data.Columns.Count; ++index2)
                    {
                        if (Left_Data.Columns[index2].Visible)
                        {
                            string str = "";
                            try
                            {
                                str = Left_Data.Rows[index1].Cells[index2].Value.ToString();
                            }
                            catch
                            {
                            }
                            activeSheet.Cells[(object)RowIndex4, (object)ColumnIndex2] = (object)str;
                            ++ColumnIndex2;
                        }
                    }
                    ++RowIndex4;
                }
                int ColumnIndex3 = 1;
                for (int index = 0; index < Left_Data.Columns.Count; ++index)
                {
                    decimal d = 0.0m;
                    int l_ = 0;

                    for (int k = 0; k < Left_Data.Rows.Count; k++)
                    {

                        try
                        {
                            d += decimal.Parse(Left_Data.Rows[k].Cells[Left_Data.Columns[index].HeaderText].Value.ToString());
                        }
                        catch
                        {
                            l_ = 1;
                            break;
                        }
                    }
                    try
                    {
                        if (Left_Data.Columns[index].Visible)
                        {
                            if (l_ == 0)
                            {

                                activeSheet.Cells[(object)RowIndex4, (object)ColumnIndex3] = d.ToString();
                                activeSheet.get_Range(activeSheet.Cells[(object)RowIndex4, (object)ColumnIndex3], activeSheet.Cells[(object)RowIndex4, (object)ColumnIndex3]).Font.Size = (object)12;
                                activeSheet.get_Range(activeSheet.Cells[(object)RowIndex4, (object)ColumnIndex3], activeSheet.Cells[(object)RowIndex4, (object)ColumnIndex3]).Font.Bold = (object)true;
                                activeSheet.get_Range(activeSheet.Cells[(object)RowIndex4, (object)ColumnIndex3], activeSheet.Cells[(object)RowIndex4, (object)ColumnIndex3]).EntireColumn.ColumnWidth = (object)(Left_Data.Columns[index].Width / 10);
                                ++ColumnIndex3;
                            }
                            else
                            {
                                activeSheet.Cells[(object)RowIndex4, (object)ColumnIndex3] = "";
                                activeSheet.get_Range(activeSheet.Cells[(object)RowIndex4, (object)ColumnIndex3], activeSheet.Cells[(object)RowIndex4, (object)ColumnIndex3]).Font.Size = (object)12;
                                activeSheet.get_Range(activeSheet.Cells[(object)RowIndex4, (object)ColumnIndex3], activeSheet.Cells[(object)RowIndex4, (object)ColumnIndex3]).Font.Bold = (object)true;
                                activeSheet.get_Range(activeSheet.Cells[(object)RowIndex4, (object)ColumnIndex3], activeSheet.Cells[(object)RowIndex4, (object)ColumnIndex3]).EntireColumn.ColumnWidth = (object)(Left_Data.Columns[index].Width / 10);
                                ++ColumnIndex3;
                            }
                        }
                    }
                    catch { }
                }
                activeSheet.get_Range(activeSheet.Cells[(object)RowIndex3, (object)1], activeSheet.Cells[(object)RowIndex4, (object)(ColumnIndex3 - 1)]).Borders.LineStyle = (object)1;
            }
            catch (Exception ex)
            {
                int num = (int)MessageBox.Show(ex.Message);
            }
            finally
            {
                application.Quit();
            }
        }

        public static void ExportExcel(DataGridView dgvGrid, string Name)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
                Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);
                Microsoft.Office.Interop.Excel._Worksheet worksheet = null;
                app.Visible = true;

                try
                {
                    worksheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.Sheets["Sheet1"];
                    worksheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.ActiveSheet;
                    worksheet.Name = Name.ToString();
                    for (int i = 1; i < dgvGrid.Columns.Count + 1; i++)
                    {
                        worksheet.Cells[1, i] = dgvGrid.Columns[i - 1].HeaderText;
                    }

                    for (int i = 0; i < dgvGrid.Rows.Count; i++)
                    {
                        for (int j = 0; j < dgvGrid.Columns.Count; j++)
                        {
                            try
                            {
                                worksheet.Cells[i + 2, j + 1] = dgvGrid.Rows[i].Cells[j].Value.ToString();
                            }
                            catch { }
                        }
                    }
                }
                catch (System.Exception ex)
                {

                }
                finally
                {
                    app.Quit();
                    workbook = null;
                    app = null;
                }
                //Cursor.Current = Cursors.Default;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        //public static string getdate() => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString("dd-MMM-yyyy hh:mm:ss tt");
    }
}

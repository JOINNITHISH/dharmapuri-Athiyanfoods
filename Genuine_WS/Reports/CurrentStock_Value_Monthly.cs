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
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace Genuine_WS.Reports
{
    public partial class CurrentStock_Value_Monthly : Form
    {
        public CurrentStock_Value_Monthly()
        {
            InitializeComponent();
        }

        int id = 0;
        public static String connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                fetch_record();  
            }
            catch { }
        }

        string previousMonth = "";
        public void fetch_record()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_stock_value_Monthly '" + FDate.Value.ToString("yyyyMM") + "','" + FDate.Value.ToString("yyyyMM")
                    + "','" + cmb_Branch.SelectedValue.ToString() + "','" + cmb_BillType.SelectedValue.ToString() + "','" + cmb_Category.Text
                    + "','" + cmb_godown.SelectedValue.ToString() + "'");
                dataGridView1.DataSource = dt;
                //dataGridView1.Columns["Type"].Visible = false;
                //dataGridView1.Columns["ID"].Visible = false;
                dataGridView1.Columns["Product"].Width = 350;
                previousMonth = FDate.Value.AddMonths(-1).ToString("MMMM")+" Closing";
                dataGridView1.Columns["OB Value"].HeaderText = previousMonth;
                filter();
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.getTable("select * from branch_master where branch_id=1");
                if (dt.Rows[0]["Branch_Type"].ToString() == "PD")
                {
                    dataGridView1.Columns["Production"].Visible = true;
                    label10.Visible = true;
                    txt_Production.Visible = true;
                }
                else
                {
                    dataGridView1.Columns["Production"].Visible = false;
                    label10.Visible = false;
                    txt_Production.Visible = false;
                }
            }
            catch { }
        }

        public void search()
        {
            try
            { 
            
            }
            catch { }
        }

        public void calc()
        {
            try
            {
                decimal tot_in = 0m;
                decimal tot_out = 0m;
                decimal tot = 0m;
                decimal tot_PCS = 0m;
                decimal tot_pur = 0m;
                decimal tot_salret = 0m;
                decimal tot_sal = 0m;
                decimal tot_prod = 0m;
                decimal tot_opening = 0m;
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    tot_in += decimal.Parse(dataGridView1.Rows[i].Cells["Stock IN"].Value.ToString());
                    tot_out += decimal.Parse(dataGridView1.Rows[i].Cells["Stock OUT"].Value.ToString());
                    //tot_sal += decimal.Parse(dataGridView1.Rows[i].Cells["PCS Stock OUT"].Value.ToString());
                    tot += decimal.Parse(dataGridView1.Rows[i].Cells["Stock Value"].Value.ToString());
                    tot_opening += decimal.Parse(dataGridView1.Rows[i].Cells["OB Value"].Value.ToString());
                    //tot_PCS += decimal.Parse(dataGridView1.Rows[i].Cells["PCS Stock"].Value.ToString());
                    //tot_Purret += decimal.Parse(dataGridView1.Rows[i].Cells["PurchaseReturn"].Value.ToString());
                    //tot_pur += decimal.Parse(dataGridView1.Rows[i].Cells["Purchase"].Value.ToString());
                    //tot_salret += decimal.Parse(dataGridView1.Rows[i].Cells["SalesReturn"].Value.ToString());
                    //tot_sal += decimal.Parse(dataGridView1.Rows[i].Cells["Sales"].Value.ToString());
                    //tot_prod += decimal.Parse(dataGridView1.Rows[i].Cells["Production"].Value.ToString());
                }
                txt_Opening.Text = tot_opening.ToString("0.00");
                txt_Purchase.Text = tot_in.ToString("0.00");
                txt_Closing.Text = tot.ToString("0.00");
                txt_bxsales.Text = tot_out.ToString("0.00");
                txt_PCSales.Text = tot_sal.ToString("0.00");
                txt_PCS.Text = tot_PCS.ToString("0.00");
                //txt_Production.Text = tot_prod.ToString("0.00");
                //txt_SalRet.Text = tot_salret.ToString("0.00");
                //txt_PurRet.Text = tot_Purret.ToString("0.00");
                //txt_SalRet.Text = tot_salret.ToString("0.00");
           }
            catch { }
        }

        private void getbackcolor()
        {
            try
            {
                this.BackColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["BG_Color"].ToString());
            }
            catch { }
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
            dbfunction.DGVStyle(dataGridView1, "2", "");
            getbackcolor();
            fetch_branch();
            fetch_combo();
            fetch_record();
            check = true;
        }

        public bool check;
        public void fetch_branch()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_combo_branch '" + dbfunction.rights + "','" + dbfunction.Branch + "'");
                cmb_Branch.DataSource = dbfunction.dt_branch;
                cmb_Branch.DisplayMember = "branch_code";
                cmb_Branch.ValueMember = "Branch_id";
                cmb_Branch.SelectedIndex = 0;
            }
            catch { }

            try
            {
                cmb_BillType.DataSource = dbfunction.dt_Ref.Select("Group='Bill Type'").CopyToDataTable();
                cmb_BillType.DisplayMember = "Name";
                cmb_BillType.ValueMember = "Code";
                cmb_BillType.SelectedIndex = 0;
            }
            catch { }
            try
            {
                cmb_godown.DataSource = dbfunction.rep_godown.Select("Status='A'").CopyToDataTable();
                cmb_godown.DisplayMember = "Name";
                cmb_godown.ValueMember = "ID";
                cmb_godown.SelectedIndex = 0;
            }
            catch { }
        }

        public void fetch_combo()
        {
            try
            {
                int branchid = 0;
                DataTable dt = new DataTable();
                if (dbfunction.Branch != "0")
                {
                    branchid = int.Parse(cmb_Branch.SelectedValue.ToString());
                }
                try
                {
                    dt = dbfunction.getTable("pr_fetch_report_combo_brand '" + branchid.ToString() + "'");
                    cmb_Brand.DataSource = dt;
                    cmb_Brand.DisplayMember = "pm_brand";
                    cmb_Brand.ValueMember = "pm_brand";
                    cmb_Brand.SelectedIndex = -1;
                }
                catch { }

                try
                {
                    dt = dbfunction.getTable("pr_fetch_report_combo_product '" + branchid.ToString() + "'");
                    cmb_Product.DataSource = dt;
                    cmb_Product.DisplayMember = "pm_name";
                    cmb_Product.ValueMember = "pm_name";
                    cmb_Product.SelectedIndex = -1;
                }
                catch { }
            }
            catch { }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            fetch_record();
        }

        private void button2_Click(object sender, EventArgs e)
        {//ExportToPdf();
            
        }

        
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void cmb_City_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmb_Brand.Text == "")
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                else
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "Brand like '" + cmb_Brand.Text + "'";
                }
                calc();
            }
            catch { }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            try
            {
                int branchid = 1;
                if (cmb_Branch.SelectedValue.ToString() != "0")
                {
                    branchid = int.Parse(cmb_Branch.SelectedValue.ToString());
                }
                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                ReportData = dbfunction.getTable("pr_stock_value_Monthly '" + FDate.Value.ToString("yyyyMM") + "','" + TDate.Value.ToString("yyyyMM")
                    + "','" + cmb_Branch.SelectedValue.ToString() + "','" + cmb_BillType.SelectedValue.ToString() + "','" + cmb_Category.Text
                    + "','" + cmb_godown.SelectedValue.ToString() + "'");
                oRpt = new Genuine_WS.Reports.Currentstock_value();
                oRpt.DataDefinition.FormulaFields["date"].Text = "'Period : " + FDate.Value.ToString("MMM/yyyy") + "'";
                DataTable dt = dbfunction.getTable("select * from Branch_master where Branch_id='" + branchid.ToString() + "'");
                oRpt.DataDefinition.FormulaFields["Branch_Name"].Text = "'" + dt.Rows[0]["branch_name"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Value"].Text = "'" + previousMonth + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + dt.Rows[0]["branch_address1"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_City"].Text = "'" + dt.Rows[0]["branch_address2"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_GSTNo"].Text = "'" + dt.Rows[0]["branch_GSTNo"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_PhoneNo"].Text = "'" + dt.Rows[0]["branch_Phone2"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_Logo"].Text = "'" + dt.Rows[0]["branch_image"].ToString() + "'";
                try
                {
                    ExportOptions exportOpts = new ExportOptions();
                    DiskFileDestinationOptions diskOpts = new DiskFileDestinationOptions();
                    oRpt.Database.Tables[0].SetDataSource(ReportData);
                    ExportOptions CrExportOptions = default(ExportOptions);
                    DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
                    PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
                    CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(dbfunction.FilePath_Print, "'" + dbfunction.PDF_Name + "'.pdf");
                    CrExportOptions = oRpt.ExportOptions;
                    var _with1 = CrExportOptions;
                    _with1.ExportDestinationType = ExportDestinationType.DiskFile;
                    _with1.ExportFormatType = ExportFormatType.PortableDocFormat;
                    _with1.DestinationOptions = CrDiskFileDestinationOptions;
                    _with1.FormatOptions = CrFormatTypeOptions;
                    oRpt.Export();
                    DialogResult result = MessageBox.Show("PDF Create and Save, If You Want Open Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(CrDiskFileDestinationOptions.DiskFileName);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error1 : "+ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error2 : " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
            // creating new WorkBook within Excel application
            Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);
            // creating new Excelsheet in workbook
            Microsoft.Office.Interop.Excel._Worksheet worksheet = null;
            // see the excel sheet behind the program
            //Funny
            app.Visible = true;
            // get the reference of first sheet. By default its name is Sheet1.
            // store its reference to worksheet
            try
            {
                //Fixed:(Microsoft.Office.Interop.Excel.Worksheet)
                worksheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.Sheets["Sheet1"];
                worksheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.ActiveSheet;
                // changing the name of active sheet
                worksheet.Name = "Export by Genuine IT";
                // storing header part in Excel
                for (int i = 1; i < dataGridView1.Columns.Count + 1; i++)
                {
                    worksheet.Cells[1, i] = dataGridView1.Columns[i - 1].HeaderText;
                }
                // storing Each row and column value to excel sheet
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    for (int j = 0; j < dataGridView1.Columns.Count; j++)
                    {
                        worksheet.Cells[i + 2, j + 1] = dataGridView1.Rows[i].Cells[j].Value.ToString();
                    }
                }
                //for (int i = 1; i < dgvstock.Columns.Count + 1; i++)
                //{
                //worksheet.Cells[4,i] = label5.Text.ToString();
                //}

                // save the application
                string fileName = String.Empty;
                //SaveFileDialog saveFileDialog1 = new SaveFileDialog();

                saveFileDialog1.Filter = "Excel files |*.xls|All files (*.*)|*.*";
                saveFileDialog1.FilterIndex = 2;
                saveFileDialog1.RestoreDirectory = true;

                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    fileName = saveFileDialog1.FileName;
                    //Fixed-old code :11 para->add 1:Type.Missing
                    workbook.SaveAs(fileName, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

                }
                else
                    return;

                // Exit from the application
                //app.Quit();
            }
            catch (System.Exception ex)
            {

            }
            finally
            {
                //app.Quit();
                workbook = null;
                app = null;
            }
        }

        private void cmb_Category_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmb_Category.Text == "")
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                else
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "ProductType like '" + cmb_Category.Text + "'";
                }
                calc();
            }
            catch { }
            //fetch_record();
        }

        private void cmb_Product_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmb_Product.Text == "")
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                else
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "ProductName like '" + cmb_Product.Text + "'";
                }
                calc();
            }
            catch { }
        }

        private void cmb_Branch_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (check)
                {
                    if (dbfunction.Branch != "0")
                    {
                        fetch_combo();
                    }
                    fetch_record();
                }
            }
            catch { }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            filter();
        }
        public void filter()
        {
            try
            {
                if (txt_Search.Text == "")
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                else
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "ProductName like '%"+txt_Search.Text+"%'";
                }
                calc();
            }
            catch { }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            fetch_record();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            dbfunction.ExportExcel(dataGridView1, "Stock Summary");
        }

        private void cmb_BillType_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_record();
        }

        private void cmb_godown_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_record();
        }

        private void button2_Click_2(object sender, EventArgs e)
        {
            whatsapp("Bill");
        }
        public void whatsapp(string sms)
        {
            //if (cellno != "")
            //{
            //    billstatus = "W";
            //    SAVE();

            //    string message = "";
            //    if (sms == "SMS")
            //    {
            //        message = "Invoice No: " + txt_InvoiceNo.Text + " %0aDt : " + inc_date.Value.ToString("dd.MM.yyyy") + "  %0aAmount Rs." +
            //            txt_NetAmt.Text + "&phone=+91" + cellno.ToString();
            //    }
            //    else
            //    {
            //        WebClient client = new WebClient();
            //        client.Credentials = new NetworkCredential(dbfunction.F_User_ID, dbfunction.F_Password);
            //        string filename = dbfunction.RemoveSpecialCharacters(txt_InvoiceNo.Text) + ".pdf";
            //        string filepath = dbfunction.FileSavePath_Print + "" + txt_InvoiceNo.Text.Replace("/", "-") + ".pdf";

            //        client.UploadFile(dbfunction.F_Ftp_URL + filename.ToString(), @"" + filepath);//dbfunction.RemoveSpecialCharacters(Bill_No.Text) 

            //        //pictureBox1.Visible = false;
            //        string Link = dbfunction.F_Http_URL + dbfunction.RemoveSpecialCharacters(txt_InvoiceNo.Text) + ".pdf";

            //        //System.Diagnostics.Process.Start("e/+91" + Contact_No.Text + "/?text=Hi Sir/Madam  %0aPlease Find Invoice %0a"+ Link);
            //        //string Contact_No = "6381168345";
            //        message = "Your invoice no: " + txt_InvoiceNo.Text + " for INR " + txt_NetAmt.Text + " has been created with " + cmb_name.Text
            //             + "(" + cellno.ToString() + ") See the invoice: " + Link + "&phone=+91" + cellno.ToString();
            //    }
            //    System.Diagnostics.Process.Start("https://api.whatsapp.com/send?text=" + message.ToString());
            //    Thread.Sleep(4000);
            //    System.Diagnostics.Process.Start("https://api.whatsapp.com/send?text=" + message.ToString());
            //}
            //else
            //{

            //}
        }

        private void button3_Click_1(object sender, EventArgs e)
        {

        }
    }
}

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

namespace Genuine_WS.Transaction.Production_Report
{
    public partial class Wastage_Report : Form
    {
        public Wastage_Report()
        {
            InitializeComponent();
            dbfunction.DGVStyle(gitDataGrid1, "", "resize");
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

        string radio = "";
        public void fetch_record()
        {
            try
            {
                if (load)
                {
                    gitDataGrid1.DataSource = "";
                    gitDataGrid1.Refresh();
                    ////DataTable dt = dbfunction.getTable("pr_fetch_Date_stock_report '" + FDate.Value.ToString("yyyyMMdd") + "','" + 
                    ////    TDate.Value.ToString("yyyyMMdd") + "','" + cmb_Branch.SelectedValue.ToString() + "','" + cmb_prodtype.Text + "'");
                    //string query = "DECLARE @cols AS NVARCHAR(MAX),@query  AS NVARCHAR(MAX)";
                    
                    //query += " select @cols = STUFF((SELECT  ',' +  QUOTENAME(Date) from(select distinct (convert(varchar,stk_Date,104)) as DAte  " +
                    //"from Stock_Table left outer join Product_Master on PM_id=STK_Prodid " +
                    //"where convert(varchar,STK_Date,112) between '" + FDate.Value.ToString("yyyyMMdd") + "' and '" + TDate.Value.ToString("yyyyMMdd")
                    //+ "' and (stk_tstatus='M' or stk_tstatus='E' or stk_tstatus='R') and (stk_branch = '" + cmb_Branch.SelectedValue.ToString() 
                    //+ "') and pm_type='" + cmb_prodtype.Text + "' ) as x  FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)') ,1,1,'') ";

                    //query += "set @query = 'SELECT pm_name as Product,' + @cols + ' from (select pm_name,convert(varchar,stk_Date,104) as Date,"+
                    //        "convert(decimal(18,2),isnull(((case when stk_tstatus=''M'' then (stk_Qtyin/stk_pqtyin)+(stk_Qtyout/stk_pqtyout) else (stk_Qtyout/stk_pqtyout)-(stk_Qtyin/stk_pqtyin) end)),0)) as Qty "+
                    //        " from stock_table left outer join product_master on pm_id=stk_Prodid where convert(varchar,stk_date,112)>=''"+
                    //        FDate.Value.ToString("yyyyMMdd")+"'' and convert(varchar,stk_date,112)<=''"+TDate.Value.ToString("yyyyMMdd")+"'' and (stk_branch = ''"+cmb_Branch.SelectedValue.ToString()
                    //        + "'') and pm_type=''" + cmb_prodtype.Text + "'' and (stk_tstatus=''M'' or stk_tstatus=''E'' or stk_tstatus=''R'')) x pivot (sum(Qty) for Date in (' + @cols + ')) p' ";
                    //query += "execute(@query);";

                    DataTable dt = dbfunction.getTable("pr_fetch_wastage_report '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','" + cmb_Branch.SelectedValue.ToString() + "'");
                    gitDataGrid1.DataSource = dt;
                    //int i = (dt.Rows.Count + 1);
                    //calculate();
                }
            }
            catch { }
        }

        void calculate()
        {
            try
            {
                int c1 = gitDataGrid1.Columns.Count-1 ;
                decimal tot = 0m;
                int count = gitDataGrid1.Rows.Count;
                for (int C = 0; C < c1; C++)
                {
                    for (int i = 0; i < gitDataGrid1.Rows.Count-1 ; i++)
                    {
                        try
                        {
                            tot = tot + decimal.Parse(gitDataGrid1.Rows[i].Cells[C + 1].Value.ToString());
                        }
                        catch { }
                    }
                    gitDataGrid1.Rows[count - 1].Cells[C + 1].Value = tot;
                    tot = 0;
                }

                // dataGridView1.Rows[count - 1].Cells[2].Value = tot1;

                gitDataGrid1.Rows[count - 1].DefaultCellStyle.ForeColor = Color.OrangeRed;
                gitDataGrid1.Rows[count - 1].DefaultCellStyle.Font = new Font("Tahoma", 12, FontStyle.Bold);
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
            //try
            //{
            //    decimal tot = 0m;
            //    decimal tot_Purret = 0m;
            //    decimal tot_pur = 0m;
            //    decimal tot_salret = 0m;
            //    decimal tot_sal = 0m;
            //    decimal tot_prod = 0m;
            //    decimal tot_opening = 0m;
            //    for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
            //    {
            //        tot += decimal.Parse(dataGridView1.Rows[i].Cells["Closing"].Value.ToString());
            //        tot_Purret += decimal.Parse(dataGridView1.Rows[i].Cells["PurchaseReturn"].Value.ToString());
            //        tot_pur += decimal.Parse(dataGridView1.Rows[i].Cells["Purchase"].Value.ToString());
            //        tot_salret += decimal.Parse(dataGridView1.Rows[i].Cells["SalesReturn"].Value.ToString());
            //        tot_sal += decimal.Parse(dataGridView1.Rows[i].Cells["Sales"].Value.ToString());
            //        tot_prod += decimal.Parse(dataGridView1.Rows[i].Cells["Production"].Value.ToString());
            //        tot_opening += decimal.Parse(dataGridView1.Rows[i].Cells["Opening"].Value.ToString());
            //    }
            //    txt_SalRet.Text = tot_salret.ToString("0.00");
            //    txt_Closing.Text = tot.ToString("0.00");
            //    txt_PurRet.Text = tot_Purret.ToString("0.00");
            //    txt_Sales.Text = tot_sal.ToString("0.00");
            //    txt_Production.Text = tot_prod.ToString("0.00");
            //    txt_SalRet.Text = tot_salret.ToString("0.00");
            //    txt_Opening.Text = tot_opening.ToString("0.00");
            //}
            //catch { }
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
                        gitDataGrid1.BackgroundColor = Color.FromArgb(Convert.ToInt32(dt.Rows[0]["Grid_color"].ToString(), 16));
                    }
                    catch
                    {
                        gitDataGrid1.BackgroundColor = Color.FromName(dt.Rows[0]["Grid_color"].ToString());
                    }
                }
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
            try
            {
                DataTable dt = dbfunction.dt_Ref.Select("Group='Production_Type'").CopyToDataTable();//.getTable("select * from state_master");
                cmb_prodtype.DataSource = dt;
                cmb_prodtype.DisplayMember = "Name";
                cmb_prodtype.ValueMember = "Code";
                cmb_prodtype.SelectedIndex = 0;
            }
            catch { }
            fetch_combo();
            load = true;
            fetch_record();
        }

        public void fetch_combo()
        {
            try
            {

                cmb_Branch.DataSource = dbfunction.dt_subbranch.Select("Branch_Status='A'").CopyToDataTable();
                cmb_Branch.DisplayMember = "Branch_Code";
                cmb_Branch.ValueMember = "Branch_id";
                cmb_Branch.SelectedIndex = 0;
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
            fetch_record();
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
                //ReportData = dbfunction.getTable("Pr_fetch_Sales_Return_prodwise '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','" + cmb_Branch.Text + "','" + cmb_Brand.Text + "','" + cmb_Product.Text + "','" + dbfunction.Acc_status + "'");
                //oRpt = new Genuine_WS.Transaction.SalRet_Report.ProdWise_SalRet_rpt();
                oRpt.DataDefinition.FormulaFields["fdate"].Text = "'Period Between :(" + FDate.Value.ToString("dd/MM/yyyy") + " - " + TDate.Value.ToString("dd/MM/yyyy") + ")'";
                DataTable dt = dbfunction.getTable("select * from Branch_master where Branch_id='" + branchid.ToString() + "'");
                oRpt.DataDefinition.FormulaFields["Branch_name"].Text = "'" + dt.Rows[0]["branch_name"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + dt.Rows[0]["branch_address1"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_City"].Text = "'" + dt.Rows[0]["branch_address2"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_GSTNo"].Text = "'" + dt.Rows[0]["branch_GSTNo"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_PhoneNo"].Text = "'" + dt.Rows[0]["branch_Phone2"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_Logo"].Text = "'" + dt.Rows[0]["branch_image"].ToString() + "'";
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
                for (int i = 1; i < gitDataGrid1.Columns.Count + 1; i++)
                {
                    worksheet.Cells[1, i] = gitDataGrid1.Columns[i - 1].HeaderText;
                }
                // storing Each row and column value to excel sheet
                for (int i = 0; i < gitDataGrid1.Rows.Count - 1; i++)
                {
                    for (int j = 0; j < gitDataGrid1.Columns.Count; j++)
                    {
                        worksheet.Cells[i + 2, j + 1] = gitDataGrid1.Rows[i].Cells[j].Value.ToString();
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
            //try
            //{
            //    if (cmb_Category.Text == "")
            //    {
            //        (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "";
            //    }
            //    else
            //    {
            //        (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "ProductType like '" + cmb_Category.Text + "'";
            //    }
            //    calc();
            //}
            //catch { }
            //fetch_record();
        }

        private void cmb_Product_SelectedIndexChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    if (cmb_Product.Text == "")
            //    {
            //        (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "";
            //    }
            //    else
            //    {
            //        (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "Product like '" + cmb_Product.Text + "'";
            //    }
            //    calc();
            //}
            //catch { }
        }

        private void radioProduct_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
               
                fetch_record();
            }
            catch { }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public bool load;
        private void cmb_prodtype_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_record();
        }
    }
}

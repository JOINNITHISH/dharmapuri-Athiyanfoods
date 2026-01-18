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
    public partial class Daily_Accounts : Form
    {
        public Daily_Accounts()
        {
            InitializeComponent();
            dbfunction.DGVStyle(dataGridView1, "2", "");
            dbfunction.DGVStyle(dataGridView2, "2", "");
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

        public void fetch_record()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_daily_accounts_detailed '" + dateTimePicker2.Value.ToString("yyyyMMdd") + "','" + dateTimePicker1.Value.ToString("yyyyMMdd") + "','" + 
                    cmb_Branch.SelectedValue.ToString() + "','" + dataGridView2.SelectedRows[0].Cells["Head"].Value.ToString() + "'");
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["odt"].Visible = false;
                dataGridView1.Columns["Head"].Visible = false;
                //dataGridView1.Columns["Head"].Width = 200;
                //dataGridView1.Columns["PartyName"].Width = 200;
                calc();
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
                decimal tot = 0m;
                decimal tot_Purret = 0m;
                decimal tot_pur = 0m;
                decimal tot_salret = 0m;
                decimal tot_sal = 0m;
                decimal tot_prod = 0m;
                decimal tot_opening = 0m;
                for (int i = 0; i < dataGridView1.Rows.Count ; i++)
                {
                    tot += decimal.Parse(dataGridView1.Rows[i].Cells["AmountIN"].Value.ToString());
                    //tot_Purret += decimal.Parse(dataGridView1.Rows[i].Cells["PurchaseReturn"].Value.ToString());
                    //tot_pur += decimal.Parse(dataGridView1.Rows[i].Cells["Purchase"].Value.ToString());
                    tot_salret += decimal.Parse(dataGridView1.Rows[i].Cells["AmountOUT"].Value.ToString());
                    //tot_sal += decimal.Parse(dataGridView1.Rows[i].Cells["Sales"].Value.ToString());
                    //tot_prod += decimal.Parse(dataGridView1.Rows[i].Cells["Production"].Value.ToString());
                    //tot_opening += decimal.Parse(dataGridView1.Rows[i].Cells["Opening"].Value.ToString());
                }
                txt_Purchase.Text = tot_pur.ToString("0.00");
                txt_SalRet.Text = tot_salret.ToString("0.00");
                txt_Closing.Text = (tot-tot_salret).ToString("0.00");
                txt_PurRet.Text = tot_Purret.ToString("0.00");
                txt_Sales.Text = tot.ToString("0.00");
                txt_Production.Text = tot_prod.ToString("0.00");
                txt_SalRet.Text = tot_salret.ToString("0.00");
                txt_Opening.Text = tot_opening.ToString("0.00");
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
            fetch_combo();
            fetch_supplier();
        }

        public void fetch_supplier()
        {
            try
            {
                int branchid = 0;
                DataTable dt = new DataTable();
                if (dbfunction.Branch != "0")
                {
                    branchid = int.Parse(cmb_Branch.SelectedValue.ToString());
                }
                dt = dbfunction.getTable("pr_fetch_daily_accounts '" + dateTimePicker2.Value.ToString("yyyyMMdd") + "','" + dateTimePicker1.Value.ToString("yyyyMMdd") + "','" + branchid.ToString() + "'");
                dataGridView2.DataSource = dt;
                //dbfunction.DGVStyle(dataGridView2, "2");
                //dataGridView2.Columns[0].Width = 50;
                //dataGridView2.Columns["ID"].Visible = false;
                //dataGridView2.Columns["Brand"].Visible = false;
                //dataGridView2.Columns["StockValue"].Visible = false;
                //dataGridView2.Columns["ProductName"].Width = 150;
            }
            catch { } 
            //try
            //{
            //    DataTable dt = dbfunction.getTable("select sup_id as ID,sup_name as Supplier from supplier_master where sup_status='A'");
            //    dataGridView2.DataSource = dt;
            //    dataGridView2.Columns["ID"].Visible = false;
            //}
            //catch { }
        }

        public void fetch_combo()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_combo_branch '" + dbfunction.rights + "','" + dbfunction.Branch + "'");
                cmb_Branch.DataSource = dt;
                cmb_Branch.DisplayMember = "branch_name";
                cmb_Branch.ValueMember = "ID";
                cmb_Branch.SelectedIndex = 0;
            }
            catch { }

            //try
            //{
            //    DataTable dt = dbfunction.getTable("select distinct pm_brand from product_master where pm_status='A'");
            //    cmb_Brand.DataSource = dt;
            //    cmb_Brand.DisplayMember = "pm_brand";
            //    cmb_Brand.ValueMember = "pm_brand";
            //    cmb_Brand.SelectedIndex = -1;
            //}
            //catch { }

            //try
            //{
            //    DataTable dt = dbfunction.getTable("select distinct pm_name from product_master where pm_status='A'");
            //    cmb_Product.DataSource = dt;
            //    cmb_Product.DisplayMember = "pm_name";
            //    cmb_Product.ValueMember = "pm_name";
            //    cmb_Product.SelectedIndex = -1;
            //}
            //catch { }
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
                ReportData = dbfunction.getTable("pr_currentstock '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','" + cmb_Branch.SelectedValue.ToString() + "','" + dbfunction.Acc_status + "','" + cmb_Category.Text + "'");
                oRpt = new Genuine_WS.Reports.Current_stock();
                oRpt.DataDefinition.FormulaFields["date"].Text = "'Period Between :(" + FDate.Value.ToString("dd/MM/yyyy") + " - " + TDate.Value.ToString("dd/MM/yyyy") + ")'";
                DataTable dt = dbfunction.getTable("select * from Branch_master where Branch_id='" + branchid.ToString() + "'");
                oRpt.DataDefinition.FormulaFields["Branch_Name"].Text = "'" + dt.Rows[0]["branch_name"].ToString() + "'";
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
                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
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
            //try
            //{
            //    if (cmb_Product.Text == "")
            //    {
            //        (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "";
            //    }
            //    else
            //    {
            //        (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "ProductName like '" + cmb_Product.Text + "'";
            //    }
            //    calc();
            //}
            //catch { }
        }

        private void dataGridView2_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            fetch_record();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            fetch_supplier();
            //fetch_record();
        }

        private void txt_Search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string query = "";
                if (txt_Search.Text != "")
                {
                    query = "ProductName like '" + txt_Search.Text + "%'";
                }
                (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = query;
            }
            catch { }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            GITCONTROL.GitClass.ExportExcel(dataGridView1, dataGridView2.SelectedRows[0].Cells["ProductName"].Value.ToString());
        }

        private void button14_Click(object sender, EventArgs e)
        {
            fetch_record();
        }
    }
}

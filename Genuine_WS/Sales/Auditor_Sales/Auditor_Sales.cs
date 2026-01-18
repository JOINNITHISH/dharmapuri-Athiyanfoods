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

namespace Genuine_WS.Sales.Auditor_Sales
{
    public partial class Auditor_Sales : Form
    {
        public Auditor_Sales()
        {
            InitializeComponent();
            dbfunction.DGVStyle(dataGridView1, "2", "");
        }

        int id = 0;
        string radio = "";
        public static String connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                fetch_record();  
            }
            catch { }
        }

        public bool load;
        public void fetch_record()
        {
            try
            {
                if (load == true)
                {
                    DataTable dt = dbfunction.getTable("Pr_fetch_sales_GSTReport '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','" + cmb_Branch.Text + "','" + cmb_City.Text + "','" + radio.ToString() + "','" + dbfunction.Acc_status + "'");
                    dataGridView1.DataSource = dt;
                    //dataGridView1.Columns["Rate"].Visible = false;
                    calc();
                    dataGridView1.Columns["odt"].Visible = false;
                    dataGridView1.Columns["CessAmount"].Visible = false;
                    dataGridView1.Columns["Freight"].Visible = false;
                    dataGridView1.Columns["odisc"].Visible = false;
                    dataGridView1.Columns["Dis"].Visible = false;
                    dataGridView1.Columns["Total"].Visible = false;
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
                decimal tot = 0m;
                decimal tot_gst = 0m;
                decimal tot_Disc = 0m;
                decimal tot_qty = 0m;
                decimal tot_tax = 0m;
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    tot += decimal.Parse(dataGridView1.Rows[i].Cells["Net"].Value.ToString());
                    //tot_gst += decimal.Parse(dataGridView1.Rows[i].Cells["CGST"].Value.ToString()) + decimal.Parse(dataGridView1.Rows[i].Cells["SGST"].Value.ToString()) + decimal.Parse(dataGridView1.Rows[i].Cells["IGST"].Value.ToString());
                    //tot_Disc += decimal.Parse(dataGridView1.Rows[i].Cells["Dis"].Value.ToString());
                    //tot_qty += decimal.Parse(dataGridView1.Rows[i].Cells["Qty"].Value.ToString());
                    //tot_tax += decimal.Parse(dataGridView1.Rows[i].Cells["Amount"].Value.ToString());
                }
                //txt_GST.Text = tot_gst.ToString("0.00");
                txt_NetAmt.Text = tot.ToString("0.00");
                //txt_QTY.Text = tot_qty.ToString("0.00");
                //txt_Taxable.Text = tot_tax.ToString("0.00");
                //txt_Disc.Text = tot_Disc.ToString("0.00");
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
            cmb_type.Text = "Date-Wise";
            radioGST_R1.Checked = true;
            fetch_combo();
            load = true;
            fetch_record();
        }

        public void fetch_combo()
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
                DataTable dt = dbfunction.getTable("pr_fetch_cus_city");
                cmb_City.DataSource = dt;
                cmb_City.DisplayMember = "cus_city";
                cmb_City.ValueMember = "cus_city";
                cmb_City.SelectedIndex = -1;
            }
            catch { }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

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
                ReportData = dbfunction.getTable("Pr_fetch_sales_GSTReport '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','" + cmb_Branch.Text + "','" + cmb_City.Text + "','" + radio.ToString() + "','" + dbfunction.Acc_status + "'");

                if (radioGST_R1.Checked == true)
                {
                    oRpt = new Genuine_WS.Sales.Auditor_Sales.Sales_GSTR1();
                }
                if (radioHSN.Checked == true)
                {
                    oRpt = new Genuine_WS.Sales.Auditor_Sales.Sales_HSNWise_rpt();
                }
                if (radioGST.Checked == true)
                {
                    oRpt = new Genuine_WS.Sales.Auditor_Sales.Sales_GSTWise_rpt();
                }
                if (radioGSTVal.Checked == true)
                {
                    oRpt = new Genuine_WS.Sales.Auditor_Sales.Sales_GSTtypewise_rpt();
                }
                if (radio_Sum.Checked == true)
                {
                    oRpt = new Genuine_WS.Sales.Auditor_Sales.Sales_summary_rpt();
                }
                try
                {
                    oRpt.DataDefinition.FormulaFields["fdate"].Text = "'Period Between :(" + FDate.Value.ToString("dd/MM/yyyy") + " - " + TDate.Value.ToString("dd/MM/yyyy") + ")'";
                    DataTable dt = dbfunction.getTable("select * from Branch_master where Branch_id='" + branchid.ToString() + "'");
                    oRpt.DataDefinition.FormulaFields["Branch_name"].Text = "'" + dt.Rows[0]["branch_name"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + dt.Rows[0]["branch_address1"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_GSTNo"].Text = "'" + dt.Rows[0]["branch_GSTNo"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_City"].Text = "'" + dt.Rows[0]["branch_address2"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_PhoneNo"].Text = "'" + dt.Rows[0]["branch_Phone2"].ToString() + "'";
                }
                catch { }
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
                    MessageBox.Show("Error1 : " + ex.Message);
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
                for (int i = 0; i < dataGridView1.Rows.Count ; i++)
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

        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {
            dataGridView1.DataSource = "";
            dataGridView1.Refresh();

            if (radio_Sum.Checked == true)
            {
                radio = "SUM";
            }
            if (radioGST_R1.Checked == true)
            {
                radio = "GR1";
            }
            if (radio_B2B.Checked == true)
            {
                radio = "B2B";
            }
            if (radioB2C.Checked == true)
            {
                radio = "B2C";
            }
            if (radioAnnexue.Checked == true)
            {
                radio = "AN2";
            }
            if (radioGST.Checked == true)
            {
                radio = "GST";
            }
            if (radioGSTPer.Checked == true)
            {
                radio = "GST%";
            }
            if (radioGSTVal.Checked == true)
            {
                radio = "GST VAL";
            }
            if (radioHSN.Checked == true)
            {
                radio = "HSN";
            }
            fetch_record();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            { 
            
            }
            catch { }
        }

        private void txt_Search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txt_Search.Text == "")
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                else
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "BillNo like '" + txt_Search.Text + "%' or Customer  like '" + txt_Search.Text + "%'";
                }
                calc();
            }
            catch { }
        }

        public bool load_fdate;
            public bool load_tdate;
        private void FDate_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (load_fdate)
                {
                    DateTime d1 = new DateTime();
                    d1 = FDate.Value;
                    if (cmb_type.Text == "Quartely")
                    {
                        TDate.Value = d1.AddDays(-1).AddMonths(3);
                    }
                    if (cmb_type.Text == "Half-Yearly")
                    {
                        //d1 = d1.AddMonths(6);
                        TDate.Value = d1.AddDays(-1).AddMonths(6);
                    }
                }
            }
            catch { }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button14_Click(object sender, EventArgs e)
        {
            fetch_record();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            dbfunction.ExportExcel(dataGridView1, "Sales Summary");
        }

        private void button12_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button15_Click(object sender, EventArgs e)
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
                ReportData = dbfunction.getTable("Pr_fetch_sales_GSTReport '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','" + cmb_Branch.Text + "','" + cmb_City.Text + "','" + radio.ToString() + "','" + dbfunction.Acc_status + "'");

                if (radioGST_R1.Checked == true)
                {
                    oRpt = new Genuine_WS.Sales.Auditor_Sales.Sales_GSTR1();
                }
                if (radioHSN.Checked == true)
                {
                    oRpt = new Genuine_WS.Sales.Auditor_Sales.Sales_HSNWise_rpt();
                }
                if (radioGST.Checked == true)
                {
                    oRpt = new Genuine_WS.Sales.Auditor_Sales.Sales_GSTWise_rpt();
                }
                if (radioGSTVal.Checked == true)
                {
                    oRpt = new Genuine_WS.Sales.Auditor_Sales.Sales_GSTtypewise_rpt();
                }
                if (radio_Sum.Checked == true)
                {
                    oRpt = new Genuine_WS.Sales.Auditor_Sales.Sales_summary_rpt();
                }
                try
                {
                    oRpt.DataDefinition.FormulaFields["fdate"].Text = "'Period Between :(" + FDate.Value.ToString("dd/MM/yyyy") + " - " + TDate.Value.ToString("dd/MM/yyyy") + ")'";
                    DataTable dt = dbfunction.getTable("select * from Branch_master where Branch_id='" + branchid.ToString() + "'");
                    oRpt.DataDefinition.FormulaFields["Branch_name"].Text = "'" + dt.Rows[0]["branch_name"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + dt.Rows[0]["branch_address1"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_GSTNo"].Text = "'" + dt.Rows[0]["branch_GSTNo"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_City"].Text = "'" + dt.Rows[0]["branch_address2"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_PhoneNo"].Text = "'" + dt.Rows[0]["branch_Phone2"].ToString() + "'";
                }
                catch { }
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
                    MessageBox.Show("Error1 : " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error2 : " + ex.Message);
            }
        }

        private void cmb_type_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cmb_type.Text != "Date-Wise")
            {
                //FDate.CustomFormat = "MMM/yyyy";
                //TDate.CustomFormat = "MMM/yyyy";
                try
                {
                    int d1 = DateTime.DaysInMonth(int.Parse(TDate.Value.ToString("yyyy")), 08);
                    TDate.Value = DateTime.Parse(DateTime.Now.ToString(d1 + "/MM/yyyy"));
                }
                catch { }
            }
            else
            {
                FDate.CustomFormat = "dd/MM/yyyy";
                TDate.CustomFormat = "dd/MM/yyyy";
            }
            get_tdate(TDate.Value);
        }

        private void TDate_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (load_tdate)
                {
                    get_tdate(TDate.Value);
                }
            }
            catch { }
        }

        public void get_tdate(DateTime d1)
        {
            if (cmb_type.Text == "Quartely")
            {
                //d1 = d1.AddMonths(-3);
                FDate.Value = d1.AddDays(1).AddMonths(-3);
                //FDate.Value = (d1.AddMonths(-3)).AddDays(-1);
            }
            if (cmb_type.Text == "Half-Yearly")
            {
                //d1 = d1.AddMonths(-6);
                FDate.Value = d1.AddDays(1).AddMonths(-6);
            }
        }

        private void FDate_Enter(object sender, EventArgs e)
        {
            load_fdate = true;
            load_tdate = false;
        }

        private void TDate_Enter(object sender, EventArgs e)
        {

            load_fdate = false;
            load_tdate = true;
        }
    }
}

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

namespace Genuine_WS.Sales.Sales_Report
{
    public partial class ProdWise_Sales : Form
    {
        public ProdWise_Sales()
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

        public bool load;
        DataTable dprod = new DataTable();
        public void fetch_record()
        {
            try
            {
                if (load)
                {
                    dprod = dbfunction.getTable("Pr_fetch_sales_prodwise '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd")
                        + "','" + cmb_Branch.SelectedValue.ToString() + "','" + cmb_Brand.Text + "','" + cmb_Product.Text + "','" + cmb_billtype.SelectedValue.ToString() + "'");
                    dataGridView1.DataSource = dprod;
                    dbfunction.DGVStyle(dataGridView1, "2", "");
                    //dataGridView1.Columns["odate"].Visible = false;
                    //dataGridView1.Columns["Rate"].Visible = false;
                    dataGridView1.Columns["CessAmount"].Visible = false;
                    dataGridView1.Columns["Freight"].Visible = false;
                    dataGridView1.Columns["odisc"].Visible = false;
                    dataGridView1.Columns["Dis"].Visible = false;
                    dataGridView1.Columns["Total"].Visible = false;
                    calc();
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
                    tot_gst += decimal.Parse(dataGridView1.Rows[i].Cells["CGST"].Value.ToString()) + decimal.Parse(dataGridView1.Rows[i].Cells["SGST"].Value.ToString()) + decimal.Parse(dataGridView1.Rows[i].Cells["IGST"].Value.ToString());
                    tot_Disc += decimal.Parse(dataGridView1.Rows[i].Cells["Dis"].Value.ToString());
                    tot_qty += decimal.Parse(dataGridView1.Rows[i].Cells["Qty"].Value.ToString());
                    tot_tax += decimal.Parse(dataGridView1.Rows[i].Cells["Amount"].Value.ToString());
                }
                txt_GST.Text = tot_gst.ToString("0.00");
                txt_NetAmt.Text = tot.ToString("0.00");
                txt_QTY.Text = tot_qty.ToString("0.00");
                txt_Taxable.Text = tot_tax.ToString("0.00");
                txt_Disc.Text = tot_Disc.ToString("0.00");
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
            fetch_branch();
            fetch_combo();
            load = true;
            fetch_record();
        }

        public void fetch_branch()
        {
            try
            {
                // DataTable dt = dbfunction.getTable("pr_fetch_combo_branch '" + dbfunction.rights + "','" + dbfunction.Branch + "'");
                cmb_Branch.DataSource = dbfunction.dt_branch;
                cmb_Branch.DisplayMember = "branch_code";
                cmb_Branch.ValueMember = "Branch_id";
                cmb_Branch.SelectedIndex = 0;

            }
            catch { }
            try
            {
                cmb_billtype.DataSource = dbfunction.dt_billmode.Select("GroupName='Bill Type' or GroupName=''").CopyToDataTable();
                cmb_billtype.DisplayMember = "Name";
                cmb_billtype.ValueMember = "Code";
                cmb_billtype.SelectedIndex = 0;
            }
            catch { }
        }

        public void fetch_combo()
        {
            try
            {
                DataTable dt = new DataTable();
                try
                {
                    dt = dbfunction.getTable("pr_fetch_report_combo_brand '" + dbfunction.Branch + "'");
                    cmb_Brand.DataSource = dt;
                    cmb_Brand.DisplayMember = "pm_brand";
                    cmb_Brand.ValueMember = "pm_brand";
                    cmb_Brand.SelectedIndex = -1;
                }
                catch { }

                try
                {
                    dt = dbfunction.getTable("pr_fetch_report_combo_product '" + dbfunction.Branch + "'");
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
            //fetch_combo();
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
                ReportData = dbfunction.getTable("Pr_fetch_sales_prodwise '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','" + cmb_Branch.Text + "','" + cmb_Brand.Text + "','" + cmb_Product.Text + "','" + dbfunction.Acc_status + "'");
                oRpt = new Genuine_WS.Sales.Sales_Report.ProdWise_Sales_rpt();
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
            dbfunction.ExportExcel(dataGridView1, "Product-Wise Sales");
        }

        private void cmb_Branch_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_record();
        }

        private void button4_Click(object sender, EventArgs e)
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
                ReportData = dbfunction.getTable("pr_currentstock '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','" + cmb_Branch.SelectedValue.ToString() + "','" + cmb_billtype.SelectedValue.ToString() + "','" + cmb_Brand.Text + "','0'");
                oRpt = new Genuine_WS.Sales.Sales_Report.Prodsal_stk();
                DataTable dt = dbfunction.getTable("select * from Branch_master where Branch_id='" + branchid.ToString() + "'");

                DataTable dtstk = dbfunction.getTable("pr_currentstock '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','" + cmb_Branch.SelectedValue.ToString() + "','" + cmb_billtype.SelectedValue.ToString() + "','" + cmb_Brand.Text + "','0'");
                oRpt.Subreports[0].SetDataSource(dtstk);
                oRpt.Subreports[0].DataDefinition.FormulaFields["date"].Text = "'" + FDate.Value.ToString("dd/MM/yyyy") + "  -  " + TDate.Value.ToString("dd/MM/yyyy") + "'";
                oRpt.Subreports[0].DataDefinition.FormulaFields["Branch_Name"].Text = "'" + dt.Rows[0]["branch_billName"].ToString() + "'";
                oRpt.Subreports[0].DataDefinition.FormulaFields["Value"].Text = "'Opening Stock'";

                DataTable dt1 = dbfunction.getTable("pr_fetch_sales_oprodwise '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','" + cmb_Branch.SelectedValue.ToString() + "','" + cmb_Brand.Text + "'");
                oRpt.Subreports[1].SetDataSource(dt1);
                oRpt.Subreports[1].DataDefinition.FormulaFields["fdate"].Text = "'" + FDate.Value.ToString("dd/MM/yyyy") + "  -  " + TDate.Value.ToString("dd/MM/yyyy") + "'";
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
                    MessageBox.Show("Error1 : " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error2 : " + ex.Message);
            }

            //try
            //{
            //    DataTable ReportData = new DataTable();
            //    ReportDocument oRpt = new ReportDocument();
            //    ReportData = dbfunction.getTable("pr_fetch_sales_oprodwise '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','" + cmb_Branch.SelectedValue.ToString() + "'");
            //    DataTable dt1 = dbfunction.getTable("pr_fetch_sales_oprodwise '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','" + cmb_Branch.SelectedValue.ToString() + "'");
            //    DataTable dt = dbfunction.getTable("pr_currentstock '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','" + cmb_Branch.SelectedValue.ToString() + "','" + dbfunction.Acc_status + "',''");
            //    oRpt = new Sales_Report.Prodsal_stk();
            //    oRpt.Subreports[0].SetDataSource(dt1);
            //    oRpt.Subreports[1].SetDataSource(dt);
            //    //oRpt.DataDefinition.FormulaFields["fdate"].Text = "'" + inc_date.Value.ToString("dd/MM/yyyy") + "  -  " + dateTimePicker1.Value.ToString("dd/MM/yyyy") + "'";
            //    oRpt.Subreports[0].DataDefinition.FormulaFields["fdate"].Text = "'" + FDate.Value.ToString("dd/MM/yyyy") + "  -  " + TDate.Value.ToString("dd/MM/yyyy") + "'";
            //    //oRpt.Subreports[1].DataDefinition.FormulaFields["date"].Text = "'" + FDate.Value.ToString("dd/MM/yyyy") + "  -  " + TDate.Value.ToString("dd/MM/yyyy") + "'";
            //    try
            //    {
            //        ExportOptions exportOpts = new ExportOptions();
            //        DiskFileDestinationOptions diskOpts = new DiskFileDestinationOptions();

            //        oRpt.Database.Tables[0].SetDataSource(ReportData);
            //        ExportOptions CrExportOptions = default(ExportOptions);
            //        DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
            //        PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
            //        CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(System.Configuration.ConfigurationSettings.AppSettings["FileSavePath_Print"].ToString(), "Product_Report.pdf");
            //        CrExportOptions = oRpt.ExportOptions;
            //        var _with1 = CrExportOptions;
            //        _with1.ExportDestinationType = ExportDestinationType.DiskFile;
            //        _with1.ExportFormatType = ExportFormatType.PortableDocFormat;
            //        _with1.DestinationOptions = CrDiskFileDestinationOptions;
            //        _with1.FormatOptions = CrFormatTypeOptions;
            //        oRpt.Export();
            //        DialogResult result = MessageBox.Show("PDF Create and Save, If You Want Open Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            //        if (result == DialogResult.Yes)
            //        {
            //            System.Diagnostics.Process.Start(CrDiskFileDestinationOptions.DiskFileName);
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show("Error in Bill Creation, Contact Admin");
            //    }
            //}
            //catch { }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                ReportData = dbfunction.getTable(("pr_fetch_daybook_daily '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','" + cmb_Branch.SelectedValue.ToString() + "'"));
                DataTable dt = dbfunction.getTable("Pr_fetch_sales_Invoicewise_old '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','" + cmb_Branch.Text + "','','',''");
                //DataTable st = dbfunction.getTable("pr_fetch_sales_Invoicewise '" + inc_date.Value.ToString("yyyyMMdd") + "','" + dateTimePicker1.Value.ToString("yyyyMMdd") + "','A2','',''");
                oRpt = new Reports.dailybk_bill();
                oRpt.Subreports[0].SetDataSource(dt);
                //oRpt.Subreports[1].SetDataSource(st);
                oRpt.DataDefinition.FormulaFields["fdate"].Text = "'" + TDate.Value.ToString("dd/MM/yyyy") + "  -  " + TDate.Value.ToString("dd/MM/yyyy") + "'";
                //oRpt.DataDefinition.FormulaFields["Rate"].Text = "'" + txtgrandtotal.Text + "'";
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
                    MessageBox.Show("Error in Bill Creation, Contact Admin");
                }
            }
            catch { }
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
                 ReportDocument oRpt = new ReportDocument();
                 DataTable ReportData = new DataTable();
                 ReportData = dprod;
                 //dprod = dbfunction.getTable("Pr_fetch_sales_prodwise '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") 
                 //   + "','" + cmb_Branch.SelectedValue.ToString() + "','" + cmb_Brand.Text + "','" + cmb_Product.Text + "','" + dbfunction.Acc_status + "'");
                oRpt = new Genuine_WS.Sales.Sales_Report.ProdWise_Sales_rpt();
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
                    MessageBox.Show("Error1 : " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error2 : " + ex.Message);
            }
        }

        private void FDate_ValueChanged(object sender, EventArgs e)
        {
            fetch_record();
        }
    }
}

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

namespace Genuine_WS.Sales.Deleted_Sales
{
    public partial class Billwise_Sales : Form
    {
        public Billwise_Sales()
        {
            InitializeComponent();
            dbfunction.DGVStyle(dataGridView1, "1", "");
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
        public DataTable drec = new DataTable();
        public void fetch_record()
        {
            try
            {
                if (load)
                {
                    drec = dbfunction.getTable("Pr_fetch_Sales_delete_InvoiceWise '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd")
                        + "','" + cmb_Branch.SelectedValue.ToString() + "','" + cmb_City.Text + "','" + cmb_paymode.Text + "','" +
                        cmb_billtype.SelectedValue.ToString() + "','" + cmb_paytype.SelectedValue.ToString() + "'");
                    dataGridView1.DataSource = drec;
                    //dataGridView1.Columns["odt"].Visible = false;
                    ////dataGridView1.Columns["Rate"].Visible = false;
                    //dataGridView1.Columns["CessAmount"].Visible = false;
                    //dataGridView1.Columns["Freight"].Visible = false;
                    //dataGridView1.Columns["odisc"].Visible = false;
                    //dataGridView1.Columns["Dis"].Visible = false;
                    //dataGridView1.Columns["Total"].Visible = false; 
                    //dataGridView1.Columns["Status"].Visible = false;
                    //dataGridView1.Columns["PaidAmt"].Visible = false;
                    //dataGridView1.Columns["UniqID"].Visible = false;
                    //dataGridView1.Columns["PurRate"].Visible = false;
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
            //radioButton1.Checked = true;
            fetch_combo();
            load = true;
            fetch_record();
        }

        public void fetch_branch()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_combo_branch '" + dbfunction.Branch + "'");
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
            try
            {
                cmb_paymode.DataSource = dbfunction.dt_billmode.Select("GroupName='Payment Type' or GroupName=''").CopyToDataTable();
                cmb_paymode.DisplayMember = "Name";
                cmb_paymode.ValueMember = "Code";
                cmb_paymode.SelectedIndex = 0;
            }
            catch { }
        }

        public void fetch_combo()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_cus_city");

                cmb_City.DataSource = dbfunction.dt_user;
                cmb_City.DisplayMember = "username";
                cmb_City.ValueMember = "useriid";
                cmb_City.SelectedIndex = 0;
            }
            catch { }
            //try
            //{
            //    DataTable dt = dbfunction.getTable("pr_fetch_cus_city");
            //    cmb_City.DataSource = dt;
            //    cmb_City.DisplayMember = "cus_city";
            //    cmb_City.ValueMember = "cus_city";
            //    cmb_City.SelectedIndex = -1;
            //}
            //catch { } 
            try
            {
                cmb_paytype.DataSource = dbfunction.dt_column;
                cmb_paytype.DisplayMember = "Head";
                cmb_paytype.ValueMember = "column_name";
                cmb_paytype.SelectedIndex = 0;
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
                ReportData = dbfunction.getTable("Pr_fetch_sales_Invoicewise '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','" + cmb_Branch.Text + "','" + cmb_City.Text + "','" + radio.ToString() + "','" + dbfunction.Acc_status + "'");
                oRpt = new Genuine_WS.Sales.Sales_Report.Billwise_Sales_rpt();
                oRpt.DataDefinition.FormulaFields["fdate"].Text = "'Period Between :(" + FDate.Value.ToString("dd/MM/yyyy") + " - " + TDate.Value.ToString("dd/MM/yyyy") + ")'";
                DataTable dt = dbfunction.getTable("select * from Branch_master where Branch_id='" + branchid.ToString() + "'");
                oRpt.DataDefinition.FormulaFields["Branch_name"].Text = "'" + dt.Rows[0]["branch_name"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + dt.Rows[0]["branch_address1"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_City"].Text = "'" + dt.Rows[0]["branch_address2"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_GSTNo"].Text = "'" + dt.Rows[0]["branch_GSTNo"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_PhoneNo"].Text = "'" + dt.Rows[0]["branch_Phone2"].ToString() + "'";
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
            dbfunction.ExportExcel(dataGridView1, "Bill-Wise Sales");
        }

        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {
            //if (radioButton1.Checked == true)
            //{
            //    radio = "";
            //}
            //if (radioButton2.Checked == true)
            //{
            //    radio = "CASH";
            //}
            //if (radioButton3.Checked == true)
            //{
            //    radio = "CREDIT";
            //}
            //fetch_record();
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

        private void FDate_ValueChanged(object sender, EventArgs e)
        {
            fetch_record();  
        }

        private void TDate_ValueChanged(object sender, EventArgs e)
        {
            fetch_record();  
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
                oRpt = new Genuine_WS.Sales.Sales_Report.Billwise_Sales_rpt();
                DataTable dt = dbfunction.dt_subbranch.Select("Branch_id='" + branchid.ToString() + "'").CopyToDataTable();//dbfunction.getTable("select * from Branch_master where Branch_id='" + branchid.ToString() + "'");
                oRpt.DataDefinition.FormulaFields["fdate"].Text = "'Period Between :(" + FDate.Value.ToString("dd/MM/yyyy") + " - " + TDate.Value.ToString("dd/MM/yyyy") + ")'";
                oRpt.DataDefinition.FormulaFields["Branch_name"].Text = "'" + dt.Rows[0]["branch_name"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + dt.Rows[0]["branch_address1"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_City"].Text = "'" + dt.Rows[0]["branch_address2"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_GSTNo"].Text = "'" + dt.Rows[0]["branch_GSTNo"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_PhoneNo"].Text = "'" + dt.Rows[0]["branch_Phone2"].ToString() + "'";
                dbfunction.pdf_rpt("Detailed_Report", drec, oRpt, dbfunction.FilePath_Print, "V");
            }
            catch { }
        }

        private void cmb_paymode_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click_2(object sender, EventArgs e)
        {
            try
            {
                int branchid = 1;
                if (cmb_Branch.SelectedValue.ToString() != "0")
                {
                    branchid = int.Parse(cmb_Branch.SelectedValue.ToString());
                }
                ReportDocument oRpt = new ReportDocument();
                DataTable ReportData = dbfunction.getTable("Pr_fetch_Daily_sales_Report '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd")
                        + "','" + cmb_Branch.SelectedValue.ToString() + "','" + cmb_City.Text + "','" + cmb_billtype.SelectedValue.ToString() + "','" +
                        cmb_paymode.Text + "','" + cmb_paytype.Text + "'");
                oRpt = new Genuine_WS.Sales.Sales_Report.Daily_Sales2_rpt();
                DataTable dt = dbfunction.dt_subbranch.Select("Branch_id='" + branchid.ToString() + "'").CopyToDataTable();//dbfunction.getTable("select * from Branch_master where Branch_id='" + branchid.ToString() + "'");
                oRpt.DataDefinition.FormulaFields["fdate"].Text = "'Period Between :(" + FDate.Value.ToString("dd/MM/yyyy") + " - " + TDate.Value.ToString("dd/MM/yyyy") + ")'";
                oRpt.DataDefinition.FormulaFields["Branch_name"].Text = "'" + dt.Rows[0]["branch_name"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + dt.Rows[0]["branch_address1"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_City"].Text = "'" + dt.Rows[0]["branch_address2"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_GSTNo"].Text = "'" + dt.Rows[0]["branch_GSTNo"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_PhoneNo"].Text = "'PayMode : " + cmb_paymode.Text + "'";
                dbfunction.pdf_rpt("Detailed_Report", ReportData, oRpt, dbfunction.FilePath_Print, "V");
            }
            catch { }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            try
            {
                int branchid = 1;
                if (cmb_Branch.SelectedValue.ToString() != "0")
                {
                    branchid = int.Parse(cmb_Branch.SelectedValue.ToString());
                }
                ReportDocument oRpt = new ReportDocument();
                DataTable ReportData = dbfunction.getTable("Pr_fetch_Daily_sales_Report '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd")
                        + "','" + cmb_Branch.SelectedValue.ToString() + "','" + cmb_City.Text + "','" + cmb_billtype.SelectedValue.ToString() + "','" +
                        cmb_paymode.Text + "','" + cmb_paytype.Text + "'");
                oRpt = new Genuine_WS.Sales.Sales_Report.Daily_Sales_rpt();
                DataTable dt = dbfunction.dt_subbranch.Select("Branch_id='" + branchid.ToString() + "'").CopyToDataTable();//dbfunction.getTable("select * from Branch_master where Branch_id='" + branchid.ToString() + "'");
                oRpt.DataDefinition.FormulaFields["fdate"].Text = "'Period Between :(" + FDate.Value.ToString("dd/MM/yyyy") + " - " + TDate.Value.ToString("dd/MM/yyyy") + ")'";
                oRpt.DataDefinition.FormulaFields["Branch_name"].Text = "'" + dt.Rows[0]["branch_name"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + dt.Rows[0]["branch_address1"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_City"].Text = "'" + dt.Rows[0]["branch_address2"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_GSTNo"].Text = "'" + dt.Rows[0]["branch_GSTNo"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_PhoneNo"].Text = "'PayMode : " + cmb_paymode.Text + "'";
                dbfunction.pdf_rpt("Detailed_Report", ReportData, oRpt, dbfunction.FilePath_Print, "V");
            }
            catch { }
        }

        private void txt_Taxable_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_Disc_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void txt_GST_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

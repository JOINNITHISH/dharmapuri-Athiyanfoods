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

namespace Genuine_WS.Purchase.Purchase_Report
{
    public partial class Party_Abstract : Form
    {
        public Party_Abstract()
        {
            InitializeComponent();
            dbfunction.DGVStyle(dataGridView1, "2", "");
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

        int cusid = 0;
        public void fetch_record()
        {
            try
            {
                if (cusid > 0)
                {
                    string status = "";
                    if (radioButton1.Checked == true)
                    {
                        status = "P";
                    }
                    if (radioButton2.Checked == true)
                    {
                        status = "B";
                    }
                    if (radioButton3.Checked == true)
                    {
                        status = "A";
                    }
                    dataGridView1.DataSource = "";
                    DataTable dt = dbfunction.getTable("pr_fetch_purchase_party_abstract '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd")
                        + "','" + cusid.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "','" + status.ToString() + "'");
                    dataGridView1.DataSource = dt;
                    //dataGridView1.Columns["Customer"].Width = 210;
                    //dataGridView1.Columns["Odt"].Visible = false;
                    //dataGridView1.Columns["CessAmount"].Visible = false;
                    //dataGridView1.Columns["Freight"].Visible = false;
                    //dataGridView1.Columns["odisc"].Visible = false;
                    //dataGridView1.Columns["Dis"].Visible = false;
                    //dataGridView1.Columns["Total"].Visible = false;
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
                    tot += decimal.Parse(dataGridView1.Rows[i].Cells["Net Amount"].Value.ToString());
                    //tot_gst += decimal.Parse(dataGridView1.Rows[i].Cells["GST"].Value.ToString());
                    //tot_Disc += decimal.Parse(dataGridView1.Rows[i].Cells["Dis"].Value.ToString());
                    tot_qty += decimal.Parse(dataGridView1.Rows[i].Cells["Qty"].Value.ToString());
                    //tot_tax += decimal.Parse(dataGridView1.Rows[i].Cells["Amount"].Value.ToString());
                }
                txt_GST.Text = tot_gst.ToString("0.00");
                txt_NetAmt.Text = tot.ToString("0.00");
                txt_QTY.Text = tot_qty.ToString("0.00");
                txt_Taxable.Text = tot_tax.ToString("0.00");
                txt_Disc.Text = tot_Disc.ToString("0.00");

                //try
                //{
                //    int iCount = dataGridView1.Rows.Count;
                //    int k = 0;
                //    int l = 0;
                //    for (int i = 0; i < iCount - 1; i++)
                //    {
                //        try
                //        {
                //            l = int.Parse(dataGridView1.Rows[i].Cells[0].Value.ToString());
                //        }
                //        catch { }
                //         for (int j = i + 1; j <= iCount - 1; j++)
                //        {
                //            if (dataGridView1.Rows[i].Cells[0].Value.Equals(dataGridView1.Rows[j].Cells[0].Value))
                //            {
                //                dataGridView1.Rows[j].Cells[0].Value = "";
                //                dataGridView1.Rows[j].Cells[1].Value = "";
                //                dataGridView1.Rows[j].Cells[2].Value = "";
                //            }
                //        }
                //    }
                //}
                //catch { }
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
            dbfunction.DGVStyle(dataGridView2, "2", "");
            fetch_branch();
            fetch_combo();
            fetch_customer();
            radioButton1.Checked = true;
        }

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
        }


        public void fetch_combo()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select distinct cus_city from customer_master where cus_status='A'");
                cmb_City.DataSource = dt;
                cmb_City.DisplayMember = "cus_city";
                cmb_City.ValueMember = "cus_city";
                cmb_City.SelectedIndex = -1;
            }
            catch { }
           
        }

        public void fetch_customer()
        {
            try
            {
                try
                {
                    string query = "select Cus_id as ID,cus_name as PartyName,Cus_ContactNo as CellNo from customer_master where (Cus_PStatus='P' or Cus_PStatus='B') and Cus_Status='A' and cus_branch='" + dbfunction.Branch + "'";
                    DataTable dt = dbfunction.getTable(query);
                    dataGridView2.DataSource = dt;
                    //dataGridView2.Columns[1].Width = 250;
                    dataGridView2.Columns["ID"].Visible = false;
                }
                catch { }
                //int branchid = 0;
                //DataTable dt = new DataTable();
                //if (dbfunction.Branch != "0")
                //{
                //    branchid = int.Parse(cmb_Branch.SelectedValue.ToString());
                //}
                //try
                //{
                //    //dt = dbfunction.getTable("pr_fetch_payment_partyname '" + cmb_City.Text + "','S','" + branchid.ToString() + "'");
                //    cmb_Party.DataSource = dbfunction.dt_party;
                //    cmb_Party.DisplayMember = "Party";
                //    cmb_Party.ValueMember = "ID";
                //    cmb_Party.SelectedIndex = -1;
                //}
                //catch { }

                //try
                //{
                //    dt = dbfunction.getTable("pr_fetch_report_combo_product '" + branchid.ToString() + "'");
                //    cmb_Product.DataSource = dt;
                //    cmb_Product.DisplayMember = "pm_name";
                //    cmb_Product.ValueMember = "pm_name";
                //    cmb_Product.SelectedIndex = -1;
                //}
                //catch { }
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
            if (dbfunction.Branch != "0")
            {
                fetch_customer();
            }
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
                ReportData = dbfunction.getTable("Pr_fetch_sales_cuswise '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','" + cmb_Branch.Text + "','" + cmb_Party.SelectedValue.ToString() + "','" + dbfunction.Acc_status + "'");
                oRpt = new Genuine_WS.Sales.Sales_Report.CusWise_Sales_rpt();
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
            dbfunction.ExportExcel(dataGridView1, "Customer-Wise Sales");
        }

        private void cmb_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_record();
        }

        private void cmb_Product_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_record();
        }

        private void txtproduct_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtproduct.Text == "")
                {
                    (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                else
                {
                    (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = "PartyName like '" + txtproduct.Text + "%' or CellNo like '" + txtproduct.Text + "%'";
                }
            }
            catch { }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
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
                ReportData = dbfunction.getTable("Pr_fetch_sales_cuswise '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','" + cmb_Branch.Text + "','" + cmb_Party.SelectedValue.ToString() + "','" + dbfunction.Acc_status + "'");
                oRpt = new Genuine_WS.Sales.Sales_Report.CusWise_Sales_rpt();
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

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cmb_Party_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {
            fetch_record();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                cusid = int.Parse(dataGridView2.Rows[e.RowIndex].Cells["ID"].Value.ToString());
                fetch_record();
            }
            catch { }
        }
    }
}

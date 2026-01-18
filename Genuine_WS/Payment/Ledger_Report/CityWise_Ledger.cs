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

namespace Genuine_WS.Payment.Ledger_Report
{
    public partial class CityWise_Ledger : Form
    {
        public CityWise_Ledger()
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

        public void fetch_record()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_city_balance_report '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','" + cmb_City.Text + "','" + radio.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "'");
                dataGridView1.DataSource = dt;
                dbfunction.DGVStyle(dataGridView1, "2", "");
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
                decimal tot_debit = 0m;
                decimal tot_credit = 0m;
                decimal tot_Disc = 0m;
                decimal tot_qty = 0m;
                decimal tot_tax = 0m;
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    tot_debit += decimal.Parse(dataGridView1.Rows[i].Cells["NetAmt"].Value.ToString());
                    tot_credit += decimal.Parse(dataGridView1.Rows[i].Cells["PaidAmt"].Value.ToString());
                    tot_Disc += decimal.Parse(dataGridView1.Rows[i].Cells["Disc"].Value.ToString());
                }
                txt_Credit.Text = tot_credit.ToString("0.00");
                textBox1.Text = tot_Disc.ToString("0.00");
                txt_NetAmt.Text = (tot_debit - tot_credit - tot_Disc).ToString("0.00");
                txt_Debit.Text = tot_debit.ToString("0.00");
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
            radioButton1.Checked = true;
            fetch_combo();
            fetch_customer();
            fetch_record();
        }

        public void fetch_combo()
        {
            try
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
                if (radioButton1.Checked == true)
                {
                    DataTable dt = dbfunction.getTable("select distinct cus_city as City from customer_master where cus_status='A'");
                    cmb_City.DataSource = dt;
                    cmb_City.DisplayMember = "City";
                    cmb_City.ValueMember = "city";
                    cmb_City.SelectedIndex = -1;
                }
                if (radioButton2.Checked == true)
                {
                    DataTable dt = dbfunction.getTable("select distinct sup_city as City from supplier_master where sup_status='A'");
                    cmb_City.DataSource = dt;
                    cmb_City.DisplayMember = "City";
                    cmb_City.ValueMember = "city";
                    cmb_City.SelectedIndex = -1;
                }
            }
            catch { }
        }

        public void fetch_customer()
        {
            //try
            //{
            //    DataTable dt = dbfunction.getTable("pr_fetch_payment_partyname '" + cmb_City.Text + "','" + radio.ToString() + "'");
            //    cmb_name.DataSource = dt;
            //    cmb_name.DisplayMember = "Party";
            //    cmb_name.ValueMember = "ID";
            //    cmb_name.SelectedIndex = -1;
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
            //fetch_customer();
            //fetch_record();
            try
            {
                (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = string.Format("City = '{0}'", cmb_City.Text);
            }
            catch { }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            try
            {
                int branchid = 1;
                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                ReportData = dbfunction.getTable("pr_fetch_city_bill_balrep '" + TDate.Value.ToString("yyyyMMdd") + "','" + cmb_City.Text + "','" + radio.ToString() + "','P','"+cmb_Branch.SelectedValue.ToString()+"'");
                oRpt = new Genuine_WS.Payment.Ledger_Report.City_BIllWise_rpt();
                //oRpt.DataDefinition.FormulaFields["date"].Text = "'BALANCE LEDGER ON " + Tdate.Value.ToString("dd/MM/yyyy") + "'";
                if (cmb_Branch.SelectedValue.ToString() != "0")
                {
                    branchid = int.Parse(cmb_Branch.SelectedValue.ToString());
                }
                DataTable dt = dbfunction.getTable("select * from Branch_master where Branch_id='" + branchid.ToString() + "'");
                oRpt.DataDefinition.FormulaFields["Branchname"].Text = "'" + dt.Rows[0]["branch_name"].ToString() + "'";
                //string cus = label3.Text + " " + cmb_name.Text;
                //oRpt.DataDefinition.FormulaFields["PartyName"].Text = "'" + cus.ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + dt.Rows[0]["branch_address1"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_City"].Text = "'" + dt.Rows[0]["branch_address2"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_GSTNo"].Text = "'" + dt.Rows[0]["branch_GSTNo"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_PhoneNo"].Text = "'" + dt.Rows[0]["branch_Phone2"].ToString() + "'";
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

        private void cmb_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_record();
        }

        string radio = "";
        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
            {
                radio = "S";
                //label3.Text = "CUSTOMER :";
            }
            if (radioButton2.Checked == true)
            {
                radio = "P";
                //label3.Text = "SUPPLIER :";
            }
            fetch_combo();
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            format = 1;
            print_ledger();
        }

        int format = 1;

        public void print_ledger()
        {
            try
            {
                int branchid = 1;
                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                ReportData = dbfunction.getTable("pr_fetch_city_balance_report '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','" + cmb_City.Text + "','" + radio.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "'");
                if (format == 1)
                {
                    oRpt = new Genuine_WS.Payment.Ledger_Report.City_wise_rpt();
                }
                if (format == 2)
                {
                    oRpt = new Genuine_WS.Payment.Ledger_Report.City_bal_ledger1_rpt();
                }
                //oRpt.DataDefinition.FormulaFields["date"].Text = "'BALANCE LEDGER ON " + Tdate.Value.ToString("dd/MM/yyyy") + "'";
                DataTable dt = dbfunction.getTable("select * from Branch_master where Branch_id='" + branchid.ToString() + "'");
                //oRpt.DataDefinition.FormulaFields["Branchname"].Text = "'" + dt.Rows[0]["branch_name"].ToString() + "'";
                //string cus = label3.Text + " " + cmb_name.Text;
                //oRpt.DataDefinition.FormulaFields["PartyName"].Text = "'" + cus.ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + dt.Rows[0]["branch_address1"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_City"].Text = "'" + dt.Rows[0]["branch_address2"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_GSTNo"].Text = "'" + dt.Rows[0]["branch_GSTNo"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_PhoneNo"].Text = "'" + dt.Rows[0]["branch_Phone2"].ToString() + "'";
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

        private void button5_Click(object sender, EventArgs e)
        {
            format = 2;
            print_ledger();
        }

        string paidstatus = "";

        private void button6_Click(object sender, EventArgs e)
        {
            paidstatus = "C";
            print_ledger_city();
        }

        public void print_ledger_city()
        {
            try
            {
                int branchid = 1;
                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                ReportData = dbfunction.getTable("pr_fetch_citywise_ledger '" + TDate.Value.ToString("yyyyMMdd") + "','" + cmb_City.Text + "','" + radio.ToString() + "','" + dbfunction.Acc_status + "','" + paidstatus.ToString() + "',''");
                oRpt = new Genuine_WS.Payment.Ledger_Report.City_Ledger_Balance_rpt();
                //oRpt.DataDefinition.FormulaFields["date"].Text = "'BALANCE LEDGER ON " + Tdate.Value.ToString("dd/MM/yyyy") + "'";
                DataTable dt = dbfunction.getTable("select * from Branch_master where Branch_id='" + branchid.ToString() + "'");
                oRpt.DataDefinition.FormulaFields["Branchname"].Text = "'" + dt.Rows[0]["branch_name"].ToString() + "'";
                //string cus = label3.Text + " " + cmb_name.Text;
                //oRpt.DataDefinition.FormulaFields["PartyName"].Text = "'" + cus.ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + dt.Rows[0]["branch_address1"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_City"].Text = "'" + dt.Rows[0]["branch_address2"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_GSTNo"].Text = "'" + dt.Rows[0]["branch_GSTNo"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_PhoneNo"].Text = "'" + dt.Rows[0]["branch_Phone2"].ToString() + "'";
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

        private void button7_Click(object sender, EventArgs e)
        {
            paidstatus = "P";
            print_ledger_city();
        }

        private void cmb_Branch_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_record();
        }
    }
}

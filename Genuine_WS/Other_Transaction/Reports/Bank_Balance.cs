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

namespace Genuine_WS.Other_Transaction.Reports
{
    public partial class Bank_Balance : Form
    {
        public Bank_Balance()
        {
            InitializeComponent();
            dbfunction.DGVStyle(dataGridView1, "", "Resize");
            dbfunction.DGVStyle(dataGridView2, "", "Resize");
            dbfunction.DGVStyle(dataGridView3, "", "Resize");
        }

        int id = 0;
        public static String connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                fetch_customer();
                fetch_record();  
            }
            catch { }
        }

        int cusid = 0;
        public void fetch_record()
        {
            try
            {
                //if (cusid != 0)
                {
                    DataTable dt = dbfunction.getTable("pr_fetch_Bank_Balance_Dtwise '" + cusid.ToString() + "','" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','T'");
                    dataGridView1.DataSource = dt;
                    //dataGridView1.Columns["odt"].Visible = false;
                    dt = dbfunction.getTable("pr_fetch_Bank_Balance_Dtwise '" + cusid.ToString() + "','" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','D'");
                    dataGridView3.DataSource = dt;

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
                decimal tot_debit = 0m;
                decimal tot_credit = 0m;
                decimal tot_Disc = 0m;
                decimal tot_qty = 0m;
                decimal tot_tax = 0m;
                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                    tot_debit += decimal.Parse(dataGridView1.Rows[i].Cells["AmountIN"].Value.ToString());
                    tot_credit += decimal.Parse(dataGridView1.Rows[i].Cells["AmountOUT"].Value.ToString());
                }
                txt_Credit.Text = tot_credit.ToString("0.00");
                txt_NetAmt.Text = (tot_debit-tot_credit).ToString("0.00");
                txt_Debit.Text = tot_debit.ToString("0.00");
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
            getbackcolor();
        }

        private void getbackcolor()
        {
            try
            {
                this.BackColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["BG_Color"].ToString());
            }
            catch { }
        }

        public void fetch_combo()
        {
            try
            {
                if (radioButton1.Checked == true)
                {
                    DataTable dt = dbfunction.getTable("select distinct cus_city as City from cus_master where cus_status='A'");
                    cmb_City.DataSource = dt;
                    cmb_City.DisplayMember = "City";
                    cmb_City.ValueMember = "city";
                    cmb_City.SelectedIndex = -1;
                }
                if (radioButton2.Checked == true)
                {
                    DataTable dt = dbfunction.getTable("select distinct sup_city as City from sup_master where sup_status='A'");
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
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_bank_balance '" + TDate.Value.ToString("yyyyMMdd") + "'");
                dataGridView2.DataSource = dt;
                //dataGridView2.Columns[1].Width = 100;
                dataGridView2.Columns[0].Visible = false;
                //cmb_name.DataSource = dt;
                //cmb_name.DisplayMember = "Party";
                //cmb_name.ValueMember = "ID";
                //cmb_name.SelectedIndex = -1;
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
            fetch_customer();
            //fetch_record();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            try
            {
                int branchid = 1;
                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                ReportData = dbfunction.getTable("pr_fetch_partywise_ledger '" + FDate.Value.ToString("yyyyMMdd") + "','" + TDate.Value.ToString("yyyyMMdd") + "','" + cusid.ToString() + "','" + radio.ToString() + "'");
                //oRpt = new Payment_Updated.Ledger_Report.Partywise_Bal_rpt();
                oRpt.DataDefinition.FormulaFields["Date"].Text = "'Period Between :(" + FDate.Value.ToString("dd/MM/yyyy") + " - " + TDate.Value.ToString("dd/MM/yyyy") + ")'";
                DataTable dt = dbfunction.getTable("select * from Branch_Master");
                oRpt.DataDefinition.FormulaFields["Branchname"].Text = "'" + dt.Rows[0]["Branch_name"].ToString() + "'";
                string cus = label3.Text + " " + cmb_name.Text;
                oRpt.DataDefinition.FormulaFields["PartyName"].Text = "'" + cus.ToString() + "'";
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
                    CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(System.Configuration.ConfigurationSettings.AppSettings["FileSavePath_Print"].ToString(), "PartyLedger.pdf");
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

        private void cmb_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_record();
        }

        string radio = "";
        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
            {
                radio = "C";
                label3.Text = "CUSTOMER :";
            }
            if (radioButton2.Checked == true)
            {
                radio = "S";
                label3.Text = "SUPPLIER :";
            }
            fetch_combo();
            fetch_customer();
        }

        private void dataGridView2_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void dataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                cusid = int.Parse(dataGridView2.Rows[e.RowIndex].Cells["ID"].Value.ToString());
                fetch_record();
            }
            catch { }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            //dbfunction.ExportExcel(dataGridView1)
        }
    }
}

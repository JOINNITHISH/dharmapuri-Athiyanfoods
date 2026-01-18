using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace Genuine_WS.Other_Transaction
{
    public partial class LP : Form
    {
        public LP()
        {
            InitializeComponent();
        }
        int oc_id = 0;

        void fetch_other_collections()
        {
           
        }
       
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                DataTable dt = dbfunction.getTable("select * from Branch_master");
                //ReportData = dbfunction.getTable("[pr_fetch_BillPrint_qt] '" + billno.Text + "'");//,'" + a.ToString() + "'");
                oRpt = new Other_Transaction.LetterPad();
                string txt = textBox1.Text;
                oRpt.DataDefinition.FormulaFields["For"].Text = "'" + txt.ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Name"].Text = "'" + dt.Rows[0]["branch_name"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Tin"].Text = "'" + dt.Rows[0]["branch_GSTNo"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Addr"].Text = "'" + dt.Rows[0]["branch_address1"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["city"].Text = "'" + dt.Rows[0]["branch_address2"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Phone"].Text = "'" + dt.Rows[0]["branch_phone1"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["mobile"].Text = "'" + dt.Rows[0]["cmp_phone2"].ToString() + "'";

                try
                {
                    ExportOptions exportOpts = new ExportOptions();
                    DiskFileDestinationOptions diskOpts = new DiskFileDestinationOptions();

                    //oRpt.Database.Tables[0].SetDataSource(ReportData);
                    ExportOptions CrExportOptions = default(ExportOptions);
                    DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
                    PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
                    CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(System.Configuration.ConfigurationSettings.AppSettings["FileSavePath_Print"].ToString(), "LetterPad.pdf");
                    CrExportOptions = oRpt.ExportOptions;
                    var _with1 = CrExportOptions;
                    _with1.ExportDestinationType = ExportDestinationType.DiskFile;
                    _with1.ExportFormatType = ExportFormatType.PortableDocFormat;
                    _with1.DestinationOptions = CrDiskFileDestinationOptions;
                    _with1.FormatOptions = CrFormatTypeOptions;
                    oRpt.Export();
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
        
        private void label3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Other_Collections_Load(object sender, EventArgs e)
        {
           
        }
        string exptype = "";
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void Other_Collections_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

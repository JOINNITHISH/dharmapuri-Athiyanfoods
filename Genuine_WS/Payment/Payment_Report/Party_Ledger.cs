using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;

namespace Genuine_WS.Payment.Payment_Report
{
    public partial class Party_Ledger : Form
    {
        public Party_Ledger()
        {
            InitializeComponent();
        }

        private void UniqueRep_Load(object sender, EventArgs e)
        {
            dbfunction.DGVStyle(Reports_Grid, "", "");
            try
            {
                branch_rpt.DataSource = dbfunction.dt_branch;
                branch_rpt.DisplayMember = "Branch_Code";
                branch_rpt.ValueMember = "Branch_id";
                branch_rpt.SelectedIndex = 0;
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.dt_Ref.Select("Group='Party Type'").CopyToDataTable();//.getTable("select * from state_master");
                cmb_type.DataSource = dt;
                cmb_type.DisplayMember = "Name";
                cmb_type.ValueMember = "Code";
                cmb_type.SelectedIndex = -1;
            }
            catch { }
            load = true;
            fetch_report();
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
        public bool load;

        private void button5_Click(object sender, EventArgs e)
        {
            fetch_report();
        }

        public void fetch_report()
        {
            try
            {
                if (load)
                {
                    try
                    {
                        int branchid = 0;
                        try
                        {
                            branchid = int.Parse(branch_rpt.SelectedValue.ToString());
                        }
                        catch { }
                        DataTable dt = dbfunction.getTable("pr_fetch_party_wise_ledger '" + Fromdate.Value.ToString("yyyyMMdd") + "','" + Todate.Value.ToString("yyyyMMdd")
                            + "','" + cmb_name.SelectedValue.ToString() + "','','" + branchid.ToString() + "'");
                        Reports_Grid.DataSource = dt;
                        Reports_Grid.Columns["od"].Visible = false;
                        Reports_Grid.Columns["cus"].Visible = false;

                        //Reports_Grid.RowHeadersVisible = false;
                        //Reports_Grid.Columns["Customer Name"].Width = 200;
                        //Reports_Grid.Columns["User"].Width = 150;
                    }
                    catch { }
                    calc_report();
                }
            }
            catch { }
        }

        public void calc_report()
        {
            try
            {
                decimal tot_in = 0m;
                decimal tot_out = 0m;
                decimal tot_bal = 0m;
                decimal tot_adv = 0m;

                for (int i = 0; i < Reports_Grid.Rows.Count; i++)
                {
                    tot_in += decimal.Parse(Reports_Grid.Rows[i].Cells["Credit"].Value.ToString());
                    tot_out += decimal.Parse(Reports_Grid.Rows[i].Cells["Debit"].Value.ToString());
                    //tot_bal += decimal.Parse(Reports_Grid.Rows[i].Cells["Balance"].Value.ToString());
                    //tot_adv += decimal.Parse(Reports_Grid.Rows[i].Cells["Advance"].Value.ToString());
                }
                tot_AmountIN.Text = tot_in.ToString("0.00");
                txt_AmountOUT.Text = tot_out.ToString("0.00");
                if (tot_in - tot_out > 0)
                {
                    txt_Balance.Text = (tot_in - tot_out).ToString("0.00");
                    txt_Advance.Text = "0.00";
                }
                else
                {
                    txt_Advance.Text = (tot_out - tot_in).ToString("0.00");
                    txt_Balance.Text = "0.00";
                }
            }
            catch { }
        }

        private void branch_rpt_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_report();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            dbfunction.ExportExcel(Reports_Grid, "General Ledger");
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            fetch_report();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    string query = "";
            //    if (txt_Search.Text != "")
            //    {
            //        query = "[Customer Name} like '" + txt_Search.Text + "%'";
            //    }
            //    (Reports_Grid.DataSource as DataTable).DefaultView.RowFilter = query.ToString();
            //    calc_report();
            //}
            //catch { }
        }

        private void cmb_type_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                cmb_name.DataSource = dbfunction.dt_fetchparty.Select("Cus_PStatus='" + cmb_type.SelectedValue.ToString() + "'").CopyToDataTable();
                cmb_name.DisplayMember = "Cus_Name";
                cmb_name.ValueMember = "Cus_id";
                cmb_name.SelectedIndex = 0;
            }
            catch { }
            //fetch_report();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            try
            {
                int branchid = 1;
                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                ReportData = dbfunction.getTable("pr_fetch_party_wise_ledger '" + Fromdate.Value.ToString("yyyyMMdd") + "','" + Todate.Value.ToString("yyyyMMdd") + "','" + cmb_name.SelectedValue.ToString() + "','" + cmb_type.SelectedValue.ToString() + "','" + branch_rpt.SelectedValue.ToString() + "'");
                oRpt = new Genuine_WS.Payment.Ledger_Report.Partywise_Ledger_rpt();
                oRpt.DataDefinition.FormulaFields["Date"].Text = "'Period Between :(" + Fromdate.Value.ToString("dd/MM/yyyy") + " - " + Todate.Value.ToString("dd/MM/yyyy") + ")'";
                branchid = int.Parse(branch_rpt.SelectedValue.ToString());
                if (branchid == 0)
                {
                    branchid = 1;
                }
                DataTable dt = dbfunction.getTable("select * from Branch_master where Branch_id='" + branchid.ToString() + "'");
                oRpt.DataDefinition.FormulaFields["Branch_Name"].Text = "'" + dt.Rows[0]["branch_Name"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_Phone"].Text = "'" + dt.Rows[0]["Branch_Phone1"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + dt.Rows[0]["Branch_Address1"].ToString() + "'";
                oRpt.DataDefinition.FormulaFields["Branch_Addr2"].Text = "'" + dt.Rows[0]["Branch_Address2"].ToString() + "'";

                string cus = cmb_name.Text;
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

        private void cmb_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_report();
        }


    }
}

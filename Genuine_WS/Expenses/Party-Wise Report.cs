//using Maintanence_Printing_Tool;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
//using System.Linq;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;

namespace Genuine_WS.Expenses
{
    public partial class Party_Wise_Report : Form
    {
        public Party_Wise_Report()
        {
            InitializeComponent();
        }
        int oc_id = 0;

        void fetch_other_collections()
        {
            try
            {
                try
                {
                    //DataTable dt = dbfunction.getTable("pr_fetch_expense_particulars '" + dateTimePicker1.Value.ToString("yyyyMMdd") + "','" + dateTimePicker3.Value.ToString("yyyyMMdd") + "','" + exptype.ToString() + "'");
                    DataTable dt = dbfunction.getTable("select oc_receiver as Particulars,sum(oc_amount) as Amount from other_collections where convert(varchar,oc_date,112) between '" +
                        dateTimePicker1.Value.ToString("yyyyMMdd") + "' and '" + dateTimePicker3.Value.ToString("yyyyMMdd") + "' and oc_type='" + exptype.ToString() + "' group by oc_receiver");
                    dataGridView1.DataSource = dt;
                    calc_grid1();
                }
                catch { }
            }
            catch { }
        }

        public void calc_grid1()
        {
            try
            {
                decimal tot = 0m;
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    tot = tot + decimal.Parse(dataGridView1.Rows[i].Cells["Amount"].Value.ToString());
                }
                textBox2.Text = tot.ToString("0.0");
            }
            catch { }
        }

        void fetch_expgroup()
        {
            //try
            //{
            //    DataTable dt = dbfunction.getTable("select distinct oc_group from Other_Collections");
            //    comboBox1.DataSource = dt;
            //    comboBox1.DisplayMember = "oc_group";
            //    comboBox1.ValueMember = "oc_group";
            //    comboBox1.SelectedIndex = -1;
            //}
            //catch { }
        }
                private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                //try
                //{
                //    DataTable dt = dbfunction.getTable("pr_insert_other_collection '" + oc_id + "','" + txt_particulars.Text + "','" + textBox1.Text + "','" + dateTimePicker2.Value.ToString("yyyyMMdd") + "','" + comboBox1.Text + "','" + exptype.ToString() + "','" + cmb_bank.SelectedValue.ToString() + "'");
                //}
                //catch 
                
                
                //{
                //    DataTable dt = dbfunction.getTable("pr_insert_other_collection '" + oc_id + "','" + txt_particulars.Text + "','" + textBox1.Text + "','" + dateTimePicker2.Value.ToString("yyyyMMdd") + "','" + comboBox1.Text + "','" + exptype.ToString() + "','0'");
                //}
                //MessageBox.Show("Saved Sucessfully");
                //oc_id = 0;
                //txt_particulars.Text = "";
                //textBox1.Text = "";
                //comboBox1.Focus();
                //fetch_expgroup();
                //fetch_other_collections();
            }
            catch { }
        }
        
        private void label3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void getbackcolor()
        {
            try
            {
                this.BackColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["BG_Color"].ToString());
            }
            catch { }
        }
        private void Other_Collections_Load(object sender, EventArgs e)
        {
            getbackcolor();
            dbfunction.DGVStyle(dataGridView1, "", "");
            dbfunction.DGVStyle(dataGridView2, "", "");
            fetch_expgroup();
            fetch_particulars();
            radioButton2.Checked = true;
            fetch_other_collections();
            fetch_bank();
        }

        public void fetch_particulars()
        {
            try
            {
                txt_particulars.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txt_particulars.AutoCompleteSource = AutoCompleteSource.CustomSource;
                AutoCompleteStringCollection col = new AutoCompleteStringCollection();

                DataTable dtType = dbfunction.getTable("select distinct oc_name as particular from Other_Collections");
                for (int i = 0; i < dtType.Rows.Count; i++)
                {

                    col.Add(dtType.Rows[i]["particular"].ToString());
                }

                txt_particulars.AutoCompleteCustomSource = col;
            }
            catch { }
        }
        public void fetch_bank()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("select bank_id,bank_name from bank_master where bank_status='A'");
                //cmb_bank.DataSource = dt;
                //cmb_bank.DisplayMember = "bank_name";
                //cmb_bank.ValueMember = "bank_id";
                //cmb_bank.SelectedIndex = -1;
            }
            catch { }
        }
        public string exptype = "OUT";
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
            //if (e.ColumnIndex == 0)
            //{
            //    try
            //    {
            //        dbfunction.getTable("delete from Other_Collections where oc_iid='" + dataGridView1.Rows[e.RowIndex].Cells["S.No"].Value.ToString() + "'");
            //        fetch_other_collections();
            //    }
            //    catch { }
            //}

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            fetch_other_collections();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_expense_particulars_wise '" + dateTimePicker1.Value.ToString("yyyyMMdd") + "','" + dateTimePicker3.Value.ToString("yyyyMMdd") + "','" + exptype.ToString() + "','" + dataGridView1.Rows[e.RowIndex].Cells["Particulars"].Value.ToString() + "'");
                DataTable dt = dbfunction.getTable("select oc_group as GroupName,oc_name as Expense,convert(varchar,oc_date,104) as Date,sum(oc_amount) as Amount from other_collections where convert(varchar,oc_date,112) between '" +
                    dateTimePicker1.Value.ToString("yyyyMMdd") + "' and '" + dateTimePicker3.Value.ToString("yyyyMMdd") + "' and oc_type='" + exptype.ToString() + "' and oc_receiver='" +
                    dataGridView1.Rows[e.RowIndex].Cells["Particulars"].Value.ToString() + "' group by oc_group,oc_name,convert(varchar,oc_date,104)");
                    dataGridView2.DataSource = dt;
                    calc_grid2();
            }
            catch { }
        }

        public void calc_grid2()
        {
            try
            {
                decimal tot = 0m;
                for (int i = 0; i < dataGridView2.Rows.Count; i++)
                {
                    tot = tot + decimal.Parse(dataGridView2.Rows[i].Cells["Amount"].Value.ToString());
                }
                textBox3.Text = tot.ToString("0.0");
            }
            catch { }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                ReportData = dbfunction.getTable("pr_fetch_expense_particulars_wise '" + dateTimePicker1.Value.ToString("yyyyMMdd") + "','" + dateTimePicker3.Value.ToString("yyyyMMdd") + "','" + exptype.ToString() + "','" + dataGridView1.SelectedRows[0].Cells["Particulars"].Value.ToString() + "'");
                oRpt = new Genuine_WS.Expenses.Group_Wise_rpt();
                oRpt.DataDefinition.FormulaFields["fdate"].Text = "'Period Between :(" + dateTimePicker1.Value.ToString("dd/MM/yyyy") + " - " + dateTimePicker2.Value.ToString("dd/MM/yyyy") + ")'";
                oRpt.DataDefinition.FormulaFields["Emp"].Text = "'Employee : " + dataGridView1.SelectedRows[0].Cells["Particulars"].Value.ToString() + "'";
                //DataTable dt = dbfunction.getTable("select * from Branch_master where Branch_id='" + comboBox1.SelectedValue.ToString() + "'");
                //oRpt.DataDefinition.FormulaFields["Branch_name"].Text = "'" + dt.Rows[0]["branch_name"].ToString() + "'";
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
                    CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(System.Configuration.ConfigurationSettings.AppSettings["FileSavePath_Print"].ToString(), "PurBillNo.pdf");
                    CrExportOptions = oRpt.ExportOptions;
                    var _with1 = CrExportOptions;
                    _with1.ExportDestinationType = ExportDestinationType.DiskFile;
                    _with1.ExportFormatType = ExportFormatType.PortableDocFormat;
                    _with1.DestinationOptions = CrDiskFileDestinationOptions;
                    _with1.FormatOptions = CrFormatTypeOptions;
                    oRpt.Export();
                    DialogResult result = MessageBox.Show("PDF Create and Save, If You Want Open Press YES", "Alcove", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(CrDiskFileDestinationOptions.DiskFileName);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error : "+ex.Message);
                }
            }
            catch { }

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txt_particulars_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string query = "";
                if (txt_particulars.Text != "")
                {
                    query = "Particulars like '" + txt_particulars.Text + "%'";
                }
                (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = query;
                calc_grid1();
            }
            catch { }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string query = "";
                if (textBox1.Text != "")
                {
                    query = "GroupName like '" + textBox1.Text + "%'";
                }
                (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = query;
                calc_grid2();
            }
            catch { }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

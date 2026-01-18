using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.Expenses
{
    public partial class Margin_Rep : Form
    {
        public Margin_Rep()
        {
            InitializeComponent();
        }

        private void Stock_Report_Load(object sender, EventArgs e)
        {
            dbfunction.DGVStyle(dataGridView1, "", "");
            getbackcolor();
            fetch_branch();
            radioButton1.Checked = true;
            check = true;
            fetch_report();
        }

        public bool check;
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

            try
            {
                cmb_BillType.DataSource = dbfunction.dt_billmode.Select("GroupName='Bill Type' or GroupName=''").CopyToDataTable();
                cmb_BillType.DisplayMember = "Name";
                cmb_BillType.ValueMember = "Code";
                cmb_BillType.SelectedIndex = 0;
            }
            catch { }
            try
            {
                cmb_godown.DataSource = dbfunction.rep_godown.Select("Status='A'").CopyToDataTable();
                cmb_godown.DisplayMember = "Name";
                cmb_godown.ValueMember = "ID";
                cmb_godown.SelectedIndex = 0;
            }
            catch { }
        }

        private void getbackcolor()
        {
            try
            {
                this.BackColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["BG_Color"].ToString());
            }
            catch { }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            fetch_report();
            
        }
        string statsu="";
        public void fetch_status()
        {
            if (radioButton1.Checked == true)
            {
                statsu = "P";
            }
            if (radioButton2.Checked == true)
            {
                statsu = "B";
            }
            if (radioButton3.Checked == true)
            {
                statsu = "D";
            }
        }
        void fetch_report()
        {
            if (check)
            {
                dataGridView1.DataSource = "";
                dataGridView1.Refresh();
                fetch_status();
                decimal tot = 0m;
                decimal totpur = 0m;
                try
                {
                    DataTable dt = dbfunction.getTable("pr_fetch_Margin_report '" + inc_date.Value.ToString("yyyyMMdd") + "','" + dateTimePicker2.Value.ToString("yyyyMMdd")
                        + "','" + statsu.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "','" + cmb_BillType.SelectedValue.ToString() + "','" + 
                        cmb_godown.SelectedValue.ToString() + "'");
                    dataGridView1.DataSource = dt;
                    //dataGridView1.Columns[3].Visible = false;
                    //dataGridView1.Columns[0].Visible = false;
                    //dataGridView1.Columns[7].Visible = false;
                    //dataGridView1.Columns[10].Visible = false; 
                    //dataGridView1.Columns[0].Width = 80;
                    //if (change == 1)
                    //{
                    //  dataGridView1.Columns[1].Visible = true;
                    //}
                    //textBox1.Text = tot.ToString();
                    calc();
                    label6.Text = "";
                }
                catch { }
            }
        }

        public void calc()
        {
            try
            {
                decimal totpur = 0m;
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    //tot = tot + decimal.Parse(dt.Rows[i]["ActualAmount"].ToString());
                    totpur = totpur + decimal.Parse(dataGridView1.Rows[i].Cells["Profit"].Value.ToString());
                }
                txtgrandtotal.Text = (totpur).ToString();
            }
            catch { }
        }

        private void button2_Click(object sender, EventArgs e)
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

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            { 
            //DataTable dt=dbfunction.getTable("")
            }
            catch { }
        }

        private void cusphone_TextChanged(object sender, EventArgs e)
        {
            try
            {
                decimal tot = 0m;
                decimal totpur = 0m;
                if (cusphone.Text == "")
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                else
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "Supplier like '"+cusphone.Text+"%'";
                }
                for (int i = 0; i < dataGridView1.Rows.Count-1; i++)
                {
                    tot = tot + decimal.Parse(dataGridView1.Rows[i].Cells["PurValue"].Value.ToString());
                    totpur = totpur + decimal.Parse(dataGridView1.Rows[i].Cells["SalesValue"].Value.ToString());
                }
                txtgrandtotal.Text = (totpur).ToString();
                textBox1.Text = tot.ToString();
              
            }
            catch { }
        }

        private void label5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txt_Search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string query = "";
                if (txt_Search.Text != "")
                {
                    query = "Product like '" + txt_Search.Text + "%'";
                }
                (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = query;
                calc();
            }
            catch { }
        }
    }
}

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
    public partial class ExpMaster : Form
    {
        public ExpMaster()
        {
            InitializeComponent();
        }

        private void Stock_Report_Load(object sender, EventArgs e)
        {
            fetch_rec();
            fetch_emp();
        }
        public void fetch_emp()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select distinct OP_name as CashName from Opening_Balance ");
                cb_employee.DataSource = dt;
                cb_employee.DisplayMember = "CashName";
                cb_employee.ValueMember = "CashName";
                cb_employee.SelectedIndex = -1;
            }
            catch { }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            fetch_report();
        }
        void fetch_report()
        {
            decimal tot = 0m;
            decimal totpur = 0m;
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_supplier_summary '" + inc_date.Value.ToString("yyyyMMdd") + "','" + dateTimePicker2.Value.ToString("yyyyMMdd") + "'");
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
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    tot = tot + decimal.Parse(dt.Rows[i]["PurValue"].ToString());
                    totpur = totpur + decimal.Parse(dt.Rows[i]["SalesValue"].ToString());
                }
                txtgrandtotal.Text = (totpur).ToString();
                textBox1.Text = tot.ToString();
                label6.Text = "";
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

        int empid = 0;
        private void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtamount.Text == "")
                {
                    txtamount.Text = "0";
                }
                if (txtamount.Text != "0")
                {
                    DataTable dt = dbfunction.getTable("pr_insert_ExpMaster '" + empid.ToString() + "','" + txtamount.Text + "'");
                    cb_employee.Text = "";
                    txtamount.Text = "";
                    txtamount.Focus();
                    empid = 0;
                    fetch_rec();
                    MessageBox.Show("Amount Saved Successfully");
                }
            }
            catch { }
        }
        public void fetch_rec()
        {
            try
            {
                decimal tot = 0m;
                DataTable dt = dbfunction.getTable("select EM_id as ID,EM_Name as ExpenseName from Expenses_Master");
                dataGridView1.DataSource = dt;
                //dataGridView1.Columns[1].Visible = false;
                dataGridView1.Columns[0].Width = 150;
                dataGridView1.Columns[1].Width = 150;
                //for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                //{
                //    tot = tot + decimal.Parse(dataGridView1.Rows[i].Cells["Amount"].Value.ToString());
                //    //totpur = totpur + decimal.Parse(dataGridView1.Rows[i].Cells["SalesValue"].Value.ToString());
                //}
                //txtgrandtotal.Text = (tot).ToString();
                
            }
            catch { }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    empid = int.Parse(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString());
                    txtamount.Text = dataGridView1.Rows[e.RowIndex].Cells["ExpenseName"].Value.ToString();
                }
                if (e.ColumnIndex == 1)
                {
                    DialogResult rs = MessageBox.Show("Do you want to Delete", " Press Yes", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (rs == DialogResult.Yes)
                    {
                        DataTable dt = dbfunction.getTable("delete from Expenses_Master where EM_id='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        fetch_rec();
                    }
                }
            }
            catch { }
        }

        private void label3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

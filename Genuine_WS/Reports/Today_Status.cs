using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.Report
{
    public partial class Today_status : Form
    {
        public Today_status()
        {
            InitializeComponent();
        }

        private void Stock_Report_Load(object sender, EventArgs e)
        {
             fetch_Branch();
             load();
        }

        public void fetch_Branch()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_branch '" + dbfunction.user_rights + "','" + dbfunction.Branch + "'");
                cmb_Branch.DataSource = dbfunction.dt_branch;
                cmb_Branch.DisplayMember = "Branch_Code";
                cmb_Branch.ValueMember = "Branch_id";
                cmb_Branch.SelectedIndex = 0;
            }
            catch { }
        }
   
        public void load()
        {
            fetch_grid1();
            fetch_grid2();
            fetch_grid3();
            fetch_grid4();
            opening(); 
            fetch_denomination();
            del();
            fetch_exp();
        }

        public void fetch_grid4()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_Denomination_Differ '" + inc_date.Value.ToString("yyyyMMdd") + "'");
                dataGridView4.DataSource = dt;
            }
            catch { }
        }
        public void fetch_exp()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_expense '" + inc_date.Value.ToString("yyyyMMdd") + "'");
                label36.Text = dt.Rows[0][0].ToString();
                label38.Text = dt.Rows[0][1].ToString();
            }
            catch{}
        }
        public void del()
        {
            try
            {
                decimal tot = 0m;
                DataTable dt = dbfunction.getTable("pr_fetch_deleted '" + inc_date.Value.ToString("yyyyMMdd") + "'");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    tot = tot + decimal.Parse(dt.Rows[i]["Amount"].ToString());
                }
                label34.Text = (tot).ToString();
               
            }
            catch { }
        }
        public void opening()
        {
            try
            {
                decimal tot = 0m;
                DataTable dt = dbfunction.getTable("select OP_id as ID,OP_name as CashName,OP_amt as Amount from Opening_Balance where convert(varchar,op_date,112)='" + inc_date.Value.ToString("yyyyMMdd") + "'");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    tot = tot + decimal.Parse(dt.Rows[i]["Amount"].ToString());
                    //totpur = totpur + decimal.Parse(dataGridView1.Rows[i].Cells["SalesValue"].Value.ToString());
                }
                label26.Text = (tot).ToString();
                decimal ret = 0m;
                DataTable dret = dbfunction.getTable("pr_fetch_today_status '" + inc_date.Value.ToString("yyyyMMdd") + "','R'");
                for (int i = 0; i < dret.Rows.Count; i++)
                {
                    ret = ret + decimal.Parse(dret.Rows[i]["Amount"].ToString());
                    //totpur = totpur + decimal.Parse(dataGridView1.Rows[i].Cells["SalesValue"].Value.ToString());
                }
                label28.Text = (ret).ToString();

            }
            catch { }
        }
        public void fetch_denomination()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from denomination where convert(varchar,DM_date,112)='" + inc_date.Value.ToString("yyyyMMdd") + "'");
                txt1.Text = dt.Rows[0]["DM_1"].ToString();
                txt2.Text = dt.Rows[0]["DM_2"].ToString();
                txt5.Text = dt.Rows[0]["DM_5"].ToString();
                txt10.Text = dt.Rows[0]["DM_10"].ToString();
                txt20.Text = dt.Rows[0]["DM_20"].ToString();
                txt50.Text = dt.Rows[0]["DM_50"].ToString();
                txt100.Text = dt.Rows[0]["DM_100"].ToString();
                txt200.Text = dt.Rows[0]["DM_200"].ToString();
                txt500.Text = dt.Rows[0]["DM_500"].ToString();
                txt1000.Text = dt.Rows[0]["DM_2000"].ToString();
                //txt1.Text = dt.Rows[0]["DM_1"].ToString();
                DataTable dtot = dbfunction.getTable("pr_fetch_denomination '" + dbfunction.userid + "'");
                textBox2.Text = dtot.Rows[0][0].ToString();
                label32.Text = (decimal.Parse(textBox2.Text) - decimal.Parse(label30.Text)).ToString();
            }
            catch { }
        }

        public void fetch_grid1()
        {
            try
            {
                decimal tot = 0m;
                DataTable dt = dbfunction.getTable("pr_fetch_sales '" + inc_date.Value.ToString("yyyyMMdd") + "'");
                dataGridView1.DataSource=dt;
                
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    tot = tot + decimal.Parse(dt.Rows[i]["Total"].ToString());
                }
                label16.Text = tot.ToString("0.00");
            }
            catch { }
        }
        public void fetch_grid2()
        {
            try
            {
                string query = "";
                string condt = "";
                if (cmb_Branch.Text != "ALL")
                {
                    condt = " and sal_branch='" + cmb_Branch.SelectedValue.ToString() + "'";
                }
                condt += " group by sal_billno,sal_netamt,sal_uniqID order by sal_uniqid,sal_billno asc";
                query = "select sal_billno as BillNo,Sal_Netamt as Total from Sales where convert(varchar,sal_date,112)='" + inc_date.Value.ToString("yyyyMMdd") + "'" + condt;
                decimal tot = 0m;
                DataTable dt = dbfunction.getTable(query);
                dataGridView2.DataSource = dt;
            }
            catch { }
        }
        public void fetch_grid3()
        {
            try
            {
                decimal tot = 0m;
                DataTable dt = dbfunction.getTable("pr_fetch_today_status '" + inc_date.Value.ToString("yyyyMMdd") + "','"+dbfunction.userid+"'");
                dataGridView3.DataSource = dt;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    tot = tot + decimal.Parse(dt.Rows[i]["Amount"].ToString());
                }
                label30.Text = tot.ToString("0.00");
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
                DataTable dt = dbfunction.getTable("pr_fetch_supplier_summary '" + inc_date.Value.ToString("yyyyMMdd") + "','" + inc_date.Value.ToString("yyyyMMdd") + "'");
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
                //label6.Text = "";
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
                //decimal tot = 0m;
                //decimal totpur = 0m;
                //if (cusphone.Text == "")
                //{
                //    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "";
                //}
                //else
                //{
                //    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "Supplier like '"+cusphone.Text+"%'";
                //}
                //for (int i = 0; i < dataGridView1.Rows.Count-1; i++)
                //{
                //    tot = tot + decimal.Parse(dataGridView1.Rows[i].Cells["PurValue"].Value.ToString());
                //    totpur = totpur + decimal.Parse(dataGridView1.Rows[i].Cells["SalesValue"].Value.ToString());
                //}
                //txtgrandtotal.Text = (totpur).ToString();
                //textBox1.Text = tot.ToString();
              
            }
            catch { }
        }

        private void label5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void inc_date_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                decimal total = 0m;
                //if (txt1000.Text.Trim() != "")
                //{
                //    total += decimal.Parse(txt1000.Text.Trim()) * 1000;
                //}

                //if (txt500.Text.Trim() != "")
                //{
                //    total += decimal.Parse(txt500.Text.Trim()) * 500;
                //}

                //if (txt100.Text.Trim() != "")
                //{
                //    total += decimal.Parse(txt100.Text.Trim()) * 100;
                //}

                //if (txt50.Text.Trim() != "")
                //{
                //    total += decimal.Parse(txt50.Text.Trim()) * 50;
                //}

                //if (txt20.Text.Trim() != "")
                //{
                //    total += decimal.Parse(txt20.Text.Trim()) * 20;
                //}

                //if (txt10.Text.Trim() != "")
                //{
                //    total += decimal.Parse(txt10.Text.Trim()) * 10;
                //}

                //if (txt5.Text.Trim() != "")
                //{
                //    total += decimal.Parse(txt5.Text.Trim()) * 5;
                //}

                //if (txt2.Text.Trim() != "")
                //{
                //    total += decimal.Parse(txt2.Text.Trim()) * 2;
                //}

                //if (txt1.Text.Trim() != "")
                //{
                //    total += decimal.Parse(txt1.Text.Trim());
                //}
                DataTable dt = dbfunction.getTable("pr_insert_denomination '" + dateTimePicker1.Value.ToString("yyyyMMdd") + "','" + txt1000.Text + "','" + txt500.Text + "','" + txt200.Text + "','" + txt100.Text + "','" + txt50.Text + "','" + txt20.Text + "','" + txt10.Text + "','" + txt5.Text + "','" + txt2.Text + "','" + txt1.Text + "','" + dbfunction.Item_Code + "','" + dbfunction.userid + "'");
                fetch_denomination();
                //label27.Text = total.ToString("0");
                //label16.Text = (total - decimal.Parse(label14.Text)).ToString("0.00");
            }
            catch { }
        }
        

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //try
            //{
            //    if (e.ColumnIndex == 0)
            //    {
            //        DataTable dt = dbfunction.getTable("update service_sales set ss_billstatus='P' where ss_invoice='" + dataGridView1.Rows[e.RowIndex].Cells["BillNo"].Value.ToString() + "'");
            //        fetch_grid1();
            //    }
            //}
            //catch { }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            load();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            int Yaxix = 0;
            int Yadd = 24;
            int x = 0;

            using (Graphics g = e.Graphics)
            {
                using (Font fnt = new Font("Arial", 9))
                {
                    var format1 = new StringFormat() { Alignment = StringAlignment.Center };
           
                    Font fnthdr_s = new Font("Eras Bold ITC", 9, FontStyle.Bold);
                    Font fnthdr_segoe = new Font("segoe ui", 9, FontStyle.Bold);
                    Font fnthdr = new Font("Elephant", 16, FontStyle.Bold);
                    Font fnthdr_hD = new Font("segoe ui", 10, FontStyle.Bold);
                    Font fnthdr_cash = new Font("Arial", 9, FontStyle.Bold);
                    Font Smallfnt = new Font("Arial", 9, FontStyle.Bold);
                    Font fnt1 = new Font("Arial", 8, FontStyle.Regular);
                    Font fnthdr_y = new Font("Eras Bold ITC", 13, FontStyle.Bold);
                    //Font fnthdr_s = new Font("Eras Bold ITC", 9, FontStyle.Bold);
                    Pen pen = new Pen(Brushes.Black);

                    Rectangle rect = new Rectangle(4, 2, 380, 220);

                    StringFormat format = new StringFormat(StringFormatFlags.DirectionRightToLeft);
                    //StringFormat format = new StringFormat(StringFormatFlags.MeasureTrailingSpaces);
                    DataTable dcmp = dbfunction.getTable("select * from cmp_mst");
                    Font fnthdr_bebas = new Font("Bebas Neue", 11, FontStyle.Bold);

                    string caption = "";
                    caption = dcmp.Rows[0]["cmp_tin"].ToString();
                    g.DrawString(caption, fnthdr_bebas, System.Drawing.Brushes.Black, 140, Yaxix + Yadd, format1);


                    //caption = dcmp.Rows[0]["cmp_phone"].ToString();
                    //g.DrawString(caption, fnthdr_s, System.Drawing.Brushes.Black, 170, Yaxix + Yadd);
                    Yaxix += Yadd;

                    caption = dcmp.Rows[0]["cmp_name"].ToString();
                    g.DrawString(caption, fnthdr_y, System.Drawing.Brushes.Black, 140, Yaxix + Yadd, format1);
                    Yaxix += Yadd;

                    caption = dcmp.Rows[0]["cmp_address"].ToString();
                    g.DrawString(caption, fnthdr_s, System.Drawing.Brushes.Black, 140, Yaxix + Yadd + 5,format1);
                    Yaxix += Yadd - 5;
                    caption = dcmp.Rows[0]["cmp_addr2"].ToString();
                    g.DrawString(caption, fnthdr_s, System.Drawing.Brushes.Black, 140, Yaxix + Yadd + 5, format1);
                    Yaxix += Yadd;

                    //caption = dcmp.Rows[0]["cmp_city"].ToString();
                    //g.DrawString(caption, fnthdr_s, System.Drawing.Brushes.Black, 140, Yaxix + Yadd + 5, format1);
                    //Yaxix += Yadd;

                    caption = "Date : "+dateTimePicker1.Value.ToString("dd dddd MMMM yyyy");
                    g.DrawString(caption, fnthdr_segoe, System.Drawing.Brushes.Black, x + 83, Yaxix + Yadd);
                    Yaxix += Yadd;

                    DataTable dd = dbfunction.getTable("pr_fetch_expenses '" + inc_date.Value.ToString("yyyyMMdd") + "'");
                    if (dd.Rows.Count > 0)
                    {
                        g.DrawString("_____________________________________________________________________", fnt, System.Drawing.Brushes.Black, x + 0, Yaxix + 25);

                        Yaxix += Yadd - 5;
                        g.DrawString("  No  Particulars                             Amount", fnthdr_segoe, System.Drawing.Brushes.Black, x + 0, Yaxix + 25);
                        Yaxix += Yadd - 10;
                        g.DrawString("_____________________________________________________________________", fnt, System.Drawing.Brushes.Black, x + 0, Yaxix + 25);
                        Yaxix += Yadd;
                        decimal exp = 0m;
                        for (int i = 0; i < dd.Rows.Count; i++)
                        {
                            string ItemName = dd.Rows[i]["Particulars"].ToString();
                            string TotPrice = dd.Rows[i]["Amount"].ToString();

                            g.DrawString((i + 1) + "   " + ItemName, fnt, System.Drawing.Brushes.Black, x + 2, Yaxix + Yadd);
                            g.DrawString(TotPrice, fnt, System.Drawing.Brushes.Black, 250, Yaxix + Yadd, format);
                            Yaxix += Yadd-5;
                            exp += decimal.Parse(TotPrice);
                        }
                        g.DrawString("_____________", fnt, System.Drawing.Brushes.Black, 60, Yaxix + Yadd);
                        Yaxix += Yadd + 5;

                        g.DrawString("Total Exp :", fnthdr_hD, System.Drawing.Brushes.Black, 30, Yaxix + Yadd);
                        g.DrawString(exp.ToString("0.00"), fnthdr_hD, System.Drawing.Brushes.Black, 250, Yaxix + Yadd, format);
                        Yaxix += Yadd + 5;

                    }
                    DataTable opcash = dbfunction.getTable("select op_name as Part,op_amt as Amount from Opening_Balance where convert(varchar,op_date,112)='" + inc_date.Value.ToString("yyyyMMdd") + "'");
                    for (int k = 0; k < opcash.Rows.Count; k++)
                    {
                        g.DrawString(opcash.Rows[k]["Part"].ToString(), fnthdr_hD, System.Drawing.Brushes.Black, 30, Yaxix + Yadd);
                        g.DrawString((decimal.Parse(opcash.Rows[k]["Amount"].ToString())).ToString("0.00"), fnthdr_hD, System.Drawing.Brushes.Black, 250, Yaxix + Yadd, format);
                        Yaxix += Yadd + 5;
                    }

                    g.DrawString("Total Sales :", fnthdr_hD, System.Drawing.Brushes.Black, 30, Yaxix + Yadd);
                    g.DrawString((decimal.Parse(label16.Text)).ToString("0.00"), fnthdr_hD, System.Drawing.Brushes.Black, 250, Yaxix + Yadd, format);
                    Yaxix += Yadd + 5;

                    if (decimal.Parse(label28.Text) != 0)
                    {
                        g.DrawString("  Return (-) :", fnthdr_hD, System.Drawing.Brushes.Black, 30, Yaxix + Yadd);
                        g.DrawString((decimal.Parse(label28.Text)).ToString("0.00"), fnthdr_hD, System.Drawing.Brushes.Black, 250, Yaxix + Yadd, format);
                        Yaxix += Yadd + 5;
                    }
                    //g.DrawString("Discount (-) :", fnthdr_hD, System.Drawing.Brushes.Black, 65, Yaxix + Yadd);
                    //g.DrawString((decimal.Parse(label31.Text)).ToString("0.00"), fnthdr_hD, System.Drawing.Brushes.Black, 250, Yaxix + Yadd, format);
                    //Yaxix += Yadd + 5;

                    g.DrawString("_____________", fnt, System.Drawing.Brushes.Black, 180, Yaxix + Yadd);
                    Yaxix += Yadd;

                    g.DrawString(label30.Text, fnthdr_hD, System.Drawing.Brushes.Black, 250, Yaxix + Yadd, format);
                    Yaxix += Yadd;

                    // g.DrawString("Grand Total :", fnthdr_hD, System.Drawing.Brushes.Black, 90, Yaxix + Yadd);
                    //// g.DrawString((decimal.Parse(GrandTot) - retamt).ToString("0.00"), fnthdr_hD, System.Drawing.Brushes.Black, 250, Yaxix + Yadd, format);
                    // Yaxix += Yadd - 10;


                    g.DrawString("Given To " + cb_employee.Text + " :", fnthdr_hD, System.Drawing.Brushes.Black, 20, Yaxix + Yadd);
                    g.DrawString(decimal.Parse(textBox2.Text).ToString("0.00"), fnthdr_hD, System.Drawing.Brushes.Black, 250, Yaxix + Yadd, format);
                    Yaxix += Yadd;

                    if (decimal.Parse(txt1000.Text) > 0)
                    {
                        g.DrawString("2000 X " + txt1000.Text + " = ", fnthdr_segoe, System.Drawing.Brushes.Black, 110, Yaxix + Yadd);
                        g.DrawString((decimal.Parse(txt1000.Text) * 2000).ToString("0.00"), fnthdr_segoe, System.Drawing.Brushes.Black, 250, Yaxix + Yadd, format);
                        Yaxix += Yadd;
                    }

                    if (decimal.Parse(txt500.Text) > 0)
                    {
                        g.DrawString("500 X " + txt500.Text + " = ", fnthdr_segoe, System.Drawing.Brushes.Black, 110, Yaxix + Yadd);
                        g.DrawString((decimal.Parse(txt500.Text) * 500).ToString("0.00"), fnthdr_segoe, System.Drawing.Brushes.Black, 250, Yaxix + Yadd, format);
                        Yaxix += Yadd;
                    }
                    if (decimal.Parse(txt200.Text) > 0)
                    {
                        g.DrawString("200 X " + txt200.Text + " = ", fnthdr_segoe, System.Drawing.Brushes.Black, 110, Yaxix + Yadd);
                        g.DrawString((decimal.Parse(txt200.Text) * 200).ToString("0.00"), fnthdr_segoe, System.Drawing.Brushes.Black, 250, Yaxix + Yadd, format);
                        Yaxix += Yadd;
                    }
                    if (decimal.Parse(txt100.Text) > 0)
                    {
                        g.DrawString("100 X " + txt100.Text + " = ", fnthdr_segoe, System.Drawing.Brushes.Black, 110, Yaxix + Yadd);
                        g.DrawString((decimal.Parse(txt100.Text) * 100).ToString("0.00"), fnthdr_segoe, System.Drawing.Brushes.Black, 250, Yaxix + Yadd, format);
                        Yaxix += Yadd;
                    }
                    if (decimal.Parse(txt50.Text) > 0)
                    {
                        g.DrawString("50  X " + txt50.Text + " = ", fnthdr_segoe, System.Drawing.Brushes.Black, 110, Yaxix + Yadd);
                        g.DrawString((decimal.Parse(txt50.Text) * 50).ToString("0.00"), fnthdr_segoe, System.Drawing.Brushes.Black, 250, Yaxix + Yadd, format);
                        Yaxix += Yadd;
                    }
                    if (decimal.Parse(txt20.Text) > 0)
                    {
                        g.DrawString("20  X " + txt20.Text + " = ", fnthdr_segoe, System.Drawing.Brushes.Black, 110, Yaxix + Yadd);
                        g.DrawString((decimal.Parse(txt20.Text) * 20).ToString("0.00"), fnthdr_segoe, System.Drawing.Brushes.Black, 250, Yaxix + Yadd, format);
                        Yaxix += Yadd;
                    }
                    if (decimal.Parse(txt10.Text) > 0)
                    {
                        g.DrawString("10  X " + txt10.Text + " = ", fnthdr_segoe, System.Drawing.Brushes.Black, 110, Yaxix + Yadd);
                        g.DrawString((decimal.Parse(txt10.Text) * 10).ToString("0.00"), fnthdr_segoe, System.Drawing.Brushes.Black, 250, Yaxix + Yadd, format);
                        Yaxix += Yadd;
                    }
                    if (decimal.Parse(txt5.Text) > 0)
                    {
                        g.DrawString("5   X " + txt5.Text + " = ", fnthdr_segoe, System.Drawing.Brushes.Black, 110, Yaxix + Yadd);
                        g.DrawString((decimal.Parse(txt5.Text) * 5).ToString("0.00"), fnthdr_segoe, System.Drawing.Brushes.Black, 250, Yaxix + Yadd, format);
                        Yaxix += Yadd;
                    }
                    if (decimal.Parse(txt2.Text) > 0)
                    {
                        g.DrawString("2   X " + txt2.Text + " = ", fnthdr_segoe, System.Drawing.Brushes.Black, 110, Yaxix + Yadd);
                        g.DrawString((decimal.Parse(txt2.Text) * 2).ToString("0.00"), fnthdr_segoe, System.Drawing.Brushes.Black, 250, Yaxix + Yadd, format);
                        Yaxix += Yadd;
                    }
                    if (decimal.Parse(txt1.Text) > 0)
                    {
                        g.DrawString("1   X " + txt1.Text + " = ", fnthdr_segoe, System.Drawing.Brushes.Black, 110, Yaxix + Yadd);
                        g.DrawString((decimal.Parse(txt1.Text) * 1).ToString("0.00"), fnthdr_segoe, System.Drawing.Brushes.Black, 250, Yaxix + Yadd, format);
                        Yaxix += Yadd;
                    }
                    g.DrawString("_____________", fnthdr_hD, System.Drawing.Brushes.Black, 180, Yaxix + Yadd - 5);
                    Yaxix += Yadd;

                    g.DrawString("Table Cash :", fnthdr_hD, System.Drawing.Brushes.Black, 50, Yaxix + Yadd);
                    g.DrawString((decimal.Parse(label32.Text)).ToString("0.00"), fnthdr_hD, System.Drawing.Brushes.Black, 250, Yaxix + Yadd, format);
                    Yaxix += Yadd;


                    g.DrawString("***************நன்றி மீண்டும் வ௫௧***************", fnt, System.Drawing.Brushes.Black, x + 125, Yaxix + Yadd,format1);

                    Yaxix += Yadd;
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            load();
            printDocument1.PrinterSettings.Copies = 1;
            //printDocument1.PrinterSettings.PrinterName = dbfunction.Printer_Sales;
            printDocument1.Print();
        }

        private void Today_status_FormClosing(object sender, FormClosingEventArgs e)
        {
           
        }

        private void Today_status_Leave(object sender, EventArgs e)
        {
            //try
            //{
            //    this.Close();
            //}
            //catch { }
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            using (SolidBrush b = new SolidBrush(dataGridView1.RowHeadersDefaultCellStyle.ForeColor))
            {
                e.Graphics.DrawString((e.RowIndex + 1).ToString(), e.InheritedRowStyle.Font, b, e.RowBounds.Location.X + 10, e.RowBounds.Location.Y + 4);
            }
        }

        private void dataGridView2_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            //using (SolidBrush b = new SolidBrush(dataGridView2.RowHeadersDefaultCellStyle.ForeColor))
            //{
            //    e.Graphics.DrawString((e.RowIndex + 1).ToString(), e.InheritedRowStyle.Font, b, e.RowBounds.Location.X + 10, e.RowBounds.Location.Y + 4);
            //}
        }

        private void dataGridView3_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            //using (SolidBrush b = new SolidBrush(dataGridView3.RowHeadersDefaultCellStyle.ForeColor))
            //{
            //    e.Graphics.DrawString((e.RowIndex + 1).ToString(), e.InheritedRowStyle.Font, b, e.RowBounds.Location.X + 10, e.RowBounds.Location.Y + 4);
            //}
        }

        private void button27_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            load();
        }
    }
}

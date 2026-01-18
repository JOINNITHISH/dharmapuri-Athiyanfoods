using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using Shasun_Printing_Toll.Masters;
using System.Drawing.Printing;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;

namespace Genuine_WS.Transaction
{
    public partial class Stock_Transfer : Form
    {
        String sqlText = string.Empty;
        public static String connection = System.Configuration.ConfigurationSettings.AppSettings["constr"];
        public Stock_Transfer()
        {
            InitializeComponent();
        }
        int cuspoint_id = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            //SqlConnection con = new SqlConnection(connection);
            try
            {
                
                SqlConnection con = new SqlConnection(connection);
                con.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "pr_insert_cuspoints";
                cmd.Parameters.Add("@Cus_point_rs", SqlDbType.VarChar).Value = textBox1.Text;
                cmd.Parameters.Add("@cus_point_date", SqlDbType.DateTime).Value = cus_point_date.Value;//.ToString("yyyyMMdd");
                cmd.Parameters.Add("@cuspoint_id", SqlDbType.Int).Value = cuspoint_id.ToString();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Points Saved Sucessfully");
                cuspoint_id = 0;
                fetch_points();
            }
            catch (Exception ex)
            {
                MessageBox.Show("" + ex.Message);
            }

        }
        void fetch_points()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_stock_transfer '" + dbfunction.Branch + "','" + dateTimePicker1.Value.ToString("yyyyMMdd") + "','" + cmb_Branch2.SelectedValue.ToString() + "','" + txt_Voucher.Text + "'");
                dataGridView1.DataSource = dt;
                dataGridView1.Columns[0].Width = 50;
                dataGridView1.Columns[1].Visible = false;
                //dataGridView1.Columns["Product"].Width = 250;
            }
            catch { }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void fetch_printer()
        {
            //PrintDocument prtdoc = new PrintDocument();
            //string strDefaultPrinter = prtdoc.PrinterSettings.PrinterName;

            //foreach (String strPrinter in PrinterSettings.InstalledPrinters)
            //{
            //    cmb_Branch1.Items.Add(strPrinter);
            //    if (strPrinter == strDefaultPrinter)
            //    {
            //        cmb_Branch1.SelectedIndex = cmb_Branch1.Items.IndexOf(strPrinter);
            //    }
            //}
            //cmb_Branch1.Text = dbfunction.PrinterName;
            ////dataClass.printerName = cmbPrinter.Text;
        }

        public void fetch_sticker()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from cmp_mst where cmp_id!='" + dbfunction.Branch + "'");
                cmb_Branch2.DataSource = dt;
                cmb_Branch2.DisplayMember = "cmp_name";
                cmb_Branch2.ValueMember = "cmp_id";
                cmb_Branch2.SelectedIndex = 0;
            }
            catch { }
        }

        private void Customer_points_Load(object sender, EventArgs e)
        {
            //fetch_printer();
            //cmb_Branch1.Text = dbfunction.BranchName;
            fetch_sticker();
            getbackcolor();
            fetch_points();
            fetch_product();
            fetch_vno();
        }

        public void fetch_vno()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select isnull(max(ST_Voucher),0)+1 from Stock_Transfer");
                txt_Voucher.Text = dt.Rows[0][0].ToString();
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
                    this.BackColor = Color.FromArgb(Convert.ToInt32(dt.Rows[0]["BG_Color"].ToString(), 16));
                    panel1.BackColor = Color.FromArgb(Convert.ToInt32(dt.Rows[0]["Panel_Color"].ToString(), 16));
                    panel2.BackColor = Color.FromArgb(Convert.ToInt32(dt.Rows[0]["Panel_Color"].ToString(), 16));
                    dataGridView1.BackgroundColor = Color.FromArgb(Convert.ToInt32(dt.Rows[0]["Grid_color"].ToString(), 16));
                    dataGridView2.BackgroundColor = Color.FromArgb(Convert.ToInt32(dt.Rows[0]["Grid_color"].ToString(), 16));
                }
            }
            catch { }
        }

        public void fetch_product()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("select pm_pid as ID,pm_englishname as Product from product_mst1 where pm_status='A'");

                //DataTable dt = dbfunction.getTable("pr_product");
                //cbproduct.DataSource = dt;
                //cbproduct.DisplayMember = "Product";
                //cbproduct.ValueMember = "ID";
                //cbproduct.SelectedIndex = -1;
            }
            catch { }
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                try
                {
                     DialogResult result = MessageBox.Show("Do You Want to Delete Transfer Item Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                     if (result == DialogResult.Yes)
                     {
                         dbfunction.getTable("update stock_transfer set st_status='D',st_ddate=getdate(),st_duser='" + dbfunction.userid + "' where st_id='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                     }
                }
                catch { }
                fetch_points();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox2.Text == "")
                {
                    textBox2.Text = "0";
                }
                DataTable dt = dbfunction.getTable("pr_insert_stock_transfer '" + prodid.ToString() + "','" + sup_name.Text + "','" + dateTimePicker1.Value.ToString("yyyyMMdd") + "','" + dbfunction.Branch + "','" + cmb_Branch2.SelectedValue.ToString() + "','"+dbfunction.userid+"','"+txt_Voucher.Text+"'");
                txtproduct.Text = "";
                sup_name.Text = "";
                textBox2.Text = "";
                
                txtproduct.Focus();
                fetch_product();
                fetch_points();
            }
            catch { }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult rs = MessageBox.Show("Do you want to Print Label 1", " Press Yes", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (rs == DialogResult.Yes)
                {
                    if (dataGridView1.Rows.Count > 1)
                    {
                        for (int i = 0; i <= dataGridView1.Rows.Count-1; i++)
                        {
                            {
                                DataTable dprod = dbfunction.getTable("select convert(varchar(15),'" + dataGridView1.Rows[i].Cells["Product"].Value.ToString() + "')");
                                string product = dprod.Rows[0][0].ToString();//dataGridView1.Rows[i].Cells["Product"].Value.ToString();
                                string barcode = dataGridView1.Rows[i].Cells["Barcode"].Value.ToString();
                                string price = dataGridView1.Rows[i].Cells["PRICE"].Value.ToString();
                                string mrp = dataGridView1.Rows[i].Cells["MRP"].Value.ToString();
                                string mf = "";
                                string exp = "";
                                //MessageBox.Show("" + product + " ," + i.ToString());
                                //DataTable dqty=dbfunction.getTable("select ")
                                //int qty = int.Parse(dataGridView1.Rows[i].Cells["Qty"].Value.ToString());
                                int qty = int.Parse(Math.Ceiling(decimal.Parse(dataGridView1.Rows[i].Cells["Qty"].Value.ToString()) / decimal.Parse(dbfunction.Barcode_Count)).ToString("0"));
                                if (decimal.Parse(dataGridView1.Rows[i].Cells["ExpDays"].Value.ToString()) > 0)
                                {
                                    //DataTable dt = dbfunction.getTable("select left(convert(varchar,dateadd(day,'" + dataGridView1.Rows[i].Cells["ExpDays"].Value.ToString() + "','" + dateTimePicker1.Value.ToString("yyyyMMdd") + "'),103),5)");
                                    //DataTable ddate = dbfunction.getTable("select left(convert(varchar,getdate(),100),3)+' '+right(convert(varchar,'" + dateTimePicker1.Value.ToString("yyyyMMdd") + "',101),2)");
                                    DataTable dt = dbfunction.getTable("pr_get_expdate '" + dataGridView1.Rows[i].Cells["ID"].Value.ToString() + "'");
                                    mf = "MF :" + dateTimePicker1.Value.ToString("dd/MM/yy");//ddate.Rows[0][0].ToString();
                                    exp = "Exp:" + dt.Rows[0]["ExpDt"].ToString();
                                }
                                else
                                {
                                    mf = "";
                                    exp = "";
                                }
                                for (int j = 0; j < qty; j++)
                                {
                                    //string text = System.IO.File.ReadAllText(@"" + dbfunction.Address);
                                    //string ReplaceText1 = text.Replace("SA654321", barcode);
                                    //string ReplaceText2 = ReplaceText1.Replace("PRODUCT", product);
                                    //string ReplaceText3 = ReplaceText2.Replace("Rs.5000.00", "Rs." + price);
                                    //string ReplaceText4 = ReplaceText3.Replace("MFDate", mf);//inc_date.Value.ToString("dd/MM"));
                                    //string ReplaceText5 = ReplaceText4.Replace("ExpDate", exp);
                                    //string ReplaceText6 = ReplaceText5.Replace("MRP.", "MRP." + mrp);
                                    //RawPrinterHelper.SendStringToPrinter(cmb_Branch1.Text, ReplaceText6);
                                }
                                DataTable dupdate = dbfunction.getTable("update tag_master set tag_status='P' where tag_id='" + dataGridView1.Rows[i].Cells["ID"].Value.ToString() + "'");
                                
                            }

                        }
                
                    }
                }
            }
            catch { }
            fetch_points();

        }

        private void TagMaster_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtproduct_TextChanged(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_search_product_transfer '" + txtproduct.Text + "'");
                dataGridView2.DataSource = dt;
                dataGridView2.Columns[0].Visible = false;
                dataGridView2.Columns["Barcode"].Visible = false;
                dataGridView2.Columns[1].Width = 300;
            }
            catch { }
        }
        int prodid = 0;
        private void txtproduct_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Down)
                {
                    if (dataGridView2.Rows.Count >= 1)
                    {
                        dataGridView2.CurrentCell = dataGridView2.Rows[dataGridView2.SelectedRows[0].Index + 1].Cells[2];
                    }
                }


                if (e.KeyCode == Keys.Up)
                {
                    if (dataGridView2.Rows.Count >= 1)
                    {
                        dataGridView2.CurrentCell = dataGridView2.Rows[dataGridView2.SelectedRows[0].Index - 1].Cells[2];
                    }
                }
                if (e.KeyCode == Keys.Enter)
                {
                    prodid = int.Parse(dataGridView2.SelectedRows[0].Cells["ID"].Value.ToString());
                    txtproduct.Text = dataGridView2.SelectedRows[0].Cells["Product"].Value.ToString();
                }
            }
            catch { }
        }

        private void dataGridView2_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            using (SolidBrush b = new SolidBrush(dataGridView2.RowHeadersDefaultCellStyle.ForeColor))
            {
                e.Graphics.DrawString((e.RowIndex + 1).ToString(), e.InheritedRowStyle.Font, b, e.RowBounds.Location.X + 10, e.RowBounds.Location.Y + 4);
            }
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            using (SolidBrush b = new SolidBrush(dataGridView1.RowHeadersDefaultCellStyle.ForeColor))
            {
                e.Graphics.DrawString((e.RowIndex + 1).ToString(), e.InheritedRowStyle.Font, b, e.RowBounds.Location.X + 10, e.RowBounds.Location.Y + 4);
            }
        }

        private void cmb_Sticker_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                fetch_points();
                //DataTable dt = dbfunction.getTable("select * from sticker_master where ST_Name='" + cmb_Branch2.Text + "'");
                //dbfunction.Barcode_Count = dt.Rows[0]["ST_Counts"].ToString();
                //dbfunction.Address = dt.Rows[0]["ST_Location"].ToString();
            }
            catch { }
        }

        private void sup_name_Enter(object sender, EventArgs e)
        {
            if (prodid == 0)
            {
                txtproduct.Focus();
            }
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            int Yaxix = -24;
            int xcenter = 200;
            int xaxis = 0;
            int Yadd = 24;
            var format = new StringFormat() { Alignment = StringAlignment.Far };
            var format1 = new StringFormat() { Alignment = StringAlignment.Center };
            using (Graphics g = e.Graphics)
            {
                using (Font fnt = new Font("Arial Unicode ms", 7))
                {
                    Font fnthdr_Addr = new Font("Arial Unicode ms", 10, FontStyle.Bold);
                    Font fnthdr = new Font("Bookman Old Style", 10, FontStyle.Bold);
                    Font fnthdr_mrp = new Font("Century Gothic", 9, FontStyle.Bold);
                    Font fnthdr_Head = new Font("Segoe ui", 9, FontStyle.Bold);
                    Font fnthdr_small = new Font("segoe ui", 8, FontStyle.Bold);
                    Font fnthdr_tamil = new Font("Arial Unicode ms", 10, FontStyle.Bold);

                    Font fnthdr_x = new Font("Bookman Old Style", 12, FontStyle.Bold);
                    Font fnthdr_cash = new Font("Bookman Old Style", 8, FontStyle.Bold);
                    Font fnthdr_y = new Font("Arial Unicode ms", 13, FontStyle.Bold);
                    Font fnthdr_Z = new Font("Cambria", 12, FontStyle.Bold);
                    Font fnthdr_V = new Font("Cambria", 9, FontStyle.Regular);
                    Font Smallfnt = new Font("Cambria", 8, FontStyle.Regular);
                    Font Smallfnt1 = new Font("Cambria", 10, FontStyle.Regular);
                    Font Sf = new Font("Arial Unicode ms", 8, FontStyle.Bold);
                    Pen pen = new Pen(Brushes.Black);
                    Font fnt1 = new Font("Cambria", 6);
                    Rectangle rect = new Rectangle(4, 2, 380, 220);
                    Rectangle rect1 = new Rectangle(110, 19, 80, 30);
                    string caption = "";
                    DataTable dcmp = dbfunction.getTable("select * from cmp_mst where cmp_id='" + dbfunction.Branch + "'");
                    //try
                    //{
                    //    Image om = Image.FromFile(@"" + dbfunction.Logo);
                    //    g.DrawImage(om, 175, 0, 50, 50);
                    //    Yaxix += Yadd + 30;
                    //}
                    //catch { }

                    g.DrawString("************************************************************************************************", fnt, System.Drawing.Brushes.Black, 10, Yaxix + 25);
                    Yaxix += Yadd - 10;

                    caption = dcmp.Rows[0]["cmp_tname"].ToString();//"SARAVANA STORES";
                    g.DrawString(caption, fnthdr_y, System.Drawing.Brushes.Black, xcenter, Yaxix + Yadd, format1);
                    Yaxix += Yadd - 3;
                    g.DrawString("***************************************************************************************************", fnt, System.Drawing.Brushes.Black, 10, Yaxix + 25);
                    Yaxix += Yadd - 15;

                    caption = "TO BRANCH : "+cmb_Branch2.Text;
                    g.DrawString(caption, fnthdr, System.Drawing.Brushes.Black, xcenter, Yaxix + Yadd, format1);
                    Yaxix += Yadd - 5;

                    caption = "Date : " + DateTime.Now.ToString("dd.MM.yyyy-hh:mm tt");
                    g.DrawString(caption, fnthdr, System.Drawing.Brushes.Black, xcenter, Yaxix + Yadd, format1);

                    Yaxix += Yadd - 10;

                    decimal tot_pcs = 0m;
                    decimal tot_qty = 0m;

                    g.DrawString("_____________________________________________________________________________________________________________", fnt, System.Drawing.Brushes.Black, 10, Yaxix + 25);

                    Yaxix += Yadd - 10;
                    //g.DrawString("PRODUCT               QTY     MRP  RATE AMOUNT", fnthdr_small, System.Drawing.Brushes.Black, 10, Yaxix + 25);
                    //g.DrawString("Particulars           QTY    MRP   PRICE AMOUNT", fnthdr, System.Drawing.Brushes.Black, 10, Yaxix + 25);
                    g.DrawString("PARTICULARS", fnthdr_cash, System.Drawing.Brushes.Black, 10, Yaxix + Yadd);
                    g.DrawString("QTY", fnthdr_cash, System.Drawing.Brushes.Black, xcenter + xcenter, Yaxix + Yadd, format);

                    Yaxix += Yadd - 15;
                    g.DrawString("_________________________________________________________________________________________________________________", fnt, System.Drawing.Brushes.Black, 10, Yaxix + 25);
                    Yaxix += Yadd - 10;
                    if (dataGridView1.Rows.Count-1 > 0)
                    {
                        for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                        {
                            if (dataGridView1.Rows[i].Cells["BranchTo"].Value.ToString() == cmb_Branch2.Text)
                            {
                                tot_pcs += 1;
                                tot_qty += decimal.Parse(dataGridView1.Rows[i].Cells["Qty"].Value.ToString());
                                g.DrawString((i + 1).ToString() + " " + dataGridView1.Rows[i].Cells["Product"].Value.ToString(), fnthdr, System.Drawing.Brushes.Black, 10, Yaxix + Yadd);
                                g.DrawString(dataGridView1.Rows[i].Cells["Qty"].Value.ToString(), fnthdr, System.Drawing.Brushes.Black, xcenter + xcenter-30, Yaxix + Yadd, format);
                                g.DrawString(dataGridView1.Rows[i].Cells["UOM"].Value.ToString(), fnthdr, System.Drawing.Brushes.Black, xcenter + xcenter - 25, Yaxix + Yadd);

                                Yaxix += Yadd - 15;
                                g.DrawString("-------------------------------------------------------------------------------------------------------------------------", fnthdr_mrp, System.Drawing.Brushes.Black, 10, Yaxix + 25);
                                Yaxix += Yadd - 10;
                            }
                        }
                    }
                    g.DrawString("ITEMS : " + tot_pcs.ToString("0"), fnthdr, System.Drawing.Brushes.Black, 10, Yaxix + Yadd);
                    g.DrawString(" TOTAL QTY : " + (tot_qty).ToString("0.00"), fnthdr_x, System.Drawing.Brushes.Black, xcenter + xcenter, Yaxix + Yadd, format);
                    Yaxix += Yadd - 5;
                    g.DrawString("------------------------------------------------------------------------------------------------------------------------------------", fnt, System.Drawing.Brushes.Black, 10, Yaxix + Yadd);
                    Yaxix += Yadd + 50;
                    g.DrawString(".", fnthdr_x, System.Drawing.Brushes.Black, xcenter + xcenter, Yaxix + Yadd, format);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //int x = int.Parse(dgvsales.Rows.Count.ToString());

            print_4inch.PrinterSettings.Copies = 1;
            //print_4inch.PrinterSettings.PrinterName = dbfunction.Printer_Sales;
            //print_4inchTamil.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("PaperA4", 540, 450 + (x * 20));
            print_4inch.PrintController = new System.Drawing.Printing.StandardPrintController();
            print_4inch.Print();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            print_pdf();
        }

        public void print_pdf()
        {
            try
            {
                int branchid = 1;
                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                ReportData = dbfunction.getTable("pr_fetch_stock_transfer '" + dbfunction.Branch + "','" + dateTimePicker1.Value.ToString("yyyyMMdd") + "','" + cmb_Branch2.SelectedValue.ToString() + "','" + txt_Voucher.Text + "'");
                oRpt = new Genuine_WS.Transaction.Stock_Transferrpt();//tamilproject.Payment_Updated.Ledger_Report.Outstanding_rpt1();
               
                //oRpt.DataDefinition.FormulaFields["date"].Text = "'BALANCE LEDGER ON " + Tdate.Value.ToString("dd/MM/yyyy") + "'";
                //DataTable dt = dbfunction.getTable("select * from cmp_mst where cmp_id='" + branchid.ToString() + "'");
                oRpt.DataDefinition.FormulaFields["Name"].Text = "'" + ReportData.Rows[0]["BranchTo"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + dt.Rows[0]["cmp_address"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_City"].Text = "'" + dt.Rows[0]["cmp_addr2"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_GSTNo"].Text = "'" + dt.Rows[0]["cmp_tin"].ToString() + "'";
                //oRpt.DataDefinition.FormulaFields["Branch_PhoneNo"].Text = "'" + dt.Rows[0]["cmp_Phone"].ToString() + "'";
                try
                {
                    ExportOptions exportOpts = new ExportOptions();
                    DiskFileDestinationOptions diskOpts = new DiskFileDestinationOptions();
                    oRpt.Database.Tables[0].SetDataSource(ReportData);
                    ExportOptions CrExportOptions = default(ExportOptions);
                    DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
                    PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
                    CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(System.Configuration.ConfigurationSettings.AppSettings["FileSavePath_Print"].ToString(), "Stock_Transfer.pdf");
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

        private void button8_Click(object sender, EventArgs e)
        {
            fetch_vno();
            fetch_points();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = dbfunction.getTable("select '" + txt_Voucher.Text + "'-1");
                txt_Voucher.Text = dt.Rows[0][0].ToString();
                fetch_points();
            }
            catch { }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = dbfunction.getTable("select '" + txt_Voucher.Text + "'+1");
                txt_Voucher.Text = dt.Rows[0][0].ToString();
                fetch_points();
            }
            catch { }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.DC_Bills.Pivot_Report
{
    public partial class Store_Wise : Form
    {
        public Store_Wise()
        {
            InitializeComponent();
        }

        private void Order_Form_Load(object sender, EventArgs e)
        {
            fetch_combo();
            fetch_rec("A");
            fetch_billno();
        }

        public void fetch_billno()
        {
            //try
            //{
            //    DataTable dt = dbfunction.getTable("select isnull(max(convert(int,sal_counter)),0)+1 from sales where convert(varchar,sal_date,112)='" + inc_date.Value.ToString("yyyyMMdd") + "'");
            //    txt_InvoiceNo.Text = dt.Rows[0][0].ToString();
            //}
            //catch { }
        }

        public void fetch_combo()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select distinct pm_brand from product_master where pm_status='A'");
                cmb_brand.DataSource = dt;
                cmb_brand.DisplayMember = "pm_brand";
                cmb_brand.ValueMember = "pm_brand";
                cmb_brand.SelectedIndex = 0;
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.getTable("select RT_id as ID,RT_name as Name from Route_Master where RT_status='A'");
                cmb_route.DataSource = dt;
                cmb_route.DisplayMember = "Name";
                cmb_route.ValueMember = "ID";
                cmb_route.SelectedIndex = -1;
            }
            catch { }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            fetch_rec("A");
            fetch_billno();
        }

        void calculate()
        {
            try
            {
                try
                {
                    int c1 = dataGridView1.Columns.Count - 1;
                    decimal tot = 0m;
                    int count = dataGridView1.Rows.Count;

                    count = dataGridView1.Columns.Count;
                    for (int C = 0; C < dataGridView1.Rows.Count - 1; C++)
                    {
                        for (int i = 1; i < dataGridView1.Columns.Count - 1; i++)
                        {
                            try
                            {
                                if (dataGridView1.Rows[C].Cells[i].Value.ToString() != "")
                                {
                                    tot = tot + decimal.Parse(dataGridView1.Rows[C].Cells[i].Value.ToString());
                                }
                            }
                            catch { }
                        }
                        dataGridView1.Rows[C].Cells[count - 2].Value = tot;
                        tot = 0;
                    }
                    count = dataGridView1.Rows.Count;
                    for (int C = 0; C < c1; C++)
                    {
                        for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                        {
                            try
                            {
                                if (dataGridView1.Rows[i].Cells[C + 1].Value.ToString() != "")
                                {
                                    tot = tot + decimal.Parse(dataGridView1.Rows[i].Cells[C + 1].Value.ToString());
                                }
                            }
                            catch { }
                            dataGridView1.Rows[i].Cells[0].ReadOnly = true;
                            dataGridView1.Rows[i].Cells[1].ReadOnly = true;
                            dataGridView1.Rows[i].Cells["Total"].ReadOnly = true;

                        }
                        //if (C == 1)
                        //{
                        //    dataGridView2.Rows[0].Cells[C + 1].Value = "Total";
                        //}
                        //else
                        {
                            //dataGridView1.Rows[count+1].Cells[C + 1].Value = tot;
                            dataGridView2.Rows[0].Cells[C + 1].Value = tot;
                        }
                        tot = 0;
                    }


                    // dataGridView1.Rows[count - 1].Cells[2].Value = tot1;

                    //dataGridView2.Rows[0].DefaultCellStyle.ForeColor = Color.Maroon;
                    //dataGridView2.Rows[0].DefaultCellStyle.Font = new Font("Cambria", 12, FontStyle.Bold);
                    //dataGridView2.Rows[0].Cells[1].Value = "Total";
                }
                catch { }
            }
            catch { }
        }

        public void fetch_rec(string status)
        {
            try
            {
                dataGridView2.Refresh();
                dataGridView2.DataSource = "";
                   dataGridView1.Refresh();
                dataGridView1.DataSource = "";
                string query = "";
                string query_tot = "";
                query = "DECLARE @cols AS NVARCHAR(MAX),@query  AS NVARCHAR(MAX) ";
                query += "select @cols = STUFF((SELECT  ',' +  QUOTENAME(GM_Name) from (select GM_Name from GoDown_Master where GM_Status='A') as x order by GM_Name asc FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)') ,1,1,'') ";
                
                query_tot = query;
                query += "set @query = 'select * from(SELECT Product,' + @cols + ',null as Total from ( " +
                       //"select dc_product as Product,GM_Name as GoDwown,isnull(sum(dc_qty),0) as Qty,isnull(sum(dc_qty),0) as Total from delivery_challan left outer join GoDown_Master on dc_tstoreid=GM_ID " +
                       // "where convert(varchar,dc_date,112) between ''" + inc_date.Value.ToString("yyyyMMdd") + "'' and ''" + dateTimePicker1.Value.ToString("yyyyMMdd") + "'' " +
                       // " group by dc_product,GM_Name) x pivot ( sum(Qty) for GoDwown in (' + @cols + ')) p order by Product asc'";
                        "select pm_name as Product,GM_Name as GoDwown,isnull(sum(STK_QtyIN),0) as Qty "+
                        "from stock_table left outer join GoDown_Master on STK_GoDown=GM_ID left outer join Product_Master on pm_id=STK_Prodid "+
                        "where STK_QtyIN>0 and convert(varchar,STK_Date,112) between ''" + inc_date.Value.ToString("yyyyMMdd") + "'' and ''" + dateTimePicker1.Value.ToString("yyyyMMdd") + "''  and stk_tstatus=''D'' " +
                        "group by pm_name,GM_Name) x pivot ( sum(Qty) for GoDwown in (' + @cols + ')) p)a cross apply " +
                        "(select convert(decimal(18,2),isnull(sum(STK_QtyIN*stk_prate),0)) as Value from stock_table left outer join GoDown_Master on STK_GoDown=GM_ID left outer join Product_Master on pm_id=STK_Prodid "+
                        "where STK_QtyIN>0 and convert(varchar,STK_Date,112) between ''" + inc_date.Value.ToString("yyyyMMdd") + "'' and ''" + dateTimePicker1.Value.ToString("yyyyMMdd") + "''  and stk_tstatus=''D'' and pm_name=a.Product) b '";
                query += " execute(@query);  ";
                //MessageBox.Show(query);
                DataTable dt = dbfunction.getTable(query); //dbfunction.getTable("pr_fetch_sales_order_pivot '" + cmb_brand.Text + "','" + cmb_route.Text + "','" + status.ToString() + "','" + txt_InvoiceNo.Text + "','" + inc_date.Value.ToString("yyyyMMdd") + "'");
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["Product"].Width = 150;
                //dataGridView1.Columns["ID"].Visible = false;


                query_tot += "set @query = 'SELECT ''TOTAL'' AS Product,' + @cols + ',null as TotalValue,null as Total from ( " +
                    //Crate Qty 
                      "select null AS Product,'''' as GoDwown,0 as Qty) x pivot ( sum(Qty) for GoDwown in (' + @cols + ')) p'";
                query_tot += " execute(@query);  ";

                dt = dbfunction.getTable(query_tot); //dbfunction.getTable("pr_fetch_sales_order_pivot '" + cmb_brand.Text + "','" + cmb_route.Text + "','" + status.ToString() + "','" + txt_InvoiceNo.Text + "','" + inc_date.Value.ToString("yyyyMMdd") + "'");
                dataGridView2.DataSource = dt;
                dataGridView2.Columns["Product"].Width = 150;
                //dataGridView2.Columns["ID"].Visible = false;
                calculate();
            }
            catch { }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                  DialogResult result = MessageBox.Show("Do You Want to Submit Bill, Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                  if (result == DialogResult.Yes)
                  {
                      dbfunction.getTable("delete from sales where convert(varchar,sal_date,112)='" + inc_date.Value.ToString("yyyyMMdd")
                          + "' and Sal_Counter='" + txt_InvoiceNo.Text + "' and sal_barcode='Order Sales'");
                      string query = "";
                      for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                      {
                          query = "";
                          for (int j = 1; j < dataGridView1.Columns.Count; j++)
                          {
                              try
                              {
                                  if (decimal.Parse(dataGridView1.Rows[i].Cells[j].Value.ToString()) > 0)
                                  {
                                      query = "pr_insert_sales_order '" + inc_date.Value.ToString("yyyyMMdd") + "','" + dataGridView1.Columns[j].HeaderText + "','" +
                                          cmb_brand.Text + "','" + dataGridView1.Rows[i].Cells[0].Value.ToString() + "','" + dataGridView1.Rows[i].Cells[j].Value.ToString()
                                          + "','" + txt_InvoiceNo.Text + "','" + dbfunction.Branch + "'";

                                      dbfunction.getTable(query);
                                  }
                              }
                              catch { }
                          }
                      }
                      MessageBox.Show("Order Saved Successfully", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                      fetch_billno();
                      fetch_rec("A");
                  }
            }
            catch { }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            fetch_billno();
            fetch_rec("A");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                txt_InvoiceNo.Text = (int.Parse(txt_InvoiceNo.Text) - 1).ToString("0");
                if (txt_InvoiceNo.Text == "0")
                {
                    fetch_billno();
                    fetch_rec("A");
                }
                else
                {
                    DataTable dbrand = dbfunction.getTable("select top 1 pm_brand from sales left outer join product_master on pm_id=sal_prodid where convert(varchar,sal_date,112)='" + 
                        inc_date.Value.ToString("yyyyMMdd") + "' and sal_counter='" + txt_InvoiceNo.Text + "'");
                    cmb_brand.Text = dbrand.Rows[0][0].ToString();
                    fetch_rec("P");
                }
            }
            catch { }
        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            calculate();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            GITCONTROL.GitClass.ExportExcel(dataGridView1, "Store-Wise");
        }

        private void button9_Click(object sender, EventArgs e)
        {
            GITCONTROL.GitClass1.Title = "STORE REPORT" + "\n" + "Period Between " + inc_date.Value.ToString("dd.MM.yyyy") + " - " + dateTimePicker1.Value.ToString("dd.MM.yyyy");
            //GITCONTROL.GitClass1._Print_landscape = true;
            GITCONTROL.GitClass.PDF_Page_Orentation = "landscape";
            GITCONTROL.GitClass.Total_Row = "Total Rows : " + (dataGridView1.Rows.Count).ToString();
            //GITCONTROL.GitClass.Total_Amount = "Total Amount : " + txtgrandtotal.Text.ToString();
            GITCONTROL.GitClass1.ExportPDF(dataGridView1, "Store_Report.pdf");
        }
    }
}

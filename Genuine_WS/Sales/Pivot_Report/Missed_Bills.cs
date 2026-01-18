using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.Sales.Pivot_Report
{
    public partial class Missed_Bills : Form
    {
        public Missed_Bills()
        {
            InitializeComponent();
        }

        private void Order_Form_Load(object sender, EventArgs e)
        {
            fetch_combo();
            //fetch_rec("A");
            //fetch_billno();
            fetch_bills();
        }

        public void fetch_bills()
        {
            try
            {
                string condt = " and convert(varchar,sal_date,112)>='" + inc_date.Value.ToString("yyyy") + "0401'";
                int tdt = int.Parse(inc_date.Value.ToString("yyyy")) + 1;

                if (cmb_Branch.Text == "All")
                {
                    condt += " and sal_branch='" + cmb_Branch.SelectedValue.ToString() + "'";
                }
                condt += " and sal_accid='" + cmb_BillType.SelectedValue.ToString() + "'";
                condt += " and convert(varchar,sal_date,112)<='" + tdt.ToString() + "0331'";
              
                DataTable dt = dbfunction.getTable("select sal_billno as [BillNo],convert(varchar,sal_date,104) as Date,sal_cusname as Customer,sum(sal_qty) as [Qty]," +
                    "convert(decimal(18,2),round(sum(((((sal_qty * sal_rate)) - (((sal_qty * sal_rate)) * (Sal_DiscPer+sal_PDiscper+Sal_ODiscPer) / 100)-(Sal_DiscAmt+Sal_ODiscAmt) + (((((sal_qty * sal_rate)) - (((sal_qty * sal_rate)) * " +
                    "(Sal_DiscPer+sal_PDiscper+Sal_ODiscPer) / 100)-(Sal_DiscAmt+Sal_ODiscAmt)) *(sal_gst+sal_cess) /100))))-isnull((Sal_TDisc),0)+isnull((sal_freight),0)),0)) as [Bill Amount] " +
                    "FROM Sales where 0=0 " + condt + " group by convert(varchar,sal_date,112),sal_billno,convert(varchar,sal_date,104),sal_cusname order by convert(int,sal_billno),convert(varchar,sal_date,112) asc");
                //dt = dbfunction.getTable(query);
                dataGridView2.DataSource = dt;
                int total_bills = 0;
                if (dt.Rows.Count > 0)
                {
                    txt_Qty.Text = dt.Compute("sum(Qty)", "").ToString();
                    txt_NetAmt.Text = dt.Compute("sum([Bill Amount])", "").ToString();
                    textBox1.Text = dt.Rows.Count.ToString();
                    total_bills = int.Parse(dt.Rows[dt.Rows.Count-1]["BillNo"].ToString());
                }

                string query = "; with CTE as (select 1 Number union all select Number +1 from CTE where Number<" + total_bills + ") select Number as [Missed Bills] from CTE " +
                    "left outer join sales on sal_billno=Number " + condt + " where isnull(sal_id,0)=0 option (maxrecursion 32767)";
                dt = dbfunction.getTable(query);
                dataGridView1.DataSource = dt;
                txt_Counts.Text = (dt.Rows.Count.ToString());
               
            }
            catch { }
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
                //DataTable dt = dbfunction.getTable("pr_fetch_combo_branch '" + dbfunction.rights + "','" + dbfunction.Branch + "'");
                cmb_Branch.DataSource = dbfunction.dt_branch;
                cmb_Branch.DisplayMember = "branch_code";
                cmb_Branch.ValueMember = "Branch_id";
                cmb_Branch.SelectedIndex = 0;
            }
            catch { }

            try
            {
                cmb_BillType.DataSource = dbfunction.dt_Ref.Select("Group='Bill Type'").CopyToDataTable();
                cmb_BillType.DisplayMember = "Name";
                cmb_BillType.ValueMember = "Code";
                cmb_BillType.SelectedIndex = 0;
            }
            catch { }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            fetch_bills();
            //fetch_rec("A");
            //fetch_billno();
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
                        dataGridView1.Rows[C].Cells[count - 1].Value = tot;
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
                query += "select @cols = STUFF((SELECT  ',' +  QUOTENAME(pm_name) from (select distinct pm_name,pm_id from product_master where pm_status='A') as x order by pm_id asc FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)') ,1,1,'') ";
                
                query_tot = query;
                query += "set @query = 'SELECT Date,' + @cols + ',null as Total from ( " +
                       //Crate Qty 
                       "select pm_name,convert(varchar,sal_date,104) as Date,convert(varchar,sal_date,112) as odt,isnull((sal_qty),0) as Qty from sales left outer join product_master on pm_id=sal_prodid " +
                        "where convert(varchar,sal_date,112) between ''" + inc_date.Value.ToString("yyyyMMdd") + "'' and ''" + dateTimePicker1.Value.ToString("yyyyMMdd") + "'' " +
                        ") x pivot ( sum(Qty) for pm_name in (' + @cols + ')) p order by odt asc'";
              
                query += " execute(@query);  ";
                //MessageBox.Show(query);
                DataTable dt = dbfunction.getTable(query); //dbfunction.getTable("pr_fetch_sales_order_pivot '" + cmb_brand.Text + "','" + cmb_route.Text + "','" + status.ToString() + "','" + txt_InvoiceNo.Text + "','" + inc_date.Value.ToString("yyyyMMdd") + "'");
                dataGridView1.DataSource = dt;
                //dataGridView1.Columns["Customer"].Width = 150;
                //dataGridView1.Columns["ID"].Visible = false;


                query_tot += "set @query = 'SELECT NULL AS Date,' + @cols + ',null as Total from ( " +
                    //Crate Qty 
                      "select pm_name,null as Customer,isnull(sum(sal_qty),0) as Qty,null as Total from sales left outer join product_master on pm_id=sal_prodid " +
                       "where convert(varchar,sal_date,112) between ''" + inc_date.Value.ToString("yyyyMMdd") + "'' and ''" + dateTimePicker1.Value.ToString("yyyyMMdd") + "'' " +
                       " group by pm_name) x pivot ( sum(Qty) for pm_name in (' + @cols + ')) p'";
                query_tot += " execute(@query);  ";

                dt = dbfunction.getTable(query_tot); //dbfunction.getTable("pr_fetch_sales_order_pivot '" + cmb_brand.Text + "','" + cmb_route.Text + "','" + status.ToString() + "','" + txt_InvoiceNo.Text + "','" + inc_date.Value.ToString("yyyyMMdd") + "'");
                dataGridView2.DataSource = dt;
                //dataGridView2.Columns["Customer"].Width = 150;
                //dataGridView2.Columns["ID"].Visible = false;
                calculate();
                //dataGridView1.Rows[dataGridView1.Rows.Count-1].Frozen = true;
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
    }
}

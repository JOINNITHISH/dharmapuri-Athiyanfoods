using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.Master
{
    public partial class Split_Screen : Form
    {
        public Split_Screen()
        {
            InitializeComponent();
        }
        public void right()
        {
            try
            {
                DataTable dt = dbfunction.getTable("SELECT * FROM PRODUCT_MASTER where pm_uom='BG'");
                txt_G_ItemName.DataSource = dt;
                txt_G_ItemName.DisplayMember = "pm_name";
                txt_G_ItemName.ValueMember = "pm_id";
                txt_G_ItemName.SelectedIndex = -1;
            }
            catch (Exception ex) { }
        }
        private void WastageReport_Load(object sender, EventArgs e)
        {
            try
            {
                getbackcolor();
                //fetch_product();
                //fetch_splittedproduct();
                right();
                //DataTable dt = dbfunction.getTable("select Id,Menu as Menu from MenuMaster");
                //dataGridView2.DataSource = dt;
                //dataGridView2.Columns["Id"].Visible = false;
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
                    //try
                    //{
                    //    this.BackColor = Color.FromArgb(Convert.ToInt32(dt.Rows[0]["BG_Color"].ToString(), 16));
                    //}
                    //catch
                    //{
                    //    this.BackColor = Color.FromName(dt.Rows[0]["BG_Color"].ToString());
                    //}
                    try
                    {
                        panel1.BackColor = Color.FromArgb(Convert.ToInt32(dt.Rows[0]["BG_Color"].ToString(), 16));
                    }
                    catch
                    {
                        panel1.BackColor = Color.FromName(dt.Rows[0]["BG_Color"].ToString());
                    }
                    try
                    {
                        panel2.BackColor = Color.FromArgb(Convert.ToInt32(dt.Rows[0]["Panel_Color"].ToString(), 16));
                    }
                    catch
                    {
                        panel2.BackColor = Color.FromName(dt.Rows[0]["Panel_Color"].ToString());
                    }
                    try
                    {
                        dataGridView1.BackgroundColor = Color.FromArgb(Convert.ToInt32(dt.Rows[0]["Grid_color"].ToString(), 16));
                    }
                    catch
                    {
                        dataGridView1.BackgroundColor = Color.FromName(dt.Rows[0]["Grid_color"].ToString());
                    } 
                    try
                    {
                        dataGridView2.BackgroundColor = Color.FromArgb(Convert.ToInt32(dt.Rows[0]["Grid_color"].ToString(), 16));
                    }
                    catch
                    {
                        dataGridView2.BackgroundColor = Color.FromName(dt.Rows[0]["Grid_color"].ToString());
                    }
                }
            }
            catch { }
        }

        int rights = 0;
        private void Fetchrights()
        {
            //if (txt_G_ItemName.Text.ToUpper() == "ADMIN")
            //{
            //    rights = 1;
            //}
            //if (txt_G_ItemName.Text.ToUpper() == "BILLER")
            //{
            //    rights = 2;
            //}
            //if (txt_G_ItemName.Text.ToUpper() == "USER")
            //{
               rights = 3;
            //}
            //else
            //{
            //    rights = 4;
            //}
        }
        private void fetchStock()
        {
            try
            {
                Fetchrights();

                DataTable dt = dbfunction.getTable("select RI_Sno as Id,RI_MenueName as Menu from RightsMaster where RI_rights='" + txt_G_ItemName.Text + "'");
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["Id"].Visible = false;
            }
            catch (Exception xe) { }
        }
        private void rowfilter()
        {
            try
            {
                if (string.IsNullOrEmpty(txt_G_ItemName.Text))
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = string.Empty;
                }
                else
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "[ProductName] LIKE '" + txt_G_ItemName.Text + "%'";
                   
                }


                if (string.IsNullOrEmpty(txt_G_ItemName.Text))
                {
                    (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = string.Empty;
                }
                else
                {
                    (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = "[ProductName] LIKE '" + txt_G_ItemName.Text + "%'";

                }
            }
            catch (Exception ex)
            {
            }

            calc();
        }
        
        private void calc()
        {
            //decimal totalweight = 0m;
            //try
            //{
            //    for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
            //    {
            //        totalweight += decimal.Parse(dataGridView1["Total", i].Value.ToString().Trim());
            //    }
            //    label7.Text = totalweight.ToString("0");
            //    //label7.Text = (dataGridView1.Rows.Count - 1).ToString();
            //}
            //catch { }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
           
        }


        private void cmb_G_Quality_SelectedIndexChanged(object sender, EventArgs e)
        {
            rowfilter();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txt_G_ItemName_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_stock();
            fetch_product();
            fetch_splittedproduct();
        }

        public void fetch_stock()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_StockAlert '0','" + dbfunction.Branch + "','" + txt_G_ItemName.SelectedValue.ToString() + "'");
                label11.Text = "Stock : "+dt.Rows[0][3].ToString();
            }
            catch{}
        }

        public void fetch_product()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_splitproduct '0','" + dbfunction.Branch + "'");
                dataGridView2.DataSource = dt;
                dataGridView2.Columns["ID"].Visible = false;
                //dataGridView2.Columns[0].Width = 100;
                dataGridView2.Columns[1].Width = 220;
                dataGridView2.Columns[2].Width = 100;
            }
            catch { }
        }

        public void fetch_splittedproduct()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_splitted_products '" + dateTimePicker1.Value.ToString("yyyyMMdd") + "','" + dbfunction.Branch + "'");
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["ID"].Visible = false;
                dataGridView1.Columns[0].Width = 60;
            }
            catch { }
        }

        private void txt_G_ItemName_TextChanged(object sender, EventArgs e)
        {
           // rowfilter();
        }

        private void cmb_G_Quality_TextChanged(object sender, EventArgs e)
        {
            rowfilter();
        }

        private void txt_TagNo_TextChanged(object sender, EventArgs e)
        {
            rowfilter();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void txt_weight_TextChanged(object sender, EventArgs e)
        {
            rowfilter();
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView2_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                SendKeys.Send("{TAB}");  
            }
        }

        private void dataGridView2_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 1)
            {
                //try
                //{
                //    decimal.Parse(dataGridView2[1, e.RowIndex].Value.ToString());
                //    dbfunction.getTable("pr_insert_box_Qty '" + dataGridView2[0, e.RowIndex].Value.ToString() + "','" + dataGridView2[1, e.RowIndex].Value.ToString() + "'");
                //    fetchStock();
                //    calc();
                //}
                //catch(Exception ex) 
                //{
                //    MessageBox.Show("Error : "+ex.Message);
                //}
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Fetchrights();
            try
            {
                if (dataGridView2.SelectedRows.Count > 0)
                {
                    dbfunction.getTable("pr_insert_splitproduct '" + txt_G_ItemName.SelectedValue.ToString() + "','" + dataGridView2.Rows[dataGridView2.SelectedRows[0].Index].Cells["ID"].Value.ToString() + "','" + txt_PCQty.Text + "','" + txt_SplitQty.Text + "','" + dateTimePicker1.Value.ToString("yyyyMMdd") + "','" + dbfunction.Branch + "'");
                    fetch_splittedproduct();
                    //fetchStock();
                }
                else
                {
                    MessageBox.Show("Please Select Row");
                }
            }
            catch(Exception ex) {
                MessageBox.Show("ERROR : "+ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Fetchrights();
            try
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    dbfunction.getTable("delete from RightsMaster where RI_Sno=" + dataGridView1.Rows[dataGridView1.SelectedRows[0].Index].Cells["Id"].Value.ToString() + "");
                    fetchStock();
                }
                else
                {
                    MessageBox.Show("Please Select Row");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("RRROR : " + ex.Message);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged_1(object sender, EventArgs e)
        {
            fetch_splittedproduct();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          
        }

        private void txtproduct_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtproduct.Text == "")
                {
                    (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                else
                {
                    (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = "Product like '" + txtproduct.Text + "%'";
                }
            }
            catch { }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text == "")
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                else
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "Product like '" + textBox1.Text + "%'";
                }
            }
            catch { }
        }

        private void txt_Stock_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_SplitQty_TextChanged(object sender, EventArgs e)
        {
            try
            {
                decimal pcqty = 0m;
                if (txt_PCQty.Text == "")
                {
                    pcqty = 0;
                }
                else
                {
                    pcqty = decimal.Parse(txt_SplitQty.Text);
                }
                txt_Total.Text = (pcqty*decimal.Parse(txt_PCQty.Text)).ToString("0.00");
            }
            catch { }
        }

        private void txt_PCQty_TextChanged(object sender, EventArgs e)
        {
            try
            {
                decimal pcqty = 0m;
                if (txt_PCQty.Text == "")
                {
                    pcqty = 0;
                }
                else
                {
                    pcqty = decimal.Parse(txt_PCQty.Text);
                }
                txt_PCStock.Text = (decimal.Parse(txt_Stock.Text) * pcqty).ToString("0.00");
            }
            catch { }
        }

        private void dataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                {
                    txt_Stock.Text = dataGridView2.Rows[e.RowIndex].Cells["Stock"].Value.ToString();
                    txt_PCQty.Text = dataGridView2.Rows[e.RowIndex].Cells["PcQty"].Value.ToString();
                    txt_PCStock.Text = (decimal.Parse(dataGridView2.Rows[e.RowIndex].Cells["Stock"].Value.ToString()) * decimal.Parse(dataGridView2.Rows[e.RowIndex].Cells["PcQty"].Value.ToString())).ToString("0.00");
                }
            }
            catch { }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                { 
                  DialogResult result = MessageBox.Show("Do You Want to Delete the Product, Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                  if (result == DialogResult.Yes)
                  {
                      dbfunction.getTable("delete from split_product where sp_id='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                      fetch_splittedproduct();
                  }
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
    }
}

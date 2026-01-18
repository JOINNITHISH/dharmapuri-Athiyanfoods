using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Genuine_WS.Sales
{
    public partial class sales_autobill : Form
    {
        public sales_autobill()
        {
            InitializeComponent();
            tabControl1.Appearance = TabAppearance.FlatButtons;
            tabControl1.ItemSize = new Size(0, 1);
            tabControl1.SizeMode = TabSizeMode.Fixed;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            fetch_report();
        }

        public void fetch_report()
        {
            try
            {
                string query = "select sa_uniqueno,sa_billno as BillNo,convert(varchar,sa_date,104) as Date,sa_customer as Customer,isnull(sum(sa_qty),0) as Qty,isnull(sum(sa_total),0) as Total,sa_generateby as GenerateBy from sales_autobill  where convert(varchar,sa_date,112) between '" +
                    Fdate.Value.ToString("yyyyMMdd") + "' and '" + Tdate.Value.ToString("yyyyMMdd") + "' group by sa_uniqueno,sa_billno,convert(varchar,sa_date,104),sa_customer order by convert(varchar,sa_date,104),sa_billno,sa_uniqueno,sa_customer,sa_generateby";
                DataTable dt = dbfunction.getTable(query);
                dataGridView2.DataSource = dt;
                dataGridView2.Columns["sa_uniqueno"].Visible = false;
                dataGridView2.Columns[0].Width = 50;
                dataGridView2.Columns[1].Width = 50;
            }
            catch { }
        }

        private void sales_autobill_Load(object sender, EventArgs e)
        {
            dbfunction.DGVStyle(dgvproducts, "2", "");
            dbfunction.DGVStyle_salgrid(dataGridView1, "2", "");
            dbfunction.DGVStyle_salgrid(dataGridView2, "1", "Resize");
            dataGridView2.ReadOnly = false;
            fetch_branch();
            fetch_report();
        }

        public void fetch_branch()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_Branch_subid '" + dbfunction.Branch + "'");
                cmb_branch_rpt.DataSource = dbfunction.dt_subbranch;
                cmb_branch_rpt.DisplayMember = "Branch_Code";
                cmb_branch_rpt.ValueMember = "Branch_ID";
                cmb_branch_rpt.SelectedIndex = 0;
            }
            catch { }
            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_Branch_subid '" + dbfunction.Branch + "'");
                cmb_Branch.DataSource = dbfunction.dt_subbranch;
                cmb_Branch.DisplayMember = "Branch_Code";
                cmb_Branch.ValueMember = "Branch_ID";
                cmb_Branch.SelectedIndex = 0;
            }
            catch { }
            
            try
            {
                DataTable dt = dbfunction.dt_party.Select("payStatus='S'").CopyToDataTable();
                cmb_Sup_Rpt.DataSource = dt;
                cmb_Sup_Rpt.DisplayMember = "Party";
                cmb_Sup_Rpt.ValueMember = "ID";
                cmb_Sup_Rpt.SelectedIndex = -1;
            }
            catch { }

            try
            {
                DataTable dt = dbfunction.dt_party.Select("payStatus='S'").CopyToDataTable();
                cmb_customer.DataSource = dt;
                cmb_customer.DisplayMember = "Party";
                cmb_customer.ValueMember = "ID";
                cmb_customer.SelectedIndex = -1;
            }
            catch { }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
            fetch_report();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ins();
        }

        int prod_id = 0;
        public void ins()
        {
            if (prod_id == 0)
            {
                txt_Product.Focus();
                MessageBox.Show("Enter Valid Product and Continue", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;            
            }
            if (txt_Qty.Text == "")
            {
                txt_Qty.Focus();
                MessageBox.Show("Enter Valid Quantity and Continue", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txt_Rate.Text == "")
            {
                txt_Rate.Focus();
                MessageBox.Show("Enter Valid Rate and Continue", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txt_UniqNo.Text == "")
            {
                fetch_uniqID();
            }
            using (SqlConnection con = new SqlConnection(dbfunction.connection))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("sp_insert_sales_autobill", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add parameters
                    cmd.Parameters.Add("@sa_uniqueno", SqlDbType.VarChar).Value = txt_UniqNo.Text;
                    cmd.Parameters.Add("@sa_billno", SqlDbType.VarChar).Value = txt_InvoiceNo.Text;
                    cmd.Parameters.Add("@sa_date", SqlDbType.DateTime).Value = inc_date.Value;
                    cmd.Parameters.Add("@sa_customer", SqlDbType.VarChar).Value = cmb_customer.Text;
                    cmd.Parameters.Add("@sa_cusid", SqlDbType.Int).Value = Convert.ToInt32(cmb_customer.SelectedValue.ToString());
                    cmd.Parameters.Add("@sa_prodid", SqlDbType.Int).Value = Convert.ToInt32(prod_id.ToString());
                    cmd.Parameters.Add("@sa_qty", SqlDbType.Decimal).Value = Convert.ToDecimal(txt_Qty.Text);
                    cmd.Parameters.Add("@sa_rate", SqlDbType.Decimal).Value = Convert.ToDecimal(txt_Rate.Text);
                    cmd.Parameters.Add("@sa_total", SqlDbType.Decimal).Value = Convert.ToDecimal(txt_Qty.Text) * Convert.ToDecimal(txt_Rate.Text);
                    cmd.Parameters.Add("@sa_uom", SqlDbType.VarChar).Value = cmb_size.Text;
                    cmd.Parameters.Add("@sa_billedby", SqlDbType.VarChar).Value = dbfunction.username;
                    cmd.Parameters.Add("@sa_branch", SqlDbType.VarChar).Value = cmb_Branch.SelectedValue.ToString();

                    cmd.ExecuteNonQuery();
                    cmd.Connection.Close();
                    MessageBox.Show("Sales record inserted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    clear();
                    fetch_rec();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Insert Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        public void calc()
        {
            try
            {
                tot = 0;
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    tot += decimal.Parse(dataGridView1.Rows[i].Cells["Total"].Value.ToString());
                }
                vinLabel5.Text = "BILL VALUE : " + tot.ToString("0.00");
            }
            catch { }
        }

        public void fetch_rec()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select sa_id,pm_name as Product,sa_qty as Qty,sa_rate as Rate,sa_total as Total from sales_autobill left outer join Product_Master on pm_id=sa_prodid where sa_uniqueno='" + txt_UniqNo.Text + "'");
                dataGridView1.DataSource = dt;
                dataGridView1.Columns[0].Width = 50;
                dataGridView1.Columns["sa_id"].Visible = false;
                calc();
            }
            catch { }
        }

        public void fetch_uniqID()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_uniqueno 'S','" + inc_date.Value.ToString("yyyyMMdd") + "'");
                DataTable dt = dbfunction.getTable("select 'SAL'+convert(varchar,'" + cmb_Branch.SelectedValue.ToString() + "')+convert(varchar,'" + accid.ToString() + "')+right('00'+convert(varchar,'" + dbfunction.userid + "'),2)+'/'+convert(varchar,isnull(max(convert(int,substring(sa_uniqueno,9,100))),0)+1),isnull(max(convert(int,sa_billno)),0)+1 from sales_autobill " +
                    "where left(sa_uniqueno,5)='SAL'+convert(varchar,'" + cmb_Branch.SelectedValue.ToString() + "')+convert(varchar,'" + accid.ToString() + "')");
                txt_UniqNo.Text = dt.Rows[0][0].ToString();
                txt_InvoiceNo.Text = dt.Rows[0][1].ToString();
            }
            catch { }
        }

        public void clear()
        {
            prod_id = 0;
            txt_Product.Text = "";
            txt_Qty.Text = "";
            txt_Rate.Text = "";
            txt_Product.Focus();
        }

        private void txt_Product_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txt_Product.Text == "" || txt_Product.Text == "+" || txt_Product.Text == "-")
                {
                    dgvproducts.Visible = false;
                }
                else
                {
                    dgvproducts.Visible = true;
                    dgvproducts.BringToFront();
                    fetch_product();
                }
            }
            catch { }
        }

        int searchid = 0;
        public void fetch_product()
        {
            try
            {
                if (dbfunction.dt_salproduct == null)
                {
                    load_product();
                }
                DataTable dt = dbfunction.dt_salproduct.Select("Product like '%" + txt_Product.Text + "%' or Brand  like '%" + txt_Product.Text + "%' or Code  like '%" +
                    txt_Product.Text + "%' or Barcode  like '" + txt_Product.Text + "%' or Prod  like '%" + txt_Product.Text + "%'").CopyToDataTable();
                dgvproducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                BindingSource bindingSource = new BindingSource();
                bindingSource.DataSource = dt;// dbfunction.dt_salproduct;
                dgvproducts.DataSource = bindingSource;
                dgvproducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
                //dgvproducts.DataSource = dbfunction.dt_salproduct;
                dgvproducts.Columns["ID"].Visible = false;
                dgvproducts.Columns["ostock"].Visible = false;
                dgvproducts.Columns["SNo"].Visible = false;
                dgvproducts.Columns["pm_UOM"].Visible = false;
                dgvproducts.Columns["pm_pcuom"].Visible = false;
                dgvproducts.Columns["RateType"].Visible = false;
                dgvproducts.Columns["Product"].Width = 250;
                dgvproducts.Columns["Prod"].Visible = false;
                dgvproducts.Columns["PRate"].Visible = false;
                dgvproducts.Columns["pm_TName"].Visible = false;
                dgvproducts.Columns["GID"].Visible = false;
                dgvproducts.Columns["GDID"].Visible = false;
                dgvproducts.Columns["Brand"].Visible = false;
                dgvproducts.Columns["Purcode"].Visible = false;
                dgvproducts.Columns["Stock"].Visible = false;
                dgvproducts.Columns["PC Stock"].Visible = false;
                dgvproducts.Columns["Status"].Visible = false;
                this.dgvproducts.Columns["Box Stock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                this.dgvproducts.Columns["PCS Stock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                //dgvproducts.Columns["PC Stock"].Visible = false;
                //dgvproducts.Columns["GoDown"].Visible = false;
                dgvproducts.Columns["GST%"].Visible = false;
                dgvproducts.Columns["PCS"].Visible = false;
            }
            catch
            {
                dgvproducts.Visible = false;
                dgvproducts.DataSource = "";
            }
        }

        int accid = 1;
        public void load_product()
        {
            string type = "";
            try
            {
                type = cmb_type.SelectedValue.ToString();
            }
            catch { }
            dbfunction.load_salprod(type.ToString(), cmb_Branch.SelectedValue.ToString(), inc_date.Value.ToString("yyyyMMdd"), accid.ToString());
            //fetch_product();
        }

        public static bool search_cus;
        private void cmb_customer_SelectedValueChanged(object sender, EventArgs e)
        {
           
        }

        private void txt_Product_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    if (txt_Product.Text != "")
                    {
                        enterid = 0;
                        if ((dgvproducts.Rows.Count) > 0)
                        {
                            Get_prod();
                        }
                        else
                        {
                            {
                                MessageBox.Show("Wrong Code or Product Name, Please Enter Product Name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                txt_Product.Focus();
                            }
                        }
                        dgvproducts.Visible = false;
                    }
                    else
                    {
                        if (enterid >= 2)
                        {
                            enterid = 0;
                        }
                        enterid += 1;
                        if (enterid == 2)
                        {
                            Sales_View.Focus();
                        }
                    }
                }
                catch (Exception xe)
                {
                    Get_prod();
                }
            }
            if (e.KeyCode == Keys.Down)
            {
                try
                {
                    if (dgvproducts.Rows.Count >= 1)
                    {
                        dgvproducts.CurrentCell = dgvproducts.Rows[dgvproducts.SelectedRows[0].Index + 1].Cells[3];
                    }
                }
                catch (Exception ex)
                { }
            }
            if (e.KeyCode == Keys.Up)
            {
                try
                {
                    if (dgvproducts.Rows.Count >= 1)
                    {
                        dgvproducts.CurrentCell = dgvproducts.Rows[dgvproducts.SelectedRows[0].Index - 1].Cells[3];
                    }
                }
                catch (Exception ex)
                { }
            }
        }
        int enterid = 0;
        int row_indexs = 0;
        public void Get_prod()
        {
            try
            {
                //rowindex=int.Parse(dgvproducts.Rows[])
                try
                {
                    row_indexs = int.Parse(dgvproducts.SelectedRows[0].Cells["SNo"].Value.ToString());//dgvproducts.SelectedRows[0].Index;
                }
                catch { }
                prod_id = int.Parse(dgvproducts.SelectedRows[0].Cells["ID"].Value.ToString());
                txt_Rate.Text = (decimal.Parse(dgvproducts.SelectedRows[0].Cells["Price"].Value.ToString())).ToString();
                txt_Rate.Text = (dgvproducts.SelectedRows[0].Cells["Price"].Value.ToString());
                txt_code.Text = dgvproducts.SelectedRows[0].Cells["Barcode"].Value.ToString();
                txt_Product.Text = dgvproducts.SelectedRows[0].Cells["Product"].Value.ToString();
                try
                {
                    DataTable dpcs = dbfunction.dt_fetchpieces.Select("id='" + prod_id.ToString() + "'").CopyToDataTable();
                    cmb_size.DataSource = dpcs;
                    cmb_size.DisplayMember = "uom";
                    cmb_size.ValueMember = "pcs";
                    cmb_size.SelectedIndex = 0;
                    if (dpcs.Rows.Count <= 1)
                    {
                        cmb_size.Focus();
                    }
                }
                catch { }
            }
            catch (Exception ex)
            {
                // txtproduct.Focus();
            }
        }

        private void cmb_customer_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = dbfunction.dt_fetchparty.Select("Cus_ID='" + cmb_customer.SelectedValue.ToString() + "'").CopyToDataTable();//dbfunction.getTable("select * from customer_master where cus_id='" + cusid.ToString() + "'");
                if (dt.Rows.Count > 0)
                {
                    search_cus = false;
                    try
                    {
                        cmb_type.SelectedValue = dt.Rows[0]["cus_type"].ToString();
                    }
                    catch { }
                }
            }
            catch { }
        }

        private void txt_Qty_Enter(object sender, EventArgs e)
        {
            if (prod_id == 0)
            {
                txt_Product.Focus();
            }
        }

        private void sales_autobill_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    if (dataGridView2.Rows[e.RowIndex].Cells["GenerateBy"].Value.ToString() == "")
                    {
                        DataTable dt = dbfunction.getTable("select * from sales_autobill where sa_uniqueno='" + dataGridView2.Rows[e.RowIndex].Cells["sa_uniqueno"].Value.ToString() + "'");
                        if (dt.Rows.Count > 0)
                        {
                            txt_UniqNo.Text = dt.Rows[0]["sa_uniqueno"].ToString();
                            txt_InvoiceNo.Text = dt.Rows[0]["sa_billno"].ToString();
                            inc_date.Value = DateTime.Parse(dt.Rows[0]["sa_date"].ToString());
                            cmb_customer.Text = dt.Rows[0]["sa_customer"].ToString();
                            cmb_Branch.SelectedValue = int.Parse(dt.Rows[0]["sa_branch"].ToString());
                            fetch_rec();
                            tabControl1.SelectedIndex = 1;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Sorry Bill Amount Already Generated");
                    }
                }
            }
            catch { }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            new_bill();
        }

        public void new_bill()
        {
            clear();
            txt_UniqNo.Text = "";
            txt_InvoiceNo.Text = "";
            cmb_customer.Enabled = true;
            cmb_Branch.Enabled = true;
            cmb_customer.Text = "";
            cmb_customer.Focus();
            fetch_rec();
            fetch_report();
            tabControl1.SelectedIndex = 0;
        }

        decimal tot = 0m;
        private void Sales_View_Click(object sender, EventArgs e)
        {
            generate_bill(inc_date.Value.ToString("yyyyMMdd"), cmb_Branch.SelectedValue.ToString(), cmb_customer.SelectedValue.ToString(), tot.ToString(), txt_UniqNo.Text);
            new_bill();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Do You Want to Delete Name Details Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (result == DialogResult.Yes)
                {
                    dbfunction.getTable("delete from sales_autobill where sa_id='" + dataGridView1.Rows[e.RowIndex].Cells["sa_id"].Value.ToString() + "'");
                    fetch_rec();
                }
            }
            catch { }
        }

        public void generate_bill(string date,string branch,string cusid,string  target,string uniqno)
        {
            DialogResult result = MessageBox.Show("Do You Want to Generate bill for Customer Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (result == DialogResult.Yes)
            {
                string query = "pr_generate_autobills '" + date + "','" + branch.ToString() + "','" + cusid.ToString() + "','" + target + "','" + uniqno + "','"+dbfunction.username+"'";
                dbfunction.getTable(query);
                MessageBox.Show("Bill Generated Successfully", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                fetch_report();
            }
        }
    }
}

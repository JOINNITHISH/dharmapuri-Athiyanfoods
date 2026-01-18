using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.sales
{
    public partial class Adjustments : Form
    {
        public Adjustments()
        {
            InitializeComponent();
        }

        private void Adjustments_Load(object sender, EventArgs e)
        {
            dbfunction.DGVStyle(dgvStock, "", "");
            dbfunction.DGVStyle(dataGridView1, "", "");
            load_combo();
            radioButton2.Checked = true;
            load = true;
            fetch_uniqno();
            fetch_stock();
            fetch_stockAdj();
        }
        public bool load;

        public void load_combo()
        {
            try
            {
                cmb_branch.DataSource = dbfunction.dt_subbranch.Select("Branch_Status='A'").CopyToDataTable();
                cmb_branch.DisplayMember = "Branch_Code";
                cmb_branch.ValueMember = "Branch_id";
                cmb_branch.SelectedIndex = 0;
            }
            catch { }

            try
            {
                cmb_godown.DataSource = dbfunction.dt_godown.Select("Status='A'").CopyToDataTable();
                cmb_godown.DisplayMember = "Name";
                cmb_godown.ValueMember = "ID";
                cmb_godown.SelectedIndex = 0;
            }
            catch { }
            
            try
            {
                cmb_billtype.DataSource = dbfunction.dt_Ref.Select("Group='Bill Type'").CopyToDataTable();
                cmb_billtype.DisplayMember = "Name";
                cmb_billtype.ValueMember = "Code";
                cmb_billtype.SelectedIndex = 0;
            }
            catch { }
        }

        string status = "";
        public void fetch_stock()
        {
            try
            {
                if (load)
                {
                    try
                    {
                        DataTable dt = dbfunction.getTable("pr_fetch_stockproduct '" + status.ToString() + "','" + dbfunction.Branch + "','" + cmb_branch.SelectedValue.ToString() + "','" +
                            cmb_billtype.SelectedValue.ToString() + "','" + cmb_godown.SelectedValue.ToString() + "'");
                        dgvStock.DataSource = dt;
                        dgvStock.Columns[0].Visible = false;
                        dgvStock.Columns["Brand"].Visible = false;
                        dgvStock.Columns["pcs"].Visible = false;
                        dgvStock.Columns["Price"].Visible = false;
                        dgvStock.Columns["Stock"].Visible = false;
                        dgvStock.Columns["Status"].Visible = false;
                        dgvStock.Columns["PC Stock"].Visible = false;
                        dgvStock.Columns["GST%"].Visible = false;
                        dgvStock.Columns["Product"].Width = 200;
                        this.dgvStock.Columns["Box Stock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        this.dgvStock.Columns["PCS Stock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                    catch { }
                   
                }
            }
            catch { }
        }

        public void fetch_stockAdj()
        {
            try
            {
                if (load)
                {
                    try
                    {
                        DataTable dt = dbfunction.getTable("select STK_Recid as ID,pm_name as Product,convert(varchar,isnull(sum(STK_QtyIN+STK_QtyOut),0))+' '+stk_size as Qty,stk_serialno as SerialNo from Stock_Table left outer join Product_Master on pm_id=STK_Prodid where STK_TStatus='A' and STK_Branch='" +
                            cmb_branch.SelectedValue.ToString() + "' and STK_GoDown='" + cmb_godown.SelectedValue.ToString() + "' and STK_Acc='" + cmb_billtype.SelectedValue.ToString() + "' and (case when STK_QtyIN>0 then 'I' else 'O' end)='" + status.ToString()
                            + "' and convert(varchar,stk_date,112)='" + inc_date.Value.ToString("yyyyMMdd") + "' group by STK_Recid,pm_name,stk_size,stk_serialno order by stk_recid asc");
                        dataGridView1.DataSource = dt;
                        dataGridView1.Columns[0].Width = 60;
                        dataGridView1.Columns[1].Visible = false;
                        //dataGridView1.Columns[2].Width = 200;
                    }
                    catch { }
                }
            }
            catch { }
        }

        int prodid = 0;
        decimal  pcs = 0m;
        string serialno = "";
        private void txtproduct_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Down)
                {
                    if (dgvStock.Rows.Count >= 1)
                    {
                        dgvStock.CurrentCell = dgvStock.Rows[dgvStock.SelectedRows[0].Index + 1].Cells[2];
                    }
                }
                if (e.KeyCode == Keys.Up)
                {
                    if (dgvStock.Rows.Count >= 1)
                    {
                        dgvStock.CurrentCell = dgvStock.Rows[dgvStock.SelectedRows[0].Index - 1].Cells[2];
                    }
                }
                if (e.KeyCode == Keys.Enter)
                {
                    prodid = int.Parse(dgvStock.SelectedRows[0].Cells["pm_id"].Value.ToString());
                    stk_bag.Text = dgvStock.SelectedRows[0].Cells["Stock"].Value.ToString();
                    stk_pcs.Text = dgvStock.SelectedRows[0].Cells["PC Stock"].Value.ToString();
                    pcs = decimal.Parse(dgvStock.SelectedRows[0].Cells["pcs"].Value.ToString());
                    serialno = dgvStock.SelectedRows[0].Cells["SerialNo"].Value.ToString();
                    txtproduct.Text = dgvStock.SelectedRows[0].Cells["Product"].Value.ToString();
                    try
                    {
                        cmb_size.DataSource = dbfunction.dt_fetchpieces.Select("id='" + prodid.ToString() + "'").CopyToDataTable();
                        cmb_size.DisplayMember = "uom";
                        cmb_size.ValueMember = "pcs";
                        cmb_size.SelectedIndex = 0;
                    }
                    catch { }
                }
            }
            catch { }
        }
        decimal Qty = 0m;

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (radioButton2.Checked == true)
                {
                    Common.stock_table.ins_dc(int.Parse(cmb_branch.SelectedValue.ToString()), prodid, decimal.Parse(txt_Qty.Text), inc_date.Value.ToString("yyyyMMdd"),
                        txt_uniquno.Text, 0, "A", "0", 0, int.Parse(cmb_godown.SelectedValue.ToString()), 0, decimal.Parse(cmb_size.SelectedValue.ToString()), txt_uniquno.Text, cmb_size.Text,serialno.ToString(),0,"");
                }
                else
                {
                    DataTable dbarcode = dbfunction.getTable("select isnull(max(convert(int,substring(stk_barcode,8,100))),0)+1 from stock_table " +
                        "where left(stk_barcode,7)='A'+right(convert(Varchar,getdate(),112),6)");
                    string barcode = 'A'+DateTime.Now.ToString("yyMMdd")+dbarcode.Rows[0][0].ToString();
                    Common.stock_table.ins_stock(prodid.ToString(), "A", txt_Qty.Text, cmb_size.SelectedValue.ToString(),inc_date.Value.ToString("yyyyMMdd"), 
                        cmb_godown.SelectedValue.ToString(), cmb_billtype.SelectedValue.ToString(), cmb_branch.SelectedValue.ToString(), "0",
                        barcode, barcode, cmb_size.Text, barcode,"0");

                }
                //dbfunction.getTable("pr_insert_stock_adjustment '0','" + prodid.ToString() + "','" + txt_Qty.Text + "','" + dateTimePicker1.Value.ToString("yyyyMMdd") + "','" + dbfunction.Branch + "','" + dbfunction.userid + "','" + status.ToString() + "'");
                prodid = 0;
                txt_Qty.Text = "";
                txtproduct.Focus();
                fetch_stockAdj();
                fetch_stock();
                txtproduct.Text = "";
            }
            catch { }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    DialogResult result = MessageBox.Show("Do You Want To Delete Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("delete from stock_table where stk_recid='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        fetch_stockAdj();
                        fetch_stock();
                    }
                }
            }
            catch { }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (radioButton1.Checked == true)
                {
                    status = "I";
                }
                if (radioButton2.Checked == true)
                {
                    status = "O";
                }
                fetch_stock();
                fetch_stockAdj();
            }
            catch { }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Adjustments_KeyDown(object sender, KeyEventArgs e)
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
                if (txtproduct.Text == "")
                {
                    (dgvStock.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                else
                {
                    (dgvStock.DataSource as DataTable).DefaultView.RowFilter = "[Product] like '%" + txtproduct.Text + "%' or Code like '" + txtproduct.Text + "' or SerialNo like '" + txtproduct.Text + "%'";
                }
            }
            catch { }
        }

        private void inc_date_ValueChanged(object sender, EventArgs e)
        {
            fetch_stockAdj();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txt_Qty_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (status == "O")
                {
                    decimal qty=0m;
                    qty = decimal.Parse(stk_bag.Text);
                    if (decimal.Parse(cmb_size.SelectedValue.ToString()) > 1)
                    {
                        qty = decimal.Parse(stk_pcs.Text) + (qty*pcs);
                    }
                    if (decimal.Parse(txt_Qty.Text) > qty)
                    {
                        MessageBox.Show("Please Enter Valid Stock Qty", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txt_Qty.Text = "";
                        txt_Qty.Focus();
                    }
                }
            }
            catch { }
        }

        private void cmb_branch_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_stock();
            fetch_uniqno();
        }
        public void fetch_uniqno()
        {
            if (load)
            {
                DataTable dt = dbfunction.getTable("select 'ADJ'+convert(varchar,'" + cmb_branch.SelectedValue.ToString() + "')+right('00'+convert(varchar,'" + dbfunction.userid
                    + "'),2)+'/'+convert(varchar,isnull(max(substring(stk_uniqid,8,100)),0)+1) from Stock_Table where STK_TStatus='A' and STK_Branch='" + cmb_branch.SelectedValue.ToString() + "'");
                txt_uniquno.Text = dt.Rows[0][0].ToString();
            }
        }

        private void panel18_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

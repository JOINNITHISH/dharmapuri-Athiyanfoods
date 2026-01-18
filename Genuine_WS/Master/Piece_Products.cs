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
    public partial class Piece_Products : Form
    {
        public Piece_Products()
        {
            InitializeComponent();
        }

        public int prodid = 0;
        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                dbfunction.getTable("pr_insert_Piece_Products '" + id.ToString() + "','" + prodid.ToString() + "','" + txt_uom.Text + "','" + txt_pcs.Text
                    + "','" + txt_price.Text + "','" + dbfunction.userid + "'");
                fetch_data();
                dbfunction.load_pieceproduct();
                id = 0;
                clear();
            }
            catch { }
        }

        public void clear()
        {
            id = 0;
            txt_uom.Text = "";
            txt_pcs.Text = "";
            txt_price.Text="";
            txt_uom.Focus();
        }

        public void fetch_data()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select pp_id as ID,pm_name as Product,pp_uom as UOM,pp_pcs as NoofQty,pp_price as Price "+
                    "from piece_products left outer join Product_Master on pm_id=PP_Prodid where PP_Status='A' and pp_prodid='"+prodid.ToString()+"'");
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["ID"].Visible = false;
                dataGridView1.Columns[0].Width = 50;
                dataGridView1.Columns[1].Width = 50;
            }
            catch { }
        }

        private void Piece_Products_Load(object sender, EventArgs e)
        {
            fetch_data();
        }

        int id = 0;
       
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    id = int.Parse(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString());
                    txt_uom.Text = dataGridView1.Rows[e.RowIndex].Cells["UOM"].Value.ToString();
                    txt_pcs.Text = dataGridView1.Rows[e.RowIndex].Cells["NoofQty"].Value.ToString();
                    txt_price.Text = dataGridView1.Rows[e.RowIndex].Cells["Price"].Value.ToString();
                }
                if (e.ColumnIndex == 1)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Delete Product Details Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("update Piece_Products set PP_Status='D' where PP_ID='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        fetch_data();
                    }
                }
            }
            catch { }
        }
    }
}

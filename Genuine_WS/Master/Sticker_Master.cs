using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
//using ELGI_ULTRA;

namespace Genuine_WS.Settings
{
    public partial class Sticker_Master : Form
    {
        private const int cs_shadow = 0x00020000;
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= cs_shadow;
                return cp;
            }
        }
        public Sticker_Master()
        {
            InitializeComponent();
        }
        int id = 0;
        void clear()
        {
            id = 0;
            txt_Address.Text = "";
            txt_name.Text = "";
            cmb_branch.Text = "";
            txt_Location.Text = "";
            txt_name.Focus();
        }
        string status = "";
        void fetch_suppliers()
        {
            try
            {
                if (radioButton1.Checked == true)
                {
                    status = "A";
                }
                if (radioButton2.Checked == true)
                {
                    status = "D";
                }
                DataTable dt =  dbfunction.getTable("pr_fetch_sticker_master '" + status.ToString() + "'");
                dataGridView1.DataSource = dt;
                dataGridView1.Columns[0].Width = 50;
                dataGridView1.Columns[1].Width = 50;
                dataGridView1.Columns[2].Width = 80;
                dataGridView1.Columns[3].Visible = false;
                dataGridView1.Columns["Location"].Width = 300;

                if (radioButton1.Checked == true)
                {
                    dataGridView1.Columns[0].Visible = true;
                    dataGridView1.Columns[1].Visible = true;
                    dataGridView1.Columns[2].Visible = false;
                }
                if (radioButton2.Checked == true)
                {
                    dataGridView1.Columns[0].Visible = false;
                    dataGridView1.Columns[1].Visible = false;
                    dataGridView1.Columns[2].Visible = true;
                }
            }
            catch { }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                dbfunction.getTable("pr_insert_sticker_master '" + id.ToString() + "','" + txt_name.Text + "','" + txt_Address.Text + "','" + txt_Location.Text + "'");
                if (id == 0)
                {
                    MessageBox.Show(txt_name.Text + " Saved Sucessfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(txt_name.Text + " Updated Sucessfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                clear();
                fetch_suppliers();
                
            }
            catch { }
        }

        private void Supplier_Master_Load(object sender, EventArgs e)
        {
            try
            {
                radioButton1.Checked = true;
                fetch_rights();
                fetch_Branch();
                getbackcolor();
                DataTable dt = dbfunction.getTable("pr_fetch_Rights_Assigned_button '" + dbfunction.rights + "','U'");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i]["Menu_Name"].ToString() == "USER_EDIT")
                    {
                        dataGridView1.Columns[0].Visible = false;
                    }
                    if (dt.Rows[i]["Menu_Name"].ToString() == "USER_DELETE")
                    {
                        dataGridView1.Columns[1].Visible = false;
                    }
                }
            }
            catch { }
            //fetch_suppliers();
        }

        public void fetch_Branch()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from cmp_mst");
                cmb_branch.DataSource = dt;
                cmb_branch.DisplayMember = "CMP_NAME";
                cmb_branch.ValueMember = "cmp_id";
                cmb_branch.SelectedIndex = -1;
            }
            catch { }
        }

        public void fetch_rights()
        {
            //try
            //{
            //    DataTable dt = dbfunction.getTable("select * from rightsmaster where rm_status='A'");
            //    cmb_rights.DataSource = dt;
            //    cmb_rights.DisplayMember = "RM_Rights";
            //    cmb_rights.ValueMember = "RM_ID";
            //    cmb_rights.SelectedIndex = -1;
            //}
            //catch { }
        }

        private void getbackcolor()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from colors");
                if (dt.Rows.Count > 0)
                {
                    try
                    {
                        this.BackColor = Color.FromArgb(Convert.ToInt32(dt.Rows[0]["BG_Color"].ToString(), 16));
                    }
                    catch
                    {
                        this.BackColor = Color.FromName(dt.Rows[0]["BG_Color"].ToString());
                    }
                    try
                    {
                        dataGridView1.BackgroundColor = Color.FromArgb(Convert.ToInt32(dt.Rows[0]["Grid_color"].ToString(), 16));
                    }
                    catch
                    {
                        dataGridView1.BackgroundColor = Color.FromName(dt.Rows[0]["Grid_color"].ToString());
                    }
                }
            }
            catch { }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                try
                {
                    //MessageBox.Show("" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString());
                    id = int.Parse(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString());
                    txt_name.Text = dataGridView1.Rows[e.RowIndex].Cells["Sticker Name"].Value.ToString();
                    // sup_address.Text = dataGridView1.Rows[e.RowIndex].Cells["Password"].Value.ToString();
                    txt_Address.Text = dataGridView1.Rows[e.RowIndex].Cells["Counts"].Value.ToString();
                    //textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["CstNo"].Value.ToString();
                    //cmb_rights.Text = dataGridView1.Rows[e.RowIndex].Cells["Rights"].Value.ToString();
                    txt_Location.Text = dataGridView1.Rows[e.RowIndex].Cells["Location"].Value.ToString();
                }
                catch { }
            }
            if (e.ColumnIndex == 1)
            {
                try
                {
                    DialogResult result = MessageBox.Show("Do You Want to Delete Sticker Name Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        DataTable dt = dbfunction.getTable("update sticker_master set ST_Status='D' where ST_ID='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        fetch_suppliers();
                    }
                }
                catch { }
            }
            if (e.ColumnIndex == 2)
            {
                try
                {
                    DialogResult result = MessageBox.Show("Do You Want to Re-Active Sticker Name Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        DataTable dt = dbfunction.getTable("update sticker_master set ST_Status='A' where ST_ID='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        fetch_suppliers();
                    }
                }
                catch { }
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Supplier_Master_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawRectangle(new Pen(Color.Black, 5), this.DisplayRectangle);
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void User_Master_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            fetch_suppliers();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //dbfunction.getTable("update user_master set LG_LoginStatus='C'");
            //MessageBox.Show("All Login Status Cleared Successfully", "Log Files", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            using (SolidBrush b = new SolidBrush(dataGridView1.RowHeadersDefaultCellStyle.ForeColor))
            {
                e.Graphics.DrawString((e.RowIndex + 1).ToString(), e.InheritedRowStyle.Font, b, e.RowBounds.Location.X + 10, e.RowBounds.Location.Y + 4);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenFileDialog openfiledgl = new OpenFileDialog();
            openfiledgl.Title = "Browse PRN File";
            if (openfiledgl.ShowDialog() == DialogResult.OK)
            {
                txt_Location.Text = openfiledgl.FileName;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

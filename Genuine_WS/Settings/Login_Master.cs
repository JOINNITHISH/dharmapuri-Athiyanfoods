using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.Settings
{
    public partial class User_Master : Form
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
        public User_Master()
        {
           InitializeComponent();
        }
        int id = 0;
        void clear()
        {
            id = 0;
            txt_password.Text = "";
            txt_name.Text = "";
            cmb_branch.Text = "";
            cmb_rights.Text = "";
            txt_AccPWD.Text = "";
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
                DataTable dt = dbfunction.getTable("pr_fetch_usermst '" + status.ToString() + "','" + dbfunction.Branch + "'");
                dataGridView1.DataSource = dt;
                dataGridView1.Columns[0].Width = 50;
                dataGridView1.Columns[1].Width = 50;
                dataGridView1.Columns[2].Width = 80;
                dataGridView1.Columns[3].Visible = false;
                dataGridView1.Columns["AC_Password"].Visible = false;
                dataGridView1.Columns["Password"].Visible = false;
                //dataGridView1.Columns[3].Width = 300;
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
                //if (id == 0)
                //{
                //    //dbfunction.getTable("insert into user_mst values ( '" + sup_name.Text + "','" + sup_phone.Text + "','" + cbtype.Text + "'");
                //}
                //else
                //{
                //    dbfunction.getTable("update user_mst set username='" + sup_name.Text + "',password='" + sup_phone.Text + "',rights='" + cbtype.Text + "' where useriid='"+id+"'");
                //}
                dbfunction.getTable("pr_insert_usermst '" + id.ToString() + "','" + txt_name.Text + "','" + txt_password.Text + "','" + cmb_rights.SelectedValue.ToString() + "','" + cmb_branch.SelectedValue.ToString() + "','" + txt_AccPWD.Text + "','" + dbfunction.Branch + "'");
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
            radioButton1.Checked = true;
            fetch_rights();
            fetch_Branch();
            getbackcolor();
            //fetch_suppliers();
        }

        public void fetch_Branch()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("select * from branch_master where branch_Status='A'");
                cmb_branch.DataSource = dbfunction.dt_branch;
                cmb_branch.DisplayMember = "branch_Code";
                cmb_branch.ValueMember = "branch_ID";
                cmb_branch.SelectedIndex = -1;
            }
            catch { }
        }

        public void fetch_rights()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from rightsmaster where rm_status='A'");
                cmb_rights.DataSource = dt;
                cmb_rights.DisplayMember = "RM_Rights";
                cmb_rights.ValueMember = "RM_ID";
                cmb_rights.SelectedIndex = -1;
            }
            catch { }
        }

        private void getbackcolor()
        {
            try
            {
                this.BackColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["BG_Color"].ToString());
            }
            catch { }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                try
                {
                    id = int.Parse(dataGridView1.Rows[e.RowIndex].Cells["useriid"].Value.ToString());
                    txt_name.Text = dataGridView1.Rows[e.RowIndex].Cells["User_Name"].Value.ToString();
                   // sup_address.Text = dataGridView1.Rows[e.RowIndex].Cells["Password"].Value.ToString();
                    txt_password.Text = dataGridView1.Rows[e.RowIndex].Cells["Password"].Value.ToString();
                    //textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["CstNo"].Value.ToString();
                    cmb_rights.Text = dataGridView1.Rows[e.RowIndex].Cells["Rights"].Value.ToString();
                    cmb_branch.Text = dataGridView1.Rows[e.RowIndex].Cells["Branch"].Value.ToString();
                    txt_AccPWD.Text = dataGridView1.Rows[e.RowIndex].Cells["AC_Password"].Value.ToString();
                }
                catch { }
            }
            if (e.ColumnIndex == 1)
            {
                try
                {
                    DialogResult result = MessageBox.Show("Do You Want to Delete User Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        DataTable dt = dbfunction.getTable("delete from user_mst where useriid='" + dataGridView1.Rows[e.RowIndex].Cells["useriid"].Value.ToString() + "'");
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
            //e.Graphics.DrawRectangle(new Pen(Color.Black, 5), this.DisplayRectangle);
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

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            //if (checkBox1.Checked == true)
            //{
            //    txt_password.PasswordChar = '*';
            //}
            //else
            //{
            //    txt_password.PasswordChar = '';
            //}
        }
    }
}

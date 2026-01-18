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
    public partial class Rights_Master : Form
    {
        public Rights_Master()
        {
            InitializeComponent();
            dbfunction.DGVStyle(dataGridView1, "2", "");
            dbfunction.DGVStyle(dataGridView2, "2", "");
            dbfunction.DGVStyle(dataGridView4, "2", "");
            tabControl1.Appearance = TabAppearance.FlatButtons;
            tabControl1.ItemSize = new Size(0, 1);
            tabControl1.SizeMode = TabSizeMode.Fixed;
        }

        private void Rights_Master_Load(object sender, EventArgs e)
        {
            dataGridView2.ReadOnly = false;
            getbackcolor();
            fetch_rightsMaster();
            fetch_menus();
            fetch_module();
        }

        public void fetch_module()
        {
            try
            {
                DataTable dt = dbfunction.SelectDistinct(dmenu, "Module");
                cmb_module.DataSource = dt;
                cmb_module.DisplayMember = "Module";
                cmb_module.ValueMember = "Module";
                cmb_module.SelectedIndex = 0;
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

        int RightsID = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                dbfunction.getTable("pr_insert_rights_master '" + RightsID.ToString() + "','" + txt_rights.Text + "'");
                MessageBox.Show("Rights Name Saved Successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                fetch_rightsMaster();
                txt_rights.Text = "";
                txt_rights.Focus();
                RightsID = 0;
            }
            catch { }
        }

        DataTable dright = new DataTable();
        public void fetch_rightsMaster()
        {
            try
            {
                dright = dbfunction.getTable("select RM_ID as ID,RM_Rights as Rights from RightsMaster where RM_Status='A'");
                dataGridView1.DataSource = dright;
                dataGridView1.Columns["ID"].Visible = false;
                dataGridView1.Columns[0].Width = 80;
                dataGridView1.Columns[1].Width = 80;
            }
            catch { }
            try
            {
                cmb_rights.DataSource = dright;
                cmb_rights.DisplayMember = "Rights";
                cmb_rights.ValueMember = "ID";
                cmb_rights.SelectedIndex = 0;
            }
            catch { }
        }

        DataTable dmenu = new DataTable();
        public void fetch_menus()
        {
            try
            {
                dmenu = dbfunction.getTable("select id,Menu,Menu_Name as MenuName,Module,(case when Menu_Type='WS' then 'Wholesales' else 'Production' end) as MenuType," +
                    "(case when Menu_Status='M' then 'Menu' else 'Button' end) as Type,Menu_Order as MenuOrder,ParentID from MenuMaster m2 where Status='A'");
                dataGridView4.DataSource = dmenu;
                dataGridView4.Columns["id"].Visible = false;
                dataGridView4.Columns["Menu"].Visible = false;
                dataGridView4.Columns["ParentID"].Visible = false;
                dataGridView4.Columns[0].Width = 80;
                dataGridView4.Columns[1].Width = 80;
            }
            catch { }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    txt_rights.Text = dataGridView1.Rows[e.RowIndex].Cells["Rights"].Value.ToString();
                    RightsID = int.Parse(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString());
                    txt_rights.Focus();
                }
                if (e.ColumnIndex == 1)
                {
                    if (dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() == "1")
                    {
                        MessageBox.Show("Sorry Admin Rights Cannot be Deleted", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    DialogResult result = MessageBox.Show("Do You Want to Delete User Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("update rightsmaster set rm_status='D' where RM_ID='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        fetch_rightsMaster();
                    }
                }
            }
            catch { }
        }

        private void label3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmb_rights_SelectedIndexChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    DataTable dt = dbfunction.getTable("pr_fetch_Rights_Assign '" + cmb_rights.SelectedValue.ToString() + "','M'");
            //    dataGridView2.DataSource = dt;
            //    dataGridView2.Columns["ID"].Visible = false;
            //    dataGridView2.Columns["MenuID"].Visible = false;
            //    for (int i = 0; i < dt.Rows.Count; i++)
            //    {
            //        if (dataGridView2.Rows[i].Cells["ID"].Value.ToString()!="0")
            //        {
            //            dataGridView2.Rows[i].Cells["Select"].Value = "1";
            //        }
            //    }
            //}
            //catch { }

            //try
            //{
            //    DataTable dt = dbfunction.getTable("pr_fetch_Rights_Assign '" + cmb_rights.SelectedValue.ToString() + "','B'");
            //    dataGridView3.DataSource = dt;
            //    dataGridView3.Columns["ID"].Visible = false;
            //    dataGridView3.Columns["MenuID"].Visible = false;
            //    for (int i = 0; i < dt.Rows.Count; i++)
            //    {
            //        if (dataGridView3.Rows[i].Cells["ID"].Value.ToString() != "0")
            //        {
            //            dataGridView3.Rows[i].Cells["Select1"].Value = "1";
            //        }
            //    }
            //}
            //catch { }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                dbfunction.getTable("delete from Rights_assign where RA_Rights='" + cmb_rights.SelectedValue.ToString() + "' and RA_Module='" + cmb_module.Text + "'");
                for (int i = 0; i < dataGridView2.Rows.Count ; i++)
                {
                    try
                    {
                        if (dataGridView2.Rows[i].Cells["Select"].Value.ToString() == "1")
                        {
                            dbfunction.getTable("pr_insert_Rights_Assign '" + cmb_rights.SelectedValue.ToString() + "','" +
                                dataGridView2.Rows[i].Cells["MenuID"].Value.ToString() + "','" + cmb_module.Text + "'");
                        }
                    }
                    catch { }
                }
                //for (int i = 0; i < dataGridView3.Rows.Count - 1; i++)
                //{
                //    try
                //    {
                //        if (dataGridView3.Rows[i].Cells["Select1"].Value.ToString() == "1")
                //        {
                //            dbfunction.getTable("pr_insert_Rights_Assign '" + cmb_rights.SelectedValue.ToString() + "','" + dataGridView3.Rows[i].Cells["MenuID"].Value.ToString() + "'");
                //        }
                //    }
                //    catch { }
                //}
                MessageBox.Show("Rights Assigned Successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch { }
        }

        private void Rights_Master_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
            //this.Close();
        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }

        private void cmb_rights_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                string query = "select ID as MenuID,Menu_Name,(case when Menu_Status='M' then 'Menu' else 'Button' end) as Type,isnull(RA_ID,0) as ID from menumaster left outer join Rights_assign on id=RA_MenuID and RA_Rights='" +
                    cmb_rights.SelectedValue.ToString() + "' where Status='A' and Module='" + cmb_module.Text + "'";
                DataTable dt = dbfunction.getTable(query);
                dataGridView2.DataSource = dt;
                dataGridView2.Columns["ID"].Visible = false;
                dataGridView2.Columns["MenuID"].Visible = false;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dataGridView2.Rows[i].Cells["ID"].Value.ToString() != "0")
                    {
                        dataGridView2.Rows[i].Cells["Select"].Value = "1";
                    }
                }
            }
            catch { }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 2;
        }

        private void txt_rights_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string query = "";
                if (Menu_Name.Text != "")
                {
                    query = "MenuName like '" + Menu_Name.Text + "%'";
                }
                (dataGridView4.DataSource as DataTable).DefaultView.RowFilter = query;
            }
            catch { }
        }

        private void dataGridView4_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    Menu_Name.Text = dataGridView4.Rows[e.RowIndex].Cells["MenuName"].Value.ToString();
                    Menu_Order.Text = dataGridView4.Rows[e.RowIndex].Cells["MenuOrder"].Value.ToString();
                    id = int.Parse(dataGridView4.Rows[e.RowIndex].Cells["id"].Value.ToString());
                }
            }
            catch { }
        }
        int id = 0;

        private void button8_Click_1(object sender, EventArgs e)
        {
            try
            {
                dbfunction.getTable("update menumaster set Menu_Name='" + Menu_Name.Text + "',Menu_Order='" + Menu_Order.Text + "' where id='" + id.ToString() + "'");
                fetch_menus();
            }
            catch { }
        }

        private void cmb_module_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

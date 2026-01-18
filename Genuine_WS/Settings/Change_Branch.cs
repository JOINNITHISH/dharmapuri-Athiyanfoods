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
    public partial class Change_Branch : Form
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
        public Change_Branch()
        {
            InitializeComponent();
        }
        int id = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                dbfunction.Branch_Name = cmb_branch.Text;
                dbfunction.Branch = cmb_branch.SelectedValue.ToString();
                MessageBox.Show(cmb_branch.Text + " Changed Sucessfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch { }
        }

        private void Supplier_Master_Load(object sender, EventArgs e)
        {
            Lbl_Branch.Text = dbfunction.Branch_Name;
            fetch_Branch();
            getbackcolor();
        }

        public void fetch_Branch()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from branch_master where branch_Status='A' and branch_id!='" + dbfunction.Branch + "'");
                cmb_branch.DataSource = dt;
                cmb_branch.DisplayMember = "branch_Name";
                cmb_branch.ValueMember = "branch_ID";
                cmb_branch.SelectedIndex = -1;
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
                    try
                    {
                        this.BackColor = Color.FromArgb(Convert.ToInt32(dt.Rows[0]["BG_Color"].ToString(), 16));
                    }
                    catch
                    {
                        this.BackColor = Color.FromName(dt.Rows[0]["BG_Color"].ToString());
                    }
                }
            }
            catch { }
        }

        private void Supplier_Master_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawRectangle(new Pen(Color.Black, 5), this.DisplayRectangle);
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
    }
}

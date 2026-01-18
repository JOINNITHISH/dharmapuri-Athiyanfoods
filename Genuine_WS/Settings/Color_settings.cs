//using ELGI_ULTRA;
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
    public partial class Color_settings : Form
    {
        public Color_settings()
        {
            InitializeComponent();
            dbfunction.DGVStyle(Dgv1, "1", "");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog();
            // See if user pressed ok.
            if (result == DialogResult.OK)
            {
                // Set form background to the selected color.

                string color = colorDialog1.Color.ToArgb().ToString("x");
                color = color.Substring(2, 6);
                color = "#" + color;
                grid_bheader.Text = color;
            }
            button3.BackColor = System.Drawing.ColorTranslator.FromHtml(grid_bheader.Text);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog();
            // See if user pressed ok.
            if (result == DialogResult.OK)
            {
                // Set form background to the selected color.

                string color = colorDialog1.Color.ToArgb().ToString("x");
                color = color.Substring(2, 6);
                color = "#" + color;
                grid_fheader.Text = color;
            }
            button4.BackColor = System.Drawing.ColorTranslator.FromHtml(grid_fheader.Text);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog();
            // See if user pressed ok.
            if (result == DialogResult.OK)
            {
                // Set form background to the selected color.

                string color = colorDialog1.Color.ToArgb().ToString("x");
                color = color.Substring(2, 6);
                color = "#" + color;
                grid_bdetail.Text = color;
            }
            button5.BackColor = System.Drawing.ColorTranslator.FromHtml(grid_bdetail.Text);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog();
            // See if user pressed ok.
            if (result == DialogResult.OK)
            {
                // Set form background to the selected color.

                string color = colorDialog1.Color.ToArgb().ToString("x");
                color = color.Substring(2, 6);
                color = "#" + color;
                grid_fdetail.Text = color;
            }
            button6.BackColor = System.Drawing.ColorTranslator.FromHtml(grid_fdetail.Text);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog();
            // See if user pressed ok.
            if (result == DialogResult.OK)
            {
                // Set form background to the selected color.

                string color = colorDialog1.Color.ToArgb().ToString("x");
                color = color.Substring(2, 6);
                color = "#" + color;
                grid_background.Text = color;
            }
            button7.BackColor = System.Drawing.ColorTranslator.FromHtml(grid_background.Text);
        }

        private void Color_settings_Load(object sender, EventArgs e)
        {
            try
            {
                fetch_branch();
                grid_bheader.Text = dbfunction.dt_color.Rows[0]["grid_bheader"].ToString();
                button3.BackColor = System.Drawing.ColorTranslator.FromHtml(grid_bheader.Text);
                grid_fheader.Text = dbfunction.dt_color.Rows[0]["grid_fheader"].ToString();
                button4.BackColor = System.Drawing.ColorTranslator.FromHtml(grid_fheader.Text);
                grid_bdetail.Text = dbfunction.dt_color.Rows[0]["grid_bdetail"].ToString();
                button5.BackColor = System.Drawing.ColorTranslator.FromHtml(grid_bdetail.Text);
                grid_fdetail.Text = dbfunction.dt_color.Rows[0]["grid_fdetail"].ToString();
                button6.BackColor = System.Drawing.ColorTranslator.FromHtml(grid_fdetail.Text);
                grid_background.Text = dbfunction.dt_color.Rows[0]["grid_background"].ToString();
                button7.BackColor = System.Drawing.ColorTranslator.FromHtml(grid_background.Text);
                grid_sback.Text = dbfunction.dt_color.Rows[0]["grid_sbackcolor"].ToString();
                button8.BackColor = System.Drawing.ColorTranslator.FromHtml(grid_sback.Text);
                grid_sfore.Text = dbfunction.dt_color.Rows[0]["grid_sforecolor"].ToString();
                button9.BackColor = System.Drawing.ColorTranslator.FromHtml(grid_sfore.Text);

                BG_Color.Text = dbfunction.dt_color.Rows[0]["BG_Color"].ToString();
                button2.BackColor = System.Drawing.ColorTranslator.FromHtml(BG_Color.Text);
                Mainpanel_Color.Text = dbfunction.dt_color.Rows[0]["Mainpanel_Color"].ToString();
                button10.BackColor = System.Drawing.ColorTranslator.FromHtml(Mainpanel_Color.Text);
                Panel_Color.Text = dbfunction.dt_color.Rows[0]["Panel_Color"].ToString();
                button11.BackColor = System.Drawing.ColorTranslator.FromHtml(Panel_Color.Text);
                Panel_fButton.Text = dbfunction.dt_color.Rows[0]["PanelButton"].ToString();
                button12.BackColor = System.Drawing.ColorTranslator.FromHtml(Panel_fButton.Text);
                Report_Color.Text = dbfunction.dt_color.Rows[0]["Report_Color"].ToString();
                button13.BackColor = System.Drawing.ColorTranslator.FromHtml(Report_Color.Text);

                grid_salfore.Text = dbfunction.dt_color.Rows[0]["grid_salfore"].ToString();
                button15.BackColor = System.Drawing.ColorTranslator.FromHtml(grid_salfore.Text);
                grid_salback.Text = dbfunction.dt_color.Rows[0]["grid_salback"].ToString();
                button14.BackColor = System.Drawing.ColorTranslator.FromHtml(grid_salback.Text);

                grid_purfore.Text = dbfunction.dt_color.Rows[0]["grid_purfore"].ToString();
                button17.BackColor = System.Drawing.ColorTranslator.FromHtml(grid_purfore.Text);
                grid_purback.Text = dbfunction.dt_color.Rows[0]["grid_purback"].ToString();
                button16.BackColor = System.Drawing.ColorTranslator.FromHtml(grid_purback.Text);

                txt_forecolor.Text = dbfunction.dt_color.Rows[0]["txt_forecolor"].ToString();
                button18.BackColor = System.Drawing.ColorTranslator.FromHtml(txt_forecolor.Text);

                txt_backcolor.Text = dbfunction.dt_color.Rows[0]["txt_backcolor"].ToString();
                button19.BackColor = System.Drawing.ColorTranslator.FromHtml(txt_backcolor.Text);
            }
            catch { }
        }

        public void fetch_branch()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select branch_code as Code,branch_address1 as Address,branch_address2 as Address2,branch_phone1 as ContactNo,branch_GSTNo as GSTNo,branch_city as EMail,branch_code as Code" +
                    " from branch_master");
                Dgv1.DataSource = dt;
            }
            catch { }
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                dbfunction.getTable("update colors set grid_bheader='" + grid_bheader.Text + "',grid_fheader='" + grid_fheader.Text + "',grid_bdetail='" +
                    grid_bdetail.Text + "',grid_fdetail='" + grid_fdetail.Text + "',grid_background='" + grid_background.Text + "',grid_sbackcolor='" +
                    grid_sback.Text + "',grid_sforecolor='" + grid_sfore.Text + "',BG_Color='" + BG_Color.Text + "',Mainpanel_Color='" +
                    Mainpanel_Color.Text + "',Panel_Color='" + Panel_Color.Text + "',PanelButton='" + Panel_fButton.Text + "',Report_Color='" +
                    Report_Color.Text + "',grid_salfore='" + grid_salfore.Text + "',grid_salback='" + grid_salback.Text
                    + "',grid_purfore='" + grid_purfore.Text + "',grid_purback='" + grid_purback.Text + "',txt_backcolor='" + txt_backcolor.Text
                    + "',txt_forecolor='" + txt_forecolor.Text + "'");
                dbfunction.load_color();
                dbfunction.DGVStyle(Dgv1, "1", "");
                fetch_branch();
                MessageBox.Show("Theme Updation Completed");
            }
            catch { }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog();
            // See if user pressed ok.
            if (result == DialogResult.OK)
            {
                // Set form background to the selected color.

                string color = colorDialog1.Color.ToArgb().ToString("x");
                color = color.Substring(2, 6);
                color = "#" + color;
                grid_sfore.Text = color;
            }
            button9.BackColor = System.Drawing.ColorTranslator.FromHtml(grid_sfore.Text);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog();
            // See if user pressed ok.
            if (result == DialogResult.OK)
            {
                // Set form background to the selected color.

                string color = colorDialog1.Color.ToArgb().ToString("x");
                color = color.Substring(2, 6);
                color = "#" + color;
                grid_sback.Text = color;
            }
            button8.BackColor = System.Drawing.ColorTranslator.FromHtml(grid_sback.Text);
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog();
            // See if user pressed ok.
            if (result == DialogResult.OK)
            {
                // Set form background to the selected color.

                string color = colorDialog1.Color.ToArgb().ToString("x");
                color = color.Substring(2, 6);
                color = "#" + color;
                BG_Color.Text = color;
            }
            button2.BackColor = System.Drawing.ColorTranslator.FromHtml(BG_Color.Text);
        }

        private void button11_Click(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog();
            // See if user pressed ok.
            if (result == DialogResult.OK)
            {
                // Set form background to the selected color.

                string color = colorDialog1.Color.ToArgb().ToString("x");
                color = color.Substring(2, 6);
                color = "#" + color;
                Panel_Color.Text = color;
            }
            button11.BackColor = System.Drawing.ColorTranslator.FromHtml(Panel_Color.Text);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog();
            // See if user pressed ok.
            if (result == DialogResult.OK)
            {
                // Set form background to the selected color.

                string color = colorDialog1.Color.ToArgb().ToString("x");
                color = color.Substring(2, 6);
                color = "#" + color;
                Mainpanel_Color.Text = color;
            }
            button10.BackColor = System.Drawing.ColorTranslator.FromHtml(Mainpanel_Color.Text);
        }

        private void button12_Click(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog();
            // See if user pressed ok.
            if (result == DialogResult.OK)
            {
                // Set form background to the selected color.

                string color = colorDialog1.Color.ToArgb().ToString("x");
                color = color.Substring(2, 6);
                color = "#" + color;
                Panel_fButton.Text = color;
            }
            button12.BackColor = System.Drawing.ColorTranslator.FromHtml(Panel_fButton.Text);
        }

        private void button13_Click(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog();
            // See if user pressed ok.
            if (result == DialogResult.OK)
            {
                // Set form background to the selected color.

                string color = colorDialog1.Color.ToArgb().ToString("x");
                color = color.Substring(2, 6);
                color = "#" + color;
                Report_Color.Text = color;
            }
            button13.BackColor = System.Drawing.ColorTranslator.FromHtml(Report_Color.Text);
        }

        private void button15_Click(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog();
            // See if user pressed ok.
            if (result == DialogResult.OK)
            {
                // Set form background to the selected color.

                string color = colorDialog1.Color.ToArgb().ToString("x");
                color = color.Substring(2, 6);
                color = "#" + color;
                grid_salfore.Text = color;
            }
            button15.BackColor = System.Drawing.ColorTranslator.FromHtml(grid_salfore.Text);
        }

        private void button14_Click(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog();
            // See if user pressed ok.
            if (result == DialogResult.OK)
            {
                // Set form background to the selected color.

                string color = colorDialog1.Color.ToArgb().ToString("x");
                color = color.Substring(2, 6);
                color = "#" + color;
                grid_salback.Text = color;
            }
            button14.BackColor = System.Drawing.ColorTranslator.FromHtml(grid_salback.Text);
        }

        private void button17_Click(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog();
            // See if user pressed ok.
            if (result == DialogResult.OK)
            {
                // Set form background to the selected color.

                string color = colorDialog1.Color.ToArgb().ToString("x");
                color = color.Substring(2, 6);
                color = "#" + color;
                grid_purfore.Text = color;
            }
            button17.BackColor = System.Drawing.ColorTranslator.FromHtml(grid_purfore.Text);
        }

        private void button16_Click(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog();
            // See if user pressed ok.
            if (result == DialogResult.OK)
            {
                // Set form background to the selected color.

                string color = colorDialog1.Color.ToArgb().ToString("x");
                color = color.Substring(2, 6);
                color = "#" + color;
                grid_purback.Text = color;
            }
            button16.BackColor = System.Drawing.ColorTranslator.FromHtml(grid_purback.Text);
        }

        private void button19_Click(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog();
            // See if user pressed ok.
            if (result == DialogResult.OK)
            {
                // Set form background to the selected color.

                string color = colorDialog1.Color.ToArgb().ToString("x");
                color = color.Substring(2, 6);
                color = "#" + color;
                txt_forecolor.Text = color;
            }
            button19.BackColor = System.Drawing.ColorTranslator.FromHtml(txt_forecolor.Text);
        }

        private void button18_Click(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog();
            // See if user pressed ok.
            if (result == DialogResult.OK)
            {
                // Set form background to the selected color.

                string color = colorDialog1.Color.ToArgb().ToString("x");
                color = color.Substring(2, 6);
                color = "#" + color;
                txt_backcolor.Text = color;
            }
            button18.BackColor = System.Drawing.ColorTranslator.FromHtml(txt_backcolor.Text);
        }
    }
}

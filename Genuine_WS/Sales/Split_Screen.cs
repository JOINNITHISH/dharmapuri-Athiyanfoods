using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.Sales
{
    public partial class Split_Screen : Form
    {
        public Split_Screen()
        {
            InitializeComponent();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public int prodid = 0;
        private void Split_Screen_Load(object sender, EventArgs e)
        {
            sp_type.Text = "SPLIT";
        }

        private void sp_type_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string statusfm = "Main";
                string statusto = "Sub";
                if (sp_type.Text == "JOIN")
                {
                    statusfm = "Sub";
                    statusto = "Main";
                }

                try
                {
                    sp_uomfm.DataSource = dbfunction.dt_fetchpieces.Select("Status='" + statusfm + "' and id='"+prodid.ToString()+"'").CopyToDataTable();
                    sp_uomfm.DisplayMember = "uom";
                    sp_uomfm.ValueMember = "pcs";
                    sp_uomfm.SelectedIndex = 0;
                    sp_qtyfm.Text = sp_uomfm.SelectedValue.ToString();
                }
                catch { }
                try
                {
                    sp_uomto.DataSource = dbfunction.dt_fetchpieces.Select("Status='" + statusto + "' and id='" + prodid.ToString() + "'").CopyToDataTable();
                    sp_uomto.DisplayMember = "uom";
                    sp_uomto.ValueMember = "pcs";
                    sp_uomto.SelectedIndex = 0;
                    sp_qtyto.Text = sp_uomto.SelectedValue.ToString();
                }
                catch { }
            }
            catch { }
        }

        private void sp_uomfm_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                sp_qtyfm.Text = sp_uomfm.SelectedValue.ToString();
            }
            catch { }
        }

        private void sp_uomto_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                sp_qtyto.Text = sp_uomto.SelectedValue.ToString();
            }
            catch { }
        }

    }
}

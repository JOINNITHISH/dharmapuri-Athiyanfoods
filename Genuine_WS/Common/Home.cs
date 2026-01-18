using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.Common
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void Sales_Click(object sender, EventArgs e)
        {
            //dbfunction.Head_Label = "SALES";
            //dbfunction.Acc_ID = "1";
            ////tabControl1.SelectedIndex = 2;
            //if (obj_sales.IsDisposed)
            //{
            //    obj_sales = new Genuine_WS.Sales.Sales();
            //}
            //try
            //{
            //    DataTable dtRight = dbfunction.getTable("pr_fetch_rights_assigned '" + dbfunction.rights + "'");
            //    for (int i = 0; i < dtRight.Rows.Count; i++)
            //    {
            //        Control[] ctrl1 = obj_sales.Controls.Find(dtRight.Rows[i]["Menu"].ToString(), true);
            //        foreach (Button box in ctrl1)
            //        {
            //            box.Visible = false;
            //        }
            //    }
            //}
            //catch { }
            //obj_sales.TopLevel = false;
            //obj_sales.FormBorderStyle = FormBorderStyle.None;
            //obj_sales.Dock = DockStyle.Fill;
            //MainPanel.Controls.Clear();
            //MainPanel.Controls.Add(obj_sales);
            //obj_sales.Show();
        }

        private void Home_Load(object sender, EventArgs e)
        {
            dbfunction.obj_main = new MainMenu();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dbfunction.obj_quotation == null || dbfunction.obj_quotation.IsDisposed)
            {
                dbfunction.obj_quotation = new Genuine_WS.Sales.Quotation();
            }

            dbfunction.obj_main.MainPanel.Controls.Clear();

            dbfunction.obj_quotation.TopLevel = false;
            dbfunction.obj_quotation.FormBorderStyle = FormBorderStyle.None;
            dbfunction.obj_quotation.Dock = DockStyle.Fill;
            dbfunction.obj_main.MainPanel.Controls.Add(dbfunction.obj_quotation);
            dbfunction.Head_Label = dbfunction.obj_quotation.Name;
            dbfunction.obj_quotation.Show();
            this.Close();
        }
    }
}

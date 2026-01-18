using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            customdesign();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Sidepanel.Height = Customer_Master.Height;
            Sidepanel.Top = Customer_Master.Top;
            Sidepanel.BringToFront();

            openChildForm(new Master.CustomerMaster());
        }

        private void customdesign()
        {
            try
            {
                panel4.Visible = false;
            }
            catch { }
        }

        private void hidesubmenu()
        {
            if (panel4.Visible == true)
            {
                panel4.Visible = false;
            }
        }

        private void showsubmenu(Panel submenu)
        {
            if (submenu.Visible == false)
            {
                hidesubmenu();
                submenu.Visible = true;
            }
            else
            {
                submenu.Visible = false;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Sidepanel.Height = Master.Height;
            Sidepanel.Top = Master.Top;
            Sidepanel.BringToFront();

            showsubmenu(panel4);
        }

        private Form activeForm = null;
        private void openChildForm(Form ChildForm)
        {
            if (activeForm != null)
                activeForm.Close();
                activeForm = ChildForm;
                ChildForm.TopLevel = false;
                ChildForm.FormBorderStyle = FormBorderStyle.None;
                ChildForm.Dock = DockStyle.Fill;
                //panelChild.Controls.Add(ChildForm);
                //panelChild.Tag = ChildForm;
                ChildForm.BringToFront();
                ChildForm.Show();
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Sidepanel.Height = button3.Height;
            Sidepanel.Top = button3.Top;
            Sidepanel.BringToFront();

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }
    }
}

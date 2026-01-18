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
    public partial class Master_Menu : Form
    {
        public Master_Menu()
        {
            InitializeComponent();
        }

        private void RawMaterial_Click(object sender, EventArgs e)
        {
            //Sidepanel.Height = RawMaterial.Height;
            //Sidepanel.Top = RawMaterial.Top;
            //Sidepanel.BringToFront();

            //dbfunction.Product_Type = "RAW MATERIAL";
            //dbfunction.Head_Label = "RAW-MATERIAL MASTER";
            //openmasterForm(new Master.ProductMaster());

            //RawMaterial.BackColor = Color.Beige;
            //RawMaterial.ForeColor = Color.Black;
        }

        private Form activeForm = null;
        private void openmasterForm(Form ChildForm)
        {
            if (activeForm != null)
                activeForm.Close();
            activeForm = ChildForm;
            ChildForm.TopLevel = false;
            ChildForm.FormBorderStyle = FormBorderStyle.None;
            ChildForm.Dock = DockStyle.Fill;
            panel1.Controls.Add(ChildForm);
            panel1.Tag = ChildForm;
            ChildForm.BringToFront();
            ChildForm.Show();
            customdesign();
        }

        public void customdesign()
        {
            try
            {
                ////RawMaterial.BackColor = Color.Transparent;
                ////RawMaterial.ForeColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["Report_Color"].ToString()); ;
                //Product_Master.BackColor = Color.Transparent;
                //Product_Master.ForeColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["Report_Color"].ToString());
                //Assign_RawMaterial.BackColor = Color.Transparent;
                //Assign_RawMaterial.ForeColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["Report_Color"].ToString());
                //JobWork_Master.BackColor = Color.Transparent;
                //JobWork_Master.ForeColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["Report_Color"].ToString());
                //Customer_Master.BackColor = Color.Transparent;
                //Customer_Master.ForeColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["Report_Color"].ToString());
                ////Supplier_Master.BackColor = Color.Transparent;
                ////Supplier_Master.ForeColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["Report_Color"].ToString());
                ////Dealer_Master.BackColor = Color.Transparent;
                ////Dealer_Master.ForeColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["Report_Color"].ToString());
                //Employee_Master.BackColor = Color.Transparent;
                //Employee_Master.ForeColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["Report_Color"].ToString());
                //Agent_Master.BackColor = Color.Transparent;
                //Agent_Master.ForeColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["Report_Color"].ToString());
                //Bank_Master.BackColor = Color.Transparent;
                //Bank_Master.ForeColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["Report_Color"].ToString());
                //GoDown_Master.BackColor = Color.Transparent;
                //GoDown_Master.ForeColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["Report_Color"].ToString());
                //Reference_Master.BackColor = Color.Transparent;
                //Reference_Master.ForeColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["Report_Color"].ToString());
                //EXPENSE_MASTER.BackColor = Color.Transparent;
                //EXPENSE_MASTER.ForeColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["Report_Color"].ToString());
                //Owner_Master.BackColor = Color.Transparent;
                //Owner_Master.ForeColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["Report_Color"].ToString());
            }
            catch { }
        }

        private void Product_Master_Click(object sender, EventArgs e)
        {
            Sidepanel.Height = Product_Master.Height;
            Sidepanel.Top = Product_Master.Top;
            Sidepanel.BringToFront();

            dbfunction.Product_Type = "PRODUCT";
            dbfunction.Head_Label = "PRODUCT MASTER";
            openmasterForm(new Master.ProductMaster());

            Product_Master.BackColor = Color.Beige;
            Product_Master.ForeColor = Color.Black;
        }

        private void Assign_RawMaterial_Click(object sender, EventArgs e)
        {
            Sidepanel.Height = Assign_RawMaterial.Height;
            Sidepanel.Top = Assign_RawMaterial.Top;
            Sidepanel.BringToFront();

            dbfunction.Head_Label = "ASSIGN RAW-MATERIAL";
            openmasterForm(new Master.Assign_RawMat());

            Assign_RawMaterial.BackColor = Color.Beige;
            Assign_RawMaterial.ForeColor = Color.Black;
        }

        private void JobWork_Master_Click(object sender, EventArgs e)
        {
            Sidepanel.Height = JobWork_Master.Height;
            Sidepanel.Top = JobWork_Master.Top;
            Sidepanel.BringToFront();

            dbfunction.Head_Label = "JOB-WORK MASTER";
            openmasterForm(new Master.JobworkMaster());

            JobWork_Master.BackColor = Color.Beige;
            JobWork_Master.ForeColor = Color.Black;
        }

        private void Customer_Master_Click(object sender, EventArgs e)
        {
            Sidepanel.Height = Customer_Master.Height;
            Sidepanel.Top = Customer_Master.Top;
            Sidepanel.BringToFront();

            dbfunction.Product_Type = "S";
            dbfunction.Head_Label = "PARTY MASTER";
            openmasterForm(new Master.CustomerMaster());

            Customer_Master.BackColor = Color.Beige;
            Customer_Master.ForeColor = Color.Black;
        }

        private void Supplier_Master_Click(object sender, EventArgs e)
        {
            //Sidepanel.Height = Supplier_Master.Height;
            //Sidepanel.Top = Supplier_Master.Top;
            //Sidepanel.BringToFront();

            //dbfunction.Product_Type = "P";
            //dbfunction.Head_Label = "SUPPLIER MASTER";
            //openmasterForm(new Master.CustomerMaster());

            //Supplier_Master.BackColor = Color.Beige;
            //Supplier_Master.ForeColor = Color.Black;
        }

        private void Dealer_Master_Click(object sender, EventArgs e)
        {
            //Sidepanel.Height = Dealer_Master.Height;
            //Sidepanel.Top = Dealer_Master.Top;
            //Sidepanel.BringToFront();

            //dbfunction.Product_Type = "C";
            //dbfunction.Head_Label = "SHIPPING MASTER";
            //openmasterForm(new Master.CustomerMaster());

            //Dealer_Master.BackColor = Color.Beige;
            //Dealer_Master.ForeColor = Color.Black;
        }

        private void Employee_Master_Click(object sender, EventArgs e)
        {
            Sidepanel.Height = Employee_Master.Height;
            Sidepanel.Top = Employee_Master.Top;
            Sidepanel.BringToFront();

            dbfunction.Head_Label = "EMPLOYEE MASTER";
            openmasterForm(new Master.Employee_Master());

            Employee_Master.BackColor = Color.Beige;
            Employee_Master.ForeColor = Color.Black;
        }

        private void Agent_Master_Click(object sender, EventArgs e)
        {
            Sidepanel.Height = Agent_Master.Height;
            Sidepanel.Top = Agent_Master.Top;
            Sidepanel.BringToFront();

            dbfunction.Head_Label = "AGENT MASTER";
            openmasterForm(new Master.Agent_Master());

            Agent_Master.BackColor = Color.Beige;
            Agent_Master.ForeColor = Color.Black;
        }

        private void Bank_Master_Click(object sender, EventArgs e)
        {
            Sidepanel.Height = Bank_Master.Height;
            Sidepanel.Top = Bank_Master.Top;
            Sidepanel.BringToFront();

            dbfunction.Head_Label = "BANK MASTER";
            openmasterForm(new Master.BankMaster());

            Bank_Master.BackColor = Color.Beige;
            Bank_Master.ForeColor = Color.Black;
        }

        private void GoDown_Master_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "GODOWN MASTER";
            openmasterForm(new Master.GoDownMaster());

            Sidepanel.Height = GoDown_Master.Height;
            Sidepanel.Top = GoDown_Master.Top;
            Sidepanel.BringToFront();

            GoDown_Master.BackColor = Color.Beige;
            GoDown_Master.ForeColor = Color.Black;
        }
        Color default_forecolor = new Color();
              
        private void Master_Menu_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_MasterDB '" + dbfunction.Branch + "'");
                Circle_Branch.Text = dt.Rows[0]["Branch"].ToString();
                Circle_Customer.Text = dt.Rows[0]["Customer"].ToString();
                Circle_Employee.Text = dt.Rows[0]["Employee"].ToString();
                Circle_Supplier.Text = dt.Rows[0]["Supplier"].ToString();
                Circle_Product.Text = dt.Rows[0]["Product"].ToString();
            }
            catch { }
            for (int i = 0; i < dbfunction.dt_menus.Rows.Count; i++)
            {
                try
                {
                    Control[] ctrl1 = this.Controls.Find(dbfunction.dt_menus.Rows[i]["Menu"].ToString(), true);
                    foreach (Button box in ctrl1)
                    {
                        box.Text = dbfunction.dt_menus.Rows[i]["Menu_Name"].ToString();
                        box.BackColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["PanelButton"].ToString());
                        box.ForeColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["Report_Color"].ToString());
                    }
                }
                catch { }
            }
            Mainpanel.BackColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["Panel_Color"].ToString());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "REFERENCE MASTER";
            //openmasterForm(new Master.RouteMaster());
            openmasterForm(new Master.Reference_master());
            Sidepanel.Height = Reference_Master.Height;
            Sidepanel.Top = Reference_Master.Top;
            Sidepanel.BringToFront();

            Reference_Master.BackColor = Color.Beige;
            Reference_Master.ForeColor = Color.Black;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private bool check;
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (check)
            {
                Mainpanel.Width += 10;
                if (Mainpanel.Size == Mainpanel.MaximumSize)
                {
                    button1.Left += 180;
                    timer1.Stop();
                    check = false;
                    //pictureBox1.Image = Resources.left_arrow;

                }
            }
            else
            {
                Mainpanel.Width -= 10;
                if (Mainpanel.Size == Mainpanel.MinimumSize)
                {
                    button1.Left = 10;
                    timer1.Stop();
                    check = true;
                    // button1.Image = Resources.justify1;
                }
            }
        }

        private void panel_Child_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawRectangle(new Pen(Color.DarkGreen, 5), this.DisplayRectangle);
        }

        private void Mainpanel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawRectangle(new Pen(Color.DarkGreen, 5), this.DisplayRectangle);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "RE-PACKING MASTER";
            openmasterForm(new Master.Split_Screen());

            Sidepanel.Height = REPACKING_MASTER.Height;
            Sidepanel.Top = REPACKING_MASTER.Top;
            Sidepanel.BringToFront();

            Reference_Master.BackColor = Color.Beige;
            Reference_Master.ForeColor = Color.Black;
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            //dbfunction.Head_Label = "PAYMENT MASTER";
            //openmasterForm(new Master.Payment_Type());

            //Sidepanel.Height = Payment_Master.Height;
            //Sidepanel.Top = Payment_Master.Top;
            //Sidepanel.BringToFront();

            //Payment_Master.BackColor = Color.Beige;
            //Payment_Master.ForeColor = Color.Black;
        }

        private void button2_Click_2(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "EXPENSE MASTER";
            openmasterForm(new Expenses.ExpMaster());

            Sidepanel.Height = EXPENSE_MASTER.Height;
            Sidepanel.Top = EXPENSE_MASTER.Top;
            Sidepanel.BringToFront();

            EXPENSE_MASTER.BackColor = Color.Beige;
            EXPENSE_MASTER.ForeColor = Color.Black;
        }

        private void Owner_Master_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "OWNER MASTER";
            openmasterForm(new Master.Ownership_Master());

            Sidepanel.Height = Owner_Master.Height;
            Sidepanel.Top = Owner_Master.Top;
            Sidepanel.BringToFront();

            Owner_Master.BackColor = Color.Beige;
            Owner_Master.ForeColor = Color.Black;
        }

        private void button2_Click_3(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "PARTY GROUP-ENTRY";
            openmasterForm(new Master.CustomerSubmaster());

            Sidepanel.Height = Party_Group.Height;
            Sidepanel.Top = Party_Group.Top;
            Sidepanel.BringToFront();

            Party_Group.BackColor = Color.Beige;
            Party_Group.ForeColor = Color.Black;
        }

        private void button2_Click_4(object sender, EventArgs e)
        {
            Sidepanel.Height = Product_Master.Height;
            Sidepanel.Top = Product_Master.Top;
            Sidepanel.BringToFront();

            dbfunction.Product_Type = "PRODUCT";
            dbfunction.Head_Label = "PRODUCT MASTER";
            openmasterForm(new Master.Manual_stock());

            Product_Master.BackColor = Color.Beige;
            Product_Master.ForeColor = Color.Black;
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;

namespace Genuine_WS
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
            if (dbfunction.Login_Setup == "1")
            {
                customdesign();
            }//tabControl1.Appearance = TabAppearance.FlatButtons;
            //tabControl1.ItemSize = new Size(0, 1);
            //tabControl1.SizeMode = TabSizeMode.Fixed;
        }

        //private void customdesign()
        //{
        //    //try
        //    //{
        //    //    panel_SalRep.Visible = false;
        //    //    panel_PurRep.Visible = false;
        //    //    panel_Ledger.Visible = false;
        //    //    panel_SalRet.Visible = false;
        //    //    panel_PurRet.Visible = false;
        //    //    panel_Stock.Visible = false;
        //    //    panel_Commission.Visible = false;
        //    //    panel_Expense.Visible = false;
        //    //}
        //    //catch { }
        //}

        private void hidesubmenu()
        {
            //if (panel4.Visible == true)
            //{
            //    panel4.Visible = false;
            //}
        }

        private void showsubmenu(Panel submenu)
        {
            if (submenu.Visible == false)
            {
                customdesign();
                submenu.Visible = true;
            }
            else
            {
                submenu.Visible = false;
            }
        }

        private Form activeForm = null;
        private void openmasterForm(Form ChildForm)
        {
            //if (activeForm != null)
            //    activeForm.Close();
            //activeForm = ChildForm;
            //ChildForm.TopLevel = false;
            //ChildForm.FormBorderStyle = FormBorderStyle.None;
            //ChildForm.Dock = DockStyle.Fill;
            //panel_Child.Controls.Add(ChildForm);
            //panel_Child.Tag = ChildForm;
            //ChildForm.BringToFront();
            //ChildForm.Show();

        }

        private void openreportForm(Form ChildForm)
        {
            //if (activeForm != null)
            //    activeForm.Close();
            //activeForm = ChildForm;
            //ChildForm.TopLevel = false;
            //ChildForm.FormBorderStyle = FormBorderStyle.None;
            //ChildForm.Dock = DockStyle.Fill;
            //Panel_Report.Controls.Add(ChildForm);
            //Panel_Report.Tag = ChildForm;
            //ChildForm.BringToFront();
            //ChildForm.Show();

        }

        private void openSettingsForm(Form ChildForm)
        {
            //if (activeForm != null)
            //    activeForm.Close();
            //activeForm = ChildForm;
            //ChildForm.TopLevel = false;
            //ChildForm.FormBorderStyle = FormBorderStyle.None;
            //ChildForm.Dock = DockStyle.Fill;
            //panel_Settings.Controls.Add(ChildForm);
            //panel_Settings.Tag = ChildForm;
            //ChildForm.BringToFront();
            //ChildForm.Show();

        }

        private void openForm(Form ChildForm)
        {
            //if (activeForm != null)
            //    activeForm.Close();
            //activeForm = ChildForm;
            //ChildForm.TopLevel = false;
            //ChildForm.FormBorderStyle = FormBorderStyle.None;
            //ChildForm.Dock = DockStyle.Fill;
            //panel_Sales.Controls.Add(ChildForm);
            //panel_Sales.Tag = ChildForm;
            //ChildForm.BringToFront();
            //ChildForm.Show();

        }

        private void openTransactionForm(Form ChildForm)
        {
            //if (activeForm != null)
            //    activeForm.Close();
            //activeForm = ChildForm;
            //ChildForm.TopLevel = false;
            //ChildForm.FormBorderStyle = FormBorderStyle.None;
            //ChildForm.Dock = DockStyle.Fill;
            //panel_Transaction.Controls.Add(ChildForm);
            //panel_Transaction.Tag = ChildForm;
            //ChildForm.BringToFront();
            //ChildForm.Show();

        }

        byte[] img;
        byte[] imageData;
        public static String connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
        private void MainMenu_Load(object sender, EventArgs e)
        {

            //this.Text = dbfunction.dt_branch.Rows[0]["Branch_billname"].ToString();
            //DC_Bills.Text = "DC_&Bill";//dbfunction.DC_Name;
            panel2.BackColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["MainPanel_Color"].ToString());
            if (dbfunction.Login_Setup == "2")
            {
                dbfunction.userid = "1";
                dbfunction.rights = "1";
                dbfunction.Branch = "1";
                dbfunction.cusBranch = "0";
                //dbfunction.load_login();
                //dbfunction.load_eInvoice();
                //dbfunction.load_branch();
                //dbfunction.load_ref();
                //dbfunction.load_payment();
                //dbfunction.load_color();
                //dbfunction.load_party("A", dbfunction.Branch);
                //dbfunction.load_subbranch();
                //dbfunction.load_rightsassign();
                dbfunction.getTable("Daily_Backup");
            }
            else
            {
                fetch_backimg();
                //home();
            }
            label16.Text = DateTime.Now.ToString("dd-MM-yyyy hh:mm tt");
            dbfunction.Acc_status = "1";
            //try
            //{
            //    DataTable dt = new DataTable();
            //    SqlConnection con1 = new SqlConnection(connectionstring);
            //    SqlCommand cmd1 = new SqlCommand("select * from fn_payment()", con1);
            //    cmd1.Connection.Open();
            //    SqlDataAdapter sqlDA = new SqlDataAdapter(cmd1);
            //    sqlDA.Fill(dt);
            //    cmd1.Connection.Close();
            //    //acc_status = "A";
            //    dbfunction.Acc_status = "1";
            //}
            //catch { }
            //
            //txt_UserName.Focus();
        }

        public void fetch_backimg()
        {
            //DataTable dtRight = dbfunction.getTable("pr_fetch_rights_assigned '" + dbfunction.rights + "'");
            try
            {
                for (int i = 0; i < dbfunction.dt_rightsassign.Rows.Count; i++)
                {
                    try
                    {
                        Control[] ctrl1 = this.Controls.Find(dbfunction.dt_rightsassign.Rows[i]["Menu"].ToString(), true);
                        foreach (Button box in ctrl1)
                        {
                            box.Visible = false;
                        }
                    }
                    catch { }
                }
                for (int i = 0; i < dbfunction.dt_menus.Rows.Count; i++)
                {
                    try
                    {
                        Control[] ctrl1 = this.Controls.Find(dbfunction.dt_menus.Rows[i]["Menu"].ToString(), true);
                        foreach (Button box in ctrl1)
                        {
                            box.Text = dbfunction.dt_menus.Rows[i]["Menu_Name"].ToString();
                        }
                    }
                    catch { }
                }
           
                //DataTable dt = new DataTable();
                //if (dbfunction.Branch == "0")
                //{
                //    dt = dbfunction.getTable("select * from Branch_Master where Branch_id=1");
                //}
                //else
                //{
                //    dt = dbfunction.getTable("select * from Branch_Master where Branch_id='" + dbfunction.Branch + "'");
                //}
                ////dbfunction.FilePath_Print = dt.Rows[0]["SM_FilePath"].ToString();
                //img = (byte[])dt.Rows[0]["Branch_BGImg"];//dgvcustomer.Rows[e.RowIndex].Cells["Photo"].Value;
                //imageData =
                //    (byte[])dt.Rows[0]["Branch_BGImg"];//dgvcustomer.Rows[e.RowIndex].Cells["Photo"].Value;
                //Image newImage1;
                //using (MemoryStream ms = new MemoryStream(imageData, 0, imageData.Length))
                //{
                //    ms.Write(imageData, 0, imageData.Length);
                //    newImage1 = Image.FromStream(ms, true);
                //}
                //MainPanel.BackgroundImage = newImage1;
            }
            catch { }
        }

        private void Master_Click(object sender, EventArgs e)
        {

        }

        private void Customer_Master_Click(object sender, EventArgs e)
        {
            ////Sidepanel.Height = Customer_Master.Height;
            ////Sidepanel.Top = Customer_Master.Top;
            ////Sidepanel.BringToFront();
            
            //HeadLabel.Text = "CUSTOMER MASTER";
            //openmasterForm(new Master.CustomerMaster());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ////Sidepanel.Height = Supplier_Master.Height;
            ////Sidepanel.Top = Supplier_Master.Top;
            ////Sidepanel.BringToFront();

            //HeadLabel.Text = "SUPPLIER MASTER";
            //openmasterForm(new Master.SupplierMaster());
        }

        Master.Master_Menu obj_master = new Genuine_WS.Master.Master_Menu();
        private void Master_Click_1(object sender, EventArgs e)
        {
            try
            {
                dbfunction.Head_Label = "MASTER";
                if (obj_master.IsDisposed)
                {
                    obj_master = new Genuine_WS.Master.Master_Menu();
                 }

                try
                {
                    //DataTable dtRight = dbfunction.getTable("pr_fetch_rights_assigned '" + dbfunction.rights + "'");
                    for (int i = 0; i < dbfunction.dt_rightsassign.Rows.Count; i++)
                    {
                        Control[] ctrl1 = obj_master.Controls.Find(dbfunction.dt_rightsassign.Rows[i]["Menu"].ToString(), true);
                        foreach (Button box in ctrl1)
                        {
                            box.Visible = false;
                        }
                    }
                }
                catch { }
           
                obj_master.TopLevel = false;
                obj_master.FormBorderStyle = FormBorderStyle.None;
                obj_master.Dock = DockStyle.Fill;
                MainPanel.Controls.Clear();
                MainPanel.Controls.Add(obj_master);
                obj_master.Show();
                customdesign();

                Master_Menu.BackColor = Color.WhiteSmoke;
                Master_Menu.ForeColor = Color.Maroon;
            }
            catch { }
            //try
            //{
            //    DataTable dt = dbfunction.getTable("pr_fetch_Dashboard_Counts");
            //    Circle_Agent.Text = dt.Rows[0]["Agent"].ToString();
            //    Circle_Branch.Text = dt.Rows[0]["Branch"].ToString();
            //    Circle_Customer.Text = dt.Rows[0]["Customer"].ToString();
            //    Circle_Employee.Text = dt.Rows[0]["Employee"].ToString();
            //    Circle_JW.Text = dt.Rows[0]["JobWork"].ToString();
            //    Circle_Product.Text = dt.Rows[0]["Product"].ToString();
            //    Circle_RawMaterial.Text = dt.Rows[0]["RawMaterial"].ToString();
            //    Circle_Supplier.Text = dt.Rows[0]["Supplier"].ToString();
            //}
            //catch { }
        }

        public void customdesign()
        {
            Home_Menu.BackColor = Color.Transparent;
            Home_Menu.ForeColor = Color.White;

            Master_Menu.BackColor = Color.Transparent;
            Master_Menu.ForeColor = Color.White;

            Purchase_Menu.BackColor = Color.Transparent;
            Purchase_Menu.ForeColor = Color.White;

            Sales_Menu.BackColor = Color.Transparent;
            Sales_Menu.ForeColor = Color.White;

            Payment_Menu.BackColor = Color.Transparent;
            Payment_Menu.ForeColor = Color.White;

            Transaction_Menu.BackColor = Color.Transparent;
            Transaction_Menu.ForeColor = Color.White;

            Report_Menu.BackColor = Color.Transparent;
            Report_Menu.ForeColor = Color.White;

            Settings_Menu.BackColor = Color.Transparent;
            Settings_Menu.ForeColor = Color.White;

            Help_Menu.BackColor = Color.Transparent;
            Help_Menu.ForeColor = Color.White;

            DC_Bills.BackColor = Color.Transparent;
            DC_Bills.ForeColor = Color.White;
        }

        Purchase.Purchase obj_purest = new Genuine_WS.Purchase.Purchase();
        Sales.Quotation obj_QT = new Genuine_WS.Sales.Quotation();
        private void MainMenu_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (panel2.Enabled == true)
                {
                    if (e.KeyCode == Keys.E && e.Modifiers == Keys.Shift)
                    {
                        if (QueryLabel.Visible == false)
                        {
                            QueryLabel.Visible = true;
                        }
                        else
                        {
                            QueryLabel.Visible = false;
                        }
                    }

                    //if (e.KeyCode == Keys.B && e.Modifiers == Keys.Control)
                    //{
                    //    HeadLabel.Text = "CHANGE BRANCH";
                    //    tabControl1.SelectedIndex = 2;
                    //    openForm(new Settings.Change_Branch());
                    //}

                    if (e.Modifiers==Keys.Control&& e.KeyCode == Keys.P)
                    {
                        dbfunction.Head_Label = "PURCHASE - ESTIMATE";
                        dbfunction.Acc_ID = "2";
                        if (obj_purest.IsDisposed)
                        {
                            obj_purest = new Genuine_WS.Purchase.Purchase();
                        }
                        obj_purest.TopLevel = false; 
                        obj_purest.FormBorderStyle = FormBorderStyle.None;
                        obj_purest.Dock = DockStyle.Fill;
                        MainPanel.Controls.Clear();
                        MainPanel.Controls.Add(obj_purest);
                        obj_purest.Show();
                    }
                    if (e.Modifiers == Keys.Control && e.KeyCode == Keys.E)
                    {
                        string condt = "Est";
                        if (Sales_Menu.Text != "&Sales")
                        {
                            condt = "Sales";
                        }
                        sales_menu1(condt);
                    }
                    if (e.Modifiers == Keys.Control && e.KeyCode == Keys.Q)
                    {
                        dbfunction.Head_Label = "SALES - QUOTATION";
                        dbfunction.Acc_ID = "1";
                        if (obj_QT.IsDisposed)
                        {
                            obj_QT = new Genuine_WS.Sales.Quotation();
                        }
                        obj_QT.TopLevel = false;
                        obj_QT.FormBorderStyle = FormBorderStyle.None;
                        obj_QT.Dock = DockStyle.Fill;
                        MainPanel.Controls.Clear();
                        MainPanel.Controls.Add(obj_QT);
                        obj_QT.Show();
                    }
                    if (e.Modifiers == Keys.Control && e.KeyCode == Keys.G)
                    {
                        Sales.PrivateCode obj = new Genuine_WS.Sales.PrivateCode();
                        obj.Show();
                        obj.BringToFront();
                    }
                    if (e.Modifiers == Keys.Control && e.KeyCode == Keys.D)
                    {
                        dbfunction.Head_Label = "SALES - DC";
                        if (obj_gstsales.IsDisposed)
                        {
                            obj_gstsales = new Genuine_WS.Sales.Sales_GST();
                        }
                        obj_gstsales.TopLevel = false;
                        obj_gstsales.FormBorderStyle = FormBorderStyle.None;
                        obj_gstsales.Dock = DockStyle.Fill;
                        MainPanel.Controls.Clear();
                        MainPanel.Controls.Add(obj_gstsales);
                        obj_gstsales.Show();
                    }
                    if (e.Modifiers == Keys.Control && e.KeyCode == Keys.L)
                    {
                        dbfunction.connection = dbfunction.connection_dup;
                    }
                    //if (e.KeyCode == Keys.Escape)
                    //{
                    //    panel_Child.Controls.Clear();
                    //    //panel_Sales.Controls.Clear();
                    //    panel_Settings.Controls.Clear();
                    //    panel_Transaction.Controls.Clear();
                    //    Panel_Report.Controls.Clear();
                    //    //panel_Purchase.Controls.Clear();
                    //    //activeForm.Close();
                    //}
                }
            }
            catch { }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            QueryLabel.Text = dbfunction.Query_Label;
            this.Text = dbfunction.Branch_Name;
            HeadLabel.Text = dbfunction.Head_Label;
        }

        private void RawMaterial_Click(object sender, EventArgs e)
        {
            ////Sidepanel.Height = RawMaterial.Height;
            ////Sidepanel.Top = RawMaterial.Top;
            ////Sidepanel.BringToFront();

            //dbfunction.Product_Type = "RAW MATERIAL";
            //HeadLabel.Text = "RAW-MATERIAL MASTER";
            //openmasterForm(new Master.ProductMaster());
        }

        private void button9_Click(object sender, EventArgs e)
        {
            //Sidepanel.Height = Product_Master.Height;
            //Sidepanel.Top = Product_Master.Top;
            //Sidepanel.BringToFront();

            dbfunction.Product_Type = "PRODUCT";
            HeadLabel.Text = "PRODUCT MASTER";
            openmasterForm(new Master.ProductMaster());
        }

        private void Assign_RawMaterial_Click(object sender, EventArgs e)
        {
            //Sidepanel.Height = Assign_RawMaterial.Height;
            //Sidepanel.Top = Assign_RawMaterial.Top;
            //Sidepanel.BringToFront();

            HeadLabel.Text = "ASSIGN RAW-MATERIAL";
            openmasterForm(new Master.Assign_RawMat());
        }

        private void Employee_Master_Click(object sender, EventArgs e)
        {
            //Sidepanel.Height = Employee_Master.Height;
            //Sidepanel.Top = Employee_Master.Top;
            //Sidepanel.BringToFront();

            HeadLabel.Text = "EMPLOYEE MASTER";
            openmasterForm(new Master.Employee_Master());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Sidepanel.Height = Dealer_Master.Height;
            //Sidepanel.Top = Dealer_Master.Top;
            //Sidepanel.BringToFront();

            HeadLabel.Text = "DEALER MASTER";
            openmasterForm(new Master.DealerMaster());
        }

        private void JobWork_Master_Click(object sender, EventArgs e)
        {
            //Sidepanel.Height = JobWork_Master.Height;
            //Sidepanel.Top = JobWork_Master.Top;
            //Sidepanel.BringToFront();

            HeadLabel.Text = "JOB-WORK MASTER";
            openmasterForm(new Master.JobworkMaster());
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            //Sidepanel.Height = Bank_Master.Height;
            //Sidepanel.Top = Bank_Master.Top;
            //Sidepanel.BringToFront();

            HeadLabel.Text = "BANK MASTER";
            openmasterForm(new Master.BankMaster());
        }

        private void button2_Click_2(object sender, EventArgs e)
        {
            //Sidepanel.Height = Agent_Master.Height;
            //Sidepanel.Top = Agent_Master.Top;
            //Sidepanel.BringToFront();

            HeadLabel.Text = "AGENT MASTER";
            openmasterForm(new Master.Agent_Master());
        }

        Purchase.Purchase obj_purchase = new Genuine_WS.Purchase.Purchase();
        private void button5_Click(object sender, EventArgs e)
        {
            purchase();
        }
        public void purchase()
        {
            dbfunction.Head_Label = "PURCHASE";
            dbfunction.Acc_ID = "1";
            if (obj_purchase.IsDisposed)
            {
                obj_purchase = new Genuine_WS.Purchase.Purchase();
            }
            obj_purchase.TopLevel = false;
            obj_purchase.FormBorderStyle = FormBorderStyle.None;
            obj_purchase.Dock = DockStyle.Fill;
            MainPanel.Controls.Clear();
            MainPanel.Controls.Add(obj_purchase);
            obj_purchase.Show();
            //openForm(new Purchase.Purchase());
            customdesign();

            Purchase_Menu.BackColor = Color.WhiteSmoke;
            Purchase_Menu.ForeColor = Color.Maroon;
        }

        Sales.Sales_GST obj_gstsales = new Genuine_WS.Sales.Sales_GST();
        Sales.Sales obj_sales = new Genuine_WS.Sales.Sales();
        private void button2_Click_3(object sender, EventArgs e)
        {
            sales_menu1(Sales_Menu.Text);
        }
        public void sales_menu1(string status)
        {
            {
                try
                {
                    dbfunction.Head_Label = "SALES";
                    for (int i = 0; i < dbfunction.dt_rightsassign.Rows.Count; i++)
                    {
                        Control[] ctrl1 = obj_sales.Controls.Find(dbfunction.dt_rightsassign.Rows[i]["Menu"].ToString(), true);
                        foreach (Button box in ctrl1)
                        {
                            box.Visible = false;
                        }
                    }
                }
                catch { }
                    //obj_sales.accid = 1;
                if (obj_sales.IsDisposed)
                {
                    if (status == "&Sales")
                    {
                        dbfunction.Head_Label = "SALES";
                        dbfunction.Acc_ID = "1";
                        obj_sales.accid = 1;
                    }

                    else
                    {
                        dbfunction.Head_Label = "ESTIMATE BILL";
                        dbfunction.Acc_ID = "2";
                        obj_sales.accid = 2;
                    }
                    obj_sales = new Genuine_WS.Sales.Sales();
                }
                else
                {
                    if (dbfunction.sal_margin != "")
                    {
                        dbfunction.load_salprod(dbfunction.sal_margin, dbfunction.sal_branchid, "", dbfunction.Acc_ID);
                    }
                }

                    obj_sales.TopLevel = false;
                    obj_sales.FormBorderStyle = FormBorderStyle.None;
                    obj_sales.Dock = DockStyle.Fill;
                    MainPanel.Controls.Clear();
                    MainPanel.Controls.Add(obj_sales);
                    obj_sales.Show();

                    //Sales.Sales obj_salest = new Genuine_WS.Sales.Sales();
                    //obj_salest.gitLabel17.Text = "EST BILL";
                    //obj_salest.accid = 2;
                    //obj_salest.label1.Text = "ESTIMATE DETAILS";
                    //obj_salest.label5.Text = "ESTIMATE REPORT";
                    //obj_salest.button7.Text = "Create Estimate Bill";
                    //if (obj_salest.IsDisposed)
                    //{
                    //    obj_salest = new Genuine_WS.Sales.Sales();
                    //}
                    //obj_salest.TopLevel = false;
                    //obj_salest.FormBorderStyle = FormBorderStyle.None;
                    //obj_salest.Dock = DockStyle.Fill;
                    //MainPanel.Controls.Clear();
                    //MainPanel.Controls.Add(obj_salest);
                    //obj_salest.Show();
                //}
            }
            customdesign();

            Sales_Menu.BackColor = Color.WhiteSmoke;
            Sales_Menu.ForeColor = Color.Maroon;
        }

        Payment.Payment obj_payment = new Genuine_WS.Payment.Payment();
        Payment.Payment_Menu obj_paymenu = new Genuine_WS.Payment.Payment_Menu();
        private void button3_Click_1(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "PAYMENT";
            if (obj_paymenu.IsDisposed)
            {
                 obj_paymenu = new Genuine_WS.Payment.Payment_Menu();
            }
            try
            {
                //DataTable dtRight = dbfunction.getTable("pr_fetch_rights_assigned '" + dbfunction.rights + "'");
                for (int i = 0; i < dbfunction.dt_rightsassign.Rows.Count; i++)
                {
                    Control[] ctrl1 = obj_paymenu.Controls.Find(dbfunction.dt_rightsassign.Rows[i]["Menu"].ToString(), true);
                    foreach (Button box in ctrl1)
                    {
                        box.Visible = false;
                    }
                }
            }
            catch { }
            obj_paymenu.TopLevel = false;
            obj_paymenu.FormBorderStyle = FormBorderStyle.None;
            obj_paymenu.Dock = DockStyle.Fill;
            MainPanel.Controls.Clear();
            MainPanel.Controls.Add(obj_paymenu);
            obj_paymenu.Show();
            //if (obj_payment.IsDisposed)
            //{
            //    obj_payment = new Genuine_WS.Payment.Payment();
            //}
            //obj_payment.TopLevel = false;
            //obj_payment.FormBorderStyle = FormBorderStyle.None;
            //obj_payment.Dock = DockStyle.Fill;
            //MainPanel.Controls.Clear();
            //MainPanel.Controls.Add(obj_payment);
            //obj_payment.Show();
            customdesign();

            Payment_Menu.BackColor = Color.WhiteSmoke;
            Payment_Menu.ForeColor = Color.Maroon;
        }

        private void button25_Click(object sender, EventArgs e)
        {
            //HeadLabel.Text = "SALES REPORT";
            //showsubmenu(panel_SalRep);

            //SidePanel_Rep.Height = Sales_Report.Height;
            //SidePanel_Rep.Top = Sales_Report.Top;
            //SidePanel_Rep.BringToFront();
        }

        Reports.Report_Menu obj_report = new Genuine_WS.Reports.Report_Menu();
        Report.SubMenu obj_panelreport = new Genuine_WS.Report.SubMenu();
        Reports.Report_GSTMenu obj_gstreport = new Genuine_WS.Reports.Report_GSTMenu();
        private void Report_Click(object sender, EventArgs e)
        {
            //if(Report_Menu.Text=="&Report")
            try
            {
                dbfunction.Head_Label = "REPORTS";
                dbfunction.Acc_ID = "1";
                //DataTable ds = dbfunction.dt_menus.Select("ParentID=" + dt.Rows[i]["Id"].ToString() + "").CopyToDataTable(); //dbFunctions.getTable(Query);
                {
                    obj_panelreport.Side_Panel.Controls.Clear();
                    //obj_panelreport.load_Main_Menu();
                    if (obj_panelreport.IsDisposed)
                    {
                        obj_panelreport = new Genuine_WS.Report.SubMenu();
                    }

                    obj_panelreport.TopLevel = false;
                    obj_panelreport.FormBorderStyle = FormBorderStyle.None;
                    obj_panelreport.Dock = DockStyle.Fill;
                    MainPanel.Controls.Clear();
                    MainPanel.Controls.Add(obj_panelreport);
                    obj_panelreport.load_Main_Menu();
                    obj_panelreport.Show();
                }
            }
            catch(Exception rx)
            {
                //MessageBox.Show("Error " + rx.ToString());
                if (obj_report.IsDisposed)
                {
                    obj_report = new Genuine_WS.Reports.Report_Menu();
                }
                try
                {
                    for (int i = 0; i < dbfunction.dt_rightsassign.Rows.Count; i++)
                    {
                        Control[] ctrl1 = obj_Transaction.Controls.Find(dbfunction.dt_rightsassign.Rows[i]["Menu"].ToString(), true);
                        foreach (Button box in ctrl1)
                        {
                            box.Visible = false;
                        }
                    }
                }
                catch { }
                obj_report.TopLevel = false;
                obj_report.FormBorderStyle = FormBorderStyle.None;
                obj_report.Dock = DockStyle.Fill;
                MainPanel.Controls.Clear();
                MainPanel.Controls.Add(obj_report);
                obj_report.Show();
            }
            customdesign();

            Report_Menu.BackColor = Color.WhiteSmoke;
            Report_Menu.ForeColor = Color.Maroon;
        }

        private void button24_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "DAILY SALES REPORT";
            HeadLabel.Text = "DAILY SALES REPORT";
            openreportForm(new Sales.Sales_Report.Daily_Sales());
        }

        private void button23_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "BILL-WISE SALES REPORT";
            HeadLabel.Text = "BILL-WISE SALES REPORT";
            openreportForm(new Sales.Sales_Report.Billwise_Sales());
        }

        private void button17_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "PRODUCT-WISE SALES REPORT"; 
            HeadLabel.Text = "PRODUCT-WISE SALES REPORT";
            openreportForm(new Sales.Sales_Report.ProdWise_Sales());
        }

        private void button18_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "BRAND-WISE SALES REPORT";
            HeadLabel.Text = "BRAND-WISE SALES REPORT";
            openreportForm(new Sales.Sales_Report.BrandWise_Sales());
        }

        private void button19_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "CUSTOMER-WISE SALES REPORT";
            HeadLabel.Text = "CUSTOMER-WISE SALES REPORT";
            openreportForm(new Sales.Sales_Report.CusWise_Sales());
        }

        private void button20_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "CITY-WISE SALES REPORT";
            HeadLabel.Text = "CITY-WISE SALES REPORT";
            openreportForm(new Sales.Sales_Report.CityWise_Sales());
        }

        private void button21_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "AGENT-WISE SALES REPORT";
            HeadLabel.Text = "AGENT-WISE SALES REPORT";
            openreportForm(new Sales.Sales_Report.AgentWise_Sales());
        }

        private void button32_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "AUDITOR SALES REPORT";
            HeadLabel.Text = "AUDITOR SALES REPORT";
            openreportForm(new Sales.Auditor_Sales.Auditor_Sales());
        }

        private void button22_Click(object sender, EventArgs e)
        {
            //HeadLabel.Text = "PURCHASE REPORT";
            //showsubmenu(panel_PurRep);

            //SidePanel_Rep.Height = Purchase_Report.Height;
            //SidePanel_Rep.Top = Purchase_Report.Top;
            //SidePanel_Rep.BringToFront();
        }

        private void button31_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "DAILY PURCHASE REPORT";
            HeadLabel.Text = "DAILY PURCHASE REPORT";
            openreportForm(new Purchase.Purchase_Report.Daily_Purchase());
        }

        private void button30_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "INVOICE WISE PURCHASE REPORT";
            HeadLabel.Text = "INVOICE WISE PURCHASE REPORT";
            openreportForm(new Purchase.Purchase_Report.Billwise_Purchase());
        }

        private void button29_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "PRODUCT-WISE PURCHASE REPORT";
            HeadLabel.Text = "PRODUCT-WISE PURCHASE REPORT";
            openreportForm(new Purchase.Purchase_Report.ProdWise_Purchase());
        }

        private void button28_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "BRAND WISE PURCHASE REPORT";
            HeadLabel.Text = "BRAND WISE PURCHASE REPORT";
            openreportForm(new Purchase.Purchase_Report.BrandWise_Purchase());
        }

        private void button27_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "SUPPLIER WISE PURCHASE REPORT";
            HeadLabel.Text = "SUPPLIER WISE PURCHASE REPORT";
            openreportForm(new Purchase.Purchase_Report.CusWise_Purchase());
        }

        private void button26_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "CITY WISE PURCHASE REPORT";
            HeadLabel.Text = "CITY WISE PURCHASE REPORT";
            openreportForm(new Purchase.Purchase_Report.CityWise_Purchase());
        }

        private void button25_Click_1(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "AUDITOR PURCHASE REPORT";
            HeadLabel.Text = "AUDITOR PURCHASE REPORT";
            openreportForm(new Purchase.Auditor_Purchase.Auditor_Purchase());
        }

        private void Ledger_Report_Click(object sender, EventArgs e)
        {
            //HeadLabel.Text = "LEDGER REPORT";
            //showsubmenu(panel_Ledger);

            //SidePanel_Rep.Height = Ledger_Report.Height;
            //SidePanel_Rep.Top = Ledger_Report.Top;
            //SidePanel_Rep.BringToFront();
        }

        private void button38_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "BALANCE SHEET";
            HeadLabel.Text = "BALANCE SHEET";
            openreportForm(new Payment.Ledger_Report.Balance_Sheet());
        }

        private void button37_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "PARTY-WISE LEDGER";
            HeadLabel.Text = "PARTY-WISE LEDGER";
            openreportForm(new Payment.Ledger_Report.PartyWise_Bal());
        }

        private void button36_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "GENERAL LEDGER";
            HeadLabel.Text = "GENERAL LEDGER";
            openreportForm(new Payment.Ledger_Report.General_Ledger());
        }

        private void button35_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "OVERALL PARTYWISE LEDGER";
            HeadLabel.Text = "OVERALL PARTYWISE LEDGER";
            openreportForm(new Payment.Ledger_Report.PartyWise_Ledger());
        }

        private void button34_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "CITY-WISE LEDGER";
            HeadLabel.Text = "CITY-WISE LEDGER";
            openreportForm(new Payment.Ledger_Report.CityWise_Ledger());
        }

        private void button33_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "COLLECTION REPORT";
            HeadLabel.Text = "COLLECTION REPORT";
            openreportForm(new Payment.Ledger_Report.Collection_Report());
        }

        private void User_Master_Click(object sender, EventArgs e)
        {

        }

        Other_Transaction.Settings_Menu obj_settings = new Genuine_WS.Other_Transaction.Settings_Menu();
        private void Settings_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "SETTINGS"; 
            dbfunction.Acc_ID = "1";
            if (obj_settings.IsDisposed)
            {
                obj_settings = new Genuine_WS.Other_Transaction.Settings_Menu();
            }
            try
            {
                //DataTable dtRight = dbfunction.getTable("pr_fetch_rights_assigned '" + dbfunction.rights + "'");
                for (int i = 0; i < dbfunction.dt_rightsassign.Rows.Count; i++)
                {
                    Control[] ctrl1 = obj_settings.Controls.Find(dbfunction.dt_rightsassign.Rows[i]["Menu"].ToString(), true);
                    foreach (Button box in ctrl1)
                    {
                        box.Visible = false;
                    }
                }
            }
            catch { }
            obj_settings.TopLevel = false;
            obj_settings.FormBorderStyle = FormBorderStyle.None;
            obj_settings.Dock = DockStyle.Fill;
            MainPanel.Controls.Clear();
            MainPanel.Controls.Add(obj_settings);
            obj_settings.Show();
            customdesign();

            Settings_Menu.BackColor = Color.WhiteSmoke;
            Settings_Menu.ForeColor = Color.Maroon;
        }

        private void button57_Click(object sender, EventArgs e)
        {
            //HeadLabel.Text = "USER MASTER";
            //openSettingsForm(new Settings.User_Master());

            //Sidepanel_Setting.Height = User_Master.Height;
            //Sidepanel_Setting.Top = User_Master.Top;
            //Sidepanel_Setting.BringToFront();
        }

        private void Rights_Master_Click(object sender, EventArgs e)
        {
            //HeadLabel.Text = "RIGHTS MASTER";
            //openSettingsForm(new Settings.Rights_Master());

            //Sidepanel_Setting.Height = Rights_Master.Height;
            //Sidepanel_Setting.Top = Rights_Master.Top;
            //Sidepanel_Setting.BringToFront();
        }

        private void button55_Click(object sender, EventArgs e)
        {
            //HeadLabel.Text = "BRANCH MASTER";
            //openSettingsForm(new Settings.Branch_Master());

            //Sidepanel_Setting.Height = Branch_Master.Height;
            //Sidepanel_Setting.Top = Branch_Master.Top;
            //Sidepanel_Setting.BringToFront();
        }

        String imagename;
        private void tabPage3_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                FileDialog fldg = new OpenFileDialog();
                fldg.InitialDirectory = @":D\";
                fldg.Filter = "Image File(*.jpg;*.bmp;*.gif;*.png)|*.jpg;*.bmp;*.gif;*.png";
                if (fldg.ShowDialog() == DialogResult.OK)
                {
                    imagename = fldg.FileName;
                    Bitmap newimg = new Bitmap(imagename);

                    //PannelMain.BackgroundImage = (Image)newimg;

                    FileStream FS = new FileStream(imagename, FileMode.Open, FileAccess.Read);
                    img = new byte[FS.Length];
                    FS.Read(img, 0, Convert.ToInt32(FS.Length));

                    FS.Close();

                    SqlConnection con = new SqlConnection(connectionstring);
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    con.Open();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "pr_update_settings_Image";

                    cmd.Parameters.Add("@image", SqlDbType.Image).Value = img;
                    cmd.ExecuteNonQuery();

                }
                fetch_backimg();
            }
            catch { }
        }

        private void button55_Click_1(object sender, EventArgs e)
        {
            fetch_Login();
        }

        public void fetch_Login()
        {
            //try
            //{
            //    DataTable dt = dbfunction.getTable("select * from user_mst where username='" + txt_UserName.Text + "' and password='" + txt_Password.Text + "' and user_status='A'");
            //    if (dt.Rows.Count > 0)
            //    {
            //        dbfunction.userid = dt.Rows[0]["useriid"].ToString();
            //        dbfunction.rights = dt.Rows[0]["rights"].ToString();
            //        DataTable dtRight = dbfunction.getTable("pr_fetch_rights_assigned '" + dbfunction.rights + "'");
            //        for (int i = 0; i < dtRight.Rows.Count; i++)
            //        {
            //            Control[] ctrl1 = this.Controls.Find(dtRight.Rows[i]["Menu"].ToString(), true);
            //            foreach (Button box in ctrl1)
            //            {
            //                box.Visible = false;
            //            }
            //        }
            //        panel2.Enabled = true;
            //        //tabControl1.SelectedIndex = 5;
            //        //txt_Password.Text = "";
            //        //txt_UserName.Text = "";
            //        //fetch_dashboard();
            //    }
            //    else
            //    {
            //        //MessageBox.Show("Enter Valid UserName and Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        //txt_Password.Text = "";
            //        //txt_UserName.Text = "";
            //        //txt_UserName.Focus();
            //    }
            //}
            //catch { }
        }

        public void fetch_dashboard()
        {
            //try
            //{
            //    chart1.BorderSkin.BackColor = Color.Transparent;
            //    chart1.BorderSkin.PageColor = Color.Transparent;
            //    chart1.ChartAreas[0].BackColor = Color.Transparent;
            //    DataTable dt = dbfunction.getTable("Pr_fetch_Dashboard '" + DateTime.Now.ToString("yyyyMMdd") + "','" + dbfunction.Acc_status + "'");

            //    chart1.DataSource = dt;
            //    chart1.Series["Series1"].XValueMember = "Branch";
            //    chart1.Series["Series1"].YValueMembers = "Net";

            //    chart1.DataBind();

            //}
            //catch { }
        }

        private void button2_Click_4(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void GoDown_Master_Click(object sender, EventArgs e)
        {
            HeadLabel.Text = "GODOWN MASTER";
            openmasterForm(new Master.GoDownMaster());

            //Sidepanel.Height = GoDown_Master.Height;
            //Sidepanel.Top = GoDown_Master.Top;
            //Sidepanel.BringToFront();
        }

        private void Sales_Return_Click(object sender, EventArgs e)
        {
            //HeadLabel.Text = "SALES RETURN";
            //openTransactionForm(new Transaction.Sales_Return());

            //SidePanel_Transaction.Height = Sales_Return.Height;
            //SidePanel_Transaction.Top = Sales_Return.Top;
            //SidePanel_Transaction.BringToFront();
        }

        Other_Transaction.Transaction_Menu obj_Transaction = new Genuine_WS.Other_Transaction.Transaction_Menu();
        private void Transaction_Menu_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "TRANSACTION";
            dbfunction.Acc_ID = "1";

            try
            {
                //DataTable dtRight = dbfunction.getTable("pr_fetch_rights_assigned '" + dbfunction.rights + "'");
                for (int i = 0; i < dbfunction.dt_rightsassign.Rows.Count; i++)
                {
                    Control[] ctrl1 = obj_Transaction.Controls.Find(dbfunction.dt_rightsassign.Rows[i]["Menu"].ToString(), true);
                    foreach (Button box in ctrl1)
                    {
                        box.Visible = false;
                    }
                }
            }
            catch { }
            if (obj_Transaction.IsDisposed)
            {
                obj_Transaction = new Genuine_WS.Other_Transaction.Transaction_Menu();
            }
            obj_Transaction.TopLevel = false;
            obj_Transaction.FormBorderStyle = FormBorderStyle.None;
            obj_Transaction.Dock = DockStyle.Fill;
            MainPanel.Controls.Clear();
            MainPanel.Controls.Add(obj_Transaction);
            obj_Transaction.Show();
            customdesign();

            Transaction_Menu.BackColor = Color.WhiteSmoke;
            Transaction_Menu.ForeColor = Color.Maroon;
        }

        private void Purchase_Return_Click(object sender, EventArgs e)
        {
            //HeadLabel.Text = "PURCHASE RETURN";
            //openTransactionForm(new Transaction.Purchase_Return());

            //SidePanel_Transaction.Height = Purchase_Return.Height;
            //SidePanel_Transaction.Top = Purchase_Return.Top;
            //SidePanel_Transaction.BringToFront();
        }

        private void button60_Click(object sender, EventArgs e)
        {
            //HeadLabel.Text = "SALES RETURN REPORT";
            //showsubmenu(panel_SalRet);

            //SidePanel_Rep.Height = SalRet_Report.Height;
            //SidePanel_Rep.Top = SalRet_Report.Top;
            //SidePanel_Rep.BringToFront();
        }

        private void button64_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "SALES RETURN REPORT";
            HeadLabel.Text = "SALES RETURN REPORT";
            openreportForm(new Transaction.SalRet_Report.Billwise_SalesRet());
        }

        private void button66_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "CUSTOMER-WISE RETURN REPORT";
            HeadLabel.Text = "CUSTOMER-WISE RETURN REPORT";
            openreportForm(new Transaction.SalRet_Report.CusWise_SalRet());
        }

        private void button65_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "PRODUCT-WISE SALES RETURN REPORT";
            HeadLabel.Text = "PRODUCT-WISE SALES RETURN REPORT";
            openreportForm(new Transaction.SalRet_Report.ProdWise_SalRet());
        }

        private void button62_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "BILL-WISE RETURN REPORT";
            HeadLabel.Text = "BILL-WISE RETURN REPORT";
            openreportForm(new Transaction.PurRet_Report.Billwise_PurRet());
        }

        private void button63_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "PRODUCT-WISE RETURN REPORT";
            HeadLabel.Text = "PRODUCT-WISE RETURN REPORT";
            openreportForm(new Transaction.PurRet_Report.ProdWise_PurRet());
        }

        private void button67_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "SUPPLIER-WISE RETURN REPORT";
            HeadLabel.Text = "SUPPLIER-WISE RETURN REPORT";
            openreportForm(new Transaction.PurRet_Report.CusWise_PurRet());
        }

        private void button60_Click_1(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "AUDITOR SALES RETURN REPORT";
            HeadLabel.Text = "AUDITOR SALES RETURN REPORT";
            openreportForm(new Transaction.SalRet_Report.Auditor_SalRet());
        }

        private void PurRet_Report_Click(object sender, EventArgs e)
        {
            //HeadLabel.Text = "PURCHASE RETURN REPORT";
            //showsubmenu(panel_PurRet);

            //SidePanel_Rep.Height = PurRet_Report.Height;
            //SidePanel_Rep.Top = PurRet_Report.Top;
            //SidePanel_Rep.BringToFront();
        }

        private void button61_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "AUDITOR PURCHASE RETURN REPORT";
            HeadLabel.Text = "AUDITOR PURCHASE RETURN REPORT";
            openreportForm(new Transaction.PurRet_Report.Auditor_PurRet());
        }

        string status = "";
        private void button11_Click(object sender, EventArgs e)
        {
            Common.Login1 obj = new Genuine_WS.Common.Login1();
            obj.Show();
            status = "L";
            this.Close();
            status = "";
            //tabControl1.SelectedIndex = 0;
            //panel2.Enabled = false;
            //DataTable dtRight = dbfunction.getTable("pr_fetch_rights_assigned '" + dbfunction.rights + "'");
            //for (int i = 0; i < dtRight.Rows.Count; i++)
            //{
            //    Control[] ctrl1 = this.Controls.Find(dtRight.Rows[i]["Menu"].ToString(), true);
            //    foreach (Button box in ctrl1)
            //    {
            //        box.Visible = true;
            //    }
            //}
            //txt_UserName.Focus();
        }

        private void button3_Click_2(object sender, EventArgs e)
        {
            //HeadLabel.Text = "MEREGR";
            //openSettingsForm(new Settings.Master_Merger());

            //Sidepanel_Setting.Height = Merger.Height;
            //Sidepanel_Setting.Top = Merger.Top;
            //Sidepanel_Setting.BringToFront();
        }

        private void txt_Password_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                fetch_Login();
            }
        }

        private void button3_Click_3(object sender, EventArgs e)
        {
            //HeadLabel.Text = "PRODUCTION ENTRY";
            //openTransactionForm(new Transaction.Production_Entry());

            //SidePanel_Transaction.Height = Production.Height;
            //SidePanel_Transaction.Top = Production.Top;
            //SidePanel_Transaction.BringToFront();
        }

        private void button50_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "CURRENT STOCK";
            HeadLabel.Text = "CURRENT STOCK";
            openreportForm(new Reports.CurrentStock());
        }

        private void Stock_Summary_Click(object sender, EventArgs e)
        {
            //HeadLabel.Text = "STCOK SUMMARY";
            //showsubmenu(panel_Stock);

            //SidePanel_Rep.Height = Stock_Summary.Height;
            //SidePanel_Rep.Top = Stock_Summary.Top;
            //SidePanel_Rep.BringToFront();
        }

        private void button52_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "STOCK VALUE";
            HeadLabel.Text = "STOCK VALUE";
            openreportForm(new Reports.StockValue());
        }

        private void button3_Click_4(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "TRANSPORT WISE PURCHASE REPORT";
            HeadLabel.Text = "TRANSPORT WISE PURCHASE REPORT";
            openreportForm(new Purchase.Purchase_Report.Transport_Purchase());
        }

        private void Production_Entry_Click(object sender, EventArgs e)
        {

        }

        private void button51_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "PRODUCTION STOCK REPORT";
            HeadLabel.Text = "PRODUCTION STOCK REPORT";
            openreportForm(new Reports.ProductionStock());
        }

        private void button54_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "AGENT-WISE COMMISSION REPORT";
            HeadLabel.Text = "AGENT-WISE COMMISSION REPORT";
            openreportForm(new Reports.Commission_Report.Agent_ComRep());
        }

        private void Commission_Report_Click(object sender, EventArgs e)
        {
            //HeadLabel.Text = "COMMISSION REPORT";
            //showsubmenu(panel_Commission);

            //SidePanel_Rep.Height = Commission_Report.Height;
            //SidePanel_Rep.Top = Commission_Report.Top;
            //SidePanel_Rep.BringToFront();
        }

        private void panel_Commission_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Circle_RawMaterial_Click(object sender, EventArgs e)
        {

        }

        private void EXPENSES_Click(object sender, EventArgs e)
        {
            //HeadLabel.Text = "EXPENSE ENTRY";
            //openTransactionForm(new Expenses.Other_Collections());

            //SidePanel_Transaction.Height = EXPENSES.Height;
            //SidePanel_Transaction.Top = EXPENSES.Top;
            //SidePanel_Transaction.BringToFront();
        }

        private void EXPENSE_REPORT_Click(object sender, EventArgs e)
        {
            //HeadLabel.Text = "EXPENSE REPORT";
            //showsubmenu(panel_Expense);

            //SidePanel_Rep.Height = Expense_Report.Height;
            //SidePanel_Rep.Top = Expense_Report.Top;
            //SidePanel_Rep.BringToFront();

        }

        private void button49_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "GROUP-WISE REPORT";
            HeadLabel.Text = "GROUP-WISE REPORT";
            openreportForm(new Expenses.Group_WiseReport());
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "CATEGORY-WISE REPORT";
            HeadLabel.Text = "CATEGORY-WISE REPORT";
            openreportForm(new Expenses.Expenses_Report());
        }

        private void Profit_Report_Click(object sender, EventArgs e)
        {
            //HeadLabel.Text = "PROFIT REPORT";
            //customdesign();
            ////showsubmenu(panel_Expense);

            //SidePanel_Rep.Height = Profit_Report.Height;
            //SidePanel_Rep.Top = Profit_Report.Top;
            //SidePanel_Rep.BringToFront();
            //openreportForm(new Expenses.Margin_Rep());
        }

        private void Comparison_Chart_Click(object sender, EventArgs e)
        {
            //HeadLabel.Text = "COMPARISON CHART";
            //customdesign();
            ////showsubmenu(panel_Expense);

            //SidePanel_Rep.Height = Comparison_Chart.Height;
            //SidePanel_Rep.Top = Comparison_Chart.Top;
            //SidePanel_Rep.BringToFront();
            //openreportForm(new Reports.Comparison_Chart());
        }

        private void button55_Click_2(object sender, EventArgs e)
        {

        }

        private void MainMenu_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                if (status != "L")
                {
                    Application.Exit();
                }
            }
            catch { }
        }

        Genuine_WS.Common.Help_Page obj_help = new Genuine_WS.Common.Help_Page();
        private void Help_Menu_Click(object sender, EventArgs e)
        {
            if (obj_help.IsDisposed)
            {
                obj_help = new Genuine_WS.Common.Help_Page();
            }
            obj_help.TopLevel = false;
            obj_help.FormBorderStyle = FormBorderStyle.None;
            obj_help.Dock = DockStyle.Fill;
            MainPanel.Controls.Clear();
            MainPanel.Controls.Add(obj_help);
            obj_help.Show();
            customdesign();

            Help_Menu.BackColor = Color.WhiteSmoke;
            Help_Menu.ForeColor = Color.Maroon;
        }

        Common.Home obj_home = new Genuine_WS.Common.Home();
        private void button10_Click(object sender, EventArgs e)
        {
            home();
        }
        public void home()
        {
            //MainPanel.BringToFront();
            ////customdesign();
            obj_home.TopLevel = false;
            obj_home.FormBorderStyle = FormBorderStyle.None;
            obj_home.Dock = DockStyle.Fill;
            MainPanel.Controls.Clear();
            MainPanel.Controls.Add(obj_home);
            obj_home.Show();
            customdesign();

            //Home_Menu.BackColor = Color.WhiteSmoke;
            //Home_Menu.ForeColor = Color.Maroon;
        }

        //Genuine_WS.Sales.Quotation obj_qt = new Genuine_WS.Sales.Quotation();
        Genuine_WS.DC_Bills.DC_Bills obj_dc = new Genuine_WS.DC_Bills.DC_Bills();
        private void button1_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = dbfunction.DC_Name;
            if (obj_dc.IsDisposed)
            {
                obj_dc = new Genuine_WS.DC_Bills.DC_Bills();
            }
            obj_dc.TopLevel = false;
            obj_dc.FormBorderStyle = FormBorderStyle.None;
            obj_dc.Dock = DockStyle.Fill;
            MainPanel.Controls.Clear();
            MainPanel.Controls.Add(obj_dc);
            obj_dc.Show();

            customdesign();

            DC_Bills.BackColor = Color.WhiteSmoke;
            DC_Bills.ForeColor = Color.Maroon;
        }

        private void button20_Click_1(object sender, EventArgs e)
        {
            sales_menu1("&Sales");
        }

        private void button19_Click_1(object sender, EventArgs e)
        {
            purchase();
        }

        private void button5_Click_2(object sender, EventArgs e)
        {
            Master.Customer_Addition obj = new Genuine_WS.Master.Customer_Addition();
            obj.ShowDialog();
        }

        private void button2_Click_5(object sender, EventArgs e)
        {
            obj_paymentIN.payid = 1;
            obj_paymentIN.status = "S";
            obj_paymentIN.label1.Text = "PAYMENT IN";
            obj_paymentIN.paymode = "PAYMENT IN";
            if (obj_paymentIN.IsDisposed)
            {
                obj_paymentIN = new Genuine_WS.Payment.Payment();
            }
            obj_paymentIN.TopLevel = false;
            obj_paymentIN.FormBorderStyle = FormBorderStyle.None;
            obj_paymentIN.Dock = DockStyle.Fill;
            MainPanel.Controls.Clear();
            MainPanel.Controls.Add(obj_paymentIN);
            obj_paymentIN.Show();
        }

        Master.ProductMaster obj_product = new Genuine_WS.Master.ProductMaster();
        private void button3_Click_5(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "PRODUCT MASTER";
            if (obj_product.IsDisposed)
            {
                obj_product = new Genuine_WS.Master.ProductMaster();
            }
            obj_product.TopLevel = false;
            obj_product.FormBorderStyle = FormBorderStyle.None;
            obj_product.Dock = DockStyle.Fill;
            MainPanel.Controls.Clear();
            MainPanel.Controls.Add(obj_product);
            obj_product.Show();
        }

        Sales.Quotation obj_qt = new Genuine_WS.Sales.Quotation();
        private void button18_Click_1(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "QUOTATION";
            if (obj_qt.IsDisposed)
            {
                obj_qt = new Genuine_WS.Sales.Quotation();
            }
            obj_qt.TopLevel = false;
            obj_qt.FormBorderStyle = FormBorderStyle.None;
            obj_qt.Dock = DockStyle.Fill;
            MainPanel.Controls.Clear();
            MainPanel.Controls.Add(obj_qt);
            obj_qt.Show();

        }
        Expenses.Other_Collections obj_exp = new Genuine_WS.Expenses.Other_Collections();
        private void button17_Click_1(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "EXPENSES";
            if (obj_exp.IsDisposed)
            {
                obj_exp = new Genuine_WS.Expenses.Other_Collections();
            }
            obj_exp.TopLevel = false;
            obj_exp.FormBorderStyle = FormBorderStyle.None;
            obj_exp.Dock = DockStyle.Fill;
            MainPanel.Controls.Clear();
            MainPanel.Controls.Add(obj_exp);
            obj_exp.Show();
        }


        Genuine_WS.Payment.Payment obj_paymentIN = new Genuine_WS.Payment.Payment();
        Genuine_WS.Payment.Payment obj_paymentOUT = new Genuine_WS.Payment.Payment();
        private void button1_Click_1(object sender, EventArgs e)
        {
            obj_paymentOUT.payid = -1;
            obj_paymentOUT.status = "P";
            obj_paymentOUT.label1.Text = "PAYMENT OUT";
            obj_paymentOUT.paymode = "PAYMENT OUT";
            if (obj_paymentOUT.IsDisposed)
            {
                obj_paymentOUT = new Genuine_WS.Payment.Payment();
            }
            obj_paymentOUT.TopLevel = false;
            obj_paymentOUT.FormBorderStyle = FormBorderStyle.None;
            obj_paymentOUT.Dock = DockStyle.Fill;
            MainPanel.Controls.Clear();
            MainPanel.Controls.Add(obj_paymentOUT);
            obj_paymentOUT.Show();
        }

        private void button21_Click_1(object sender, EventArgs e)
        {
            var saveFile = new SaveFileDialog();
            saveFile.FileName = "Backup.bak";
            saveFile.ShowDialog();
            string fileName = saveFile.FileName;
            try
            {
                string Query = "declare @db varchar(50) ";
                Query += "set @db=(SELECT DB_NAME() AS [Current Database]) ";
                Query += "backup database @db to DISK='" + fileName + "'";
                dbfunction.getTable(Query);
                MessageBox.Show("Backup Taken Successfully", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch { }
        }
    }
}

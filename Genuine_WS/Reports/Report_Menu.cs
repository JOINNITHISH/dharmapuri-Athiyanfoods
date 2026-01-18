using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.Reports
{
    public partial class Report_Menu : Form
    {
        public Report_Menu()
        {
            InitializeComponent();
        }

        private void customdesign()
        {
            try
            {
                panel_SalRep.Visible = false;
                panel_PurRep.Visible = false;
                panel_Ledger.Visible = false;
                panel_SalRet.Visible = false;
                panel_PurRet.Visible = false;
                panel_Stock.Visible = false;
                panel_Commission.Visible = false;
                panel_Expense.Visible = false;
                panel_Production.Visible = false;
                panel_Estimate.Visible = false;
                panel_DC.Visible = false;
                panel_PO.Visible = false;
            }
            catch { }

            Sales_Report.BackColor = Color.Transparent;
            //Sales_Report.ForeColor = Color.White;
            Purchase_Report.BackColor = Color.Transparent;
            //Purchase_Report.ForeColor = Color.White;
            SalRet_Report.BackColor = Color.Transparent;
            //SalRet_Report.ForeColor = Color.White;
            PurRet_Report.BackColor = Color.Transparent;
            //PurRet_Report.ForeColor = Color.White;
            Stock_Summary.BackColor = Color.Transparent;
            //Stock_Summary.ForeColor = Color.White;
            Ledger_Report.BackColor = Color.Transparent;
            //Ledger_Report.ForeColor = Color.White;
            Estimate_Report.BackColor = Color.Transparent;
            //Estimate_Report.ForeColor = Color.White;
            Commission_Report.BackColor = Color.Transparent;
            //Commission_Report.ForeColor = Color.White;
            Expense_Report.BackColor = Color.Transparent;
            //Expense_Report.ForeColor = Color.White;
            Profit_Report.BackColor = Color.Transparent;
            //Profit_Report.ForeColor = Color.White;
            Comparison_Chart.BackColor = Color.Transparent;
            //Comparison_Chart.ForeColor = Color.White;
            Bank_Balance.BackColor = Color.Transparent;
            //Bank_Balance.ForeColor = Color.White;
            Day_Book.BackColor = Color.Transparent;
            //Day_Book.ForeColor = Color.White;
            Production_Report.BackColor = Color.Transparent;
            DC_Report.BackColor = Color.Transparent;
            PO_Report.BackColor = Color.Transparent;
            //Production_Report.ForeColor = Color.White;
               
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
        private void openreportForm(Form ChildForm)
        {
            if (activeForm != null)
                activeForm.Close();
            activeForm = ChildForm;
            ChildForm.TopLevel = false;
            ChildForm.FormBorderStyle = FormBorderStyle.None;
            ChildForm.Dock = DockStyle.Fill;
            Panel_Report.Controls.Add(ChildForm);
            Panel_Report.Tag = ChildForm;
            ChildForm.BringToFront();
            ChildForm.Show();

        }
        private void Sales_Report_Click(object sender, EventArgs e)
        {
            
            dbfunction.Head_Label = "SALES REPORT";
            showsubmenu(panel_SalRep);

            SidePanel_Rep.Height = Sales_Report.Height;
            SidePanel_Rep.Top = Sales_Report.Top;
            SidePanel_Rep.BringToFront();

            Sales_Report.BackColor = Color.White;
            Sales_Report.ForeColor = Color.Black;
        }

        private void button24_Click(object sender, EventArgs e)
        {
            dbfunction.Acc_status = "1";
            dbfunction.PDF_Name = "DAILY SALES REPORT";
            dbfunction.Head_Label = "DAILY SALES REPORT";
            openreportForm(new Sales.Sales_Report.Daily_Sales());
        }

        private void button23_Click(object sender, EventArgs e)
        {
            dbfunction.Acc_status = "1";
            dbfunction.PDF_Name = "BILL-WISE SALES REPORT";
            dbfunction.Head_Label = "BILL-WISE SALES REPORT";
            openreportForm(new Sales.Sales_Report.Billwise_Sales());
        }

        private void button17_Click(object sender, EventArgs e)
        {
            dbfunction.Acc_status = "1";
            dbfunction.PDF_Name = "PRODUCT-WISE SALES REPORT";
            dbfunction.Head_Label = "PRODUCT-WISE SALES REPORT";
            openreportForm(new Sales.Sales_Report.ProdWise_Sales());
        }

        private void button18_Click(object sender, EventArgs e)
        {
            dbfunction.Acc_status = "1";
            dbfunction.PDF_Name = "BRAND-WISE SALES REPORT";
            dbfunction.Head_Label = "BRAND-WISE SALES REPORT";
            openreportForm(new Sales.Sales_Report.BrandWise_Sales());
        }

        private void button19_Click(object sender, EventArgs e)
        {
            dbfunction.Acc_status = "1";
            dbfunction.PDF_Name = "CUSTOMER-WISE SALES REPORT";
            dbfunction.Head_Label = "CUSTOMER-WISE SALES REPORT";
            openreportForm(new Sales.Sales_Report.CusWise_Sales());
        }

        private void button20_Click(object sender, EventArgs e)
        {
            dbfunction.Acc_status = "1";
            dbfunction.PDF_Name = "CITY-WISE SALES REPORT";
            dbfunction.Head_Label = "CITY-WISE SALES REPORT";
            openreportForm(new Sales.Sales_Report.CityWise_Sales());
        }

        private void button21_Click(object sender, EventArgs e)
        {
            dbfunction.Acc_status = "1";
            dbfunction.PDF_Name = "AGENT-WISE SALES REPORT";
            dbfunction.Head_Label = "AGENT-WISE SALES REPORT";
            openreportForm(new Sales.Sales_Report.AgentWise_Sales());
        }

        private void button32_Click(object sender, EventArgs e)
        {
            dbfunction.Acc_status = "1";
            dbfunction.PDF_Name = "AUDITOR SALES REPORT";
            dbfunction.Head_Label = "AUDITOR SALES REPORT";
            openreportForm(new Sales.Auditor_Sales.Auditor_Sales());
        }

        private void Purchase_Report_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "PURCHASE REPORT";
            showsubmenu(panel_PurRep);

            SidePanel_Rep.Height = Purchase_Report.Height;
            SidePanel_Rep.Top = Purchase_Report.Top;
            SidePanel_Rep.BringToFront();

            Purchase_Report.BackColor = Color.White;
            Purchase_Report.ForeColor = Color.Black;
        }

        private void button31_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "DAILY PURCHASE REPORT";
            dbfunction.Head_Label = "DAILY PURCHASE REPORT";
            openreportForm(new Purchase.Purchase_Report.Daily_Purchase());
        }

        private void button30_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "INVOICE WISE PURCHASE REPORT";
            dbfunction.Head_Label = "INVOICE WISE PURCHASE REPORT";
            openreportForm(new Purchase.Purchase_Report.Billwise_Purchase());
        }

        private void button29_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "PRODUCT-WISE PURCHASE REPORT";
            dbfunction.Head_Label = "PRODUCT-WISE PURCHASE REPORT";
            openreportForm(new Purchase.Purchase_Report.ProdWise_Purchase());
        }

        private void button28_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "BRAND WISE PURCHASE REPORT";
            dbfunction.Head_Label = "BRAND WISE PURCHASE REPORT";
            openreportForm(new Purchase.Purchase_Report.BrandWise_Purchase());
        }

        private void button27_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "SUPPLIER WISE PURCHASE REPORT";
            dbfunction.Head_Label = "SUPPLIER WISE PURCHASE REPORT";
            openreportForm(new Purchase.Purchase_Report.CusWise_Purchase());
        }

        private void button26_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "CITY WISE PURCHASE REPORT";
            dbfunction.Head_Label = "CITY WISE PURCHASE REPORT";
            openreportForm(new Purchase.Purchase_Report.CityWise_Purchase());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "TRANSPORT WISE PURCHASE REPORT";
            dbfunction.Head_Label = "TRANSPORT WISE PURCHASE REPORT";
            openreportForm(new Purchase.Purchase_Report.Transport_Purchase());
        }

        private void button25_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "AUDITOR PURCHASE REPORT";
            dbfunction.Head_Label = "AUDITOR PURCHASE REPORT";
            openreportForm(new Purchase.Auditor_Purchase.Auditor_Purchase());
        }

        private void panel_SalRep_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void SalRet_Report_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "SALES RETURN REPORT";
            showsubmenu(panel_SalRet);

            SidePanel_Rep.Height = SalRet_Report.Height;
            SidePanel_Rep.Top = SalRet_Report.Top;
            SidePanel_Rep.BringToFront();

            SalRet_Report.BackColor = Color.White;
            SalRet_Report.ForeColor = Color.Black;
        }

        private void button66_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "CUSTOMER-WISE RETURN REPORT";
            dbfunction.Head_Label = "CUSTOMER-WISE RETURN REPORT";
            openreportForm(new Transaction.SalRet_Report.CusWise_SalRet());
        }

        private void button64_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "SALES RETURN REPORT";
            dbfunction.Head_Label = "SALES RETURN REPORT";
            openreportForm(new Transaction.SalRet_Report.Billwise_SalesRet());
        }

        private void button65_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "PRODUCT-WISE SALES RETURN REPORT";
            dbfunction.Head_Label = "PRODUCT-WISE SALES RETURN REPORT";
            openreportForm(new Transaction.SalRet_Report.ProdWise_SalRet());
        }

        private void button60_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "AUDITOR SALES RETURN REPORT";
            dbfunction.Head_Label = "AUDITOR SALES RETURN REPORT";
            openreportForm(new Transaction.SalRet_Report.Auditor_SalRet());
        }

        private void PurRet_Report_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "PURCHASE RETURN REPORT";
            showsubmenu(panel_PurRet);

            SidePanel_Rep.Height = PurRet_Report.Height;
            SidePanel_Rep.Top = PurRet_Report.Top;
            SidePanel_Rep.BringToFront();

            PurRet_Report.BackColor = Color.White;
            PurRet_Report.ForeColor = Color.Black;
        }

        private void Stock_Summary_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "STOCK SUMMARY";
            showsubmenu(panel_Stock);

            SidePanel_Rep.Height = Stock_Summary.Height;
            SidePanel_Rep.Top = Stock_Summary.Top;
            SidePanel_Rep.BringToFront();

            Stock_Summary.BackColor = Color.White;
            Stock_Summary.ForeColor = Color.Black;
        }

        private void button50_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "CURRENT STOCK";
            dbfunction.Head_Label = "CURRENT STOCK";
            openreportForm(new Reports.CurrentStock());
        }

        private void button52_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "STOCK VALUE";
            dbfunction.Head_Label = "STOCK VALUE";
            openreportForm(new Reports.StockValue());
        }

        private void button51_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "VENDOR STOCK REPORT";
            dbfunction.Head_Label = "VENDOR STOCK REPORT";
            openreportForm(new Reports.Vendor_Stock());
        }

        private void Ledger_Report_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "LEDGER REPORT";
            showsubmenu(panel_Ledger);

            SidePanel_Rep.Height = Ledger_Report.Height;
            SidePanel_Rep.Top = Ledger_Report.Top;
            SidePanel_Rep.BringToFront();

            Ledger_Report.BackColor = Color.White;
            Ledger_Report.ForeColor = Color.Black;
        }

        private void button38_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "BALANCE SHEET";
            dbfunction.Head_Label = "BALANCE SHEET";
            openreportForm(new Payment.Ledger_Report.Balance_Sheet());
        }

        private void button36_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "GENERAL LEDGER";
            dbfunction.Head_Label = "GENERAL LEDGER";
            openreportForm(new Payment.Ledger_Report.General_Ledger());
        }

        private void button37_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "PARTY-WISE LEDGER";
            dbfunction.Head_Label = "PARTY-WISE LEDGER";
            openreportForm(new Payment.Ledger_Report.PartyWise_Bal());
        }

        private void button35_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "OVERALL PARTYWISE LEDGER";
            dbfunction.Head_Label = "OVERALL PARTYWISE LEDGER";
            openreportForm(new Payment.Ledger_Report.PartyWise_Ledger());
        }

        private void button34_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "CITY-WISE LEDGER";
            dbfunction.Head_Label = "CITY-WISE LEDGER";
            openreportForm(new Payment.Ledger_Report.CityWise_Ledger());
        }

        private void button33_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "COLLECTION REPORT";
            dbfunction.Head_Label = "COLLECTION REPORT";
            openreportForm(new Payment.Ledger_Report.Collection_Report());
        }

        private void Report_Menu_Load(object sender, EventArgs e)
        {
            customdesign();
        }

        private void Commission_Report_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "COMMISSION REPORT";
            showsubmenu(panel_Commission);

            SidePanel_Rep.Height = Commission_Report.Height;
            SidePanel_Rep.Top = Commission_Report.Top;
            SidePanel_Rep.BringToFront();

            Commission_Report.BackColor = Color.White;
            Commission_Report.ForeColor = Color.Black;
        }

        private void Expense_Report_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "EXPENSE REPORT";
            showsubmenu(panel_Expense);

            SidePanel_Rep.Height = Expense_Report.Height;
            SidePanel_Rep.Top = Expense_Report.Top;
            SidePanel_Rep.BringToFront();

            Expense_Report.BackColor = Color.White;
            Expense_Report.ForeColor = Color.Black;
        }

        private void Profit_Report_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "PROFIT REPORT"; 
            openreportForm(new Expenses.Margin_Rep());
            customdesign();

            SidePanel_Rep.Height = Profit_Report.Height;
            SidePanel_Rep.Top = Profit_Report.Top;
            SidePanel_Rep.BringToFront();

            Profit_Report.BackColor = Color.White;
            Profit_Report.ForeColor = Color.Black;
        }

        private void Comparison_Chart_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "COMPARISON CHART";
            openreportForm(new Reports.Comparison_Chart());
            customdesign();

            SidePanel_Rep.Height = Comparison_Chart.Height;
            SidePanel_Rep.Top = Comparison_Chart.Top;
            SidePanel_Rep.BringToFront();

            Comparison_Chart.BackColor = Color.White;
            Comparison_Chart.ForeColor = Color.Black;
        }

        private void button49_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "GROUP-WISE EXPENSE";
            dbfunction.Head_Label = "GROUP-WISE EXPENSE";
            //openreportForm(new Expenses.Group_WiseReport());
            Expenses.Group_WiseReport obj_exp = new Genuine_WS.Expenses.Group_WiseReport();
            obj_exp.exptype = "OUT";
            obj_exp.label1.Text = "Expenses Party Wise Report";
            if (obj_exp.IsDisposed)
            {
                obj_exp =new Genuine_WS.Expenses.Group_WiseReport();
            }

            obj_exp.TopLevel = false;
            obj_exp.FormBorderStyle = FormBorderStyle.None;
            obj_exp.Dock = DockStyle.Fill;
            Panel_Report.Controls.Clear();
            Panel_Report.Controls.Add(obj_exp);
            obj_exp.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "CATEGORY-WISE EXPENSE";
            dbfunction.Head_Label = "CITY-WISE LEDGER";
            //openreportForm(new Expenses.Expenses_Report());
            Expenses.Expenses_Report obj_exp = new Genuine_WS.Expenses.Expenses_Report();
            obj_exp.exptype = "OUT";
            obj_exp.label1.Text = "Category-Wise Expenses";
            if (obj_exp.IsDisposed)
            {
                obj_exp = new Genuine_WS.Expenses.Expenses_Report();
            }

            obj_exp.TopLevel = false;
            obj_exp.FormBorderStyle = FormBorderStyle.None;
            obj_exp.Dock = DockStyle.Fill;
            Panel_Report.Controls.Clear();
            Panel_Report.Controls.Add(obj_exp);
            obj_exp.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "BANK TRANSACTION";
            dbfunction.Head_Label = "BANK TRANSACTION";
            openreportForm(new Other_Transaction.Reports.Bank_Balance());
            customdesign();

            SidePanel_Rep.Height = Bank_Balance.Height;
            SidePanel_Rep.Top = Bank_Balance.Top;
            SidePanel_Rep.BringToFront();

            Bank_Balance.BackColor = Color.White;
            Bank_Balance.ForeColor = Color.Black;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "DAY BOOK";
            dbfunction.Head_Label = "DAY BOOK";
            //openreportForm(new Other_Transaction.Reports.DayBook());
            openreportForm(new Other_Transaction.Reports.DB_2());
            customdesign();

            SidePanel_Rep.Height = Day_Book.Height;
            SidePanel_Rep.Top = Day_Book.Top;
            SidePanel_Rep.BringToFront();
            
            Day_Book.BackColor = Color.White;
            Day_Book.ForeColor = Color.Black;
        }

        private void button54_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            dbfunction.Product_Type = "P";
            dbfunction.PDF_Name = "PRODUCTION REPORT";
            dbfunction.Head_Label = "PRODUCTION REPORT";
            openreportForm(new Transaction.Production_Report.ProductionStock());
        }

        private void button7_Click(object sender, EventArgs e)
        {
            dbfunction.Product_Type = "R";
            dbfunction.PDF_Name = "RAW MATERIAL USAGE";
            dbfunction.Head_Label = "RAW MATERIAL USAGE";
            openreportForm(new Transaction.Production_Report.ProductionStock());
        }

        private void button6_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "DATE-WISE PRODUCTION REPORT";
            dbfunction.Head_Label = "DATE-WISE PRODUCTION REPORT";
            openreportForm(new Transaction.Production_Report.DateWise_PD());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "DATE-WISE PRODUCTION REPORT";
            dbfunction.Head_Label = "DATE-WISE PRODUCTION REPORT";
            //openreportForm(new Transaction.Production_Report.DateWise_PD2());
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "WASTAGE REPORT";
            dbfunction.Head_Label = "WASTAGE REPORT";
            openreportForm(new Transaction.Production_Report.Wastage_Report());
        }

        private void button55_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "PRODUCT-WISE TRANSACTION";
            dbfunction.Head_Label = "PRODUCT-WISE TRANSACTION";
            openreportForm(new Transaction.Production_Report.ProdWise());
        }

        private void Production_Report_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "PRODUCTION REPORT";
            showsubmenu(panel_Production);

            SidePanel_Rep.Height = Production_Report.Height;
            SidePanel_Rep.Top = Production_Report.Top;
            SidePanel_Rep.BringToFront();

            Production_Report.BackColor = Color.White;
            Production_Report.ForeColor = Color.Black;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            dbfunction.Acc_status = "1";
            dbfunction.PDF_Name = "CUS && PROD-WISE SALES REPORT";
            dbfunction.Head_Label = "CUS && PROD-WISE SALES REPORT";
            openreportForm(new Sales.Sales_Report.Cus_ProdWise_Sales());
        }

        private void button9_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "SALES ABSTRACT";
            dbfunction.Head_Label = "SALES ABSTRACT";
            openreportForm(new Sales.Sales_Report.Sales_abstract());
        }

        private void button10_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "PURCHASE ABSTRACT";
            dbfunction.Head_Label = "PURCHASE ABSTRACT";
            openreportForm(new Purchase.Purchase_Report.Purchase_abstract());
        }

        private void button11_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "ROUTE-WISE LEDGER";
            dbfunction.Head_Label = "ROUTE-WISE LEDGER";
            openreportForm(new Payment.Ledger_Report.RouteWise_Ledger());
        }

        private void button12_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "CHEQUE-COLLECTION REPORT";
            dbfunction.Head_Label = "CHEQUE-COLLECTION REPORT";
            openreportForm(new Payment.Ledger_Report.Cheque_Collections());
        }

        private void button53_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "PRODUCT STOCK REPORT";
            dbfunction.Head_Label = "PRODUCT STOCK REPORT";
            openreportForm(new Reports.Product_Stock());
        }

        private void button13_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private bool check;
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (check)
            {
                panelReport.Width += 10;
                if (panelReport.Size == panelReport.MaximumSize)
                {
                    button1.Left += 180;
                    timer1.Stop();
                    check = false;
                    //pictureBox1.Image = Resources.left_arrow;

                }
            }
            else
            {
                panelReport.Width -= 10;
                if (panelReport.Size == panelReport.MinimumSize)
                {
                    button1.Left = 10;
                    timer1.Stop();
                    check = true;
                    // button1.Image = Resources.justify1;
                }
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "NEGATIVE STOCK";
            dbfunction.Head_Label = "NEGATIVE STOCK";
            openreportForm(new Reports.CurrentStock_Negative());
        }

        private void button15_Click(object sender, EventArgs e)
        {
            dbfunction.Acc_status = "1";
            dbfunction.PDF_Name = "CUSTOMER ABSTRACT";
            dbfunction.Head_Label = "CUSTOMER ABSTRACT";
            openreportForm(new Sales.Sales_Report.CusWise_oSales());
        }

        private void Estimate_Report_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "ESTIMATE REPORT";
            showsubmenu(panel_Estimate);

            SidePanel_Rep.Height = Estimate_Report.Height;
            SidePanel_Rep.Top = Estimate_Report.Top;
            SidePanel_Rep.BringToFront();

            Estimate_Report.BackColor = Color.White;
            Estimate_Report.ForeColor = Color.Black;
        }

        private void button46_Click(object sender, EventArgs e)
        {
            dbfunction.Acc_status = "1";
            dbfunction.PDF_Name = "BILL-WISE ESTIMATE REPORT";
            dbfunction.Head_Label = "BILL-WISE ESTIMATE REPORT";
            openreportForm(new Sales.Sales_Report.Billwise_EstSales());
        }

        private void button47_Click(object sender, EventArgs e)
        {
            dbfunction.Acc_status = "1";
            dbfunction.PDF_Name = "DAY-WISE ESTIMATE REPORT";
            dbfunction.Head_Label = "DAY-WISE ESTIMATE REPORT";
            openreportForm(new Sales.Sales_Report.Daily_EstSales());
        }

        private void button45_Click(object sender, EventArgs e)
        {
            dbfunction.Acc_status = "1";
            dbfunction.PDF_Name = "PRODUCT-WISE ESTIMATE REPORT";
            dbfunction.Head_Label = "PRODUCT-WISE ESTIMATE REPORT";
            openreportForm(new Sales.Sales_Report.ProdWise_EstSales());
        }

        private void button43_Click(object sender, EventArgs e)
        {
            dbfunction.Acc_status = "1";
            dbfunction.PDF_Name = "CUSTOMER-WISE ESTIMATE REPORT";
            dbfunction.Head_Label = "CUSTOMER-WISE ESTIMATE REPORT";
            openreportForm(new Sales.Sales_Report.CusWise_qT());
        }

        private void button16_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "STOCK MONTHLY";
            dbfunction.Head_Label = "STOCK MONTHLY";
            openreportForm(new Reports.CurrentStock_Monthly());
        }

        private void button22_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "ORDER STOCK";
            dbfunction.Head_Label = "ORDER STOCK";
            openreportForm(new Reports.CurrentStock_Order());
        }

        private void button44_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "BillWise_DC";
            dbfunction.Head_Label = "DC Bill Wise";
            openreportForm(new DC_Bills.DC_Report.UniqueRep());
        }

        private void button39_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "DC REPORT";
            showsubmenu(panel_DC);

            SidePanel_Rep.Height = DC_Report.Height;
            SidePanel_Rep.Top = DC_Report.Top;
            SidePanel_Rep.BringToFront();

            DC_Report.BackColor = Color.White;
            DC_Report.ForeColor = Color.Black;
        }

        private void button42_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "DC_OverallRep";
            dbfunction.Head_Label = "DC Report";
            openreportForm(new DC_Bills.DC_Report.DC_oRep());
        }

        private void button41_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "DC_ProdWise";
            dbfunction.Head_Label = "DC Prodwise Report";
            openreportForm(new DC_Bills.DC_Report.Product_Wise());
        }

        private void button57_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "Order_Wise";
            dbfunction.Head_Label = "Order_Wsie Report";
            openreportForm(new Transaction.PO_Report.OrderNo_Wise());
        }

        private void button56_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "Overall Report";
            dbfunction.Head_Label = "Overall Report";
            openreportForm(new Transaction.PO_Report.Overall_Report());
        }

        private void PO_Report_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "PO REPORT";
            showsubmenu(panel_PO);

            SidePanel_Rep.Height = PO_Report.Height;
            SidePanel_Rep.Top = PO_Report.Top;
            SidePanel_Rep.BringToFront();

            PO_Report.BackColor = Color.White;
            PO_Report.ForeColor = Color.Black;
        }

        private void button40_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "Product Wise Report";
            dbfunction.Head_Label = "Product Wise Report";
            openreportForm(new Transaction.PO_Report.Prodwise_Report());
        }

        private void button39_Click_1(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "Status Report";
            dbfunction.Head_Label = "Status Report";
            openreportForm(new DC_Bills.DC_Report.Status_Report());
        }

        private void button58_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "Status Report";
            dbfunction.Head_Label = "Status Report";
            openreportForm(new Transaction.PO_Report.Status_Report());
        }

        private void button59_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "Status Report";
            dbfunction.Head_Label = "Status Report";
            openreportForm(new Reports.TodayStatus());
        }

        private void button68_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "SERIAL-NO WISE STOCK";
            dbfunction.Head_Label = "SERIAL-NO WISE STOCK";
            openreportForm(new Reports.CurrentStock_SerialNo());
        }

        private void button69_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "PURCHASE VALUE";
            dbfunction.Head_Label = "PURCHASE VALUE";
            openreportForm(new Reports.CurrentStock_Value());
        }

        private void button70_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "PURCHASE VALUE MONTHLY";
            dbfunction.Head_Label = "PURCHASE VALUE MONTHLY";
            openreportForm(new Reports.CurrentStock_Value_Monthly());
        }

        private void button71_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "PARTY-WISE SALES";
            dbfunction.Head_Label = "PARTY-WISE SALES";
            openreportForm(new Sales.Pivot_Report.Sales_Product());
        }

        private void button72_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "DATE-WISE SALES";
            dbfunction.Head_Label = "DATE-WISE SALES";
            openreportForm(new Sales.Pivot_Report.Sales_date_Prod());
        }

        private void button73_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "TRANSFER REPORT";
            dbfunction.Head_Label = "TRANSFER REPORT";
            openreportForm(new DC_Bills.Pivot_Report.Store_Wise());
        }

        private void button74_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "BRAND-WISE STOCK";
            dbfunction.Head_Label = "BRAND-WISE STOCK";
            openreportForm(new Reports.Brand_Stock());
        }

        private void button75_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "CATEGORY-WISE STOCK";
            dbfunction.Head_Label = "CATEGORY-WISE STOCK";
            openreportForm(new Reports.Category_Stock());
        }

        private void button76_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "STORE REPORT";
            dbfunction.Head_Label = "STORE REPORT";
            openreportForm(new DC_Bills.Pivot_Report.Store_stockval());
        }

        private void button77_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "DAILY ACCOUNTS";
            dbfunction.Head_Label = "DAILY ACCOUNTS";
            openreportForm(new Genuine_WS.Reports.Daily_Accounts());
        }

        private void button77_Click_1(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "PARTY ABSTRACT";
            dbfunction.Head_Label = "PARTY ABSTRACT";
            openreportForm(new Purchase.Purchase_Report.Party_Abstract());
        }

        private void button78_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "STORE-WISE REPORT";
            dbfunction.Head_Label = "STORE-WISE REPORT";
            openreportForm(new DC_Bills.DC_Report.Store_Report());
        }

        private void button79_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "GROUP-WISE INCOME";
            dbfunction.Head_Label = "GROUP-WISE INCOME";
            //openreportForm(new Expenses.Group_WiseReport());
            Expenses.Group_WiseReport obj_exp = new Genuine_WS.Expenses.Group_WiseReport();
            obj_exp.exptype = "IN";
            obj_exp.label1.Text = "Income Party Wise Report";
            if (obj_exp.IsDisposed)
            {
                obj_exp = new Genuine_WS.Expenses.Group_WiseReport();
            }

            obj_exp.TopLevel = false;
            obj_exp.FormBorderStyle = FormBorderStyle.None;
            obj_exp.Dock = DockStyle.Fill;
            Panel_Report.Controls.Clear();
            Panel_Report.Controls.Add(obj_exp);
            obj_exp.Show();
        }

        private void button80_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "CATEGORY-WISE INCOME";
            dbfunction.Head_Label = "CITY-WISE LEDGER";
            //openreportForm(new Expenses.Expenses_Report());
            Expenses.Expenses_Report obj_exp = new Genuine_WS.Expenses.Expenses_Report();
            obj_exp.exptype = "IN";
            obj_exp.label1.Text = "Category-Wise Income";
            if (obj_exp.IsDisposed)
            {
                obj_exp = new Genuine_WS.Expenses.Expenses_Report();
            }

            obj_exp.TopLevel = false;
            obj_exp.FormBorderStyle = FormBorderStyle.None;
            obj_exp.Dock = DockStyle.Fill;
            Panel_Report.Controls.Clear();
            Panel_Report.Controls.Add(obj_exp);
            obj_exp.Show();
        }

        private void button81_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "EXPENSE DAY-BOOK";
            dbfunction.Head_Label = "EXPENSE DAY-BOOK";
            openreportForm(new Expenses.Reports.DB_Expenses());
        }

        private void button83_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "PARTY-WISE EXPENSE";
            dbfunction.Head_Label = "PARTY-WISE LEDGER";
            //openreportForm(new Expenses.Expenses_Report());
            Expenses.Party_Wise_Report obj_exp = new Genuine_WS.Expenses.Party_Wise_Report();
            obj_exp.exptype = "OUT";
            obj_exp.label1.Text = "Party-Wise Expenses";
            if (obj_exp.IsDisposed)
            {
                obj_exp = new Genuine_WS.Expenses.Party_Wise_Report();
            }

            obj_exp.TopLevel = false;
            obj_exp.FormBorderStyle = FormBorderStyle.None;
            obj_exp.Dock = DockStyle.Fill;
            Panel_Report.Controls.Clear();
            Panel_Report.Controls.Add(obj_exp);
            obj_exp.Show();
        }

        private void button82_Click(object sender, EventArgs e)
        {
            dbfunction.PDF_Name = "PARTY-WISE INCOME";
            dbfunction.Head_Label = "PARTY-WISE INCOME";
            //openreportForm(new Expenses.Expenses_Report());
            Expenses.Party_Wise_Report obj_exp = new Genuine_WS.Expenses.Party_Wise_Report();
            obj_exp.exptype = "IN";
            obj_exp.label1.Text = "Party-Wise INCOME";
            if (obj_exp.IsDisposed)
            {
                obj_exp = new Genuine_WS.Expenses.Party_Wise_Report();
            }

            obj_exp.TopLevel = false;
            obj_exp.FormBorderStyle = FormBorderStyle.None;
            obj_exp.Dock = DockStyle.Fill;
            Panel_Report.Controls.Clear();
            Panel_Report.Controls.Add(obj_exp);
            obj_exp.Show();
        }
    }
}

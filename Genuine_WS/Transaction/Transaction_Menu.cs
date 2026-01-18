using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.Other_Transaction
{
    public partial class Transaction_Menu : Form
    {
        public Transaction_Menu()
        {
            InitializeComponent();
        }

        private Form activeForm = null;
        private void openTransactionForm(Form ChildForm)
        {
            if (activeForm != null)
                activeForm.Close();
            activeForm = ChildForm;
            ChildForm.TopLevel = false;
            ChildForm.FormBorderStyle = FormBorderStyle.None;
            ChildForm.Dock = DockStyle.Fill;
            panel_Transaction.Controls.Add(ChildForm);
            panel_Transaction.Tag = ChildForm;
            ChildForm.BringToFront();
            ChildForm.Show();
            customdesign();

        }

        public void customdesign()
        {
            //try
            //{
            //    Balance_Entry.BackColor = Color.Transparent;
            //    Production_Menu.BackColor = Color.Transparent;
            //    //Production.ForeColor = Color.White;
            //    Purchase_Return.BackColor = Color.Transparent;
            //    //Purchase_Return.ForeColor = Color.White;
            //    Sales_Return.BackColor = Color.Transparent;
            //    //Sales_Return.ForeColor = Color.White;
            //    Expense_Entry.BackColor = Color.Transparent;
            //    //EXPENSES.ForeColor = Color.White;
            //    Letter_Pad.BackColor = Color.Transparent;
            //    //LETTER_PAD.ForeColor = Color.White;
            //    Bank_Transfer.BackColor = Color.Transparent;
            //    //BANK_TRANSFER.ForeColor = Color.White;
            //    Attendance_Entry.BackColor = Color.Transparent;
            //    //ATTENDANCE_ENTRY.ForeColor = Color.White;
            //    Wastage_Entry.BackColor = Color.Transparent;
            //    Expense_Entry.BackColor = Color.Transparent;
            //    Income_Entry.BackColor = Color.Transparent;
            //    //WASTAGE.ForeColor = Color.White;
            //}
            //catch { }
        }

        private void Production_Click(object sender, EventArgs e)
        {
           dbfunction.Head_Label ="PRODUCTION ENTRY";
            openTransactionForm(new Transaction.Production_Entry());

            SidePanel_Transaction.Height = Production_Menu.Height;
            SidePanel_Transaction.Top = Production_Menu.Top;
            SidePanel_Transaction.BringToFront();

        }

        private void Purchase_Return_Click(object sender, EventArgs e)
        {
           dbfunction.Head_Label ="PURCHASE RETURN";
            openTransactionForm(new Transaction.Purchase_Return());

            SidePanel_Transaction.Height = Purchase_Return.Height;
            SidePanel_Transaction.Top = Purchase_Return.Top;
            SidePanel_Transaction.BringToFront();
        }

        private void Sales_Return_Click(object sender, EventArgs e)
        {
           dbfunction.Head_Label ="SALES RETURN";
            openTransactionForm(new Transaction.Sales_Return());

            SidePanel_Transaction.Height = Sales_Return.Height;
            SidePanel_Transaction.Top = Sales_Return.Top;
            SidePanel_Transaction.BringToFront();
        }

        private void EXPENSES_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "EXPENSE ENTRY";
            Expenses.Expenses OBJ_EXP = new Genuine_WS.Expenses.Expenses();
            OBJ_EXP.comboBox1.Text = "EXPENSES";
            OBJ_EXP.label6.Text = "Expense Type";
            OBJ_EXP.label3.Text = "Expense Name";
            OBJ_EXP.label5.Text = "Expense Sheet";
            if (OBJ_EXP.IsDisposed)
            {
                OBJ_EXP = new Genuine_WS.Expenses.Expenses();
            }

            OBJ_EXP.TopLevel = false;
            OBJ_EXP.FormBorderStyle = FormBorderStyle.None;
            OBJ_EXP.Dock = DockStyle.Fill;
            panel_Transaction.Controls.Clear();
            panel_Transaction.Controls.Add(OBJ_EXP);
            OBJ_EXP.Show();

            //dbfunction.Head_Label = "EXPENSE ENTRY";
            //openTransactionForm(new Expenses.Expenses());
            customdesign();

            SidePanel_Transaction.Height = Expense_Entry.Height;
            SidePanel_Transaction.Top = Expense_Entry.Top;
            SidePanel_Transaction.BringToFront();
        }

        private void LETTER_PAD_Click(object sender, EventArgs e)
        {
           dbfunction.Head_Label ="LETTER PAD";
            openTransactionForm(new Other_Transaction.LP());

            SidePanel_Transaction.Height = Letter_Pad.Height;
            SidePanel_Transaction.Top = Letter_Pad.Top;
            SidePanel_Transaction.BringToFront();
        }

        private void BANK_TRANSFER_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label ="BANK TRANSFER";
            openTransactionForm(new Other_Transaction.Bank_Entry());

            SidePanel_Transaction.Height = Bank_Transfer.Height;
            SidePanel_Transaction.Top = Bank_Transfer.Top;
            SidePanel_Transaction.BringToFront();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            dbfunction.Head_Label = "BANK TRANSFER";
            openTransactionForm(new Atendance.AttendanceMaster());

            SidePanel_Transaction.Height = Attendance_Entry.Height;
            SidePanel_Transaction.Top = Attendance_Entry.Top;
            SidePanel_Transaction.BringToFront();
        }

        private void WASTAGE_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "WASTAGE";
            openTransactionForm(new Transaction.Wastage());

            SidePanel_Transaction.Height = Wastage_Entry.Height;
            SidePanel_Transaction.Top = Wastage_Entry.Top;
            SidePanel_Transaction.BringToFront();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "CREDIT NOTE";
            openTransactionForm(new Payment.Credit_Note());

            SidePanel_Transaction.Height = CREDIT_NOTE.Height;
            SidePanel_Transaction.Top = CREDIT_NOTE.Top;
            SidePanel_Transaction.BringToFront();
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "STOCK ADJUSTMENT";
            openTransactionForm(new sales.Adjustments());

            SidePanel_Transaction.Height = Stock_Adjustment.Height;
            SidePanel_Transaction.Top = Stock_Adjustment.Top;
            SidePanel_Transaction.BringToFront();
        }

        private void panel10_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click_3(object sender, EventArgs e)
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

        private void button2_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "QUOTATION";
            openTransactionForm(new Sales.Sales_Quotation());

            SidePanel_Transaction.Height = Quotation.Height;
            SidePanel_Transaction.Top = Quotation.Top;
            SidePanel_Transaction.BringToFront();
        }

        private void BALANCE_ENTRY_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "BALANCE_ENTRY";
            openTransactionForm(new Master.Balance_Entry());

            SidePanel_Transaction.Height = Balance_Entry.Height;
            SidePanel_Transaction.Top = Balance_Entry.Top;
            SidePanel_Transaction.BringToFront();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "PURCHASE ORDER";
            openTransactionForm(new Transaction.Purchase_Order());

            SidePanel_Transaction.Height = Purchase_Order.Height;
            SidePanel_Transaction.Top = Purchase_Order.Top;
            SidePanel_Transaction.BringToFront();
        }

        private void button2_Click_2(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "INCOME ENTRY";
            Expenses.Expenses OBJ_EXP = new Genuine_WS.Expenses.Expenses();
            OBJ_EXP.comboBox1.Text = "INCOME";
            OBJ_EXP.label6.Text = "Income Type";
            OBJ_EXP.label3.Text = "Income Name";
            OBJ_EXP.label5.Text = "Income Sheet";
            if (OBJ_EXP.IsDisposed)
            {
                OBJ_EXP = new Genuine_WS.Expenses.Expenses();
            }

            OBJ_EXP.TopLevel = false;
            OBJ_EXP.FormBorderStyle = FormBorderStyle.None;
            OBJ_EXP.Dock = DockStyle.Fill;
            panel_Transaction.Controls.Clear();
            panel_Transaction.Controls.Add(OBJ_EXP);
            OBJ_EXP.Show();
            customdesign();

            SidePanel_Transaction.Height = Income_Entry.Height;
            SidePanel_Transaction.Top = Income_Entry.Top;
            SidePanel_Transaction.BringToFront();
        }

        private void Transaction_Menu_Load(object sender, EventArgs e)
        {

            Mainpanel.BackColor = System.Drawing.ColorTranslator.FromHtml(dbfunction.dt_color.Rows[0]["Panel_Color"].ToString());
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
        }

        private void button2_Click_3(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "ISSUE ENTRY";
            Issue_Entry.Issue_Entry OBJ_EXP = new Genuine_WS.Issue_Entry.Issue_Entry();
            if (OBJ_EXP.IsDisposed)
            {
                OBJ_EXP = new Genuine_WS.Issue_Entry.Issue_Entry();
            }

            OBJ_EXP.ie_status = "IE";
            OBJ_EXP.TopLevel = false;
            OBJ_EXP.FormBorderStyle = FormBorderStyle.None;
            OBJ_EXP.Dock = DockStyle.Fill;
            panel_Transaction.Controls.Clear();
            panel_Transaction.Controls.Add(OBJ_EXP);
            OBJ_EXP.Show();

            SidePanel_Transaction.Height = Issue_Entry.Height;
            SidePanel_Transaction.Top = Issue_Entry.Top;
            SidePanel_Transaction.BringToFront();
        }

        private void Issue_Return_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "ISSUE RETURN";
            Issue_Entry.Issue_Entry OBJ_EXP = new Genuine_WS.Issue_Entry.Issue_Entry();
            if (OBJ_EXP.IsDisposed)
            {
                OBJ_EXP = new Genuine_WS.Issue_Entry.Issue_Entry();
            }
            OBJ_EXP.label56.Text = "ISSUE RETURN";
            OBJ_EXP.label1.Text = "ISSUE RETURN REPORT";
            OBJ_EXP.label24.Text = "ISSUE RETURN REPORT";
            OBJ_EXP.button4.Text = "Create Issue Return";
            OBJ_EXP.ie_status = "IR";
            OBJ_EXP.TopLevel = false;
            OBJ_EXP.FormBorderStyle = FormBorderStyle.None;
            OBJ_EXP.Dock = DockStyle.Fill;
            panel_Transaction.Controls.Clear();
            panel_Transaction.Controls.Add(OBJ_EXP);
            OBJ_EXP.Show();

            SidePanel_Transaction.Height = Issue_Return.Height;
            SidePanel_Transaction.Top = Issue_Return.Top;
            SidePanel_Transaction.BringToFront();
        }

        private void FisrtStage_PD_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "BLOCK PRODUCTION";
            openTransactionForm(new Production_Entry.PE__());

            SidePanel_Transaction.Height = FisrtStage_PD.Height;
            SidePanel_Transaction.Top = FisrtStage_PD.Top;
            SidePanel_Transaction.BringToFront();
        }

        private void FG_Production_Click(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "FG PRODUCTION";
            openTransactionForm(new Production_Entry.PE_2());

            SidePanel_Transaction.Height = FG_Production.Height;
            SidePanel_Transaction.Top = FG_Production.Top;
            SidePanel_Transaction.BringToFront();
        }

        private void button2_Click_4(object sender, EventArgs e)
        {
            dbfunction.Head_Label = "FG PRODUCTION";
            openTransactionForm(new Journal.Journalbill());

            SidePanel_Transaction.Height = FG_Production.Height;
            SidePanel_Transaction.Top = FG_Production.Top;
            SidePanel_Transaction.BringToFront();

        }
    }
}

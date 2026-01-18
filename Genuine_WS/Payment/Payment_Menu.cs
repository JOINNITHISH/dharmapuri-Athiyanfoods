using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Genuine_WS.Payment
{
    public partial class Payment_Menu : Form
    {
        public Payment_Menu()
        {
            InitializeComponent();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Genuine_WS.Payment.Payment obj_payment = new Payment();
            obj_payment.payid = 1;
            obj_payment.status = "S";
            obj_payment.label1.Text = Payment_IN.Text;
            obj_payment.paymode = "PAYMENT IN";
            if (obj_payment.IsDisposed)
            {
                obj_payment = new Genuine_WS.Payment.Payment();
            }
            obj_payment.TopLevel = false;
            obj_payment.FormBorderStyle = FormBorderStyle.None;
            obj_payment.Dock = DockStyle.Fill;
            BodyPanel.Controls.Clear();
            BodyPanel.Controls.Add(obj_payment);
            obj_payment.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Genuine_WS.Payment.Payment obj_paymentout = new Payment();
            obj_paymentout.payid = -1;
            obj_paymentout.status = "P";
            obj_paymentout.label1.Text = Payment_OUT.Text;
            obj_paymentout.paymode = "PAYMENT OUT";
            if (obj_paymentout.IsDisposed)
            {
                obj_paymentout = new Genuine_WS.Payment.Payment();
            }
            obj_paymentout.TopLevel = false;
            obj_paymentout.FormBorderStyle = FormBorderStyle.None;
            obj_paymentout.Dock = DockStyle.Fill;
            BodyPanel.Controls.Clear();
            BodyPanel.Controls.Add(obj_paymentout);
            obj_paymentout.Show();
        }

        Genuine_WS.Payment.Payment_Report.Balance_Sheet obj_Balancesheet = new Genuine_WS.Payment.Payment_Report.Balance_Sheet();
        private void GROUP_MASTER_Click(object sender, EventArgs e)
        {
            if (obj_Balancesheet.IsDisposed)
            {
                obj_Balancesheet = new Genuine_WS.Payment.Payment_Report.Balance_Sheet();
            }
            obj_Balancesheet.TopLevel = false;
            obj_Balancesheet.FormBorderStyle = FormBorderStyle.None;
            obj_Balancesheet.Dock = DockStyle.Fill;
            BodyPanel.Controls.Clear();
            BodyPanel.Controls.Add(obj_Balancesheet);
            obj_Balancesheet.Show();
        }

        Genuine_WS.Payment.Payment_Report.General_Ledger obj_gledger = new Genuine_WS.Payment.Payment_Report.General_Ledger();
        private void EXPENSE_MASTER_Click(object sender, EventArgs e)
        {
            if (obj_gledger.IsDisposed)
            {
                obj_gledger = new Genuine_WS.Payment.Payment_Report.General_Ledger();
            }
            obj_gledger.TopLevel = false;
            obj_gledger.FormBorderStyle = FormBorderStyle.None;
            obj_gledger.Dock = DockStyle.Fill;
            BodyPanel.Controls.Clear();
            BodyPanel.Controls.Add(obj_gledger);
            obj_gledger.Show();
        }

        Genuine_WS.Payment.Payment_Report.Party_Ledger obj_pledger = new Genuine_WS.Payment.Payment_Report.Party_Ledger();
        private void CUSTOMER_MASTER_Click(object sender, EventArgs e)
        {
            if (obj_pledger.IsDisposed)
            {
                obj_pledger = new Genuine_WS.Payment.Payment_Report.Party_Ledger();
            }
            obj_pledger.TopLevel = false;
            obj_pledger.FormBorderStyle = FormBorderStyle.None;
            obj_pledger.Dock = DockStyle.Fill;
            BodyPanel.Controls.Clear();
            BodyPanel.Controls.Add(obj_pledger);
            obj_pledger.Show();

        }

        Genuine_WS.Payment.Payment_Report.CityWise_Ledger obj_cityledger = new Genuine_WS.Payment.Payment_Report.CityWise_Ledger();
        private void BANK_MASTER_Click(object sender, EventArgs e)
        {
            if (obj_cityledger.IsDisposed)
            {
                obj_cityledger = new Genuine_WS.Payment.Payment_Report.CityWise_Ledger();
            }
            obj_cityledger.TopLevel = false;
            obj_cityledger.FormBorderStyle = FormBorderStyle.None;
            obj_cityledger.Dock = DockStyle.Fill;
            BodyPanel.Controls.Clear();
            BodyPanel.Controls.Add(obj_cityledger);
            obj_cityledger.Show();
        }

        Genuine_WS.Payment.Payment_Report.RouteWise_Ledger obj_routeledger = new Genuine_WS.Payment.Payment_Report.RouteWise_Ledger();
        private void button3_Click(object sender, EventArgs e)
        {
            if (obj_routeledger.IsDisposed)
            {
                obj_routeledger = new Genuine_WS.Payment.Payment_Report.RouteWise_Ledger();
            }
            obj_routeledger.TopLevel = false;
            obj_routeledger.FormBorderStyle = FormBorderStyle.None;
            obj_routeledger.Dock = DockStyle.Fill;
            BodyPanel.Controls.Clear();
            BodyPanel.Controls.Add(obj_routeledger);
            obj_routeledger.Show();
        }

        Genuine_WS.Payment.Payment_Report.Collection_Report obj_collledger = new Genuine_WS.Payment.Payment_Report.Collection_Report();
        private void button5_Click(object sender, EventArgs e)
        {
            if (obj_collledger.IsDisposed)
            {
                obj_collledger = new Genuine_WS.Payment.Payment_Report.Collection_Report();
            }
            obj_collledger.TopLevel = false;
            obj_collledger.FormBorderStyle = FormBorderStyle.None;
            obj_collledger.Dock = DockStyle.Fill;
            BodyPanel.Controls.Clear();
            BodyPanel.Controls.Add(obj_collledger);
            obj_collledger.Show();
        }


        Master.Balance_Entry obj_balentry = new Genuine_WS.Master.Balance_Entry();
        private void BALANCE_ENTRY_Click(object sender, EventArgs e)
        {
            if (obj_balentry.IsDisposed)
            {
                obj_balentry = new Genuine_WS.Master.Balance_Entry();
            }
            obj_balentry.TopLevel = false;
            obj_balentry.FormBorderStyle = FormBorderStyle.None;
            obj_balentry.Dock = DockStyle.Fill;
            BodyPanel.Controls.Clear();
            BodyPanel.Controls.Add(obj_balentry);
            obj_balentry.Show();
        }

        private void Payment_Menu_Load(object sender, EventArgs e)
        {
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

        private void button2_Click_1(object sender, EventArgs e)
        {
            Genuine_WS.Payment.Journal_Payment obj_journal = new Journal_Payment();
            //obj_paymentout.payid = -1;
            //obj_paymentout.status = "P";
            obj_journal.label1.Text = "JOURNAL ENTRY";
            //obj_paymentout.paymode = "JOURNAL ENTRY";
            if (obj_journal.IsDisposed)
            {
                obj_journal = new Journal_Payment();
            }
            obj_journal.TopLevel = false;
            obj_journal.FormBorderStyle = FormBorderStyle.None;
            obj_journal.Dock = DockStyle.Fill;
            BodyPanel.Controls.Clear();
            BodyPanel.Controls.Add(obj_journal);
            obj_journal.Show();
        }
    }
}

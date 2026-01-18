using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Genuine_WS.Properties;
//using Maintanence_Printing_Tool;

namespace Genuine_WS.Report
{
    public partial class SubMenu : Form
    {
        public SubMenu()
        {
            InitializeComponent(); 
        }

        string Layour_Color = "#15213a";
        string Hedaer_BgColor = "#15213a";
        string Hedaer_foreColor = "#8aa4af";

        string Button_Color = "#8aa4af";
        string Button_focusColor = "#FFFFFF";
        string Button_LossColor = "#8aa4af";
        Image Round = null;
        Image Up = null;
        Image Down = null;
        string Theem_ID = "";


        public void load_Main_Menu()
        {
            BodyPanel.Controls.Clear();
            if (dbfunction.Theme_Name.ToString().ToUpper().Equals("BLACK"))
            {
                Layour_Color = "#2C3B41";
                Hedaer_BgColor = "#1E282C";
                Hedaer_foreColor = "#e6eff5";

                Button_Color = "#8aa4af";
                Button_focusColor = "#FFFFFF";
                Button_LossColor = "#8aa4af";
                Round = global::Genuine_WS.Properties.Resources.Round1;
                Theem_ID = "";
                Up = global::Genuine_WS.Properties.Resources.Left_Arrow_;
                Down = global::Genuine_WS.Properties.Resources.Down_Arrow;
            }
            else if (dbfunction.Theme_Name.ToString().ToUpper().Equals("BLUE"))
            {
            Layour_Color = "#222c43";
            Hedaer_BgColor = "#15213a";
            Hedaer_foreColor = "#e6eff5";

            Button_Color = "#8aa4af";
            Button_focusColor = "#FFFFFF";
            Button_LossColor = "#8aa4af";
            Round = global::Genuine_WS.Properties.Resources.Round1;
            Theem_ID = "";
            Up = global::Genuine_WS.Properties.Resources.Left_Arrow_;
            Down = global::Genuine_WS.Properties.Resources.Down_Arrow;
            }
            else
            {

                Layour_Color = "#f5f5f6";
                Hedaer_BgColor = "#d7d8d9";
                Hedaer_foreColor = "#05283e";

                Button_Color = "#000000";
                Button_focusColor = "#d21f4c";
                Button_LossColor = "#323130";
                Round = global::Genuine_WS.Properties.Resources.Round2;
                Theem_ID = "1";
                Up = global::Genuine_WS.Properties.Resources.Left_Arrow1;
                Down = global::Genuine_WS.Properties.Resources.Down_Arrow1;
            }
            splitContainer1.SplitterDistance = 220;
            this.Height = (Screen.PrimaryScreen.WorkingArea.Height);
            this.Width = Screen.PrimaryScreen.WorkingArea.Width;
            this.Location = Screen.PrimaryScreen.WorkingArea.Location;

            Side_Panel.BackColor = ColorTranslator.FromHtml(Hedaer_BgColor);


            //string Query = "select * from MenuMaster order by Module,Menu_Order asc";
            //DataTable dmenu = dbfunction.getTable(Query);
            DataTable dt = dbfunction.dt_menus.Select("Module='Report' and ParentID=0 and hide=0").CopyToDataTable();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                try
                {
                    PictureBox Pic1 = new PictureBox();
                    Pic1.Cursor = System.Windows.Forms.Cursors.Hand;

                    string ico = dt.Rows[i]["Icon_Name"].ToString();

                    object O = Resources.ResourceManager.GetObject("" + ico);
                    Pic1.Image = (Image)O;
                    //   Pic1.Image = global::ERP.Properties.Resources.+"RightArrow";
                    Pic1.Location = new System.Drawing.Point(7, 7);

                    Pic1.Name = "_Picture" + i;
                    Pic1.Size = new System.Drawing.Size(21, 20);
                    Pic1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
                    Pic1.TabIndex = 2;
                    Pic1.TabStop = false;

                    PictureBox Pic2 = new PictureBox();
                    Pic2.Cursor = System.Windows.Forms.Cursors.Hand;
                    Pic2.Image = Up;
                    Pic2.Location = new System.Drawing.Point(185, 8);
                    Pic2.Name = "_Pic" + i;
                    Pic2.Tag = "Left";
                    Pic2.Size = new System.Drawing.Size(23, 19);
                    Pic2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
                    Pic2.TabIndex = 2;
                    Pic2.TabStop = false;
                    Pic2.Click += new System.EventHandler(this.P_Click);
                    Label L = new Label();

                    L.AutoSize = true;
                    L.Cursor = System.Windows.Forms.Cursors.Hand;
                    L.ForeColor = ColorTranslator.FromHtml(Hedaer_foreColor);
                    L.Location = new System.Drawing.Point(33, 8);
                    L.Name = "_label" + i;
                    L.Size = new System.Drawing.Size(63, 10);
                    L.TabIndex = 1;
                    L.Click += new System.EventHandler(this.LB_Click);
                    L.Text = "" + dt.Rows[i]["Menu_Name"].ToString();

                    Panel Pan = new Panel();
                    Pan.Controls.Add(Pic1);
                    Pan.Controls.Add(L);
                    Pan.Controls.Add(Pic2);
                    Pan.Margin = new System.Windows.Forms.Padding(0);
                    Pan.Cursor = System.Windows.Forms.Cursors.Hand;
                    Pan.Font = new System.Drawing.Font("verdana", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(4)));
                    Pan.Location = new System.Drawing.Point(0, 0);
                    Pan.BackColor = ColorTranslator.FromHtml(Hedaer_BgColor);
                    Pan.Name = "_panel" + i;
                    Pan.Size = new System.Drawing.Size(230, 40);

                    Pan.Click += new System.EventHandler(this.PN_Click);
                    Pan.TabIndex = 1;
                    Pan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                            | System.Windows.Forms.AnchorStyles.Right)));

                    FlowLayoutPanel L1 = new FlowLayoutPanel();
                    L1.Location = new System.Drawing.Point(0, 0);
                    L1.Margin = new System.Windows.Forms.Padding(0);
                    L1.Name = "_FL" + i;
                    L1.AutoSize = true;
                    L1.TabIndex = 0;
                    L1.BackColor = ColorTranslator.FromHtml(Layour_Color);
                    L1.Controls.Add(Pan);


                    this.Side_Panel.Controls.Add(L1);


                    //Query = "select * from S_Menu_Master" + //dbFunctions.Company_ID_ +
                    //   " left outer join S_Rights_Master" + //dbFunctions.Company_ID_ + 
                    //   " on RA_Menu_ID=MM_ID  where " +
                    //   " MM_Status='A' and MM_ParentID=" + dt.Rows[i][0].ToString() + "      " +
                    //   " and  RA_Rights_ID=" + dbFunctions.rights + " and RA_Display=1    " +
                    //   //" and MM_Module1 IN " + dbFunctions.Manu_Module + " " +
                    //   " order by MM_Menu_Order ";
                    //string Menu_Rights = "Active";
                    //try
                    //{
                    //    DataTable drifh = dbfunction.dt_rightsassign.Select("Menu=" + dt.Rows[i]["Menu"].ToString() + "").CopyToDataTable();
                    //    Menu_Rights = "In-Active";
                    //}
                    //catch { }
                    //if (Menu_Rights == "Active")
                    {
                        DataTable ds = dbfunction.dt_menus.Select("ParentID=" + dt.Rows[i]["Id"].ToString() + "").CopyToDataTable(); //dbFunctions.getTable(Query);

                        int x = 0;
                        for (int j = 0; j < ds.Rows.Count; j++)
                        {
                            Button B = new System.Windows.Forms.Button();

                            B.FlatAppearance.BorderSize = 0;
                            B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                            B.Font = new System.Drawing.Font("verdana", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                            B.ForeColor = ColorTranslator.FromHtml(Hedaer_foreColor);
                            B.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
                            B.Location = new System.Drawing.Point(10, 38);
                            B.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
                            B.Image = Round;
                            B.Size = new System.Drawing.Size(217, 31);
                            B.TabIndex = 0;
                            B.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
                            B.UseVisualStyleBackColor = true;
                            B.Tag = "Inactive";
                            B.Name = "_" + ds.Rows[j]["link"].ToString();
                            B.Text = "    " + ds.Rows[j]["Menu_Name"].ToString();

                            B.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                                | System.Windows.Forms.AnchorStyles.Right)));

                            B.Click += new System.EventHandler(this.B_Click);
                            B.MouseEnter += new EventHandler(this.B_MouseEnter);
                            B.MouseLeave += new EventHandler(this.B_MouseLeave);


                            L1.Controls.Add(B);
                        }
                    }

                }
                catch { }
            }
            hide_Button();
        }



        public void hide_Button()
        {
            foreach (Control ctrl in this.Side_Panel.Controls)
            {
                foreach (Control ctrls in ctrl.Controls)
                {
                    if (ctrls.GetType() == typeof(Button))
                    {
                        // ctrl.ForeColor = System.Drawing.Color.ControlText;
                        if (ctrls.Height == 31)
                        {
                            ctrls.Visible = false;
                            ctrls.ForeColor = ColorTranslator.FromHtml(Button_LossColor);
                            ctrls.Tag = "Inactive";
                        }
                    }
                }
            }
        }

       public void Inactive_Tag()
       {
           foreach (Control ctrl in this.Side_Panel.Controls)
           {



               foreach (Control ctrls in ctrl.Controls)
               {
                   if (ctrls.GetType() == typeof(Button))
                   {
                       // ctrl.ForeColor = System.Drawing.Color.ControlText;
                       if (ctrls.Height == 31)
                       {
                           ctrls.ForeColor = ColorTranslator.FromHtml(Button_LossColor);
                           ctrls.Tag = "Inactive";
                       }
                   }


               }
           }

       }

       private void B_MouseEnter(object sender, EventArgs e)
       {
           Button b = sender as Button;
           b.ForeColor = ColorTranslator.FromHtml(Button_focusColor);
       }
       private void B_MouseLeave(object sender, EventArgs e)
       {

           Button b = sender as Button;
           if (b.Tag.ToString() != "Active")
           {
               b.ForeColor = ColorTranslator.FromHtml(Button_LossColor);
           }
       }

       private void P_Click(object sender, EventArgs e)
       {
           hide_Button();

           var button = sender as PictureBox;

           
           string data = button.Name;

           foreach (Control ctrl in this.Side_Panel.Controls)
           {
               if (ctrl.Name == data.Replace("_Pic", "_FL") )
               {
                   Image img = Down;

                 if (button.Tag.ToString().Equals("Down"))
                 {
                     button.Image = Up;
                     button.Tag = "Left";

                     foreach (Control ctrls in ctrl.Controls)
                     {
                         if (ctrls.GetType() == typeof(Button))
                         {
                             // ctrl.ForeColor = System.Drawing.Color.ControlText;
                             if (ctrls.Height == 31)
                             {
                                 ctrls.Visible = false;
                             }
                         }
                     }
                 }
                 else
                 {
                     button.Tag = "Down";
                     button.Image = Down;

                     foreach (Control ctrls in ctrl.Controls)
                     {
                         if (ctrls.GetType() == typeof(Button))
                         {
                             // ctrl.ForeColor = System.Drawing.Color.ControlText;
                             if (ctrls.Height == 31)
                             {
                                 ctrls.Visible = true;
                             }
                         }
                     }
                 }

                  
               }


           }

           
       }


       private void PN_Click(object sender, EventArgs e)
       {
           hide_Button();

           Panel p=sender as Panel;

           var button = this.Controls.Find(p.Name.ToString().Replace("_panel", "_Pic"), true).FirstOrDefault() as PictureBox;


           string data = button.Name;

           foreach (Control ctrl in this.Side_Panel.Controls)
           {
               if (ctrl.Name == data.Replace("_Pic", "_FL"))
               {
                   Image img = Down;

                   if (button.Tag.ToString().Equals("Down"))
                   {
                       button.Image = Up;
                       button.Tag = "Left";

                       foreach (Control ctrls in ctrl.Controls)
                       {
                           if (ctrls.GetType() == typeof(Button))
                           {
                               // ctrl.ForeColor = System.Drawing.Color.ControlText;
                               if (ctrls.Height == 31)
                               {
                                   ctrls.Visible = false;
                               }
                           }
                       }
                   }
                   else
                   {
                       button.Tag = "Down";
                       button.Image = Down;

                       foreach (Control ctrls in ctrl.Controls)
                       {
                           if (ctrls.GetType() == typeof(Button))
                           {
                               // ctrl.ForeColor = System.Drawing.Color.ControlText;
                               if (ctrls.Height == 31)
                               {
                                   ctrls.Visible = true;
                               }
                           }
                       }
                   }


               }


           }


       }

       private void LB_Click(object sender, EventArgs e)
       {
           hide_Button();

           Label p = sender as Label;
           //string s = p.Name;

           var button = this.Controls.Find(p.Name.ToString().Replace("_label", "_Pic"), true).FirstOrDefault() as PictureBox;


           string data = button.Name;

           foreach (Control ctrl in this.Side_Panel.Controls)
           {
               if (ctrl.Name == data.Replace("_Pic", "_FL"))
               {
                   Image img = Down;

                   if (button.Tag.ToString().Equals("Down"))
                   {
                       button.Image = Up;
                       button.Tag = "Left";

                       foreach (Control ctrls in ctrl.Controls)
                       {
                           if (ctrls.GetType() == typeof(Button))
                           {
                               // ctrl.ForeColor = System.Drawing.Color.ControlText;
                               if (ctrls.Height == 31)
                               {
                                   ctrls.Visible = false;
                               }
                           }
                       }
                   }
                   else
                   {
                       button.Tag = "Down";
                       button.Image = Down;

                       foreach (Control ctrls in ctrl.Controls)
                       {
                           if (ctrls.GetType() == typeof(Button))
                           {
                               // ctrl.ForeColor = System.Drawing.Color.ControlText;
                               if (ctrls.Height == 31)
                               {
                                   ctrls.Visible = true;
                               }
                           }
                       }
                   }


               }


           }


       }




        private void B_Click(object sender, EventArgs e)
        {
            try
            {
                //  change_Color(sender);
                Inactive_Tag();
                var button = (Button)sender;
                button.Tag = "Active";
                button.ForeColor = ColorTranslator.FromHtml(Button_focusColor);
                string Menu_Name = "Genuine_WS." + button.Name.ToString().Substring(1, button.Name.ToString().Length - 1);

                // nextForm2.ShowDialog();
                //Ledger_Master ObjContributor_Master = new Ledger_Master();

                BodyPanel.Controls.Clear();


                Type CAType = Type.GetType(" " + Menu_Name);
                Form nextForm2 = new Form();// (Form)Activator.CreateInstance(CAType);



                string[] s = Menu_Name.Split('.');

                try
                {
                    if (s[2].Equals("Expenses_Report"))
                    {
                        Expenses.Expenses_Report obj_exp = new Genuine_WS.Expenses.Expenses_Report();
                        obj_exp.exptype = "OUT";
                        obj_exp.label1.Text = "Category-Wise Expenses";
                        nextForm2 = obj_exp;
                    }
                    else if (s[2].Equals("Income_Report"))
                    {
                        Expenses.Expenses_Report obj_exp = new Genuine_WS.Expenses.Expenses_Report();
                        obj_exp.exptype = "IN";
                        obj_exp.label1.Text = "Category-Wise Income";
                        nextForm2 = obj_exp;
                    }
                    else if (s[2].Equals("Income_GroupReport"))
                    {
                        Expenses.Group_WiseReport obj_exp = new Genuine_WS.Expenses.Group_WiseReport();
                        obj_exp.exptype = "IN";
                        obj_exp.label1.Text = "Group-Wise Income";
                        nextForm2 = obj_exp;
                    }
                    else if (s[2].Equals("Group_WiseReport"))
                    {
                        Expenses.Group_WiseReport obj_exp = new Genuine_WS.Expenses.Group_WiseReport();
                        obj_exp.exptype = "OUT";
                        obj_exp.label1.Text = "Group-Wise Expense";
                        nextForm2 = obj_exp;
                    }
                    else if (s[2].Equals("Income_PartyWise"))
                    {
                        Expenses.Party_Wise_Report obj_exp = new Genuine_WS.Expenses.Party_Wise_Report();
                        obj_exp.exptype = "IN";
                        obj_exp.label1.Text = "Party-Wise Income Report";
                        nextForm2 = obj_exp;
                    }
                    else if (s[2].Equals("Expense_PartyWise"))
                    {
                        Expenses.Party_Wise_Report obj_exp = new Genuine_WS.Expenses.Party_Wise_Report();
                        obj_exp.exptype = "OUT";
                        obj_exp.label1.Text = "Party-Wise Expense Report";
                        nextForm2 = obj_exp;
                    }
                    else if (s[3].Equals("IRET_Report"))
                    {
                        Transaction.Production_Report.IE_Report obj = new Genuine_WS.Transaction.Production_Report.IE_Report();
                        obj.ie_status = "IR";
                        obj.label3.Text = "Issue Return Report";
                        nextForm2 = obj;
                    }
                    else if (s[3].Equals("IR_Prodwise"))
                    {
                        Transaction.Production_Report.IE_Prodwise obj = new Genuine_WS.Transaction.Production_Report.IE_Prodwise();
                        obj.ie_status = "IR";
                        obj.label3.Text = "Issue Return Product-Wise";
                        nextForm2 = obj;
                    }
                    else
                    {
                        nextForm2 = (Form)Activator.CreateInstance(CAType);
                    }
                }
                catch 
                {
                    nextForm2 = (Form)Activator.CreateInstance(CAType); 
                }
                nextForm2.TopLevel = false;
                nextForm2.FormBorderStyle = FormBorderStyle.None;
                nextForm2.Dock = DockStyle.Fill;
                BodyPanel.Controls.Add(nextForm2);
                //dbfunction.FormName = nextForm2.Name;
                nextForm2.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show("" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        
      

        private void Main_KeyDown(object sender, KeyEventArgs e)
        {
            
            if (e.KeyCode == Keys.F5)
            {
                if (splitContainer1.SplitterDistance <= 35)
                {
                    Menu_Action(true);
                }
                else
                {
                    Menu_Action(false);
                }
            }

        }

        public void Menu_Action(bool isdisplay)
        {
            if (isdisplay)
            {
                splitContainer1.SplitterDistance = 220;
               // splitContainer1.Panel1.Show();
                //splitContainer1.Panel1.BackColor = Color.DimGray;

            }
            else
            {
                splitContainer1.SplitterDistance = 35;
                //splitContainer1.Panel1.Hide();
                //splitContainer1.Panel1.BackColor = Color.DimGray;
            }
        }

        private void SubMenu_Load(object sender, EventArgs e)
        {
            
        }

        private void BodyPanel_Paint(object sender, PaintEventArgs e)
        {

        }


     
    }
}

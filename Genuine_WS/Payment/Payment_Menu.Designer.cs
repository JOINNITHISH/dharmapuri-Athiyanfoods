namespace Genuine_WS.Payment
{
    partial class Payment_Menu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payment_Menu));
            this.Sidepanel = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.panel_Child = new System.Windows.Forms.Panel();
            this.BodyPanel = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.Mainpanel = new System.Windows.Forms.Panel();
            this.Collection_Report = new System.Windows.Forms.Button();
            this.RouteWise_Balance = new System.Windows.Forms.Button();
            this.CityWise_Report = new System.Windows.Forms.Button();
            this.Party_Ledger = new System.Windows.Forms.Button();
            this.General_Ledger = new System.Windows.Forms.Button();
            this.Balance_Sheet = new System.Windows.Forms.Button();
            this.Balance_Entry = new System.Windows.Forms.Button();
            this.Journal_Entry = new System.Windows.Forms.Button();
            this.Payment_OUT = new System.Windows.Forms.Button();
            this.Payment_IN = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panel_Child.SuspendLayout();
            this.Mainpanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // Sidepanel
            // 
            this.Sidepanel.BackColor = System.Drawing.Color.Yellow;
            this.Sidepanel.Location = new System.Drawing.Point(0, 0);
            this.Sidepanel.Name = "Sidepanel";
            this.Sidepanel.Size = new System.Drawing.Size(8, 37);
            this.Sidepanel.TabIndex = 2;
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Blue;
            this.label5.Location = new System.Drawing.Point(582, 288);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(118, 23);
            this.label5.TabIndex = 503;
            this.label5.Text = "TOTAL AGENT";
            this.label5.Visible = false;
            // 
            // panel_Child
            // 
            this.panel_Child.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.panel_Child.Controls.Add(this.BodyPanel);
            this.panel_Child.Controls.Add(this.label5);
            this.panel_Child.Controls.Add(this.label3);
            this.panel_Child.Controls.Add(this.label4);
            this.panel_Child.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_Child.Location = new System.Drawing.Point(169, 0);
            this.panel_Child.Margin = new System.Windows.Forms.Padding(4);
            this.panel_Child.Name = "panel_Child";
            this.panel_Child.Size = new System.Drawing.Size(776, 526);
            this.panel_Child.TabIndex = 10;
            // 
            // BodyPanel
            // 
            this.BodyPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.BodyPanel.BackColor = System.Drawing.Color.Honeydew;
            this.BodyPanel.Location = new System.Drawing.Point(3, 3);
            this.BodyPanel.Name = "BodyPanel";
            this.BodyPanel.Size = new System.Drawing.Size(770, 520);
            this.BodyPanel.TabIndex = 508;
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label3.Location = new System.Drawing.Point(517, 132);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 23);
            this.label3.TabIndex = 497;
            this.label3.Text = "JOB-WORK";
            this.label3.Visible = false;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label4.Location = new System.Drawing.Point(134, 132);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(135, 23);
            this.label4.TabIndex = 493;
            this.label4.Text = "RAW MATERIAL";
            this.label4.Visible = false;
            // 
            // Mainpanel
            // 
            this.Mainpanel.AutoScroll = true;
            this.Mainpanel.BackColor = System.Drawing.Color.Honeydew;
            this.Mainpanel.Controls.Add(this.Collection_Report);
            this.Mainpanel.Controls.Add(this.RouteWise_Balance);
            this.Mainpanel.Controls.Add(this.CityWise_Report);
            this.Mainpanel.Controls.Add(this.Party_Ledger);
            this.Mainpanel.Controls.Add(this.Sidepanel);
            this.Mainpanel.Controls.Add(this.General_Ledger);
            this.Mainpanel.Controls.Add(this.Balance_Sheet);
            this.Mainpanel.Controls.Add(this.Balance_Entry);
            this.Mainpanel.Controls.Add(this.Journal_Entry);
            this.Mainpanel.Controls.Add(this.Payment_OUT);
            this.Mainpanel.Controls.Add(this.Payment_IN);
            this.Mainpanel.Controls.Add(this.button1);
            this.Mainpanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.Mainpanel.Location = new System.Drawing.Point(0, 0);
            this.Mainpanel.Margin = new System.Windows.Forms.Padding(4);
            this.Mainpanel.MaximumSize = new System.Drawing.Size(169, 1064);
            this.Mainpanel.MinimumSize = new System.Drawing.Size(50, 1064);
            this.Mainpanel.Name = "Mainpanel";
            this.Mainpanel.Size = new System.Drawing.Size(169, 1064);
            this.Mainpanel.TabIndex = 9;
            // 
            // Collection_Report
            // 
            this.Collection_Report.BackColor = System.Drawing.Color.Linen;
            this.Collection_Report.Dock = System.Windows.Forms.DockStyle.Top;
            this.Collection_Report.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.Collection_Report.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Collection_Report.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Collection_Report.ForeColor = System.Drawing.Color.Black;
            this.Collection_Report.Image = ((System.Drawing.Image)(resources.GetObject("Collection_Report.Image")));
            this.Collection_Report.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Collection_Report.Location = new System.Drawing.Point(0, 400);
            this.Collection_Report.Name = "Collection_Report";
            this.Collection_Report.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.Collection_Report.Size = new System.Drawing.Size(169, 40);
            this.Collection_Report.TabIndex = 38;
            this.Collection_Report.Text = "       Collection Rep";
            this.Collection_Report.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Collection_Report.UseVisualStyleBackColor = false;
            this.Collection_Report.Click += new System.EventHandler(this.button5_Click);
            // 
            // RouteWise_Balance
            // 
            this.RouteWise_Balance.BackColor = System.Drawing.Color.Linen;
            this.RouteWise_Balance.Dock = System.Windows.Forms.DockStyle.Top;
            this.RouteWise_Balance.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.RouteWise_Balance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RouteWise_Balance.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RouteWise_Balance.ForeColor = System.Drawing.Color.Black;
            this.RouteWise_Balance.Image = ((System.Drawing.Image)(resources.GetObject("RouteWise_Balance.Image")));
            this.RouteWise_Balance.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.RouteWise_Balance.Location = new System.Drawing.Point(0, 360);
            this.RouteWise_Balance.Name = "RouteWise_Balance";
            this.RouteWise_Balance.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.RouteWise_Balance.Size = new System.Drawing.Size(169, 40);
            this.RouteWise_Balance.TabIndex = 36;
            this.RouteWise_Balance.Text = "       Route-Wise Bal";
            this.RouteWise_Balance.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.RouteWise_Balance.UseVisualStyleBackColor = false;
            this.RouteWise_Balance.Click += new System.EventHandler(this.button3_Click);
            // 
            // CityWise_Report
            // 
            this.CityWise_Report.BackColor = System.Drawing.Color.Linen;
            this.CityWise_Report.Dock = System.Windows.Forms.DockStyle.Top;
            this.CityWise_Report.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.CityWise_Report.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CityWise_Report.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CityWise_Report.ForeColor = System.Drawing.Color.Black;
            this.CityWise_Report.Image = ((System.Drawing.Image)(resources.GetObject("CityWise_Report.Image")));
            this.CityWise_Report.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.CityWise_Report.Location = new System.Drawing.Point(0, 320);
            this.CityWise_Report.Name = "CityWise_Report";
            this.CityWise_Report.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.CityWise_Report.Size = new System.Drawing.Size(169, 40);
            this.CityWise_Report.TabIndex = 32;
            this.CityWise_Report.Text = "        City-Wise Rep";
            this.CityWise_Report.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.CityWise_Report.UseVisualStyleBackColor = false;
            this.CityWise_Report.Click += new System.EventHandler(this.BANK_MASTER_Click);
            // 
            // Party_Ledger
            // 
            this.Party_Ledger.BackColor = System.Drawing.Color.Linen;
            this.Party_Ledger.Dock = System.Windows.Forms.DockStyle.Top;
            this.Party_Ledger.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.Party_Ledger.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Party_Ledger.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Party_Ledger.ForeColor = System.Drawing.Color.Black;
            this.Party_Ledger.Image = ((System.Drawing.Image)(resources.GetObject("Party_Ledger.Image")));
            this.Party_Ledger.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Party_Ledger.Location = new System.Drawing.Point(0, 280);
            this.Party_Ledger.Name = "Party_Ledger";
            this.Party_Ledger.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.Party_Ledger.Size = new System.Drawing.Size(169, 40);
            this.Party_Ledger.TabIndex = 29;
            this.Party_Ledger.Text = "       Party Ledger";
            this.Party_Ledger.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Party_Ledger.UseVisualStyleBackColor = false;
            this.Party_Ledger.Click += new System.EventHandler(this.CUSTOMER_MASTER_Click);
            // 
            // General_Ledger
            // 
            this.General_Ledger.BackColor = System.Drawing.Color.Linen;
            this.General_Ledger.Dock = System.Windows.Forms.DockStyle.Top;
            this.General_Ledger.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.General_Ledger.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.General_Ledger.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.General_Ledger.ForeColor = System.Drawing.Color.Black;
            this.General_Ledger.Image = ((System.Drawing.Image)(resources.GetObject("General_Ledger.Image")));
            this.General_Ledger.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.General_Ledger.Location = new System.Drawing.Point(0, 240);
            this.General_Ledger.Name = "General_Ledger";
            this.General_Ledger.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.General_Ledger.Size = new System.Drawing.Size(169, 40);
            this.General_Ledger.TabIndex = 31;
            this.General_Ledger.Text = "       General Ledger";
            this.General_Ledger.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.General_Ledger.UseVisualStyleBackColor = false;
            this.General_Ledger.Click += new System.EventHandler(this.EXPENSE_MASTER_Click);
            // 
            // Balance_Sheet
            // 
            this.Balance_Sheet.BackColor = System.Drawing.Color.Linen;
            this.Balance_Sheet.Dock = System.Windows.Forms.DockStyle.Top;
            this.Balance_Sheet.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.Balance_Sheet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Balance_Sheet.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Balance_Sheet.ForeColor = System.Drawing.Color.Black;
            this.Balance_Sheet.Image = ((System.Drawing.Image)(resources.GetObject("Balance_Sheet.Image")));
            this.Balance_Sheet.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Balance_Sheet.Location = new System.Drawing.Point(0, 200);
            this.Balance_Sheet.Name = "Balance_Sheet";
            this.Balance_Sheet.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.Balance_Sheet.Size = new System.Drawing.Size(169, 40);
            this.Balance_Sheet.TabIndex = 30;
            this.Balance_Sheet.Text = "       Balance Sheet";
            this.Balance_Sheet.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Balance_Sheet.UseVisualStyleBackColor = false;
            this.Balance_Sheet.Click += new System.EventHandler(this.GROUP_MASTER_Click);
            // 
            // Balance_Entry
            // 
            this.Balance_Entry.BackColor = System.Drawing.Color.Linen;
            this.Balance_Entry.Dock = System.Windows.Forms.DockStyle.Top;
            this.Balance_Entry.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.Balance_Entry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Balance_Entry.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Balance_Entry.ForeColor = System.Drawing.Color.Black;
            this.Balance_Entry.Image = ((System.Drawing.Image)(resources.GetObject("Balance_Entry.Image")));
            this.Balance_Entry.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Balance_Entry.Location = new System.Drawing.Point(0, 160);
            this.Balance_Entry.Name = "Balance_Entry";
            this.Balance_Entry.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.Balance_Entry.Size = new System.Drawing.Size(169, 40);
            this.Balance_Entry.TabIndex = 40;
            this.Balance_Entry.Text = "         Balance Entry";
            this.Balance_Entry.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Balance_Entry.UseVisualStyleBackColor = false;
            this.Balance_Entry.Click += new System.EventHandler(this.BALANCE_ENTRY_Click);
            // 
            // Journal_Entry
            // 
            this.Journal_Entry.BackColor = System.Drawing.Color.Linen;
            this.Journal_Entry.Dock = System.Windows.Forms.DockStyle.Top;
            this.Journal_Entry.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.Journal_Entry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Journal_Entry.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Journal_Entry.ForeColor = System.Drawing.Color.Black;
            this.Journal_Entry.Image = ((System.Drawing.Image)(resources.GetObject("Journal_Entry.Image")));
            this.Journal_Entry.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Journal_Entry.Location = new System.Drawing.Point(0, 120);
            this.Journal_Entry.Name = "Journal_Entry";
            this.Journal_Entry.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.Journal_Entry.Size = new System.Drawing.Size(169, 40);
            this.Journal_Entry.TabIndex = 41;
            this.Journal_Entry.Text = "         Journal Entry";
            this.Journal_Entry.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Journal_Entry.UseVisualStyleBackColor = false;
            this.Journal_Entry.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // Payment_OUT
            // 
            this.Payment_OUT.BackColor = System.Drawing.Color.Linen;
            this.Payment_OUT.Dock = System.Windows.Forms.DockStyle.Top;
            this.Payment_OUT.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.Payment_OUT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Payment_OUT.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Payment_OUT.ForeColor = System.Drawing.Color.Black;
            this.Payment_OUT.Image = ((System.Drawing.Image)(resources.GetObject("Payment_OUT.Image")));
            this.Payment_OUT.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Payment_OUT.Location = new System.Drawing.Point(0, 80);
            this.Payment_OUT.Name = "Payment_OUT";
            this.Payment_OUT.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.Payment_OUT.Size = new System.Drawing.Size(169, 40);
            this.Payment_OUT.TabIndex = 37;
            this.Payment_OUT.Text = "       Payment OUT";
            this.Payment_OUT.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Payment_OUT.UseVisualStyleBackColor = false;
            this.Payment_OUT.Click += new System.EventHandler(this.button4_Click);
            // 
            // Payment_IN
            // 
            this.Payment_IN.BackColor = System.Drawing.Color.Linen;
            this.Payment_IN.Dock = System.Windows.Forms.DockStyle.Top;
            this.Payment_IN.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.Payment_IN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Payment_IN.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Payment_IN.ForeColor = System.Drawing.Color.Black;
            this.Payment_IN.Image = ((System.Drawing.Image)(resources.GetObject("Payment_IN.Image")));
            this.Payment_IN.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Payment_IN.Location = new System.Drawing.Point(0, 40);
            this.Payment_IN.Name = "Payment_IN";
            this.Payment_IN.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.Payment_IN.Size = new System.Drawing.Size(169, 40);
            this.Payment_IN.TabIndex = 35;
            this.Payment_IN.Text = "       Payment IN";
            this.Payment_IN.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Payment_IN.UseVisualStyleBackColor = false;
            this.Payment_IN.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(68)))), ((int)(((byte)(100)))));
            this.button1.Dock = System.Windows.Forms.DockStyle.Top;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.button1.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(0, 0);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.button1.Size = new System.Drawing.Size(169, 40);
            this.button1.TabIndex = 33;
            this.button1.Text = "       PAYMENT MENU";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // Payment_Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(945, 526);
            this.Controls.Add(this.panel_Child);
            this.Controls.Add(this.Mainpanel);
            this.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Payment_Menu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Payment_Menu";
            this.Load += new System.EventHandler(this.Payment_Menu_Load);
            this.panel_Child.ResumeLayout(false);
            this.panel_Child.PerformLayout();
            this.Mainpanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Payment_OUT;
        private System.Windows.Forms.Panel Sidepanel;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button CityWise_Report;
        private System.Windows.Forms.Button General_Ledger;
        private System.Windows.Forms.Button Balance_Sheet;
        private System.Windows.Forms.Button Party_Ledger;
        private System.Windows.Forms.Panel panel_Child;
        private System.Windows.Forms.Panel BodyPanel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button Payment_IN;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button RouteWise_Balance;
        private System.Windows.Forms.Panel Mainpanel;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button Collection_Report;
        private System.Windows.Forms.Button Balance_Entry;
        private System.Windows.Forms.Button Journal_Entry;
    }
}
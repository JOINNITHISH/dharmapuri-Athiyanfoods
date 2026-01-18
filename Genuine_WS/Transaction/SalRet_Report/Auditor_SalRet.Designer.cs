namespace Genuine_WS.Transaction.SalRet_Report
{
    partial class Auditor_SalRet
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Auditor_SalRet));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.cmb_Branch = new System.Windows.Forms.ComboBox();
            this.txt_Search = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.FDate = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.TDate = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.cmb_City = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_NetAmt = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.radioAnnexue = new System.Windows.Forms.RadioButton();
            this.radioB2C = new System.Windows.Forms.RadioButton();
            this.radio_B2B = new System.Windows.Forms.RadioButton();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.radioHSN = new System.Windows.Forms.RadioButton();
            this.radioGST = new System.Windows.Forms.RadioButton();
            this.radioGSTPer = new System.Windows.Forms.RadioButton();
            this.radioGSTVal = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.LavenderBlush;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.Location = new System.Drawing.Point(7, 151);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1071, 297);
            this.dataGridView1.TabIndex = 493;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // button1
            // 
            this.button1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.button1.BackColor = System.Drawing.Color.Maroon;
            this.button1.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Yellow;
            this.button1.Location = new System.Drawing.Point(686, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(97, 40);
            this.button1.TabIndex = 490;
            this.button1.Text = "Show";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label4.Location = new System.Drawing.Point(9, 114);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(72, 23);
            this.label4.TabIndex = 492;
            this.label4.Text = "Search :";
            // 
            // cmb_Branch
            // 
            this.cmb_Branch.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cmb_Branch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_Branch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_Branch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmb_Branch.DisplayMember = "vEnglishname";
            this.cmb_Branch.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.cmb_Branch.FormattingEnabled = true;
            this.cmb_Branch.Location = new System.Drawing.Point(89, 63);
            this.cmb_Branch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_Branch.Name = "cmb_Branch";
            this.cmb_Branch.Size = new System.Drawing.Size(502, 33);
            this.cmb_Branch.TabIndex = 482;
            this.cmb_Branch.ValueMember = "vEnglishname";
            this.cmb_Branch.SelectedIndexChanged += new System.EventHandler(this.cmb_City_SelectedIndexChanged);
            // 
            // txt_Search
            // 
            this.txt_Search.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txt_Search.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.txt_Search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Search.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Search.Location = new System.Drawing.Point(89, 110);
            this.txt_Search.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Search.Name = "txt_Search";
            this.txt_Search.Size = new System.Drawing.Size(348, 33);
            this.txt_Search.TabIndex = 485;
            this.txt_Search.TextChanged += new System.EventHandler(this.txt_Search_TextChanged);
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label6.Location = new System.Drawing.Point(-2, 68);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(88, 23);
            this.label6.TabIndex = 490;
            this.label6.Text = "BRANCH :";
            // 
            // FDate
            // 
            this.FDate.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.FDate.CalendarFont = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FDate.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FDate.Location = new System.Drawing.Point(317, 17);
            this.FDate.Name = "FDate";
            this.FDate.Size = new System.Drawing.Size(133, 30);
            this.FDate.TabIndex = 503;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(201, 20);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(114, 23);
            this.label1.TabIndex = 504;
            this.label1.Text = "FROM DATE :";
            // 
            // TDate
            // 
            this.TDate.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.TDate.CalendarFont = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TDate.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TDate.Location = new System.Drawing.Point(544, 17);
            this.TDate.Name = "TDate";
            this.TDate.Size = new System.Drawing.Size(133, 30);
            this.TDate.TabIndex = 505;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label2.Location = new System.Drawing.Point(453, 20);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 23);
            this.label2.TabIndex = 506;
            this.label2.Text = "TO DATE :";
            // 
            // cmb_City
            // 
            this.cmb_City.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cmb_City.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_City.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_City.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmb_City.DisplayMember = "vEnglishname";
            this.cmb_City.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.cmb_City.FormattingEnabled = true;
            this.cmb_City.Location = new System.Drawing.Point(654, 63);
            this.cmb_City.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_City.Name = "cmb_City";
            this.cmb_City.Size = new System.Drawing.Size(290, 33);
            this.cmb_City.TabIndex = 507;
            this.cmb_City.ValueMember = "vEnglishname";
            this.cmb_City.SelectedIndexChanged += new System.EventHandler(this.cmb_City_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label3.Location = new System.Drawing.Point(595, 69);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 23);
            this.label3.TabIndex = 508;
            this.label3.Text = "CITY :";
            // 
            // txt_NetAmt
            // 
            this.txt_NetAmt.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txt_NetAmt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.txt_NetAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_NetAmt.Font = new System.Drawing.Font("Century Gothic", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_NetAmt.Location = new System.Drawing.Point(803, 478);
            this.txt_NetAmt.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_NetAmt.Name = "txt_NetAmt";
            this.txt_NetAmt.Size = new System.Drawing.Size(275, 53);
            this.txt_NetAmt.TabIndex = 511;
            this.txt_NetAmt.Text = "0.00";
            this.txt_NetAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label5.Location = new System.Drawing.Point(883, 450);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(121, 23);
            this.label5.TabIndex = 512;
            this.label5.Text = "NET AMOUNT";
            // 
            // radioAnnexue
            // 
            this.radioAnnexue.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.radioAnnexue.AutoSize = true;
            this.radioAnnexue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioAnnexue.Location = new System.Drawing.Point(953, 115);
            this.radioAnnexue.Name = "radioAnnexue";
            this.radioAnnexue.Size = new System.Drawing.Size(110, 25);
            this.radioAnnexue.TabIndex = 523;
            this.radioAnnexue.TabStop = true;
            this.radioAnnexue.Text = "Annexue II";
            this.radioAnnexue.UseVisualStyleBackColor = true;
            this.radioAnnexue.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged_1);
            // 
            // radioB2C
            // 
            this.radioB2C.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.radioB2C.AutoSize = true;
            this.radioB2C.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioB2C.Location = new System.Drawing.Point(895, 115);
            this.radioB2C.Name = "radioB2C";
            this.radioB2C.Size = new System.Drawing.Size(57, 25);
            this.radioB2C.TabIndex = 522;
            this.radioB2C.TabStop = true;
            this.radioB2C.Text = "B2C";
            this.radioB2C.UseVisualStyleBackColor = true;
            this.radioB2C.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged_1);
            // 
            // radio_B2B
            // 
            this.radio_B2B.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.radio_B2B.AutoSize = true;
            this.radio_B2B.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radio_B2B.Location = new System.Drawing.Point(838, 115);
            this.radio_B2B.Name = "radio_B2B";
            this.radio_B2B.Size = new System.Drawing.Size(57, 25);
            this.radio_B2B.TabIndex = 521;
            this.radio_B2B.TabStop = true;
            this.radio_B2B.Text = "B2B";
            this.radio_B2B.UseVisualStyleBackColor = true;
            this.radio_B2B.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged_1);
            // 
            // button3
            // 
            this.button3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.button3.BackColor = System.Drawing.Color.White;
            this.button3.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.Yellow;
            this.button3.Image = ((System.Drawing.Image)(resources.GetObject("button3.Image")));
            this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button3.Location = new System.Drawing.Point(951, 56);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(125, 40);
            this.button3.TabIndex = 510;
            this.button3.Text = "    EXCEL";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.button2.BackColor = System.Drawing.Color.White;
            this.button2.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.Yellow;
            this.button2.Image = ((System.Drawing.Image)(resources.GetObject("button2.Image")));
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(951, 10);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(125, 40);
            this.button2.TabIndex = 509;
            this.button2.Text = "PDF";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // radioHSN
            // 
            this.radioHSN.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.radioHSN.AutoSize = true;
            this.radioHSN.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioHSN.Location = new System.Drawing.Point(733, 115);
            this.radioHSN.Name = "radioHSN";
            this.radioHSN.Size = new System.Drawing.Size(103, 25);
            this.radioHSN.TabIndex = 524;
            this.radioHSN.TabStop = true;
            this.radioHSN.Text = "HSN Wise";
            this.radioHSN.UseVisualStyleBackColor = true;
            this.radioHSN.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged_1);
            // 
            // radioGST
            // 
            this.radioGST.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.radioGST.AutoSize = true;
            this.radioGST.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioGST.Location = new System.Drawing.Point(632, 115);
            this.radioGST.Name = "radioGST";
            this.radioGST.Size = new System.Drawing.Size(98, 25);
            this.radioGST.TabIndex = 525;
            this.radioGST.TabStop = true;
            this.radioGST.Text = "GST Wise";
            this.radioGST.UseVisualStyleBackColor = true;
            this.radioGST.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged_1);
            // 
            // radioGSTPer
            // 
            this.radioGSTPer.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.radioGSTPer.AutoSize = true;
            this.radioGSTPer.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioGSTPer.Location = new System.Drawing.Point(447, 115);
            this.radioGSTPer.Name = "radioGSTPer";
            this.radioGSTPer.Size = new System.Drawing.Size(75, 25);
            this.radioGSTPer.TabIndex = 527;
            this.radioGSTPer.TabStop = true;
            this.radioGSTPer.Text = "GST %";
            this.radioGSTPer.UseVisualStyleBackColor = true;
            this.radioGSTPer.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged_1);
            // 
            // radioGSTVal
            // 
            this.radioGSTVal.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.radioGSTVal.AutoSize = true;
            this.radioGSTVal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioGSTVal.Location = new System.Drawing.Point(522, 115);
            this.radioGSTVal.Name = "radioGSTVal";
            this.radioGSTVal.Size = new System.Drawing.Size(105, 25);
            this.radioGSTVal.TabIndex = 526;
            this.radioGSTVal.TabStop = true;
            this.radioGSTVal.Text = "GST Value";
            this.radioGSTVal.UseVisualStyleBackColor = true;
            this.radioGSTVal.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged_1);
            // 
            // Auditor_SalRet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LavenderBlush;
            this.ClientSize = new System.Drawing.Size(1085, 534);
            this.Controls.Add(this.radioGSTPer);
            this.Controls.Add(this.radioGSTVal);
            this.Controls.Add(this.radioGST);
            this.Controls.Add(this.radioHSN);
            this.Controls.Add(this.radioAnnexue);
            this.Controls.Add(this.radioB2C);
            this.Controls.Add(this.radio_B2B);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txt_NetAmt);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.cmb_City);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.TDate);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.FDate);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cmb_Branch);
            this.Controls.Add(this.txt_Search);
            this.Controls.Add(this.label6);
            this.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Auditor_SalRet";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CustomerMaster";
            this.Load += new System.EventHandler(this.CustomerMaster_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.CustomerMaster_KeyPress);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CustomerMaster_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmb_Branch;
        private System.Windows.Forms.TextBox txt_Search;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker FDate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker TDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmb_City;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.TextBox txt_NetAmt;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.RadioButton radioAnnexue;
        private System.Windows.Forms.RadioButton radioB2C;
        private System.Windows.Forms.RadioButton radio_B2B;
        private System.Windows.Forms.RadioButton radioHSN;
        private System.Windows.Forms.RadioButton radioGST;
        private System.Windows.Forms.RadioButton radioGSTPer;
        private System.Windows.Forms.RadioButton radioGSTVal;

    }
}
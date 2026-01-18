namespace Genuine_WS.Sales.Sales_Report
{
    partial class Paywise_Sales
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Paywise_Sales));
            this.button1 = new System.Windows.Forms.Button();
            this.cmb_Branch = new System.Windows.Forms.ComboBox();
            this.txt_Search = new System.Windows.Forms.TextBox();
            this.FDate = new System.Windows.Forms.DateTimePicker();
            this.TDate = new System.Windows.Forms.DateTimePicker();
            this.cmb_City = new System.Windows.Forms.ComboBox();
            this.txt_NetAmt = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txt_GST = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txt_Taxable = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txt_Disc = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txt_QTY = new System.Windows.Forms.TextBox();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel11 = new System.Windows.Forms.Panel();
            this.label16 = new System.Windows.Forms.Label();
            this.panel12 = new System.Windows.Forms.Panel();
            this.panel13 = new System.Windows.Forms.Panel();
            this.panel14 = new System.Windows.Forms.Panel();
            this.gitLabel1 = new GITCONTROL.GitLabel();
            this.gitLabel34 = new GITCONTROL.GitLabel();
            this.gitLabel2 = new GITCONTROL.GitLabel();
            this.gitLabel3 = new GITCONTROL.GitLabel();
            this.cmb_billtype = new System.Windows.Forms.ComboBox();
            this.gitLabel4 = new GITCONTROL.GitLabel();
            this.gitLabel5 = new GITCONTROL.GitLabel();
            this.gitLabel6 = new GITCONTROL.GitLabel();
            this.cmb_paymode = new System.Windows.Forms.ComboBox();
            this.gitLabel7 = new GITCONTROL.GitLabel();
            this.cmb_paytype = new System.Windows.Forms.ComboBox();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button12 = new System.Windows.Forms.Button();
            this.button13 = new System.Windows.Forms.Button();
            this.button14 = new System.Windows.Forms.Button();
            this.button15 = new System.Windows.Forms.Button();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel12.SuspendLayout();
            this.panel13.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(68)))), ((int)(((byte)(100)))));
            this.button1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(203, 38);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(96, 52);
            this.button1.TabIndex = 490;
            this.button1.Text = "Show";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // cmb_Branch
            // 
            this.cmb_Branch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cmb_Branch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_Branch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_Branch.BackColor = System.Drawing.Color.White;
            this.cmb_Branch.DisplayMember = "vEnglishname";
            this.cmb_Branch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Branch.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Branch.FormattingEnabled = true;
            this.cmb_Branch.Location = new System.Drawing.Point(368, 36);
            this.cmb_Branch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_Branch.Name = "cmb_Branch";
            this.cmb_Branch.Size = new System.Drawing.Size(353, 27);
            this.cmb_Branch.TabIndex = 482;
            this.cmb_Branch.ValueMember = "vEnglishname";
            this.cmb_Branch.SelectedIndexChanged += new System.EventHandler(this.cmb_City_SelectedIndexChanged);
            // 
            // txt_Search
            // 
            this.txt_Search.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_Search.BackColor = System.Drawing.Color.White;
            this.txt_Search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Search.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Search.Location = new System.Drawing.Point(788, 63);
            this.txt_Search.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Search.Name = "txt_Search";
            this.txt_Search.Size = new System.Drawing.Size(296, 26);
            this.txt_Search.TabIndex = 485;
            this.txt_Search.TextChanged += new System.EventHandler(this.txt_Search_TextChanged);
            // 
            // FDate
            // 
            this.FDate.CalendarFont = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FDate.CustomFormat = "dd-MMM-yyyy";
            this.FDate.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.FDate.Location = new System.Drawing.Point(70, 38);
            this.FDate.Name = "FDate";
            this.FDate.Size = new System.Drawing.Size(133, 26);
            this.FDate.TabIndex = 503;
            this.FDate.ValueChanged += new System.EventHandler(this.FDate_ValueChanged);
            // 
            // TDate
            // 
            this.TDate.CalendarFont = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TDate.CustomFormat = "dd-MMM-yyyy";
            this.TDate.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.TDate.Location = new System.Drawing.Point(70, 64);
            this.TDate.Name = "TDate";
            this.TDate.Size = new System.Drawing.Size(133, 26);
            this.TDate.TabIndex = 505;
            this.TDate.ValueChanged += new System.EventHandler(this.TDate_ValueChanged);
            // 
            // cmb_City
            // 
            this.cmb_City.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmb_City.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_City.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_City.BackColor = System.Drawing.Color.White;
            this.cmb_City.DisplayMember = "vEnglishname";
            this.cmb_City.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_City.FormattingEnabled = true;
            this.cmb_City.Location = new System.Drawing.Point(788, 36);
            this.cmb_City.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_City.Name = "cmb_City";
            this.cmb_City.Size = new System.Drawing.Size(295, 27);
            this.cmb_City.TabIndex = 507;
            this.cmb_City.ValueMember = "vEnglishname";
            this.cmb_City.SelectedIndexChanged += new System.EventHandler(this.cmb_City_SelectedIndexChanged);
            // 
            // txt_NetAmt
            // 
            this.txt_NetAmt.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txt_NetAmt.BackColor = System.Drawing.Color.White;
            this.txt_NetAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_NetAmt.Font = new System.Drawing.Font("Century Gothic", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_NetAmt.Location = new System.Drawing.Point(805, 378);
            this.txt_NetAmt.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_NetAmt.Name = "txt_NetAmt";
            this.txt_NetAmt.Size = new System.Drawing.Size(275, 53);
            this.txt_NetAmt.TabIndex = 511;
            this.txt_NetAmt.Text = "0.00";
            this.txt_NetAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_NetAmt.Visible = false;
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label5.Location = new System.Drawing.Point(885, 353);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(121, 23);
            this.label5.TabIndex = 512;
            this.label5.Text = "NET AMOUNT";
            this.label5.Visible = false;
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label7.Location = new System.Drawing.Point(644, 360);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(120, 23);
            this.label7.TabIndex = 514;
            this.label7.Text = "GST AMOUNT";
            this.label7.Visible = false;
            // 
            // txt_GST
            // 
            this.txt_GST.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txt_GST.BackColor = System.Drawing.Color.White;
            this.txt_GST.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_GST.Font = new System.Drawing.Font("Century Gothic", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_GST.Location = new System.Drawing.Point(607, 388);
            this.txt_GST.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_GST.Name = "txt_GST";
            this.txt_GST.Size = new System.Drawing.Size(195, 43);
            this.txt_GST.TabIndex = 513;
            this.txt_GST.Text = "0.00";
            this.txt_GST.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_GST.Visible = false;
            // 
            // label8
            // 
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label8.Location = new System.Drawing.Point(430, 360);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(135, 23);
            this.label8.TabIndex = 516;
            this.label8.Text = "TAXABLE VALUE";
            this.label8.Visible = false;
            // 
            // txt_Taxable
            // 
            this.txt_Taxable.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txt_Taxable.BackColor = System.Drawing.Color.White;
            this.txt_Taxable.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Taxable.Font = new System.Drawing.Font("Century Gothic", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Taxable.Location = new System.Drawing.Point(393, 388);
            this.txt_Taxable.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Taxable.Name = "txt_Taxable";
            this.txt_Taxable.Size = new System.Drawing.Size(211, 43);
            this.txt_Taxable.TabIndex = 515;
            this.txt_Taxable.Text = "0.00";
            this.txt_Taxable.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_Taxable.Visible = false;
            // 
            // label9
            // 
            this.label9.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label9.Location = new System.Drawing.Point(223, 360);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(146, 23);
            this.label9.TabIndex = 518;
            this.label9.Text = "TOTAL DISCOUNT";
            this.label9.Visible = false;
            // 
            // txt_Disc
            // 
            this.txt_Disc.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txt_Disc.BackColor = System.Drawing.Color.White;
            this.txt_Disc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Disc.Font = new System.Drawing.Font("Century Gothic", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Disc.Location = new System.Drawing.Point(195, 388);
            this.txt_Disc.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Disc.Name = "txt_Disc";
            this.txt_Disc.Size = new System.Drawing.Size(195, 43);
            this.txt_Disc.TabIndex = 517;
            this.txt_Disc.Text = "0.00";
            this.txt_Disc.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_Disc.Visible = false;
            // 
            // label10
            // 
            this.label10.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label10.Location = new System.Drawing.Point(29, 360);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(145, 23);
            this.label10.TabIndex = 520;
            this.label10.Text = "TOTAL QUANTITY";
            this.label10.Visible = false;
            // 
            // txt_QTY
            // 
            this.txt_QTY.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txt_QTY.BackColor = System.Drawing.Color.White;
            this.txt_QTY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_QTY.Font = new System.Drawing.Font("Century Gothic", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_QTY.Location = new System.Drawing.Point(8, 388);
            this.txt_QTY.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_QTY.Name = "txt_QTY";
            this.txt_QTY.Size = new System.Drawing.Size(184, 43);
            this.txt_QTY.TabIndex = 519;
            this.txt_QTY.Text = "0.00";
            this.txt_QTY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_QTY.Visible = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(1, 91);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1082, 397);
            this.dataGridView1.TabIndex = 10158;
            // 
            // panel11
            // 
            this.panel11.BackColor = System.Drawing.Color.Firebrick;
            this.panel11.Location = new System.Drawing.Point(5, 12);
            this.panel11.Name = "panel11";
            this.panel11.Size = new System.Drawing.Size(12, 13);
            this.panel11.TabIndex = 100220;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(20, 9);
            this.label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(171, 19);
            this.label16.TabIndex = 100219;
            this.label16.Text = "PAYMENT WISE SALES";
            // 
            // panel12
            // 
            this.panel12.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(68)))), ((int)(((byte)(100)))));
            this.panel12.Controls.Add(this.panel13);
            this.panel12.Location = new System.Drawing.Point(-1, 36);
            this.panel12.Name = "panel12";
            this.panel12.Size = new System.Drawing.Size(1085, 2);
            this.panel12.TabIndex = 100218;
            // 
            // panel13
            // 
            this.panel13.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel13.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel13.Controls.Add(this.panel14);
            this.panel13.Location = new System.Drawing.Point(0, -3);
            this.panel13.Name = "panel13";
            this.panel13.Size = new System.Drawing.Size(1085, 0);
            this.panel13.TabIndex = 528;
            // 
            // panel14
            // 
            this.panel14.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel14.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel14.Location = new System.Drawing.Point(0, -2);
            this.panel14.Name = "panel14";
            this.panel14.Size = new System.Drawing.Size(1085, 2);
            this.panel14.TabIndex = 529;
            // 
            // gitLabel1
            // 
            this.gitLabel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gitLabel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel1.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel1.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.gitLabel1.Location = new System.Drawing.Point(-1, 64);
            this.gitLabel1.Name = "gitLabel1";
            this.gitLabel1.Size = new System.Drawing.Size(71, 26);
            this.gitLabel1.TabIndex = 100226;
            this.gitLabel1.Text = "T.DATE";
            this.gitLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gitLabel34
            // 
            this.gitLabel34.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gitLabel34.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel34.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel34.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.gitLabel34.Location = new System.Drawing.Point(-1, 38);
            this.gitLabel34.Name = "gitLabel34";
            this.gitLabel34.Size = new System.Drawing.Size(71, 26);
            this.gitLabel34.TabIndex = 100225;
            this.gitLabel34.Text = "F.DATE";
            this.gitLabel34.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gitLabel2
            // 
            this.gitLabel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gitLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel2.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel2.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.gitLabel2.Location = new System.Drawing.Point(296, 37);
            this.gitLabel2.Name = "gitLabel2";
            this.gitLabel2.Size = new System.Drawing.Size(71, 26);
            this.gitLabel2.TabIndex = 100227;
            this.gitLabel2.Text = "Branch";
            this.gitLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gitLabel3
            // 
            this.gitLabel3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gitLabel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel3.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel3.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.gitLabel3.Location = new System.Drawing.Point(296, 63);
            this.gitLabel3.Name = "gitLabel3";
            this.gitLabel3.Size = new System.Drawing.Size(71, 26);
            this.gitLabel3.TabIndex = 100229;
            this.gitLabel3.Text = "Bill Type";
            this.gitLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmb_billtype
            // 
            this.cmb_billtype.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cmb_billtype.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_billtype.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_billtype.BackColor = System.Drawing.Color.White;
            this.cmb_billtype.DisplayMember = "vEnglishname";
            this.cmb_billtype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_billtype.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_billtype.FormattingEnabled = true;
            this.cmb_billtype.Location = new System.Drawing.Point(368, 62);
            this.cmb_billtype.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_billtype.Name = "cmb_billtype";
            this.cmb_billtype.Size = new System.Drawing.Size(138, 27);
            this.cmb_billtype.TabIndex = 100228;
            this.cmb_billtype.ValueMember = "vEnglishname";
            this.cmb_billtype.SelectedIndexChanged += new System.EventHandler(this.cmb_City_SelectedIndexChanged);
            // 
            // gitLabel4
            // 
            this.gitLabel4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.gitLabel4.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gitLabel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel4.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel4.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.gitLabel4.Location = new System.Drawing.Point(723, 38);
            this.gitLabel4.Name = "gitLabel4";
            this.gitLabel4.Size = new System.Drawing.Size(65, 26);
            this.gitLabel4.TabIndex = 100230;
            this.gitLabel4.Text = "City";
            this.gitLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gitLabel5
            // 
            this.gitLabel5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.gitLabel5.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gitLabel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel5.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel5.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.gitLabel5.Location = new System.Drawing.Point(723, 63);
            this.gitLabel5.Name = "gitLabel5";
            this.gitLabel5.Size = new System.Drawing.Size(65, 26);
            this.gitLabel5.TabIndex = 100231;
            this.gitLabel5.Text = "Search";
            this.gitLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gitLabel6
            // 
            this.gitLabel6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.gitLabel6.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gitLabel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel6.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel6.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.gitLabel6.Location = new System.Drawing.Point(507, 62);
            this.gitLabel6.Name = "gitLabel6";
            this.gitLabel6.Size = new System.Drawing.Size(81, 26);
            this.gitLabel6.TabIndex = 100233;
            this.gitLabel6.Text = "Pay Mode";
            this.gitLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmb_paymode
            // 
            this.cmb_paymode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmb_paymode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_paymode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_paymode.BackColor = System.Drawing.Color.White;
            this.cmb_paymode.DisplayMember = "vEnglishname";
            this.cmb_paymode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_paymode.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_paymode.FormattingEnabled = true;
            this.cmb_paymode.Location = new System.Drawing.Point(589, 62);
            this.cmb_paymode.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_paymode.Name = "cmb_paymode";
            this.cmb_paymode.Size = new System.Drawing.Size(134, 27);
            this.cmb_paymode.TabIndex = 100232;
            this.cmb_paymode.ValueMember = "vEnglishname";
            this.cmb_paymode.SelectedIndexChanged += new System.EventHandler(this.cmb_City_SelectedIndexChanged);
            // 
            // gitLabel7
            // 
            this.gitLabel7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.gitLabel7.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gitLabel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel7.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel7.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.gitLabel7.Location = new System.Drawing.Point(507, 37);
            this.gitLabel7.Name = "gitLabel7";
            this.gitLabel7.Size = new System.Drawing.Size(81, 26);
            this.gitLabel7.TabIndex = 100236;
            this.gitLabel7.Text = "Pay Type";
            this.gitLabel7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.gitLabel7.Visible = false;
            // 
            // cmb_paytype
            // 
            this.cmb_paytype.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmb_paytype.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_paytype.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_paytype.BackColor = System.Drawing.Color.White;
            this.cmb_paytype.DisplayMember = "vEnglishname";
            this.cmb_paytype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_paytype.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_paytype.FormattingEnabled = true;
            this.cmb_paytype.Items.AddRange(new object[] {
            "All",
            "Credit Bills",
            "Cash Bills"});
            this.cmb_paytype.Location = new System.Drawing.Point(589, 37);
            this.cmb_paytype.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_paytype.Name = "cmb_paytype";
            this.cmb_paytype.Size = new System.Drawing.Size(134, 27);
            this.cmb_paytype.TabIndex = 100237;
            this.cmb_paytype.ValueMember = "vEnglishname";
            this.cmb_paytype.Visible = false;
            // 
            // button3
            // 
            this.button3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Green;
            this.button3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Image = ((System.Drawing.Image)(resources.GetObject("button3.Image")));
            this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button3.Location = new System.Drawing.Point(441, 5);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(134, 27);
            this.button3.TabIndex = 100235;
            this.button3.Text = "Detail Report";
            this.button3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Visible = false;
            this.button3.Click += new System.EventHandler(this.button3_Click_1);
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Green;
            this.button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Image = ((System.Drawing.Image)(resources.GetObject("button2.Image")));
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(576, 5);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(146, 27);
            this.button2.TabIndex = 100234;
            this.button2.Text = "Detail Report-2";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Visible = false;
            this.button2.Click += new System.EventHandler(this.button2_Click_2);
            // 
            // button12
            // 
            this.button12.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button12.FlatAppearance.BorderSize = 0;
            this.button12.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Green;
            this.button12.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button12.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button12.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button12.ForeColor = System.Drawing.SystemColors.WindowText;
            this.button12.Image = ((System.Drawing.Image)(resources.GetObject("button12.Image")));
            this.button12.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button12.Location = new System.Drawing.Point(999, 3);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(81, 30);
            this.button12.TabIndex = 100221;
            this.button12.Text = "Close";
            this.button12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button12.UseVisualStyleBackColor = true;
            this.button12.Click += new System.EventHandler(this.button12_Click);
            // 
            // button13
            // 
            this.button13.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button13.FlatAppearance.BorderSize = 0;
            this.button13.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Green;
            this.button13.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button13.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button13.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button13.ForeColor = System.Drawing.Color.Black;
            this.button13.Image = ((System.Drawing.Image)(resources.GetObject("button13.Image")));
            this.button13.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button13.Location = new System.Drawing.Point(922, 5);
            this.button13.Name = "button13";
            this.button13.Size = new System.Drawing.Size(74, 27);
            this.button13.TabIndex = 100222;
            this.button13.Text = "E&xcel";
            this.button13.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button13.UseVisualStyleBackColor = true;
            this.button13.Click += new System.EventHandler(this.button13_Click);
            // 
            // button14
            // 
            this.button14.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button14.FlatAppearance.BorderSize = 0;
            this.button14.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Green;
            this.button14.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button14.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button14.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button14.ForeColor = System.Drawing.Color.Black;
            this.button14.Image = ((System.Drawing.Image)(resources.GetObject("button14.Image")));
            this.button14.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button14.Location = new System.Drawing.Point(832, 5);
            this.button14.Name = "button14";
            this.button14.Size = new System.Drawing.Size(88, 27);
            this.button14.TabIndex = 100223;
            this.button14.Text = "&Refresh";
            this.button14.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button14.UseVisualStyleBackColor = true;
            this.button14.Click += new System.EventHandler(this.button14_Click);
            // 
            // button15
            // 
            this.button15.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button15.FlatAppearance.BorderSize = 0;
            this.button15.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Green;
            this.button15.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button15.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button15.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button15.Image = ((System.Drawing.Image)(resources.GetObject("button15.Image")));
            this.button15.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button15.Location = new System.Drawing.Point(725, 5);
            this.button15.Name = "button15";
            this.button15.Size = new System.Drawing.Size(106, 27);
            this.button15.TabIndex = 100224;
            this.button15.Text = "Print PDF";
            this.button15.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button15.UseVisualStyleBackColor = true;
            this.button15.Click += new System.EventHandler(this.button15_Click);
            // 
            // dataGridView2
            // 
            this.dataGridView2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView2.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView2.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.ColumnHeadersVisible = false;
            this.dataGridView2.Location = new System.Drawing.Point(1, 489);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.Size = new System.Drawing.Size(1082, 44);
            this.dataGridView2.TabIndex = 100238;
            // 
            // Paywise_Sales
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1085, 534);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.cmb_paytype);
            this.Controls.Add(this.gitLabel7);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.gitLabel6);
            this.Controls.Add(this.cmb_paymode);
            this.Controls.Add(this.gitLabel5);
            this.Controls.Add(this.gitLabel4);
            this.Controls.Add(this.gitLabel3);
            this.Controls.Add(this.cmb_billtype);
            this.Controls.Add(this.gitLabel2);
            this.Controls.Add(this.gitLabel1);
            this.Controls.Add(this.gitLabel34);
            this.Controls.Add(this.panel11);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.panel12);
            this.Controls.Add(this.button12);
            this.Controls.Add(this.button13);
            this.Controls.Add(this.button14);
            this.Controls.Add(this.button15);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txt_QTY);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txt_Disc);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txt_Taxable);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txt_GST);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txt_NetAmt);
            this.Controls.Add(this.cmb_City);
            this.Controls.Add(this.TDate);
            this.Controls.Add(this.FDate);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cmb_Branch);
            this.Controls.Add(this.txt_Search);
            this.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Paywise_Sales";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CustomerMaster";
            this.Load += new System.EventHandler(this.CustomerMaster_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.CustomerMaster_KeyPress);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CustomerMaster_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel12.ResumeLayout(false);
            this.panel13.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox cmb_Branch;
        private System.Windows.Forms.TextBox txt_Search;
        private System.Windows.Forms.DateTimePicker FDate;
        private System.Windows.Forms.DateTimePicker TDate;
        private System.Windows.Forms.ComboBox cmb_City;
        private System.Windows.Forms.TextBox txt_NetAmt;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txt_GST;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txt_Taxable;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txt_Disc;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txt_QTY;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel11;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Panel panel12;
        private System.Windows.Forms.Panel panel13;
        private System.Windows.Forms.Panel panel14;
        private System.Windows.Forms.Button button12;
        private System.Windows.Forms.Button button13;
        private System.Windows.Forms.Button button14;
        private System.Windows.Forms.Button button15;
        private GITCONTROL.GitLabel gitLabel1;
        private GITCONTROL.GitLabel gitLabel34;
        private GITCONTROL.GitLabel gitLabel2;
        private GITCONTROL.GitLabel gitLabel3;
        private System.Windows.Forms.ComboBox cmb_billtype;
        private GITCONTROL.GitLabel gitLabel4;
        private GITCONTROL.GitLabel gitLabel5;
        private GITCONTROL.GitLabel gitLabel6;
        private System.Windows.Forms.ComboBox cmb_paymode;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private GITCONTROL.GitLabel gitLabel7;
        private System.Windows.Forms.ComboBox cmb_paytype;
        private System.Windows.Forms.DataGridView dataGridView2;

    }
}
namespace Genuine_WS.Sales.Sales_Report
{
    partial class CityWise_Sales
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CityWise_Sales));
            this.button1 = new System.Windows.Forms.Button();
            this.cmb_Branch = new System.Windows.Forms.ComboBox();
            this.FDate = new System.Windows.Forms.DateTimePicker();
            this.TDate = new System.Windows.Forms.DateTimePicker();
            this.cmb_name = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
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
            this.cmb_City = new System.Windows.Forms.ComboBox();
            this.button4 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel11 = new System.Windows.Forms.Panel();
            this.label16 = new System.Windows.Forms.Label();
            this.panel12 = new System.Windows.Forms.Panel();
            this.panel13 = new System.Windows.Forms.Panel();
            this.panel14 = new System.Windows.Forms.Panel();
            this.button12 = new System.Windows.Forms.Button();
            this.button13 = new System.Windows.Forms.Button();
            this.button14 = new System.Windows.Forms.Button();
            this.button15 = new System.Windows.Forms.Button();
            this.gitLabel1 = new GITCONTROL.GitLabel();
            this.gitLabel34 = new GITCONTROL.GitLabel();
            this.gitLabel4 = new GITCONTROL.GitLabel();
            this.gitLabel2 = new GITCONTROL.GitLabel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel12.SuspendLayout();
            this.panel13.SuspendLayout();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(68)))), ((int)(((byte)(100)))));
            this.button1.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(238, 34);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(97, 58);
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
            this.cmb_Branch.Location = new System.Drawing.Point(398, 62);
            this.cmb_Branch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_Branch.Name = "cmb_Branch";
            this.cmb_Branch.Size = new System.Drawing.Size(529, 27);
            this.cmb_Branch.TabIndex = 482;
            this.cmb_Branch.ValueMember = "vEnglishname";
            this.cmb_Branch.SelectedIndexChanged += new System.EventHandler(this.cmb_City_SelectedIndexChanged);
            // 
            // FDate
            // 
            this.FDate.CalendarFont = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FDate.CustomFormat = "dd-MMM-yyyy";
            this.FDate.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.FDate.Location = new System.Drawing.Point(74, 36);
            this.FDate.Name = "FDate";
            this.FDate.Size = new System.Drawing.Size(165, 26);
            this.FDate.TabIndex = 503;
            // 
            // TDate
            // 
            this.TDate.CalendarFont = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TDate.CustomFormat = "dd-MMM-yyyy";
            this.TDate.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.TDate.Location = new System.Drawing.Point(74, 62);
            this.TDate.Name = "TDate";
            this.TDate.Size = new System.Drawing.Size(165, 26);
            this.TDate.TabIndex = 505;
            // 
            // cmb_name
            // 
            this.cmb_name.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cmb_name.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_name.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_name.BackColor = System.Drawing.Color.Honeydew;
            this.cmb_name.DisplayMember = "vEnglishname";
            this.cmb_name.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.cmb_name.FormattingEnabled = true;
            this.cmb_name.Location = new System.Drawing.Point(457, 124);
            this.cmb_name.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_name.Name = "cmb_name";
            this.cmb_name.Size = new System.Drawing.Size(485, 33);
            this.cmb_name.TabIndex = 507;
            this.cmb_name.ValueMember = "vEnglishname";
            this.cmb_name.Visible = false;
            this.cmb_name.SelectedIndexChanged += new System.EventHandler(this.cmb_name_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label3.Location = new System.Drawing.Point(346, 115);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(108, 23);
            this.label3.TabIndex = 508;
            this.label3.Text = "CUSTOMER :";
            this.label3.Visible = false;
            // 
            // txt_NetAmt
            // 
            this.txt_NetAmt.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txt_NetAmt.BackColor = System.Drawing.Color.White;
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
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label7.Location = new System.Drawing.Point(642, 460);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(120, 23);
            this.label7.TabIndex = 514;
            this.label7.Text = "GST AMOUNT";
            // 
            // txt_GST
            // 
            this.txt_GST.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txt_GST.BackColor = System.Drawing.Color.White;
            this.txt_GST.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_GST.Font = new System.Drawing.Font("Century Gothic", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_GST.Location = new System.Drawing.Point(605, 488);
            this.txt_GST.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_GST.Name = "txt_GST";
            this.txt_GST.Size = new System.Drawing.Size(195, 43);
            this.txt_GST.TabIndex = 513;
            this.txt_GST.Text = "0.00";
            this.txt_GST.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label8
            // 
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label8.Location = new System.Drawing.Point(428, 460);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(135, 23);
            this.label8.TabIndex = 516;
            this.label8.Text = "TAXABLE VALUE";
            // 
            // txt_Taxable
            // 
            this.txt_Taxable.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txt_Taxable.BackColor = System.Drawing.Color.White;
            this.txt_Taxable.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Taxable.Font = new System.Drawing.Font("Century Gothic", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Taxable.Location = new System.Drawing.Point(391, 488);
            this.txt_Taxable.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Taxable.Name = "txt_Taxable";
            this.txt_Taxable.Size = new System.Drawing.Size(211, 43);
            this.txt_Taxable.TabIndex = 515;
            this.txt_Taxable.Text = "0.00";
            this.txt_Taxable.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label9
            // 
            this.label9.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label9.Location = new System.Drawing.Point(221, 460);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(146, 23);
            this.label9.TabIndex = 518;
            this.label9.Text = "TOTAL DISCOUNT";
            // 
            // txt_Disc
            // 
            this.txt_Disc.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txt_Disc.BackColor = System.Drawing.Color.White;
            this.txt_Disc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Disc.Font = new System.Drawing.Font("Century Gothic", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Disc.Location = new System.Drawing.Point(193, 488);
            this.txt_Disc.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Disc.Name = "txt_Disc";
            this.txt_Disc.Size = new System.Drawing.Size(195, 43);
            this.txt_Disc.TabIndex = 517;
            this.txt_Disc.Text = "0.00";
            this.txt_Disc.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label10
            // 
            this.label10.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label10.Location = new System.Drawing.Point(27, 460);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(145, 23);
            this.label10.TabIndex = 520;
            this.label10.Text = "TOTAL QUANTITY";
            // 
            // txt_QTY
            // 
            this.txt_QTY.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txt_QTY.BackColor = System.Drawing.Color.White;
            this.txt_QTY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_QTY.Font = new System.Drawing.Font("Century Gothic", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_QTY.Location = new System.Drawing.Point(6, 488);
            this.txt_QTY.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_QTY.Name = "txt_QTY";
            this.txt_QTY.Size = new System.Drawing.Size(184, 43);
            this.txt_QTY.TabIndex = 519;
            this.txt_QTY.Text = "0.00";
            this.txt_QTY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // cmb_City
            // 
            this.cmb_City.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cmb_City.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_City.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_City.BackColor = System.Drawing.Color.White;
            this.cmb_City.DisplayMember = "vEnglishname";
            this.cmb_City.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_City.FormattingEnabled = true;
            this.cmb_City.Location = new System.Drawing.Point(398, 35);
            this.cmb_City.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_City.Name = "cmb_City";
            this.cmb_City.Size = new System.Drawing.Size(529, 27);
            this.cmb_City.TabIndex = 521;
            this.cmb_City.ValueMember = "vEnglishname";
            this.cmb_City.SelectedIndexChanged += new System.EventHandler(this.cmb_City_SelectedIndexChanged);
            // 
            // button4
            // 
            this.button4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(68)))), ((int)(((byte)(100)))));
            this.button4.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.White;
            this.button4.Image = ((System.Drawing.Image)(resources.GetObject("button4.Image")));
            this.button4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button4.Location = new System.Drawing.Point(925, 33);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(158, 58);
            this.button4.TabIndex = 523;
            this.button4.Text = "DELIVERY PDF";
            this.button4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(2, 89);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1078, 363);
            this.dataGridView1.TabIndex = 10156;
            // 
            // panel11
            // 
            this.panel11.BackColor = System.Drawing.Color.Firebrick;
            this.panel11.Location = new System.Drawing.Point(4, 12);
            this.panel11.Name = "panel11";
            this.panel11.Size = new System.Drawing.Size(12, 13);
            this.panel11.TabIndex = 100227;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(19, 9);
            this.label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(118, 19);
            this.label16.TabIndex = 100226;
            this.label16.Text = "City-Wise Sales";
            // 
            // panel12
            // 
            this.panel12.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(68)))), ((int)(((byte)(100)))));
            this.panel12.Controls.Add(this.panel13);
            this.panel12.Location = new System.Drawing.Point(-5, 33);
            this.panel12.Name = "panel12";
            this.panel12.Size = new System.Drawing.Size(1090, 2);
            this.panel12.TabIndex = 100225;
            // 
            // panel13
            // 
            this.panel13.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel13.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel13.Controls.Add(this.panel14);
            this.panel13.Location = new System.Drawing.Point(0, -3);
            this.panel13.Name = "panel13";
            this.panel13.Size = new System.Drawing.Size(1090, 0);
            this.panel13.TabIndex = 528;
            // 
            // panel14
            // 
            this.panel14.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel14.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel14.Location = new System.Drawing.Point(0, -2);
            this.panel14.Name = "panel14";
            this.panel14.Size = new System.Drawing.Size(1090, 2);
            this.panel14.TabIndex = 529;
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
            this.button12.Location = new System.Drawing.Point(1002, 3);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(81, 30);
            this.button12.TabIndex = 100228;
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
            this.button13.Location = new System.Drawing.Point(925, 5);
            this.button13.Name = "button13";
            this.button13.Size = new System.Drawing.Size(74, 27);
            this.button13.TabIndex = 100229;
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
            this.button14.Location = new System.Drawing.Point(835, 5);
            this.button14.Name = "button14";
            this.button14.Size = new System.Drawing.Size(88, 27);
            this.button14.TabIndex = 100230;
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
            this.button15.Location = new System.Drawing.Point(728, 5);
            this.button15.Name = "button15";
            this.button15.Size = new System.Drawing.Size(106, 27);
            this.button15.TabIndex = 100231;
            this.button15.Text = "Print PDF";
            this.button15.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button15.UseVisualStyleBackColor = true;
            this.button15.Click += new System.EventHandler(this.button15_Click);
            // 
            // gitLabel1
            // 
            this.gitLabel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gitLabel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel1.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel1.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.gitLabel1.Location = new System.Drawing.Point(3, 61);
            this.gitLabel1.Name = "gitLabel1";
            this.gitLabel1.Size = new System.Drawing.Size(71, 28);
            this.gitLabel1.TabIndex = 100233;
            this.gitLabel1.Text = "T.DATE";
            this.gitLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gitLabel34
            // 
            this.gitLabel34.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gitLabel34.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel34.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel34.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.gitLabel34.Location = new System.Drawing.Point(3, 35);
            this.gitLabel34.Name = "gitLabel34";
            this.gitLabel34.Size = new System.Drawing.Size(71, 26);
            this.gitLabel34.TabIndex = 100232;
            this.gitLabel34.Text = "F.DATE";
            this.gitLabel34.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gitLabel4
            // 
            this.gitLabel4.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gitLabel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel4.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel4.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.gitLabel4.Location = new System.Drawing.Point(333, 35);
            this.gitLabel4.Name = "gitLabel4";
            this.gitLabel4.Size = new System.Drawing.Size(65, 26);
            this.gitLabel4.TabIndex = 100234;
            this.gitLabel4.Text = "City";
            this.gitLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gitLabel2
            // 
            this.gitLabel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gitLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel2.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel2.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.gitLabel2.Location = new System.Drawing.Point(333, 61);
            this.gitLabel2.Name = "gitLabel2";
            this.gitLabel2.Size = new System.Drawing.Size(65, 28);
            this.gitLabel2.TabIndex = 100235;
            this.gitLabel2.Text = "Branch";
            this.gitLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CityWise_Sales
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1085, 534);
            this.Controls.Add(this.gitLabel2);
            this.Controls.Add(this.gitLabel4);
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
            this.Controls.Add(this.button4);
            this.Controls.Add(this.cmb_City);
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
            this.Controls.Add(this.cmb_name);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.TDate);
            this.Controls.Add(this.FDate);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cmb_Branch);
            this.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "CityWise_Sales";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CustomerMaster";
            this.Load += new System.EventHandler(this.CustomerMaster_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.CustomerMaster_KeyPress);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CustomerMaster_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel12.ResumeLayout(false);
            this.panel13.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox cmb_Branch;
        private System.Windows.Forms.DateTimePicker FDate;
        private System.Windows.Forms.DateTimePicker TDate;
        private System.Windows.Forms.ComboBox cmb_name;
        private System.Windows.Forms.Label label3;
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
        private System.Windows.Forms.ComboBox cmb_City;
        private System.Windows.Forms.Button button4;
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
        private GITCONTROL.GitLabel gitLabel4;
        private GITCONTROL.GitLabel gitLabel2;

    }
}
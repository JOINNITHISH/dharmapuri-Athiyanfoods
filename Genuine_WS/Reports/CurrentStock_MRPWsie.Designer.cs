namespace Genuine_WS.Reports
{
    partial class CurrentStock_MRPWsie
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CurrentStock_MRPWsie));
            this.button1 = new System.Windows.Forms.Button();
            this.cmb_Branch = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.FDate = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.TDate = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.cmb_Brand = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_Closing = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txt_SalRet = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txt_Sales = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txt_Production = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txt_PurRet = new System.Windows.Forms.TextBox();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.cmb_Product = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cmb_Category = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.txt_Purchase = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txt_Opening = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label14 = new System.Windows.Forms.Label();
            this.txt_Search = new System.Windows.Forms.TextBox();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(455, 6);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(97, 40);
            this.button1.TabIndex = 490;
            this.button1.Text = "Show";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // cmb_Branch
            // 
            this.cmb_Branch.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cmb_Branch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_Branch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_Branch.BackColor = System.Drawing.Color.Honeydew;
            this.cmb_Branch.DisplayMember = "vEnglishname";
            this.cmb_Branch.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Branch.ForeColor = System.Drawing.Color.Black;
            this.cmb_Branch.FormattingEnabled = true;
            this.cmb_Branch.Location = new System.Drawing.Point(683, 14);
            this.cmb_Branch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_Branch.Name = "cmb_Branch";
            this.cmb_Branch.Size = new System.Drawing.Size(389, 29);
            this.cmb_Branch.TabIndex = 482;
            this.cmb_Branch.ValueMember = "vEnglishname";
            this.cmb_Branch.SelectedIndexChanged += new System.EventHandler(this.cmb_Branch_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label6.Location = new System.Drawing.Point(593, 17);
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
            this.FDate.CustomFormat = "dd/MMM/yyyy";
            this.FDate.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.FDate.Location = new System.Drawing.Point(82, 13);
            this.FDate.Name = "FDate";
            this.FDate.Size = new System.Drawing.Size(147, 30);
            this.FDate.TabIndex = 503;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(9, 17);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 23);
            this.label1.TabIndex = 504;
            this.label1.Text = "FROM :";
            // 
            // TDate
            // 
            this.TDate.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.TDate.CalendarFont = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TDate.CustomFormat = "dd/MMM/yyyy";
            this.TDate.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.TDate.Location = new System.Drawing.Point(279, 14);
            this.TDate.Name = "TDate";
            this.TDate.Size = new System.Drawing.Size(144, 30);
            this.TDate.TabIndex = 505;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label2.Location = new System.Drawing.Point(232, 17);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(40, 23);
            this.label2.TabIndex = 506;
            this.label2.Text = "TO :";
            // 
            // cmb_Brand
            // 
            this.cmb_Brand.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cmb_Brand.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_Brand.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_Brand.BackColor = System.Drawing.Color.Honeydew;
            this.cmb_Brand.DisplayMember = "vEnglishname";
            this.cmb_Brand.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Brand.ForeColor = System.Drawing.Color.Black;
            this.cmb_Brand.FormattingEnabled = true;
            this.cmb_Brand.Location = new System.Drawing.Point(90, 161);
            this.cmb_Brand.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_Brand.Name = "cmb_Brand";
            this.cmb_Brand.Size = new System.Drawing.Size(373, 29);
            this.cmb_Brand.TabIndex = 507;
            this.cmb_Brand.ValueMember = "vEnglishname";
            this.cmb_Brand.Visible = false;
            this.cmb_Brand.SelectedIndexChanged += new System.EventHandler(this.cmb_City_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label3.Location = new System.Drawing.Point(11, 164);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 23);
            this.label3.TabIndex = 508;
            this.label3.Text = "BRAND :";
            this.label3.Visible = false;
            // 
            // txt_Closing
            // 
            this.txt_Closing.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txt_Closing.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.txt_Closing.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Closing.Font = new System.Drawing.Font("Century Gothic", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Closing.ForeColor = System.Drawing.Color.White;
            this.txt_Closing.Location = new System.Drawing.Point(873, 488);
            this.txt_Closing.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Closing.Name = "txt_Closing";
            this.txt_Closing.Size = new System.Drawing.Size(206, 43);
            this.txt_Closing.TabIndex = 511;
            this.txt_Closing.Text = "0.00";
            this.txt_Closing.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label5.Location = new System.Drawing.Point(912, 460);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(134, 23);
            this.label5.TabIndex = 512;
            this.label5.Text = "CLOSING STOCK";
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label7.Location = new System.Drawing.Point(686, 315);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(126, 23);
            this.label7.TabIndex = 514;
            this.label7.Text = "SALES RETURN";
            this.label7.Visible = false;
            // 
            // txt_SalRet
            // 
            this.txt_SalRet.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txt_SalRet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.txt_SalRet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_SalRet.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_SalRet.ForeColor = System.Drawing.Color.White;
            this.txt_SalRet.Location = new System.Drawing.Point(678, 343);
            this.txt_SalRet.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_SalRet.Name = "txt_SalRet";
            this.txt_SalRet.Size = new System.Drawing.Size(143, 33);
            this.txt_SalRet.TabIndex = 513;
            this.txt_SalRet.Text = "0.00";
            this.txt_SalRet.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_SalRet.Visible = false;
            // 
            // label8
            // 
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label8.Location = new System.Drawing.Point(752, 470);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(93, 23);
            this.label8.TabIndex = 516;
            this.label8.Text = "SALES QTY";
            // 
            // txt_Sales
            // 
            this.txt_Sales.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txt_Sales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.txt_Sales.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Sales.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Sales.ForeColor = System.Drawing.Color.White;
            this.txt_Sales.Location = new System.Drawing.Point(723, 498);
            this.txt_Sales.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Sales.Name = "txt_Sales";
            this.txt_Sales.Size = new System.Drawing.Size(143, 33);
            this.txt_Sales.TabIndex = 515;
            this.txt_Sales.Text = "0.00";
            this.txt_Sales.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label9
            // 
            this.label9.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label9.Location = new System.Drawing.Point(428, 347);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(164, 23);
            this.label9.TabIndex = 518;
            this.label9.Text = "PURCHASE RETURN";
            this.label9.Visible = false;
            // 
            // txt_Production
            // 
            this.txt_Production.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txt_Production.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.txt_Production.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Production.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Production.ForeColor = System.Drawing.Color.White;
            this.txt_Production.Location = new System.Drawing.Point(4, 498);
            this.txt_Production.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Production.Name = "txt_Production";
            this.txt_Production.Size = new System.Drawing.Size(143, 33);
            this.txt_Production.TabIndex = 517;
            this.txt_Production.Text = "0.00";
            this.txt_Production.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_Production.Visible = false;
            // 
            // label10
            // 
            this.label10.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label10.Location = new System.Drawing.Point(17, 469);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(118, 23);
            this.label10.TabIndex = 520;
            this.label10.Text = "PRODUCTION";
            this.label10.Visible = false;
            // 
            // txt_PurRet
            // 
            this.txt_PurRet.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txt_PurRet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.txt_PurRet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_PurRet.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_PurRet.ForeColor = System.Drawing.Color.White;
            this.txt_PurRet.Location = new System.Drawing.Point(438, 375);
            this.txt_PurRet.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_PurRet.Name = "txt_PurRet";
            this.txt_PurRet.Size = new System.Drawing.Size(143, 33);
            this.txt_PurRet.TabIndex = 519;
            this.txt_PurRet.Text = "0.00";
            this.txt_PurRet.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_PurRet.Visible = false;
            // 
            // cmb_Product
            // 
            this.cmb_Product.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cmb_Product.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_Product.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_Product.BackColor = System.Drawing.Color.Honeydew;
            this.cmb_Product.DisplayMember = "vEnglishname";
            this.cmb_Product.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Product.ForeColor = System.Drawing.Color.Black;
            this.cmb_Product.FormattingEnabled = true;
            this.cmb_Product.Location = new System.Drawing.Point(570, 161);
            this.cmb_Product.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_Product.Name = "cmb_Product";
            this.cmb_Product.Size = new System.Drawing.Size(486, 29);
            this.cmb_Product.TabIndex = 521;
            this.cmb_Product.ValueMember = "vEnglishname";
            this.cmb_Product.Visible = false;
            this.cmb_Product.SelectedIndexChanged += new System.EventHandler(this.cmb_Product_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label4.Location = new System.Drawing.Point(471, 164);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(96, 23);
            this.label4.TabIndex = 522;
            this.label4.Text = "PRODUCT :";
            this.label4.Visible = false;
            // 
            // cmb_Category
            // 
            this.cmb_Category.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cmb_Category.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_Category.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_Category.BackColor = System.Drawing.Color.Honeydew;
            this.cmb_Category.DisplayMember = "vEnglishname";
            this.cmb_Category.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Category.ForeColor = System.Drawing.Color.Black;
            this.cmb_Category.FormattingEnabled = true;
            this.cmb_Category.Items.AddRange(new object[] {
            "ALL",
            "RAW MATERIAL",
            "PRODUCT"});
            this.cmb_Category.Location = new System.Drawing.Point(521, 62);
            this.cmb_Category.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_Category.Name = "cmb_Category";
            this.cmb_Category.Size = new System.Drawing.Size(300, 29);
            this.cmb_Category.TabIndex = 523;
            this.cmb_Category.Text = "ALL";
            this.cmb_Category.ValueMember = "vEnglishname";
            this.cmb_Category.Visible = false;
            this.cmb_Category.SelectedIndexChanged += new System.EventHandler(this.cmb_Category_SelectedIndexChanged);
            // 
            // label11
            // 
            this.label11.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label11.Location = new System.Drawing.Point(413, 65);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(104, 23);
            this.label11.TabIndex = 524;
            this.label11.Text = "CATEGORY :";
            this.label11.Visible = false;
            // 
            // label12
            // 
            this.label12.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label12.Location = new System.Drawing.Point(585, 469);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(131, 23);
            this.label12.TabIndex = 526;
            this.label12.Text = "PURCHASE QTY";
            // 
            // txt_Purchase
            // 
            this.txt_Purchase.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txt_Purchase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.txt_Purchase.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Purchase.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Purchase.ForeColor = System.Drawing.Color.White;
            this.txt_Purchase.Location = new System.Drawing.Point(578, 498);
            this.txt_Purchase.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Purchase.Name = "txt_Purchase";
            this.txt_Purchase.Size = new System.Drawing.Size(143, 33);
            this.txt_Purchase.TabIndex = 525;
            this.txt_Purchase.Text = "0.00";
            this.txt_Purchase.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label13
            // 
            this.label13.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label13.Location = new System.Drawing.Point(438, 469);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(139, 23);
            this.label13.TabIndex = 528;
            this.label13.Text = "OPENING STOCK";
            // 
            // txt_Opening
            // 
            this.txt_Opening.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txt_Opening.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.txt_Opening.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Opening.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Opening.ForeColor = System.Drawing.Color.White;
            this.txt_Opening.Location = new System.Drawing.Point(434, 498);
            this.txt_Opening.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Opening.Name = "txt_Opening";
            this.txt_Opening.Size = new System.Drawing.Size(143, 33);
            this.txt_Opening.TabIndex = 527;
            this.txt_Opening.Text = "0.00";
            this.txt_Opening.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.Honeydew;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(4, 99);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1076, 356);
            this.dataGridView1.TabIndex = 10167;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label14.Location = new System.Drawing.Point(19, 63);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(82, 23);
            this.label14.TabIndex = 10169;
            this.label14.Text = "SEARCH :";
            // 
            // txt_Search
            // 
            this.txt_Search.BackColor = System.Drawing.Color.Honeydew;
            this.txt_Search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Search.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Search.Location = new System.Drawing.Point(108, 58);
            this.txt_Search.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Search.Name = "txt_Search";
            this.txt_Search.Size = new System.Drawing.Size(373, 29);
            this.txt_Search.TabIndex = 10168;
            this.txt_Search.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // button3
            // 
            this.button3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Image = ((System.Drawing.Image)(resources.GetObject("button3.Image")));
            this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button3.Location = new System.Drawing.Point(959, 51);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(114, 40);
            this.button3.TabIndex = 510;
            this.button3.Text = "    EXCEL";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Image = ((System.Drawing.Image)(resources.GetObject("button2.Image")));
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(839, 51);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(114, 40);
            this.button2.TabIndex = 509;
            this.button2.Text = "PDF";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // CurrentStock_MRPWsie
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Honeydew;
            this.ClientSize = new System.Drawing.Size(1084, 534);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.txt_Search);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.txt_Opening);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.txt_Purchase);
            this.Controls.Add(this.cmb_Category);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.cmb_Product);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txt_PurRet);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txt_Production);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txt_Sales);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txt_SalRet);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txt_Closing);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.cmb_Brand);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.TDate);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.FDate);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cmb_Branch);
            this.Controls.Add(this.label6);
            this.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "CurrentStock_MRPWsie";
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

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox cmb_Branch;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker FDate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker TDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmb_Brand;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.TextBox txt_Closing;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txt_SalRet;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txt_Sales;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txt_Production;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txt_PurRet;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.ComboBox cmb_Product;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmb_Category;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txt_Purchase;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txt_Opening;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txt_Search;

    }
}
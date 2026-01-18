namespace Genuine_WS.Transaction
{
    partial class Production_Entry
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Production_Entry));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Del = new System.Windows.Forms.DataGridViewButtonColumn();
            this.button1 = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.cmb_Employee = new System.Windows.Forms.ComboBox();
            this.txt_Qty = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.pe_Product = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_MixQty = new System.Windows.Forms.TextBox();
            this.cmb_Quality = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmb_Size = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cmb_Content = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txt_MRP = new System.Windows.Forms.TextBox();
            this.radioRM = new System.Windows.Forms.RadioButton();
            this.radioProduct = new System.Windows.Forms.RadioButton();
            this.label10 = new System.Windows.Forms.Label();
            this.pe_date = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.txt_SQty = new System.Windows.Forms.TextBox();
            this.button3 = new System.Windows.Forms.Button();
            this.panel9 = new System.Windows.Forms.Panel();
            this.label56 = new System.Windows.Forms.Label();
            this.panel10 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.button8 = new System.Windows.Forms.Button();
            this.pe_branch = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.pe_godown = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel10.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Del});
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.Location = new System.Drawing.Point(2, 151);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1081, 382);
            this.dataGridView1.TabIndex = 493;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // Del
            // 
            this.Del.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Del.HeaderText = "Del";
            this.Del.Name = "Del";
            this.Del.Text = "Del";
            this.Del.ToolTipText = "Del";
            this.Del.UseColumnTextForButtonValue = true;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button1.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(369, 113);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(91, 32);
            this.button1.TabIndex = 8;
            this.button1.Text = "SAVE";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label4.Location = new System.Drawing.Point(38, 121);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 19);
            this.label4.TabIndex = 492;
            this.label4.Text = "Qty :";
            // 
            // cmb_Employee
            // 
            this.cmb_Employee.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cmb_Employee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_Employee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_Employee.BackColor = System.Drawing.Color.White;
            this.cmb_Employee.DisplayMember = "vEnglishname";
            this.cmb_Employee.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Employee.ForeColor = System.Drawing.Color.Black;
            this.cmb_Employee.FormattingEnabled = true;
            this.cmb_Employee.Location = new System.Drawing.Point(562, 254);
            this.cmb_Employee.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_Employee.Name = "cmb_Employee";
            this.cmb_Employee.Size = new System.Drawing.Size(457, 27);
            this.cmb_Employee.TabIndex = 0;
            this.cmb_Employee.ValueMember = "vEnglishname";
            this.cmb_Employee.Visible = false;
            this.cmb_Employee.SelectedIndexChanged += new System.EventHandler(this.cmb_Employee_SelectedIndexChanged);
            // 
            // txt_Qty
            // 
            this.txt_Qty.BackColor = System.Drawing.Color.White;
            this.txt_Qty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Qty.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Qty.ForeColor = System.Drawing.Color.Black;
            this.txt_Qty.Location = new System.Drawing.Point(81, 116);
            this.txt_Qty.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Qty.Name = "txt_Qty";
            this.txt_Qty.Size = new System.Drawing.Size(91, 26);
            this.txt_Qty.TabIndex = 2;
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label6.Location = new System.Drawing.Point(458, 259);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(98, 19);
            this.label6.TabIndex = 490;
            this.label6.Text = "EMPLOYEE :";
            this.label6.Visible = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button2.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Image = ((System.Drawing.Image)(resources.GetObject("button2.Image")));
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(462, 113);
            this.button2.Name = "button2";
            this.button2.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.button2.Size = new System.Drawing.Size(88, 32);
            this.button2.TabIndex = 498;
            this.button2.Text = "CLEAR";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // pe_Product
            // 
            this.pe_Product.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.pe_Product.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.pe_Product.BackColor = System.Drawing.Color.White;
            this.pe_Product.DisplayMember = "vEnglishname";
            this.pe_Product.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pe_Product.ForeColor = System.Drawing.Color.Black;
            this.pe_Product.FormattingEnabled = true;
            this.pe_Product.Location = new System.Drawing.Point(81, 79);
            this.pe_Product.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pe_Product.Name = "pe_Product";
            this.pe_Product.Size = new System.Drawing.Size(467, 27);
            this.pe_Product.TabIndex = 1;
            this.pe_Product.ValueMember = "vEnglishname";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(3, 83);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 19);
            this.label1.TabIndex = 500;
            this.label1.Text = "Product :";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label2.Location = new System.Drawing.Point(655, 186);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 19);
            this.label2.TabIndex = 502;
            this.label2.Text = "MIX QTY :";
            this.label2.Visible = false;
            // 
            // txt_MixQty
            // 
            this.txt_MixQty.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txt_MixQty.BackColor = System.Drawing.Color.White;
            this.txt_MixQty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_MixQty.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_MixQty.ForeColor = System.Drawing.Color.Black;
            this.txt_MixQty.Location = new System.Drawing.Point(746, 181);
            this.txt_MixQty.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_MixQty.Name = "txt_MixQty";
            this.txt_MixQty.Size = new System.Drawing.Size(91, 26);
            this.txt_MixQty.TabIndex = 3;
            this.txt_MixQty.Visible = false;
            // 
            // cmb_Quality
            // 
            this.cmb_Quality.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cmb_Quality.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_Quality.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_Quality.BackColor = System.Drawing.Color.Honeydew;
            this.cmb_Quality.DisplayMember = "vEnglishname";
            this.cmb_Quality.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.cmb_Quality.FormattingEnabled = true;
            this.cmb_Quality.Location = new System.Drawing.Point(54, 198);
            this.cmb_Quality.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_Quality.Name = "cmb_Quality";
            this.cmb_Quality.Size = new System.Drawing.Size(294, 33);
            this.cmb_Quality.TabIndex = 5;
            this.cmb_Quality.ValueMember = "vEnglishname";
            this.cmb_Quality.Visible = false;
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label3.Location = new System.Drawing.Point(-38, 203);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(91, 23);
            this.label3.TabIndex = 504;
            this.label3.Text = "QUALITY  :";
            this.label3.Visible = false;
            // 
            // cmb_Size
            // 
            this.cmb_Size.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cmb_Size.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_Size.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_Size.BackColor = System.Drawing.Color.Honeydew;
            this.cmb_Size.DisplayMember = "vEnglishname";
            this.cmb_Size.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.cmb_Size.FormattingEnabled = true;
            this.cmb_Size.Location = new System.Drawing.Point(405, 198);
            this.cmb_Size.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_Size.Name = "cmb_Size";
            this.cmb_Size.Size = new System.Drawing.Size(214, 33);
            this.cmb_Size.TabIndex = 6;
            this.cmb_Size.ValueMember = "vEnglishname";
            this.cmb_Size.Visible = false;
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label5.Location = new System.Drawing.Point(350, 203);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(51, 23);
            this.label5.TabIndex = 506;
            this.label5.Text = "SIZE :";
            this.label5.Visible = false;
            // 
            // cmb_Content
            // 
            this.cmb_Content.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cmb_Content.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_Content.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_Content.BackColor = System.Drawing.Color.Honeydew;
            this.cmb_Content.DisplayMember = "vEnglishname";
            this.cmb_Content.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.cmb_Content.FormattingEnabled = true;
            this.cmb_Content.Location = new System.Drawing.Point(725, 198);
            this.cmb_Content.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_Content.Name = "cmb_Content";
            this.cmb_Content.Size = new System.Drawing.Size(294, 33);
            this.cmb_Content.TabIndex = 7;
            this.cmb_Content.ValueMember = "vEnglishname";
            this.cmb_Content.Visible = false;
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label7.Location = new System.Drawing.Point(627, 203);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(95, 23);
            this.label7.TabIndex = 508;
            this.label7.Text = "CONTENT :";
            this.label7.Visible = false;
            // 
            // label8
            // 
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label8.Location = new System.Drawing.Point(459, 245);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(52, 19);
            this.label8.TabIndex = 510;
            this.label8.Text = "MRP :";
            this.label8.Visible = false;
            // 
            // txt_MRP
            // 
            this.txt_MRP.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txt_MRP.BackColor = System.Drawing.Color.White;
            this.txt_MRP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_MRP.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_MRP.ForeColor = System.Drawing.Color.Black;
            this.txt_MRP.Location = new System.Drawing.Point(522, 241);
            this.txt_MRP.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_MRP.Name = "txt_MRP";
            this.txt_MRP.Size = new System.Drawing.Size(109, 26);
            this.txt_MRP.TabIndex = 4;
            this.txt_MRP.Visible = false;
            // 
            // radioRM
            // 
            this.radioRM.AutoSize = true;
            this.radioRM.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioRM.Location = new System.Drawing.Point(642, 151);
            this.radioRM.Name = "radioRM";
            this.radioRM.Size = new System.Drawing.Size(128, 23);
            this.radioRM.TabIndex = 512;
            this.radioRM.TabStop = true;
            this.radioRM.Text = "Raw-Material";
            this.radioRM.UseVisualStyleBackColor = true;
            this.radioRM.Visible = false;
            // 
            // radioProduct
            // 
            this.radioProduct.AutoSize = true;
            this.radioProduct.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioProduct.Location = new System.Drawing.Point(544, 151);
            this.radioProduct.Name = "radioProduct";
            this.radioProduct.Size = new System.Drawing.Size(87, 23);
            this.radioProduct.TabIndex = 511;
            this.radioProduct.TabStop = true;
            this.radioProduct.Text = "Product";
            this.radioProduct.UseVisualStyleBackColor = true;
            this.radioProduct.Visible = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label10.Location = new System.Drawing.Point(174, 121);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(55, 19);
            this.label10.TabIndex = 515;
            this.label10.Text = "DATE :";
            // 
            // pe_date
            // 
            this.pe_date.CalendarFont = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pe_date.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pe_date.Location = new System.Drawing.Point(236, 117);
            this.pe_date.Name = "pe_date";
            this.pe_date.Size = new System.Drawing.Size(126, 26);
            this.pe_date.TabIndex = 514;
            this.pe_date.ValueChanged += new System.EventHandler(this.pe_date_ValueChanged);
            // 
            // label9
            // 
            this.label9.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label9.Location = new System.Drawing.Point(99, 186);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(103, 19);
            this.label9.TabIndex = 517;
            this.label9.Text = "Sticker QTY :";
            this.label9.Visible = false;
            // 
            // txt_SQty
            // 
            this.txt_SQty.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txt_SQty.BackColor = System.Drawing.Color.White;
            this.txt_SQty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_SQty.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_SQty.ForeColor = System.Drawing.Color.Black;
            this.txt_SQty.Location = new System.Drawing.Point(211, 181);
            this.txt_SQty.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_SQty.Name = "txt_SQty";
            this.txt_SQty.Size = new System.Drawing.Size(91, 26);
            this.txt_SQty.TabIndex = 516;
            this.txt_SQty.Visible = false;
            // 
            // button3
            // 
            this.button3.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button3.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Location = new System.Drawing.Point(309, 177);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(128, 40);
            this.button3.TabIndex = 518;
            this.button3.Text = "Print Barcode";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Visible = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // panel9
            // 
            this.panel9.BackColor = System.Drawing.Color.Firebrick;
            this.panel9.Location = new System.Drawing.Point(6, 12);
            this.panel9.Name = "panel9";
            this.panel9.Size = new System.Drawing.Size(12, 13);
            this.panel9.TabIndex = 100146;
            // 
            // label56
            // 
            this.label56.AutoSize = true;
            this.label56.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label56.Location = new System.Drawing.Point(21, 9);
            this.label56.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label56.Name = "label56";
            this.label56.Size = new System.Drawing.Size(164, 19);
            this.label56.TabIndex = 100145;
            this.label56.Text = "PRODUCTION ENTRY";
            // 
            // panel10
            // 
            this.panel10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(68)))), ((int)(((byte)(100)))));
            this.panel10.Controls.Add(this.panel1);
            this.panel10.Location = new System.Drawing.Point(1, 32);
            this.panel10.Name = "panel10";
            this.panel10.Size = new System.Drawing.Size(1081, 4);
            this.panel10.TabIndex = 100144;
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Location = new System.Drawing.Point(0, -3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1081, 0);
            this.panel1.TabIndex = 528;
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel2.Location = new System.Drawing.Point(0, -2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1081, 2);
            this.panel2.TabIndex = 529;
            // 
            // button8
            // 
            this.button8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button8.FlatAppearance.BorderSize = 0;
            this.button8.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Green;
            this.button8.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button8.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button8.ForeColor = System.Drawing.SystemColors.WindowText;
            this.button8.Image = ((System.Drawing.Image)(resources.GetObject("button8.Image")));
            this.button8.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button8.Location = new System.Drawing.Point(1002, -2);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(81, 30);
            this.button8.TabIndex = 100147;
            this.button8.Text = "Close";
            this.button8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.button8_Click);
            // 
            // pe_branch
            // 
            this.pe_branch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.pe_branch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.pe_branch.BackColor = System.Drawing.Color.White;
            this.pe_branch.DisplayMember = "vEnglishname";
            this.pe_branch.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pe_branch.ForeColor = System.Drawing.Color.Black;
            this.pe_branch.FormattingEnabled = true;
            this.pe_branch.Location = new System.Drawing.Point(81, 44);
            this.pe_branch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pe_branch.Name = "pe_branch";
            this.pe_branch.Size = new System.Drawing.Size(267, 27);
            this.pe_branch.TabIndex = 100149;
            this.pe_branch.ValueMember = "vEnglishname";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label11.Location = new System.Drawing.Point(9, 48);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(71, 19);
            this.label11.TabIndex = 100150;
            this.label11.Text = "Branch :";
            // 
            // pe_godown
            // 
            this.pe_godown.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.pe_godown.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.pe_godown.BackColor = System.Drawing.Color.White;
            this.pe_godown.DisplayMember = "vEnglishname";
            this.pe_godown.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pe_godown.ForeColor = System.Drawing.Color.Black;
            this.pe_godown.FormattingEnabled = true;
            this.pe_godown.Location = new System.Drawing.Point(399, 45);
            this.pe_godown.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pe_godown.Name = "pe_godown";
            this.pe_godown.Size = new System.Drawing.Size(149, 27);
            this.pe_godown.TabIndex = 100151;
            this.pe_godown.ValueMember = "vEnglishname";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label12.Location = new System.Drawing.Point(349, 49);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(47, 19);
            this.label12.TabIndex = 100152;
            this.label12.Text = "Store";
            // 
            // Production_Entry
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1085, 534);
            this.Controls.Add(this.pe_godown);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.pe_branch);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.button8);
            this.Controls.Add(this.panel9);
            this.Controls.Add(this.label56);
            this.Controls.Add(this.panel10);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txt_SQty);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.pe_date);
            this.Controls.Add(this.radioRM);
            this.Controls.Add(this.radioProduct);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txt_MRP);
            this.Controls.Add(this.cmb_Content);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cmb_Size);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cmb_Quality);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_MixQty);
            this.Controls.Add(this.pe_Product);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cmb_Employee);
            this.Controls.Add(this.txt_Qty);
            this.Controls.Add(this.label6);
            this.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Production_Entry";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CustomerMaster";
            this.Load += new System.EventHandler(this.CustomerMaster_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.CustomerMaster_KeyPress);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CustomerMaster_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel10.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmb_Employee;
        private System.Windows.Forms.TextBox txt_Qty;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox pe_Product;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_MixQty;
        private System.Windows.Forms.ComboBox cmb_Quality;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmb_Size;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmb_Content;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txt_MRP;
        private System.Windows.Forms.RadioButton radioRM;
        private System.Windows.Forms.RadioButton radioProduct;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DateTimePicker pe_date;
        private System.Windows.Forms.DataGridViewButtonColumn Del;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txt_SQty;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Panel panel9;
        public System.Windows.Forms.Label label56;
        private System.Windows.Forms.Panel panel10;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.ComboBox pe_branch;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox pe_godown;
        private System.Windows.Forms.Label label12;

    }
}
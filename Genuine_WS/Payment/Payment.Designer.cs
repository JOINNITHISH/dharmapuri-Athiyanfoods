namespace Genuine_WS.Payment
{
    partial class Payment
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payment));
            this.cmb_ptype = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.radioPurchase = new System.Windows.Forms.RadioButton();
            this.radioSales = new System.Windows.Forms.RadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.cmb_city = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmb_billno = new System.Windows.Forms.ComboBox();
            this.txt_RefNo = new System.Windows.Forms.TextBox();
            this.inc_date = new System.Windows.Forms.DateTimePicker();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.txt_RecNo = new System.Windows.Forms.TextBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.cmb_Bank = new System.Windows.Forms.ComboBox();
            this.txt_Amount = new System.Windows.Forms.TextBox();
            this.txt_Disc = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.radioClosed = new System.Windows.Forms.RadioButton();
            this.radioPending = new System.Windows.Forms.RadioButton();
            this.label5 = new System.Windows.Forms.Label();
            this.fdt = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.tdt = new System.Windows.Forms.DateTimePicker();
            this.button3 = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.dataGridView3 = new System.Windows.Forms.DataGridView();
            this.Delete = new System.Windows.Forms.DataGridViewButtonColumn();
            this.label21 = new System.Windows.Forms.Label();
            this.button4 = new System.Windows.Forms.Button();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.txt_Voucher = new System.Windows.Forms.TextBox();
            this.cmb_Branch = new System.Windows.Forms.ComboBox();
            this.button9 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dataGridViewButtonColumn1 = new System.Windows.Forms.DataGridViewButtonColumn();
            this.Print1 = new System.Windows.Forms.DataGridViewButtonColumn();
            this.DGV_Customer = new System.Windows.Forms.DataGridView();
            this.Select = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.vinLabel6 = new GITCONTROL.GitLabel();
            this.gitLabel1 = new GITCONTROL.GitLabel();
            this.gitLabel2 = new GITCONTROL.GitLabel();
            this.gitLabel3 = new GITCONTROL.GitLabel();
            this.gitLabel4 = new GITCONTROL.GitLabel();
            this.gitLabel5 = new GITCONTROL.GitLabel();
            this.gitLabel6 = new GITCONTROL.GitLabel();
            this.gitLabel7 = new GITCONTROL.GitLabel();
            this.gitLabel8 = new GITCONTROL.GitLabel();
            this.gitLabel9 = new GITCONTROL.GitLabel();
            this.gitLabel10 = new GITCONTROL.GitLabel();
            this.gitLabel11 = new GITCONTROL.GitLabel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel7 = new System.Windows.Forms.Panel();
            this.panel8 = new System.Windows.Forms.Panel();
            this.cus_name = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.button11 = new System.Windows.Forms.Button();
            this.label4 = new GITCONTROL.GitLabel();
            this.button10 = new System.Windows.Forms.Button();
            this.button15 = new System.Windows.Forms.Button();
            this.btnDisplay = new System.Windows.Forms.Button();
            this.button16 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.gitLabel12 = new GITCONTROL.GitLabel();
            this.cmb_accounts = new System.Windows.Forms.ComboBox();
            this.button12 = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Customer)).BeginInit();
            this.panel4.SuspendLayout();
            this.panel7.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmb_ptype
            // 
            this.cmb_ptype.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_ptype.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_ptype.BackColor = System.Drawing.Color.White;
            this.cmb_ptype.DisplayMember = "vEnglishname";
            this.cmb_ptype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_ptype.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_ptype.FormattingEnabled = true;
            this.cmb_ptype.Items.AddRange(new object[] {
            "CASH",
            "CHEQUE",
            "NEFT",
            "RTGS",
            "CDM"});
            this.cmb_ptype.Location = new System.Drawing.Point(100, 123);
            this.cmb_ptype.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_ptype.Name = "cmb_ptype";
            this.cmb_ptype.Size = new System.Drawing.Size(178, 27);
            this.cmb_ptype.TabIndex = 3;
            this.cmb_ptype.ValueMember = "vEnglishname";
            this.cmb_ptype.SelectedIndexChanged += new System.EventHandler(this.cmb_state_SelectedIndexChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label13.Location = new System.Drawing.Point(669, 215);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(13, 19);
            this.label13.TabIndex = 501;
            this.label13.Text = ":";
            this.label13.Visible = false;
            // 
            // radioPurchase
            // 
            this.radioPurchase.AutoSize = true;
            this.radioPurchase.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioPurchase.Location = new System.Drawing.Point(94, 14);
            this.radioPurchase.Name = "radioPurchase";
            this.radioPurchase.Size = new System.Drawing.Size(96, 23);
            this.radioPurchase.TabIndex = 497;
            this.radioPurchase.TabStop = true;
            this.radioPurchase.Text = "Purchase";
            this.radioPurchase.UseVisualStyleBackColor = true;
            this.radioPurchase.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioSales
            // 
            this.radioSales.AutoSize = true;
            this.radioSales.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioSales.Location = new System.Drawing.Point(15, 14);
            this.radioSales.Name = "radioSales";
            this.radioSales.Size = new System.Drawing.Size(64, 23);
            this.radioSales.TabIndex = 496;
            this.radioSales.TabStop = true;
            this.radioSales.Text = "Sales";
            this.radioSales.UseVisualStyleBackColor = true;
            this.radioSales.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.Control;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(395, 243);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(79, 28);
            this.button1.TabIndex = 9;
            this.button1.Text = "SAVE";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // cmb_city
            // 
            this.cmb_city.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_city.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_city.BackColor = System.Drawing.Color.White;
            this.cmb_city.DisplayMember = "vEnglishname";
            this.cmb_city.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_city.FormattingEnabled = true;
            this.cmb_city.Location = new System.Drawing.Point(688, 212);
            this.cmb_city.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_city.Name = "cmb_city";
            this.cmb_city.Size = new System.Drawing.Size(273, 27);
            this.cmb_city.TabIndex = 0;
            this.cmb_city.ValueMember = "vEnglishname";
            this.cmb_city.Visible = false;
            this.cmb_city.SelectedIndexChanged += new System.EventHandler(this.cmb_city_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label3.Location = new System.Drawing.Point(592, 215);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 19);
            this.label3.TabIndex = 491;
            this.label3.Text = "CITY";
            this.label3.Visible = false;
            // 
            // cmb_billno
            // 
            this.cmb_billno.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_billno.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_billno.BackColor = System.Drawing.Color.White;
            this.cmb_billno.DisplayMember = "vEnglishname";
            this.cmb_billno.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_billno.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_billno.FormattingEnabled = true;
            this.cmb_billno.Location = new System.Drawing.Point(673, 129);
            this.cmb_billno.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_billno.Name = "cmb_billno";
            this.cmb_billno.Size = new System.Drawing.Size(78, 27);
            this.cmb_billno.TabIndex = 2;
            this.cmb_billno.TabStop = false;
            this.cmb_billno.ValueMember = "vEnglishname";
            this.cmb_billno.Visible = false;
            this.cmb_billno.SelectedIndexChanged += new System.EventHandler(this.cmb_billno_SelectedIndexChanged_1);
            this.cmb_billno.SelectedValueChanged += new System.EventHandler(this.cmb_billno_SelectedIndexChanged);
            // 
            // txt_RefNo
            // 
            this.txt_RefNo.BackColor = System.Drawing.Color.White;
            this.txt_RefNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_RefNo.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_RefNo.Location = new System.Drawing.Point(345, 124);
            this.txt_RefNo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_RefNo.Name = "txt_RefNo";
            this.txt_RefNo.Size = new System.Drawing.Size(212, 26);
            this.txt_RefNo.TabIndex = 4;
            // 
            // inc_date
            // 
            this.inc_date.CalendarFont = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inc_date.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inc_date.Location = new System.Drawing.Point(434, 65);
            this.inc_date.Name = "inc_date";
            this.inc_date.Size = new System.Drawing.Size(125, 26);
            this.inc_date.TabIndex = 2;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox1.Location = new System.Drawing.Point(461, 95);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(95, 23);
            this.checkBox1.TabIndex = 515;
            this.checkBox1.Text = "Select All";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // txt_RecNo
            // 
            this.txt_RecNo.BackColor = System.Drawing.Color.White;
            this.txt_RecNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_RecNo.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_RecNo.Location = new System.Drawing.Point(100, 154);
            this.txt_RecNo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_RecNo.Name = "txt_RecNo";
            this.txt_RecNo.Size = new System.Drawing.Size(191, 26);
            this.txt_RecNo.TabIndex = 5;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.CalendarFont = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker1.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker1.Location = new System.Drawing.Point(400, 154);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(157, 26);
            this.dateTimePicker1.TabIndex = 6;
            // 
            // cmb_Bank
            // 
            this.cmb_Bank.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_Bank.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_Bank.BackColor = System.Drawing.Color.White;
            this.cmb_Bank.DisplayMember = "vEnglishname";
            this.cmb_Bank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Bank.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Bank.FormattingEnabled = true;
            this.cmb_Bank.Location = new System.Drawing.Point(100, 183);
            this.cmb_Bank.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_Bank.Name = "cmb_Bank";
            this.cmb_Bank.Size = new System.Drawing.Size(457, 27);
            this.cmb_Bank.TabIndex = 7;
            this.cmb_Bank.ValueMember = "vEnglishname";
            // 
            // txt_Amount
            // 
            this.txt_Amount.BackColor = System.Drawing.Color.White;
            this.txt_Amount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Amount.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Amount.Location = new System.Drawing.Point(100, 244);
            this.txt_Amount.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Amount.Name = "txt_Amount";
            this.txt_Amount.Size = new System.Drawing.Size(122, 26);
            this.txt_Amount.TabIndex = 8;
            this.txt_Amount.TextChanged += new System.EventHandler(this.txt_Amount_TextChanged);
            // 
            // txt_Disc
            // 
            this.txt_Disc.BackColor = System.Drawing.Color.White;
            this.txt_Disc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Disc.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Disc.Location = new System.Drawing.Point(298, 244);
            this.txt_Disc.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Disc.Name = "txt_Disc";
            this.txt_Disc.Size = new System.Drawing.Size(95, 26);
            this.txt_Disc.TabIndex = 525;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioPurchase);
            this.groupBox1.Controls.Add(this.radioSales);
            this.groupBox1.Location = new System.Drawing.Point(193, 309);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 43);
            this.groupBox1.TabIndex = 528;
            this.groupBox1.TabStop = false;
            this.groupBox1.Visible = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.radioClosed);
            this.groupBox2.Controls.Add(this.radioPending);
            this.groupBox2.Location = new System.Drawing.Point(369, 25);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(182, 43);
            this.groupBox2.TabIndex = 529;
            this.groupBox2.TabStop = false;
            // 
            // radioClosed
            // 
            this.radioClosed.AutoSize = true;
            this.radioClosed.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioClosed.Location = new System.Drawing.Point(107, 14);
            this.radioClosed.Name = "radioClosed";
            this.radioClosed.Size = new System.Drawing.Size(75, 23);
            this.radioClosed.TabIndex = 497;
            this.radioClosed.TabStop = true;
            this.radioClosed.Text = "Closed";
            this.radioClosed.UseVisualStyleBackColor = true;
            this.radioClosed.CheckedChanged += new System.EventHandler(this.radioPending_CheckedChanged);
            // 
            // radioPending
            // 
            this.radioPending.AutoSize = true;
            this.radioPending.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioPending.Location = new System.Drawing.Point(15, 14);
            this.radioPending.Name = "radioPending";
            this.radioPending.Size = new System.Drawing.Size(88, 23);
            this.radioPending.TabIndex = 496;
            this.radioPending.TabStop = true;
            this.radioPending.Text = "Pending";
            this.radioPending.UseVisualStyleBackColor = true;
            this.radioPending.CheckedChanged += new System.EventHandler(this.radioPending_CheckedChanged);
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label5.Location = new System.Drawing.Point(4, 478);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(66, 19);
            this.label5.TabIndex = 532;
            this.label5.Text = "F.DATE :";
            // 
            // fdt
            // 
            this.fdt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.fdt.CalendarFont = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fdt.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fdt.Location = new System.Drawing.Point(73, 474);
            this.fdt.Name = "fdt";
            this.fdt.Size = new System.Drawing.Size(126, 26);
            this.fdt.TabIndex = 531;
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label7.Location = new System.Drawing.Point(2, 509);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(67, 19);
            this.label7.TabIndex = 534;
            this.label7.Text = "T.DATE :";
            // 
            // tdt
            // 
            this.tdt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.tdt.CalendarFont = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tdt.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tdt.Location = new System.Drawing.Point(73, 505);
            this.tdt.Name = "tdt";
            this.tdt.Size = new System.Drawing.Size(126, 26);
            this.tdt.TabIndex = 533;
            // 
            // button3
            // 
            this.button3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button3.BackColor = System.Drawing.SystemColors.Control;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.Black;
            this.button3.Location = new System.Drawing.Point(201, 474);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(83, 57);
            this.button3.TabIndex = 535;
            this.button3.TabStop = false;
            this.button3.Text = "SHOW";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // label14
            // 
            this.label14.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label14.Location = new System.Drawing.Point(858, 477);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(120, 19);
            this.label14.TabIndex = 536;
            this.label14.Text = "BALANCE : 0.00";
            // 
            // dataGridView3
            // 
            this.dataGridView3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView3.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView3.BackgroundColor = System.Drawing.Color.Honeydew;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView3.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView3.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Delete});
            this.dataGridView3.EnableHeadersVisualStyles = false;
            this.dataGridView3.Location = new System.Drawing.Point(1014, 460);
            this.dataGridView3.Name = "dataGridView3";
            this.dataGridView3.RowHeadersVisible = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.Honeydew;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            this.dataGridView3.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dataGridView3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView3.Size = new System.Drawing.Size(59, 23);
            this.dataGridView3.TabIndex = 537;
            this.dataGridView3.Visible = false;
            this.dataGridView3.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView3_CellContentClick);
            // 
            // Delete
            // 
            this.Delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Delete.HeaderText = "Del";
            this.Delete.Name = "Delete";
            this.Delete.Text = "Del";
            this.Delete.ToolTipText = "Del";
            this.Delete.UseColumnTextForButtonValue = true;
            // 
            // label21
            // 
            this.label21.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label21.Location = new System.Drawing.Point(965, 429);
            this.label21.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(120, 19);
            this.label21.TabIndex = 538;
            this.label21.Text = "BALANCE : 0.00";
            this.label21.Visible = false;
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.SystemColors.Control;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.Black;
            this.button4.Location = new System.Drawing.Point(836, 365);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(122, 57);
            this.button4.TabIndex = 539;
            this.button4.Text = "PRINT LEDGER";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.CalendarFont = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker2.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker2.Location = new System.Drawing.Point(648, 181);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(119, 30);
            this.dateTimePicker2.TabIndex = 540;
            this.dateTimePicker2.Visible = false;
            // 
            // button5
            // 
            this.button5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button5.BackColor = System.Drawing.SystemColors.Control;
            this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button5.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.ForeColor = System.Drawing.Color.Black;
            this.button5.Location = new System.Drawing.Point(285, 474);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(96, 57);
            this.button5.TabIndex = 541;
            this.button5.TabStop = false;
            this.button5.Text = "PARTY LEDGER";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button6
            // 
            this.button6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button6.BackColor = System.Drawing.SystemColors.Control;
            this.button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button6.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button6.ForeColor = System.Drawing.Color.Black;
            this.button6.Location = new System.Drawing.Point(629, 474);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(127, 57);
            this.button6.TabIndex = 542;
            this.button6.Text = "DAY-WISE LEDGER";
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // txt_Voucher
            // 
            this.txt_Voucher.BackColor = System.Drawing.Color.White;
            this.txt_Voucher.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Voucher.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Voucher.Location = new System.Drawing.Point(100, 65);
            this.txt_Voucher.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Voucher.Name = "txt_Voucher";
            this.txt_Voucher.Size = new System.Drawing.Size(273, 26);
            this.txt_Voucher.TabIndex = 10131;
            // 
            // cmb_Branch
            // 
            this.cmb_Branch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_Branch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_Branch.BackColor = System.Drawing.Color.White;
            this.cmb_Branch.DisplayMember = "vEnglishname";
            this.cmb_Branch.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Branch.FormattingEnabled = true;
            this.cmb_Branch.Location = new System.Drawing.Point(99, 35);
            this.cmb_Branch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_Branch.Name = "cmb_Branch";
            this.cmb_Branch.Size = new System.Drawing.Size(274, 27);
            this.cmb_Branch.TabIndex = 10133;
            this.cmb_Branch.ValueMember = "vEnglishname";
            this.cmb_Branch.SelectedIndexChanged += new System.EventHandler(this.cmb_Branch_SelectedIndexChanged);
            // 
            // button9
            // 
            this.button9.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button9.BackColor = System.Drawing.SystemColors.Control;
            this.button9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button9.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button9.ForeColor = System.Drawing.Color.Black;
            this.button9.Location = new System.Drawing.Point(382, 474);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(125, 57);
            this.button9.TabIndex = 10135;
            this.button9.TabStop = false;
            this.button9.Text = "REGISTER REPORT";
            this.button9.UseVisualStyleBackColor = false;
            this.button9.Click += new System.EventHandler(this.button9_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.CausesValidation = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewButtonColumn1,
            this.Print1});
            this.dataGridView1.Location = new System.Drawing.Point(4, 310);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1077, 162);
            this.dataGridView1.TabIndex = 100049;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // dataGridViewButtonColumn1
            // 
            this.dataGridViewButtonColumn1.HeaderText = "Del";
            this.dataGridViewButtonColumn1.Name = "dataGridViewButtonColumn1";
            this.dataGridViewButtonColumn1.Text = "Del";
            this.dataGridViewButtonColumn1.ToolTipText = "Del";
            this.dataGridViewButtonColumn1.UseColumnTextForButtonValue = true;
            // 
            // Print1
            // 
            this.Print1.HeaderText = "Print";
            this.Print1.Name = "Print1";
            this.Print1.Text = "Print";
            this.Print1.ToolTipText = "Print";
            this.Print1.UseColumnTextForButtonValue = true;
            // 
            // DGV_Customer
            // 
            this.DGV_Customer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.DGV_Customer.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DGV_Customer.BackgroundColor = System.Drawing.Color.White;
            this.DGV_Customer.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_Customer.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Select});
            this.DGV_Customer.EnableHeadersVisualStyles = false;
            this.DGV_Customer.Location = new System.Drawing.Point(560, 35);
            this.DGV_Customer.Name = "DGV_Customer";
            this.DGV_Customer.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGV_Customer.Size = new System.Drawing.Size(522, 274);
            this.DGV_Customer.TabIndex = 100050;
            this.DGV_Customer.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellDoubleClick);
            this.DGV_Customer.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellDoubleClick);
            // 
            // Select
            // 
            this.Select.FalseValue = "0";
            this.Select.HeaderText = "Select";
            this.Select.Name = "Select";
            this.Select.TrueValue = "1";
            // 
            // vinLabel6
            // 
            this.vinLabel6.BackColor = System.Drawing.SystemColors.Control;
            this.vinLabel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.vinLabel6.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vinLabel6.ForeColor = System.Drawing.Color.Black;
            this.vinLabel6.Location = new System.Drawing.Point(4, 244);
            this.vinLabel6.Name = "vinLabel6";
            this.vinLabel6.Size = new System.Drawing.Size(93, 26);
            this.vinLabel6.TabIndex = 100088;
            this.vinLabel6.Text = "Amount";
            this.vinLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gitLabel1
            // 
            this.gitLabel1.BackColor = System.Drawing.SystemColors.Control;
            this.gitLabel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel1.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel1.ForeColor = System.Drawing.Color.Black;
            this.gitLabel1.Location = new System.Drawing.Point(224, 244);
            this.gitLabel1.Name = "gitLabel1";
            this.gitLabel1.Size = new System.Drawing.Size(72, 26);
            this.gitLabel1.TabIndex = 100089;
            this.gitLabel1.Text = "Discount";
            this.gitLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gitLabel2
            // 
            this.gitLabel2.BackColor = System.Drawing.SystemColors.Control;
            this.gitLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel2.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel2.ForeColor = System.Drawing.Color.Black;
            this.gitLabel2.Location = new System.Drawing.Point(4, 183);
            this.gitLabel2.Name = "gitLabel2";
            this.gitLabel2.Size = new System.Drawing.Size(93, 27);
            this.gitLabel2.TabIndex = 100090;
            this.gitLabel2.Text = "Bank";
            this.gitLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gitLabel3
            // 
            this.gitLabel3.BackColor = System.Drawing.SystemColors.Control;
            this.gitLabel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel3.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel3.ForeColor = System.Drawing.Color.Black;
            this.gitLabel3.Location = new System.Drawing.Point(4, 154);
            this.gitLabel3.Name = "gitLabel3";
            this.gitLabel3.Size = new System.Drawing.Size(93, 26);
            this.gitLabel3.TabIndex = 100091;
            this.gitLabel3.Text = "Remarks";
            this.gitLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gitLabel4
            // 
            this.gitLabel4.BackColor = System.Drawing.SystemColors.Control;
            this.gitLabel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel4.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel4.ForeColor = System.Drawing.Color.Black;
            this.gitLabel4.Location = new System.Drawing.Point(4, 123);
            this.gitLabel4.Name = "gitLabel4";
            this.gitLabel4.Size = new System.Drawing.Size(93, 27);
            this.gitLabel4.TabIndex = 100092;
            this.gitLabel4.Text = "Pay Mode";
            this.gitLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gitLabel5
            // 
            this.gitLabel5.BackColor = System.Drawing.SystemColors.Control;
            this.gitLabel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel5.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel5.ForeColor = System.Drawing.Color.Black;
            this.gitLabel5.Location = new System.Drawing.Point(577, 129);
            this.gitLabel5.Name = "gitLabel5";
            this.gitLabel5.Size = new System.Drawing.Size(93, 27);
            this.gitLabel5.TabIndex = 100093;
            this.gitLabel5.Text = "Bill No";
            this.gitLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.gitLabel5.Visible = false;
            // 
            // gitLabel6
            // 
            this.gitLabel6.BackColor = System.Drawing.SystemColors.Control;
            this.gitLabel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel6.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel6.ForeColor = System.Drawing.Color.Black;
            this.gitLabel6.Location = new System.Drawing.Point(4, 94);
            this.gitLabel6.Name = "gitLabel6";
            this.gitLabel6.Size = new System.Drawing.Size(93, 26);
            this.gitLabel6.TabIndex = 100094;
            this.gitLabel6.Text = "Name";
            this.gitLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gitLabel7
            // 
            this.gitLabel7.BackColor = System.Drawing.SystemColors.Control;
            this.gitLabel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel7.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel7.ForeColor = System.Drawing.Color.Black;
            this.gitLabel7.Location = new System.Drawing.Point(281, 124);
            this.gitLabel7.Name = "gitLabel7";
            this.gitLabel7.Size = new System.Drawing.Size(62, 26);
            this.gitLabel7.TabIndex = 100095;
            this.gitLabel7.Text = "Ref No";
            this.gitLabel7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gitLabel8
            // 
            this.gitLabel8.BackColor = System.Drawing.SystemColors.Control;
            this.gitLabel8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel8.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel8.ForeColor = System.Drawing.Color.Black;
            this.gitLabel8.Location = new System.Drawing.Point(294, 154);
            this.gitLabel8.Name = "gitLabel8";
            this.gitLabel8.Size = new System.Drawing.Size(103, 26);
            this.gitLabel8.TabIndex = 100096;
            this.gitLabel8.Text = "Cheque Date";
            this.gitLabel8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gitLabel9
            // 
            this.gitLabel9.BackColor = System.Drawing.SystemColors.Control;
            this.gitLabel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel9.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel9.ForeColor = System.Drawing.Color.Black;
            this.gitLabel9.Location = new System.Drawing.Point(374, 65);
            this.gitLabel9.Name = "gitLabel9";
            this.gitLabel9.Size = new System.Drawing.Size(59, 26);
            this.gitLabel9.TabIndex = 100097;
            this.gitLabel9.Text = "V.Date";
            this.gitLabel9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gitLabel10
            // 
            this.gitLabel10.BackColor = System.Drawing.SystemColors.Control;
            this.gitLabel10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel10.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel10.ForeColor = System.Drawing.Color.Black;
            this.gitLabel10.Location = new System.Drawing.Point(4, 65);
            this.gitLabel10.Name = "gitLabel10";
            this.gitLabel10.Size = new System.Drawing.Size(93, 26);
            this.gitLabel10.TabIndex = 100098;
            this.gitLabel10.Text = "Voucher No";
            this.gitLabel10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gitLabel11
            // 
            this.gitLabel11.BackColor = System.Drawing.SystemColors.Control;
            this.gitLabel11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel11.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel11.ForeColor = System.Drawing.Color.Black;
            this.gitLabel11.Location = new System.Drawing.Point(4, 35);
            this.gitLabel11.Name = "gitLabel11";
            this.gitLabel11.Size = new System.Drawing.Size(93, 27);
            this.gitLabel11.TabIndex = 100099;
            this.gitLabel11.Text = "Branch";
            this.gitLabel11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Firebrick;
            this.panel3.Location = new System.Drawing.Point(17, 12);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(12, 13);
            this.panel3.TabIndex = 100182;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(32, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(207, 19);
            this.label1.TabIndex = 100181;
            this.label1.Text = "PAYMENT/RECEIPT ENTRY";
            // 
            // panel4
            // 
            this.panel4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(68)))), ((int)(((byte)(100)))));
            this.panel4.Controls.Add(this.panel7);
            this.panel4.Location = new System.Drawing.Point(5, 31);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1077, 2);
            this.panel4.TabIndex = 100180;
            // 
            // panel7
            // 
            this.panel7.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel7.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel7.Controls.Add(this.panel8);
            this.panel7.Location = new System.Drawing.Point(0, -3);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(1077, 0);
            this.panel7.TabIndex = 528;
            // 
            // panel8
            // 
            this.panel8.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel8.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel8.Location = new System.Drawing.Point(0, -2);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(1077, 2);
            this.panel8.TabIndex = 529;
            // 
            // cus_name
            // 
            this.cus_name.BackColor = System.Drawing.Color.White;
            this.cus_name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cus_name.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cus_name.Location = new System.Drawing.Point(100, 94);
            this.cus_name.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cus_name.Name = "cus_name";
            this.cus_name.Size = new System.Drawing.Size(353, 26);
            this.cus_name.TabIndex = 100187;
            this.cus_name.TextChanged += new System.EventHandler(this.cus_name_TextChanged);
            this.cus_name.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cus_name_KeyDown);
            this.cus_name.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cus_name_KeyPress);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.SystemColors.Control;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.Black;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(476, 243);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(81, 28);
            this.button2.TabIndex = 498;
            this.button2.Text = "CLEAR";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label2.Location = new System.Drawing.Point(592, 284);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(120, 19);
            this.label2.TabIndex = 100188;
            this.label2.Text = "BALANCE : 0.00";
            this.label2.Visible = false;
            // 
            // button11
            // 
            this.button11.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button11.BackColor = System.Drawing.SystemColors.Control;
            this.button11.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button11.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button11.ForeColor = System.Drawing.Color.Black;
            this.button11.Location = new System.Drawing.Point(508, 474);
            this.button11.Name = "button11";
            this.button11.Size = new System.Drawing.Size(120, 57);
            this.button11.TabIndex = 100189;
            this.button11.TabStop = false;
            this.button11.Text = "DUE-WISE REPORT";
            this.button11.UseVisualStyleBackColor = false;
            this.button11.Click += new System.EventHandler(this.button11_Click);
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Maroon;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Bookman Old Style", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(3, 274);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(556, 35);
            this.label4.TabIndex = 100190;
            this.label4.Text = "Balance : 0.00";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // button10
            // 
            this.button10.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button10.BackColor = System.Drawing.Color.Transparent;
            this.button10.FlatAppearance.BorderSize = 0;
            this.button10.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Green;
            this.button10.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button10.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button10.ForeColor = System.Drawing.SystemColors.WindowText;
            this.button10.Image = ((System.Drawing.Image)(resources.GetObject("button10.Image")));
            this.button10.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button10.Location = new System.Drawing.Point(1004, 0);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(81, 30);
            this.button10.TabIndex = 100183;
            this.button10.Text = "Close";
            this.button10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button10.UseVisualStyleBackColor = false;
            this.button10.Click += new System.EventHandler(this.button10_Click);
            // 
            // button15
            // 
            this.button15.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button15.BackColor = System.Drawing.Color.Transparent;
            this.button15.FlatAppearance.BorderSize = 0;
            this.button15.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Green;
            this.button15.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button15.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button15.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button15.ForeColor = System.Drawing.Color.Black;
            this.button15.Image = ((System.Drawing.Image)(resources.GetObject("button15.Image")));
            this.button15.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button15.Location = new System.Drawing.Point(927, 2);
            this.button15.Name = "button15";
            this.button15.Size = new System.Drawing.Size(74, 27);
            this.button15.TabIndex = 100184;
            this.button15.Text = "E&xcel";
            this.button15.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button15.UseVisualStyleBackColor = false;
            // 
            // btnDisplay
            // 
            this.btnDisplay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDisplay.BackColor = System.Drawing.Color.Transparent;
            this.btnDisplay.FlatAppearance.BorderSize = 0;
            this.btnDisplay.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Green;
            this.btnDisplay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnDisplay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisplay.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDisplay.ForeColor = System.Drawing.Color.Black;
            this.btnDisplay.Image = ((System.Drawing.Image)(resources.GetObject("btnDisplay.Image")));
            this.btnDisplay.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDisplay.Location = new System.Drawing.Point(837, 2);
            this.btnDisplay.Name = "btnDisplay";
            this.btnDisplay.Size = new System.Drawing.Size(88, 27);
            this.btnDisplay.TabIndex = 100185;
            this.btnDisplay.Text = "&Refresh";
            this.btnDisplay.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnDisplay.UseVisualStyleBackColor = false;
            // 
            // button16
            // 
            this.button16.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button16.BackColor = System.Drawing.Color.Transparent;
            this.button16.FlatAppearance.BorderSize = 0;
            this.button16.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Green;
            this.button16.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button16.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button16.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button16.Image = ((System.Drawing.Image)(resources.GetObject("button16.Image")));
            this.button16.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button16.Location = new System.Drawing.Point(700, 2);
            this.button16.Name = "button16";
            this.button16.Size = new System.Drawing.Size(136, 27);
            this.button16.TabIndex = 100186;
            this.button16.Text = "Print Balance";
            this.button16.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button16.UseVisualStyleBackColor = false;
            this.button16.Click += new System.EventHandler(this.button16_Click);
            // 
            // button7
            // 
            this.button7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button7.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button7.BackgroundImage")));
            this.button7.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button7.Location = new System.Drawing.Point(522, 0);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(30, 27);
            this.button7.TabIndex = 10130;
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Visible = false;
            this.button7.Click += new System.EventHandler(this.button7_Click_1);
            // 
            // button8
            // 
            this.button8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button8.BackgroundImage = global::Genuine_WS.Properties.Resources._1;
            this.button8.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button8.Location = new System.Drawing.Point(579, 0);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(30, 27);
            this.button8.TabIndex = 10129;
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Visible = false;
            this.button8.Click += new System.EventHandler(this.button8_Click);
            // 
            // gitLabel12
            // 
            this.gitLabel12.BackColor = System.Drawing.SystemColors.Control;
            this.gitLabel12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel12.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel12.ForeColor = System.Drawing.Color.Black;
            this.gitLabel12.Location = new System.Drawing.Point(4, 213);
            this.gitLabel12.Name = "gitLabel12";
            this.gitLabel12.Size = new System.Drawing.Size(93, 27);
            this.gitLabel12.TabIndex = 100192;
            this.gitLabel12.Text = "Accounts";
            this.gitLabel12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmb_accounts
            // 
            this.cmb_accounts.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_accounts.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_accounts.BackColor = System.Drawing.Color.White;
            this.cmb_accounts.DisplayMember = "vEnglishname";
            this.cmb_accounts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_accounts.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_accounts.FormattingEnabled = true;
            this.cmb_accounts.Location = new System.Drawing.Point(100, 213);
            this.cmb_accounts.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_accounts.Name = "cmb_accounts";
            this.cmb_accounts.Size = new System.Drawing.Size(457, 27);
            this.cmb_accounts.TabIndex = 8;
            this.cmb_accounts.ValueMember = "vEnglishname";
            // 
            // button12
            // 
            this.button12.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button12.BackColor = System.Drawing.SystemColors.Control;
            this.button12.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button12.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button12.ForeColor = System.Drawing.Color.Black;
            this.button12.Location = new System.Drawing.Point(954, 500);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(127, 31);
            this.button12.TabIndex = 100193;
            this.button12.Text = "Whatsapp";
            this.button12.UseVisualStyleBackColor = false;
            this.button12.Visible = false;
            this.button12.Click += new System.EventHandler(this.button12_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBox1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.comboBox1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comboBox1.BackColor = System.Drawing.Color.White;
            this.comboBox1.DisplayMember = "vEnglishname";
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Party Ledger",
            "Register Report"});
            this.comboBox1.Location = new System.Drawing.Point(757, 504);
            this.comboBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(195, 27);
            this.comboBox1.TabIndex = 100194;
            this.comboBox1.ValueMember = "vEnglishname";
            this.comboBox1.Visible = false;
            // 
            // Payment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1085, 534);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.button12);
            this.Controls.Add(this.gitLabel12);
            this.Controls.Add(this.cmb_accounts);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.button11);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cus_name);
            this.Controls.Add(this.button10);
            this.Controls.Add(this.button15);
            this.Controls.Add(this.btnDisplay);
            this.Controls.Add(this.button16);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.gitLabel11);
            this.Controls.Add(this.gitLabel10);
            this.Controls.Add(this.gitLabel9);
            this.Controls.Add(this.gitLabel8);
            this.Controls.Add(this.gitLabel7);
            this.Controls.Add(this.gitLabel6);
            this.Controls.Add(this.gitLabel5);
            this.Controls.Add(this.gitLabel4);
            this.Controls.Add(this.gitLabel3);
            this.Controls.Add(this.gitLabel2);
            this.Controls.Add(this.gitLabel1);
            this.Controls.Add(this.vinLabel6);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button9);
            this.Controls.Add(this.cmb_Branch);
            this.Controls.Add(this.txt_Voucher);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.button8);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.dateTimePicker2);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.dataGridView3);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.tdt);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.fdt);
            this.Controls.Add(this.txt_Disc);
            this.Controls.Add(this.txt_Amount);
            this.Controls.Add(this.cmb_Bank);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.txt_RecNo);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.inc_date);
            this.Controls.Add(this.txt_RefNo);
            this.Controls.Add(this.cmb_billno);
            this.Controls.Add(this.cmb_ptype);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cmb_city);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.DGV_Customer);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Payment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Payment";
            this.Load += new System.EventHandler(this.CustomerMaster_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.CustomerMaster_KeyPress);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CustomerMaster_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Customer)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel7.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmb_ptype;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.RadioButton radioPurchase;
        private System.Windows.Forms.RadioButton radioSales;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox cmb_city;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmb_billno;
        private System.Windows.Forms.TextBox txt_RefNo;
        private System.Windows.Forms.DateTimePicker inc_date;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.TextBox txt_RecNo;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.ComboBox cmb_Bank;
        private System.Windows.Forms.TextBox txt_Amount;
        private System.Windows.Forms.TextBox txt_Disc;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton radioClosed;
        private System.Windows.Forms.RadioButton radioPending;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker fdt;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker tdt;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.DataGridView dataGridView3;
        private System.Windows.Forms.DataGridViewButtonColumn Delete;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.TextBox txt_Voucher;
        private System.Windows.Forms.ComboBox cmb_Branch;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewButtonColumn dataGridViewButtonColumn1;
        private System.Windows.Forms.DataGridViewButtonColumn Print1;
        private System.Windows.Forms.DataGridView DGV_Customer;
        private GITCONTROL.GitLabel vinLabel6;
        private GITCONTROL.GitLabel gitLabel1;
        private GITCONTROL.GitLabel gitLabel2;
        private GITCONTROL.GitLabel gitLabel3;
        private GITCONTROL.GitLabel gitLabel4;
        private GITCONTROL.GitLabel gitLabel5;
        private GITCONTROL.GitLabel gitLabel6;
        private GITCONTROL.GitLabel gitLabel7;
        private GITCONTROL.GitLabel gitLabel8;
        private GITCONTROL.GitLabel gitLabel9;
        private GITCONTROL.GitLabel gitLabel10;
        private GITCONTROL.GitLabel gitLabel11;
        private System.Windows.Forms.Button button10;
        private System.Windows.Forms.Button button15;
        private System.Windows.Forms.Button btnDisplay;
        private System.Windows.Forms.Button button16;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.TextBox cus_name;
        public System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button11;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Select;
        private GITCONTROL.GitLabel label4;
        private GITCONTROL.GitLabel gitLabel12;
        private System.Windows.Forms.ComboBox cmb_accounts;
        private System.Windows.Forms.Button button12;
        private System.Windows.Forms.ComboBox comboBox1;

    }
}
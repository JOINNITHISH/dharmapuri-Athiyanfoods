namespace Genuine_WS.Transaction.Production_Report
{
    partial class IE_Prodwise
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(IE_Prodwise));
            this.button1 = new System.Windows.Forms.Button();
            this.cmb_Branch = new System.Windows.Forms.ComboBox();
            this.FDate = new System.Windows.Forms.DateTimePicker();
            this.TDate = new System.Windows.Forms.DateTimePicker();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel7 = new System.Windows.Forms.Panel();
            this.panel8 = new System.Windows.Forms.Panel();
            this.cmb_godown = new System.Windows.Forms.ComboBox();
            this.gitLabel1 = new GITCONTROL.GitLabel();
            this.gitLabel34 = new GITCONTROL.GitLabel();
            this.gitLabel2 = new GITCONTROL.GitLabel();
            this.gitLabel3 = new GITCONTROL.GitLabel();
            this.gitDataGrid1 = new System.Windows.Forms.DataGridView();
            this.button7 = new System.Windows.Forms.Button();
            this.button15 = new System.Windows.Forms.Button();
            this.btnDisplay = new System.Windows.Forms.Button();
            this.button16 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.gitTextBox2 = new GITCONTROL.GitTextBox();
            this.gitTextBox1 = new GITCONTROL.GitTextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.panel4.SuspendLayout();
            this.panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gitDataGrid1)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(67)))), ((int)(((byte)(100)))));
            this.button1.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(204, 29);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(97, 54);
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
            this.cmb_Branch.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Branch.FormattingEnabled = true;
            this.cmb_Branch.Location = new System.Drawing.Point(413, 32);
            this.cmb_Branch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_Branch.Name = "cmb_Branch";
            this.cmb_Branch.Size = new System.Drawing.Size(670, 25);
            this.cmb_Branch.TabIndex = 482;
            this.cmb_Branch.ValueMember = "vEnglishname";
            this.cmb_Branch.SelectedIndexChanged += new System.EventHandler(this.cmb_City_SelectedIndexChanged);
            // 
            // FDate
            // 
            this.FDate.CalendarFont = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FDate.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FDate.Location = new System.Drawing.Point(72, 30);
            this.FDate.Name = "FDate";
            this.FDate.Size = new System.Drawing.Size(133, 26);
            this.FDate.TabIndex = 503;
            // 
            // TDate
            // 
            this.TDate.CalendarFont = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TDate.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TDate.Location = new System.Drawing.Point(72, 56);
            this.TDate.Name = "TDate";
            this.TDate.Size = new System.Drawing.Size(133, 26);
            this.TDate.TabIndex = 505;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Firebrick;
            this.panel3.Location = new System.Drawing.Point(13, 8);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(12, 13);
            this.panel3.TabIndex = 100178;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(28, 5);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(146, 19);
            this.label3.TabIndex = 100177;
            this.label3.Text = "Issue Entry Report";
            // 
            // panel4
            // 
            this.panel4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(68)))), ((int)(((byte)(100)))));
            this.panel4.Controls.Add(this.panel7);
            this.panel4.Location = new System.Drawing.Point(1, 28);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1083, 2);
            this.panel4.TabIndex = 100176;
            // 
            // panel7
            // 
            this.panel7.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel7.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel7.Controls.Add(this.panel8);
            this.panel7.Location = new System.Drawing.Point(0, -3);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(1083, 0);
            this.panel7.TabIndex = 528;
            // 
            // panel8
            // 
            this.panel8.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel8.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel8.Location = new System.Drawing.Point(0, -2);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(1083, 2);
            this.panel8.TabIndex = 529;
            // 
            // cmb_godown
            // 
            this.cmb_godown.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cmb_godown.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_godown.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_godown.BackColor = System.Drawing.Color.White;
            this.cmb_godown.DisplayMember = "vEnglishname";
            this.cmb_godown.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_godown.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_godown.FormattingEnabled = true;
            this.cmb_godown.Location = new System.Drawing.Point(413, 57);
            this.cmb_godown.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_godown.Name = "cmb_godown";
            this.cmb_godown.Size = new System.Drawing.Size(671, 25);
            this.cmb_godown.TabIndex = 100185;
            this.cmb_godown.ValueMember = "vEnglishname";
            this.cmb_godown.SelectedIndexChanged += new System.EventHandler(this.cmb_prodtype_SelectedIndexChanged);
            // 
            // gitLabel1
            // 
            this.gitLabel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gitLabel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel1.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel1.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.gitLabel1.Location = new System.Drawing.Point(1, 56);
            this.gitLabel1.Name = "gitLabel1";
            this.gitLabel1.Size = new System.Drawing.Size(71, 26);
            this.gitLabel1.TabIndex = 100228;
            this.gitLabel1.Text = "T.DATE";
            this.gitLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gitLabel34
            // 
            this.gitLabel34.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gitLabel34.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel34.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel34.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.gitLabel34.Location = new System.Drawing.Point(1, 30);
            this.gitLabel34.Name = "gitLabel34";
            this.gitLabel34.Size = new System.Drawing.Size(71, 26);
            this.gitLabel34.TabIndex = 100227;
            this.gitLabel34.Text = "F.DATE";
            this.gitLabel34.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gitLabel2
            // 
            this.gitLabel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gitLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel2.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel2.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.gitLabel2.Location = new System.Drawing.Point(299, 30);
            this.gitLabel2.Name = "gitLabel2";
            this.gitLabel2.Size = new System.Drawing.Size(114, 26);
            this.gitLabel2.TabIndex = 100229;
            this.gitLabel2.Text = "Branch Name";
            this.gitLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gitLabel3
            // 
            this.gitLabel3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gitLabel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitLabel3.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitLabel3.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.gitLabel3.Location = new System.Drawing.Point(298, 56);
            this.gitLabel3.Name = "gitLabel3";
            this.gitLabel3.Size = new System.Drawing.Size(115, 26);
            this.gitLabel3.TabIndex = 100230;
            this.gitLabel3.Text = "GoDown Name";
            this.gitLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gitDataGrid1
            // 
            this.gitDataGrid1.AllowUserToDeleteRows = false;
            this.gitDataGrid1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.gitDataGrid1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gitDataGrid1.BackgroundColor = System.Drawing.Color.White;
            this.gitDataGrid1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gitDataGrid1.Location = new System.Drawing.Point(1, 83);
            this.gitDataGrid1.Name = "gitDataGrid1";
            this.gitDataGrid1.Size = new System.Drawing.Size(1083, 338);
            this.gitDataGrid1.TabIndex = 100231;
            // 
            // button7
            // 
            this.button7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button7.BackColor = System.Drawing.Color.Transparent;
            this.button7.FlatAppearance.BorderSize = 0;
            this.button7.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Green;
            this.button7.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button7.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button7.ForeColor = System.Drawing.SystemColors.WindowText;
            this.button7.Image = ((System.Drawing.Image)(resources.GetObject("button7.Image")));
            this.button7.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button7.Location = new System.Drawing.Point(1002, -3);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(81, 30);
            this.button7.TabIndex = 100180;
            this.button7.Text = "Close";
            this.button7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button7.UseVisualStyleBackColor = false;
            this.button7.Click += new System.EventHandler(this.button7_Click);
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
            this.button15.Location = new System.Drawing.Point(925, -1);
            this.button15.Name = "button15";
            this.button15.Size = new System.Drawing.Size(74, 27);
            this.button15.TabIndex = 100181;
            this.button15.Text = "E&xcel";
            this.button15.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button15.UseVisualStyleBackColor = false;
            this.button15.Click += new System.EventHandler(this.button3_Click);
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
            this.btnDisplay.Location = new System.Drawing.Point(835, -1);
            this.btnDisplay.Name = "btnDisplay";
            this.btnDisplay.Size = new System.Drawing.Size(88, 27);
            this.btnDisplay.TabIndex = 100182;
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
            this.button16.Location = new System.Drawing.Point(728, -1);
            this.button16.Name = "button16";
            this.button16.Size = new System.Drawing.Size(106, 27);
            this.button16.TabIndex = 100183;
            this.button16.Text = "Print PDF";
            this.button16.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button16.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.button2.BackColor = System.Drawing.Color.Navy;
            this.button2.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.Yellow;
            this.button2.Image = ((System.Drawing.Image)(resources.GetObject("button2.Image")));
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(839, 101);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(114, 40);
            this.button2.TabIndex = 509;
            this.button2.Text = "PDF";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Visible = false;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // gitTextBox2
            // 
            this.gitTextBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.gitTextBox2.BackColor = System.Drawing.Color.White;
            this.gitTextBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitTextBox2.CharacterInput = GITCONTROL.GitTextBox.Cinput.ALLKEYBOARDKEYS;
            this.gitTextBox2.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitTextBox2.ForeColor = System.Drawing.Color.Black;
            this.gitTextBox2.InputValueYesNo = null;
            this.gitTextBox2.isMandatory = GITCONTROL.GitTextBox.Cinput2.YES;
            this.gitTextBox2.Location = new System.Drawing.Point(460, 423);
            this.gitTextBox2.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.gitTextBox2.Name = "gitTextBox2";
            this.gitTextBox2.Size = new System.Drawing.Size(268, 43);
            this.gitTextBox2.TabIndex = 100234;
            this.gitTextBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.gitTextBox2.Value = "0";
            // 
            // gitTextBox1
            // 
            this.gitTextBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.gitTextBox1.BackColor = System.Drawing.Color.White;
            this.gitTextBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gitTextBox1.CharacterInput = GITCONTROL.GitTextBox.Cinput.ALLKEYBOARDKEYS;
            this.gitTextBox1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gitTextBox1.ForeColor = System.Drawing.Color.Black;
            this.gitTextBox1.InputValueYesNo = null;
            this.gitTextBox1.isMandatory = GITCONTROL.GitTextBox.Cinput2.YES;
            this.gitTextBox1.Location = new System.Drawing.Point(807, 423);
            this.gitTextBox1.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.gitTextBox1.Name = "gitTextBox1";
            this.gitTextBox1.Size = new System.Drawing.Size(276, 43);
            this.gitTextBox1.TabIndex = 100232;
            this.gitTextBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.gitTextBox1.Value = "0";
            this.gitTextBox1.Visible = false;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(737, 443);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(65, 19);
            this.label6.TabIndex = 100233;
            this.label6.Text = "TOTAL :";
            this.label6.Visible = false;
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(409, 443);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(48, 19);
            this.label7.TabIndex = 100235;
            this.label7.Text = "QTY :";
            // 
            // IE_Prodwise
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1085, 468);
            this.Controls.Add(this.gitTextBox2);
            this.Controls.Add(this.gitTextBox1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.gitDataGrid1);
            this.Controls.Add(this.gitLabel3);
            this.Controls.Add(this.gitLabel2);
            this.Controls.Add(this.gitLabel1);
            this.Controls.Add(this.gitLabel34);
            this.Controls.Add(this.cmb_godown);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.button15);
            this.Controls.Add(this.btnDisplay);
            this.Controls.Add(this.button16);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.TDate);
            this.Controls.Add(this.FDate);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cmb_Branch);
            this.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "IE_Prodwise";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CustomerMaster";
            this.Load += new System.EventHandler(this.CustomerMaster_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.CustomerMaster_KeyPress);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CustomerMaster_KeyDown);
            this.panel4.ResumeLayout(false);
            this.panel7.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gitDataGrid1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox cmb_Branch;
        private System.Windows.Forms.DateTimePicker FDate;
        private System.Windows.Forms.DateTimePicker TDate;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button15;
        private System.Windows.Forms.Button btnDisplay;
        private System.Windows.Forms.Button button16;
        private System.Windows.Forms.ComboBox cmb_godown;
        private GITCONTROL.GitLabel gitLabel1;
        private GITCONTROL.GitLabel gitLabel34;
        private GITCONTROL.GitLabel gitLabel2;
        private GITCONTROL.GitLabel gitLabel3;
        private System.Windows.Forms.DataGridView gitDataGrid1;
        public System.Windows.Forms.Label label3;
        public GITCONTROL.GitTextBox gitTextBox2;
        public GITCONTROL.GitTextBox gitTextBox1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;

    }
}
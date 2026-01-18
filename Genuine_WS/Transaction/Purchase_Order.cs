using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;
using System.Drawing.Imaging;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Globalization;
using Genuine_WS.Common;

namespace Genuine_WS.Transaction
{
    public partial class Purchase_Order : Form
    {


        string ErrorMessage = "";

        string EntryStatus = "NEW";
        public Purchase_Order()
        {
            InitializeComponent();
            tabControl1.Appearance = TabAppearance.FlatButtons;
            tabControl1.ItemSize = new Size(0, 1);
            tabControl1.SizeMode = TabSizeMode.Fixed;
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private DataGridViewNumericTextBoxColumn so_iid = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn so_genid = new DataGridViewNumericTextBoxColumn();
        private DataGridViewTextBoxColumn so_id = new DataGridViewTextBoxColumn();
        private DataGridViewTextBoxColumn so_uniqno = new DataGridViewTextBoxColumn();
        private DataGridViewTextBoxColumn so_orderno = new DataGridViewTextBoxColumn();
        private DataGridViewTextBoxColumn so_date = new DataGridViewTextBoxColumn();
        private DataGridViewTextBoxColumn so_contact_no = new DataGridViewTextBoxColumn();
        private DataGridViewTextBoxColumn so_cus_id = new DataGridViewTextBoxColumn();
        private DataGridViewTextBoxColumn so_cus_name = new DataGridViewTextBoxColumn();
        private DataGridViewTextBoxColumn so_cus_address1 = new DataGridViewTextBoxColumn();
        private DataGridViewTextBoxColumn so_cus_address2 = new DataGridViewTextBoxColumn();
        private DataGridViewTextBoxColumn so_cus_city = new DataGridViewTextBoxColumn();
        private DataGridViewTextBoxColumn so_cus_scode = new DataGridViewTextBoxColumn();
        private DataGridViewTextBoxColumn so_prod_code = new DataGridViewTextBoxColumn();
        private DataGridViewNumericTextBoxColumn so_prod_id = new DataGridViewNumericTextBoxColumn();
        private DataGridViewTextBoxColumn so_prod_name = new DataGridViewTextBoxColumn();
        private DataGridViewTextBoxColumn so_uom = new DataGridViewTextBoxColumn();
        private DataGridViewTextBoxColumn so_hsn_code = new DataGridViewTextBoxColumn();
        private DataGridViewTextBoxColumn so_pcs_qty = new DataGridViewTextBoxColumn();
        private DataGridViewNumericTextBoxColumn so_qty = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn so_rate = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn so_gst_per = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn so_mrp = new DataGridViewNumericTextBoxColumn();

        private DataGridViewNumericTextBoxColumn so_bag_qty = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn so_free = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn so_disc_per = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn so_discamt = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn so_disc = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn so_sub_total = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn so_taxable = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn so_igst_per = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn so_sgst_per = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn so_cgst_per = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn so_igst_amt = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn so_sgst_amt = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn so_cgst_amt = new DataGridViewNumericTextBoxColumn();

        private DataGridViewNumericTextBoxColumn so_gst_amt = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn so_net_amt = new DataGridViewNumericTextBoxColumn();
        private DataGridViewTextBoxColumn so_type = new DataGridViewTextBoxColumn();
        private DataGridViewTextBoxColumn so_vstatus = new DataGridViewTextBoxColumn();


        public void get_Grid()
        {
            Dgv1.DgvSeleDisp = new DataGridView();

            {
                var withBlock = so_genid;
                withBlock.DataPropertyName = "so_genid";
                withBlock.Name = "so_genid";
                withBlock.HeaderText = "#";
                withBlock.Width = 30;
                withBlock.ReadOnly = true;

                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "#########";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = so_prod_id;
                withBlock.DataPropertyName = "so_prod_id";
                withBlock.Name = "so_prod_id";
                withBlock.HeaderText = "Prod_ID";
                withBlock.Width = 40;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "#########";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }



            {
                var withBlock = so_prod_code;
                withBlock.DataPropertyName = "so_prod_code";
                withBlock.Name = "so_prod_code";
                withBlock.HeaderText = "Code";
                withBlock.Width = 150;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;


            }
            {
                var withBlock = so_prod_name;
                withBlock.DataPropertyName = "so_prod_name";
                withBlock.Name = "so_prod_name";
                withBlock.HeaderText = "Item Name";
                withBlock.Width = 400;
                withBlock.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }



            {
                var withBlock = so_pcs_qty;
                withBlock.DataPropertyName = "so_pcs_qty";
                withBlock.Name = "so_pcs_qty";
                withBlock.HeaderText = "PCS";
                withBlock.Width = 100;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = so_qty;
                withBlock.DataPropertyName = "so_qty";
                withBlock.Name = "so_qty";
                withBlock.HeaderText = "Qty";
                withBlock.Width = 100;
                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }


            {
                var withBlock = so_uom;
                withBlock.DataPropertyName = "so_uom";
                withBlock.Name = "so_uom";
                withBlock.HeaderText = "UOM";
                withBlock.Width = 80;
                withBlock.Visible = true;
                withBlock.ReadOnly = true;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft;
                withBlock.DefaultCellStyle.Format = "";
            }

            {
                var withBlock = so_rate;
                withBlock.DataPropertyName = "so_rate";
                withBlock.Name = "so_rate";
                withBlock.HeaderText = "Unit Price";
                withBlock.Width = 100;
                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = so_hsn_code;
                withBlock.DataPropertyName = "so_hsn_code";
                withBlock.Name = "so_hsn_code";
                withBlock.HeaderText = "HSN Code";
                withBlock.Visible = false;
                withBlock.Width = 80;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }


            {
                var withBlock = so_gst_per;
                withBlock.DataPropertyName = "so_gst_per";
                withBlock.Name = "so_gst_per";
                withBlock.HeaderText = "GST(%)";
                withBlock.Width = 80;
                withBlock.Visible = true;
                withBlock.ReadOnly = true;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }


            {
                var withBlock = so_mrp;
                withBlock.DataPropertyName = "so_mrp";
                withBlock.Name = "so_mrp";
                withBlock.HeaderText = "MRP";
                withBlock.Width = 80;
                withBlock.Visible = false;
                withBlock.ReadOnly = true;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = so_bag_qty;
                withBlock.DataPropertyName = "so_bag_qty";
                withBlock.Name = "so_bag_qty";
                withBlock.HeaderText = "BAG";
                withBlock.Width = 80;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            {
                var withBlock = so_free;
                withBlock.DataPropertyName = "so_free";
                withBlock.Name = "so_free";
                withBlock.HeaderText = "Free";
                withBlock.Width = 80;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            {
                var withBlock = so_disc_per;
                withBlock.DataPropertyName = "so_disc_per";
                withBlock.Name = "so_disc_per";
                withBlock.HeaderText = "Disc(%)";
                withBlock.Width = 80;

                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = so_discamt;
                withBlock.DataPropertyName = "so_discamt";
                withBlock.Name = "so_discamt";
                withBlock.HeaderText = "Disc Amt.";
                withBlock.Width = 100;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }


            {
                var withBlock = so_disc;
                withBlock.DataPropertyName = "so_disc";
                withBlock.Name = "so_disc";
                withBlock.HeaderText = "Disc";
                withBlock.Width = 100;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###.00";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }



            {
                var withBlock = so_sub_total;
                withBlock.DataPropertyName = "so_sub_total";
                withBlock.Name = "so_sub_total";
                withBlock.HeaderText = "Total Amt";
                withBlock.Width = 120;
                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }


            {
                var withBlock = so_taxable;
                withBlock.DataPropertyName = "so_taxable";
                withBlock.Name = "so_taxable";
                withBlock.HeaderText = "Taxable";
                withBlock.Visible = false;
                withBlock.Width = 120;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }


            {
                var withBlock = so_igst_per;
                withBlock.DataPropertyName = "so_igst_per";
                withBlock.Name = "so_igst_per";
                withBlock.HeaderText = "IGST Per";
                withBlock.Width = 120;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = so_sgst_per;
                withBlock.DataPropertyName = "so_sgst_per";
                withBlock.Name = "so_sgst_per";
                withBlock.HeaderText = "SGST Per";
                withBlock.Width = 120;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = so_cgst_per;
                withBlock.DataPropertyName = "so_cgst_per";
                withBlock.Name = "so_cgst_per";
                withBlock.HeaderText = "CGST Per";
                withBlock.Width = 120;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = so_igst_amt;
                withBlock.DataPropertyName = "so_igst_amt";
                withBlock.Name = "so_igst_amt";
                withBlock.HeaderText = "IGST Amt";
                withBlock.Width = 120;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = so_sgst_amt;
                withBlock.DataPropertyName = "so_sgst_amt";
                withBlock.Name = "so_sgst_amt";
                withBlock.HeaderText = "SGST Amt";
                withBlock.Width = 120;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = so_cgst_amt;
                withBlock.DataPropertyName = "so_cgst_amt";
                withBlock.Name = "so_cgst_amt";
                withBlock.HeaderText = "CGST Amt";
                withBlock.Width = 120;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = so_gst_amt;
                withBlock.DataPropertyName = "so_gst_amt";
                withBlock.Name = "so_gst_amt";
                withBlock.HeaderText = "GST Amt";
                withBlock.Width = 120;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = so_net_amt;
                withBlock.DataPropertyName = "so_net_amt";
                withBlock.Name = "so_net_amt";
                withBlock.HeaderText = "Net Amt";
                withBlock.Width = 120;
                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
                // withBlock.DefaultCellStyle.ForeColor = Color.Blue;
            }

            {
                var withBlock = so_id;
                withBlock.DataPropertyName = "so_id";
                withBlock.Name = "so_id";
                withBlock.HeaderText = "SO ID";
                withBlock.Visible = false;
                withBlock.Width = 80;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            {
                var withBlock = so_uniqno;
                withBlock.DataPropertyName = "so_uniqno";
                withBlock.Name = "so_uniqno";
                withBlock.HeaderText = "UniqeNo";
                withBlock.Visible = false;
                withBlock.Width = 80;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            {
                var withBlock = so_orderno;
                withBlock.DataPropertyName = "so_orderno";
                withBlock.Name = "so_orderno";
                withBlock.HeaderText = "OrderNo";
                withBlock.Visible = false;
                withBlock.Width = 80;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            {
                var withBlock = so_date;
                withBlock.DataPropertyName = "so_date";
                withBlock.Name = "so_date";
                withBlock.HeaderText = "so_date";
                withBlock.Visible = false;
                withBlock.Width = 80;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            {
                var withBlock = so_contact_no;
                withBlock.DataPropertyName = "so_contact_no";
                withBlock.Name = "so_contact_no";
                withBlock.HeaderText = "so_contact_no";
                withBlock.Visible = false;
                withBlock.Width = 80;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            {
                var withBlock = so_cus_id;
                withBlock.DataPropertyName = "so_cus_id";
                withBlock.Name = "so_cus_id";
                withBlock.HeaderText = "so_cus_id";
                withBlock.Visible = false;
                withBlock.Width = 80;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            {
                var withBlock = so_cus_name;
                withBlock.DataPropertyName = "so_cus_name";
                withBlock.Name = "so_cus_name";
                withBlock.HeaderText = "so_cus_name";
                withBlock.Visible = false;
                withBlock.Width = 80;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            {
                var withBlock = so_cus_address1;
                withBlock.DataPropertyName = "so_cus_address1";
                withBlock.Name = "so_cus_address1";
                withBlock.HeaderText = "so_cus_address1";
                withBlock.Visible = false;
                withBlock.Width = 80;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            {
                var withBlock = so_cus_address2;
                withBlock.DataPropertyName = "so_cus_address2";
                withBlock.Name = "so_cus_address2";
                withBlock.HeaderText = "so_cus_address2";
                withBlock.Visible = false;
                withBlock.Width = 80;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            {
                var withBlock = so_cus_city;
                withBlock.DataPropertyName = "so_cus_city";
                withBlock.Name = "so_cus_city";
                withBlock.HeaderText = "so_cus_city";
                withBlock.Visible = false;
                withBlock.Width = 80;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            {
                var withBlock = so_cus_scode;
                withBlock.DataPropertyName = "so_cus_scode";
                withBlock.Name = "so_cus_scode";
                withBlock.HeaderText = "so_cus_scode";
                withBlock.Visible = false;
                withBlock.Width = 80;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }
            {
                var withBlock = so_type;
                withBlock.DataPropertyName = "so_type";
                withBlock.Name = "so_type";
                withBlock.HeaderText = "Type";
                withBlock.Visible = false;
                withBlock.Width = 80;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }
            {
                var withBlock = so_vstatus;
                withBlock.DataPropertyName = "so_vstatus";
                withBlock.Name = "so_vstatus";
                withBlock.HeaderText = "so_vstatus";
                withBlock.Visible = false;
                withBlock.Width = 80;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }


            {
                var withBlock = Dgv1;
                Dgv1.ColumnHeadersDefaultCellStyle.ForeColor = Color.WhiteSmoke;//System.Drawing.SystemColors.GrayText;
                Dgv1.ColumnHeadersDefaultCellStyle.BackColor = Color.RoyalBlue;
                withBlock.Rows.Clear();
                withBlock.Columns.Clear();
                withBlock.AutoGenerateColumns = false;
                withBlock.Columns.Add(so_genid);
                withBlock.Columns.Add(so_prod_id);
                withBlock.Columns.Add(so_prod_code);
                withBlock.Columns.Add(so_prod_name);
                withBlock.Columns.Add(so_pcs_qty);
                withBlock.Columns.Add(so_qty);
                withBlock.Columns.Add(so_uom);
                withBlock.Columns.Add(so_rate);
                withBlock.Columns.Add(so_hsn_code);
                withBlock.Columns.Add(so_gst_per);
                withBlock.Columns.Add(so_mrp);
                withBlock.Columns.Add(so_bag_qty);
                withBlock.Columns.Add(so_free);
                withBlock.Columns.Add(so_disc_per);
                withBlock.Columns.Add(so_discamt);
                withBlock.Columns.Add(so_disc);
                withBlock.Columns.Add(so_sub_total);
                withBlock.Columns.Add(so_taxable);
                withBlock.Columns.Add(so_igst_per);
                withBlock.Columns.Add(so_sgst_per);
                withBlock.Columns.Add(so_cgst_per);
                withBlock.Columns.Add(so_igst_amt);
                withBlock.Columns.Add(so_sgst_amt);
                withBlock.Columns.Add(so_cgst_amt);
                withBlock.Columns.Add(so_gst_amt);
                withBlock.Columns.Add(so_net_amt);
                withBlock.Columns.Add(so_id);
                withBlock.Columns.Add(so_uniqno);
                withBlock.Columns.Add(so_orderno);
                withBlock.Columns.Add(so_date);
                withBlock.Columns.Add(so_contact_no);
                withBlock.Columns.Add(so_cus_id);
                withBlock.Columns.Add(so_cus_name);
                withBlock.Columns.Add(so_cus_address1);
                withBlock.Columns.Add(so_cus_address2);
                withBlock.Columns.Add(so_cus_city);
                withBlock.Columns.Add(so_cus_scode);
                withBlock.Columns.Add(so_type);
                withBlock.Columns.Add(so_vstatus);

            }


        }

        private void Order_Load(object sender, EventArgs e)
        {
            dbfunction.DGVStyle(DGV_Customer, "2","");
            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_Branch_subid '" + dbfunction.Branch + "'");
                cmb_Branch.DataSource = dbfunction.dt_subbranch;
                cmb_Branch.DisplayMember = "Branch_Code";
                cmb_Branch.ValueMember = "Branch_ID";
                cmb_Branch.SelectedIndex = 0;

                cmb_branch_rpt.DataSource = dbfunction.dt_subbranch;
                cmb_branch_rpt.DisplayMember = "Branch_Code";
                cmb_branch_rpt.ValueMember = "Branch_ID";
                cmb_branch_rpt.SelectedIndex = 0;

                cmb_branch_rpt1.DataSource = dbfunction.dt_subbranch;
                cmb_branch_rpt1.DisplayMember = "Branch_Code";
                cmb_branch_rpt1.ValueMember = "Branch_ID";
                cmb_branch_rpt1.SelectedIndex = 0;
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.getTable(SQL_Data.User_Data);
                cmb_user.DataSource = dt;
                cmb_user.DisplayMember = "Name";
                cmb_user.ValueMember = "ID";
                cmb_user.SelectedIndex = 0;

                cmb_user_rpt.DataSource = dt;
                cmb_user_rpt.DisplayMember = "Name";
                cmb_user_rpt.ValueMember = "ID";
                cmb_user_rpt.SelectedIndex = 0;

                DataTable dt2 = dbfunction.getTable(SQL_Data.User_Data2);
                cmb_user_rpt1.DataSource = dt2;
                cmb_user_rpt1.DisplayMember = "Name";
                cmb_user_rpt1.ValueMember = "ID";
                cmb_user_rpt1.SelectedIndex = 0;
            }
            catch { }
            txt_UniqNo.Text = get_Uniq_No(cmb_Branch.SelectedValue.ToString());
            get_Bill_No();
            get_Grid();
        }

        private void Dgv1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            Dgv1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = (Dgv1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value == null) ? string.Empty : Dgv1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();


            if (e.ColumnIndex >= 8 || e.ColumnIndex <= 14)
            {
                index_ = e.RowIndex;
                Clac(index_);

            }
            //if (e.ColumnIndex == 2)
            //{
            //    string S = "";
            //    try
            //    {
            //        S = Dgv1.Rows[e.RowIndex].Cells[e.ColumnIndex + 1].Value.ToString();
            //    }
            //    catch
            //    {
            //        S = "";
            //    }

            //    if (Dgv1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString() != "" && S == "")
            //    {
            //        get_Barcode_Data(Dgv1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString());
            //    }
            //}

        }


        int index_ = 0;
        
        public void get_Barcode_Data(string Data)
        {
            SQL_Data.PData = Data;
            if (!SQL_Data.isload_PD)
            {
                SQL_Data.dt_PD = dbfunction.getTable(SQL_Data.Product_Data);
                SQL_Data.isload_PD = true;
            }

            try
            {
                DataTable dt = SQL_Data.dt_PD.Select("pm_ID='" + Data + "'").CopyToDataTable();
                if (dt.Rows.Count > 0)
                {

                    //if (dt.Rows.Count > 1)
                    //{
                    //    dbfunction.Item_Code = Data;
                    //    dbfunction.dataload = false;
                    //    DialogResult s = dbfunction.ObjMRP_Details.ShowDialog();
                    //    if (dbfunction.dataload)
                    //    {
                    //        dt = dbfunction.getTable("select * from Item_Master" + dbfunction.Branch + " where Item_Code='" + Data + "' and  MRP='" + dbfunction.Item_MRP + "'");
                    //    }
                    //}

                    Dgv1.Rows[index_].Cells["so_genid"].Value = index_ + 1;
                    Dgv1.Rows[index_].Cells["so_prod_id"].Value = dt.Rows[0]["pm_id"].ToString();
                    Dgv1.Rows[index_].Cells["so_prod_code"].Value = dt.Rows[0]["pm_code"].ToString();
                    Dgv1.Rows[index_].Cells["so_prod_name"].Value = dt.Rows[0]["pm_name"].ToString();
                    Dgv1.Rows[index_].Cells["so_pcs_qty"].Value = "1";
                    Dgv1.Rows[index_].Cells["so_qty"].Value = "1";
                    Dgv1.Rows[index_].Cells["so_uom"].Value = dt.Rows[0]["pm_uom"].ToString();
                    Dgv1.Rows[index_].Cells["so_rate"].Value = dt.Rows[0]["pm_arate"].ToString();
                    Dgv1.Rows[index_].Cells["so_hsn_code"].Value = dt.Rows[0]["pm_hsncode"].ToString();
                    Dgv1.Rows[index_].Cells["so_gst_per"].Value = dt.Rows[0]["pm_gst"].ToString();
                    Dgv1.Rows[index_].Cells["so_mrp"].Value = dt.Rows[0]["pm_mrpprice"].ToString();
                    Dgv1.Rows[index_].Cells["so_bag_qty"].Value = "1";
                    Dgv1.Rows[index_].Cells["so_free"].Value = "0";
                    Dgv1.Rows[index_].Cells["so_disc_per"].Value = "0.00";
                    Dgv1.Rows[index_].Cells["so_discamt"].Value = "0.00";
                    Dgv1.Rows[index_].Cells["so_disc"].Value = "0.00";
                    dbfunction.Item_GST = dt.Rows[0]["pm_gst"].ToString();
                    if (State_Code == "33")
                    {
                        Dgv1.Rows[index_].Cells["so_sgst_per"].Value = (decimal.Parse(dbfunction.Item_GST) / 2).ToString("0.00");
                        Dgv1.Rows[index_].Cells["so_cgst_per"].Value = (decimal.Parse(dbfunction.Item_GST) / 2).ToString("0.00");
                        Dgv1.Rows[index_].Cells["so_igst_per"].Value = "0.00";
                    }
                    else
                    {
                        Dgv1.Rows[index_].Cells["so_sgst_per"].Value = "0.00";
                        Dgv1.Rows[index_].Cells["so_cgst_per"].Value = "0.00";
                        Dgv1.Rows[index_].Cells["so_igst_per"].Value = dbfunction.Item_GST;
                    }


                    Dgv1.Rows[index_].Cells["so_id"].Value = "";
                    Dgv1.Rows[index_].Cells["so_uniqno"].Value = "";
                    Dgv1.Rows[index_].Cells["so_orderno"].Value = "";
                    Dgv1.Rows[index_].Cells["so_date"].Value = "";
                    Dgv1.Rows[index_].Cells["so_contact_no"].Value = "";
                    Dgv1.Rows[index_].Cells["so_cus_id"].Value = "";
                    Dgv1.Rows[index_].Cells["so_cus_name"].Value = "";
                    Dgv1.Rows[index_].Cells["so_cus_address1"].Value = "";
                    Dgv1.Rows[index_].Cells["so_cus_address2"].Value = "";
                    Dgv1.Rows[index_].Cells["so_cus_city"].Value = "";
                    Dgv1.Rows[index_].Cells["so_cus_scode"].Value = "";
                    Dgv1.Rows[index_].Cells["so_type"].Value = "CREDIT";
                    Dgv1.Rows[index_].Cells["so_vstatus"].Value = "Desktop";

                }
                else
                {
                    //dbfunction.check_stock = false;
                    Genuine_ERP.Common_Data.Stock_Data ob = new Genuine_ERP.Common_Data.Stock_Data();
                    ob.load();
                    ob.vinTextBox1.Text = Data;
                    DialogResult s = ob.ShowDialog();

                    if (dbfunction.dataload)
                    {
                        get_Barcode_Data(dbfunction.Item_ID);

                    }
                }
            }
            catch
            {
                Genuine_ERP.Common_Data.Stock_Data ob = new Genuine_ERP.Common_Data.Stock_Data();
                ob.load();
                ob.vinTextBox1.Text = Data;
                DialogResult s = ob.ShowDialog();

                if (dbfunction.dataload)
                {
                    get_Barcode_Data(dbfunction.Item_ID);

                }
            }
        }

        bool isopen = true;
        public void get_Item_Data()
        {
            if (isopen)
            {
                Genuine_ERP.Common_Data.Stock_Data ob = new Genuine_ERP.Common_Data.Stock_Data();
                //ob.vinTextBox1.Text = Data;
                DialogResult s = ob.ShowDialog();

                if (dbfunction.dataload)
                {
                    get_Barcode_Data(dbfunction.Item_ID);

                }
            }
            else
            {

                isopen = true;
                try
                {

                    Dgv1.Rows.RemoveAt(Dgv1.CurrentRow.Index - 1);

                    //calculate();
                }
                catch (Exception ex) { }
            }
        }

        public void get_Item_Master()
        {
            //try
            //{
            //    dbfunction.ObjAdd_Item.Item_Code.Text = Dgv1.CurrentRow.Cells["Item_Code"].Value.ToString();
            //    dbfunction.Item_Master_Item = Dgv1.CurrentRow.Cells["Item_Code"].Value.ToString();
            //}
            //catch
            //{
            //    dbfunction.ObjAdd_Item.Item_Code.Text = "";
            //}
            //dbfunction.ObjAdd_Item.ShowDialog();
            //if (dbfunction.dataload == true)
            //{
            //    Dgv1.Focus();
            //    get_Barcode_Data(dbfunction.Item_Master_Item);
            //}

        }

        private void Dgv1_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (Dgv1.CurrentCell.ColumnIndex <= 2)
            {

                TextBox txtUserName = (TextBox)e.Control;
                txtUserName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txtUserName.AutoCompleteSource = AutoCompleteSource.CustomSource;
                AutoCompleteStringCollection col = new AutoCompleteStringCollection();

                for (int i = 0; i < dbfunction.dt_Items.Rows.Count; i++)
                {

                    col.Add(dbfunction.dt_Items.Rows[i]["Item_Name"].ToString());
                }
                txtUserName.AutoCompleteCustomSource = col;
            }
        }

        private void Dgv1_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            index_ = e.RowIndex;


            //    if (Validate())
            //    {
            //        MessageBox.Show(ErrorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        return;
            //    }
            if (e.ColumnIndex == 0)
            {
                SendKeys.Send("{Tab}");
            }

            if (e.ColumnIndex == 3)
            {
                try
                {
                    if ((!Dgv1.Rows[index_].Cells[2].Value.ToString().Equals("")) && (Dgv1.Rows[index_].Cells[3].Value == null || Dgv1.Rows[index_].Cells[3].Value.ToString().Equals("")))
                    {
                        get_Barcode_Data(Dgv1.Rows[index_].Cells[0].Value.ToString());

                        return;
                    }


                }
                catch (Exception ex)
                {

                }


            }

            if (e.ColumnIndex == 3)
            {
                try
                {
                    if (Dgv1.Rows[index_].Cells[2].Value.ToString().Equals(""))
                    {
                        get_Item_Data();
                        calculate();

                    }
                }
                catch
                {
                    get_Item_Data();
                    calculate();

                }


            }

        }



        string State_Code = "33";
        string Tax_Type = "Inclusive";
        public void Clac(int index_)
        {
            try
            {
                Tax_Type = Tax_Type1.Text;
                decimal Price = decimal.Parse(Dgv1.Rows[index_].Cells["so_rate"].Value.ToString());
                decimal Dis_Amt = decimal.Parse(Dgv1.Rows[index_].Cells["so_disc"].Value.ToString());
                decimal Dis_Per = decimal.Parse(Dgv1.Rows[index_].Cells["so_disc_per"].Value.ToString());

                decimal Qty = 0.0m;
                try
                {
                    Qty = decimal.Parse(Dgv1.Rows[index_].Cells["so_qty"].Value.ToString());
                }
                catch { }
                decimal T_Dsic1 = decimal.Parse(Dgv1.Rows[index_].Cells["so_discamt"].Value.ToString());

                if ((T_Dsic1) > 0)
                {
                    try
                    {
                        decimal d_p = ((T_Dsic1) / (Qty * Price)) * 100;

                        Dis_Per = d_p;
                        Dgv1.Rows[index_].Cells["so_disc_per"].Value = Dis_Per;

                    }
                    catch { }

                }
                //else
                //{
                //    Dis_Per = 0.0m;
                //    Dgv1.Rows[index_].Cells["so_disc_per"].Value = "0";
                //}
                if (Dis_Per > 0)
                {
                    Dis_Amt = (Price / 100) * Dis_Per;
                    Dgv1.Rows[index_].Cells["so_disc"].Value = Dis_Amt.ToString("0.00");
                }
                else
                {
                    Dgv1.Rows[index_].Cells["so_disc"].Value = "0";
                }


                Dis_Amt = decimal.Parse(Dgv1.Rows[index_].Cells["so_disc"].Value.ToString());
                Dis_Per = decimal.Parse(Dgv1.Rows[index_].Cells["so_disc_per"].Value.ToString());


                decimal Final_Amt = Price - (Dis_Amt);
                decimal Final_Price = Final_Amt;
                decimal subtoal = Final_Amt * Qty;
                Final_Amt = subtoal;
                decimal IGST_Per = decimal.Parse(Dgv1.Rows[index_].Cells["so_igst_per"].Value.ToString());
                decimal SGST_Per = decimal.Parse(Dgv1.Rows[index_].Cells["so_sgst_per"].Value.ToString());
                decimal CGST_Per = decimal.Parse(Dgv1.Rows[index_].Cells["so_cgst_per"].Value.ToString());
                decimal GST_Per = decimal.Parse(Dgv1.Rows[index_].Cells["so_gst_per"].Value.ToString());

                decimal IGST_AMT = 0.0m;
                decimal SGST_AMT = 0.0m;
                decimal CGST_AMT = 0.0m;
                decimal GST_AMT = 0.0m;


                if (Tax_Type == "Inclusive")
                {
                    IGST_AMT = (Final_Amt / (100 + GST_Per)) * IGST_Per;
                    SGST_AMT = (Final_Amt / (100 + GST_Per)) * SGST_Per;
                    CGST_AMT = (Final_Amt / (100 + GST_Per)) * CGST_Per;
                    GST_AMT = (Final_Amt / (100 + GST_Per)) * GST_Per;
                    Final_Amt = (Final_Amt / (100 + GST_Per)) * 100;
                    Final_Price = (Final_Price / (100 + GST_Per)) * 100;

                }
                else
                {

                    IGST_AMT = (Final_Amt / (100)) * IGST_Per;
                    SGST_AMT = (Final_Amt / (100)) * SGST_Per;
                    CGST_AMT = (Final_Amt / (100)) * CGST_Per;
                    GST_AMT = (Final_Amt / (100)) * GST_Per;
                    Final_Amt = (Final_Amt / (100)) * 100;
                    Final_Price = (Final_Price / (100 + GST_Per)) * 100;
                }


                Dgv1.Rows[index_].Cells["so_sub_total"].Value = Final_Amt.ToString("0.00");

                Dgv1.Rows[index_].Cells["so_taxable"].Value = Final_Price.ToString("0.00");
                Dgv1.Rows[index_].Cells["so_igst_amt"].Value = IGST_AMT.ToString("0.00");
                Dgv1.Rows[index_].Cells["so_sgst_amt"].Value = SGST_AMT.ToString("0.00");
                Dgv1.Rows[index_].Cells["so_cgst_amt"].Value = CGST_AMT.ToString("0.00");
                Dgv1.Rows[index_].Cells["so_gst_amt"].Value = GST_AMT.ToString("0.00");

                Dgv1.Rows[index_].Cells["so_net_amt"].Value = (Final_Amt + GST_AMT).ToString("0.00");

                // Dgv1.Rows[index_].Cells["Profit"].Value = (decimal.Parse(Dgv1.Rows[index_].Cells["Net_Amt"].Value.ToString()) - ((decimal.Parse(Dgv1.Rows[index_].Cells["Land_Cost"].Value.ToString()) * decimal.Parse(Dgv1.Rows[index_].Cells["Qty"].Value.ToString())))).ToString("0.00");

                calculate();
            }
            catch (Exception ex)
            {

            }
        }

        public void calculate()
        {
            calculate1();
        }
        public void calculate1()
        {
            try
            {
                double Totalqty = 0.0;
                double TotalPrice = 0.0;
                double TotalPricevalue = 0.0;
                double SGSTPer = 0.0;
                double CGSTPer = 0.0;
                double SGSTPervalue = 0.0;
                double CGSTPervalue = 0.0;
                double GSTPer = 0.0;
                double GSTPervalue = 0.0;
                double SGSTAmt = 0.0;
                double CGSTAmt = 0.0;
                double SGSTAmtvalue = 0.0;
                double CGSTAmtvalue = 0.0;
                double GSTAmt = 0.0;
                double GSTAmtvalue = 0.0;
                double IGSTPer = 0.0;
                double IGSTAmt = 0.0;
                double IGSTPervalue = 0.00;
                double IGSTAmtvalue = 0.0;

                double Disc_amt = 0.0;

                double T_Profit = 0.0;


                for (int i = 0; i < Dgv1.Rows.Count; i++)
                {
                    try
                    {

                        Totalqty += float.Parse(Dgv1.Rows[i].Cells["so_qty"].Value.ToString());



                        TotalPrice = float.Parse(Dgv1.Rows[i].Cells["so_sub_total"].Value.ToString());
                        TotalPricevalue = TotalPricevalue + TotalPrice;

                        SGSTAmt = float.Parse(Dgv1.Rows[i].Cells["so_sgst_amt"].Value.ToString());
                        SGSTAmtvalue = SGSTAmtvalue + SGSTAmt;

                        CGSTAmt = float.Parse(Dgv1.Rows[i].Cells["so_cgst_amt"].Value.ToString());
                        CGSTAmtvalue = CGSTAmtvalue + CGSTAmt;

                        GSTAmt = float.Parse(Dgv1.Rows[i].Cells["so_gst_amt"].Value.ToString());
                        GSTAmtvalue = GSTAmtvalue + GSTAmt;

                        SGSTPer = float.Parse(Dgv1.Rows[i].Cells["so_sgst_per"].Value.ToString());
                        SGSTPervalue = SGSTPervalue + SGSTPer;

                        CGSTPer = float.Parse(Dgv1.Rows[i].Cells["so_cgst_per"].Value.ToString());
                        CGSTPervalue = CGSTPervalue + CGSTPer;

                        IGSTPer = float.Parse(Dgv1.Rows[i].Cells["so_igst_per"].Value.ToString());
                        IGSTPervalue = IGSTPervalue + IGSTPer;

                        IGSTAmt = float.Parse(Dgv1.Rows[i].Cells["so_igst_amt"].Value.ToString());
                        IGSTAmtvalue = IGSTAmtvalue + IGSTAmt;

                        Disc_amt += (float.Parse(Dgv1.Rows[i].Cells["so_disc"].Value.ToString()) * float.Parse(Dgv1.Rows[i].Cells["so_qty"].Value.ToString()));



                    }
                    catch { }
                }



                Disc_Amt.Text = Disc_amt.ToString("0.00");
                Sub_Total.Text = (TotalPricevalue + Disc_amt).ToString("0.00");
                Tot_Qty.Text = Totalqty.ToString("0.00");
                Net_Amt.Text = Math.Round((TotalPricevalue + CGSTAmtvalue + CGSTAmtvalue + IGSTAmtvalue)).ToString("0.00");

            }
            catch { }
        }


        public void Get_Cust()
            {
            try
            {
                //if(!SQL_Data.isload_CD)
                //{
                //    SQL_Data.dt_CD = dbfunction.getTable(SQL_Data.Customer_Data);
                //    SQL_Data.isload_CD = true;
                //}
                DataTable dt = dbfunction.dt_fetchparty.Select("cus_id='" + cusid.ToString() + "'").CopyToDataTable();
                if (dt.Rows.Count > 0)
                {
                    cus_name.Text = dt.Rows[0]["cus_name"].ToString();
                    cus_addr.Text = dt.Rows[0]["cus_address"].ToString();
                    cus_contactno.Text = dt.Rows[0]["cus_contactno"].ToString();
                }
            }
            catch { }
        }

        int cusid = 0;
        private void cus_contactno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                {
                try
                {
                    if (cus_contactno.Text != "")
                    {
                        if ((DGV_Customer.Rows.Count) > 0   )
                        {
                            cusid = int.Parse(DGV_Customer.SelectedRows[0].Cells["ID"].Value.ToString());
                            Get_Cust();
                            SendKeys.Send("{TAB}");
                        }
                        else
                        {
                            //{
                            //    DialogResult result = MessageBox.Show("Do You want to Add new Customer Press Yes", "Validation", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
                            //    if (result == DialogResult.Yes)
                            //    {
                            //        cusid = 0;
                            //        cus_name.Focus();
                            //    }
                            //    else
                            //    {
                            //        cusid = 0;
                            //        //txt_Product.Focus();
                            //    }
                            //}
                        }
                        DGV_Customer.Visible = false;
                    }
                }
                catch (Exception xe)
                {
                    //Get_Cust();
                }
            }
            if (e.KeyCode == Keys.Down)
            {
                try
                {
                    if (DGV_Customer.Rows.Count >= 1)
                    {
                        DGV_Customer.CurrentCell = DGV_Customer.Rows[DGV_Customer.SelectedRows[0].Index + 1].Cells[1];
                    }
                }
                catch (Exception ex)
                { }
            }
            if (e.KeyCode == Keys.Up)
            {
                try
                {
                    if (DGV_Customer.Rows.Count >= 1)
                    {
                        DGV_Customer.CurrentCell = DGV_Customer.Rows[DGV_Customer.SelectedRows[0].Index - 1].Cells[1];
                    }
                }
                catch (Exception ex)
                { }
            }
            if (e.KeyCode == Keys.End)
            {
                //txt_received.Focus();
            }
            if (e.KeyCode == Keys.Subtract)
            {
                //dgvsales.Focus();
            }

        }


        public void fetch_customer(string Status)
        {
            try
            {
                //if (!SQL_Data.isload_CSG)
                //{
                //    string q = SQL_Data.Customer_Search_Data;
                //    SQL_Data.dt_CSG = dbfunction.getTable(q);
                //    if (SQL_Data.dt_CSG.Rows.Count > 0)
                //    {
                //        SQL_Data.isload_CSG = true;
                //    }
                //}
                //DataTable dt = SQL_Data.dt_CSG;//.Select("payStatus='" + Status.ToString() + "'").CopyToDataTable();
                //if(!dbfunction.cusBranch.Equals("0"))
                //{
                //    dt = dt.Select("Branch='" + dbfunction.cusBranch+"'").CopyToDataTable();
                //}
                if (dbfunction.dt_party == null)
                {
                    dbfunction.load_party("A", "1");
                }
                DataTable dt = dbfunction.dt_party; //dbfunction.getTable("pr_fetch_partyname_sales_combo '" + Status.ToString() + "','" + dbfunction.cusBranch + "','" + cmb_Route.Text + "'");
                DGV_Customer.DataSource = dt;
                DGV_Customer.Columns["ID"].Visible = false;
                DGV_Customer.Columns["Disc"].Visible = false;
                DGV_Customer.Columns["PType"].Visible = false;
                DGV_Customer.Columns["State"].Visible = false;
                DGV_Customer.Columns["PayStatus"].Visible = false;
                DGV_Customer.Columns["LedgerCode"].Visible = false;
                DGV_Customer.Columns["Status"].Visible = false;
                //DGV_Customer.Columns["OB"].Visible = false;
                DGV_Customer.Columns["Addr.Line1"].Visible = false;
                DGV_Customer.Columns["Addr.Line2"].Visible = false;
                DGV_Customer.Columns["S.Code"].Visible = false;
                DGV_Customer.Columns["GSTIN"].Visible = false;
                DGV_Customer.Columns["RouteName"].Visible = false;
                DGV_Customer.Columns["Pincode"].Visible = false;
                //DGV_Customer.Columns["Party"].Width = 300;

            }
            catch { }
        }

        private void cus_contactno_TextChanged(object sender, EventArgs e)
        {
            try
            {
                fetch_customer("P");
                cus_search(cus_contactno.Text);
            }
            catch { }
        }


        public void cus_search(string search)
        {
            try
            {
                if (search.ToString() == "" || search.ToString() == "+" || search.ToString() == "-")
                {
                    //panel4.Visible = true;
                    (DGV_Customer.DataSource as DataTable).DefaultView.RowFilter = "Party like '@'";
                    DGV_Customer.Visible = false;
                    //panel_NCustomer.Visible = false;
                }
                else if (search.ToString() == " ")
                {
                    DGV_Customer.Visible = true;
                    DGV_Customer.BringToFront();
                    (DGV_Customer.DataSource as DataTable).DefaultView.RowFilter = "";
                    //panel_NCustomer.Visible = false;
                }
                else
                {
                    DGV_Customer.Visible = true;
                    DGV_Customer.BringToFront();
                    (DGV_Customer.DataSource as DataTable).DefaultView.RowFilter = "Party like '" + search.ToString() + "%' or ContactNo like '" + search.ToString() + "%'";

                    if (DGV_Customer.Rows.Count == 0)
                    {
                        //panel_NCustomer.Visible = true;
                        //panel_NCustomer.BringToFront();
                        DGV_Customer.Visible = false;
                    }
                    else
                    {
                        //panel_NCustomer.Visible = false;
                        DGV_Customer.Visible = true;
                    }
                }
            }
            catch { }
        }

        int Error_Row = 0;
        public bool Validate1()
        {

            if ((string.IsNullOrEmpty(cusid.ToString())))
            {
                ErrorMessage = "Customer Name Should Not be Empty";
                cus_contactno.Focus();
                return true;
            }

            if ((string.IsNullOrEmpty(txt_InvoiceNo.Text.Trim())))
            {
                ErrorMessage = "Order No Should Not be Empty";
                txt_InvoiceNo.Focus();
                return true;
            }


            bool Flag = true;

            for (int i = 0; i < Dgv1.Rows.Count - 1; i++)
            {
                Error_Row = i;
                try
                {
                    //if (Dgv1.Rows[i].Cells["so_prod_code"].Value.ToString() == "")
                    //{
                    //    ErrorMessage = "Invalid Item Code Selected In Grid";
                    //    Dgv1.CurrentCell = Dgv1.Rows[i].Cells["so_prod_name"];
                    //    return true;

                    //}

                    if (Dgv1.Rows[i].Cells["so_prod_name"].Value.ToString() == "")
                    {
                        ErrorMessage = "Item Name Should Not Empty In Grid";
                        Dgv1.CurrentCell = Dgv1.Rows[i].Cells["so_prod_name"];
                        return true;

                    }

                    if (Dgv1.Rows[i].Cells["so_qty"].Value.ToString() == "")
                    {
                        ErrorMessage = "Qty Should Not Empty In Grid";
                        Dgv1.CurrentCell = Dgv1.Rows[i].Cells["so_qty"];
                        return true;

                    }
                    //try
                    //{
                    //    if (Dgv1.Rows[i].Cells["UOM"].Value.ToString() == "")
                    //    {
                    //        ErrorMessage = "Unit Should Not Empty In Grid";
                    //        Dgv1.CurrentCell = Dgv1.Rows[i].Cells["UOM"];
                    //        return true;

                    //    }
                    //}
                    //catch
                    //{
                    //    ErrorMessage = "Unit Should Not Empty In Grid";
                    //    Dgv1.CurrentCell = Dgv1.Rows[i].Cells["UOM"];
                    //    return true;
                    //}
                    if (Dgv1.Rows[i].Cells["so_rate"].Value.ToString() == "")
                    {
                        ErrorMessage = "Unit Price Should Not Empty In Grid";
                        Dgv1.CurrentCell = Dgv1.Rows[i].Cells["so_rate"];
                        return true;

                    }
                    if (Dgv1.Rows[i].Cells["so_sub_total"].Value.ToString() == "")
                    {
                        ErrorMessage = "Total Amt Should Not Empty In Grid";
                        Dgv1.CurrentCell = Dgv1.Rows[i].Cells["so_sub_total"];
                        return true;

                    }
                    if (Dgv1.Rows[i].Cells["so_gst_per"].Value.ToString() == "")
                    {
                        ErrorMessage = "GST(%) Should Not Empty In Grid";
                        Dgv1.CurrentCell = Dgv1.Rows[i].Cells["so_gst_per"];
                        return true;

                    }

                    if (Dgv1.Rows[i].Cells["so_disc_per"].Value.ToString() == "")
                    {
                        ErrorMessage = "Disc Per Should Not Empty In Grid";
                        Dgv1.CurrentCell = Dgv1.Rows[i].Cells["so_disc_per"];
                        return true;

                    }


                    if (Dgv1.Rows[i].Cells["so_net_amt"].Value.ToString() == "")
                    {
                        ErrorMessage = "Net Amt Should Not Empty In Grid";
                        Dgv1.CurrentCell = Dgv1.Rows[i].Cells["so_net_amt"];
                        return true;

                    }
                }
                catch (Exception ex)
                {
                    ErrorMessage = "Invalid Row Please Delete this Row" + ex.Message;
                    Dgv1.CurrentCell = Dgv1.Rows[i].Cells["so_prod_name"];
                    return true;

                }
            }


            return false;
        }



        private void button14_Click(object sender, EventArgs e)
        {
            save();
        }

        public void save()
        {
            Cursor.Current = Cursors.WaitCursor;


            if (Validate1())
            {
                Dgv1.Rows[Error_Row].DefaultCellStyle.BackColor = Color.FromArgb(247, 219, 221);

                MessageBox.Show(ErrorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (EntryStatus.Equals("NEW"))
            {
                txt_UniqNo.Text = get_Uniq_No(cmb_Branch.SelectedValue.ToString());
            }
            string Result = insert_Details();
            print_pdf();
            if (Result.Equals("True"))
            {
                MessageBox.Show("Details Saved Successfully ", "Sucess", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Clear();
            }
            else
            {
                MessageBox.Show(" " + Result, "Sucess", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        public static string isnull(object data, string d1)
        {
            if (data == null)
            {
                return d1;
            }
            else
            {
                return data.ToString();
            }
        }

        public string get_Uniq_No(string Company)
        {
            string Query = "";
            int year = (inc_date.Value.Month >= 4) ? inc_date.Value.Year : inc_date.Value.Year - 1;
            int next_year = year + 1;
            Query += "select 'PO'+convert(varchar,right(" + year + ",2))+convert(varchar,right(" + next_year + ",2))+'-'+convert(varchar,right('0000'+convert(varchar,isnull(max(convert(int,substring(so_uniqno,8,100))),0)+1),5)) from Purchase_Order where substring(so_uniqno,1,2)='PO' ";
            Query += " and convert(varchar,so_date,112)>convert(varchar,'" + year + "') +'0331'";
            Query += " and convert(varchar,so_date,112)<=convert(varchar,'" + next_year + "') +'0331'";
            DataTable dt = dbfunction.getTable(Query);

            return dt.Rows[0][0].ToString();
        }

        private void get_Bill_No()
        {

            DataTable dt = dbfunction.getTable("select isnull(max(convert(int,so_orderno)),0)+1 as Number from Purchase_Order where Convert(varchar,so_date,112)='" + inc_date.Value.ToString("yyyyMMdd") + "' and so_salesid='" + cmb_user.SelectedValue.ToString() + "'");
            if (dt.Rows.Count > 0)
            {
                txt_InvoiceNo.Text = dt.Rows[0][0].ToString();
            }

        }


        public string insert_Details()
        {

            DataTable ds = dbfunction.getTable("delete from Purchase_Order where so_uniqno='" + txt_UniqNo.Text + "'");
            int l = 1;
            try
            {
                string s = Dgv1.Rows[Dgv1.Rows.Count - 1].Cells["so_prod_id"].Value.ToString();
                int k = int.Parse(Dgv1.Rows[Dgv1.Rows.Count - 1].Cells["so_prod_id"].Value.ToString());
                if (k > 0)
                {
                    l = 0;
                }
            }
            catch (Exception ex)
            {
            }
            try
            {
                bool flag = true;
                for (int i = 0; i < Dgv1.Rows.Count - l; i++)
                {


                    decimal d = 0.0m;
                    try
                    {
                        d = decimal.Parse(Dgv1.Rows[i].Cells["so_qty"].Value.ToString());
                    }
                    catch { }

                    if (d <= 0)
                    {
                        break;
                    }
                    SqlConnection con = new SqlConnection(dbfunction.connection);
                    try
                    {
                        con.Open();
                        SqlCommand com = new SqlCommand();
                        com.Connection = con;
                        com.CommandType = CommandType.Text;
                        com.CommandText = " insert into Purchase_Order (so_genid,so_id,so_uniqno,so_orderno,so_date,so_contact_no,so_cus_id,so_cus_name,so_cus_address1,so_cus_address2,so_cus_city,so_cus_scode,so_prod_code,so_prod_id,so_prod_name,so_uom,so_hsn_code,so_pcs_qty,so_qty,so_rate,so_gst_per,so_mrp,so_bag_qty,so_free,so_disc_per,so_discamt,so_disc,so_sub_total,so_taxable,so_igst_per,so_sgst_per,so_cgst_per,so_igst_amt,so_sgst_amt,so_cgst_amt,so_gst_amt,so_net_amt,so_type,so_vstatus,so_salesid,so_salesperson,so_company,so_created_by,so_created_date,so_status) Values ( @so_genid,@so_id,@so_uniqno,@so_orderno,@so_date,@so_contact_no,@so_cus_id,@so_cus_name,@so_cus_address1,@so_cus_address2,@so_cus_city,@so_cus_scode,@so_prod_code,@so_prod_id,@so_prod_name,@so_uom,@so_hsn_code,@so_pcs_qty,@so_qty,@so_rate,@so_gst_per,@so_mrp,@so_bag_qty,@so_free,@so_disc_per,@so_discamt,@so_disc,@so_sub_total,@so_taxable,@so_igst_per,@so_sgst_per,@so_cgst_per,@so_igst_amt,@so_sgst_amt,@so_cgst_amt,@so_gst_amt,@so_net_amt,@so_type,@so_vstatus,@so_salesid,@so_salesperson,@so_company,@so_created_by,@so_created_date,@so_status )";
                        com.Parameters.Add("@so_genid", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_genid"].Value.ToString();

                        com.Parameters.Add("@so_id", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_id"].Value.ToString(); ;
                        com.Parameters.Add("@so_uniqno", SqlDbType.VarChar).Value = txt_UniqNo.Text.ToString();
                        com.Parameters.Add("@so_orderno", SqlDbType.VarChar).Value = txt_InvoiceNo.Text.ToString();
                        com.Parameters.Add("@so_date", SqlDbType.VarChar).Value = inc_date.Value.ToString("dd-MMM-yyyy");


                        com.Parameters.Add("@so_contact_no", SqlDbType.VarChar).Value = cus_contactno.Text.ToString();
                        com.Parameters.Add("@so_cus_id", SqlDbType.VarChar).Value = cusid.ToString();
                        com.Parameters.Add("@so_cus_name", SqlDbType.VarChar).Value = cus_name.Text.ToString();
                        com.Parameters.Add("@so_cus_address1", SqlDbType.VarChar).Value = cus_addr.Text.ToString();
                        com.Parameters.Add("@so_cus_address2", SqlDbType.VarChar).Value = "";
                        com.Parameters.Add("@so_cus_city", SqlDbType.VarChar).Value = "";
                        com.Parameters.Add("@so_cus_scode", SqlDbType.VarChar).Value = "33";
                        com.Parameters.Add("@so_prod_code", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_prod_code"].Value.ToString();
                        com.Parameters.Add("@so_prod_id", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_prod_id"].Value.ToString();
                        com.Parameters.Add("@so_prod_name", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_prod_name"].Value.ToString();
                        com.Parameters.Add("@so_uom", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_uom"].Value.ToString();
                        com.Parameters.Add("@so_hsn_code", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_hsn_code"].Value.ToString();
                        com.Parameters.Add("@so_pcs_qty", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_pcs_qty"].Value.ToString();
                        com.Parameters.Add("@so_qty", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_qty"].Value.ToString();
                        com.Parameters.Add("@so_rate", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_rate"].Value.ToString();
                        com.Parameters.Add("@so_gst_per", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_gst_per"].Value.ToString();
                        com.Parameters.Add("@so_mrp", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_mrp"].Value.ToString();
                        com.Parameters.Add("@so_bag_qty", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_bag_qty"].Value.ToString();
                        com.Parameters.Add("@so_free", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_free"].Value.ToString();
                        com.Parameters.Add("@so_disc_per", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_disc_per"].Value.ToString();
                        com.Parameters.Add("@so_discamt", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_discamt"].Value.ToString();
                        com.Parameters.Add("@so_disc", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_disc"].Value.ToString();
                        com.Parameters.Add("@so_sub_total", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_sub_total"].Value.ToString();
                        com.Parameters.Add("@so_taxable", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_taxable"].Value.ToString();
                        com.Parameters.Add("@so_igst_per", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_igst_per"].Value.ToString();
                        com.Parameters.Add("@so_sgst_per", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_sgst_per"].Value.ToString();
                        com.Parameters.Add("@so_cgst_per", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_cgst_per"].Value.ToString();
                        com.Parameters.Add("@so_igst_amt", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_igst_amt"].Value.ToString();
                        com.Parameters.Add("@so_sgst_amt", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_sgst_amt"].Value.ToString();
                        com.Parameters.Add("@so_cgst_amt", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_cgst_amt"].Value.ToString();
                        com.Parameters.Add("@so_gst_amt", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_gst_amt"].Value.ToString();
                        com.Parameters.Add("@so_net_amt", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_net_amt"].Value.ToString();
                        com.Parameters.Add("@so_type", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_type"].Value.ToString();
                        com.Parameters.Add("@so_vstatus", SqlDbType.VarChar).Value = Dgv1.Rows[i].Cells["so_vstatus"].Value.ToString();
                        com.Parameters.Add("@so_salesid", SqlDbType.VarChar).Value = cmb_user.SelectedValue.ToString();
                        com.Parameters.Add("@so_salesperson", SqlDbType.VarChar).Value = cmb_user.Text.ToString();
                        com.Parameters.Add("@so_company", SqlDbType.VarChar).Value = cmb_Branch.SelectedValue.ToString();
                        com.Parameters.Add("@so_created_by", SqlDbType.VarChar).Value = dbfunction.userid;
                        com.Parameters.Add("@so_created_date", SqlDbType.VarChar).Value = SQL_Data.getdate();
                        com.Parameters.Add("@so_status", SqlDbType.VarChar).Value = "A";

                        com.ExecuteNonQuery();
                        com.Connection.Close();

                        Dgv1.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(219, 247, 223);



                    }
                    catch (Exception ex)
                    {
                        flag = false;
                        Dgv1.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(247, 219, 221);
                        //MessageBox.Show(Ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return ex.Message;
                    }


                }
                return "True";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }

        }

        public void Clear()
        {

            inc_date.Text = System.DateTime.Now.ToString("dd-MMM-yyyy");
            txt_UniqNo.Text = get_Uniq_No(cmb_Branch.SelectedValue.ToString());
            get_Bill_No();
            cusid = 0;
            cus_contactno.Text = "";
            cus_name.Text = "";
            cus_addr.Text = "";
            Net_Amt.Text = "0.00";
            Dgv1.Rows.Clear();
            index_ = 0;
            Tot_Qty.Text = "";
            Sub_Total.Text = "";
            Disc_Amt.Text = "";
            EntryStatus = "NEW";
            cus_contactno.Focus();


        }


        private void button13_Click(object sender, EventArgs e)
        {
            Cancel();
        }

        public void Cancel()
        {
            string query = "update Purchase_Order set so_status='D' where Convert(varchar,so_date,112)='" + inc_date.Value.ToString("dd-MMM-yyyy") + "' and so_orderno='" + txt_InvoiceNo.Text.ToString() + "'";
            dbfunction.getTable(query);
            Clear();
            MessageBox.Show("Bill Cancelled Successfully ", "Sucess", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void cmb_user_SelectedIndexChanged(object sender, EventArgs e)
        {
            get_Bill_No();
        }


        public void get_Bill_Data()
            {
                string q = "select dbo.Date_(so_date) as so_date,convert(decimal(18,2),so_rate) as so_rate,* from Purchase_Order where so_orderno='" + txt_InvoiceNo.Text + "' and CONVERT(varchar,so_date,112)='" + inc_date.Value.ToString("yyyyMMdd") + "' and so_salesid='" + cmb_user.SelectedValue.ToString() + "'";
            DataTable dt2 = dbfunction.getTable(q);
            if (dt2.Rows.Count > 0)
            {
                int i = 0;
                txt_UniqNo.Text = dt2.Rows[i]["so_uniqno"].ToString();
                cusid = int.Parse(dt2.Rows[i]["so_cus_id"].ToString());
                cus_contactno.Text = dt2.Rows[i]["so_contact_no"].ToString();
                cus_name.Text = dt2.Rows[i]["so_cus_name"].ToString();
                cus_addr.Text = dt2.Rows[i]["so_cus_address1"].ToString();
                EntryStatus = "EDITED";
                get_details(dt2);
                DGV_Customer.Visible = false;
            }
        }



        public void get_details(DataTable dt3)
        {
            DataTable dt1 = dt3;

                Dgv1.Rows.Clear();
            for (int i = 0; i < dt1.Rows.Count; i++)
            {

                        Dgv1.Rows.Add();
                Dgv1.Rows[i].Cells["so_genid"].Value = (i + 1);
                Dgv1.Rows[i].Cells["so_prod_id"].Value = dt1.Rows[i]["so_prod_id"].ToString();
                Dgv1.Rows[i].Cells["so_prod_code"].Value = dt1.Rows[i]["so_prod_code"].ToString();
                Dgv1.Rows[i].Cells["so_prod_name"].Value = dt1.Rows[i]["so_prod_name"].ToString();
                Dgv1.Rows[i].Cells["so_pcs_qty"].Value = dt1.Rows[i]["so_pcs_qty"].ToString();
                Dgv1.Rows[i].Cells["so_qty"].Value = dt1.Rows[i]["so_qty"].ToString();
                Dgv1.Rows[i].Cells["so_uom"].Value = dt1.Rows[i]["so_uom"].ToString();
                Dgv1.Rows[i].Cells["so_rate"].Value = dt1.Rows[i]["so_rate"].ToString();
                Dgv1.Rows[i].Cells["so_hsn_code"].Value = dt1.Rows[i]["so_hsn_code"].ToString();
                Dgv1.Rows[i].Cells["so_gst_per"].Value = dt1.Rows[i]["so_gst_per"].ToString();
                Dgv1.Rows[i].Cells["so_mrp"].Value = dt1.Rows[i]["so_mrp"].ToString();
                Dgv1.Rows[i].Cells["so_bag_qty"].Value = dt1.Rows[i]["so_bag_qty"].ToString();
                Dgv1.Rows[i].Cells["so_free"].Value = dt1.Rows[i]["so_free"].ToString();
                Dgv1.Rows[i].Cells["so_disc_per"].Value = dt1.Rows[i]["so_disc_per"].ToString();
                Dgv1.Rows[i].Cells["so_discamt"].Value = dt1.Rows[i]["so_discamt"].ToString();
                Dgv1.Rows[i].Cells["so_disc"].Value = dt1.Rows[i]["so_disc"].ToString();
                Dgv1.Rows[i].Cells["so_sgst_per"].Value = dt1.Rows[i]["so_sgst_per"].ToString();
                Dgv1.Rows[i].Cells["so_cgst_per"].Value = dt1.Rows[i]["so_cgst_per"].ToString();
                Dgv1.Rows[i].Cells["so_igst_per"].Value = dt1.Rows[i]["so_igst_per"].ToString();           
                Dgv1.Rows[i].Cells["so_id"].Value = dt1.Rows[i]["so_id"].ToString();
                Dgv1.Rows[i].Cells["so_uniqno"].Value = dt1.Rows[i]["so_uniqno"].ToString();
                Dgv1.Rows[i].Cells["so_orderno"].Value = dt1.Rows[i]["so_orderno"].ToString();
                Dgv1.Rows[i].Cells["so_date"].Value = dt1.Rows[i]["so_date"].ToString();
                Dgv1.Rows[i].Cells["so_contact_no"].Value = dt1.Rows[i]["so_contact_no"].ToString();
                Dgv1.Rows[i].Cells["so_cus_id"].Value = dt1.Rows[i]["so_cus_id"].ToString();
                Dgv1.Rows[i].Cells["so_cus_name"].Value = dt1.Rows[i]["so_cus_name"].ToString();
                Dgv1.Rows[i].Cells["so_cus_address1"].Value = dt1.Rows[i]["so_cus_address1"].ToString();
                Dgv1.Rows[i].Cells["so_cus_address2"].Value = dt1.Rows[i]["so_cus_address2"].ToString();
                Dgv1.Rows[i].Cells["so_cus_city"].Value = dt1.Rows[i]["so_cus_city"].ToString();
                Dgv1.Rows[i].Cells["so_cus_scode"].Value = dt1.Rows[i]["so_cus_scode"].ToString();
                Dgv1.Rows[i].Cells["so_type"].Value = dt1.Rows[i]["so_type"].ToString();
                Dgv1.Rows[i].Cells["so_vstatus"].Value = dt1.Rows[i]["so_vstatus"].ToString();

                Clac(i);
                //calculate();
            }
        }

        private void txt_InvoiceNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                get_Bill_Data();
                Dgv1.Focus();
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            cmb_branch_rpt.Text = cmb_Branch.Text;
            fetch_report();
            tabControl1.SelectedIndex = 1;
        }

        Boolean isload_rpt = false;
        public void fetch_report()
        {
            try
            {
                try
                {
                    string condi = "";

                    if (!cmb_branch_rpt.Text.ToLower().Equals("all"))
                    {
                        condi += " and so_company='" + cmb_branch_rpt.SelectedValue.ToString() + "'";
                    }

                    if (!cmb_user_rpt.Text.ToLower().Equals("all"))
                    {
                        condi += " and so_salesid='" + cmb_user_rpt.SelectedValue.ToString() + "'";
                    }

                    condi += " group by so_salesperson,so_uniqno,so_orderno,dbo.Date_(so_date),so_cus_name,dbo.Date_(so_vdate),so_status ";
                    condi += " Order by so_uniqno asc ";
                    string Query = " select so_uniqno as UniqeNo,so_orderno as OrderNo,dbo.Date_(so_date) as [Date],so_cus_name as Customer,sum(so_qty) as Qty,isnull(sum(so_purqty),0) as [Pur.Qty],sum(so_net_amt) as NetAmt,so_salesperson as [User],Case when sum(so_qty)<=isnull(sum(so_purqty),0) then 'Moved' else 'Pending' end as Status,dbo.Date_(so_vdate) as SalesDate from Purchase_Order where convert(varchar(15),so_date,112)>= '" + Fromdate.Value.ToString("yyyyMMdd") + "' and convert(varchar(15),so_date,112)<='" + Todate.Value.ToString("yyyyMMdd") + "' and so_status!='D' " + condi;
                    DataTable dt = dbfunction.getTable(Query);
                    Reports1.Form_Name = this.Name;
                    Reports1.DataSource = dt;
                    Reports1._Zerovisible = true;
                    Reports1.RowHeadersVisible = false;
                    Reports1.Hide_Filter();
                    Reports1.ColumnHeadersDefaultCellStyle.ForeColor = Color.WhiteSmoke;//System.Drawing.SystemColors.GrayText;
                    Reports1.ColumnHeadersDefaultCellStyle.BackColor = Color.RoyalBlue;
                    Reports1.Columns["Customer"].Width = 300;
                    Reports1.Columns["User"].Width = 150;
                    Reports1.Columns[0].Width = 50;
                    Reports1.Columns[1].Width = 80;
                    Reports1.Columns[2].Width = 50;
                }
                catch { }
                calc_report();
            }
            catch { }
        }

        public void calc_report()
        {
            try
            {
                decimal tot = 0m;
                decimal tot_qty = 0m;

                for (int i = 0; i < Reports1.Rows.Count; i++)
                {
                    tot_qty += decimal.Parse(Reports1.Rows[i].Cells["Qty"].Value.ToString());
                    tot += decimal.Parse(Reports1.Rows[i].Cells["NetAmt"].Value.ToString());
                }
                tot_count.Text = Reports1.Rows.Count.ToString();
                tot_qty1.Text = tot_qty.ToString("0.00");
                txt_NetAmt.Text = tot.ToString("0.00");
            }
            catch { }
        }

        private void button19_Click(object sender, EventArgs e)
        {
            fetch_report();
        }

        private void button29_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }

        private void Reports1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                try {

                    txt_InvoiceNo.Text = Reports1.Rows[e.RowIndex].Cells["OrderNo"].Value.ToString();
                    inc_date.Value = DateTime.Parse(Reports1.Rows[e.RowIndex].Cells["Date"].Value.ToString());
                        get_Bill_Data();
                    tabControl1.SelectedIndex = 0;
                        Dgv1.Focus();       
                }
                catch { }
            }
            if (e.ColumnIndex == 1)
            {
                DialogResult result = MessageBox.Show("Do You Want to Delete Order bill Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (result == DialogResult.Yes)
                {
                    //dbfunction.getTable("pr_delete_sales_bill '" + dataGridView2.Rows[e.RowIndex].Cells["UniqID"].Value.ToString() + "','" + dbfunction.userid + "'");
                    //fetch_report();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int i = int.Parse(txt_InvoiceNo.Text.ToString());
            i = i - 1;
            if (i>0)
            {
                txt_InvoiceNo.Text = (i).ToString();
            }
            get_Bill_Data();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            int i = int.Parse(txt_InvoiceNo.Text.ToString());
            
                txt_InvoiceNo.Text = (i + 1).ToString();
            get_Bill_Data();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        Boolean isload_rpt2 = false;
        public void fetch_report2()
        {
            try
            {
                try
                {
                    string condi = "";

                    if (!cmb_branch_rpt1.Text.ToLower().Equals("all"))
                    {
                        condi += " and so_company='" + cmb_branch_rpt1.SelectedValue.ToString() + "'";
                    }

                    if (!cmb_user_rpt1.Text.ToLower().Equals("all"))
                    {
                        condi += " and so_salesid='" + cmb_user_rpt1.SelectedValue.ToString() + "'";
                    }

                    condi += " group by so_salesperson,so_uniqno,so_orderno,dbo.Date_(so_date),so_cus_name,so_status ";
                    condi += " Order by so_uniqno asc ";
                    string Query = " select so_uniqno as UniqeNo,so_orderno as OrderNo,dbo.Date_(so_date) as [Date],so_cus_name as Customer,sum(so_qty) as Qty,sum(so_net_amt) as NetAmt,so_salesperson as [User] from Purchase_Order where convert(varchar(15),so_date,112)>= '" + Fromdate1.Value.ToString("yyyyMMdd") + "' and convert(varchar(15),so_date,112)<='" + Todate1.Value.ToString("yyyyMMdd") + "' and so_status='A' " + condi;
                    DataTable dt = dbfunction.getTable(Query);
                    Reports2.Form_Name = this.Name;
                    Reports2.DataSource = dt;
                    Reports2._Zerovisible = true;
                    Reports2.RowHeadersVisible = false;
                    Reports2.Hide_Filter();
                    Reports2.ColumnHeadersDefaultCellStyle.ForeColor = Color.WhiteSmoke;//System.Drawing.SystemColors.GrayText;
                    Reports2.ColumnHeadersDefaultCellStyle.BackColor = Color.RoyalBlue;
                    Reports2.Columns[0].Width = 50;
                    Reports2.Columns[1].Width = 80;
                    Reports2.Columns["UniqeNo"].Visible = false;
                }
                catch { }
                calc_report2();
            }
            catch { }
        }

        public void calc_report2()
        {
            try
            {
                decimal tot = 0m;
                decimal tot_qty = 0m;

                for (int i = 0; i < Reports2.Rows.Count; i++)
                {
                    tot += decimal.Parse(Reports2.Rows[i].Cells["NetAmt"].Value.ToString());
                }
                txt_NetAmt2.Text = tot.ToString("0.00");
            }
            catch { }
        }

        private void button23_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }

        private void button16_Click(object sender, EventArgs e)
        {
            cmb_branch_rpt1.Text = cmb_Branch.Text;
            fetch_report2();
            tabControl1.SelectedIndex = 2;
        }

        private void button22_Click(object sender, EventArgs e)
        {
            fetch_report2();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < Reports2.Rows.Count; i++)
                {
                    if (checkBox2.Checked == true)
                    {
                        Reports2.Rows[i].Cells["Select1"].Value = 1;
                    }
                    else
                    {
                        Reports2.Rows[i].Cells["Select1"].Value = 0;
                    }
                }
            }
            catch { }
        }

        public string save_selection()
        {
            string data = "";
            try
            {
                data += "SELECT UniqeNo='0',odt='' ";
                for (int i = 0; i < Reports2.Rows.Count; i++)
                {
                    try
                    {
                        if (int.Parse(Reports2.Rows[i].Cells["Select1"].Value.ToString()) == 1)
                        {
                            string odt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.Parse(Reports2.Rows[i].Cells["Date"].Value.ToString()), TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString("yyyyMMdd");
                            data += "UNION ALL SELECT '" + Reports2.Rows[i].Cells["UniqeNo"].Value.ToString() + "','" + odt + "'";
                        }
                    }
                    catch { }
                }

            }
            catch { }
            return data;
        }

        void Print_Order_Reports(string status)
        {
            try
            {
                string query = "";
                string Name = "";
                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                if (status == "P")
                {
                    query = "select pm_name as Product,pm_uom as UOM,isnull(sum(So_Qty),0) as Qty," +
                        "isnull(sum(So_Qty),0)*pm_empcom as Weight,Branch_Filepath,'Delivery_Product' as Head " +
                        "from Purchase_Order left outer join product_master on pm_id=so_prod_id " +
                        "left outer join branch_master on branch_id=So_Company " +
                        "left outer join (" + save_selection() + ") as x on UniqeNo=so_uniqno and Convert(varchar,SO_Date,112)=odt " +
                        "where SO_Status='A' and UniqeNo!=''" +
                        "group by pm_GroupID,pm_name,pm_uom,pm_empcom,Branch_Filepath " +
                        "order by pm_GroupID asc ";
                    ReportData = dbfunction.getTable(query);
                    oRpt = new Genuine_WS.Sales.Delivery_Prodwise();
                    Name = "ProductWiseReports";
                }
                if (status == "C")
                {
                    query = " select So_Rate as Customer,pm_name as Product,so_cus_name as UOM,isnull(sum(So_Qty),0) as Qty, " +
                        " isnull(sum(So_Qty),0)*pm_empcom as Weight,Branch_Filepath,isnull(So_disc,0) as Head " +
                        " from Purchase_Order left outer join product_master on pm_id=so_prod_id " +
                        " left outer join branch_master on branch_id=So_Company " +
                        " left outer join customer_master on cus_id=so_cus_id " +
                        " left outer join (" + save_selection() + ") as x on UniqeNo=so_uniqno and Convert(varchar,SO_Date,112)=odt " +
                        " where SO_Status='A' and UniqeNo!=''" +
                        " group by cus_code,so_cus_name,pm_name,pm_uom,pm_empcom,Branch_Filepath,So_Rate,So_disc  " +
                        " order by convert(int,cus_code) asc  ";
                    ReportData = dbfunction.getTable(query);
                    oRpt = new Genuine_WS.Transaction.Cus_Delivery();
                    Name = "CustomerWiseReports";
                }
                try
                {
                    oRpt.DataDefinition.FormulaFields["Date"].Text = "'Period From " + Todate1.Value.ToString("dd/MM/yyyy") + " - " + Todate1.Value.ToString("dd/MM/yyyy") + "'";
                }
                catch { }

                try
                {
                    ExportOptions exportOpts = new ExportOptions();
                    DiskFileDestinationOptions diskOpts = new DiskFileDestinationOptions();

                    oRpt.Database.Tables[0].SetDataSource(ReportData);
                    ExportOptions CrExportOptions = default(ExportOptions);
                    DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
                    PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
                    CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(ReportData.Rows[0]["Branch_Filepath"].ToString(), Name + ".pdf");
                    CrExportOptions = oRpt.ExportOptions;
                    var _with1 = CrExportOptions;
                    _with1.ExportDestinationType = ExportDestinationType.DiskFile;
                    _with1.ExportFormatType = ExportFormatType.PortableDocFormat;
                    _with1.DestinationOptions = CrDiskFileDestinationOptions;
                    _with1.FormatOptions = CrFormatTypeOptions;
                    oRpt.Export();
                    {
                        System.Diagnostics.Process.Start(CrDiskFileDestinationOptions.DiskFileName);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error 1 : " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error 2 : " + ex.Message);
            }

        }
        public string get_uniqID()
        {
            string Data = "";
            try
            {
                string q = "pr_fetch_uniqueno 'S','" + SQL_Data.getodt() + "'";
                DataTable dt = dbfunction.getTable(q);
                Data = dt.Rows[0][0].ToString();
            }
            catch { }
            return Data;
        }

        public string get_billno()
        {
            string Data = "";
            try
            {
                string q = "pr_fetchbillno  '" + cmb_branch_rpt1.SelectedValue.ToString() + "','" + dbfunction.Acc_ID + "','" + SQL_Data.getodt() + "'";
                DataTable dt = dbfunction.getTable(q);
                Data = dt.Rows[0][0].ToString();
            }
            catch { }
            return Data;
        }

        private void button24_Click(object sender, EventArgs e)
        {
            try
            {
                Save();
                fetch_report2();
            }
            catch { }
        }

        public void Save()
        {
            string Selection = save_selection();
            string query = " select so_cus_id,so_prod_id ,sum(so_qty) as so_qty,so_rate ,so_gst_per ,sum(so_free) as so_free, " +
                               " sum(so_disc_per) as so_disc_per,sum(so_discamt) as so_discamt,sum(so_disc) as so_disc,sum(so_net_amt) as so_net_amt, " +
                               " RN=DENSE_RANK() OVER (ORDER BY so_cus_id DESC) from Purchase_Order " +
                               " left outer join (" + Selection + ") as x on UniqeNo=so_uniqno and Convert(varchar,SO_Date,112)=odt " +
                               " where SO_Status='A' and UniqeNo!='' " +
                               " group by so_cus_id ,so_prod_id,so_rate ,so_gst_per ";

            DataTable dt = dbfunction.getTable(query);

            string query1 = " select * from(select distinct so_cus_id,RN,Cus_Code from(select so_cus_id,cus_code,so_prod_id ,sum(so_qty) as so_qty,so_rate ,so_gst_per ,sum(so_free) as so_free, " +
                               " sum(so_disc_per) as so_disc_per,sum(so_discamt) as so_discamt,sum(so_disc) as so_disc,sum(so_net_amt) as so_net_amt, " +
                               " RN=DENSE_RANK() OVER (ORDER BY so_cus_id DESC) from Purchase_Order " +
                               " left outer join (" + Selection + ") as x on UniqeNo=so_uniqno and Convert(varchar,SO_Date,112)=odt " +
                                " left outer join customer_master on cus_id=so_cus_id " +
                               " where SO_Status='A' and UniqeNo!='' " +
                               " group by so_cus_id ,so_prod_id,so_rate ,so_gst_per,Cus_Code) as x )as x " +
                               " order by convert(int,cus_code) asc  ";

            DataTable dt1 = dbfunction.getTable(query1);

            for (int i = 0; i < dt1.Rows.Count; i++)
            {
                string Data = dt1.Rows[i]["RN"].ToString();
                DataTable items = dt.Select("RN='"+ Data.ToString() + "'").CopyToDataTable();
                insert(items, Data, Selection);
            }

            MessageBox.Show(" Details Saved Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void insert(DataTable dt,string RN, string Selection)
        {
            string BillNo = get_billno();
            string UniqeNo = get_uniqID();
            DataTable items = dt;
            Boolean isload = true;
            for (int i = 0; i < items.Rows.Count; i++)
            {

                SqlConnection con = new SqlConnection(dbfunction.connection);
                try
                {
                    con.Open();
                    SqlCommand com = new SqlCommand();
                    com.Connection = con;
                    com.CommandType = CommandType.StoredProcedure;
                    com.CommandText = "pr_insert_sales";
                    com.Parameters.Add("@Sal_Billno", SqlDbType.VarChar).Value = BillNo.ToString();
                    com.Parameters.Add("@Sal_date", SqlDbType.VarChar).Value = SQL_Data.getodt();
                    com.Parameters.Add("@Sal_prodid", SqlDbType.Int).Value = items.Rows[i]["so_prod_id"].ToString();
                    com.Parameters.Add("@Sal_cusid", SqlDbType.Int).Value = items.Rows[i]["so_cus_id"].ToString();
                    DataTable dt2 = dbfunction.getTable("select * from customer_master where cus_id='" + items.Rows[i]["so_cus_id"].ToString() + "'");
                    if (dt2.Rows.Count > 0)
                    {
                        com.Parameters.Add("@sal_gstin", SqlDbType.VarChar).Value = dt2.Rows[0]["Cus_GSTIN"].ToString();
                        com.Parameters.Add("@Sal_cusname", SqlDbType.VarChar).Value = dt2.Rows[0]["Cus_Name"].ToString();
                        com.Parameters.Add("@sal_Route", SqlDbType.VarChar).Value = dt2.Rows[0]["Cus_Route"].ToString();
                    }
                    else
                    {
                        com.Parameters.Add("@sal_gstin", SqlDbType.VarChar).Value = "";
                        com.Parameters.Add("@Sal_cusname", SqlDbType.VarChar).Value = "";
                        com.Parameters.Add("@sal_Route", SqlDbType.VarChar).Value = "";
                    }
                    com.Parameters.Add("@Sal_qty", SqlDbType.Decimal).Value = items.Rows[i]["so_qty"].ToString();
                    com.Parameters.Add("@Sal_rate", SqlDbType.Decimal).Value = items.Rows[i]["so_rate"].ToString();
                    com.Parameters.Add("@Sal_Dis", SqlDbType.Decimal).Value = items.Rows[i]["so_disc_per"].ToString();
                    com.Parameters.Add("@Sal_Branch", SqlDbType.Int).Value = cmb_branch_rpt1.SelectedValue.ToString();
                    com.Parameters.Add("@Sal_qlty", SqlDbType.VarChar).Value = "";
                    com.Parameters.Add("@Sal_size", SqlDbType.VarChar).Value = "";
                    com.Parameters.Add("@Sal_Recdt", SqlDbType.VarChar).Value = SQL_Data.getodt();
                    com.Parameters.Add("@Sal_acc", SqlDbType.Int).Value = dbfunction.Acc_ID;
                    com.Parameters.Add("@Sal_user", SqlDbType.Int).Value = dbfunction.userid;
                    dt2 = dbfunction.getTable("select * from product_master where pm_id='" + items.Rows[i]["so_prod_id"].ToString() + "'");
                    com.Parameters.Add("@Sal_AGCom", SqlDbType.Decimal).Value = dt2.Rows[0]["pm_AGCom"].ToString();
                    com.Parameters.Add("@sal_mrp", SqlDbType.Decimal).Value = dt2.Rows[0]["pm_MRPPrice"].ToString();
                    com.Parameters.Add("@sal_gst", SqlDbType.Decimal).Value = dt2.Rows[0]["pm_GST"].ToString();
                    com.Parameters.Add("@cess", SqlDbType.Decimal).Value = dt2.Rows[0]["pm_Cess"].ToString();
                    com.Parameters.Add("@sal_Godown", SqlDbType.Int).Value = 1;
                    com.Parameters.Add("@sal_pdiscper", SqlDbType.Decimal).Value = "0";
                    com.Parameters.Add("@sal_accid", SqlDbType.VarChar).Value = dbfunction.Acc_ID;
                    com.Parameters.Add("@sal_consignee", SqlDbType.VarChar).Value = items.Rows[i]["so_cus_id"].ToString();
                    //string taxval = "";
                    //taxval = "Incl.Tax";
                    //com.Parameters.Add("@sal_taxtype", SqlDbType.VarChar).Value = taxval.ToString();
                    //com.Parameters.Add("@rate", SqlDbType.VarChar).Value = "0";
                    //com.Parameters.Add("@srate", SqlDbType.VarChar).Value = "0";
                    //com.Parameters.Add("@sal_uniqID", SqlDbType.VarChar).Value = UniqeNo.ToString();
                    //com.Parameters.Add("@sal_weight", SqlDbType.VarChar).Value = "0";
                    com.ExecuteNonQuery();
                    com.Connection.Close();
                }
                catch (Exception ex)
                {
                    isload = false;
                        MessageBox.Show("Error : " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            if (isload)
            {
                SQL_Data.Post_balance(BillNo.ToString(), items.Rows[0]["so_cus_id"].ToString(), SQL_Data.getodt(),dbfunction.userid,"1");
                string query2 = " ;WITH CTE AS ( select so_cus_id,so_prod_id ,so_qty,so_rate ,so_gst_per ,so_free,so_Status, " +
                    " so_disc_per,so_discamt,so_disc,so_net_amt,RN=DENSE_RANK() OVER (ORDER BY so_cus_id DESC),so_vdate,so_vuser from Purchase_Order  " +
                               " left outer join (" + Selection + ") as x on UniqeNo=so_uniqno and Convert(varchar,SO_Date,112)=odt " +
                               " where UniqeNo!='' " +
                    " )Update CTE set so_Status='M',so_vdate='" + SQL_Data.getdate() + "',so_vuser='" + dbfunction.userid + "' where RN='" + RN.ToString() + "' ";
                dbfunction.getTable(query2);
            }

        }

        private void button25_Click(object sender, EventArgs e)
        {
            Print_Order_Reports("P");
        }

        private void button26_Click(object sender, EventArgs e)
        {

            Print_Order_Reports("C");
        }

        private void button27_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Do You Want to Delete Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (result == DialogResult.Yes)
                {
                    string condi = "";

                    if (!cmb_branch_rpt1.Text.ToLower().Equals("all"))
                    {
                        condi += " and so_company='" + cmb_branch_rpt1.SelectedValue.ToString() + "'";
                    }

                    if (!cmb_user_rpt1.Text.ToLower().Equals("all"))
                    {
                        condi += " and so_salesid='" + cmb_user_rpt1.SelectedValue.ToString() + "'";
                    }

                    string query = "update Purchase_Order set So_Status='D' "+condi;
                    dbfunction.getTable(query);
                    fetch_report2();
                }
            }
            catch { }
        }

        private void Order_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F6)
            {
                save();
            }

            if (e.Control && e.KeyCode == Keys.E)
            {
                Cancel();
            }
        }

        private void txt_Search_TextChanged(object sender, EventArgs e)
        {
            if (txt_Search.Text == "")
            {
                (Reports1.DataSource as DataTable).DefaultView.RowFilter = "";
            }
            else
            {
                (Reports1.DataSource as DataTable).DefaultView.RowFilter = "Customer Like '" + txt_Search.Text + "%' OR OrderNo  Like '" + txt_Search.Text + "%'";
            }
            calc_report();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                (Reports2.DataSource as DataTable).DefaultView.RowFilter = "";
            }
            else
            {
                (Reports2.DataSource as DataTable).DefaultView.RowFilter = "Customer Like '" + txt_Search.Text + "%' OR OrderNo  Like '" + txt_Search.Text + "%'";
            }
            calc_report2();
        }

        private void Reports2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                try
                {

                    txt_InvoiceNo.Text = Reports1.Rows[e.RowIndex].Cells["OrderNo"].Value.ToString();
                    inc_date.Value = DateTime.Parse(Reports1.Rows[e.RowIndex].Cells["Date"].Value.ToString());
                    get_Bill_Data();
                    tabControl1.SelectedIndex = 0;
                    Dgv1.Focus();
                }
                catch { }
            }
        }

        private void button21_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button20_Click(object sender, EventArgs e)
        {
            print_pdf();
        }
        public void print_pdf()
        {
            try
            {
                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                ReportData = dbfunction.getTable("pr_fetch_billprint_po '" + txt_UniqNo.Text + "'");
                oRpt = new Genuine_WS.Transaction.PO_Bill();
                try
                {
                    ExportOptions exportOpts = new ExportOptions();
                    DiskFileDestinationOptions diskOpts = new DiskFileDestinationOptions();
                    oRpt.Database.Tables[0].SetDataSource(ReportData);
                    ExportOptions CrExportOptions = default(ExportOptions);
                    DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
                    PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
                    CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(dbfunction.FilePath_Print, "'" + txt_UniqNo.Text + "'.pdf");
                    CrExportOptions = oRpt.ExportOptions;
                    var _with1 = CrExportOptions;
                    _with1.ExportDestinationType = ExportDestinationType.DiskFile;
                    _with1.ExportFormatType = ExportFormatType.PortableDocFormat;
                    _with1.DestinationOptions = CrDiskFileDestinationOptions;
                    _with1.FormatOptions = CrFormatTypeOptions;
                    oRpt.Export();
                    DialogResult result = MessageBox.Show("PDF Create and Save, If You Want Open Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(CrDiskFileDestinationOptions.DiskFileName);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error1 : " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error2 : " + ex.Message);
            }
        }


    }
}

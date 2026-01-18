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
using GITCONTROL;
using Genuine_WS.Properties;
using Shasun_Printing_Toll.Masters;
using System.Drawing.Printing;
using Newtonsoft.Json.Linq;
using System.Globalization;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace Genuine_WS.Purchase
{
    public partial class Purchase : Form
    {
        public Purchase()
        {
            InitializeComponent();
            tabControl1.Appearance = TabAppearance.FlatButtons;
            tabControl1.ItemSize = new Size(0, 1);
            tabControl1.SizeMode = TabSizeMode.Fixed;
            dbfunction.DGVStyle(dgvproducts, "2", "");
            dbfunction.DGVStyle(DGV_Customer, "2", "");
            dbfunction.DGVStyle_purgrid(Dgv1, "2", "");
            dbfunction.DGVStyle_purgrid(dataGridView2, "2", "");
            //    
        }

        public void get_Grid()
        {
            Dgv1.DgvSeleDisp = new DataGridView();


            {
                var withBlock = pur_del;
                withBlock.DataPropertyName = "pur_del";
                withBlock.Name = "pur_del";
                withBlock.HeaderText = "Del";
                withBlock.Width = 30;

                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            {
                var withBlock = SNo;
                withBlock.DataPropertyName = "SNo";
                withBlock.Name = "SNo";
                withBlock.HeaderText = "#";
                withBlock.Width = 30;
                withBlock.ReadOnly = false;

                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "#########";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = pur_id;
                withBlock.DataPropertyName = "pur_id";
                withBlock.Name = "pur_id";
                withBlock.HeaderText = "pur_id";
                withBlock.Width = 40;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "#########";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = pur_prodid;
                withBlock.DataPropertyName = "pur_prodid";
                withBlock.Name = "pur_prodid";
                withBlock.HeaderText = "pur_prodid";
                withBlock.Width = 40;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "#########";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = pur_product;
                withBlock.DataPropertyName = "pur_product";
                withBlock.Name = "pur_product";
                withBlock.HeaderText = "Product Name";
                withBlock.Width = 250;
                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            {
                var withBlock = pur_qty;
                withBlock.DataPropertyName = "pur_qty";
                withBlock.Name = "pur_qty";
                withBlock.HeaderText = "Qty";
                withBlock.Width = 100;
                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = pur_rate;
                withBlock.DataPropertyName = "pur_rate";
                withBlock.Name = "pur_rate";
                withBlock.HeaderText = "Rate";
                withBlock.Width = 100;
                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = pur_netrate;
                withBlock.DataPropertyName = "pur_netrate";
                withBlock.Name = "pur_netrate";
                withBlock.HeaderText = "NetRate";
                withBlock.Width = 100;
                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = pur_mrp;
                withBlock.DataPropertyName = "pur_mrp";
                withBlock.Name = "pur_mrp";
                withBlock.HeaderText = "MRP";
                withBlock.Width = 100;
                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = pur_size;
                withBlock.DataPropertyName = "pur_size";
                withBlock.Name = "pur_size";
                withBlock.HeaderText = "Size";
                withBlock.Width = 150;
                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            {
                var withBlock = pur_amount;
                withBlock.DataPropertyName = "pur_amount";
                withBlock.Name = "pur_amount";
                withBlock.HeaderText = "Amount";
                withBlock.Width = 100;
                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = pur_discper;
                withBlock.DataPropertyName = "pur_discper";
                withBlock.Name = "pur_discper";
                withBlock.HeaderText = "Disc%";
                withBlock.Width = 100;
                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = pur_discamt;
                withBlock.DataPropertyName = "pur_discamt";
                withBlock.Name = "pur_discamt";
                withBlock.HeaderText = "Disc(Rs)";
                withBlock.Width = 100;
                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = pur_disc;
                withBlock.DataPropertyName = "pur_disc";
                withBlock.Name = "pur_disc";
                withBlock.HeaderText = "Disc";
                withBlock.Width = 100;
                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = pur_taxable;
                withBlock.DataPropertyName = "pur_taxable";
                withBlock.Name = "pur_taxable";
                withBlock.HeaderText = "Taxable";
                withBlock.Width = 100;
                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = pur_gst;
                withBlock.DataPropertyName = "pur_gst";
                withBlock.Name = "pur_gst";
                withBlock.HeaderText = "GST%";
                withBlock.Width = 100;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = pur_gstrs;
                withBlock.DataPropertyName = "pur_gstrs";
                withBlock.Name = "pur_gstrs";
                withBlock.HeaderText = "GST";
                withBlock.Width = 100;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = pur_cess;
                withBlock.DataPropertyName = "pur_cess";
                withBlock.Name = "pur_cess";
                withBlock.HeaderText = "Cess%";
                withBlock.Width = 100;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = pur_cessrs;
                withBlock.DataPropertyName = "pur_cessrs";
                withBlock.Name = "pur_cessrs";
                withBlock.HeaderText = "Cess";
                withBlock.Width = 100;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = pur_total;
                withBlock.DataPropertyName = "pur_total";
                withBlock.Name = "pur_total";
                withBlock.HeaderText = "Total";
                withBlock.Width = 100;
                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = pur_srate;
                withBlock.DataPropertyName = "pur_srate";
                withBlock.Name = "pur_srate";
                withBlock.HeaderText = "S.Rate";
                withBlock.Width = 100;
                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = pur_serialno;
                withBlock.DataPropertyName = "pur_serialno";
                withBlock.Name = "pur_serialno";
                withBlock.HeaderText = "Serial No";
                withBlock.Width = 150;
                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            {
                var withBlock = pur_pcqty;
                withBlock.DataPropertyName = "pur_pcqty";
                withBlock.Name = "pur_pcqty";
                withBlock.HeaderText = "pur_pcqty";
                withBlock.Width = 100;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = pur_barcode;
                withBlock.DataPropertyName = "pur_barcode";
                withBlock.Name = "pur_barcode";
                withBlock.HeaderText = "Barcode";
                withBlock.Width = 150;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            {
                var withBlock = pur_code;
                withBlock.DataPropertyName = "pur_code";
                withBlock.Name = "pur_code";
                withBlock.HeaderText = "Code";
                withBlock.Width = 150;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            {
                var withBlock = pur_poid;
                withBlock.DataPropertyName = "pur_poid";
                withBlock.Name = "pur_poid";
                withBlock.HeaderText = "pur_poid";
                withBlock.Width = 150;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            {
                var withBlock = pur_pono;
                withBlock.DataPropertyName = "pur_pono";
                withBlock.Name = "pur_pono";
                withBlock.HeaderText = "pur_pono";
                withBlock.Width = 150;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            {
                var withBlock = pur_podate;
                withBlock.DataPropertyName = "pur_podate";
                withBlock.Name = "pur_podate";
                withBlock.HeaderText = "pur_podate";
                withBlock.Width = 150;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            {
                var withBlock = pur_godown;
                withBlock.DataPropertyName = "pur_godown";
                withBlock.Name = "pur_godown";
                withBlock.HeaderText = "pur_godown";
                withBlock.Width = 150;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            {
                var withBlock = pur_gdname;
                withBlock.DataPropertyName = "pur_gdname";
                withBlock.Name = "pur_gdname";
                withBlock.HeaderText = "GoDown";
                withBlock.Width = 150;
                withBlock.Visible = true;
                withBlock.ValueType = typeof(System.String);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            {
                var withBlock = sal_qty;
                withBlock.DataPropertyName = "sal_qty";
                withBlock.Name = "sal_qty";
                withBlock.HeaderText = "sal_qty";
                withBlock.Width = 150;
                withBlock.Visible = false;
                withBlock.ValueType = typeof(System.Double);
                withBlock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                withBlock.DefaultCellStyle.Format = "##,##,##,###";
                withBlock.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-IN");
            }

            {
                var withBlock = Dgv1;
                Dgv1.ColumnHeadersDefaultCellStyle.ForeColor = Color.WhiteSmoke;//System.Drawing.SystemColors.GrayText;
                Dgv1.ColumnHeadersDefaultCellStyle.BackColor = Color.RoyalBlue;
                withBlock.Rows.Clear();
                withBlock.Columns.Clear();
                withBlock.AutoGenerateColumns = false;
                withBlock.Columns.Add(pur_del);

                withBlock.Columns.Add(SNo); 
                withBlock.Columns.Add(pur_id);
                withBlock.Columns.Add(pur_prodid);
                withBlock.Columns.Add(pur_product);
                withBlock.Columns.Add(pur_qty);
                withBlock.Columns.Add(pur_rate);
                withBlock.Columns.Add(pur_netrate);
                withBlock.Columns.Add(pur_mrp);
                withBlock.Columns.Add(pur_size);
                withBlock.Columns.Add(pur_amount);
                withBlock.Columns.Add(pur_discper);
                withBlock.Columns.Add(pur_discamt);
                withBlock.Columns.Add(pur_disc);
                withBlock.Columns.Add(pur_taxable);
                withBlock.Columns.Add(pur_gst);
                withBlock.Columns.Add(pur_gstrs);
                withBlock.Columns.Add(pur_cess);
                withBlock.Columns.Add(pur_cessrs);
                withBlock.Columns.Add(pur_total);
                withBlock.Columns.Add(pur_srate);
                withBlock.Columns.Add(pur_serialno);
                withBlock.Columns.Add(pur_pcqty);
                withBlock.Columns.Add(pur_barcode);
                withBlock.Columns.Add(pur_code);
                withBlock.Columns.Add(pur_poid);
                withBlock.Columns.Add(pur_pono);
                withBlock.Columns.Add(pur_podate);
                withBlock.Columns.Add(pur_godown);
                withBlock.Columns.Add(pur_gdname);
                withBlock.Columns.Add(sal_qty);
           
            }
        }

        private DataGridViewNumericTextBoxColumn SNo = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn pur_id = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn pur_prodid = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn pur_qty = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn pur_rate = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn pur_netrate = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn pur_mrp = new DataGridViewNumericTextBoxColumn();
        private DataGridViewTextBoxColumn pur_size = new DataGridViewTextBoxColumn();
        private DataGridViewTextBoxColumn pur_product = new DataGridViewTextBoxColumn();
        private DataGridViewNumericTextBoxColumn pur_amount = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn pur_discper = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn pur_discamt = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn pur_disc = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn pur_taxable = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn pur_gst = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn pur_gstrs = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn pur_cess = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn pur_cessrs = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn pur_total = new DataGridViewNumericTextBoxColumn();
        private DataGridViewNumericTextBoxColumn pur_srate = new DataGridViewNumericTextBoxColumn();
        private DataGridViewTextBoxColumn pur_serialno = new DataGridViewTextBoxColumn();
        private DataGridViewNumericTextBoxColumn pur_pcqty = new DataGridViewNumericTextBoxColumn();
        private DataGridViewTextBoxColumn pur_barcode = new DataGridViewTextBoxColumn();
        private DataGridViewTextBoxColumn pur_code = new DataGridViewTextBoxColumn();
        private DataGridViewTextBoxColumn pur_poid = new DataGridViewTextBoxColumn();
        private DataGridViewTextBoxColumn pur_pono = new DataGridViewTextBoxColumn();
        private DataGridViewTextBoxColumn pur_podate = new DataGridViewTextBoxColumn();
        private DataGridViewTextBoxColumn pur_godown = new DataGridViewTextBoxColumn();
        private DataGridViewTextBoxColumn pur_gdname = new DataGridViewTextBoxColumn();
        private DataGridViewTextBoxColumn sal_qty = new DataGridViewTextBoxColumn();
        private DataGridViewButtonColumn pur_del = new DataGridViewButtonColumn();
    
        int id = 0;
        int accid = 1;
        public static String connectionstring = "";
        private System.Resources.ResourceManager RMS = new System.Resources.ResourceManager("Genuine_WS.Properties.Resources", typeof(Resources).Assembly);
        private void button1_Click(object sender, EventArgs e)
        {
            insert(txt_Qty.Text,"Qty");
        }

        //public void fetch_uniqno()
        //{
        //    try
        //    {
        //        DataTable dt = dbfunction.getTable("select 'P'+convert(varchar,'" + cmb_Branch.SelectedValue.ToString() + "')+convert(varchar,'" + accid.ToString()
        //            + "')+convert(varchar,getdate(),112)+convert(varchar,isnull(max(convert(int,substring(Pur_UniqueNo,12,100))),0)+1) from Purchase where pur_branch='" +
        //            cmb_Branch.SelectedValue.ToString() + "' and pur_acc='" + accid.ToString() + "'");
        //        txt_UniqNo.Text = dt.Rows[0][0].ToString();
        //    }
        //    catch { }
        //}

        public void calc_tot()
        {
            try
            {
                if (Dgv1.Rows.Count > 0)
                {
                    cmb_Branch.Enabled = false;
                    txt_InvoiceNo.Enabled = false;
                    inc_date.Enabled = false;
                    dateTimePicker1.Enabled = false;
                    cmb_pono.Enabled = false;
                    cmb_name.Enabled = false;
                }
                else
                {
                    cmb_Branch.Enabled = true;
                    txt_InvoiceNo.Enabled = true;
                    inc_date.Enabled = true;
                    dateTimePicker1.Enabled = true;
                    cmb_pono.Enabled = true;
                    cmb_name.Enabled = true;
                }
                decimal commission = 0m;
                try
                {
                    commission = decimal.Parse(pur_commission.Text);
                }
                catch { }
                decimal tcsper = 0m;
                try
                {
                    tcsper = decimal.Parse(pur_tcsper.Text);
                }
                catch { }
                decimal tcsrs = 0m;
                try
                {
                    tcsrs = decimal.Parse(pur_tcsrs.Text);
                }
                catch { }
                decimal ins1 = 0m;
                try
                {
                    ins1 = decimal.Parse(pur_binsurance.Text);
                }
                catch { }
                decimal ins2 = 0m;
                try
                {
                    ins2 = decimal.Parse(pur_ainsurance.Text);
                }
                catch { }
                decimal sdisc = 0m;
                try
                {
                    sdisc = decimal.Parse(pur_disrs.Text);
                }
                catch { }
                decimal sdiscper = 0m;
                try
                {
                    sdiscper = decimal.Parse(pur_disper.Text);
                }
                catch { }
                decimal st_disc = 0m;
                try
                {
                    st_disc = decimal.Parse(pur_afreight.Text);
                }
                catch { }
                decimal sfreight = 0m;
                try
                {
                    sfreight = decimal.Parse(pur_bfreight.Text);
                }
                catch { }
                decimal s_btransport = 0m;
                try
                {
                    s_btransport = decimal.Parse(pur_btransport.Text);
                }
                catch { }
                decimal s_atransport = 0m;
                try
                {
                    s_atransport = decimal.Parse(pur_atransport.Text);
                }
                catch { }
                decimal tot = 0m;
                decimal tot_qty = 0m;
                decimal tot_amt = 0m;
                decimal tot_disc = 0m;
                decimal tot_taxable = 0m;
                decimal tot_gst = 0m;
                decimal tot_cess = 0m;
                int sno_count = 0;
                int mrp_count = 0;
                int srate_count = 0;
                int discper_count = 0;
                int discrd_count = 0;
                int GST_count = 0;
                int CESS_count = 0;
                int taxable_count = 0;
                decimal camt = 0m;
                decimal cdisc = 0m;
                decimal ctaxable = 0m;
                decimal ctax = 0m;
                Dgv1.ReadOnly = false;
                for (int i = 0; i < Dgv1.Rows.Count; i++)
                {
                    camt = decimal.Parse(Dgv1.Rows[i].Cells["pur_amount"].Value.ToString());
                    cdisc = decimal.Parse(Dgv1.Rows[i].Cells["pur_disc"].Value.ToString());
                    ctaxable = decimal.Parse(Dgv1.Rows[i].Cells["pur_disc"].Value.ToString());

                    tot_amt += decimal.Parse(Dgv1.Rows[i].Cells["pur_amount"].Value.ToString());
                    tot_disc += decimal.Parse(Dgv1.Rows[i].Cells["pur_disc"].Value.ToString());
                    tot_qty += decimal.Parse(Dgv1.Rows[i].Cells["pur_qty"].Value.ToString());
                    ctaxable = (camt - cdisc - ((camt * sdiscper) / 100) - ((sdisc - sfreight - ins1 - s_btransport) / (Dgv1.Rows.Count)));

                    ctax = ((ctaxable * (decimal.Parse(Dgv1.Rows[i].Cells["pur_gst"].Value.ToString()) + decimal.Parse(Dgv1.Rows[i].Cells["pur_cess"].Value.ToString()))) / 100);
                    tot_gst += ((ctaxable * decimal.Parse(Dgv1.Rows[i].Cells["pur_gst"].Value.ToString())) / 100);
                    tot_cess += ((ctaxable * decimal.Parse(Dgv1.Rows[i].Cells["pur_cess"].Value.ToString())) / 100);
                    tot_taxable += ctaxable;
                    Dgv1.Rows[i].Cells["pur_total"].Value = (ctaxable + ctax + ((st_disc + ins2 + s_atransport + tcsrs - commission) / (Dgv1.Rows.Count))).ToString("0.00");
                    if (Dgv1.Rows[i].Cells["pur_serialno"].Value.ToString() != "")
                    {
                        sno_count = 1;
                    }
                    if (decimal.Parse(Dgv1.Rows[i].Cells["pur_mrp"].Value.ToString()) > 0)
                    {
                        mrp_count = 1;
                    }
                    if (decimal.Parse(Dgv1.Rows[i].Cells["pur_srate"].Value.ToString()) > 0)
                    {
                        srate_count = 1;
                    }
                    if (decimal.Parse(Dgv1.Rows[i].Cells["pur_discper"].Value.ToString()) > 0)
                    {
                        discper_count = 1;
                    }
                    if (decimal.Parse(Dgv1.Rows[i].Cells["pur_discamt"].Value.ToString()) > 0)
                    {
                        discrd_count = 1;
                    }
                    Dgv1.Rows[i].Cells[0].ReadOnly = true;
                    Dgv1.Rows[i].Cells[1].ReadOnly = true;
                    Dgv1.Rows[i].Cells[2].ReadOnly = true;
                    Dgv1.Rows[i].Cells[3].ReadOnly = true;
                    //Dgv1.Rows[i].Cells[6].ReadOnly = true;
                    Dgv1.Rows[i].Cells[7].ReadOnly = true;
                    Dgv1.Rows[i].Cells[8].ReadOnly = true;
                    Dgv1.Rows[i].Cells[11].ReadOnly = true;
                    Dgv1.Rows[i].Cells[12].ReadOnly = true;
                    Dgv1.Rows[i].Cells[13].ReadOnly = true;
                    Dgv1.Rows[i].Cells[14].ReadOnly = true;
                    Dgv1.Rows[i].Cells[15].ReadOnly = true;
                    Dgv1.Rows[i].Cells[16].ReadOnly = true;
                    Dgv1.Rows[i].Cells[17].ReadOnly = true;
                    Dgv1.Rows[i].Cells[20].ReadOnly = true;
                    Dgv1.Rows[i].Cells[21].ReadOnly = true;
                    camt = 0;
                    cdisc = 0;
                }
                if (Pur_BCode == Pur_SCode)
                {
                    GSTAmt.Text = (tot_gst / 2).ToString("0.00") + " + " + (tot_gst / 2).ToString("0.00") +" 0.00";
                    lbl_IGST.Text = "0.00";
                }
                else
                {
                    GSTAmt.Text = "0.00 + 0.00 + " + tot_gst.ToString("0.00");
                    lbl_IGST.Text = tot_gst.ToString("0.00");
                }
                tot = (tot_taxable + tot_gst + tot_cess + st_disc + ins2 + tcsrs + s_atransport - commission);

                //tot_gst=()
                lbl_Qty.Text = tot_qty.ToString("0.00");
                lbl_SubTot.Text = tot_amt.ToString("0.00") + "-" + tot_disc.ToString("0.00");
                lbl_TaxVal.Text = tot_taxable.ToString("0.00");
                CessAmt.Text = tot_cess.ToString("0.00");

                DataTable dround = dbfunction.getTable("select round('" + tot + "',0) as nettot,round('" + tot + "',0)-'" + tot + "' as roundoff");
                lbl_Roundoff.Text = decimal.Parse(dround.Rows[0][1].ToString()).ToString("0.00");//(decimal.Parse(Math.Round(tot).ToString("0")) - tot).ToString("0.00");
                txt_NetAmt.Text = decimal.Parse(dround.Rows[0][0].ToString()).ToString("0.00");//decimal.Parse(Math.Round(tot).ToString("0")).ToString("0.00");
                gitLabel31.Text = "Bill Value : " + txt_NetAmt.Text;
                Dgv1.Columns["pur_serialno"].Visible = false;
                Dgv1.Columns["pur_mrp"].Visible = false;
                Dgv1.Columns["pur_srate"].Visible = false;
                Dgv1.Columns["pur_discper"].Visible = false;
                Dgv1.Columns["Pur_disc"].Visible = false;
                Dgv1.Columns["Pur_discamt"].Visible = false;
                Dgv1.Columns["pur_cessrs"].Visible = false;
                Dgv1.Columns["pur_taxable"].Visible = false;
                Dgv1.Columns["pur_amount"].Visible = true;
                if (sno_count == 1)
                {
                    Dgv1.Columns["pur_serialno"].Visible = true;
                }
                if (mrp_count == 1)
                {
                    Dgv1.Columns["pur_mrp"].Visible = true;
                }
                if (srate_count == 1)
                {
                    Dgv1.Columns["pur_srate"].Visible = true;
                }
                if (discper_count == 1)
                {
                    Dgv1.Columns["pur_discper"].Visible = true;
                    taxable_count = 1;
                }
                if (discrd_count == 1)
                {
                    Dgv1.Columns["Pur_discamt"].Visible = true;
                    taxable_count = 1;
                }
                //if (taxable_count == 1)
                //{
                //    Dgv1.Columns["pur_taxable"].Visible = true;
                //    Dgv1.Columns["pur_amount"].Visible = true;
                //}
                //else
                //{
                //    Dgv1.Columns["pur_taxable"].Visible = false;
                //}
                Dgv1.Columns["pur_product"].Width = 250;
                Dgv1.Columns["SNo"].Width = 20;
                calc_bal();
                //if (GST_count == 1)
                //{
                //    Dgv1.Columns["pur_gstrs"].Visible = true;
                //}
                //if (CESS_count == 1)
                //{
                //    Dgv1.Columns["pur_cessrs"].Visible = true;
                //    if (GST_count == 1)
                //    {
                //        Dgv1.Columns["pur_taxable"].Visible = true;
                //    }
                //}

                //if(dbfunction.dt_subbranch.)
            }
            catch { }
        }


        int str = 0;
        public void insert(string saveqty,string savetype)
        {
            try
            {
                try
                {
                    if (cmb_name.Text == "")
                    {
                        cmb_name.Text = "Cash";
                        supid = 0;
                        //MessageBox.Show("Please Enter Valid Supplier Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        //cmb_name.Focus();
                        //return;
                    }
                    if (txt_InvoiceNo.Text == "")
                    {
                        if (supid == 0)
                        {
                            txt_InvoiceNo.Text = txt_UniqNo.Text;
                        }
                        else
                        {
                            MessageBox.Show("Please Enter Valid InvoiceNo", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            txt_InvoiceNo.Focus();
                            return;
                        }
                    }
                    if (prod_id == 0)
                    {
                        MessageBox.Show("Please Enter Valid Product Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txt_Product.Focus();
                        return;
                    }
                    {
                        if (txt_SRate.Text == "")
                        {
                            txt_SRate.Text = "0";
                        }
                        if (txt_MRP.Text == "")
                        {
                            txt_MRP.Text = "0";
                        }
                        if (txt_Discper2.Text == "")
                        {
                            txt_Discper2.Text = "0";
                        }
                        if (txt_Discper1.Text == "")
                        {
                            txt_Discper1.Text = "0";
                        }
                        if (txt_DisRs.Text == "")
                        {
                            txt_DisRs.Text = "0";
                        }
                        decimal qty = 0m;
                        decimal rate = 0m;
                        decimal disper = 0m;
                        decimal discrs = 0m;
                        decimal taxable = 0m;
                        decimal total = 0m;
                        decimal tot_amount = 0m;
                        decimal tot_disc = 0m;
                        decimal tot_gst = 0m;
                        decimal tot_cess = 0m;
                        try
                        {
                            qty = decimal.Parse(txt_Qty.Text);
                        }
                        catch 
                        {
                            MessageBox.Show("Please Enter Valid Qty", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            txt_Qty.Focus();
                            return;
                        }
                        try
                        {
                            rate = decimal.Parse(txt_Rate.Text);
                            if (cmb_taxtype.Text == "Inclusive")
                            {
                                rate = (rate * ((100) / (100 + gstper + cessper)));
                            }
                        }
                        catch 
                        {
                            MessageBox.Show("Please Enter Valid Rate Value", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            txt_Rate.Focus();
                            return;
                        }
                        try
                        {
                            tot_amount = (qty * rate);
                        }
                        catch { }
                        try
                        {
                            disper = decimal.Parse(txt_Discper1.Text);
                        }
                        catch { }
                        try
                        {
                            discrs = decimal.Parse(txt_DisRs.Text);
                        }
                        catch { }
                        try
                        {
                            tot_disc = ((tot_amount * ((disper) / 100)) + discrs);
                        }
                        catch { }
                        taxable = (tot_amount - tot_disc);//(((qty * rate) * ((100 - disper) / 100)) - discrs);
                        tot_gst = ((taxable * gstper) / 100);
                        tot_cess = ((taxable * cessper) / 100);
                        total = (taxable+tot_gst+tot_cess);
                        Dgv1.Rows.Add();
                        Dgv1["pur_del", str].Value = "Del";
                        Dgv1["SNo", str].Value = str + 1;
                        Dgv1["pur_prodid", str].Value = prod_id;
                        Dgv1["pur_id", str].Value = 0;
                        Dgv1["pur_product", str].Value = txt_Product.Text;
                        Dgv1["pur_size", str].Value = cmb_size.Text;
                        Dgv1["pur_qty", str].Value = decimal.Parse(saveqty).ToString("0.00");
                        Dgv1["pur_rate", str].Value = rate.ToString();
                        Dgv1["pur_mrp", str].Value = decimal.Parse(txt_MRP.Text).ToString("0.00");
                        Dgv1["pur_discper", str].Value = decimal.Parse(txt_Discper1.Text).ToString("0.00");
                        Dgv1["pur_discamt", str].Value = decimal.Parse(txt_DisRs.Text).ToString("0.00");
                        Dgv1["Pur_taxable", str].Value = taxable.ToString("0.00");
                        Dgv1["pur_gst", str].Value = gstper.ToString();
                        Dgv1["pur_cess", str].Value = cessper.ToString();
                        Dgv1["pur_srate", str].Value = decimal.Parse(txt_SRate.Text).ToString("0.00");
                        Dgv1["pur_serialno", str].Value = txt_SNo.Text;
                        Dgv1["pur_total", str].Value = total.ToString("0.00");
                        if (decimal.Parse(saveqty) != 0)
                        {
                            Dgv1["pur_netrate", str].Value = (total / decimal.Parse(saveqty)).ToString("0.00");
                        }
                        else
                        {
                            Dgv1["pur_netrate", str].Value = "0.00";
                        }
                        Dgv1["pur_barcode", str].Value = "";
                        Dgv1["pur_code", str].Value = txt_Code.Text;
                        Dgv1["pur_pcqty", str].Value = pcqty.ToString("0");
                        Dgv1["pur_amount", str].Value = tot_amount.ToString("0.00");
                        Dgv1["pur_disc", str].Value = tot_disc.ToString();
                        Dgv1["pur_gstrs", str].Value = tot_gst.ToString("0.00");
                        Dgv1["pur_cessrs", str].Value = tot_cess.ToString("0.00");
                        Dgv1["pur_poid", str].Value = so_iid.ToString("0");
                        Dgv1["pur_pono", str].Value = cmb_pono.Text;
                        string po_date = "";
                        try
                        {
                            po_date = cmb_pono.SelectedValue.ToString();
                        }
                        catch { }
                        Dgv1["pur_podate", str].Value = po_date.ToString();
                        Dgv1["pur_podate", str].Value = po_date.ToString();
                        Dgv1["pur_godown", str].Value = cmb_GoDown.SelectedValue.ToString();
                        Dgv1["pur_gdname", str].Value = cmb_GoDown.Text;
                        Dgv1["sal_qty", str].Value = "0";
                        str = str + 1;
                        calc_tot();
                        if (savetype == "Qty")
                        {
                            clear();
                        }
                            //if (accid.ToString() == "1")
                        //{
                        //    connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
                        //}
                        //if (accid.ToString() == "2")
                        //{
                        //    connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr1"];
                        //}
                        //SqlConnection con = new SqlConnection(connectionstring);
                        //if (txt_UniqNo.Text == "")
                        //{
                        //    fetch_uniqno();
                        //}
                        //try
                        //{
                        //    //con.Open();
                        //    SqlCommand cmd = new SqlCommand();
                        //    cmd.Connection = dbfunction.db_con;// con;
                        //    cmd.CommandType = CommandType.StoredProcedure;
                        //    dbfunction.Query_Label = "pr_insert_purchase";
                        //    cmd.CommandText = "pr_insert_purchase";
                        //    cmd.Parameters.Add("@pur_Billno", SqlDbType.VarChar).Value = txt_InvoiceNo.Text;
                        //    cmd.Parameters.Add("@pur_date", SqlDbType.VarChar).Value = inc_date.Value.ToString("yyyyMMdd");
                        //    cmd.Parameters.Add("@pur_prodid", SqlDbType.Int).Value = prod_id.ToString();
                        //    cmd.Parameters.Add("@pur_suppid", SqlDbType.Int).Value = supid.ToString();
                        //    cmd.Parameters.Add("@pur_qty", SqlDbType.Decimal).Value = txt_Qty.Text;
                        //    cmd.Parameters.Add("@pur_rate", SqlDbType.Decimal).Value = txt_Rate.Text;
                        //    cmd.Parameters.Add("@Pur_Dis", SqlDbType.Decimal).Value = txt_Discper1.Text;
                        //    cmd.Parameters.Add("@pur_Branch", SqlDbType.Int).Value = cmb_Branch.SelectedValue.ToString();
                        //    cmd.Parameters.Add("@Pur_qlty", SqlDbType.VarChar).Value = dateTimePicker2.Value.ToString("MM/yy");//cmb_qlty.Text;
                        //    cmd.Parameters.Add("@Pur_size", SqlDbType.VarChar).Value = cmb_size.Text;
                        //    cmd.Parameters.Add("@Pur_mrp", SqlDbType.Decimal).Value = txt_MRP.Text;
                        //    cmd.Parameters.Add("@pur_Recdt", SqlDbType.VarChar).Value = dateTimePicker1.Value.ToString("yyyyMMdd");
                        //    cmd.Parameters.Add("@pur_acc", SqlDbType.Int).Value = accid.ToString();
                        //    cmd.Parameters.Add("@pur_user", SqlDbType.Int).Value = dbfunction.userid;
                        //    cmd.Parameters.Add("@pur_GoDown", SqlDbType.Int).Value = cmb_GoDown.SelectedValue.ToString();
                        //    cmd.Parameters.Add("@pur_Pdiscper", SqlDbType.Decimal).Value = txt_Discper2.Text;
                        //    //cmd.Parameters.Add("@Pur_gst", SqlDbType.Decimal).Value = "0";// dt.Rows[0]["pm_GST"].ToString();
                        //    //cmd.Parameters.Add("@cess", SqlDbType.Decimal).Value = "0";// dt.Rows[0]["pm_Cess"].ToString();
                        //    ////dt = dbfunction.getTable("select * from supplier_master where sup_id='" + cmb_name.SelectedValue.ToString() + "'");
                        //    //cmd.Parameters.Add("@pur_gstin", SqlDbType.VarChar).Value = "";// dt.Rows[0]["Sup_GSTIN"].ToString();
                        //    cmd.Parameters.Add("@pur_code", SqlDbType.VarChar).Value = txt_Code.Text;//dateTimePicker1.Value.ToString("yyyyMMdd");
                        //    string taxval = "";
                        //    //if (radio_Incl.Checked == true)
                        //    //{
                        //    //    taxval = "Incl.Tax";
                        //    //}
                        //    //if (radio_Excl.Checked == true)
                        //    //{
                        //    //    taxval = "Excl.Tax";
                        //    //}
                        //    cmd.Parameters.Add("@taxval", SqlDbType.VarChar).Value = taxval.ToString();
                        //    cmd.Parameters.Add("@Pur_SRate", SqlDbType.Decimal).Value = txt_SRate.Text;//txt_MRP.Text;
                        //    cmd.Parameters.Add("@Pur_UniqueNo", SqlDbType.VarChar).Value = txt_UniqNo.Text;
                        //    cmd.Parameters.Add("@Pur_DiscAmt", SqlDbType.VarChar).Value = txt_DisRs.Text;
                        //    cmd.Parameters.Add("@Pur_SerialNo", SqlDbType.VarChar).Value = txt_SNo.Text;
                        //    cmd.Parameters.Add("@pur_pcqty", SqlDbType.VarChar).Value = pcqty.ToString();
                          
                        //    cmd.ExecuteNonQuery();
                        //    //cmd.Connection.Close();
                        //    //MessageBox.Show(txt_Product.Text + " Details Saved Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //    update_Freight_Disc();

                        //    //fetch_record();
                        //    clear();
                        //    dataGridView1.FirstDisplayedScrollingRowIndex = dataGridView1.Rows.Count - 1;
                        //}
                        //catch (Exception ex)
                        //{
                        //    //MessageBox.Show("Error : " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        //}
                    }
                }
                catch { }
            }
            catch { }
        }

        public void fetch_record()
        {
            try
            {
                tot = 0m;
                //DataTable dt = new DataTable();
                try
                {
                    //DataTable dt = dbfunction.getTable("Pr_fetch_Purchase_details  '" + supid.ToString() + "','" + txt_InvoiceNo.Text + "','" + cmb_Branch.SelectedValue.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + accid.ToString() + "'");
                    //DataTable dt = dbfunction.getTable("Pr_fetch_Purchase_details  '" + txt_UniqNo.Text + "'");
                    //dbfunction.Query_Label = "Pr_fetch_Purchase_details";
                    //dataGridView1.DataSource = dt;
                    //dataGridView1.Columns[0].Width = 50;
                    //dataGridView1.Columns["Product Name"].Width = 350;
                    //dataGridView1.Columns["Code"].Width = 100;
                    //dataGridView1.Columns["ID"].Visible = false;
                    //dataGridView1.Columns["Cess"].Visible = false;
                    //dataGridView1.Columns["Pro.Disc%"].Visible = false;
                    //dataGridView1.Columns["Batch"].Visible = false;
                    //dataGridView1.Columns["MF.Date"].Visible = false;
                    ////dataGridView1.Columns["Exp.Date"].Visible = false;
                    //dataGridView1.Columns["Disc"].Visible = false;
                    //dataGridView1.Columns["GNo"].Visible = false;
                    //dataGridView1.Columns["SalesRate"].Visible = false;
                    //try
                    //{
                    //    GenNo = dataGridView1.Rows[0].Cells["GNo"].Value.ToString();
                    //}
                    //catch { }//dataGridView1.Columns["Total"].Visible = false;
                    //dataGridView1.Columns["Disc%"].Visible = false;
                    //dataGridView1.Columns["Taxable"].Visible = false;
                    //dataGridView1.Columns["GST"].Visible = false;
                    //dataGridView1.Columns["Net"].Visible = false;
                    //dataGridView1.Columns["GSTQuote"].Visible = false;
                    //dataGridView1.Columns["MRP"].Visible = false;
                    //dataGridView1.Columns["Code"].Visible = false;
                    //dataGridView1.Columns["SerialNo"].Visible = false;
                    //dataGridView1.Columns["MRP"].Visible = false;
                    //if (dt.Rows.Count > 0)
                    //{
                    //    cmb_GoDown.Enabled = false;
                    //    cmb_Branch.Enabled = false;
                    //    //txt_InvoiceNo.ReadOnly = true;
                    //    inc_date.Enabled = false;
                    //    cmb_name.Enabled = false;
                    //    dateTimePicker1.Enabled = false;
                    //    txt_InvoiceNo.Enabled = false;
                    //    cmb_BillType.Enabled = false;
                    //}
                    //else
                    //{
                    //    cmb_GoDown.Enabled = true;
                    //    cmb_Branch.Enabled = true;
                    //    //txt_InvoiceNo.ReadOnly = false;
                    //    inc_date.Enabled = true;
                    //    cmb_name.Enabled = true;
                    //    dateTimePicker1.Enabled = true;
                    //    txt_InvoiceNo.Enabled = true;
                    //    cmb_BillType.Enabled = true;
                    //}

                    //decimal tot_qty = 0m;
                    //decimal tot_GST = 0m;
                    //decimal tot_taxable = 0m;
                    //decimal tot_disc = 0m;
                    //decimal tot_cess = 0m;
                    //decimal tot_amt = 0m;
                    //int srate = 0;
                    //int smrp = 0;
                    //string taxtype = "33";
                    //try
                    //{
                    //    for (int i = 0; i < dt.Rows.Count; i++)
                    //    {

                    //        tot += decimal.Parse(dt.Rows[i]["Net"].ToString());
                    //        tot_qty += decimal.Parse(dt.Rows[i]["Qty"].ToString());
                    //        tot_amt += decimal.Parse(dt.Rows[i]["Total"].ToString());
                    //        tot_GST += decimal.Parse(dt.Rows[i]["GST"].ToString());
                    //        tot_taxable += decimal.Parse(dt.Rows[i]["Taxable"].ToString());
                    //        tot_disc += decimal.Parse(dt.Rows[i]["Disc"].ToString());
                    //        tot_cess += decimal.Parse(dt.Rows[i]["Cess"].ToString());
                    //        if ((dt.Rows[i]["Code"].ToString()) != "" & dataGridView1.Columns["Code"].Visible == false)
                    //        {
                    //            dataGridView1.Columns["Code"].Visible = true;
                    //            dataGridView1.Columns["Code"].Width = 100;
                    //        }
                    //        if ((dt.Rows[i]["SerialNo"].ToString()) != "" & dataGridView1.Columns["SerialNo"].Visible == false)
                    //        {
                    //            dataGridView1.Columns["SerialNo"].Visible = true;
                    //            dataGridView1.Columns["SerialNo"].Width = 100;
                    //        }
                    //        if (decimal.Parse(dt.Rows[i]["SalesRate"].ToString()) > 0 & dataGridView1.Columns["SalesRate"].Visible == false)
                    //        {
                    //            dataGridView1.Columns["SalesRate"].Visible = true;
                    //            dataGridView1.Columns["SalesRate"].Width = 100;
                    //        }
                    //        if (decimal.Parse(dt.Rows[i]["MRP"].ToString()) > 0 & dataGridView1.Columns["MRP"].Visible == false)
                    //        {
                    //            dataGridView1.Columns["MRP"].Visible = true;
                    //            dataGridView1.Columns["MRP"].Width = 100;
                    //        }

                    //    }
                    //    taxtype = dt.Rows[0]["GSTQuote"].ToString();
                    //}
                    //catch { }
                    
                    //if (taxtype == "33")
                    //{
                    //    GSTAmt.Text = "(" + (tot_GST / 2).ToString("0.00") + "+" + (tot_GST / 2).ToString("0.00") + ")";
                    //    lbl_SGST.Text = (tot_GST / 2).ToString("0.00");
                    //    lbl_IGST.Text = "0.00";
                    //}
                    //else
                    //{
                    //    GSTAmt.Text = "0.00";
                    //    lbl_SGST.Text = "0.00";
                    //    lbl_IGST.Text = tot_GST.ToString("0.00");
                    //}
                    //lbl_Freight.Text = (tot_amt - tot_disc).ToString("0.00");
                    //lbl_Items.Text = "Total Qty (" + dt.Rows.Count.ToString() + ")";
                    //lbl_Qty.Text = tot_qty.ToString("0.00");
                    ////lbl_Disc.Text = tot_disc.ToString("0.00");//(tot_amt - tot_taxable).ToString("0.00");
                    //lbl_TaxVal.Text = (tot_amt - tot_disc).ToString("0.00");
                    //lbl_SubTot.Text = "(" + (tot_amt.ToString("0.00") + "-" + tot_disc.ToString("0.00")) + ")";
                    //CessAmt.Text = tot_cess.ToString("0.00");
                    //DataTable dround = dbfunction.getTable("select round('" + tot + "',0) as nettot,round('" + tot + "',0)-'" + tot + "' as roundoff");
                    //lbl_Roundoff.Text = decimal.Parse(dround.Rows[0][1].ToString()).ToString("0.00");//(decimal.Parse(Math.Round(tot).ToString("0")) - tot).ToString("0.00");
                    //txt_NetAmt.Text = decimal.Parse(dround.Rows[0][0].ToString()).ToString("0.00");//decimal.Parse(Math.Round(tot).ToString("0")).ToString("0.00");
                    //vinLabel5.Text = "Bill Value : " + txt_NetAmt.Text;
                    //update_Balance();
                    //calc_bal();
                }
                catch (Exception ex)
                {

                }
                //fetch_stransfer(); 
                //fetch_product();
                //DataTable dt = dbfunction.getTable("Pr_fetch_Purchase_details '" + cmb_name.SelectedValue.ToString() + "','" + txt_InvoiceNo.Text + "','" + cmb_Branch.SelectedValue.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "'");
            }
            catch { }
        }

        public void update_Balance()
        {
            try
            {
                decimal paid = 0m;
                try
                {
                    paid = decimal.Parse(pur_card.Text);
                }
                catch { }
                decimal pcash = 0m;
                try
                {
                    pcash = decimal.Parse(pur_cash.Text);
                }
                catch { }
                dbfunction.getTable("pr_insert_Balance '" + supid.ToString() + "','" + txt_InvoiceNo.Text + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + cmb_Branch.SelectedValue.ToString() + "','PURCHASE','" +
                        inc_date.Value.ToString("yyyyMMdd") + "','" + txt_NetAmt.Text + "','" + paid.ToString() + "',0,'P','" + pur_paymode.Text
                        + "','" + txt_InvoiceNo.Text + "','PURCHASE BILL','','" + dbfunction.userid + "','B',0,'" + txt_InvoiceNo.Text + "','" + accid.ToString() + "','" + txt_UniqNo.Text + "','" + pcash.ToString() + "'");
            }
            catch { }
        }

        decimal tot = 0m;
        public void update_Freight_Disc()
        {
            try
            {
                if (up_inv == "")
                {
                    //return;
                    up_inv = txt_InvoiceNo.Text;
                    up_invdt = inc_date.Value.ToString("yyyyMMdd");
                    up_supid = int.Parse(supid.ToString());
                }
                decimal paid = 0m;
                try
                {
                    paid = decimal.Parse(pur_card.Text);
                }
                catch { }
                decimal Cpaid = 0m;
                try
                {
                    Cpaid = decimal.Parse(pur_cash.Text);
                }
                catch { }
                decimal tcsper = 0m;
                try
                {
                    tcsper = decimal.Parse(pur_tcsper.Text);
                }
                catch { }
                decimal tcsrs = 0m;
                try
                {
                    tcsrs = decimal.Parse(pur_tcsrs.Text);
                }
                catch { }
                decimal ins1 = 0m;
                try
                {
                    ins1 = decimal.Parse(pur_binsurance.Text);
                }
                catch { }
                decimal ins2 = 0m;
                try
                {
                    ins2 = decimal.Parse(pur_ainsurance.Text);
                }
                catch { }
                decimal sdisc = 0m;
                try
                {
                    sdisc = decimal.Parse(pur_disrs.Text);
                }
                catch { }
                decimal sdiscper = 0m;
                try
                {
                    sdiscper = decimal.Parse(pur_disper.Text);
                }
                catch { }
                decimal st_disc = 0m;
                try
                {
                    st_disc = decimal.Parse(pur_afreight.Text);
                }
                catch { }
                decimal sfreight = 0m;
                try
                {
                    sfreight = decimal.Parse(pur_bfreight.Text);
                }
                catch { }
                decimal s_btransport = 0m;
                try
                {
                    s_btransport = decimal.Parse(pur_btransport.Text);
                }
                catch { }
                decimal s_atransport = 0m;
                try
                {
                    s_atransport = decimal.Parse(pur_atransport.Text);
                }
                catch { }
                dbfunction.getTable("pr_update_freight_disc '" + supid.ToString() + "','" + txt_InvoiceNo.Text + "','" + inc_date.Value.ToString("yyyyMMdd")
                    + "','" + supid.ToString() + "','" + txt_InvoiceNo.Text + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + sfreight.ToString() + "','" + st_disc.ToString()
                    + "','" + sdiscper.ToString() + "','" + sdisc.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "','" + pur_remarks.Text
                    + "','" + pur_transport.Text + "','" + pur_paymode.Text + "',0,'" + cmb_GoDown.SelectedValue.ToString() + "','" + accid.ToString()
                    + "','" + Cpaid.ToString() + "','" + paid.ToString() + "','" + tcsper.ToString() + "','" + tcsrs.ToString() + "','" + ins1.ToString() 
                    + "','" + ins2.ToString() + "','" + s_btransport.ToString() + "','" + s_atransport.ToString() + "','" + txt_UniqNo.Text + "'");
                dbfunction.Query_Label = "pr_update_freight_disc";
                //cmd.Connection.Open();
                //SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                //sqlDA.Fill(dt);
                //cmd.Connection.Close();
                fetch_record();
                //dbfunction.getTable("pr_update_freight_disc '" + cmb_name.SelectedValue.ToString() + "','" + txt_InvoiceNo.Text + "','"+inc_date.Value.ToString("yyyyMMdd")+"','" + txt_Freight.Text + "','" + txt_TDisc.Text + "','" + txt_Discper.Text + "','" + txt_Disc.Text + "','" + cmb_Branch.SelectedValue.ToString() + "','" + txt_Bundle.Text + "','" + cmb_Transport.Text + "','" + cmb_Payment.Text + "'");
            }
            catch { }
        }

        public void clear()
        {
            id = 0;
            txt_SRate.Text = "";
            txt_MRP.Text = "";
            prod_id = 0;
            txt_Rate.Text = "";
            txt_Qty.Text = "";
            txt_Discper2.Text = "";
            txt_Discper1.Text = "";
            txt_Product.Text = "";
            txt_Product.Focus();
            txt_Code.Text = "";
            txt_SNo.Text = "";
            txt_DisRs.Text = "";
            dateTimePicker2.Value =DateTime.Parse(DateTime.Now.ToString("MM/yy"));
            dateTimePicker3.Value = DateTime.Parse(DateTime.Now.ToString("MM/yy"));
            cmb_qlty.Text = "";
            cmb_size.Text = "";
            //fetch_combo();
            //txt_InvoiceNo.Text = "";
           //cmb_name.Focus();
        }


        private void CustomerMaster_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void CustomerMaster_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
            if (e.KeyCode == Keys.F12)
            {
                ins_irn();
            }
            if (e.KeyCode == Keys.Escape)
            {
                if (DGV_Customer.Visible == true)
                {
                    DGV_Customer.Visible = false;
                    return;
                }
                if (dgvproducts.Visible == true)
                {
                    dgvproducts.Visible = false;
                    return;
                }
                if (tabControl1.SelectedIndex == 1)
                {
                    tabControl1.SelectedIndex = 0;
                    return;
                }
                this.Close();
            }

            if (e.Modifiers == Keys.Control & e.KeyCode == Keys.U)
            {
                //if (label61.Visible == true)
                //{
                //    label61.Visible = false;
                //    txt_UniqNo.Visible = false;
                //}
                //else
                //{
                //    label61.Visible = true;
                //    txt_UniqNo.Visible = true;
                //}
            }

        }

        public void fetch_printer()
        {
            PrintDocument prtdoc = new PrintDocument();
            string strDefaultPrinter = prtdoc.PrinterSettings.PrinterName;

            foreach (String strPrinter in PrinterSettings.InstalledPrinters)
            {
                cmbPrinter.Items.Add(strPrinter);
                if (strPrinter == strDefaultPrinter)
                {
                    cmbPrinter.SelectedIndex = cmbPrinter.Items.IndexOf(strPrinter);
                }
            }
            cmbPrinter.Text = dbfunction.Barcode_Printer;
            //dataClass.printerName = cmbPrinter.Text;
        }

        public void fetch_sticker()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from sticker_master where ST_STatus='A'");
                cmb_Sticker.DataSource = dt;
                cmb_Sticker.DisplayMember = "ST_Name";
                cmb_Sticker.ValueMember = "ST_Name";
                cmb_Sticker.SelectedIndex = 0;
                dbfunction.Barcode_Count = dt.Rows[0]["ST_Counts"].ToString();
                dbfunction.Barcode_Label = dt.Rows[0]["ST_Location"].ToString();
                //cmb_Sticker.Text = dbfunction.Barcode_Label;
                //dbfunction.Barcode_Label
            }
            catch { }
        }

        public void fetch_uniqueno()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select 'PUR'+convert(varchar,'"+cmb_Branch.SelectedValue.ToString()+"')+right('00'+convert(varchar,'"+dbfunction.userid+"'),2)+'/'+convert(varchar,isnull(max(convert(int,substring(pur_uniqueno,8,100))),0)+1) from Purchase_records");
                txt_UniqNo.Text = dt.Rows[0][0].ToString();
            }
            catch { }
        }

        private void CustomerMaster_Load(object sender, EventArgs e)
        {
            try
            {
                label55.Text = dbfunction.tds + "%";
                label56.Text = dbfunction.tds + "(Rs)";
            }
            catch { }
            try
            {
                cmb_printtype.Text = "A4";
                cmb_taxtype.Text = "Exclusive";
                fetch_printer();
                fetch_sticker();
                fetch_branch();
                fetch_combo();
                fetch_record();
                fetch_uniqueno();
                fetch_paymode();
                search = false;
                //Dgv1.AllowUserToAddRows = true;     //cmb_Payment.Text = "Credit";
            }
            catch { }
            try
            {
                //DataTable dt = dbfunction.getTable("select * from Rights_assign left outer join MenuMaster on RA_MenuID=Id where Menu_Status='B' and RA_Rights='" + dbfunction.rights + "'");
                if (dbfunction.dt_rightsassign.Rows.Count > 0)
                {
                    for (int i = 0; i < dbfunction.dt_rightsassign.Rows.Count; i++)
                    {
                        Control[] ctrl1 = this.Controls.Find(dbfunction.dt_rightsassign.Rows[i]["Menu"].ToString(), true);
                        foreach (Button box in ctrl1)
                        {
                            box.Enabled = false;
                            //MessageBox.Show("" + box.ToString());
                        }
                        if (dbfunction.dt_rightsassign.Rows[i]["Menu"].ToString() == "Purchase_Balance")
                        {
                            gitLabel30.Visible = false;
                            gitLabel29.Visible = false;
                            gitLabel28.Visible = false;
                            gitLabel16.Visible = false;
                            txt_OB.Visible = false;
                            txt_NetAmt.Visible = false;
                            txt_Bal.Visible = false;
                            txt_BillOb.Visible = false;
                        }
                        if (dbfunction.dt_rightsassign.Rows[i]["Menu"].ToString() == "Purchase Edit")
                        {
                            dataGridView2.Columns[0].Visible = false;
                        }
                        if (dbfunction.dt_rightsassign.Rows[i]["Menu"].ToString() == "Previous_Report Edit")
                        {
                            prev_editstatus = "Dont Edit";
                        }
                        if (dbfunction.dt_rightsassign.Rows[i]["Menu"].ToString() == "Previous_Report Delete")
                        {
                            prev_Delstatus = "Dont Delete";
                        }
                        if (dbfunction.dt_rightsassign.Rows[i]["Menu"].ToString() == "Default_Credit")
                        {
                            dbfunction.Default_Credit = "Yes";
                        }
                    }
                }
            }
            catch { } 
            fetch_report();
            getbackcolor(); 
            get_Grid();
            cmb_Branch.Focus();
            fetch_owner();
        }

        public void fetch_owner()
        {
            try
            {
                cmb_accounts.DataSource = dbfunction.dt_getowner.Select("Status='A'").CopyToDataTable();
                cmb_accounts.DisplayMember = "Name";
                cmb_accounts.ValueMember = "ID";
                cmb_accounts.SelectedIndex = 0;
            }
            catch { }
        }

        string prev_editstatus = "Edit";
        string prev_Delstatus = "";

        private void getbackcolor()
        {
            //try
            //{
            //    //DataTable dt = dbfunction.getTable("select * from colors");
            //    if (dbfunction.dt_color.Rows.Count > 0)
            //    {
            //        try
            //        {
            //            this.BackColor = Color.FromArgb(Convert.ToInt32(dbfunction.dt_color.Rows[0]["BG_Color"].ToString(), 16));
            //        }
            //        catch
            //        {
            //            this.BackColor = Color.FromName(dbfunction.dt_color.Rows[0]["BG_Color"].ToString());
            //        }
            //        try
            //        {
            //            Dgv1.BackgroundColor = Color.FromArgb(Convert.ToInt32(dbfunction.dt_color.Rows[0]["Grid_color"].ToString(), 16));
            //        }
            //        catch
            //        {
            //            Dgv1.BackgroundColor = Color.FromName(dbfunction.dt_color.Rows[0]["Grid_color"].ToString());
            //        }
            //    }
            //}
            //catch { }
        }

        int branchid = 0;
        public void fetch_branch()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_Branch_subid '" + dbfunction.Branch + "'");
                cmb_Branch.DataSource = dbfunction.dt_subbranch;
                cmb_Branch.DisplayMember = "Branch_Code";
                cmb_Branch.ValueMember = "Branch_ID";
                cmb_Branch.SelectedIndex = 0;
            }
            catch { }

            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_Branch_subid '" + dbfunction.Branch + "'");
                cmb_branch_rpt.DataSource = dbfunction.dt_subbranch;
                cmb_branch_rpt.DisplayMember = "Branch_Code";
                cmb_branch_rpt.ValueMember = "Branch_ID";
                cmb_branch_rpt.SelectedIndex = 0;
            }
            catch { }
        }

        public string griddesign = "D";
        public void fetch_product()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("pr_fetch_purchase_products '"+branchid.ToString()+"','','" + accid.ToString() + "'");
                dgvproducts.DataSource = dbfunction.dt_purproduct;
                dgvproducts.Columns["ID"].Visible = false;
                dgvproducts.Columns["RateType"].Visible = false;
                dgvproducts.Columns["Barcode"].Visible = false;
                dgvproducts.Columns["Brand"].Visible = false;
                //dgvproducts.Columns["Code"].Visible = false;
                dgvproducts.Columns["MRP"].Visible = false;
                dgvproducts.Columns["GST%"].Visible = false;
                dgvproducts.Columns["Cess%"].Visible = false;
                dgvproducts.Columns["Stock"].Visible = false;
                dgvproducts.Columns["PCS"].Visible = false;
                dgvproducts.Columns["UOM"].Visible = false;
                dgvproducts.Columns["Product"].Width = 250;
                this.dgvproducts.Columns["Box Stock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                this.dgvproducts.Columns["PCS Stock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvproducts.Columns["so_iid"].Visible = false;
            }
            catch { }
        }

        public void fetch_paymode()
        {
            try
            {
                //DataTable dt = dbfunction.getTable("select * from Payment_Type where pay_id!=1 and Pay_status='A'");
                pur_paymode.DataSource = dbfunction.dt_Ref.Select("Group='Payment Type'").CopyToDataTable();
                pur_paymode.DisplayMember = "Name";
                pur_paymode.ValueMember = "Code";
                pur_paymode.SelectedIndex = 0;
            }
            catch { }
        }

        public void fetch_godown()
        {
            try
            {
                //DataTable dt = dbfunction.dt_godown.Select("Status='A' and Branch='" + cmb_Branch.Text + "'").CopyToDataTable();
                DataTable dt = dbfunction.dt_godown.Select("Status='A'").CopyToDataTable();
                if (dt.Rows.Count > 0)
                {
                    cmb_GoDown.DataSource = dt;//dbfunction.dt_godown.Select("Status='A' and Branch='" + cmb_Branch.Text + "'").CopyToDataTable();
                    cmb_GoDown.DisplayMember = "Name";
                    cmb_GoDown.ValueMember = "ID";
                    cmb_GoDown.SelectedIndex = 0;
                    //if (dt.Rows.Count == 1)
                    {
                        btn_stocktransfer.Visible = false;
                    }
                }
                else
                {
                    MessageBox.Show("Enter Valid Go-Down Details and Continue", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
            catch { }
        }

        public void fetch_combo()
        {
            try
            {
                DataTable dt = dbfunction.dt_Ref.Select("Group='Bill Type'").CopyToDataTable();
                cmb_BillType.DataSource = dt;
                cmb_BillType.DisplayMember = "Name";
                cmb_BillType.ValueMember = "Code";
                cmb_BillType.SelectedIndex = 0;
            }
            catch { }
             try
            {
                DataTable dt = dbfunction.getTable("select * from godown_master where gm_status='A'");
                cmb_TGodown.DataSource = dt;
                cmb_TGodown.DisplayMember = "GM_Name";
                cmb_TGodown.ValueMember = "GM_ID";
                cmb_TGodown.SelectedIndex = 0;
            }
            catch { }
            

            try
            {
                //DataTable dt = dbfunction.getTable("select sup_id as ID,sup_name as Name from supplier_master where sup_status='A'");
               // DataTable dt = dbfunction.getTable("select Cus_id as ID,Cus_name as Name from Customer_master where Cus_status='A' and cus_pstatus='P'");
                DataTable dt = dbfunction.dt_party.Select("payStatus='P'").CopyToDataTable();//.getTable("select * from state_master");
                cmb_Sup_Rpt.DataSource = dt;
                cmb_Sup_Rpt.DisplayMember = "Party";
                cmb_Sup_Rpt.ValueMember = "ID";
                cmb_Sup_Rpt.SelectedIndex = -1;
            }
            catch { }

            try
            {
                DataTable dt = dbfunction.getTable("SELECT DISTInct pur_transport FROM PURCHASE where pur_transport!=''");
                pur_transport.DataSource = dt;
                pur_transport.DisplayMember = "pur_transport";
                pur_transport.ValueMember = "pur_transport";
                pur_transport.SelectedIndex = -1;
            }
            catch { }

            try
            {
                DataTable dt = dbfunction.getTable("SELECT DISTInct pur_qlty FROM PURCHASE where pur_qlty!=''");
                cmb_qlty.DataSource = dt;
                cmb_qlty.DisplayMember = "pur_qlty";
                cmb_qlty.ValueMember = "pur_qlty";
                cmb_qlty.SelectedIndex = -1;
            }
            catch { }

            try
            {
                DataTable dt = dbfunction.getTable("SELECT DISTInct pur_size FROM PURCHASE where pur_qlty!=''");
                cmb_size.DataSource = dt;
                cmb_size.DisplayMember = "pur_size";
                cmb_size.ValueMember = "pur_size";
                cmb_size.SelectedIndex = -1;
            }
            catch { }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            fetch_record();
        }

        private void button2_Click(object sender, EventArgs e)
        {//ExportToPdf();
            clear();
        }

        public static bool search = true;
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvproducts.Rows.Count <= 0)
                {
                    load_prod();
                }
                fetch_product();
                //prod_id = 0;
                if (txt_Product.Text == "" || txt_Product.Text == "+" || txt_Product.Text == "-")
                {
                    //panel4.Visible = true;
                    (dgvproducts.DataSource as DataTable).DefaultView.RowFilter = "Product like '@'";
                    dgvproducts.Visible = false;
                }
                else
                {
                    dgvproducts.Visible = true;
                    dgvproducts.BringToFront();
                    (dgvproducts.DataSource as DataTable).DefaultView.RowFilter = "Product like '%" + txt_Product.Text + "%' or Brand like '%" + txt_Product.Text + "%' or Code like '%" + txt_Product.Text + "%' or Barcode like '" + txt_Product.Text + "'";
                }
            }
            catch { }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    DataTable dt = dbfunction.getTable("select * from stock_table where stk_tstatus!='P' and stk_purid='" + Dgv1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                    if (dt.Rows.Count == 0)
                    {
                        DialogResult result = MessageBox.Show("Do You Want to Delete Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                        if (result == DialogResult.Yes)
                        {
                            //dt = new DataTable();
                            //if (accid.ToString() == "1")
                            //{
                            //    connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
                            //}
                            //if (accid.ToString() == "2")
                            //{
                            //    connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr1"];
                            //}
                            //SqlConnection con = new SqlConnection(connectionstring);
                            //SqlCommand cmd = new SqlCommand("pr_delete_purchase_id '" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "','" + dbfunction.userid + "'", con);
                            //dbfunction.Query_Label = "pr_delete_purchase_id";
                            //cmd.Connection.Open();
                            //SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                            //sqlDA.Fill(dt);
                            //cmd.Connection.Close();

                            dt = dbfunction.getTable("pr_delete_purchase_id '" + Dgv1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "','" + dbfunction.userid + "'");
                            fetch_record();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Sorry you Dont Have Permission to Delete, Bcoz the Product is Already Started Sales", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch { }
        }

        string ratetype = "";
        decimal rate = 0m;
        decimal gstper = 0m;
        decimal cessper = 0m;
        int so_iid = 0;
        decimal stk = 0m;
        public void Get_prod()
        {
            try
            {
                prod_id = int.Parse(dgvproducts.SelectedRows[0].Cells["ID"].Value.ToString());
                txt_Rate.Text = (decimal.Parse(dgvproducts.SelectedRows[0].Cells["Price"].Value.ToString())).ToString();
                rate = decimal.Parse(dgvproducts.SelectedRows[0].Cells["Price"].Value.ToString());
                txt_MRP.Text = dgvproducts.SelectedRows[0].Cells["MRP"].Value.ToString();
                ratetype = dgvproducts.SelectedRows[0].Cells["RateType"].Value.ToString();
                gstper = decimal.Parse(dgvproducts.SelectedRows[0].Cells["GST%"].Value.ToString());
                cessper = decimal.Parse(dgvproducts.SelectedRows[0].Cells["Cess%"].Value.ToString());
                stk = decimal.Parse(dgvproducts.SelectedRows[0].Cells["Stock"].Value.ToString());
                so_iid = 0;
                try
                {
                    so_iid = int.Parse(dgvproducts.SelectedRows[0].Cells["so_iid"].Value.ToString());
                }
                catch { }
                //txt_PCS.Text = dgvproducts.SelectedRows[0].Cells["PCS"].Value.ToString();
                //txt_PCS.Enabled = false;
                try
                {
                    //string condt = "select '" + dgvproducts.SelectedRows[0].Cells["UOM"].Value.ToString() + "' as Head";
                    //if (decimal.Parse(dgvproducts.SelectedRows[0].Cells["PCS"].Value.ToString()) > 1)
                    //{
                    //    condt = condt+" union all select 'PCS' as Head";
                    //}
                    //string condt="select * from piece_products"
                    
                    //DataTable dt = dbfunction.getTable(condt);
                    cmb_size.DataSource = dbfunction.dt_fetchpieces.Select("id='"+prod_id.ToString()+"'").CopyToDataTable();
                    cmb_size.DisplayMember = "uom";
                    cmb_size.ValueMember = "pcs";
                    cmb_size.SelectedIndex = 0;
                }
                catch { }
                txt_Product.Text = dgvproducts.SelectedRows[0].Cells["Product"].Value.ToString();
                //label3.Text = "PRODUCT : (Stock - " + dgvproducts.SelectedRows[0].Cells["Stock"].Value.ToString()+")";
                if (ratetype == "PURCHASE-PRICE")
                {
                    txt_SNo.Visible = true;
                    txt_SRate.Visible = true;
                    gitLabel23.Visible = true;
                    gitLabel24.Visible = true;
                    gitLabel25.Visible = true;
                    gitLabel32.Visible = true;
                    txt_MRP.Visible = true;
                    txt_Code.Visible = true;
                    //cmb_size.Visible = true;
                    //label8.Visible = true;
                }
                else
                {
                    txt_SNo.Visible = false;
                    txt_SRate.Visible = false;
                    gitLabel23.Visible = false;
                    gitLabel24.Visible = false;
                    gitLabel25.Visible = false;
                    gitLabel32.Visible = false;
                    txt_Code.Visible = false;
                    //label7.Visible = false;
                    txt_MRP.Visible = false;
                    //cmb_size.Visible = false;
                    //label8.Visible = false;
                }
                fetch_rate();
                //txt_Qty.Focus();
            }
            catch (Exception ex)
            {
                // txtproduct.Focus();
            }
        }

        public void fetch_rate()
        {
            //try
            //{
            //    DataTable dt = new DataTable();
            //    if (accid.ToString() == "1")
            //    {
            //        connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
            //    }
            //    if (accid.ToString() == "2")
            //    {
            //        connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr1"];
            //    }
            //    SqlConnection con = new SqlConnection(connectionstring);
            //    SqlCommand cmd = new SqlCommand("pr_fetch_prev_purrate '" + prod_id.ToString() + "','" + cmb_name.SelectedValue.ToString() + "','A'", con);
            //    dbfunction.Query_Label = "pr_fetch_prev_purrate";
            //    cmd.Connection.Open();
            //    SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
            //    sqlDA.Fill(dt);
            //    cmd.Connection.Close();

            //    DGV_Rate.DataSource = dt;
            //    DGV_Rate.Columns["odt"].Visible = false;
            //}
            //catch 
            //{
                
            //    DataTable dt = new DataTable();
            //    if (accid.ToString() == "1")
            //    {
            //        connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
            //    }
            //    if (accid.ToString() == "2")
            //    {
            //        connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr1"];
            //    }
            //    SqlConnection con = new SqlConnection(connectionstring);
            //    SqlCommand cmd = new SqlCommand("pr_fetch_prev_purrate '" + prod_id.ToString() + "','" + cmb_name.SelectedValue.ToString() + "','S'", con);
            //    dbfunction.Query_Label = "pr_fetch_prev_purrate";
            //    cmd.Connection.Open();
            //    SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
            //    sqlDA.Fill(dt);
            //    cmd.Connection.Close();

            //    DGV_Rate.DataSource = dt;
            //    DGV_Rate.Columns["odt"].Visible = false;
            //}
        }

        int prod_id = 0;
        string barcode = "";
        int enterid = 0;
        private void txt_Product_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    if (txt_Product.Text != "")
                    {
                        enterid = 0;
                        if ((dgvproducts.Rows.Count) > 0)
                        {
                            Get_prod();
                        }
                        else
                        {
                            barcode = txt_Product.Text;
                            txt_Product.Text = "";
                            (dgvproducts.DataSource as DataTable).DefaultView.RowFilter = "Code like '" + barcode.ToString() + "'";
                            if ((dgvproducts.Rows.Count - 1) == 1)
                            {
                                Get_prod();
                            }
                            else
                            {
                                MessageBox.Show("Wrong Code or Product Name, Please Enter Product Name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                txt_Product.Focus();
                            }
                        }
                        dgvproducts.Visible = false;
                    }
                    else
                    {
                        if (enterid >= 2)
                        {
                            enterid = 0;
                        }
                        enterid += 1;
                        if (enterid == 2)
                        {
                            button1.Focus();
                        }
                    }
                }
                catch (Exception xe)
                {
                    Get_prod();
                }
            }
            if (e.KeyCode == Keys.Down)
            {
                try
                {
                    if (dgvproducts.Rows.Count >= 1)
                    {
                        dgvproducts.CurrentCell = dgvproducts.Rows[dgvproducts.SelectedRows[0].Index + 1].Cells[2];
                    }
                }
                catch (Exception ex)
                { }
            }
            if (e.KeyCode == Keys.Up)
            {
                try
                {
                    if (dgvproducts.Rows.Count >= 1)
                    {
                        dgvproducts.CurrentCell = dgvproducts.Rows[dgvproducts.SelectedRows[0].Index - 1].Cells[2];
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

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void txt_Qty_Enter(object sender, EventArgs e)
        {
            
        }

        private void cmb_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {

                //DataTable dt = dbfunction.getTable("select * from supplier_master where sup_id='" + cmb_name.SelectedValue.ToString() + "'");
                //LBL_State.Text = "State : " + dt.Rows[0]["sup_state"].ToString();
            }
            catch { }
            try
            {
                //decimal tot_bal = 0m;
                //DataTable dt = dbfunction.getTable("pr_fetch_balance_ledger '" + cmb_name.SelectedValue.ToString() + "','P','" + dbfunction.Acc_status + "','P'");
                //dbfunction.Query_Label = "pr_fetch_balance_ledger";
                //dgv_Paid.DataSource = dt;
                //dgv_Paid.Columns["AccID"].Visible = false;
                //for (int i = 0; i < dgv_Paid.Rows.Count-1; i++)
                //{
                //    tot_bal += decimal.Parse(dgv_Paid.Rows[i].Cells["Balance"].Value.ToString());
                //}
                //txt_Balance.Text = tot_bal.ToString("0.00");
            }
            catch { }
        }

        private void txt_InvoiceNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //fetch_oldrecord();
                //fetch_record();
                //fetch_ob();
            }
        }

        public static DataTable dt_orec = null;
        string GenNo = "";
        public void fetch_oldrecord()
        {
            try
            {
               //DataTable dt = dbfunction.getTable("pr_get_purchase_records '" + supid.ToString() + "','" + txt_InvoiceNo.Text + "','" + cmb_Branch.SelectedValue.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + accid.ToString() + "'");
                DataTable dt = dbfunction.getTable("pr_get_purchase_records '" + txt_UniqNo.Text + "'");
                dbfunction.Query_Label = "pr_get_purchase_records";
                if (dt.Rows.Count > 0)
                {
                   
                    supid = int.Parse(dt.Rows[0]["pur_supid"].ToString());
                    txt_InvoiceNo.Text = dt.Rows[0]["pur_billno"].ToString();
                    cmb_BillType.SelectedValue = int.Parse(dt.Rows[0]["pur_acc"].ToString());
                    dateTimePicker1.Value = DateTime.Parse(dt.Rows[0]["Pur_Recdate"].ToString());
                    inc_date.Value = DateTime.Parse(dt.Rows[0]["Pur_date"].ToString());
                    pur_remarks.Text = dt.Rows[0]["pur_remarks"].ToString();
                    pur_paymode.Text = dt.Rows[0]["pur_paymode"].ToString();
                    //GenNo = dt.Rows[0]["GBNo"].ToString();
                    pur_transport.Text = dt.Rows[0]["pur_transport"].ToString();
                    pur_disrs.Text = dt.Rows[0]["pur_disrs"].ToString();
                    pur_disper.Text = dt.Rows[0]["pur_disper"].ToString();
                    pur_bfreight.Text = dt.Rows[0]["pur_bfreight"].ToString();
                    pur_afreight.Text = dt.Rows[0]["pur_afreight"].ToString();
                    //cmb_GoDown.Text = dt.Rows[0]["GoDown"].ToString();
                    pur_card.Text = dt.Rows[0]["pur_card"].ToString();
                    pur_cash.Text = dt.Rows[0]["pur_cash"].ToString();

                    pur_binsurance.Text = dt.Rows[0]["pur_binsurance"].ToString();
                    pur_ainsurance.Text = dt.Rows[0]["pur_ainsurance"].ToString();
                    pur_tcsper.Text = dt.Rows[0]["pur_tcsper"].ToString();
                    pur_tcsrs.Text = dt.Rows[0]["pur_tcsrs"].ToString();
                    pur_btransport.Text = dt.Rows[0]["pur_btransport"].ToString();
                    pur_atransport.Text = dt.Rows[0]["pur_atransport"].ToString();
                    pur_commission.Text = dt.Rows[0]["pur_commission"].ToString();

                    up_inv = txt_InvoiceNo.Text;
                    up_invdt = dt.Rows[0]["odt"].ToString();
                    up_supid = int.Parse(dt.Rows[0]["pur_supid"].ToString());

                    fetch_ob();
                }
                else
                {
                    inc_date.Value = DateTime.Parse(DateTime.Now.ToString());
                    cmb_name.Text = "";
                    txt_InvoiceNo.Text = "";
                    txt_UniqNo.Text = "";
                    clear_bill();
                }
            }
            catch { }
        }

        private void txt_Disc_TextChanged(object sender, EventArgs e)
        {
            calc_tot();
            //update_Freight_Disc();
            //fetch_record();
        }

        //public void modify_tot()
        //{
        //    try
        //    {
        //        Dgv1.Rows[e.RowIndex].Cells["pur_amount"].Value = (decimal.Parse(Dgv1.Rows[e.RowIndex].Cells["pur_qty"].Value.ToString()) * decimal.Parse(Dgv1.Rows[e.RowIndex].Cells["pur_rate"].Value.ToString())).ToString("0.00");
        //        Dgv1.Rows[e.RowIndex].Cells["pur_disc"].Value = (decimal.Parse(Dgv1.Rows[e.RowIndex].Cells["pur_discamt"].Value.ToString()) + ((decimal.Parse(Dgv1.Rows[e.RowIndex].Cells["pur_amount"].Value.ToString()) * decimal.Parse(Dgv1.Rows[e.RowIndex].Cells["pur_discper"].Value.ToString())) / 100)).ToString("0.00");
        //    }
        //    catch { }
        //}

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

        public void ins_irn()
        {
            if (inc_date.Value > DateTime.Now)
            {
                DialogResult result = MessageBox.Show("Do you want to Enter Invoice for Future Days, Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
                if (result != DialogResult.Yes)
                {
                    return;
                }
            }
            
            try
            {
                if (txt_UniqNo.Text == "")
                {
                    fetch_uniqueno();
                    if (txt_UniqNo.Text == "")
                    {
                        MessageBox.Show("Sorry Invoice No Generation Failure, Please Check it or Contact us", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
            catch { }


            if (dbfunction.Default_Credit == "Yes" && supid > 0)
            {
                pur_paymode.Text = "CREDIT";
            }

            Cursor.Current = Cursors.WaitCursor;
            
            JObject ob = new JObject();
             DataTable dsp = dbfunction.getTable("select pur_id from purchase_records where pur_uniqueno='" + txt_UniqNo.Text + "'");
            if (dsp.Rows.Count > 0)
            {
                ob["ID"] = dsp.Rows[0]["pur_id"].ToString();
                ob["pur_id"] = dsp.Rows[0]["pur_id"].ToString();
            }
            else
            {
                ob["ID"] = "0";
                ob["pur_id"] = "0";
                fetch_uniqueno();
            }

            ob["pur_uniqueno"] = txt_UniqNo.Text;
            ob["pur_billno"] = txt_InvoiceNo.Text;
            ob["pur_date"] = inc_date.Value.ToString("dd-MMM-yyyy");
            ob["pur_recdate"] = dateTimePicker1.Value.ToString("dd-MMM-yyyy");
            ob["pur_supplier"] = cmb_name.Text;
            ob["pur_supid"] = supid.ToString();
            ob["pur_gstin"] =  pur_gstin.ToString();
            ob["pur_branch"] = dbfunction.Branch;
            ob["pur_qty"] = lbl_Qty.Text;
            ob["pur_amount"] = lbl_TaxVal.Text;
            ob["pur_disc"] = lbl_TaxVal.Text;
            ob["pur_taxable"] = lbl_TaxVal.Text;
            ob["pur_gst"] ="0";
            ob["pur_cess"] = CessAmt.Text;
            ob["pur_tcs"] = pur_tcsrs.Text;
            ob["pur_total"] = txt_NetAmt.Text;
            ob["pur_user"] = dbfunction.userid;
            ob["status"] = "A";
            ob["created_date"] = GitClass.getdate();//DateTime.Now.ToString("dd-MMM-yyyy");
            ob["pur_updateby"] = dbfunction.userid;
            ob["pur_updatedate"] = GitClass.getdate();//DateTime.Now.ToString("dd-MMM-yyyy");
            ob["pur_acc"] = cmb_BillType.SelectedValue.ToString();
            ob["pur_disper"] = pur_disper.Text;
            ob["pur_disrs"] = pur_disrs.Text;
            ob["pur_bfreight"] = pur_bfreight.Text;
            ob["pur_afreight"] = pur_afreight.Text;
            ob["pur_binsurance"] = pur_binsurance.Text;
            ob["pur_ainsurance"] = pur_ainsurance.Text;
            ob["pur_btransport"] = pur_btransport.Text;
            ob["pur_atransport"] = pur_atransport.Text;
            ob["pur_commission"] = pur_commission.Text;
            ob["pur_tcsper"] = pur_tcsper.Text;
            ob["pur_tcsrs"] = pur_tcsrs.Text;
            ob["pur_transport"] = pur_transport.Text;
            ob["pur_remarks"] = pur_remarks.Text;
            ob["pur_paymode"] = pur_paymode.Text;
            try
            {
                pur_accounts = int.Parse(cmb_accounts.SelectedValue.ToString());
            }
            catch { }
            ob["pur_accounts"] = pur_accounts.ToString();
            Post_Purchase(ob);
        }

        int pur_accounts = 0;

        string update_po = "";
        string pur_gstin = "";
        public string Post_Purchase(JObject jsonData)
        {
            string errormsg = "";
            var json = jsonData;
            string ID = isnull((string)json["ID"], "0");
            string pur_id = isnull((string)json["ID"], "0");
            string pur_date = isnull((string)json["pur_date"], "");
            string pur_recdate = isnull((string)json["pur_recdate"], "");
       
            DataTable dt = dbfunction.getTable("SELECT  * FROM  information_schema.columns where table_name='purchase_records'");
            string Query = "";

           
            SqlConnection con = new SqlConnection(dbfunction.connection);
            try
            {
                con.Open();
                SqlCommand com = new SqlCommand();
                com.Connection = con;
                com.CommandType = CommandType.Text;
                if (ID == "0")
                {

                    //Purchse_No = fetch_uniqno();

                    Query += "insert into purchase_records (";

                    for (int i = 1; i < dt.Rows.Count - 1; i++)
                    {

                        Query += dt.Rows[i]["Column_Name"].ToString() + ",";

                    }
                    Query += dt.Rows[dt.Rows.Count - 1]["Column_Name"].ToString() + "";

                    Query += ") Values ( ";


                    for (int i = 1; i < dt.Rows.Count - 1; i++)
                    {

                        if (dt.Rows[i]["Column_Name"].ToString() == "created_date")
                        {
                            Query += "getdate(),";
                        }
                        else
                        {
                            Query += "@" + dt.Rows[i]["Column_Name"].ToString() + ",";
                        }

                    }
                    Query += "@" + dt.Rows[dt.Rows.Count - 1]["Column_Name"].ToString() + "";

                    Query += " )";


                    com.CommandText = Query;

                }
                else
                {

                    //Purchse_Date = isnull(json.Purchase_Date, "");
                    //Purchse_No = isnull(json.Purchase_No, "");


                    Query = "";
                    Query += "update purchase_records Set ";

                    for (int i = 1; i < dt.Rows.Count - 1; i++)
                    {

                        Query += dt.Rows[i]["Column_Name"].ToString() + "=@" + dt.Rows[i]["Column_Name"].ToString() + ", ";

                    }


                    Query += dt.Rows[dt.Rows.Count - 1]["Column_Name"].ToString() + "=@" + dt.Rows[dt.Rows.Count - 1]["Column_Name"].ToString() + " ";

                    Query += "where  " + dt.Rows[0]["Column_Name"].ToString() + "=@" + dt.Rows[0]["Column_Name"].ToString() + " ";


                    com.CommandText = Query;

                    com.Parameters.Add("@" + dt.Rows[0]["Column_Name"].ToString(), SqlDbType.VarChar).Value = pur_id.ToString();//isnull(json[dt.Rows[0]["Column_Name"].ToString()], "0");


                }

                Query = "";
                for (int i = 1; i < dt.Rows.Count; i++)
                {
                    errormsg = dt.Rows[i]["Column_Name"].ToString().ToLower();
                    string DF_value = "";
                    if (dt.Rows[i]["Data_Type"].ToString().ToUpper().Equals("VARCHAR") || dt.Rows[i]["Data_Type"].ToString().ToUpper().Equals("NVARCHAR") || dt.Rows[i]["Data_Type"].ToString().ToUpper().Equals("CHAR") || dt.Rows[i]["Data_Type"].ToString().ToUpper().Equals("NCHAR"))
                    {
                        DF_value = "";
                    }
                    else if (dt.Rows[i]["Data_Type"].ToString().ToUpper().Equals("DECIMAL") || dt.Rows[i]["Data_Type"].ToString().ToUpper().Equals("FLOAT") || dt.Rows[i]["Data_Type"].ToString().ToUpper().Equals("NUMERIC"))
                    {
                        DF_value = "0";
                    }
                    else
                        DF_value = "";

                    string Column = dt.Rows[i]["Column_Name"].ToString().ToLower();

                    if (Column.Equals("created_date"))
                    {
                        com.Parameters.Add("@" + dt.Rows[i]["Column_Name"].ToString(), SqlDbType.VarChar).Value = GITCONTROL.GitClass.getdate();
                    }
                    else if (Column.Equals("status"))
                    {
                        com.Parameters.Add("@" + dt.Rows[i]["Column_Name"].ToString(), SqlDbType.VarChar).Value = "A";
                    }
                    else if (Column.Equals("pur_date"))
                    {
                        com.Parameters.Add("@" + dt.Rows[i]["Column_Name"].ToString(), SqlDbType.VarChar).Value = pur_date;
                    }
                    else if (Column.Equals("pur_recdate"))
                    {
                        com.Parameters.Add("@" + dt.Rows[i]["Column_Name"].ToString(), SqlDbType.VarChar).Value = pur_recdate;
                    }
                    else if (Column.Equals("pur_updatedate"))
                    {
                        com.Parameters.Add("@" + dt.Rows[i]["Column_Name"].ToString(), SqlDbType.VarChar).Value = GITCONTROL.GitClass.getdate();
                    }
                    else if (Column.Equals("created_date"))
                    {
                        com.Parameters.Add("@" + dt.Rows[i]["Column_Name"].ToString(), SqlDbType.VarChar).Value = GITCONTROL.GitClass.getdate();
                    }
                    else
                    {
                        com.Parameters.Add("@" + dt.Rows[i]["Column_Name"].ToString(), SqlDbType.VarChar).Value = isnull((string)json[Column], DF_value);//isnull(json[dt.Rows[i]["Column_Name"].ToString()], DF_value);
                    }
                }

                com.ExecuteNonQuery();
                com.Connection.Close();

                int counts = Dgv1.Rows.Count;
                decimal commission = 0m;
                try
                {
                    commission = decimal.Parse(pur_commission.Text)/counts;
                }
                catch { }
                decimal paid = 0m;
                try
                {
                    paid = decimal.Parse(pur_card.Text);
                }
                catch { }
                decimal Cpaid = 0m;
                try
                {
                    Cpaid = decimal.Parse(pur_cash.Text);
                }
                catch { }
                decimal tcsper = 0m;
                try
                {
                    tcsper = decimal.Parse(pur_tcsper.Text);
                }
                catch { }
                decimal tcsrs = 0m;
                try
                {
                    tcsrs = decimal.Parse(pur_tcsrs.Text)/counts;
                }
                catch { }
                decimal ins1 = 0m;
                try
                {
                    ins1 = decimal.Parse(pur_binsurance.Text)/counts;
                }
                catch { }
                decimal ins2 = 0m;
                try
                {
                    ins2 = decimal.Parse(pur_ainsurance.Text)/counts;
                }
                catch { }
                decimal sdisc = 0m;
                try
                {
                    sdisc = decimal.Parse(pur_disrs.Text)/counts;
                }
                catch { }
                decimal sdiscper = 0m;
                try
                {
                    sdiscper = decimal.Parse(pur_disper.Text);
                }
                catch { }
                decimal st_disc = 0m;
                try
                {
                    st_disc = decimal.Parse(pur_afreight.Text)/counts;
                }
                catch { }
                decimal sfreight = 0m;
                try
                {
                    sfreight = decimal.Parse(pur_bfreight.Text)/counts;
                }
                catch { }
                decimal s_btransport = 0m;
                try
                {
                    s_btransport = decimal.Parse(pur_btransport.Text)/counts;
                }
                catch { }
                decimal s_atransport = 0m;
                try
                {
                    s_atransport = decimal.Parse(pur_atransport.Text)/counts;
                }
                catch { }

                //Fetch Purchase Max ID
                DataTable drec = dbfunction.getTable("select isnull(max(pur_id),0)+1 from purchase");
                int purid = int.Parse(drec.Rows[0][0].ToString());
                
                //Purchase Table Deletion and Stock Table Deletion
                dbfunction.getTable("insert into purchase_Delete select getdate(),'"+dbfunction.userid+"',* from Purchase where pur_uniqueno='" + txt_UniqNo.Text + "'");
                dbfunction.getTable("delete from Purchase where pur_uniqueno='" + txt_UniqNo.Text
                    + "' delete from Stock_Table where STK_TStatus='P' and STK_UniqID='" + txt_UniqNo.Text 
                    + "'");

                string query = "";
                string query_bal = "";

                //Fetch Purchase Max Barcode
                //DataTable dbarcode = dbfunction.getTable("select isnull(max(convert(int,substring(Pur_barcode,8,100))),0)+1 from Purchase "+
                //    "where left(Pur_barcode,7)='P'+right(convert(Varchar,getdate(),112),6)");
                //int barcode_no = int.Parse(dbarcode.Rows[0][0].ToString());

                //Fetch Stock ID
                DataTable dbarcode = dbfunction.getTable("select isnull(max(stk_id),0)+1 from stock_table");
                int stkid = int.Parse(dbarcode.Rows[0][0].ToString());
                string pur_barcode = "";
                for (int i = 0; i < Dgv1.Rows.Count; i++)
                {
                    if (Dgv1.Rows[i].Cells["pur_barcode"].Value.ToString() == "")
                    {
                        pur_barcode = 'P' + purid.ToString() + Dgv1.Rows[i].Cells["pur_prodid"].Value.ToString() + stkid.ToString() + i.ToString();
                        //right(convert(Varchar,getdate(),112),6)+'" + barcode_no.ToString() + "'
                    }
                    else
                    {
                        pur_barcode = Dgv1.Rows[i].Cells["pur_barcode"].Value.ToString();
                    }
                    string po_dt="";
                    try
                    {
                        po_dt = cmb_pono.SelectedValue.ToString();
                    }
                    catch { }

                    if (Pur_SCode == "")
                    {
                        Pur_SCode = Pur_BCode;
                    }

                    //decimal tot_amt=(decimal.Parse(Dgv1.Rows[i].Cells["pur_total"].Value.ToString())+)
                    // insert purchase Details
                    query += "insert into purchase(pur_id,pur_genbillno,pur_billno,pur_date,pur_prodid,pur_suppid,pur_qty,pur_rate,pur_barcode,pur_qlty,pur_size,pur_mrp,pur_gst,pur_branch,pur_freight,pur_ofreight,pur_type,pur_cess," +
                        "pur_discper,pur_discamt,pur_odiscamt,pur_odiscper,pur_tdisc,pur_transport,pur_bundle,pur_paid,pur_paiddisc,pur_recdt,pur_odt,pur_user,pur_gstin,pur_paidstatus,pur_tdiscper,pur_godown,pur_pdiscper,pur_acc," +
                        "pur_taxable,pur_total,pur_srate,pur_tcs,pur_tcsrs,pur_insurance1,pur_insurance2,pur_btransport,pur_atransport,pur_uniqueNo,pur_serialNo,pur_cpaid,pur_bpaid,pur_status,pur_scode,pur_bcode,pur_code,pur_pcqty," +
                        "pur_pono,pur_podate,pur_poid,pur_commission,pur_accounts) values ('" + purid.ToString() + "','" + purid.ToString() + "','" + txt_InvoiceNo.Text + "','" + inc_date.Value.ToString("yyyyMMdd")
                         + "','" + Dgv1.Rows[i].Cells["pur_prodid"].Value.ToString() + "','" + supid.ToString() + "','" + Dgv1.Rows[i].Cells["pur_qty"].Value.ToString()
                         + "','" + Dgv1.Rows[i].Cells["pur_rate"].Value.ToString() + "','" + pur_barcode.ToString() + "','','" + Dgv1.Rows[i].Cells["pur_size"].Value.ToString() + "','" +
                         Dgv1.Rows[i].Cells["pur_mrp"].Value.ToString() + "','" + Dgv1.Rows[i].Cells["pur_gst"].Value.ToString() + "','" + cmb_Branch.SelectedValue.ToString()
                         + "','" + sfreight.ToString() + "','" + st_disc.ToString() + "','" + pur_paymode.Text + "','" + Dgv1.Rows[i].Cells["pur_cess"].Value.ToString() + "','" + Dgv1.Rows[i].Cells["pur_discper"].Value.ToString()
                         + "','" + Dgv1.Rows[i].Cells["pur_discamt"].Value.ToString() + "','" + sdisc.ToString() + "','" + sdiscper.ToString() + "',0,'" + pur_transport.Text + "','" +
                         pur_remarks.Text + "',0,0,'" + dateTimePicker1.Value.ToString("yyyyMMdd") + "',getdate(),'" + dbfunction.userid + "','" + pur_gstin.ToString() + "','P',0,'" + Dgv1.Rows[i].Cells["pur_godown"].Value.ToString() + "',0,'" + cmb_BillType.SelectedValue.ToString() + "','" +
                         Dgv1.Rows[i].Cells["pur_taxable"].Value.ToString() + "','" + Dgv1.Rows[i].Cells["pur_total"].Value.ToString() + "','" + Dgv1.Rows[i].Cells["pur_srate"].Value.ToString() + "','" +
                         tcsper.ToString() + "','" + tcsrs.ToString() + "','" + ins1.ToString() + "','" + ins2.ToString() + "','" + s_btransport.ToString() + "','" + s_atransport.ToString() + "','" + txt_UniqNo.Text + "','" +
                         Dgv1.Rows[i].Cells["pur_serialno"].Value.ToString() + "','" + Cpaid.ToString() + "','" + paid.ToString() + "','A','" + Pur_SCode.ToString() + "','" + Pur_BCode.ToString() + "','" +
                         Dgv1.Rows[i].Cells["pur_code"].Value.ToString() + "','" + Dgv1.Rows[i].Cells["pur_pcqty"].Value.ToString() + "','" + Dgv1.Rows[i].Cells["pur_pono"].Value.ToString() + "','" +
                         Dgv1.Rows[i].Cells["pur_podate"].Value.ToString() + "','" + Dgv1.Rows[i].Cells["pur_poid"].Value.ToString() + "','" + commission + "','" + pur_accounts.ToString() + "') ";
                    if (decimal.Parse(Dgv1.Rows[i].Cells["pur_rate"].Value.ToString()) > 2 && dbfunction.PurPrice_Updation=="Yes")
                    {
                        query += " update product_master set pm_purprice=(" + Dgv1.Rows[i].Cells["pur_rate"].Value.ToString() + " * " + Dgv1.Rows[i].Cells["pur_pcqty"].Value.ToString() + ") where pm_id='" +
                            Dgv1.Rows[i].Cells["pur_prodid"].Value.ToString() + "' ";
                    }
                    //query+="update product_master set pm_"
                    //insert stock details
                    //Common.stock_table.ins_stock(stkid, Dgv1.Rows[i].Cells["pur_prodid"].Value.ToString(), purid.ToString(), "P", Dgv1.Rows[i].Cells["pur_qty"].Value.ToString(), Dgv1.Rows[i].Cells["pur_pcqty"].Value.ToString(),
                    //    inc_date.Value.ToString("yyyyMMdd"), Dgv1.Rows[i].Cells["pur_godown"].Value.ToString(), Dgv1.Rows[i].Cells["pur_srate"].Value.ToString(), Dgv1.Rows[i].Cells["pur_rate"].Value.ToString(),
                    //    Dgv1.Rows[i].Cells["pur_gst"].Value.ToString(), cmb_BillType.SelectedValue.ToString(), cmb_Branch.SelectedValue.ToString(), supid.ToString(), txt_InvoiceNo.Text, Dgv1.Rows[i].Cells["pur_mrp"].Value.ToString(),
                    //    Dgv1.Rows[i].Cells["pur_code"].Value.ToString(), Dgv1.Rows[i].Cells["pur_serialno"].Value.ToString(), pur_barcode.ToString(), Dgv1.Rows[i].Cells["pur_size"].Value.ToString());
                  
                    decimal pur_netrate = (decimal.Parse(Dgv1.Rows[i].Cells["pur_total"].Value.ToString()) / decimal.Parse(Dgv1.Rows[i].Cells["pur_qty"].Value.ToString()));
                    query += "update stock_table set stk_prate='" + pur_netrate.ToString() + "',stk_size='" + Dgv1.Rows[i].Cells["pur_size"].Value.ToString()
                    + "' where stk_barcode='" + pur_barcode.ToString() + "' and stk_prodid='" + Dgv1.Rows[i].Cells["pur_prodid"].Value.ToString() + "' ";

                    query += "insert into stock_table values('" + stkid.ToString() + "','" + Dgv1.Rows[i].Cells["pur_prodid"].Value.ToString() + "','" + purid.ToString() + "','" +
                        purid.ToString() + "',0,'P','" + Dgv1.Rows[i].Cells["pur_qty"].Value.ToString() + "','" + Dgv1.Rows[i].Cells["pur_pcqty"].Value.ToString() + "',0,1,'A','" + inc_date.Value.ToString("yyyyMMdd")
                         + "',getdate(),'" + Dgv1.Rows[i].Cells["pur_godown"].Value.ToString() + "','" + Dgv1.Rows[i].Cells["pur_srate"].Value.ToString() + "','" + dbfunction.userid + "',null,null,'" + 
                         //Dgv1.Rows[i].Cells["pur_rate"].Value.ToString() + "','" +
                         pur_netrate.ToString() + "','" +
                         Dgv1.Rows[i].Cells["pur_gst"].Value.ToString() + "','" + Dgv1.Rows[i].Cells["pur_pcqty"].Value.ToString() + "','" + cmb_BillType.SelectedValue.ToString() + "','" + cmb_Branch.SelectedValue.ToString()
                         + "','" + supid.ToString() + "','" + txt_InvoiceNo.Text + "','" + Dgv1.Rows[i].Cells["pur_mrp"].Value.ToString() + "','" + txt_UniqNo.Text + "','" + Dgv1.Rows[i].Cells["pur_srate"].Value.ToString()
                         + "','" + Dgv1.Rows[i].Cells["pur_code"].Value.ToString() + "','" + Dgv1.Rows[i].Cells["pur_serialno"].Value.ToString() + "','" + pur_barcode.ToString() + "','" + Dgv1.Rows[i].Cells["pur_size"].Value.ToString() + "') ";

                   try
                   {
                       //fetching update po qty stocks using id
                       if (int.Parse(Dgv1.Rows[i].Cells["pur_poid"].Value.ToString()) > 0)
                       {
                           update_po += "select " + Dgv1.Rows[i].Cells["pur_poid"].Value.ToString() + " as id union all ";
                       }
                   }
                   catch { }
                   purid += 1;
                   stkid += 1;
                }
                //delete old balance details 
                query_bal += "insert into Balance_Delete select '" + dbfunction.userid + "',getdate(),* from Balance where CB_UniqueNo='" + txt_UniqNo.Text
                    + "' AND CB_TType='PURCHASE' and CB_Status='P' and CB_Remarks='PURCHASE BILL' ";
                query_bal += "delete from balance where CB_UniqueNo='" + txt_UniqNo.Text + "' AND CB_TType='PURCHASE' and CB_Status='P' and CB_Remarks='PURCHASE BILL' ";
                string paystatus="C";
                if (pur_paymode.Text == "CREDIT" && Dgv1.Rows.Count>0)
                {
                    paystatus = "B";
                    //Insert balance details
                    query_bal += "insert into balance values((select isnull(max(cb_id),0)+1 from balance),'" + supid.ToString() + "','" + txt_InvoiceNo.Text + "','" +
                        inc_date.Value.ToString("yyyyMMdd") + "','" + cmb_Branch.SelectedValue.ToString() + "','PURCHASE','" + inc_date.Value.ToString("yyyyMMdd")
                        + "','" + txt_NetAmt.Text + "','" + (paid + Cpaid).ToString() + "',0,'P','" + pur_paymode.Text + "','" + txt_InvoiceNo.Text
                        + "','PURCHASE BILL',null,getdate(),1,'" + dbfunction.userid + "','" + paystatus.ToString() + "',0,'" + cmb_BillType.SelectedValue.ToString() + "','" +
                        txt_InvoiceNo.Text + "','','" + txt_UniqNo.Text + "','" + Cpaid.ToString() + "',1,'" + pur_accounts.ToString() + "')"; ;
                }
                if (query != "")
                {
                    dbfunction.getTable(query);
                }
                dbfunction.getTable(query_bal);

                //updating po pcs
                if (update_po != "")
                {
                    update_po += "select 0 as id";
                    dbfunction.getTable("update Purchase_Order set so_purqty=(select isnull(sum(pur_qty),0) from purchase where pur_poid=so_iid) where so_iid in (" + update_po + ")");
                }
                if (Dgv1.Rows.Count > 0)
                {
                    MessageBox.Show("Purchase Invoice Generated Successfully", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    try
                    {
                        DialogResult result = MessageBox.Show("Do You Want to Print, Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                        if (result == DialogResult.Yes)
                        {
                            if (cmb_printtype.Text == "Doc")
                            {
                                print_3inch.PrinterSettings.Copies = 1;
                                print_3inch.PrinterSettings.PrinterName = dbfunction.Doc_Printer;
                                print_3inch.Print();
                            }
                            else
                            {
                                print_pdf();
                            }

                        }
                    }
                    catch { }
                }
                else
                {
                    MessageBox.Show("Purchase Invoice Deleted Successfully", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                 new_bill();
                //tabControl1.SelectedIndex = 0;
                //fetch_report();

                //foreach (DataGridViewColumn col in Dgv1.Columns)
                //{
                //    dt.Columns.Add(col.Name);
                //}

                //foreach (DataGridViewRow row in Dgv1.Rows)
                //{
                //    DataRow dRow = dt.NewRow();

                //    foreach (DataGridViewCell cell in row.Cells)
                //    {
                //        dRow[cell.ColumnIndex] = cell.Value;
                //    }
                //    if (!dRow["pur_product"].ToString().Equals(""))
                //    {
                //        dt.Rows.Add(dRow);
                //    }
                //}

                //string s = GITCONTROL.GitClass.GetJSONString(dt).Replace("{\"record\" : ", "").Replace("]}", "]");
                //Newtonsoft.Json.Linq.JArray items = JArray.Parse(s);
                //DataTable dds = dbfunction.getTable("delete from Purchase where pur_uniqueno='" + txt_UniqNo.Text + "'");

                //dt = dbfunction.getTable("SELECT  * FROM  information_schema.columns where table_name='Purchase'");
                //bool Flags = true;
                //for (int i = 0; i < items.Count; i++)
                //{
                //    var item = (JObject)items[i];
                //    Query = "";
                //    con = new SqlConnection(dbfunction.connection);
                //    try
                //    {
                //        con.Open();
                //        com = new SqlCommand();
                //        com.Connection = con;
                //        com.CommandType = CommandType.Text;

                //        Query += "insert into Purchase (";

                //        for (int k = 1; k < dt.Rows.Count - 1; k++)
                //        {

                //            Query += dt.Rows[k]["Column_Name"].ToString() + ",";

                //        }
                //        Query += dt.Rows[dt.Rows.Count - 1]["Column_Name"].ToString() + "";

                //        Query += ") Values ( ";


                //        for (int k = 1; k < dt.Rows.Count - 1; k++)
                //        {

                //            Query += "@" + dt.Rows[k]["Column_Name"].ToString() + ",";

                //        }
                //        Query += "@" + dt.Rows[dt.Rows.Count - 1]["Column_Name"].ToString() + "";

                //        Query += " )";
                //        com.CommandText = Query;

                //        for (int k = 1; k < dt.Rows.Count; k++)
                //        {
                //            string DF_value = "";
                //            string Dat_Type = dt.Rows[k]["Data_Type"].ToString().ToUpper();

                //            if (Dat_Type.Equals("VARCHAR") || Dat_Type.Equals("NVARCHAR") || Dat_Type.Equals("CHAR") || Dat_Type.Equals("NCHAR"))
                //            {
                //                DF_value = "";
                //            }
                //            else if (Dat_Type.Equals("DECIMAL") || Dat_Type.Equals("FLOAT") || Dat_Type.Equals("NUMERIC"))
                //            {
                //                DF_value = "0";
                //            }
                //            else
                //                DF_value = "";

                //            string Column = dt.Rows[k]["Column_Name"].ToString().ToLower();

                //            if (Column.Equals("created_date"))
                //            {
                //                com.Parameters.Add("@" + dt.Rows[k]["Column_Name"].ToString(), SqlDbType.VarChar).Value = GITCONTROL.GitClass.getdate();
                //            }
                //            else if (Column.Equals("status"))
                //            {
                //                com.Parameters.Add("@" + dt.Rows[k]["Column_Name"].ToString(), SqlDbType.VarChar).Value = "A";
                //            }
                //            else if (Column.Equals("purchase_no"))
                //            {
                //                com.Parameters.Add("@" + dt.Rows[k]["Column_Name"].ToString(), SqlDbType.VarChar).Value = txt_UniqNo.Text;
                //            }
                //            else if (Column.Equals("purchase_date"))
                //            {
                //                com.Parameters.Add("@" + dt.Rows[k]["Column_Name"].ToString(), SqlDbType.VarChar).Value = pur_date;
                //            }
                //            else if (Column.Equals("bill_date"))
                //            {
                //                //com.Parameters.Add("@" + dt.Rows[k]["Column_Name"].ToString(), SqlDbType.VarChar).Value = Bill_Date;
                //            }
                //            else if (Column.Equals("landing_cost"))
                //            {
                //                com.Parameters.Add("@" + dt.Rows[k]["Column_Name"].ToString(), SqlDbType.VarChar).Value = ((decimal.Parse(items[i]["Net_Amt"].ToString())) / ((decimal.Parse(items[i]["Qty"].ToString())) + (decimal.Parse(items[i]["Free"].ToString())))).ToString("0.00");
                //            }
                //            else if (Column.Equals("uni_code"))
                //            {

                //                //string Landing_Cost = (decimal.Parse(items[i]["Net_Amt"].ToString()) / ((decimal.Parse(items[i]["Qty"].ToString()))+(decimal.Parse(items[i]["Free"].ToString())))).ToString("00000.00").Replace(".","_");
                //                //com.Parameters.Add("@" + dt.Rows[k]["Column_Name"].ToString(), SqlDbType.VarChar).Value = int.Parse(items[i]["Item_ID"].ToString()).ToString("000000") + "-" + int.Parse(Ledger_ID).ToString("000000") + "-" + Landing_Cost;

                //                //string s = "";

                //                try
                //                {
                //                    s = items[i]["Uni_Code"].ToString().Trim();
                //                }
                //                catch { }
                //                if (s == "" || s.Length < 4)
                //                {
                //                    DataTable dd = dbfunction.getTable("select right(convert(Varchar,getdate(),112),6)+right('0000'+cast( isnull(max(right(Uni_code,4)),0)+1 as varchar(33)),4) from Purchase where  left(Uni_code,6)=right(convert(Varchar,getdate(),112),6)");
                //                    com.Parameters.Add("@" + dt.Rows[k]["Column_Name"].ToString(), SqlDbType.VarChar).Value = dd.Rows[0][0].ToString();

                //                }
                //                else
                //                {
                //                    com.Parameters.Add("@" + dt.Rows[k]["Column_Name"].ToString(), SqlDbType.VarChar).Value = items[i]["Uni_Code"].ToString();
                //                }
                //            }
                //            else
                //            {
                //                string Data = DF_value;
                //                try
                //                {
                //                    Data = items[i][dt.Rows[k]["Column_Name"].ToString()].ToString();
                //                }
                //                catch { }

                //                com.Parameters.Add("@" + dt.Rows[k]["Column_Name"].ToString(), SqlDbType.VarChar).Value = Data;
                //            }

                //        }


                //        //if (checkBox1.Checked == true)
                //        //{
                //        //    DataTable dd = dbFunctions.getTable("update Item_Master" + dbFunctions.Company_ID_ + " set  Suplier_Name='" + Supplier_ID.SelectedValue + "',L_Cost='" + Dgv1.Rows[i].Cells["Landing_Cost"].Value.ToString() + "',  Profit_Margin='" + Dgv1.Rows[i].Cells["Pur_Margin"].Value.ToString() + "',    GST_Per='" + Dgv1.Rows[i].Cells["GST_Per"].Value.ToString() + "' , Rate=" + Dgv1.Rows[i].Cells["Sale_Price"].Value.ToString() + " , Purchase_Rate=" + Dgv1.Rows[i].Cells["Unit_Price"].Value.ToString() + " , Wholesale_Rate=" + Dgv1.Rows[i].Cells["Wholesale_Rate"].Value.ToString() + "  where Item_Code='" + Dgv1.Rows[i].Cells["Item_Code"].Value.ToString() + "'   ");
                //        //}


                //        //try
                //        //{
                //        //    DataTable df1 = VINAPI.dbFunctions.getTable("update item_Master" + Company + " set Suplier_ID=" + Ledger_ID + ", Purchase_Rate=" + decimal.Parse(items[i]["Unit_Price"].ToString()) + " where ID=" + items[i]["Item_ID"].ToString());
                //        //}
                //        //catch { }

                //        //if (Item_Rate_Update.ToLower().Equals("true"))
                //        //{

                //        //    DataTable df = VINAPI.dbFunctions.getTable("update item_Master" + Company + " set  wholesale_Rate=" + items[i]["Wholesale_Rate"].ToString() + " , Rate=" + items[i]["Sale_Rate"].ToString() + " ,GST_Per=" + items[i]["GST_Per"].ToString() + " where ID=" + items[i]["Item_ID"].ToString());
                //        //}
                //        com.ExecuteNonQuery();
                //        com.Connection.Close();


                //    }
                //    catch (Exception ex)
                //    {
                //        Flags = false;
                //        return ex.Message;
                //    }
                //}




                //get_details();

                //if (Flags)
                //{

                //    DataTable dc1 = VINAPI.dbFunctions.getTable("select ID from Purchase" + Company + " where Purchase_No='" + Purchse_No + "'");
                //    if (dc1.Rows.Count > 0)
                //    {
                //        ID = dc1.Rows[0][0].ToString();
                //    }
                //    DataTable dop = dbFunctions.getTable("delete from DayBook" + dbFunctions.Company_ID_ + " where VOURTYPE='Purchase' and VOUR_REFNO=" + ID);


                //    string Query1 = " insert into DayBook" + dbFunctions.Company_ID_ + " (VOURTYPE,VOUR_REFNO,Vou_Order,AC_Date,Ledger_ID,Narration1,Narration2,Narration3,AC_CRAMT1,AC_DBAMT1,BILLNO,BillDate," +
                //                " Pay_Mode,Received_Bank,Cheque_No,Cheque_Date,Remarks,Nar_Type,User_ID,User_Name,Branch_ID,Created_by,Created_Date,Status) ";

                //    Query1 += " select   'Purchase' as VOURTYPE,  ID as VOUR_REFNO,2 as Vou_Order,Bill_Date as AC_Date,Ledger_ID,'Bill No '+Bill_No as Narration1,'' as Narration2, '' as Narration3,  " +
                //      " Net_Amt as AC_CRAMT1,0  as AC_DBAMT1, Bill_No as BILLNO,Bill_Date as BillDate, " +
                //      " Pay_Mode as  Pay_Mode," + dbFunctions.Cash_ID + ",Cheque_No,Cheque_Date,Remarks,'Payment' as  Nar_Type,0 as User_ID,Created_by as User_Name,0 as Branch_ID,Created_by,Created_Date,Status  " +
                //      " from  Purchase" + dbFunctions.Company_ID_ + " where  ID= " + ID;


                //    Query1 += " union all select   'Purchase' as VOURTYPE,  ID as VOUR_REFNO,2 as Vou_Order,Bill_Date as AC_Date,Ledger_ID,'Bill No '+Bill_No as Narration1,'' as Narration2, '' as Narration3,  " +
                //       " 0 as AC_CRAMT1,Paid_Amt  as AC_DBAMT1, Bill_No as BILLNO,Bill_Date as BillDate, " +
                //       "  Pay_Mode," + dbFunctions.Cash_ID + ",Cheque_No,Cheque_Date,Remarks,'Payment' as  Nar_Type,0 as User_ID,Created_by as User_Name,0 as Branch_ID,Created_by,Created_Date,Status  " +
                //       " from  Purchase" + dbFunctions.Company_ID_ + " where  isnull(Paid_Amt,0)>0 and  ID= " + ID;

                //    Query1 += " union all  select   'Purchase' as VOURTYPE,  ID as VOUR_REFNO,2 as Vou_Order,Bill_Date as AC_Date,Received_Bank,'Paid to '+dbo.get_ledger_Name" + dbFunctions.Company_ID_ + "(Ledger_ID) as Narration1,'' as Narration2, '' as Narration3,  " +
                //     " Paid_Amt as AC_CRAMT1,0  as AC_DBAMT1, Bill_No as BILLNO,Bill_Date as BillDate, " +
                //     "  Pay_Mode," + dbFunctions.Cash_ID + ",Cheque_No,Cheque_Date,Remarks,'Payment' as  Nar_Type,0 as User_ID,Created_by as User_Name,0 as Branch_ID,Created_by,Created_Date,Status  " +
                //     " from  Purchase" + dbFunctions.Company_ID_ + " where isnull(Paid_Amt,0)>0 and  ID= " + ID;

                //    dop = dbFunctions.getTable(Query1);

                //    dt = VINAPI.dbFunctions.getTable("delete from Stock_Liability" + Company + " where Voucher_No='" + Purchse_No + "' and Vour_Type='Purchase'");


                //    // Item Wise Qty Update
                //    Query = "insert into Stock_Liability" + Company +
                //          " (Uni_Code,Vour_Type, Vour_RefNo, Order_No, Voucher_No, Voucher_Date, Item_ID, Inward_Qty, Outward_Qty, Rate, Amount, Credit_Amt, Debit_Amt, Created_by, Created_Date, [Status], Barcode ) " +
                //                 " select Uni_Code," +
                //                 "'purchase'," +
                //                 "ID," +
                //                 "3," +
                //                 " Purchase_No, " +
                //                 "Purchase_Date," +
                //                 "[Item_ID]," +
                //                 "Qty+Free AS INWARD_QTY, " +
                //                 "0  as Out_Qty, " +
                //                 "[Unit_Price] AS RATE," +
                //                 "[Unit_Price]*Qty AS AMOUNT, " +
                //                 "[Unit_Price]*Qty  AS CRAMOUNT," +
                //                 "0 AS DEBIT_AMT," +
                //                 "CREATED_BY,   " +
                //                 "CREATED_DATE, " +
                //                 "STATUS ,Item_Code  " +
                //                 " from  " +
                //                 " Purchase_details" + Company +
                //                 " where Purchase_No= '" + Purchse_No + "'";

                //    if (Purchase_Status.Text.ToLower().Equals("received"))
                //    {
                //        DataTable dd = VINAPI.dbFunctions.getTable(Query);
                //    }

                //    Acc_Data.Accounts_Update(VINAPI.Acc_Data.G_Type_Purchase, ID, Company, "Purchase");

                //}



                return "True";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message + " " + errormsg);
                return ex.Message;
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            ins_irn();
            //DataTable dt = dbfunction.getTable("select * from godown_master where GM_Status='A'");
            //if (dt.Rows.Count == 1)
            //{
            //    dbfunction.getTable("delete from stock_table where stk_uniqid='" + txt_UniqNo.Text + "' and stk_tstatus='P'");
            //    fetch_TProduct();
            //    move_stock();
            //}
            //update_Freight_Disc();
            //new_bill();
        }

        public void print_pdf()
        {
            try
            {

                DataTable ReportData = new DataTable();
                ReportDocument oRpt = new ReportDocument();
                try
                {
                    ReportData = dbfunction.getTable("Pr_fetch_purchase_billprint '" + txt_UniqNo.Text + "'");
                }
                catch
                {
                }
                if (cmb_printtype.Text == "A4")
                {
                    oRpt = new Genuine_WS.Purchase.Purchase_rpt();
                }
                if (cmb_printtype.Text == "A5")
                {
                    oRpt = new Genuine_WS.Sales.BillFormat_A5_2();
                }
                try
                {
                    //int amount = int.Parse(decimal.Parse(txt_NetAmt.Text).ToString("0"));
                    //oRpt.DataDefinition.FormulaFields["amount_words"].Text = "'" + NumbersToWords(amount) + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Name"].Text = "'" + ReportData.Rows[0]["BranchName"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Phone"].Text = "'" + ReportData.Rows[0]["BPhone1"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Addr"].Text = "'" + ReportData.Rows[0]["BAddress1"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Addr2"].Text = "'" + ReportData.Rows[0]["BAddress2"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_GSTIN"].Text = "'" + ReportData.Rows[0]["BGSTNo"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch_Email"].Text = "'" + ReportData.Rows[0]["BEmail"].ToString() + "'";
                    //oRpt.DataDefinition.FormulaFields["Branch_License"].Text = "'" + ReportData.Rows[0]["BTerms2"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["bank"].Text = "'" + ReportData.Rows[0]["BBank"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["accno"].Text = "'" + ReportData.Rows[0]["BAccNo"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["ifsc"].Text = "'" + ReportData.Rows[0]["BIFSC"].ToString() + "'";
                    oRpt.DataDefinition.FormulaFields["Branch"].Text = "'" + ReportData.Rows[0]["BBranch"].ToString() + "'";
                }
                catch { }

                try
                {
                    //oRpt.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperA4;
                    //oRpt.PrintOptions.ApplyPageMargins(new CrystalDecisions.Shared.PageMargins(10,1,0,0));
                    ExportOptions exportOpts = new ExportOptions();
                    DiskFileDestinationOptions diskOpts = new DiskFileDestinationOptions();

                    oRpt.Database.Tables[0].SetDataSource(ReportData);
                    ExportOptions CrExportOptions = default(ExportOptions);
                    DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
                    PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
                    //CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(System.Configuration.ConfigurationSettings.AppSettings["Filepath"].ToString(), "'" + txt_InvoiceNo.Text + "'.pdf");
                    //DataTable drpl = dbfunction.getTable("select replace('" + ReportData.Rows[0]["BillName"].ToString() + "','/','-')");
                    string billname = (ReportData.Rows[0]["BillName"].ToString()).Replace("/", "-");
                    if (accid == 1)
                    {
                        CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(System.Configuration.ConfigurationSettings.AppSettings["FileSavePath_GST"].ToString(), "'" + billname.ToString() + "'.pdf");
                    }
                    else
                    {
                        CrDiskFileDestinationOptions.DiskFileName = System.IO.Path.Combine(System.Configuration.ConfigurationSettings.AppSettings["FileSavePath_EST"].ToString(), "'" + billname.ToString() + "'.pdf");
                    }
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

        string up_inv = "";
        string up_invdt = "";
        int up_supid = 0;

        public void new_bill()
        {
            try
            {
                pur_accounts = 0;
                str = 0;
                dbfunction.load_purprod(dbfunction.Branch, "", "1");
                prod = true;
                inc_date.Value = DateTime.Parse(DateTime.Now.ToString());
                dateTimePicker1.Value = DateTime.Parse(DateTime.Now.ToString());
                dateTimePicker1.Enabled = true;
                cmb_pono.Enabled = true;
                cmb_name.Text = "Cash";
                supid = 0;
                txt_InvoiceNo.Text = "";
                txt_UniqNo.Text = "";
                Dgv1.Rows.Clear();
                //Dgv1.AllowUserToAddRows = true; 
                //fetch_oldrecord();
                //fetch_record();
                clear_bill();
                update_po = "";
                fetch_paymode();
                cmb_Branch.Focus();
                DGV_Customer.Visible = false;
            }
            catch { }
        }

        public void clear_bill()
        {
            load_prod();
            //cmb_name.Focus();
            up_inv = "";
            up_invdt = "";
            up_supid = 0;
            cmb_Branch.Focus();
            pur_bfreight.Text = "0";
            pur_disper.Text = "0";
            pur_disrs.Text = "0";
            pur_tcsper.Text = "0";
            pur_tcsrs.Text = "0";
            pur_ainsurance.Text = "0";
            pur_binsurance.Text = "0";
            pur_atransport.Text = "0";
            pur_btransport.Text = "0";
            pur_commission.Text = "0";
            pur_afreight.Text = "0";
            pur_disrs.Text = "0";
            pur_disper.Text = "0";
            pur_remarks.Text = "";
            //cmb_Payment.Text = "";
            pur_transport.Text = "";
            //cmb_Payment.Text = "Credit";
            pur_card.Text = "0.00";
            txt_OB.Text = "0.00";
            txt_NetAmt.Text = "0.00";
            txt_Bal.Text = "0.00";
            txt_BillOb.Text = "0.00";
            pur_cash.Text = "0.00";
            //if (dbfunction.Branch == "0")
            {
                cmb_Branch.Enabled = true;
            }
            cmb_name.Enabled = true;
            cmb_GoDown.Enabled = true;
            inc_date.Enabled = true;
            txt_InvoiceNo.Enabled = true;
            fetch_uniqueno();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            cmb_branch_rpt.Text = cmb_Branch.Text;
            fetch_report();
            tabControl1.SelectedIndex = 1;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            fetch_report();
        }

        public void fetch_report()
        {
            try
            {
                //DataTable dt = new DataTable();
                //if (accid.ToString() == "1")
                //{
                //    connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
                //}
                //if (accid.ToString() == "2")
                //{
                //    connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr1"];
                //}
                //SqlConnection con = new SqlConnection(connectionstring);
                //SqlCommand cmd = new SqlCommand("Pr_fetch_Purchase_InvoiceWise '" + Fdate.Value.ToString("yyyyMMdd") + "','" + Tdate.Value.ToString("yyyyMMdd") + "','" + cmb_branch_rpt.SelectedValue.ToString() + "','1'", con);
                DataTable dt = dbfunction.getTable("Pr_fetch_Purchase_InvoiceWise '" + Fdate.Value.ToString("yyyyMMdd") + "','" + Tdate.Value.ToString("yyyyMMdd") + "','" + cmb_branch_rpt.SelectedValue.ToString() + "','" + accid.ToString() + "'");
                dbfunction.Query_Label = "Pr_fetch_Purchase_InvoiceWise";
                //cmd.Connection.Open();
                //SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                //sqlDA.Fill(dt);
                //cmd.Connection.Close();
            
                dataGridView2.DataSource = dt;
                //dbfunction.DGVStyle(dataGridView2, "2", "");
                dataGridView2.Columns["Supid"].Visible = false;
                dataGridView2.Columns["Status"].Visible = false;
                dataGridView2.Columns["Freight"].Visible = false;
                dataGridView2.Columns["ODisc"].Visible = false;
                dataGridView2.Columns["CessAmount"].Visible = false;
                dataGridView2.Columns["Qty"].Visible = false;
                dataGridView2.Columns["Dis"].Visible = false;
                dataGridView2.Columns[1].Visible = false;
                dataGridView2.Columns["InvoiceNo"].Width = 100;
                dataGridView2.Columns["Supplier"].Width = 200;
                dataGridView2.Columns[0].Width = 50;
                dataGridView2.Columns[1].Width = 50;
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
                decimal tot_Disc = 0m;
                decimal tot_Taxable = 0m;
                decimal tot_GST = 0m;
                
                for (int i = 0; i < dataGridView2.Rows.Count; i++)
                {
                    tot += decimal.Parse(dataGridView2.Rows[i].Cells["Net"].Value.ToString());
                    tot_qty += decimal.Parse(dataGridView2.Rows[i].Cells["Qty"].Value.ToString());
                    tot_Disc += decimal.Parse(dataGridView2.Rows[i].Cells["Dis"].Value.ToString());
                    tot_Taxable += decimal.Parse(dataGridView2.Rows[i].Cells["Amount"].Value.ToString());
                    tot_GST += decimal.Parse(dataGridView2.Rows[i].Cells["CGST"].Value.ToString()) + decimal.Parse(dataGridView2.Rows[i].Cells["CGST"].Value.ToString()) + decimal.Parse(dataGridView2.Rows[i].Cells["IGST"].Value.ToString());
                }
                txt_totAmt.Text = tot.ToString("0.00");
                txt_totDisc.Text = tot_Disc.ToString("0.00");
                txt_totQty.Text = tot_qty.ToString("0.00");
                txt_totTaxable.Text = tot_Taxable.ToString("0.00");
                txt_totGST.Text = tot_GST.ToString("0.00");
                txt_totBills.Text = (dataGridView2.Rows.Count).ToString("0");
            }
            catch { }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    if (prev_editstatus != "Edit")
                    {
                        if ((DateTime.Now.ToString("yyyyMMdd")) != DateTime.Parse(dataGridView2.Rows[e.RowIndex].Cells["CreateDate"].Value.ToString()).ToString("yyyyMMdd"))
                        {
                            MessageBox.Show("Sorry you dont Have Permission to Edit Previous Bills", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            return;
                        }
                    }
                    update_po = "";
                    Dgv1.Rows.Clear();
                    //Dgv1.AllowUserToAddRows = true;
                    txt_UniqNo.Text = dataGridView2.Rows[e.RowIndex].Cells["UniqueNo"].Value.ToString();
                    dold_detail = dbfunction.getTable("select salqty,isnull(cus_name,'Cash Purchase') as cus_name,convert(varchar,pur_podate,112) as pur_podate,* from Purchase left outer join Product_Master on pm_id=pur_prodid left outer join customer_master on cus_id=pur_suppid "+
                        "left outer join godown_master on gm_id=pur_godown left outer join (select convert(decimal(18,2),isnull(sum((STK_QtyOUT/STK_PQtyOut)),0)) as salqty,stk_barcode from Stock_Table group by stk_barcode) as x on stk_barcode=pur_barcode where pur_uniqueno='" + 
                        txt_UniqNo.Text + "' order by pur_id asc");
                    Pur_SCode = dold_detail.Rows[0]["cus_scode"].ToString();
                    try
                    {
                        cmb_accounts.SelectedValue =int.Parse(dold_detail.Rows[0]["pur_accounts"].ToString());
                        pur_accounts = int.Parse(dold_detail.Rows[0]["pur_accounts"].ToString());
                    }
                    catch { }
                    if (Pur_SCode == "")
                    {
                        Pur_SCode = Pur_BCode;
                    }
                    cmb_name.Text = dold_detail.Rows[0]["cus_name"].ToString();
                    pur_gstin = dold_detail.Rows[0]["cus_gstin"].ToString();
                    try
                    {
                        cmb_pono.Text = dold_detail.Rows[0]["pur_pono"].ToString();
                        cmb_pono.ValueMember = dold_detail.Rows[0]["pur_podate"].ToString();
                    }
                    catch { }
                        add_data2grid();
                    cmb_Branch.Text = cmb_branch_rpt.Text;
                    fetch_oldrecord();
                    calc_tot();
                    tabControl1.SelectedIndex = 1;
                    DGV_Customer.Visible = false;

                    if (cmb_GoDown.Text == "")
                    {
                        fetch_godown();
                    }
                }
                if (e.ColumnIndex == 1)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Delete Purchase bill Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                    }
                }
            }
            catch { }
        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            { 
                  DataTable dt = dbfunction.getTable("select * from sales where sal_purid='" + Dgv1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                  if (dt.Rows.Count == 0)
                  {
                      dbfunction.getTable("pr_update_purchase '" + Dgv1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "','" + 
                          Dgv1.Rows[e.RowIndex].Cells["Qty"].Value.ToString() + "','" + Dgv1.Rows[e.RowIndex].Cells["Rate"].Value.ToString() + "','" + 
                          Dgv1.Rows[e.RowIndex].Cells["Disc%"].Value.ToString() + "','" + Dgv1.Rows[e.RowIndex].Cells["Pro.Disc%"].Value.ToString() + "','"+
                          Dgv1.Rows[e.RowIndex].Cells["MRP"].Value.ToString() + "','" + Dgv1.Rows[e.RowIndex].Cells["SalesRate"].Value.ToString() + "','" +
                          Dgv1.Rows[e.RowIndex].Cells["Code"].Value.ToString() + "','" + Dgv1.Rows[e.RowIndex].Cells["SerialNo"].Value.ToString() + "'");
                      dbfunction.Query_Label = "pr_update_purchase";

                      fetch_record();
                  }
                  else
                  {
                      MessageBox.Show("Sorry you Dont Have Permission to Edit/Delete, Bcoz the Product is Already Started Sales", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                  }
            }
            catch { }
        }

        private void cmb_Sup_Rpt_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmb_Sup_Rpt.Text == "")
                {
                    (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                else
                {
                    (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = "Supplier Like '" + cmb_Sup_Rpt.Text + "%'";
                }
                calc_report();
            }
            catch { }
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            if (txt_Search.Text == "")
            {
                (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = "";
            }
            else
            {
                (dataGridView2.DataSource as DataTable).DefaultView.RowFilter = "Supplier Like '" + txt_Search.Text + "%' OR InvoiceNo  Like '" + txt_Search.Text + "%'";
            }
            calc_report();
        }

        private void cmb_branch_rpt_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_report();
        }

        private void txt_Qty_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //txt_Rate.Focus();
            }
        }

        private void txt_Freight_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Enter)
            //{
            //    try
            //    {
            //        txt_Freight.Text = (decimal.Parse(txt_Freight.Text) * decimal.Parse(lbl_Freight.Text) / 100).ToString("0.00");
            //    }
            //    catch { }
            //}
        }

        private void txt_Disc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //try
                //{
                //    txt_Disc.Text = (decimal.Parse(txt_Disc.Text) * decimal.Parse(lbl_Freight.Text) / 100).ToString("0.00");
                //}
                //catch { }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
            fetch_report();
            //this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void cmb_name_Leave(object sender, EventArgs e)
        {
            //fetch_product();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }

        private void txt_Rate_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        public static bool prod=true;
        private void txt_Product_Enter(object sender, EventArgs e)
        {
            //if (prod == true)
            //{
            //    fetch_product();
            //    prod = false;
            //}
        }

        public void load_prod()
        {
            dbfunction.load_purprod(dbfunction.Branch, cmb_pono.Text, accid.ToString());
            fetch_product();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == false)
            {
                cmb_Branch.Enabled = false;
                txt_InvoiceNo.Enabled = false;
                inc_date.Enabled = false;
                dateTimePicker1.Enabled = false;
                cmb_pono.Enabled = false;
                cmb_name.Enabled = false;
            }
            else
            {
                //cmb_Branch.Enabled = true;
                txt_InvoiceNo.Enabled = true;
                inc_date.Enabled = true;
                dateTimePicker1.Enabled = true;
                cmb_pono.Enabled = true;
                cmb_name.Enabled = true;
            }
        }

        private void txt_Discper_Leave(object sender, EventArgs e)
        {
            if (pur_disrs.Text == "")
            {
                pur_disrs.Text = "0";
            }
            if (pur_disper.Text == "")
            {
                pur_disper.Text = "0";
            }
            if (pur_afreight.Text == "")
            {
                pur_afreight.Text = "0";
            }
            if (pur_bfreight.Text == "")
            {
                pur_bfreight.Text = "0";
            }
                
        }

        private void txt_Discper2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                insert(txt_Qty.Text,"Qty");
            }
        }

        private void txt_Code_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_InvoiceNo_Leave(object sender, EventArgs e)
        {
            try
            {
                //if (Dgv1.Rows.Count > 0)
                //{
                //    DialogResult Dr = MessageBox.Show("Are you sure want to Edit Billno, Press Yes", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                //    if (Dr == DialogResult.Yes)
                //    {
                //        return;
                //    }
                //}
                //{
                //    Dgv1.Rows.Clear();
                //    //Dgv1.AllowUserToAddRows = true; 
                //    dold_detail = dbfunction.getTable("pr_fetch_old_uniqueNo '" + supid.ToString() + "','" + txt_InvoiceNo.Text + "','" + cmb_Branch.SelectedValue.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + accid.ToString() + "'");
                //    txt_UniqNo.Text = dold_detail.Rows[0]["Pur_Uniqueno"].ToString();
                //    add_data2grid();
                //    fetch_oldrecord();
                //    fetch_record();
                //    update_po = "";
                //}
            }
            catch { }
        }

        public DataTable dold_detail = new DataTable();
        public void add_data2grid()
        {
            try
            {
                str = 0;
                for (int i = 0; i < dold_detail.Rows.Count; i++)
                {
                    decimal qty = 0m;
                    decimal rate = 0m;
                    decimal disper = 0m;
                    decimal discrs = 0m;
                    decimal taxable = 0m;
                    decimal total = 0m;
                    decimal tot_amount = 0m;
                    decimal tot_disc = 0m;
                    decimal tot_gst = 0m;
                    decimal tot_cess = 0m;
                    try
                    {
                        qty = decimal.Parse(dold_detail.Rows[i]["pur_qty"].ToString());
                    }
                    catch { }
                    try
                    {
                        rate = decimal.Parse(dold_detail.Rows[i]["pur_rate"].ToString());
                    }
                    catch { }
                    try
                    {
                        tot_amount = (qty * rate);
                    }
                    catch { }
                    try
                    {
                        disper = decimal.Parse(dold_detail.Rows[i]["pur_discper"].ToString());
                    }
                    catch { }
                    try
                    {
                        discrs = decimal.Parse(dold_detail.Rows[i]["pur_discamt"].ToString());
                    }
                    catch { }
                    try
                    {
                        tot_disc = ((tot_amount * ((disper) / 100)) + discrs);
                    }
                    catch { }
                    taxable = (tot_amount - tot_disc);
                    tot_gst = ((taxable * decimal.Parse(dold_detail.Rows[i]["pur_gst"].ToString())) / 100);
                    tot_cess = ((taxable * decimal.Parse(dold_detail.Rows[i]["pur_cess"].ToString())) / 100);
                    total = (taxable + tot_gst + tot_cess);

                    Dgv1.Rows.Add();
                    Dgv1["SNo", str].Value = str + 1;
                    Dgv1["pur_prodid", str].Value = dold_detail.Rows[i]["pur_prodid"].ToString();
                    Dgv1["pur_id", str].Value = 0;
                    Dgv1["pur_product", str].Value = dold_detail.Rows[i]["pm_name"].ToString();
                    Dgv1["pur_size", str].Value = dold_detail.Rows[i]["pur_size"].ToString();
                    Dgv1["pur_qty", str].Value = dold_detail.Rows[i]["pur_qty"].ToString();
                    Dgv1["pur_rate", str].Value = decimal.Parse(dold_detail.Rows[i]["pur_rate"].ToString()).ToString("0.00");
                    Dgv1["pur_mrp", str].Value = dold_detail.Rows[i]["pur_mrp"].ToString();
                    Dgv1["pur_amount", str].Value = tot_amount.ToString("0.00");
                    Dgv1["pur_discper", str].Value = decimal.Parse(dold_detail.Rows[i]["pur_discper"].ToString()).ToString("0.00");
                    Dgv1["pur_discamt", str].Value = decimal.Parse(dold_detail.Rows[i]["pur_discamt"].ToString()).ToString("0.00");
                    Dgv1["Pur_taxable", str].Value = taxable.ToString("0.00");
                    Dgv1["pur_gst", str].Value = dold_detail.Rows[i]["pur_gst"].ToString();
                    Dgv1["pur_cess", str].Value = dold_detail.Rows[i]["pur_cess"].ToString();
                    Dgv1["pur_srate", str].Value = dold_detail.Rows[i]["pur_srate"].ToString();
                    Dgv1["pur_serialno", str].Value = dold_detail.Rows[i]["pur_serialno"].ToString();
                    if (decimal.Parse(dold_detail.Rows[i]["pur_rate"].ToString()) != 0)
                    {
                        Dgv1["pur_netrate", str].Value = (total / decimal.Parse(dold_detail.Rows[i]["pur_qty"].ToString())).ToString("0.00");
                    }
                    else
                    {
                        Dgv1["pur_netrate", str].Value = "0.00";
                    }
                    Dgv1["pur_total", str].Value = total.ToString("0.00");
                    Dgv1["pur_barcode", str].Value = dold_detail.Rows[i]["pur_barcode"].ToString();
                    Dgv1["pur_code", str].Value = dold_detail.Rows[i]["pur_code"].ToString();
                    Dgv1["pur_pcqty", str].Value = dold_detail.Rows[i]["pur_pcqty"].ToString();
                    Dgv1["pur_disc", str].Value = tot_disc.ToString();
                    Dgv1["pur_gstrs", str].Value = tot_gst.ToString("0.00");
                    Dgv1["pur_cessrs", str].Value = tot_cess.ToString("0.00");
                    Dgv1["pur_pono", str].Value = dold_detail.Rows[i]["pur_pono"].ToString();
                    Dgv1["pur_podate", str].Value = dold_detail.Rows[i]["pur_podate"].ToString();
                    Dgv1["pur_poid", str].Value = dold_detail.Rows[i]["pur_poid"].ToString();
                    Dgv1["pur_godown", str].Value = dold_detail.Rows[i]["pur_godown"].ToString();
                    Dgv1["pur_gdname", str].Value = dold_detail.Rows[i]["GM_Name"].ToString();
                    Dgv1["sal_qty", str].Value = dold_detail.Rows[i]["salqty"].ToString();
                    Dgv1["pur_del", str].Value = "Del";
                    str = str + 1;
                }
                calc_tot();
            }
            catch { }
        }


        public void fetch_customer(string Status)
        {
            try
            {
                DataTable dt = new DataTable();
                if (Status == "D")
                {
                    dt = dbfunction.dt_party;
                }
                else
                {
                    dt = dbfunction.dt_party.Select("payStatus='" + Status.ToString() + "' or paystatus='B'").CopyToDataTable(); //dbfunction.getTable("pr_fetch_partyname_sales_combo '" + Status.ToString() + "','" + dbfunction.cusBranch + "','" + cmb_Route.Text + "'");
                }
                DGV_Customer.DataSource = dt;
                //dbfunction.DGVStyle(DGV_Customer, "2");
                DGV_Customer.Columns["ID"].Visible = false;
                DGV_Customer.Columns["Disc"].Visible = false;
                DGV_Customer.Columns["PType"].Visible = false;
                DGV_Customer.Columns["State"].Visible = false;
                DGV_Customer.Columns["PayStatus"].Visible = false;
                DGV_Customer.Columns["LedgerCode"].Visible = false;
                DGV_Customer.Columns["S.Code"].Visible = false;
                DGV_Customer.Columns["Status"].Visible = false;
                //DGV_Customer.Columns["OB"].Visible = false;
                DGV_Customer.Columns["Addr.Line1"].Visible = false;
                DGV_Customer.Columns["Addr.Line2"].Visible = false;
                DGV_Customer.Columns["GSTIN"].Visible = false;
                DGV_Customer.Columns["RouteName"].Visible = false;
                DGV_Customer.Columns["Pincode"].Visible = false;
                //DGV_Customer.Columns["Party"].Width = 300;
                
                //DataTable dt = dbfunction.getTable("pr_fetch_partyname 'P','" + dbfunction.cusBranch + "'");
                //DGV_Customer.DataSource = dt;
                //dbfunction.DGVStyle(DGV_Customer, "2");
                //DGV_Customer.Columns["Party"].Width = 300;
                //DGV_Customer.Columns["ID"].Visible = false;
                //DGV_Customer.Columns["Disc"].Visible = false;
                //DGV_Customer.Columns["PType"].Visible = false;
                //DGV_Customer.Columns["State"].Visible = false;
                //DGV_Customer.Columns["OB"].Visible = false;
                //DGV_Customer.Columns["RouteName"].Visible = false;
            }
            catch { }
        }

        private void cmb_name_TextChanged(object sender, EventArgs e)
        {
            try
            {
                fetch_customer("P");
                if (cmb_name.Text == "" || cmb_name.Text == "+" || cmb_name.Text == "-")
                {
                    //panel4.Visible = true;
                    (DGV_Customer.DataSource as DataTable).DefaultView.RowFilter = "Party like '@'";
                    DGV_Customer.Visible = false;
                }
                else
                {
                    DGV_Customer.Visible = true;
                    DGV_Customer.BringToFront();
                    (DGV_Customer.DataSource as DataTable).DefaultView.RowFilter = "Party like '%" + cmb_name.Text + "%' or ContactNo like '" + cmb_name.Text + "%'";
                }
            }
            catch { }
        }

        public void fetch_ob()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_party_ob '" + supid.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "'");
                txt_OB.Text = dt.Rows[0][0].ToString();
                calc_bal();
            }
            catch { }
        }

        public void calc_bal()
        {
            try
            {
                decimal bill = 0m;
                try
                {
                    bill = decimal.Parse(txt_NetAmt.Text);
                }
                catch { }
                decimal ob = 0m;
                try
                {
                    ob = decimal.Parse(txt_OB.Text);
                }
                catch { }
                txt_BillOb.Text = (bill + ob).ToString("0.00");
                paid();
            }
            catch { }
        }

        public void get_party()
        {
            try
            {
               {
                    if ((DGV_Customer.Rows.Count) > 0)
                    {
                        try
                        {
                            supid = int.Parse(DGV_Customer.SelectedRows[0].Cells["ID"].Value.ToString());
                            Pur_SCode = DGV_Customer.SelectedRows[0].Cells["S.Code"].Value.ToString();
                            pur_gstin = DGV_Customer.SelectedRows[0].Cells["GSTIN"].Value.ToString();
                            cmb_name.Text = DGV_Customer.SelectedRows[0].Cells["Party"].Value.ToString();
                            fetch_ob();
                            fetch_pono();
                            pur_paymode.Text = "CREDIT";
                        }
                        catch { }
                    }
                    else
                    {
                        cmb_name.Text = "Cash";
                        supid = 0;
                        pur_paymode.Text = "CASH";
                        txt_Product.Focus();
                        //MessageBox.Show("Enter Valid Supplier Name Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    }
                    if (Pur_SCode == "")
                    {
                        Pur_SCode = Pur_BCode;
                    }
                    DGV_Customer.Visible = false;
                    load_prod();
                }
            }
            catch (Exception xe)
            {
                //Get_Cust();
            }
        }

        int supid = 0;
        private void cmb_name_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
               
            }
            catch { }

            if (e.KeyCode == Keys.Enter)
            {
                if (cmb_name.Text != "")
                {
                    get_party();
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
        }

        public void fetch_pono()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select distinct so_uniqno,convert(varchar,so_date,112) as odt from Purchase_Order where so_status='A' and so_qty>isnull(so_purqty,0) and so_cus_id='" +
                    supid.ToString() + "' and so_company='" + cmb_Branch.SelectedValue.ToString() + "'");
                cmb_pono.DataSource = dt;
                cmb_pono.DisplayMember = "so_uniqno";
                cmb_pono.ValueMember = "odt";
                cmb_pono.SelectedIndex = -1;
            }
            catch { }
        }

        private void cmb_Branch_SelectedIndexChanged(object sender, EventArgs e)
        {
            load_prod();
            fetch_godown();
        }

        string Pur_SCode = "";
        string Pur_BCode = "";
        private void cmb_Branch_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {

                DataTable dt = dbfunction.dt_subbranch.Select("branch_id='" + cmb_Branch.SelectedValue.ToString() + "'").CopyToDataTable();
                Pur_BCode = dt.Rows[0]["branch_statecode"].ToString();


                fetch_uniqueno();
                fetch_godown();
                //if (dbfunction.Branch != "0")
                //{
                //    branchid = int.Parse(cmb_Branch.SelectedValue.ToString());
                //}
                //DataTable dt = dbfunction.getTable("select * from branch_master where branch_id='" + cmb_Branch.SelectedValue.ToString() + "'");
                //if (dbfunction.dt_subbranch.Rows[0]["Branch_PurVal"].ToString() == "Incl.Tax")
                //{
                //    radio_Incl.Checked = true;
                //}
                ////if (dt.Rows[0]["Branch_PurVal"].ToString() == "Excl.Tax")
                //else
                //{
                //    radio_Excl.Checked = true;
                //}
            }
            catch { }
        }

        private void button8_Click(object sender, EventArgs e)
        {
                tabControl1.SelectedIndex = 2;
                fetch_stransfer(); 
                fetch_TProduct();
        }
        public void fetch_TProduct()
        {
                try
                {
                    DataTable dt = dbfunction.getTable("Pr_fetch_Purchase_ST_Products  '" + supid.ToString() + "','" + txt_InvoiceNo.Text + "','" + cmb_Branch.SelectedValue.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + accid.ToString() + "'");
                dbfunction.Query_Label = "Pr_fetch_Purchase_ST_Products";
                dataGridView3.DataSource = dt;
                dataGridView3.Columns["ID"].Visible = false;
                dataGridView3.Columns["ProdID"].Visible = false;
            }
            catch { }
        }

        private void textBox1_TextChanged_2(object sender, EventArgs e)
        {
            try
            {
                if (txt_TProduct.Text == "")
                {
                    (dataGridView3.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                else
                {
                    (dataGridView3.DataSource as DataTable).DefaultView.RowFilter = "Product like '"+txt_TProduct.Text+"%'";
                }
            }
            catch { }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            ins_stransfer();
            tclear();
        }

        public void tclear()
        {
            fetch_stransfer();
            fetch_TProduct();
            tpurid = 0;
            tprodid = 0;
            txt_TQty.Text = "";
            txt_TStock.Text = "";
            txt_TProduct.Text = "";
            txt_TProduct.Focus();
        }
        public void ins_stransfer()
        {
            try
            {
                //dbfunction.getTable("pr_insert_stock_transfer '" + tprodid.ToString() + "','" + txt_TQty.Text + "','" + inc_date.Value.ToString("yyyyMMdd")
                //    + "','" + cmb_Branch.SelectedValue.ToString() + "','" + cmb_TGodown.SelectedValue.ToString() + "','" + dbfunction.userid + "','" + tpurid.ToString() + "'");
                if (tprodid == 0)
                {
                    return;
                }
                dbfunction.getTable("pr_insert_stock_table 0,'" + tprodid.ToString() + "','" + tpurid.ToString() + "','" + tpurid.ToString() + "','P','" +
                    txt_TQty.Text + "','" + tpcs.ToString() + "',0,1,'" + inc_date.Value.ToString("yyyyMMdd")
                    + "','" + cmb_TGodown.SelectedValue.ToString() + "','" + trate.ToString() + "','" + dbfunction.userid + "','" + dbfunction.Acc_ID
                    + "','" + cmb_Branch.SelectedValue.ToString() + "','" + supid.ToString() + "','" + txt_InvoiceNo.Text + "',0,'" + tmrp.ToString()
                    + "','" + txt_UniqNo.Text + "','" + tcode + "','" + tserialno + "','" + tbarcode + "','" + tsize + "'");
            }
            catch { }
        }
        int tprodid = 0;
        int tpurid = 0;
        decimal trate = 0m;
        public void fetch_stransfer()
        {
            try
            {
                if (supid > 0)
                {
                    DataTable dt = dbfunction.getTable("pr_fetch_stock_Transfer  '" + supid.ToString() + "','" + txt_InvoiceNo.Text + "','" + cmb_Branch.SelectedValue.ToString() + "','" + inc_date.Value.ToString("yyyyMMdd") + "','" + accid.ToString() + "','" + cmb_TGodown.SelectedValue.ToString() + "'");
                    dbfunction.Query_Label = "pr_fetch_stock_Transfer";
                    dataGridView4.DataSource = dt;
                    dataGridView4.Columns["ID"].Visible = false;
                    dataGridView4.Columns[0].Width = 80;
                }
            }
            catch { }
        }

        private void txt_TProduct_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                try
                {
                    if (dataGridView3.Rows.Count >= 1)
                    {
                        dataGridView3.CurrentCell = dataGridView3.Rows[dataGridView3.SelectedRows[0].Index + 1].Cells[2];
                    }
                }
                catch (Exception ex)
                { }
            }
            if (e.KeyCode == Keys.Up)
            {
                try
                {
                    if (dataGridView3.Rows.Count >= 1)
                    {
                        dataGridView3.CurrentCell = dataGridView3.Rows[dataGridView3.SelectedRows[0].Index - 1].Cells[2];
                    }
                }
                catch (Exception ex)
                { }
            }
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    if (dataGridView3.Rows.Count > 0)
                    {
                        tprodid = int.Parse(dataGridView3.SelectedRows[0].Cells["ProdID"].Value.ToString());
                        tpurid = int.Parse(dataGridView3.SelectedRows[0].Cells["ID"].Value.ToString());
                        txt_TStock.Text = dataGridView3.SelectedRows[0].Cells["Stock"].Value.ToString();
                        trate = decimal.Parse(dataGridView3.SelectedRows[0].Cells["SalesRate"].Value.ToString());
                        txt_TProduct.Text = dataGridView3.SelectedRows[0].Cells["Product"].Value.ToString();
                    }
                }
                catch { }
            }
        }

        private void txt_TQty_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (decimal.Parse(txt_TStock.Text) < decimal.Parse(txt_TQty.Text))
                {
                    MessageBox.Show("Enter Minimum Qty of Stock", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_TQty.Text = "";
                    txt_TQty.Focus();
                }
            }
            catch { }
        }

        private void cmb_TGodown_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void cmb_TGodown_SelectedValueChanged(object sender, EventArgs e)
        {
            fetch_stransfer();
        }

        private void dataGridView4_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Delete Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("delete from stock_table where stk_id='" + dataGridView4.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        fetch_stransfer();
                        fetch_TProduct();
                    }
                }
            }
            catch { }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do You Want to Transfer All Stock List to the Go-Down, Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (result == DialogResult.Yes)
            {
                move_stock();
            }
        }

        decimal tmrp = 0m;
        decimal tpcs = 0m;
        string tbarcode = "";
        string tcode = "";
        string tserialno = "";
        string tsize = "";
        public void move_stock()
        {
            try
            {
                {
                    for (int i = 0; i < dataGridView3.Rows.Count-1; i++)
                    {
                        tprodid = int.Parse(dataGridView3.Rows[i].Cells["ProdID"].Value.ToString());
                        tpurid = int.Parse(dataGridView3.Rows[i].Cells["ID"].Value.ToString());
                        txt_TQty.Text = dataGridView3.Rows[i].Cells["Stock"].Value.ToString();
                        tpcs = decimal.Parse(dataGridView3.Rows[i].Cells["PCQty"].Value.ToString());
                        tmrp = decimal.Parse(dataGridView3.Rows[i].Cells["MRP"].Value.ToString());
                        trate = decimal.Parse(dataGridView3.Rows[i].Cells["SalesRate"].Value.ToString());
                        tbarcode = dataGridView3.Rows[i].Cells["Barcode"].Value.ToString();
                        tcode = dataGridView3.Rows[i].Cells["Code"].Value.ToString();
                        tserialno = dataGridView3.Rows[i].Cells["SerialNo"].Value.ToString();
                        tsize = dataGridView3.Rows[i].Cells["Size"].Value.ToString();
                        ins_stransfer();
                    }
                    tclear();
                }
            }
            catch { }
        }

        private void txt_Paid_TextChanged(object sender, EventArgs e)
        {
            calc_bal();
        }

        private void txt_Product_Leave(object sender, EventArgs e)
        {
            if (prod_id > 0)
            {
                pcqty = 1;
                //dgvproducts.Visible = false;
            }
        }

        //Master.ProductMaster obj_prod = new Genuine_WS.Master.ProductMaster();
        private void button12_Click(object sender, EventArgs e)
        {
            prod = true;
            dbfunction.Product_Type = "PRODUCT";
            dbfunction.Head_Label = "PRODUCT MASTER";
            Master.Product_Addition obj_prod = new Genuine_WS.Master.Product_Addition();
            obj_prod.save_fm = 1;
            obj_prod.ShowDialog();
            obj_prod.BringToFront();
            txt_Product.Focus();
        }

       private void button13_Click(object sender, EventArgs e)
        {
            try
            {
                dbfunction.Product_Type = "P";
                dbfunction.Head_Label = "SUPPLIER MASTER";
                Master.Customer_Addition obj_cus = new Genuine_WS.Master.Customer_Addition();
                obj_cus.save_fm = 1;
                obj_cus.cus_loadtype = "SUPPLIER";
                obj_cus.ShowDialog();
                if (int.Parse(dbfunction.cus_saveid) > 0)
                {
                    supid = int.Parse(dbfunction.cus_saveid);
                    DataTable dt = dbfunction.dt_fetchparty.Select("Cus_ID='" + supid.ToString() + "'").CopyToDataTable();
                    if (dt.Rows.Count > 0)
                    {
                        Pur_SCode = dt.Rows[0]["Cus_Scode"].ToString();
                        pur_gstin = dt.Rows[0]["Cus_GSTIN"].ToString();
                        cmb_name.Text = dt.Rows[0]["Cus_Name"].ToString();
                        fetch_ob();
                        if (Pur_SCode == "")
                        {
                            Pur_SCode = Pur_BCode;
                        }
                        DGV_Customer.Visible = false;

                        //cus_cellno.Text = dt.Rows[0]["Phone"].ToString();
                        //cus_Customer.Text = dt.Rows[0]["Customer"].ToString();
                        //dgvCustomer.Visible = false;
                        //cus_cellno.Focus();
                    }
                    else
                    {
                        supid = 0;
                    }
                    dbfunction.cus_saveid = "0";
                }
            }
            catch { }
            //fetch_customer();
            //try
            //{
            //    obj_cus.Size = new System.Drawing.Size(this.Width - 50, this.Height - 90);
            //    //obj_cus.Location = new Point(50, 120);
            //    obj_cus.ShowDialog();
            //    obj_cus.BringToFront();
            //}
            //catch 
            //{
            //    Master.CustomerMaster obj_cus = new Genuine_WS.Master.CustomerMaster();
            //    obj_cus.Size = new System.Drawing.Size(this.Width - 50, this.Height - 90);
            //    //obj_cus.Location = new Point(50, 120);
            //    obj_cus.ShowDialog();
            //    obj_cus.BringToFront();
            //}
        }

        private void txt_TCSPer_TextChanged(object sender, EventArgs e)
        {
            try
            {
                decimal tcs = 0m;
                try
                {
                    tcs = decimal.Parse(pur_tcsper.Text);
                }
                catch { }
                pur_tcsrs.Text = (((decimal.Parse(lbl_TaxVal.Text) + decimal.Parse(GSTAmt.Text) + decimal.Parse(lbl_SGST.Text) + decimal.Parse(lbl_IGST.Text) + decimal.Parse(CessAmt.Text)) * tcs)/100).ToString("0.00");
            }
            catch { }
        }

        private void textBox1_TextChanged_3(object sender, EventArgs e)
        {

        }

        private void Purchase_Activated(object sender, EventArgs e)
        {
            fetch_product();
        }

        private void cmb_BillType_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                accid = int.Parse(cmb_BillType.SelectedValue.ToString());
            }
            catch { }
        }

        private void txt_Paid_TextChanged_1(object sender, EventArgs e)
        {
            paid();
        }
        public void paid()
        {
            try
            {
                decimal cash = 0m;
                decimal card = 0m;
                if (pur_cash.Text == "")
                {
                    cash = 0;
                }
                else
                {
                    cash = decimal.Parse(pur_cash.Text);
                }
                if (pur_card.Text == "")
                {
                    card = 0;
                }
                else
                {
                    card = decimal.Parse(pur_card.Text);
                }
                txt_Bal.Text = (decimal.Parse(txt_BillOb.Text) - (cash + card)).ToString("0.00");
                //txt_Paid.Text = ((cash + card)).ToString("0.00");
            }
            catch { }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            bstatus = "E";
            if(txt_UniqNo.Text!="")
            {
                bstatus = "P";
            }
            fetch_bills();
        }
        string bstatus = "E";
        public void fetch_bills()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_uniquebills '" + txt_UniqNo.Text + "','" + bstatus.ToString() + "','" + cmb_BillType.SelectedValue.ToString() + "','P'");
                txt_UniqNo.Text = dt.Rows[0][0].ToString();
                fetch_oldrecord();
                fetch_record();
                DGV_Customer.Visible = false;
            }
            catch { }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            bstatus = "E";
            if (txt_UniqNo.Text != "")
            {
                bstatus = "N";
            }
            fetch_bills();
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            using (SolidBrush b = new SolidBrush(Dgv1.RowHeadersDefaultCellStyle.ForeColor))
            {
                e.Graphics.DrawString((e.RowIndex + 1).ToString(), e.InheritedRowStyle.Font, b, e.RowBounds.Location.X + 10, e.RowBounds.Location.Y + 4);
            }
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            try
            {
                DialogResult rs = MessageBox.Show("Do you want to Print Label", " Press Yes", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (rs == DialogResult.Yes)
                {
                    string text = System.IO.File.ReadAllText(@"" + dbfunction.Barcode_Label);
                    string qty = "0";
                    if (txt_Counts.Text == "")
                    {
                        qty = Math.Ceiling((decimal.Parse(Dgv1.SelectedRows[0].Cells["Qty"].Value.ToString())) / decimal.Parse(dbfunction.Barcode_Count)).ToString("0");
                    }
                    else
                    {
                        qty = Math.Ceiling((decimal.Parse(txt_Counts.Text)) / decimal.Parse(dbfunction.Barcode_Count)).ToString("0");
                    }
                    string salcode = "";
                    DataTable dt = dbfunction.getTable("SELECT right('00'+convert(varchar,FLOOR(RAND()*(9999-10+1)+10)),2),right('00'+convert(varchar,FLOOR(RAND()*(9999-10+1)+10)),2)");
                    salcode = dt.Rows[0][0].ToString() + Dgv1.SelectedRows[0].Cells["SalesRate"].Value.ToString() + dt.Rows[0][1].ToString();
                    for (int i = 0; i < int.Parse(qty.Trim()); i++)
                    {
                        string ReplaceText1 = text.Replace("SA12345", Dgv1.SelectedRows[0].Cells["Barcode"].Value.ToString());
                        string ReplaceText2 = ReplaceText1.Replace("PRODUCT", Dgv1.SelectedRows[0].Cells["Product Name"].Value.ToString());
                        string ReplaceText3 = ReplaceText2.Replace("SIZE", Dgv1.SelectedRows[0].Cells["Size"].Value.ToString());
                        string ReplaceText4 = ReplaceText3.Replace("MRP.5000.00", "MRP." + Dgv1.SelectedRows[0].Cells["MRP"].Value.ToString());
                        string ReplaceText5 = ReplaceText4.Replace("Rs.5000.00", salcode.ToString());
                        string ReplaceText6 = ReplaceText5.Replace("CODE1", Dgv1.SelectedRows[0].Cells["Code"].Value.ToString());
                        string ReplaceText7 = ReplaceText6.Replace("CODE2", Dgv1.SelectedRows[0].Cells["SerialNo"].Value.ToString());
                        RawPrinterHelper.SendStringToPrinter(cmbPrinter.Text, ReplaceText7);
                    }
                }
            }
            catch { }
        }

        private void cmb_Sticker_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmb_Sticker_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (int.Parse(cmb_Sticker.SelectedValue.ToString()) > 0)
                {
                    DataTable dt = dbfunction.getTable("select * from sticker_master where ST_ID='" + cmb_Sticker.SelectedValue.ToString() + "'");
                    dbfunction.Barcode_Count = dt.Rows[0]["ST_Counts"].ToString();
                    dbfunction.Barcode_Label = dt.Rows[0]["ST_Location"].ToString();
                }
            }
            catch { }
        }

        string coderate = "";
        private void txt_Rate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                //if (txt_Code.Text == "")
                {
                    DataTable dt=dbfunction.getTable("pr_fetch_purcode '"+txt_Rate.Text+"'");
                    txt_Code.Text = dt.Rows[0][0].ToString();
                    //int ratecode = 0;
                    //for
                    //coderate+=
                }
            }
            catch { }
        }

        decimal pcqty = 1;
        private void cmb_size_Leave(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    pcqty = decimal.Parse(cmb_size.SelectedValue.ToString());
                }
                catch { }
                txt_Rate.Text = (rate / pcqty).ToString("0.00"); 
            }
            catch { }
        }

        private void cmb_size_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txt_SNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
           
        }

        private void cmb_taxtype_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmb_size_Enter(object sender, EventArgs e)
        {
            if (prod_id == 0)
            {
                txt_Product.Focus();
            }
        }

        private void Dgv1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                del_id();
            }
        }

        public void del_id()
        {
            try
            {
                if (decimal.Parse(Dgv1.SelectedRows[0].Cells["sal_qty"].Value.ToString()) > 0)
                {
                    MessageBox.Show("Sorry Sales for Particular Item has been started", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                
                DialogResult Dr = MessageBox.Show("Are you sure want to Delete ", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                if (Dr == DialogResult.OK)
                {
                    for (int i = 0; i < Dgv1.SelectedRows.Count; i++)
                    {
                        update_po = "select " + Dgv1.SelectedRows[0].Cells["pur_poid"].Value.ToString() + " union all ";
                        Dgv1.Rows.RemoveAt(Dgv1.SelectedRows[i].Index);
                        str -= 1;
                    }
                    txt_Product.Focus();
                }
                calc_tot();
            }
            catch { }
        }

        private void txt_InvoiceNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_SNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    if (txt_SNo.Text != "")
                    {
                        insert("1","Barcode");
                        txt_Qty.Text = (decimal.Parse(txt_Qty.Text) - 1).ToString("0.00");
                        txt_Code.Focus();
                        txt_SNo.Text = "";
                        if (decimal.Parse(txt_Qty.Text) == 0)
                        {
                            clear();
                        }
                        //txt_SNo.Focus();
                    }
                }
                catch { }
            }
        }

        private void txt_SRate_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = Numeric_DecimalOnly(e.KeyChar, sender as TextBox);
        }
        private bool Numeric_DecimalOnly(char KeyChar, TextBox textBox)
        {

            bool IsHandled = false;
            if (!char.IsControl(KeyChar) && !char.IsDigit(KeyChar) && KeyChar != '.')
            {
                IsHandled = true;
            }

            // only allow one decimal point
            if (KeyChar == '.'
                && textBox.Text.IndexOf('.') > -1)
            {
                IsHandled = true;
            }
            return IsHandled;


        }

        private void button8_Click_1(object sender, EventArgs e)
        {
            try
            {
                DialogResult Dr = MessageBox.Show("Are you sure want to Delete ", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                if (Dr == DialogResult.OK)
                {
                    for (int i = 0; i < Dgv1.SelectedRows.Count; i++)
                    {
                        Dgv1.Rows.RemoveAt(Dgv1.SelectedRows[i].Index);
                        str -= 1;
                    }
                    txt_Product.Focus();
                }
                calc_tot();
            }
            catch { }
        }

        private void Dgv1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                //if (e.ColumnIndex == 4 )
                {
                    if (decimal.Parse(Dgv1.Rows[e.RowIndex].Cells["pur_qty"].Value.ToString()) < decimal.Parse(Dgv1.Rows[e.RowIndex].Cells["sal_qty"].Value.ToString()))
                    {
                        MessageBox.Show("Sorry Already Sales Quantity for particular item is " + Dgv1.Rows[e.RowIndex].Cells["sal_qty"].Value.ToString(), "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Dgv1.Rows[e.RowIndex].Cells["pur_qty"].Value = purr_qty.ToString();
                        return;
                    }
                    Dgv1.Rows[e.RowIndex].Cells["pur_amount"].Value = (decimal.Parse(Dgv1.Rows[e.RowIndex].Cells["pur_qty"].Value.ToString()) * decimal.Parse(Dgv1.Rows[e.RowIndex].Cells["pur_rate"].Value.ToString())).ToString("0.00");
                    Dgv1.Rows[e.RowIndex].Cells["pur_disc"].Value = (decimal.Parse(Dgv1.Rows[e.RowIndex].Cells["pur_discamt"].Value.ToString())+((decimal.Parse(Dgv1.Rows[e.RowIndex].Cells["pur_amount"].Value.ToString()) * decimal.Parse(Dgv1.Rows[e.RowIndex].Cells["pur_discper"].Value.ToString()))/100)).ToString("0.00");
                    Dgv1.Rows[e.RowIndex].Cells["pur_taxable"].Value = (decimal.Parse(Dgv1.Rows[e.RowIndex].Cells["pur_amount"].Value.ToString()) - decimal.Parse(Dgv1.Rows[e.RowIndex].Cells["pur_disc"].Value.ToString())).ToString("0.00");
                    calc_tot();
                }
            }
            catch { }
        }

        private void Dgv1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                del_id();
                //try
                //{
                //    DialogResult Dr = MessageBox.Show("Are you sure want to Delete ", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                //    if (Dr == DialogResult.OK)
                //    {
                //        for (int i = 0; i < Dgv1.SelectedRows.Count; i++)
                //        {
                //            Dgv1.Rows.RemoveAt(Dgv1.SelectedRows[i].Index);
                //            str -= 1;
                //        }
                //        txt_Product.Focus();
                //    }
                //    calc_tot();
                //}
                //catch { }
            }
        }

        private void button14_Click_1(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;
            DGV_Customer.Visible = false;
            cmb_name.Focus();
            if (cmb_GoDown.Text == "")
            {
                fetch_godown();
            }
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            fetch_report();
        }

        private void button15_Click_1(object sender, EventArgs e)
        {
            dbfunction.ExportExcel(dataGridView2, "Purchase Report");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cmb_pono_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void txt_Qty_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (so_iid > 0)
                {
                    decimal qty = 0m;
                    try
                    {
                        qty = decimal.Parse(txt_Qty.Text);
                    }
                    catch { }
                    if (qty > stk)
                    {
                        MessageBox.Show("Enter Valid Purchase Order Qty to Continue", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txt_Qty.Text = "";
                        txt_Qty.Focus();
                    }
                }
            }
            catch { }
        }

        private void cmb_pono_Leave(object sender, EventArgs e)
        {
            load_prod();
        }

        private void cmb_name_Enter(object sender, EventArgs e)
        {
            cmb_name.SelectAll();
        }

        private void DGV_Customer_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            get_party();
        }

        private void DGV_Customer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                get_party();
            }
        }

        private void dgvproducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Get_prod();
            dgvproducts.Visible = false;
            txt_Product.Focus();
        }

        private void dgvproducts_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Get_prod();
                dgvproducts.Visible = false;
                txt_Product.Focus();
            }
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            int Yaxix = -24;
            int Yadd = 24;
            var format = new StringFormat() { Alignment = StringAlignment.Far };
            var format1 = new StringFormat() { Alignment = StringAlignment.Center };
            using (Graphics g = e.Graphics)
            {
                using (Font fnt = new Font("Cambria", 7))
                {
                    Font fnthdr = new Font("Bookman Old Style", 8, FontStyle.Bold);
                    Font fnthdr_mrp = new Font("Century Gothic", 9, FontStyle.Bold);
                    Font fnthdr_Head = new Font("Segoe ui", 9, FontStyle.Bold);
                    Font fnthdr_small = new Font("Arial", 8, FontStyle.Regular);
                    Font fnthdr_tamil = new Font("Arial Unicode ms", 10, FontStyle.Bold);

                    Font fnthdr_x = new Font("segoe ui", 10, FontStyle.Regular);
                    Font fnthdr_cash = new Font("segoe ui", 8, FontStyle.Bold);
                    Font fnthdr_y = new Font("Bookman Old Style", 11, FontStyle.Bold);
                    Font fnthdr_Z = new Font("CONSTANTIA", 10, FontStyle.Bold);
                    Font fnthdr_V = new Font("Arial", 9, FontStyle.Bold);
                    Font Smallfnt = new Font("segoe ui", 8, FontStyle.Regular);
                    Font Smallfnt1 = new Font("Cambria", 10, FontStyle.Regular);
                    Font Sf = new Font("Arial Unicode ms", 8, FontStyle.Bold);
                    Pen pen = new Pen(Brushes.Black);
                    Font fnt1 = new Font("Cambria", 6);
                    Rectangle rect = new Rectangle(4, 2, 380, 220);
                    Rectangle rect1 = new Rectangle(110, 19, 80, 30);
                    string caption = "";
                    DataTable dt = dbfunction.getTable("Pr_fetch_purchase_billprint '" + txt_UniqNo.Text + "'");

                    g.DrawString("***********************************************************************************", fnt, System.Drawing.Brushes.Black, 10, Yaxix + 25);
                    Yaxix += Yadd - 10;

                    caption = dt.Rows[0]["Customer"].ToString();//"SARAVANA STORES";
                    g.DrawString(caption, fnthdr_y, System.Drawing.Brushes.Black, 140, Yaxix + Yadd, format1);
                    Yaxix += Yadd - 5;


                    caption = dt.Rows[0]["CContactNo"].ToString(); //"Bus Stand,Hosur Main Road";
                    g.DrawString(caption, fnthdr, System.Drawing.Brushes.Black, 140, Yaxix + Yadd, format1);
                    Yaxix += Yadd - 8;

                    //caption = dt.Rows[0]["BAddress2"].ToString(); //"RAYAKOTTAI - 635 116";
                    //g.DrawString(caption, fnthdr, System.Drawing.Brushes.Black, 140, Yaxix + Yadd, format1);
                    //Yaxix += Yadd - 8;
                    //if (dt.Rows[0]["BPhone1"].ToString() != "")
                    //{
                    //    caption = dt.Rows[0]["BPhone1"].ToString();//"PHONE : 9159465577";
                    //    g.DrawString(caption, fnthdr, System.Drawing.Brushes.Black, 140, Yaxix + Yadd, format1);
                    //    Yaxix += Yadd - 8;
                    //}

                    //if (dt.Rows[0]["BGSTNo"].ToString() != "")
                    //{
                    //    caption = dt.Rows[0]["BGSTNo"].ToString();//"PHONE : 9159465577";
                    //    g.DrawString(caption, fnthdr, System.Drawing.Brushes.Black, 140, Yaxix + Yadd, format1);
                    //    Yaxix += Yadd - 8;
                    //}
                    g.DrawString("*** QUOTATION ***", fnthdr_y, System.Drawing.Brushes.Black, 140, Yaxix + Yadd, format1);
                    Yaxix += Yadd - 0;

                    g.DrawString("B.No: " + txt_InvoiceNo.Text, fnthdr, System.Drawing.Brushes.Black, 10, Yaxix + Yadd);
                    g.DrawString("DATE: " + inc_date.Value.ToString("dd.MM.yyyy"), fnthdr, System.Drawing.Brushes.Black, 280, Yaxix + Yadd, format);
                    Yaxix += Yadd - 8;
                    if (supid > 0)
                    {
                        g.DrawString("NAME :" + cmb_name.Text, fnthdr, System.Drawing.Brushes.Black, 10, Yaxix + Yadd);
                        Yaxix += Yadd - 8;
                    }
                    g.DrawString("***********************************************************************************", fnt, System.Drawing.Brushes.Black, 10, Yaxix + 25);
                    Yaxix += Yadd - 15;
                    g.DrawString("ITEM", fnthdr_small, System.Drawing.Brushes.Black, 10, Yaxix + Yadd);
                    //g.DrawString("MRP", fnthdr_small, System.Drawing.Brushes.Black, 160, Yaxix + Yadd, format);
                    g.DrawString("QTY", fnthdr_small, System.Drawing.Brushes.Black, 188, Yaxix + Yadd, format);
                    g.DrawString("RATE", fnthdr_small, System.Drawing.Brushes.Black, 230, Yaxix + Yadd, format);
                    g.DrawString("AMT", fnthdr_small, System.Drawing.Brushes.Black, 280, Yaxix + Yadd, format);
                    Yaxix += Yadd - 8;

                    g.DrawString("***********************************************************************************", fnt, System.Drawing.Brushes.Black, 10, Yaxix + 25);
                    Yaxix += Yadd - 15;
                    decimal tot_bdisc = 0m;
                    decimal tot = 0m;
                    decimal gst5 = 0m;
                    decimal gst12 = 0m;
                    decimal gst18 = 0m;
                    decimal gst28 = 0m;
                    decimal taxv5 = 0m;
                    decimal taxv12 = 0m;
                    decimal taxv18 = 0m;
                    decimal taxv28 = 0m;

                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            string product = dt.Rows[i]["Product"].ToString();
                            g.DrawString(dt.Rows[i]["Product"].ToString(), fnthdr_V, System.Drawing.Brushes.Black, 10, Yaxix + Yadd);
                            //g.DrawString(dt.Rows[i]["MRP"].ToString(), fnthdr_V, System.Drawing.Brushes.Black, 160, Yaxix + Yadd, format);
                            if (product.Length > 20)
                            {
                                Yaxix += Yadd - 18;
                            }
                            g.DrawString(dt.Rows[i]["Qty"].ToString(), Smallfnt, System.Drawing.Brushes.Black, 165, Yaxix + Yadd, format);
                            g.DrawString(dt.Rows[i]["PUOM"].ToString(), Smallfnt, System.Drawing.Brushes.Black, 165, Yaxix + Yadd);
                            g.DrawString(dt.Rows[i]["Price With Tax"].ToString(), Smallfnt, System.Drawing.Brushes.Black, 230, Yaxix + Yadd, format);
                            g.DrawString(dt.Rows[i]["bdisc"].ToString(), Smallfnt, System.Drawing.Brushes.Black, 280, Yaxix + Yadd, format);

                            tot_bdisc += decimal.Parse(dt.Rows[i]["bdisc"].ToString());
                            tot += decimal.Parse(dt.Rows[i]["tot"].ToString());
                            taxv5 += decimal.Parse(dt.Rows[i]["taxv5"].ToString());
                            taxv12 += decimal.Parse(dt.Rows[i]["taxv12"].ToString());
                            taxv18 += decimal.Parse(dt.Rows[i]["taxv18"].ToString());
                            taxv28 += decimal.Parse(dt.Rows[i]["taxv28"].ToString());

                            gst5 += decimal.Parse(dt.Rows[i]["vat5"].ToString());
                            gst12 += decimal.Parse(dt.Rows[i]["vat6"].ToString());
                            gst18 += decimal.Parse(dt.Rows[i]["vat9"].ToString());
                            gst28 += decimal.Parse(dt.Rows[i]["vat14"].ToString());

                            Yaxix += Yadd - 15;
                            g.DrawString("---------------------------------------------------------------------------------------", fnt, System.Drawing.Brushes.Black, 10, Yaxix + 25);
                            Yaxix += Yadd - 15;
                        }
                    }
                    g.DrawString("ITEMS: " + (dt.Rows.Count).ToString("0"), fnthdr_x, System.Drawing.Brushes.Black, 10, Yaxix + Yadd);
                    //tot_bdisc = 1;
                    if (tot_bdisc != tot)
                    {
                        g.DrawString("TOT AMOUNT : ", fnthdr_x, System.Drawing.Brushes.Black, 110, Yaxix + Yadd);
                        g.DrawString(tot_bdisc.ToString("0.00"), fnthdr_V, System.Drawing.Brushes.Black, 280, Yaxix + Yadd, format);
                        Yaxix += Yadd - 10;

                        g.DrawString("DIS (" + decimal.Parse(pur_disper.Text).ToString("0.00") + "%): ", fnthdr_x, System.Drawing.Brushes.Black, 110, Yaxix + Yadd);
                        g.DrawString((tot - tot_bdisc).ToString("0.00"), fnthdr_V, System.Drawing.Brushes.Black, 280, Yaxix + Yadd, format);
                        Yaxix += Yadd - 10;
                        g.DrawString("-------------------------------------------------------", fnt, System.Drawing.Brushes.Black, 110, Yaxix + 25);
                        Yaxix += Yadd - 15;
                    }

                    g.DrawString("NET AMOUNT : ", fnthdr_x, System.Drawing.Brushes.Black, 110, Yaxix + Yadd);
                    g.DrawString(txt_NetAmt.Text, fnthdr_x, System.Drawing.Brushes.Black, 280, Yaxix + Yadd, format);
                    Yaxix += Yadd + 0;

                    if (taxv12 > 0 && taxv18 > 0 && taxv28 > 0 && taxv5 > 0)
                    {
                        g.DrawString("GST %", fnthdr_V, System.Drawing.Brushes.Black, 10, Yaxix + Yadd);
                        g.DrawString("TaxableValue", fnthdr_V, System.Drawing.Brushes.Black, 90, Yaxix + Yadd, format1);
                        g.DrawString("GST(Rs)", fnthdr_V, System.Drawing.Brushes.Black, 140, Yaxix + Yadd);
                        Yaxix += Yadd - 15;
                        g.DrawString("-------------------------------------------------------", fnt, System.Drawing.Brushes.Black, 10, Yaxix + 25);
                        Yaxix += Yadd - 15;

                        if (taxv5 > 0)
                        {
                            g.DrawString("5.00", fnthdr_V, System.Drawing.Brushes.Black, 25, Yaxix + Yadd, format1);
                            g.DrawString(taxv5.ToString(), fnthdr_V, System.Drawing.Brushes.Black, 105, Yaxix + Yadd, format);
                            g.DrawString(gst5.ToString(), fnthdr_V, System.Drawing.Brushes.Black, 175, Yaxix + Yadd, format);
                            Yaxix += Yadd - 8;
                        }
                        if (taxv12 > 0)
                        {
                            g.DrawString("12.00", fnthdr_V, System.Drawing.Brushes.Black, 25, Yaxix + Yadd, format1);
                            g.DrawString(taxv12.ToString(), fnthdr_V, System.Drawing.Brushes.Black, 105, Yaxix + Yadd, format);
                            g.DrawString(gst12.ToString(), fnthdr_V, System.Drawing.Brushes.Black, 175, Yaxix + Yadd, format);
                            Yaxix += Yadd - 8;
                        }
                        if (taxv18 > 0)
                        {
                            g.DrawString("18.00", fnthdr_V, System.Drawing.Brushes.Black, 25, Yaxix + Yadd, format1);
                            g.DrawString(taxv18.ToString(), fnthdr_V, System.Drawing.Brushes.Black, 105, Yaxix + Yadd, format);
                            g.DrawString(gst18.ToString(), fnthdr_V, System.Drawing.Brushes.Black, 175, Yaxix + Yadd, format);
                            Yaxix += Yadd - 8;
                        }
                        if (taxv28 > 0)
                        {
                            g.DrawString("28.00", fnthdr_V, System.Drawing.Brushes.Black, 25, Yaxix + Yadd, format1);
                            g.DrawString(taxv28.ToString(), fnthdr_V, System.Drawing.Brushes.Black, 105, Yaxix + Yadd, format);
                            g.DrawString(gst28.ToString(), fnthdr_V, System.Drawing.Brushes.Black, 175, Yaxix + Yadd, format);
                            Yaxix += Yadd - 15;
                        }
                        g.DrawString("-------------------------------------------------------", fnt, System.Drawing.Brushes.Black, 10, Yaxix + 25);
                        Yaxix += Yadd - 15;
                    }
                    g.DrawString("THANK YOU VISIT AGAIN", fnthdr_Z, System.Drawing.Brushes.Black, 140, Yaxix + Yadd, format1);
                }

            }
        }

        decimal purr_qty = 0m;
        private void Dgv1_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            try
            {
                purr_qty = decimal.Parse(Dgv1.Rows[e.RowIndex].Cells["pur_qty"].Value.ToString());
            }
            catch { }
        }

        private void button31_Click(object sender, EventArgs e)
        {
            Genuine_WS.Purchase.Product_Price obj = new Product_Price();
            obj.label5.Text = "PRODUCT NAME : " + txt_Product.Text;
            obj.prodid = prod_id;
            obj.ShowDialog();
        }
    }
}

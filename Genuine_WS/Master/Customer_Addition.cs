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

namespace Genuine_WS.Master
{
    public partial class Customer_Addition : Form
    {
        public Customer_Addition()
        {
            InitializeComponent();
        }

        //int id = 0;
        public int id = 0;
        public int save_fm = 0;
        public string cus_loadtype = "";
        public static String connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
        private void button1_Click(object sender, EventArgs e)
        {
            insert();
        }
        public int shipto = 0;
        public void insert()
        {
            try
            {
                try
                {
                    if (cmb_name.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid Party Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        cmb_name.Focus();
                        return;
                    }
                    if (txt_GSTIN.Text != "")
                    {
                        if (txt_address.Text == "")
                        {
                            MessageBox.Show("Please Enter Valid Address", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            txt_address.Focus();
                            return;
                        }
                        if (txt_Addr2.Text == "")
                        {
                            MessageBox.Show("Please Enter Valid Address-2", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            txt_Addr2.Focus();
                            return;
                        }
                        if (cmb_city.Text == "")
                        {
                            MessageBox.Show("Please Enter Valid City", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            cmb_city.Focus();
                            return;
                        }
                        if (cmb_Pincode.Text == "")
                        {
                            MessageBox.Show("Please Enter Valid PinCode", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            cmb_Pincode.Focus();
                            return;
                        }
                        if (cmb_state.Text == "")
                        {
                            MessageBox.Show("Please Enter Valid State", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            cmb_state.Focus();
                            return;
                        }
                    }
                    //if (txt_ContactNo.Text == "")
                    //{
                    //    MessageBox.Show("Please Enter Valid ContactNo", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    //    txt_ContactNo.Focus();
                    //    return;
                    //}
                    //if (cmb_type.Text == "")
                    //{
                    //    MessageBox.Show("Please Enter Valid Payment Type", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    //    cmb_type.Focus();
                    //    return;
                    //}
                    //lse
                    {
                        if (txt_ob.Text == "")
                        {
                            txt_ob.Text = "0";
                        }
                        if (txt_Disc.Text == "")
                        {
                            txt_Disc.Text = "0";
                        }
                        if (cus_creditdays.Text == "")
                        {
                            cus_creditdays.Text = "0";
                        }
                        if (cus_creditRs.Text == "")
                        {
                            cus_creditRs.Text = "0";
                        }
                        if (txt_StateCode.Text == "")
                        {
                            cmb_state.Text = "Tamil Nadu";
                            txt_StateCode.Text = "33";
                        }
                        SqlConnection con = new SqlConnection(connectionstring);
                        try
                        {
                            con.Open();
                            SqlCommand cmd = new SqlCommand();
                            //cmd.Connection = dbfunction.db_con;//con;
                            cmd.Connection = con;
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.CommandText = "pr_insert_customer_master";
                            dbfunction.Query_Label = "pr_insert_customer_master";
                            cmd.Parameters.Add("@Cus_ID", SqlDbType.Int).Value = id;
                            cmd.Parameters.Add("@Cus_Name", SqlDbType.VarChar).Value = cmb_name.Text;
                            cmd.Parameters.Add("@Cus_Address", SqlDbType.VarChar).Value = txt_address.Text;
                            cmd.Parameters.Add("@Cus_City", SqlDbType.VarChar).Value = cmb_city.Text;
                            cmd.Parameters.Add("@Cus_contactNo", SqlDbType.VarChar).Value = txt_ContactNo.Text;
                            cmd.Parameters.Add("@Cus_GSTIN", SqlDbType.VarChar).Value = txt_GSTIN.Text;
                            cmd.Parameters.Add("@Cus_State", SqlDbType.VarChar).Value = cmb_state.Text;
                            cmd.Parameters.Add("@Cus_SCode", SqlDbType.VarChar).Value = txt_StateCode.Text;
                            cmd.Parameters.Add("@Cus_OB", SqlDbType.Decimal).Value = txt_ob.Text;
                            cmd.Parameters.Add("@Cus_Branch", SqlDbType.Int).Value = dbfunction.Branch;
                            string prodtype = "";
                            try
                            {
                                prodtype = cmb_type.SelectedValue.ToString();
                            }
                            catch { }
                            cmd.Parameters.Add("@Cus_type", SqlDbType.VarChar).Value = prodtype.ToString();
                            cmd.Parameters.Add("@Cus_code", SqlDbType.VarChar).Value = txt_Code.Text;
                            cmd.Parameters.Add("@Cus_disc", SqlDbType.Decimal).Value = txt_Disc.Text;
                            cmd.Parameters.Add("@cus_Route", SqlDbType.VarChar).Value = cmb_Route.Text;
                            cmd.Parameters.Add("@cus_SL", SqlDbType.VarChar).Value = txt_SL.Text;
                            cmd.Parameters.Add("@cus_PL", SqlDbType.VarChar).Value = txt_PL.Text;
                            cmd.Parameters.Add("@cus_FL", SqlDbType.VarChar).Value = txt_FL.Text;
                            cmd.Parameters.Add("@cus_PStatus", SqlDbType.VarChar).Value = cus_pstatus.ToString();//Cus_Type.SelectedValue.ToString();//dbfunction.Product_Type;
                            cmd.Parameters.Add("@cus_addr2", SqlDbType.VarChar).Value = txt_Addr2.Text;
                            // try
                            //{
                            //    shipto = int.Parse(cmb_ShipTo.SelectedValue.ToString());
                            //}
                            //catch { }
                            cmd.Parameters.Add("@cus_shipto", SqlDbType.VarChar).Value = shipto.ToString();
                            cmd.Parameters.Add("@cus_pincode", SqlDbType.VarChar).Value = cmb_Pincode.Text;
                            cmd.Parameters.Add("@cus_distance", SqlDbType.VarChar).Value = txt_Distance.Text;
                            cmd.Parameters.Add("@cus_email", SqlDbType.VarChar).Value = txt_EMail.Text;
                            cmd.Parameters.Add("@Cus_Bank", SqlDbType.VarChar).Value = Cus_Bank.Text;
                            cmd.Parameters.Add("@Cus_AccNo", SqlDbType.VarChar).Value = Cus_AccNo.Text;
                            cmd.Parameters.Add("@Cus_BankBranch", SqlDbType.VarChar).Value = Cus_BankBranch.Text;
                            cmd.Parameters.Add("@Cus_IFSC", SqlDbType.VarChar).Value = Cus_IFSC.Text;
                            cmd.Parameters.Add("@cus_creditRs", SqlDbType.VarChar).Value = cus_creditRs.Text;
                            cmd.Parameters.Add("@cus_creditdays", SqlDbType.VarChar).Value = cus_creditdays.Text;
                            cmd.ExecuteNonQuery();
                            cmd.Connection.Close();
                            if (id == 0)
                            {
                                MessageBox.Show(cmb_name.Text + " Details Saved Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show(cmb_name.Text + " Details Updated Sucessfully", " Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            dbfunction.load_party("A", dbfunction.Branch);
                            if (id > 0)
                            {
                                this.Close();
                            }
                            if (save_fm == 1)
                            {
                                if (id == 0)
                                {
                                    DataTable dt = dbfunction.getTable("select isnull(max(cus_id),0) from customer_master");
                                    cus_newid = int.Parse(dt.Rows[0][0].ToString());
                                }
                                dbfunction.cus_saveid = cus_newid.ToString();
                                this.Close();
                            }
                            fetch_record();
                            clear();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error : " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch { }
            }
            catch { }
        }

        int cus_newid = 0;

        public void fetch_record()
        {
            try
            {
                if (cmb == true)
                {
                    //DataTable dt = dbfunction.getTable("pr_fetch_Customer_Master '" + status.ToString() + "','" + Cus_Type.SelectedValue.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "'");
                    //dbfunction.Query_Label = "pr_fetch_Customer_Master";
                    DataTable dt = dbfunction.dt_party.Select("payStatus='" + cus_pstatus.ToString() + "'").CopyToDataTable();//.getTable("select * from state_master");
                    //dataGridView1.DataSource = dt;
                    //dataGridView1.Columns[0].Width = 80;
                    //dataGridView1.Columns[1].Width = 80;
                    //dataGridView1.Columns[2].Width = 80;
                    //dataGridView1.Columns[0].Frozen = true;
                    //dataGridView1.Columns[1].Frozen = true;
                    //dataGridView1.Columns[2].Frozen = true;
                    //dataGridView1.Columns["Party"].Frozen = true;
                    ////dataGridView1.Columns["Ptype"].Width = 40;
                    ////dataGridView1.Columns["OB"].Width = 80;
                    //dataGridView1.Columns["Party"].Width = 250;
                    //dataGridView1.Columns["ID"].Visible = false;
                    //dataGridView1.Columns["Disc"].Visible = false;
                    ////dataGridView1.Columns["ShipTo"].Visible = false;
                    //dataGridView1.Columns["payStatus"].Visible = false;
                    //dataGridView1.Columns["Status"].Visible = false;

                    try
                    {
                        cmb_city.DataSource = dbfunction.SelectDistinct(dt, "City"); ;
                        cmb_city.DisplayMember = "City";
                        cmb_city.ValueMember = "City";
                        cmb_city.SelectedIndex = -1;
                    }
                    catch { }
                    try
                    {
                        cmb_name.DataSource = dbfunction.SelectDistinct(dt, "Party"); ;
                        cmb_name.DisplayMember = "Party";
                        cmb_name.ValueMember = "Party";
                        cmb_name.SelectedIndex = -1;
                    }
                    catch { }
                    //if (dbfunction.Product_Type == "S")
                    //{
                    //    dataGridView1.Columns["PType"].Visible = false;
                    //}
                    //if (radioButton1.Checked == true)
                    //{
                    //    dataGridView1.Columns[0].Visible = true;
                    //    dataGridView1.Columns[1].Visible = true;
                    //    dataGridView1.Columns[2].Visible = false;
                    //}
                    //if (radioButton2.Checked == true)
                    //{
                    //    dataGridView1.Columns[0].Visible = false;
                    //    dataGridView1.Columns[1].Visible = false;
                    //    dataGridView1.Columns[2].Visible = true;
                    //}
                    ////if (dbfunction.dt_branch.Rows.Count <= 2)
                    //{
                    //    dataGridView1.Columns["Branch"].Visible = false;
                    //}
                }
            }
            catch(Exception ex) 
            {
                dataGridView1.DataSource = "";
            }
        }

        private void getbackcolor()
        {
            //try
            //{
            //    DataTable dt = dbfunction.getTable("select * from colors");
            //    if (dt.Rows.Count > 0)
            //    {
            //        try
            //        {
            //            this.BackColor = Color.FromArgb(Convert.ToInt32(dt.Rows[0]["BG_Color"].ToString(), 16));
            //        }
            //        catch
            //        {
            //            this.BackColor = Color.FromName(dt.Rows[0]["BG_Color"].ToString());
            //        }
            //        try
            //        {
            //            dataGridView1.BackgroundColor = Color.FromArgb(Convert.ToInt32(dt.Rows[0]["Grid_color"].ToString(), 16));
            //        }
            //        catch
            //        {
            //            dataGridView1.BackgroundColor = Color.FromName(dt.Rows[0]["Grid_color"].ToString());
            //        }
            //    }
            //}
            //catch { }
        }

        public void clear()
        {
            id = 0;
            txt_FL.Text = "";
            txt_EMail.Text = "";
            cmb_Pincode.Text = "";
            txt_Distance.Text = "";
            txt_PL.Text = "";
            txt_SL.Text = "";
            txt_Addr2.Text = "";
            fetch_combo();
            txt_ContactNo.Text = "";
            txt_address.Text = "";
            cmb_city.Text = "";
            cmb_name.Text = "";
            txt_ob.Text = "";
            txt_GSTIN.Text = "";
            //txt_StateCode.Text = "";
            txt_Code.Text = "";
            txt_Disc.Text = "";
            Cus_Type.Enabled = true;
            cmb_name.Focus();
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
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
            if (e.Modifiers == Keys.Control & e.KeyCode == Keys.S)
            {
                insert();
            }
        }

        int branchid = 0;
        public bool cmb = false;
        private void CustomerMaster_Load(object sender, EventArgs e)
        {
            cus_pstatus = dbfunction.Product_Type;
            if (cus_pstatus == "C")
            {
                label31.Visible = false;
                label30.Visible = false;
                Cus_Type.Visible = false;
                label19.Visible = false;
                label18.Visible = false;
                cmb_Route.Visible = false;
                label1.Visible = false;
                cmb_type.Visible = false;
                label36.Visible = false;
                label35.Visible = false;
                txt_EMail.Visible = false;
                label47.Visible = false;
                label48.Visible = false;
                cus_creditRs.Visible = false;
                label49.Visible = false;
                cus_creditdays.Visible = false;
                label41.Visible = false;
                label42.Visible = false;
                label43.Visible = false;
                label44.Visible = false;
                label45.Visible = false;
                label46.Visible = false;
                label38.Visible = false;
                Cus_IFSC.Visible = false;
                Cus_Bank.Visible = false;
                Cus_BankBranch.Visible = false;
                Cus_AccNo.Visible = false;
            }
            dbfunction.DGVStyle(dataGridView1, "1", "");
            //if (dbfunction.Product_Type != "S")
            //{
            //    cmb_type.Visible = false;
            //    cmb_Route.Visible = false;
            //    label1.Visible = false;
            //    label18.Visible = false;
            //    label19.Visible = false;
            //}
            //if (dbfunction.Product_Type == "C")
            //{
            //    cmb_ShipTo.Visible = false;
            //    label29.Visible = false;
            //}
            branchid = 0; //dbfunction.Branch
            radioButton1.Checked = true;
            fetch_state();
            fetch_combo();
            fetch_branch();
            cmb = true;
            fetch_record();
            //fetch_shipto();
            txt_StateCode.Text = "";
            try
            {
                DataTable dt = dbfunction.dt_Ref.Select("ID=3").CopyToDataTable();//.getTable("select * from state_master");
                cmb_type.DataSource = dt;
                cmb_type.DisplayMember = "Name";
                cmb_type.ValueMember = "Format";
                cmb_type.SelectedIndex = 0;
            }
            catch { }
            Cus_Type.Text = cus_loadtype;
            getbackcolor();
            if (id > 0)
            {
                DataTable dt = dbfunction.dt_fetchparty.Select("Cus_ID='" + id.ToString() + "'").CopyToDataTable();
                if (dt.Rows.Count > 0)
                {
                    txt_address.Text = dt.Rows[0]["Cus_address"].ToString();
                    txt_ContactNo.Text = dt.Rows[0]["Cus_ContactNo"].ToString();
                    cmb_city.Text = dt.Rows[0]["Cus_City"].ToString();
                    cmb_name.Text = dt.Rows[0]["Cus_Name"].ToString();
                    txt_GSTIN.Text = dt.Rows[0]["Cus_GSTIN"].ToString();
                    txt_ob.Text = dt.Rows[0]["Cus_OB"].ToString();
                    cmb_state.Text = dt.Rows[0]["Cus_State"].ToString();
                    txt_StateCode.Text = dt.Rows[0]["Cus_ScODE"].ToString();
                    cmb_type.SelectedValue = dt.Rows[0]["Cus_type"].ToString();
                    txt_Code.Text = dt.Rows[0]["Cus_code"].ToString();
                    txt_Disc.Text = dt.Rows[0]["Cus_disc"].ToString();
                    cmb_Route.Text = dt.Rows[0]["Cus_Route"].ToString();
                    txt_SL.Text = dt.Rows[0]["Cus_SL"].ToString();
                    txt_FL.Text = dt.Rows[0]["Cus_FL"].ToString();
                    txt_PL.Text = dt.Rows[0]["Cus_PL"].ToString();
                    txt_Addr2.Text = dt.Rows[0]["Cus_Addr2"].ToString();
                    txt_Distance.Text = dt.Rows[0]["Cus_distance"].ToString();
                    cmb_Pincode.Text = dt.Rows[0]["Cus_pincode"].ToString();
                    txt_EMail.Text = dt.Rows[0]["Cus_email"].ToString();
                    cus_creditRs.Text = dt.Rows[0]["cus_creditRs"].ToString();
                    cus_creditdays.Text = dt.Rows[0]["cus_creditdays"].ToString();
                    Cus_BankBranch.Text = dt.Rows[0]["Cus_BankBranch"].ToString();
                    Cus_Bank.Text = dt.Rows[0]["Cus_Bank"].ToString();
                    Cus_AccNo.Text = dt.Rows[0]["Cus_AccNo"].ToString();
                    Cus_IFSC.Text = dt.Rows[0]["Cus_IFSC"].ToString();
                    Cus_Type.Enabled = false;
                }
                else
                {
                    id = 0;
                    this.Close();
                }
            }
        }

        //public void fetch_shipto()
        //{
        //    //try
        //    //{
        //    //    DataTable dt = dbfunction.getTable("select Cus_id,cus_name+','+cus_city as cus_name from customer_master where cus_status='A' and cus_pstatus='C'");
        //    .//    cmb_ShipTo.DataSource = dt;
        //    //    cmb_ShipTo.DisplayMember = "cus_name";
        //    //    cmb_ShipTo.ValueMember = "Cus_id";
        //    //    cmb_ShipTo.SelectedIndex = -1;
        //    //}
        //    //catch { }
        //}

        public void fetch_state()
        {
            try
            {
                DataTable dt = dbfunction.dt_Ref.Select("Group='State'").CopyToDataTable();//.getTable("select * from state_master");
                cmb_state.DataSource = dt;
                cmb_state.DisplayMember = "Name";
                cmb_state.ValueMember = "Code";
                cmb_state.SelectedIndex = -1;
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.dt_Ref.Select("Group='Margin Type'").CopyToDataTable();//.getTable("select * from state_master");
                cmb_type.DataSource = dt;
                cmb_type.DisplayMember = "Name";
                cmb_type.ValueMember = "Code";
                cmb_type.SelectedIndex = -1;
            }
            catch { }
            try
            {
                if (cus_pstatus != "C")
                {
                    DataTable dt = dbfunction.dt_Ref.Select("Group='Party Type'").CopyToDataTable();//.getTable("select * from state_master");
                    Cus_Type.DataSource = dt;
                    Cus_Type.DisplayMember = "Name";
                    Cus_Type.ValueMember = "Code";
                    Cus_Type.SelectedIndex = 0;
                }
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.dt_Ref.Select("Group='Route Master'").CopyToDataTable();//.getTable("select * from state_master");
                cmb_Route.DataSource = dt;
                cmb_Route.DisplayMember = "Name";
                cmb_Route.ValueMember = "Code";
                cmb_Route.SelectedIndex = -1;
            }
            catch { }
        }

        public void fetch_combo()
        {
          
        }
        public void fetch_branch()
        {
            //try
            //{
            //    //DataTable dt = dbfunction.getTable("pr_fetch_Master_For_Branch '" + dbfunction.cusBranch + "'");
            //    //DataTable dt = dbfunction.dt_branch;
            //    cmb_Branch.DataSource = dbfunction.dt_branch;
            //    cmb_Branch.DisplayMember = "Branch_Code";
            //    cmb_Branch.ValueMember = "Branch_id";
            //    cmb_Branch.SelectedIndex = 0;

            //    if (dbfunction.dt_branch.Rows.Count <= 2)
            //    {
            //        lbl_Branch.Visible = false;
            //        cmb_Branch.Visible = false;
            //        //dataGridView1.Columns["Branch"].Visible = false;
            //    }
              
            //}
            //catch { }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            string status = "";
            if (radioButton1.Checked == true)
            {
                status = "A";
            }
            if (radioButton2.Checked == true)
            {
                status = "D";
            }
            dbfunction.load_party(status.ToString(), dbfunction.cusBranch);
            fetch_record();
        }

        private void button2_Click(object sender, EventArgs e)
        {//ExportToPdf();
            clear();
        }

        //private void ExportToPdf()
        //{
        //    try
        //    {
        //        var pdfDoc = new Document(PageSize.LETTER, 40f, 40f, 60f, 60f);
        //        string path = "D:\\{_model.GetProjectInfo().Name} Assembly Report ({comboBoxPhase.Text}).pdf";
        //        PdfWriter.GetInstance(pdfDoc, new FileStream(path, FileMode.OpenOrCreate));
        //        pdfDoc.Open();

        //        var imagepath = @"D:\RazorCX\Logos\Logo.png";
        //        using (FileStream fs = new FileStream(imagepath, FileMode.Open))
        //        {
        //            var png = Image.GetInstance(System.Drawing.Image.FromStream(fs), ImageFormat.Png);
        //            png.ScalePercent(5f);
        //            png.SetAbsolutePosition(pdfDoc.Left, pdfDoc.Top);
        //            pdfDoc.Add(png);
        //        }

        //        var spacer = new Paragraph("")
        //        {
        //            SpacingBefore = 10f,
        //            SpacingAfter = 10f,
        //        };
        //        pdfDoc.Add(spacer);

        //        var headerTable = new PdfPTable(new[] { .75f, 2f })
        //        {
        //            HorizontalAlignment = Left,
        //            WidthPercentage = 75,
        //            DefaultCell = { MinimumHeight = 22f }
        //        };

        //        headerTable.AddCell("Date");
        //        headerTable.AddCell(DateTime.Now.ToString());
        //        headerTable.AddCell("Name");
        //        headerTable.AddCell(txt_address.Text);
        //        headerTable.AddCell("Project Number");
        //        headerTable.AddCell(txt_address.Text);
        //        headerTable.AddCell("Builder");
        //        headerTable.AddCell(txt_address.Text);

        //        pdfDoc.Add(headerTable);
        //        pdfDoc.Add(spacer);

        //        var columnCount = 4;
        //        var columnWidths = new[] { 1f, 1f, 2f, 1f };

        //        var table = new PdfPTable(columnWidths)
        //        {
        //            HorizontalAlignment = Left,
        //            WidthPercentage = 100,
        //            DefaultCell = { MinimumHeight = 22f }
        //        };

        //        var cell = new PdfPCell(new Phrase("ASSEMBLY REPORT"))
        //        {
        //            Colspan = columnCount,
        //            HorizontalAlignment = 1,  //0=Left, 1=Centre, 2=Right
        //            MinimumHeight = 30f
        //        };

        //        table.AddCell(cell);

        //        var markCell = new PdfPCell(new Phrase("MARK"))
        //        {
        //            Colspan = 2,
        //        };
        //        table.AddCell(markCell);
        //        table.AddCell("NAME");
        //        table.AddCell("PHASE");

        //        _assemblyReport.ForEach(a =>
        //        {
        //            markCell = new PdfPCell(new Phrase(a.AssemblyMark))
        //            {
        //                Colspan = 2,
        //            };
        //            table.AddCell(markCell);
        //            table.AddCell(a.AssemblyName);
        //            table.AddCell(a.PhaseNumber.ToString());

        //            a.SubAssemblies.ForEach(sa =>
        //            {
        //                table.AddCell(string.Empty);
        //                table.AddCell(sa.SubAssemblyMark);
        //                table.AddCell(sa.SubAssemblyName);
        //                table.AddCell(sa.PhaseNumber.ToString());
        //            });

        //            cell = new PdfPCell(new Phrase(" "))
        //            {
        //                Colspan = columnCount,
        //                HorizontalAlignment = 1,  //0=Left, 1=Centre, 2=Right
        //                MinimumHeight = 30f
        //            };
        //            table.AddCell(cell);
        //        });

        //        pdfDoc.Add(table);

        //        pdfDoc.Close();
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //}

        private void cmb_state_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                txt_StateCode.Text = cmb_state.SelectedValue.ToString();
                //DataTable dt = dbfunction.getTable("select * from state_master where State_id='" + cmb_state.SelectedValue.ToString() + "'");
                //txt_StateCode.Text = dt.Rows[0]["State_code"].ToString();
            }
            catch { }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text == "")
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "";
                }
                else
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "Party like '%" + textBox1.Text + "%'";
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
                    id = int.Parse(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString());
                    DataTable dt = dbfunction.getTable("select * from Customer_master where Cus_ID='" + id.ToString() + "'");
                    if (dt.Rows.Count > 0)
                    {
                        //if (dbfunction.Branch != "0")
                        //{
                        //    cmb_Branch.Text = dataGridView1.Rows[e.RowIndex].Cells["Branch"].Value.ToString();
                        //}
                        txt_address.Text = dt.Rows[0]["Cus_address"].ToString();
                        txt_ContactNo.Text = dt.Rows[0]["Cus_ContactNo"].ToString();
                        cmb_city.Text = dt.Rows[0]["Cus_City"].ToString();
                        cmb_name.Text = dt.Rows[0]["Cus_Name"].ToString();
                        txt_GSTIN.Text = dt.Rows[0]["Cus_GSTIN"].ToString();
                        txt_ob.Text = dt.Rows[0]["Cus_OB"].ToString();
                        cmb_state.Text = dt.Rows[0]["Cus_State"].ToString();
                        txt_StateCode.Text = dt.Rows[0]["Cus_ScODE"].ToString();
                        cmb_type.SelectedValue = dt.Rows[0]["Cus_type"].ToString();
                        txt_Code.Text = dt.Rows[0]["Cus_code"].ToString();
                        txt_Disc.Text = dt.Rows[0]["Cus_disc"].ToString();
                        cmb_Route.Text = dt.Rows[0]["Cus_Route"].ToString();
                        txt_SL.Text = dt.Rows[0]["Cus_SL"].ToString();
                        txt_FL.Text = dt.Rows[0]["Cus_FL"].ToString();
                        txt_PL.Text = dt.Rows[0]["Cus_PL"].ToString();
                        txt_Addr2.Text = dt.Rows[0]["Cus_Addr2"].ToString();
                        txt_Distance.Text = dt.Rows[0]["Cus_distance"].ToString();
                        cmb_Pincode.Text = dt.Rows[0]["Cus_pincode"].ToString();
                        txt_EMail.Text = dt.Rows[0]["Cus_email"].ToString();
                        Cus_Type.Enabled = false;
                    }
                    else
                    {
                        id = 0;
                    }
                }
                if (e.ColumnIndex == 1)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Delete Customer Details Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("update Customer_master set Cus_Status='D' where Cus_ID='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        fetch_record();
                    }
                }
                if (e.ColumnIndex == 2)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Re-Active Customer User Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("update Customer_master set Cus_Status='A' where Cus_ID='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        fetch_record();
                    }
                }
            }
            catch { }
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            using (SolidBrush b = new SolidBrush(dataGridView1.RowHeadersDefaultCellStyle.ForeColor))
            {
                //e.Graphics.DrawString((e.RowIndex + 1).ToString(), e.InheritedRowStyle.Font, b, e.RowBounds.Location.X + 10, e.RowBounds.Location.Y + 4);
                e.Graphics.DrawString((dataGridView1.Rows.Count - e.RowIndex).ToString(), e.InheritedRowStyle.Font, b, e.RowBounds.Location.X + 10, e.RowBounds.Location.Y + 4);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txt_address_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_ContactNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void CustomerMaster_Paint(object sender, PaintEventArgs e)
        {
            ////e.Graphics.DrawRectangle(new Pen(Color.DarkGreen, 5), this.DisplayRectangle);
        }

        private void txt_ob_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void txt_GSTIN_Leave(object sender, EventArgs e)
        {
            try
            {
                if (txt_GSTIN.Text != "")
                {
                    DataTable dt = dbfunction.getTable("select len('" + txt_GSTIN.Text + "')");
                    if (dt.Rows[0][0].ToString() != "15")
                    {
                        label28.Text = "Status : Enter Valid GST Number";
                    }
                    else
                    {
                        label28.Text = "";
                    }
                }
            }
            catch { }
        }

        private void txt_ContactNo_Leave(object sender, EventArgs e)
        {
            try
            {
                if (txt_ContactNo.Text != "")
                {
                    DataTable dt = dbfunction.getTable("select len('" + txt_ContactNo.Text + "')");
                    if (dt.Rows[0][0].ToString() != "10")
                    {
                        label28.Text = "Status : Enter Valid Contact Number";
                    }
                    else
                    {
                        label28.Text = "";
                    }
                }
            }
            catch { }
        }

        private void cmb_Branch_SelectedIndexChanged(object sender, EventArgs e)
        {
           
                fetch_record();
        }

        private void txt_Code_KeyPress(object sender, KeyPressEventArgs e)
        {
            //e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void Cus_Type_SelectedIndexChanged(object sender, EventArgs e)
        {
            cus_pstatus = Cus_Type.SelectedValue.ToString();
            fetch_record();
        }

        string cus_pstatus = "S";

        private void cmb_Pincode_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmb_Pincode_TextChanged(object sender, EventArgs e)
        {
            if (cmb_Pincode.Text.Length > 6)
            {
                label28.Text = "Status : Enter Valid Pin Code, Dont use space in pincode";
            }
            else
            {
                label28.Text = "";
            }
        }
    }
}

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
    public partial class DealerMaster : Form
    {
        public DealerMaster()
        {
            InitializeComponent();
        }

        int id = 0;
        public static String connectionstring = System.Configuration.ConfigurationSettings.AppSettings["ConStr"];
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    if (cmb_name.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid Dealer Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        cmb_name.Focus();
                        return;
                    }
                    if (txt_ContactNo.Text == "")
                    {
                        MessageBox.Show("Please Enter Valid ContactNo", "Message", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txt_ContactNo.Focus();
                        return;
                    }
                   
                    else
                    {
                        if (txt_ob.Text == "")
                        {
                            txt_ob.Text = "0";
                        }
                        SqlConnection con = new SqlConnection(connectionstring);
                        try
                        {
                            con.Open();
                            SqlCommand cmd = new SqlCommand();
                            //cmd.Connection = dbfunction.db_con;//con;
                            cmd.Connection = con;
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.CommandText = "pr_insert_Dealer_master";
                            dbfunction.Query_Label = "pr_insert_Dealer_master";
                            cmd.Parameters.Add("@DM_ID", SqlDbType.Int).Value = id;
                            cmd.Parameters.Add("@DM_Name", SqlDbType.VarChar).Value = cmb_name.Text;
                            cmd.Parameters.Add("@DM_Address", SqlDbType.VarChar).Value = txt_address.Text;
                            cmd.Parameters.Add("@DM_City", SqlDbType.VarChar).Value = cmb_city.Text;
                            cmd.Parameters.Add("@DM_contactNo", SqlDbType.VarChar).Value = txt_ContactNo.Text;
                            cmd.Parameters.Add("@DM_GSTIN", SqlDbType.VarChar).Value = txt_GSTIN.Text;
                            cmd.Parameters.Add("@DM_State", SqlDbType.VarChar).Value = cmb_state.Text;
                            cmd.Parameters.Add("@DM_SCode", SqlDbType.VarChar).Value = txt_StateCode.Text;
                            cmd.Parameters.Add("@DM_OB", SqlDbType.Decimal).Value = txt_ob.Text;
                            cmd.Parameters.Add("@DM_Branch", SqlDbType.Int).Value = cmb_Branch.SelectedValue.ToString();//dbfunction.Branch;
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

        public void fetch_record()
        {
            try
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
                DataTable dt = dbfunction.getTable("pr_fetch_Dealer_Master '" + status.ToString() + "','" + cmb_Branch.SelectedValue.ToString() + "'");
                dbfunction.Query_Label = "pr_fetch_Dealer_Master";
                dataGridView1.DataSource = dt;
                dataGridView1.Columns[0].Width = 80;
                dataGridView1.Columns[1].Width = 80;
                dataGridView1.Columns[2].Width = 80;
                dataGridView1.Columns["ID"].Visible = false;
                if (radioButton1.Checked == true)
                {
                    dataGridView1.Columns[0].Visible = true;
                    dataGridView1.Columns[1].Visible = true;
                    dataGridView1.Columns[2].Visible = false;
                }
                if (radioButton2.Checked == true)
                {
                    dataGridView1.Columns[0].Visible = false;
                    dataGridView1.Columns[1].Visible = false;
                    dataGridView1.Columns[2].Visible = true;
                }
            }
            catch { }
        }

        private void getbackcolor()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from colors");
                if (dt.Rows.Count > 0)
                {
                    try
                    {
                        this.BackColor = Color.FromArgb(Convert.ToInt32(dt.Rows[0]["BG_Color"].ToString(), 16));
                    }
                    catch
                    {
                        this.BackColor = Color.FromName(dt.Rows[0]["BG_Color"].ToString());
                    }
                    try
                    {
                        dataGridView1.BackgroundColor = Color.FromArgb(Convert.ToInt32(dt.Rows[0]["Grid_color"].ToString(), 16));
                    }
                    catch
                    {
                        dataGridView1.BackgroundColor = Color.FromName(dt.Rows[0]["Grid_color"].ToString());
                    }
                }
            }
            catch { }
        }

        public void clear()
        {
            id = 0;
            fetch_combo();
            txt_ContactNo.Text = "";
            txt_address.Text = "";
            cmb_city.Text = "";
            cmb_name.Text = "";
            txt_ob.Text = "";
            txt_GSTIN.Text = "";
            txt_StateCode.Text = "";
            cmb_name.Focus();
        }


        private void DealerMaster_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void DealerMaster_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void DealerMaster_Load(object sender, EventArgs e)
        {
            radioButton1.Checked = true;
            fetch_state();
            fetch_combo();
            fetch_branch();
            fetch_record();
        }

        public void fetch_branch()
        {
            try
            {
                DataTable dt = dbfunction.getTable("pr_fetch_Master_For_Branch '" + dbfunction.Branch + "'");
                cmb_Branch.DataSource = dt;
                cmb_Branch.DisplayMember = "Branch_Code";
                cmb_Branch.ValueMember = "Branch_id";
                cmb_Branch.SelectedIndex = 0;

                if (dbfunction.Branch == "0")
                {
                    lbl_Branch.Visible = false;
                    cmb_Branch.Visible = false;
                    dataGridView1.Columns["Branch"].Visible = false;
                }
            }
            catch { }
        }
        public void fetch_state()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select * from state_master");
                cmb_state.DataSource = dt;
                cmb_state.DisplayMember = "State_Name";
                cmb_state.ValueMember = "State_ID";
                cmb_state.SelectedIndex = -1;
            }
            catch { }
        }

        public void fetch_combo()
        {
            try
            {
                DataTable dt = dbfunction.getTable("select distinct DM_city from Dealer_master where DM_status='A'");
                cmb_city.DataSource = dt;
                cmb_city.DisplayMember = "DM_city";
                cmb_city.ValueMember = "DM_city";
                cmb_city.SelectedIndex = -1;
            }
            catch { }
            try
            {
                DataTable dt = dbfunction.getTable("select distinct DM_name from Dealer_master where DM_status='A'");
                cmb_name.DataSource = dt;
                cmb_name.DisplayMember = "DM_name";
                cmb_name.ValueMember = "DM_name";
                cmb_name.SelectedIndex = -1;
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
                DataTable dt = dbfunction.getTable("select * from state_master where State_id='" + cmb_state.SelectedValue.ToString() + "'");
                txt_StateCode.Text = dt.Rows[0]["State_code"].ToString();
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
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "Dealer like '%" + textBox1.Text + "%'";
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
                    DataTable dt = dbfunction.getTable("select * from Dealer_master where DM_ID='" + id.ToString() + "'");
                    if (dt.Rows.Count > 0)
                    {
                        if (dbfunction.Branch != "0")
                        {
                            cmb_Branch.Text = dataGridView1.Rows[e.RowIndex].Cells["Branch"].Value.ToString();
                        }
                        txt_address.Text = dt.Rows[0]["DM_address"].ToString();
                        txt_ContactNo.Text = dt.Rows[0]["DM_ContactNo"].ToString();
                        cmb_city.Text = dt.Rows[0]["DM_City"].ToString();
                        cmb_name.Text = dt.Rows[0]["DM_Name"].ToString();
                        txt_GSTIN.Text = dt.Rows[0]["DM_GSTIN"].ToString();
                        txt_ob.Text = dt.Rows[0]["DM_OB"].ToString();
                        cmb_state.Text = dt.Rows[0]["DM_State"].ToString();
                    }
                    else
                    {
                        id = 0;
                    }
                }
                if (e.ColumnIndex == 1)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Delete Dealer Details Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("update Dealer_master set DM_Status='D' where DM_ID='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        fetch_record();
                    }
                }
                if (e.ColumnIndex == 2)
                {
                    DialogResult result = MessageBox.Show("Do You Want to Re-Active Dealer User Press YES", "Alcove", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        dbfunction.getTable("update Dealer_master set DM_Status='A' where DM_ID='" + dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString() + "'");
                        fetch_record();
                    }
                }
            }
            catch { }
        }

        private void DealerMaster_Paint(object sender, PaintEventArgs e)
        {
            //e.Graphics.DrawRectangle(new Pen(Color.DarkGreen, 5), this.DisplayRectangle);
        }

        private void txt_ob_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void cmb_Branch_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetch_record();
        }
    }
}

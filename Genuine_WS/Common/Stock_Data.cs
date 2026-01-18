using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Genuine_WS;
using Genuine_WS.Common;

namespace Genuine_ERP.Common_Data
{
    public partial class Stock_Data : Form
    {
        public Stock_Data()
        {
            InitializeComponent();
           
        }

        private void Stock_Data_Load(object sender, EventArgs e)
        {
            load();
        }

        public void load()
        {
            dbfunction.dataload = false;

            Display();
            vinTextBox1.Focus();

            if (!(vinTextBox1.Text == ""))
            {
                filter();
            }
        }

        public void Display()
        {
            string Query = "";
            Query = SQL_Data.Product_Search_Grid;
            if (!SQL_Data.isload_PSG)
            {
                SQL_Data.dt_PSG = dbfunction.getTable(Query);
                if (SQL_Data.dt_PSG.Rows.Count > 0)
                {
                    SQL_Data.isload_PSG = true;
                }
            }
            dataGridView1.Form_Name = this.Name;
            dataGridView1.DataSource = SQL_Data.dt_PSG;
            dataGridView1._Zerovisible = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.Hide_Filter();
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.WhiteSmoke;//System.Drawing.SystemColors.GrayText;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.RoyalBlue;
            dataGridView1.Columns["ID"].Visible = false;
            dataGridView1.Columns["Item Code"].Width = 150;
            dataGridView1.Columns["Item Name"].Width = 300;
        }


        void Load_items()
        {



            vinTextBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            vinTextBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;
            AutoCompleteStringCollection col1 = new AutoCompleteStringCollection();

            
            for (int i = 0; i < dbfunction.dt_Items.Rows.Count; i++)
            {

                col1.Add(dbfunction.dt_Items.Rows[i]["Item_Name"].ToString());
            }

            vinTextBox1.AutoCompleteCustomSource = col1;


            vinTextBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            vinTextBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;
            vinTextBox1.AutoCompleteCustomSource = col1;
        }


        private void button10_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void textBoxX1_TextChanged(object sender, EventArgs e)
        {
            filter();
        }


        public void filter()
        {
            try
            {

                if (string.IsNullOrEmpty(vinTextBox1.Text))
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = string.Empty;
                }
                else
                {
                    (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = string.Format("[Item Name] like '%{0}%' or [Item Code] like '%{0}%' ", vinTextBox1.Text.Trim());
                    //(dataGridView1.DataSource as DataTable).DefaultView.RowFilter = string.Format("[Model] like '%{0}%'   ", vinTextBox1.Text.Trim());
                }


                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    if (decimal.Parse(dataGridView1.Rows[i].Cells["Stock"].Value.ToString()) <= 0)
                    {

                        dataGridView1.Rows[i].DefaultCellStyle.BackColor = Color.LightPink;

                    }

                }

            }
            catch (Exception ex)
            {

            }
        }

        private void vinTextBox1_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Down)
            {

                next_down();
            }


            if (e.KeyCode == Keys.Up)
            {
                next_up();
            }

            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    load__data(); 
                    
                }
                catch { }
            }
        }



        public void load__data()
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                dbfunction.Item_ID = dataGridView1.SelectedRows[0].Cells["ID"].Value.ToString();
                dbfunction.Item_Name = dataGridView1.SelectedRows[0].Cells["Item Name"].Value.ToString();


                dbfunction.Item_Code = dataGridView1.SelectedRows[0].Cells["Item Code"].Value.ToString();

                dbfunction.dataload = true;
                this.Hide();
            }
            else
            {
            }
        }


        private void next_down()
        {
            try
            {
                if (dataGridView1.Rows.Count >= 1)
                {
                    int i = dataGridView1.CurrentRow.Index + 1;
                    if (i >= -1 && i < dataGridView1.Rows.Count)
                        dataGridView1.CurrentCell = dataGridView1.Rows[i].Cells[1];
                }
            }
            catch { }
        }


        private void next_up()
        {
            try
            {
                if (dataGridView1.Rows.Count >= 1)
                {
                    int i = dataGridView1.CurrentRow.Index - 1;
                    if (i >= -1 && i < dataGridView1.Rows.Count)
                        dataGridView1.CurrentCell = dataGridView1.Rows[i].Cells[1];
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void Stock_Data_Shown(object sender, EventArgs e)
        {
            vinTextBox1.Focus();
         //   Load_items();
        }

        private void Stock_Data_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Hide();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            load__data();
        }

        //private void Stock_Data_VisibleChanged(object sender, EventArgs e)
        //{
        //    vinTextBox1.Focus();
        //    vinTextBox1.Text = "";
        //}

        private void vinDataGrid11_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            load__data();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Ctrl.Visible == true)
            {
                Ctrl.Visible = false;
                

            }
            else
            {
                Ctrl.Visible = true;
                
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Stock_Data_Validating(object sender, CancelEventArgs e)
        {

        }


    

    }
}

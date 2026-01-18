using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
//using Maintanence_Printing_Tool;

namespace Genuine_WS.Common
{
    public partial class About : Form
    {
        public About()
        {
            InitializeComponent();
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void UpdateRevolvePlanStatus()
        {
            //DataTable dtUpdate = dbFunctions.getTable("pr_FetchCompletedStatus");
            //if (dtUpdate.Rows.Count > 0)
            //{
            //    for (int i = 0; i < dtUpdate.Rows.Count; i++)
            //    {
            //        string Status = "Completed";
            //        string PDS = dtUpdate.Rows[i]["MR_pds_no"].ToString();
            //        string Desc = dtUpdate.Rows[i]["MR_product_name"].ToString();
            //        double ReqQty = double.Parse(dtUpdate.Rows[i]["ReqQty"].ToString());
            //        double Qty = double.Parse(dtUpdate.Rows[i]["Qty"].ToString());
            //        if (ReqQty < Qty)
            //        {
            //            Status = "";
            //        }

            //        DataTable dtupdateReal = dbFunctions.getTable("pr_UpdateEvolveStatus '" + PDS + "','" + Desc + "','" + ReqQty + "','" + Status + "'");
            //    }
            //}
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void About_Load(object sender, EventArgs e)
        {
            //UpdateStatus();-
            UpdateRevolvePlanStatus();
        }

        private void UpdateStatus()
        {
                //DataTable dtPDS_Products = dbFunctions.getTable("pr_FetchMaterialRequestQtyFor_Updation_Extras");
                //if (dtPDS_Products.Rows.Count > 0)
                //{
                //    for (int i = 0; i < dtPDS_Products.Rows.Count; i++)
                //    {
                //        string PDSNo = dtPDS_Products.Rows[i]["PDSNo"].ToString();
                //        string ProductName = dtPDS_Products.Rows[i]["ItemName"].ToString();
                //        string Qty = dtPDS_Products.Rows[i]["Qty"].ToString();

                //        DataTable dtUpdate = dbFunctions.getTable("pr_UpdateEvolvingPlanCompletedQty '" + PDSNo + "','" + ProductName + "','" + Qty + "'");

                //    }
                //}

                //DataTable dtPDS_EvolvingPlan = dbFunctions.getTable("pr_UpdateEvolvingPlanCompletedStatus_Issue");
                //if (dtPDS_EvolvingPlan.Rows.Count > 0)
                //{
                //    for (int i = 0; i < dtPDS_EvolvingPlan.Rows.Count; i++)
                //    {
                //        string PDSNo = dtPDS_EvolvingPlan.Rows[i]["PDS"].ToString();
                //        string ProductName = dtPDS_EvolvingPlan.Rows[i]["Descrip"].ToString();
                //        double Qty = double.Parse(dtPDS_EvolvingPlan.Rows[i]["Qty"].ToString());
                //        double ComQty = double.Parse(dtPDS_EvolvingPlan.Rows[i]["Qty"].ToString());

                //        if (Qty <= ComQty)
                //        {
                //            DataTable dtUpdate = dbFunctions.getTable("pr_UpdateEvolvingPlanCompletedStatus_Issue '" + PDSNo + "','" + ProductName + "'");
                //        }

                    
                //}
            
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

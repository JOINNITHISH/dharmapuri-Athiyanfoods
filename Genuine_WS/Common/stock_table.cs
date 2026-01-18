using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace Genuine_WS.Common
{
    class stock_table
    {
        //pr_insert_product_master
        //Purchase Submit bill la
        //Sales Submit bill la
        public static void fetch_stock(int branch, int Prodid, int godown, string serialno, string Purcode, decimal pcqty)
        {
            string condt = "";
            if (serialno != "")
            {
                condt = " and stk_serialno='" + serialno.ToString() + "'";
            }
            if (Purcode != "")
            {
                condt = " and stk_barcode='" + Purcode.ToString() + "'";
            }
            dt = dbfunction.getTable("select * from (select 1 as sno,stk_prodid as ProdID,stk_barcode as Barcode,convert(decimal(18,2),isnull(sum(((STK_QtyIN/STK_PQtyIN)-(STK_QtyOUT/STK_PQtyOut))),0))*" + pcqty + " as Stock, " +
                            "stk_rate,stk_prate/"+pcqty+" as stk_prate,stk_gst,stk_mrp,stk_pcs,stk_serialno from Stock_Table where stk_prodid='" + Prodid.ToString() + "' and STK_Branch='" + branch.ToString()
                            + "' and stk_godown='" + godown.ToString() + "' " + condt + " group by stk_serialno,stk_barcode,stk_prodid,stk_rate,stk_prate,stk_gst,stk_mrp,stk_pcs) as x where Stock>0 union all " +
                            "select 2 as sno,PM_id as ProdID,'' as Barcode,100000 as Stock,pm_rate as stk_rate,pm_purprice as stk_prate,pm_gst as stk_gst,pm_mrpprice as stk_mrp,pm_nqty as stk_pcs,'' as stk_serialno from Product_Master where pm_id='" + 
                            Prodid.ToString() + "' order by sno asc");
        }

        public static DataTable dt = new DataTable();
        public static void ins_stock(string prodid,string status,string qty,string pcqty,string date,string godown,
            //string srate,string rate,string gst,
            string billtype,string branch,string partyid,string invno,string barcode,string size,string uniqno,string id)
        {
            try
            {
                //dbfunction.getTable("delete from stock_table where stk_uniqno='" + uniqno + "' and stk_tstatus='" + transtype + "'");
                //if (transtype == "PRODUCT MASTER")
                //{
                //    dbfunction.getTable("insert into stock_table ((select isnull(max(stk_id),0)+1 from Stock_Table),pm_id,0,0,0,'A',pm_OB,1,0,1,'A',getdate()," +
                //        "getdate(),1,0,1,'','',pm_purprice,pm_GST,pm_nqty,1,1,0,'OB',pm_mrpprice,'OB'+convert(varchar,pm_id),pm_ARate,'',''," +
                //        "'O'+right(convert(varchar,getdate(),112),6)+convert(varchar,pm_id),'' from product_master where pm_pid='"+uniqno.ToString()+"')");
                //}
             
                //Purchase Separate Entry
                DataTable dbarcode = dbfunction.getTable("select isnull(max(stk_id),0)+1 from stock_table");
                int stkid = int.Parse(dbarcode.Rows[0][0].ToString());

                DataTable dt= dbfunction.dt_product.Select("pm_id='" + prodid.ToString() + "'").CopyToDataTable();
                if (id == "0")
                {
                    id=stkid.ToString();
                }
                string query = "update stock_table set stk_prate='" + dt.Rows[0]["pm_purprice"].ToString() + "',stk_size='" + size
                    + "' where stk_barcode='" + barcode + "' and stk_prodid='" + prodid.ToString() + "' ";
                query += "insert into stock_table values('" + stkid.ToString() + "','" + prodid.ToString() + "','" + stkid.ToString() + "','" +
                     id.ToString() + "','" + stkid.ToString() + "','" + status + "','" + qty + "','" + pcqty + "',0,1,'A','" + date + "',getdate(),'" + godown + "','" +
                     dt.Rows[0]["pm_rate"].ToString() + "','" + dbfunction.userid + "',null,null,'" + dt.Rows[0]["pm_purprice"].ToString() + "','" +
                     dt.Rows[0]["pm_gst"].ToString() + "','" + pcqty + "','" + billtype + "','" + branch
                     + "','" + partyid + "','" + invno + "','" + dt.Rows[0]["pm_mrpprice"].ToString() + "','" + uniqno + "','" + dt.Rows[0]["pm_rate"].ToString() + "','','','" + 
                     barcode + "','" + size + "') ";
                dbfunction.getTable(query);
            }
            catch { }
        }

        public static void ins_dc(int branch, int prodid, decimal qty, string date, string uniqno,decimal srate,string status,string recid,
            int branchto,int godown,int dc_godownto,decimal pcqty,string invno,string uom,string serialno,int purid,string Purcode)
        {
            try
            {
                if (pcqty == 0)
                {
                    pcqty = 1;
                }
                fetch_stock(branch, prodid, godown, serialno, Purcode,pcqty);
                string query = "";
                //DataTable dt = dstock.Select("ProdID='" + prodid.ToString() + "'").CopyToDataTable();
                DataTable d_stkid = dbfunction.getTable("select isnull(max(stk_id),0)+1 from Stock_Table");
                int id = int.Parse(d_stkid.Rows[0][0].ToString());
                if (recid == "0")
                {
                    recid = id.ToString();
                }
                for (int s = 0; s < dt.Rows.Count; s++)
                {
                    decimal stkqty = decimal.Parse(dt.Rows[s]["Stock"].ToString());
                    decimal tally_qty = 0m;
                    if (stkqty >= qty)
                    {
                        tally_qty = qty;
                    }
                    else
                    {
                        tally_qty = stkqty;
                    }
                    if (status != "R")
                    {
                        query += "insert into Stock_Table values ('" + id.ToString() + "','" + prodid.ToString() + "','" + purid.ToString() + "','" + recid.ToString() + "','" +
                            recid.ToString() + "','" + status.ToString() + "',0,1,'" + tally_qty.ToString() + "','" + pcqty.ToString() + "','A','" + date.ToString() + "',getdate(),'" + godown.ToString() + "','" + dt.Rows[s]["stk_rate"].ToString() + "','" + dbfunction.userid + "',null,getdate(),'" +
                            dt.Rows[s]["stk_prate"].ToString() + "','" + dt.Rows[s]["stk_gst"].ToString() + "','" + dt.Rows[s]["stk_pcs"].ToString() + "',1,'" + branch.ToString()
                            + "',0,'" + invno.ToString() + "','" + dt.Rows[s]["stk_mrp"].ToString() + "','" + uniqno.ToString() + "','" + srate.ToString() + "','','" + serialno + "','" +
                            dt.Rows[s]["Barcode"].ToString() + "','" + uom.ToString() + "') ";
                    }
                    if (status == "D" || status=="R")
                    {
                        id += 1;
                        query += "insert into Stock_Table values ('" + id.ToString() + "','" + prodid.ToString() + "',0,'" + recid.ToString() + "','" +
                         recid.ToString() + "','" + status.ToString() + "','" + tally_qty.ToString() + "','" + pcqty.ToString() + "',0,1,'A','" + date.ToString() + "',getdate(),'" + dc_godownto.ToString() + "','" + dt.Rows[s]["stk_rate"].ToString() + "','" + dbfunction.userid + "',null,getdate(),'" +
                         dt.Rows[s]["stk_prate"].ToString() + "','" + dt.Rows[s]["stk_gst"].ToString() + "','" + dt.Rows[s]["stk_pcs"].ToString() + "',1,'" + branchto.ToString()
                         + "',0,'" + uniqno.ToString() + "','" + dt.Rows[s]["stk_mrp"].ToString() + "','" + uniqno.ToString() + "','" + srate.ToString() + "','','" + serialno + "','" +
                         dt.Rows[s]["Barcode"].ToString() + "','" + uom.ToString() + "') ";
                    }
                    id += 1;
                    qty -= tally_qty;
                    if (qty <= 0)
                    {
                        break;
                    }
                }
                dbfunction.getTable(query);
            }
            catch { }
        }

        public static void del_stk(string status,string id)
        {
            dbfunction.getTable("delete from stock_table where stk_tstatus='" + status.ToString() + "' and stk_tid='" + id.ToString() + "'");
        }
    }
}

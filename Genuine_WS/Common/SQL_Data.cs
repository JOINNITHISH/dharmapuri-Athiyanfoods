using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace Genuine_WS.Common
{
    class SQL_Data
    {
        public static Boolean isload_PSG = false;
        public static DataTable dt_PSG = null;

        public static Boolean isload_PD = false;
        public static DataTable dt_PD = null;

        public static Boolean isload_CD = false;
        public static DataTable dt_CD = null;

        public static Boolean isload_CSG = false;
        public static DataTable dt_CSG = null;

        public static string PData = "";
        public static string Product_Search_Grid = "select pm_id as ID,pm_Code as [Item Code],pm_name as [Item Name],pm_mrpprice as MRP,pm_ARate as Rate,0 as Stock from Product_Master where pm_Status='A'";

        public static string User_Data = "select useriid as ID,username as Name from user_mst where user_status='A'";

        public static string User_Data2 = "select 0 as ID,'ALL' as Name UNION ALL select useriid as ID,username as Name from user_mst where user_status='A' order by ID asc";

        public static string Product_Data = "SELECT PM_id ,PM_maxid ,pm_name ,pm_tname ,pm_brand ,pm_UOM ,pm_hsncode ,pm_nqty ,pm_purprice ,pm_mrpprice ,pm_ARate ,pm_AMargin ,pm_AMarginrs ,pm_BRate ,pm_BMargin ,pm_BMarginrs ,pm_CRate ,pm_CMargin ,pm_CMarginrs ,pm_DRate ,pm_DMargin ,pm_DMarginrs ,pm_GST ,pm_Cess ,pm_EmpCom ,pm_AGCom ,pm_Status ,pm_date ,pm_type ,pm_branch ,pm_OB ,pm_Code ,pm_ratetype ,pm_GroupID ,pm_code as pm_barcode ,pm_ARate as pm_rate FROM Product_Master where pm_Status='A'";

        public static string Customer_Data = "SELECT Cus_ID ,Cus_maxid ,Cus_Name ,Cus_Address ,Cus_City ,Cus_ContactNo ,Cus_GSTIN ,Cus_State ,Cus_SCode ,Cus_OB ,Cus_Status ,Cus_date ,Cus_Branch ,Cus_type ,Cus_Code ,Cus_disc ,Cus_Route ,Cus_SL ,Cus_FL ,Cus_PL ,Cus_PStatus ,Cus_Addr2 ,0 as cus_shipto , Cus_vPincode as  cus_pincode ,cus_distance ,'' as cus_email FROM Customer_Master";

        public static string Customer_Search_Data = "select Cus_Id as ID,cus_name as Party,Cus_Address as Address,Cus_City as City,Cus_ContactNo as ContactNo,Cus_GSTIN as GSTIN,Cus_State as State,Cus_type as PType,Cus_OB as OB,Cus_Disc as Disc,Cus_Route as RouteName,cus_pstatus as PStatus,cus_branch as Branch from Customer_master where Cus_status='A' order by Cus_Route,Cus_Code asc  ";



        public static void Post_balance(string Voucher, string CusId, string Date, string UserId, string Acc_ID)
        {
            try
            {
                string Query = " select   convert(decimal(18, 2), " +
                " round(sum(((((sal_qty * sal_rate)) - (((sal_qty * sal_rate)) * (Sal_DiscPer + sal_PDiscper + Sal_ODiscPer) / 100) " +
                " - (Sal_DiscAmt + Sal_ODiscAmt) + (((((sal_qty * sal_rate)) - (((sal_qty * sal_rate)) * " +
                " (Sal_DiscPer + sal_PDiscper + Sal_ODiscPer) / 100) - (Sal_DiscAmt + Sal_ODiscAmt)) * (sal_gst + sal_cess) / 100)))) - isnull((Sal_TDisc), 0) + isnull((sal_freight), 0)), 0)) " +
                " from sales LEFT outer join Customer_Master on cus_id = Sal_Cusid and cus_branch = sal_branch " +
                " left outer join Branch_Master on branch_id = sal_branch " +
                " where sal_Billno='" + Voucher.ToString() + "' and convert(varchar, sal_date,112)='" + Date.ToString() + "' and sal_branch='1' and sal_accid='" + Acc_ID.ToString() + "'";

                DataTable dt = dbfunction.getTable(Query);

                string Total = dt.Rows[0][0].ToString();


                dbfunction.getTable("pr_insert_Balance '" + CusId.ToString() + "','" + Voucher.ToString() + "','" + Date.ToString()
                    + "','1','SALES','" + Date.ToString() + "','" + Total.ToString() + "','0',0,'S','CREDIT','" +
                    Voucher.ToString() + "','SALES BILL','','" + UserId.ToString() + "','B',0,'" +
                    Voucher.ToString() + "','" + Acc_ID.ToString() + "','" + CusId.ToString() + "'");
            }
            catch (Exception ex) { }

        }

        public static string getdate()
        {
            string Data = "";
            Data = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString("dd-MMM-yyyy hh:mm:ss tt");
            return Data;
        }


        public static string getodt()
        {
            string Data = "";
            Data = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString("yyyyMMdd");
            return Data;
        }
    }
}

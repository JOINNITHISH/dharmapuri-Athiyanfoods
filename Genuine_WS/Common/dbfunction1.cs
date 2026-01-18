using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace Genuine_WS
{
    class dbfunction1
    {
        public static string connection1 = System.Configuration.ConfigurationSettings.AppSettings["ConStr1"];
        public static string db_id1 = "0";
        public static SqlConnection db_con1 = new SqlConnection();
        public static DataTable getTable(string sqlQuery)
        {
            DataTable dt = new DataTable();
            try
            {
                if (db_id1 == "0")
                {
                    SqlConnection con = new SqlConnection(connection1);
                    db_con1 = con;
                }

                SqlCommand cmd = new SqlCommand(sqlQuery, db_con1);
                if (db_id1 == "0")
                {
                    db_id1 = "1";
                    cmd.Connection.Open();
                }
                SqlDataAdapter sqlDA = new SqlDataAdapter(cmd);
                sqlDA.Fill(dt);
                //cmd.Connection.Close();
            }
            catch
            {

            }
            return dt;
        }

    }
}

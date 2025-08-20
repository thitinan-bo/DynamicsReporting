using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ConnectDB
/// </summary>
public class ConnectDB
{
    public const string KEY = "vpkdi^h]v'5k,googlef^lb8iy[55555";
    public const string SULT = ",u-o,vp^j.9hF9Ut";

    //public string ConnEventGameRAN = MISCoreLibrary.ClsDecrypt.DecryptURL_STD(ConfigurationManager.ConnectionStrings["EventGameRAN"].ConnectionString, KEY, SULT);
    public string ConnGameCenter = "Data Source=TASPMIS-ASSTHI\\SQLEXPRESS;Initial Catalog=GameCenter;Integrated Security=SSPI;";


    public ConnectDB()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public List<ReturnDataEvent> HistoryGetItem(int UserIdx, int EventIdx)
    {
        List<ReturnDataItem> data = new List<ReturnDataItem>();
        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnGameCenter);
        SqlCommand sqlComm = new SqlCommand("usp_LuckySpin_Sel_History_UserGetItem", sqlConn);
        int i = 1;
        try
        {
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@i_UserIdx", SqlDbType.Int);
            parameter[0].Value = UserIdx;

            parameter[1] = new SqlParameter("@i_EventIdx", SqlDbType.Int);
            parameter[1].Value = EventIdx;
            sqlComm.Parameters.AddRange(parameter);

            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlAdap = new SqlDataAdapter(sqlComm);
            sqlAdap.Fill(resultData);
            sqlConn.Close();

            if (resultData.Tables[0].Rows.Count != 0)
            {
                foreach (DataRow row in resultData.Tables[0].Rows)
                {
                    ReturnDataItem result = new ReturnDataItem();

                    result.Idx = i;
                    result.UserIdx = Convert.ToInt32(row["UserIdx"]);
                    result.UserID = row["UserID"].ToString();
                    result.ItemID = Convert.ToInt32(row["ItemID"]);
                    result.ItemName = row["ItemName"].ToString();
                    result.ItemCodeIdx = Convert.ToInt32(row["ItemCodeIdx"]);
                    result.ItemCode = row["ItemCode"].ToString();
                    result.EventIdx = Convert.ToInt32(row["EventIdx"]);
                    result.UserGetDate = Convert.ToDateTime(row["UserGetDate"]);
                    data.Add(result);
                    i++;
                }
            }

            return data;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            sqlConn.Close();
            sqlConn.Dispose();
            sqlComm.Dispose();
            sqlAdap.Dispose();
        }
    }

}
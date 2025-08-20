using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;


public class ConAuLuckySpin : ConnectDB
{

    public string ConnEventGameAU = MISCoreLibrary.ClsDecrypt.DecryptURL_STD(ConfigurationManager.ConnectionStrings["EventGameAU"].ConnectionString, KEY, SULT);


    public ReturnEventAULuckySpin EventAULuckySpin(string UserID, int EventNum)
    {
        ReturnEventAULuckySpin data = new ReturnEventAULuckySpin();
        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnEventGameAU);
        SqlCommand sqlComm = new SqlCommand("sp_getEventAuditionLuckySpin", sqlConn);
        try
        {
            SqlParameter[] parameter = new SqlParameter[4];
            parameter[0] = new SqlParameter("@i_userID", SqlDbType.VarChar, 30);
            parameter[0].Value = UserID;

            parameter[1] = new SqlParameter("@i_eventNum", SqlDbType.Int);
            parameter[1].Value = EventNum;

            parameter[2] = new SqlParameter("@o_result", SqlDbType.Int);
            parameter[2].Direction = ParameterDirection.Output;

            parameter[3] = new SqlParameter("@o_return", SqlDbType.Int);
            parameter[3].Direction = ParameterDirection.Output;
            sqlComm.Parameters.AddRange(parameter);

            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlComm.ExecuteNonQuery();
            sqlConn.Close();

            if (sqlComm.Parameters["@o_return"].Value != null)
            {
                switch (Convert.ToInt32(sqlComm.Parameters["@o_return"].Value))
                {
                    case 0:
                        data.EventAULuckySpin = ResultEventAULuckySpin.Success;
                        data.Condition = Convert.ToInt32(sqlComm.Parameters["@o_result"].Value);
                        break;
                    case 1:
                        data.EventAULuckySpin = ResultEventAULuckySpin.Fail;
                        data.Condition = Convert.ToInt32(sqlComm.Parameters["@o_result"].Value);
                        break;
                    case 2:
                        data.EventAULuckySpin = ResultEventAULuckySpin.UserNotFound;
                        break;
                    case 3:
                        data.EventAULuckySpin = ResultEventAULuckySpin.EventNumInvalid;
                        break;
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
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for CheckDataRan
/// </summary>
public class CheckDataRan : ConnectDB
{
    string ConnRanEventDB = String.Empty;

    public CheckDataRan()
    {
        ConnRanEventDB = MISCoreLibrary.ClsDecrypt.DecryptURL_STD(ConfigurationManager.ConnectionStrings["ConnRanEventDB"].ConnectionString, KEY, SULT);
    }


    public ReturnDataRan Ran_CheckCharater_MAXLevel(string userID)
    {
        ReturnDataRan Resultdata = new ReturnDataRan() { resultData = ResultDataRan.ElseError, Chaname = String.Empty, MaxLevel = "0" };
        DataSet ds = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnRanEventDB);
        SqlCommand sqlComm = new SqlCommand("sp_CheckCharater_MAXLevel_byID", sqlConn);
        try
        {
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@i_UserID", SqlDbType.VarChar, 55);
            parameter[0].Value = userID;

            parameter[1] = new SqlParameter("@o_return", SqlDbType.Int);
            parameter[1].Direction = ParameterDirection.Output;

            sqlComm.Parameters.AddRange(parameter);
            if (sqlConn.State == ConnectionState.Open)
            {
                sqlConn.Close();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlConn.Open();

            sqlAdap = new SqlDataAdapter(sqlComm);
            sqlAdap.Fill(ds);
            if (ds.Tables.Count > 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {

                        Resultdata.Chaname = row["Chaname"].ToString();
                        Resultdata.MaxLevel = row["MaxLevel"].ToString();

                        if (sqlComm.Parameters["@o_return"].Value != null && sqlComm.Parameters["@o_return"].Value != DBNull.Value)
                        {
                            switch (Convert.ToInt32(sqlComm.Parameters["@o_return"].Value))
                            {
                                case 0:
                                    Resultdata.resultData = ResultDataRan.success;
                                    break;
                                case 1:
                                    Resultdata.resultData = ResultDataRan.UserInvalid;
                                    break;
                                case 2:
                                    Resultdata.resultData = ResultDataRan.UserNotFound;
                                    break;
                                case 3:
                                    Resultdata.resultData = ResultDataRan.CharacterNotFound;
                                    break;
                                case 99:
                                    Resultdata.resultData = ResultDataRan.ElseError;
                                    break;
                            }
                        }
                    }
                }

            }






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
        return Resultdata;
    }


}
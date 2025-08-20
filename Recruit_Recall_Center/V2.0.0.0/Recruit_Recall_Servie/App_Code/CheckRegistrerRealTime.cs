using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for CheckRegistrerRealTime
/// </summary>
public class CheckRegistrerRealTime
{

    public const string KEY = "vpkdi^h]v'5k,googlef^lb8iy[55555";
    public const string SULT = ",u-o,vp^j.9hF9Ut";

    public const string FORMATPROC = "dd-MMM-yyyy";

    string ConnPlayParkDB = String.Empty;
    string ConnFBSocialDB = String.Empty;
    string ConnGGSocialDB = String.Empty;



    public CheckRegistrerRealTime()
    {
        ConnPlayParkDB = MISCoreLibrary.ClsDecrypt.DecryptURL_STD(ConfigurationManager.ConnectionStrings["ConnPlayParkDB"].ConnectionString, KEY, SULT);
        ConnFBSocialDB = MISCoreLibrary.ClsDecrypt.DecryptURL_STD(ConfigurationManager.ConnectionStrings["ConnFBSocialDB"].ConnectionString, KEY, SULT);
        ConnGGSocialDB = MISCoreLibrary.ClsDecrypt.DecryptURL_STD(ConfigurationManager.ConnectionStrings["ConnGGSocialDB"].ConnectionString, KEY, SULT);

    }

    ///////////////Check Registrer //////////
    public ReturnCheckRegister CheckRegisterPlayPark(string UserID, string StartDate, string EndDate)
    {

        ReturnCheckRegister Resultdata = new ReturnCheckRegister();
        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnPlayParkDB);
        SqlCommand sqlComm = new SqlCommand("sp_CheckRegisterEventByUserID", sqlConn);

        try
        {

            sqlComm.Parameters.Add("@i_UserID", SqlDbType.VarChar, 50).Value = UserID;
            sqlComm.Parameters["@i_UserID"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_StarDate", SqlDbType.VarChar, 16).Value = StartDate;
            sqlComm.Parameters["@i_StarDate"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_EndDate ", SqlDbType.VarChar, 16).Value = EndDate;
            sqlComm.Parameters["@i_EndDate "].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@o_return", SqlDbType.TinyInt);
            sqlComm.Parameters["@o_return"].Direction = ParameterDirection.Output;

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
                        Resultdata = ReturnCheckRegister.CanJoin;
                        break;
                    case 1:
                        Resultdata = ReturnCheckRegister.CanNotJoin;
                        break;
                    default:
                        Resultdata = ReturnCheckRegister.OtherError;
                        break;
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

    public ReturnCheckRegister CheckRegisterFB(string UserID, string StartDate, string EndDate)
    {

        ReturnCheckRegister Resultdata = new ReturnCheckRegister();
        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnFBSocialDB);
        SqlCommand sqlComm = new SqlCommand("sp_CheckRegisterEventByUserID", sqlConn);

        try
        {

            sqlComm.Parameters.Add("@i_UserID", SqlDbType.VarChar, 50).Value = UserID;
            sqlComm.Parameters["@i_UserID"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_StarDate", SqlDbType.VarChar, 16).Value = StartDate;
            sqlComm.Parameters["@i_StarDate"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_EndDate ", SqlDbType.VarChar, 16).Value = EndDate;
            sqlComm.Parameters["@i_EndDate "].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@o_return", SqlDbType.TinyInt);
            sqlComm.Parameters["@o_return"].Direction = ParameterDirection.Output;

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
                        Resultdata = ReturnCheckRegister.CanJoin;
                        break;
                    case 1:
                        Resultdata = ReturnCheckRegister.CanNotJoin;
                        break;
                    default:
                        Resultdata = ReturnCheckRegister.OtherError;
                        break;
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

    public ReturnCheckRegister CheckRegisterGG(string UserID, string StartDate, string EndDate)
    {

        ReturnCheckRegister Resultdata = new ReturnCheckRegister();
        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnGGSocialDB);
        SqlCommand sqlComm = new SqlCommand("sp_CheckRegisterEventByUserID", sqlConn);

        try
        {

            sqlComm.Parameters.Add("@i_UserID", SqlDbType.VarChar, 50).Value = UserID;
            sqlComm.Parameters["@i_UserID"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_StarDate", SqlDbType.VarChar, 16).Value = StartDate;
            sqlComm.Parameters["@i_StarDate"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_EndDate ", SqlDbType.VarChar, 16).Value = EndDate;
            sqlComm.Parameters["@i_EndDate "].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@o_return", SqlDbType.TinyInt);
            sqlComm.Parameters["@o_return"].Direction = ParameterDirection.Output;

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
                        Resultdata = ReturnCheckRegister.CanJoin;
                        break;
                    case 1:
                        Resultdata = ReturnCheckRegister.CanNotJoin;
                        break;
                    default:
                        Resultdata = ReturnCheckRegister.OtherError;
                        break;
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
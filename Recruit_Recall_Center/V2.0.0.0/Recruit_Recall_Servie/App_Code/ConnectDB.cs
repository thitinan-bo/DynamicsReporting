using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;


public class ConnectDB
{


    public const string KEY = "vpkdi^h]v'5k,googlef^lb8iy[55555";
    public const string SULT = ",u-o,vp^j.9hF9Ut";
    CultureInfo us = System.Globalization.CultureInfo.GetCultureInfo("en-US");
    public const string FORMATPROC = "dd-MMM-yyyy";

    string ConnEventDB = String.Empty;
    string ConnRanEventDB = String.Empty;
    string ConnGameDW = String.Empty;

    public ConnectDB()
    {

        ConnEventDB = MISCoreLibrary.ClsDecrypt.DecryptURL_STD(ConfigurationManager.ConnectionStrings["ConEvent"].ConnectionString, KEY, SULT);
        ConnGameDW = MISCoreLibrary.ClsDecrypt.DecryptURL_STD(ConfigurationManager.ConnectionStrings["ConnGameDW"].ConnectionString, KEY, SULT);
    }

    public ReturnDataEvent GetDataEvent(int EventID)
    {

        ReturnDataEvent Resultdata = new ReturnDataEvent();
        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnEventDB);
        SqlCommand sqlComm = new SqlCommand("usp_Recruit_Sel_Event", sqlConn);

        try
        {

            sqlComm.Parameters.Add("@i_EventID", SqlDbType.Int).Value = EventID;
            sqlComm.Parameters["@i_EventID"].Direction = ParameterDirection.Input;

            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlAdap = new SqlDataAdapter(sqlComm);
            sqlAdap.Fill(resultData);

            if (resultData.Tables[0].Rows.Count != 0)
            {
                foreach (DataRow row in resultData.Tables[0].Rows)
                {
                    Resultdata.EventID = Convert.ToInt32(row["EventID"]);
                    Resultdata.GameServiceID = Convert.ToInt32(row["GameServiceID"]);
                    Resultdata.EventName = row["EventName"].ToString();
                    Resultdata.TitleNewUserUrl = row["TitleNewUserUrl"].ToString();
                    Resultdata.TitleWelcomeUrl = row["TitleWelcomeUrl"].ToString();
                    Resultdata.EventDesc = row["EventDesc"].ToString();
                    Resultdata.LinkGetItem = row["LinkGetItem"].ToString();

                    switch (Convert.ToInt32(row["StatusEvent"]))
                    {
                        case 1:
                            Resultdata.EventStatus = ResultEventStatus.Open;
                            break;
                        case 0:
                            Resultdata.EventStatus = ResultEventStatus.CloseEvent;
                            break;
                        default:
                            Resultdata.EventStatus = ResultEventStatus.ElseError;
                            break;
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


    public List<ReturnDataEvent> AdminGetDataEvent(int EventID)
    {
        List<ReturnDataEvent> resultDataEvent = new List<ReturnDataEvent>();
        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnEventDB);
        SqlCommand sqlComm = new SqlCommand("usp_Recruit_Sel_Event", sqlConn);

        try
        {

            sqlComm.Parameters.Add("@i_EventID", SqlDbType.Int).Value = EventID;
            sqlComm.Parameters["@i_EventID"].Direction = ParameterDirection.Input;

            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlAdap = new SqlDataAdapter(sqlComm);
            sqlAdap.Fill(resultData);

            if (resultData.Tables[0].Rows.Count != 0)
            {
                foreach (DataRow row in resultData.Tables[0].Rows)
                {
                    ReturnDataEvent returnEvent = new ReturnDataEvent();
                    returnEvent.EventID = Convert.ToInt32(row["EventID"]);
                    returnEvent.GameServiceID = Convert.ToInt32(row["GameServiceID"]);
                    returnEvent.EventName = row["EventName"].ToString();
                    returnEvent.TitleNewUserUrl = row["TitleNewUserUrl"].ToString();
                    returnEvent.TitleWelcomeUrl = row["TitleWelcomeUrl"].ToString();
                    returnEvent.EventDesc = row["EventDesc"].ToString();
                    returnEvent.LinkGetItem = row["LinkGetItem"].ToString();

                    switch (Convert.ToInt32(row["StatusEvent"]))
                    {
                        case 1:
                            returnEvent.EventStatus = ResultEventStatus.Open;
                            break;
                        case 0:
                            returnEvent.EventStatus = ResultEventStatus.CloseEvent;
                            break;
                        default:
                            returnEvent.EventStatus = ResultEventStatus.ElseError;
                            break;
                    }
                    resultDataEvent.Add(returnEvent);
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
        return resultDataEvent;
    }



    public ReturnCheckUserInfo CheckUserInfo(string UserID, int EventID)
    {
        ReturnCheckUserInfo data = new ReturnCheckUserInfo();
        DataSet resultData = new DataSet();

        SqlConnection sqlConn = new SqlConnection(ConnEventDB);
        SqlCommand sqlComm = new SqlCommand("usp_Recruit_CheckUserInfo", sqlConn);
        try
        {

            sqlComm.Parameters.Add("@i_UserID", SqlDbType.VarChar, 50).Value = UserID;
            sqlComm.Parameters["@i_UserID"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_EventID", SqlDbType.Int).Value = EventID;
            sqlComm.Parameters["@i_EventID"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@o_UserIdx", SqlDbType.Int);
            sqlComm.Parameters["@o_UserIdx"].Direction = ParameterDirection.Output;

            sqlComm.Parameters.Add("@o_EventTypeID", SqlDbType.Int);
            sqlComm.Parameters["@o_EventTypeID"].Direction = ParameterDirection.Output;


            sqlComm.Parameters.Add("@o_return", SqlDbType.Int);
            sqlComm.Parameters["@o_return"].Direction = ParameterDirection.Output;

            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlComm.ExecuteNonQuery();
            sqlConn.Close();

            if (sqlComm.Parameters["@o_UserIdx"].Value != null)
            {
                data.UserIdx = Convert.ToInt32(sqlComm.Parameters["@o_UserIdx"].Value);
            }

            if (sqlComm.Parameters["@o_EventTypeID"].Value != null)
            {
                data.EventTypeID = Convert.ToInt32(sqlComm.Parameters["@o_EventTypeID"].Value);
            }

            if (sqlComm.Parameters["@o_return"].Value != null)
            {
                switch (Convert.ToInt32(sqlComm.Parameters["@o_return"].Value))
                {
                    case 0:
                        data.UserInfo = ResultCheckUserInfo.NewUser;
                        break;
                    case 1:
                        data.UserInfo = ResultCheckUserInfo.Already;
                        break;
                    case 99:
                        data.UserInfo = ResultCheckUserInfo.ErrorOther;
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

        }
    }

    public ReturnCheckUserInfo GenUserInfo(string UserID, int EventID, int EventTypeID)
    {
        ReturnCheckUserInfo data = new ReturnCheckUserInfo();
        DataSet resultData = new DataSet();

        SqlConnection sqlConn = new SqlConnection(ConnEventDB);
        SqlCommand sqlComm = new SqlCommand("usp_Recruit_GenUserInfo", sqlConn);
        try
        {

            sqlComm.Parameters.Add("@i_UserID", SqlDbType.VarChar, 50).Value = UserID;
            sqlComm.Parameters["@i_UserID"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_EventID", SqlDbType.Int).Value = EventID;
            sqlComm.Parameters["@i_EventID"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_EventTypeID", SqlDbType.Int).Value = EventTypeID;
            sqlComm.Parameters["@i_EventTypeID"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@o_UserIdx", SqlDbType.Int);
            sqlComm.Parameters["@o_UserIdx"].Direction = ParameterDirection.Output;

            sqlComm.Parameters.Add("@o_return", SqlDbType.Int);
            sqlComm.Parameters["@o_return"].Direction = ParameterDirection.Output;




            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlComm.ExecuteNonQuery();
            sqlConn.Close();

            if (sqlComm.Parameters["@o_UserIdx"].Value != null)
            {
                data.UserIdx = Convert.ToInt32(sqlComm.Parameters["@o_UserIdx"].Value);
            }

            if (sqlComm.Parameters["@o_return"].Value != null)
            {
                switch (Convert.ToInt32(sqlComm.Parameters["@o_return"].Value))
                {
                    case 0:
                        data.UserInfo = ResultCheckUserInfo.NewUser;
                        break;
                    case 1:
                        data.UserInfo = ResultCheckUserInfo.Already;
                        break;
                    case 99:
                        data.UserInfo = ResultCheckUserInfo.ErrorOther;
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

        }
    }

    public List<ReturnHistoryUser_Condition> GetHistoryUser_Condition(int EventID, int UserIdx)
    {
        List<ReturnHistoryUser_Condition> Resultdata = new List<ReturnHistoryUser_Condition>();
        DataSet ds = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnEventDB);
        SqlCommand sqlComm = new SqlCommand("usp_Recruit_Sel_HistoryUser_Condition", sqlConn);
        try
        {

            sqlComm.Parameters.Add("@i_EventID", SqlDbType.Int).Value = EventID;
            sqlComm.Parameters["@i_EventID"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_UserIdx", SqlDbType.Int).Value = UserIdx;
            sqlComm.Parameters["@i_UserIdx"].Direction = ParameterDirection.Input;



            if (sqlConn.State == ConnectionState.Open)
            {
                sqlConn.Close();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlConn.Open();
            sqlAdap = new SqlDataAdapter(sqlComm);
            sqlAdap.Fill(ds);

            if (ds.Tables[0].Rows.Count != 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    ReturnHistoryUser_Condition ReturnHistoryUser = new ReturnHistoryUser_Condition();
                    ReturnHistoryUser.HistoryUser_GetItemID = Convert.ToInt32(row["HistoryUser_GetItemID"]);
                    ReturnHistoryUser.GetItemConditionID = Convert.ToInt32(row["GetItemConditionID"]);
                    ReturnHistoryUser.EventTypeID = Convert.ToInt32(row["EventTypeID"]);
                    ReturnHistoryUser.EventID = Convert.ToInt32(row["EventID"]);
                    ReturnHistoryUser.ConditionID = Convert.ToInt32(row["ConditionID"]);

                    if ((row["ItemID"] != null) && (row["ItemID"] != DBNull.Value))
                    {
                        ReturnHistoryUser.ItemID = Convert.ToInt32(row["ItemID"]);
                    }
                    else
                    {
                        ReturnHistoryUser.ItemID = 0;
                    }


                    ReturnHistoryUser.StarusGetItem = Convert.ToInt32(row["StarusGetItem"]);

                    ReturnHistoryUser.StartDateCondition = Convert.ToDateTime(row["StartDateCondition"].ToString());
                    ReturnHistoryUser.EndDateCondition = Convert.ToDateTime(row["EndDateCondition"].ToString());
                    ReturnHistoryUser.ConditionBannerDisplay = row["ConditionBannerDisplay"].ToString();
                    ReturnHistoryUser.ConditionPoint = Convert.ToInt32(row["ConditionPoint"]);
                    ReturnHistoryUser.UserPoint = Convert.ToInt32(row["UserPoint"]);

                    ReturnHistoryUser.ItemCode = row["ItemCode"].ToString();
                    Resultdata.Add(ReturnHistoryUser);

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

    public List<ReturnDataEventCondition> GetDataEventCondition(int EventID)
    {
        List<ReturnDataEventCondition> Resultdata = new List<ReturnDataEventCondition>();
        DataSet ds = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnEventDB);
        SqlCommand sqlComm = new SqlCommand("usp_Recruit_Sel_EventCondition", sqlConn);
        try
        {


            sqlComm.Parameters.Add("@i_EventID", SqlDbType.Int).Value = EventID;
            sqlComm.Parameters["@i_EventID"].Direction = ParameterDirection.Input;

            if (sqlConn.State == ConnectionState.Open)
            {
                sqlConn.Close();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlConn.Open();
            sqlAdap = new SqlDataAdapter(sqlComm);
            sqlAdap.Fill(ds);

            if (ds.Tables[0].Rows.Count != 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    ReturnDataEventCondition EventCondition = new ReturnDataEventCondition();

                    EventCondition.ConditionID = Convert.ToInt32(row["ConditionID"]);
                    EventCondition.EventTypeID = Convert.ToInt32(row["EventTypeID"]);


                    //if (!String.IsNullOrEmpty(row["StartDateCondition"].ToString()))
                    //{
                    //    EventCondition.StartDateCondition = row["StartDateCondition"].ToString();
                    //}

                    //if (!String.IsNullOrEmpty(row["EndDateCondition"].ToString()))
                    //{
                    //    EventCondition.EndDateCondition = row["EndDateCondition"].ToString();
                    //}


                    EventCondition.StartDateCondition = Convert.ToDateTime(row["StartDateCondition"].ToString());
                    EventCondition.EndDateCondition = Convert.ToDateTime(row["EndDateCondition"].ToString());
                    if (!String.IsNullOrEmpty(row["ConditionPoint"].ToString()))
                    {
                        EventCondition.ConditionPoint = Convert.ToInt32(row["ConditionPoint"]);
                    }





                    switch (Convert.ToInt32(row["EventTypeID"]))
                    {
                        case 1:
                            EventCondition.EventTypeDetail = EventType.NewUsers;
                            break;
                        case 2:
                            EventCondition.EventTypeDetail = EventType.WelcomeBackReFill;
                            break;
                        case 3:
                            EventCondition.EventTypeDetail = EventType.WelcomeBackNoReFill;
                            break;

                        default:
                            EventCondition.EventTypeDetail = EventType.OtherError;
                            break;
                    }




                    switch (Convert.ToInt32(row["ConditionID"]))
                    {
                        case 1:
                            EventCondition.ConditionDetail = Condition.CheckRegister;
                            break;
                        case 2:
                            EventCondition.ConditionDetail = Condition.CheckRefill;
                            break;
                        case 9:
                            EventCondition.ConditionDetail = Condition.CheckTotalOnline;
                            break;
                        case 8:
                            EventCondition.ConditionDetail = Condition.CheckTotalLoginDate;
                            break;
                        case 7:
                            EventCondition.ConditionDetail = Condition.CheckNoTopupRefill;
                            break;
                        case 6:
                            EventCondition.ConditionDetail = Condition.CheckTopupRefill;
                            break;
                        case 5:
                            EventCondition.ConditionDetail = Condition.CheckLogLogin;
                            break;
                        case 4:
                            EventCondition.ConditionDetail = Condition.RecruitRecall;
                            break;
                        case 3:
                            EventCondition.ConditionDetail = Condition.CheckLV;
                            break;
                        default:
                            EventCondition.ConditionDetail = Condition.OtherError;
                            break;
                    }

                    Resultdata.Add(EventCondition);

                }
            }
            else
            {
                //Resultdata.Condition = ConditionType.OtherError;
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

    public void KeepLogUser(int EventId, string UserID, string Page, string LogMessage, string IP, string Browser)
    {
        SqlConnection sqlConn = new SqlConnection(ConnEventDB);
        SqlCommand sqlComm = new SqlCommand("usp_LuckySpin_TransectionLogUser", sqlConn);
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        try
        {
            SqlParameter[] parameter = new SqlParameter[5];

            parameter[0] = new SqlParameter("@i_UserID", SqlDbType.VarChar, 50);
            parameter[0].Value = UserID;

            parameter[1] = new SqlParameter("@i_Page", SqlDbType.VarChar, 50);
            parameter[1].Value = Page;

            parameter[2] = new SqlParameter("@i_LogMessage", SqlDbType.VarChar, 500);
            parameter[2].Value = LogMessage;

            parameter[3] = new SqlParameter("@i_IP", SqlDbType.VarChar, 50);
            parameter[3].Value = IP;

            parameter[4] = new SqlParameter("@i_Browser", SqlDbType.VarChar, 50);
            parameter[4].Value = Browser;

            sqlComm.Parameters.AddRange(parameter);
            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }
            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlComm.ExecuteNonQuery();
            sqlConn.Close();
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

    public List<ReturnDataGame> GetGameDetail(int gameServiceId)
    {
        List<ReturnDataGame> result = new List<ReturnDataGame>();
        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnEventDB);
        SqlCommand sqlComm = new SqlCommand("usp_Recruit_Sel_Game_Detail", sqlConn);
        try
        {
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@i_GameServiceID", SqlDbType.Int);
            parameter[0].Value = gameServiceId;

            sqlComm.Parameters.AddRange(parameter);
            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlAdap = new SqlDataAdapter(sqlComm);
            sqlAdap.Fill(resultData);

            if (resultData.Tables[0].Rows.Count != 0)
            {
                foreach (DataRow row in resultData.Tables[0].Rows)
                {
                    ReturnDataGame gameDetail = new ReturnDataGame();
                    gameDetail.gameServiceID = Convert.ToInt32(row["GameServiceID"]);
                    gameDetail.gameName = row["GameName"].ToString();
                    gameDetail.loginType = row["LoginType"].ToString();
                    gameDetail.partner = row["Partner"].ToString();
                    gameDetail.domain = row["Domain"].ToString();
                    gameDetail.service_Code = row["Service_Code"].ToString();
                    gameDetail.signatrue = row["Signatrue"].ToString();
                    gameDetail.layout = row["layout"].ToString();
                    result.Add(gameDetail);
                }
            }
            return result;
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

    public ReturnDataUserPrifix GetUserPrifix(int gameServiceId, string prifix)
    {
        ReturnDataUserPrifix resultUser = new ReturnDataUserPrifix() { UserFixItem = "Y", UserNsmart = "Y" };
        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnEventDB);
        SqlCommand sqlComm = new SqlCommand("USP_Recruit_Sel_UserPrifix", sqlConn);
        try
        {
            SqlParameter[] parameter = new SqlParameter[4];
            parameter[0] = new SqlParameter("@i_GameServiceId", SqlDbType.Int);
            parameter[0].Value = gameServiceId;

            parameter[1] = new SqlParameter("@i_Prifix", SqlDbType.VarChar, 4);
            parameter[1].Value = prifix;

            parameter[2] = new SqlParameter("@o_UserNsmart", SqlDbType.Char, 1);
            parameter[2].Direction = ParameterDirection.Output;

            parameter[3] = new SqlParameter("@o_UserFixItem", SqlDbType.Char, 1);
            parameter[3].Direction = ParameterDirection.Output;

            sqlComm.Parameters.AddRange(parameter);
            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlAdap = new SqlDataAdapter(sqlComm);
            sqlAdap.Fill(resultData);
            if (!String.IsNullOrEmpty(sqlComm.Parameters["@o_UserNsmart"].Value.ToString()))
            {
                resultUser.UserNsmart = sqlComm.Parameters["@o_UserNsmart"].Value.ToString();
            }

            if (!String.IsNullOrEmpty(sqlComm.Parameters["@o_UserFixItem"].Value.ToString()))
            {
                resultUser.UserFixItem = sqlComm.Parameters["@o_UserFixItem"].Value.ToString();
            }



            return resultUser;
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

    public ResultLogTopup CheckLogTopup(int gameServiceId, string userID)
    {
        ResultLogTopup resultTopup = new ResultLogTopup();

        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnEventDB);
        SqlCommand sqlComm = new SqlCommand("usp_Recruit_CheckLogTopup", sqlConn);
        try
        {
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@i_UserID", SqlDbType.VarChar, 50);
            parameter[0].Value = userID;

            parameter[1] = new SqlParameter("@i_GameServiceID", SqlDbType.Int);
            parameter[1].Value = gameServiceId;

            parameter[2] = new SqlParameter("@o_return", SqlDbType.Int);
            parameter[2].Direction = ParameterDirection.Output;



            sqlComm.Parameters.AddRange(parameter);
            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlComm.ExecuteNonQuery();
            sqlConn.Close();

            if (sqlComm.Parameters["@o_return"].Value != null && sqlComm.Parameters["@o_return"].Value != DBNull.Value)
            {
                switch (Convert.ToInt32(sqlComm.Parameters["@o_return"].Value))
                {
                    case 0:
                        resultTopup = ResultLogTopup.NoData;
                        break;
                    case 1:
                        resultTopup = ResultLogTopup.HaveData;
                        break;
                    default:
                        resultTopup = ResultLogTopup.ElseError;
                        break;
                }

            }

            return resultTopup;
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

    public ReturnDataGetItem ConditionUser_GetItem(int HistoryUser_ConditionID, int GetItemConditionID, int UserIdx, int UserPoint, int EventID)
    {
        ReturnDataGetItem resultGetItem = new ReturnDataGetItem();

        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnEventDB);
        SqlCommand sqlComm = new SqlCommand("usp_Recruit_UPD_ConditionUser_GetItem", sqlConn);
        try
        {
            SqlParameter[] parameter = new SqlParameter[7];
            parameter[0] = new SqlParameter("@i_HistoryUser_GetItemID", SqlDbType.Int);
            parameter[0].Value = HistoryUser_ConditionID;

            parameter[1] = new SqlParameter("@i_GetItemConditionID", SqlDbType.Int);
            parameter[1].Value = GetItemConditionID;

            parameter[2] = new SqlParameter("@i_UserIdx", SqlDbType.Int);
            parameter[2].Value = UserIdx;

            parameter[3] = new SqlParameter("@i_UserPoint", SqlDbType.Int);
            parameter[3].Value = UserPoint;

            parameter[4] = new SqlParameter("@i_EventID", SqlDbType.Int);
            parameter[4].Value = EventID;

            parameter[5] = new SqlParameter("@o_ItemCode", SqlDbType.VarChar, 50);
            parameter[5].Direction = ParameterDirection.Output;

            parameter[6] = new SqlParameter("@o_return", SqlDbType.Int);
            parameter[6].Direction = ParameterDirection.Output;



            sqlComm.Parameters.AddRange(parameter);
            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlComm.ExecuteNonQuery();
            sqlConn.Close();

            if (sqlComm.Parameters["@o_return"].Value != null && sqlComm.Parameters["@o_return"].Value != DBNull.Value)
            {

                switch (Convert.ToInt32(sqlComm.Parameters["@o_return"].Value))
                {
                    case 0:
                        resultGetItem.itemCode = sqlComm.Parameters["@o_ItemCode"].Value.ToString();
                        resultGetItem.resultGet = ResultGetItem.Success;
                        break;
                    case 1:
                        resultGetItem.resultGet = ResultGetItem.AlredyGetItem;
                        break;
                    case 2:
                        resultGetItem.resultGet = ResultGetItem.NoInCondition;
                        break;
                    case 3:
                        resultGetItem.resultGet = ResultGetItem.ItemOutOfStock;
                        break;
                    case 4:
                        resultGetItem.resultGet = ResultGetItem.UpdateStockItemError;
                        break;
                    case 5:
                        resultGetItem.resultGet = ResultGetItem.UpdateHostoryError;
                        break;
                    default:
                        resultGetItem.resultGet = ResultGetItem.ElseError;
                        break;
                }
            }

            return resultGetItem;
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


    public void KeepTransLog(int EventID, int UserIdx, string userID, string Page, string LogMassage, string Browser, string IPAddress)
    {

        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnEventDB);
        SqlCommand sqlComm = new SqlCommand("usp_Recruit_KeepTransLog", sqlConn);
        try
        {
            sqlComm.Parameters.Add("@i_EventID", SqlDbType.Int).Value = EventID;
            sqlComm.Parameters["@i_EventID"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_UserIdx", SqlDbType.Int).Value = UserIdx;
            sqlComm.Parameters["@i_UserIdx"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_UserID", SqlDbType.VarChar, 50).Value = userID;
            sqlComm.Parameters["@i_UserID"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_Page", SqlDbType.VarChar, 50).Value = Page;
            sqlComm.Parameters["@i_Page"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_LogMassage", SqlDbType.VarChar, 500).Value = LogMassage;
            sqlComm.Parameters["@i_LogMassage"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_Browser", SqlDbType.VarChar, 50).Value = Browser;
            sqlComm.Parameters["@i_Browser"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_IPAddress", SqlDbType.VarChar, 30).Value = IPAddress;
            sqlComm.Parameters["@i_IPAddress"].Direction = ParameterDirection.Input;


            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlComm.ExecuteNonQuery();
            sqlConn.Close();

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


    public ResultLogRecall CheckReCall(int gameServiceId, string userID)
    {
        ResultLogRecall resultLogRecall = new ResultLogRecall();
        resultLogRecall = ResultLogRecall.ElseError;
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnGameDW);
        SqlCommand sqlComm = new SqlCommand("[dbo].[sp_CheckRecallByUserID]", sqlConn);
        try
        {
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@i_UserID", SqlDbType.VarChar, 100);
            parameter[0].Value = userID;

            parameter[1] = new SqlParameter("@i_GameServiceID", SqlDbType.Int);
            parameter[1].Value = gameServiceId;

            parameter[2] = new SqlParameter("@o_return", SqlDbType.Int);
            parameter[2].Direction = ParameterDirection.Output;



            sqlComm.Parameters.AddRange(parameter);
            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlComm.ExecuteNonQuery();
            sqlConn.Close();

            if (sqlComm.Parameters["@o_return"].Value != null && sqlComm.Parameters["@o_return"].Value != DBNull.Value)
            {
                switch (Convert.ToInt32(sqlComm.Parameters["@o_return"].Value))
                {
                    case 0:
                        resultLogRecall = ResultLogRecall.Joine;
                        break;
                    case 1:
                        resultLogRecall = ResultLogRecall.NotJoine;
                        break;
                    default:
                        resultLogRecall = ResultLogRecall.ElseError;
                        break;
                }

            }

            return resultLogRecall;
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
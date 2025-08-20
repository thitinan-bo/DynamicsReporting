using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;


public class ConnectDB
{

    public const string KEY = "vpkdi^h]v'5k,googlef^lb8iy[55555";
    public const string SULT = ",u-o,vp^j.9hF9Ut";
    //public string ConnGameCenter = MISCoreLibrary.ClsDecrypt.DecryptURL_STD(ConfigurationManager.ConnectionStrings["GameCenter"].ConnectionString, KEY, SULT);  
    public string ConnEventGameRAN = MISCoreLibrary.ClsDecrypt.DecryptURL_STD(ConfigurationManager.ConnectionStrings["EventGameRAN"].ConnectionString, KEY, SULT);
    public string ConnGameCenter = "Data Source=TASPMIS-ASSTHI\\SQLEXPRESS;Initial Catalog=GameCenter;Integrated Security=SSPI;";

    public void LogUser(string UserID, string Page, string LogMessage, string IP, string Browser)
    {
        SqlConnection sqlConn = new SqlConnection(ConnGameCenter);
        SqlCommand sqlComm = new SqlCommand("usp_LuckySpin_TransectionLogUser", sqlConn);
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        try
        {
            SqlParameter[] parameter = new SqlParameter[5];

            parameter[0] = new SqlParameter("@i_UserID", SqlDbType.VarChar, 50);
            parameter[0].Value = UserID;

            parameter[1] = new SqlParameter("@i_Page", SqlDbType.VarChar, 50);
            parameter[1].Value = Page;

            parameter[2] = new SqlParameter("@i_LogMessage", SqlDbType.Text);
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

    public List<ReturnDataCheckLogin> ChkPartnerCode(string Domain, int GameServiceID)
    {
        List<ReturnDataCheckLogin> data = new List<ReturnDataCheckLogin>();
        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnGameCenter);
        SqlCommand sqlComm = new SqlCommand("usp_LuckySpin_Sel_PantnerCode", sqlConn);
        try
        {
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@i_Domain", SqlDbType.VarChar, 4);
            parameter[0].Value = Domain;

            parameter[1] = new SqlParameter("@i_GameServiceID", SqlDbType.Int);
            parameter[1].Value = GameServiceID;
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
                    ReturnDataCheckLogin result = new ReturnDataCheckLogin();

                    result.LoginTypeID = Convert.ToInt32(row["LoginTypeID"]);
                    result.GameServiceID = Convert.ToInt32(row["GameServiceID"]);
                    result.LoginType = row["LoginType"].ToString();
                    result.Partner = row["Partner"].ToString();
                    result.Domain = row["Domain"].ToString();
                    result.Service_Code = row["Service_Code"].ToString();
                    result.Signatrue = row["Signatrue"].ToString();
                    result.Layout = row["Layout"].ToString();
                    result.PrifixUserNsmart = row["PrifixUserNsmart"].ToString();
                    result.PrifixUserFixItem = row["PrifixUserFixItem"].ToString();
                    data.Add(result);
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

    public ReturnCheckEvent ChkEvent(int EventIdx)
    {
        ReturnCheckEvent data = new ReturnCheckEvent();
        DataSet ds = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnGameCenter);
        SqlCommand sqlComm = new SqlCommand("usp_LuckySpin_ChkEvent", sqlConn);
        try
        {
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@i_EventIdx", SqlDbType.Int);
            parameter[0].Value = EventIdx;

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

            if (ds.Tables[0].Rows.Count != 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    data.EventDetail = row["EventDetail"].ToString();
                    data.RefillStartDate = Convert.ToDateTime(row["RefillStartDate"]);
                    data.RefillEndDate = Convert.ToDateTime(row["RefillEndDate"]);
                    data.GameServiceID = Convert.ToInt32(row["GameServiceID"]);
                    //data.GetPoint = Convert.ToInt32(row["GetPoint"]);
                    //data.UsePoint = Convert.ToInt32(row["UsePoint"]);
                    data.Currency = row["Currency"].ToString();
                    data.TypeTopUp = Convert.ToInt32(row["TypeTopUp"]);
                    data.PointExtra = Convert.ToInt32(row["PointExtra"]);
                    data.AwardExtraType = Convert.ToInt32(row["AwardExtraType"]);
                    data.EventStatus = Convert.ToInt32(row["EventStatus"]);
                }
            }

            if (sqlComm.Parameters["@o_return"].Value != null && sqlComm.Parameters["@o_return"].Value != DBNull.Value)
            {
                switch (Convert.ToInt32(sqlComm.Parameters["@o_return"].Value))
                {
                    case 0:
                        data.ChkEvent = ResultCheckEvent.Open;
                        break;
                    case 1:
                        data.ChkEvent = ResultCheckEvent.CloseEvent;
                        break;
                    case 99:
                        data.ChkEvent = ResultCheckEvent.ElseError;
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
        return data;
    }

    public ReturnCheckUserInfo ChkUserInfo(string UserID, int EventIdx)
    {
        ReturnCheckUserInfo data = new ReturnCheckUserInfo();
        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnGameCenter);
        SqlCommand sqlComm = new SqlCommand("usp_LuckySpin_ChkUserInfo", sqlConn);
        try
        {
            SqlParameter[] parameter = new SqlParameter[4];
            parameter[0] = new SqlParameter("@i_UserID", SqlDbType.VarChar, 50);
            parameter[0].Value = UserID;

            parameter[1] = new SqlParameter("@i_EventIDx", SqlDbType.Int);
            parameter[1].Value = EventIdx;

            parameter[2] = new SqlParameter("@o_UserIdx", SqlDbType.Int);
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
            sqlAdap.Dispose();
        }
    }

    public List<ReturnDataItem> HistoryGetItem(int UserIdx, int EventIdx)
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


    public List<ReturnMission> DailyMissionList(int UserIdx, int EventIdx)
    {
        List<ReturnMission> data = new List<ReturnMission>();
        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnGameCenter);
        SqlCommand sqlComm = new SqlCommand("usp_LuckySpin_Sel_MissionList", sqlConn);
        try
        {
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@i_UserIdx", SqlDbType.Int);
            parameter[0].Value = UserIdx;

            //parameter[1] = new SqlParameter("@i_UserDate", SqlDbType.VarChar, 10);
            //parameter[1].Value = UserDate;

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
                    ReturnMission result = new ReturnMission();
                    result.Idx = Convert.ToInt32(row["Idx"]);
                    result.MissionID = Convert.ToInt32(row["MissionID"]);
                    result.MissionName = row["MissionName"].ToString();
                    result.MissionDesc = row["MissionDesc"].ToString();
                    result.Condition = Convert.ToInt32(row["Condition"]);
                    result.ConditionDesc = row["ConditionDesc"].ToString();
                    result.MissionMap = row["MissionMap"].ToString();
                    result.MissionType = Convert.ToInt32(row["MissionType"]);
                    result.MissionStatus = Convert.ToInt32(row["MissionStatus"]);
                    result.EventIdx = Convert.ToInt32(row["EventIdx"]);
                    result.CountDailyMission = Convert.ToInt32(row["CountGet"]);
                    data.Add(result);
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

    public List<ReturnDataItem> ItemList(int EventIdx)
    {
        List<ReturnDataItem> data = new List<ReturnDataItem>();
        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnGameCenter);
        SqlCommand sqlComm = new SqlCommand("usp_LuckySpin_Sel_ItemList", sqlConn);
        try
        {
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@i_EventIdx", SqlDbType.Int);
            parameter[0].Value = EventIdx;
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

                    result.Idx = Convert.ToInt32(row["Idx"]);
                    result.ItemID = Convert.ToInt32(row["ItemID"]);
                    result.ItemName = row["ItemName"].ToString();
                    result.ItemDesc = row["ItemDesc"].ToString();
                    result.ItemStatus = Convert.ToInt32(row["ItemStatus"]);
                    result.EventIdx = Convert.ToInt32(row["EventIdx"]);
                    data.Add(result);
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

    public ReturnMission CountMission(int UserIdx, int EventIdx)
    {
        ReturnMission data = new ReturnMission();
        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnGameCenter);
        SqlCommand sqlComm = new SqlCommand("usp_LuckySpin_CountMission", sqlConn);
        try
        {
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@i_UserIdx", SqlDbType.Int);
            parameter[0].Value = UserIdx;

            parameter[1] = new SqlParameter("@i_EventIdx", SqlDbType.Int);
            parameter[1].Value = EventIdx;

            parameter[2] = new SqlParameter("@o_Chanel", SqlDbType.Int);
            parameter[2].Direction = ParameterDirection.Output;

            parameter[3] = new SqlParameter("@o_Mission1", SqlDbType.Int);
            parameter[3].Direction = ParameterDirection.Output;

            parameter[4] = new SqlParameter("@o_Mission2", SqlDbType.Int);
            parameter[4].Direction = ParameterDirection.Output;
            sqlComm.Parameters.AddRange(parameter);

            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlComm.ExecuteNonQuery();
            sqlConn.Close();

            if (sqlComm.Parameters["@o_Chanel"].Value != null)
            {
                data.TotalItemList = Convert.ToInt32(sqlComm.Parameters["@o_Chanel"].Value);
            }

            if (sqlComm.Parameters["@o_Mission1"].Value != null)
            {
                data.CountDailyMission = Convert.ToInt32(sqlComm.Parameters["@o_Mission1"].Value);
            }

            if (sqlComm.Parameters["@o_Mission2"].Value != null)
            {
                data.TotalMission = Convert.ToInt32(sqlComm.Parameters["@o_Mission2"].Value);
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

    public ReturnChkLoginOnlineTimeRAN ChkLoginOnlineTimeRAN(string UserID, string StartDate, string EndDate)
    {
        ReturnChkLoginOnlineTimeRAN data = new ReturnChkLoginOnlineTimeRAN();
        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnEventGameRAN);
        SqlCommand sqlComm = new SqlCommand("sp_checkLoginOnlineTimeRAN", sqlConn);
        try
        {
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@i_userID", SqlDbType.VarChar, 50);
            parameter[0].Value = UserID;

            parameter[1] = new SqlParameter("@i_startDate", SqlDbType.Date);
            parameter[1].Value = StartDate;

            parameter[2] = new SqlParameter("@i_endDate", SqlDbType.Date);
            parameter[2].Value = EndDate;

            parameter[3] = new SqlParameter("@o_onlineTime_minute", SqlDbType.Int);
            parameter[3].Direction = ParameterDirection.Output;

            parameter[4] = new SqlParameter("@o_result", SqlDbType.Int);
            parameter[4].Direction = ParameterDirection.Output;
            sqlComm.Parameters.AddRange(parameter);

            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlComm.ExecuteNonQuery();
            sqlConn.Close();

            if (sqlComm.Parameters["@o_result"].Value != null)
            {
                switch (Convert.ToInt32(sqlComm.Parameters["@o_result"].Value))
                {
                    case 0:
                        data.LoginOnlineTimeRAN = ResultChkLoginOnlineTimeRAN.Success;
                        data.OnlineTime = Convert.ToInt32(sqlComm.Parameters["@o_onlineTime_minute"].Value);
                        break;
                    case 1:
                        data.LoginOnlineTimeRAN = ResultChkLoginOnlineTimeRAN.UserIDInvalit;
                        break;
                    case 2:
                        data.LoginOnlineTimeRAN = ResultChkLoginOnlineTimeRAN.StartDateInvalit;
                        break;
                    case 3:
                        data.LoginOnlineTimeRAN = ResultChkLoginOnlineTimeRAN.EndDateInvalit;
                        break;
                    case 4:
                        data.LoginOnlineTimeRAN = ResultChkLoginOnlineTimeRAN.DateInvalit;
                        break;
                    case 99:
                        data.LoginOnlineTimeRAN = ResultChkLoginOnlineTimeRAN.ElseError;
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
    public ReturnChkDungeonRAN ChkDungeonRAN(string UserID, int Dung)
    {
        ReturnChkDungeonRAN data = new ReturnChkDungeonRAN();
        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnEventGameRAN);
        SqlCommand sqlComm = new SqlCommand("sp_CheckDungeon", sqlConn);
        try
        {
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@i_userID", SqlDbType.VarChar, 50);
            parameter[0].Value = UserID;

            parameter[1] = new SqlParameter("@i_Dung", SqlDbType.Int);
            parameter[1].Value = Dung;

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

            if (sqlComm.Parameters["@o_return"].Value != null)
            {
                switch (Convert.ToInt32(sqlComm.Parameters["@o_return"].Value))
                {
                    case 0:
                        data.DungeonRAN = ResultChkDungeonRAN.Success;
                        break;
                    case 1:
                        data.DungeonRAN = ResultChkDungeonRAN.userIDInvalid;
                        break;
                    case 2:
                        data.DungeonRAN = ResultChkDungeonRAN.DateInvalid;
                        break;
                    case 3:
                        data.DungeonRAN = ResultChkDungeonRAN.UserIDNotFound;
                        break;
                    case 4:
                        data.DungeonRAN = ResultChkDungeonRAN.NotFinish;
                        break;
                    case 5:
                        data.DungeonRAN = ResultChkDungeonRAN.DungInvalid;
                        break;
                    case 99:
                        data.DungeonRAN = ResultChkDungeonRAN.ElseError;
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

    public ReturnDataItem UserGetItemAwardExtra(int UserIdx, int ItemID, int EventIdx)
    {
        ReturnDataItem data = new ReturnDataItem();
        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnGameCenter);
        SqlCommand sqlComm = new SqlCommand("usp_LuckySpin_UserGetItemCodeAwardExtra", sqlConn);
        try
        {
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@i_UserIdx", SqlDbType.Int);
            parameter[0].Value = UserIdx;

            parameter[1] = new SqlParameter("@i_ItemID", SqlDbType.Int);
            parameter[1].Value = ItemID;

            parameter[2] = new SqlParameter("@i_EventIdx", SqlDbType.Int);
            parameter[2].Value = EventIdx;

            parameter[3] = new SqlParameter("@o_ItemCode", SqlDbType.VarChar, 50);
            parameter[3].Direction = ParameterDirection.Output;

            parameter[4] = new SqlParameter("@o_ItemName", SqlDbType.VarChar, 500);
            parameter[4].Direction = ParameterDirection.Output;

            parameter[5] = new SqlParameter("@o_return", SqlDbType.Int);
            parameter[5].Direction = ParameterDirection.Output;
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
                        data.UserGetItem = ResultUserGetItem.Success;
                        //data.ItemID = Convert.ToInt32(sqlComm.Parameters["@o_ItemID"].Value);
                        data.ItemCode = Convert.ToString(sqlComm.Parameters["@o_ItemCode"].Value);
                        data.ItemName = Convert.ToString(sqlComm.Parameters["@o_ItemName"].Value);
                        break;
                    case 1:
                        data.UserGetItem = ResultUserGetItem.ItemOutofStock;
                        break;
                    case 2:
                        data.UserGetItem = ResultUserGetItem.PointNotUse;
                        break;
                    case 3:
                        data.UserGetItem = ResultUserGetItem.PointFound;
                        break;
                    case 4:
                        data.UserGetItem = ResultUserGetItem.NoITem;
                        break;
                    case 5:
                        data.UserGetItem = ResultUserGetItem.ItemOutofStock;
                        break;
                    case 6:
                        data.UserGetItem = ResultUserGetItem.UpdatePointError;
                        break;
                    case 7:
                        data.UserGetItem = ResultUserGetItem.UpdateStockError;
                        break;
                    case 8:
                        data.UserGetItem = ResultUserGetItem.UserGetItemError;
                        break;
                    case 99:
                        data.UserGetItem = ResultUserGetItem.ErrorOther;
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

    public ReturnMission CountAwardExtra(int UserIdx, int EventIdx)
    {
        ReturnMission data = new ReturnMission();
        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnGameCenter);
        SqlCommand sqlComm = new SqlCommand("usp_LuckySpin_CountAwardExtra", sqlConn);
        try
        {
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@i_UserIdx", SqlDbType.Int);
            parameter[0].Value = UserIdx;

            parameter[1] = new SqlParameter("@i_EventIdx", SqlDbType.Int);
            parameter[1].Value = EventIdx;

            parameter[2] = new SqlParameter("@o_PointExtra", SqlDbType.Int);
            parameter[2].Direction = ParameterDirection.Output;
            sqlComm.Parameters.AddRange(parameter);

            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlComm.ExecuteNonQuery();
            sqlConn.Close();

            if (sqlComm.Parameters["@o_PointExtra"].Value != null)
            {
                data.PointExtra = Convert.ToInt32(sqlComm.Parameters["@o_PointExtra"].Value);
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

    public List<ReturnDataItem> ItemAwardExtraList(int UserIdx, int EventIdx)
    {
        List<ReturnDataItem> data = new List<ReturnDataItem>();
        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnGameCenter);
        SqlCommand sqlComm = new SqlCommand("usp_LuckySpin_Sel_ItemExtraList", sqlConn);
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

                    result.Idx = Convert.ToInt32(row["Idx"]);
                    result.ItemID = Convert.ToInt32(row["ItemID"]);
                    result.ItemName = row["ItemName"].ToString();
                    result.ItemDesc = row["ItemDesc"].ToString();
                    result.ItemType = Convert.ToInt32(row["ItemType"]);
                    result.ItemStatus = Convert.ToInt32(row["ItemStatus"]);
                    result.EventIdx = Convert.ToInt32(row["EventIdx"]);
                    result.Point = Convert.ToInt32(row["Random"]);
                    result.StatusGet = Convert.ToInt32(row["StatusGet"]);
                    data.Add(result);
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

    /// //////////////////////////////////////////////////////////////////////////////////

    public ReturnDataItem UserGetItem(int UserIdx, int EventIdx)
    {
        ReturnDataItem data = new ReturnDataItem();
        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnGameCenter);
        SqlCommand sqlComm = new SqlCommand("usp_LuckySpin_GetItemCode", sqlConn);
        try
        {
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@i_UserIdx", SqlDbType.Int);
            parameter[0].Value = UserIdx;

            parameter[1] = new SqlParameter("@i_EventIdx", SqlDbType.Int);
            parameter[1].Value = EventIdx;

            parameter[2] = new SqlParameter("@o_ItemID", SqlDbType.Int);
            parameter[2].Direction = ParameterDirection.Output;

            parameter[3] = new SqlParameter("@o_ItemCode", SqlDbType.VarChar, 50);
            parameter[3].Direction = ParameterDirection.Output;

            parameter[4] = new SqlParameter("@o_ItemName", SqlDbType.VarChar, 500);
            parameter[4].Direction = ParameterDirection.Output;

            parameter[5] = new SqlParameter("@o_return", SqlDbType.Int);
            parameter[5].Direction = ParameterDirection.Output;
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
                        data.UserGetItem = ResultUserGetItem.Success;
                        data.ItemID = Convert.ToInt32(sqlComm.Parameters["@o_ItemID"].Value);
                        data.ItemCode = Convert.ToString(sqlComm.Parameters["@o_ItemCode"].Value);
                        data.ItemName = Convert.ToString(sqlComm.Parameters["@o_ItemName"].Value);
                        break;
                    case 1:
                        data.UserGetItem = ResultUserGetItem.ItemOutofStock;
                        break;
                    case 2:
                        data.UserGetItem = ResultUserGetItem.PointNotUse;
                        break;
                    case 3:
                        data.UserGetItem = ResultUserGetItem.PointFound;
                        break;
                    case 4:
                        data.UserGetItem = ResultUserGetItem.NoITem;
                        break;
                    case 5:
                        data.UserGetItem = ResultUserGetItem.ItemOutofStock;
                        break;
                    case 6:
                        data.UserGetItem = ResultUserGetItem.UpdatePointError;
                        break;
                    case 7:
                        data.UserGetItem = ResultUserGetItem.UpdateStockError;
                        break;
                    case 8:
                        data.UserGetItem = ResultUserGetItem.UserGetItemError;
                        break;
                    case 99:
                        data.UserGetItem = ResultUserGetItem.ErrorOther;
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

    public List<DataLoginTypeGame> GetLoginTypeGame(int GameServiceID)
    {
        List<DataLoginTypeGame> data = new List<DataLoginTypeGame>();
        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnGameCenter);
        SqlCommand sqlComm = new SqlCommand("usp_LuckySpin_Sel_LoginTypeGame", sqlConn);
        try
        {
            SqlParameter[] parameter = new SqlParameter[1];

            parameter[0] = new SqlParameter("@i_GameServiceID", SqlDbType.Int);
            parameter[0].Value = GameServiceID;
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
                    DataLoginTypeGame result = new DataLoginTypeGame();
                    result.LoginType = row["LoginType"].ToString();

                    data.Add(result);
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

    public ResultUPDBalancePoint UPDBalancePoint(int UserIdx, int Point, int EventIdx)
    {
        ResultUPDBalancePoint result = new ResultUPDBalancePoint();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnGameCenter);
        SqlCommand sqlComm = new SqlCommand("usp_LuckySpin_Upd_BalancePoint", sqlConn);
        try
        {
            SqlParameter[] parameter = new SqlParameter[4];
            parameter[0] = new SqlParameter("@i_UserIdx", SqlDbType.Int);
            parameter[0].Value = UserIdx;

            parameter[1] = new SqlParameter("@i_EventIdx", SqlDbType.Int);
            parameter[1].Value = EventIdx;

            parameter[2] = new SqlParameter("@i_Point", SqlDbType.Int);
            parameter[2].Value = Point;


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

            if (sqlComm.Parameters["@o_return"].Value != null && sqlComm.Parameters["@o_return"].Value != DBNull.Value)
            {
                switch (Convert.ToInt32(sqlComm.Parameters["@o_return"].Value))
                {
                    case 0:
                        result = ResultUPDBalancePoint.Success;
                        break;
                    case 1:
                        result = ResultUPDBalancePoint.UserNotFound;
                        break;
                    case 2:
                        result = ResultUPDBalancePoint.ConditionFail;
                        break;
                    case 3:
                        result = ResultUPDBalancePoint.AlredyGetPoint;
                        break;
                    default:
                        result = ResultUPDBalancePoint.ErrorOther;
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
        return result;
    }

    public ReturnCheckUserInfo GetBalancePoint(int UserIdx, int EventIdx)
    {
        ReturnCheckUserInfo data = new ReturnCheckUserInfo();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnGameCenter);
        SqlCommand sqlComm = new SqlCommand("usp_LuckySpin_GetBalancePoint", sqlConn);
        try
        {
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@i_UserIdx", SqlDbType.Int);
            parameter[0].Value = UserIdx;

            parameter[1] = new SqlParameter("@i_EventIdx", SqlDbType.Int);
            parameter[1].Value = EventIdx;

            parameter[2] = new SqlParameter("@o_Point", SqlDbType.Int);
            parameter[2].Direction = ParameterDirection.Output;

            sqlComm.Parameters.AddRange(parameter);

            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlComm.ExecuteNonQuery();
            sqlConn.Close();

            if (sqlComm.Parameters["@o_Point"].Value != null && sqlComm.Parameters["@o_Point"].Value != DBNull.Value)
            {
                data.Point = Convert.ToInt32(sqlComm.Parameters["@o_Point"].Value);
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
        return data;
    }

    public ResultUPDBalancePoint UPDBalanceMission(int UserIdx, int EventIdx, int MissionID, int MissionPoint)
    {


        ResultUPDBalancePoint result = new ResultUPDBalancePoint();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(ConnGameCenter);
        SqlCommand sqlComm = new SqlCommand("usp_LuckySpin_Upd_BalanceMission", sqlConn);
        try
        {
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@i_UserIdx", SqlDbType.Int);
            parameter[0].Value = UserIdx;

            parameter[1] = new SqlParameter("@i_EventIdx", SqlDbType.Int);
            parameter[1].Value = EventIdx;

            parameter[2] = new SqlParameter("@i_MissionID", SqlDbType.Int);
            parameter[2].Value = MissionID;

            parameter[3] = new SqlParameter("@i_UserMissionPoint", SqlDbType.Int);
            parameter[3].Value = MissionPoint;

            parameter[4] = new SqlParameter("@o_return", SqlDbType.Int);
            parameter[4].Direction = ParameterDirection.Output;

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
                        result = ResultUPDBalancePoint.Success;
                        break;
                    case 1:
                        result = ResultUPDBalancePoint.UserNotFound;
                        break;
                    case 2:
                        result = ResultUPDBalancePoint.ConditionFail;
                        break;
                    case 3:
                        result = ResultUPDBalancePoint.AlredyGetPoint;
                        break;
                    default:
                        result = ResultUPDBalancePoint.ErrorOther;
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
        return result;
    }


    //AU /////////////////////



}
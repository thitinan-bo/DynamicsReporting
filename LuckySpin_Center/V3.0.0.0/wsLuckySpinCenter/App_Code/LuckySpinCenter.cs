using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
// [System.Web.Script.Services.ScriptService]

public class Service : System.Web.Services.WebService
{
    [WebMethod]
    public void LogUser(string UserID, string Page, string LogMessage, string IP, string Browser)
    {
        ConnectDB connDB = new ConnectDB();
        try
        {
            connDB.LogUser(UserID, Page, LogMessage, IP, Browser);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    [WebMethod]
    public List<ReturnDataCheckLogin> ChkPartnerCode(string Domain, int GameServiceID)
    {
        ConnectDB connDB = new ConnectDB();
        List<ReturnDataCheckLogin> data = new List<ReturnDataCheckLogin>();
        try
        {
            data = connDB.ChkPartnerCode(Domain, GameServiceID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return data;
    }

    [WebMethod]
    public ReturnCheckEvent ChkEvent(int EventIdx)
    {
        ConnectDB ConnDB = new ConnectDB();
        ReturnCheckEvent data = new ReturnCheckEvent();
        try
        {
            data = ConnDB.ChkEvent(EventIdx);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return data;
    }

    [WebMethod]
    public ReturnCheckUserInfo ChkUserInfo(string UserID, int EventIdx)
    {
        ConnectDB connDB = new ConnectDB();
        ReturnCheckUserInfo data = new ReturnCheckUserInfo();
        try
        {
            data = connDB.ChkUserInfo(UserID, EventIdx);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return data;
    }

    [WebMethod]
    public List<ReturnDataItem> HistoryGetItem(int UserIdx, int EventIdx)
    {
        ConnectDB connDB = new ConnectDB();
        List<ReturnDataItem> data = new List<ReturnDataItem>();
        try
        {
            data = connDB.HistoryGetItem(UserIdx, EventIdx);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return data;
    }

    [WebMethod]
    public List<ReturnMission> DailyMissionList(int UserIdx, int EventIdx)
    {
        ConnectDB connDB = new ConnectDB();
        List<ReturnMission> data = new List<ReturnMission>();
        try
        {
            data = connDB.DailyMissionList(UserIdx, EventIdx);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return data;
    }

    [WebMethod]
    public List<ReturnDataItem> ItemList(int EventIdx)
    {
        ConnectDB connDB = new ConnectDB();
        List<ReturnDataItem> data = new List<ReturnDataItem>();
        try
        {
            data = connDB.ItemList(EventIdx);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return data;
    }

    [WebMethod]
    public ReturnMission CountMission(int UserIdx, int EventIdx)
    {
        ConnectDB connDB = new ConnectDB();
        ReturnMission data = new ReturnMission();
        try
        {
            data = connDB.CountMission(UserIdx, EventIdx);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return data;
    }



    [WebMethod]
    public ReturnChkLoginOnlineTimeRAN ChkLoginOnlineTimeRAN(string UserID, string StartDate, string EndDate)
    {
        ConnectDB connDB = new ConnectDB();
        ReturnChkLoginOnlineTimeRAN data = new ReturnChkLoginOnlineTimeRAN();
        try
        {
            data = connDB.ChkLoginOnlineTimeRAN(UserID, StartDate, EndDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return data;
    }

    [WebMethod]
    public ReturnChkDungeonRAN ChkDungeonRAN(string UserID, int Dung)
    {
        ConnectDB connDB = new ConnectDB();
        ReturnChkDungeonRAN data = new ReturnChkDungeonRAN();
        try
        {
            data = connDB.ChkDungeonRAN(UserID, Dung);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return data;
    }

    [WebMethod]
    public ReturnDataItem UserGetItem(int UserIdx, int EventIdx)
    {
        ConnectDB connDB = new ConnectDB();
        ReturnDataItem data = new ReturnDataItem();
        try
        {
            data = connDB.UserGetItem(UserIdx, EventIdx);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return data;
    }

    [WebMethod]
    public ReturnDataItem UserGetItemAwardExtra(int UserIdx, int ItemID, int EventIdx)
    {
        ConnectDB connDB = new ConnectDB();
        ReturnDataItem data = new ReturnDataItem();
        try
        {
            data = connDB.UserGetItemAwardExtra(UserIdx, ItemID, EventIdx);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return data;
    }

    [WebMethod]
    public ReturnMission CountAwardExtra(int UserIdx, int EventIdx)
    {
        ConnectDB connDB = new ConnectDB();
        ReturnMission data = new ReturnMission();
        try
        {
            data = connDB.CountAwardExtra(UserIdx, EventIdx);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return data;
    }

    [WebMethod]
    public List<ReturnDataItem> ItemAwardExtraList(int UserIdx, int EventIdx)
    {
        ConnectDB connDB = new ConnectDB();
        List<ReturnDataItem> data = new List<ReturnDataItem>();
        try
        {
            data = connDB.ItemAwardExtraList(UserIdx, EventIdx);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return data;
    }


    [WebMethod]
    public List<DataLoginTypeGame> GetLoginTypeGame(int GameServiceID)
    {
        ConnectDB connDB = new ConnectDB();
        List<DataLoginTypeGame> data = new List<DataLoginTypeGame>();
        try
        {
            data = connDB.GetLoginTypeGame(GameServiceID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return data;
    }


    [WebMethod]
    public ReturnCheckUserInfo GetBalancePoint(int UserIdx, int EventIdx)
    {
        ConnectDB connDB = new ConnectDB();
        ReturnCheckUserInfo data = new ReturnCheckUserInfo();
        try
        {
            data = connDB.GetBalancePoint(UserIdx, EventIdx);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return data;
    }


    [WebMethod]
    public ResultUPDBalancePoint UPDBalancePoint(int UserIdx, int Point, int EventIdx)
    {
        ConnectDB connDB = new ConnectDB();
        ResultUPDBalancePoint data = new ResultUPDBalancePoint();
        try
        {
            data = connDB.UPDBalancePoint(UserIdx, Point, EventIdx);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return data;
    }


    [WebMethod]
    public ResultUPDBalancePoint UPDBalanceMission(int UserIdx, int EventIdx, int MissionID, int MissionPoint)

    {
        ConnectDB connDB = new ConnectDB();
        ResultUPDBalancePoint data = new ResultUPDBalancePoint();
        try
        {
            data = connDB.UPDBalanceMission(UserIdx, EventIdx, MissionID, MissionPoint);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return data;
    }


    [WebMethod]
    public ReturnEventAULuckySpin EventAULuckySpin(string UserID, int EventNum)
    {
        ConAuLuckySpin connDBAuEvent = new ConAuLuckySpin();
        ReturnEventAULuckySpin data = new ReturnEventAULuckySpin();
        try
        {
            data = connDBAuEvent.EventAULuckySpin(UserID, EventNum);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return data;
    }


}
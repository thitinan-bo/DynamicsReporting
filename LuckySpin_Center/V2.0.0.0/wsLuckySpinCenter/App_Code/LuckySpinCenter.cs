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
        ConnectDB connDB = new ConnectDB("GameCenter");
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
        ConnectDB connDB = new ConnectDB("GameCenter");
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
        ConnectDB ConnDB = new ConnectDB("GameCenter");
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
    public ReturnCheckUserInfo ChkUserInfo(string UserID, int GameServiceID, int LoginTypeID, int EventIdx)
    {
        ConnectDB connDB = new ConnectDB("GameCenter");
        ReturnCheckUserInfo data = new ReturnCheckUserInfo();
        try
        {
            data = connDB.ChkUserInfo(UserID, GameServiceID, LoginTypeID, EventIdx);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return data;
    }

    [WebMethod]
    public ReturnCheckUserInfo UpdBalancePoint(int UserIdx, int Point, int CheckGetPoint, int MissionID, int EventIdx)
    {
        ConnectDB connDB = new ConnectDB("GameCenter");
        ReturnCheckUserInfo data = new ReturnCheckUserInfo();
        try
        {
            data = connDB.UpdBalancePoint(UserIdx, Point, CheckGetPoint, MissionID, EventIdx);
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
        ConnectDB connDB = new ConnectDB("GameCenter");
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
    public ReturnDataItem UserGetItem(int UserIdx, int EventIdx)
    {
        ConnectDB connDB = new ConnectDB("GameCenter");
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
    public List<ReturnMission> MissionList(int UserIdx, string UserDate, int EventIdx)
    {
        ConnectDB connDB = new ConnectDB("GameCenter");
        List<ReturnMission> data = new List<ReturnMission>();
        try
        {
            data = connDB.MissionList(UserIdx, UserDate, EventIdx);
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
        ConnectDB connDB = new ConnectDB("GameCenter");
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
        ConnectDB connDB = new ConnectDB("GameCenter");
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
    public ReturnEventAULuckySpin EventAULuckySpin(string UserID, int EventNum)
    {
        ConnectDB connDB = new ConnectDB("EventGameAU");
        ReturnEventAULuckySpin data = new ReturnEventAULuckySpin();
        try
        {
            data = connDB.EventAULuckySpin(UserID, EventNum);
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
        ConnectDB connDB = new ConnectDB("EventGameRAN");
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
        ConnectDB connDB = new ConnectDB("EventGameRAN");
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
    public ReturnCheckUserInfo GetBalancePointTSM(int UserIdx, int Point, int CheckGetPoint, int EventIdx)
    {
        ConnectDB connDB = new ConnectDB("GameCenter");
        ReturnCheckUserInfo data = new ReturnCheckUserInfo();
        try
        {
            data = connDB.GetBalancePointTSM(UserIdx, Point, CheckGetPoint, EventIdx);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return data;
    }

    [WebMethod]
    public ReturnDataItem UserGetItemTSM(int UserIdx, int EventIdx)
    {
        ConnectDB connDB = new ConnectDB("GameCenter");
        ReturnDataItem data = new ReturnDataItem();
        try
        {
            data = connDB.UserGetItemTSM(UserIdx, EventIdx);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return data;
    }

    [WebMethod]
    public ReturnDataItem UserGetItemAwardExtra(int UserIdx, int ItemID, int Point, int EventIdx)
    {
        ConnectDB connDB = new ConnectDB("GameCenter");
        ReturnDataItem data = new ReturnDataItem();
        try
        {
            data = connDB.UserGetItemAwardExtra(UserIdx, ItemID, Point, EventIdx);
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
        ConnectDB connDB = new ConnectDB("GameCenter");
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
        ConnectDB connDB = new ConnectDB("GameCenter");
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
}
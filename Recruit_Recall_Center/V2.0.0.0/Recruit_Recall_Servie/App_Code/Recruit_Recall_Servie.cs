using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

/// <summary>
/// Summary description for Recruit_Recall_Servie
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
// [System.Web.Script.Services.ScriptService]
public class Recruit_Recall_Servie : System.Web.Services.WebService
{


    [WebMethod]
    public ReturnCheckRegister CheckRegisterPlayPark(string UserID, string StartDate, string EndDate)
    {
        CheckRegistrerRealTime ConDB = new CheckRegistrerRealTime();
        ReturnCheckRegister Resultdata = new ReturnCheckRegister();
        try
        {
            Resultdata = ConDB.CheckRegisterPlayPark(UserID, StartDate, EndDate);

        }
        catch (Exception ex)
        {

            throw ex;
        }
        return Resultdata;
    }


    [WebMethod]
    public ReturnCheckRegister CheckRegisterFB(string UserID, string StartDate, string EndDate)
    {
        CheckRegistrerRealTime ConDB = new CheckRegistrerRealTime();
        ReturnCheckRegister Resultdata = new ReturnCheckRegister();
        try
        {
            Resultdata = ConDB.CheckRegisterFB(UserID, StartDate, EndDate);

        }
        catch (Exception ex)
        {

            throw ex;
        }
        return Resultdata;
    }


    [WebMethod]
    public ReturnCheckRegister CheckRegisterGG(string UserID, string StartDate, string EndDate)
    {
        CheckRegistrerRealTime ConDB = new CheckRegistrerRealTime();
        ReturnCheckRegister Resultdata = new ReturnCheckRegister();
        try
        {
            Resultdata = ConDB.CheckRegisterGG(UserID, StartDate, EndDate);

        }
        catch (Exception ex)
        {

            throw ex;
        }
        return Resultdata;
    }




    [WebMethod]
    public ReturnDataEvent GetDataEvent(int EventID)
    {
        ConnectDB ConDB = new ConnectDB();
        ReturnDataEvent Resultdata = new ReturnDataEvent();
        try
        {
            Resultdata = ConDB.GetDataEvent(EventID);

        }
        catch (Exception ex)
        {

            throw ex;
        }
        return Resultdata;
    }

    [WebMethod]
    public List<ReturnDataEvent> AdminGetDataEvent(int EventID)
    {
        ConnectDB ConDB = new ConnectDB();
        List<ReturnDataEvent> Resultdata = new List<ReturnDataEvent>();
        try
        {
            Resultdata = ConDB.AdminGetDataEvent(EventID);

        }
        catch (Exception ex)
        {

            throw ex;
        }
        return Resultdata;
    }

    [WebMethod]
    public ReturnCheckUserInfo CheckUserInfo(string UserID, int EventID)
    {
        ReturnCheckUserInfo data = new ReturnCheckUserInfo();
        ConnectDB ConDB = new ConnectDB();
        try
        {
            data = ConDB.CheckUserInfo(UserID, EventID);

        }
        catch (Exception ex)
        {

            throw ex;
        }
        return data;
    }

    [WebMethod]
    public ReturnCheckUserInfo GenUserInfo(string UserID, int EventID, int EventTypeID)
    {
        ReturnCheckUserInfo data = new ReturnCheckUserInfo();
        ConnectDB ConDB = new ConnectDB();
        try
        {
            data = ConDB.GenUserInfo(UserID, EventID, EventTypeID);

        }
        catch (Exception ex)
        {

            throw ex;
        }
        return data;
    }

    [WebMethod]
    public List<ReturnHistoryUser_Condition> GetHistoryUser_Condition(int EventID, int UserIdx)
    {
        List<ReturnHistoryUser_Condition> Resultdata = new List<ReturnHistoryUser_Condition>();
        ConnectDB ConDB = new ConnectDB();
        try
        {
            Resultdata = ConDB.GetHistoryUser_Condition(EventID, UserIdx);

        }
        catch (Exception ex)
        {

            throw ex;
        }
        return Resultdata;
    }

    [WebMethod]
    public List<ReturnDataEventCondition> GetDataEventCondition(int EventID)
    {
        ConnectDB ConDB = new ConnectDB();
        List<ReturnDataEventCondition> Resultdata = new List<ReturnDataEventCondition>();
        try
        {
            Resultdata = ConDB.GetDataEventCondition(EventID);

        }
        catch (Exception ex)
        {

            throw ex;
        }
        return Resultdata;

    }



    [WebMethod]
    public List<ReturnDataGame> GetGameDetail(int gameServiceId)
    {
        ConnectDB ConDB = new ConnectDB();
        List<ReturnDataGame> result = new List<ReturnDataGame>();
        try
        {
            result = ConDB.GetGameDetail(gameServiceId);

        }
        catch (Exception ex)
        {

            throw ex;
        }
        return result;
    }

    [WebMethod]
    public ReturnDataUserPrifix GetUserPrifix(int gameServiceId, string prifix)
    {
        ConnectDB ConDB = new ConnectDB();
        ReturnDataUserPrifix result = new ReturnDataUserPrifix();
        try
        {
            result = ConDB.GetUserPrifix(gameServiceId, prifix);

        }
        catch (Exception ex)
        {

            throw ex;
        }
        return result;
    }


    [WebMethod]
    public ResultLogTopup CheckLogTopup(int gameServiceId, string userID)
    {
        ConnectDB ConDB = new ConnectDB();
        ResultLogTopup result = new ResultLogTopup();
        try
        {
            result = ConDB.CheckLogTopup(gameServiceId, userID);

        }
        catch (Exception ex)
        {

            throw ex;
        }
        return result;
    }

    [WebMethod]
    public ReturnDataGetItem ConditionUser_GetItem(int HistoryUser_ConditionID, int GetItemConditionID, int UserIdx, int UserPoint, int EventID)
    {
        ConnectDB ConDB = new ConnectDB();
        ReturnDataGetItem result = new ReturnDataGetItem();
        try
        {
            result = ConDB.ConditionUser_GetItem(HistoryUser_ConditionID, GetItemConditionID, UserIdx, UserPoint, EventID);

        }
        catch (Exception ex)
        {

            throw ex;
        }
        return result;
    }



    [WebMethod]
    public void KeepTransLog(int EventID, int UserIdx, string userID, string Page, string LogMassage, string Browser, string IPAddress)
    {
        ConnectDB ConDB = new ConnectDB();
        try
        {
            ConDB.KeepTransLog(EventID, UserIdx, userID, Page, LogMassage, Browser, IPAddress);
        }
        catch (Exception)
        {

            throw;
        }

    }

    [WebMethod]
    public ReturnDataRan Ran_CheckCharater_MAXLevel(string userID)
    {

        CheckDataRan ConDB = new CheckDataRan();
        ReturnDataRan Resultdata = new ReturnDataRan() { resultData = ResultDataRan.ElseError };
        try
        {
            Resultdata = ConDB.Ran_CheckCharater_MAXLevel(userID);

        }
        catch (Exception ex)
        {

            throw ex;
        }
        return Resultdata;

    }

    [WebMethod]
    public ResultLogRecall CheckReCall(int gameServiceId, string userID)
    {

        CheckDataRan ConDB = new CheckDataRan();
        ResultLogRecall Resultdata = new ResultLogRecall();
        try
        {
            Resultdata = ConDB.CheckReCall(gameServiceId, userID);

        }
        catch (Exception ex)
        {

            throw ex;
        }
        return Resultdata;
    }


}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using wsRecruitEvent;

public partial class Test : WebBase
{

    protected void Page_Load(object sender, EventArgs e)
    {
        wsAUItemService.AUSoi1_2_ServiceSoapClient wsAUItemService = new wsAUItemService.AUSoi1_2_ServiceSoapClient();
        wsAUItemService.AuditionCheckLevelResponse AuResponse = new wsAUItemService.AuditionCheckLevelResponse();

        //AuResponse = wsAUItemService.AUCheckLevel("501794201", 1);


    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        EventRecruit = new RecruitEvent();
        EventRecruit.UserID = txtID1.Text;
        EventRecruit.EventID = Convert.ToInt32(txtEid.Text);
        LoadTest(EventRecruit.UserID);




    }

    protected void LoadTest(string UserID)
    {

        //OTPP.Souytee

        //EventRecruit.EventID = 2;
        EventRecruit.IsLogin = true;
        LoadConfigEvent(EventRecruit.EventID);
        EventRecruit.Domain = GetPifix(UserID);
        EventRecruit.Prefix = GetPifix(UserID);

        LoadConfigEvent(EventRecruit.EventID);
        Keeplog("Tesgt  " + "1234");
        CheckUserInfoEvent(EventRecruit.EventID, UserID);
     
    }

    private string GetPifix(string MasterId)
    {
        string[] ResultPifix = MasterId.Split('.');
        string Pifix = String.Empty;
        if (ResultPifix.Length > 1)
        {
            Pifix = ResultPifix[0].ToString();
        }

        return Pifix;

    }

    protected void GenUserInfo(string UserID, int EventID, EventTypeGetItem EventType)
    {
        wsRecruitEvent.Recruit_Recall_ServieSoapClient wsRecruitEvent = new wsRecruitEvent.Recruit_Recall_ServieSoapClient();
        ReturnCheckUserInfo returnCheckUserInfo = new ReturnCheckUserInfo();
        int EventTypeID = 0;
        try
        {


            switch (EventType)
            {
                case EventTypeGetItem.NewUsers:
                    EventTypeID = 1;
                    break;
                case EventTypeGetItem.WelcomeBackRefill:
                    EventTypeID = 2;
                    break;
                case EventTypeGetItem.WelcomeBackNoRefill:
                    EventTypeID = 3;
                    break;
                case EventTypeGetItem.NotInCondition:
                default:
                    EventTypeID = 99;
                    break;
            }

            returnCheckUserInfo = wsRecruitEvent.GenUserInfo(UserID, EventID, EventTypeID);
            EventRecruit.UserIdx = returnCheckUserInfo.UserIdx;

            Keeplog("GenUserInfo  " + UserID + " | UserIdx : " + EventRecruit.UserIdx + " | EventTypeID " + EventTypeID);
        }
        catch (Exception ex)
        {

            Keeplog("GenUserInfo Error : " + ex.Message.ToString());
        }
        finally
        {
            wsRecruitEvent.Close();
        }
    }

    protected void CheckUserInfoEvent(int EventID, string UserID)
    {
        wsRecruitEvent.Recruit_Recall_ServieSoapClient wsRecruitEvent = new wsRecruitEvent.Recruit_Recall_ServieSoapClient();
        ReturnCheckUserInfo returnCheckUserInfo = new ReturnCheckUserInfo();
        bool IsConditionUser = false;
        try
        {

            returnCheckUserInfo = wsRecruitEvent.CheckUserInfo(UserID, EventID);
            switch (returnCheckUserInfo.UserInfo)
            {
                case ResultCheckUserInfo.NewUser:
                    GetCondition(EventRecruit.EventID);
                    IsConditionUser = CheckConditionUser(EventRecruit.Prefix, EventRecruit.UserID, EventRecruit.EventID, EventRecruit.GameServiceID);
                    if (IsConditionUser)
                    {
                        Response.Redirect(PAGEEVENT, false);
                    }
                    else
                    {
                        Response.Redirect(PAGENOTINCONDITION, false);
                    }
                    break;

                case ResultCheckUserInfo.Already:

                    EventRecruit.UserIdx = returnCheckUserInfo.UserIdx;
                    switch (returnCheckUserInfo.EventTypeID)
                    {
                        case 1:
                            EventRecruit.EventType = EventTypeGetItem.NewUsers;
                            Response.Redirect(PAGEEVENT, false);
                            break;
                        case 2:
                            EventRecruit.EventType = EventTypeGetItem.WelcomeBackRefill;
                            Response.Redirect(PAGEEVENT, false);
                            break;
                        case 3:
                            EventRecruit.EventType = EventTypeGetItem.WelcomeBackNoRefill;

                            Response.Redirect(PAGEEVENT, false);
                            break;
                        default:
                            EventRecruit.EventType = EventTypeGetItem.NotInCondition;
                            Response.Redirect(PAGENOTINCONDITION, false);
                            break;
                    }
                    break;
                case ResultCheckUserInfo.ErrorOther:
                default:
                    Response.Redirect(PAGELOGIN, false);
                    break;
            }





        }
        catch (Exception ex)
        {

            Keeplog("CheckUserInfo Error   " + UserID + " | EventID : " + EventID + " | UserInfo " + returnCheckUserInfo.UserInfo.ToString());
        }
        finally
        {
            Keeplog("CheckUserInfo   Result " + returnCheckUserInfo.UserInfo.ToString());
            wsRecruitEvent.Close();
        }
        //return returnCheckUserInfo;


    }
    protected ReturnDataEvent LoadConfigEvent(int EventID)
    {
        wsRecruitEvent.Recruit_Recall_ServieSoapClient wsRecruitEvent = new wsRecruitEvent.Recruit_Recall_ServieSoapClient();
        ReturnDataEvent data = new ReturnDataEvent();




        try
        {

            data = wsRecruitEvent.GetDataEvent(EventID);

            if (data != null)
            {

                //EventRecruit.EventID = data.EventID;
                EventRecruit.GameServiceID = data.GameServiceID;
                EventRecruit.EventName = data.EventName;
                EventRecruit.EventDesc = data.EventDesc;
                EventRecruit.TitleNewUserUrl = data.TitleNewUserUrl;
                EventRecruit.TitleWelcomeUrl = data.TitleWelcomeUrl;
                EventRecruit.LinkGetItem = data.LinkGetItem;
            }


        }
        catch (Exception ex)
        {
            Keeplog("LoadConfigEvent Error : " + ex.Message.ToString());

        }
        finally
        {
            wsRecruitEvent.Close();

        }
        return data;

    }

    protected void GetCondition(int EventID)
    {
        wsRecruitEvent.Recruit_Recall_ServieSoapClient wsRecruitEvent = new wsRecruitEvent.Recruit_Recall_ServieSoapClient();


        try
        {
            ReturnDataEventCondition[] Resultdata = wsRecruitEvent.GetDataEventCondition(EventID);

            List<EventConditionData> EventConditions = new List<EventConditionData>();
            EventRecruit.EventConditionDetail = new List<EventConditionData>();

            foreach (var item in Resultdata.ToList())
            {
                EventConditionData eventConditionData = new EventConditionData();
                eventConditionData.EventConditionID = item.EventConditionID;
                eventConditionData.StartDateCondition = item.StartDateCondition;
                eventConditionData.EndDateCondition = item.EndDateCondition;
                eventConditionData.ConditionID = item.ConditionID;

                switch (item.EventTypeID)
                {
                    case 1:
                        eventConditionData.EventType = EventTypeGetItem.NewUsers;
                        break;
                    case 2:
                        eventConditionData.EventType = EventTypeGetItem.WelcomeBackRefill;
                        break;
                    case 3:
                        eventConditionData.EventType = EventTypeGetItem.WelcomeBackNoRefill;
                        break;
                    default:
                        break;
                }


                switch (item.ConditionID)
                {
                    case 1:
                        eventConditionData.ConditionDetail = EventCondition.CheckRegister;
                        break;
                    case 2:
                        eventConditionData.ConditionDetail = EventCondition.CheckRefill;
                        break;
                    case 9:
                        eventConditionData.ConditionDetail = EventCondition.CheckTotalOnline;
                        break;
                    case 8:
                        eventConditionData.ConditionDetail = EventCondition.CheckTotalLoginDate;
                        break;
                    case 7:
                        eventConditionData.ConditionDetail = EventCondition.CheckLogNoTopupRefill;
                        break;
                    case 6:
                        eventConditionData.ConditionDetail = EventCondition.CheckLogTopupRefill;
                        break;
                    case 5:
                        eventConditionData.ConditionDetail = EventCondition.CheckLogLogin;
                        break;
                    case 4:
                        eventConditionData.ConditionDetail = EventCondition.RecruitRecall;
                        break;
                    case 3:
                        eventConditionData.ConditionDetail = EventCondition.CheckLV;
                        break;
                    default:
                        eventConditionData.ConditionDetail = EventCondition.OtherError;
                        break;
                }

                //EventConditions.Add(eventConditionData);

                EventRecruit.EventConditionDetail.Add(eventConditionData);

            }
        }
        catch (Exception ex)
        {

            Keeplog("GetCondition Error : " + ex.Message.ToString());
        }
        finally
        {
            wsRecruitEvent.Close();
        }

    }

    protected bool CheckConditionUser(string Prefix, string UserID, int EventID, int GameServiceID)
    {

        bool IsInCondition = false;
        ResultCheckCondition ResultCheckCondition = new ResultCheckCondition();
        Recall RecallUser = new Recall();
        string MSgLog = String.Empty;
        try
        {

            // Check New User
            IsInCondition = IsNewUsers(GameServiceID, Prefix, UserID);
            if (IsInCondition)
            {
                GenUserInfo(UserID, EventID, EventTypeGetItem.NewUsers);
                IsInCondition = true;

                MSgLog = "GenUserInfo " + EventRecruit.UserID + " |  New User ";
                return IsInCondition;
            }


            //IsInCondition = IsWelcomeBackRefill(GameServiceID, Prefix, UserID);


            // Check  WelcomeBack + Refill
            IsInCondition = RecallUser.IsRecall(GameServiceID, UserID);

            if (IsInCondition)
            {
                DateTime StartDateCondition = DateTime.Parse("01-01-2020", US, DateTimeStyles.NoCurrentDateDefault);
                DateTime EndDateCondition = DateTime.Now;
                ResultCheckCondition = CheckCondition(EventCondition.CheckLogTopupRefill, GameServiceID, Prefix, UserID, StartDateCondition, EndDateCondition, 0);

                if (ResultCheckCondition.IsCondition)
                {
                    EventRecruit.EventType = EventTypeGetItem.WelcomeBackRefill;
                    GenUserInfo(EventRecruit.UserID, EventRecruit.EventID, EventTypeGetItem.WelcomeBackRefill);
                    IsInCondition = true;
                    MSgLog = "GenUserInfo " + EventRecruit.UserID + "| WelcomeBack   Refill ";
                    return IsInCondition;
                }

            }


            // Check  WelcomeBack + No Refill 
            IsInCondition = RecallUser.IsRecall(GameServiceID, UserID);

            if (IsInCondition)
            {
                DateTime StartDateCondition = DateTime.Parse("01-01-2020", US, DateTimeStyles.NoCurrentDateDefault);
                DateTime EndDateCondition = DateTime.Now;

                ResultCheckCondition = CheckCondition(EventCondition.CheckLogNoTopupRefill, GameServiceID, Prefix, UserID, StartDateCondition, EndDateCondition, 0);

                if (ResultCheckCondition.IsCondition)
                {
                    GenUserInfo(EventRecruit.UserID, EventRecruit.EventID, EventTypeGetItem.WelcomeBackNoRefill);
                    IsInCondition = true;
                    MSgLog = "GenUserInfo " + EventRecruit.UserID + "|  WelcomeBack  NoRefill ";
                    return IsInCondition;

                }
            }

        }
        catch (Exception ex)
        {
            Keeplog("Check  CheckConditionUser Error " + ex.Message.ToString() + " |  Result : " + IsInCondition + " |  GameServiceID + " + GameServiceID);
        }
        finally
        {

            Keeplog("Check  CheckConditionUser " + MSgLog);
        }


        return IsInCondition;


    }

    protected bool IsNewUsers(int GameServiceID, string prefix, string UserID)
    {
        //3    Condition Check New Users
        bool ISresult = false;
        CheckRegister ConditionCheckNewID = new CheckRegister();
        ResultCheckCondition checkCondition = new ResultCheckCondition();
        int ConditionPoint = 0; //
        try
        {


            foreach (var item in EventRecruit.EventConditionDetail.ToList())
            {


                if (item.EventType == EventTypeGetItem.NewUsers)
                {
                    checkCondition = CheckCondition(item.ConditionDetail, GameServiceID, prefix, UserID, item.StartDateCondition, item.EndDateCondition, ConditionPoint);
                    if (checkCondition.IsCondition)
                    {
                        EventRecruit.EventType = EventTypeGetItem.NewUsers;
                        ISresult = true;
                    }
                    else
                    {
                        ISresult = false;
                        return ISresult;
                    }

                    Keeplog("Check  IsNewUsers ConditionDetail : " + item.ConditionDetail + " | Result : " + ISresult.ToString() + " |  GameServiceID + " + GameServiceID + " | prefix " + prefix + " | StartDateCondition " + item.StartDateCondition + " |  EndDateCondition " + item.EndDateCondition);
                }

            }
        }
        catch (Exception ex)
        {

            Keeplog("IsNewUsers Error   " + ex.Message.ToString());
        }
        finally
        {

        }
        return ISresult;

    }

    //protected bool IsWelcomeBackRefill(int GameServiceID, string prefix, string UserID)
    //{
    //    bool ISresult = false;
    //    ResultCheckCondition checkCondition = new ResultCheckCondition();
    //    Recall recall = new Recall();
    //    //4   Condition Welcome Back Refill
    //    int ConditionPoint = 0; // ConditionPoint Check REfill

    //    try
    //    {

    //        foreach (var item in EventRecruit.EventConditionDetail.ToList())
    //        {

    //            if (item.EventType == EventTypeGetItem.WelcomeBackRefill)
    //            {
    //                //ISresult = recall.IsCampaignRecallNew(GameServiceID, prefix, UserID, Convert.ToDateTime(item.StartDateCondition), Convert.ToDateTime(item.EndDateCondition));
    //                checkCondition = CheckCondition(item.ConditionDetail, GameServiceID, prefix, UserID, item.StartDateCondition, item.EndDateCondition, ConditionPoint);

    //                if (checkCondition.IsCondition)
    //                {
    //                    EventRecruit.EventType = EventTypeGetItem.WelcomeBackRefill;
    //                    ISresult = true;
    //                }
    //                else
    //                {
    //                    ISresult = false;
    //                    return ISresult;
    //                }

    //                Keeplog("Check  IsWelcomeBackRefill ConditionDetail : " + item.ConditionDetail + " | Result : " + ISresult.ToString() + " |  GameServiceID + " + GameServiceID + " | prefix " + prefix + " | StartDateCondition " + item.StartDateCondition + " |  EndDateCondition " + item.EndDateCondition);
    //            }

    //        }

    //    }
    //    catch (Exception ex)
    //    {

    //        Keeplog("IsWelcomeBack Error   " + ex.Message.ToString());
    //    }
    //    finally
    //    {

    //    }
    //    return ISresult;
    //}

    //protected bool IsWelcomeBackNoRefill(int GameServiceID, string prefix, string UserID)
    //{
    //    bool ISresult = false;
    //    ResultCheckCondition checkCondition = new ResultCheckCondition();
    //    Recall recall = new Recall();
    //    //4   Condition WelcomeBack No Refill
    //    int ConditionPoint = 1; // ConditionPoint Check REfill

    //    try
    //    {

    //        foreach (var item in EventRecruit.EventConditionDetail.ToList())
    //        {

    //            if (item.EventType == EventTypeGetItem.WelcomeBackNoRefill)
    //            {

    //                //ISresult = recall.IsCampaignRecallNew(GameServiceID, prefix, UserID, Convert.ToDateTime(item.StartDateCondition), Convert.ToDateTime(item.EndDateCondition));
    //                checkCondition = CheckCondition(item.ConditionDetail, GameServiceID, prefix, UserID, item.StartDateCondition, item.EndDateCondition, ConditionPoint);

    //                if (checkCondition.IsCondition)
    //                {
    //                    EventRecruit.EventType = EventTypeGetItem.WelcomeBackNoRefill;
    //                    ISresult = true;


    //                }
    //                else
    //                {
    //                    ISresult = false;
    //                    return ISresult;
    //                }

    //                Keeplog("Check  IsWelcomeBackNoRefill ConditionDetail : " + item.ConditionDetail + " | Result : " + ISresult.ToString() + " |  GameServiceID + " + GameServiceID + " | prefix " + prefix + " | StartDateCondition " + item.StartDateCondition + " |  EndDateCondition " + item.EndDateCondition);
    //            }

    //        }

    //    }
    //    catch (Exception ex)
    //    {

    //        Keeplog("IsWelcomeBackNoRefill Error   " + ex.Message.ToString());
    //    }
    //    finally
    //    {

    //    }
    //    return ISresult;
    //}


}
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using wsRecruitEvent;

public partial class ReturnAuthen : WebBase
{
    protected void Page_Load(object sender, EventArgs e)
    {

        //CheckConditionNewUsers(EventRecruit.GameServiceID, EventRecruit.Prefix, EventRecruit.UserID);

        CheckReceiveToken resultToken = new CheckReceiveToken();
        GateWayLogin GateWay = new GateWayLogin();

        try
        {

            if (!Page.IsPostBack)
            {
                if (Request.QueryString["token"] != null)
                {
                    if (Request.QueryString["domain"] != null)
                    {

                        string Token = Request.QueryString["token"].ToString();
                        string Domain = Request.QueryString["domain"].ToString();

                        resultToken = GateWay.ReceiveToken(Token, Domain);

                        if (resultToken == CheckReceiveToken.Pass)
                        {
                            //   ProcessCheck();
                            CheckUserInfoEvent(EventRecruit.EventID, EventRecruit.UserID);
                            //CheckConditionUSer(EventRecruit.Prefix, EventRecruit.UserID , EventRecruit.GameServiceID );
                        }
                        else
                        {
                            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert(' กรุณาลองเข้าระบบใหม่อีกครัง'); window.location.href='" + PAGELOGIN + "';", true);
                        }

                    }
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert(' กรุณาลองเข้าระบบใหม่อีกครัง'); window.location.href='" + PAGELOGIN + "';", true);
                }

            }
        }
        catch (Exception ex)
        {
            // Insert_TransctLog("ReturnAuthen ERROR :" + ex.Message.ToString() + "ReturnAuthen :  ReceiveToken :" + resultToken.ToString() + " Domain : " + this.EventMember.Domain);
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('ไม่พบกิจกรรมนี้ในระบบ ค่ะ กรุณาลองเข้าหข้าเว็ปไซต์ใหม่อีกครัง'); window.location.href='" + PAGELOGIN + "';", true);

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
            EventRecruit.UserIdx = returnCheckUserInfo.UserIdx;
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
            Keeplog("CheckUserInfo UserID " + UserID + "   Result  " + returnCheckUserInfo.UserInfo.ToString());
            wsRecruitEvent.Close();
        }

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

                    // ISresult = ConditionCheckNewID.IsCheckNewIDRegister(GameServiceID, prefix, UserID, item.StartDateCondition, item.EndDateCondition);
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

    protected bool IsWelcomeBackRefill(int GameServiceID, string prefix, string UserID)
    {
        bool ISresult = false;
        ResultCheckCondition checkCondition = new ResultCheckCondition();
        Recall recall = new Recall();
        //4   Condition Welcome Back Refill
        int ConditionPoint = 0; // ConditionPoint Check REfill

        try
        {



            foreach (var item in EventRecruit.EventConditionDetail.ToList())
            {

                if (item.EventType == EventTypeGetItem.WelcomeBackRefill)
                {
                    //ISresult = recall.IsCampaignRecallNew(GameServiceID, prefix, UserID, Convert.ToDateTime(item.StartDateCondition), Convert.ToDateTime(item.EndDateCondition));
                    checkCondition = CheckCondition(item.ConditionDetail, GameServiceID, prefix, UserID, item.StartDateCondition, item.EndDateCondition, ConditionPoint);

                    if (checkCondition.IsCondition)
                    {
                        EventRecruit.EventType = EventTypeGetItem.WelcomeBackRefill;
                        ISresult = true;

                    }
                    else
                    {
                        ISresult = false;
                        return ISresult;
                    }

                    Keeplog("Check  IsWelcomeBackRefill ConditionDetail : " + item.ConditionDetail + " | Result : " + ISresult.ToString() + " |  GameServiceID + " + GameServiceID + " | prefix " + prefix + " | StartDateCondition " + item.StartDateCondition + " |  EndDateCondition " + item.EndDateCondition);
                }

            }
            //checkCondition = CheckCondition(EventCondition.CheckLogTopupRefill, GameServiceID, prefix, UserID, item.StartDateCondition, item.EndDateCondition, ConditionPoint);
            //if (checkCondition.IsCondition)
            //{
            //    EventRecruit.EventType = EventTypeGetItem.WelcomeBackRefill;
            //    ISresult = true;
            //}
            //else
            //{
            //    ISresult = false;
            //    return ISresult;
            //}
        }
        catch (Exception ex)
        {

            Keeplog("IsWelcomeBack Error   " + ex.Message.ToString());
        }
        finally
        {

        }
        return ISresult;
    }

    protected bool IsWelcomeBackNoRefill(int GameServiceID, string prefix, string UserID)
    {
        bool ISresult = false;
        ResultCheckCondition checkCondition = new ResultCheckCondition();
        Recall recall = new Recall();
        //4   Condition WelcomeBack No Refill
        int ConditionPoint = 1; // ConditionPoint Check REfill

        try
        {

            foreach (var item in EventRecruit.EventConditionDetail.ToList())
            {

                if (item.EventType == EventTypeGetItem.WelcomeBackNoRefill)
                {

                    //ISresult = recall.IsCampaignRecallNew(GameServiceID, prefix, UserID, Convert.ToDateTime(item.StartDateCondition), Convert.ToDateTime(item.EndDateCondition));
                    checkCondition = CheckCondition(item.ConditionDetail, GameServiceID, prefix, UserID, item.StartDateCondition, item.EndDateCondition, ConditionPoint);

                    if (checkCondition.IsCondition)
                    {
                        EventRecruit.EventType = EventTypeGetItem.WelcomeBackNoRefill;
                        ISresult = true;
                    }
                    else
                    {
                        ISresult = false;
                        return ISresult;
                    }

                    Keeplog("Check  IsWelcomeBackNoRefill ConditionDetail : " + item.ConditionDetail + " | Result : " + ISresult.ToString() + " |  GameServiceID + " + GameServiceID + " | prefix " + prefix + " | StartDateCondition " + item.StartDateCondition + " |  EndDateCondition " + item.EndDateCondition);
                }

            }
            //checkCondition = CheckCondition(EventCondition.CheckLogTopupRefill, GameServiceID, prefix, UserID, item.StartDateCondition, item.EndDateCondition, ConditionPoint);
            //if (!checkCondition.IsCondition)
            //{
            //    EventRecruit.EventType = EventTypeGetItem.WelcomeBackNoRefill;
            //    ISresult = true;
            //}
            //else
            //{
            //    ISresult = false;
            //    return ISresult;
            //}
        }
        catch (Exception ex)
        {

            Keeplog("IsWelcomeBackNoRefill Error   " + ex.Message.ToString());
        }
        finally
        {

        }
        return ISresult;
    }

    protected bool IsRecall(int GameServiceID, string UserID)
    {
        wsRecruitEvent.Recruit_Recall_ServieSoapClient wsRecruitEvent = new wsRecruitEvent.Recruit_Recall_ServieSoapClient();
        ResultLogRecall result = new ResultLogRecall();
        bool Isresult = false;


        try
        {
            result = wsRecruitEvent.CheckReCall(GameServiceID, UserID);
            switch (result)
            {
                case ResultLogRecall.Joine:
                    Isresult = true;
                    break;
                case ResultLogRecall.NotJoine:
                case ResultLogRecall.ElseError:
                default:
                    Isresult = false;
                    break;
            }
        }
        catch (Exception ex)
        {
            Keeplog("Check  IsRecall Error : " + ex.Message.ToString());
        }
        finally
        {
            Keeplog("Check  GameServiceID : " + GameServiceID + " UserID :  " + UserID + " | Result : " + result.ToString());
        }

        return Isresult;


    }

    //protected bool CheckConditionUser(string Prefix, string UserID, int EventID, int GameServiceID)
    //{

    //    bool IsInCondition = false;
    //    ResultCheckCondition ResultCheckCondition = new ResultCheckCondition();

    //    string MSgLog = String.Empty;
    //    try
    //    {


    //        IsInCondition = IsNewUsers(GameServiceID, Prefix, UserID);
    //        if (IsInCondition)
    //        {
    //            GenUserInfo(UserID, EventID, EventTypeGetItem.NewUsers);
    //            IsInCondition = true;

    //            MSgLog = "GenUserInfo " + EventRecruit.UserID + "| EventTypeGetItem.NewUsers ";
    //            return IsInCondition;
    //        }


    //        IsInCondition = IsWelcomeBackRefill(GameServiceID, Prefix, UserID);
    //        if (IsInCondition)
    //        {
    //            DateTime StartDateCondition = DateTime.Parse("01-01-2020", US, DateTimeStyles.NoCurrentDateDefault);
    //            DateTime EndDateCondition = DateTime.Now;

    //            ResultCheckCondition = CheckCondition(EventCondition.CheckLogTopupRefill, GameServiceID, Prefix, UserID, StartDateCondition, EndDateCondition, 0);
    //            if (ResultCheckCondition.IsCondition)
    //            {
    //                EventRecruit.EventType = EventTypeGetItem.WelcomeBackRefill;
    //                GenUserInfo(EventRecruit.UserID, EventRecruit.EventID, EventTypeGetItem.WelcomeBackRefill);
    //                IsInCondition = true;
    //                MSgLog = "GenUserInfo " + EventRecruit.UserID + "| EventTypeGetItem.WelcomeBackRefill ";
    //                return IsInCondition;
    //            }

    //        }


    //        IsInCondition = IsWelcomeBackNoRefill(GameServiceID, Prefix, UserID);
    //        if (IsInCondition)
    //        {
    //            DateTime StartDateCondition = DateTime.Parse("01-01-2020", US, DateTimeStyles.NoCurrentDateDefault);
    //            DateTime EndDateCondition = DateTime.Now;


    //            ResultCheckCondition = CheckCondition(EventCondition.CheckLogNoTopupRefill, GameServiceID, Prefix, UserID, StartDateCondition, EndDateCondition, 0);

    //            if (ResultCheckCondition.IsCondition)
    //            {
    //                GenUserInfo(EventRecruit.UserID, EventRecruit.EventID, EventTypeGetItem.WelcomeBackNoRefill);
    //                IsInCondition = true;
    //                MSgLog = "GenUserInfo " + EventRecruit.UserID + "| EventTypeGetItem.WelcomeBackNoRefill ";
    //                return IsInCondition;

    //            }

    //        }

    //    }
    //    catch (Exception ex)
    //    {
    //        Keeplog("Check  CheckConditionUser Error " + ex.Message.ToString() + " |  Result : " + IsInCondition + " |  GameServiceID + " + GameServiceID);
    //    }
    //    finally
    //    {

    //        Keeplog("Check  CheckConditionUser " + MSgLog);
    //    }


    //    return IsInCondition;


    //}
}
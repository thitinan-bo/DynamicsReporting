using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using wsRecruitEvent;

/// <summary>
/// Summary description for WebBase
/// </summary>
public class WebBase : System.Web.UI.Page
{
    public const string KEY = "vpkdi^h]v'5k,googlef^lb8iy[55555";
    public const string SULT = ",u-o,vp^j.9hF9Ut";
    protected string RECRUITSESSION = "EventRecruit";

    public string PAGELOGIN = "Login.aspx";
    public string PAGEEVENT = "RecruitRecallEvent.aspx";
    public string PAGENOTINCONDITION = "NotInCondition.aspx";

    public string DateRealTime = DateTime.Now.ToString("yyyy-MM-dd");   // วันปัจุบัน
    public string DatePrevious = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");   //-- ย้อยหลัง 1 วัน

    public System.Globalization.CultureInfo US = new System.Globalization.CultureInfo("en-US");


    public WebBase()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public void ClearCache()
    {
        Response.Expires = 0;
        Response.Cache.SetNoStore();
        Response.AppendHeader("Pragma", "no-cache");
        Response.CacheControl = "no-cache";
    }

    public MemberType GetMemberType(string prefix)
    {
        MemberType resultMemberType = new MemberType();

        switch (prefix)
        {
            case "THAS":
                resultMemberType = MemberType.THAS_AID;
                break;
            case "THTC":
                resultMemberType = MemberType.THTC_ThaiCyberGame;
                break;
            case "THPP":
                resultMemberType = MemberType.THPP_Playpark;
                break;
            case "SGPP":
                resultMemberType = MemberType.SGPP_Playpark_Singapore;
                break;
            case "MYPP":
                resultMemberType = MemberType.MYPP_Playpark_Malaysia;
                break;
            case "OTPP":
                resultMemberType = MemberType.OTPP_Plarpark_Other;
                break;
            case "IDPP":
                resultMemberType = MemberType.IDPP_Playpark_Indonesia;
                break;
            case "PHPP":
                resultMemberType = MemberType.PHPP_Playpark_Philipines;
                break;
            case "VNPP":
                resultMemberType = MemberType.VNPP_Playpark_Vietnam;
                break;
            case "INFB":
                resultMemberType = MemberType.INFB_Facebook;
                break;
            case "INPP":
                resultMemberType = MemberType.INPP_Playpark_Inter;
                break;
            case "INGG":
                resultMemberType = MemberType.INGG_Google_Inter;
                break;
            case "INLI":
                resultMemberType = MemberType.INLI_Line_Inter;
                break;
            default:
                resultMemberType = MemberType.Other;
                break;
        }


        return resultMemberType;
    }

    public RecruitEvent EventRecruit
    {
        get
        {
            RecruitEvent session = new RecruitEvent();
            if (this.Session[RECRUITSESSION] != null)
            {
                session = (RecruitEvent)this.Session[RECRUITSESSION];
            }
            return session;

        }
        set
        {
            this.Session[RECRUITSESSION] = value;
        }
    }

    public ResultCheckCondition CheckCondition(EventCondition condition, int GameServiceID, string Prefix, string UserID, DateTime StartDateCondition, DateTime EndDateCondition, int ConditionPoint)
    {
        wsRecruitEvent.Recruit_Recall_ServieSoapClient wsRecruitEvent = new wsRecruitEvent.Recruit_Recall_ServieSoapClient();
        ResultCheckCondition ResultCheckCondition = new ResultCheckCondition();
        CheckRegister checkRegister = new CheckRegister();
        CheckOnlineGame CheckOnline = new CheckOnlineGame();
        CheckRefill GetBilingPoint = new CheckRefill();

        CheckLogin CheckLoginLog = new CheckLogin();
        ResultLogTopup resultLogTopup = new ResultLogTopup();
        Recall recall = new Recall();
        CheckLvGame CheckLv = new CheckLvGame();
        int resultLV = 0;
        //bool IsRecall = false;

        ResultCheckCondition.resultMsgCondition = "ไม่ สามารถดรับรางวัลได้";
        ResultCheckCondition.IsCondition = false;
        ResultCheckCondition.resultPoint = -99;

        try
        {
            switch (condition)
            {
                case EventCondition.CheckRegister:
                    ResultCheckCondition.IsCondition = checkRegister.IsCheckNewIDRegister(GameServiceID, Prefix, UserID, StartDateCondition, EndDateCondition);

                    if (ResultCheckCondition.IsCondition)
                    {
                        ResultCheckCondition.resultMsgCondition = "สามารถดรับรางวัลได้";
                        ResultCheckCondition.IsCondition = true;
                        ResultCheckCondition.resultPoint = 1;
                    }
                    else
                    {
                        ResultCheckCondition.resultMsgCondition = "ไม่ สามารถดรับรางวัลได้";
                        ResultCheckCondition.IsCondition = false;
                    }

                    break;
                case EventCondition.CheckRefill:
                    ResultCheckCondition.resultPoint = GetBilingPoint.GetCashpoint(UserID, GameServiceID, StartDateCondition, EndDateCondition);
                    if (ResultCheckCondition.resultPoint >= ConditionPoint)
                    {
                        ResultCheckCondition.IsCondition = true;
                    }
                    else
                    {
                        ResultCheckCondition.IsCondition = false;
                    }
                    ResultCheckCondition.resultMsgCondition = Convert.ToString(ResultCheckCondition.resultPoint) + "/" + Convert.ToString(ConditionPoint);
                    break;
                case EventCondition.CheckLV:

                    resultLV = CheckLv.GetLvGame(GameServiceID, UserID);
                    if (resultLV >= ConditionPoint)
                    {
                        ResultCheckCondition.resultMsgCondition = Convert.ToString(resultLV) + "/" + Convert.ToString(ConditionPoint);// "สามารถดรับรางวัลได้";
                        ResultCheckCondition.IsCondition = true;
                        ResultCheckCondition.resultPoint = resultLV;
                    }
                    else
                    {
                        ResultCheckCondition.resultMsgCondition = Convert.ToString(resultLV) + "/" + Convert.ToString(ConditionPoint);// "ไม่ สามารถดรับรางวัลได้";
                        ResultCheckCondition.IsCondition = false;
                        ResultCheckCondition.resultPoint = 0;
                    }


                    break;
                case EventCondition.RecruitRecall:
                    // ไม่ได้ Login ในช่วงเวลาดังกล่าว
                    ResultCheckCondition.resultPoint = CheckLoginLog.CheckTotalLoginGame(GameServiceID, EventRecruit.Domain, UserID, StartDateCondition, EndDateCondition);
                    if (ResultCheckCondition.resultPoint == 0)
                    {
                        ResultCheckCondition.resultMsgCondition = "สามารถดรับรางวัลได้";
                        ResultCheckCondition.IsCondition = true;
                        ResultCheckCondition.resultPoint = 1;
                    }
                    else
                    {
                        ResultCheckCondition.resultMsgCondition = "ไม่ สามารถดรับรางวัลได้";
                        ResultCheckCondition.IsCondition = false;
                    }
                    //ResultCheckCondition.IsCondition = recall.IsCampaignRecallNew(GameServiceID, EventRecruit.Prefix, UserID, StartDateCondition, EndDateCondition);
                    //if (ResultCheckCondition.IsCondition)
                    //{
                    //    ResultCheckCondition.resultMsgCondition = "สามารถดรับรางวัลได้";
                    //    ResultCheckCondition.IsCondition = true;
                    //    ResultCheckCondition.resultPoint = 1;
                    //}
                    //else
                    //{
                    //    ResultCheckCondition.resultMsgCondition = "ไม่ สามารถดรับรางวัลได้";
                    //    ResultCheckCondition.IsCondition = false;
                    //}

                    break;
                case EventCondition.CheckLogLogin:

                    ResultCheckCondition.resultPoint = CheckLoginLog.CheckTotalLoginGame(GameServiceID, EventRecruit.Domain, UserID, StartDateCondition, EndDateCondition);
                    if (ResultCheckCondition.resultPoint >= ConditionPoint)
                    {
                        ResultCheckCondition.IsCondition = true;
                    }
                    else
                    {
                        ResultCheckCondition.IsCondition = false;
                    }
                    ResultCheckCondition.resultMsgCondition = Convert.ToString(ResultCheckCondition.resultPoint) + "/" + Convert.ToString(ConditionPoint);
                    break;
                case EventCondition.CheckLogTopupRefill:
                    resultLogTopup = wsRecruitEvent.CheckLogTopup(GameServiceID, UserID);
                    switch (resultLogTopup)
                    {
                        case ResultLogTopup.HaveData:
                            ResultCheckCondition.resultMsgCondition = "สามารถดรับรางวัลได้";
                            ResultCheckCondition.IsCondition = true;
                            ResultCheckCondition.resultPoint = 1;
                            break;
                        case ResultLogTopup.ElseError:
                        case ResultLogTopup.NoData:
                        default:
                            break;
                    }

                    if (resultLogTopup == ResultLogTopup.NoData)
                    {
                        ResultCheckCondition.resultPoint = GetBilingPoint.GetCashpoint(UserID, GameServiceID, StartDateCondition, EndDateCondition);
                        if (ResultCheckCondition.resultPoint > 0)
                        {
                            ResultCheckCondition.resultMsgCondition = "สามารถดรับรางวัลได้";
                            ResultCheckCondition.IsCondition = true;
                            ResultCheckCondition.resultPoint = 1;
                        }

                    }
                    break;
                case EventCondition.CheckLogNoTopupRefill:
                    resultLogTopup = wsRecruitEvent.CheckLogTopup(GameServiceID, UserID);
                    switch (resultLogTopup)
                    {
                        case ResultLogTopup.NoData:
                            ResultCheckCondition.resultPoint = GetBilingPoint.GetCashpoint(UserID, GameServiceID, StartDateCondition, EndDateCondition);
                            if (ResultCheckCondition.resultPoint == 0)
                            {
                                ResultCheckCondition.resultMsgCondition = "สามารถดรับรางวัลได้";
                                ResultCheckCondition.IsCondition = true;
                                ResultCheckCondition.resultPoint = 1;
                            }
                            break;
                        case ResultLogTopup.HaveData:
                        case ResultLogTopup.ElseError:
                        default:
                            break;
                    }
                    break;
                case EventCondition.CheckTotalLoginDate:

                    ResultCheckCondition.resultPoint = CheckLoginLog.CheckTotalLoginGame(GameServiceID, EventRecruit.Domain, UserID, StartDateCondition, EndDateCondition);

                    if (ResultCheckCondition.resultPoint >= ConditionPoint)
                    {
                        ResultCheckCondition.IsCondition = true;
                    }
                    else
                    {
                        ResultCheckCondition.IsCondition = false;
                    }
                    ResultCheckCondition.resultMsgCondition = Convert.ToString(ResultCheckCondition.resultPoint) + "/" + Convert.ToString(ConditionPoint);

                    break;
                case EventCondition.CheckTotalOnline:
                    ResultCheckCondition.resultPoint = CheckOnline.CheckOnline(GameServiceID, UserID);
                    if (ResultCheckCondition.resultPoint >= ConditionPoint)
                    {
                        ResultCheckCondition.IsCondition = true;
                    }
                    else
                    {
                        ResultCheckCondition.IsCondition = false;
                    }
                    ResultCheckCondition.resultMsgCondition = Convert.ToString(ResultCheckCondition.resultPoint) + "/" + Convert.ToString(ConditionPoint);

                    break;
                case EventCondition.OtherError:
                default:
                    ResultCheckCondition.IsCondition = false;
                    ResultCheckCondition.resultMsgCondition = "OtherError";
                    ResultCheckCondition.resultPoint = -99;
                    break;
            }

            Keeplog("CheckCondition | Condition :" + condition.ToString() + " | ResultMsg : " + ResultCheckCondition.resultMsgCondition + " | IsCondition " + ResultCheckCondition.IsCondition + " | GameServiceID  :" + GameServiceID + " | Prefix :  " + Prefix + " | UserID : " + UserID + " | StartDateCondition :" + StartDateCondition + " | EndDateCondition" + EndDateCondition);
        }
        catch (Exception ex)
        {

            Keeplog("Error CheckCondition : " + ex.Message.ToString() + "| condition " + condition.ToString() + " | GameServiceID  :" + GameServiceID + "|Prefix :  " + Prefix + "| UserID : " + UserID + " | StartDateCondition :" + StartDateCondition + " | EndDateCondition" + EndDateCondition);
        }
        finally
        {

            wsRecruitEvent.Close();
        }


        return ResultCheckCondition;
    }


    public void Keeplog(string LogMassage)
    {

        wsRecruitEvent.Recruit_Recall_ServieSoapClient wsRecruitEvent = new wsRecruitEvent.Recruit_Recall_ServieSoapClient();
        try
        {

            wsRecruitEvent.KeepTransLog(EventRecruit.EventID, EventRecruit.UserIdx, EventRecruit.UserID, HttpContext.Current.Request.Url.AbsolutePath, LogMassage, HttpContext.Current.Request.UserHostAddress, HttpContext.Current.Request.Browser.Browser);
        }
        catch (Exception ex)
        {

        }
        finally
        {
            wsRecruitEvent.Close();


        }

    }



    public string ClearPifix(string MasterId)
    {
        string[] UserID = MasterId.Split('.');
        string ResultUser = String.Empty;
        if (UserID.Length > 1)
        {
            ResultUser = UserID[1].ToString();
        }
        else
        {
            ResultUser = UserID[0].ToString(); // Perfix + UserId
        }

        return ResultUser;

    }


    public class ResultCheckCondition
    {

        public string resultMsgCondition { get; set; }
        public bool IsCondition { get; set; }
        public int resultPoint { get; set; }
    }

    public class RecruitEvent
    {
        public string EncryptEventID { get; set; }
        public int EventID { get; set; }
        public string EventName { get; set; }
        public string TitleNewUserUrl { get; set; }
        public string TitleWelcomeUrl { get; set; }
        public string EventDesc { get; set; }
        public string LinkGetItem { get; set; }


        public bool IsLogin { get; set; }
        public string UserID { get; set; }
        public string Domain { get; set; }


        public string Prefix { get; set; }
        public int UserIdx { get; set; }
        public int GameServiceID { get; set; }




        public List<EventConditionData> EventConditionDetail { get; set; }


        public EventTypeGetItem EventType { get; set; }

    }

    public class EventConditionData
    {

        public int EventConditionID { get; set; }
        public int ConditionTypeID { get; set; }
        public int ConditionID { get; set; }

        public DateTime StartDateCondition { get; set; }
        public DateTime EndDateCondition { get; set; }

        public EventCondition ConditionDetail { get; set; }
        public EventTypeGetItem EventType { get; set; }
    }


    //public enum Eventype
    //{
    //    OtherError = 99,
    //    NewUsers = 1,
    //    WelcomeBack = 2,
    //    ConditionCheckNewUsers = 3,
    //    ConditionWelcomeBack = 4
    //}



    public enum EventTypeGetItem
    {
        NotInCondition = 99,
        NewUsers = 1,
        WelcomeBackRefill = 2,
        WelcomeBackNoRefill = 3

    }

    public enum EventCondition
    {
        OtherError = 99,
        CheckTotalOnline = 9,
        CheckTotalLoginDate = 8,
        CheckLogNoTopupRefill = 7,
        CheckLogTopupRefill = 6,
        CheckLogLogin = 5,
        RecruitRecall = 4,
        CheckLV = 3,
        CheckRefill = 2,
        CheckRegister = 1
    }

    public enum MemberType
    {
        THPP_Playpark = 1,
        THAS_AID = 2,
        INFB_Facebook = 3,
        THTC_ThaiCyberGame = 4,
        RO_Ragnarok = 5,
        AU_Audition = 6,
        CB_Cabal = 7,
        YG_Yulgang = 8,
        GE_GranadoEspada = 9,
        MYPP_Playpark_Malaysia = 10,
        IDPP_Playpark_Indonesia = 11,
        PHPP_Playpark_Philipines = 12,
        VNPP_Playpark_Vietnam = 13,
        SGPP_Playpark_Singapore = 14,
        VNDZ_Vietnam = 15,
        OTPP_Plarpark_Other = 16,
        INPP_Playpark_Inter = 17,
        INMD_MobileID = 18,
        INGG_Google_Inter = 19,
        INLI_Line_Inter = 20,
        Other = 99
    }
}
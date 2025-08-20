using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using wsRecruitEvent;

public partial class AdminTooll_Recall : Webbase
{
    public const string SESS_USER_ID = "userID";
    public const string SESS_LEVEL = "level";

    protected void Page_Load(object sender, EventArgs e)
    {

        if (!Page.IsPostBack)
        {
            if (!this.ChkSessionCRM())
            {
                ClientScript.RegisterStartupScript(typeof(Page), "onLoad", "alert('กรุณา Login เข้าใช้งาน CRM ก่อน'); top.location.href='http://webtools.asiasoft.co.th/crm_new/main.aspx';", true);
            }
            else
            {
                DisplayEvent();
            }
        }







    }

    protected void RptGetItem_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {

    }


    protected void RptHistoryGetItem_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {

    }

    protected void DisplayEvent()
    {
        wsRecruitEvent.Recruit_Recall_ServieSoapClient wsRecall = new wsRecruitEvent.Recruit_Recall_ServieSoapClient();

        try
        {
            int EventID = 0;
            ReturnDataEvent[] data = wsRecall.AdminGetDataEvent(EventID);

            foreach (var item in data.ToList())
            {
                ddlEvent.Items.Add(new ListItem(item.EventName, Convert.ToString(item.EventID)));
            }

        }
        catch (Exception ex)
        {

            throw ex;
        }
        finally
        {
            wsRecall.Close();

        }


    }

    protected void lbtnSearch_Click(object sender, EventArgs e)
    {
        EventRecruit = new RecruitEvent();
        try
        {
            int EventID = Convert.ToInt32(ddlEvent.SelectedValue);

            LoadConfigEvent(EventID);
            CheckUserInfoEvent(EventID, txtID.Text);

            GetHistoryUser_Condition();

        }
        catch (Exception ex)
        {

            throw ex;
        }

    }


    protected void CheckUserInfoEvent(int EventID, string UserID)
    {
        wsRecruitEvent.Recruit_Recall_ServieSoapClient wsRecall = new Recruit_Recall_ServieSoapClient();

        ReturnCheckUserInfo returnCheckUserInfo = new ReturnCheckUserInfo();

        EventRecruit.EventID = EventID;
        EventRecruit.Prefix = GetPifix(UserID);
        EventRecruit.UserID = UserID;
        lblResultCheck.Text = "";







        bool IsConditionUser = false;

        try
        {

            returnCheckUserInfo = wsRecall.CheckUserInfo(UserID, EventID);
            EventRecruit.UserIdx = returnCheckUserInfo.UserIdx;
            switch (returnCheckUserInfo.UserInfo)
            {
                case ResultCheckUserInfo.NewUser:
                    GetCondition(EventRecruit.EventID);
                    IsConditionUser = CheckConditionUser(EventRecruit.Prefix, EventRecruit.UserID, EventRecruit.EventID, EventRecruit.GameServiceID);
                    if (IsConditionUser)
                    {
                        //Response.Redirect(PAGEEVENT, false);
                        DIVinComplete.InnerHtml = "ไม่สามารถ แสดงรายการได้ เนื่องจากไอดี นี้ ยังไม่ได้ เข้าระบบกิจกรรม. ";
                    }
                    else
                    {
                        lblResultCheck.Text = "NotInCondition";

                    }
                    break;
                case ResultCheckUserInfo.Already:
                    switch (returnCheckUserInfo.EventTypeID)
                    {
                        case 1:
                            lblResultCheck.Text = " ไอดี นี้ผ่านเงื่อนไข New Register";
                            break;
                        case 2:
                            lblResultCheck.Text = " ไอดี นี้ผ่านเงื่อนไข WelcomeBack  Refill ";
                            break;
                        case 3:
                            lblResultCheck.Text = " ไอดี นี้ผ่านเงื่อนไข WelcomeBack  No Refill ";
                            break;
                        default:
                            lblResultCheck.Text = "ไอดีนี้ ไม่ผ่านเงื่อนไข";
                            break;
                    }
                    break;
                case ResultCheckUserInfo.ErrorOther:
                default:
                    break;
            }

        }
        catch (Exception ex)
        {

        }
        finally
        {
            lblResultCheck.CssClass = "alert alert-light";
            wsRecall.Close();
        }

    }



    public string GetPifix(string MasterId)
    {
        string[] UserID = MasterId.Split('.');
        string ResultPifix = String.Empty;
        if (UserID.Length > 1)
        {
            ResultPifix = UserID[1].ToString();
        }
        else
        {
            ResultPifix = UserID[0].ToString(); // Perfix + UserId
        }

        return ResultPifix;

    }

    protected void GetCondition(int EventID)
    {
        wsRecruitEvent.Recruit_Recall_ServieSoapClient wsRecruitEvent = new Recruit_Recall_ServieSoapClient();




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


                EventRecruit.EventConditionDetail.Add(eventConditionData);

            }
        }
        catch (Exception ex)
        {

        }
        finally
        {
            wsRecruitEvent.Close();
        }

    }

    protected bool CheckConditionUser(string Prefix, string UserID, int EventID, int GameServiceID)
    {
        bool IsInCondition = false;
        Recall RecallUser = new Recall();
        string MSgLog = String.Empty;
        ResultCheckCondition ResultCheckCondition = new ResultCheckCondition();
        try
        {

            // Check New User
            IsInCondition = IsNewUsers(GameServiceID, Prefix, UserID);
            if (IsInCondition)
            {
                //GenUserInfo(UserID, EventID, EventTypeGetItem.NewUsers);

                lblResultCheck.Text = " ไอดี นี้ผ่านเงื่อนไข New Register";
                IsInCondition = true;
                return IsInCondition;
            }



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
                    lblResultCheck.Text = " ไอดี นี้ผ่านเงื่อนไข WelcomeBack  Refill ";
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
                    lblResultCheck.Text = " ไอดี นี้ผ่านเงื่อนไข WelcomeBack  No Refill ";
                    return IsInCondition;
                }
            }

        }
        catch (Exception ex)
        {

        }
        finally
        {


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

                    //   Keeplog("Check  IsNewUsers ConditionDetail : " + item.ConditionDetail + " | Result : " + ISresult.ToString() + " |  GameServiceID + " + GameServiceID + " | prefix " + prefix + " | StartDateCondition " + item.StartDateCondition + " |  EndDateCondition " + item.EndDateCondition);
                }

            }
        }
        catch (Exception ex)
        {

            //   Keeplog("IsNewUsers Error   " + ex.Message.ToString());
        }
        finally
        {

        }
        return ISresult;

    }




    protected void GetHistoryUser_Condition()
    {
        wsRecruitEvent.Recruit_Recall_ServieSoapClient wsRecruitEvent = new wsRecruitEvent.Recruit_Recall_ServieSoapClient();
        RptMissionList.DataSource = null;
        RptMissionList.DataBind();
        try
        {
            ReturnHistoryUser_Condition[] ReturnHistoryUser = wsRecruitEvent.GetHistoryUser_Condition(EventRecruit.EventID, EventRecruit.UserIdx);

            if (ReturnHistoryUser.ToList().Count() > 0)
            {
                if (ReturnHistoryUser != null)
                {
                    RptMissionList.DataSource = ReturnHistoryUser;
                    RptMissionList.DataBind();
                }
                else
                {
                    DIVinComplete.InnerHtml = "ไม่สามารถ แสดงรายการได้ เนื่องจากไอดี นี้ ยังไม่ได้ เข้าระบบกิจกรรม. ";
                }
            }
            else
            {
                DIVinComplete.InnerHtml = "ไม่สามารถ แสดงรายการได้ เนื่องจากไอดี นี้ ยังไม่ได้ เข้าระบบกิจกรรม ";

            }


        }
        catch (Exception ex)
        {


        }
        finally
        {
            wsRecruitEvent.Close();
        }


    }


    protected void RptMissionList_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        wsRecruitEvent.Recruit_Recall_ServieSoapClient wsRecruitEvent = new wsRecruitEvent.Recruit_Recall_ServieSoapClient();
        Label lblConditionPoint = (Label)e.Item.FindControl("lblConditionPoint");
        Image ImgBanner = (Image)e.Item.FindControl("ImgBanner");
        Label lblItemCode = (Label)e.Item.FindControl("lblItemCode");
        EventCondition ConditionType = new EventCondition();
        ResultCheckCondition resultCheck = new ResultCheckCondition();
        int ConditionPoint = 0;
        int UserPoint = 0;
        int StarusGetItem = 0;
        int ConditionID = 0;
        string ItemCode = String.Empty;
        string ResullDisplay = String.Empty;

        DateTime StartDateCondition;
        DateTime EndDateCondition;

        try
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                StarusGetItem = Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "StarusGetItem").ToString());
                ImgBanner.ImageUrl = DataBinder.Eval(e.Item.DataItem, "ConditionBannerDisplay").ToString();

                ConditionID = Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "ConditionID").ToString());
                UserPoint = Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "UserPoint").ToString());


                StartDateCondition = DateTime.Parse(DataBinder.Eval(e.Item.DataItem, "StartDateCondition").ToString(), US, DateTimeStyles.NoCurrentDateDefault);
                EndDateCondition = DateTime.Parse(DataBinder.Eval(e.Item.DataItem, "EndDateCondition").ToString(), US, DateTimeStyles.NoCurrentDateDefault);



                ConditionPoint = Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "ConditionPoint").ToString());
                ItemCode = DataBinder.Eval(e.Item.DataItem, "ItemCode").ToString();


                //Condition
                if (StarusGetItem > 0)
                {
                    // เมื่อกดรับรางวัลสำเร็จ               
                    lblConditionPoint.Text = DisplayInCondition(ConditionID, ConditionPoint, UserPoint);
                    lblItemCode.CssClass = "w-100  theme-btn-clame-reward complete";
                    lblItemCode.Text = "รางวัลสำเร็จ  " + ItemCode;
                    return;
                }
                else
                {

                    switch (ConditionID)
                    {
                        case 1: ConditionType = EventCondition.CheckRegister; break;
                        case 2: ConditionType = EventCondition.CheckRefill; break;
                        case 3: ConditionType = EventCondition.CheckLV; break;
                        case 4: ConditionType = EventCondition.RecruitRecall; break;
                        case 5: ConditionType = EventCondition.CheckLogLogin; break;
                        case 6: ConditionType = EventCondition.CheckLogTopupRefill; break;
                        case 7: ConditionType = EventCondition.CheckLogNoTopupRefill; break;
                        case 8: ConditionType = EventCondition.CheckTotalLoginDate; break;
                        case 9: ConditionType = EventCondition.CheckTotalOnline; break;
                        default: ConditionType = EventCondition.OtherError; break;
                    }



                    if ((ConditionType == EventCondition.CheckLogTopupRefill) || (ConditionType == EventCondition.CheckLogNoTopupRefill))
                    {
                        resultCheck.IsCondition = true; // ตรวจสอบ ประวัติไม่เคย เติมเงิน ไม่ต้องตรวจ
                        resultCheck.resultMsgCondition = "สามารถดรับรางวัลได้";

                    }
                    else
                    {
                        resultCheck = CheckCondition(ConditionType, EventRecruit.GameServiceID, EventRecruit.Prefix, EventRecruit.UserID, Convert.ToDateTime(StartDateCondition), Convert.ToDateTime(EndDateCondition), ConditionPoint);

                    }


                    if (resultCheck.IsCondition)
                    {//เมื่อผ่านเงื่อนไขแล้ว สามารถดรับรางวัลได้
                        lblItemCode.CssClass = "w-100  theme-btn-clame-reward active";
                        lblItemCode.Text = "ผ่านเงื่อนไขแล้ว ยังไม่ได้ กดรับ รางวัล";
                    }
                    else
                    { // เมื่อยังไม่ผ่านเงื่อนไข 
                        lblItemCode.CssClass = "w-100  theme-btn-clame-reward disable";
                        lblItemCode.Text = "ยังไม่ผ่านเงื่อนไข ";
                    }
                    lblConditionPoint.Text = resultCheck.resultMsgCondition;

                }
            }


        }
        catch (Exception ex)
        {


        }
        finally
        {
            wsRecruitEvent.Close();
        }
    }

    protected string DisplayInCondition(int ConditionID, int ConditionPoint, int UserPoint)
    {
        string ResultCondition = String.Empty;

        switch (ConditionID)
        {
            case 1: //สมัครในช่วง ในช่วงตั้งแต่ xx ถึง xx
            case 4: //ไม่ได้ login ในช่วงตั้งแต่ xx ถึง xx
            case 5: //ได้ login ในช่วงตั้งแต่ xx ถึง xx
            case 6: //ไม่เคยเติมเงิน 
            case 7: //เคยเติมเงิน 
                ResultCondition = "สามารถรับได้ทันที";
                break;
            default:
                ResultCondition = Convert.ToString(UserPoint) + "/" + Convert.ToString(ConditionPoint);
                break;
        }
        return ResultCondition;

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


        }
        finally
        {
            wsRecruitEvent.Close();

        }
        return data;

    }



}
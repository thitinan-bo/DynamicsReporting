using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using wsRecruitEvent;

public partial class RecruitRecallEvent : WebBase
{
    public string GameServiceID { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (EventRecruit.IsLogin == true)
                {
                    Display();
                    GetHistoryUser_Condition();
                }
                else
                {
                    Response.Redirect(PAGELOGIN, false);
                }

            }


            GameServiceID = Convert.ToString(EventRecruit.GameServiceID);
        }
        catch (Exception ex)
        {

            throw ex;
        }




    }



    protected void Display()
    {
        lblMasterID.Text = EventRecruit.UserID;

        if (EventRecruit.EventType == EventTypeGetItem.NewUsers)
        {
            ImgTitleHeader.ImageUrl = EventRecruit.TitleNewUserUrl;
        }
        else
        {
            ImgTitleHeader.ImageUrl = EventRecruit.TitleWelcomeUrl;
        }

        lbtnUseItemCode.PostBackUrl = EventRecruit.LinkGetItem;
        ltlEventDesc.Text = EventRecruit.EventDesc;
        //GameServiceID = Convert.ToString(EventRecruit.GameServiceID);


    }


    protected void GetHistoryUser_Condition()
    {
        wsRecruitEvent.Recruit_Recall_ServieSoapClient wsRecruitEvent = new wsRecruitEvent.Recruit_Recall_ServieSoapClient();
        DIVinComplete.Visible = false;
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
                    DIVinComplete.Visible = true;
                }
            }
            else
            {
                DIVinComplete.Visible = true;
            }




        }
        catch (Exception ex)
        {

            Keeplog("GetHistoryUser_Condition Error " + ex.Message.ToString());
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
        LinkButton lbtnGetItem = (LinkButton)e.Item.FindControl("lbtnGetItem");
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

                lbtnGetItem.Attributes["HistoryUser_GetItemID"] = DataBinder.Eval(e.Item.DataItem, "HistoryUser_GetItemID").ToString();
                lbtnGetItem.Attributes["GetItemConditionID"] = DataBinder.Eval(e.Item.DataItem, "GetItemConditionID").ToString();
                lbtnGetItem.Attributes["ConditionID"] = DataBinder.Eval(e.Item.DataItem, "ConditionID").ToString();
                lbtnGetItem.Attributes["ConditionPoint"] = DataBinder.Eval(e.Item.DataItem, "ConditionPoint").ToString();
                lbtnGetItem.Attributes["StartDateCondition"] = DataBinder.Eval(e.Item.DataItem, "StartDateCondition").ToString();
                lbtnGetItem.Attributes["EndDateCondition"] = DataBinder.Eval(e.Item.DataItem, "EndDateCondition").ToString();

                lbtnGetItem.Attributes["ItemCode"] = DataBinder.Eval(e.Item.DataItem, "ItemCode").ToString();
                lbtnGetItem.Attributes["StarusGetItem"] = DataBinder.Eval(e.Item.DataItem, "StarusGetItem").ToString();




                //Condition
                if (StarusGetItem > 0)
                {
                    // เมื่อกดรับรางวัลสำเร็จ               
                    lblConditionPoint.Text = DisplayInCondition(ConditionID, ConditionPoint, UserPoint);
                    lbtnGetItem.CssClass = "w-100  theme-btn-clame-reward complete";
                    lbtnGetItem.Text = ItemCode;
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
                        lbtnGetItem.CssClass = "w-100  theme-btn-clame-reward active";
                    }
                    else
                    { // เมื่อยังไม่ผ่านเงื่อนไข 
                        lbtnGetItem.CssClass = "w-100  theme-btn-clame-reward disable";
                    }
                    lblConditionPoint.Text = resultCheck.resultMsgCondition;

                }
            }


        }
        catch (Exception ex)
        {


            Keeplog("GetHistoryUser_Condition Error " + ex.Message.ToString());
        }
        finally
        {
            wsRecruitEvent.Close();
        }

    }

    protected void lbtnGetItem_Click(object sender, EventArgs e)
    {
        FixItemCodeGame FixOwner = new FixItemCodeGame();
        LinkButton lbtnGetItem = (LinkButton)sender;
        wsRecruitEvent.Recruit_Recall_ServieSoapClient wsRecruitEvent = new wsRecruitEvent.Recruit_Recall_ServieSoapClient();
        int HistoryUser_ConditionID = Convert.ToInt32(lbtnGetItem.Attributes["HistoryUser_GetItemID"].ToString());

        int GetItemConditionID = Convert.ToInt32(lbtnGetItem.Attributes["GetItemConditionID"].ToString());
        int ConditionID = Convert.ToInt32(lbtnGetItem.Attributes["ConditionID"].ToString());
        int ConditionPoint = Convert.ToInt32(lbtnGetItem.Attributes["ConditionPoint"].ToString());

        string StartDateCondition = lbtnGetItem.Attributes["StartDateCondition"].ToString();
        string EndDateCondition = lbtnGetItem.Attributes["EndDateCondition"].ToString();

        EventCondition ConditionType = new EventCondition();
        ResultCheckCondition resultCheck = new ResultCheckCondition();
        ReturnDataGetItem resultGetItem = new ReturnDataGetItem();
        string MsgScript = String.Empty;
        MsgScript = "reward_incomplete()";

        string ItemCode = lbtnGetItem.Attributes["ItemCode"].ToString();
        int StarusGetItem = Convert.ToInt32(lbtnGetItem.Attributes["StarusGetItem"].ToString());




        try
        {

            if (StarusGetItem > 0)
            {
                MsgScript = "reward_complete('" + ItemCode + "')";
                ScriptManager.RegisterStartupScript(this, base.GetType(), "Pop", MsgScript, true);
                return;
            }




            if (EventRecruit.EventType != EventTypeGetItem.NotInCondition)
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

                //resultCheck = CheckCondition(ConditionType, EventRecruit.GameServiceID, EventRecruit.Prefix, EventRecruit.UserID, Convert.ToDateTime(StartDateCondition), Convert.ToDateTime(EndDateCondition), ConditionPoint);

                if ((ConditionType == EventCondition.CheckLogTopupRefill) || (ConditionType == EventCondition.CheckLogNoTopupRefill))
                {
                    resultCheck.IsCondition = true; // ตรวจสอบ ประวัติไม่เคย เติมเงิน ไม่ต้องตรวจ
                    resultCheck.resultPoint = 1;
                }
                else
                {
                    resultCheck = CheckCondition(ConditionType, EventRecruit.GameServiceID, EventRecruit.Prefix, EventRecruit.UserID, Convert.ToDateTime(StartDateCondition), Convert.ToDateTime(EndDateCondition), ConditionPoint);

                }

                if (resultCheck.IsCondition)
                {
                    resultGetItem = wsRecruitEvent.ConditionUser_GetItem(HistoryUser_ConditionID, GetItemConditionID, EventRecruit.UserIdx, resultCheck.resultPoint, EventRecruit.EventID);

                    if (resultGetItem.resultGet == ResultGetItem.Success)
                    {
                        ///Fix Item Code
                        FixOwner.FixOwner(EventRecruit.UserID, resultGetItem.itemCode, EventRecruit.GameServiceID);

                        MsgScript = "reward_complete('" + resultGetItem.itemCode + "')";


                        GetHistoryUser_Condition();
                    }
                }
                else
                {
                    MsgScript = "reward_incomplete()";


                }
                ScriptManager.RegisterStartupScript(this, base.GetType(), "Pop", MsgScript, true);
            }
        }
        catch (Exception ex)
        {

            Keeplog("GetItem Error " + ex.Message.ToString());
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


    protected void lbtnLogout_Click(object sender, EventArgs e)
    {
        ClearCache();
        Response.Redirect(PAGELOGIN + "?EventID=" + EventRecruit.EncryptEventID, false);
    }


}
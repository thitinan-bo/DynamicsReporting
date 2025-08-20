using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using wsLuckySpinCenter;
//using wsLoginAmount;
//using wsLuckySpinCenter;
//using wsTREventCenter;

public partial class Event : WebBase
{

    protected void Page_Load(object sender, EventArgs e)
    {

        try
        {

            if (!Page.IsPostBack)
            {
                GetClassImages();

                if (EventLogin.IsLogin == true)
                {
                    DailyMissionList();
                    DisplayMission();
                    DisplayPoint();
                    GetAwardExtra();
                    if (EventLogin.AwardExtraType == 0)
                    {
                        divAwardExtra.Visible = false;
                    }
                    else
                    {
                        divAwardExtra.Visible = true;
                    }


                }
                else
                {
                    Response.Redirect(PageLogin);
                }
            }


        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error Page_Load : " + ex.Message.ToString() + " **'); window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID + "';", true);
            Insert_TransctLog("Event.aspx ", "Error Page_Load | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | Exception : " + ex.Message.ToString());
        }






    }

    protected void GetClassImages()
    {
        try
        {
            ltrfavicon.Text = "<link rel=\"shortcut icon\" href=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/ico/favicon.png\">";
            ltrbootstrap.Text = "<link rel=\"stylesheet\" href=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/bootstrap.min.css\">";
            ltrpopper.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/js/popper.min.js\"></script>";
            ltrplaypark.Text = "<link href=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/playpark.custom.css\" rel=\"stylesheet\">";
            ltrtemplate.Text = "<link href=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/template-img-luckyspin.css\" rel=\"stylesheet\">";
            ltrhover.Text = "<link href=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/hover.css\" rel=\"stylesheet\">";
            ltrcarousel.Text = "<link href=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/owl.carousel.min.css\" rel=\"stylesheet\">";
            ltrdefault.Text = "<link href=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/owl.theme.default.min.css\" rel=\"stylesheet\">";
            ltrjquery.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/js/jquery.min.js\"></script>";
            ltrbootsrapJS.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/js/bootstrap.min.js\"></script>";
            ltrplayparkJS.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/js/playpark.custom.js\"></script>";
            ltrsweetalert2.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/js/sweetalert2.all.js\"></script>";
            ltrcarouselJS.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/js/owl.carousel.min.js\"></script>";
            ltrjqueryrotate.Text = "<script type=\"text/javascript\" src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/js/jQueryRotate.js\"></script>";
            ltrheader.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/images/template-header-title-inv.png\" class=\"img-fluid invisible\">";
            ltrheader1.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/images/template-btn-header.png\" class=\"img-fluid invisible\">";
            ltrheader2.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/images/template-btn-header.png\" class=\"img-fluid invisible\">";
            ltrheader3.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/images/template-btn-header.png\" class=\"img-fluid invisible\">";
            ltrheader4.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/images/template-btn-header.png\" class=\"img-fluid invisible\">";
            ltrsectionlistitem.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/images/template-title-section.png\" class=\"img-fluid invisible\">";
            ltritemlist.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/images/reward-all.png\" class=\"my-4\">";
            ltrsectiongetreward.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/images/template-title-section.png\" class=\"img-fluid invisible\">";
            ltrroulette.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/images/roulette-main.png\" id=\"roulette\" class=\"img-fluid\">";
            ltrroulettestate.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/images/roulette-btn-state-1.png\" class=\"img-fluid invisible\">";
            ltrroulettepin.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/images/roulette-pin.png\" class=\"img-fluid\">";
            ltrsectionreward.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/images/template-title-section.png\" class=\"img-fluid invisible\">";
            ltrsectionrole.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/images/template-title-section.png\" class=\"img-fluid invisible\">";
            ltrEventDetailList.Text = EventLogin.EventDatail;

            switch (EventLogin.GameServiceID)
            {
                case 8://YG
                case 10://AU
                case 102://DN
                case 213://TR
                case 244://RAN
                case 269://FF
                case 259: //TSM
                case 277://SWM
                    ltrnote1.Text = "หมายเหตุ : หลังใช้งานไอเทมโค้ด จะได้รับรางวัลภายใน 1 - 3 วัน";
                    ltrnote2.Text = "หมายเหตุ : ระบบจะ Reset ภารกิจรายวันในเวลา 00.00 น. ตลอดระยะเวลากิจกรรม";
                    ltrnote3.Text = "** ทีมงานขอสงวนสิทธิ์ในการเปลี่ยนแปลงเงื่อนไขโดยไม่ต้องแจ้งให้ทราบล่วงหน้า **";
                    ltrfooter.Text = "©2018 Asiasoft Corporation Public Company Limited. All rights reserved.";
                    break;
                default:
                    ltrnote1.Text = "หมายเหตุ : ระบบจะ Reset ภารกิจรายวันในเวลา 00.00 น. ตลอดระยะเวลากิจกรรม";
                    ltrnote2.Text = "หมายเหตุ : ระบบจะ Reset ภารกิจรายวันในเวลา 00.00 น. ตลอดระยะเวลากิจกรรม";
                    ltrnote3.Text = "** ทีมงานขอสงวนสิทธิ์ในการเปลี่ยนแปลงเงื่อนไขโดยไม่ต้องแจ้งให้ทราบล่วงหน้า **";
                    ltrfooter.Text = "©2018 Asiasoft Corporation Public Company Limited. All rights reserved.";
                    break;
            }
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error GetClassImages : " + ex.Message.ToString() + " **'); window.location.href='" + PageEvent + "';", true);
            Insert_TransctLog("Event.aspx ", "Error GetClassImages | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
    }
    protected void DisplayPoint()
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        wsLuckySpinCenter.ReturnCheckUserInfo result = new wsLuckySpinCenter.ReturnCheckUserInfo();

        try
        {
            result = wsluckyspin.GetBalancePoint(EventLogin.UserIdx, EventLogin.EventIdx);
            EventLogin.DisplayPoint = result.Point;
            lblDisplayPoint.Text = Convert.ToString(result.Point);

        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error GetBalancePointTSM : " + ex.Message.ToString() + " **'); window.location.href='Event.aspx';", true);
            Insert_TransctLog("Event.aspx ", "Error GetBalancePoint | UserIdx : " + EventLogin.UserIdx + " | EventIdx : " + EventLogin.EventIdx + "  | result " + result.Point + " | Exception : " + ex.Message.ToString());
        }
        finally
        {
            wsluckyspin.Close();
        }

    }
    protected void DisplayMission()
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        wsLuckySpinCenter.ReturnMission ReturnMission = new wsLuckySpinCenter.ReturnMission();
        string ImportList = String.Empty;
        string tblImportList = String.Empty;


        try
        {
            ReturnMission data = wsluckyspin.CountMission(EventLogin.UserIdx, EventLogin.EventIdx);
            EventLogin.TotalItemList = data.TotalItemList;
            EventLogin.CountDailyMission = data.CountDailyMission;


            tblImportList += "<div class=\"col-12 text-center c-mission-ts\">รับสิทธิ์สุ่มประจำวันไปเเล้ว";
            tblImportList += "<span> " + data.CountDailyMission + "</span>/<span>" + data.TotalMission + " </span>ครั้ง";
            tblImportList += "</div>";

            ImportList += tblImportList;
            ltrMissionCount.Text = ImportList;
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error CountMission : " + ex.Message.ToString() + " **'); window.location.href='" + PageEvent + "';", true);
            Insert_TransctLog("Event.aspx ", "Error CountMission | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
        finally
        {
            wsluckyspin.Close();
        }
    }

    protected void lbtnGetItemCode_Click(object sender, EventArgs e)
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        FixItemCodeGame FixItemCodeGame = new FixItemCodeGame();
        ReturnDataItem GetItem = new ReturnDataItem();
        try
        {

            // ตรวจสอบ แต้มใน ระบบ กับ แต้มที่ได้มาจาก Ncash ต้อง >  0 
            if ((EventLogin.DisplayPoint > 0))// && EventLogin.NCashPoint > 0)
            {
                GetItem = wsluckyspin.UserGetItem(EventLogin.UserIdx, EventLogin.EventIdx);

                GetItem.ItemCode = GetItem.ItemCode.Replace("\n", "");
                GetItem.ItemName = GetItem.ItemName.Replace("\n", "");

                ShowMsgFixOwner(GetItem.ItemID, GetItem.ItemCode, GetItem.ItemName, GetItem.UserGetItem);
                DailyMissionList();
                DisplayMission();
                DisplayPoint();
                GetAwardExtra();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number('0','** สิทธิการกดสุ่มไม่เพียงพอ **','')", true);
            }
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error lbtnGetItemCode : " + ex.Message.ToString() + " **'); window.location.href='Event.aspx';", true);
            Insert_TransctLog("Event.aspx ", "Error lbtnGetItemCode | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
        finally
        {
            wsluckyspin.Close();
        }
    }

    protected void ShowMsgFixOwner(int ItemID, string ItemCode, string ItemName, ResultUserGetItem resultGetItem)
    {
        FixItemCodeGame FixItem = new FixItemCodeGame();

        string MsgScript = String.Empty;

        switch (resultGetItem)
        {
            case ResultUserGetItem.Success:

                  FixItem.FixOwner(EventLogin.UserID, ItemCode, EventLogin.GameServiceID);

                MsgScript = "random_number(" + ItemID + ",'" + ItemCode + "','" + ItemName + "'," + EventLogin.TotalItemList + " )";
                break;
            case ResultUserGetItem.UserFound:
                MsgScript = "random_number('0','**GetItem Error Code -1  เกิดข้อผิดพลาด กรุณาลองใหม่อีกครั้ง **','')";
                break;
            case ResultUserGetItem.PointNotUse:
                MsgScript = "random_number('0','**GetItem Error Code -2   สิทธิการกดสุ่มไม่เพียงพอ **','')";
                break;
            case ResultUserGetItem.PointFound:
                MsgScript = "random_number('0','**GetItem Error Code -3  สิทธิการกดสุ่มไม่เพียงพอ **','')";
                break;
            case ResultUserGetItem.NoITem:
                MsgScript = "random_number('0','**GetItem Error Code -4  เกิดข้อผิดพลาด ไอเท็มหมด **','')";
                break;
            case ResultUserGetItem.ItemOutofStock:
                MsgScript = "random_number('0','**GetItem Error Code -5  เกิดข้อผิดพลาด ไอเท็มหมด **','')";
                break;
            case ResultUserGetItem.UpdatePointError:
                MsgScript = "random_number('0','**GetItem Error Code -6  เกิดข้อผิดพลาด กรุณาลองใหม่อีกครั้ง **','')";
                break;
            case ResultUserGetItem.UpdateStockError:
                MsgScript = "random_number('0','**GetItem Error Code -7  เกิดข้อผิดพลาด กรุณาลองใหม่อีกครั้ง **','')";
                break;
            case ResultUserGetItem.UserGetItemError:
                MsgScript = "random_number('0','**GetItem Error Code -8  เกิดข้อผิดพลาด กรุณาลองใหม่อีกครั้ง **','')";
                break;
            case ResultUserGetItem.ErrorOther:
            default:
                MsgScript = "random_number('0','** -9 เกิดข้อผิดพลาด กรุณาลองใหม่อีกครั้ง **','')window.location.href='" + PageEvent + "'";
                break;
        }


        ScriptManager.RegisterStartupScript(this, base.GetType(), "Pop", MsgScript, true);


    }

    protected void RptMissionList_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        int MissionPoint = 0;
        int UserMission = 0;
        int MissionNo = 1;
        int MissionID = 0;
        int MissionMap = 0;
        int MissionType = 0;
        try
        {

            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Label lblMissionName = (Label)e.Item.FindControl("lblMissionName");
                Label lblMissionDesc = (Label)e.Item.FindControl("lblMissionDesc");

                Label lblMissionPoint = (Label)e.Item.FindControl("lblMissionPoint");
                Label lblUserMission = (Label)e.Item.FindControl("lblUserMission");
                Label lblMissionNo = (Label)e.Item.FindControl("lblMissionNo");

                Button btnGetPoint = (Button)e.Item.FindControl("btnGetPoint");

                lblMissionNo.Text = Convert.ToString(MissionNo++);
                lblMissionName.Text = DataBinder.Eval(e.Item.DataItem, "MissionName").ToString();
                lblMissionDesc.Text = DataBinder.Eval(e.Item.DataItem, "MissionDesc").ToString();
                lblMissionPoint.Text = DataBinder.Eval(e.Item.DataItem, "Condition").ToString();

                MissionPoint = Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Condition").ToString());
                UserMission = Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "CountDailyMission").ToString());
                MissionID = Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "MissionID").ToString());
                MissionMap = Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "MissionMap").ToString());
                MissionType = Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "MissionType").ToString());

                btnGetPoint.Attributes["MissionMap"] = DataBinder.Eval(e.Item.DataItem, "MissionMap").ToString();
                btnGetPoint.Attributes["MissionID"] = DataBinder.Eval(e.Item.DataItem, "MissionID").ToString();
                btnGetPoint.Attributes["MissionPoint"] = Convert.ToString(MissionPoint);

                /// ดูประวัติ การรับ รายวัน
                if (UserMission > 0)
                {
                    //// < !--เพิ่ม Class "complete" เมื่อกดรับรางวัลสำเร็จ-- >
                    //UserMission =  GetMissionPoint(MissionType, MissionID, MissionMap);
                    lblUserMission.Text = Convert.ToString(UserMission);
                    btnGetPoint.CssClass = "w-100 theme-btn-clame-reward complete";
                    btnGetPoint.Attributes["UserMission"] = Convert.ToString(UserMission);
                    return;
                }


                UserMission = GetMissionPoint(MissionType, MissionID, MissionMap);
                btnGetPoint.Attributes["UserMission"] = Convert.ToString(UserMission);


                if (UserMission >= MissionPoint)
                {
                    //< !--เพิ่ม Class "active" เมื่อเคลียร์ภารกิจสำเร็จเเต่ยังไม่กดรับรางวัล-- >
                    lblUserMission.Text = Convert.ToString(UserMission);
                    btnGetPoint.CssClass = "w-100 theme-btn-clame-reward active";
                    return;
                }
                else
                {
                    //< !--เพิ่ม Class "disable" เมื่อภารกิจยังเคลียร์ไม่สำเร็จ-- >
                    btnGetPoint.CssClass = "w-100 theme-btn-clame-reward disable";
                    btnGetPoint.OnClientClick = "tier_reward_incomplete()";
                }


            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void DailyMissionList()
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();

        try
        {
            ReturnMission[] data = wsluckyspin.DailyMissionList(EventLogin.UserIdx, EventLogin.EventIdx);
            RptMissionList.DataSource = data;
            RptMissionList.DataBind();
        }
        catch (Exception ex)
        {

            throw ex;
        }
        finally
        {
            wsluckyspin.Close();
        }

    }

    protected void btnGetPoint_Click(object sender, EventArgs e)
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        wsLuckySpinCenter.ResultUPDBalancePoint ResultUPDBalancePoint = new ResultUPDBalancePoint();
        string MsgScript = String.Empty;
        Button btnGetPoint = (Button)sender;

        int missionId = Convert.ToInt32(btnGetPoint.Attributes["MissionID"].ToString());
        int MissionPoint = Convert.ToInt32(btnGetPoint.Attributes["MissionPoint"].ToString());
        int UserMission = Convert.ToInt32(btnGetPoint.Attributes["UserMission"].ToString());
        int MissionMap = Convert.ToInt32(btnGetPoint.Attributes["MissionMap"].ToString());

        try
        {
            ResultUPDBalancePoint = wsluckyspin.UPDBalanceMission(EventLogin.UserIdx, EventLogin.EventIdx, missionId, UserMission);
            //ResultUPDBalancePoint = ResultUPDBalancePoint.Success;
            switch (ResultUPDBalancePoint)
            {
                case ResultUPDBalancePoint.Success:
                    //  btnGetPoint.OnClientClick = "tier_reward_complete()";
                    MsgScript = "tier_reward_complete()";
                    break;
                case ResultUPDBalancePoint.UserNotFound:
                case ResultUPDBalancePoint.AlredyGetPoint:
                case ResultUPDBalancePoint.InsertError:
                case ResultUPDBalancePoint.UpdatePointErr:
                case ResultUPDBalancePoint.ErrorOther:
                default:
                    // btnGetPoint.OnClientClick = "tier_reward_incomplete()";
                    MsgScript = "tier_reward_incomplete()";
                    break;
            }

            DailyMissionList();
            DisplayMission();
            DisplayPoint();
            GetAwardExtra();

            Insert_TransctLog("Event.aspx ", "btnGetPoint Mission | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | missionId  : " + missionId + "| MissionPoint " + MissionPoint + " | ResultUPDBalancePoint " + ResultUPDBalancePoint.ToString());

            ScriptManager.RegisterStartupScript(this, base.GetType(), "Pop", MsgScript, true);

        }
        catch (Exception ex)
        {
            Insert_TransctLog("Event.aspx ", "Error btnGetPoint Mission  | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | missionId  : " + missionId + "| MissionPoint " + MissionPoint + "| ex " + ex.ToString());
        }
        finally
        {
            wsluckyspin.Close();

        }





    }

    protected int GetMissionPoint(int missionType, int missionID, int MissionMap)
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();

        CheckMission chkMission = new CheckMission();
        int MissionPoint = 0;

        try
        {
            MissionPoint = chkMission.GetPointMission(missionType, EventLogin.GameServiceID, EventLogin.Domain, EventLogin.UserID, EventLogin.Currency, missionID, MissionMap);

        }
        catch (Exception ex)
        {

            Insert_TransctLog("Event.aspx ", "GetMissionPoint Error Exception | UserIdx : " + EventLogin.UserIdx + " | EventIdx : " + EventLogin.EventIdx + "| MissionType : " + missionType + " | Exception : " + ex.Message.ToString());
        }


        return MissionPoint;

    }

    protected void GetAwardExtra()
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        try
        {
            ReturnMission data = wsluckyspin.CountAwardExtra(EventLogin.UserIdx, EventLogin.EventIdx);

            string ImportList = String.Empty;
            string tblImportList = String.Empty;

            if (data.PointExtra >= EventLogin.ItemPontExtra)
            {
                tblImportList += "<div class=\"col-12 align-self-start mission-mission-title\">";
                tblImportList += "<div class=\"row text-center\">";
                tblImportList += "<div class=\"col-12\">แต้มสะสมพิเศษ";
                tblImportList += "<span data-toggle=\"tooltip\" data-placement=\"bottom\" title=\"แต้มสะสมพิเศษ คือ แต้มที่ผู้เล่นสุ่มครบตามจำนวนครั้งที่กำหนด จะเลือกรับไอเทมที่กำหนดไว้ได้ทันที\">";
                tblImportList += "<i class=\"fas fa-question-circle\"></i></span> : <span> " + data.PointExtra + " </span>/<span> " + EventLogin.ItemPontExtra + " </span> ";
                tblImportList += "</div></div></div>";
                tblImportList += "<div class=\"col-12 align-self-end mt-2\">";
                tblImportList += "<a href=\"AwardExtra.aspx\" class=\"w-100  theme-btn-clame-reward active\">รับรางวัล </a>";
                tblImportList += "</div>";
            }
            else
            {
                tblImportList += "<div class=\"col-12 align-self-start mission-mission-title\">";
                tblImportList += "<div class=\"row text-center\">";
                tblImportList += "<div class=\"col-12\">แต้มสะสมพิเศษ";
                tblImportList += "<span data-toggle=\"tooltip\" data-placement=\"bottom\" title=\"แต้มสะสมพิเศษ คือ แต้มที่ผู้เล่นสุ่มครบตามจำนวนครั้งที่กำหนด จะเลือกรับไอเทมที่กำหนดไว้ได้ทันที\">";
                tblImportList += "<i class=\"fas fa-question-circle\"></i></span> : <span> " + data.PointExtra + " </span>/<span> " + EventLogin.ItemPontExtra + " </span> ";
                tblImportList += "</div></div></div>";
                tblImportList += "<div class=\"col-12 align-self-end mt-2\">";
                tblImportList += "<a href=\"javascript: void(0)\" class=\"w-100  theme-btn-clame-reward disable\">รับรางวัล </a>";
                tblImportList += "</div>";
            }

            ImportList += tblImportList;
            ltrAwardExtra.Text = ImportList;
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error GetAwardExtra : " + ex.Message.ToString() + " **'); window.location.href='" + PageEvent + "';", true);
            Insert_TransctLog("Event.aspx ", "Error GetAwardExtra | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
        finally
        {
            wsluckyspin.Close();
        }
    }


}
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using wsLoginAmount;
using wsLuckySpinCenter;
using wsTREventCenter;

public partial class Event : WebBase
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            EventLogin = new EventSession();
            EventLogin.UserIdx = 30538;
            EventLogin.EventIdx = 16;
            EventLogin.GameServiceID = 259;
            EventLogin.UserID = "THPP.501794201";
            EventLogin.AwardExtraType = 1;
            EventLogin.CountExtra = 100;
            //EventLogin.StartDate = Convert.ToDateTime("2019-06-11");
            //EventLogin.EndDate = Convert.ToDateTime("2019-07-12");
            EventLogin.CanLogin = true;
            if (!Page.IsPostBack)
            {
                if (EventLogin.CanLogin != true)
                {
                    Response.Redirect(PageLogin);
                }
                else
                {
                    UpdBalancePoint(0, 0, 0);
                    GetClassImages();
                    CountMission();
                    GetMissionList();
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
            }
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error Page_Load : " + ex.Message.ToString() + " **'); window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID + "';", true);
            Insert_TransctLog("Event.aspx ", "Error Page_Load | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
    }

    protected void UpdBalancePoint(int Point, int ChkGetPoint, int MissionID)
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        try
        {
            ReturnCheckUserInfo data = wsluckyspin.UpdBalancePoint(EventLogin.UserIdx, Point, ChkGetPoint, MissionID, EventLogin.EventIdx);
            switch (data.GetBalancePoint)
            {
                case ResultGetBalancePoint.Success:
                    EventLogin.Point = data.Point;
                    break;
                case ResultGetBalancePoint.SelPointError:
                    break;
                case ResultGetBalancePoint.GetPointError:
                    break;
                case ResultGetBalancePoint.UsePointError:
                    break;
                case ResultGetBalancePoint.ErrorOther:
                    break;
            }
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error UpdBalancePoint : " + ex.Message.ToString() + " **'); window.location.href='" + PageEvent + "';", true);
            Insert_TransctLog("Event.aspx ", "Error UpdBalancePoint | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
        finally
        {
            wsluckyspin.Close();
        }
    }

    protected void CountMission()
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        try
        {
            ReturnMission data = wsluckyspin.CountMission(EventLogin.UserIdx, EventLogin.EventIdx);
            EventLogin.Chanel = data.Chanel;
            EventLogin.Condition1 = data.Condition1;
            EventLogin.Condition2 = data.Condition2;
            string ImportList = String.Empty;
            string tblImportList = String.Empty;

            tblImportList += "<div class=\"col-12 text-center c-mission-ts\">รับสิทธิ์สุ่มประจำวันไปเเล้ว";
            tblImportList += "<span> " + data.Condition1 + "</span>/<span>" + data.Condition2 + " </span>ครั้ง";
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

    protected void GetMissionList()
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        wsTREventCenter.wsTaleRunnerEventCenterSoapClient wstreventcenter = new wsTREventCenter.wsTaleRunnerEventCenterSoapClient();
        wsLoginAmount.LoginAmountCenterServiceSoapClient wsloginAmount = new wsLoginAmount.LoginAmountCenterServiceSoapClient();
        wsLoginAmount.ReturnCheckHourOnline resultCheckHourOnline = new ReturnCheckHourOnline();

        ReturnShowLoginAmount LoginAmount = new ReturnShowLoginAmount();
        CheckRefill GetBilingPoint = new CheckRefill();
        try
        {
            ReturnMission[] data = wsluckyspin.MissionList(EventLogin.UserIdx, DateTime.Now.ToString("yyyy-MM-dd"), EventLogin.EventIdx);
            if (data.Count() > 0)
            {
                bool resultMsg = false;
                int Cashpoint_playmallTotal_to_game = 0;
                int Cashpoint_playmall_to_game = 0;
                string ReturnMessage = "";
                string ImportList = String.Empty;
                string tblImportList = String.Empty;

                foreach (ReturnMission mission in data)
                {
                    switch (EventLogin.GameServiceID)
                    {
                        case 8:
                            #region YG
                            if (mission.StatusGet == 0)
                            {
                                switch (mission.MissionType)
                                {
                                    case 1://เช็คล็อคอิน
                                        if (EventLogin.Domain == "INFB")
                                        {
                                            LoginAmount = wsloginAmount.GetLoginAmountYGINFB(EventLogin.UserID, 13, DateTime.Now.ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd"));

                                        }
                                        else if (EventLogin.Domain == "THAS")
                                        {
                                            LoginAmount = wsloginAmount.GetLoginAmountYGTHAS(EventLogin.UserID, EventLogin.GameServiceID, DateTime.Now.ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd"));
                                        }
                                        else
                                        {
                                            LoginAmount = wsloginAmount.GetLoginAmountYGINPP(EventLogin.UserID, EventLogin.GameServiceID, DateTime.Now.ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd"));
                                        }
                                        switch (LoginAmount.resultReturn)
                                        {
                                            case ResultShowLoginAmount.Success:
                                                EventLogin.Mission = LoginAmount.TotalDateLogin;
                                                break;
                                            case ResultShowLoginAmount.datetimeInvalid:
                                                break;
                                            case ResultShowLoginAmount.gameIDInvalid:
                                                break;
                                            case ResultShowLoginAmount.userInvalid:
                                                break;
                                            case ResultShowLoginAmount.Other:
                                            default:
                                                break;
                                        }
                                        ReturnMessage = LoginAmount.resultReturn.ToString();
                                        break;
                                    case 2://เช็คเวลาออนไลน์
                                        break;
                                    case 3://เช็ครอบวิ่ง/รอบเต้น/ลงดัน
                                        break;
                                    case 4://เช็คเติมเงิน                    
                                        //Total Topup playmall
                                        Cashpoint_playmall_to_game = GetBilingPoint.CheckRefillByChannelTotalCash_Playmall_RealTime(EventLogin.UserID, 173, 999, 99, Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), 99, ref resultMsg);
                                        //Total Exchange playmall
                                        Cashpoint_playmallTotal_to_game = GetBilingPoint.CheckRefillByCash_PlayMall_RealTime(EventLogin.UserID, EventLogin.GameServiceID, "THB", 99, Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), ref resultMsg);
                                        if (Cashpoint_playmall_to_game <= Cashpoint_playmallTotal_to_game)
                                        {
                                            EventLogin.Mission = Cashpoint_playmall_to_game;
                                        }
                                        else
                                        {
                                            EventLogin.Mission = Cashpoint_playmallTotal_to_game;
                                        }
                                        //******************end*********************//
                                        break;
                                    default:
                                        break;
                                }

                                if (EventLogin.Mission >= mission.Condition)
                                {
                                    string MissionID = MISCoreLibrary.ClsEncrypt.EncryptURL_STD(mission.MissionID.ToString(), KEY, SULT);
                                    tblImportList += "<div class=\"col-12  mb-4\">";
                                    tblImportList += "<div class=\"row mission-wrapper h-100 mx-0 py-3\">";
                                    tblImportList += "<div class=\"col-12 align-self-start mission-mission-title\">";
                                    tblImportList += "<div class=\"row\">";
                                    tblImportList += "<div class=\"col-12\">";
                                    tblImportList += "<i class=\"fas fa-flag-checkered\"></i>ภารกิจที่ <span>" + mission.MissionID + "</span>";
                                    tblImportList += "<ul class=\"mission-desc m-0\"><li>" + mission.MissionName + " (สำเร็จเเล้ว  <span>" + EventLogin.Mission + "</span>/<span>" + mission.Condition + "</span> " + mission.ConditionDesc + ")";
                                    tblImportList += "</li></ul>";
                                    tblImportList += "</div></div></div>";
                                    tblImportList += "<div class=\"col-12 align-self-end mt-2\">";
                                    tblImportList += "<input type=\"button\" onclick=\"GetPoint('" + MissionID + "')\" id=\"btnGetPoint\" value=\"รับ 1 สิทธิ์\" class=\"w-100 theme-btn-clame-reward active\"/>";
                                    tblImportList += "</div></div></div>";
                                }
                                else
                                {
                                    tblImportList += "<div class=\"col-12  mb-4\">";
                                    tblImportList += "<div class=\"row mission-wrapper h-100 mx-0 py-3\">";
                                    tblImportList += "<div class=\"col-12 align-self-start mission-mission-title\">";
                                    tblImportList += "<div class=\"row\">";
                                    tblImportList += "<div class=\"col-12\">";
                                    tblImportList += "<i class=\"fas fa-flag-checkered\"></i>ภารกิจที่ <span>" + mission.MissionID + "</span>";
                                    tblImportList += "<ul class=\"mission-desc m-0\"><li>" + mission.MissionName + " (สำเร็จเเล้ว  <span>" + EventLogin.Mission + "</span>/<span>" + mission.Condition + "</span> " + mission.ConditionDesc + ")";
                                    tblImportList += "</li></ul>";
                                    tblImportList += "</div></div></div>";
                                    tblImportList += "<div class=\"col-12 align-self-end mt-2\">";
                                    tblImportList += "<a href=\"javascript: void(0)\" class=\"w-100 theme-btn-clame-reward disable\" onclick=\"tier_reward_incomplete()\">รับ 1 สิทธิ์</a>";
                                    tblImportList += "</div></div></div>";
                                }
                            }
                            else
                            {
                                tblImportList += "<div class=\"col-12  mb-4\">";
                                tblImportList += "<div class=\"row mission-wrapper h-100 mx-0 py-3\">";
                                tblImportList += "<div class=\"col-12 align-self-start mission-mission-title\">";
                                tblImportList += "<div class=\"row\">";
                                tblImportList += "<div class=\"col-12\">";
                                tblImportList += "<i class=\"fas fa-flag-checkered\"></i>ภารกิจที่ <span>" + mission.MissionID + "</span>";
                                tblImportList += "<ul class=\"mission-desc m-0\"><li>" + mission.MissionName + " (สำเร็จเเล้ว  <span>" + mission.Condition + "</span>/<span>" + mission.Condition + "</span> " + mission.ConditionDesc + ")";
                                tblImportList += "</li></ul>";
                                tblImportList += "</div></div></div>";
                                tblImportList += "<div class=\"col-12 align-self-end mt-2\">";
                                tblImportList += "<a href=\"javascript: void(0)\" class=\"w-100 theme-btn-clame-reward complete\">รับ 1 สิทธิ์</a>";
                                tblImportList += "</div></div></div>";

                                Insert_TransctLog("Event.aspx ", "ChkMission | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | GameServiceID : " + EventLogin.GameServiceID + " | ภารกิจที่ : " + mission.MissionID + " | MissionName : " + mission.MissionName + " | MissionPoint : " + mission.Condition + "/" + mission.Condition + " | EventIdx : " + EventLogin.EventIdx + " | Return : รับแต้มสำเร็จ");
                            }
                            #endregion
                            break;
                        case 10:
                            #region AU
                            if (mission.StatusGet == 0)
                            {
                                if (EventLogin.StartDate <= DateTime.Now && EventLogin.EndDate >= DateTime.Now)
                                {
                                    switch (mission.MissionType)
                                    {
                                        case 1://เช็คล็อคอิน
                                            break;
                                        case 2://เช็คเวลาออนไลน์
                                            break;
                                        case 3://เช็ครอบวิ่ง/รอบเต้น/ลงดัน
                                            ReturnEventAULuckySpin AULucky = new ReturnEventAULuckySpin();
                                            if (EventLogin.Prefix == "THPP")
                                            {
                                                string UserID = EventLogin.UserID.Substring(5);
                                                AULucky = wsluckyspin.EventAULuckySpin(UserID, mission.MissionID);
                                            }
                                            else
                                            {
                                                AULucky = wsluckyspin.EventAULuckySpin(EventLogin.UserID, mission.MissionID);
                                            }

                                            switch (AULucky.EventAULuckySpin)
                                            {
                                                case ResultEventAULuckySpin.Success:
                                                    EventLogin.Mission = AULucky.Condition;
                                                    string MissionID = MISCoreLibrary.ClsEncrypt.EncryptURL_STD(mission.MissionID.ToString(), KEY, SULT);
                                                    tblImportList += "<div class=\"col-12  mb-4\">";
                                                    tblImportList += "<div class=\"row mission-wrapper h-100 mx-0 py-3\">";
                                                    tblImportList += "<div class=\"col-12 align-self-start mission-mission-title\">";
                                                    tblImportList += "<div class=\"row\">";
                                                    tblImportList += "<div class=\"col-12\">";
                                                    tblImportList += "<i class=\"fas fa-flag-checkered\"></i>ภารกิจที่ <span>" + mission.MissionID + "</span>";
                                                    tblImportList += "<ul class=\"mission-desc m-0\"><li>" + mission.MissionName + " (สำเร็จเเล้ว  <span>" + AULucky.Condition + "</span>/<span>" + mission.Condition + "</span> " + mission.ConditionDesc + ")";
                                                    tblImportList += "</li></ul>";
                                                    tblImportList += "</div></div></div>";
                                                    tblImportList += "<div class=\"col-12 align-self-end mt-2\">";
                                                    tblImportList += "<input type=\"button\" onclick=\"GetPoint('" + MissionID + "')\" id=\"btnGetPoint\" value=\"รับ 1 สิทธิ์\" class=\"w-100 theme-btn-clame-reward active\"/>";
                                                    tblImportList += "</div></div></div>";
                                                    break;
                                                case ResultEventAULuckySpin.Fail:
                                                    EventLogin.Mission = AULucky.Condition;
                                                    tblImportList += "<div class=\"col-12  mb-4\">";
                                                    tblImportList += "<div class=\"row mission-wrapper h-100 mx-0 py-3\">";
                                                    tblImportList += "<div class=\"col-12 align-self-start mission-mission-title\">";
                                                    tblImportList += "<div class=\"row\">";
                                                    tblImportList += "<div class=\"col-12\">";
                                                    tblImportList += "<i class=\"fas fa-flag-checkered\"></i>ภารกิจที่ <span>" + mission.MissionID + "</span>";
                                                    tblImportList += "<ul class=\"mission-desc m-0\"><li>" + mission.MissionName + " (สำเร็จเเล้ว  <span>" + AULucky.Condition + "</span>/<span>" + mission.Condition + "</span> " + mission.ConditionDesc + ")";
                                                    tblImportList += "</li></ul>";
                                                    tblImportList += "</div></div></div>";
                                                    tblImportList += "<div class=\"col-12 align-self-end mt-2\">";
                                                    tblImportList += "<a href=\"javascript: void(0)\" class=\"w-100 theme-btn-clame-reward disable\" onclick=\"tier_reward_incomplete()\">รับ 1 สิทธิ์</a>";
                                                    tblImportList += "</div></div></div>";
                                                    break;
                                                case ResultEventAULuckySpin.UserNotFound:
                                                    ClientScript.RegisterClientScriptBlock(typeof(Page), "", string.Format("alert('** ไอดีของคุณไม่ได้อยู่ในเงื่อนไข ไม่สามารถเข้าร่วมกิจกรรมได้ **');  window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID + "';"), true);
                                                    break;
                                                case ResultEventAULuckySpin.EventNumInvalid:
                                                    ClientScript.RegisterClientScriptBlock(typeof(Page), "", string.Format("alert('** เกิดข้อผิดพลาด ไม่สามารถเข้าร่วมกิจกรรมได้ **');  window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID + "';"), true);
                                                    break;
                                            }
                                            ReturnMessage = AULucky.EventAULuckySpin.ToString();
                                            break;
                                        case 4://เช็คเติมเงิน
                                            break;
                                        default:
                                            break;
                                    }
                                    Insert_TransctLog("Event.aspx ", "ChkMission | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | GameServiceID : " + EventLogin.GameServiceID + " | ภารกิจที่ : " + mission.MissionID + " | MissionName : " + mission.MissionName + " | MissionPoint : " + EventLogin.Mission + "/" + mission.Condition + " | EventIdx : " + EventLogin.EventIdx + " | Return : " + ReturnMessage);
                                }
                                else
                                {
                                    tblImportList += "<div class=\"col-12  mb-4\">";
                                    tblImportList += "<div class=\"row mission-wrapper h-100 mx-0 py-3\">";
                                    tblImportList += "<div class=\"col-12 align-self-start mission-mission-title\">";
                                    tblImportList += "<div class=\"row\">";
                                    tblImportList += "<div class=\"col-12\">";
                                    tblImportList += "<i class=\"fas fa-flag-checkered\"></i>ภารกิจที่ <span>" + mission.MissionID + "</span>";
                                    tblImportList += "<ul class=\"mission-desc m-0\"><li>" + mission.MissionName + " (สำเร็จเเล้ว  <span>" + EventLogin.Mission + "</span>/<span>" + mission.Condition + "</span> " + mission.ConditionDesc + ")";
                                    tblImportList += "</li></ul>";
                                    tblImportList += "</div></div></div>";
                                    tblImportList += "<div class=\"col-12 align-self-end mt-2\">";
                                    tblImportList += "<a href=\"javascript: void(0)\" class=\"w-100 theme-btn-clame-reward disable\" onclick=\"tier_reward_incomplete()\">รับ 1 สิทธิ์</a>";
                                    tblImportList += "</div></div></div>";
                                }
                            }
                            else
                            {
                                tblImportList += "<div class=\"col-12  mb-4\">";
                                tblImportList += "<div class=\"row mission-wrapper h-100 mx-0 py-3\">";
                                tblImportList += "<div class=\"col-12 align-self-start mission-mission-title\">";
                                tblImportList += "<div class=\"row\">";
                                tblImportList += "<div class=\"col-12\">";
                                tblImportList += "<i class=\"fas fa-flag-checkered\"></i>ภารกิจที่ <span>" + mission.MissionID + "</span>";
                                tblImportList += "<ul class=\"mission-desc m-0\"><li>" + mission.MissionName + " (สำเร็จเเล้ว  <span>" + mission.Condition + "</span>/<span>" + mission.Condition + "</span> " + mission.ConditionDesc + ")";
                                tblImportList += "</li></ul>";
                                tblImportList += "</div></div></div>";
                                tblImportList += "<div class=\"col-12 align-self-end mt-2\">";
                                tblImportList += "<a href=\"javascript: void(0)\" class=\"w-100 theme-btn-clame-reward complete\">รับ 1 สิทธิ์</a>";
                                tblImportList += "</div></div></div>";

                                Insert_TransctLog("Event.aspx ", "ChkMission | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | GameServiceID : " + EventLogin.GameServiceID + " | ภารกิจที่ : " + mission.MissionID + " | MissionName : " + mission.MissionName + " | MissionPoint : " + mission.Condition + "/" + mission.Condition + " | EventIdx : " + EventLogin.EventIdx + " | Return : รับแต้มสำเร็จ");
                            }
                            #endregion
                            break;
                        case 102:
                            #region DN
                            wsDNDolis.DOLISWebServiceSoapClient wsdnlis = new wsDNDolis.DOLISWebServiceSoapClient();
                            if (mission.StatusGet == 0)
                            {
                                switch (mission.MissionType)
                                {
                                    case 1://เช็คล็อคอิน
                                        switch (EventLogin.Domain)
                                        {
                                            case "INPP":
                                                LoginAmount = wsloginAmount.GetLoginAmountDNINPP(EventLogin.UserID, EventLogin.GameServiceID, DateTime.Now.ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd"));
                                                switch (LoginAmount.resultReturn)
                                                {
                                                    case ResultShowLoginAmount.Success:
                                                        EventLogin.Mission = LoginAmount.TotalDateLogin;
                                                        break;
                                                    case ResultShowLoginAmount.datetimeInvalid:
                                                        break;
                                                    case ResultShowLoginAmount.gameIDInvalid:
                                                        break;
                                                    case ResultShowLoginAmount.userInvalid:
                                                        break;
                                                    case ResultShowLoginAmount.Other:
                                                    default:
                                                        break;
                                                }
                                                break;
                                            case "INFB":
                                                LoginAmount = wsloginAmount.GetLoginAmountDNINFB(EventLogin.UserID, 12, DateTime.Now.ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd"));
                                                switch (LoginAmount.resultReturn)
                                                {
                                                    case ResultShowLoginAmount.Success:
                                                        EventLogin.Mission = LoginAmount.TotalDateLogin;
                                                        break;
                                                    case ResultShowLoginAmount.datetimeInvalid:
                                                        break;
                                                    case ResultShowLoginAmount.gameIDInvalid:
                                                        break;
                                                    case ResultShowLoginAmount.userInvalid:
                                                        break;
                                                    case ResultShowLoginAmount.Other:
                                                    default:
                                                        break;
                                                }
                                                break;
                                            case "THAS":
                                                LoginAmount = wsloginAmount.GetLoginAmountDNTHAS(EventLogin.UserID, EventLogin.GameServiceID, DateTime.Now.ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd"));
                                                switch (LoginAmount.resultReturn)
                                                {
                                                    case ResultShowLoginAmount.Success:
                                                        EventLogin.Mission = LoginAmount.TotalDateLogin;
                                                        break;
                                                    case ResultShowLoginAmount.datetimeInvalid:
                                                        break;
                                                    case ResultShowLoginAmount.gameIDInvalid:
                                                        break;
                                                    case ResultShowLoginAmount.userInvalid:
                                                        break;
                                                    case ResultShowLoginAmount.Other:
                                                    default:
                                                        break;
                                                }
                                                break;
                                        }
                                        ReturnMessage = LoginAmount.resultReturn.ToString();
                                        break;
                                    case 2://เช็คเวลาออนไลน์
                                        DateTime date = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd"));
                                        DataTable dt = wsdnlis.GetMaxCharacterLevelAndPlayTimeForAccount("EyeAdmin", "djemals13579", date, EventLogin.UserID);
                                        DataRow dr = dt.Rows[0];
                                        EventLogin.Mission = Convert.ToInt32(dr["TotalPlayTime"]);
                                        EventLogin.Mission = EventLogin.Mission / 3600;
                                        break;
                                    case 3://เช็ครอบวิ่ง/รอบเต้น/ลงดัน
                                        break;
                                    case 4://เช็คเติมเงิน
                                        switch (EventLogin.Domain)
                                        {
                                            case "INPP":
                                                string userid = EventLogin.UserID;
                                                userid = userid.Substring(9);
                                                string UserID = "INPP." + userid;
                                                //Total Topup playmall
                                                Cashpoint_playmall_to_game = GetBilingPoint.CheckRefillByChannelTotalCash_Playmall_RealTime(UserID, 173, 999, 99, Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), 99, ref resultMsg);
                                                //Total Exchange playmall
                                                Cashpoint_playmallTotal_to_game = GetBilingPoint.CheckRefillByCash_PlayMall_RealTime(UserID, EventLogin.GameServiceID, "THB", 99, Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), ref resultMsg);

                                                if (resultMsg == false)
                                                {
                                                    //Total Topup playmall
                                                    Cashpoint_playmall_to_game = GetBilingPoint.CheckRefillByChannelTotalCash_Playmall_RealTime(EventLogin.UserID, 173, 999, 99, Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), 99, ref resultMsg);
                                                    //Total Exchange playmall
                                                    Cashpoint_playmallTotal_to_game = GetBilingPoint.CheckRefillByCash_PlayMall_RealTime(EventLogin.UserID, EventLogin.GameServiceID, "THB", 99, Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), ref resultMsg);
                                                }
                                                break;
                                            default:
                                                //Total Topup playmall
                                                Cashpoint_playmall_to_game = GetBilingPoint.CheckRefillByChannelTotalCash_Playmall_RealTime(EventLogin.UserID, 173, 999, 99, Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), 99, ref resultMsg);
                                                //Total Exchange playmall
                                                Cashpoint_playmallTotal_to_game = GetBilingPoint.CheckRefillByCash_PlayMall_RealTime(EventLogin.UserID, EventLogin.GameServiceID, "THB", 99, Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), ref resultMsg);
                                                break;
                                        }

                                        if (Cashpoint_playmall_to_game <= Cashpoint_playmallTotal_to_game)
                                        {
                                            EventLogin.Mission = Cashpoint_playmall_to_game;
                                        }
                                        else
                                        {
                                            EventLogin.Mission = Cashpoint_playmallTotal_to_game;
                                        }
                                        //******************end*********************//
                                        break;
                                    default:
                                        break;
                                }
                                if (EventLogin.Mission >= mission.Condition)
                                {

                                }
                                else
                                {

                                }
                            }
                            else
                            {

                            }
                            #endregion
                            break;
                        case 213:
                            #region TR
                            if (mission.StatusGet == 0)
                            {
                                if (EventLogin.StartDate <= DateTime.Now && EventLogin.EndDate >= DateTime.Now)
                                {
                                    switch (mission.MissionType)
                                    {
                                        case 1://เช็คล็อคอิน
                                            LoginAmount = wsloginAmount.GetLoginAmount(EventLogin.UserID, EventLogin.GameServiceID, DateTime.Now.ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd"));
                                            switch (LoginAmount.resultReturn)
                                            {
                                                case ResultShowLoginAmount.Success:
                                                    EventLogin.Mission = LoginAmount.TotalDateLogin;
                                                    break;
                                                case ResultShowLoginAmount.datetimeInvalid:
                                                    break;
                                                case ResultShowLoginAmount.gameIDInvalid:
                                                    break;
                                                case ResultShowLoginAmount.userInvalid:
                                                    break;
                                                case ResultShowLoginAmount.Other:
                                                default:
                                                    break;
                                            }
                                            ReturnMessage = LoginAmount.resultReturn.ToString();
                                            break;
                                        case 2://เช็คเวลาออนไลน์
                                            ResultCheckTimeLogin dataTime = wstreventcenter.GetSumTime(EventLogin.UserID, DateTime.Now.ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd"));
                                            switch (dataTime.Result_CheckTimeLogin)
                                            {
                                                case Result_CheckTimeLogin.Success:
                                                    EventLogin.Mission = dataTime.SumTime;
                                                    break;
                                                case Result_CheckTimeLogin.IDInvalid:
                                                    break;
                                                case Result_CheckTimeLogin.DateInvalid:
                                                    break;
                                                case Result_CheckTimeLogin.UserIDnotFound:
                                                    break;
                                                case Result_CheckTimeLogin.DataNotFound:
                                                    break;
                                                case Result_CheckTimeLogin.ElseError:
                                                    break;
                                                default:
                                                    break;
                                            }
                                            ReturnMessage = dataTime.Result_CheckTimeLogin.ToString();
                                            break;
                                        case 3://เช็ครอบวิ่ง/รอบเต้น/ลงดัน
                                            ReturnShowRoundCountMapDate RoundCount = wstreventcenter.ShowRoundCountMapDate(EventLogin.UserID, Convert.ToInt32(mission.MissionMap));
                                            switch (RoundCount.RoundCountMapDate)
                                            {
                                                case ResultShowRoundCountMapDate.ok:
                                                    EventLogin.Mission = RoundCount.CountRound;
                                                    break;
                                                case ResultShowRoundCountMapDate.IDInvalid:
                                                    break;
                                                case ResultShowRoundCountMapDate.EventIDnotFound:
                                                    break;
                                                case ResultShowRoundCountMapDate.EventNotFound:
                                                    break;
                                                case ResultShowRoundCountMapDate.UserNotFound:
                                                    break;
                                                case ResultShowRoundCountMapDate.RoundNotFound:
                                                    break;
                                                case ResultShowRoundCountMapDate.elseerror:
                                                    break;
                                            }
                                            ReturnMessage = RoundCount.RoundCountMapDate.ToString();
                                            break;
                                        case 4://เช็คเติมเงิน
                                            //Total Topup playmall
                                            Cashpoint_playmall_to_game = GetBilingPoint.CheckRefillByChannelTotalCash_Playmall_RealTime(EventLogin.UserID, 173, 999, 99, Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), 99, ref resultMsg);
                                            //Total Exchange playmall
                                            Cashpoint_playmallTotal_to_game = GetBilingPoint.CheckRefillByCash_PlayMall_RealTime(EventLogin.UserID, EventLogin.GameServiceID, "THB", 99, Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), ref resultMsg);
                                            if (Cashpoint_playmall_to_game <= Cashpoint_playmallTotal_to_game)
                                            {
                                                EventLogin.Mission = Cashpoint_playmall_to_game;
                                            }
                                            else
                                            {
                                                EventLogin.Mission = Cashpoint_playmallTotal_to_game;
                                            }
                                            //******************end*********************//
                                            break;
                                        case 5://ตกปลา
                                            ReturnShowAmountFishing FishingCount = wstreventcenter.ShowAmountFishing(EventLogin.UserID, Convert.ToInt32(mission.MissionMap), DateTime.Now.ToString("yyyyMMdd"), DateTime.Now.ToString("yyyyMMdd"));
                                            switch (FishingCount.AmountFishing)
                                            {
                                                case ResultShowAmountFishing.ok:
                                                    EventLogin.Mission = FishingCount.Count;
                                                    break;
                                                case ResultShowAmountFishing.IDInvalid:
                                                    break;
                                                case ResultShowAmountFishing.typeinvalid:
                                                    break;
                                                case ResultShowAmountFishing.dateformatInvalid:
                                                    break;
                                                case ResultShowAmountFishing.useridnotfound:
                                                    break;
                                                case ResultShowAmountFishing.datanotfound:
                                                    break;
                                                case ResultShowAmountFishing.elseerror:
                                                    break;
                                            }
                                            ReturnMessage = FishingCount.AmountFishing.ToString();
                                            break;
                                        default:
                                            break;
                                    }
                                }

                                string MissionID = MISCoreLibrary.ClsEncrypt.EncryptURL_STD(mission.MissionID.ToString(), KEY, SULT);
                                if (EventLogin.Mission >= mission.Condition)
                                {
                                    tblImportList += "<div class=\"col-12  mb-4\">";
                                    tblImportList += "<div class=\"row mission-wrapper h-100 mx-0 py-3\">";
                                    tblImportList += "<div class=\"col-12 align-self-start mission-mission-title\">";
                                    tblImportList += "<div class=\"row\">";
                                    tblImportList += "<div class=\"col-12\">";
                                    tblImportList += "<i class=\"fas fa-flag-checkered\"></i>ภารกิจที่ <span>" + mission.MissionID + "</span>";
                                    tblImportList += "<ul class=\"mission-desc m-0\"><li>" + mission.MissionName + " (สำเร็จเเล้ว  <span>" + EventLogin.Mission + "</span>/<span>" + mission.Condition + "</span> " + mission.ConditionDesc + ")";
                                    tblImportList += "</li></ul>";
                                    tblImportList += "</div></div></div>";
                                    tblImportList += "<div class=\"col-12 align-self-end mt-2\">";
                                    tblImportList += "<input type=\"button\" onclick=\"GetPoint('" + MissionID + "')\" id=\"btnGetPoint\" value=\"รับ 1 สิทธิ์\" class=\"w-100 theme-btn-clame-reward active\"/>";
                                    tblImportList += "</div></div></div>";
                                }
                                else
                                {
                                    tblImportList += "<div class=\"col-12  mb-4\">";
                                    tblImportList += "<div class=\"row mission-wrapper h-100 mx-0 py-3\">";
                                    tblImportList += "<div class=\"col-12 align-self-start mission-mission-title\">";
                                    tblImportList += "<div class=\"row\">";
                                    tblImportList += "<div class=\"col-12\">";
                                    tblImportList += "<i class=\"fas fa-flag-checkered\"></i>ภารกิจที่ <span>" + mission.MissionID + "</span>";
                                    tblImportList += "<ul class=\"mission-desc m-0\"><li>" + mission.MissionName + " (สำเร็จเเล้ว  <span>" + EventLogin.Mission + "</span>/<span>" + mission.Condition + "</span> " + mission.ConditionDesc + ")";
                                    tblImportList += "</li></ul>";
                                    tblImportList += "</div></div></div>";
                                    tblImportList += "<div class=\"col-12 align-self-end mt-2\">";
                                    tblImportList += "<a href=\"javascript: void(0)\" class=\"w-100 theme-btn-clame-reward disable\" onclick=\"tier_reward_incomplete()\">รับ 1 สิทธิ์</a>";
                                    tblImportList += "</div></div></div>";
                                }
                                Insert_TransctLog("Event.aspx ", "ChkMission | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | GameServiceID : " + EventLogin.GameServiceID + " | ภารกิจที่ : " + mission.MissionID + " | MissionName : " + mission.MissionName + " | MissionPoint : " + EventLogin.Mission + "/" + mission.Condition + " | EventIdx : " + EventLogin.EventIdx + " | Return : " + ReturnMessage);
                            }
                            else
                            {
                                tblImportList += "<div class=\"col-12  mb-4\">";
                                tblImportList += "<div class=\"row mission-wrapper h-100 mx-0 py-3\">";
                                tblImportList += "<div class=\"col-12 align-self-start mission-mission-title\">";
                                tblImportList += "<div class=\"row\">";
                                tblImportList += "<div class=\"col-12\">";
                                tblImportList += "<i class=\"fas fa-flag-checkered\"></i>ภารกิจที่ <span>" + mission.MissionID + "</span>";
                                tblImportList += "<ul class=\"mission-desc m-0\"><li>" + mission.MissionName + " (สำเร็จเเล้ว  <span>" + mission.Condition + "</span>/<span>" + mission.Condition + "</span> " + mission.ConditionDesc + ")";
                                tblImportList += "</li></ul>";
                                tblImportList += "</div></div></div>";
                                tblImportList += "<div class=\"col-12 align-self-end mt-2\">";
                                tblImportList += "<a href=\"javascript: void(0)\" class=\"w-100 theme-btn-clame-reward complete\">รับ 1 สิทธิ์</a>";
                                tblImportList += "</div></div></div>";

                                Insert_TransctLog("Event.aspx ", "ChkMission | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | GameServiceID : " + EventLogin.GameServiceID + " | ภารกิจที่ : " + mission.MissionID + " | MissionName : " + mission.MissionName + " | MissionPoint : " + mission.Condition + "/" + mission.Condition + " | EventIdx : " + EventLogin.EventIdx + " | Return : รับแต้มสำเร็จ");
                            }
                            #endregion
                            break;
                        case 244:
                            #region RAN
                            if (mission.StatusGet == 0)
                            {
                                if (EventLogin.StartDate <= DateTime.Now && EventLogin.EndDate >= DateTime.Now)
                                {
                                    switch (mission.MissionType)
                                    {
                                        case 1://เช็คล็อคอิน

                                            break;
                                        case 2://เช็คเวลาออนไลน์
                                            ReturnChkLoginOnlineTimeRAN OnlineTime = wsluckyspin.ChkLoginOnlineTimeRAN(EventLogin.UserID, DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"), DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"));
                                            switch (OnlineTime.LoginOnlineTimeRAN)
                                            {
                                                case ResultChkLoginOnlineTimeRAN.Success:
                                                    EventLogin.Mission = OnlineTime.OnlineTime;
                                                    break;
                                                case ResultChkLoginOnlineTimeRAN.UserIDInvalit:
                                                    break;
                                                case ResultChkLoginOnlineTimeRAN.StartDateInvalit:
                                                    break;
                                                case ResultChkLoginOnlineTimeRAN.EndDateInvalit:
                                                    break;
                                                case ResultChkLoginOnlineTimeRAN.DateInvalit:
                                                    break;
                                                case ResultChkLoginOnlineTimeRAN.ElseError:
                                                    break;
                                            }

                                            string MissionID = MISCoreLibrary.ClsEncrypt.EncryptURL_STD(mission.MissionID.ToString(), KEY, SULT);
                                            if (EventLogin.Mission >= mission.Condition)
                                            {
                                                tblImportList += "<div class=\"col-12  mb-4\">";
                                                tblImportList += "<div class=\"row mission-wrapper h-100 mx-0 py-3\">";
                                                tblImportList += "<div class=\"col-12 align-self-start mission-mission-title\">";
                                                tblImportList += "<div class=\"row\">";
                                                tblImportList += "<div class=\"col-12\">";
                                                tblImportList += "<i class=\"fas fa-flag-checkered\"></i>ภารกิจที่ <span>" + mission.MissionID + "</span>";
                                                tblImportList += "<ul class=\"mission-desc m-0\"><li>" + mission.MissionName + " (สำเร็จเเล้ว  <span>" + EventLogin.Mission + "</span>/<span>" + mission.Condition + "</span> " + mission.ConditionDesc + ")";
                                                tblImportList += "</li></ul>";
                                                tblImportList += "</div></div></div>";
                                                tblImportList += "<div class=\"col-12 align-self-end mt-2\">";
                                                tblImportList += "<input type=\"button\" onclick=\"GetPoint('" + MissionID + "')\" id=\"btnGetPoint\" value=\"รับ 1 สิทธิ์\" class=\"w-100 theme-btn-clame-reward active\"/>";
                                                tblImportList += "</div></div></div>";
                                            }
                                            else
                                            {
                                                tblImportList += "<div class=\"col-12  mb-4\">";
                                                tblImportList += "<div class=\"row mission-wrapper h-100 mx-0 py-3\">";
                                                tblImportList += "<div class=\"col-12 align-self-start mission-mission-title\">";
                                                tblImportList += "<div class=\"row\">";
                                                tblImportList += "<div class=\"col-12\">";
                                                tblImportList += "<i class=\"fas fa-flag-checkered\"></i>ภารกิจที่ <span>" + mission.MissionID + "</span>";
                                                tblImportList += "<ul class=\"mission-desc m-0\"><li>" + mission.MissionName + " (สำเร็จเเล้ว  <span>" + EventLogin.Mission + "</span>/<span>" + mission.Condition + "</span> " + mission.ConditionDesc + ")";
                                                tblImportList += "</li></ul>";
                                                tblImportList += "</div></div></div>";
                                                tblImportList += "<div class=\"col-12 align-self-end mt-2\">";
                                                tblImportList += "<a href=\"javascript: void(0)\" class=\"w-100 theme-btn-clame-reward disable\" onclick=\"tier_reward_incomplete()\">รับ 1 สิทธิ์</a>";
                                                tblImportList += "</div></div></div>";
                                            }
                                            Insert_TransctLog("Event.aspx ", "ChkMission | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | GameServiceID : " + EventLogin.GameServiceID + " | ภารกิจที่ : " + mission.MissionID + " | MissionName : " + mission.MissionName + " | MissionPoint : " + EventLogin.Mission + "/" + mission.Condition + " | EventIdx : " + EventLogin.EventIdx + " | Return : " + OnlineTime.LoginOnlineTimeRAN.ToString());
                                            break;
                                        case 3://เช็ครอบวิ่ง/รอบเต้น/ลงดัน
                                            ReturnChkDungeonRAN Dung = wsluckyspin.ChkDungeonRAN(EventLogin.UserID, Convert.ToInt32(mission.MissionMap));
                                            switch (Dung.DungeonRAN)
                                            {
                                                case ResultChkDungeonRAN.Success:
                                                    MissionID = MISCoreLibrary.ClsEncrypt.EncryptURL_STD(mission.MissionID.ToString(), KEY, SULT);
                                                    tblImportList += "<div class=\"col-12  mb-4\">";
                                                    tblImportList += "<div class=\"row mission-wrapper h-100 mx-0 py-3\">";
                                                    tblImportList += "<div class=\"col-12 align-self-start mission-mission-title\">";
                                                    tblImportList += "<div class=\"row\">";
                                                    tblImportList += "<div class=\"col-12\">";
                                                    tblImportList += "<i class=\"fas fa-flag-checkered\"></i>ภารกิจที่ <span>" + mission.MissionID + "</span>";
                                                    tblImportList += "<ul class=\"mission-desc m-0\"><li>" + mission.MissionName + " (สำเร็จเเล้ว  <span>1</span>/<span>" + mission.Condition + "</span> " + mission.ConditionDesc + ")";
                                                    tblImportList += "</li></ul>";
                                                    tblImportList += "</div></div></div>";
                                                    tblImportList += "<div class=\"col-12 align-self-end mt-2\">";
                                                    tblImportList += "<input type=\"button\" onclick=\"GetPoint('" + MissionID + "')\" id=\"btnGetPoint\" value=\"รับ 1 สิทธิ์\" class=\"w-100 theme-btn-clame-reward active\"/>";
                                                    tblImportList += "</div></div></div>";
                                                    break;
                                                case ResultChkDungeonRAN.NotFinish:
                                                    tblImportList += "<div class=\"col-12  mb-4\">";
                                                    tblImportList += "<div class=\"row mission-wrapper h-100 mx-0 py-3\">";
                                                    tblImportList += "<div class=\"col-12 align-self-start mission-mission-title\">";
                                                    tblImportList += "<div class=\"row\">";
                                                    tblImportList += "<div class=\"col-12\">";
                                                    tblImportList += "<i class=\"fas fa-flag-checkered\"></i>ภารกิจที่ <span>" + mission.MissionID + "</span>";
                                                    tblImportList += "<ul class=\"mission-desc m-0\"><li>" + mission.MissionName + " (สำเร็จเเล้ว  <span>0</span>/<span>" + mission.Condition + "</span> " + mission.ConditionDesc + ")";
                                                    tblImportList += "</li></ul>";
                                                    tblImportList += "</div></div></div>";
                                                    tblImportList += "<div class=\"col-12 align-self-end mt-2\">";
                                                    tblImportList += "<a href=\"javascript: void(0)\" class=\"w-100 theme-btn-clame-reward disable\" onclick=\"tier_reward_incomplete()\">รับ 1 สิทธิ์</a>";
                                                    tblImportList += "</div></div></div>";
                                                    break;
                                                case ResultChkDungeonRAN.userIDInvalid:
                                                    break;
                                                case ResultChkDungeonRAN.DateInvalid:
                                                    break;
                                                case ResultChkDungeonRAN.UserIDNotFound:
                                                    tblImportList += "<div class=\"col-12  mb-4\">";
                                                    tblImportList += "<div class=\"row mission-wrapper h-100 mx-0 py-3\">";
                                                    tblImportList += "<div class=\"col-12 align-self-start mission-mission-title\">";
                                                    tblImportList += "<div class=\"row\">";
                                                    tblImportList += "<div class=\"col-12\">";
                                                    tblImportList += "<i class=\"fas fa-flag-checkered\"></i>ภารกิจที่ <span>" + mission.MissionID + "</span>";
                                                    tblImportList += "<ul class=\"mission-desc m-0\"><li>" + mission.MissionName + " (สำเร็จเเล้ว  <span>0</span>/<span>" + mission.Condition + "</span> " + mission.ConditionDesc + ")";
                                                    tblImportList += "</li></ul>";
                                                    tblImportList += "</div></div></div>";
                                                    tblImportList += "<div class=\"col-12 align-self-end mt-2\">";
                                                    tblImportList += "<a href=\"javascript: void(0)\" class=\"w-100 theme-btn-clame-reward disable\" onclick=\"tier_reward_incomplete()\">รับ 1 สิทธิ์</a>";
                                                    tblImportList += "</div></div></div>";
                                                    break;
                                                case ResultChkDungeonRAN.DungInvalid:
                                                    break;
                                                case ResultChkDungeonRAN.ElseError:
                                                    break;
                                            }
                                            Insert_TransctLog("Event.aspx ", "ChkMission | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | GameServiceID : " + EventLogin.GameServiceID + " | ภารกิจที่ : " + mission.MissionID + " | MissionName : " + mission.MissionName + " | EventIdx : " + EventLogin.EventIdx + " | Return : " + Dung.DungeonRAN.ToString());
                                            break;
                                        case 4://
                                            break;
                                        default:
                                            break;
                                    }
                                }
                                else
                                {
                                    tblImportList += "<div class=\"col-12  mb-4\">";
                                    tblImportList += "<div class=\"row mission-wrapper h-100 mx-0 py-3\">";
                                    tblImportList += "<div class=\"col-12 align-self-start mission-mission-title\">";
                                    tblImportList += "<div class=\"row\">";
                                    tblImportList += "<div class=\"col-12\">";
                                    tblImportList += "<i class=\"fas fa-flag-checkered\"></i>ภารกิจที่ <span>" + mission.MissionID + "</span>";
                                    tblImportList += "<ul class=\"mission-desc m-0\"><li>" + mission.MissionName + " (สำเร็จเเล้ว  <span>" + EventLogin.Mission + "</span>/<span>" + mission.Condition + "</span> " + mission.ConditionDesc + ")";
                                    tblImportList += "</li></ul>";
                                    tblImportList += "</div></div></div>";
                                    tblImportList += "<div class=\"col-12 align-self-end mt-2\">";
                                    tblImportList += "<a href=\"javascript: void(0)\" class=\"w-100 theme-btn-clame-reward disable\" onclick=\"tier_reward_incomplete()\">รับ 1 สิทธิ์</a>";
                                    tblImportList += "</div></div></div>";
                                }
                            }
                            else
                            {
                                tblImportList += "<div class=\"col-12  mb-4\">";
                                tblImportList += "<div class=\"row mission-wrapper h-100 mx-0 py-3\">";
                                tblImportList += "<div class=\"col-12 align-self-start mission-mission-title\">";
                                tblImportList += "<div class=\"row\">";
                                tblImportList += "<div class=\"col-12\">";
                                tblImportList += "<i class=\"fas fa-flag-checkered\"></i>ภารกิจที่ <span>" + mission.MissionID + "</span>";
                                tblImportList += "<ul class=\"mission-desc m-0\"><li>" + mission.MissionName + " (สำเร็จเเล้ว  <span>" + mission.Condition + "</span>/<span>" + mission.Condition + "</span> " + mission.ConditionDesc + ")";
                                tblImportList += "</li></ul>";
                                tblImportList += "</div></div></div>";
                                tblImportList += "<div class=\"col-12 align-self-end mt-2\">";
                                tblImportList += "<a href=\"javascript: void(0)\" class=\"w-100 theme-btn-clame-reward complete\">รับ 1 สิทธิ์</a>";
                                tblImportList += "</div></div></div>";

                                Insert_TransctLog("Event.aspx ", "ChkMission | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | GameServiceID : " + EventLogin.GameServiceID + " | ภารกิจที่ : " + mission.MissionID + " | MissionName : " + mission.MissionName + " | MissionPoint : " + mission.Condition + "/" + mission.Condition + " | EventIdx : " + EventLogin.EventIdx + " | Return : รับแต้มสำเร็จ");
                            }
                            #endregion
                            break;
                        case 259:
                            #region TSM
                            if (mission.StatusGet == 0)
                            {
                                switch (mission.MissionType)
                                {
                                    case 1://เช็คล็อคอิน
                                        LoginAmount = wsloginAmount.GetLoginAmount(EventLogin.UserID, EventLogin.GameServiceID, DateTime.Now.ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd"));
                                        switch (LoginAmount.resultReturn)
                                        {
                                            case ResultShowLoginAmount.Success:
                                                EventLogin.Point = LoginAmount.TotalDateLogin;
                                                break;
                                            case ResultShowLoginAmount.datetimeInvalid:
                                                break;
                                            case ResultShowLoginAmount.gameIDInvalid:
                                                break;
                                            case ResultShowLoginAmount.userInvalid:
                                                break;
                                            case ResultShowLoginAmount.Other:
                                            default:
                                                break;
                                        }
                                        ReturnMessage = LoginAmount.resultReturn.ToString();
                                        break;
                                    case 2://เช็คเวลาออนไลน์
                                        resultCheckHourOnline = wsloginAmount.GetCheckHourOnline(EventLogin.UserID, DateTime.Now.ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd"), EventLogin.GameServiceID);

                                        switch (resultCheckHourOnline.ResultHourOnline)
                                        {
                                            case ResultCheckHourOnline.Success:
                                                EventLogin.Point = resultCheckHourOnline.SumTime;
                                                break;
                                            case ResultCheckHourOnline.ElesError:
                                                break;
                                            case ResultCheckHourOnline.IdInvalid:
                                                break;
                                            case ResultCheckHourOnline.DateInvalid:
                                                break;
                                            case ResultCheckHourOnline.GameIdInvalid:
                                                break;
                                            case ResultCheckHourOnline.DateNotFound:
                                                break;

                                            default:
                                                break;
                                        }

                                        break;
                                    case 3://เช็ครอบวิ่ง/รอบเต้น/ลงดัน
                                        break;
                                    case 4://เช็คเติมเงิน
                                        //Total Topup playmall
                                        Cashpoint_playmall_to_game = GetBilingPoint.CheckRefillByChannelTotalCash_Playmall_RealTime(EventLogin.UserID, 173, 999, 99, Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), 99, ref resultMsg);
                                        //Total Exchange playmall
                                        Cashpoint_playmallTotal_to_game = GetBilingPoint.CheckRefillByCash_PlayMall_RealTime(EventLogin.UserID, EventLogin.GameServiceID, "THB", 99, Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), ref resultMsg);
                                        if (Cashpoint_playmall_to_game <= Cashpoint_playmallTotal_to_game)
                                        {
                                            EventLogin.Mission = Cashpoint_playmall_to_game;
                                        }
                                        else
                                        {
                                            EventLogin.Mission = Cashpoint_playmallTotal_to_game;
                                        }
                                        //******************end*********************//
                                        break;
                                    default:
                                        break;
                                }
                                if (EventLogin.Mission >= mission.Condition)
                                {

                                }
                                else
                                {

                                }
                            }
                            else
                            {

                            }
                            #endregion
                            break;
                        case 269:
                            #region FLYFF
                            if (mission.StatusGet == 0)
                            {
                                switch (mission.MissionType)
                                {
                                    case 1://เช็คล็อคอิน
                                        LoginAmount = wsloginAmount.GetLoginAmount(EventLogin.UserID, EventLogin.GameServiceID, DateTime.Now.ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd"));
                                        switch (LoginAmount.resultReturn)
                                        {
                                            case ResultShowLoginAmount.Success:
                                                EventLogin.Point = LoginAmount.TotalDateLogin;
                                                break;
                                            case ResultShowLoginAmount.datetimeInvalid:
                                                break;
                                            case ResultShowLoginAmount.gameIDInvalid:
                                                break;
                                            case ResultShowLoginAmount.userInvalid:
                                                break;
                                            case ResultShowLoginAmount.Other:
                                            default:
                                                break;
                                        }
                                        ReturnMessage = LoginAmount.resultReturn.ToString();
                                        break;
                                    case 2://เช็คเวลาออนไลน์
                                        resultCheckHourOnline = wsloginAmount.GetCheckHourOnline(EventLogin.UserID, DateTime.Now.ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd"), EventLogin.GameServiceID);

                                        switch (resultCheckHourOnline.ResultHourOnline)
                                        {
                                            case ResultCheckHourOnline.Success:
                                                EventLogin.Point = resultCheckHourOnline.SumTime;
                                                break;
                                            case ResultCheckHourOnline.ElesError:
                                                break;
                                            case ResultCheckHourOnline.IdInvalid:
                                                break;
                                            case ResultCheckHourOnline.DateInvalid:
                                                break;
                                            case ResultCheckHourOnline.GameIdInvalid:
                                                break;
                                            case ResultCheckHourOnline.DateNotFound:
                                                break;

                                            default:
                                                break;
                                        }

                                        break;
                                    case 3://เช็ครอบวิ่ง/รอบเต้น/ลงดัน
                                        break;
                                    case 4://เช็คเติมเงิน
                                        //Total Topup playmall
                                        Cashpoint_playmall_to_game = GetBilingPoint.CheckRefillByChannelTotalCash_Playmall_RealTime(EventLogin.UserID, 173, 999, 99, Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), 99, ref resultMsg);
                                        //Total Exchange playmall
                                        Cashpoint_playmallTotal_to_game = GetBilingPoint.CheckRefillByCash_PlayMall_RealTime(EventLogin.UserID, EventLogin.GameServiceID, "THB", 99, Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")), ref resultMsg);
                                        if (Cashpoint_playmall_to_game <= Cashpoint_playmallTotal_to_game)
                                        {
                                            EventLogin.Mission = Cashpoint_playmall_to_game;
                                        }
                                        else
                                        {
                                            EventLogin.Mission = Cashpoint_playmallTotal_to_game;
                                        }
                                        //******************end*********************//
                                        break;
                                    default:
                                        break;
                                }
                                if (EventLogin.Mission >= mission.Condition)
                                {

                                }
                                else
                                {

                                }
                            }
                            else
                            {

                            }
                            #endregion
                            break;
                        case 277:
                            #region SWM
                            if (mission.StatusGet == 0)
                            {
                                if (EventLogin.StartDate <= DateTime.Now && EventLogin.EndDate >= DateTime.Now)
                                {
                                    switch (mission.MissionType)
                                    {
                                        case 1://เช็คล็อคอิน
                                            ReturnShowLoginAmount GetLogin = wsloginAmount.GetLoginAmountBI(EventLogin.UserID, EventLogin.GameServiceID, Convert.ToString(DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd")), Convert.ToString(DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd")));
                                            switch (GetLogin.resultReturn)
                                            {
                                                case ResultShowLoginAmount.Success:
                                                    EventLogin.Mission = GetLogin.TotalDateLogin;
                                                    break;
                                                case ResultShowLoginAmount.userInvalid:
                                                    break;
                                                case ResultShowLoginAmount.gameIDInvalid:
                                                    break;
                                                case ResultShowLoginAmount.datetimeInvalid:
                                                    break;
                                                case ResultShowLoginAmount.Other:
                                                    break;
                                            }

                                            string MissionID = MISCoreLibrary.ClsEncrypt.EncryptURL_STD(mission.MissionID.ToString(), KEY, SULT);
                                            if (EventLogin.Mission >= mission.Condition)
                                            {
                                                tblImportList += "<div class=\"col-12  mb-4\">";
                                                tblImportList += "<div class=\"row mission-wrapper h-100 mx-0 py-3\">";
                                                tblImportList += "<div class=\"col-12 align-self-start mission-mission-title\">";
                                                tblImportList += "<div class=\"row\">";
                                                tblImportList += "<div class=\"col-12\">";
                                                tblImportList += "<i class=\"fas fa-flag-checkered\"></i>ภารกิจที่ <span>" + mission.MissionID + "</span>";
                                                tblImportList += "<ul class=\"mission-desc m-0\"><li>" + mission.MissionName + " (สำเร็จเเล้ว  <span>" + EventLogin.Mission + "</span>/<span>" + mission.Condition + "</span> " + mission.ConditionDesc + ")";
                                                tblImportList += "</li></ul>";
                                                tblImportList += "</div></div></div>";
                                                tblImportList += "<div class=\"col-12 align-self-end mt-2\">";
                                                tblImportList += "<input type=\"button\" onclick=\"GetPoint('" + MissionID + "')\" id=\"btnGetPoint\" value=\"รับ 1 สิทธิ์\" class=\"w-100 theme-btn-clame-reward active\"/>";
                                                tblImportList += "</div></div></div>";
                                            }
                                            else
                                            {
                                                tblImportList += "<div class=\"col-12  mb-4\">";
                                                tblImportList += "<div class=\"row mission-wrapper h-100 mx-0 py-3\">";
                                                tblImportList += "<div class=\"col-12 align-self-start mission-mission-title\">";
                                                tblImportList += "<div class=\"row\">";
                                                tblImportList += "<div class=\"col-12\">";
                                                tblImportList += "<i class=\"fas fa-flag-checkered\"></i>ภารกิจที่ <span>" + mission.MissionID + "</span>";
                                                tblImportList += "<ul class=\"mission-desc m-0\"><li>" + mission.MissionName + " (สำเร็จเเล้ว  <span>" + EventLogin.Mission + "</span>/<span>" + mission.Condition + "</span> " + mission.ConditionDesc + ")";
                                                tblImportList += "</li></ul>";
                                                tblImportList += "</div></div></div>";
                                                tblImportList += "<div class=\"col-12 align-self-end mt-2\">";
                                                tblImportList += "<a href=\"javascript: void(0)\" class=\"w-100 theme-btn-clame-reward disable\" onclick=\"tier_reward_incomplete()\">รับ 1 สิทธิ์</a>";
                                                tblImportList += "</div></div></div>";
                                            }
                                            Insert_TransctLog("Event.aspx ", "ChkMission | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | GameServiceID : " + EventLogin.GameServiceID + " | ภารกิจที่ : " + mission.MissionID + " | MissionName : " + mission.MissionName + " | MissionPoint : " + EventLogin.Mission + "/" + mission.Condition + " | EventIdx : " + EventLogin.EventIdx + " | Return : " + GetLogin.resultReturn.ToString());
                                            break;
                                        case 2://เช็คเวลาออนไลน์
                                            resultCheckHourOnline = wsloginAmount.GetCheckHourOnline(EventLogin.UserID, DateTime.Now.ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd"), EventLogin.GameServiceID);

                                            switch (resultCheckHourOnline.ResultHourOnline)
                                            {
                                                case ResultCheckHourOnline.Success:
                                                    EventLogin.Point = resultCheckHourOnline.SumTime;
                                                    break;
                                                case ResultCheckHourOnline.ElesError:
                                                    break;
                                                case ResultCheckHourOnline.IdInvalid:
                                                    break;
                                                case ResultCheckHourOnline.DateInvalid:
                                                    break;
                                                case ResultCheckHourOnline.GameIdInvalid:
                                                    break;
                                                case ResultCheckHourOnline.DateNotFound:
                                                    break;

                                                default:
                                                    break;
                                            }
                                            break;
                                        case 3://เช็ครอบวิ่ง/รอบเต้น/ลงดัน
                                            break;
                                        case 4://เช็คเติมเงิน
                                            break;
                                        default:
                                            break;
                                    }
                                }
                                else
                                {
                                    tblImportList += "<div class=\"col-12  mb-4\">";
                                    tblImportList += "<div class=\"row mission-wrapper h-100 mx-0 py-3\">";
                                    tblImportList += "<div class=\"col-12 align-self-start mission-mission-title\">";
                                    tblImportList += "<div class=\"row\">";
                                    tblImportList += "<div class=\"col-12\">";
                                    tblImportList += "<i class=\"fas fa-flag-checkered\"></i>ภารกิจที่ <span>" + mission.MissionID + "</span>";
                                    tblImportList += "<ul class=\"mission-desc m-0\"><li>" + mission.MissionName + " (สำเร็จเเล้ว  <span>" + EventLogin.Mission + "</span>/<span>" + mission.Condition + "</span> " + mission.ConditionDesc + ")";
                                    tblImportList += "</li></ul>";
                                    tblImportList += "</div></div></div>";
                                    tblImportList += "<div class=\"col-12 align-self-end mt-2\">";
                                    tblImportList += "<a href=\"javascript: void(0)\" class=\"w-100 theme-btn-clame-reward disable\" onclick=\"tier_reward_incomplete()\">รับ 1 สิทธิ์</a>";
                                    tblImportList += "</div></div></div>";
                                }
                            }
                            else
                            {
                                tblImportList += "<div class=\"col-12  mb-4\">";
                                tblImportList += "<div class=\"row mission-wrapper h-100 mx-0 py-3\">";
                                tblImportList += "<div class=\"col-12 align-self-start mission-mission-title\">";
                                tblImportList += "<div class=\"row\">";
                                tblImportList += "<div class=\"col-12\">";
                                tblImportList += "<i class=\"fas fa-flag-checkered\"></i>ภารกิจที่ <span>" + mission.MissionID + "</span>";
                                tblImportList += "<ul class=\"mission-desc m-0\"><li>" + mission.MissionName + " (สำเร็จเเล้ว  <span>" + mission.Condition + "</span>/<span>" + mission.Condition + "</span> " + mission.ConditionDesc + ")";
                                tblImportList += "</li></ul>";
                                tblImportList += "</div></div></div>";
                                tblImportList += "<div class=\"col-12 align-self-end mt-2\">";
                                tblImportList += "<a href=\"javascript: void(0)\" class=\"w-100 theme-btn-clame-reward complete\">รับ 1 สิทธิ์</a>";
                                tblImportList += "</div></div></div>";

                                Insert_TransctLog("Event.aspx ", "ChkMission | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | GameServiceID : " + EventLogin.GameServiceID + " | ภารกิจที่ : " + mission.MissionID + " | MissionName : " + mission.MissionName + " | MissionPoint : " + mission.Condition + "/" + mission.Condition + " | EventIdx : " + EventLogin.EventIdx + " | Return : รับแต้มสำเร็จ");
                            }
                            #endregion
                            break;
                        default:
                            break;
                    }
                }
                ImportList += tblImportList;
                ltrmissionlist.Text = ImportList;
            }
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error GetMissionList : " + ex.Message.ToString() + " **'); window.location.href='" + PageEvent + "';", true);
            Insert_TransctLog("Event.aspx ", "Error GetMissionList | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
        finally
        {
            wsluckyspin.Close();
            wsloginAmount.Close();
            wstreventcenter.Close();
        }
    }

    protected void GetAwardExtra()
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        try
        {
            ReturnMission data = wsluckyspin.CountAwardExtra(EventLogin.UserIdx, EventLogin.EventIdx);
            EventLogin.PontExtra = data.PointExtra;
            string ImportList = String.Empty;
            string tblImportList = String.Empty;

            if (EventLogin.PontExtra >= EventLogin.CountExtra)
            {
                tblImportList += "<div class=\"col-12 align-self-start mission-mission-title\">";
                tblImportList += "<div class=\"row text-center\">";
                tblImportList += "<div class=\"col-12\">แต้มสะสมพิเศษ";
                tblImportList += "<span data-toggle=\"tooltip\" data-placement=\"bottom\" title=\"แต้มสะสมพิเศษ คือ แต้มที่ผู้เล่นสุ่มครบตามจำนวนครั้งที่กำหนด จะเลือกรับไอเทมที่กำหนดไว้ได้ทันที\">";
                tblImportList += "<i class=\"fas fa-question-circle\"></i></span> : <span> " + EventLogin.PontExtra + " </span>/<span> " + EventLogin.CountExtra + " </span> ";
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
                tblImportList += "<i class=\"fas fa-question-circle\"></i></span> : <span> " + EventLogin.PontExtra + " </span>/<span> " + EventLogin.CountExtra + " </span> ";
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

    protected void lbtnGetPoint_Click(object sender, EventArgs e)
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        try
        {
            string MissionID = MISCoreLibrary.ClsDecrypt.DecryptURL_STD(hidMissionID.Value.ToString(), KEY, SULT);
            if (MissionID == "" || MissionID == null)
            {
                ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** เกิดข้อผิดพลาด กรุณาลองใหม่อีกครั้ง **'); window.location.href='" + PageEvent + "';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "tier_reward_complete()", true);
                UpdBalancePoint(EventLogin.GetPoint, 1, Convert.ToInt32(MissionID));
                GetMissionList();
            }
            CountMission();
            Insert_TransctLog("Event.aspx ", "lbtnGetPoint | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | GameServiceID : " + EventLogin.GameServiceID + " | ภารกิจที่ : " + Convert.ToInt32(MissionID) + " | Point : " + EventLogin.Point + " | EventIdx : " + EventLogin.EventIdx);
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error lbtnGetPoint : " + ex.Message.ToString() + " **'); window.location.href='" + PageEvent + "';", true);
            Insert_TransctLog("Event.aspx ", "Error lbtnGetPoint | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
        finally
        {
            wsluckyspin.Close();
        }
    }

    protected void lbtnGetItemCode_Click(object sender, EventArgs e)
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        wsTRItemCode.wsTaleRunnerItemcodeSoapClient wstritemcode = new wsTRItemCode.wsTaleRunnerItemcodeSoapClient();
        wsTRItemCode.ItemcodeFixOwner_Result FixTR = new wsTRItemCode.ItemcodeFixOwner_Result();
        wsDNItemCode.IwsDNItemCodeClient dragonNestItemCode = new wsDNItemCode.IwsDNItemCodeClient();
        wsAUItemCode.AUItemCodeServiceClient wsauitemcode = new wsAUItemCode.AUItemCodeServiceClient();
        wsFFItemCode.wsFlyffCenterSoapClient wsffitemcode = new wsFFItemCode.wsFlyffCenterSoapClient();
        wsFFItemCode.ItemCodeFixOwnerResult FixFF = new wsFFItemCode.ItemCodeFixOwnerResult();
        wsRANItemCode.RANItemCodeServiceSoapClient wsranitemcode = new wsRANItemCode.RANItemCodeServiceSoapClient();
        wsRANItemCode.ItemcodeFixOwner_Result FixRAN = new wsRANItemCode.ItemcodeFixOwner_Result();
        wsSWMItemCode.SWMItemCodeSoapClient wsswmitemcode = new wsSWMItemCode.SWMItemCodeSoapClient();
        wsSWMItemCode.ItemcodeFixOwner_Result FixSWM = new wsSWMItemCode.ItemcodeFixOwner_Result();
        try
        {
            int Result = int.MinValue;
            UpdBalancePoint(0, 0, 0);
            CountMission();
            if (EventLogin.Point >= EventLogin.UsePoint)
            {
                if (EventLogin.GameServiceID == 277 || EventLogin.GameServiceID == 8)
                {
                    ReturnDataItem GetItem = wsluckyspin.UserGetItemTSM(EventLogin.UserIdx, EventLogin.EventIdx);
                    switch (GetItem.UserGetItem)
                    {
                        case ResultUserGetItem.Success:
                            FixSWM = wsswmitemcode.Itemcode_FixOwner(EventLogin.UserID, GetItem.ItemCode);
                            Result = (int)FixSWM.errorcode;
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number(" + GetItem.ItemID + ",'" + GetItem.ItemName + "','" + GetItem.ItemCode + "'," + EventLogin.Chanel + ")", true);
                            UpdBalancePoint(EventLogin.UsePoint, 2, 0);
                            GetAwardExtra();
                            break;
                        case ResultUserGetItem.ItemOutofStock:
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number('0','** ไอเทมหมด กรุณาแจ้งผู้ดูแลระบบ **','')", true);
                            break;
                        case ResultUserGetItem.UpdateError:
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number('0','** UpdateError **','')", true);
                            break;
                        case ResultUserGetItem.InsertError:
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number('0','** InsertError **','')", true);
                            break;
                        case ResultUserGetItem.ErrorOther:
                        default:
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number('0','** เกิดข้อผิดพลาด กรุณาลองใหม่อีกครั้ง **','')", true);
                            break;
                    }
                    Insert_TransctLog("Event.aspx ", "lbtnGetItemCode | FixitemCode : " + Result + " | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | GameServiceID : " + EventLogin.GameServiceID + " | ItemID : " + GetItem.ItemID + " | ItemName : " + GetItem.ItemName + " | ItemCode : " + GetItem.ItemCode + " | Point : " + EventLogin.Point + " | EventIdx : " + EventLogin.EventIdx + " | Return : " + GetItem.UserGetItem.ToString());
                }
                else
                {
                    ReturnDataItem GetItem = wsluckyspin.UserGetItem(EventLogin.UserIdx, EventLogin.EventIdx);
                    switch (GetItem.UserGetItem)
                    {
                        case ResultUserGetItem.Success:
                            switch (EventLogin.GameServiceID)
                            {
                                case 8://YG
                                    break;
                                case 10://AU
                                    if (EventLogin.Prefix == "THPP")
                                    {
                                        string UserID = EventLogin.UserID.Substring(5);
                                        Result = wsauitemcode.FixItemCodeOwner(UserID, GetItem.ItemCode);
                                    }
                                    else
                                    {
                                        Result = wsauitemcode.FixItemCodeOwner(EventLogin.UserID, GetItem.ItemCode);
                                    }
                                    break;
                                case 102://DN
                                    Result = dragonNestItemCode.DNFixItemCodeOwner(EventLogin.UserID, GetItem.ItemCode);
                                    break;
                                case 213://TR
                                    FixTR = wstritemcode.ItemcodeFixOwner(EventLogin.UserID, GetItem.ItemCode);
                                    Result = (int)FixTR.errorcode;
                                    break;
                                case 244://RAN
                                    FixRAN = wsranitemcode.ItemcodeFixOwner(EventLogin.UserID, GetItem.ItemCode);
                                    Result = (int)FixRAN.errorcode;
                                    break;
                                case 269://FF
                                    FixFF = wsffitemcode.ItemCodeFixOwner(EventLogin.UserID, GetItem.ItemCode);
                                    Result = (int)FixFF.errcode;
                                    break;
                                default:
                                    break;
                            }
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number(" + GetItem.ItemID + ",'" + GetItem.ItemName + "','" + GetItem.ItemCode + "'," + EventLogin.Chanel + ")", true);
                            UpdBalancePoint(EventLogin.UsePoint, 2, 0);
                            GetAwardExtra();
                            break;
                        case ResultUserGetItem.ItemOutofStock:
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number('0','** ไอเทมหมด กรุณาแจ้งผู้ดูแลระบบ **','')", true);
                            break;
                        case ResultUserGetItem.UpdateError:
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number('0','** UpdateError **','')", true);
                            break;
                        case ResultUserGetItem.InsertError:
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number('0','** InsertError **','')", true);
                            break;
                        case ResultUserGetItem.ErrorOther:
                        default:
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number('0','** เกิดข้อผิดพลาด กรุณาลองใหม่อีกครั้ง **','')", true);
                            break;
                    }
                    Insert_TransctLog("Event.aspx ", "lbtnGetItemCode | FixitemCode : " + Result + " | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | GameServiceID : " + EventLogin.GameServiceID + " | ItemID : " + GetItem.ItemID + " | ItemName : " + GetItem.ItemName + " | ItemCode : " + GetItem.ItemCode + " | Point : " + EventLogin.Point + " | EventIdx : " + EventLogin.EventIdx + " | Return : " + GetItem.UserGetItem.ToString());
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number('0','** สิทธิการกดสุ่มไม่เพียงพอ **','')", true);
            }
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error lbtnGetItemCode : " + ex.Message.ToString() + " **'); window.location.href='" + PageEvent + "';", true);
            Insert_TransctLog("Event.aspx ", "Error lbtnGetItemCode | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
        finally
        {
            wsluckyspin.Close();
            wsffitemcode.Close();
            wsauitemcode.Close();
            wsranitemcode.Close();
            wstritemcode.Close();
            dragonNestItemCode.Close();
            wsswmitemcode.Close();
        }
    }
}
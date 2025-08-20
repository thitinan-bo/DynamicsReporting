using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using wsLoginAmount;
using wsLuckySpinCenter;

public partial class LuckySpinTopUpCenter : WebBase
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            //EventLogin = new EventSession();
            //EventLogin.UserIdx = 0;
            //EventLogin.EventIdx = 4;
            //EventLogin.GameServiceID = 259;
            //EventLogin.UserID = "INPP.2016062528E7FE3";
            ////EventLogin.StartDate = Convert.ToDateTime("2019-06-11");
            ////EventLogin.EndDate = Convert.ToDateTime("2019-07-12");
            //EventLogin.CanLogin = true;
            if (!Page.IsPostBack)
            {
                if (EventLogin.CanLogin != true)
                {
                    Response.Redirect(PageLogin);
                }
                else
                {
                    GetBalancePointTSM(0, 0);
                    CountMission();
                    GetClassImages();
                    GetMission();
                }
            }
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error Page_Load : " + ex.Message.ToString() + " **'); window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID + "';", true);
            Insert_TransctLog("LuckySpinTopUpCenter.aspx ", "Error Page_Load | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
    }

    protected void GetBalancePointTSM(int Point, int ChkGetPoint)
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        try
        {
            ReturnCheckUserInfo data = wsluckyspin.GetBalancePointTSM(EventLogin.UserIdx, Point, ChkGetPoint, EventLogin.EventIdx);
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
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error GetBalancePointTSM : " + ex.Message.ToString() + " **'); window.location.href='LuckySpinTopUpCenter.aspx';", true);
            Insert_TransctLog("LuckySpinTopUpCenter.aspx ", "Error GetBalancePointTSM | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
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
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error UpdBalancePoint : " + ex.Message.ToString() + " **'); window.location.href='LuckySpinTopUpCenter.aspx';", true);
            Insert_TransctLog("LuckySpinTopUpCenter.aspx ", "Error UpdBalancePoint | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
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
            ltrfavicon.Text = "<link rel=\"shortcut icon\" href=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/ico/favicon.png\">";
            ltrbootstrap.Text = "<link rel=\"stylesheet\" href=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/bootstrap.min.css\">";
            ltrpopper.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/js/popper.min.js\"></script>";
            ltrplaypark.Text = "<link href=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/playpark.custom.css\" rel=\"stylesheet\">";
            ltrtemplate.Text = "<link href=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/template-img-luckyspin.css\" rel=\"stylesheet\">";
            ltrhover.Text = "<link href=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/hover.css\" rel=\"stylesheet\">";
            ltrjquery.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/js/jquery.min.js\"></script>";
            ltrbootsrapJS.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/js/bootstrap.min.js\"></script>";
            ltrplayparkJS.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/js/playpark.custom.js\"></script>";
            ltrsweetalert2.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/js/sweetalert2.all.js\"></script>";
            ltrjqueryrotate.Text = "<script type=\"text/javascript\" src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/js/jQueryRotate.js\"></script>";
            ltrheader.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/images/header-title.png\" class=\"img-fluid\">";
            ltrsectionlistitem.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/images/title-listitem.png\" class=\"img-fluid\">";
            ltritemlist.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/images/reward-all.png\" class=\"my-5 img-fluid\">";
            ltrtitleluckyspin.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/images/title-luckyspin.png\" class=\"img-fluid \">";
            ltrroulette.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/images/roulette-main.png\" id=\"roulette\" class=\"img-fluid\">";
            ltrroulettestate.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/images/roulette-btn-state-1.png\" class=\"img-fluid invisible\">";
            ltrroulettepin.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/images/roulette-pin.png\" class=\"img-fluid\">";
            ltrhowtoplay.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/images/title-howtoplay.png\" class=\"img-fluid\">";
            ltrEventDetailList.Text = EventLogin.EventDatail;
            ltrnote1.Text = "หมายเหตุ : ทีมงานขอสงวนสิทธิ์ในการเปลี่ยนแปลงเงื่อนไข และ ของรางวัลโดยไม่ต้องแจ้งให้ทราบล่วงหน้า";
            ltrnote2.Text = "หมายเหตุ : ทีมงานขอสงวนสิทธิ์ในการเปลี่ยนแปลงเงื่อนไข และ ของรางวัลโดยไม่ต้องแจ้งให้ทราบล่วงหน้า";
            ltrfooter.Text = "©2018 Asiasoft Corporation Public Company Limited. All rights reserved.";
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error GetClassImages : " + ex.Message.ToString() + " **'); window.location.href='LuckySpinTopUpCenter.aspx';", true);
            Insert_TransctLog("LuckySpinTopUpCenter.aspx ", "Error GetClassImages | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
    }

    protected void GetMission()
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        wsTREventCenter.wsTaleRunnerEventCenterSoapClient wstreventcenter = new wsTREventCenter.wsTaleRunnerEventCenterSoapClient();
        wsLoginAmount.LoginAmountCenterServiceSoapClient wsloginAmount = new wsLoginAmount.LoginAmountCenterServiceSoapClient();
        ReturnShowLoginAmount LoginAmount = new ReturnShowLoginAmount();
        CheckRefill GetBilingPoint = new CheckRefill();
        try
        {
            bool resultMsg = false;
            int Cashpoint_playmallTotal_to_game = 0;
            int Cashpoint_playmall_to_game = 0;
            //Total Topup playmall
            Cashpoint_playmall_to_game = GetBilingPoint.CheckRefillByChannelTotalCash_Playmall_RealTime(EventLogin.UserID, 173, 999, 99, Convert.ToInt32(EventLogin.StartDate.ToString("yyyyMMdd")), Convert.ToInt32(EventLogin.EndDate.ToString("yyyyMMdd")), 99, ref resultMsg);
            //Total Exchange playmall
            Cashpoint_playmallTotal_to_game = GetBilingPoint.CheckRefillByCash_PlayMall_RealTime(EventLogin.UserID, EventLogin.GameServiceID, EventLogin.Currency, 99, Convert.ToInt32(EventLogin.StartDate.ToString("yyyyMMdd")), Convert.ToInt32(EventLogin.EndDate.ToString("yyyyMMdd")), ref resultMsg);
            if (Cashpoint_playmall_to_game <= Cashpoint_playmallTotal_to_game)
            {
                EventLogin.Mission = Cashpoint_playmall_to_game;
            }
            else
            {
                EventLogin.Mission = Cashpoint_playmallTotal_to_game;
            }
            GetBalancePointTSM(EventLogin.Mission, 1);
            Insert_TransctLog("LuckySpinTopUpCenter.aspx ", "ChkMission | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | GameServiceID : " + EventLogin.GameServiceID + " | MissionPoint : " + EventLogin.Mission + " | EventIdx : " + EventLogin.EventIdx + " | Return : " + resultMsg);
            //******************end*********************//
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error GetMissionList : " + ex.Message.ToString() + " **'); window.location.href='LuckySpinTopUpCenter.aspx';", true);
            Insert_TransctLog("LuckySpinTopUpCenter.aspx ", "Error GetMissionList | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
        finally
        {
            wsluckyspin.Close();
            wsloginAmount.Close();
            wstreventcenter.Close();
        }
    }

    protected void lbtnGetItemCode_Click(object sender, EventArgs e)
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        try
        {
            GetBalancePointTSM(0, 0);
            switch (EventLogin.GameServiceID)
            {
                case 259:
                    #region TSM
                    if (EventLogin.Point >= EventLogin.UsePoint)
                    {
                        ReturnDataItem GetItem = wsluckyspin.UserGetItemTSM(EventLogin.UserIdx, EventLogin.EventIdx);
                        switch (GetItem.UserGetItem)
                        {
                            case ResultUserGetItem.Success:
                                GetBalancePointTSM(EventLogin.UsePoint, 2);
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number(" + GetItem.ItemID + ",'" + GetItem.ItemName + "','" + GetItem.ItemCode + "'," + EventLogin.Chanel + ")", true);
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
                        Insert_TransctLog("LuckySpinTopUpCenter.aspx ", "lbtnGetItemCode | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | GameServiceID : " + EventLogin.GameServiceID + " | ItemID : " + GetItem.ItemID + " | ItemName : " + GetItem.ItemName + " | ItemCode : " + GetItem.ItemCode + " | Point : " + EventLogin.Point + " | EventIdx : " + EventLogin.EventIdx + " | Return : " + GetItem.UserGetItem.ToString());
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number('0','** สิทธิการกดสุ่มไม่เพียงพอ **','')", true);
                    }
                    #endregion
                    break;
                case 277:
                    #region SWM
                    if (EventLogin.Point >= EventLogin.UsePoint)
                    {
                        ReturnDataItem GetItem = wsluckyspin.UserGetItemTSM(EventLogin.UserIdx, EventLogin.EventIdx);
                        switch (GetItem.UserGetItem)
                        {
                            case ResultUserGetItem.Success:
                                GetBalancePointTSM(EventLogin.UsePoint, 2);
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number(" + GetItem.ItemID + ",'" + GetItem.ItemName + "','" + GetItem.ItemCode + "'," + EventLogin.Chanel + ")", true);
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
                        Insert_TransctLog("LuckySpinTopUpCenter.aspx ", "lbtnGetItemCode | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | GameServiceID : " + EventLogin.GameServiceID + " | ItemID : " + GetItem.ItemID + " | ItemName : " + GetItem.ItemName + " | ItemCode : " + GetItem.ItemCode + " | Point : " + EventLogin.Point + " | EventIdx : " + EventLogin.EventIdx + " | Return : " + GetItem.UserGetItem.ToString());
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number('0','** สิทธิการกดสุ่มไม่เพียงพอ **','')", true);
                    }
                    #endregion
                    break;
                default:
                    break;
            }
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error lbtnGetItemCode : " + ex.Message.ToString() + " **'); window.location.href='LuckySpinTopUpCenter.aspx';", true);
            Insert_TransctLog("LuckySpinTopUpCenter.aspx ", "Error lbtnGetItemCode | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
        finally
        {
            wsluckyspin.Close();
        }
    }
}
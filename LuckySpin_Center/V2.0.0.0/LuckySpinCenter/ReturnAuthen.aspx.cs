using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using wsLoginAmount;
using wsLuckySpinCenter;

public partial class ReturnAuthen : WebBase
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                ClearCache();
                CheckAuthenLogin();
            }
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error Page_Load : " + ex.Message.ToString() + " **'); window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID + "';", true);
        }
    }

    private void CheckAuthenLogin()
    {
        GateWayLogin GateWay = new GateWayLogin();
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        wsTREventCenter.wsTaleRunnerEventCenterSoapClient wstreventcenter = new wsTREventCenter.wsTaleRunnerEventCenterSoapClient();
        try
        {
            string userid = string.Empty;
            string email = string.Empty;
            int LoginTypeID = 0;
            ReturnCheckUserInfo data = new ReturnCheckUserInfo();

            string result = GateWay.ReceiveToken(ref userid, ref email, ref LoginTypeID);
            if (result == "Pass")
            {
                EventLogin.UserID = EventLogin.Prefix + "." + userid;
                EventLogin.IpAddress = Request.UserHostAddress;
                EventLogin.Email = email;
                EventLogin.LoginTypeID = LoginTypeID;
                EventLogin.CanLogin = true;

                if (!string.IsNullOrEmpty(result))
                {
                    switch (EventLogin.GameServiceID)
                    {
                        case 8:
                            #region YG
                            data = wsluckyspin.ChkUserInfo(EventLogin.UserID, EventLogin.GameServiceID, EventLogin.LoginTypeID, EventLogin.EventIdx);
                            EventLogin.UserIdx = data.UserIdx;
                            switch (data.UserInfo)
                            {
                                case ResultCheckUserInfo.NewUser:
                                    if (EventLogin.TypeTopUp == 0)
                                    {
                                        Response.Redirect(PageEvent, false);
                                    }
                                    else
                                    {
                                        Response.Redirect(PageLuckySpinTopUpCenter, false);
                                    }
                                    break;
                                case ResultCheckUserInfo.Already:
                                    if (EventLogin.TypeTopUp == 0)
                                    {
                                        Response.Redirect(PageEvent, false);
                                    }
                                    else
                                    {
                                        Response.Redirect(PageLuckySpinTopUpCenter, false);
                                    }
                                    break;
                                case ResultCheckUserInfo.ErrorOther:
                                    Response.Redirect(PageLogin + "?EventIdx=" + EventLogin.EncryptEventID, false);
                                    break;
                            }
                            #endregion
                            break;
                        case 10:
                            #region AU 
                            data = wsluckyspin.ChkUserInfo(EventLogin.UserID, EventLogin.GameServiceID, EventLogin.LoginTypeID, EventLogin.EventIdx);
                            EventLogin.UserIdx = data.UserIdx;
                            switch (data.UserInfo)
                            {
                                case ResultCheckUserInfo.NewUser:
                                    if (EventLogin.TypeTopUp == 0)
                                    {
                                        Response.Redirect(PageEvent, false);
                                    }
                                    else
                                    {
                                        Response.Redirect(PageLuckySpinTopUpCenter, false);
                                    }
                                    break;
                                case ResultCheckUserInfo.Already:
                                    if (EventLogin.TypeTopUp == 0)
                                    {
                                        Response.Redirect(PageEvent, false);
                                    }
                                    else
                                    {
                                        Response.Redirect(PageLuckySpinTopUpCenter, false);
                                    }
                                    break;
                                case ResultCheckUserInfo.ErrorOther:
                                    Response.Redirect(PageLogin + "?EventIdx=" + EventLogin.EncryptEventID, false);
                                    break;
                            }
                            #endregion
                            break;
                        case 102:
                            #region DN
                            data = wsluckyspin.ChkUserInfo(EventLogin.UserID, EventLogin.GameServiceID, EventLogin.LoginTypeID, EventLogin.EventIdx);
                            EventLogin.UserIdx = data.UserIdx;
                            switch (data.UserInfo)
                            {
                                case ResultCheckUserInfo.NewUser:
                                    if (EventLogin.TypeTopUp == 0)
                                    {
                                        Response.Redirect(PageEvent, false);
                                    }
                                    else
                                    {
                                        Response.Redirect(PageLuckySpinTopUpCenter, false);
                                    }
                                    break;
                                case ResultCheckUserInfo.Already:
                                    if (EventLogin.TypeTopUp == 0)
                                    {
                                        Response.Redirect(PageEvent, false);
                                    }
                                    else
                                    {
                                        Response.Redirect(PageLuckySpinTopUpCenter, false);
                                    }
                                    break;
                                case ResultCheckUserInfo.ErrorOther:
                                    Response.Redirect(PageLogin + "?EventIdx=" + EventLogin.EncryptEventID, false);
                                    break;
                            }
                            #endregion
                            break;
                        case 213:
                            #region TR
                            EventLogin.Level = wstreventcenter.EventLevelUpChallenge(1, EventLogin.UserID, 0);
                            if (EventLogin.Level >= 29)
                            {
                                data = wsluckyspin.ChkUserInfo(EventLogin.UserID, EventLogin.GameServiceID, EventLogin.LoginTypeID, EventLogin.EventIdx);
                                EventLogin.UserIdx = data.UserIdx;
                                switch (data.UserInfo)
                                {
                                    case ResultCheckUserInfo.NewUser:
                                        if (EventLogin.TypeTopUp == 0)
                                        {
                                            Response.Redirect(PageEvent, false);
                                        }
                                        else
                                        {
                                            Response.Redirect(PageLuckySpinTopUpCenter, false);
                                        }
                                        break;
                                    case ResultCheckUserInfo.Already:
                                        if (EventLogin.TypeTopUp == 0)
                                        {
                                            Response.Redirect(PageEvent, false);
                                        }
                                        else
                                        {
                                            Response.Redirect(PageLuckySpinTopUpCenter, false);
                                        }
                                        break;
                                    case ResultCheckUserInfo.ErrorOther:
                                        Response.Redirect(PageLogin + "?EventIdx=" + EventLogin.EncryptEventID, false);
                                        break;
                                }
                            }
                            else
                            {
                                ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** ไอดีของผู้เล่นต้องมี LV.29 ขึ้นไปถึงจะเข้าร่วมกิจกรรมได้ **'); window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID + "';", true);
                            }
                            #endregion
                            break;
                        case 244:
                            #region RAN
                            data = wsluckyspin.ChkUserInfo(EventLogin.UserID, EventLogin.GameServiceID, EventLogin.LoginTypeID, EventLogin.EventIdx);
                            EventLogin.UserIdx = data.UserIdx;
                            switch (data.UserInfo)
                            {
                                case ResultCheckUserInfo.NewUser:
                                    if (EventLogin.TypeTopUp == 0)
                                    {
                                        Response.Redirect(PageEvent, false);
                                    }
                                    else
                                    {
                                        Response.Redirect(PageLuckySpinTopUpCenter, false);
                                    }
                                    break;
                                case ResultCheckUserInfo.Already:
                                    if (EventLogin.TypeTopUp == 0)
                                    {
                                        Response.Redirect(PageEvent, false);
                                    }
                                    else
                                    {
                                        Response.Redirect(PageLuckySpinTopUpCenter, false);
                                    }
                                    break;
                                case ResultCheckUserInfo.ErrorOther:
                                    Response.Redirect(PageLogin + "?EventIdx=" + EventLogin.EncryptEventID, false);
                                    break;
                            }
                            #endregion
                            break;
                        case 259:
                            #region TSM
                            data = wsluckyspin.ChkUserInfo(EventLogin.UserID, EventLogin.GameServiceID, EventLogin.LoginTypeID, EventLogin.EventIdx);
                            EventLogin.UserIdx = data.UserIdx;
                            switch (data.UserInfo)
                            {
                                case ResultCheckUserInfo.NewUser:
                                    if (EventLogin.TypeTopUp == 0)
                                    {
                                        Response.Redirect(PageEvent, false);
                                    }
                                    else
                                    {
                                        Response.Redirect(PageLuckySpinTopUpCenter, false);
                                    }
                                    break;
                                case ResultCheckUserInfo.Already:
                                    if (EventLogin.TypeTopUp == 0)
                                    {
                                        Response.Redirect(PageEvent, false);
                                    }
                                    else
                                    {
                                        Response.Redirect(PageLuckySpinTopUpCenter, false);
                                    }
                                    break;
                                case ResultCheckUserInfo.ErrorOther:
                                    Response.Redirect(PageLogin + "?EventIdx=" + EventLogin.EncryptEventID, false);
                                    break;
                            }
                            #endregion
                            break;
                        case 269:
                            #region FF
                            data = wsluckyspin.ChkUserInfo(EventLogin.UserID, EventLogin.GameServiceID, EventLogin.LoginTypeID, EventLogin.EventIdx);
                            EventLogin.UserIdx = data.UserIdx;
                            switch (data.UserInfo)
                            {
                                case ResultCheckUserInfo.NewUser:
                                    if (EventLogin.TypeTopUp == 0)
                                    {
                                        Response.Redirect(PageEvent, false);
                                    }
                                    else
                                    {
                                        Response.Redirect(PageLuckySpinTopUpCenter, false);
                                    }
                                    break;
                                case ResultCheckUserInfo.Already:
                                    if (EventLogin.TypeTopUp == 0)
                                    {
                                        Response.Redirect(PageEvent, false);
                                    }
                                    else
                                    {
                                        Response.Redirect(PageLuckySpinTopUpCenter, false);
                                    }
                                    break;
                                case ResultCheckUserInfo.ErrorOther:
                                    Response.Redirect(PageLogin + "?EventIdx=" + EventLogin.EncryptEventID, false);
                                    break;
                            }
                            #endregion
                            break;
                        case 277:
                            #region SWM
                            data = wsluckyspin.ChkUserInfo(EventLogin.UserID, EventLogin.GameServiceID, EventLogin.LoginTypeID, EventLogin.EventIdx);
                            EventLogin.UserIdx = data.UserIdx;
                            switch (data.UserInfo)
                            {
                                case ResultCheckUserInfo.NewUser:
                                    if(EventLogin.TypeTopUp == 0)
                                    {
                                        Response.Redirect(PageEvent, false);
                                    }
                                    else
                                    {
                                        Response.Redirect(PageLuckySpinTopUpCenter, false);
                                    }
                                    break;
                                case ResultCheckUserInfo.Already:
                                    if (EventLogin.TypeTopUp == 0)
                                    {
                                        Response.Redirect(PageEvent, false);
                                    }
                                    else
                                    {
                                        Response.Redirect(PageLuckySpinTopUpCenter, false);
                                    }
                                    break;
                                case ResultCheckUserInfo.ErrorOther:
                                    Response.Redirect(PageLogin + "?EventIdx=" + EventLogin.EncryptEventID, false);
                                    break;
                            }
                            #endregion
                            break;
                        default:
                            break;
                    }
                    Insert_TransctLog("returnAuthen.aspx ", "CheckUserInfo | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | GameServiceID : " + EventLogin.GameServiceID + " | Level : " + EventLogin.Level + " | EventIdx : " + EventLogin.EventIdx + " | Return : " + data.UserInfo.ToString());
                }
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(typeof(Page), "", string.Format("alert('ขออภัย, กรุณาตรวจสอบ UserID / Password ใหม่อีกครั้ง: {0}');  window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID + "';", result), true);
            }
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error CheckAuthenLogin : " + ex.Message.ToString() + " **'); window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID + "';", true);
            Insert_TransctLog("returnAuthen.aspx ", "Return Authen Error Exception | UserIdx : " + EventLogin.UserIdx + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
        finally
        {
            wsluckyspin.Close();
        }
    }
}
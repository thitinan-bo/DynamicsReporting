using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using wsLuckySpinCenter;

public partial class Login : WebBase
{
    protected void Page_Load(object sender, EventArgs e)
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        try
        {
            if (!Page.IsPostBack)
            {
                EventLogin = new EventSession();
                if (Request.QueryString["EventIdx"] != null)
                {
                    if (!String.IsNullOrEmpty(Request.QueryString["EventIdx"].ToString()))
                    {
                        string EvntDecrypt = MISCoreLibrary.ClsDecrypt.DecryptURL_STD(Request.QueryString["EventIdx"], KEY, SULT);
                        EventLogin.EventIdx = Convert.ToInt32(EvntDecrypt);

                        //13 SWM   // 15 TSM
                        if ((EventLogin.EventIdx != 13) && (EventLogin.EventIdx != 15))
                        {
                            divShowLogin.Attributes["style"] = "display:none";
                            divURLError.Attributes["style"] = "display:block";
                            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error Page_Load : Close Event **')", true);
                        }


                        EventLogin.EncryptEventID = Request.QueryString["EventIdx"].ToString();

                        ReturnCheckEvent data = wsluckyspin.ChkEvent(EventLogin.EventIdx);
                        EventLogin.EventDatail = data.EventDetail;
                        EventLogin.GameServiceID = data.GameServiceID;
                        EventLogin.StartDate = data.StartDate;
                        EventLogin.EndDate = data.EndDate;
                        EventLogin.GetPoint = data.GetPoint;
                        EventLogin.UsePoint = data.UsePoint;
                        EventLogin.Currency = data.Currency;
                        EventLogin.TypeTopUp = data.TypeTopUp;
                        EventLogin.CountExtra = data.PointExtra;
                        EventLogin.AwardExtraType = data.AwardExtraType;

                        string[] ipAddress = WebConfigurationManager.AppSettings["ipAddress"].ToString().Split(',');
                        bool IPAdmin = false;

                        switch (data.ChkEvent)
                        {
                            case ResultCheckEvent.Success:
                                if (data.EventStatus == 1)
                                {
                                    divShowLogin.Attributes["style"] = "display:block";
                                    switch (EventLogin.GameServiceID)
                                    {
                                        case 8://YG
                                            divPlayID.Attributes["style"] = "display:block";
                                            divFBID.Attributes["style"] = "display:block";
                                            divGameID.Attributes["style"] = "display:block";
                                            break;
                                        case 10://AU
                                            divPlayID.Attributes["style"] = "display:block";
                                            divFBID.Attributes["style"] = "display:block";
                                            break;
                                        case 102://DN
                                            divPlayID.Attributes["style"] = "display:block";
                                            divFBID.Attributes["style"] = "display:block";
                                            divGameID.Attributes["style"] = "display:block";
                                            divTCGID.Attributes["style"] = "display:block";
                                            break;
                                        case 213://TR
                                            divPlayID.Attributes["style"] = "display:block";
                                            divFBID.Attributes["style"] = "display:block";
                                            divGGID.Attributes["style"] = "display:block";
                                            break;
                                        case 244://RAN
                                            divPlayID.Attributes["style"] = "display:block";
                                            divFBID.Attributes["style"] = "display:block";
                                            divGGID.Attributes["style"] = "display:block";
                                            break;
                                        case 259://TSM
                                            divPlayID.Attributes["style"] = "display:block";
                                            divFBID.Attributes["style"] = "display:block";
                                            divGGID.Attributes["style"] = "display:block";
                                            break;
                                        case 269://FF
                                            divPlayID.Attributes["style"] = "display:block";
                                            divFBID.Attributes["style"] = "display:block";
                                            divGGID.Attributes["style"] = "display:block";
                                            break;
                                        case 277://SWM
                                            divPlayID.Attributes["style"] = "display:block";
                                            divFBID.Attributes["style"] = "display:block";
                                            divGGID.Attributes["style"] = "display:block";
                                            break;
                                    }
                                }
                                else
                                {
                                    foreach (string ip in ipAddress)
                                    {
                                        if (Request.UserHostAddress == ip)
                                        {
                                            IPAdmin = true;
                                            divShowLogin.Attributes["style"] = "display:block";
                                            switch (EventLogin.GameServiceID)
                                            {
                                                case 8://YG
                                                    divPlayID.Attributes["style"] = "display:block";
                                                    divFBID.Attributes["style"] = "display:block";
                                                    divGameID.Attributes["style"] = "display:block";
                                                    break;
                                                case 10://AU
                                                    divPlayID.Attributes["style"] = "display:block";
                                                    divFBID.Attributes["style"] = "display:block";
                                                    break;
                                                case 102://DN
                                                    divPlayID.Attributes["style"] = "display:block";
                                                    divFBID.Attributes["style"] = "display:block";
                                                    divGameID.Attributes["style"] = "display:block";
                                                    divTCGID.Attributes["style"] = "display:block";
                                                    break;
                                                case 213://TR
                                                    divPlayID.Attributes["style"] = "display:block";
                                                    divFBID.Attributes["style"] = "display:block";
                                                    divGGID.Attributes["style"] = "display:block";
                                                    break;
                                                case 244://RAN
                                                    divPlayID.Attributes["style"] = "display:block";
                                                    divFBID.Attributes["style"] = "display:block";
                                                    divGGID.Attributes["style"] = "display:block";
                                                    break;
                                                case 259://TSM
                                                    divPlayID.Attributes["style"] = "display:block";
                                                    divFBID.Attributes["style"] = "display:block";
                                                    divGGID.Attributes["style"] = "display:block";
                                                    break;
                                                case 269://FF
                                                    divPlayID.Attributes["style"] = "display:block";
                                                    divFBID.Attributes["style"] = "display:block";
                                                    divGGID.Attributes["style"] = "display:block";
                                                    break;
                                                case 277://SWM
                                                    divPlayID.Attributes["style"] = "display:block";
                                                    divFBID.Attributes["style"] = "display:block";
                                                    divGGID.Attributes["style"] = "display:block";
                                                    break;
                                            }
                                            return;
                                        }
                                    }
                                    if (IPAdmin == false)
                                    {
                                        divStatusEvent.Attributes["style"] = "display;block";
                                    }
                                }
                                break;
                            case ResultCheckEvent.CloseEvent:
                                divEndEvent.Attributes["style"] = "display:block";
                                break;
                            case ResultCheckEvent.ElseError:
                                divShowLogin.Attributes["style"] = "display:none";
                                ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** เกิดข้อผิดพลาด กรุณาลองใหม่อีกครั้ง **'); ", true);
                                break;
                        }
                    }
                    else
                    {
                        divURLError.Attributes["style"] = "display:block";
                    }
                }
                else
                {
                    divURLError.Attributes["style"] = "display:block";
                }
            }
        }
        catch (Exception ex)
        {
            divShowLogin.Attributes["style"] = "display:none";
            divURLError.Attributes["style"] = "display:block";
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error Page_Load : " + ex.Message.ToString() + " **'); window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID, true);
        }
        finally
        {
            wsluckyspin.Close();
        }
    }

    protected void lbtnPlayID_Click(object sender, EventArgs e)
    {
        try
        {
            GateWayLogin GateWay = new GateWayLogin();
            GateWay.AuthenGateWay("INPP", EventLogin.GameServiceID);
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error lbtnPlayID : " + ex.Message.ToString() + " **'); window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID + "';", true);
        }
    }

    protected void lbtnFBID_Click(object sender, EventArgs e)
    {
        try
        {
            GateWayLogin GateWay = new GateWayLogin();
            GateWay.AuthenGateWay("INFB", EventLogin.GameServiceID);
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error lbtnFBID : " + ex.Message.ToString() + " **'); window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID + "';", true);
        }
    }

    protected void lbtnGGID_Click(object sender, EventArgs e)
    {
        try
        {
            GateWayLogin GateWay = new GateWayLogin();
            GateWay.AuthenGateWay("INGG", EventLogin.GameServiceID);
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error lbtnGGID : " + ex.Message.ToString() + " **'); window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID + "';", true);
        }
    }

    protected void lbtnGameID_Click(object sender, EventArgs e)
    {
        try
        {
            GateWayLogin GateWay = new GateWayLogin();
            GateWay.AuthenGateWay("THAS", EventLogin.GameServiceID);
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error lbtnGameID : " + ex.Message.ToString() + " **'); window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID + "';", true);
        }
    }

    protected void lbtnAID_Click(object sender, EventArgs e)
    {
        try
        {
            GateWayLogin GateWay = new GateWayLogin();
            GateWay.AuthenGateWay("", EventLogin.GameServiceID);
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error lbtnAID : " + ex.Message.ToString() + " **'); window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID + "';", true);
        }
    }

    protected void lbtnTCGID_Click(object sender, EventArgs e)
    {
        try
        {
            GateWayLogin GateWay = new GateWayLogin();
            GateWay.AuthenGateWay("THTC", EventLogin.GameServiceID);
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error lbtnTCGID : " + ex.Message.ToString() + " **'); window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID + "';", true);
        }
    }
}
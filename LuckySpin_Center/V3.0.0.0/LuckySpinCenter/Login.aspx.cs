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
        ReturnCheckEvent data = new ReturnCheckEvent();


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
                        EventLogin.EncryptEventID = Request.QueryString["EventIdx"].ToString();


                        data = LoadConfigEvent(EventLogin.EventIdx);
                        //if ((HttpContext.Current.Request.UserHostAddress == "58.137.31.33") || (HttpContext.Current.Request.UserHostAddress == "202.183.148.224") )
                        //{
                        if (data.ChkEvent == ResultCheckEvent.Open)
                        {

                            divShowLogin.Attributes["style"] = "display:block";
                            BuildTypeLogin(data.GameServiceID);

                        }
                        else if (data.ChkEvent == ResultCheckEvent.CloseEvent)
                        {
                            divEndEvent.Attributes["style"] = "display:block";
                        }
                        else
                        {
                            divShowLogin.Attributes["style"] = "display:none";
                            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** เกิดข้อผิดพลาด กรุณาลองใหม่อีกครั้ง **'); ", true);
                        }
                    }
                    else
                    {
                        divEndEvent.Attributes["style"] = "display:block";
                    }
                    //}
                    //else
                    //{
                    //    divShowLogin.Attributes["style"] = "display:none";

                    //}

                }
            }
        }
        catch (Exception ex)
        {

            divShowLogin.Attributes["style"] = "display:none";
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** เกิดข้อผิดพลาด กรุณาลองใหม่อีกครั้ง **'); ", true);
        }



    }

    protected ReturnCheckEvent LoadConfigEvent(int EventIdx)
    {

        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        ReturnCheckEvent data = new ReturnCheckEvent();

        try
        {

            data = wsluckyspin.ChkEvent(EventIdx);

            EventLogin.TypeTopUp = data.TypeTopUp;
            EventLogin.GameServiceID = data.GameServiceID;
            EventLogin.RefillStartDate = data.RefillStartDate;
            EventLogin.RefillEndDate = data.RefillEndDate;
            EventLogin.TypeTopUp = data.TypeTopUp;
            EventLogin.EventDatail = data.EventDetail;
            EventLogin.Currency = data.Currency;
            EventLogin.ItemPontExtra = data.PointExtra;
            EventLogin.AwardExtraType = data.AwardExtraType;

        }
        catch (Exception ex)
        {

            throw ex;
        }
        finally
        {
            wsluckyspin.Close();

        }
        return data;

    }




    protected void BuildTypeLogin(int GameServiceID)
    {
        wsLuckySpinCenter.ServiceSoapClient wsLuckySpinCenter = new wsLuckySpinCenter.ServiceSoapClient();
        DataLoginTypeGame[] resultType = wsLuckySpinCenter.GetLoginTypeGame(GameServiceID);

        try
        {
            foreach (var item in resultType)
            {
                switch (item.LoginType)
                {
                    case "GID":
                        divGameID.Attributes["style"] = "display:block";
                        break;
                    case "THAS":
                        divAID.Attributes["style"] = "display:block";
                        break;
                    case "THPP":
                    case "INPP":
                        divPlayID.Attributes["style"] = "display:block";
                        break;
                    case "THTC":
                        divTCGID.Attributes["style"] = "display:block";
                        break;
                    case "INFB":
                        divFBID.Attributes["style"] = "display:block";
                        break;
                    case "INGG":
                        divGGID.Attributes["style"] = "display:block";
                        break;
                    default:
                        break;
                }
            }
        }
        catch (Exception ex)
        {

            throw ex;
        }
        finally
        {

            wsLuckySpinCenter.Close();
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








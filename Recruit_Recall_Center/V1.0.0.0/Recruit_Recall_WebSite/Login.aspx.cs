using System;
using System.Web.UI;
using wsRecruitEvent;

public partial class Login : WebBase
{
    protected void Page_Load(object sender, EventArgs e)
    {

        int EventID = 0;

        try
        {

            if (!Page.IsPostBack)
            {
                EventRecruit = new RecruitEvent();

                if (Request.QueryString["EventID"] != null)
                {
                    if (!String.IsNullOrEmpty(Request.QueryString["EventID"].ToString()))
                    {
                        EventRecruit.EncryptEventID = Request.QueryString["EventID"].ToString();

                        string EvntDecrypt = MISCoreLibrary.ClsDecrypt.DecryptURL_STD(Request.QueryString["EventID"], KEY, SULT);
                        EventID = Convert.ToInt32(EvntDecrypt);
                        EventRecruit.EventID = EventID;
                        ReturnDataEvent data = LoadConfigEvent(EventID);
                        //if ((HttpContext.Current.Request.UserHostAddress == "58.137.31.33") || (HttpContext.Current.Request.UserHostAddress == "202.183.148.224") )

                        if (data.EventStatus == ResultEventStatus.Open)
                        {

                            divShowLogin.Attributes["style"] = "display:block";
                            BuildTypeLogin(data.GameServiceID);

                        }
                        else if (data.EventStatus == ResultEventStatus.CloseEvent)
                        {
                            divEndEvent.Attributes["style"] = "display:block";
                        }
                        else
                        {
                            divShowLogin.Attributes["style"] = "display:none";
                            divURLError.Attributes["style"] = "display:block";
                            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** เกิดข้อผิดพลาด กรุณาลองใหม่อีกครั้ง **'); ", true);
                        }
                    }
                    else
                    {
                        divEndEvent.Attributes["style"] = "display:block";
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
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** เกิดข้อผิดพลาด กรุณาลองใหม่อีกครั้ง **'); ", true);
        }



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

            throw ex;
        }
        finally
        {
            wsRecruitEvent.Close();

        }
        return data;

    }


    protected void BuildTypeLogin(int GameServiceID)
    {


        wsRecruitEvent.Recruit_Recall_ServieSoapClient wsRecruitEvent = new wsRecruitEvent.Recruit_Recall_ServieSoapClient();


        ReturnDataGame[] resultDetailGame = wsRecruitEvent.GetGameDetail(GameServiceID);

        try
        {
            foreach (var item in resultDetailGame)
            {
                switch (item.loginType)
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

            wsRecruitEvent.Close();
        }




    }




    protected void lbtnPlayID_Click(object sender, EventArgs e)
    {
        try
        {
            GateWayLogin GateWay = new GateWayLogin();
            GateWay.AuthenGateWay("INPP", EventRecruit.GameServiceID);
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error lbtnPlayID : " + ex.Message.ToString() + " **'); window.location.href='" + PAGELOGIN + "?EventIdx=" + EventRecruit.EncryptEventID + "';", true);
        }
    }

    protected void lbtnFBID_Click(object sender, EventArgs e)
    {
        try
        {
            GateWayLogin GateWay = new GateWayLogin();
            GateWay.AuthenGateWay("INFB", EventRecruit.GameServiceID);
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error lbtnFBID : " + ex.Message.ToString() + " **'); window.location.href='" + PAGELOGIN + "?EventIdx=" + EventRecruit.EncryptEventID + "';", true);
        }
    }

    protected void lbtnGGID_Click(object sender, EventArgs e)
    {
        try
        {
            GateWayLogin GateWay = new GateWayLogin();
            GateWay.AuthenGateWay("INGG", EventRecruit.GameServiceID);
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error lbtnGGID : " + ex.Message.ToString() + " **'); window.location.href='" + PAGELOGIN + "?EventIdx=" + EventRecruit.EncryptEventID + "';", true);
        }
    }

    protected void lbtnGameID_Click(object sender, EventArgs e)
    {
        try
        {
            GateWayLogin GateWay = new GateWayLogin();
            GateWay.AuthenGateWay("THAS", EventRecruit.GameServiceID);
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error lbtnGameID : " + ex.Message.ToString() + " **'); window.location.href='" + PAGELOGIN + "?EventIdx=" + EventRecruit.EncryptEventID + "';", true);
        }
    }

    protected void lbtnAID_Click(object sender, EventArgs e)
    {
        try
        {
            GateWayLogin GateWay = new GateWayLogin();
            GateWay.AuthenGateWay("", EventRecruit.GameServiceID);
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error lbtnAID : " + ex.Message.ToString() + " **'); window.location.href='" + PAGELOGIN + "?EventIdx=" + EventRecruit.EncryptEventID + "';", true);
        }
    }

    protected void lbtnTCGID_Click(object sender, EventArgs e)
    {
        try
        {
            GateWayLogin GateWay = new GateWayLogin();
            GateWay.AuthenGateWay("THTC", EventRecruit.GameServiceID);
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error lbtnTCGID : " + ex.Message.ToString() + " **'); window.location.href='" + PAGELOGIN + "?EventIdx=" + EventRecruit.EncryptEventID + "';", true);
        }
    }

}








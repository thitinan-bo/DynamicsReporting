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

        GateWayLogin GateWay = new GateWayLogin();
        //EventLogin = new EventSession();
        EventLogin.IsLogin = false;
        try
        {
            if (!Page.IsPostBack)
            {
                ClearCache();


                if (Request.QueryString["token"] != null)
                {
                    if (Request.QueryString["domain"] != null)
                    {

                        string token = Request.QueryString["token"].ToString();
                        string domain = Request.QueryString["domain"].ToString();
                        string result = GateWay.ReceiveToken(token, domain);

                        if (result == "Pass")
                        {
                            GetUserInfoByEvent();
                        }
                        else
                        {
                            ClientScript.RegisterClientScriptBlock(typeof(Page), "", string.Format("alert('ขออภัย, กรุณาตรวจสอบ UserID / Password ใหม่อีกครั้ง: {0}');  window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID + "';", result), true);
                        }
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(typeof(Page), "", string.Format("alert('ขออภัย, กรุณาตรวจสอบ UserID / Password ใหม่อีกครั้ง: {0}');  window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID + "';", "Error domain"), true);
                    }
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(typeof(Page), "", string.Format("alert('ขออภัย, กรุณาตรวจสอบ UserID / Password ใหม่อีกครั้ง: {0}');  window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID + "';", "Error Token"), true);
                }

            }
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error CheckAuthenLogin : " + ex.Message.ToString() + " **'); window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID + "';", true);
            Insert_TransctLog("returnAuthen.aspx ", "Return Authen Error Exception | UserIdx : " + EventLogin.UserIdx + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
    }


    private void GetUserInfoByEvent()
    {

        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();

        ReturnCheckUserInfo dataUserInfo = new ReturnCheckUserInfo();

        dataUserInfo = wsluckyspin.ChkUserInfo(EventLogin.UserID, EventLogin.EventIdx);
        EventLogin.UserIdx = dataUserInfo.UserIdx;
      
        try
        {

            if (EventLogin.TypeTopUp == 0)
            {
                Response.Redirect(PageEvent, false);
            }
            else
            {
                Response.Redirect(PageLuckySpinTopUpCenter, false);
            }

        }
        catch (Exception)
        {

            throw;
        }
        finally
        {
            wsluckyspin.Close();

        }


    }






}
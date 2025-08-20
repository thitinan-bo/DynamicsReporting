using Facebook;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class fblogin : WebBase
{
    //protected void Page_Load(object sender, EventArgs e)
    //{
    //    if (Page.IsPostBack == false)
    //    {
    //        if (this.LoginEventSession.Token == null)
    //        {
    //            #region FirstOpen Page
    //            if (!this.LoginEventSession.IsINPPID)
    //            {
    //                this.LoginEventSession = new EventSession();
    //            }
    //            if (Request.QueryString["token"] != null)
    //            {
    //                this.LoginEventSession.Token = Request.QueryString["token"].ToString();
    //            }
    //            if (Request.QueryString["access_token"] != null)
    //            {
    //                this.LoginEventSession.AccessToken = Request.QueryString["access_token"].ToString();
    //            }
    //            if (Request.QueryString["domain"] != null)
    //            {
    //                switch (Request.QueryString["domain"].ToString())
    //                {
    //                    case "INPP":
    //                        this.LoginEventSession.Domain = LoginDomain.INPP;
    //                        break;
    //                    case "INFB":
    //                        this.LoginEventSession.Domain = LoginDomain.INFB;
    //                        break;
    //                    case "THTC":
    //                        this.LoginEventSession.Domain = LoginDomain.THTC;
    //                        break;
    //                    case "THAS":
    //                        this.LoginEventSession.Domain = LoginDomain.THAS;
    //                        break;
    //                    case "SGPP":
    //                        this.LoginEventSession.Domain = LoginDomain.SGPP;
    //                        break;
    //                    case "MYPP":
    //                        this.LoginEventSession.Domain = LoginDomain.MYPP;
    //                        break;
    //                    case "OTPP":
    //                        this.LoginEventSession.Domain = LoginDomain.OTPP;
    //                        break;
    //                    case "IDPP":
    //                        this.LoginEventSession.Domain = LoginDomain.IDPP;
    //                        break;
    //                    case "PHPP":
    //                        this.LoginEventSession.Domain = LoginDomain.PHPP;
    //                        break;
    //                    case "VNPP":
    //                        this.LoginEventSession.Domain = LoginDomain.VNPP;
    //                        break;
    //                    case "VNDZ":
    //                        this.LoginEventSession.Domain = LoginDomain.VNDZ;
    //                        break;
    //                    case "SEAPP":
    //                        this.LoginEventSession.Domain = LoginDomain.SEAPP;
    //                        break;
    //                    default:
    //                        this.LoginEventSession.Domain = LoginDomain.Other;
    //                        break;
    //                }
    //            }
    //            Response.Redirect("fblogin.aspx");
    //            #endregion
    //        }
    //        else
    //        {
    //            // Check Login AuthenGateWay
    //            this.LoginEventSession.GameServiceID = Convert.ToInt32(ConfigurationManager.AppSettings["SERVICEID"].ToString());
    //            this.FPSLoginPageLoad();
    //            AlertMess(ReceiveToken());
    //            if (this.LoginEventSession.IsINFBID || this.LoginEventSession.IsINPPID || this.LoginEventSession.IsTHASID || this.LoginEventSession.IsTHTCID)
    //            {
    //                if (!String.IsNullOrEmpty(this.LoginEventSession.AccessToken))
    //                {
    //                    var accessToken = this.LoginEventSession.AccessToken;
    //                    var client = new FacebookClient(accessToken);
    //                    Response.Redirect("like.aspx");
    //                }
    //                else
    //                {
    //                    this.LoginEventSession.Token = null;
    //                    string[] code = new string[4];
    //                    code = ConfigurationManager.AppSettings["PSO2INFB"].ToString().Split('|');
    //                    if (!String.IsNullOrEmpty(code[0]) && !String.IsNullOrEmpty(code[1]) && !String.IsNullOrEmpty(code[2]) && !String.IsNullOrEmpty(code[3]) && !String.IsNullOrEmpty(code[4]))
    //                    {
    //                        this.AuthenGateWay(code[0].ToString(), code[1].ToString(), code[2].ToString(), code[3].ToString(), code[4].ToString());
    //                    }
    //                    else
    //                    {
    //                        ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('can not found partnerCode.');window.close();", true);
    //                        return;
    //                    }
    //                }
    //            }
    //        }
    //    }
    //}
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack == false)
        {
            if (this.LoginEventSession.Token == null)
            {
                #region FirstOpen Page
                this.LoginEventSession = new EventSession();
                if (Request.QueryString["token"] != null)
                {
                    this.LoginEventSession.Token = Request.QueryString["token"].ToString();
                }
                if (Request.QueryString["access_token"] != null)
                {
                    this.LoginEventSession.AccessToken = Request.QueryString["access_token"].ToString();
                }
                if (Request.QueryString["domain"] != null)
                {
                    switch (Request.QueryString["domain"].ToString())
                    {
                        case "INPP":
                            this.LoginEventSession.Domain = LoginDomain.INPP;
                            break;
                        case "INFB":
                            this.LoginEventSession.Domain = LoginDomain.INFB;
                            break;
                        case "THTC":
                            this.LoginEventSession.Domain = LoginDomain.THTC;
                            break;
                        case "THAS":
                            this.LoginEventSession.Domain = LoginDomain.THAS;
                            break;
                        case "SGPP":
                            this.LoginEventSession.Domain = LoginDomain.SGPP;
                            break;
                        case "MYPP":
                            this.LoginEventSession.Domain = LoginDomain.MYPP;
                            break;
                        case "OTPP":
                            this.LoginEventSession.Domain = LoginDomain.OTPP;
                            break;
                        case "IDPP":
                            this.LoginEventSession.Domain = LoginDomain.IDPP;
                            break;
                        case "PHPP":
                            this.LoginEventSession.Domain = LoginDomain.PHPP;
                            break;
                        case "VNPP":
                            this.LoginEventSession.Domain = LoginDomain.VNPP;
                            break;
                        case "VNDZ":
                            this.LoginEventSession.Domain = LoginDomain.VNDZ;
                            break;
                        case "SEAPP":
                            this.LoginEventSession.Domain = LoginDomain.SEAPP;
                            break;
                        default:
                            this.LoginEventSession.Domain = LoginDomain.Other;
                            break;
                    }
                }
                Response.Redirect("fblogin.aspx");
                #endregion
            }
            else
            {
                // Check Login AuthenGateWay
                this.LoginEventSession.GameServiceID = Convert.ToInt32(ConfigurationManager.AppSettings["SERVICEID"].ToString());
                this.FPSLoginPageLoad();
                AlertMess(ReceiveToken());
                if (this.LoginEventSession.IsINFBID || this.LoginEventSession.IsINPPID || this.LoginEventSession.IsTHASID || this.LoginEventSession.IsTHTCID)
                {
                    Response.Redirect("betakey.aspx");
                }
            }
        }
    }

    protected void AlertMess(string message)
    {
        if (!string.IsNullOrEmpty(message))
        {
            if (message == "Not Pass")
            {
                ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('ขออภัยค่ะ, กรุณาตรวจสอบ UserID / Password ใหม่อีกครั้ง');", true);
                return;
            }
            if (message != "Not Pass" && message != "Pass")
            {
                ClientScript.RegisterClientScriptBlock(typeof(Page), "", String.Format("alert('{0}');", message), true);
                return;
            }
            if (message == "PartnerCodeIsNull")
            {
                ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('can not found partnerCode.');", true);
                return;
            }
        }
    }
}
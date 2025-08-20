using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using wsLuckySpinCenter;

/// <summary>
/// Summary description for GateWayLogin
/// </summary>
public class GateWayLogin : WebBase
{
    protected string SessionGateway = "SessionGateway";
    public GateWayLogin()
    {
        this.SessionGateway = "EventCenter";
    }

    public void AuthenGateWay(string Domain, int GameServiceID)
    {
        try
        {
            EventSession GateWayDetail = GetDataLoginAuthen(Domain, GameServiceID);
            string returnUrl = string.Format(ConfigurationManager.ConnectionStrings["AuthenReturnUrl"].ConnectionString);
            Http.Codec info = new Http.Codec();
            info["partner_code"] = GateWayDetail.Partner;
            info["service_code"] = GateWayDetail.Service_Code;
            info["service_signature"] = GateWayDetail.Signatrue;
            info["domain"] = GateWayDetail.Domain;
            info["command"] = "init-ticket";
            info["client_ip"] = HttpContext.Current.Request.UserHostAddress;
            info["layout"] = "default";
            info["title"] = "EventCenter";
            info["description"] = "";
            info["logo_url"] = "";
            info["required_captcha"] = "true";
            info["required_akey"] = "false";
            info["allow_admin"] = "false";
            info["allow_ipbonus"] = "false";
            info["caller_url"] = "";
            info["return_url"] = returnUrl;
            info["cancel_url"] = "http://www.playpark.com";
            string url = Convert.ToString(ConfigurationManager.ConnectionStrings["GateWay"].ConnectionString);
            Http.Codec result = new Http.Request().Send(url, info);
            switch (result["error_code"])
            {
                case "0":
                    {
                        string redirectUrl = result["redirect_url"];
                        string ticket = result["ticket"];
                        HttpContext.Current.Response.Redirect(redirectUrl, false);
                        return;
                    }
                case "-10101": HttpContext.Current.Response.Write("<script>alert('Invalid sv_code');</script>"); break;
                case "-10102": HttpContext.Current.Response.Write("<script>alert('Invalid pt_code');</script>"); break;
                case "-10103": HttpContext.Current.Response.Write("<script>alert('Inactive pt_code or closed : " + result["reason"].Replace("'", "") + "');</script>"); break;
                case "-10104": HttpContext.Current.Response.Write("<script>alert('Inactive sv_code or closed : " + result["reason"].Replace("'", "") + "');</script>"); break;
                case "-10105": HttpContext.Current.Response.Write("<script>alert('Transaction upd error');</script>"); break;
                case "-10106": HttpContext.Current.Response.Write("<script>alert('Transaction ins error');</script>"); break;
                case "-10107": HttpContext.Current.Response.Write("<script>alert('pt_code and sv_code not matched');</script>"); break;
                case "-10108": HttpContext.Current.Response.Write("<script>alert('Invalid sv_signature');</script>"); break;
                case "-10199": HttpContext.Current.Response.Write("<script>alert('else error');</script>"); break;
                case "-9009": base.Response.Write("<script>alert('Exception error : " + result["error_description"].Replace("'", "") + "');</script>"); break;
            }
        }
        catch (Exception exception)
        {
            base.Response.Write(exception.Message);
        }
    }

    public string ReceiveToken(ref string userid, ref string email, ref int LoginTypeID)
    {
        string ResultReceiveToken = string.Empty;
        if (HttpContext.Current.Request.QueryString["token"] == null)
        {
            return ResultReceiveToken;
        }
        string token = HttpContext.Current.Request.QueryString["token"];
        Http.Codec info = new Http.Codec();
        string Domain = HttpContext.Current.Request.QueryString["domain"];
        EventSession GateWayDetail = GetDataLoginAuthen(Domain, EventLogin.GameServiceID);
        if (Domain != null)
        {
            switch (Domain)
            {
                case "INPP":
                    info["partner_code"] = GateWayDetail.Partner;
                    info["service_code"] = GateWayDetail.Service_Code;
                    info["service_signature"] = GateWayDetail.Signatrue;
                    info["domain"] = GateWayDetail.Domain;
                    break;
                case "INFB":
                    info["partner_code"] = GateWayDetail.Partner;
                    info["service_code"] = GateWayDetail.Service_Code;
                    info["service_signature"] = GateWayDetail.Signatrue;
                    info["domain"] = GateWayDetail.Domain;
                    break;
                case "INGG":
                    info["partner_code"] = GateWayDetail.Partner;
                    info["service_code"] = GateWayDetail.Service_Code;
                    info["service_signature"] = GateWayDetail.Signatrue;
                    info["domain"] = GateWayDetail.Domain;
                    break;
                case "THAS":
                    info["partner_code"] = GateWayDetail.Partner;
                    info["service_code"] = GateWayDetail.Service_Code;
                    info["service_signature"] = GateWayDetail.Signatrue;
                    info["domain"] = GateWayDetail.Domain;
                    break;
                case "THTC":
                    info["partner_code"] = GateWayDetail.Partner;
                    info["service_code"] = GateWayDetail.Service_Code;
                    info["service_signature"] = GateWayDetail.Signatrue;
                    info["domain"] = GateWayDetail.Domain;
                    break;
            }
            EventLogin.Domain = GateWayDetail.Domain;
        }
        info["command"] = "get-logged-in-user";
        info["token"] = token;
        info["client_ip"] = HttpContext.Current.Request.UserHostAddress;
        string url = Convert.ToString(ConfigurationManager.ConnectionStrings["GateWay"].ConnectionString);
        Http.Request req = new Http.Request();
        Http.Codec codeResult = req.Send(url, info);
        switch (codeResult["error_code"])
        {
            case "0":
                {
                    ResultReceiveToken = "Pass";
                    string Prefix = codeResult["prefix"].ToUpper();
                    EventLogin.Prefix = Prefix;
                    EventLogin.UserID = codeResult["username"];
                    switch (Domain.ToUpper())
                    {
                        case "INPP":
                            LoginTypeID = GateWayDetail.LoginTypeID;
                            email = codeResult["email"];
                            userid = codeResult["username"];
                            break;
                        case "INFB":
                            LoginTypeID = GateWayDetail.LoginTypeID;
                            email = codeResult["fb_email"];
                            userid = codeResult["username"];
                            break;
                        case "INGG":
                            LoginTypeID = GateWayDetail.LoginTypeID;
                            email = codeResult["email"];
                            userid = codeResult["username"];
                            break;
                        case "THAS":
                            LoginTypeID = GateWayDetail.LoginTypeID;
                            email = codeResult["eamil"];
                            userid = codeResult["username"];
                            break;
                        case "THTC":
                            LoginTypeID = GateWayDetail.LoginTypeID;
                            email = codeResult["eamil"];
                            userid = codeResult["username"];
                            break;
                    }
                    return ResultReceiveToken;
                }
            case "-10401":
                return "Invalid token";
            case "-10402":
                return "Expired ticket";
            case "-10403":
                return "IP address is not match";
            case "-10404":
                return "Transaction Delete Error";
            case "-10405":
                return "partner_code not match";
            case "-10406":
                return "service_code not match";
            case "-10407":
                return "Invalid service_signature";
            case "-9009":
                return ("Exception error : " + codeResult["error_description"].Replace("'", ""));
        }
        return codeResult["error_code"].ToString();
    }

    public EventSession GetDataLoginAuthen(string Domain, int GameServiceID)
    {
        EventSession GateWayDetail = new EventSession();
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        try
        {
            ReturnDataCheckLogin[] result = wsluckyspin.ChkPartnerCode(Domain, GameServiceID);
            List<ReturnDataCheckLogin> sortList = new List<ReturnDataCheckLogin>(result);
            var listSearch = from tmpList in sortList.ToList()
                             where tmpList.Domain == Domain && tmpList.GameServiceID == GameServiceID
                             select tmpList;
            sortList.Clear();
            sortList.AddRange(listSearch);

            if (listSearch.ToList().Count != 0)
            {
                GateWayDetail.LoginTypeID = sortList[0].LoginTypeID;
                GateWayDetail.GameServiceID = sortList[0].GameServiceID;
                GateWayDetail.LoginType = sortList[0].LoginType;
                GateWayDetail.Partner = sortList[0].Partner;
                GateWayDetail.Domain = sortList[0].Domain;
                GateWayDetail.Service_Code = sortList[0].Service_Code;
                GateWayDetail.Signatrue = sortList[0].Signatrue;
                GateWayDetail.Layout = sortList[0].Layout;
            }
            return GateWayDetail;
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
}
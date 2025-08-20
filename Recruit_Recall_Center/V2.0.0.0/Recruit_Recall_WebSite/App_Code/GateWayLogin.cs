using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using wsRecruitEvent;

/// <summary>
/// Summary description for GateWayLogin
/// </summary>
public class GateWayLogin : WebBase
{
    //public const string PartnerCode = "Login.aspx";
    //public const string ServiceCode = "Login.aspx";
    //public const string Signature = "Login.aspx";
    //public const string Domain = "Login.aspx";

    private string ReturnUrl = String.Format(ConfigurationManager.ConnectionStrings["AuthenReturnUrl"].ConnectionString);
    private string GWURL = Convert.ToString(ConfigurationManager.ConnectionStrings["GateWay"].ConnectionString);

    public void AuthenGateWay(string domain, int GameServiceID)
    {
        Http.Codec info = new Http.Codec();

        try
        {

            GateWaySession GateWayDetail = GetDataLoginAuthen(GameServiceID, domain);


            info["partner_code"] = GateWayDetail.Partner;
            info["service_code"] = GateWayDetail.Service_Code;
            info["service_signature"] = GateWayDetail.Signatrue;
            info["layout"] = GateWayDetail.Layout;
            info["domain"] = domain;
            info["command"] = "init-ticket";


            info["title"] = "Event Recruit Recall Event";
            info["description"] = "";
            info["required_captcha"] = "false";
            info["required_akey"] = "false";
            info["return_url"] = ReturnUrl;

            info["client_ip"] = HttpContext.Current.Request.UserHostAddress;


            info["cancel_url"] = "http://www.playpartk.co.th";
            //string GWURL = Convert.ToString(ConfigurationManager.ConnectionStrings["GateWay"].ConnectionString);
            Http.Request req = new Http.Request();
            Http.Codec result = req.Send(GWURL, info);

            switch (result["error_code"])
            {
                case "0":
                    {
                        string redirectUrl = result["redirect_url"];
                        string ticket = result["ticket"];
                        HttpContext.Current.Response.Redirect(redirectUrl, false);
                    }
                    break;
                case "-10101": { HttpContext.Current.Response.Write("<script>alert('Invalid sv_code');</script>"); } break;
                case "-10102": { HttpContext.Current.Response.Write("<script>alert('Invalid pt_code');</script>"); } break;
                case "-10103": { HttpContext.Current.Response.Write("<script>alert('Inactive pt_code or closed : " + result["reason"].Replace("'", "") + "');</script>"); } break;
                case "-10104": { HttpContext.Current.Response.Write("<script>alert('Inactive sv_code or closed : " + result["reason"].Replace("'", "") + "');</script>"); } break;
                case "-10105": { HttpContext.Current.Response.Write("<script>alert('Transaction upd error');</script>"); } break;
                case "-10106": { HttpContext.Current.Response.Write("<script>alert('Transaction ins error');</script>"); } break;
                case "-10107": { HttpContext.Current.Response.Write("<script>alert('pt_code and sv_code not matched');</script>"); } break;
                case "-10108": { HttpContext.Current.Response.Write("<script>alert('Invalid sv_signature');</script>"); } break;
                case "-10199": { HttpContext.Current.Response.Write("<script>alert('else error');</script>"); } break;
                case "-9009": { HttpContext.Current.Response.Write("<script>alert('Exception error : " + result["error_description"].Replace("'", "") + "');</script>"); } break;
            }
        }
        catch (Exception ex)
        {
            HttpContext.Current.Response.Write(ex.Message);
        }
    }

    public CheckReceiveToken ReceiveToken(string requestToken, string requestDomain)
    {
        CheckReceiveToken returnResultToken = new CheckReceiveToken();
        returnResultToken = CheckReceiveToken.Exception_error;

        GateWaySession GateWayDetail = GetDataLoginAuthen(EventRecruit.GameServiceID, requestDomain);

        string result = String.Empty;

        if (!String.IsNullOrEmpty(requestToken))  //รับ token จาก url ที่ redirect มา
        {
            Http.Codec info = new Http.Codec();
            //string[] code = new string[4];

            if (String.IsNullOrEmpty(GateWayDetail.Partner) && String.IsNullOrEmpty(GateWayDetail.Service_Code) && String.IsNullOrEmpty(GateWayDetail.Signatrue))
            {
                result = "PartnerCodeIsNull";
                returnResultToken = CheckReceiveToken.partner_code_Error;
            }

            info["partner_code"] = GateWayDetail.Partner;
            info["service_code"] = GateWayDetail.Service_Code;
            info["service_signature"] = GateWayDetail.Signatrue;
            info["domain"] = GateWayDetail.Domain;
            info["command"] = "get-logged-in-user";
            info["token"] = requestToken;
            info["client_ip"] = HttpContext.Current.Request.UserHostAddress;

            string GWURL = Convert.ToString(ConfigurationManager.ConnectionStrings["GateWay"].ConnectionString);
            Http.Request req = new Http.Request();
            Http.Codec codeResult = req.Send(GWURL, info);

            switch (codeResult["error_code"])
            {
                case "0":
                    {
                        string userId = codeResult["user_id"];
                        string email = codeResult["email"];
                        string prefix = codeResult["prefix"];

                        EventRecruit.Domain = requestDomain;
                        EventRecruit.Prefix = codeResult["prefix"];
                        EventRecruit.UserID = prefix + "." + codeResult["username"];
                        EventRecruit.IsLogin = true;

                        //EventRecruit.MasterId = codeResult["master_id"];

                        //string[] ResultUser = codeResult["master_id"].Split('.');

                        //if (ResultUser.Length > 1)
                        //{
                        //    EventRecruit.UserID = ResultUser[1].ToString();
                        //}
                        //else
                        //{
                        //    EventRecruit.UserID = prefix + "." + ResultUser[0].ToString();
                        //}



                        returnResultToken = CheckReceiveToken.Pass;


                        if (email.Length == 0 || email == null)
                        {
                            email = "-";
                        }

                        string playpark_id = codeResult["playpark_id"];

                    }
                    break;
                // error message แบบต่าง ๆ
                case "-10401": { returnResultToken = CheckReceiveToken.Invalid_token; result = "Invalid token"; } break;
                case "-10402": { returnResultToken = CheckReceiveToken.Expired_ticket; result = "Expired ticket"; } break;
                case "-10403": { returnResultToken = CheckReceiveToken.IPaddress_Error; result = "IP address is not match"; } break;
                case "-10404": { returnResultToken = CheckReceiveToken.Transaction_Error; result = "Transaction Delete Error"; } break;
                case "-10405": { returnResultToken = CheckReceiveToken.Invalid_token; result = "partner_code not match"; } break;
                case "-10406": { returnResultToken = CheckReceiveToken.service_code_Error; result = "service_code not match"; } break;
                case "-10407": { returnResultToken = CheckReceiveToken.signature_Error; result = "Invalid service_signature"; } break;
                case "-9009": { returnResultToken = CheckReceiveToken.Exception_error; result = "Exception error : " + codeResult["error_description"].Replace("'", ""); } break;
                default: { returnResultToken = CheckReceiveToken.Exception_error; result = codeResult["error_code"].ToString(); } break;
            }
        }
        return returnResultToken;
    }

    public GateWaySession GetDataLoginAuthen(int gameServiceID, string domain)
    {
        GateWaySession GateWayDetail = new GateWaySession();
        wsRecruitEvent.Recruit_Recall_ServieSoapClient wsRecruitEvent = new wsRecruitEvent.Recruit_Recall_ServieSoapClient();

        try
        {

            ReturnDataGame[] resultDetailGame = wsRecruitEvent.GetGameDetail(gameServiceID);
            List<ReturnDataGame> sortList = new List<ReturnDataGame>(resultDetailGame);
            var listSearch = from tmpList in sortList.ToList()
                             where tmpList.domain == domain
                             select tmpList;
            sortList.Clear();
            sortList.AddRange(listSearch);

            if (listSearch.ToList().Count != 0)
            {
                GateWayDetail.GameName = sortList[0].gameName;
                GateWayDetail.GameServiceID = sortList[0].gameServiceID;
                GateWayDetail.Domain = sortList[0].domain;
                GateWayDetail.Layout = sortList[0].layout;
                GateWayDetail.LoginType = sortList[0].loginType;
                GateWayDetail.Service_Code = sortList[0].service_Code;
                GateWayDetail.Signatrue = sortList[0].signatrue;
                GateWayDetail.Partner = sortList[0].partner;
            }

            return GateWayDetail;
        }
        catch (Exception)
        {
            throw;
        }
        finally
        {
            wsRecruitEvent.Close();
        }
    }

    public ReturnDataUserPrifix GetUserPrifix(string prifix, int gameServiceId)
    {
        wsRecruitEvent.Recruit_Recall_ServieSoapClient wsRecruitEvent = new wsRecruitEvent.Recruit_Recall_ServieSoapClient();
        ReturnDataUserPrifix resultDataPrifix = new ReturnDataUserPrifix();
        try
        {
            resultDataPrifix = wsRecruitEvent.GetUserPrifix(gameServiceId, prifix);
            return resultDataPrifix;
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

}


public class GateWaySession
{
    public int GameServiceID { get; set; }
    public string GameName { get; set; }
    public string Partner { get; set; }
    public string Domain { get; set; }
    public string Service_Code { get; set; }
    public string Signatrue { get; set; }
    public string Layout { get; set; }
    public string LoginType { get; set; }

}

public enum CheckReceiveToken
{
    Exception_error = -9009,
    Invalid_token = -10401,
    Expired_ticket = -10402,
    IPaddress_Error = -10403,
    Transaction_Error = -10404,
    partner_code_Error = -10405,
    service_code_Error = -10406,
    signature_Error = -10407,
    Pass = 0
}
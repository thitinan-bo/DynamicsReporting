using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for WebBase
/// </summary>
public class WebBase : System.Web.UI.Page
{
    protected string clsEventSession = "clsEventSession";
    public string pageId = ConfigurationManager.AppSettings["PAGEID"].ToString();

    public void FPSLoginPageLoad()
    {
        Response.Expires = 0;
        Response.Cache.SetNoStore();
        Response.AppendHeader("Pragma", "no-cache");
        Response.CacheControl = "no-cache";
    }

    public void AuthenGateWay(string partnerCode, string serviceCode, string serviceSignature, string domain, string layout)
    {
        try
        {
            string returnUrl = String.Format(ConfigurationManager.ConnectionStrings["AuthenReturnUrl"].ConnectionString);

            Http.Codec info = new Http.Codec();
            info["partner_code"] = partnerCode;
            info["service_code"] = serviceCode;
            info["service_signature"] = serviceSignature;
            info["domain"] = domain;
            info["command"] = "init-ticket";
            info["client_ip"] = Request.UserHostAddress;
            info["layout"] = layout;
            info["title"] = "Phantasy Star Online 2 Beta Key";
            info["description"] = "";
            info["required_captcha"] = "false";
            info["required_akey"] = "false";
            info["return_url"] = returnUrl;
            info["cancel_url"] = "http://www.asiasoft.co.th";

            string GWURL = Convert.ToString(ConfigurationManager.ConnectionStrings["GateWay"].ConnectionString);
            Http.Request req = new Http.Request();
            Http.Codec result = req.Send(GWURL, info);

            switch (result["error_code"])
            {
                case "0":
                    string redirectUrl = result["redirect_url"];
                    string ticket = result["ticket"];
                    Response.Redirect(redirectUrl, false);
                    break;
                case "-10101": { Response.Write("<script>alert('Invalid sv_code : " + result["error_description"].Replace("'", "") + "');</script>"); } break;
                case "-10102": { Response.Write("<script>alert('Invalid pt_code : " + result["error_description"].Replace("'", "") + "');</script>"); } break;
                case "-10103": { Response.Write("<script>alert('Inactive pt_code or closed : " + result["error_description"].Replace("'", "") + "');</script>"); } break;
                case "-10104": { Response.Write("<script>alert('Inactive sv_code or closed : " + result["error_description"].Replace("'", "") + "');</script>"); } break;
                case "-10105": { Response.Write("<script>alert('Transaction upd error : " + result["error_description"].Replace("'", "") + "');</script>"); } break;
                case "-10106": { Response.Write("<script>alert('Transaction ins error : " + result["error_description"].Replace("'", "") + "');</script>"); } break;
                case "-10107": { Response.Write("<script>alert('pt_code and sv_code not matched : " + result["error_description"].Replace("'", "") + "');</script>"); } break;
                case "-10108": { Response.Write("<script>alert('Invalid sv_signature : " + result["error_description"].Replace("'", "") + "');</script>"); } break;
                case "-10199": { Response.Write("<script>alert('else error : " + result["error_description"].Replace("'", "") + "');</script>"); } break;
                case "-9009": { Response.Write("<script>alert('Exception error : " + result["error_description"].Replace("'", "") + "');</script>"); } break;
                default: { Response.Write("<script>alert('Exception error : " + result["error_description"].Replace("'", "") + "');</script>"); } break;
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
    }

    public string ReceiveToken()
    {
        string result = String.Empty;

        //รับ token จาก url ที่ redirect มา
        if (!String.IsNullOrEmpty(LoginEventSession.Token))
        {
            Http.Codec info = new Http.Codec();
            string[] code = new string[4];
            switch (LoginEventSession.Domain)
            {
                case LoginDomain.INPP:
                    #region INPPGateWay
                    switch (LoginEventSession.GameServiceID)
                    {
                        case 10://Audition
                            code = ConfigurationManager.AppSettings["AUINPP"].ToString().Split('|');
                            break;
                        case 78://King Naresuan Online
                            code = ConfigurationManager.AppSettings["KNOINPP"].ToString().Split('|');
                            break;
                        case 94://GIGA SLAVE
                            code = ConfigurationManager.AppSettings["GGINPP"].ToString().Split('|');
                            break;
                        case 96://AVA
                            code = ConfigurationManager.AppSettings["AVAINPP"].ToString().Split('|');
                            break;
                        case 102://DRAGON NEST
                            code = ConfigurationManager.AppSettings["DNINPP"].ToString().Split('|');
                            break;
                        case 105://Lost Saga
                            code = ConfigurationManager.AppSettings["LSINPP"].ToString().Split('|');
                            break;
                        case 106://S4 LEAGUE
                            code = ConfigurationManager.AppSettings["S4LINPP"].ToString().Split('|');
                            break;
                        case 115://SUPER STAR KING
                            code = ConfigurationManager.AppSettings["SSKINPP"].ToString().Split('|');
                            break;
                        case 117://EverPlanet
                            code = ConfigurationManager.AppSettings["EPINPP"].ToString().Split('|');
                            break;
                        case 118://Sudden Attack SEA
                            code = ConfigurationManager.AppSettings["SASEAINPP"].ToString().Split('|');
                            break;
                        case 120://Counter Strike
                            code = ConfigurationManager.AppSettings["CSOINPP"].ToString().Split('|');
                            break;
                        case 124://Star Project
                            code = ConfigurationManager.AppSettings["SPINPP"].ToString().Split('|');
                            break;
                        case 125://Elsword
                            code = ConfigurationManager.AppSettings["ELSINPP"].ToString().Split('|');
                            break;
                        case 128://Audition 2
                            code = ConfigurationManager.AppSettings["AU2INPP"].ToString().Split('|');
                            break;
                        case 133://FOOTBALL CLUB MANAGER
                            code = ConfigurationManager.AppSettings["FCMINPP"].ToString().Split('|');
                            break;
                        case 134://ShinChan
                            code = ConfigurationManager.AppSettings["SCOINPP"].ToString().Split('|');
                            break;
                        case 143://Phantasy Star Online2
                            code = ConfigurationManager.AppSettings["PSO2INPP"].ToString().Split('|');
                            break;
                        case 144://Ragnarok Online 2
                            code = ConfigurationManager.AppSettings["RO2INPP"].ToString().Split('|');
                            break;
                        case 146://Exorcist
                            code = ConfigurationManager.AppSettings["EXOINPP"].ToString().Split('|');
                            break;
                        case 147://DC Universe Online
                            code = ConfigurationManager.AppSettings["DCUOINPP"].ToString().Split('|');
                            break;
                        case 1://Ragnarok Online
                        case 8://Yulgang
                        case 11://Granado Espada
                        case 13://Cabal
                        case 15://Ghost Online
                        case 71://12 Sky
                        case 80://8inw
                        case 85://Rohan
                        default:
                            code[0] = String.Empty;
                            code[1] = String.Empty;
                            code[2] = String.Empty;
                            code[3] = String.Empty;
                            break;
                    }
                    #endregion
                    info["domain"] = LoginEventSession.Domain.ToString();
                    break;
                case LoginDomain.INFB:
                    #region INFBGateWay
                    switch (LoginEventSession.GameServiceID)
                    {
                        case 8://Yulgang
                            code = ConfigurationManager.AppSettings["YGINFB"].ToString().Split('|');
                            break;
                        case 10://Audition
                            code = ConfigurationManager.AppSettings["AUINFB"].ToString().Split('|');
                            break;
                        case 96://AVA
                            code = ConfigurationManager.AppSettings["AVAINFB"].ToString().Split('|');
                            break;
                        case 102://DRAGON NEST
                            code = ConfigurationManager.AppSettings["DNINFB"].ToString().Split('|');
                            break;
                        case 105://Lost Saga
                            code = ConfigurationManager.AppSettings["LSINFB"].ToString().Split('|');
                            break;
                        case 106://S4 LEAGUE
                            code = ConfigurationManager.AppSettings["S4LINFB"].ToString().Split('|');
                            break;
                        case 115://SUPER STAR KING
                            code = ConfigurationManager.AppSettings["SSKINFB"].ToString().Split('|');
                            break;
                        case 117://EverPlanet
                            code = ConfigurationManager.AppSettings["EPINFB"].ToString().Split('|');
                            break;
                        case 118://Sudden Attack SEA
                            code = ConfigurationManager.AppSettings["SASEAINFB"].ToString().Split('|');
                            break;
                        case 120://Counter Strike
                            code = ConfigurationManager.AppSettings["CSOINFB"].ToString().Split('|');
                            break;
                        case 124://Star Project
                            code = ConfigurationManager.AppSettings["SPINFB"].ToString().Split('|');
                            break;
                        case 128://Audition 2
                            code = ConfigurationManager.AppSettings["AU2INFB"].ToString().Split('|');
                            break;
                        case 133://FOOTBALL CLUB MANAGER
                            code = ConfigurationManager.AppSettings["FCMINFB"].ToString().Split('|');
                            break;
                        case 134://ShinChan
                            code = ConfigurationManager.AppSettings["SCOINFB"].ToString().Split('|');
                            break;
                        case 143://Phantasy Star Online2
                            code = ConfigurationManager.AppSettings["PSO2INFB"].ToString().Split('|');
                            break;
                        case 144://Ragnarok Online 2
                            code = ConfigurationManager.AppSettings["RO2INFB"].ToString().Split('|');
                            break;
                        case 146://Exorcist
                            code = ConfigurationManager.AppSettings["EXOINFB"].ToString().Split('|');
                            break;
                        case 147://DC Universe Online
                            code = ConfigurationManager.AppSettings["DCUOINFB"].ToString().Split('|');
                            break;
                        case 1://Ragnarok Online
                        case 11://Granado Espada
                        case 13://Cabal
                        case 15://Ghost Online
                        case 71://12 Sky
                        case 78://King Naresuan Online
                        case 80://8inw
                        case 85://Rohan
                        case 94://GIGA SLAVE
                        default:
                            code[0] = String.Empty;
                            code[1] = String.Empty;
                            code[2] = String.Empty;
                            code[3] = String.Empty;
                            break;
                    }
                    #endregion
                    info["domain"] = LoginEventSession.Domain.ToString();
                    break;
                case LoginDomain.THTC:
                    #region THTCGateWay
                    switch (LoginEventSession.GameServiceID)
                    {
                        case 10://Audition
                            code = ConfigurationManager.AppSettings["AUTHTC"].ToString().Split('|');
                            break;
                        case 94://GIGA SLAVE
                            code = ConfigurationManager.AppSettings["GGTHTC"].ToString().Split('|');
                            break;
                        case 96://AVA
                            code = ConfigurationManager.AppSettings["AVATHTC"].ToString().Split('|');
                            break;
                        case 102://DRAGON NEST
                            code = ConfigurationManager.AppSettings["DNTHTC"].ToString().Split('|');
                            break;
                        case 105://Lost Saga
                            code = ConfigurationManager.AppSettings["LSTHTC"].ToString().Split('|');
                            break;
                        case 106://S4 LEAGUE
                            code = ConfigurationManager.AppSettings["S4LTHTC"].ToString().Split('|');
                            break;
                        case 115://SUPER STAR KING
                            code = ConfigurationManager.AppSettings["SSKTHTC"].ToString().Split('|');
                            break;
                        case 117://EverPlanet
                            code = ConfigurationManager.AppSettings["EPTHTC"].ToString().Split('|');
                            break;
                        case 118://Sudden Attack SEA
                            code = ConfigurationManager.AppSettings["SASEATHTC"].ToString().Split('|');
                            break;
                        case 120://Counter Strike
                            code = ConfigurationManager.AppSettings["CSOTHTC"].ToString().Split('|');
                            break;
                        case 124://Star Project
                            code = ConfigurationManager.AppSettings["SPTHTC"].ToString().Split('|');
                            break;
                        case 125://Elsword
                            code = ConfigurationManager.AppSettings["ELSTHTC"].ToString().Split('|');
                            break;
                        case 134://ShinChan
                            code = ConfigurationManager.AppSettings["SCOTHTC"].ToString().Split('|');
                            break;
                        case 144://Ragnarok Online 2
                            code = ConfigurationManager.AppSettings["RO2THTC"].ToString().Split('|');
                            break;
                        case 146://Exorcist
                            code = ConfigurationManager.AppSettings["EXOTHTC"].ToString().Split('|');
                            break;
                        case 1://Ragnarok Online
                        case 8://Yulgang
                        case 11://Granado Espada
                        case 13://Cabal
                        case 15://Ghost Online
                        case 71://12 Sky
                        case 78://King Naresuan Online
                        case 80://8inw
                        case 85://Rohan
                        case 128://Audition 2
                        case 133://FOOTBALL CLUB MANAGER
                        case 143://Phantasy Star Online2
                        case 147://DC Universe Online
                        default:
                            code[0] = String.Empty;
                            code[1] = String.Empty;
                            code[2] = String.Empty;
                            code[3] = String.Empty;
                            break;
                    }
                    #endregion
                    info["domain"] = LoginEventSession.Domain.ToString();
                    break;
                case LoginDomain.THAS:
                    #region THASGateWay
                    switch (LoginEventSession.GameServiceID)
                    {
                        case 1://Ragnarok Online
                            code = ConfigurationManager.AppSettings["ROTHAS"].ToString().Split('|');
                            break;
                        case 8://Yulgang
                            code = ConfigurationManager.AppSettings["YGTHAS"].ToString().Split('|');
                            break;
                        case 11://Granado Espada
                            code = ConfigurationManager.AppSettings["GETHAS"].ToString().Split('|');
                            break;
                        case 13://Cabal
                            code = ConfigurationManager.AppSettings["CBTHAS"].ToString().Split('|');
                            break;
                        case 15://Ghost Online
                            code = ConfigurationManager.AppSettings["GOTHAS"].ToString().Split('|');
                            break;
                        case 71://12 Sky
                            code = ConfigurationManager.AppSettings["12SKYTHAS"].ToString().Split('|');
                            break;
                        case 80://8inw
                            code = ConfigurationManager.AppSettings["8INWTHAS"].ToString().Split('|');
                            break;
                        case 85://Rohan
                            code = ConfigurationManager.AppSettings["RHTHAS"].ToString().Split('|');
                            break;
                        case 102://DRAGON NEST
                            code = ConfigurationManager.AppSettings["DNTHAS"].ToString().Split('|');
                            break;
                        case 105://Lost Saga
                            code = ConfigurationManager.AppSettings["LSTHAS"].ToString().Split('|');
                            break;
                        case 117://EverPlanet
                            code = ConfigurationManager.AppSettings["EPTHAS"].ToString().Split('|');
                            break;
                        case 10://Audition
                        case 78://King Naresuan Online
                        case 94://GIGA SLAVE
                        case 96://AVA
                        case 106://S4 LEAGUE
                        case 115://SUPER STAR KING
                        case 118://Sudden Attack SEA
                        case 120://Counter Strike
                        case 124://Star Project
                        case 128://Audition 2
                        case 133://FOOTBALL CLUB MANAGER
                        case 134://ShinChan
                        case 143://Phantasy Star Online2
                        case 144://Ragnarok Online 2
                        case 146://Exorcist
                        case 147://DC Universe Online
                        default:
                            code[0] = String.Empty;
                            code[1] = String.Empty;
                            code[2] = String.Empty;
                            code[3] = String.Empty;
                            break;
                    }
                    #endregion
                    info["domain"] = LoginEventSession.Domain.ToString();
                    break;
                case LoginDomain.SEAPP:
                case LoginDomain.OTPP:
                case LoginDomain.SGPP:
                case LoginDomain.MYPP:
                    #region SEAGateWay
                    switch (LoginEventSession.GameServiceID)
                    {
                        case 96://AVA
                            code = ConfigurationManager.AppSettings["AVASEAPP"].ToString().Split('|');
                            break;
                        default:
                            code[0] = String.Empty;
                            code[1] = String.Empty;
                            code[2] = String.Empty;
                            code[3] = String.Empty;
                            break;
                    }
                    #endregion
                    info["domain"] = LoginEventSession.Domain.ToString();
                    break;
                case LoginDomain.IDPP:
                    #region IDPPGateWay
                    switch (LoginEventSession.GameServiceID)
                    {
                        case 96://AVA
                            code = ConfigurationManager.AppSettings["AVAIDPP"].ToString().Split('|');
                            break;
                        default:
                            code[0] = String.Empty;
                            code[1] = String.Empty;
                            code[2] = String.Empty;
                            code[3] = String.Empty;
                            break;
                    }
                    #endregion
                    info["domain"] = LoginEventSession.Domain.ToString();
                    break;
                case LoginDomain.VNPP:
                case LoginDomain.VNDZ:
                default:
                    code[0] = String.Empty;
                    code[1] = String.Empty;
                    code[2] = String.Empty;
                    code[3] = String.Empty;
                    break;
            }
            if (String.IsNullOrEmpty(code[0]) && String.IsNullOrEmpty(code[1]) && String.IsNullOrEmpty(code[2]) && String.IsNullOrEmpty(code[3]))
            {
                result = "PartnerCodeIsNull";
                return result;
            }

            info["partner_code"] = code[0].ToString();
            info["service_code"] = code[1].ToString();
            info["service_signature"] = code[2].ToString();
            info["command"] = "get-logged-in-user";
            info["token"] = LoginEventSession.Token;
            info["client_ip"] = Request.UserHostAddress;

            string GWURL = Convert.ToString(ConfigurationManager.ConnectionStrings["GateWay"].ConnectionString);
            Http.Request req = new Http.Request();
            Http.Codec codeResult = req.Send(GWURL, info);

            switch (codeResult["error_code"])
            {
                case "0":
                    {
                        result = "Pass";
                        string userId = codeResult["user_id"];
                        string username = codeResult["username"];
                        string email = codeResult["email"];
                        string prefix = codeResult["prefix"];

                        switch (prefix)
                        {
                            case "THAS":
                                LoginEventSession.Prefix = LoginPrefix.THAS;
                                switch (LoginEventSession.GameServiceID)
                                {
                                    case 1://Ragnarok Online
                                    case 8://Yulgang
                                    case 11://Granado Espada
                                    case 13://Cabal
                                    case 15://Ghost Online
                                        LoginEventSession.UserID = username;
                                        break;
                                    default://Other Game
                                        LoginEventSession.UserID = prefix + "." + username;
                                        break;
                                }
                                LoginEventSession.IsTHASID = true;
                                break;
                            case "THTC":
                                LoginEventSession.Prefix = LoginPrefix.THTC;
                                LoginEventSession.UserID = prefix + "." + username;
                                LoginEventSession.IsTHTCID = true;
                                break;
                            case "THPP":
                                LoginEventSession.Prefix = LoginPrefix.THPP;
                                switch (LoginEventSession.GameServiceID)
                                {
                                    case 10://AU
                                    case 94://GIGA
                                        LoginEventSession.UserID = username;
                                        break;
                                    default://Other Game
                                        LoginEventSession.UserID = prefix + "." + username;
                                        break;
                                }
                                LoginEventSession.IsINPPID = true;
                                break;
                            case "SGPP":
                                LoginEventSession.Prefix = LoginPrefix.SGPP;
                                LoginEventSession.UserID = prefix + "." + username;
                                LoginEventSession.IsINPPID = true;
                                break;
                            case "MYPP":
                                LoginEventSession.Prefix = LoginPrefix.MYPP;
                                LoginEventSession.UserID = prefix + "." + username;
                                LoginEventSession.IsINPPID = true;
                                break;
                            case "OTPP":
                                LoginEventSession.Prefix = LoginPrefix.OTPP;
                                LoginEventSession.UserID = prefix + "." + username;
                                LoginEventSession.IsINPPID = true;
                                break;
                            case "IDPP":
                                LoginEventSession.Prefix = LoginPrefix.IDPP;
                                LoginEventSession.UserID = prefix + "." + username;
                                LoginEventSession.IsINPPID = true;
                                break;
                            case "PHPP":
                                LoginEventSession.Prefix = LoginPrefix.PHPP;
                                LoginEventSession.UserID = prefix + "." + username;
                                LoginEventSession.IsINPPID = true;
                                break;
                            case "VNPP":
                                LoginEventSession.Prefix = LoginPrefix.VNPP;
                                LoginEventSession.UserID = prefix + "." + username;
                                LoginEventSession.IsINPPID = true;
                                break;
                            case "INFB":
                                LoginEventSession.Prefix = LoginPrefix.INFB;
                                //LoginEventSession.UserID = prefix + "." + username;
                                LoginEventSession.FacebookID = prefix + "." + username;
                                LoginEventSession.Email = email;
                                LoginEventSession.IsINFBID = true;
                                break;
                            case "INPP":
                                LoginEventSession.Prefix = LoginPrefix.INPP;
                                LoginEventSession.UserID = prefix + "." + username;
                                LoginEventSession.Email = email;
                                LoginEventSession.IsINPPID = true;
                                break;
                            default:
                                result = "Not Pass";
                                Response.Write(codeResult["prefix"].ToString());
                                Response.End();
                                break;
                        }
                    } break;
                // error message แบบต่าง ๆ
                case "-10401": { result = "Invalid token"; } break;
                case "-10402": { result = "Expired ticket"; } break;
                case "-10403": { result = "IP address is not match"; } break;
                case "-10404": { result = "Transaction Delete Error"; } break;
                case "-10405": { result = "partner_code not match"; } break;
                case "-10406": { result = "service_code not match"; } break;
                case "-10407": { result = "Invalid service_signature"; } break;
                case "-9009": { result = "Exception error : " + codeResult["error_description"].Replace("'", ""); } break;
                default: { result = codeResult["error_code"].ToString(); } break;
            }
        }
        return result;
    }

    public EventSession LoginEventSession
    {
        get
        {
            EventSession inputData = new EventSession();
            if (Session[clsEventSession] != null)
            {
                inputData = (EventSession)Session[clsEventSession];
            }

            return inputData;

        }
        set
        {
            Session[clsEventSession] = value;
        }
    }
}

public enum LoginDomain
{
    INPP = 0,
    INFB = 1,
    THTC = 2,
    THAS = 3,
    SGPP = 4,
    MYPP = 5,
    OTPP = 6,
    IDPP = 7,
    PHPP = 8,
    VNPP = 9,
    VNDZ = 10,
    SEAPP = 11,
    Other = 99
}

public enum LoginPrefix
{
    THAS = 0,
    THTC = 1,
    THPP = 2,
    SGPP = 3,
    MYPP = 4,
    OTPP = 5,
    IDPP = 6,
    PHPP = 7,
    VNPP = 8,
    INFB = 9,
    INPP = 10,
    Other = 99
}

public class EventSession
{
    public LoginPrefix Prefix { get; set; }
    public LoginDomain Domain { get; set; }
    public bool IsINFBID { get; set; }
    public bool IsINPPID { get; set; }
    public bool IsTHTCID { get; set; }
    public bool IsTHASID { get; set; }
    public bool IsUseGateWay { get; set; }
    public string Token { get; set; }
    public string AccessToken { get; set; }
    public string GateWayLayout { get; set; }
    public string UserIPAddress { get; set; }
    public string Email { get; set; }
    public string APID { get; set; }
    public string UserID { get; set; }
    public string FacebookID { get; set; }
    public int PPID { get; set; }
    public int GameServiceID { get; set; }
}

public class FBData
{
    public List<DataDetail> data { get; set; }
    public PagingDetail paging { get; set; }
}

public class DataDetail
{
    public string category { get; set; }
    public string name { get; set; }
    public string created_time { get; set; }
    public string id { get; set; }
}

public class PagingDetail
{
    public CursorsDetail cursors { get; set; }
    public string next { get; set; }
}

public class CursorsDetail
{
    public string after { get; set; }
    public string before { get; set; }
}
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using wsLoginAmount;
using wsLuckySpinCenter;
using wsTREventCenter;

public partial class _Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient(); wsTREventCenter.wsTaleRunnerEventCenterSoapClient wstreventcenter = new wsTREventCenter.wsTaleRunnerEventCenterSoapClient();
        ReturnEventAULuckySpin AULucky = new ReturnEventAULuckySpin();
        CheckRefill GetBilingPoint = new CheckRefill();
        wsLoginAmount.LoginAmountCenterServiceSoapClient wsloginAmount = new wsLoginAmount.LoginAmountCenterServiceSoapClient();
        wsLoginAmount.ReturnShowLoginAmount LoginAmount = new wsLoginAmount.ReturnShowLoginAmount();

        ReturnShowLoginAmount GetLogin = wsloginAmount.GetLoginAmountBI("THPP.thesurachet", 277, Convert.ToString(DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd")), Convert.ToString(DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd")));
        switch (GetLogin.resultReturn)
        {
            case ResultShowLoginAmount.Success:
                int Mission = GetLogin.TotalDateLogin;
                break;
            case ResultShowLoginAmount.userInvalid:
                break;
            case ResultShowLoginAmount.gameIDInvalid:
                break;
            case ResultShowLoginAmount.datetimeInvalid:
                break;
            case ResultShowLoginAmount.Other:
                break;
        }

        //LoginAmount = wsloginAmount.GetLoginAmountYGINPP("2016062528E7FE3", 8, DateTime.Now.ToString("2019-10-01"), DateTime.Now.ToString("2019-10-30"));
        //switch (LoginAmount.resultReturn)
        //{
        //    case ResultShowLoginAmount.Success:
        //        int Mission = LoginAmount.TotalDateLogin;
        //        break;
        //    case ResultShowLoginAmount.datetimeInvalid:
        //        break;
        //    case ResultShowLoginAmount.gameIDInvalid:
        //        break;
        //    case ResultShowLoginAmount.userInvalid:
        //        break;
        //    case ResultShowLoginAmount.Other:
        //    default:
        //        break;
        //}

        //ReturnDateLastLogin LastLogin = wsloginAmount.GetCheckLastLogin("2016062528E7FE3", 277, 17);
        //DateTime dateLastLogin;
        //DateTime dateLastLoginSet;
        //DateTime.TryParseExact(LastLogin.LoginTransFullDateKey, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateLastLogin);
        //DateTime.TryParseExact("20190901", "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateLastLoginSet);
        //switch (LastLogin.resultLastLogin)
        //{
        //    case ResultDateLastLogin.Success:
        //        if (dateLastLogin < dateLastLoginSet)
        //        {

        //        }
        //        break;
        //    case ResultDateLastLogin.NoData:
        //        break;
        //    case ResultDateLastLogin.ElesError:
        //        break;
        //}

        //ReturnShowRoundCountMapDate RoundCount = wstreventcenter.ShowRoundCountMapDate("THPP.seraphelp", 19);
        //switch (RoundCount.RoundCountMapDate)
        //{
        //    case ResultShowRoundCountMapDate.ok:
        //        int Mission = RoundCount.CountRound;
        //        break;
        //    case ResultShowRoundCountMapDate.IDInvalid:
        //        break;
        //    case ResultShowRoundCountMapDate.EventIDnotFound:
        //        break;
        //    case ResultShowRoundCountMapDate.EventNotFound:
        //        break;
        //    case ResultShowRoundCountMapDate.UserNotFound:
        //        break;
        //    case ResultShowRoundCountMapDate.RoundNotFound:
        //        break;
        //    case ResultShowRoundCountMapDate.elseerror:
        //        break;
        //}

        //ResultCheckTimeLogin dataTime = wstreventcenter.GetSumTime("THPP.seraphelp", DateTime.Now.ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd"));
        //switch (dataTime.Result_CheckTimeLogin)
        //{
        //    case Result_CheckTimeLogin.Success:
        //        int Mission = dataTime.SumTime;
        //        break;
        //    case Result_CheckTimeLogin.IDInvalid:
        //        break;
        //    case Result_CheckTimeLogin.DateInvalid:
        //        break;
        //    case Result_CheckTimeLogin.UserIDnotFound:
        //        break;
        //    case Result_CheckTimeLogin.DataNotFound:
        //        break;
        //    case Result_CheckTimeLogin.ElseError:
        //        break;
        //    default:
        //        break;
        //}

        //ReturnShowAmountFishing FishingCount = wstreventcenter.ShowAmountFishing("THPP.seraphelp", 1, DateTime.Now.ToString("yyyyMMdd"), DateTime.Now.ToString("yyyyMMdd"));//
        //switch (FishingCount.AmountFishing)
        //{
        //    case ResultShowAmountFishing.ok:
        //        int Mission = FishingCount.Count;
        //        break;
        //    case ResultShowAmountFishing.IDInvalid:
        //        break;
        //    case ResultShowAmountFishing.typeinvalid:
        //        break;
        //    case ResultShowAmountFishing.dateformatInvalid:
        //        break;
        //    case ResultShowAmountFishing.useridnotfound:
        //        break;
        //    case ResultShowAmountFishing.datanotfound:
        //        break;
        //    case ResultShowAmountFishing.elseerror:
        //        break;
        //}

        //ReturnShowLoginAmount GetLogin = wsloginAmount.GetLoginAmountBI("THPP.whan021828", 277, Convert.ToString(DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd")), Convert.ToString(DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd")));//
        //switch (GetLogin.resultReturn)
        //{
        //    case ResultShowLoginAmount.Success:
        //        break;
        //    case ResultShowLoginAmount.userInvalid:
        //        break;
        //    case ResultShowLoginAmount.gameIDInvalid:
        //        break;
        //    case ResultShowLoginAmount.datetimeInvalid:
        //        break;
        //    case ResultShowLoginAmount.Other:
        //        break;
        //}

        //bool resultMsg = false;
        //int Cashpoint_playmallTotal_to_game = 0;
        //int Cashpoint_playmall_to_game = 0;
        ////Total Topup playmall
        //Cashpoint_playmall_to_game = GetBilingPoint.CheckRefillByChannelTotalCash_Playmall_RealTime("INGG.101782443228149030021", 173, 999, 99, Convert.ToInt32(20190827), Convert.ToInt32(20190909), 99, ref resultMsg);
        ////Total Exchange playmall
        //Cashpoint_playmallTotal_to_game = GetBilingPoint.CheckRefillByCash_PlayMall_RealTime("INGG.101782443228149030021", 259, "THB", 99, Convert.ToInt32(20190827), Convert.ToInt32(20190909), ref resultMsg);
        //if (Cashpoint_playmall_to_game <= Cashpoint_playmallTotal_to_game)
        //{
        //    int Mission = Cashpoint_playmall_to_game;
        //}
        //else
        //{
        //    int Mission = Cashpoint_playmallTotal_to_game;
        //}

        //ReturnChkLoginOnlineTimeRAN OnlineTime = wsluckyspin.ChkLoginOnlineTimeRAN("THPP.souyteekung", DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"), DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"));
        //switch (OnlineTime.LoginOnlineTimeRAN)
        //{
        //    case ResultChkLoginOnlineTimeRAN.Success:
        //        int Mission = OnlineTime.OnlineTime;
        //        break;
        //    case ResultChkLoginOnlineTimeRAN.UserIDInvalit:
        //        break;
        //    case ResultChkLoginOnlineTimeRAN.StartDateInvalit:
        //        break;
        //    case ResultChkLoginOnlineTimeRAN.EndDateInvalit:
        //        break;
        //    case ResultChkLoginOnlineTimeRAN.DateInvalit:
        //        break;
        //    case ResultChkLoginOnlineTimeRAN.ElseError:
        //        break;
        //}

        //ReturnChkDungeonRAN Dung = wsluckyspin.ChkDungeonRAN("THPP.souyteekung", 3);
        //switch (Dung.DungeonRAN)
        //{
        //    case ResultChkDungeonRAN.Success:
        //        break;
        //    case ResultChkDungeonRAN.NotFinish:
        //        break;
        //    case ResultChkDungeonRAN.userIDInvalid:
        //        break;
        //    case ResultChkDungeonRAN.DateInvalid:
        //        break;
        //    case ResultChkDungeonRAN.UserIDNotFound:
        //        break;
        //    case ResultChkDungeonRAN.DungInvalid:
        //        break;
        //    case ResultChkDungeonRAN.ElseError:
        //        break;
        //}
    }
}
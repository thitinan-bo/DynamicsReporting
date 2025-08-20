using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using wsLoginAmount;
using wsTREventCenter;

/// <summary>
/// Summary description for CheckOnlineGame
/// </summary>
public class CheckOnlineGame : WebBase
{
    private string DateRealTime = DateTime.Now.ToString("yyyy-MM-dd");   // วันปัจุบัน
    private string DatePrevious = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");   //-- ย้อยหลัง 1 วัน


    public int CheckOnline(int GameServiceID, string Domain, string UserID)
    {
        //wsLoginAmount.LoginAmountCenterServiceSoapClient wsloginAmount = new wsLoginAmount.LoginAmountCenterServiceSoapClient();
        //เช็คเวลาออนไลน์
        wsDNDolis.DOLISWebServiceSoapClient wsdnlis = new wsDNDolis.DOLISWebServiceSoapClient();
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        wsLuckySpinCenter.ReturnChkLoginOnlineTimeRAN ReturnChkLoginOnlineTimeRAN = new wsLuckySpinCenter.ReturnChkLoginOnlineTimeRAN();
        wsLoginAmount.LoginAmountCenterServiceSoapClient wsloginAmount = new wsLoginAmount.LoginAmountCenterServiceSoapClient();
        wsTREventCenter.wsTaleRunnerEventCenterSoapClient wstreventcenter = new wsTREventCenter.wsTaleRunnerEventCenterSoapClient();
        ResultCheckTimeLogin dataTime = new ResultCheckTimeLogin();
        ReturnCheckHourOnline resultCheckHourOnline = new ReturnCheckHourOnline();
        int TotalPlayTime = 0;


        try
        {

            switch (GameServiceID)
            {

                case 102://DN

                    int playTime = 0;
                    DateTime date = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd"));
                    DataTable dt = wsdnlis.GetMaxCharacterLevelAndPlayTimeForAccount("EyeAdmin", "djemals13579", date, UserID);
                    DataRow dr = dt.Rows[0];
                    playTime = Convert.ToInt32(dr["TotalPlayTime"]);
                    TotalPlayTime = playTime / 3600;
                    break;
                case 244: //RAN
                    wsLuckySpinCenter.ReturnChkLoginOnlineTimeRAN OnlineTime = wsluckyspin.ChkLoginOnlineTimeRAN(UserID, DatePrevious, DatePrevious);

                    switch (OnlineTime.LoginOnlineTimeRAN)
                    {
                        case wsLuckySpinCenter.ResultChkLoginOnlineTimeRAN.Success:
                            TotalPlayTime = OnlineTime.OnlineTime;
                            break;
                        case wsLuckySpinCenter.ResultChkLoginOnlineTimeRAN.DateInvalit:
                        case wsLuckySpinCenter.ResultChkLoginOnlineTimeRAN.EndDateInvalit:
                        case wsLuckySpinCenter.ResultChkLoginOnlineTimeRAN.StartDateInvalit:
                        case wsLuckySpinCenter.ResultChkLoginOnlineTimeRAN.UserIDInvalit:
                        case wsLuckySpinCenter.ResultChkLoginOnlineTimeRAN.ElseError:
                        default:
                            TotalPlayTime = 0;
                            break;
                    }
                    break;
                case 269: // FLYFF  -- ย้อยหลัง 1 วัน                    
                    resultCheckHourOnline = wsloginAmount.GetCheckHourOnline(UserID, DatePrevious, DatePrevious, GameServiceID);
                    switch (resultCheckHourOnline.ResultHourOnline)
                    {
                        case ResultCheckHourOnline.Success:
                            TotalPlayTime = resultCheckHourOnline.SumTime;
                            break;
                        case ResultCheckHourOnline.IdInvalid:
                        case ResultCheckHourOnline.DateInvalid:
                        case ResultCheckHourOnline.GameIdInvalid:
                        case ResultCheckHourOnline.DateNotFound:
                        case ResultCheckHourOnline.ElesError:
                        default:
                            TotalPlayTime = 0;
                            break;
                    }
                    break;
                case 259: //TSM                    
                case 277: //SWM
                    resultCheckHourOnline = wsloginAmount.GetCheckHourOnline(UserID, DateRealTime, DateRealTime, GameServiceID);
                    switch (resultCheckHourOnline.ResultHourOnline)
                    {
                        case ResultCheckHourOnline.Success:
                            TotalPlayTime = resultCheckHourOnline.SumTime;
                            break;
                        case ResultCheckHourOnline.IdInvalid:
                        case ResultCheckHourOnline.DateInvalid:
                        case ResultCheckHourOnline.GameIdInvalid:
                        case ResultCheckHourOnline.DateNotFound:
                        case ResultCheckHourOnline.ElesError:
                        default:
                            TotalPlayTime = 0;
                            break;
                    }
                    break;
                case 213: //TR     
                    dataTime = wstreventcenter.GetSumTime(EventLogin.UserID, DateRealTime, DateRealTime);
                    switch (dataTime.Result_CheckTimeLogin)
                    {
                        case Result_CheckTimeLogin.Success:
                            TotalPlayTime = dataTime.SumTime;
                            break;
                        case Result_CheckTimeLogin.IDInvalid:
                            break;
                        case Result_CheckTimeLogin.DateInvalid:
                            break;
                        case Result_CheckTimeLogin.UserIDnotFound:
                            break;
                        case Result_CheckTimeLogin.DataNotFound:
                            break;
                        case Result_CheckTimeLogin.ElseError:
                            break;
                        default:
                            break;
                    }

                    break;
            }


            Insert_TransctLog("CheckOnlineGame", "CheckOnline Success | GameServiceID : " + GameServiceID + " | Domain : " + Domain + " | UserID : " + UserID + " | TotalPlayTime : " + TotalPlayTime + "| Event : " + EventLogin.EventIdx);

        }
        catch (Exception ex)
        {
            Insert_TransctLog("CheckOnlineGame", "Error CheckOnline | GameServiceID : " + GameServiceID + " | Domain : " + Domain + " | UserID : " + UserID + " | Event : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }






        return TotalPlayTime;
    }

}
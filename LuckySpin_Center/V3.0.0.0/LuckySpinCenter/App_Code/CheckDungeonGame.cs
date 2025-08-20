using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using wsLuckySpinCenter;
using wsTREventCenter;


public class CheckDungeonGame : WebBase
{
    public CheckDungeonGame()
    {

    }

    public int CheckDungeon(int GameServiceID, string Domain, string UserID, int MissionID, int MissionMap )
    {

        //เช็คDungeon
        wsTREventCenter.wsTaleRunnerEventCenterSoapClient wstreventcenter = new wsTREventCenter.wsTaleRunnerEventCenterSoapClient();
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        wsLuckySpinCenter.ReturnChkLoginOnlineTimeRAN ReturnChkLoginOnlineTimeRAN = new wsLuckySpinCenter.ReturnChkLoginOnlineTimeRAN();

        int TotalCheckDungeon = 0;
        string ReturnMessage = String.Empty;
        string UserName = ""; // UserName.Substring(5);
        try
        {

            switch (GameServiceID)
            {
                case 10://AU
                    if (EventLogin.Prefix == "THPP")
                    {
                        UserName = UserID.Substring(5);
                    }
                    else
                    {
                        UserName = UserID;
                    }
                    ReturnEventAULuckySpin result = wsluckyspin.EventAULuckySpin(UserName, MissionID);
                    if (result.EventAULuckySpin == ResultEventAULuckySpin.Success)
                    {
                        TotalCheckDungeon = result.Condition;
                       
                    }
                    break;
                case 102://DN
                    break;
                case 244: //RAN
                    ReturnChkDungeonRAN Dung = wsluckyspin.ChkDungeonRAN(UserID, MissionMap);
                    switch (Dung.DungeonRAN)
                    {
                        case ResultChkDungeonRAN.Success:
                            TotalCheckDungeon = 1;
                            break;
                        case ResultChkDungeonRAN.ElseError:
                        case ResultChkDungeonRAN.DungInvalid:
                        case ResultChkDungeonRAN.NotFinish:
                        case ResultChkDungeonRAN.UserIDNotFound:
                        case ResultChkDungeonRAN.DateInvalid:
                        case ResultChkDungeonRAN.userIDInvalid:
                        default:
                            break;
                    }
                    break;
                case 269: // FLYFF
                case 259: //TSM
                case 213: //TR
                    ReturnShowRoundCountMapDate RoundCount = wstreventcenter.ShowRoundCountMapDate(UserID, MissionMap);
                    switch (RoundCount.RoundCountMapDate)
                    {
                        case ResultShowRoundCountMapDate.ok:
                            TotalCheckDungeon = RoundCount.CountRound;
                            break;
                        case ResultShowRoundCountMapDate.IDInvalid:
                        case ResultShowRoundCountMapDate.EventIDnotFound:
                        case ResultShowRoundCountMapDate.EventNotFound:
                        case ResultShowRoundCountMapDate.UserNotFound:
                        case ResultShowRoundCountMapDate.RoundNotFound:
                        case ResultShowRoundCountMapDate.elseerror:
                            break;
                    }

                    break;
                case 277: //SWM
                    break;

            }


            Insert_TransctLog("CheckDungeon", "CheckDungeon | GameServiceID : " + GameServiceID + " | Domain : " + Domain + " | UserID : " + UserID + " | TotalCheckDungeon : " + TotalCheckDungeon.ToString() + "| Event : " + EventLogin.EventIdx);

        }
        catch (Exception ex)
        {
            Insert_TransctLog("CheckDungeon", "Error CheckDungeon | GameServiceID : " + GameServiceID + " | Domain : " + Domain + " | UserID : " + UserID + " | Event : " + EventLogin.EventIdx + " | TotalCheckDungeon : " + TotalCheckDungeon.ToString() + " | Exception : " + ex.Message.ToString());
        }






        return TotalCheckDungeon;
    }
}
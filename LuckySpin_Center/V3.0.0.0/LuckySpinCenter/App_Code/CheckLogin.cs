using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using wsLoginAmount;

public class CheckLogin : WebBase
{
 
    private string DateRealTime = DateTime.Now.ToString("yyyy-MM-dd");   // วันปัจุบัน
    private string DatePrevious = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");   //-- ย้อยหลัง 1 วัน




    public int CheckLoginGame(int GameServiceID, string Domain, string UserID)
    {
        wsLoginAmount.LoginAmountCenterServiceSoapClient wsloginAmount = new wsLoginAmount.LoginAmountCenterServiceSoapClient();
        ReturnShowLoginAmount LoginAmount = new ReturnShowLoginAmount();
        int TotalDateLogin = 0;


        try
        {

            switch (GameServiceID)
            {

                case 102:
                    #region DN
                    if (Domain == "INPP")
                    {
                        LoginAmount = wsloginAmount.GetLoginAmountDNINPP(UserID, GameServiceID, DateRealTime, DateRealTime);
                    }
                    else if (Domain == "THAS")
                    {
                        LoginAmount = wsloginAmount.GetLoginAmountDNTHAS(UserID, GameServiceID, DateRealTime, DateRealTime);
                    }
                    else if (Domain == "INFB")
                    {
                        LoginAmount = wsloginAmount.GetLoginAmountDNINFB(UserID, 12, DateRealTime, DateRealTime);
                    }
                    else if (Domain == "THAS")
                    {
                        LoginAmount = wsloginAmount.GetLoginAmountDNTHAS(UserID, GameServiceID, DateRealTime, DateRealTime);
                    }

                    switch (LoginAmount.resultReturn)
                    {
                        case ResultShowLoginAmount.Success:
                            TotalDateLogin = LoginAmount.TotalDateLogin;
                            break;
                        case ResultShowLoginAmount.datetimeInvalid:
                            break;
                        case ResultShowLoginAmount.gameIDInvalid:
                            break;
                        case ResultShowLoginAmount.userInvalid:
                            break;
                        case ResultShowLoginAmount.Other:
                        default:
                            break;
                    }
                    break;
                #endregion DN
                case 269: // FLYFF  -- ย้อยหลัง 1 วัน

                    LoginAmount = wsloginAmount.GetLoginAmount(UserID, GameServiceID, DatePrevious, DatePrevious);
                    switch (LoginAmount.resultReturn)
                    {
                        case ResultShowLoginAmount.Success:
                            TotalDateLogin = LoginAmount.TotalDateLogin;
                            break;
                        case ResultShowLoginAmount.datetimeInvalid:
                            break;
                        case ResultShowLoginAmount.gameIDInvalid:
                            break;
                        case ResultShowLoginAmount.userInvalid:
                            break;
                        case ResultShowLoginAmount.Other:
                        default:
                            break;
                    }
                    break;
                case 244: //RAN
                case 259: //TSM
                case 213: //TR     

                    LoginAmount = wsloginAmount.GetLoginAmount(UserID, GameServiceID, DateRealTime, DateRealTime);
                    switch (LoginAmount.resultReturn)
                    {
                        case ResultShowLoginAmount.Success:
                            TotalDateLogin = LoginAmount.TotalDateLogin;
                            break;
                        case ResultShowLoginAmount.datetimeInvalid:
                            break;
                        case ResultShowLoginAmount.gameIDInvalid:
                            break;
                        case ResultShowLoginAmount.userInvalid:
                            break;
                        case ResultShowLoginAmount.Other:
                        default:
                            break;
                    }

                    break;
                case 277:
                    #region SWM
                    ReturnShowLoginAmount GetLogin = wsloginAmount.GetLoginAmountBI(UserID, GameServiceID, DatePrevious, DatePrevious);

                    switch (GetLogin.resultReturn)
                    {
                        case ResultShowLoginAmount.Success:
                            TotalDateLogin = GetLogin.TotalDateLogin;
                            break;
                        case ResultShowLoginAmount.userInvalid:
                            break;
                        case ResultShowLoginAmount.gameIDInvalid:
                            break;
                        case ResultShowLoginAmount.datetimeInvalid:
                            break;
                        case ResultShowLoginAmount.Other:
                            break;

                        default:
                            break;
                    }
                    break;

                    #endregion

            }


            Insert_TransctLog("CheckLoginGame", "CheckLoginGame Success| GameServiceID : " + GameServiceID + " | Domain : " + Domain + " | UserID : " + UserID + " | TotalDateLogin : " + TotalDateLogin.ToString() + "| Event : " + EventLogin.EventIdx);

        }
        catch (Exception ex)
        {
            Insert_TransctLog("CheckLoginGame", "Error CheckLoginGame | GameServiceID : " + GameServiceID + " | Domain : " + Domain + " | UserID : " + UserID + " | Event : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
        finally {
            wsloginAmount.Close();
            wsloginAmount.Close();

        }
 

        return TotalDateLogin;
    }



}

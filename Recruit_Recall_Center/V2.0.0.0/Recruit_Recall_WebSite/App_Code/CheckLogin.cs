using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using wsLoginAmount;

public class CheckLogin : WebBase
{



    public int CheckTotalLoginGame(int GameServiceID, string Domain, string UserId, DateTime StartDataCondition, DateTime EndDataCondition)
    {
        wsLoginAmount.LoginAmountCenterServiceSoapClient wsloginAmount = new wsLoginAmount.LoginAmountCenterServiceSoapClient();
        ReturnShowLoginAmount LoginAmount = new ReturnShowLoginAmount();

        string FORMATEDATE = "yyyy-MM-dd";
        DateTime StartDt = Convert.ToDateTime(StartDataCondition);
        DateTime EndDt = Convert.ToDateTime(EndDataCondition);
        string StartCondition = Convert.ToString(StartDt.ToString(FORMATEDATE));
        string EndCondition = Convert.ToString(EndDt.ToString(FORMATEDATE));
        int TotalDateLogin = 0;




        try
        {

            switch (GameServiceID)
            {

                case 102:
                    #region DN
                    if (Domain == "INPP")
                    {
                        LoginAmount = wsloginAmount.GetLoginAmountDNINPP(UserId, GameServiceID, DateRealTime, DateRealTime);
                    }
                    else if (Domain == "THAS")
                    {
                        LoginAmount = wsloginAmount.GetLoginAmountDNTHAS(UserId, GameServiceID, DateRealTime, DateRealTime);
                    }
                    else if (Domain == "INFB")
                    {
                        LoginAmount = wsloginAmount.GetLoginAmountDNINFB(UserId, 12, DateRealTime, DateRealTime);
                    }
                    else if (Domain == "THAS")
                    {
                        LoginAmount = wsloginAmount.GetLoginAmountDNTHAS(UserId, GameServiceID, DateRealTime, DateRealTime);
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
                case 10: //AU    
                    if (Domain == "INFB")
                    {
                        LoginAmount = wsloginAmount.GetLoginAmountAUINFB(UserId, 11, StartCondition, EndCondition);
                        if (LoginAmount.resultReturn == ResultShowLoginAmount.Success)
                        {
                            TotalDateLogin = LoginAmount.TotalDateLogin;
                        }


                    }
                    else
                    {
                        UserId = ClearPifix(UserId);
                        LoginAmount = wsloginAmount.GetLoginAmountAUINPP(UserId, GameServiceID, StartCondition, EndCondition);
                        if (LoginAmount.resultReturn == ResultShowLoginAmount.Success)
                        {
                            TotalDateLogin = LoginAmount.TotalDateLogin;
                        }
                    }
                    break;
                case 269: // FLYFF  -- ย้อยหลัง 1 วัน 
                case 244: //RAN
                case 259: //TSM
                case 213: //TR     

                    LoginAmount = wsloginAmount.GetLoginAmount(UserId, GameServiceID, StartCondition, EndCondition);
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
                    ReturnShowLoginAmount GetLogin = wsloginAmount.GetLoginAmountBI(UserId, GameServiceID, DatePrevious, DatePrevious);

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


            // Insert_TransctLog("CheckLoginGame", "CheckLoginGame Success| GameServiceID : " + GameServiceID + " | Domain : " + Domain + " | UserID : " + UserID + " | TotalDateLogin : " + TotalDateLogin.ToString() + "| Event : " + EventLogin.EventIdx);

        }
        catch (Exception ex)
        {
            //   Insert_TransctLog("CheckLoginGame", "Error CheckLoginGame | GameServiceID : " + GameServiceID + " | Domain : " + Domain + " | UserID : " + UserID + " | Event : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
        finally
        {
            wsloginAmount.Close();
            wsloginAmount.Close();

        }


        return TotalDateLogin;
    }






}

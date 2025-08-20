using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using wsRecruitEvent;


public class CheckLvGame : WebBase
{
    private const int AUSERVER = 1;

    public int GetLvGame(int gemesId, string UserId)
    {
        wsRecruitEvent.Recruit_Recall_ServieSoapClient wsRecruitEvent = new wsRecruitEvent.Recruit_Recall_ServieSoapClient();
        wsAUItemService.AUSoi1_2_ServiceSoapClient wsAUItemService = new wsAUItemService.AUSoi1_2_ServiceSoapClient();
        wsAUItemService.AuditionCheckLevelResponse AuResponse = new wsAUItemService.AuditionCheckLevelResponse();

        ReturnDataRan returnDataRan = new ReturnDataRan();
        int resultLv = 0;
        try
        {
            switch (gemesId)
            {
                case 10:// AU 
                    if (EventRecruit.Domain=="THPP")
                    {
                        UserId = ClearPifix(UserId);
                    }
                    
                    AuResponse = wsAUItemService.AUCheckLevel(UserId, AUSERVER);
                    if (AuResponse.ErrorCode == 0)
                    {
                        if (AuResponse.Result.Tables.Count > 0)
                        {
                            if (AuResponse.Result.Tables[0].Rows.Count > 0)
                            {
                                //EventLogin.UserSN = Convert.ToInt64(Userinfo.Result.Tables[0].Rows[0]["UserSN"]);
                                //EventLogin.UserNickName = Userinfo.Result.Tables[0].Rows[0]["UserNick"].ToString();
                                resultLv = Convert.ToInt32(AuResponse.Result.Tables[0].Rows[0]["Level"]);
                            }
                        }
                    }

                    break;
                case 244: //RAN
                    returnDataRan = wsRecruitEvent.Ran_CheckCharater_MAXLevel(UserId);
                    if (returnDataRan.resultData == ResultDataRan.success)
                    {
                        resultLv = Convert.ToInt32(returnDataRan.MaxLevel);
                    }
                    break;
                default:
                    break;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            wsRecruitEvent.Close();
        }



        return resultLv;
    }
}
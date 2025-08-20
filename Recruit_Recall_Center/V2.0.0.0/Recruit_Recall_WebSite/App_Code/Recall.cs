using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using wsEventCenter;
using wsRecruitEvent;

/// <summary>
/// Summary description for Recall
/// </summary>
public class Recall : WebBase
{
 
    public Recall()
    {

    }

    public bool IsRecall(int GameServiceID, string UserID)
    {
        wsRecruitEvent.Recruit_Recall_ServieSoapClient wsRecruitEvent = new wsRecruitEvent.Recruit_Recall_ServieSoapClient();
        ResultLogRecall result = new ResultLogRecall();
        bool Isresult = false;

        try
        {

            if (GameServiceID==10)  // AU 
            {
                if (EventRecruit.Domain == "THPP")
                {
                    UserID = ClearPifix(UserID);
                }
            }
                

            result = wsRecruitEvent.CheckReCall(GameServiceID, UserID);
            switch (result)
            {
                case ResultLogRecall.Joine:
                    Isresult = true;
                    break;
                case ResultLogRecall.NotJoine:
                case ResultLogRecall.ElseError:
                default:
                    Isresult = false;
                    break;
            }
        }
        catch (Exception ex)
        {
            Keeplog("Check  IsRecall Error : " + ex.Message.ToString());
        }
        finally
        {
            Keeplog("Check  IsRecall GameServiceID : " + GameServiceID + " UserID :  " + UserID + " | Result : " + result.ToString());
        }

        return Isresult;
    }
}


    //public bool IsCampaignRecallNew(int GameServiceID, string prefix, string UserID, DateTime StartDataCondition, DateTime EndDataCondition)
    //{

//    wsEventCenter.EventCenterServiceClient wsEventCenter = new wsEventCenter.EventCenterServiceClient();
//    wsEventCenter.CampaignResult campaignResult = new wsEventCenter.CampaignResult();
//    wsEventCenter.CampaignRequestNew campaignRequest = new wsEventCenter.CampaignRequestNew();
//    //DateTime dtStartDataCondition = DateTime.Now;
//    //DateTime dtEndDataCondition = DateTime.Now;
//    bool resultCheck = false;
//    try
//    {
//        campaignRequest.StartDateRef1 = Convert.ToString(Convert.ToInt32(StartDataCondition.ToString("yyyyMMdd")));
//        campaignRequest.EndDateRef1 = Convert.ToString(Convert.ToInt32(EndDataCondition.ToString("yyyyMMdd")));

//        //DateTime dtStartDataCondition = Convert.ToDateTime(StartDataCondition.ToString());
//        //DateTime dtEndDataCondition = Convert.ToDateTime(StartDataCondition.ToString());

//        campaignRequest.Member = (int)GetMemberType(prefix);
//        campaignRequest.UserID = ClearPifix(UserID);
//        campaignRequest.Game = GameServiceID;

//        //dtStartDataCondition = DateTime.Parse(StartDataCondition, US);
//        //campaignRequest.StartDateRef1 = dtStartDataCondition.ToString("yyyyMMdd");

//        //dtEndDataCondition = DateTime.Parse(EndDataCondition, US);
//        //campaignRequest.EndDateRef1 = dtEndDataCondition.ToString("yyyyMMdd", US);

//        campaignResult = wsEventCenter.CampaignRecallNew(campaignRequest);
//        switch (campaignResult.Result)
//        {
//            case ResultCampaign.InCondition:
//                resultCheck = true;
//                break;
//            case ResultCampaign.NotInCondition:
//                break;
//            case ResultCampaign.Other:
//                break;
//            default:
//                break;
//        }

//    }
//    catch (Exception ex)
//    {

//        throw ex;
//    }
//    finally
//    {
//        wsEventCenter.Close();
//    }


//    return resultCheck;


//}





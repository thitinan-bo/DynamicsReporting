using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using wsRecruitEvent;


public class CheckRegister : WebBase
{



    public bool IsCheckNewIDRegister(int GameServiceID, string prefix, string MasterID, DateTime StartDataCondition, DateTime EndDataCondition)
    {

        wsRecruitEvent.Recruit_Recall_ServieSoapClient wsRecruitEvent = new wsRecruitEvent.Recruit_Recall_ServieSoapClient();
        wsRecruitEvent.ReturnCheckRegister result = new wsRecruitEvent.ReturnCheckRegister();
        bool resultCheck = false;
        string dtStartDataCondition = Convert.ToString(StartDataCondition.ToString("yyyy-MM-dd 00:00"));
        string dtEndDataCondition = Convert.ToString(EndDataCondition.ToString("yyyy-MM-dd 00:00"));

        try
        {
            if ((prefix == "INPP") || (prefix == "THPP"))
            {
                result = wsRecruitEvent.CheckRegisterPlayPark(MasterID, dtStartDataCondition, dtEndDataCondition);
            }
            else if (prefix == "INFB")
            {
                result = wsRecruitEvent.CheckRegisterFB(MasterID, dtStartDataCondition, dtEndDataCondition);
            }
            else if (prefix == "INGG")
            {
                result = wsRecruitEvent.CheckRegisterGG(MasterID, dtStartDataCondition, dtEndDataCondition);
            }
            else
            {
                result = wsRecruitEvent.CheckRegisterPlayPark(MasterID, dtStartDataCondition, dtEndDataCondition);
            }


            if (result == ReturnCheckRegister.CanJoin)
            {
                resultCheck = true;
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


        return resultCheck;


    }



    //public bool IsCheckNewIDRegister(int GameServiceID, string prefix, string MasterID, DateTime StartDataCondition, DateTime EndDataCondition)
    //{

    //    //For TEst
    //    ////return true;


    //    wsEventCenter.EventCenterServiceClient wsEventCenter = new wsEventCenter.EventCenterServiceClient();
    //    CampaignRequestNew campaignRequest = new CampaignRequestNew();
    //    CampaignResult campaignResult = new CampaignResult();
    //    DateTime dtStartDataCondition = DateTime.Now;
    //    DateTime dtEndDataCondition = DateTime.Now;
    //    bool resultCheck = false;
    //    try
    //    {


    //        campaignRequest.Member = (int)GetMemberType(prefix);
    //        campaignRequest.UserID = ClearPifix(MasterID);
    //        campaignRequest.Game = GameServiceID;

    //        //dtStartDataCondition = DateTime.Parse(StartDataCondition, US);
    //        //campaignRequest.StartDateRef1 = dtStartDataCondition.ToString("yyyyMMdd", US);

    //        //dtEndDataCondition = DateTime.Parse(EndDataCondition, US);
    //        //campaignRequest.EndDateRef1 = dtEndDataCondition.ToString("yyyyMMdd", US);

    //        campaignRequest.StartDateRef1 = StartDataCondition.ToString("yyyyMMdd", US);
    //        campaignRequest.EndDateRef1 = EndDataCondition.ToString("yyyyMMdd", US);

    //        campaignResult = wsEventCenter.CampaignNewIDNew(campaignRequest);
    //        switch (campaignResult.Result)
    //        {
    //            case ResultCampaign.InCondition:
    //                resultCheck = true;
    //                break;
    //            case ResultCampaign.NotInCondition:
    //            case ResultCampaign.Other:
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


}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using wsEventCenter;
using wsLoginAmount;
using wsTREventCenter;


public class CheckRegister : WebBase
{

    System.Globalization.CultureInfo US = new System.Globalization.CultureInfo("en-US");

    public bool IsCheckNewIDRegister(int GameServiceID, string prefix, string MasterID, DateTime StartDataCondition, DateTime EndDataCondition)
    {

        //For TEst
        ////return true;


        wsEventCenter.EventCenterServiceClient wsEventCenter = new wsEventCenter.EventCenterServiceClient();
        CampaignRequestNew campaignRequest = new CampaignRequestNew();
        CampaignResult campaignResult = new CampaignResult();
        DateTime dtStartDataCondition = DateTime.Now;
        DateTime dtEndDataCondition = DateTime.Now;
        bool resultCheck = false;
        try
        {


            campaignRequest.Member = (int)GetMemberType(prefix);
            campaignRequest.UserID = ClearPifix(MasterID);
            campaignRequest.Game = GameServiceID;

            //dtStartDataCondition = DateTime.Parse(StartDataCondition, US);
            //campaignRequest.StartDateRef1 = dtStartDataCondition.ToString("yyyyMMdd", US);

            //dtEndDataCondition = DateTime.Parse(EndDataCondition, US);
            //campaignRequest.EndDateRef1 = dtEndDataCondition.ToString("yyyyMMdd", US);

            campaignRequest.StartDateRef1 = StartDataCondition.ToString("yyyyMMdd", US);
            campaignRequest.EndDateRef1 = EndDataCondition.ToString("yyyyMMdd", US);

            campaignResult = wsEventCenter.CampaignNewIDNew(campaignRequest);
            switch (campaignResult.Result)
            {
                case ResultCampaign.InCondition:
                    resultCheck = true;
                    break;
                case ResultCampaign.NotInCondition:
                case ResultCampaign.Other:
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
            wsEventCenter.Close();
        }


        return resultCheck;


    }


}
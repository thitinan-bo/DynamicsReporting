using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for FixItemCodeGame
/// </summary>
public class FixItemCodeGame : WebBase
{
    public void FixOwner(string UserID, string ItemCode, int GameServiceID)
    {


        wsTRItemCode.wsTaleRunnerItemcodeSoapClient wstritemcode = new wsTRItemCode.wsTaleRunnerItemcodeSoapClient();
        wsTRItemCode.ItemcodeFixOwner_Result FixTR = new wsTRItemCode.ItemcodeFixOwner_Result();

        wsAUItemCode.AUItemCodeServiceClient wsauitemcode = new wsAUItemCode.AUItemCodeServiceClient();
        wsFlyffItemCode.wsFlyffCenterSoapClient wsffitemcode = new wsFlyffItemCode.wsFlyffCenterSoapClient();
        wsFlyffItemCode.ItemCodeFixOwnerResult FixFF = new wsFlyffItemCode.ItemCodeFixOwnerResult();
        wsRANItemCode.RANItemCodeServiceSoapClient wsranitemcode = new wsRANItemCode.RANItemCodeServiceSoapClient();
        wsRANItemCode.ItemcodeFixOwner_Result FixRAN = new wsRANItemCode.ItemcodeFixOwner_Result();



        int errorcode = -99;
        try
        {

            switch (GameServiceID)
            {
                case 10:
                    //if (EventRecruit.Prefix == "THPP")
                    //{
                    //    string UserName = UserID.Substring(5);
                    //    errorcode = wsauitemcode.FixItemCodeOwner(UserName, ItemCode);
                    //}
                    //else
                    //{
                    //    errorcode = wsauitemcode.FixItemCodeOwner(UserID, ItemCode);
                    //}
                    break;
                case 102://DN
                    //errorcode = dragonNestItemCode.DNFixItemCodeOwner(UserID, ItemCode);
                    break;
                case 213://TR
                         //FixTR = wstritemcode.ItemcodeFixOwner(UserID, ItemCode);
                         // errorcode = (int)FixTR.errorcode;
                    break;
                case 244://RAN
                    FixRAN = wsranitemcode.ItemcodeFixOwner(UserID, ItemCode);
                    errorcode = (int)FixRAN.errorcode;
                    break;
                case 269://FF
                    //FixFF = wsffitemcode.ItemCodeFixOwner(UserID, ItemCode);
                    //errorcode = (int)FixFF.errcode;

                    break;

                case 277:
                    //SwMFixItem = wsSWMItemCode.Itemcode_FixOwner(UserID, ItemCode);
                    //errorcode = SwMFixItem.returnCode;
                    break;
                default:
                    break;
            }


            Keeplog("Fix Item Code  UserID " + UserID + " | ItemCode  " + ItemCode + "  | " + GameServiceID + " | result Code : " + errorcode);

        }
        catch (Exception ex)
        {

            Keeplog("Fix Item Code Error   UserID " + UserID + " | ItemCode  " + ItemCode + "  | " + GameServiceID + " | result : " + ex.Message.ToString());
        }
        finally
        {
            wsranitemcode.Close();
            wstritemcode.Close();
            wsauitemcode.Close();
            wsffitemcode.Close();

        }

    }
}
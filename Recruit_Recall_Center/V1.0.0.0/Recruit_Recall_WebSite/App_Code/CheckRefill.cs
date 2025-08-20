using nSmartService;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for CheckRefill
/// </summary>
public class CheckRefill : WebBase
{
    private const int SERVICEPLAYMALL = 173; //--173 ตรวจสอบ เติม PlayMall
    private const int CHANNEL = 999; //--173 ตรวจสอบ เติม CHANNEL TOPUP
    private const int DISTRIBUTOR = 99; //--173 ตรวจสอบ เติม DISTRIBUTOR
    private const string Currency = "THB";

    public int GetCashpoint(string UserID, int GameServiceID, DateTime RefillStartDate, DateTime RefillEndDate)
    {
        //wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        int Cashpoint_playmallTotal_to_game = 0;
        int Cashpoint_playmall_to_game = 0;
        int NCashPoint = 0;


        try
        {

            //Total Topup playmall
            Cashpoint_playmall_to_game = CheckRefillByChannelTotalCash_Playmall_RealTime(UserID, SERVICEPLAYMALL, CHANNEL, DISTRIBUTOR, Convert.ToInt32(RefillStartDate.ToString("yyyyMMdd")), Convert.ToInt32(RefillEndDate.ToString("yyyyMMdd")), 99);

            //Total Exchange playmall
            Cashpoint_playmallTotal_to_game = CheckRefillByCash_PlayMall_RealTime(UserID, GameServiceID, Currency, DISTRIBUTOR, Convert.ToInt32(RefillStartDate.ToString("yyyyMMdd")), Convert.ToInt32(RefillEndDate.ToString("yyyyMMdd")));


            if (Cashpoint_playmall_to_game <= Cashpoint_playmallTotal_to_game)
            {
                NCashPoint = Cashpoint_playmall_to_game;
            }
            else
            {
                NCashPoint = Cashpoint_playmallTotal_to_game;
            }


            // Insert_TransctLog("CheckRefill ", "Get NCashPoint | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | NCashPoint : " + NCashPoint);

        }
        catch (Exception ex)
        {

            // Insert_TransctLog("CheckRefill ", "Error Get NCashPoint | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
        finally
        {
            // wsluckyspin.Close();

        }
        return NCashPoint;
    }



    #region New PromotionRealTime

    public int CheckRefillByAmount_PlayMall_RealTime(string UserId, int GameServiceId, int Channel, int ChannelDistributor, int package, int StartDTRefill, int EndDTRefill, ref bool resultMsg)
    {
        int Return_Amount = 0;
        NSmartServiceClient nSmartService = new NSmartServiceClient();
        resultMsg = false;
        try
        {
            RefillByAmount_Playmall_RealTime result = new RefillByAmount_Playmall_RealTime();

            result = nSmartService.CheckRefillByAmount_Playmall_RealTime(UserId, GameServiceId, Channel, ChannelDistributor, package, StartDTRefill, EndDTRefill);

            switch (result.Result)
            {
                case ResultAmountRefill_Playmall_RealTime.Success:
                    resultMsg = true;
                    Return_Amount = result.AmountRefill;
                    break;
                case ResultAmountRefill_Playmall_RealTime.InvalidChannelDistributorType:
                    break;
                case ResultAmountRefill_Playmall_RealTime.InvalidChannel:
                    break;
                case ResultAmountRefill_Playmall_RealTime.InvalidEndDT:
                    break;
                case ResultAmountRefill_Playmall_RealTime.InvalidGameserviceTypeID:
                    break;
                case ResultAmountRefill_Playmall_RealTime.InvalidPrice:
                    break;
                case ResultAmountRefill_Playmall_RealTime.InvalidStartDT:
                    break;
                case ResultAmountRefill_Playmall_RealTime.InvalidUserID:
                    break;
                case ResultAmountRefill_Playmall_RealTime.TransactionError:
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
            nSmartService.Close();
        }

        return Return_Amount;
    }

    public int CheckRefillByCash_PlayMall_RealTime(string UserId, int GameServiceId, string CurrencyCode, int ChannelDistributor, int StartDTRefill, int EndDTRefill)
    {
        int Return_Amount = 0;
        NSmartServiceClient nSmartService = new NSmartServiceClient();
        try
        {
            RefillByCash_Playmall_RealTime result = new RefillByCash_Playmall_RealTime();

            result = nSmartService.CheckRefillByCash_Playmall_RealTime(UserId, GameServiceId, CurrencyCode, ChannelDistributor, StartDTRefill, EndDTRefill);

            switch (result.Result)
            {
                case ResultCashRefill_Playmall_RealTime.Success:
                    Return_Amount = result.CashRefill;
                    break;
                case ResultCashRefill_Playmall_RealTime.InvalidChannelDistributorType:
                    break;
                case ResultCashRefill_Playmall_RealTime.NotFoundUserID:
                    break;
                case ResultCashRefill_Playmall_RealTime.InvalidEndDT:
                    break;
                case ResultCashRefill_Playmall_RealTime.InvalidGameserviceTypeID:
                    break;
                case ResultCashRefill_Playmall_RealTime.InvalidCurrencyCode:
                    break;
                case ResultCashRefill_Playmall_RealTime.InvalidStartDT:
                    break;
                case ResultCashRefill_Playmall_RealTime.InvalidUserID:
                    break;
                case ResultCashRefill_Playmall_RealTime.TransactionError:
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
            nSmartService.Close();
        }

        return Return_Amount;
    }

    public int CheckRefillByChannelTotalCash_Playmall_RealTime(string UserId, int GameServiceId, int Channel, int ChannelDistributor, int StartDTRefill, int EndDTRefill, int package)
    {
        int Return_Amount = 0;
        NSmartServiceClient nSmartService = new NSmartServiceClient();

        try
        {
            RefillByChannelTotalCash_Playmall_RealTime result = new RefillByChannelTotalCash_Playmall_RealTime();

            result = nSmartService.CheckRefillByChannelTotalCash_Playmall_RealTime(UserId, GameServiceId, Channel, ChannelDistributor, StartDTRefill, EndDTRefill, package);

            switch (result.Result)
            {
                case ResultByChannelTotalCashRefill_Playmall_RealTime.Success:
                    Return_Amount = result.CashRefill;
                    break;
                case ResultByChannelTotalCashRefill_Playmall_RealTime.InvalidChannelDistributorType:
                    break;
                case ResultByChannelTotalCashRefill_Playmall_RealTime.InvalidChannel:
                    break;
                case ResultByChannelTotalCashRefill_Playmall_RealTime.InvalidEndDT:
                    break;
                case ResultByChannelTotalCashRefill_Playmall_RealTime.InvalidGameserviceid:
                    break;
                case ResultByChannelTotalCashRefill_Playmall_RealTime.InvalidPrice:
                    break;
                case ResultByChannelTotalCashRefill_Playmall_RealTime.InvalidStartDT:
                    break;
                case ResultByChannelTotalCashRefill_Playmall_RealTime.InvalidUserID:
                    break;
                case ResultByChannelTotalCashRefill_Playmall_RealTime.TransactionError:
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
            nSmartService.Close();
        }

        return Return_Amount;
    }

    #endregion
}